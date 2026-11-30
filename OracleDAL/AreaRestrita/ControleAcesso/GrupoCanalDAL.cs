using System;
using System.Data;
using Oracle.ManagedDataAccess.Client;
using PortalSiga.OracleDAL;

namespace PortalSiga.OracleDAL.AreaRestrita.ControleAcesso
{
    public class GrupoCanalDAL
    {
        public void Incluir_Grupo_Canal(string pGrupo, string pCanal)
        {
            OracleConnection conn = OracleDataAccess.GetOracleConnection();
            conn.Open();
            OracleTransaction trans = conn.BeginTransaction();

            try
            {
                OracleParameter[] paramGrupos = new OracleParameter[] {
                OracleDataAccess.CreateParameter("P_COD_GRUPO", OracleDbType.Varchar2,50, ParameterDirection.Input, pGrupo)
                ,OracleDataAccess.CreateParameter("P_COD_CANAL", OracleDbType.Varchar2,50, ParameterDirection.Input, pCanal)};
                OracleDataAccess.ExecuteNonQuery("GEOSIGA.PKG_SCA_GRUPO_CANAL.SP_INSERT_GRUPO_CANAL", paramGrupos, conn, trans);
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
        public void Excluir_Grupo_Canal(string pGrupo, string pCanal)
        {
            OracleConnection conn = OracleDataAccess.GetOracleConnection();
            conn.Open();
            OracleTransaction trans = conn.BeginTransaction();

            try
            {
                OracleParameter[] parametros = new OracleParameter[] {
                OracleDataAccess.CreateParameter("P_COD_GRUPO", OracleDbType.Varchar2,50, ParameterDirection.Input, pGrupo)
                ,OracleDataAccess.CreateParameter("P_COD_CANAL", OracleDbType.Varchar2,50, ParameterDirection.Input, pCanal)};
                OracleDataAccess.ExecuteNonQuery("GEOSIGA.PKG_SCA_GRUPO_CANAL.SP_DELETE_GRUPO_CANAL", parametros);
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
        public void Excluir(string pGrupo)
        {
            OracleParameter[] parametros = new OracleParameter[] {
            OracleDataAccess.CreateParameter("P_COD_GRUPO", OracleDbType.Varchar2, 50, ParameterDirection.Input, pGrupo)};
            OracleDataAccess.ExecuteNonQuery("GEOSIGA.PKG_SCA_GRUPO_CANAL.SP_DELETE", parametros);
        }
        public DataTable Listar()
        {
            OracleParameter[] parametros = new OracleParameter[] {
            OracleDataAccess.CreateParameter("P_SCA_GRUPO_CANAL", OracleDbType.RefCursor,-1,ParameterDirection.Output ,null)};
            DataTable dtGrupo = OracleDataAccess.ExecuteDataTable("GEOSIGA.PKG_SCA_GRUPO_CANAL.SP_LISTAR", parametros);
            return dtGrupo;
        }
        public DataTable Grupo_Canal_Nao_Associado(string pGrupo)
        {
            OracleParameter[] parametros = new OracleParameter[] {
            OracleDataAccess.CreateParameter("P_COD_GRUPO", OracleDbType.Varchar2, 50, ParameterDirection.Input, pGrupo)
            ,OracleDataAccess.CreateParameter("P_SCA_GRUPO_CANAL", OracleDbType.RefCursor, -1, ParameterDirection.Output, null)};

            DataTable dtUsuario = OracleDataAccess.ExecuteDataTable("GEOSIGA.PKG_SCA_GRUPO_CANAL.SP_GRUPO_CANAL_NAO_ASSOCIADO", parametros);
            return dtUsuario;
        }
        public DataTable Grupo_Canal_Associado(string pGrupo)
        {
            OracleParameter[] parametros = new OracleParameter[] {
            OracleDataAccess.CreateParameter("P_COD_GRUPO", OracleDbType.Varchar2, 50, ParameterDirection.Input, pGrupo)
            ,OracleDataAccess.CreateParameter("P_SCA_GRUPO_CANAL", OracleDbType.RefCursor, -1, ParameterDirection.Output, null)};

            DataTable dtUsuario = OracleDataAccess.ExecuteDataTable("GEOSIGA.PKG_SCA_GRUPO_CANAL.SP_GRUPO_CANAL_ASSOCIADO", parametros);
            return dtUsuario;
        }



    }
}