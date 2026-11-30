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
    public class SuperintendenciaDAL
    {
        public SuperintendenciaInfo Selecionar(string pCodigo)
        {
            OracleParameter[] parametros = new OracleParameter[]
            {
                OracleDataAccess.CreateParameter("P_ID", OracleDbType.Int32, 20, ParameterDirection.Input, Convert.ToInt32(pCodigo))
                , OracleDataAccess.CreateParameter("P_SEG_PCIENT_SUPERINTEND", OracleDbType.RefCursor, -1, ParameterDirection.Output, null)
            };
            DataTable dt = OracleDataAccess.ExecuteDataTable("GEOSIGA.PKG_SEG_PCIENT_SUPERINTEND.SP_SELECT", parametros);

            if (dt.Rows.Count > 0)
            {
                DataRow dr = dt.Rows[0];
                return new SuperintendenciaInfo(dr["ID"].ToString()
                                              , dr["DSC_FUNCIONAMENTO"].ToString()
                                              , dr["DSC_LINK"].ToString()
                                              , dr["NUM_TELEFONE"].ToString()
                                              , dr["NOM_SUPERIN"].ToString()
                                              , dr["COD_SETOR"].ToString()
                                              , dr["COD_QUADRA"].ToString()
                                              , dr["COD_LOTE"].ToString()
                                              , dr["COD_BAIRRO"].ToString()
                                              , dr["COD_LOGRADOURO"].ToString()
                                              , dr["NOM_LOGRADOURO"].ToString()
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
        public void Incluir(SuperintendenciaInfo Info)
        {
            OracleConnection conn = OracleDataAccess.GetOracleConnection();
            conn.Open();
            OracleTransaction trans = conn.BeginTransaction();

            try
            {
                OracleParameter[] parametros = new OracleParameter[]
                {
                    OracleDataAccess.CreateParameter("P_DSC_FUNCIONAMENTO", OracleDbType.Varchar2, 80, ParameterDirection.Input, Info.DscFuncionamento)
                  , OracleDataAccess.CreateParameter("P_DSC_LINK", OracleDbType.Varchar2, 200, ParameterDirection.Input, Info.DscLink)
                  , OracleDataAccess.CreateParameter("P_NUM_TELEFONE", OracleDbType.Varchar2, 60, ParameterDirection.Input, Info.NumTelefone)
                  , OracleDataAccess.CreateParameter("P_NOM_SUPERIN", OracleDbType.Varchar2, 80, ParameterDirection.Input, Info.NomSuperin)
                  , OracleDataAccess.CreateParameter("P_COD_SETOR", OracleDbType.Int32, 20, ParameterDirection.Input, Convert.ToInt32(Info.CodSetor))
                  , OracleDataAccess.CreateParameter("P_COD_QUADRA", OracleDbType.Int32, 20, ParameterDirection.Input, Convert.ToInt32(Info.CodQuadra))
                  , OracleDataAccess.CreateParameter("P_COD_LOTE", OracleDbType.Int32, 20, ParameterDirection.Input, Convert.ToInt32(Info.CodLote))
                  , OracleDataAccess.CreateParameter("P_COD_BAIRRO", OracleDbType.Int32, 20, ParameterDirection.Input, Convert.ToInt32(Info.CodBairro))
                  , OracleDataAccess.CreateParameter("P_COD_LOGRADOURO", OracleDbType.Int32, 20, ParameterDirection.Input, Convert.ToInt32(Info.CodLogradouro))
                  , OracleDataAccess.CreateParameter("P_NUM_LOGRADOURO", OracleDbType.Int32, 20, ParameterDirection.Input, Convert.ToInt32(Info.NumLogradouro))
                  , OracleDataAccess.CreateParameter("P_DSC_LATITUDE", OracleDbType.Varchar2, 50, ParameterDirection.Input, Info.DscLatitude)
                  , OracleDataAccess.CreateParameter("P_DSC_LONGITUDE", OracleDbType.Varchar2, 50, ParameterDirection.Input, Info.DscLongitude)
                  , OracleDataAccess.CreateParameter("P_TPO_GEOMETRIA", OracleDbType.Varchar2, 50, ParameterDirection.Input, Info.TpoGeometria)
                };
                OracleDataAccess.ExecuteNonQuery("GEOSIGA.PKG_SEG_PCIENT_SUPERINTEND.SP_INSERT", parametros, conn, trans);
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
        public void Alterar(SuperintendenciaInfo Info)
        {
            OracleConnection conn = OracleDataAccess.GetOracleConnection();
            conn.Open();
            OracleTransaction trans = conn.BeginTransaction();

            try
            {
                OracleParameter[] parametros = new OracleParameter[]
                {
                    OracleDataAccess.CreateParameter("P_ID", OracleDbType.Int32, 20, ParameterDirection.Input, Convert.ToInt32(Info.Id))
                  , OracleDataAccess.CreateParameter("P_DSC_FUNCIONAMENTO", OracleDbType.Varchar2, 80, ParameterDirection.Input, Info.DscFuncionamento)
                  , OracleDataAccess.CreateParameter("P_DSC_LINK", OracleDbType.Varchar2, 200, ParameterDirection.Input, Info.DscLink)
                  , OracleDataAccess.CreateParameter("P_NUM_TELEFONE", OracleDbType.Varchar2, 60, ParameterDirection.Input, Info.NumTelefone)
                  , OracleDataAccess.CreateParameter("P_NOM_SUPERIN", OracleDbType.Varchar2, 80, ParameterDirection.Input, Info.NomSuperin)
                  , OracleDataAccess.CreateParameter("P_COD_SETOR", OracleDbType.Int32, 20, ParameterDirection.Input, Convert.ToInt32(Info.CodSetor))
                  , OracleDataAccess.CreateParameter("P_COD_QUADRA", OracleDbType.Int32, 20, ParameterDirection.Input, Convert.ToInt32(Info.CodQuadra))
                  , OracleDataAccess.CreateParameter("P_COD_LOTE", OracleDbType.Int32, 20, ParameterDirection.Input, Convert.ToInt32(Info.CodLote))
                  , OracleDataAccess.CreateParameter("P_COD_BAIRRO", OracleDbType.Int32, 20, ParameterDirection.Input, Convert.ToInt32(Info.CodBairro))
                  , OracleDataAccess.CreateParameter("P_COD_LOGRADOURO", OracleDbType.Int32, 20, ParameterDirection.Input, Convert.ToInt32(Info.CodLogradouro))
                  , OracleDataAccess.CreateParameter("P_NUM_LOGRADOURO", OracleDbType.Int32, 20, ParameterDirection.Input, Convert.ToInt32(Info.NumLogradouro))
                  , OracleDataAccess.CreateParameter("P_DSC_LATITUDE", OracleDbType.Varchar2, 50, ParameterDirection.Input, Info.DscLatitude)
                  , OracleDataAccess.CreateParameter("P_DSC_LONGITUDE", OracleDbType.Varchar2, 50, ParameterDirection.Input, Info.DscLongitude)
                  , OracleDataAccess.CreateParameter("P_TPO_GEOMETRIA", OracleDbType.Varchar2, 50, ParameterDirection.Input, Info.TpoGeometria)
                };
                OracleDataAccess.ExecuteNonQuery("GEOSIGA.PKG_SEG_PCIENT_SUPERINTEND.SP_UPDATE", parametros, conn, trans);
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
                OracleDataAccess.ExecuteNonQuery("GEOSIGA.PKG_SEG_PCIENT_SUPERINTEND.SP_DELETE", parametros);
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
                OracleDataAccess.CreateParameter("P_SEG_PCIENT_SUPERINTEND", OracleDbType.RefCursor, -1, ParameterDirection.Output, null)
            };
            DataTable dt = OracleDataAccess.ExecuteDataTable("GEOSIGA.PKG_SEG_PCIENT_SUPERINTEND.SP_LIST", parametros);
            return dt;
        }
    }
}