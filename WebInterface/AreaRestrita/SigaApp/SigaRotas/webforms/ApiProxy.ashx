<%@ WebHandler Language="C#" Class="SigaRotas.ApiProxy" %>
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Net;
using System.Text;
using System.Threading;
using System.Web;
using System.Web.Configuration;

namespace SigaRotas
{
    /// <summary>
    /// Handler HTTP de mesma origem para integrar o iframe do Siga-Rotas
    /// (../../SigaApp/SigaRotas/public/index.html) ao servidor Node.js em
    /// loopback (padrao http://127.0.0.1:8094), sem exigir ARR, URL Rewrite,
    /// HttpPlatformHandler nem abertura de porta publica adicional.
    /// Caso o processo Node.js local nao esteja ativo, inicia-o automaticamente.
    ///
    /// Configuracoes opcionais em <appSettings> do Web.config do portal:
    ///   SigaRotas.NodeApiBase  (padrao: http://127.0.0.1:8094)
    ///   SigaRotas.NodeApiToken (opcional: enviado via X-Siga-Token)
    ///   SigaRotas.NodeExe      (opcional: caminho para node.exe)
    /// </summary>
    public class ApiProxy : IHttpHandler
    {
        private const string DefaultNodeApiBase = "http://127.0.0.1:8094";
        private const int MaxBodyBytes = 1048576;
        private static readonly object NodeLaunchLock = new object();

        private static readonly HashSet<string> AllowedEndpoints = new HashSet<string>(StringComparer.Ordinal)
        {
            "/api/health",
            "/api/network",
            "/api/route",
            "/api/rota-paradas",
            "/api/ocorrencias",
            "/api/ocorrencias/interagir",
            "/api/ocorrencias/segmento",
            "/api/endereco-digital",
            "/api/diagnostics",
            "/api/updates",
            "/api/layer-schema",
            "/api/refresh"
        };

        public bool IsReusable
        {
            get { return true; }
        }

        public void ProcessRequest(HttpContext context)
        {
            ServicePointManager.SecurityProtocol |= SecurityProtocolType.Tls12;

            string method = (context.Request.HttpMethod ?? "GET").ToUpperInvariant();
            if (method != "GET" && method != "POST")
            {
                WriteJson(context, 405, "{\"ok\":false,\"reason\":\"METODO_NAO_PERMITIDO\",\"message\":\"Metodo HTTP nao permitido.\"}");
                return;
            }

            string endpoint = context.Request.QueryString["endpoint"];
            if (string.IsNullOrWhiteSpace(endpoint))
            {
                string pathInfo = context.Request.PathInfo;
                if (!string.IsNullOrWhiteSpace(pathInfo))
                {
                    endpoint = pathInfo.Trim();
                }
            }
            if (string.IsNullOrWhiteSpace(endpoint) || !AllowedEndpoints.Contains(endpoint))
            {
                WriteJson(context, 403, "{\"ok\":false,\"reason\":\"ENDPOINT_NAO_PERMITIDO\",\"message\":\"Endpoint nao autorizado pelo proxy.\"}");
                return;
            }

            if (endpoint == "/api/refresh" && method != "POST")
            {
                WriteJson(context, 405, "{\"ok\":false,\"reason\":\"METODO_NAO_PERMITIDO\",\"message\":\"Use POST para /api/refresh.\"}");
                return;
            }

            string baseNode = (WebConfigurationManager.AppSettings["SigaRotas.NodeApiBase"] ?? DefaultNodeApiBase).Trim().TrimEnd('/');
            string apiToken = (WebConfigurationManager.AppSettings["SigaRotas.NodeApiToken"] ?? string.Empty).Trim();

            var qs = new StringBuilder();
            foreach (string key in context.Request.QueryString.AllKeys)
            {
                if (string.IsNullOrEmpty(key) || string.Equals(key, "endpoint", StringComparison.OrdinalIgnoreCase))
                    continue;
                string value = context.Request.QueryString[key] ?? string.Empty;
                if (qs.Length > 0) qs.Append('&');
                qs.Append(Uri.EscapeDataString(key));
                qs.Append('=');
                qs.Append(Uri.EscapeDataString(value));
            }

            string targetUrl = baseNode + endpoint + (qs.Length > 0 ? ("?" + qs.ToString()) : string.Empty);

            byte[] bodyBytes = null;
            if (method == "POST")
            {
                if (context.Request.ContentLength > MaxBodyBytes)
                {
                    WriteJson(context, 413, "{\"ok\":false,\"reason\":\"PAYLOAD_MUITO_GRANDE\",\"message\":\"Corpo da requisicao excede 1 MB.\"}");
                    return;
                }

                using (var ms = new MemoryStream())
                {
                    context.Request.InputStream.CopyTo(ms);
                    bodyBytes = ms.ToArray();
                }
                if (bodyBytes.Length > MaxBodyBytes)
                {
                    WriteJson(context, 413, "{\"ok\":false,\"reason\":\"PAYLOAD_MUITO_GRANDE\",\"message\":\"Corpo da requisicao excede 1 MB.\"}");
                    return;
                }
            }

            try
            {
                SendToNode(context, targetUrl, method, endpoint, apiToken, bodyBytes);
            }
            catch (WebException ex)
            {
                var httpResp = ex.Response as HttpWebResponse;
                if (httpResp != null)
                {
                    using (httpResp)
                    {
                        ForwardResponse(context, httpResp);
                    }
                    return;
                }

                if (IsLocalLoopback(baseNode) && TryEnsureLocalNodeServer(context, baseNode, apiToken))
                {
                    try
                    {
                        SendToNode(context, targetUrl, method, endpoint, apiToken, bodyBytes);
                        return;
                    }
                    catch (WebException retryEx)
                    {
                        var retryResp = retryEx.Response as HttpWebResponse;
                        if (retryResp != null)
                        {
                            using (retryResp)
                            {
                                ForwardResponse(context, retryResp);
                            }
                            return;
                        }
                    }
                }

                WriteJson(
                    context,
                    503,
                    "{\"ok\":false,\"reason\":\"API_INDISPONIVEL\",\"message\":\"Servidor Node.js do Siga-Rotas indisponivel em " + EscapeJson(baseNode) + ".\"}");
            }
        }

