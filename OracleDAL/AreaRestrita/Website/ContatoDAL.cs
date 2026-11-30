using System;
using System.Data;
using PortalSiga.Model.AreaRestrita.Website;
using Oracle.ManagedDataAccess.Client;
using PortalSiga.OracleDAL;

namespace PortalSiga.OracleDAL.AreaRestrita.Website
{
    public class ContatoDAL
    {
        #region Parte do Usuário

        // Insert de mensagem nova do remetente
        public DataTable IncluirNovaMensagem(ContatoMsgInfo Info)
        {
            OracleConnection conn = OracleDataAccess.GetOracleConnection();
            conn.Open();
            OracleTransaction trans = conn.BeginTransaction();

            try
            {
                OracleParameter[] parametros = new OracleParameter[] {
                OracleDataAccess.CreateParameter("P_NOM_REMETENTE", OracleDbType.Varchar2,1000, ParameterDirection.Input, Info.DscNome)
                ,OracleDataAccess.CreateParameter("P_DSC_EMAIL_REMETENTE", OracleDbType.Varchar2,1000, ParameterDirection.Input, Info.DscEmail)
                ,OracleDataAccess.CreateParameter("P_NUM_TELEFONE", OracleDbType.Varchar2,1000, ParameterDirection.Input, Info.NumTelefone)
                ,OracleDataAccess.CreateParameter("P_DSC_ASSUNTO_CONTATO", OracleDbType.Varchar2,1000, ParameterDirection.Input, Info.DllSobreMsg)
                ,OracleDataAccess.CreateParameter("P_DSC_MENSAGEM", OracleDbType.Varchar2,4000, ParameterDirection.Input, Info.DscMensagem)
                ,OracleDataAccess.CreateParameter("P_TIPO_REMETENTE", OracleDbType.Varchar2,4000, ParameterDirection.Input, Info.TpoRemetente)
                ,OracleDataAccess.CreateParameter("P_CONTATO_USUARIO", OracleDbType.RefCursor, -1, ParameterDirection.Output, null)};
                DataTable dt = OracleDataAccess.ExecuteDataTable("GEOSIGA.PKG_SIGA_CONTATO.SP_INSERT_NOVA_MSG", parametros);
                return dt;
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

        // Deleta a solicitação em caso de erro
        public void DeletarMensagem(string pId)
        {
            OracleConnection conn = OracleDataAccess.GetOracleConnection();
            conn.Open();
            OracleTransaction trans = conn.BeginTransaction();

            try
            {
                OracleParameter[] parametros = new OracleParameter[] {
                OracleDataAccess.CreateParameter("P_ID", OracleDbType.Varchar2, 500, ParameterDirection.Input, pId)};
                OracleDataAccess.ExecuteNonQuery("GEOSIGA.PKG_SIGA_CONTATO.SP_DELETE_MSG", parametros, conn, trans);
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

        // Altera a tabela inserindo o link do arquivo
        public void InserirArquivoRemetente(string pCodigo, string pResposta)
        {
            OracleConnection conn = OracleDataAccess.GetOracleConnection();
            conn.Open();
            OracleTransaction trans = conn.BeginTransaction();

            try
            {
                OracleParameter[] parametros = new OracleParameter[] {
                OracleDataAccess.CreateParameter("P_ID", OracleDbType.Int32, 20, ParameterDirection.Input, Convert.ToInt32(pCodigo))
               ,OracleDataAccess.CreateParameter("P_DSC_LINK_ARQUIVO", OracleDbType.Varchar2, 4000, ParameterDirection.Input, pResposta) };
                //,OracleDataAccess.CreateParameter("P_CONTATO_USUARIO", OracleDbType.RefCursor, -1, ParameterDirection.Output, null)};
                OracleDataAccess.ExecuteNonQuery("GEOSIGA.PKG_SIGA_CONTATO.SP_UPDATE_REMETENTE", parametros, conn, trans);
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

        // Insert de email e token em nova tabela
        public void IncluirToken(ContatoTokenInfo Info)
        {
            OracleConnection conn = OracleDataAccess.GetOracleConnection();
            conn.Open();
            OracleTransaction trans = conn.BeginTransaction();

            try
            {
                OracleParameter[] parametros = new OracleParameter[] {
                OracleDataAccess.CreateParameter("P_DSC_EMAIL_REMETENTE", OracleDbType.Varchar2,254, ParameterDirection.Input, Info.DscEmail)
                ,OracleDataAccess.CreateParameter("P_TOKEN", OracleDbType.Varchar2,254, ParameterDirection.Input, Info.CodToken)};
                OracleDataAccess.ExecuteNonQuery("GEOSIGA.PKG_SIGA_CONTATO.SP_INSERT_NOVO_TOKEN", parametros, conn, trans);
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

        // Select para ver se o usuário existe no banco
        public ContatoEmailInfo ConsultaAcesso(string pEmail)
        {
            OracleParameter[] parametros = new OracleParameter[] {
             OracleDataAccess.CreateParameter("P_DSC_EMAIL", OracleDbType.Varchar2, 500, ParameterDirection.Input, pEmail)
            ,OracleDataAccess.CreateParameter("P_CONTATO_USUARIO", OracleDbType.RefCursor, -1, ParameterDirection.Output, null)};
            DataTable dtUsuarios = OracleDataAccess.ExecuteDataTable("GEOSIGA.PKG_SIGA_CONTATO.SP_SELECT_ACESSO", parametros);

            if (dtUsuarios.Rows.Count > 0)
            {
                DataRow drInfo = dtUsuarios.Rows[0];
                return new ContatoEmailInfo(drInfo["NOM_REMETENTE"].ToString()
                                                , drInfo["DSC_EMAIL_REMETENTE"].ToString());
            }
            else
            {
                return null;
            }
        }

        // Select para ver se o usuário e o token existe no banco
        public ContatoTokenInfo ConsultaToken(string pEmail, string pCodToken)
        {
            OracleParameter[] parametros = new OracleParameter[] {
             OracleDataAccess.CreateParameter("P_DSC_EMAIL", OracleDbType.Varchar2, 500, ParameterDirection.Input, pEmail)
            ,OracleDataAccess.CreateParameter("P_TOKEN", OracleDbType.Varchar2, 500, ParameterDirection.Input, pCodToken)
            ,OracleDataAccess.CreateParameter("P_CONTATO_USUARIO", OracleDbType.RefCursor, -1, ParameterDirection.Output, null)};
            DataTable dtUsuarios = OracleDataAccess.ExecuteDataTable("GEOSIGA.PKG_SIGA_CONTATO.SP_SELECT_TOKEN", parametros);

            if (dtUsuarios.Rows.Count > 0)
            {
                DataRow drInfo = dtUsuarios.Rows[0];
                return new ContatoTokenInfo(drInfo["DSC_EMAIL_REMETENTE"].ToString()
                                                , drInfo["DSC_EMAIL_SENHA"].ToString());
            }
            else
            {
                return null;
            }
        }

        // Seleciona as respostas de uma mensagem
        public DataTable ExisteToken(string pEmail)
        {
            OracleParameter[] parametros = new OracleParameter[] {
            OracleDataAccess.CreateParameter("P_DSC_EMAIL", OracleDbType.Varchar2, 500, ParameterDirection.Input, pEmail)
            ,OracleDataAccess.CreateParameter("P_CONTATO_USUARIO", OracleDbType.RefCursor, -1, ParameterDirection.Output, null)};
            DataTable dt = OracleDataAccess.ExecuteDataTable("GEOSIGA.PKG_SIGA_CONTATO.SP_SELECT_EXISTE_TOKEN", parametros);
            if (dt.Rows.Count > 0)
            {
                return dt;
            }
            else
            {
                return null;
            }

        }

        // Listar as mensagens específicas do remetente
        public DataTable ListarMensagens(string pEmail)
        {
            OracleParameter[] parametros = new OracleParameter[] {
             OracleDataAccess.CreateParameter("P_DSC_EMAIL", OracleDbType.Varchar2, 500, ParameterDirection.Input, pEmail)
            ,OracleDataAccess.CreateParameter("P_CONTATO_USUARIO", OracleDbType.RefCursor, -1, ParameterDirection.Output, null)};
            DataTable dt = OracleDataAccess.ExecuteDataTable("GEOSIGA.PKG_SIGA_CONTATO.SP_LIST_MENSAGENS", parametros);
            if (dt.Rows.Count > 0)
            {
                return dt;
            }
            else
            {
                return null;
            }
        }

        // Deleta o email e o token após a autenticação
        public void DeletarToken(string pEmail)
        {
            OracleConnection conn = OracleDataAccess.GetOracleConnection();
            conn.Open();
            OracleTransaction trans = conn.BeginTransaction();

            try
            {
                OracleParameter[] parametros = new OracleParameter[] {
                OracleDataAccess.CreateParameter("P_DSC_EMAIL", OracleDbType.Varchar2, 500, ParameterDirection.Input, pEmail)};
                OracleDataAccess.ExecuteNonQuery("GEOSIGA.PKG_SIGA_CONTATO.SP_DELETE_TOKEN", parametros, conn, trans);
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


        #region Remetente

        // Seleciona itens da tabela
        public DataTable SelecionarMensagem(string pCodigo)
        {
            OracleParameter[] parametros = new OracleParameter[] {
            OracleDataAccess.CreateParameter("P_ID", OracleDbType.Int32, 20, ParameterDirection.Input, Convert.ToInt32(pCodigo))
            ,OracleDataAccess.CreateParameter("P_CONTATO_USUARIO", OracleDbType.RefCursor, -1, ParameterDirection.Output, null)};
            DataTable dt = OracleDataAccess.ExecuteDataTable("GEOSIGA.PKG_SIGA_CONTATO.SP_SELECT", parametros);
            if (dt.Rows.Count > 0)
            {
                return dt;
            }
            else
            {
                return null;
            }
        }

        // Pesquisa itens na tabela
        public DataTable Listar()
        {
            OracleParameter[] parametros = new OracleParameter[] {
            OracleDataAccess.CreateParameter("P_CONTATO_USUARIO", OracleDbType.RefCursor, -1, ParameterDirection.Output, null)};
            DataTable dt = OracleDataAccess.ExecuteDataTable("GEOSIGA.PKG_SIGA_CONTATO.SP_LISTAR", parametros);
            return dt;
        }

        // Seleciona as respostas de uma mensagem
        public DataTable SelecionarResposta(string pCodigo)
        {
            OracleParameter[] parametros = new OracleParameter[] {
            OracleDataAccess.CreateParameter("P_ID", OracleDbType.Int32, 20, ParameterDirection.Input, Convert.ToInt32(pCodigo))
            ,OracleDataAccess.CreateParameter("P_CONTATO_USUARIO", OracleDbType.RefCursor, -1, ParameterDirection.Output, null)};
            DataTable dt = OracleDataAccess.ExecuteDataTable("GEOSIGA.PKG_SIGA_CONTATO.SP_SELECT_RESP", parametros);
            if (dt.Rows.Count > 0)
            {
                return dt;
            }
            else
            {
                return null;
            }

        }

        // Altera o Status de uma mensagem
        public void AlterarStatus(string pCodigo, int pStatus)
        {
            OracleConnection conn = OracleDataAccess.GetOracleConnection();
            conn.Open();
            OracleTransaction trans = conn.BeginTransaction();

            try
            {
                OracleParameter[] parametros = new OracleParameter[] {
                OracleDataAccess.CreateParameter("P_ID", OracleDbType.Int32, 20, ParameterDirection.Input, Convert.ToInt32(pCodigo))
               ,OracleDataAccess.CreateParameter("P_STATUS", OracleDbType.Int32, 20, ParameterDirection.Input, Convert.ToInt32(pStatus)) };
                //,OracleDataAccess.CreateParameter("P_CONTATO_USUARIO", OracleDbType.RefCursor, -1, ParameterDirection.Output, null)};
                OracleDataAccess.ExecuteNonQuery("GEOSIGA.PKG_SIGA_CONTATO.SP_UPDATE_STATUS", parametros, conn, trans);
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

        // Insere uma resposta
        public string InserirResposta(string pCodigo, string pResposta)
        {
            string id = "";
            OracleConnection conn = OracleDataAccess.GetOracleConnection();
            conn.Open();
            OracleTransaction trans = conn.BeginTransaction();

            try
            {
                OracleParameter[] parametros = new OracleParameter[] {
                OracleDataAccess.CreateParameter("P_ID_CONTATO", OracleDbType.Int32, 20, ParameterDirection.Input, Convert.ToInt32(pCodigo))
               ,OracleDataAccess.CreateParameter("P_RESPOSTA", OracleDbType.Varchar2, 4000, ParameterDirection.Input, pResposta)
               ,OracleDataAccess.CreateParameter("P_ID_RESPOSTA", OracleDbType.Varchar2, 4000, ParameterDirection.Output, null)};
                OracleDataAccess.ExecuteNonQuery("GEOSIGA.PKG_SIGA_CONTATO.SP_INSERT_RESP", parametros, conn, trans);

                id = parametros[2].Value.ToString();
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

        // Altera uma resposta
        public void AlterarResposta(string pCodigo, string pResposta)
        {
            OracleConnection conn = OracleDataAccess.GetOracleConnection();
            conn.Open();
            OracleTransaction trans = conn.BeginTransaction();

            try
            {
                OracleParameter[] parametros = new OracleParameter[] {
                OracleDataAccess.CreateParameter("P_ID", OracleDbType.Int32, 20, ParameterDirection.Input, Convert.ToInt32(pCodigo))
               ,OracleDataAccess.CreateParameter("P_RESPOSTA", OracleDbType.Varchar2, 4000, ParameterDirection.Input, pResposta)};
                OracleDataAccess.ExecuteNonQuery("GEOSIGA.PKG_SIGA_CONTATO.SP_UPDATE_RESP", parametros, conn, trans);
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

        // Lista as respostas anteriores
        public DataTable ListarRespostas(string pCodigo)
        {
            OracleParameter[] parametros = new OracleParameter[] {
            OracleDataAccess.CreateParameter("P_EMAIL_REMETENTE", OracleDbType.Varchar2, 1000, ParameterDirection.Input, pCodigo)
            ,OracleDataAccess.CreateParameter("P_CONTATO_USUARIO", OracleDbType.RefCursor, -1, ParameterDirection.Output, null)};
            DataTable dt = OracleDataAccess.ExecuteDataTable("GEOSIGA.PKG_SIGA_CONTATO.SP_LIST_RESP", parametros);
            if (dt.Rows.Count > 0)
            {
                return dt;
            }
            else
            {
                return null;
            }
        }

        #endregion


        #region Observações

        // Seleciona as observações de uma mensagem
        public DataTable ListarObservacoes(string pCodigo)
        {
            OracleParameter[] parametros = new OracleParameter[] {
            OracleDataAccess.CreateParameter("P_ID", OracleDbType.Int32, 20, ParameterDirection.Input, Convert.ToInt32(pCodigo))
            ,OracleDataAccess.CreateParameter("P_CONTATO_USUARIO", OracleDbType.RefCursor, -1, ParameterDirection.Output, null)};
            DataTable dt = OracleDataAccess.ExecuteDataTable("GEOSIGA.PKG_SIGA_CONTATO.SP_LIST_OBS", parametros);
            if (dt.Rows.Count > 0)
            {
                return dt;
            }
            else
            {
                return null;
            }
        }

        // Observações
        public DataTable SelecionarObservacao(string pCodigo)
        {
            OracleParameter[] parametros = new OracleParameter[] {
            OracleDataAccess.CreateParameter("P_ID", OracleDbType.Int32, 20, ParameterDirection.Input, Convert.ToInt32(pCodigo))
            ,OracleDataAccess.CreateParameter("P_CONTATO_USUARIO", OracleDbType.RefCursor, -1, ParameterDirection.Output, null)};
            DataTable dt = OracleDataAccess.ExecuteDataTable("GEOSIGA.PKG_SIGA_CONTATO.SP_SELECT_OBS", parametros);
            if (dt.Rows.Count > 0)
            {
                return dt;
            }
            else
            {
                return null;
            }
        }

        // Insere uma observação
        public void InserirObservacao(string pCodigo, string pObservacao, string pLinkArquivo)
        {
            OracleConnection conn = OracleDataAccess.GetOracleConnection();
            conn.Open();
            OracleTransaction trans = conn.BeginTransaction();

            try
            {
                OracleParameter[] parametros = new OracleParameter[] {
                OracleDataAccess.CreateParameter("P_ID", OracleDbType.Int32, 20, ParameterDirection.Input, Convert.ToInt32(pCodigo))
               ,OracleDataAccess.CreateParameter("P_OBSERVACAO", OracleDbType.Varchar2, 4000, ParameterDirection.Input, pObservacao)
               ,OracleDataAccess.CreateParameter("P_LINK_ARQUIVO", OracleDbType.Varchar2, 4000, ParameterDirection.Input, pLinkArquivo)};
                DataTable dt = OracleDataAccess.ExecuteDataTable("GEOSIGA.PKG_SIGA_CONTATO.SP_INSERT_OBS", parametros);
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

        // Altera uma observação
        public void AlterarObservacao(string pCodigo, string pObservacao, string pLinkArquivo)
        {

            OracleConnection conn = OracleDataAccess.GetOracleConnection();
            conn.Open();
            OracleTransaction trans = conn.BeginTransaction();

            try
            {
                OracleParameter[] parametros = new OracleParameter[] {
                OracleDataAccess.CreateParameter("P_ID", OracleDbType.Int32, 20, ParameterDirection.Input, Convert.ToInt32(pCodigo))
                ,OracleDataAccess.CreateParameter("P_OBSERVACAO", OracleDbType.Varchar2, 4000, ParameterDirection.Input, pObservacao)
                ,OracleDataAccess.CreateParameter("P_LINK_ARQUIVO", OracleDbType.Varchar2, 4000, ParameterDirection.Input, pLinkArquivo)};

                DataTable dt = OracleDataAccess.ExecuteDataTable("GEOSIGA.PKG_SIGA_CONTATO.SP_UPDATE_OBS", parametros);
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

        // Deleta uma observacao
        public void DeletarObservacao(string pCodigo)
        {
            OracleConnection conn = OracleDataAccess.GetOracleConnection();
            conn.Open();
            OracleTransaction trans = conn.BeginTransaction();

            try
            {
                OracleParameter[] parametros = new OracleParameter[] {
                OracleDataAccess.CreateParameter("P_ID", OracleDbType.Int32, 20, ParameterDirection.Input, Convert.ToInt32(pCodigo))};
                OracleDataAccess.ExecuteNonQuery("GEOSIGA.PKG_SIGA_CONTATO.SP_DELETE_OBS", parametros, conn, trans);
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


        #region Anexo

        // Lista os anexos
        public DataTable ListarAnexos(string pCodigo)
        {
            OracleParameter[] parametros = new OracleParameter[] {
            OracleDataAccess.CreateParameter("P_ID", OracleDbType.Int32, 20, ParameterDirection.Input, Convert.ToInt32(pCodigo))
            ,OracleDataAccess.CreateParameter("P_CONTATO_USUARIO", OracleDbType.RefCursor, -1, ParameterDirection.Output, null)};
            DataTable dt = OracleDataAccess.ExecuteDataTable("GEOSIGA.PKG_SIGA_CONTATO.SP_SELECT_ANEXO", parametros);
            if (dt.Rows.Count > 0)
            {
                return dt;
            }
            else
            {
                return null;
            }
        }

        // Insere um anexo
        public void InserirAnexo(string pIdRemetente, string pLinkArquivo)
        {
            OracleConnection conn = OracleDataAccess.GetOracleConnection();
            conn.Open();
            OracleTransaction trans = conn.BeginTransaction();

            try
            {
                OracleParameter[] parametros = new OracleParameter[] {
                OracleDataAccess.CreateParameter("P_ID_REMETENTE", OracleDbType.Int32, 20, ParameterDirection.Input, Convert.ToInt32(pIdRemetente))
               ,OracleDataAccess.CreateParameter("P_DSC_LINK_ARQUIVO", OracleDbType.Varchar2, 4000, ParameterDirection.Input, pLinkArquivo)};
                DataTable dt = OracleDataAccess.ExecuteDataTable("GEOSIGA.PKG_SIGA_CONTATO.SP_INSERT_ANEXO", parametros);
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

        // Altera um anexo
        public void AlterarAnexo(string pId, int pIndAnexo)
        {

            OracleConnection conn = OracleDataAccess.GetOracleConnection();
            conn.Open();
            OracleTransaction trans = conn.BeginTransaction();

            try
            {
                OracleParameter[] parametros = new OracleParameter[] {
                OracleDataAccess.CreateParameter("P_ID", OracleDbType.Int32, 20, ParameterDirection.Input, Convert.ToInt32(pId))
               ,OracleDataAccess.CreateParameter("P_IND_ANEXO", OracleDbType.Int32, 1, ParameterDirection.Input, pIndAnexo)};

                DataTable dt = OracleDataAccess.ExecuteDataTable("GEOSIGA.PKG_SIGA_CONTATO.SP_UPDATE_ANEXO", parametros);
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

        // Deleta um anexo
        public void DeletarAnexo(string pCodigo)
        {
            OracleConnection conn = OracleDataAccess.GetOracleConnection();
            conn.Open();
            OracleTransaction trans = conn.BeginTransaction();

            try
            {
                OracleParameter[] parametros = new OracleParameter[] {
                OracleDataAccess.CreateParameter("P_ID", OracleDbType.Int32, 20, ParameterDirection.Input, Convert.ToInt32(pCodigo))};
                OracleDataAccess.ExecuteNonQuery("GEOSIGA.PKG_SIGA_CONTATO.SP_DELETE_ANEXO", parametros, conn, trans);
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

    }
}