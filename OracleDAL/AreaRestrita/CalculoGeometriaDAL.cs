using Oracle.ManagedDataAccess.Client;
using PortalSiga.Model.AreaRestrita.Funcionalidades;
using PortalSiga.WebControls;
using System;
using System.Data;
using System.Globalization;

namespace PortalSiga.OracleDAL.AreaRestrita
{
    public class CalculoGeometriaDAL
    {
        

        // Cria o parâmetro de persistência do CEP no contrato do package BancoAlimentos.
        public static OracleParameter CriarParametroCepDigital(string valor)
        {
            return OracleDataAccess.CreateParameter(
                "P_DSC_CEP_DIGITAL", OracleDbType.Varchar2, 20, ParameterDirection.Input,
                CepDigital.NormalizarCepDigitalParaBanco(valor));
        }

        // Leitura do CEP salvo é compartilhada aqui; a operação de INSERT/UPDATE
        // continua no DAL específico porque pertence ao ciclo de vida do BancoAlimentos.
        public static string ObterCepDigital(string pCodigo)
        {
            try
            {
                int id;
                if (!int.TryParse(pCodigo, out id)) return string.Empty;
                OracleParameter[] parametros = new OracleParameter[] {
                    OracleDataAccess.CreateParameter("P_ID", OracleDbType.Int32, 20, ParameterDirection.Input, id),
                    OracleDataAccess.CreateParameter("P_ASO_BANCO_ALIMENTOS", OracleDbType.RefCursor, -1, ParameterDirection.Output, null)
                };
                DataTable dt = OracleDataAccess.ExecuteDataTable("GEOSIGA.PKG_ASO_BANCO_ALIMENTOS.SP_SELECT", parametros);
                if (dt != null && dt.Rows.Count > 0 && dt.Columns.Contains("DSC_CEP_DIGITAL"))
                    return (dt.Rows[0]["DSC_CEP_DIGITAL"] == DBNull.Value ? string.Empty : dt.Rows[0]["DSC_CEP_DIGITAL"].ToString().Trim());
            }
            catch
            {
                // A ausência do CEP salvo não impede derivá-lo das coordenadas.
            }
            return string.Empty;
        }

        // Versão textual da função que era mantida no DAL específico de BancoAlimentos.
        public string ObterEnderecoProximoTexto(string pLatitude, string pLongitude)
        {
            string lat, lon;
            if (!CepDigital.PrepararCoordenadasGeograficas(pLatitude, pLongitude, out lat, out lon))
                return string.Empty;

            try
            {
                OracleParameter[] parametros = new OracleParameter[] {
                    OracleDataAccess.CreateParameter("RETORNO", OracleDbType.Varchar2, 300, ParameterDirection.ReturnValue, null),
                    OracleDataAccess.CreateParameter("P_DSC_LATITUDE", OracleDbType.Varchar2, 50, ParameterDirection.Input, lat),
                    OracleDataAccess.CreateParameter("P_DSC_LONGITUDE", OracleDbType.Varchar2, 50, ParameterDirection.Input, lon)
                };
                object retorno = OracleDataAccess.ExecuteScalar("GEOSIGA.PKG_GEOCODIFICACAO_REVERSA.FN_ENDERECO_PROXIMO", parametros);
                if (retorno is Oracle.ManagedDataAccess.Types.OracleString)
                {
                    Oracle.ManagedDataAccess.Types.OracleString valor = (Oracle.ManagedDataAccess.Types.OracleString)retorno;
                    return valor.IsNull ? string.Empty : valor.Value;
                }
                if (retorno == null || retorno == DBNull.Value) return string.Empty;
                string texto = retorno.ToString();
                return string.Equals(texto.Trim(), "null", StringComparison.OrdinalIgnoreCase) ? string.Empty : texto;
            }
            catch
            {
                return string.Empty;
            }
        }

        // Detalhes da via próxima, usados para preencher os campos quando a tela
        // permite associar coordenadas ao endereço oficial mais próximo.
        public DataTable ObterEnderecoPorPonto(string pLatitude, string pLongitude)
        {
            string lat, lon;
            if (!CepDigital.PrepararCoordenadasGeograficas(pLatitude, pLongitude, out lat, out lon))
                return new DataTable();

            try
            {
                OracleParameter[] parametros = new OracleParameter[] {
                    OracleDataAccess.CreateParameter("P_DSC_LATITUDE", OracleDbType.Varchar2, 50, ParameterDirection.Input, lat),
                    OracleDataAccess.CreateParameter("P_DSC_LONGITUDE", OracleDbType.Varchar2, 50, ParameterDirection.Input, lon),
                    OracleDataAccess.CreateParameter("P_ENDERECO", OracleDbType.RefCursor, -1, ParameterDirection.Output, null)
                };
                DataTable dt = OracleDataAccess.ExecuteDataTable("GEOSIGA.PKG_GEOCODIFICACAO_REVERSA.SP_ENDERECO_PROXIMO_DETALHE", parametros);
                return dt ?? new DataTable();
            }
            catch
            {
                return new DataTable();
            }
        }

