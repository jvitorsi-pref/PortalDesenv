using Oracle.ManagedDataAccess.Client;
using PortalSiga.OracleDAL;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;

namespace PortalSiga.OracleDAL.AreaRestrita.AdmSiga.Equipe
{
    public class AtividadesDAL
    {
        #region Gerencial
        public DataTable SelecionarEquipe(string pEmail)
        {
            OracleParameter[] parametros = new OracleParameter[] {
            OracleDataAccess.CreateParameter("P_EMAIL", OracleDbType.Varchar2, 100, ParameterDirection.Input, pEmail),
            OracleDataAccess.CreateParameter("P_SIGA_ATIVIDADES", OracleDbType.RefCursor, -1, ParameterDirection.Output, null)};

            DataTable dt = OracleDataAccess.ExecuteDataTable("GEOSIGA.PKG_SIGA_ATIVIDADES.SP_SELECT_EQUIPE", parametros);
            return dt;
        }
        public DataTable ComboUsuario()
        {
            OracleParameter[] parametros = new OracleParameter[] {
            OracleDataAccess.CreateParameter("P_SIGA_ATIVIDADES", OracleDbType.RefCursor,-1,ParameterDirection.Output ,null)};
            return OracleDataAccess.ExecuteDataTable("GEOSIGA.PKG_SIGA_ATIVIDADES.SP_COMBO_USUARIO", parametros);
        }
        public DataTable ListarUsuarios()
        {
            OracleParameter[] parametros = new OracleParameter[] {
            OracleDataAccess.CreateParameter("P_SIGA_ATIVIDADES", OracleDbType.RefCursor, -1, ParameterDirection.Output, null)};
            DataTable dt = OracleDataAccess.ExecuteDataTable("GEOSIGA.PKG_SIGA_ATIVIDADES.SP_LIST_USUARIOS", parametros);
            return dt;
        }
        public DataTable SelecionarUsuario(string pId)
        {
            OracleParameter[] parametros = new OracleParameter[] {
            OracleDataAccess.CreateParameter("P_ID_USUARIO", OracleDbType.Varchar2, 100, ParameterDirection.Input, Convert.ToInt32(pId)),
            OracleDataAccess.CreateParameter("P_SIGA_ATIVIDADES", OracleDbType.RefCursor, -1, ParameterDirection.Output, null)};

            DataTable dt = OracleDataAccess.ExecuteDataTable("GEOSIGA.PKG_SIGA_ATIVIDADES.SP_SELECT_USUARIO", parametros);
            return dt;
        }
        public void InserirUsuario(string pNome, string pEquipe, string pCor, int pStatus, string pEmail)
        {
            OracleConnection conn = OracleDataAccess.GetOracleConnection();
            conn.Open();
            OracleTransaction trans = conn.BeginTransaction();

            try
            {
                OracleParameter[] parametros = new OracleParameter[] {
                 OracleDataAccess.CreateParameter("P_NOME", OracleDbType.Varchar2,100, ParameterDirection.Input, pNome)
                ,OracleDataAccess.CreateParameter("P_EQUIPE", OracleDbType.Varchar2,20, ParameterDirection.Input, pEquipe)
                ,OracleDataAccess.CreateParameter("P_COR", OracleDbType.Varchar2,100, ParameterDirection.Input, pCor)
                ,OracleDataAccess.CreateParameter("P_STATUS", OracleDbType.Int32,254, ParameterDirection.Input, pStatus)
                ,OracleDataAccess.CreateParameter("P_EMAIL", OracleDbType.Varchar2,150, ParameterDirection.Input, pEmail)};
                OracleDataAccess.ExecuteNonQuery("GEOSIGA.PKG_SIGA_ATIVIDADES.SP_INSERT_USER", parametros, conn, trans);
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
        public void AlterarUsuario(int pId, string pNome, string pEquipe, string pCor, int pStatus, string pEmail)
        {
            OracleConnection conn = OracleDataAccess.GetOracleConnection();
            conn.Open();
            OracleTransaction trans = conn.BeginTransaction();

            try
            {
                OracleParameter[] parametros = new OracleParameter[] {
                 OracleDataAccess.CreateParameter("P_ID", OracleDbType.Int32,20, ParameterDirection.Input, pId)
                ,OracleDataAccess.CreateParameter("P_NOME", OracleDbType.Varchar2,254, ParameterDirection.Input, pNome)
                ,OracleDataAccess.CreateParameter("P_EQUIPE", OracleDbType.Varchar2,254, ParameterDirection.Input, pEquipe)
                ,OracleDataAccess.CreateParameter("P_COR", OracleDbType.Varchar2,254, ParameterDirection.Input, pCor)
                ,OracleDataAccess.CreateParameter("P_STATUS", OracleDbType.Int32,254, ParameterDirection.Input, pStatus)
                ,OracleDataAccess.CreateParameter("P_EMAIL", OracleDbType.Varchar2,150, ParameterDirection.Input, pEmail)};
                OracleDataAccess.ExecuteNonQuery("GEOSIGA.PKG_SIGA_ATIVIDADES.SP_UPDATE_USUARIO", parametros, conn, trans);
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
        #endregion

        #region Atividades
        public DataTable Listar()
        {
            OracleParameter[] parametros = new OracleParameter[] {
            OracleDataAccess.CreateParameter("P_SIGA_ATIVIDADES", OracleDbType.RefCursor, -1, ParameterDirection.Output, null)};
            DataTable dt = OracleDataAccess.ExecuteDataTable("GEOSIGA.PKG_SIGA_ATIVIDADES.SP_LIST", parametros);
            return dt;
        }
        public DataTable SelecionarAtividade(string pID)
        {
            OracleParameter[] parametros = new OracleParameter[] {
            OracleDataAccess.CreateParameter("P_ID_ATIVIDADE", OracleDbType.Int32, 100, ParameterDirection.Input, Convert.ToInt32(pID)),
            OracleDataAccess.CreateParameter("P_SIGA_ATIVIDADES", OracleDbType.RefCursor, -1, ParameterDirection.Output, null)};
            DataTable dt = OracleDataAccess.ExecuteDataTable("GEOSIGA.PKG_SIGA_ATIVIDADES.SP_SELECT_ATIVIDADE", parametros);
            return dt;
        }
        public DataTable SelecionarAtividades(int pID)
        {
            OracleParameter[] parametros = new OracleParameter[] {
            OracleDataAccess.CreateParameter("P_ID_USER", OracleDbType.Int32, 100, ParameterDirection.Input, pID),
            OracleDataAccess.CreateParameter("P_SIGA_ATIVIDADES", OracleDbType.RefCursor, -1, ParameterDirection.Output, null)};
            DataTable dt = OracleDataAccess.ExecuteDataTable("GEOSIGA.PKG_SIGA_ATIVIDADES.SP_SELECT", parametros);
            return dt;
        }
        public string AdicionarAtividade(string pNome, string pObserv, int pPrioridade, int pStatus, int pIdUsuario)
        {
            string id = "";
            OracleConnection conn = OracleDataAccess.GetOracleConnection();
            conn.Open();
            OracleTransaction trans = conn.BeginTransaction();

            try
            {
                OracleParameter[] parametros = new OracleParameter[] {
                 OracleDataAccess.CreateParameter("P_TITULO_ATIV", OracleDbType.Varchar2,254, ParameterDirection.Input, pNome)
                ,OracleDataAccess.CreateParameter("P_DESCRICAO_ATIV", OracleDbType.Varchar2,1254, ParameterDirection.Input, pObserv)
                ,OracleDataAccess.CreateParameter("P_ID_SITUACAO", OracleDbType.Int32,254, ParameterDirection.Input, pStatus)
                ,OracleDataAccess.CreateParameter("P_PRIORIDADE", OracleDbType.Int32,254, ParameterDirection.Input, pPrioridade)
                ,OracleDataAccess.CreateParameter("P_ID_USUARIO", OracleDbType.Int32,254, ParameterDirection.Input, pIdUsuario)
                ,OracleDataAccess.CreateParameter("P_ID_ATIVIDADE", OracleDbType.Varchar2, 4000, ParameterDirection.Output, null)};
                OracleDataAccess.ExecuteNonQuery("GEOSIGA.PKG_SIGA_ATIVIDADES.SP_INSERT", parametros, conn, trans);

                id = parametros[5].Value.ToString();
                trans.Commit();
                return id;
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
        public void AlterarAtividade(int pIdAtividade, string pNome, string pObserv, int pPrioridade, int pStatus, int pIdUsuario)
        {
            OracleConnection conn = OracleDataAccess.GetOracleConnection();
            conn.Open();
            OracleTransaction trans = conn.BeginTransaction();

            try
            {
                OracleParameter[] parametros = new OracleParameter[] {
                 OracleDataAccess.CreateParameter("P_ID", OracleDbType.Varchar2,254, ParameterDirection.Input, pIdAtividade)
                ,OracleDataAccess.CreateParameter("P_TITULO_ATIV", OracleDbType.Varchar2,254, ParameterDirection.Input, pNome)
                ,OracleDataAccess.CreateParameter("P_DESCRICAO_ATIV", OracleDbType.Varchar2,1254, ParameterDirection.Input, pObserv)
                ,OracleDataAccess.CreateParameter("P_ID_SITUACAO", OracleDbType.Int32,254, ParameterDirection.Input, pStatus)
                ,OracleDataAccess.CreateParameter("P_PRIORIDADE", OracleDbType.Int32,254, ParameterDirection.Input, pPrioridade)
                ,OracleDataAccess.CreateParameter("P_ID_USUARIO", OracleDbType.Int32,254, ParameterDirection.Input, pIdUsuario)};
                OracleDataAccess.ExecuteNonQuery("GEOSIGA.PKG_SIGA_ATIVIDADES.SP_UPDATE_ATIVIDADE", parametros, conn, trans);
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
        public void AtualizarStatusAtividade(int pIdAtividade, int pStatus)
        {
            OracleConnection conn = OracleDataAccess.GetOracleConnection();
            conn.Open();
            OracleTransaction trans = conn.BeginTransaction();

            try
            {
                OracleParameter[] parametros = new OracleParameter[] {
                 OracleDataAccess.CreateParameter("P_ID", OracleDbType.Int32,254, ParameterDirection.Input, pIdAtividade)
                ,OracleDataAccess.CreateParameter("P_ID_SITUACAO", OracleDbType.Int32,254, ParameterDirection.Input, pStatus)};
                OracleDataAccess.ExecuteNonQuery("GEOSIGA.PKG_SIGA_ATIVIDADES.SP_UPDATE_STATUS", parametros, conn, trans);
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
        #endregion

        #region Observação
        public DataTable ListarObs(int pIdAtividade)
        {
            OracleParameter[] parametros = new OracleParameter[] {
            OracleDataAccess.CreateParameter("P_ID_ATIVIDADE", OracleDbType.Int32, 100, ParameterDirection.Input, pIdAtividade),
            OracleDataAccess.CreateParameter("P_SIGA_ATIVIDADES", OracleDbType.RefCursor, -1, ParameterDirection.Output, null)};

            DataTable dt = OracleDataAccess.ExecuteDataTable("GEOSIGA.PKG_SIGA_ATIVIDADES.SP_LIST_OBS", parametros);
            return dt;
        }
        public void InserirObs(int pIdAtividade, string pObservacao, int pIdUsuario)
        {
            OracleConnection conn = OracleDataAccess.GetOracleConnection();
            conn.Open();
            OracleTransaction trans = conn.BeginTransaction();

            try
            {
                OracleParameter[] parametros = new OracleParameter[] {
                 OracleDataAccess.CreateParameter("P_ID_ATIVIDADE", OracleDbType.Int32,254, ParameterDirection.Input, pIdAtividade)
                ,OracleDataAccess.CreateParameter("P_DSC_OBSERVACAO", OracleDbType.Varchar2,1254, ParameterDirection.Input, pObservacao)
                ,OracleDataAccess.CreateParameter("P_ID_USUARIO", OracleDbType.Int32,254, ParameterDirection.Input, pIdUsuario)};
                OracleDataAccess.ExecuteNonQuery("GEOSIGA.PKG_SIGA_ATIVIDADES.SP_INSERT_OBS", parametros, conn, trans);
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
        public DataTable SelecionarObs(int pIdAtividade)
        {
            OracleParameter[] parametros = new OracleParameter[] {
            OracleDataAccess.CreateParameter("P_ID_ATIVIDADE", OracleDbType.Int32, 100, ParameterDirection.Input, pIdAtividade),
            OracleDataAccess.CreateParameter("P_SIGA_ATIVIDADES", OracleDbType.RefCursor, -1, ParameterDirection.Output, null)};

            DataTable dt = OracleDataAccess.ExecuteDataTable("GEOSIGA.PKG_SIGA_ATIVIDADES.SP_SELECT_OBS", parametros);
            return dt;
        }
        public void AlterarObs(int pIdObservacao, string pObservacao)
        {
            OracleConnection conn = OracleDataAccess.GetOracleConnection();
            conn.Open();
            OracleTransaction trans = conn.BeginTransaction();

            try
            {
                OracleParameter[] parametros = new OracleParameter[] {
                 OracleDataAccess.CreateParameter("P_ID", OracleDbType.Int32,254, ParameterDirection.Input, pIdObservacao)
                ,OracleDataAccess.CreateParameter("P_DSC_OBSERVACAO", OracleDbType.Varchar2,1254, ParameterDirection.Input, pObservacao)};
                OracleDataAccess.ExecuteNonQuery("GEOSIGA.PKG_SIGA_ATIVIDADES.SP_UPDATE_OBS", parametros, conn, trans);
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
        #endregion

        #region Envio de email
        public string SelecionarUltimaObservacao(int pIdAtividade)
        {
            OracleParameter[] parametros = new OracleParameter[] {
            OracleDataAccess.CreateParameter("P_ID_ATIVIDADE", OracleDbType.Int32, 100, ParameterDirection.Input, pIdAtividade),
            OracleDataAccess.CreateParameter("P_SIGA_ATIVIDADES", OracleDbType.RefCursor, -1, ParameterDirection.Output, null)};

            // Executa a procedure e retorna um DataTable
            DataTable dt = OracleDataAccess.ExecuteDataTable("GEOSIGA.PKG_SIGA_ATIVIDADES.SP_SELECT_LAST_OBS", parametros);

            // Verifica se há registros no DataTable
            if (dt.Rows.Count > 0)
            {
                // Acessa a primeira linha e pega o valor da coluna "DSC_OBSERVACAO"
                return dt.Rows[0]["DSC_OBSERVACAO"].ToString();
            }
            else
            {
                return "Nenhuma observação encontrada."; // Caso não tenha registros
            }
        }
        #endregion

        #region Logs
        public DataTable Pesquisar_Log(int pCodigo)
        {
            OracleParameter[] parametros = new OracleParameter[] {
            OracleDataAccess.CreateParameter("P_NOME", OracleDbType.Int32, 150, ParameterDirection.Input,pCodigo)
            ,OracleDataAccess.CreateParameter("P_SIGA_ATIVIDADES", OracleDbType.RefCursor, -1, ParameterDirection.Output, null)};
            DataTable dt = OracleDataAccess.ExecuteDataTable("GEOSIGA.PKG_SIGA_ATIVIDADES.SP_SEARCH_LOG", parametros);

            return dt;
        }

        public DataTable SelecionarLogs(int pID)
        {
            OracleParameter[] parametros = new OracleParameter[] {
            OracleDataAccess.CreateParameter("P_ID_ATIVIDADE", OracleDbType.Int32, 100, ParameterDirection.Input, pID),
            OracleDataAccess.CreateParameter("P_SIGA_ATIVIDADES", OracleDbType.RefCursor, -1, ParameterDirection.Output, null)};
            DataTable dt = OracleDataAccess.ExecuteDataTable("GEOSIGA.PKG_SIGA_ATIVIDADES.SP_SELECT_LOG", parametros);
            return dt;
        }
        #endregion

        #region Camadas
        public DataTable ListarAtividadesCamadasPorSituacao()
        {
            OracleParameter[] parametros = new OracleParameter[] {
            OracleDataAccess.CreateParameter("P_SIGA_ATIVIDADES", OracleDbType.RefCursor, -1, ParameterDirection.Output, null)};
            DataTable dt = OracleDataAccess.ExecuteDataTable("GEOSIGA.PKG_SIGA_ATIVIDADES.SP_LIST_CAMADAS_SITUAC", parametros);
            return dt;
        }
        #endregion
    }
}