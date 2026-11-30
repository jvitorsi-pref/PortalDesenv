using System;
using System.Data;
using Oracle.ManagedDataAccess.Client;
using PortalSiga.OracleDAL;
using PortalSiga.Model.AreaRestrita.Metadados;

namespace PortalSiga.OracleDAL.AreaRestrita.Metadados
{
    public class PalavraChaveDAL
    {
        public PalavraChaveInfo Selecionar(string pCodigo)
        {
            OracleParameter[] parametros = new OracleParameter[] {
            OracleDataAccess.CreateParameter("P_ID", OracleDbType.Int32, 20, ParameterDirection.Input, Convert.ToInt32(pCodigo))
            ,OracleDataAccess.CreateParameter("P_CTL_PALAVRA_CHAVE", OracleDbType.RefCursor, -1, ParameterDirection.Output, null)};
            DataTable dt = OracleDataAccess.ExecuteDataTable("GEOSIGA.PKG_CTL_PALAVRA_CHAVE.SP_SELECT", parametros);

            if (dt.Rows.Count > 0)
            {
                DataRow dr = dt.Rows[0];
                return new PalavraChaveInfo(dr["ID"].ToString()
                                              , dr["PALAVRA_CHAVE"].ToString()
                                              , dr["ID_IDENTIFICACAO"].ToString()
                                              , dr["ID_TIPO_PALAVRA"].ToString());
            }
            else
            {
                return null;
            }
        }
        public void Incluir(PalavraChaveInfo Info)
        {
            OracleConnection conn = OracleDataAccess.GetOracleConnection();
            conn.Open();
            OracleTransaction trans = conn.BeginTransaction();

            try
            {
                OracleParameter[] parametros = new OracleParameter[] {
                OracleDataAccess.CreateParameter("P_PALAVRA_CHAVE", OracleDbType.Varchar2,1000, ParameterDirection.Input, Info.PalavraChave)
                ,OracleDataAccess.CreateParameter("P_ID_IDENTIFICACAO", OracleDbType.Varchar2,100, ParameterDirection.Input, Info.Identificacao)
                ,OracleDataAccess.CreateParameter("P_ID_TIPO_PALAVRA", OracleDbType.Varchar2,100, ParameterDirection.Input, Info.TipoPalavra)};
                OracleDataAccess.ExecuteNonQuery("GEOSIGA.PKG_CTL_PALAVRA_CHAVE.SP_INSERT", parametros, conn, trans);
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
        public void Alterar(PalavraChaveInfo Info)
        {
            OracleConnection conn = OracleDataAccess.GetOracleConnection();
            conn.Open();
            OracleTransaction trans = conn.BeginTransaction();

            try
            {
                OracleParameter[] parametros = new OracleParameter[] {
                OracleDataAccess.CreateParameter("P_ID", OracleDbType.Varchar2,60, ParameterDirection.Input, Info.Codigo)
                ,OracleDataAccess.CreateParameter("P_PALAVRA_CHAVE", OracleDbType.Varchar2,1000, ParameterDirection.Input, Info.PalavraChave)
                ,OracleDataAccess.CreateParameter("P_ID_IDENTIFICACAO", OracleDbType.Varchar2,100, ParameterDirection.Input, Info.Identificacao)
                ,OracleDataAccess.CreateParameter("P_ID_TIPO_PALAVRA", OracleDbType.Varchar2,100, ParameterDirection.Input, Info.TipoPalavra)};
                OracleDataAccess.ExecuteNonQuery("GEOSIGA.PKG_CTL_PALAVRA_CHAVE.SP_UPDATE", parametros, conn, trans);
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
            OracleDataAccess.ExecuteNonQuery("GEOSIGA.PKG_CTL_PALAVRA_CHAVE.SP_DELETE", parametros);
        }
        public DataTable Listar()
        {
            OracleParameter[] parametros = new OracleParameter[] {
            OracleDataAccess.CreateParameter("P_CTL_PALAVRA_CHAVE", OracleDbType.RefCursor, -1, ParameterDirection.Output, null)};
            DataTable dt = OracleDataAccess.ExecuteDataTable("GEOSIGA.PKG_CTL_PALAVRA_CHAVE.SP_LIST", parametros);
            return dt;
        }
        public DataTable Pesquisar(string pNome)
        {
            OracleParameter[] parametros = new OracleParameter[] {
            OracleDataAccess.CreateParameter("P_NOME", OracleDbType.Varchar2, 200, ParameterDirection.Input, pNome)
            ,OracleDataAccess.CreateParameter("P_CTL_PALAVRA_CHAVE", OracleDbType.RefCursor, -1, ParameterDirection.Output, null)};
            DataTable dt = OracleDataAccess.ExecuteDataTable("GEOSIGA.PKG_CTL_PALAVRA_CHAVE.SP_SEARCH", parametros);
            return dt;
        }
        public DataTable ComboTipoPalavra()
        {
            OracleParameter[] parametros = new OracleParameter[] {
            OracleDataAccess.CreateParameter("P_CTL_TIPO_PALAVRA_CHAVE", OracleDbType.RefCursor, -1, ParameterDirection.Output, null)};
            DataTable dt = OracleDataAccess.ExecuteDataTable("GEOSIGA.PKG_CTL_TIPO_PALAVRA_CHAVE.SP_COMBO_TIPO_PALAVRA_CHAVE", parametros);
            return dt;
        }
        public DataTable ComboIdentificacao()
        {
            OracleParameter[] parametros = new OracleParameter[] {
            OracleDataAccess.CreateParameter("P_CTL_IDENTIFICACAO", OracleDbType.RefCursor, -1, ParameterDirection.Output, null)};
            DataTable dt = OracleDataAccess.ExecuteDataTable("GEOSIGA.PKG_CTL_IDENTIFICACAO.SP_COMBO_IDENTIFICACAO", parametros);
            return dt;
        }
    }
}