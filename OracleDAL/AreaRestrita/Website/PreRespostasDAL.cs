using Oracle.ManagedDataAccess.Client;
using PortalSiga.OracleDAL;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;

namespace PortalSiga.OracleDAL.AreaRestrita.Website
{
    // Respostas modelo. Utilizado no "Fale conosco" e em "Solicitações do endereço digital"
    public class PreRespostasDAL
    {
        // Listar respostas modelo
        public DataTable ListarPreRespostas(string pTipo)
        {
            OracleParameter[] parametros = new OracleParameter[] {
             OracleDataAccess.CreateParameter("P_TPO_CONTATO", OracleDbType.Varchar2, 20, ParameterDirection.Input, pTipo.ToUpper()),
             OracleDataAccess.CreateParameter("P_CONTATO_USUARIO", OracleDbType.RefCursor, -1, ParameterDirection.Output, null)};
            DataTable dt = OracleDataAccess.ExecuteDataTable("GEOSIGA.PKG_SIGA_CONTATO_PRE_RESPOSTA.SP_LIST", parametros);
            if (dt.Rows.Count > 0)
            {
                return dt;
            }
            else
            {
                return null;
            }
        }

        public DataTable SelecionarPreRespostas(string pId)
        {
            OracleParameter[] parametros = new OracleParameter[] {
             OracleDataAccess.CreateParameter("P_ID", OracleDbType.Int32, 50, ParameterDirection.Input, Convert.ToInt32(pId)),
             OracleDataAccess.CreateParameter("P_CONTATO_USUARIO", OracleDbType.RefCursor, -1, ParameterDirection.Output, null)};
            DataTable dt = OracleDataAccess.ExecuteDataTable("GEOSIGA.PKG_SIGA_CONTATO_PRE_RESPOSTA.SP_SELECT", parametros);
            if (dt.Rows.Count > 0)
            {
                return dt;
            }
            else
            {
                return null;
            }
        }

        // Inserir uma resposta modelo
        public void InserirPreRespostas(string pTipo, string pTitulo, string pPreResposta)
        {
            OracleConnection conn = OracleDataAccess.GetOracleConnection();
            conn.Open();
            OracleTransaction trans = conn.BeginTransaction();

            try
            {
                OracleParameter[] parametros = new OracleParameter[] {
                OracleDataAccess.CreateParameter("P_TPO_CONTATO", OracleDbType.Varchar2, 20, ParameterDirection.Input, pTipo.ToUpper())
               ,OracleDataAccess.CreateParameter("P_DSC_TITULO", OracleDbType.Varchar2, 50, ParameterDirection.Input, pTitulo)
               ,OracleDataAccess.CreateParameter("P_DSC_PRE_RESPOSTA", OracleDbType.Varchar2, 4000, ParameterDirection.Input, pPreResposta)};
                DataTable dt = OracleDataAccess.ExecuteDataTable("GEOSIGA.PKG_SIGA_CONTATO_PRE_RESPOSTA.SP_INSERT", parametros);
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

        // Atualizar uma resposta modelo
        public void AlterarPreRespostas(string pId, string pTitulo, string pPreResposta)
        {
            OracleConnection conn = OracleDataAccess.GetOracleConnection();
            conn.Open();
            OracleTransaction trans = conn.BeginTransaction();

            try
            {
                OracleParameter[] parametros = new OracleParameter[] {
                OracleDataAccess.CreateParameter("P_ID", OracleDbType.Int32, 50, ParameterDirection.Input, Convert.ToInt32(pId))
                ,OracleDataAccess.CreateParameter("P_DSC_TITULO", OracleDbType.Varchar2, 50, ParameterDirection.Input, pTitulo)
                ,OracleDataAccess.CreateParameter("P_DSC_PRE_RESPOSTA", OracleDbType.Varchar2, 4000, ParameterDirection.Input, pPreResposta)};
                DataTable dt = OracleDataAccess.ExecuteDataTable("GEOSIGA.PKG_SIGA_CONTATO_PRE_RESPOSTA.SP_UPDATE", parametros);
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
        public void DeletarPreRespostas(string pId)
        {
            OracleConnection conn = OracleDataAccess.GetOracleConnection();
            conn.Open();
            OracleTransaction trans = conn.BeginTransaction();

            try
            {
                OracleParameter[] parametros = new OracleParameter[]
                {
                    OracleDataAccess.CreateParameter("P_ID", OracleDbType.Int32, 500, ParameterDirection.Input, Convert.ToInt32(pId))
                };
                OracleDataAccess.ExecuteNonQuery("GEOSIGA.PKG_SIGA_CONTATO_PRE_RESPOSTA.SP_DELETE", parametros, conn, trans);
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