        private static void SendToNode(HttpContext context, string targetUrl, string method, string endpoint, string apiToken, byte[] bodyBytes)
        {
            var req = (HttpWebRequest)WebRequest.Create(targetUrl);
            req.Method = method;
            req.Timeout = endpoint == "/api/health" ? 5000 : 120000;
            req.ReadWriteTimeout = req.Timeout;
            req.Accept = "application/json";

            if (!string.IsNullOrEmpty(apiToken))
            {
                req.Headers["X-Siga-Token"] = apiToken;
            }

            if (method == "POST")
            {
                byte[] payload = bodyBytes ?? new byte[0];
                req.ContentType = !string.IsNullOrEmpty(context.Request.ContentType)
                    ? context.Request.ContentType
                    : "application/json; charset=utf-8";
                req.ContentLength = payload.Length;

                using (var reqStream = req.GetRequestStream())
                {
                    if (payload.Length > 0)
                    {
                        reqStream.Write(payload, 0, payload.Length);
                    }
                }
            }

            using (var resp = (HttpWebResponse)req.GetResponse())
            {
                ForwardResponse(context, resp);
            }
        }

        private static bool IsLocalLoopback(string baseNode)
        {
            Uri uri;
            if (!Uri.TryCreate(baseNode, UriKind.Absolute, out uri)) return false;
            string host = (uri.Host ?? string.Empty).ToLowerInvariant();
            return host == "127.0.0.1" || host == "localhost" || host == "::1";
        }

        private static bool IsNodeHealthy(string baseNode, string apiToken)
        {
            try
            {
                var req = (HttpWebRequest)WebRequest.Create(baseNode + "/api/health");
                req.Method = "GET";
                req.Timeout = 1500;
                req.ReadWriteTimeout = 1500;
                req.Accept = "application/json";
                if (!string.IsNullOrEmpty(apiToken))
                {
                    req.Headers["X-Siga-Token"] = apiToken;
                }
                using (var resp = (HttpWebResponse)req.GetResponse())
                {
                    return (int)resp.StatusCode == 200;
                }
            }
            catch
            {
                return false;
            }
        }

        private static string ResolveSigaRotasRoot(HttpContext context)
        {
            string physicalPath = context.Request.PhysicalPath;
            if (!string.IsNullOrEmpty(physicalPath))
            {
                string dir = Path.GetDirectoryName(physicalPath);
                if (!string.IsNullOrEmpty(dir))
                {
                    if (File.Exists(Path.Combine(dir, "server", "index.js")))
                        return dir;
                    DirectoryInfo parent = Directory.GetParent(dir);
                    if (parent != null && File.Exists(Path.Combine(parent.FullName, "server", "index.js")))
                        return parent.FullName;
                }
            }
            string mapped = context.Server.MapPath("~/AreaRestrita/SigaApp/SigaRotas");
            if (!string.IsNullOrEmpty(mapped) && File.Exists(Path.Combine(mapped, "server", "index.js")))
                return mapped;
            return null;
        }

