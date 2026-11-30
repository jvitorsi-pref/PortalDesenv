using Oracle.ManagedDataAccess.Client;
using System;
using PortalSiga.OracleDAL;
using System.Data;
using PortalSiga.Model.AreaRestrita.DefesaCivil;

namespace PortalSiga.OracleDAL.AreaRestrita.DefesaCivil
{
    public class EmergencialDAL
    {
        public EmergencialInfo Selecionar(string pCodigo)
        {
            OracleParameter[] parametros = new OracleParameter[]
            {
                OracleDataAccess.CreateParameter("P_ID", OracleDbType.Int32, 20,ParameterDirection.Input, Convert.ToInt32(pCodigo))
                ,OracleDataAccess.CreateParameter("P_DCI_ATEND_EMERGENCIAL", OracleDbType.RefCursor, -1, ParameterDirection.Output, null)
            };
            DataTable dt = OracleDataAccess.ExecuteDataTable("GEOSIGA.PKG_DCI_ATEND_EMERGENCIAL.SP_SELECT", parametros);

            if (dt.Rows.Count > 0)
            {
                DataRow dr = dt.Rows[0];
                return new EmergencialInfo(dr["ID"].ToString()
                                           , dr["NOM_ATENDIMENTO"].ToString()
                                           , dr["NUM_TELEFONE"].ToString()
                                           , dr["DSC_FUNCIONAMENTO"].ToString()
                                           , dr["DSC_SITE"].ToString()
                                           , dr["COD_SETOR"].ToString()
                                           , dr["COD_QUADRA"].ToString()
                                           , dr["COD_LOTE"].ToString()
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
        public void Incluir(EmergencialInfo Info)
        {
            OracleConnection conn = OracleDataAccess.GetOracleConnection();
            conn.Open();
            OracleTransaction trans = conn.BeginTransaction();

            try
            {
                OracleParameter[] parametros = new OracleParameter[]
                {
                    OracleDataAccess.CreateParameter("P_NOM_ATENDIMENTO", OracleDbType.Varchar2, 150, ParameterDirection.Input, Info.NomAtendimento)
                    ,OracleDataAccess.CreateParameter("P_NUM_TELEFONE", OracleDbType.Varchar2, 50, ParameterDirection.Input, Info.NumTelefone)
                    ,OracleDataAccess.CreateParameter("P_DSC_FUNCIONAMENTO", OracleDbType.Varchar2, 150, ParameterDirection.Input, Info.DscFuncionamento)
                    ,OracleDataAccess.CreateParameter("P_DSC_SITE", OracleDbType.Varchar2, 200, ParameterDirection.Input, Info.DscSite)
                    ,OracleDataAccess.CreateParameter("P_COD_SETOR", OracleDbType.Int32, 20, ParameterDirection.Input, Convert.ToInt32(Info.CodSetor))
                    ,OracleDataAccess.CreateParameter("P_COD_QUADRA", OracleDbType.Int32, 20, ParameterDirection.Input, Convert.ToInt32(Info.CodQuadra))
                    ,OracleDataAccess.CreateParameter("P_COD_LOTE", OracleDbType.Int32, 20, ParameterDirection.Input, Convert.ToInt32(Info.CodLote))
                    ,OracleDataAccess.CreateParameter("P_COD_LOGRADOURO", OracleDbType.Int32, 20, ParameterDirection.Input, Convert.ToInt32(Info.CodLogradouro))
                    ,OracleDataAccess.CreateParameter("P_NUM_LOGRADOURO", OracleDbType.Int32, 20, ParameterDirection.Input, Convert.ToInt32(Info.NumLogradouro))
                    ,OracleDataAccess.CreateParameter("P_DSC_LATITUDE", OracleDbType.Varchar2, 50, ParameterDirection.Input, Info.DscLatitude)
                    ,OracleDataAccess.CreateParameter("P_DSC_LONGITUDE", OracleDbType.Varchar2, 50, ParameterDirection.Input, Info.DscLongitude)
                    ,OracleDataAccess.CreateParameter("P_TPO_GEOMETRIA", OracleDbType.Varchar2, 50, ParameterDirection.Input, Info.TpoGeometria)
                };
                OracleDataAccess.ExecuteNonQuery("GEOSIGA.PKG_DCI_ATEND_EMERGENCIAL.SP_INSERT", parametros);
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
        public void Alterar(EmergencialInfo Info)
        {
            OracleConnection conn = OracleDataAccess.GetOracleConnection();
            conn.Open();
            OracleTransaction trans = conn.BeginTransaction();

            try
            {
                OracleParameter[] parametros = new OracleParameter[]
                {
                    OracleDataAccess.CreateParameter("P_ID", OracleDbType.Int32, 20, ParameterDirection.Input, Convert.ToInt32(Info.Id))
                    ,OracleDataAccess.CreateParameter("P_NOM_ATENDIMENTO", OracleDbType.Varchar2, 150, ParameterDirection.Input, Info.NomAtendimento)
                    ,OracleDataAccess.CreateParameter("P_NUM_TELEFONE", OracleDbType.Varchar2, 50, ParameterDirection.Input, Info.NumTelefone)
                    ,OracleDataAccess.CreateParameter("P_DSC_FUNCIONAMENTO", OracleDbType.Varchar2, 150, ParameterDirection.Input, Info.DscFuncionamento)
                    ,OracleDataAccess.CreateParameter("P_DSC_SITE", OracleDbType.Varchar2, 200, ParameterDirection.Input, Info.DscSite)
                    ,OracleDataAccess.CreateParameter("P_COD_SETOR", OracleDbType.Int32, 20, ParameterDirection.Input, Convert.ToInt32(Info.CodSetor))
                    ,OracleDataAccess.CreateParameter("P_COD_QUADRA", OracleDbType.Int32, 20, ParameterDirection.Input, Convert.ToInt32(Info.CodQuadra))
                    ,OracleDataAccess.CreateParameter("P_COD_LOTE", OracleDbType.Int32, 20, ParameterDirection.Input, Convert.ToInt32(Info.CodLote))
                    ,OracleDataAccess.CreateParameter("P_COD_LOGRADOURO", OracleDbType.Int32, 20, ParameterDirection.Input, Convert.ToInt32(Info.CodLogradouro))
                    ,OracleDataAccess.CreateParameter("P_NUM_LOGRADOURO", OracleDbType.Int32, 20, ParameterDirection.Input, Convert.ToInt32(Info.NumLogradouro))
                    ,OracleDataAccess.CreateParameter("P_DSC_LATITUDE", OracleDbType.Varchar2, 50, ParameterDirection.Input, Info.DscLatitude)
                    ,OracleDataAccess.CreateParameter("P_DSC_LONGITUDE", OracleDbType.Varchar2, 50, ParameterDirection.Input, Info.DscLongitude)
                    ,OracleDataAccess.CreateParameter("P_TPO_GEOMETRIA", OracleDbType.Varchar2, 50, ParameterDirection.Input, Info.TpoGeometria)
                };
                OracleDataAccess.ExecuteNonQuery("GEOSIGA.PKG_DCI_ATEND_EMERGENCIAL.SP_UPDATE", parametros);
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
        public DataTable Pesquisar(string pCodigo)
        {
            OracleParameter[] parametros = new OracleParameter[] {
            OracleDataAccess.CreateParameter("P_NOME", OracleDbType.Varchar2, 150, ParameterDirection.Input, (pCodigo))
            ,OracleDataAccess.CreateParameter("P_DCI_ATEND_EMERGENCIAL", OracleDbType.RefCursor, -1, ParameterDirection.Output, null) };
            DataTable dt = OracleDataAccess.ExecuteDataTable("GEOSIGA.PKG_DCI_ATEND_EMERGENCIAL.SP_SEARCH", parametros);

            return dt;
        }
        public void Deletar(string pCodigo)
        {
            OracleConnection conn = OracleDataAccess.GetOracleConnection();
            conn.Open();
            OracleTransaction trans = conn.BeginTransaction();

            try
            {
                OracleParameter[] parametros = new OracleParameter[] {
                OracleDataAccess.CreateParameter("P_ID", OracleDbType.Int32, 20, ParameterDirection.Input, Convert.ToInt32(pCodigo))};
                OracleDataAccess.ExecuteNonQuery("GEOSIGA.PKG_DCI_ATEND_EMERGENCIAL.SP_DELETE", parametros, conn, trans);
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
            OracleDataAccess.CreateParameter("P_DCI_ATEND_EMERGENCIAL", OracleDbType.RefCursor, -1, ParameterDirection.Output, null)};
            DataTable dt = OracleDataAccess.ExecuteDataTable("GEOSIGA.PKG_DCI_ATEND_EMERGENCIAL.SP_LIST", parametros);
            return dt;
        }
    }
}