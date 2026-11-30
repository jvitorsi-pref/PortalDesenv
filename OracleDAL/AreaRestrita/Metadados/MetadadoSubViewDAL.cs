using Oracle.ManagedDataAccess.Client;
using PortalSiga.OracleDAL;
using System;
using System.Data;

namespace PortalSiga.OracleDAL.AreaRestrita.Metadados
{
    public class MetadadoSubViewDAL
    {
        public DataTable Selecionar(string pCodigo)
        {
            OracleParameter[] parametros = new OracleParameter[] {
            OracleDataAccess.CreateParameter("P_ID", OracleDbType.Int32, 20, ParameterDirection.Input, Convert.ToInt32(pCodigo))
            ,OracleDataAccess.CreateParameter("P_CTL_METADADO_VIEW_SUBVIEW", OracleDbType.RefCursor, -1, ParameterDirection.Output, null)};
            DataTable dt = OracleDataAccess.ExecuteDataTable("GEOSIGA.PKG_CTL_METADADO_VIEW_SUBVIEW.SP_SELECT", parametros);
            return dt;
        }
        public void Incluir(string pIdMetadado, string pNomSubView)
        {
            OracleConnection conn = OracleDataAccess.GetOracleConnection();
            conn.Open();
            OracleTransaction trans = conn.BeginTransaction();

            try
            {
                OracleParameter[] parametros = new OracleParameter[] {
                OracleDataAccess.CreateParameter("P_ID_METADADO", OracleDbType.Int32, 10, ParameterDirection.Input, Convert.ToInt32(pIdMetadado))
                ,OracleDataAccess.CreateParameter("P_NOM_SUB_VIEW", OracleDbType.Varchar2,1000, ParameterDirection.Input, pNomSubView)};
                OracleDataAccess.ExecuteNonQuery("GEOSIGA.PKG_CTL_METADADO_VIEW_SUBVIEW.SP_INSERT", parametros, conn, trans);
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
        public void Alterar(string pCodigo, string pIdMetadado, string pNomSubView)
        {
            OracleConnection conn = OracleDataAccess.GetOracleConnection();
            conn.Open();
            OracleTransaction trans = conn.BeginTransaction();

            try
            {
                OracleParameter[] parametros = new OracleParameter[] {
                OracleDataAccess.CreateParameter("P_ID", OracleDbType.Int32, 20, ParameterDirection.Input, Convert.ToInt32(pCodigo))
                ,OracleDataAccess.CreateParameter("P_ID_METADADO", OracleDbType.Int32, 10, ParameterDirection.Input, Convert.ToInt32(pIdMetadado))
                ,OracleDataAccess.CreateParameter("P_NOM_SUB_VIEW", OracleDbType.Varchar2,1000, ParameterDirection.Input, pNomSubView)};
                OracleDataAccess.ExecuteNonQuery("GEOSIGA.PKG_CTL_METADADO_VIEW_SUBVIEW.SP_UPDATE", parametros, conn, trans);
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
            OracleDataAccess.CreateParameter("P_ID", OracleDbType.Int32, 20, ParameterDirection.Input, Convert.ToInt32(pCodigo))};
            OracleDataAccess.ExecuteNonQuery("GEOSIGA.PKG_CTL_METADADO_VIEW_SUBVIEW.SP_DELETE", parametros);
        }
        public DataTable Listar()
        {
            OracleParameter[] parametros = new OracleParameter[] {
            OracleDataAccess.CreateParameter("P_CTL_METADADO_VIEW_SUBVIEW", OracleDbType.RefCursor, -1, ParameterDirection.Output, null)};
            DataTable dt = OracleDataAccess.ExecuteDataTable("GEOSIGA.PKG_CTL_METADADO_VIEW_SUBVIEW.SP_LIST", parametros);
            return dt;
        }
        public DataTable Pesquisar(string pIdMetadado)
        {
            OracleParameter[] parametros = new OracleParameter[] {
            OracleDataAccess.CreateParameter("P_ID_METADADO", OracleDbType.Int32, 20, ParameterDirection.Input, Convert.ToInt32(pIdMetadado))
            ,OracleDataAccess.CreateParameter("P_CTL_METADADO_VIEW_SUBVIEW", OracleDbType.RefCursor, -1, ParameterDirection.Output, null)};
            DataTable dt = OracleDataAccess.ExecuteDataTable("GEOSIGA.PKG_CTL_METADADO_VIEW_SUBVIEW.SP_SEARCH", parametros);
            return dt;
        }
        public Int32 ExisteSubView(string pNomSubView)
        {
            OracleParameter[] parametros = new OracleParameter[] {
            OracleDataAccess.CreateParameter("P_NOM_SUB_VIEW", OracleDbType.Varchar2,1000, ParameterDirection.Input, pNomSubView)
            ,OracleDataAccess.CreateParameter("P_CTL_METADADO_VIEW_SUBVIEW", OracleDbType.RefCursor, -1, ParameterDirection.Output, null)};
            DataTable dt = OracleDataAccess.ExecuteDataTable("GEOSIGA.PKG_CTL_METADADO_VIEW_SUBVIEW.SP_EXISTE_SUBVIEW", parametros);
            if(dt.Rows.Count > 0)
            {
                return 1;
            }
            else
            {
                return 0;
            }
        }
        public DataTable ComboIdMetadView()
        {
            OracleParameter[] parametros = new OracleParameter[] {
            OracleDataAccess.CreateParameter("P_CTL_METADADO_VIEW_SUBVIEW", OracleDbType.RefCursor, -1, ParameterDirection.Output, null)};
            DataTable dt = OracleDataAccess.ExecuteDataTable("GEOSIGA.PKG_CTL_METADADO_VIEW_SUBVIEW.SP_COMBO_METAD_ID", parametros);
            return dt;
        }
    }
}