using System;
using System.Data;
using Oracle.ManagedDataAccess.Client;
using PortalSiga.OracleDAL;
using PortalSiga.Model.AreaRestrita.Metadados;

namespace PortalSiga.OracleDAL.AreaRestrita.Metadados
{
    public class TipoPalavraChaveDAL
    {
        public TipoPalavraChaveInfo Selecionar(string pCodigo)
        {
            OracleParameter[] parametros = new OracleParameter[] {
            OracleDataAccess.CreateParameter("P_ID", OracleDbType.Int32, 20, ParameterDirection.Input, Convert.ToInt32(pCodigo))
            ,OracleDataAccess.CreateParameter("P_CTL_TIPO_PALAVRA_CHAVE", OracleDbType.RefCursor, -1, ParameterDirection.Output, null)};
            DataTable dt = OracleDataAccess.ExecuteDataTable("GEOSIGA.PKG_CTL_TIPO_PALAVRA_CHAVE.SP_SELECT", parametros);

            if (dt.Rows.Count > 0)
            {
                DataRow dr = dt.Rows[0];
                return new TipoPalavraChaveInfo(dr["ID"].ToString()
                                              , dr["TIPO"].ToString());
            }
            else
            {
                return null;
            }
        }
        public void Incluir(TipoPalavraChaveInfo Info)
        {
            OracleConnection conn = OracleDataAccess.GetOracleConnection();
            conn.Open();
            OracleTransaction trans = conn.BeginTransaction();

            try
            {
                OracleParameter[] parametros = new OracleParameter[] {
                OracleDataAccess.CreateParameter("TIPO", OracleDbType.Varchar2,100, ParameterDirection.Input, Info.Tipo)};
                OracleDataAccess.ExecuteNonQuery("GEOSIGA.PKG_CTL_TIPO_PALAVRA_CHAVE.SP_INSERT", parametros, conn, trans);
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
        public void Alterar(TipoPalavraChaveInfo Info)
        {
            OracleConnection conn = OracleDataAccess.GetOracleConnection();
            conn.Open();
            OracleTransaction trans = conn.BeginTransaction();

            try
            {
                OracleParameter[] parametros = new OracleParameter[] {
                OracleDataAccess.CreateParameter("P_ID", OracleDbType.Varchar2,60, ParameterDirection.Input, Info.Codigo)
                ,OracleDataAccess.CreateParameter("TIPO", OracleDbType.Varchar2,100, ParameterDirection.Input, Info.Tipo)};
                OracleDataAccess.ExecuteNonQuery("GEOSIGA.PKG_CTL_TIPO_PALAVRA_CHAVE.SP_UPDATE", parametros, conn, trans);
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
            OracleDataAccess.ExecuteNonQuery("GEOSIGA.PKG_CTL_TIPO_PALAVRA_CHAVE.SP_DELETE", parametros);
        }
        public DataTable Listar()
        {
            OracleParameter[] parametros = new OracleParameter[] {
            OracleDataAccess.CreateParameter("P_CTL_TIPO_PALAVRA_CHAVE", OracleDbType.RefCursor, -1, ParameterDirection.Output, null)};
            DataTable dt = OracleDataAccess.ExecuteDataTable("GEOSIGA.PKG_CTL_TIPO_PALAVRA_CHAVE.SP_LIST", parametros);
            return dt;
        }
        public DataTable Pesquisar(string pNome)
        {
            OracleParameter[] parametros = new OracleParameter[] {
            OracleDataAccess.CreateParameter("P_NOME", OracleDbType.Varchar2, 200, ParameterDirection.Input, pNome)
            ,OracleDataAccess.CreateParameter("P_CTL_TIPO_PALAVRA_CHAVE", OracleDbType.RefCursor, -1, ParameterDirection.Output, null)};
            DataTable dt = OracleDataAccess.ExecuteDataTable("GEOSIGA.PKG_CTL_TIPO_PALAVRA_CHAVE.SP_SEARCH", parametros);
            return dt;
        }
    }
}