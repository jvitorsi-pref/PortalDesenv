using System;
using System.Data;
using Oracle.ManagedDataAccess.Client;
using PortalSiga.OracleDAL;
using PortalSiga.Model.AreaRestrita.Metadados;

namespace PortalSiga.OracleDAL.AreaRestrita.Metadados
{
    public class CitacaoDAL
    {
        public CitacaoInfo Selecionar(string pCodigo)
        {
            OracleParameter[] parametros = new OracleParameter[] {
            OracleDataAccess.CreateParameter("P_ID", OracleDbType.Int32, 20, ParameterDirection.Input, Convert.ToInt32(pCodigo))
            ,OracleDataAccess.CreateParameter("P_CTL_CITACAO", OracleDbType.RefCursor, -1, ParameterDirection.Output, null)};
            DataTable dt = OracleDataAccess.ExecuteDataTable("GEOSIGA.PKG_CTL_CITACAO.SP_SELECT", parametros);

            if (dt.Rows.Count > 0)
            {
                DataRow dr = dt.Rows[0];
                return new CitacaoInfo(dr["ID"].ToString()
                                     , dr["DATA"].ToString()
                                     , dr["RESUMO"].ToString()
                                     , dr["TITULO"].ToString()
                                     , dr["ID_TIPO_DATA"].ToString());
            }
            else
            {
                return null;
            }
        }
        public void Incluir(CitacaoInfo Info)
        {
            OracleConnection conn = OracleDataAccess.GetOracleConnection();
            conn.Open();
            OracleTransaction trans = conn.BeginTransaction();

            try
            {
                OracleParameter[] parametros = new OracleParameter[] {
                OracleDataAccess.CreateParameter("P_DATA", OracleDbType.Varchar2,10, ParameterDirection.Input, Info.Data)
                ,OracleDataAccess.CreateParameter("P_RESUMO", OracleDbType.Varchar2,1000, ParameterDirection.Input, Info.Resumo)
                ,OracleDataAccess.CreateParameter("P_TITULO", OracleDbType.Varchar2,100, ParameterDirection.Input, Info.Titulo)
                ,OracleDataAccess.CreateParameter("P_ID_TIPO_DATA", OracleDbType.Varchar2,10, ParameterDirection.Input, Info.CodTipoDAta)};
                OracleDataAccess.ExecuteNonQuery("GEOSIGA.PKG_CTL_CITACAO.SP_INSERT", parametros, conn, trans);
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
        public void Alterar(CitacaoInfo Info)
        {
            OracleConnection conn = OracleDataAccess.GetOracleConnection();
            conn.Open();
            OracleTransaction trans = conn.BeginTransaction();

            try
            {
                OracleParameter[] parametros = new OracleParameter[] {
                OracleDataAccess.CreateParameter("P_ID", OracleDbType.Varchar2,10, ParameterDirection.Input, Info.Codigo)
                ,OracleDataAccess.CreateParameter("P_DATA", OracleDbType.Varchar2,10, ParameterDirection.Input, Info.Data)
                ,OracleDataAccess.CreateParameter("P_RESUMO", OracleDbType.Varchar2,1000, ParameterDirection.Input, Info.Resumo)
                ,OracleDataAccess.CreateParameter("P_TITULO", OracleDbType.Varchar2,100, ParameterDirection.Input, Info.Titulo)
                ,OracleDataAccess.CreateParameter("P_ID_TIPO_DATA", OracleDbType.Varchar2,10, ParameterDirection.Input, Info.CodTipoDAta)};
                OracleDataAccess.ExecuteNonQuery("GEOSIGA.PKG_CTL_CITACAO.SP_UPDATE", parametros, conn, trans);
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
            OracleDataAccess.ExecuteNonQuery("GEOSIGA.PKG_CTL_CITACAO.SP_DELETE", parametros);
        }
        public DataTable Listar()
        {
            OracleParameter[] parametros = new OracleParameter[] {
            OracleDataAccess.CreateParameter("P_CTL_CITACAO", OracleDbType.RefCursor, -1, ParameterDirection.Output, null)};
            DataTable dt = OracleDataAccess.ExecuteDataTable("GEOSIGA.PKG_CTL_CITACAO.SP_LIST", parametros);
            return dt;
        }
        public DataTable Pesquisar(string pNome)
        {
            OracleParameter[] parametros = new OracleParameter[] {
            OracleDataAccess.CreateParameter("P_NOME", OracleDbType.Varchar2, 200, ParameterDirection.Input, pNome)
            ,OracleDataAccess.CreateParameter("P_CTL_CITACAO", OracleDbType.RefCursor, -1, ParameterDirection.Output, null)};
            DataTable dt = OracleDataAccess.ExecuteDataTable("GEOSIGA.PKG_CTL_CITACAO.SP_SEARCH", parametros);
            return dt;
        }
        public DataTable ComboCitacao()
        {
            OracleParameter[] parametros = new OracleParameter[] {
            OracleDataAccess.CreateParameter("P_CTL_CITACAO", OracleDbType.RefCursor, -1, ParameterDirection.Output, null)};
            DataTable dt = OracleDataAccess.ExecuteDataTable("GEOSIGA.PKG_CTL_CITACAO.SP_COMBO", parametros);
            return dt;
        }
    }
}