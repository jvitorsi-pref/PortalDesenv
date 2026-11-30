using System;
using System.Data;
using Oracle.ManagedDataAccess.Client;
using PortalSiga.OracleDAL;
using PortalSiga.Model.AreaRestrita.Metadados;

namespace PortalSiga.OracleDAL.AreaRestrita.Metadados
{
    public class DistribuicaoDAL
    {
        public DistribuicaoInfo Selecionar(string pCodigo)
        {
            OracleParameter[] parametros = new OracleParameter[] {
            OracleDataAccess.CreateParameter("P_ID", OracleDbType.Int32, 20, ParameterDirection.Input, Convert.ToInt32(pCodigo))
            ,OracleDataAccess.CreateParameter("P_CTL_DISTRIBUICAO", OracleDbType.RefCursor, -1, ParameterDirection.Output, null)};
            DataTable dt = OracleDataAccess.ExecuteDataTable("GEOSIGA.PKG_CTL_DISTRIBUICAO.SP_SELECT", parametros);

            if (dt.Rows.Count > 0)
            {
                DataRow dr = dt.Rows[0];
                return new DistribuicaoInfo(dr["ID"].ToString()
                                           ,dr["NOME_FORMATO"].ToString()
                                           ,dr["VERSAO_FORMATO"].ToString()
                                           ,dr["URL"].ToString());
            }
            else
            {
                return null;
            }
        }
        public void Incluir(DistribuicaoInfo Info)
        {
            OracleConnection conn = OracleDataAccess.GetOracleConnection();
            conn.Open();
            OracleTransaction trans = conn.BeginTransaction();

            try
            {
                OracleParameter[] parametros = new OracleParameter[] {
                OracleDataAccess.CreateParameter("P_NOME_FORMATO", OracleDbType.Varchar2,100, ParameterDirection.Input, Info.NomeFormato)
                ,OracleDataAccess.CreateParameter("P_VERSAO_FORMATO", OracleDbType.Varchar2,100, ParameterDirection.Input, Info.VersaoFormato)
                ,OracleDataAccess.CreateParameter("P_URL", OracleDbType.Varchar2,100, ParameterDirection.Input, Info.Url)};
                OracleDataAccess.ExecuteNonQuery("GEOSIGA.PKG_CTL_DISTRIBUICAO.SP_INSERT", parametros, conn, trans);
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
        public void Alterar(DistribuicaoInfo Info)
        {
            OracleConnection conn = OracleDataAccess.GetOracleConnection();
            conn.Open();
            OracleTransaction trans = conn.BeginTransaction();

            try
            {
                OracleParameter[] parametros = new OracleParameter[] {
                OracleDataAccess.CreateParameter("P_ID", OracleDbType.Varchar2,60, ParameterDirection.Input, Info.Codigo)
                ,OracleDataAccess.CreateParameter("P_NOME_FORMATO", OracleDbType.Varchar2,100, ParameterDirection.Input, Info.NomeFormato)
                ,OracleDataAccess.CreateParameter("P_VERSAO_FORMATO", OracleDbType.Varchar2,100, ParameterDirection.Input, Info.VersaoFormato)
                ,OracleDataAccess.CreateParameter("P_URL", OracleDbType.Varchar2,100, ParameterDirection.Input, Info.Url)};
                OracleDataAccess.ExecuteNonQuery("GEOSIGA.PKG_CTL_DISTRIBUICAO.SP_UPDATE", parametros, conn, trans);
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
            OracleDataAccess.ExecuteNonQuery("GEOSIGA.PKG_CTL_DISTRIBUICAO.SP_DELETE", parametros);
        }
        public DataTable Listar()
        {
            OracleParameter[] parametros = new OracleParameter[] {
            OracleDataAccess.CreateParameter("P_CTL_DISTRIBUICAO", OracleDbType.RefCursor, -1, ParameterDirection.Output, null)};
            DataTable dt = OracleDataAccess.ExecuteDataTable("GEOSIGA.PKG_CTL_DISTRIBUICAO.SP_LIST", parametros);
            return dt;
        }
        public DataTable Pesquisar(string pNome)
        {
            OracleParameter[] parametros = new OracleParameter[] {
            OracleDataAccess.CreateParameter("P_NOME", OracleDbType.Varchar2, 200, ParameterDirection.Input, pNome)
            ,OracleDataAccess.CreateParameter("P_CTL_DISTRIBUICAO", OracleDbType.RefCursor, -1, ParameterDirection.Output, null)};
            DataTable dt = OracleDataAccess.ExecuteDataTable("GEOSIGA.PKG_CTL_DISTRIBUICAO.SP_SEARCH", parametros);
            return dt;
        }
        public DataTable ComboNomeFormato()
        {
            OracleParameter[] parametros = new OracleParameter[] {
            OracleDataAccess.CreateParameter("P_CTL_DISTRIBUICAO", OracleDbType.RefCursor, -1, ParameterDirection.Output, null)};
            DataTable dt = OracleDataAccess.ExecuteDataTable("GEOSIGA.PKG_CTL_DISTRIBUICAO.SP_COMBO_NOME_FORMATO", parametros);
            return dt;
        }
    }
}