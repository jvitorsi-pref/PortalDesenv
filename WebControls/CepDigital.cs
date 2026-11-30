using System;
using System.Globalization;
using System.Text;

namespace PortalSiga.WebControls
{
    // "Cep Digital" = Plus Code / Open Location Code do Google (Apache-2.0, google/open-location-code).
    // Nome padrao nos formularios da Area Restrita. Para lugares sem endereco oficial, o Cep Digital + as
    // coordenadas identificam o ponto. No banco guarda-se o codigo CURTO (sem o prefixo da cidade, ex.: "7GM4+Q8");
    // o prefixo de Santo Andre e fixo (588M) e e acrescentado apenas na exibicao ("588M7GM4+Q8").
    // Porta fiel de encode() da biblioteca JavaScript oficial (v1.0.3), mesma aritmetica double, codigo de 10 digitos.
    // Validada contra a lib JS (Includes/Plus_Code/openlocationcode.js) - ver LEIAME.
    public static class CepDigital
    {
        public const string PrefixoCidade = "588M";
        private const string Alfabeto = "23456789CFGHJMPQRVWX";
        private static readonly double[] ResolucaoPares = { 20.0, 1.0, 0.05, 0.0025, 0.000125 };
        // CEP Digital baseado em Open Location Code (Plus Codes).
        // O ponto de referência é o centro aproximado de Santo André, usado
        // para encurtar e recuperar os códigos locais digitados na tela.
        private const string AlfabetoCepDigital = "23456789CFGHJMPQRVWX";
        private const double LatitudeReferenciaCepDigital = -23.6635;
        private const double LongitudeReferenciaCepDigital = -46.5320;
        private static readonly double[] ResolucaoCepDigital = { 20d, 1d, 0.05d, 0.0025d, 0.000125d };


        // Codigo completo de 10 digitos (ex.: "588M7GM4+Q8") para a coordenada. Retorna "" se invalida.
        public static string Codificar(double latitude, double longitude)
        {
            if (double.IsNaN(latitude) || double.IsNaN(longitude) || double.IsInfinity(latitude) || double.IsInfinity(longitude))
                return string.Empty;

            // clipLatitude / normalizeLongitude
            latitude = Math.Min(90.0, Math.Max(-90.0, latitude));
            while (longitude < -180.0) longitude += 360.0;
            while (longitude >= 180.0) longitude -= 360.0;
            // latitude 90 precisa ficar um pouco abaixo para o codigo poder ser decodificado
            if (latitude == 90.0) latitude -= 0.000125;

            double lat = latitude + 90.0;
            double lng = longitude + 180.0;
            StringBuilder codigo = new StringBuilder();
            int digitos = 0;
            while (digitos < 10)
            {
                double casa = ResolucaoPares[digitos / 2];
                double v = Math.Floor(lat / casa);
                lat -= v * casa;
                codigo.Append(Alfabeto[(int)v]);
                digitos++;
                v = Math.Floor(lng / casa);
                lng -= v * casa;
                codigo.Append(Alfabeto[(int)v]);
                digitos++;
                if (digitos == 8) codigo.Append('+');
            }
            return codigo.ToString();
        }

        // Aceita texto com virgula ou ponto decimal ("-23,7155625" ou "-23.7155625").
        public static string Codificar(string latitude, string longitude)
        {
            double la, lo;
            if (!TentarConverter(latitude, out la) || !TentarConverter(longitude, out lo)) return string.Empty;
            return Codificar(la, lo);
        }

        // Codigo curto para gravar no banco: remove o prefixo da cidade ("588M7GM4+Q8" -> "7GM4+Q8").
        // Retorna "" se a coordenada for invalida ou se o ponto estiver fora da area do prefixo (nesse caso
        // o codigo curto seria ambiguo; use o codigo completo).
        public static string CodificarCurto(string latitude, string longitude)
        {
            string completo = Codificar(latitude, longitude);
            if (completo.Length == 0 || !completo.StartsWith(PrefixoCidade, StringComparison.Ordinal)) return string.Empty;
            return completo.Substring(PrefixoCidade.Length);
        }

