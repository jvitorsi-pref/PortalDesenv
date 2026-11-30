using System;
using System.Data;
using Oracle.ManagedDataAccess.Client;
using PortalSiga.Model.AreaRestrita.Metadados;

namespace PortalSiga.OracleDAL.AreaRestrita.Metadados
{
    public class TemaDAL
    {
        public TemaInfo Selecionar(string pCodigo)
        {
            OracleParameter[] parametros = new OracleParameter[] {
            OracleDataAccess.CreateParameter("P_ID", OracleDbType.Int32, 20, ParameterDirection.Input, Convert.ToInt32(pCodigo))
            ,OracleDataAccess.CreateParameter("P_CTL_TEMA", OracleDbType.RefCursor, -1, ParameterDirection.Output, null)};
            DataTable dt = OracleDataAccess.ExecuteDataTable("GEOSIGA.PKG_CTL_TEMA.SP_SELECT", parametros);

            if (dt.Rows.Count > 0)
            {
                DataRow dr = dt.Rows[0];
                return new TemaInfo(dr["ID"].ToString()
                                  , dr["NOME"].ToString()
                                  , dr["ATIVO"].ToString());
            }
            else
            {
                return null;
            }
        }
        public void Incluir(TemaInfo Info)
        {
            OracleConnection conn = OracleDataAccess.GetOracleConnection();
            conn.Open();
            OracleTransaction trans = conn.BeginTransaction();

            try
            {
                OracleParameter[] parametros = new OracleParameter[] {
                OracleDataAccess.CreateParameter("P_NOME", OracleDbType.Varchar2,150, ParameterDirection.Input, Info.Nome)
                ,OracleDataAccess.CreateParameter("P_ATIVO", OracleDbType.Varchar2,10, ParameterDirection.Input, Info.Ativo)};
                OracleDataAccess.ExecuteNonQuery("GEOSIGA.PKG_CTL_TEMA.SP_INSERT", parametros, conn, trans);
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
        public void Alterar(TemaInfo Info)
        {
            OracleConnection conn = OracleDataAccess.GetOracleConnection();
            conn.Open();
            OracleTransaction trans = conn.BeginTransaction();

            try
            {
                OracleParameter[] parametros = new OracleParameter[] {
                OracleDataAccess.CreateParameter("P_ID", OracleDbType.Varchar2,60, ParameterDirection.Input, Info.Codigo)
                ,OracleDataAccess.CreateParameter("P_NOME", OracleDbType.Varchar2,150, ParameterDirection.Input, Info.Nome)
                ,OracleDataAccess.CreateParameter("P_ATIVO", OracleDbType.Varchar2,10, ParameterDirection.Input, Info.Ativo)};
                OracleDataAccess.ExecuteNonQuery("GEOSIGA.PKG_CTL_TEMA.SP_UPDATE", parametros, conn, trans);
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
            OracleDataAccess.ExecuteNonQuery("GEOSIGA.PKG_CTL_TEMA.SP_DELETE", parametros);
        }
        public DataTable Listar()
        {
            OracleParameter[] parametros = new OracleParameter[] {
            OracleDataAccess.CreateParameter("P_CTL_TEMA", OracleDbType.RefCursor, -1, ParameterDirection.Output, null)};
            DataTable dt = OracleDataAccess.ExecuteDataTable("GEOSIGA.PKG_CTL_TEMA.SP_LIST", parametros);
            return dt;
        }
        public DataTable Pesquisar(string pNome)
        {
            OracleParameter[] parametros = new OracleParameter[] {
            OracleDataAccess.CreateParameter("P_NOME", OracleDbType.Varchar2, 200, ParameterDirection.Input, pNome)
            ,OracleDataAccess.CreateParameter("P_CTL_TEMA", OracleDbType.RefCursor, -1, ParameterDirection.Output, null)};
            DataTable dt = OracleDataAccess.ExecuteDataTable("GEOSIGA.PKG_CTL_TEMA.SP_SEARCH", parametros);
            return dt;
        }
        public DataTable ComboTema()
        {
            OracleParameter[] parametros = new OracleParameter[] {
            OracleDataAccess.CreateParameter("P_CTL_TEMA", OracleDbType.RefCursor, -1, ParameterDirection.Output, null)};
            DataTable dt = OracleDataAccess.ExecuteDataTable("GEOSIGA.PKG_CTL_TEMA.SP_COMBO_TEMA", parametros);
            return dt;
        }
        public DataTable ComboTemaAtivo()
        {
            OracleParameter[] parametros = new OracleParameter[] {
            OracleDataAccess.CreateParameter("P_CTL_TEMA", OracleDbType.RefCursor, -1, ParameterDirection.Output, null)};
            DataTable dt = OracleDataAccess.ExecuteDataTable("GEOSIGA.PKG_CTL_TEMA.SP_COMBO_TEMA_ATIVO", parametros);
            return dt;
        }
    }
}