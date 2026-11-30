using Oracle.ManagedDataAccess.Client;
using PortalSiga.Model.AreaRestrita.Tecnologia;
using PortalSiga.OracleDAL;
using System;
using System.Data;

using System.Collections.Generic;

namespace PortalSiga.OracleDAL.AreaRestrita.Tecnologia
{
    public class WifiLivreDAL
    {
        public static int ToIntSafe(object valor)
        {
            if (valor == null) return 0;

            int result;
            return int.TryParse(valor.ToString(), out result) ? result : 0;
        }

        public static float ToFloatSafe(object valor)
        {
            if (valor == null) return 0;

            float result;
            return float.TryParse(valor.ToString(), out result) ? result : 0;
        }

        public static DateTime? ToDateSafe(object valor)
        {
            if (valor == null) return null;

            DateTime result;
            return DateTime.TryParse(valor.ToString(), out result) ? result : (DateTime?)null;
        }
        public WifiLivreInfo Selecionar(string pCodigo)
        {
            OracleParameter[] parametros = new OracleParameter[] {
            OracleDataAccess.CreateParameter("P_ID", OracleDbType.Int32,100, ParameterDirection.Input, Convert.ToInt32(pCodigo))
            ,OracleDataAccess.CreateParameter("P_TEC_WIFI_LIVRE", OracleDbType.RefCursor, -1, ParameterDirection.Output, null)};
            DataTable dtInfo = OracleDataAccess.ExecuteDataTable("GEOSIGA.PKG_TEC_WIFI_LIVRE.SP_SELECT", parametros);

            if (dtInfo.Rows.Count > 0)
            {
                DataRow drInfo = dtInfo.Rows[0];
                return new WifiLivreInfo(drInfo["ID"].ToString()
                                        , drInfo["NOM_LOCAL"].ToString()
                                        , drInfo["TPO_LOCAL"].ToString()
                                        , drInfo["NRO_QUANTIDADE"].ToString()
                                        , drInfo["DSC_APELIDO_NOC_WCS"].ToString()
                                        , drInfo["DSC_STATUS"].ToString()
                                        , drInfo["DTA_OPERACAO"].ToString()
                                        , drInfo["DSC_QUADRO_ELETRICO"].ToString()
                                        , drInfo["DSC_WIFI_CH"].ToString()
                                        , drInfo["DSC_POSTE"].ToString()
                                        , drInfo["NUM_PONTOS"].ToString()
                                        , drInfo["NUM_TOTENS_ATUAL"].ToString()
                                        , drInfo["NUM_TOTENS_NOVOS"].ToString()
                                        , drInfo["DSC_TOTEN_INSTALADO"].ToString()
                                        , drInfo["DSC_INFO_COMPLEM"].ToString()
                                        , drInfo["COD_LOGRADOURO"].ToString()
                                        , drInfo["NUM_LOGRADOURO"].ToString()
                                        , drInfo["COD_BAIRRO"].ToString()
                                        , drInfo["DSC_LATITUDE"].ToString()
                                        , drInfo["DSC_LONGITUDE"].ToString()
                                        , drInfo["IND_ONLINE"].ToString()
                                        , drInfo["NUM_RAIO"].ToString()
                                        , drInfo["NOM_LOGRADOURO"].ToString()
                                        , drInfo["NUM_MBPS"].ToString()
                                        , drInfo["NUM_SUBDISTRITO"].ToString()
                                        , null);
            }
            else
            {
                return null;
            }
        }
        public void Incluir(WifiLivreInfo Info)
        {
            OracleConnection conn = OracleDataAccess.GetOracleConnection();
            conn.Open();
            OracleTransaction trans = conn.BeginTransaction();

            try
            {
                var parametros = new List<OracleParameter>();

                parametros.Add(OracleDataAccess.CreateParameter("P_NOM_LOCAL", OracleDbType.Varchar2, 1000, ParameterDirection.Input, Info.NomLocal));

                parametros.Add(OracleDataAccess.CreateParameter("P_TPO_LOCAL", OracleDbType.Varchar2, 4000, ParameterDirection.Input, Info.TpoLocal));

                parametros.Add(OracleDataAccess.CreateParameter("P_NRO_QUANTIDADE", OracleDbType.Int32, 50, ParameterDirection.Input, ToIntSafe(Info.NroQuantidade)));

                parametros.Add(OracleDataAccess.CreateParameter("P_DSC_APELIDO_NOC_WCS", OracleDbType.Varchar2, 1000, ParameterDirection.Input, Info.DscApelidoNocWcs));

                parametros.Add(OracleDataAccess.CreateParameter("P_DSC_STATUS", OracleDbType.Varchar2, 1000, ParameterDirection.Input, Info.DscStatus));

                parametros.Add(OracleDataAccess.CreateParameter("P_DTA_OPERACAO", OracleDbType.Date, 50, ParameterDirection.Input, ToDateSafe(Info.DtaOperacao) ?? (object)DBNull.Value));

                parametros.Add(OracleDataAccess.CreateParameter("P_DSC_QUADRO_ELETRICO", OracleDbType.Varchar2, 1000, ParameterDirection.Input, Info.DscQuadroEletrico));

                parametros.Add(OracleDataAccess.CreateParameter("P_DSC_WIFI_CH", OracleDbType.Varchar2, 1000, ParameterDirection.Input, Info.DscWifiCh));

                parametros.Add(OracleDataAccess.CreateParameter("P_DSC_POSTE", OracleDbType.Varchar2, 1000, ParameterDirection.Input, Info.DscPoste));

                parametros.Add(OracleDataAccess.CreateParameter("P_NUM_PONTOS", OracleDbType.Int32, 50, ParameterDirection.Input, ToIntSafe(Info.NumPontos)));

                parametros.Add(OracleDataAccess.CreateParameter("P_NUM_TOTENS_ATUAL", OracleDbType.Int32, 50, ParameterDirection.Input, ToIntSafe(Info.NumTotensAtual)));

                parametros.Add(OracleDataAccess.CreateParameter("P_NUM_TOTENS_NOVOS", OracleDbType.Int32, 50, ParameterDirection.Input, ToIntSafe(Info.NumTotensNovo)));

                parametros.Add(OracleDataAccess.CreateParameter("P_DSC_TOTEN_INSTALADO", OracleDbType.Varchar2, 1000, ParameterDirection.Input, Info.DscTotensInstalado));

                parametros.Add(OracleDataAccess.CreateParameter("P_DSC_INFO_COMPLEM", OracleDbType.Varchar2, 4000, ParameterDirection.Input, Info.DscInfoComplem));

                parametros.Add(OracleDataAccess.CreateParameter("P_COD_LOGRADOURO", OracleDbType.Int32, 50, ParameterDirection.Input,
                    string.IsNullOrEmpty(Info.CodLog) ? (object)DBNull.Value : ToIntSafe(Info.CodLog)));

                parametros.Add(OracleDataAccess.CreateParameter("P_NUM_LOGRADOURO", OracleDbType.Int32, 50, ParameterDirection.Input,
                    string.IsNullOrEmpty(Info.NumLogradouro) ? (object)DBNull.Value : ToIntSafe(Info.NumLogradouro)));

                parametros.Add(OracleDataAccess.CreateParameter("P_COD_BAIRRO", OracleDbType.Int32, 50, ParameterDirection.Input,
                    string.IsNullOrEmpty(Info.CodBairro) ? (object)DBNull.Value : ToIntSafe(Info.CodBairro)));

                parametros.Add(OracleDataAccess.CreateParameter("P_DSC_LATITUDE", OracleDbType.Varchar2, 1000, ParameterDirection.Input, Info.DscLatitude));

                parametros.Add(OracleDataAccess.CreateParameter("P_DSC_LONGITUDE", OracleDbType.Varchar2, 1000, ParameterDirection.Input, Info.DscLongitude));

                parametros.Add(OracleDataAccess.CreateParameter("P_IND_ONLINE", OracleDbType.Varchar2, 1, ParameterDirection.Input, Info.IndOnline));

                parametros.Add(OracleDataAccess.CreateParameter("P_NUM_RAIO", OracleDbType.BinaryFloat, 50, ParameterDirection.Input, ToFloatSafe(Info.NumRaio)));

                parametros.Add(OracleDataAccess.CreateParameter("P_NUM_MBPS", OracleDbType.BinaryFloat, 50, ParameterDirection.Input, ToFloatSafe(Info.Mbps)));

                parametros.Add(OracleDataAccess.CreateParameter("P_NUM_SUBDISTRITO", OracleDbType.Int32, 50, ParameterDirection.Input, ToIntSafe(Info.NumSubdistrito)));

                parametros.Add(OracleDataAccess.CreateParameter("P_TPO_GEOMETRIA", OracleDbType.Varchar2, 150, ParameterDirection.Input, Info.TpoGeometria));

                OracleDataAccess.ExecuteNonQuery(
                    "GEOSIGA.PKG_TEC_WIFI_LIVRE.SP_INSERT",
                    parametros.ToArray(),
                    conn,
                    trans
                );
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
        public void Alterar(WifiLivreInfo Info)
        {
            OracleConnection conn = OracleDataAccess.GetOracleConnection();
            conn.Open();
            OracleTransaction trans = conn.BeginTransaction();

            try
            {
                OracleParameter[] parametros = new OracleParameter[] {
                      OracleDataAccess.CreateParameter("P_ID", OracleDbType.Int32, 50, ParameterDirection.Input,
                            string.IsNullOrEmpty(Info.ID) ? (object)DBNull.Value : Convert.ToInt32(Info.ID))

                    , OracleDataAccess.CreateParameter("P_NOM_LOCAL", OracleDbType.Varchar2, 1000, ParameterDirection.Input,
                            Info.NomLocal)

                    , OracleDataAccess.CreateParameter("P_TPO_LOCAL", OracleDbType.Varchar2, 4000, ParameterDirection.Input,
                            Info.TpoLocal)

                    , OracleDataAccess.CreateParameter("P_NRO_QUANTIDADE", OracleDbType.Int32, 50, ParameterDirection.Input,
                            string.IsNullOrEmpty(Info.NroQuantidade) ? (object)DBNull.Value : Convert.ToInt32(Info.NroQuantidade))

                    , OracleDataAccess.CreateParameter("P_DSC_APELIDO_NOC_WCS", OracleDbType.Varchar2, 1000, ParameterDirection.Input,
                            Info.DscApelidoNocWcs)

                    , OracleDataAccess.CreateParameter("P_DSC_STATUS", OracleDbType.Varchar2, 1000, ParameterDirection.Input,
                            Info.DscStatus)

                    , OracleDataAccess.CreateParameter("P_DTA_OPERACAO", OracleDbType.Date, 50, ParameterDirection.Input,
                            string.IsNullOrEmpty(Info.DtaOperacao) ? (object)DBNull.Value : Convert.ToDateTime(Info.DtaOperacao))

                    , OracleDataAccess.CreateParameter("P_DSC_QUADRO_ELETRICO", OracleDbType.Varchar2, 1000, ParameterDirection.Input,
                            Info.DscQuadroEletrico)

                    , OracleDataAccess.CreateParameter("P_DSC_WIFI_CH", OracleDbType.Varchar2, 1000, ParameterDirection.Input,
                            Info.DscWifiCh)

                    , OracleDataAccess.CreateParameter("P_DSC_POSTE", OracleDbType.Varchar2, 1000, ParameterDirection.Input,
                            Info.DscPoste)

                    , OracleDataAccess.CreateParameter("P_NUM_PONTOS", OracleDbType.Int32, 50, ParameterDirection.Input,
                            string.IsNullOrEmpty(Info.NumPontos) ? (object)DBNull.Value : Convert.ToInt32(Info.NumPontos))

                    , OracleDataAccess.CreateParameter("P_NUM_TOTENS_ATUAL", OracleDbType.Int32, 50, ParameterDirection.Input,
                            string.IsNullOrEmpty(Info.NumTotensAtual) ? (object)DBNull.Value : Convert.ToInt32(Info.NumTotensAtual))

                    , OracleDataAccess.CreateParameter("P_NUM_TOTENS_NOVOS", OracleDbType.Int32, 50, ParameterDirection.Input,
                            string.IsNullOrEmpty(Info.NumTotensNovo) ? (object)DBNull.Value : Convert.ToInt32(Info.NumTotensNovo))

                    , OracleDataAccess.CreateParameter("P_DSC_TOTEN_INSTALADO", OracleDbType.Varchar2, 1000, ParameterDirection.Input,
                            Info.DscTotensInstalado)

                    , OracleDataAccess.CreateParameter("P_DSC_INFO_COMPLEM", OracleDbType.Varchar2, 4000, ParameterDirection.Input,
                            Info.DscInfoComplem)

                    , OracleDataAccess.CreateParameter("P_COD_LOGRADOURO", OracleDbType.Int32, 50, ParameterDirection.Input,
                            string.IsNullOrEmpty(Info.CodLog) ? (object)DBNull.Value : Convert.ToInt32(Info.CodLog))

                    , OracleDataAccess.CreateParameter("P_NUM_LOGRADOURO", OracleDbType.Int32, 50, ParameterDirection.Input,
                            string.IsNullOrEmpty(Info.NumLogradouro) ? (object)DBNull.Value : Convert.ToInt32(Info.NumLogradouro))

                    , OracleDataAccess.CreateParameter("P_COD_BAIRRO", OracleDbType.Int32, 50, ParameterDirection.Input,
                            string.IsNullOrEmpty(Info.CodBairro) ? (object)DBNull.Value : Convert.ToInt32(Info.CodBairro))

                    , OracleDataAccess.CreateParameter("P_DSC_LATITUDE", OracleDbType.Varchar2, 1000, ParameterDirection.Input,
                            Info.DscLatitude)

                    , OracleDataAccess.CreateParameter("P_DSC_LONGITUDE", OracleDbType.Varchar2, 1000, ParameterDirection.Input,
                            Info.DscLongitude)

                    , OracleDataAccess.CreateParameter("P_IND_ONLINE", OracleDbType.Varchar2, 1, ParameterDirection.Input,
                            Info.IndOnline)

                    , OracleDataAccess.CreateParameter("P_NUM_RAIO", OracleDbType.BinaryFloat, 50, ParameterDirection.Input,
                            string.IsNullOrEmpty(Info.NumRaio) ? (object)DBNull.Value : Convert.ToSingle(Info.NumRaio))

                    , OracleDataAccess.CreateParameter("P_NUM_MBPS", OracleDbType.BinaryFloat, 50, ParameterDirection.Input,
                            string.IsNullOrEmpty(Info.Mbps) ? (object)DBNull.Value : Convert.ToSingle(Info.Mbps))

                    , OracleDataAccess.CreateParameter("P_NUM_SUBDISTRITO", OracleDbType.Int32, 50, ParameterDirection.Input,
                            string.IsNullOrEmpty(Info.NumSubdistrito) ? (object)DBNull.Value : Convert.ToInt32(Info.NumSubdistrito))

                    , OracleDataAccess.CreateParameter("P_TPO_GEOMETRIA", OracleDbType.Varchar2, 150, ParameterDirection.Input,
                            Info.TpoGeometria)
                };
                OracleDataAccess.ExecuteNonQuery("GEOSIGA.PKG_TEC_WIFI_LIVRE.SP_UPDATE", parametros, conn, trans);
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
        public void Deletar(string pCodigo)
        {
            OracleConnection conn = OracleDataAccess.GetOracleConnection();
            conn.Open();
            OracleTransaction trans = conn.BeginTransaction();

            try
            {
                OracleParameter[] parametros = new OracleParameter[] {
                OracleDataAccess.CreateParameter("P_ID", OracleDbType.Int32, 500, ParameterDirection.Input, Convert.ToInt32(pCodigo))};
                OracleDataAccess.ExecuteNonQuery("GEOSIGA.PKG_TEC_WIFI_LIVRE.SP_DELETE", parametros, conn, trans);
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
            OracleDataAccess.CreateParameter("P_TEC_WIFI_LIVRE", OracleDbType.RefCursor, -1, ParameterDirection.Output, null)};
            DataTable dt = OracleDataAccess.ExecuteDataTable("GEOSIGA.PKG_TEC_WIFI_LIVRE.SP_LIST", parametros);
            return dt;
        }
    }
}