        // "7GM4+Q8" -> "588M7GM4+Q8" (para exibir). Se ja vier completo, devolve como esta.
        public static string Completar(string codigoCurto)
        {
            if (string.IsNullOrWhiteSpace(codigoCurto)) return string.Empty;
            string c = codigoCurto.Trim().ToUpperInvariant();
            return c.IndexOf('+') == 8 ? c : PrefixoCidade + c;
        }

        private static bool TentarConverter(string valor, out double d)
        {
            d = 0;
            if (string.IsNullOrWhiteSpace(valor)) return false;
            string ponto = valor.Trim().Replace(',', '.');
            if (ponto.EndsWith(".")) return false;
            return double.TryParse(ponto, NumberStyles.AllowLeadingSign | NumberStyles.AllowDecimalPoint,
                                   CultureInfo.InvariantCulture, out d);
        }

        // Validação do recorte geográfico usado pelo CEP Digital/geocodificação reversa.
        // Mantém os limites que eram aplicados no BancoAlimentosDALAS.
        public static bool CoordenadaNaRegiao(string latitude, string longitude)
        {
            double lat, lon;
            return TryParseCoordenada(latitude, out lat)
                && TryParseCoordenada(longitude, out lon)
                && lat >= -24.1 && lat <= -23.3
                && lon >= -46.9 && lon <= -46.2;
        }

        // Normalização usada pelos parâmetros de latitude/longitude gravados pelo
        // DAL de BancoAlimentos. O processo de gravação continua no DAL da entidade.
        public static object NormalizarCoordenadaParaBanco(string valor)
        {
            if (string.IsNullOrWhiteSpace(valor))
                return DBNull.Value;

            string comPonto = valor.Trim().Replace(',', '.');
            double numero;
            if (comPonto.EndsWith(".", StringComparison.Ordinal)
                || !double.TryParse(comPonto,
                    System.Globalization.NumberStyles.AllowLeadingSign | System.Globalization.NumberStyles.AllowDecimalPoint,
                    System.Globalization.CultureInfo.InvariantCulture, out numero))
                return DBNull.Value;

            return comPonto.Replace('.', ',');
        }

        // Padroniza o valor curto do CEP Digital antes de enviá-lo ao parâmetro
        // de persistência da entidade BancoAlimentos.
        public static object NormalizarCepDigitalParaBanco(string valor)
        {
            if (string.IsNullOrWhiteSpace(valor)) return DBNull.Value;
            string normalizado = valor.Trim().ToUpperInvariant();
            return normalizado.Length == 0 ? (object)DBNull.Value : normalizado;
        }

        public static bool PrepararCoordenadasGeograficas(string latitude, string longitude, out string lat, out string lon)
        {
            lat = string.Empty;
            lon = string.Empty;
            if (string.IsNullOrWhiteSpace(latitude) || string.IsNullOrWhiteSpace(longitude)) return false;

            lat = latitude.Trim().Replace('.', ',');
            lon = longitude.Trim().Replace('.', ',');
            if (lat.EndsWith(",", StringComparison.Ordinal) || lon.EndsWith(",", StringComparison.Ordinal)) return false;
            return CoordenadaNaRegiao(lat, lon);
        }

        public static string CodificarCompleto(string latitude, string longitude)
        {
            double lat, lon;
            if (!TryParseCoordenada(latitude, out lat) || !TryParseCoordenada(longitude, out lon)
                || lat < -90d || lat > 90d || lon < -180d || lon > 180d
                || !CoordenadaNaRegiao(latitude, longitude))
                return string.Empty;

            return CodificarCompleto(lat, lon);
        }


