using PortalSiga.Model.AreaRestrita.PlanejUrbano;
using Oracle.ManagedDataAccess.Client;
using PortalSiga.OracleDAL;
using System;
using System.Data;

namespace PortalSiga.OracleDAL.AreaRestrita.PlanejUrbano
{
    public class EnderecoDigitalDAL
    {
        public DataTable Selecionar(string pCodigo)
        {
            OracleParameter[] parametros = new OracleParameter[] {
            OracleDataAccess.CreateParameter("P_ID", OracleDbType.Int32, 20, ParameterDirection.Input, Convert.ToInt32(pCodigo))
            ,OracleDataAccess.CreateParameter("P_SIGA_CTL_END_DIGITAL", OracleDbType.RefCursor, -1, ParameterDirection.Output, null)};
            DataTable dt = OracleDataAccess.ExecuteDataTable("GEOSIGA.PKG_SIGA_CTL_END_DIGITAL.SP_SELECT", parametros);
            return dt;
        }
        public string Incluir(EnderecoDigInfo Info)
        {
            string id = "";
            OracleConnection conn = OracleDataAccess.GetOracleConnection();
            conn.Open();
            OracleTransaction trans = conn.BeginTransaction();

            try
            {
                OracleParameter[] parametros = new OracleParameter[] {
                OracleDataAccess.CreateParameter("P_NOM_SOLICITANTE", OracleDbType.Varchar2,200, ParameterDirection.Input, Info.NomSolicitante)
                ,OracleDataAccess.CreateParameter("P_DSC_EMAIL", OracleDbType.Varchar2,200, ParameterDirection.Input, Info.Email)
                ,OracleDataAccess.CreateParameter("P_NUM_TELEFONE", OracleDbType.Varchar2,50, ParameterDirection.Input, Info.Telefone)
                ,OracleDataAccess.CreateParameter("P_DSC_ASSUNTO", OracleDbType.Varchar2,50, ParameterDirection.Input, Info.Assunto)
                ,OracleDataAccess.CreateParameter("P_DSC_SOLICITACAO", OracleDbType.Varchar2,2000, ParameterDirection.Input, Info.Solicitacao)
                ,OracleDataAccess.CreateParameter("P_DSC_COMUNIDADE", OracleDbType.Varchar2,100, ParameterDirection.Input, Info.Comunidade)
                ,OracleDataAccess.CreateParameter("P_ID_SOLICITACAO", OracleDbType.Varchar2,100, ParameterDirection.Output, null)};
                OracleDataAccess.ExecuteNonQuery("GEOSIGA.PKG_SIGA_CTL_END_DIGITAL.SP_INSERT", parametros, conn, trans);
                trans.Commit();
                id = parametros[6].Value.ToString();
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
        public void Deletar(string pCodigo)
        {
            OracleParameter[] parametros = new OracleParameter[] {
            OracleDataAccess.CreateParameter("P_ID", OracleDbType.Int32, 20, ParameterDirection.Input, Convert.ToInt32(pCodigo))};
            OracleDataAccess.ExecuteNonQuery("GEOSIGA.PKG_SIGA_CTL_END_DIGITAL.SP_DELETE", parametros);
        }
        public DataTable Listar()
        {
            OracleParameter[] parametros = new OracleParameter[] {
            OracleDataAccess.CreateParameter("P_SIGA_CTL_END_DIGITAL", OracleDbType.RefCursor, -1, ParameterDirection.Output, null)};
            DataTable dt = OracleDataAccess.ExecuteDataTable("GEOSIGA.PKG_SIGA_CTL_END_DIGITAL.SP_LIST", parametros);
            return dt;
        }
        public void AlterarSolicitacaoAnexo(string pCodigo, string pDscLink)
        {
            OracleConnection conn = OracleDataAccess.GetOracleConnection();
            conn.Open();
            OracleTransaction trans = conn.BeginTransaction();

            try
            {
                OracleParameter[] parametros = new OracleParameter[] {
                OracleDataAccess.CreateParameter("P_ID", OracleDbType.Int32, 20, ParameterDirection.Input, Convert.ToInt32(pCodigo))
               ,OracleDataAccess.CreateParameter("P_DSC_LINK_ARQUIVO", OracleDbType.Varchar2, 4000, ParameterDirection.Input, pDscLink) };
                OracleDataAccess.ExecuteNonQuery("GEOSIGA.PKG_SIGA_CTL_END_DIGITAL.SP_UPDATE", parametros, conn, trans);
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

        // Anexo
        public DataTable SelecionarAnexo(string pCodigo)
        {
            OracleParameter[] parametros = new OracleParameter[] {
            OracleDataAccess.CreateParameter("P_ID_CONTATO", OracleDbType.Int32, 20, ParameterDirection.Input, Convert.ToInt32(pCodigo))
            ,OracleDataAccess.CreateParameter("P_SIGA_CTL_END_DIGITAL", OracleDbType.RefCursor, -1, ParameterDirection.Output, null)};
            DataTable dt = OracleDataAccess.ExecuteDataTable("GEOSIGA.PKG_SIGA_CTL_END_DIGITAL.SP_SELECT_ANEXO", parametros);
            return dt;
        }
        public void InserirAnexo(string pIdContato, string pLinkArquivo)
        {
            OracleConnection conn = OracleDataAccess.GetOracleConnection();
            conn.Open();
            OracleTransaction trans = conn.BeginTransaction();

            try
            {
                OracleParameter[] parametros = new OracleParameter[] {
                OracleDataAccess.CreateParameter("P_ID_CONTATO", OracleDbType.Int32, 20, ParameterDirection.Input, Convert.ToInt32(pIdContato))
               ,OracleDataAccess.CreateParameter("P_DSC_LINK_ARQUIVO", OracleDbType.Varchar2, 4000, ParameterDirection.Input, pLinkArquivo)};
                DataTable dt = OracleDataAccess.ExecuteDataTable("GEOSIGA.PKG_SIGA_CTL_END_DIGITAL.SP_INSERT_ANEXO", parametros);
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
        public void DeletarAnexo(string pCodigo)
        {
            OracleConnection conn = OracleDataAccess.GetOracleConnection();
            conn.Open();
            OracleTransaction trans = conn.BeginTransaction();

            try
            {
                OracleParameter[] parametros = new OracleParameter[] {
                OracleDataAccess.CreateParameter("P_ID", OracleDbType.Int32, 20, ParameterDirection.Input, Convert.ToInt32(pCodigo))};
                OracleDataAccess.ExecuteNonQuery("GEOSIGA.PKG_SIGA_CTL_END_DIGITAL.SP_DELETE_ANEXO", parametros, conn, trans);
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

        // Observações
        public DataTable SelecionarObservacao(string pCodigo)
        {
            OracleParameter[] parametros = new OracleParameter[] {
            OracleDataAccess.CreateParameter("P_ID", OracleDbType.Int32, 20, ParameterDirection.Input, Convert.ToInt32(pCodigo))
            ,OracleDataAccess.CreateParameter("P_CONTATO_USUARIO", OracleDbType.RefCursor, -1, ParameterDirection.Output, null)};
            DataTable dt = OracleDataAccess.ExecuteDataTable("GEOSIGA.PKG_SIGA_CTL_END_DIGITAL.SP_SELECT_OBS", parametros);
            if (dt.Rows.Count > 0)
            {
                return dt;
            }
            else
            {
                return null;
            }
        }
        public void InserirObservacao(string pCodigoContato, string pObservacao, string pLinkArquivo)
        {
            OracleConnection conn = OracleDataAccess.GetOracleConnection();
            conn.Open();
            OracleTransaction trans = conn.BeginTransaction();

            try
            {
                OracleParameter[] parametros = new OracleParameter[] {
                OracleDataAccess.CreateParameter("P_ID_CONTATO", OracleDbType.Int32, 20, ParameterDirection.Input, Convert.ToInt32(pCodigoContato))
               ,OracleDataAccess.CreateParameter("P_OBSERVACAO", OracleDbType.Varchar2, 4000, ParameterDirection.Input, pObservacao)
               ,OracleDataAccess.CreateParameter("P_LINK_ARQUIVO", OracleDbType.Varchar2, 4000, ParameterDirection.Input, pLinkArquivo)};
                DataTable dt = OracleDataAccess.ExecuteDataTable("GEOSIGA.PKG_SIGA_CTL_END_DIGITAL.SP_INSERT_OBS", parametros);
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

                DataTable dt = OracleDataAccess.ExecuteDataTable("GEOSIGA.PKG_SIGA_CTL_END_DIGITAL.SP_UPDATE_OBS", parametros);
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
        public void DeletarObservacao(string pCodigo)
        {
            OracleConnection conn = OracleDataAccess.GetOracleConnection();
            conn.Open();
            OracleTransaction trans = conn.BeginTransaction();

            try
            {
                OracleParameter[] parametros = new OracleParameter[] {
                OracleDataAccess.CreateParameter("P_ID", OracleDbType.Int32, 20, ParameterDirection.Input, Convert.ToInt32(pCodigo))};
                OracleDataAccess.ExecuteNonQuery("GEOSIGA.PKG_SIGA_CTL_END_DIGITAL.SP_DELETE_OBS", parametros, conn, trans);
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

        // Respostas
        public DataTable SelecionarResposta(string pCodigoContato)
        {
            OracleParameter[] parametros = new OracleParameter[]
            {
                OracleDataAccess.CreateParameter("P_ID_CONTATO", OracleDbType.Int32, 20, ParameterDirection.Input, Convert.ToInt32(pCodigoContato))
               ,OracleDataAccess.CreateParameter("P_CONTATO_USUARIO", OracleDbType.RefCursor, -1, ParameterDirection.Output, null)
            };
            DataTable dt = OracleDataAccess.ExecuteDataTable("GEOSIGA.PKG_SIGA_CTL_END_DIGITAL.SP_SELECT_RESP", parametros);
            if (dt.Rows.Count > 0)
            {
                return dt;
            }
            else
            {
                return null;
            }
        }
        public void InserirResposta(string pCodigoContato, string pDscResposta, string pDscUsrResposta)
        {
            OracleConnection conn = OracleDataAccess.GetOracleConnection();
            conn.Open();
            OracleTransaction trans = conn.BeginTransaction();
            try
            {
                OracleParameter[] parametros = new OracleParameter[]
                {
                    OracleDataAccess.CreateParameter("P_ID_CONTATO", OracleDbType.Int32, 20, ParameterDirection.Input, Convert.ToInt32(pCodigoContato))
                   ,OracleDataAccess.CreateParameter("P_RESPOSTA", OracleDbType.Varchar2, 4000, ParameterDirection.Input, pDscResposta)
                   ,OracleDataAccess.CreateParameter("P_DSC_USR_RESPOSTA", OracleDbType.Varchar2, 2000, ParameterDirection.Input, pDscUsrResposta)
                };
                DataTable dt = OracleDataAccess.ExecuteDataTable("GEOSIGA.PKG_SIGA_CTL_END_DIGITAL.SP_INSERT_RESP", parametros);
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
        public void AlterarResposta(string pCodigoContato, string pResposta, string pDscUsrResposta)
        {
            OracleConnection conn = OracleDataAccess.GetOracleConnection();
            conn.Open();
            OracleTransaction trans = conn.BeginTransaction();

            try
            {
                OracleParameter[] parametros = new OracleParameter[] {
                OracleDataAccess.CreateParameter("P_ID_CONTATO", OracleDbType.Int32, 20, ParameterDirection.Input, Convert.ToInt32(pCodigoContato))
               ,OracleDataAccess.CreateParameter("P_RESPOSTA", OracleDbType.Varchar2, 4000, ParameterDirection.Input, pResposta)
               ,OracleDataAccess.CreateParameter("P_DSC_USR_RESPOSTA", OracleDbType.Varchar2, 4000, ParameterDirection.Input, pDscUsrResposta)};
                OracleDataAccess.ExecuteNonQuery("GEOSIGA.PKG_SIGA_CTL_END_DIGITAL.SP_UPDATE_RESP", parametros, conn, trans);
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
        public void AlterarDtaEnvioEmail(string pCodigoContato)
        {
            OracleConnection conn = OracleDataAccess.GetOracleConnection();
            conn.Open();
            OracleTransaction trans = conn.BeginTransaction();

            try
            {
                OracleParameter[] parametros = new OracleParameter[] {
                OracleDataAccess.CreateParameter("P_ID_CONTATO", OracleDbType.Int32,60, ParameterDirection.Input, Convert.ToInt32(pCodigoContato))};
                OracleDataAccess.ExecuteNonQuery("GEOSIGA.PKG_SIGA_CTL_END_DIGITAL.SP_UPDATE_DTA_EMAIL", parametros, conn, trans);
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