using System;
using System.Data;
using Oracle.ManagedDataAccess.Client;
using PortalSiga.OracleDAL;
using PortalSiga.Model.AreaRestrita.NovasCamadas;

namespace PortalSiga.OracleDAL.AreaRestrita.NovasCamadas
{
    public class NovasCamadasDAL
    {
        public NovasCamadasInfo Selecionar(string pCodigo)
        {
            OracleParameter[] parametros = new OracleParameter[] {
            OracleDataAccess.CreateParameter("P_ID", OracleDbType.Int32, 10, ParameterDirection.Input, Convert.ToInt32(pCodigo))
            ,OracleDataAccess.CreateParameter("P_SIGA_CTL_CAMADA", OracleDbType.RefCursor, -1, ParameterDirection.Output, null)};
            DataTable dt = OracleDataAccess.ExecuteDataTable("GEOSIGA.PKG_SIGA_CTL_CAMADA.SP_SELECT", parametros);

            if (dt.Rows.Count > 0)
            {
                DataRow dr = dt.Rows[0];
                return new NovasCamadasInfo(dr["ID"].ToString()
                                          , dr["COD_TEMA"].ToString()
                                          , dr["NOM_TEMA"].ToString()
                                          , dr["DSC_TITULO"].ToString()
                                          , dr["DSC_DESCRICAO"].ToString()
                                          , dr["NOM_CAMADA_SUGERIDA"].ToString()
                                          , dr["COD_CAMADA"].ToString()
                                          , dr["TPO_SITUACAO"].ToString()
                                          , dr["DSC_SITUACAO"].ToString()
                                          , dr["DTA_SOLICITAINI"].ToString()
                                          , dr["DTA_SOLICITAFIM"].ToString()
                                          , dr["TPO_CANAL_SOLICITA"].ToString()
                                          , dr["NOM_AREA_SOLICITA"].ToString()
                                          , dr["NOM_RESP_SOLICITA"].ToString()
                                          , dr["DTA_MODELAGEM_INI"].ToString()
                                          , dr["DTA_MODELAGEM_FIM"].ToString()
                                          , dr["DTA_VALIDACAO_INI"].ToString()
                                          , dr["DTA_VALIDACAO_FIM"].ToString()
                                          , dr["DTA_METADADO_INI"].ToString()
                                          , dr["DTA_METADADO_FIM"].ToString()
                                          , dr["DTA_DISP_CONEXAO"].ToString()
                                          , dr["DTA_PUBLICA_PORTAL"].ToString()
                                          , dr["NOM_RESP_MODELA"].ToString()
                                          , dr["IND_PUBLICA_RESTRITO"].ToString());
            }
            else
            {
                return null;
            }
        }
        public DataTable SelecionarRetornTable(string pCodigo)
        {
            OracleParameter[] parametros = new OracleParameter[] {
            OracleDataAccess.CreateParameter("P_ID", OracleDbType.Int32, 10, ParameterDirection.Input, Convert.ToInt32(pCodigo))
            ,OracleDataAccess.CreateParameter("P_SIGA_CTL_CAMADA", OracleDbType.RefCursor, -1, ParameterDirection.Output, null)};
            return OracleDataAccess.ExecuteDataTable("GEOSIGA.PKG_SIGA_CTL_CAMADA.SP_SELECT", parametros);
        }
        public void Incluir(NovasCamadasInfo Info)
        {
            OracleConnection conn = OracleDataAccess.GetOracleConnection();
            conn.Open();
            OracleTransaction trans = conn.BeginTransaction();

            try
            {
                OracleParameter[] parametros = new OracleParameter[] {
                OracleDataAccess.CreateParameter("P_COD_TEMA", OracleDbType.Varchar2,10, ParameterDirection.Input, Info.CodTema)
                ,OracleDataAccess.CreateParameter("P_DSC_TITULO", OracleDbType.Varchar2,500, ParameterDirection.Input, Info.DscTitulo)
                ,OracleDataAccess.CreateParameter("P_DSC_DESCRICAO", OracleDbType.Varchar2,1000, ParameterDirection.Input, Info.DscDescricao)
                ,OracleDataAccess.CreateParameter("P_NOM_CAMADA_SUGERIDA", OracleDbType.Varchar2,200, ParameterDirection.Input, Info.NomCamadaSugerida)
                ,OracleDataAccess.CreateParameter("P_COD_CAMADA", OracleDbType.Varchar2,10, ParameterDirection.Input, Info.CodCamada)
                ,OracleDataAccess.CreateParameter("P_TPO_SITUACAO", OracleDbType.Varchar2,100, ParameterDirection.Input, Info.TpoSituacao)
                ,OracleDataAccess.CreateParameter("DTA_SOLICITAINI", OracleDbType.Varchar2,10, ParameterDirection.Input, Info.DtaSolicitaIni)
                ,OracleDataAccess.CreateParameter("DTA_SOLICITAINI", OracleDbType.Varchar2,10, ParameterDirection.Input, Info.DtaSolicitaFim)
                ,OracleDataAccess.CreateParameter("P_TPO_CANAL_SOLICITA", OracleDbType.Varchar2,100, ParameterDirection.Input, Info.TpoCanalSolicita)
                ,OracleDataAccess.CreateParameter("P_NOM_AREA_SOLICITA", OracleDbType.Varchar2,500, ParameterDirection.Input, Info.NomAreaSolicita)
                ,OracleDataAccess.CreateParameter("P_NOM_RESP_SOLICITA", OracleDbType.Varchar2,500, ParameterDirection.Input, Info.NomRespSolicita)
                ,OracleDataAccess.CreateParameter("P_DTA_MODELAGEM_INI", OracleDbType.Varchar2,10, ParameterDirection.Input, Info.DtaModelagemIni)
                ,OracleDataAccess.CreateParameter("P_DTA_MODELAGEM_FIM", OracleDbType.Varchar2,10, ParameterDirection.Input, Info.DtaModelagemFim)
                ,OracleDataAccess.CreateParameter("P_DTA_VALIDACAO_INI", OracleDbType.Varchar2,10, ParameterDirection.Input, Info.DtaValidacaoIni)
                ,OracleDataAccess.CreateParameter("P_DTA_VALIDACAO_FIM", OracleDbType.Varchar2,10, ParameterDirection.Input, Info.DtaValidacaoFim)
                ,OracleDataAccess.CreateParameter("P_DTA_METADADO_INI", OracleDbType.Varchar2,10, ParameterDirection.Input, Info.DtaMetadadoIni)
                ,OracleDataAccess.CreateParameter("P_DTA_METADADO_FIM", OracleDbType.Varchar2,10, ParameterDirection.Input, Info.DtaMetadadoFim)
                ,OracleDataAccess.CreateParameter("P_DTA_DISP_CONEXAO", OracleDbType.Varchar2,10, ParameterDirection.Input, Info.DtaDispConexao)
                ,OracleDataAccess.CreateParameter("P_DTA_PUBLICA_PORTAL", OracleDbType.Varchar2,10, ParameterDirection.Input, Info.DtaPublicaPortal)
                ,OracleDataAccess.CreateParameter("P_NOM_RESP_MODELA", OracleDbType.Varchar2,500, ParameterDirection.Input, Info.NomRespModela)
                ,OracleDataAccess.CreateParameter("P_IND_PUBLICA_RESTRITO", OracleDbType.Varchar2,20, ParameterDirection.Input, Info.IndPublicaRestrito)};
                OracleDataAccess.ExecuteNonQuery("GEOSIGA.PKG_SIGA_CTL_CAMADA.SP_INSERT", parametros, conn, trans);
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
        public void Alterar(NovasCamadasInfo Info)
        {
            OracleConnection conn = OracleDataAccess.GetOracleConnection();
            conn.Open();
            OracleTransaction trans = conn.BeginTransaction();

            try
            {
                OracleParameter[] parametros = new OracleParameter[] {
                OracleDataAccess.CreateParameter("P_ID", OracleDbType.Int32,50, ParameterDirection.Input, Convert.ToInt32(Info.CId))
                ,OracleDataAccess.CreateParameter("P_COD_TEMA", OracleDbType.Varchar2,10, ParameterDirection.Input, Info.CodTema)
                ,OracleDataAccess.CreateParameter("P_DSC_TITULO", OracleDbType.Varchar2,500, ParameterDirection.Input, Info.DscTitulo)
                ,OracleDataAccess.CreateParameter("P_DSC_DESCRICAO", OracleDbType.Varchar2,1000, ParameterDirection.Input, Info.DscDescricao)
                ,OracleDataAccess.CreateParameter("P_NOM_CAMADA_SUGERIDA", OracleDbType.Varchar2,200, ParameterDirection.Input, Info.NomCamadaSugerida)
                ,OracleDataAccess.CreateParameter("P_COD_CAMADA", OracleDbType.Varchar2,10, ParameterDirection.Input, Info.CodCamada)
                ,OracleDataAccess.CreateParameter("P_TPO_SITUACAO", OracleDbType.Varchar2,100, ParameterDirection.Input, Info.TpoSituacao)
                ,OracleDataAccess.CreateParameter("DTA_SOLICITAINI", OracleDbType.Varchar2,10, ParameterDirection.Input, Info.DtaSolicitaIni)
                ,OracleDataAccess.CreateParameter("DTA_SOLICITAFIM", OracleDbType.Varchar2,10, ParameterDirection.Input, Info.DtaSolicitaFim)
                ,OracleDataAccess.CreateParameter("P_TPO_CANAL_SOLICITA", OracleDbType.Varchar2,100, ParameterDirection.Input, Info.TpoCanalSolicita)
                ,OracleDataAccess.CreateParameter("P_NOM_AREA_SOLICITA", OracleDbType.Varchar2,500, ParameterDirection.Input, Info.NomAreaSolicita)
                ,OracleDataAccess.CreateParameter("P_NOM_RESP_SOLICITA", OracleDbType.Varchar2,500, ParameterDirection.Input, Info.NomRespSolicita)
                ,OracleDataAccess.CreateParameter("P_DTA_MODELAGEM_INI", OracleDbType.Varchar2,10, ParameterDirection.Input, Info.DtaModelagemIni)
                ,OracleDataAccess.CreateParameter("P_DTA_MODELAGEM_FIM", OracleDbType.Varchar2,10, ParameterDirection.Input, Info.DtaModelagemFim)
                ,OracleDataAccess.CreateParameter("P_DTA_VALIDACAO_INI", OracleDbType.Varchar2,10, ParameterDirection.Input, Info.DtaValidacaoIni)
                ,OracleDataAccess.CreateParameter("P_DTA_VALIDACAO_FIM", OracleDbType.Varchar2,10, ParameterDirection.Input, Info.DtaValidacaoFim)
                ,OracleDataAccess.CreateParameter("P_DTA_METADADO_INI", OracleDbType.Varchar2,10, ParameterDirection.Input, Info.DtaMetadadoIni)
                ,OracleDataAccess.CreateParameter("P_DTA_METADADO_FIM", OracleDbType.Varchar2,10, ParameterDirection.Input, Info.DtaMetadadoFim)
                ,OracleDataAccess.CreateParameter("P_DTA_DISP_CONEXAO", OracleDbType.Varchar2,10, ParameterDirection.Input, Info.DtaDispConexao)
                ,OracleDataAccess.CreateParameter("P_DTA_PUBLICA_PORTAL", OracleDbType.Varchar2,10, ParameterDirection.Input, Info.DtaPublicaPortal)
                ,OracleDataAccess.CreateParameter("P_NOM_RESP_MODELA", OracleDbType.Varchar2,500, ParameterDirection.Input, Info.NomRespModela)
                ,OracleDataAccess.CreateParameter("P_IND_PUBLICA_RESTRITO", OracleDbType.Varchar2,20, ParameterDirection.Input, Info.IndPublicaRestrito)};
                OracleDataAccess.ExecuteNonQuery("GEOSIGA.PKG_SIGA_CTL_CAMADA.SP_UPDATE", parametros, conn, trans);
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
            OracleDataAccess.CreateParameter("P_ID", OracleDbType.Int32, 10, ParameterDirection.Input, Convert.ToInt32(pCodigo))};
            OracleDataAccess.ExecuteNonQuery("GEOSIGA.PKG_SIGA_CTL_CAMADA.SP_DELETE", parametros);
        }
        public DataTable Listar()
        {
            OracleParameter[] parametros = new OracleParameter[] {
            OracleDataAccess.CreateParameter("P_SIGA_CTL_CAMADA", OracleDbType.RefCursor, -1, ParameterDirection.Output, null)};
            DataTable dt = OracleDataAccess.ExecuteDataTable("GEOSIGA.PKG_SIGA_CTL_CAMADA.SP_LIST", parametros);
            return dt;
        }
        public DataTable Pesquisar(string pSituacao, string pTema)
        {
            OracleParameter[] parametros = new OracleParameter[] {
            OracleDataAccess.CreateParameter("P_TPO_SITUACAO", OracleDbType.Varchar2, 150, ParameterDirection.Input, pSituacao)
            ,OracleDataAccess.CreateParameter("P_COD_TEMA", OracleDbType.Varchar2, 150, ParameterDirection.Input, pTema)
            ,OracleDataAccess.CreateParameter("P_SIGA_CTL_CAMADA", OracleDbType.RefCursor, -1, ParameterDirection.Output, null)};
            DataTable dt = OracleDataAccess.ExecuteDataTable("GEOSIGA.PKG_SIGA_CTL_CAMADA.SP_SEARCH", parametros);
            return dt;
        }
        public DataTable ComboCanal()
        {
            OracleParameter[] parametros = new OracleParameter[] {
            OracleDataAccess.CreateParameter("P_SIGA_CTL_CAMADA", OracleDbType.RefCursor, -1, ParameterDirection.Output, null)};
            DataTable dt = OracleDataAccess.ExecuteDataTable("GEOSIGA.PKG_SIGA_CTL_CAMADA.SP_COMBO_CANAL", parametros);
            return dt;
        }
        public DataTable ComboSituacao()
        {
            OracleParameter[] parametros = new OracleParameter[] {
            OracleDataAccess.CreateParameter("P_SIGA_CTL_CAMADA", OracleDbType.RefCursor, -1, ParameterDirection.Output, null)};
            DataTable dt = OracleDataAccess.ExecuteDataTable("GEOSIGA.PKG_SIGA_CTL_CAMADA.SP_COMBO_SITUACAO", parametros);
            return dt;
        }

        public DataTable SelecionarDados(string pIdDados)
        {
            OracleParameter[] parametros = new OracleParameter[] {
            OracleDataAccess.CreateParameter("P_ID", OracleDbType.Int32, 150, ParameterDirection.Input, Convert.ToInt32(pIdDados))
            ,OracleDataAccess.CreateParameter("P_SIGA_CTL_CAMADA", OracleDbType.RefCursor, -1, ParameterDirection.Output, null)};
            DataTable dt = OracleDataAccess.ExecuteDataTable("GEOSIGA.PKG_SIGA_CTL_CAMADA.SP_SELECT_DADOS", parametros);
            return dt;
        }
        public void IncluirDados(string pIDNovaCamada, string pObservacao)
        {
            OracleConnection conn = OracleDataAccess.GetOracleConnection();
            conn.Open();
            OracleTransaction trans = conn.BeginTransaction();

            try
            {
                OracleParameter[] parametros = new OracleParameter[] {
                OracleDataAccess.CreateParameter("P_ID_SIGA_CTL_CAMADA", OracleDbType.Int32, 150, ParameterDirection.Input, Convert.ToInt32(pIDNovaCamada))
                ,OracleDataAccess.CreateParameter("P_DSC_OBSERVACAO", OracleDbType.Varchar2,1000, ParameterDirection.Input, pObservacao)};
                OracleDataAccess.ExecuteNonQuery("GEOSIGA.PKG_SIGA_CTL_CAMADA.SP_INSERT_DADOS", parametros, conn, trans);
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
        public void AlterarDados(string pID, string pObservacao)
        {
            OracleConnection conn = OracleDataAccess.GetOracleConnection();
            conn.Open();
            OracleTransaction trans = conn.BeginTransaction();

            try
            {
                OracleParameter[] parametros = new OracleParameter[] {
                OracleDataAccess.CreateParameter("P_ID", OracleDbType.Int32, 150, ParameterDirection.Input, Convert.ToInt32(pID))
                ,OracleDataAccess.CreateParameter("P_DSC_OBSERVACAO", OracleDbType.Varchar2,1000, ParameterDirection.Input, pObservacao)};
                OracleDataAccess.ExecuteNonQuery("GEOSIGA.PKG_SIGA_CTL_CAMADA.SP_UPDATE_DADOS", parametros, conn, trans);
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
        public DataTable ListarDados(string pIDNovaCamada)
        {
            OracleParameter[] parametros = new OracleParameter[] {
            OracleDataAccess.CreateParameter("P_ID_SIGA_CTL_CAMADA", OracleDbType.Int32, 150, ParameterDirection.Input, Convert.ToInt32(pIDNovaCamada))
            ,OracleDataAccess.CreateParameter("P_SIGA_CTL_CAMADA", OracleDbType.RefCursor, -1, ParameterDirection.Output, null)};
            DataTable dt = OracleDataAccess.ExecuteDataTable("GEOSIGA.PKG_SIGA_CTL_CAMADA.SP_LIST_DADOS", parametros);
            return dt;
        }
        public DataTable SelecionarDescricao(string pIdDescricao)
        {
            OracleParameter[] parametros = new OracleParameter[] {
            OracleDataAccess.CreateParameter("P_ID_DESC", OracleDbType.Int32, 150, ParameterDirection.Input, Convert.ToInt32(pIdDescricao))
            ,OracleDataAccess.CreateParameter("P_SIGA_CTL_CAMADA", OracleDbType.RefCursor, -1, ParameterDirection.Output, null)};
            DataTable dt = OracleDataAccess.ExecuteDataTable("GEOSIGA.PKG_SIGA_CTL_CAMADA.SP_SELECT_DADOS", parametros);
            return dt;
        }

        public DataTable ListarDadosDesc(string pIDNovaCamada)
        {
            OracleParameter[] parametros = new OracleParameter[] {
            OracleDataAccess.CreateParameter("P_ID_SIGA_CTL_CAMADA", OracleDbType.Int32, 150, ParameterDirection.Input, Convert.ToInt32(pIDNovaCamada))
            ,OracleDataAccess.CreateParameter("P_SIGA_CTL_CAMADA", OracleDbType.RefCursor, -1, ParameterDirection.Output, null)};
            DataTable dt = OracleDataAccess.ExecuteDataTable("GEOSIGA.PKG_SIGA_CTL_CAMADA.SP_LIST_DADOS_DESC", parametros);
            return dt;
        }
    }
}