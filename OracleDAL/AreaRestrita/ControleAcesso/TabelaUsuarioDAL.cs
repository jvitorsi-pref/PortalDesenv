using Oracle.ManagedDataAccess.Client;
using PortalSiga.Model.AreaRestrita.ControleAcesso;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;

namespace PortalSiga.OracleDAL.AreaRestrita.ControleAcesso
{
    public class TabelaUsuarioDAL
    {
        public DataTable ListarViewsTablePorUsr(string pUsuario)
        {
            OracleParameter[] parametros = new OracleParameter[] {
            OracleDataAccess.CreateParameter("P_NOM_USUARIO", OracleDbType.Varchar2, 100, ParameterDirection.Input, pUsuario)
             ,OracleDataAccess.CreateParameter("P_GEO_FUN_GEOSIGA", OracleDbType.RefCursor, -1, ParameterDirection.Output, null)};
            DataTable dtUsuario = OracleDataAccess.ExecuteDataTable("GEO.PKG_GEO_FUN_GEOSIGA.SP_TABELAS_VIEWS_USUARIO", parametros);
            return dtUsuario;
        }

        public DataTable ListarViews()
        {
            OracleParameter[] parametros = new OracleParameter[] {
            OracleDataAccess.CreateParameter("P_SCA_USUARIO_BANCO_DADOS", OracleDbType.RefCursor, -1, ParameterDirection.Output, null)};
            DataTable dtUsuario = OracleDataAccess.ExecuteDataTable("GEOSIGA.PKG_SCA_USUARIO_BANCO_DADOS.SP_COMBO_VIEWS", parametros);
            return dtUsuario;
        }
        public DataTable ListarTables()
        {
            OracleParameter[] parametros = new OracleParameter[] {
            OracleDataAccess.CreateParameter("P_SCA_USUARIO_BANCO_DADOS", OracleDbType.RefCursor, -1, ParameterDirection.Output, null)};
            DataTable dtUsuario = OracleDataAccess.ExecuteDataTable("GEOSIGA.PKG_SCA_USUARIO_BANCO_DADOS.SP_COMBO_TABLES", parametros);
            return dtUsuario;
        }
        public void DarAcesso(TabelaUsuarioInfo Info)
        {
            OracleConnection conn = OracleDataAccess.GetOracleConnection();
            conn.Open();
            OracleTransaction trans = conn.BeginTransaction();

            try
            {
                OracleParameter[] parametros = new OracleParameter[] {
                 OracleDataAccess.CreateParameter("P_TPO_OPERACAO", OracleDbType.Varchar2,10, ParameterDirection.Input, Info.TpoOperacao)
                ,OracleDataAccess.CreateParameter("P_TABELA_NOME", OracleDbType.Varchar2,500, ParameterDirection.Input, Info.NomeTabela)
                ,OracleDataAccess.CreateParameter("P_COD_USR_QGIS", OracleDbType.Varchar2,200,ParameterDirection.Input,Info.CodigoQGIS)};
                OracleDataAccess.ExecuteNonQuery("GEOSIGA.PKG_SCA_USUARIO_BANCO_DADOS.SP_GRANT_USER_TABLE_VIEW", parametros, conn, trans);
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
        public void RevogarAcesso(TabelaUsuarioInfo Info)
        {
            OracleConnection conn = OracleDataAccess.GetOracleConnection();
            conn.Open();
            OracleTransaction trans = conn.BeginTransaction();

            try
            {
                OracleParameter[] parametros = new OracleParameter[] {
                 OracleDataAccess.CreateParameter("P_TPO_OPERACAO", OracleDbType.Varchar2,10, ParameterDirection.Input, Info.TpoOperacao)
                ,OracleDataAccess.CreateParameter("P_TABELA_NOME", OracleDbType.Varchar2,500, ParameterDirection.Input, Info.NomeTabela)
                ,OracleDataAccess.CreateParameter("P_COD_USR_QGIS", OracleDbType.Varchar2,200,ParameterDirection.Input,Info.CodigoQGIS)};
                OracleDataAccess.ExecuteNonQuery("GEOSIGA.PKG_SCA_USUARIO_BANCO_DADOS.SP_REVOKE_USER_TABLE_VIEW", parametros, conn, trans);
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