        private static string CodificarCompleto(double latitude, double longitude)
        {
            // OLC define a borda norte/leste como inclusiva usando o menor valor interno.
            if (latitude == 90d) latitude -= 1e-12;
            if (longitude == 180d) longitude -= 1e-12;
            double lat = latitude + 90d;
            double lon = longitude + 180d;
            System.Text.StringBuilder codigo = new System.Text.StringBuilder(11);
            for (int i = 0; i < ResolucaoCepDigital.Length; i++)
            {
                double resolucao = ResolucaoCepDigital[i];
                int latDigit = Math.Max(0, Math.Min(19, (int)Math.Floor(lat / resolucao)));
                int lonDigit = Math.Max(0, Math.Min(19, (int)Math.Floor(lon / resolucao)));
                lat -= latDigit * resolucao;
                lon -= lonDigit * resolucao;
                codigo.Append(AlfabetoCepDigital[latDigit]);
                codigo.Append(AlfabetoCepDigital[lonDigit]);
            }
            codigo.Insert(8, "+");
            return codigo.ToString();
        }

        private static string EncurtarCodigo(string codigoCompleto, double latitude, double longitude)
        {
            double refLat = LatitudeReferenciaCepDigital;
            double refLon = LongitudeReferenciaCepDigital;
            double distancia = Math.Abs(latitude - refLat) + Math.Abs(DiferencaLongitude(longitude, refLon));
            // Usa o formato curto local (remove o prefixo de 4 caracteres) apenas
            // quando ele pode ser recuperado sem ambiguidade perto de Santo André.
            return distancia < ResolucaoCepDigital[1] * 0.3d
                ? codigoCompleto.Substring(4)
                : codigoCompleto;
        }

        private static void DecodificarCentro(string digitos, out double latitude, out double longitude)
        {
            double latSul = -90d;
            double lonOeste = -180d;
            for (int i = 0; i < 10; i += 2)
            {
                double resolucao = ResolucaoCepDigital[i / 2];
                latSul += ValorCaracterCepDigital(digitos[i]) * resolucao;
                lonOeste += ValorCaracterCepDigital(digitos[i + 1]) * resolucao;
            }
            latitude = latSul + ResolucaoCepDigital[4] / 2d;
            longitude = lonOeste + ResolucaoCepDigital[4] / 2d;
        }

        private static bool SomenteCaracteresCepDigital(string valor)
        {
            foreach (char c in valor)
                if (AlfabetoCepDigital.IndexOf(c) < 0) return false;
            return true;
        }

        private static int ValorCaracterCepDigital(char c)
        {
            return AlfabetoCepDigital.IndexOf(c);
        }

        private static bool TryParseCoordenada(string valor, out double resultado)
        {
            resultado = 0d;
            if (string.IsNullOrWhiteSpace(valor)) return false;
            string normalizado = valor.Trim().Replace(',', '.');
            if (normalizado.EndsWith(".", StringComparison.Ordinal)) return false;
            return double.TryParse(normalizado, NumberStyles.Float, CultureInfo.InvariantCulture, out resultado);
        }

        private static double DiferencaLongitude(double longitude, double referencia)
        {
            double diferenca = longitude - referencia;
            while (diferenca < -180d) diferenca += 360d;
            while (diferenca >= 180d) diferenca -= 360d;
            return diferenca;
        }

        private static double NormalizarLongitude(double longitude)
        {
            while (longitude < -180d) longitude += 360d;
            while (longitude >= 180d) longitude -= 360d;
            return longitude;
        }

        public static string NormalizarCoordenada(string valor)
        {
            if (string.IsNullOrWhiteSpace(valor))
                return null;

            valor = valor.Trim();

            // tira qualquer separador de milhar e padroniza o decimal
            valor = valor.Replace(" ", string.Empty);

            // se vier "-23.670406" ou "-23,670406", sobra só um separador
            valor = valor.Replace('.', ',');

            // (opcional, mas recomendado) limita casas decimais - 8 casas ~ 1mm de precisão
            decimal numero;
            if (decimal.TryParse(valor,
                                 System.Globalization.NumberStyles.Float,
                                 new System.Globalization.CultureInfo("pt-BR"),
                                 out numero))
            {
                numero = Math.Round(numero, 8);
                return numero.ToString("0.########", new System.Globalization.CultureInfo("pt-BR"));
            }

            return valor;
        }
    }
}
