using Oracle.ManagedDataAccess.Client;
using PortalSiga.Model.AreaRestrita.Seguranca;
using PortalSiga.OracleDAL;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;

namespace PortalSiga.OracleDAL.AreaRestrita.Seguranca
{
    public class HidranteDAL
    {
        public HidranteInfo Selecionar(string pCodigo)
        {
            OracleParameter[] parametros = new OracleParameter[]
            {
                OracleDataAccess.CreateParameter("P_ID", OracleDbType.Int32, 20, ParameterDirection.Input, Convert.ToInt32(pCodigo))
                ,OracleDataAccess.CreateParameter("P_SEG_BOMBEIRO_HIDRANTE", OracleDbType.RefCursor, -1, ParameterDirection.Output, null)
            };
            DataTable dt = OracleDataAccess.ExecuteDataTable("GEOSIGA.PKG_SEG_BOMBEIRO_HIDRANTE.SP_SELECT", parametros);

            if (dt.Rows.Count > 0)
            {
                DataRow dr = dt.Rows[0];
                return new HidranteInfo(dr["ID"].ToString()
                                        , dr["DSC_FORMULARIO"].ToString()
                                        , dr["ID_TIPO"].ToString()
                                        , dr["NOM_LOGRADOURO"].ToString()
                                        , dr["ID_ESTACAO"].ToString()
                                        , dr["DSC_HISTORICO"].ToString()
                                        , dr["COD_LOGRADOURO"].ToString()
                                        , dr["NUM_LOGRADOURO"].ToString()
                                        , dr["DSC_LATITUDE"].ToString()
                                        , dr["DSC_LONGITUDE"].ToString()
                                        , null);
            }
            else
            {
                return null;
            }
        }
        public void Incluir(HidranteInfo Info)
        {
            OracleConnection conn = OracleDataAccess.GetOracleConnection();
            conn.Open();
            OracleTransaction trans = conn.BeginTransaction();

            try
            {
                OracleParameter[] parametros = new OracleParameter[]
                {
                    OracleDataAccess.CreateParameter("P_DSC_FORMULARIO", OracleDbType.Varchar2, 254, ParameterDirection.Input, Info.DscFormulario)
                    , OracleDataAccess.CreateParameter("P_ID_TIPO", OracleDbType.Int32, 20, ParameterDirection.Input,  Convert.ToInt32(Info.IdTipo))
                    , OracleDataAccess.CreateParameter("P_ID_ESTACAO", OracleDbType.Int32, 20, ParameterDirection.Input,  Convert.ToInt32(Info.IdEstacao))
                    , OracleDataAccess.CreateParameter("P_DSC_HISTORICO", OracleDbType.Varchar2, 254, ParameterDirection.Input, Info.DscHistorico)
                    , OracleDataAccess.CreateParameter("P_COD_LOGRADOURO", OracleDbType.Int32, 20, ParameterDirection.Input, Convert.ToInt32(Info.CodLogradouro))
                    , OracleDataAccess.CreateParameter("P_NUM_LOGRADOURO", OracleDbType.Int32, 20, ParameterDirection.Input, Convert.ToInt32(Info.NumLogradouro))
                    , OracleDataAccess.CreateParameter("P_DSC_LATITUDE", OracleDbType.Varchar2, 50, ParameterDirection.Input, Info.DscLatitude)
                    , OracleDataAccess.CreateParameter("P_DSC_LONGITUDE", OracleDbType.Varchar2, 50, ParameterDirection.Input, Info.DscLongitude)
                    , OracleDataAccess.CreateParameter("P_TPO_GEOMETRIA", OracleDbType.Varchar2, 50, ParameterDirection.Input, Info.TpoGeometria)
                };
                OracleDataAccess.ExecuteNonQuery("GEOSIGA.PKG_SEG_BOMBEIRO_HIDRANTE.SP_INSERT", parametros, conn, trans);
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
        public void Alterar(HidranteInfo Info)
        {
            OracleConnection conn = OracleDataAccess.GetOracleConnection();
            conn.Open();
            OracleTransaction trans = conn.BeginTransaction();

            try
            {
                OracleParameter[] parametros = new OracleParameter[]
                {
                    OracleDataAccess.CreateParameter("P_ID", OracleDbType.Int32, 20, ParameterDirection.Input, Convert.ToInt32(Info.Id))
                    , OracleDataAccess.CreateParameter("P_DSC_FORMULARIO", OracleDbType.Varchar2, 254, ParameterDirection.Input, Info.DscFormulario)
                    , OracleDataAccess.CreateParameter("P_ID_TIPO", OracleDbType.Int32, 20, ParameterDirection.Input,  Convert.ToInt32(Info.IdTipo))
                    , OracleDataAccess.CreateParameter("P_ID_ESTACAO", OracleDbType.Int32, 20, ParameterDirection.Input,  Convert.ToInt32(Info.IdEstacao))
                    , OracleDataAccess.CreateParameter("P_DSC_HISTORICO", OracleDbType.Varchar2, 254, ParameterDirection.Input, Info.DscHistorico)
                    , OracleDataAccess.CreateParameter("P_COD_LOGRADOURO", OracleDbType.Int32, 20, ParameterDirection.Input, Convert.ToInt32(Info.CodLogradouro))
                    , OracleDataAccess.CreateParameter("P_NUM_LOGRADOURO", OracleDbType.Int32, 20, ParameterDirection.Input, Convert.ToInt32(Info.NumLogradouro))
                    , OracleDataAccess.CreateParameter("P_DSC_LATITUDE", OracleDbType.Varchar2, 50, ParameterDirection.Input, Info.DscLatitude)
                    , OracleDataAccess.CreateParameter("P_DSC_LONGITUDE", OracleDbType.Varchar2, 50, ParameterDirection.Input, Info.DscLongitude)
                    , OracleDataAccess.CreateParameter("P_TPO_GEOMETRIA", OracleDbType.Varchar2, 50, ParameterDirection.Input, Info.TpoGeometria)
                };
                OracleDataAccess.ExecuteNonQuery("GEOSIGA.PKG_SEG_BOMBEIRO_HIDRANTE.SP_UPDATE", parametros, conn, trans);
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
                OracleParameter[] parametros = new OracleParameter[]
                {
                OracleDataAccess.CreateParameter("P_ID", OracleDbType.Int32, 20, ParameterDirection.Input, Convert.ToInt32(pCodigo))
                };
                OracleDataAccess.ExecuteNonQuery("GEOSIGA.PKG_SEG_BOMBEIRO_HIDRANTE.SP_DELETE", parametros, conn, trans);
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
            OracleDataAccess.CreateParameter("P_SEG_BOMBEIRO_HIDRANTE", OracleDbType.RefCursor, -1, ParameterDirection.Output, null)
            };
            DataTable dt = OracleDataAccess.ExecuteDataTable("GEOSIGA.PKG_SEG_BOMBEIRO_HIDRANTE.SP_LIST", parametros);
            return dt;
        }
        public DataTable ComboTipo()
        {
            OracleParameter[] parametros = new OracleParameter[]
            {
                OracleDataAccess.CreateParameter("P_SEG_BOMBEIRO_HIDRANTE", OracleDbType.RefCursor,-1,ParameterDirection.Output ,null)
            };
            return OracleDataAccess.ExecuteDataTable("GEOSIGA.PKG_SEG_BOMBEIRO_HIDRANTE.SP_COMBO_TIPO", parametros);
        }
        public DataTable ComboEstacao()
        {
            OracleParameter[] parametros = new OracleParameter[]
            {
                OracleDataAccess.CreateParameter("P_SEG_BOMBEIRO_HIDRANTE", OracleDbType.RefCursor,-1,ParameterDirection.Output ,null)
            };
            return OracleDataAccess.ExecuteDataTable("GEOSIGA.PKG_SEG_BOMBEIRO_HIDRANTE.SP_COMBO_ESTACAO", parametros);
        }
    }
}