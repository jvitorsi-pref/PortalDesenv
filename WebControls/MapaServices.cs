using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using Newtonsoft.Json.Linq;

namespace PortalSiga.WebControls
{
    public class MapaServices
    {
        private static readonly HttpClient _http = new HttpClient
        {
            Timeout = TimeSpan.FromSeconds(30)
        };

        private static readonly string[] _endpoints = new[]
        {
            "https://overpass-api.de/api/interpreter",
            "https://overpass.kumi.systems/api/interpreter"
        };

        // cache simples em memória
        private static readonly ConcurrentDictionary<string, (DateTime expira, string valor)> _cache
            = new ConcurrentDictionary<string, (DateTime, string)>();

        public async Task<List<string>> ObterCruzamento(string lat, string lon)
        {
            string cacheKey = $"{Math.Round(double.Parse(lat), 5)}_{Math.Round(double.Parse(lon), 5)}";

            // 1. CACHE
            if (_cache.TryGetValue(cacheKey, out var cacheItem))
            {
                if (cacheItem.expira > DateTime.UtcNow)
                {
                    string[] valores = cacheItem.valor.Split(';');
                    if(valores.Length > 0)
                    {
                        return new List<string>
                        {
                            valores[0],
                            valores[1]
                        };
                    }
                }
            }

            // 2. QUERY
            var query = $@"
                [out:json][timeout:25];
                way(around:20,{lat},{lon})[""highway""][""name""];
                out geom tags;
                ";

            // 3. RETRY + FALLBACK
            for (int tentativa = 0; tentativa < 2; tentativa++)
            {
                foreach (var endpoint in _endpoints)
                {
                    try
                    {
                        var content = new StringContent(query, Encoding.UTF8, "application/x-www-form-urlencoded");

                        _http.DefaultRequestHeaders.UserAgent.ParseAdd("MinhaApp/1.0");

                        var response = await _http.PostAsync(endpoint, content);

                        if (!response.IsSuccessStatusCode)
                            continue;

                        var json = await response.Content.ReadAsStringAsync();

                        var resultado = ExtrairCruzamento(json);

                        if (resultado.Count > 0)
                        {
                            // SALVA CACHE (ex: 5 minutos)
                            _cache[cacheKey] = (DateTime.UtcNow.AddMinutes(5), string.Join(";", resultado));

                            return resultado;
                        }
                    }
                    catch
                    {
                        return new List<string>();
                    }
                }

                // pequena pausa antes de retry
                await Task.Delay(500);
            }

            return new List<string>();
        }

        // 5. EXTRAÇÃO DAS RUAS
        public List<string> ExtrairCruzamento(string json)
        {
            try
            {
                var obj = JObject.Parse(json);                

                var ruas = obj["elements"]?
                    .Where(e => e["tags"]?["name"] != null)
                    .Select(e => (string)e["tags"]["name"])
                    .Where(n => !string.IsNullOrWhiteSpace(n))
                    .Distinct(StringComparer.OrdinalIgnoreCase)
                    .Take(2)
                    .ToList();

                if (ruas == null || ruas.Count < 2)
                    return new List<string>();

                return new List<string>
                {
                    ruas[0],
                    ruas[1]
                };
            }
            catch
            {
                return new List<string>();
            }
        }

        public async Task<Endereco> ObterEndereco(string lat, string lon)
        {
            try
            {
                ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;

                using (var client = new HttpClient())
                {
                    // Obrigatório no Nominatim
                    client.DefaultRequestHeaders.Add("User-Agent", "MinhaApp/1.0");

                    string url = $"https://nominatim.openstreetmap.org/reverse?lat={lat}&lon={lon}&format=json";

                    var response = await client.GetAsync(url);

                    if (!response.IsSuccessStatusCode)
                        return new Endereco();

                    var json = await response.Content.ReadAsStringAsync();

                    var obj = JObject.Parse(json);

                    Endereco enderecoCompleto = new Endereco
                    {
                        Logradouro = obj["address"]?["road"]?.ToString(),
                        Bairro = obj["address"]?["suburb"]?.ToString()
                    };

                    return enderecoCompleto;
                }
            }
            catch
            {
                return new Endereco();
            }
        }
    }

    public class Endereco
    {
        public string Logradouro { get; set; }
        public string Bairro { get; set; }
    }
}