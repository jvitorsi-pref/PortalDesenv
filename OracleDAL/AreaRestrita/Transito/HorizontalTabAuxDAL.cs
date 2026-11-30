using PortalSiga.Model.AreaRestrita.Transito;
using System.Data;
using Oracle.ManagedDataAccess.Client;
using PortalSiga.OracleDAL;
using System;

namespace PortalSiga.OracleDAL.AreaRestrita.Transito
{
    public class HorizontalTabAuxDAL
    {
        public DataTable Listar(string pTpoTabela)
        {
            OracleParameter[] parametros = new OracleParameter[] {
            OracleDataAccess.CreateParameter("P_TPO_TABELA", OracleDbType.Int32, 50, ParameterDirection.Input, Convert.ToInt32(pTpoTabela))
            ,OracleDataAccess.CreateParameter("P_MUR_SINALIZ_HORIZONTAL", OracleDbType.RefCursor,-1,ParameterDirection.Output ,null)};
            DataTable dtLista = OracleDataAccess.ExecuteDataTable("GEOSIGA.PKG_MUR_SINALIZ_HORIZONTAL.SP_SEARCH_AUX", parametros);
            return dtLista;
        }
        public HorizontalTabAuxInfo Selecionar(string pTpoTabela, string pCodigo)
        {
            OracleParameter[] parametros = new OracleParameter[] {
            OracleDataAccess.CreateParameter("P_TPO_TABELA", OracleDbType.Int32, 50, ParameterDirection.Input, Convert.ToInt32(pTpoTabela))
            ,OracleDataAccess.CreateParameter("P_CODIGO", OracleDbType.Int32, 50, ParameterDirection.Input, Convert.ToInt32(pCodigo))
            ,OracleDataAccess.CreateParameter("P_MUR_SINALIZ_HORIZONTAL", OracleDbType.RefCursor, -1, ParameterDirection.Output, null)};
            DataTable dt = OracleDataAccess.ExecuteDataTable("GEOSIGA.PKG_MUR_SINALIZ_HORIZONTAL.SP_SELECT_AUX", parametros);

            if (dt.Rows.Count > 0)
            {
                DataRow dr = dt.Rows[0];
                return new HorizontalTabAuxInfo(dr["ID"].ToString()
                                            , dr["DSC_NOME"].ToString());
            }
            else
            {
                return null;
            }
        }
        public void Alterar(HorizontalTabAuxInfo Info, string pTpoTabela)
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
                OracleDataAccess.ExecuteNonQuery("GEOSIGA.PKG_MUR_SINALIZ_HORIZONTAL.SP_UPDATE_AUX", parametros, conn, trans);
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
        public void Incluir(HorizontalTabAuxInfo Info, string pTpoTabela)
        {
            OracleConnection conn = OracleDataAccess.GetOracleConnection();
            conn.Open();
            OracleTransaction trans = conn.BeginTransaction();

            try
            {
                OracleParameter[] parametros = new OracleParameter[] {
                OracleDataAccess.CreateParameter("P_TPO_TABELA", OracleDbType.Int32,100, ParameterDirection.Input, Convert.ToInt32(pTpoTabela))
                ,OracleDataAccess.CreateParameter("P_NOME", OracleDbType.Varchar2,100, ParameterDirection.Input, Info.Nome)};
                OracleDataAccess.ExecuteNonQuery("GEOSIGA.PKG_MUR_SINALIZ_HORIZONTAL.SP_INSERT_AUX", parametros, conn, trans);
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
        public void Excluir(string pId, string pTpoTabela, string pValor)
        {
            OracleConnection conn = OracleDataAccess.GetOracleConnection();
            conn.Open();
            OracleTransaction trans = conn.BeginTransaction();

            try
            {
                OracleParameter[] parametros = new OracleParameter[] {
                OracleDataAccess.CreateParameter("P_TPO_TABELA", OracleDbType.Int32,100, ParameterDirection.Input, Convert.ToInt32(pTpoTabela))
                ,OracleDataAccess.CreateParameter("P_CODIGO", OracleDbType.Int32,100, ParameterDirection.Input, Convert.ToInt32(pId))
                ,OracleDataAccess.CreateParameter("P_VALOR", OracleDbType.Varchar2,100, ParameterDirection.Input, pValor)};
                OracleDataAccess.ExecuteNonQuery("GEOSIGA.PKG_MUR_SINALIZ_HORIZONTAL.SP_DELETE_AUX", parametros, conn, trans);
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