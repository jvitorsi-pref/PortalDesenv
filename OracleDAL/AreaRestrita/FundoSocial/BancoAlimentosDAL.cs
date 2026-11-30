using Oracle.ManagedDataAccess.Client;
using PortalSiga.Model.AreaRestrita.AssistenciaSocial;
using PortalSiga.Model.AreaRestrita.FundoSocial;
using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.Linq;
using System.Web;

namespace PortalSiga.OracleDAL.AreaRestrita.FundoSocial
{
    public class BancoAlimentosDAL
    {
        private static object NormalizarCoordenada(string valor)
        {
            if (string.IsNullOrWhiteSpace(valor))
                return DBNull.Value;

            string comPonto = valor.Trim().Replace(',', '.');

            if (comPonto.EndsWith("."))
                return DBNull.Value;

            if (!double.TryParse(comPonto, NumberStyles.AllowLeadingSign | NumberStyles.AllowDecimalPoint,
                                 CultureInfo.InvariantCulture, out _))
                return DBNull.Value;

            return comPonto.Replace('.', ',');
        }

        private static object ToInt32OrNull(string valor)
        {
            if (string.IsNullOrWhiteSpace(valor))
                return DBNull.Value;
            if (int.TryParse(valor.Trim(), out int resultado))
                return resultado;
            return DBNull.Value;
        }

        public BancoAlimentosInfo Selecionar(string pCodigo)
        {
            OracleParameter[] parametros = new OracleParameter[] {
                OracleDataAccess.CreateParameter("P_ID", OracleDbType.Int32,100, ParameterDirection.Input, Convert.ToInt32(pCodigo))
                ,OracleDataAccess.CreateParameter("P_ASO_BANCO_ALIMENTOS", OracleDbType.RefCursor, -1, ParameterDirection.Output, null)};
            DataTable dtInfo = OracleDataAccess.ExecuteDataTable("GEOSIGA.PKG_ASO_BANCO_ALIMENTOS.SP_SELECT", parametros);

            if (dtInfo.Rows.Count > 0)
            {
                DataRow drInfo = dtInfo.Rows[0];

                string tipoGeometria = null;
                string lat = drInfo.Table.Columns.Contains("DSC_LATITUDE") ? drInfo["DSC_LATITUDE"].ToString() : "";
                string lon = drInfo.Table.Columns.Contains("DSC_LONGITUDE") ? drInfo["DSC_LONGITUDE"].ToString() : "";
                string codLog = drInfo["COD_LOGRADOURO"].ToString();
                string numLog = drInfo["NUM_LOGRADOURO"].ToString();

                if (!string.IsNullOrWhiteSpace(lat) && !string.IsNullOrWhiteSpace(lon))
                    tipoGeometria = "LatLong";
                else if (!string.IsNullOrWhiteSpace(codLog) && !string.IsNullOrWhiteSpace(numLog))
                    tipoGeometria = "LogNum";

                return new BancoAlimentosInfo(drInfo["ID"].ToString()
                                            , drInfo["NOM_BANCO"].ToString()
                                            , drInfo["DSC_BANCO"].ToString()
                                            , drInfo["NOM_LOGRADOURO"].ToString()
                                            , drInfo["COD_LOGRADOURO"].ToString()
                                            , drInfo["NUM_LOGRADOURO"].ToString()
                                            , drInfo["COD_BAIRRO"].ToString()
                                            , drInfo["NUM_TELEFONE"].ToString()
                                            , drInfo["DSC_FUNCIONAMENTO"].ToString()
                                            , drInfo["IND_ATIVO"].ToString()
                                            , drInfo["DSC_CEP_DIGITAL"].ToString()
                                            , lat
                                            , lon
                                            , tipoGeometria);
            }
            else
            {
                return null;
            }
        }

