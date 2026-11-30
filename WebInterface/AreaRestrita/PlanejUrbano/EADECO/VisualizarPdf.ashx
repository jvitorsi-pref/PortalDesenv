<%@ WebHandler Language="C#" Class="VisualizarPdf" %>

using System;
using System.IO;
using System.Web;

public class VisualizarPdf : IHttpHandler
{
    // Caminhos de busca em ordem de prioridade.
    // Usa UNC para garantir acesso mesmo quando drives de rede
    // nao estao mapeados para a conta do pool do IIS.
    // ═══════════════════════════════════════════════════════════════════
    // CAMINHOS_BASE — ajuste conforme o ambiente de execução
    //
    //  SERVIDOR (psasiga02 — produção):
    //    IIS acessa disco local D:\Sites\PORTAL\EADECO\ diretamente.
    //    Acervo acessado via UNC pois está em servidor separado (psageo01).
    //
    //  DESENVOLVIMENTO (máquina local com drives mapeados):
    //    Trocar para os prefixos comentados no bloco DEV abaixo.
    // ═══════════════════════════════════════════════════════════════════
    private static readonly string[] CAMINHOS_BASE = new string[]
    {
        // ── SERVIDOR: disco local do IIS (psasiga02) ─────────────────────
        @"D:\Sites\PORTAL\EADECO\",                     // principal
        @"D:\Sites\PORTAL\EADECO\PRANCHAS\",           // subpasta PRANCHAS
        @"D:\Sites\PORTAL\EADECO\PRANCHAS\PRANCHAS\", // duplo PRANCHAS
        @"D:\Sites\PORTAL\EADECO\SANTO ANDRÉ\",        // acervo Santo André
        @"D:\Sites\PORTAL\EADECO\SANTO ANDRE_02\",     // variante sem acento
        @"D:\Sites\PORTAL\",                             // fallback raiz portal
        @"D:\Sites\PORTAL\PRANCHAS\",                   // fallback legado
        // ── ACERVO: \\psageo01\CAD\GPU (UNC — servidor separado) ─────────
        @"\\psageo01\CAD\GPU\ACERVO (PRANCHAS_EADECO)\",
        @"\\psageo01\CAD\GPU\",
        @"\\psageo01\CAD\GPU\PRANCHAS\",

        // ── DESENVOLVIMENTO (drives mapeados na máquina local) ────────────
        // Descomente abaixo e comente o bloco SERVIDOR para rodar local:
        // @"V:\EADECO\",
        // @"V:\EADECO\PRANCHAS\",
        // @"V:\EADECO\PRANCHAS\PRANCHAS\",
        // @"V:\EADECO\SANTO ANDRÉ\",
        // @"V:\EADECO\SANTO ANDRE_02\",
        // @"V:\",
        // @"V:\PRANCHAS\",
        // @"U:\ACERVO (PRANCHAS_EADECO)\",
        // @"U:\",
        // @"U:\PRANCHAS\",
    };

    public void ProcessRequest(HttpContext context)
    {
        // Aceita ?arquivo= (novo) ou ?a= (parametro da DLL antiga compilada)
        string arquivo = context.Request.QueryString["arquivo"];
        if (string.IsNullOrEmpty(arquivo))
            arquivo = context.Request.QueryString["a"];

        if (string.IsNullOrEmpty(arquivo))
        {
            context.Response.StatusCode = 400;
            context.Response.Write("Parametro 'arquivo' nao informado.");
            return;
        }

        // Normaliza: remove barras iniciais, converte / para \
        string relativo = arquivo.TrimStart('/', '\\').Replace('/', '\\');

        // Procura o arquivo em cada caminho base
        string caminhoFisico = null;
        foreach (string base_ in CAMINHOS_BASE)
        {
            try
            {
                string candidato = base_ + relativo;
                if (File.Exists(candidato))
                {
                    caminhoFisico = candidato;
                    break;
                }
                // Tenta com extensao em maiusculo (.TIF, .PDF)
                string candidatoUpper = base_ + relativo.ToUpper();
                if (File.Exists(candidatoUpper))
                {
                    caminhoFisico = candidatoUpper;
                    break;
                }
                // Tenta com extensao em minusculo (.tif, .pdf)
                string candidatoLower = base_ + relativo.ToLower();
                if (File.Exists(candidatoLower))
                {
                    caminhoFisico = candidatoLower;
                    break;
                }
            }
            catch
            {
                continue;
            }
        }

        if (string.IsNullOrEmpty(caminhoFisico))
        {
            context.Response.StatusCode = 404;
            // Mostra todos os caminhos tentados para facilitar diagnostico
            string tentativas = string.Join(", ", Array.ConvertAll(CAMINHOS_BASE, b => b + relativo));
            context.Response.Write("Arquivo nao encontrado. Tentativas: " + tentativas);
            return;
        }

        string ext = Path.GetExtension(caminhoFisico).ToLower();
        string contentType;
        switch (ext)
        {
            case ".pdf":
                contentType = "application/pdf";
                break;
            case ".tif":
            case ".tiff":
                contentType = "image/tiff";
                break;
            case ".jpg":
            case ".jpeg":
                contentType = "image/jpeg";
                break;
            case ".png":
                contentType = "image/png";
                break;
            case ".zip":
                contentType = "application/zip";
                break;
            default:
                contentType = "application/octet-stream";
                break;
        }

        context.Response.ContentType = contentType;
        context.Response.AddHeader("Content-Disposition", "inline; filename=\"" + Path.GetFileName(caminhoFisico) + "\"");
        context.Response.TransmitFile(caminhoFisico);
        context.Response.End();
    }

    public bool IsReusable
    {
        get { return false; }
    }
}
