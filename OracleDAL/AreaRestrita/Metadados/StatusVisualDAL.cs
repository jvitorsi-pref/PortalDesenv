using System;
using System.Data;
using Oracle.ManagedDataAccess.Client;
using PortalSiga.OracleDAL;
using PortalSiga.Model.AreaRestrita.Metadados;

namespace PortalSiga.OracleDAL.AreaRestrita.Metadados
{
    public class StatusVisualDAL
    {
        public StatusVisualInfo Selecionar(string pCodigo)
        {
            OracleParameter[] parametros = new OracleParameter[] {
            OracleDataAccess.CreateParameter("P_ID", OracleDbType.Int32, 50, ParameterDirection.Input, Convert.ToInt32(pCodigo))
            ,OracleDataAccess.CreateParameter("P_CTL_METADADO_STATUS_VISUAL", OracleDbType.RefCursor, -1, ParameterDirection.Output, null)};
            DataTable dt = OracleDataAccess.ExecuteDataTable("GEOSIGA.PKG_CTL_METADADO_STATUS_VISUAL.SP_SELECT", parametros);

            if (dt.Rows.Count > 0)
            {
                DataRow dr = dt.Rows[0];
                return new StatusVisualInfo(dr["ID"].ToString()
                                           ,dr["STATUS"].ToString());
            }
            else
            {
                return null;
            }
        }
        public void Incluir(StatusVisualInfo Info)
        {
            OracleConnection conn = OracleDataAccess.GetOracleConnection();
            conn.Open();
            OracleTransaction trans = conn.BeginTransaction();

            try
            {
                OracleParameter[] parametros = new OracleParameter[] {
                OracleDataAccess.CreateParameter("P_STATUS", OracleDbType.Varchar2,100, ParameterDirection.Input, Info.Status)};
                OracleDataAccess.ExecuteNonQuery("GEOSIGA.PKG_CTL_METADADO_STATUS_VISUAL.SP_INSERT", parametros, conn, trans);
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
        public void Alterar(StatusVisualInfo Info)
        {
            OracleConnection conn = OracleDataAccess.GetOracleConnection();
            conn.Open();
            OracleTransaction trans = conn.BeginTransaction();

            try
            {
                OracleParameter[] parametros = new OracleParameter[] {
                OracleDataAccess.CreateParameter("P_ID", OracleDbType.Varchar2,50, ParameterDirection.Input, Info.Codigo)
                ,OracleDataAccess.CreateParameter("P_STATUS", OracleDbType.Varchar2,100, ParameterDirection.Input, Info.Status)};
                OracleDataAccess.ExecuteNonQuery("GEOSIGA.PKG_CTL_METADADO_STATUS_VISUAL.SP_UPDATE", parametros, conn, trans);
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
        public void Excluir(string pCodigo)
        {
            OracleParameter[] parametros = new OracleParameter[] {
            OracleDataAccess.CreateParameter("P_ID", OracleDbType.Int32, 50, ParameterDirection.Input, Convert.ToInt32(pCodigo))};
            OracleDataAccess.ExecuteNonQuery("GEOSIGA.PKG_CTL_METADADO_STATUS_VISUAL.SP_DELETE", parametros);
        }
        public DataTable Listar()
        {
            OracleParameter[] parametros = new OracleParameter[] {
            OracleDataAccess.CreateParameter("P_CTL_METADADO_STATUS_VISUAL", OracleDbType.RefCursor, -1, ParameterDirection.Output, null)};
            DataTable dt = OracleDataAccess.ExecuteDataTable("GEOSIGA.PKG_CTL_METADADO_STATUS_VISUAL.SP_LIST", parametros);
            return dt;
        }
        public DataTable Pesquisar(string pNome)
        {
            OracleParameter[] parametros = new OracleParameter[] {
            OracleDataAccess.CreateParameter("P_NOME", OracleDbType.Varchar2, 100, ParameterDirection.Input, pNome)
            ,OracleDataAccess.CreateParameter("P_CTL_METADADO_STATUS_VISUAL", OracleDbType.RefCursor, -1, ParameterDirection.Output, null)};
            DataTable dt = OracleDataAccess.ExecuteDataTable("GEOSIGA.PKG_CTL_METADADO_STATUS_VISUAL.SP_SEARCH", parametros);
            return dt;
        }
        public DataTable ComboStatusVisual()
        {
            OracleParameter[] parametros = new OracleParameter[] {
            OracleDataAccess.CreateParameter("P_CTL_METADADO_STATUS_VISUAL", OracleDbType.RefCursor, -1, ParameterDirection.Output, null)};
            DataTable dt = OracleDataAccess.ExecuteDataTable("GEOSIGA.PKG_CTL_METADADO_STATUS_VISUAL.SP_COMBO_STATUS_VISUAL", parametros);
            return dt;
        }
    }
}