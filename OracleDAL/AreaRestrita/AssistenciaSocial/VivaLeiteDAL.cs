using System;
using Oracle.ManagedDataAccess.Client;
using Oracle.ManagedDataAccess.Types;
using PortalSiga.Model.AreaRestrita.AssistenciaSocial;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Globalization;

namespace PortalSiga.OracleDAL.AreaRestrita.AssistenciaSocial
{
    public class VivaLeiteDAL
    {
        private static object NormalizarCoordenada(string valor)
        {
            if (string.IsNullOrWhiteSpace(valor))
                return DBNull.Value;

            string limpo = valor.Trim();
            if (limpo == "-23," || limpo == "-46," || limpo.EndsWith(","))
                return DBNull.Value;

            string comPonto = limpo.Replace(',', '.');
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

        public VivaLeiteInfo Selecionar(string pCodigo)
        {
            OracleParameter[] parametros = new OracleParameter[]
            {
                OracleDataAccess.CreateParameter("P_ID", OracleDbType.Int32, 20, ParameterDirection.Input, Convert.ToInt32(pCodigo))
               ,OracleDataAccess.CreateParameter("P_ASO_VIVA_LEITE", OracleDbType.RefCursor, -1, ParameterDirection.Output, null)
            };
            DataTable dt = OracleDataAccess.ExecuteDataTable("GEOSIGA.PKG_ASO_VIVA_LEITE.SP_SELECT", parametros);

            if (dt.Rows.Count > 0)
            {
                DataRow dr = dt.Rows[0];
                return new VivaLeiteInfo( dr["ID"].ToString()
                                        , dr["NOM_ENTIDADE"].ToString()
                                        , dr["NOM_RESPONSAVEL"].ToString()
                                        , dr["IND_COMSEA"].ToString()
                                        , dr["NUM_TELEFONE"].ToString()
                                        , dr["TOTAL_BENEFICIARIO"].ToString()
                                        , dr["COD_LOGRADOURO"].ToString()
                                        , dr.Table.Columns.Contains("NOM_LOGRADOURO") ? dr["NOM_LOGRADOURO"].ToString() : ""
                                        , dr["NUM_LOGRADOURO"].ToString()
                                        , dr["COD_BAIRRO"].ToString()
                                        , dr["DSC_LATITUDE"].ToString()
                                        , dr["DSC_LONGITUDE"].ToString()
                                        , dr.Table.Columns.Contains("TPO_GEOMETRIA") ? dr["TPO_GEOMETRIA"].ToString() : "");
            }
            else
            {
                return null;
            }
        }
        public void Incluir(VivaLeiteInfo Info, string cepDigital)
        {
            OracleConnection conn = OracleDataAccess.GetOracleConnection();
            conn.Open();
            OracleTransaction trans = conn.BeginTransaction();
            try
            {
                object lat = NormalizarCoordenada(Info.Latitude);
                object lon = NormalizarCoordenada(Info.Longitude);

                OracleParameter[] parametros = new OracleParameter[]
                {
                    OracleDataAccess.CreateParameter("P_NOM_ENTIDADE", OracleDbType.Varchar2, 254, ParameterDirection.Input, Info.NomEntidade)
                   ,OracleDataAccess.CreateParameter("P_NOM_RESPONSAVEL", OracleDbType.Varchar2, 254, ParameterDirection.Input, Info.NomResponsavel)
                   ,OracleDataAccess.CreateParameter("P_IND_COMSEA", OracleDbType.Varchar2, 2, ParameterDirection.Input, Info.IndComsea)
                   ,OracleDataAccess.CreateParameter("P_NUM_TELEFONE", OracleDbType.Varchar2, 50, ParameterDirection.Input, Info.NumTelefone)
                   ,OracleDataAccess.CreateParameter("P_TOTAL_BENEFICIARIO", OracleDbType.Int32, 20, ParameterDirection.Input, ToInt32OrNull(Info.TotalBeneficiario))
                   ,OracleDataAccess.CreateParameter("P_COD_LOGRADOURO", OracleDbType.Int32, 20, ParameterDirection.Input, ToInt32OrNull(Info.CodLogradouro))
                   ,OracleDataAccess.CreateParameter("P_NUM_LOGRADOURO", OracleDbType.Int32, 20, ParameterDirection.Input, ToInt32OrNull(Info.NumLogradouro))
                   ,OracleDataAccess.CreateParameter("P_COD_BAIRRO", OracleDbType.Int32, 20, ParameterDirection.Input, ToInt32OrNull(Info.CodBairro))
                   ,OracleDataAccess.CreateParameter("P_DSC_LATITUDE", OracleDbType.Varchar2, 50, ParameterDirection.Input, lat)
                   ,OracleDataAccess.CreateParameter("P_DSC_LONGITUDE",  OracleDbType.Varchar2, 50, ParameterDirection.Input, lon)
                   ,OracleDataAccess.CreateParameter("P_DSC_CEP_DIGITAL", OracleDbType.Varchar2, 20, ParameterDirection.Input, string.IsNullOrEmpty(cepDigital) ? (object)DBNull.Value : cepDigital)
                };
                OracleDataAccess.ExecuteNonQuery("GEOSIGA.PKG_ASO_VIVA_LEITE.SP_INSERT", parametros, conn, trans);
                trans.Commit();
            }
            catch(Exception ex)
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
        public void Alterar(VivaLeiteInfo Info, string cepDigital)
        {
            OracleConnection conn = OracleDataAccess.GetOracleConnection();
            conn.Open();
            OracleTransaction trans = conn.BeginTransaction();
            try
            {
                object lat = NormalizarCoordenada(Info.Latitude);
                object lon = NormalizarCoordenada(Info.Longitude);

                OracleParameter[] parametros = new OracleParameter[]
                {
                    OracleDataAccess.CreateParameter("P_ID", OracleDbType.Int32, 20, ParameterDirection.Input, Convert.ToInt32(Info.Id))
                   ,OracleDataAccess.CreateParameter("P_NOM_ENTIDADE", OracleDbType.Varchar2, 254, ParameterDirection.Input, Info.NomEntidade)
                   ,OracleDataAccess.CreateParameter("P_NOM_RESPONSAVEL", OracleDbType.Varchar2, 254, ParameterDirection.Input, Info.NomResponsavel)
                   ,OracleDataAccess.CreateParameter("P_IND_COMSEA", OracleDbType.Varchar2, 2, ParameterDirection.Input, Info.IndComsea)
                   ,OracleDataAccess.CreateParameter("P_NUM_TELEFONE", OracleDbType.Varchar2, 50, ParameterDirection.Input, Info.NumTelefone)
                   ,OracleDataAccess.CreateParameter("P_TOTAL_BENEFICIARIO", OracleDbType.Int32, 20, ParameterDirection.Input, ToInt32OrNull(Info.TotalBeneficiario))
                   ,OracleDataAccess.CreateParameter("P_COD_LOGRADOURO", OracleDbType.Int32, 20, ParameterDirection.Input, ToInt32OrNull(Info.CodLogradouro))
                   ,OracleDataAccess.CreateParameter("P_NUM_LOGRADOURO", OracleDbType.Int32, 20, ParameterDirection.Input, ToInt32OrNull(Info.NumLogradouro))
                   ,OracleDataAccess.CreateParameter("P_COD_BAIRRO", OracleDbType.Int32, 20, ParameterDirection.Input, ToInt32OrNull(Info.CodBairro))
                   ,OracleDataAccess.CreateParameter("P_DSC_LATITUDE", OracleDbType.Varchar2, 50, ParameterDirection.Input, lat)
                   ,OracleDataAccess.CreateParameter("P_DSC_LONGITUDE",  OracleDbType.Varchar2, 50, ParameterDirection.Input, lon)
                   ,OracleDataAccess.CreateParameter("P_DSC_CEP_DIGITAL", OracleDbType.Varchar2, 20, ParameterDirection.Input, string.IsNullOrEmpty(cepDigital) ? (object)DBNull.Value : cepDigital)
                };
                OracleDataAccess.ExecuteNonQuery("GEOSIGA.PKG_ASO_VIVA_LEITE.SP_UPDATE", parametros, conn, trans);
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
            OracleParameter[] parametros = new OracleParameter[]
            {
                OracleDataAccess.CreateParameter("P_ASO_VIVA_LEITE", OracleDbType.RefCursor, -1, ParameterDirection.Output, null)
            };
            DataTable dt = OracleDataAccess.ExecuteDataTable("GEOSIGA.PKG_ASO_VIVA_LEITE.SP_LIST", parametros);
            return dt;
        }
        public void Deletar(string pCodigo)
        {
            OracleConnection conn = OracleDataAccess.GetOracleConnection();
            conn.Open();
            OracleTransaction trans = conn.BeginTransaction();

            try
            {
                OracleParameter[] parametros = new  OracleParameter[]
                {
                    OracleDataAccess.CreateParameter("P_ID", OracleDbType.Int32, 500, ParameterDirection.Input, Convert.ToInt32(pCodigo))
                };
                OracleDataAccess.ExecuteNonQuery("GEOSIGA.PKG_ASO_VIVA_LEITE.SP_DELETE", parametros, conn, trans);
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
                OracleParameter[] parametros = new OracleParameter[] {
                OracleDataAccess.CreateParameter("P_ID", OracleDbType.Int32, 20, ParameterDirection.Input, Convert.ToInt32(pCodigo))
               ,OracleDataAccess.CreateParameter("P_ASO_VIVA_LEITE", OracleDbType.RefCursor, -1, ParameterDirection.Output, null)};
                DataTable dt = OracleDataAccess.ExecuteDataTable("GEOSIGA.PKG_ASO_VIVA_LEITE.SP_SELECT", parametros);
                if (dt.Rows.Count > 0 && dt.Columns.Contains("DSC_CEP_DIGITAL"))
                    return dt.Rows[0]["DSC_CEP_DIGITAL"].ToString().Trim();
            }
            catch { }
            return string.Empty;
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