        public void Incluir(BancoAlimentosInfo Info, string cepDigital = null)
        {
            OracleConnection conn = OracleDataAccess.GetOracleConnection();
            conn.Open();
            OracleTransaction trans = conn.BeginTransaction();

            try
            {
                OracleParameter[] parametros = new OracleParameter[] {
                 OracleDataAccess.CreateParameter("P_NOM_BANCO",         OracleDbType.Varchar2,200, ParameterDirection.Input, Info.NomBanco)
                ,OracleDataAccess.CreateParameter("P_DSC_BANCO",         OracleDbType.Varchar2,4000, ParameterDirection.Input, Info.DscBanco)
                ,OracleDataAccess.CreateParameter("P_COD_LOGRADOURO",    OracleDbType.Int32,   50, ParameterDirection.Input, ToInt32OrNull(Info.CodLog))
                ,OracleDataAccess.CreateParameter("P_NUM_LOGRADOURO",    OracleDbType.Int32,   50, ParameterDirection.Input, ToInt32OrNull(Info.NumLog))
                ,OracleDataAccess.CreateParameter("P_COD_BAIRRO",        OracleDbType.Int32,   50, ParameterDirection.Input, ToInt32OrNull(Info.CodBairro))
                ,OracleDataAccess.CreateParameter("P_NUM_TELEFONE",      OracleDbType.Varchar2,30, ParameterDirection.Input, Info.NumTelefone)
                ,OracleDataAccess.CreateParameter("P_DSC_FUNCIONAMENTO", OracleDbType.Varchar2,50, ParameterDirection.Input, Info.DscFuncionamento)
                ,OracleDataAccess.CreateParameter("P_TPO_GEOMETRIA",     OracleDbType.Varchar2, 150, ParameterDirection.Input, (Info.TpoGeometria == "LogNum" || Info.TpoGeometria == "LatLong") ? Info.TpoGeometria : (object)DBNull.Value)
                ,OracleDataAccess.CreateParameter("P_DSC_LATITUDE",      OracleDbType.Varchar2, 50, ParameterDirection.Input, NormalizarCoordenada(Info.DscLatitude))
                ,OracleDataAccess.CreateParameter("P_DSC_LONGITUDE",     OracleDbType.Varchar2, 50, ParameterDirection.Input, NormalizarCoordenada(Info.DscLongitude))
                ,OracleDataAccess.CreateParameter("P_DSC_CEP_DIGITAL",   OracleDbType.Varchar2, 20, ParameterDirection.Input, string.IsNullOrWhiteSpace(cepDigital) ? (object)DBNull.Value : cepDigital.Trim().ToUpperInvariant())};

                OracleDataAccess.ExecuteNonQuery("GEOSIGA.PKG_ASO_BANCO_ALIMENTOS.SP_INSERT", parametros, conn, trans);
                trans.Commit();
            }
            catch (Exception ex)
            {
                trans.Rollback();
                throw ex;
            }
            finally
            {
                conn.Close();
                conn.Dispose();
            }

        }
        public void Alterar(BancoAlimentosInfo Info, string cepDigital = null)
        {
            OracleConnection conn = OracleDataAccess.GetOracleConnection();
            conn.Open();
            OracleTransaction trans = conn.BeginTransaction();

            try
            {
                OracleParameter[] parametros = new OracleParameter[] {
                 OracleDataAccess.CreateParameter("P_ID",                OracleDbType.Int32,   50, ParameterDirection.Input, Convert.ToInt32(Info.ID))
                ,OracleDataAccess.CreateParameter("P_NOM_BANCO",         OracleDbType.Varchar2,200, ParameterDirection.Input, Info.NomBanco)
                ,OracleDataAccess.CreateParameter("P_DSC_BANCO",         OracleDbType.Varchar2,4000, ParameterDirection.Input, Info.DscBanco)
                ,OracleDataAccess.CreateParameter("P_COD_LOGRADOURO",    OracleDbType.Int32,   50, ParameterDirection.Input, ToInt32OrNull(Info.CodLog))
                ,OracleDataAccess.CreateParameter("P_NUM_LOGRADOURO",    OracleDbType.Int32,   50, ParameterDirection.Input, ToInt32OrNull(Info.NumLog))
                ,OracleDataAccess.CreateParameter("P_COD_BAIRRO",        OracleDbType.Int32,   50, ParameterDirection.Input, ToInt32OrNull(Info.CodBairro))
                ,OracleDataAccess.CreateParameter("P_NUM_TELEFONE",      OracleDbType.Varchar2,30, ParameterDirection.Input, Info.NumTelefone)
                ,OracleDataAccess.CreateParameter("P_DSC_FUNCIONAMENTO", OracleDbType.Varchar2,50, ParameterDirection.Input, Info.DscFuncionamento)
                ,OracleDataAccess.CreateParameter("P_IND_ATIVO",         OracleDbType.Varchar2,1, ParameterDirection.Input, Info.IndAtivo)
                ,OracleDataAccess.CreateParameter("P_TPO_GEOMETRIA",     OracleDbType.Varchar2, 150, ParameterDirection.Input, (Info.TpoGeometria == "LogNum" || Info.TpoGeometria == "LatLong") ? Info.TpoGeometria : (object)DBNull.Value)
                ,OracleDataAccess.CreateParameter("P_DSC_LATITUDE",      OracleDbType.Varchar2, 50, ParameterDirection.Input, NormalizarCoordenada(Info.DscLatitude))
                ,OracleDataAccess.CreateParameter("P_DSC_LONGITUDE",     OracleDbType.Varchar2, 50, ParameterDirection.Input, NormalizarCoordenada(Info.DscLongitude))
                ,OracleDataAccess.CreateParameter("P_DSC_CEP_DIGITAL",   OracleDbType.Varchar2, 20, ParameterDirection.Input, string.IsNullOrWhiteSpace(cepDigital) ? (object)DBNull.Value : cepDigital.Trim().ToUpperInvariant())};

                OracleDataAccess.ExecuteNonQuery("GEOSIGA.PKG_ASO_BANCO_ALIMENTOS.SP_UPDATE", parametros, conn, trans);
                trans.Commit();
            }
            catch (Exception ex)
            {
                trans.Rollback();
                throw ex;
            }
            finally
            {
                conn.Close();
                conn.Dispose();
            }
        }

