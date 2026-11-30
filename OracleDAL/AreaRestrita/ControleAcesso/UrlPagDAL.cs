using System;
using System.Data;
using Oracle.ManagedDataAccess.Client;
using PortalSiga.Model.AreaRestrita.ControleAcesso;

namespace PortalSiga.OracleDAL.AreaRestrita.ControleAcesso
{
    public class UrlPagDAL
    {
        public UrlPagInfo Selecionar(string pCodigo)
        {
            OracleParameter[] parametros = new OracleParameter[] {
            OracleDataAccess.CreateParameter("P_COD_URL_PAG", OracleDbType.Varchar2, 50, ParameterDirection.Input, pCodigo)
            ,OracleDataAccess.CreateParameter("P_SCA_URL_PAG", OracleDbType.RefCursor, -1, ParameterDirection.Output, null)};
            DataTable dt = OracleDataAccess.ExecuteDataTable("GEOSIGA.PKG_SCA_URL_PAG.SP_SELECT", parametros);

            if (dt.Rows.Count > 0)
            {
                DataRow dr = dt.Rows[0];
                return new UrlPagInfo(dr["COD_URL_PAG"].ToString()
                                   , dr["DSC_URL_PAG"].ToString()
                                   );
            }
            else
            {
                return null;
            }
        }
        public void Incluir(UrlPagInfo Info)
        {
            OracleConnection conn = OracleDataAccess.GetOracleConnection();
            conn.Open();
            OracleTransaction trans = conn.BeginTransaction();

            try
            {
                OracleParameter[] parametros = new OracleParameter[] {
                OracleDataAccess.CreateParameter("P_COD_URL_PAG", OracleDbType.Varchar2,50, ParameterDirection.Input, Info.Codigo)
                ,OracleDataAccess.CreateParameter("P_DSC_URL_PAG", OracleDbType.Varchar2,100, ParameterDirection.Input, Info.Descricao)};
                OracleDataAccess.ExecuteNonQuery("GEOSIGA.PKG_SCA_URL_PAG.SP_INSERT", parametros, conn, trans);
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
        public void Alterar(UrlPagInfo Info)
        {
            OracleConnection conn = OracleDataAccess.GetOracleConnection();
            conn.Open();
            OracleTransaction trans = conn.BeginTransaction();

            try
            {
                OracleParameter[] parametros = new OracleParameter[] {
                OracleDataAccess.CreateParameter("P_COD_URL_PAG", OracleDbType.Varchar2,50, ParameterDirection.Input, Info.Codigo)
                ,OracleDataAccess.CreateParameter("P_DSC_URL_PAG", OracleDbType.Varchar2,100, ParameterDirection.Input, Info.Descricao)};
                OracleDataAccess.ExecuteNonQuery("GEOSIGA.PKG_SCA_URL_PAG.SP_UPDATE", parametros, conn, trans);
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
        public bool Existe(string pCodigo)
        {
            OracleParameter[] parametros = new OracleParameter[] {
            OracleDataAccess.CreateParameter("P_COD_URL_PAG", OracleDbType.Varchar2, 50, ParameterDirection.Input, pCodigo)
            ,OracleDataAccess.CreateParameter("P_SCA_URL_PAG", OracleDbType.RefCursor, -1, ParameterDirection.Output, null)};
            DataTable dt = OracleDataAccess.ExecuteDataTable("GEOSIGA.PKG_SCA_URL_PAG.SP_SELECT", parametros);

            if (dt.Rows.Count > 0)
            {
                return true;
            }
            else
            {
                return false;
            }
        }
        public DataTable Pesquisar(string pNome)
        {
            OracleParameter[] parametros = new OracleParameter[] {
            OracleDataAccess.CreateParameter("P_DSC_URL_PAG", OracleDbType.Varchar2,100, ParameterDirection.Input, pNome)
            ,OracleDataAccess.CreateParameter("P_SCA_USUARIO", OracleDbType.RefCursor,-1,ParameterDirection.Output ,null)};
            DataTable dtUsuarios = OracleDataAccess.ExecuteDataTable("GEOSIGA.PKG_SCA_URL_PAG.SP_SEARCH", parametros);
            return dtUsuarios;
        }
        public void Excluir(string pCodigo)
        {
            OracleConnection conn = OracleDataAccess.GetOracleConnection();
            conn.Open();
            OracleTransaction trans = conn.BeginTransaction();

            try
            {
                OracleParameter[] parametros = new OracleParameter[] {
                OracleDataAccess.CreateParameter("P_COD_URL_PAG", OracleDbType.Varchar2,50, ParameterDirection.Input, pCodigo)};
                OracleDataAccess.ExecuteNonQuery("GEOSIGA.PKG_SCA_URL_PAG.SP_DELETE", parametros, conn, trans);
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
    }
}