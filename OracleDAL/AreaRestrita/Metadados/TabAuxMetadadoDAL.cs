using PortalSiga.Model.AreaRestrita.Metadados;
using System.Data;
using Oracle.ManagedDataAccess.Client;
using System;

namespace PortalSiga.OracleDAL.AreaRestrita.Metadados
{
    public class TabAuxMetadadoDAL
    {
        public DataTable Listar(string pTpoTabela)
        {
            OracleParameter[] parametros = new OracleParameter[] {
            OracleDataAccess.CreateParameter("P_TPO_TABELA", OracleDbType.Int32, 50, ParameterDirection.Input, Convert.ToInt32(pTpoTabela))
            ,OracleDataAccess.CreateParameter("P_CTL_CATEG_TEMA_METADADOS", OracleDbType.RefCursor,-1,ParameterDirection.Output ,null)};
            DataTable dtLista = OracleDataAccess.ExecuteDataTable("GEOSIGA.PKG_CTL_TABELA_AUX_METADADO.SP_LIST_AUX", parametros);
            return dtLista;
        }
        public TabAuxMetadadoInfo Selecionar(string pTpoTabela, string pCodigo)
        {
            OracleParameter[] parametros = new OracleParameter[] {
            OracleDataAccess.CreateParameter("P_TPO_TABELA", OracleDbType.Int32, 50, ParameterDirection.Input, Convert.ToInt32(pTpoTabela))
            ,OracleDataAccess.CreateParameter("P_CODIGO", OracleDbType.Int32, 50, ParameterDirection.Input, Convert.ToInt32(pCodigo))
            ,OracleDataAccess.CreateParameter("P_CTL_CATEG_TEMA_METADADOS", OracleDbType.RefCursor, -1, ParameterDirection.Output, null)};
            DataTable dt = OracleDataAccess.ExecuteDataTable("GEOSIGA.PKG_CTL_TABELA_AUX_METADADO.SP_SELECT_AUX", parametros);

            if (dt.Rows.Count > 0)
            {
                DataRow dr = dt.Rows[0];
                return new TabAuxMetadadoInfo(dr["ID"].ToString()
                                            , dr["DSC_CAMPO"].ToString()
                                            , dr["DSC_SEGUNDO_CAMPO"].ToString());
            }
            else
            {
                return null;
            }
        }
        public void Alterar(TabAuxMetadadoInfo Info, string pTpoTabela)
        {
            OracleConnection conn = OracleDataAccess.GetOracleConnection();
            conn.Open();
            OracleTransaction trans = conn.BeginTransaction();

            try
            {
                OracleParameter[] parametros = new OracleParameter[] {
                OracleDataAccess.CreateParameter("P_TPO_TABELA", OracleDbType.Int32,100, ParameterDirection.Input, Convert.ToInt32(pTpoTabela))
                ,OracleDataAccess.CreateParameter("P_CODIGO", OracleDbType.Int32,100, ParameterDirection.Input, Convert.ToInt32(Info.Id))
                ,OracleDataAccess.CreateParameter("P_DSC_CAMPO", OracleDbType.Varchar2,100, ParameterDirection.Input, Info.Campo)
                ,OracleDataAccess.CreateParameter("P_DSC_SEGUNDO_CAMPO", OracleDbType.Varchar2,100, ParameterDirection.Input, Info.SegundoCampo)};
                OracleDataAccess.ExecuteNonQuery("GEOSIGA.PKG_CTL_TABELA_AUX_METADADO.SP_UPDATE_AUX", parametros, conn, trans);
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
        public void Incluir(TabAuxMetadadoInfo Info, string pTpoTabela)
        {
            OracleConnection conn = OracleDataAccess.GetOracleConnection();
            conn.Open();
            OracleTransaction trans = conn.BeginTransaction();

            try
            {
                OracleParameter[] parametros = new OracleParameter[] {
                OracleDataAccess.CreateParameter("P_TPO_TABELA", OracleDbType.Int32,100, ParameterDirection.Input, Convert.ToInt32(pTpoTabela))
                ,OracleDataAccess.CreateParameter("P_DSC_CAMPO", OracleDbType.Varchar2,100, ParameterDirection.Input, Info.Campo)
                ,OracleDataAccess.CreateParameter("P_DSC_SEGUNDO_CAMPO", OracleDbType.Varchar2,100, ParameterDirection.Input, Info.SegundoCampo)};
                OracleDataAccess.ExecuteNonQuery("GEOSIGA.PKG_CTL_TABELA_AUX_METADADO.SP_INSERT_AUX", parametros, conn, trans);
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
        public void Excluir(string pTpoTabela, string pCodigo)
        {
            OracleParameter[] parametros = new OracleParameter[] {
            OracleDataAccess.CreateParameter("P_TPO_TABELA", OracleDbType.Int32,100, ParameterDirection.Input, Convert.ToInt32(pTpoTabela))
            ,OracleDataAccess.CreateParameter("P_ID", OracleDbType.Int32, 20, ParameterDirection.Input, Convert.ToInt32(pCodigo))};
            OracleDataAccess.ExecuteNonQuery("GEOSIGA.PKG_CTL_TABELA_AUX_METADADO.SP_DELETE_AUX", parametros);

        }
    }
}