        public string ObterCepDigital(string pCodigo)
        {
            try
            {
                int id;
                if (!int.TryParse(pCodigo, out id)) return string.Empty;
                DataTable dt = SelecionarImagens(pCodigo);
                if (dt.Rows.Count > 0 && dt.Columns.Contains("DSC_CEP_DIGITAL"))
                    return dt.Rows[0]["DSC_CEP_DIGITAL"].ToString().Trim();
            }
            catch { }
            return string.Empty;
        }

        public void Deletar(string pCodigo)
        {
            OracleConnection conn = OracleDataAccess.GetOracleConnection();
            conn.Open();
            OracleTransaction trans = conn.BeginTransaction();

            try
            {
                OracleParameter[] parametros = new OracleParameter[] {
                OracleDataAccess.CreateParameter("P_ID", OracleDbType.Int32, 500, ParameterDirection.Input, Convert.ToInt32(pCodigo))};
                OracleDataAccess.ExecuteNonQuery("GEOSIGA.PKG_ASO_BANCO_ALIMENTOS.SP_DELETE", parametros, conn, trans);
                trans.Commit();
            }
            catch (Exception ex)
            {
                trans.Rollback();
                throw ex;
            }
            finally
            {
                conn.Close();
                conn.Dispose();
            }
        }
        public DataTable Listar()
        {
            OracleParameter[] parametros = new OracleParameter[] {
            OracleDataAccess.CreateParameter("P_ASO_BANCO_ALIMENTOS", OracleDbType.RefCursor, -1, ParameterDirection.Output, null)};
            DataTable dt = OracleDataAccess.ExecuteDataTable("GEOSIGA.PKG_ASO_BANCO_ALIMENTOS.SP_LIST", parametros);
            return dt;
        }
        public DataTable Pesquisar(string pCodigo)
        {
            OracleParameter[] parametros = new OracleParameter[] {
            OracleDataAccess.CreateParameter("P_NOME", OracleDbType.Varchar2, 150, ParameterDirection.Input,(pCodigo))
            ,OracleDataAccess.CreateParameter("P_ASO_BANCO_ALIMENTOS", OracleDbType.RefCursor, -1, ParameterDirection.Output, null)};
            DataTable dt = OracleDataAccess.ExecuteDataTable("GEOSIGA.PKG_ASO_BANCO_ALIMENTOS.SP_SEARCH", parametros);

            return dt;
        }

