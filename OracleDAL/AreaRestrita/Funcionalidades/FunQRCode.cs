using System;
using System.Data;
using Oracle.ManagedDataAccess.Client;
using PortalSiga.OracleDAL;

namespace PortalSiga.OracleDAL.AreaRestrita.Funcionalidades
{
    public class FunQRCode
    {
        public DataTable Selecionar(string pCodigo)
        {
            OracleParameter[] parametros = new OracleParameter[] {
            OracleDataAccess.CreateParameter("P_ID", OracleDbType.Int32, 20, ParameterDirection.Input, Convert.ToInt32(pCodigo))
            ,OracleDataAccess.CreateParameter("P_FUN_QRCODE", OracleDbType.RefCursor, -1, ParameterDirection.Output, null)};
            DataTable dt = OracleDataAccess.ExecuteDataTable("GEOSIGA.PKG_FUN_QRCODE.SP_SELECT", parametros);

            if (dt.Rows.Count > 0)
            {
                return dt;
            }
            else
            {
                return null;
            }
        }
        public void Incluir(string pNomArquivo, string pURL)
        {
            OracleConnection conn = OracleDataAccess.GetOracleConnection();
            conn.Open();
            OracleTransaction trans = conn.BeginTransaction();

            try
            {
                OracleParameter[] parametros = new OracleParameter[] {
                OracleDataAccess.CreateParameter("P_NOM_ARQUIVO", OracleDbType.Varchar2,100, ParameterDirection.Input, pNomArquivo)
                ,OracleDataAccess.CreateParameter("P_DSC_URL", OracleDbType.Varchar2,1000, ParameterDirection.Input, pURL)};
                OracleDataAccess.ExecuteNonQuery("GEOSIGA.PKG_FUN_QRCODE.SP_INSERT", parametros, conn, trans);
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
            OracleDataAccess.CreateParameter("P_FUN_QRCODE", OracleDbType.RefCursor, -1, ParameterDirection.Output, null)};
            DataTable dt = OracleDataAccess.ExecuteDataTable("GEOSIGA.PKG_FUN_QRCODE.SP_LIST", parametros);
            return dt;
        }
    }
}