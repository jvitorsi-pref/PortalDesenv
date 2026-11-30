using Oracle.ManagedDataAccess.Client;
using PortalSiga.Model.AreaRestrita.Transito;
using System;
using System.Data;

namespace PortalSiga.OracleDAL.AreaRestrita.Transito
{
    public class TabelasSemaforoDAL
    {
        public void Incluir(TabelasSemaforoInfo Documento)
        {
            // Obtem uma conexao com o banco de dados
            OracleConnection conn = OracleDataAccess.GetOracleConnection();

            // Abre a conexao com o banco de dados
            conn.Open();

            // Inicia transacao
            OracleTransaction trans = conn.BeginTransaction();

            try
            {
                // Declara a coleção de parametros da stored procedure
                OracleParameter[] parametros = new OracleParameter[] {
                 OracleDataAccess.CreateParameter("P_TPO_TABELA", OracleDbType.Varchar2,50, ParameterDirection.Input, Documento.TPO_TABELA)
                ,OracleDataAccess.CreateParameter("P_NOME", OracleDbType.Varchar2,50, ParameterDirection.Input, Documento.NOME)};

                // Persiste os dados do usuário
                OracleDataAccess.ExecuteNonQuery("GEOSIGA.PKG_MUR_SEMAF_TABELAS_AUX.SP_INSERT", parametros, conn, trans);

                trans.Commit();
            }
            catch (Exception ex)
            {
                // Desfaz a transacao
                trans.Rollback();

                // Propaga a excecao
                throw ex;
            }
            finally
            {
                conn.Close();
                conn.Dispose();
            }
        }
        public void Alterar(TabelasSemaforoInfo Documento)
        {
            // Obtem uma conexao com o banco de dados
            OracleConnection conn = OracleDataAccess.GetOracleConnection();

            // Abre a conexao com o banco de dados
            conn.Open();

            // Inicia transacao
            OracleTransaction trans = conn.BeginTransaction();

            try
            {
                // Declara a coleção de parametros da stored procedure
                OracleParameter[] parametros = new OracleParameter[] {
                OracleDataAccess.CreateParameter("P_TPO_TABELA", OracleDbType.Varchar2,50, ParameterDirection.Input, Documento.TPO_TABELA)
                ,OracleDataAccess.CreateParameter("P_CODIGO", OracleDbType.Varchar2,50, ParameterDirection.Input, Documento.CODIGO)
                ,OracleDataAccess.CreateParameter("P_NOME", OracleDbType.Varchar2,50, ParameterDirection.Input, Documento.NOME)};

                OracleDataAccess.ExecuteNonQuery("GEOSIGA.PKG_MUR_SEMAF_TABELAS_AUX.SP_UPDATE", parametros, conn, trans);

                // Finaliza a transacao
                trans.Commit();
            }
            catch (Exception ex)
            {
                // Desfaz a transacao
                trans.Rollback();

                // Propaga a excecao
                throw ex;
            }
            finally
            {
                conn.Close();
                conn.Dispose();
            }
        }
        public TabelasSemaforoInfo Selecionar(string P_TPO_TABELA, string P_CODIGO)
        {
            // Declara a coleção de parametros da stored procedure
            OracleParameter[] parametros = new OracleParameter[] {
            OracleDataAccess.CreateParameter("P_TPO_TABELA", OracleDbType.Varchar2, 50, ParameterDirection.Input,P_TPO_TABELA)
           ,OracleDataAccess.CreateParameter("P_CODIGO", OracleDbType.Varchar2, 50, ParameterDirection.Input,P_CODIGO)
           ,OracleDataAccess.CreateParameter("P_DST_TABELAS", OracleDbType.RefCursor, -1, ParameterDirection.Output, null)};

            DataTable dtDocumento = OracleDataAccess.ExecuteDataTable("GEOSIGA.PKG_MUR_SEMAF_TABELAS_AUX.SP_SELECT", parametros);

            if (dtDocumento.Rows.Count > 0)
            {
                DataRow drDocumento = dtDocumento.Rows[0];

                return new TabelasSemaforoInfo(P_TPO_TABELA
                                      , drDocumento["CODIGO"].ToString()
                                      , drDocumento["NOME"].ToString());
            }
            else
            {
                return null;
            }
        }
        public void Excluir(string P_TPO_TABELA, string P_CODIGO)
        {
            // Declara a coleção de parametros da stored procedure
            OracleParameter[] parametros = new OracleParameter[] {
            OracleDataAccess.CreateParameter("P_TPO_TABELA", OracleDbType.Varchar2, 50, ParameterDirection.Input,P_TPO_TABELA)
           ,OracleDataAccess.CreateParameter("P_CODIGO", OracleDbType.Varchar2, 50, ParameterDirection.Input,P_CODIGO)};
            OracleDataAccess.ExecuteNonQuery("GEOSIGA.PKG_MUR_SEMAF_TABELAS_AUX.SP_DELETE", parametros);
        }
        public DataTable Pesquisar(string P_TPO_TABELA)
        {
            // Declara a coleção de parametros da stored procedure 
            OracleParameter[] parametros = new OracleParameter[] {
            OracleDataAccess.CreateParameter("P_TPO_TABELA", OracleDbType.Varchar2, 50, ParameterDirection.Input, P_TPO_TABELA)
            ,OracleDataAccess.CreateParameter("P_DST_TABELAS", OracleDbType.RefCursor,-1,ParameterDirection.Output ,null)};

            DataTable dtDocumento = OracleDataAccess.ExecuteDataTable("GEOSIGA.PKG_MUR_SEMAF_TABELAS_AUX.SP_SEARCH", parametros);
            return dtDocumento;
        }
        public DataTable Lista_Logradouros()
        {
            // Declara a coleção de parametros da stored procedure 
            OracleParameter[] parametros = new OracleParameter[] {
         OracleDataAccess.CreateParameter("P_DST_TABELAS", OracleDbType.RefCursor,-1,ParameterDirection.Output ,null)};

            DataTable dtSemaforica = OracleDataAccess.ExecuteDataTable("GEOSIGA.PKG_MUR_SEMAF_TABELAS_AUX.SP_LOGRADOUROS", parametros);
            return dtSemaforica;
        }
        public DataTable DadosLogradouros(string P_CODIGO)
        {
            // Declara a coleção de parametros da stored procedure 
            OracleParameter[] parametros = new OracleParameter[] {
            OracleDataAccess.CreateParameter("P_COD_LOG", OracleDbType.Varchar2, 50, ParameterDirection.Input, P_CODIGO)
            ,OracleDataAccess.CreateParameter("P_DST_TABELAS", OracleDbType.RefCursor,-1,ParameterDirection.Output ,null)};

            DataTable dtDocumento = OracleDataAccess.ExecuteDataTable("GEOSIGA.PKG_MUR_SEMAF_TABELAS_AUX.SP_DADOS_LOGRADOUROS", parametros);
            return dtDocumento;
        }
        public DataTable Valida(string P_TPO_TABELA, string P_CODIGO)
        {
            // Declara a coleção de parametros da stored procedure 
            OracleParameter[] parametros = new OracleParameter[] {
            OracleDataAccess.CreateParameter("P_TPO_TABELA", OracleDbType.Varchar2, 50, ParameterDirection.Input, P_TPO_TABELA)
            ,OracleDataAccess.CreateParameter("P_CODIGO", OracleDbType.Varchar2, 50, ParameterDirection.Input, P_CODIGO)
            ,OracleDataAccess.CreateParameter("P_DST_TABELAS", OracleDbType.RefCursor,-1,ParameterDirection.Output ,null)};

            DataTable dtDocumento = OracleDataAccess.ExecuteDataTable("GEOSIGA.PKG_MUR_SEMAF_TABELAS_AUX.SP_VALIDA", parametros);
            return dtDocumento;
        }
    }
}