        public DataTable RetornaSetorFiscal(string latitude, string longitude)
        {
            OracleParameter[] parametros = new OracleParameter[] {
                 OracleDataAccess.CreateParameter("P_DSC_LAT_SIRGAS", OracleDbType.Varchar2, 50, ParameterDirection.Input, latitude)
                ,OracleDataAccess.CreateParameter("P_DSC_LON_SIRGAS", OracleDbType.Varchar2, 50, ParameterDirection.Input, longitude)
                ,OracleDataAccess.CreateParameter("P_CALCULO_GEOMETRIA", OracleDbType.RefCursor, -1, ParameterDirection.Output, null)};
            DataTable dt = OracleDataAccess.ExecuteDataTable("GEOSIGA.PKG_CALCULO_GEOMETRIA.SP_RETORN_SETOR_FISCAL", parametros);
            return dt;
        }        

        public EnderecoProximoResult ObterEnderecoProximo(string pLatitude, string pLongitude)
        {
            string lat, lon;
            if (!CepDigital.PrepararCoordenadasGeograficas(pLatitude, pLongitude, out lat, out lon))
                return null;

            EnderecoProximoResult resultado = new EnderecoProximoResult();
            try
            {
                pLatitude = lat;
                pLongitude = lon;
                OracleParameter[] parametros = new OracleParameter[] {
                OracleDataAccess.CreateParameter("P_DSC_LATITUDE", OracleDbType.Varchar2, 50, ParameterDirection.Input, CepDigital.NormalizarCoordenada(pLatitude)),
                OracleDataAccess.CreateParameter("P_DSC_LONGITUDE", OracleDbType.Varchar2, 50, ParameterDirection.Input, CepDigital.NormalizarCoordenada(pLongitude)),
                OracleDataAccess.CreateParameter("P_NOM_LOGRADOURO", OracleDbType.Varchar2, 100, ParameterDirection.Output, null),
                OracleDataAccess.CreateParameter("P_NUM_APROXIMADO", OracleDbType.Decimal, 10, ParameterDirection.Output, null),
                OracleDataAccess.CreateParameter("P_NOM_BAIRRO", OracleDbType.Varchar2, 100, ParameterDirection.Output, null),
                OracleDataAccess.CreateParameter("P_DST_METROS", OracleDbType.Decimal, 10, ParameterDirection.Output, null),
                OracleDataAccess.CreateParameter("P_COD_LOGRADOURO", OracleDbType.Decimal, 10, ParameterDirection.Output, null),
                OracleDataAccess.CreateParameter("P_COD_BAIRRO_OFICIAL", OracleDbType.Decimal, 10, ParameterDirection.Output, null),
                OracleDataAccess.CreateParameter("P_ENDERECO_FORMATADO", OracleDbType.Varchar2, 100, ParameterDirection.Output, null)

            };

                object retorno = OracleDataAccess.ExecuteScalar("GEOSIGA.PKG_GEOCODIFICACAO_REVERSA.SP_ENDERECO_PROXIMO", parametros);
                if (retorno != null && retorno != DBNull.Value)
                {
                    resultado.NomeLogradouro = parametros[2].Value != DBNull.Value ? parametros[2].Value.ToString() : null;
                    resultado.NumeroAproximado = parametros[3].Value != DBNull.Value ? Convert.ToDecimal(parametros[3].Value.ToString()) : (decimal?)null;
                    resultado.NomeBairro = parametros[4].Value != DBNull.Value ? parametros[4].Value.ToString() : null;
                    resultado.DistanciaMetros = parametros[5].Value != DBNull.Value ? Convert.ToDecimal(parametros[5].Value.ToString()) : (decimal?)null;
                    resultado.CodLogradouro = parametros[6].Value != DBNull.Value ? Convert.ToDecimal(parametros[6].Value.ToString()) : (decimal?)null;
                    resultado.CodBairroOficial = parametros[7].Value != DBNull.Value ? Convert.ToDecimal(parametros[7].Value.ToString()) : (decimal?)null;
                    resultado.EnderecoFormatado = parametros[8].Value != DBNull.Value ? parametros[8].Value.ToString() : null;
                }
            }
            catch (Exception ex)
            {
                // Log do erro se necessário
                resultado = null;
            }
            return resultado;
        }

        
        
    }
}