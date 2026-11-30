using PortalSiga.Model.AreaRestrita.Transito;
using System.Data;
using Oracle.ManagedDataAccess.Client;
using System;

namespace PortalSiga.OracleDAL.AreaRestrita.Transito
{
    public class SemaforoTabAuxDAL
    {
        public DataTable Listar(string pTpoTabela)
        {
            OracleParameter[] parametros = new OracleParameter[] {
            OracleDataAccess.CreateParameter("P_TPO_TABELA", OracleDbType.Int32, 50, ParameterDirection.Input, Convert.ToInt32(pTpoTabela))
            ,OracleDataAccess.CreateParameter("P_MUR_SEMAF_TAB_AUX", OracleDbType.RefCursor,-1,ParameterDirection.Output ,null)};
            DataTable dtLista = OracleDataAccess.ExecuteDataTable("GEOSIGA.PKG_MUR_SEMAF_TABELAS_AUX.SP_SEARCH", parametros);
            return dtLista;
        }
        public SemaforoTabAuxInfo Selecionar(string pTpoTabela, string pCodigo)
        {
            OracleParameter[] parametros = new OracleParameter[] {
            OracleDataAccess.CreateParameter("P_TPO_TABELA", OracleDbType.Int32, 50, ParameterDirection.Input, Convert.ToInt32(pTpoTabela))
            ,OracleDataAccess.CreateParameter("P_CODIGO", OracleDbType.Int32, 50, ParameterDirection.Input, Convert.ToInt32(pCodigo))
            ,OracleDataAccess.CreateParameter("P_MUR_SEMAF_TAB_AUX", OracleDbType.RefCursor, -1, ParameterDirection.Output, null)};
            DataTable dt = OracleDataAccess.ExecuteDataTable("GEOSIGA.PKG_MUR_SEMAF_TABELAS_AUX.SP_SELECT", parametros);

            if (dt.Rows.Count > 0)
            {
                DataRow dr = dt.Rows[0];
                return new SemaforoTabAuxInfo(dr["CODIGO"].ToString()
                                            , dr["NOME"].ToString());
            }
            else
            {
                return null;
            }
        }
        public void Alterar(SemaforoTabAuxInfo Info, string pTpoTabela)
        {
            OracleConnection conn = OracleDataAccess.GetOracleConnection();
            conn.Open();
            OracleTransaction trans = conn.BeginTransaction();

            try
            {
                OracleParameter[] parametros = new OracleParameter[] {
                OracleDataAccess.CreateParameter("P_TPO_TABELA", OracleDbType.Int32,100, ParameterDirection.Input, Convert.ToInt32(pTpoTabela))
                ,OracleDataAccess.CreateParameter("P_CODIGO", OracleDbType.Int32,100, ParameterDirection.Input, Convert.ToInt32(Info.Codigo))
                ,OracleDataAccess.CreateParameter("P_NOME", OracleDbType.Varchar2,100, ParameterDirection.Input, Info.Nome)};
                OracleDataAccess.ExecuteNonQuery("GEOSIGA.PKG_MUR_SEMAF_TABELAS_AUX.SP_UPDATE", parametros, conn, trans);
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
        public void Incluir(SemaforoTabAuxInfo Info, string pTpoTabela)
        {
            OracleConnection conn = OracleDataAccess.GetOracleConnection();
            conn.Open();
            OracleTransaction trans = conn.BeginTransaction();

            try
            {
                OracleParameter[] parametros = new OracleParameter[] {
                OracleDataAccess.CreateParameter("P_TPO_TABELA", OracleDbType.Int32,100, ParameterDirection.Input, Convert.ToInt32(pTpoTabela))
                ,OracleDataAccess.CreateParameter("P_NOME", OracleDbType.Varchar2,100, ParameterDirection.Input, Info.Nome)};
                OracleDataAccess.ExecuteNonQuery("GEOSIGA.PKG_MUR_SEMAF_TABELAS_AUX.SP_INSERT", parametros, conn, trans);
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