        private static string FindNodeExecutable(string sigaRotasRoot)
        {
            var candidates = new List<string>();
            string cfgNode = WebConfigurationManager.AppSettings["SigaRotas.NodeExe"];
            if (!string.IsNullOrWhiteSpace(cfgNode)) candidates.Add(cfgNode.Trim());

            string envNode = Environment.GetEnvironmentVariable("SIGA_NODE_EXE");
            if (!string.IsNullOrWhiteSpace(envNode)) candidates.Add(envNode.Trim());

            if (!string.IsNullOrEmpty(sigaRotasRoot))
            {
                candidates.Add(Path.Combine(sigaRotasRoot, "runtime", "node.exe"));
                candidates.Add(Path.Combine(sigaRotasRoot, "node", "node.exe"));
            }

            candidates.Add(@"C:\Program Files\nodejs\node.exe");
            candidates.Add(@"C:\Program Files (x86)\nodejs\node.exe");

            string pathEnv = Environment.GetEnvironmentVariable("PATH") ?? string.Empty;
            foreach (string part in pathEnv.Split(new[] { ';' }, StringSplitOptions.RemoveEmptyEntries))
            {
                try
                {
                    string clean = part.Trim().Trim('"');
                    if (!string.IsNullOrEmpty(clean))
                    {
                        candidates.Add(Path.Combine(clean, "node.exe"));
                    }
                }
                catch { }
            }

            foreach (string candidate in candidates)
            {
                try
                {
                    if (!string.IsNullOrEmpty(candidate) && File.Exists(candidate))
                        return candidate;
                }
                catch { }
            }
            return null;
        }

        private static bool TryEnsureLocalNodeServer(HttpContext context, string baseNode, string apiToken)
        {
            lock (NodeLaunchLock)
            {
                if (IsNodeHealthy(baseNode, apiToken)) return true;

                try
                {
                    string sigaRotasRoot = ResolveSigaRotasRoot(context);
                    if (string.IsNullOrEmpty(sigaRotasRoot)) return false;

                    string serverScript = Path.Combine(sigaRotasRoot, "server", "index.js");
                    if (!File.Exists(serverScript)) return false;

                    string nodeExe = FindNodeExecutable(sigaRotasRoot);
                    if (string.IsNullOrEmpty(nodeExe)) return false;

                    Uri uri = new Uri(baseNode);
                    string bindHost = uri.Host == "localhost" ? "127.0.0.1" : uri.Host;
                    int port = uri.Port > 0 ? uri.Port : 8094;

                    var psi = new ProcessStartInfo
                    {
                        FileName = nodeExe,
                        Arguments = "\"" + serverScript + "\" --host " + bindHost + " --port " + port,
                        WorkingDirectory = sigaRotasRoot,
                        UseShellExecute = false,
                        CreateNoWindow = true,
                        WindowStyle = ProcessWindowStyle.Hidden
                    };

                    Process.Start(psi);

                    for (int i = 0; i < 25; i++)
                    {
                        Thread.Sleep(200);
                        if (IsNodeHealthy(baseNode, apiToken))
                        {
                            return true;
                        }
                    }
                }
                catch
                {
                    return false;
                }

                return IsNodeHealthy(baseNode, apiToken);
            }
        }

        private static void ForwardResponse(HttpContext context, HttpWebResponse resp)
        {
            context.Response.StatusCode = (int)resp.StatusCode;
            context.Response.ContentType = !string.IsNullOrEmpty(resp.ContentType)
                ? resp.ContentType
                : "application/json; charset=utf-8";
            context.Response.Cache.SetCacheability(HttpCacheability.NoCache);
            context.Response.AppendHeader("Cache-Control", "no-store");
            context.Response.AppendHeader("X-Content-Type-Options", "nosniff");

            using (var stream = resp.GetResponseStream())
            {
                if (stream != null)
                {
                    stream.CopyTo(context.Response.OutputStream);
                }
            }
        }

        private static void WriteJson(HttpContext context, int status, string json)
        {
            context.Response.StatusCode = status;
            context.Response.ContentType = "application/json; charset=utf-8";
            context.Response.Cache.SetCacheability(HttpCacheability.NoCache);
            context.Response.AppendHeader("Cache-Control", "no-store");
            context.Response.AppendHeader("X-Content-Type-Options", "nosniff");
            context.Response.Write(json);
        }

        private static string EscapeJson(string text)
        {
            return (text ?? string.Empty).Replace("\\", "\\\\").Replace("\"", "\\\"");
        }
    }
}
