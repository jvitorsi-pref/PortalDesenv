using System;
using System.Data;
using Oracle.ManagedDataAccess.Client;
using PortalSiga.OracleDAL;

namespace PortalSiga.OracleDAL.AreaRestrita.ControleAcesso
{
    public class UsuarioGrupoDAL
    {
        public void Incluir_Usuario_Grupo(string pEmail, string pGrupo)
        {
            OracleConnection conn = OracleDataAccess.GetOracleConnection();
            conn.Open();
            OracleTransaction trans = conn.BeginTransaction();
            try
            {
                OracleParameter[] paramGrupos = new OracleParameter[] {
                OracleDataAccess.CreateParameter("P_DSC_EMAIL", OracleDbType.Varchar2,500, ParameterDirection.Input, pEmail)
                ,OracleDataAccess.CreateParameter("P_COD_GRUPO", OracleDbType.Varchar2,50, ParameterDirection.Input,pGrupo)};
                OracleDataAccess.ExecuteNonQuery("GEOSIGA.PKG_SCA_USUARIO_GRUPO.SP_INSERT_USUARIO_GRUPO", paramGrupos, conn, trans);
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
        public void Excluir_Usuario_Grupo(string pEmail, string pGrupo)
        {
            OracleConnection conn = OracleDataAccess.GetOracleConnection();
            conn.Open();
            OracleTransaction trans = conn.BeginTransaction();
            try
            {
                OracleParameter[] parametros = new OracleParameter[] {
                OracleDataAccess.CreateParameter("P_DSC_EMAIL", OracleDbType.Varchar2,500, ParameterDirection.Input, pEmail)
                ,OracleDataAccess.CreateParameter("P_COD_GRUPO", OracleDbType.Varchar2,50, ParameterDirection.Input,pGrupo)};
                OracleDataAccess.ExecuteNonQuery("GEOSIGA.PKG_SCA_USUARIO_GRUPO.SP_DELETE_USUARIO_GRUPO", parametros);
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
        public DataTable Usuario_Grupo(string pEmail)
        {
            OracleParameter[] parametros = new OracleParameter[] {
            OracleDataAccess.CreateParameter("P_DSC_EMAIL", OracleDbType.Varchar2, 500, ParameterDirection.Input, pEmail)
           ,OracleDataAccess.CreateParameter("P_SCA_USUARIO_GRUPO", OracleDbType.RefCursor, -1, ParameterDirection.Output, null)};
            DataTable dtUsuario = OracleDataAccess.ExecuteDataTable("GEOSIGA.PKG_SCA_USUARIO_GRUPO.SP_SELECT_GRUPO", parametros);
            return dtUsuario;
        }
        public DataTable Usuario_Grupo_Nao_Associado(string pEmail)
        {
            OracleParameter[] parametros = new OracleParameter[] {
            OracleDataAccess.CreateParameter("P_DSC_EMAIL", OracleDbType.Varchar2, 500, ParameterDirection.Input, pEmail)
            ,OracleDataAccess.CreateParameter("P_SCA_USUARIO_GRUPO", OracleDbType.RefCursor, -1, ParameterDirection.Output, null)};

            DataTable dtUsuario = OracleDataAccess.ExecuteDataTable("GEOSIGA.PKG_SCA_USUARIO_GRUPO.SP_USUARIO_GRUPO_NAO_ASSOCIADO", parametros);
            return dtUsuario;
        }
        public DataTable Usuario_Grupo_Associado(string pEmail)
        {
            OracleParameter[] parametros = new OracleParameter[] {
            OracleDataAccess.CreateParameter("P_DSC_EMAIL", OracleDbType.Varchar2, 500, ParameterDirection.Input, pEmail)
            ,OracleDataAccess.CreateParameter("P_SCA_USUARIO_GRUPO", OracleDbType.RefCursor, -1, ParameterDirection.Output, null)};

            DataTable dtUsuario = OracleDataAccess.ExecuteDataTable("GEOSIGA.PKG_SCA_USUARIO_GRUPO.SP_USUARIO_GRUPO_ASSOCIADO", parametros);
            return dtUsuario;
        }


    }
}