using System;
using System.Text.RegularExpressions;
using System.Web;

namespace PortalSiga.WebControls
{
    public static class QueryStringHelper
    {
        // Retorna um ID seguro (int)
        public static bool TryGetID(string key, out int id)
        {
            id = 0;
            string valor = HttpContext.Current.Request.QueryString[key];
            return int.TryParse(valor, out id);
        }

        // Retorna um GUID seguro
        public static bool TryGetGuid(string key, out Guid guid)
        {
            guid = Guid.Empty;
            string valor = HttpContext.Current.Request.QueryString[key];
            return Guid.TryParse(valor, out guid);
        }

        // Retorna texto seguro (validando tamanho e caracteres permitidos)
        public static string GetTextoSeguro(string key, int maxLength = 50)
        {
            string valor = HttpContext.Current.Request.QueryString[key];

            if (string.IsNullOrEmpty(valor)) return null;

            valor = valor.Trim();

            if (valor.Length > maxLength) return null;

            // Permite letras, números, espaços, traços, underscores e pontos
            if (!Regex.IsMatch(valor, @"^[a-zA-Z0-9\s\-_\.]+$")) return null;

            return valor;
        }

        // Retorna valor seguro para exibir no HTML
        public static string GetTextoParaTela(string key)
        {
            string valor = HttpContext.Current.Request.QueryString[key];
            return HttpUtility.HtmlEncode(valor);
        }
    }
}