        public DataTable SelecionarImagens(string pCodigo)
        {
            OracleParameter[] parametros = new OracleParameter[] {
            OracleDataAccess.CreateParameter("P_ID", OracleDbType.Int32, 20, ParameterDirection.Input, Convert.ToInt32(pCodigo))
            ,OracleDataAccess.CreateParameter("P_ASO_BANCO_ALIMENTOS", OracleDbType.RefCursor, -1, ParameterDirection.Output, null)};
            DataTable dt = OracleDataAccess.ExecuteDataTable("GEOSIGA.PKG_ASO_BANCO_ALIMENTOS.SP_SELECT", parametros);
            return dt;
        }

        private static bool CoordenadaNaRegiao(string pLatitude, string pLongitude)
        {
            double la, lo;
            NumberStyles ns = NumberStyles.AllowLeadingSign | NumberStyles.AllowDecimalPoint;
            if (!double.TryParse((pLatitude ?? "").Trim().Replace(',', '.'), ns, CultureInfo.InvariantCulture, out la)) return false;
            if (!double.TryParse((pLongitude ?? "").Trim().Replace(',', '.'), ns, CultureInfo.InvariantCulture, out lo)) return false;
            return la >= -24.1 && la <= -23.3 && lo >= -46.9 && lo <= -46.2;
        }

        public string ObterEnderecoProximo(string pLatitude, string pLongitude)
        {
            string resultado = string.Empty;
            try
            {
                if (string.IsNullOrWhiteSpace(pLatitude) || string.IsNullOrWhiteSpace(pLongitude))
                    return resultado;

                string lat = pLatitude.Trim().Replace('.', ',');
                string lon = pLongitude.Trim().Replace('.', ',');
                if (lat.EndsWith(",") || lon.EndsWith(",")) return resultado;
                if (!CoordenadaNaRegiao(lat, lon)) return resultado;

                OracleParameter[] parametros = new OracleParameter[] {
                OracleDataAccess.CreateParameter("RETORNO", OracleDbType.Varchar2, 300, ParameterDirection.ReturnValue, null),
                OracleDataAccess.CreateParameter("P_DSC_LATITUDE", OracleDbType.Varchar2, 50, ParameterDirection.Input, lat),
                OracleDataAccess.CreateParameter("P_DSC_LONGITUDE", OracleDbType.Varchar2, 50, ParameterDirection.Input, lon)};
                object retorno = OracleDataAccess.ExecuteScalar("GEOSIGA.PKG_GEOCODIFICACAO_REVERSA.FN_ENDERECO_PROXIMO", parametros);
                if (retorno is Oracle.ManagedDataAccess.Types.OracleString)
                {
                    Oracle.ManagedDataAccess.Types.OracleString os = (Oracle.ManagedDataAccess.Types.OracleString)retorno;
                    if (!os.IsNull) resultado = os.Value;
                }
                else if (retorno != null && retorno != DBNull.Value)
                {
                    resultado = retorno.ToString();
                }
                if (string.Equals(resultado.Trim(), "null", StringComparison.OrdinalIgnoreCase))
                    resultado = string.Empty;
            }
            catch
            {
                resultado = string.Empty;
            }
            return resultado;
        }

        public DataTable ObterEnderecoPorPonto(string pLatitude, string pLongitude)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(pLatitude) || string.IsNullOrWhiteSpace(pLongitude))
                    return new DataTable();

                string lat = pLatitude.Trim().Replace('.', ',');
                string lon = pLongitude.Trim().Replace('.', ',');
                if (lat.EndsWith(",") || lon.EndsWith(",")) return new DataTable();
                if (!CoordenadaNaRegiao(lat, lon)) return new DataTable();

                OracleParameter[] parametros = new OracleParameter[] {
                OracleDataAccess.CreateParameter("P_DSC_LATITUDE",  OracleDbType.Varchar2, 50, ParameterDirection.Input, lat)
                ,OracleDataAccess.CreateParameter("P_DSC_LONGITUDE", OracleDbType.Varchar2, 50, ParameterDirection.Input, lon)
                ,OracleDataAccess.CreateParameter("P_ENDERECO",      OracleDbType.RefCursor, -1, ParameterDirection.Output, null)};
                return OracleDataAccess.ExecuteDataTable("GEOSIGA.PKG_GEOCODIFICACAO_REVERSA.SP_ENDERECO_PROXIMO_DETALHE", parametros);
            }
            catch
            {
                return new DataTable();
            }
        }
    }
}