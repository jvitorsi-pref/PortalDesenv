using System;
using System.Data;
using Oracle.ManagedDataAccess.Client;
using PortalSiga.OracleDAL;
using PortalSiga.Model.AreaRestrita.Metadados;

namespace PortalSiga.OracleDAL.AreaRestrita.Metadados
{
    public class FuncaoResponsavelDAL
    {
        public FuncaoResponsavelInfo Selecionar(string pCodigo)
        {
            OracleParameter[] parametros = new OracleParameter[] {
            OracleDataAccess.CreateParameter("P_ID", OracleDbType.Int32, 20, ParameterDirection.Input, Convert.ToInt32(pCodigo))
            ,OracleDataAccess.CreateParameter("P_CTL_FUNCAO_RESPONSAVEL", OracleDbType.RefCursor, -1, ParameterDirection.Output, null)};
            DataTable dt = OracleDataAccess.ExecuteDataTable("GEOSIGA.PKG_CTL_FUNCAO_RESPONSAVEL.SP_SELECT", parametros);

            if (dt.Rows.Count > 0)
            {
                DataRow dr = dt.Rows[0];
                return new FuncaoResponsavelInfo(dr["ID"].ToString()
                                                  , dr["FUNCAO"].ToString()
                                                  , dr["DESCRICAO"].ToString());
            }
            else
            {
                return null;
            }
        }
        public void Incluir(FuncaoResponsavelInfo Info)
        {
            OracleConnection conn = OracleDataAccess.GetOracleConnection();
            conn.Open();
            OracleTransaction trans = conn.BeginTransaction();

            try
            {
                OracleParameter[] parametros = new OracleParameter[] {
                OracleDataAccess.CreateParameter("P_FUNCAO", OracleDbType.Varchar2,1000, ParameterDirection.Input, Info.Funcao)
                ,OracleDataAccess.CreateParameter("P_DESCRICAO", OracleDbType.Varchar2,1000, ParameterDirection.Input, Info.Descricao)};
                OracleDataAccess.ExecuteNonQuery("GEOSIGA.PKG_CTL_FUNCAO_RESPONSAVEL.SP_INSERT", parametros, conn, trans);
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
        public void Alterar(FuncaoResponsavelInfo Info)
        {
            OracleConnection conn = OracleDataAccess.GetOracleConnection();
            conn.Open();
            OracleTransaction trans = conn.BeginTransaction();

            try
            {
                OracleParameter[] parametros = new OracleParameter[] {
                OracleDataAccess.CreateParameter("P_ID", OracleDbType.Varchar2,60, ParameterDirection.Input, Info.Codigo)
                ,OracleDataAccess.CreateParameter("P_FUNCAO", OracleDbType.Varchar2,1000, ParameterDirection.Input, Info.Funcao)
                ,OracleDataAccess.CreateParameter("P_DESCRICAO", OracleDbType.Varchar2,1000, ParameterDirection.Input, Info.Descricao)};
                OracleDataAccess.ExecuteNonQuery("GEOSIGA.PKG_CTL_FUNCAO_RESPONSAVEL.SP_UPDATE", parametros, conn, trans);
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
            OracleDataAccess.ExecuteNonQuery("GEOSIGA.PKG_CTL_FUNCAO_RESPONSAVEL.SP_DELETE", parametros);
        }
        public DataTable Listar()
        {
            OracleParameter[] parametros = new OracleParameter[] {
            OracleDataAccess.CreateParameter("P_CTL_FUNCAO_RESPONSAVEL", OracleDbType.RefCursor, -1, ParameterDirection.Output, null)};
            DataTable dt = OracleDataAccess.ExecuteDataTable("GEOSIGA.PKG_CTL_FUNCAO_RESPONSAVEL.SP_LIST", parametros);
            return dt;
        }
        public DataTable Pesquisar(string pNome)
        {
            OracleParameter[] parametros = new OracleParameter[] {
            OracleDataAccess.CreateParameter("P_NOME", OracleDbType.Varchar2, 200, ParameterDirection.Input, pNome)
            ,OracleDataAccess.CreateParameter("P_CTL_FUNCAO_RESPONSAVEL", OracleDbType.RefCursor, -1, ParameterDirection.Output, null)};
            DataTable dt = OracleDataAccess.ExecuteDataTable("GEOSIGA.PKG_CTL_FUNCAO_RESPONSAVEL.SP_SEARCH", parametros);
            return dt;
        }
        public DataTable ComboFuncaoResp()
        {
            OracleParameter[] parametros = new OracleParameter[] {
            OracleDataAccess.CreateParameter("P_CTL_FUNCAO_RESPONSAVEL", OracleDbType.RefCursor, -1, ParameterDirection.Output, null)};
            DataTable dt = OracleDataAccess.ExecuteDataTable("GEOSIGA.PKG_CTL_FUNCAO_RESPONSAVEL.SP_COMBO_FUNCAO_RESP", parametros);
            return dt;
        }
    }
}