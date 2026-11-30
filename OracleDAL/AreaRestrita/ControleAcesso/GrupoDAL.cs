using System;
using System.Data;
using Oracle.ManagedDataAccess.Client;
using PortalSiga.Model.AreaRestrita.ControleAcesso;
using PortalSiga.OracleDAL;

namespace PortalSiga.OracleDAL.AreaRestrita.ControleAcesso
{
    public class GrupoDAL
    {
        public GrupoInfo Selecionar(string pCodigo)
        {
            OracleParameter[] parametros = new OracleParameter[] {
            OracleDataAccess.CreateParameter("P_COD_GRUPO", OracleDbType.Varchar2, 50, ParameterDirection.Input, pCodigo)
            ,OracleDataAccess.CreateParameter("P_SCA_GRUPO", OracleDbType.RefCursor, -1, ParameterDirection.Output, null)};
            DataTable dt = OracleDataAccess.ExecuteDataTable("GEOSIGA.PKG_SCA_GRUPO.SP_SELECT", parametros);

            if (dt.Rows.Count > 0)
            {
                DataRow dr = dt.Rows[0];
                return new GrupoInfo(dr["COD_GRUPO"].ToString()
                                   , dr["DSC_GRUPO"].ToString());
            }
            else
            {
                return null;
            }
        }
        public void Incluir(GrupoInfo Info)
        {
            OracleConnection conn = OracleDataAccess.GetOracleConnection();
            conn.Open();
            OracleTransaction trans = conn.BeginTransaction();

            try
            {
                OracleParameter[] parametros = new OracleParameter[] {
                OracleDataAccess.CreateParameter("P_COD_GRUPO", OracleDbType.Varchar2,50, ParameterDirection.Input, Info.Codigo)
                ,OracleDataAccess.CreateParameter("P_DSC_GRUPO", OracleDbType.Varchar2,100, ParameterDirection.Input, Info.Descricao)};
                OracleDataAccess.ExecuteNonQuery("GEOSIGA.PKG_SCA_GRUPO.SP_INSERT", parametros, conn, trans);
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
        public void Alterar(GrupoInfo Info)
        {
            OracleConnection conn = OracleDataAccess.GetOracleConnection();
            conn.Open();
            OracleTransaction trans = conn.BeginTransaction();

            try
            {
                OracleParameter[] parametros = new OracleParameter[] {
                OracleDataAccess.CreateParameter("P_COD_GRUPO", OracleDbType.Varchar2,50, ParameterDirection.Input, Info.Codigo)
                ,OracleDataAccess.CreateParameter("P_DSC_GRUPO", OracleDbType.Varchar2,100, ParameterDirection.Input, Info.Descricao)};
                OracleDataAccess.ExecuteNonQuery("GEOSIGA.PKG_SCA_GRUPO.SP_UPDATE", parametros, conn, trans);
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
            OracleDataAccess.CreateParameter("P_COD_GRUPO", OracleDbType.Varchar2, 50, ParameterDirection.Input, pCodigo)
            ,OracleDataAccess.CreateParameter("P_SCA_GRUPO", OracleDbType.RefCursor, -1, ParameterDirection.Output, null)};
            DataTable dt = OracleDataAccess.ExecuteDataTable("GEOSIGA.PKG_SCA_GRUPO.SP_SELECT", parametros);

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
            OracleDataAccess.CreateParameter("P_DSC_GRUPO", OracleDbType.Varchar2,100, ParameterDirection.Input, pNome)
            ,OracleDataAccess.CreateParameter("P_SCA_GRUPO", OracleDbType.RefCursor,-1,ParameterDirection.Output ,null)};
            DataTable dt = OracleDataAccess.ExecuteDataTable("GEOSIGA.PKG_SCA_GRUPO.SP_SEARCH", parametros);
            return dt;
        }
        public void Excluir(string pCodigo)
        {
            OracleConnection conn = OracleDataAccess.GetOracleConnection();
            conn.Open();
            OracleTransaction trans = conn.BeginTransaction();

            try
            {
                OracleParameter[] parametros = new OracleParameter[] {
                OracleDataAccess.CreateParameter("P_COD_GRUPO", OracleDbType.Varchar2,50, ParameterDirection.Input, pCodigo)};
                OracleDataAccess.ExecuteNonQuery("GEOSIGA.PKG_SCA_GRUPO.SP_DELETE", parametros, conn, trans);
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
        public DataTable ComboGrupo()
        {
            OracleParameter[] parametros = new OracleParameter[] {
            OracleDataAccess.CreateParameter("P_SCA_GRUPO", OracleDbType.RefCursor,-1,ParameterDirection.Output ,null)};
            DataTable dt = OracleDataAccess.ExecuteDataTable("GEOSIGA.PKG_SCA_GRUPO.SP_LIST", parametros);
            return dt;
        }
        public DataTable ListaUsrGrupo(string pNome)
        {
            OracleParameter[] parametros = new OracleParameter[] {
            OracleDataAccess.CreateParameter("P_COD_GRUPO", OracleDbType.Varchar2,100, ParameterDirection.Input, pNome)
            ,OracleDataAccess.CreateParameter("P_SCA_GRUPO", OracleDbType.RefCursor,-1,ParameterDirection.Output ,null)};
            DataTable dt = OracleDataAccess.ExecuteDataTable("GEOSIGA.PKG_SCA_GRUPO.SP_LIST_USR", parametros);
            return dt;
        }

    }
}