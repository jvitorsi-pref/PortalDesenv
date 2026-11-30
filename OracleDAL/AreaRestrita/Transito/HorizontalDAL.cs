using PortalSiga.Model.AreaRestrita.Transito;
using Newtonsoft.Json;
using Oracle.ManagedDataAccess.Client;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;

namespace PortalSiga.OracleDAL.AreaRestrita.Transito
{
    public class HorizontalDAL
    {
        #region Dados Principais
        public HorizontalInfo Selecionar(string pCodigo, string pEmailUsuario)
        {
            OracleParameter[] parametros = new OracleParameter[] {
            OracleDataAccess.CreateParameter("P_ID", OracleDbType.Int32,100, ParameterDirection.Input, Convert.ToInt32(pCodigo))
           ,OracleDataAccess.CreateParameter("P_DSC_EMAIL_USR_EDICAO", OracleDbType.Varchar2,500, ParameterDirection.Input, pEmailUsuario.ToLower())
           ,OracleDataAccess.CreateParameter("P_MUR_SINALIZ_HORIZONTAL", OracleDbType.RefCursor, -1, ParameterDirection.Output, null)};
            DataTable dtInfo = OracleDataAccess.ExecuteDataTable("GEOSIGA.PKG_MUR_SINALIZ_HORIZONTAL.SP_SELECT", parametros);

            if (dtInfo.Rows.Count > 0)
            {
                DataRow drInfo = dtInfo.Rows[0];
                return new HorizontalInfo(drInfo["ID"].ToString()
                                        , drInfo["NUM_OS"].ToString()
                                        , drInfo["DTA_CRIACAO"].ToString()
                                        , drInfo["DSC_ANO"].ToString()
                                        , drInfo["DSC_PERIODO"].ToString()
                                        , drInfo["COD_LOGRADOURO_1"].ToString()
                                        , drInfo["NOM_LOGRADOURO_1"].ToString()
                                        , drInfo["COD_LOGRADOURO_2"].ToString()
                                        , drInfo["NOM_LOGRADOURO_2"].ToString()
                                        , drInfo["NUM_LOG_INICIO"].ToString()
                                        , drInfo["NUM_LOG_FIM"].ToString()
                                        , drInfo["COD_BAIRRO"].ToString()
                                        , drInfo["COD_SETOR"].ToString()
                                        , drInfo["DSC_LATITUDE"].ToString()
                                        , drInfo["DSC_LONGITUDE"].ToString()
                                        , drInfo["IND_RESP_OS"].ToString()
                                        , drInfo["IND_RESP_GERAL"].ToString()
                                        , drInfo["DSC_TPO_SERVICO"].ToString()
                                        , drInfo["IND_PROCEDENCIA"].ToString()
                                        , drInfo["DSC_PROCEDENCIA"].ToString()
                                        , drInfo["TPO_EXEC_SERVICO"].ToString()
                                        , drInfo["IND_EXEC_MOP_CTDA"].ToString()
                                        , drInfo["NUM_MEDICAO_MOP"].ToString()
                                        , drInfo["DSC_REF_OS_CTDA"].ToString()
                                        , drInfo["NUM_MEDICAO_CTDA"].ToString()
                                        , drInfo["DTA_INICIO_SERV"].ToString()
                                        , drInfo["DTA_TERMINO_SERV"].ToString()
                                        , drInfo["DSC_HR_INICIO_SERV"].ToString()
                                        , drInfo["DSC_HR_TERMINO_SERV"].ToString()
                                        , drInfo["TPO_GEOMETRIA"].ToString()
                                        , drInfo["ENDERECO"].ToString()
                                        , drInfo["NOM_LOG_COMP"].ToString()
                                        , drInfo["COD_LOG_COMP"].ToString()
                                        , drInfo["NOM_BAIRRO_COMP"].ToString()
                                        , drInfo["COD_BAIRRO_COMP"].ToString()
                                        , drInfo["DSC_DOCUMENTO"].ToString()
                                        , drInfo.Table.Columns.Contains("NUM_OS_COMPLEMENTAR") ? drInfo["NUM_OS_COMPLEMENTAR"].ToString() : null
                                        , drInfo["EDICAO_DISPONIVEL"].ToString()
                                        , drInfo["DSC_EMAIL_USR_EDICAO"].ToString());
            }
            else
            {
                return null;
            }
        }
        public DataTable SelecionarDT(string Id, string pEmailUsuario)
        {
            OracleParameter[] parametros = new OracleParameter[] {
            OracleDataAccess.CreateParameter("P_ID", OracleDbType.Int32,100, ParameterDirection.Input, Convert.ToInt32(Id))
           ,OracleDataAccess.CreateParameter("P_DSC_EMAIL_USR_EDICAO", OracleDbType.Varchar2,500, ParameterDirection.Input, pEmailUsuario.ToLower())
           ,OracleDataAccess.CreateParameter("P_MUR_SINALIZ_HORIZONTAL", OracleDbType.RefCursor, -1, ParameterDirection.Output, null)};
            DataTable dtInfo = OracleDataAccess.ExecuteDataTable("GEOSIGA.PKG_MUR_SINALIZ_HORIZONTAL.SP_SELECT", parametros);

            return dtInfo;
        }
        public string Incluir(HorizontalInfo Info, out string resultadoGeometria, out string jsonResultado)
        {
            OracleParameter pIdNovo = OracleDataAccess.CreateParameter(
                "P_ID_NOVO",
                OracleDbType.Int32,
                50,
                ParameterDirection.Output,
                null
            );
            OracleParameter mensagem = OracleDataAccess.CreateParameter(
                "P_MENSAGEM",
                OracleDbType.Varchar2,
                100,
                ParameterDirection.Output,
                null
            );
            OracleParameter sucesso = OracleDataAccess.CreateParameter(
                "P_SUCESSO",
                OracleDbType.Int32,
                100,
                ParameterDirection.Output,
                null
            );
            DataTable dt = new DataTable();
            resultadoGeometria = "";
            jsonResultado = "";

            try
            {
                OracleParameter[] parametros = new OracleParameter[] {
                    //Email usuario logado
                    OracleDataAccess.CreateParameter("P_DSC_EMAIL_USR_EDICAO", OracleDbType.Varchar2, 150, ParameterDirection.Input, Info.EmailUsuarioEdicao),

                    // ---------------------------------------------------------------------
                    // ADMINISTRAÇÃO - obrigatórios
                    // ---------------------------------------------------------------------
                    OracleDataAccess.CreateParameter("P_NUM_OS", OracleDbType.Varchar2, 10, ParameterDirection.Input, Info.NumOS),
                    OracleDataAccess.CreateParameter("P_DSC_PERIODO", OracleDbType.Varchar2, 50, ParameterDirection.Input, Info.Periodo),
                    OracleDataAccess.CreateParameter("P_ID_RESP_OS", OracleDbType.Int32, 50, ParameterDirection.Input,
                        string.IsNullOrWhiteSpace(Info.ResponsavelOS) ? (object)DBNull.Value : Convert.ToInt32(Info.ResponsavelOS)),
                    OracleDataAccess.CreateParameter("P_ID_RESP_GERAL", OracleDbType.Int32, 50, ParameterDirection.Input,
                        string.IsNullOrWhiteSpace(Info.ResponsavelGER) ? (object)DBNull.Value : Convert.ToInt32(Info.ResponsavelGER)),
                    OracleDataAccess.CreateParameter("P_ID_PROCEDENCIA", OracleDbType.Int32, 50, ParameterDirection.Input,
                        string.IsNullOrWhiteSpace(Info.IndProcedencia) ? (object)DBNull.Value : Convert.ToInt32(Info.IndProcedencia)),
                    OracleDataAccess.CreateParameter("P_DSC_PROCEDENCIA", OracleDbType.Varchar2, 120, ParameterDirection.Input, Info.DscProcedencia),

                    // ---------------------------------------------------------------------
                    // LOCALIZAÇÃO - obrigatórios mínimos conforme tela
                    // ---------------------------------------------------------------------
                    OracleDataAccess.CreateParameter("P_DSC_ENDERECO", OracleDbType.Varchar2, 500, ParameterDirection.Input, Info.Endereco),
                    OracleDataAccess.CreateParameter("P_COD_LOGRADOURO_1", OracleDbType.Int32, 10, ParameterDirection.Input,
                        string.IsNullOrWhiteSpace(Info.CodLog1) ? (object)DBNull.Value : Convert.ToInt32(Info.CodLog1)),
                    OracleDataAccess.CreateParameter("P_COD_BAIRRO", OracleDbType.Int32, 10, ParameterDirection.Input,
                        string.IsNullOrWhiteSpace(Info.CodBairro) ? (object)DBNull.Value : Convert.ToInt32(Info.CodBairro)),

                    // ---------------------------------------------------------------------
                    // SERVIÇO - obrigatórios
                    // ---------------------------------------------------------------------
                    OracleDataAccess.CreateParameter("P_DTA_INICIO", OracleDbType.Date, 10, ParameterDirection.Input,
                        string.IsNullOrWhiteSpace(Info.DtaInicioServ) ? (object)DBNull.Value : Convert.ToDateTime(Info.DtaInicioServ)),
                    OracleDataAccess.CreateParameter("P_DSC_HR_INICIO", OracleDbType.Varchar2, 5, ParameterDirection.Input, Info.DscHrInicioServ),
                    OracleDataAccess.CreateParameter("P_DSC_TPO_SERVICO", OracleDbType.Varchar2, 50, ParameterDirection.Input, Info.TpoServico),
                    OracleDataAccess.CreateParameter("P_TPO_EXEC_SERVICO", OracleDbType.Varchar2, 10, ParameterDirection.Input,
                        string.IsNullOrWhiteSpace(Info.TpoExecServico) || Info.TpoExecServico == "Selecione" ? (object)DBNull.Value : Info.TpoExecServico),
                    OracleDataAccess.CreateParameter("P_ID_EXEC_MOB_CTDA", OracleDbType.Int32, 10, ParameterDirection.Input,
                        string.IsNullOrWhiteSpace(Info.IndMOPCTDA) ? (object)DBNull.Value : Convert.ToInt32(Info.IndMOPCTDA)),

                    // ---------------------------------------------------------------------
                    // ADMINISTRAÇÃO - opcionais
                    // ---------------------------------------------------------------------
                    OracleDataAccess.CreateParameter("P_DTA_CRIACAO", OracleDbType.Date, 10, ParameterDirection.Input,
                        string.IsNullOrWhiteSpace(Info.DtaCriacao) ? (object)DBNull.Value : Convert.ToDateTime(Info.DtaCriacao)),
                    OracleDataAccess.CreateParameter("P_DSC_ANO", OracleDbType.Varchar2, 4, ParameterDirection.Input, Info.Ano),
                    OracleDataAccess.CreateParameter("P_DSC_DOCUMENTO", OracleDbType.Varchar2, 250, ParameterDirection.Input, Info.DscDocumento),

                    // ---------------------------------------------------------------------
                    // LOCALIZAÇÃO - opcionais
                    // ---------------------------------------------------------------------
                    OracleDataAccess.CreateParameter("P_COD_LOGRADOURO_2", OracleDbType.Int32, 10, ParameterDirection.Input,
                        string.IsNullOrWhiteSpace(Info.CodLog2) ? (object)DBNull.Value : Convert.ToInt32(Info.CodLog2)),
                    OracleDataAccess.CreateParameter("P_NUM_LOG_INICIO", OracleDbType.Int32, 10, ParameterDirection.Input,
                        string.IsNullOrWhiteSpace(Info.NumLogInicio) ? (object)DBNull.Value : Convert.ToInt32(Info.NumLogInicio)),
                    OracleDataAccess.CreateParameter("P_NUM_LOG_FIM", OracleDbType.Int32, 10, ParameterDirection.Input,
                        string.IsNullOrWhiteSpace(Info.NumLogFim) ? (object)DBNull.Value : Convert.ToInt32(Info.NumLogFim)),
                    OracleDataAccess.CreateParameter("P_COD_SETOR", OracleDbType.Int32, 10, ParameterDirection.Input,
                        string.IsNullOrWhiteSpace(Info.CodSetor) ? (object)DBNull.Value : Convert.ToInt32(Info.CodSetor)),
                    OracleDataAccess.CreateParameter("P_DSC_LATITUDE", OracleDbType.Varchar2, 50, ParameterDirection.Input, Info.Latitude),
                    OracleDataAccess.CreateParameter("P_DSC_LONGITUDE", OracleDbType.Varchar2, 50, ParameterDirection.Input, Info.Longitude),
                    OracleDataAccess.CreateParameter("P_TPO_GEOMETRIA", OracleDbType.Varchar2, 150, ParameterDirection.Input, Info.TpoGeometria),
                    OracleDataAccess.CreateParameter("P_COD_LOG_COMP", OracleDbType.Varchar2, 1000, ParameterDirection.Input, Info.CodLogComp),
                    OracleDataAccess.CreateParameter("P_COD_BAIRRO_COMP", OracleDbType.Varchar2, 1000, ParameterDirection.Input, Info.CodBairroComp),

                    OracleDataAccess.CreateParameter("P_NOM_LOGRADOURO_1", OracleDbType.Varchar2, 300, ParameterDirection.Input, Info.NomLog1),
                    OracleDataAccess.CreateParameter("P_NOM_LOGRADOURO_2", OracleDbType.Varchar2, 300, ParameterDirection.Input, Info.NomLog2),
                    OracleDataAccess.CreateParameter("P_NOM_LOG_COMP", OracleDbType.Varchar2, 1000, ParameterDirection.Input, Info.NomLogComp),
                    OracleDataAccess.CreateParameter("P_NOM_BAIRRO_COMP", OracleDbType.Varchar2, 1000, ParameterDirection.Input, Info.NomBairroComp),


                    // ---------------------------------------------------------------------
                    // SERVIÇO - opcionais
                    // ---------------------------------------------------------------------
                    OracleDataAccess.CreateParameter("P_DTA_TERMINO", OracleDbType.Date, 10, ParameterDirection.Input,
                        string.IsNullOrWhiteSpace(Info.DtaTerminoServ) ? (object)DBNull.Value : Convert.ToDateTime(Info.DtaTerminoServ)),
                    OracleDataAccess.CreateParameter("P_DSC_HR_TERMINO", OracleDbType.Varchar2, 5, ParameterDirection.Input, Info.DtaHrTerminoServ),
                    OracleDataAccess.CreateParameter("P_NUM_MEDICAO_MOP", OracleDbType.Varchar2, 200, ParameterDirection.Input, Info.NumMedicaoMOP),
                    OracleDataAccess.CreateParameter("P_DSC_REF_OS_CTDA", OracleDbType.Varchar2, 120, ParameterDirection.Input, Info.ReferenciaOSCTDA),
                    OracleDataAccess.CreateParameter("P_NUM_MEDICAO_CTDA", OracleDbType.Varchar2, 200, ParameterDirection.Input, Info.NumMedicaoCTDA),

                    // ---------------------------------------------------------------------
                    // TIPO CONTEUDO = 1 - OS / 2 - OS Complementar
                    // ---------------------------------------------------------------------    
                    OracleDataAccess.CreateParameter("P_TPO_CONTEUDO", OracleDbType.Int32, 1, ParameterDirection.Input, Info.TpoConteudo),

                    // ---------------------------------------------------------------------
                    // Retorno - mantido no final para facilitar bind por posição
                    // ---------------------------------------------------------------------
                    pIdNovo,
                    mensagem,
                    sucesso
                };

                var parametrosJson = parametros.ToDictionary(
                p => p.ParameterName,
                p => new
                {
                    Value = p.Value,
                    Type = p.OracleDbType.ToString(),
                    Direction = p.Direction.ToString()
                });

                jsonResultado = JsonConvert.SerializeObject(parametrosJson);

                dt = OracleDataAccess.ExecuteDataTable("GEOSIGA.PKG_MUR_SINALIZ_HORIZONTAL.SP_INSERT", parametros);
                
                }
                catch(Exception ex)
                {
                resultadoGeometria = ex.Message;
                    if (ex is OracleException oracleEx)
                    {
                        if (oracleEx.Message.Contains("geometria"))
                        {
                            resultadoGeometria = oracleEx.Message;
                        }
                    }
                }
            if (sucesso.Value != null && sucesso.Value.ToString() == "1")
            {
                resultadoGeometria = mensagem.Value.ToString();
            }

            if (pIdNovo.Value != null && pIdNovo.Value != DBNull.Value)
            {
                return pIdNovo.Value.ToString();
            }
                

            return null;
        }
        public void Alterar(HorizontalInfo Info, out string resultadoGeometria)
        {
            OracleConnection conn = OracleDataAccess.GetOracleConnection();
            conn.Open();
            OracleTransaction trans = conn.BeginTransaction();
            resultadoGeometria = "";
            OracleParameter mensagem = OracleDataAccess.CreateParameter(
                "P_MENSAGEM",
                OracleDbType.Varchar2,
                100,
                ParameterDirection.Output,
                null
            );
            OracleParameter sucesso = OracleDataAccess.CreateParameter(
                "P_SUCESSO",
                OracleDbType.Int32,
                10,
                ParameterDirection.Output,
                null
            );

            try
            {

                OracleParameter[] parametros = new OracleParameter[] {
                OracleDataAccess.CreateParameter("P_ID", OracleDbType.Int32,50, ParameterDirection.Input, Convert.ToInt32(Info.Id)),
                OracleDataAccess.CreateParameter("P_DSC_PERIODO", OracleDbType.Varchar2, 100, ParameterDirection.Input, Info.Periodo),
                OracleDataAccess.CreateParameter("P_ID_RESP_OS", OracleDbType.Int32, 50, ParameterDirection.Input,
                    string.IsNullOrWhiteSpace(Info.ResponsavelOS) ? (object)DBNull.Value : Convert.ToInt32(Info.ResponsavelOS)),
                OracleDataAccess.CreateParameter("P_ID_RESP_GERAL", OracleDbType.Int32, 50, ParameterDirection.Input,
                    string.IsNullOrWhiteSpace(Info.ResponsavelGER) ? (object)DBNull.Value : Convert.ToInt32(Info.ResponsavelGER)),
                OracleDataAccess.CreateParameter("P_ID_PROCEDENCIA", OracleDbType.Int32, 50, ParameterDirection.Input,
                    string.IsNullOrWhiteSpace(Info.IndProcedencia) ? (object)DBNull.Value : Convert.ToInt32(Info.IndProcedencia)),
                OracleDataAccess.CreateParameter("P_DSC_PROCEDENCIA", OracleDbType.Varchar2, 120, ParameterDirection.Input, Info.DscProcedencia),
                OracleDataAccess.CreateParameter("P_DSC_ENDERECO", OracleDbType.Varchar2, 500, ParameterDirection.Input, Info.Endereco),
                OracleDataAccess.CreateParameter("P_COD_LOGRADOURO_1", OracleDbType.Int32, 10, ParameterDirection.Input,
                    string.IsNullOrWhiteSpace(Info.CodLog1) ? (object)DBNull.Value : Convert.ToInt32(Info.CodLog1)),
                OracleDataAccess.CreateParameter("P_COD_BAIRRO", OracleDbType.Int32, 10, ParameterDirection.Input,
                    string.IsNullOrWhiteSpace(Info.CodBairro) ? (object)DBNull.Value : Convert.ToInt32(Info.CodBairro)),
                OracleDataAccess.CreateParameter("P_DTA_INICIO", OracleDbType.Date, 10, ParameterDirection.Input,
                    string.IsNullOrWhiteSpace(Info.DtaInicioServ) ? (object)DBNull.Value : Convert.ToDateTime(Info.DtaInicioServ)),
                OracleDataAccess.CreateParameter("P_DSC_HR_INICIO", OracleDbType.Varchar2, 5, ParameterDirection.Input, Info.DscHrInicioServ),
                OracleDataAccess.CreateParameter("P_DSC_TPO_SERVICO", OracleDbType.Varchar2, 50, ParameterDirection.Input, Info.TpoServico),
                OracleDataAccess.CreateParameter("P_TPO_EXEC_SERVICO", OracleDbType.Varchar2, 10, ParameterDirection.Input,
                    string.IsNullOrWhiteSpace(Info.TpoExecServico) || Info.TpoExecServico == "Selecione" ? (object)DBNull.Value : Info.TpoExecServico),
                OracleDataAccess.CreateParameter("P_ID_EXEC_MOB_CTDA", OracleDbType.Int32, 10, ParameterDirection.Input,
                    string.IsNullOrWhiteSpace(Info.IndMOPCTDA) ? (object)DBNull.Value : Convert.ToInt32(Info.IndMOPCTDA)),
                OracleDataAccess.CreateParameter("P_DTA_CRIACAO", OracleDbType.Date, 10, ParameterDirection.Input,
                    string.IsNullOrWhiteSpace(Info.DtaCriacao) ? (object)DBNull.Value : Convert.ToDateTime(Info.DtaCriacao)),
                OracleDataAccess.CreateParameter("P_DSC_ANO", OracleDbType.Varchar2, 4, ParameterDirection.Input, Info.Ano),
                OracleDataAccess.CreateParameter("P_DSC_DOCUMENTO", OracleDbType.Varchar2, 250, ParameterDirection.Input, Info.DscDocumento),
                OracleDataAccess.CreateParameter("P_COD_LOGRADOURO_2", OracleDbType.Int32, 10, ParameterDirection.Input,
                    string.IsNullOrWhiteSpace(Info.CodLog2) ? (object)DBNull.Value : Convert.ToInt32(Info.CodLog2)),
                OracleDataAccess.CreateParameter("P_NUM_LOG_INICIO", OracleDbType.Int32, 10, ParameterDirection.Input,
                    string.IsNullOrWhiteSpace(Info.NumLogInicio) ? (object)DBNull.Value : Convert.ToInt32(Info.NumLogInicio)),
                OracleDataAccess.CreateParameter("P_NUM_LOG_FIM", OracleDbType.Int32, 10, ParameterDirection.Input,
                    string.IsNullOrWhiteSpace(Info.NumLogFim) ? (object)DBNull.Value : Convert.ToInt32(Info.NumLogFim)),
                OracleDataAccess.CreateParameter("P_COD_SETOR", OracleDbType.Int32, 10, ParameterDirection.Input,
                    string.IsNullOrWhiteSpace(Info.CodSetor) ? (object)DBNull.Value : Convert.ToInt32(Info.CodSetor)),
                OracleDataAccess.CreateParameter("P_DSC_LATITUDE", OracleDbType.Varchar2, 50, ParameterDirection.Input, Info.Latitude),
                OracleDataAccess.CreateParameter("P_DSC_LONGITUDE", OracleDbType.Varchar2, 50, ParameterDirection.Input, Info.Longitude),
                OracleDataAccess.CreateParameter("P_TPO_GEOMETRIA", OracleDbType.Varchar2, 150, ParameterDirection.Input, Info.TpoGeometria),
                OracleDataAccess.CreateParameter("P_COD_LOG_COMP", OracleDbType.Varchar2, 1000, ParameterDirection.Input, Info.CodLogComp),
                OracleDataAccess.CreateParameter("P_COD_BAIRRO_COMP", OracleDbType.Varchar2, 1000, ParameterDirection.Input, Info.CodBairroComp),
                OracleDataAccess.CreateParameter("P_NOM_LOGRADOURO_1", OracleDbType.Varchar2, 300, ParameterDirection.Input, Info.NomLog1),
                OracleDataAccess.CreateParameter("P_NOM_LOGRADOURO_2", OracleDbType.Varchar2, 300, ParameterDirection.Input, Info.NomLog2),
                OracleDataAccess.CreateParameter("P_NOM_LOG_COMP", OracleDbType.Varchar2, 1000, ParameterDirection.Input, Info.NomLogComp),
                OracleDataAccess.CreateParameter("P_NOM_BAIRRO_COMP", OracleDbType.Varchar2, 1000, ParameterDirection.Input, Info.NomBairroComp),
                OracleDataAccess.CreateParameter("P_DTA_TERMINO", OracleDbType.Date, 10, ParameterDirection.Input,
                    string.IsNullOrWhiteSpace(Info.DtaTerminoServ) ? (object)DBNull.Value : Convert.ToDateTime(Info.DtaTerminoServ)),
                OracleDataAccess.CreateParameter("P_DSC_HR_TERMINO", OracleDbType.Varchar2, 5, ParameterDirection.Input, Info.DtaHrTerminoServ),
                OracleDataAccess.CreateParameter("P_NUM_MEDICAO_MOP", OracleDbType.Varchar2, 200, ParameterDirection.Input, Info.NumMedicaoMOP),
                OracleDataAccess.CreateParameter("P_DSC_REF_OS_CTDA", OracleDbType.Varchar2, 120, ParameterDirection.Input, Info.ReferenciaOSCTDA),
                OracleDataAccess.CreateParameter("P_NUM_MEDICAO_CTDA", OracleDbType.Varchar2, 200, ParameterDirection.Input, Info.NumMedicaoCTDA),
                OracleDataAccess.CreateParameter("P_TPO_CONTEUDO", OracleDbType.Int32, 1, ParameterDirection.Input, Info.TpoConteudo),
                OracleDataAccess.CreateParameter("P_DSC_EMAIL_USR_EDICAO", OracleDbType.Varchar2, 500, ParameterDirection.Input, Info.EmailUsuarioEdicao),
                mensagem,
                sucesso
                };


                OracleDataAccess.ExecuteNonQuery("GEOSIGA.PKG_MUR_SINALIZ_HORIZONTAL.SP_UPDATE", parametros, conn, trans);
                trans.Commit();
            }
            catch (Exception ex)
            {                
                trans.Rollback();
                throw ex;
            }
            finally
            {
                if (sucesso.Value != null && sucesso.Value.ToString() == "1")
                {
                    resultadoGeometria = mensagem.Value.ToString();
                }
                conn.Close();
                conn.Dispose();
            }
        }
        public void Excluir(string pCodigo)
        {
            OracleParameter[] parametros = new OracleParameter[] {
            OracleDataAccess.CreateParameter("P_ID", OracleDbType.Int32, 10, ParameterDirection.Input, Convert.ToInt32(pCodigo))};
            OracleDataAccess.ExecuteNonQuery("GEOSIGA.PKG_MUR_SINALIZ_HORIZONTAL.SP_DELETE", parametros);
        }
        public DataTable Listar(int pConteudoCompleto)
        {
            OracleParameter[] parametros = new OracleParameter[] {
            OracleDataAccess.CreateParameter("P_TPO_CONTEUDO", OracleDbType.Int32, 1, ParameterDirection.Input, pConteudoCompleto),
            OracleDataAccess.CreateParameter("P_MUR_SINALIZ_HORIZONTAL", OracleDbType.RefCursor, -1, ParameterDirection.Output, null)};
            DataTable dt = OracleDataAccess.ExecuteDataTable("GEOSIGA.PKG_MUR_SINALIZ_HORIZONTAL.SP_LIST", parametros);
            return dt;
        }
        public DataTable SelecionarServicosOS(string idOs)
        {
            OracleParameter[] parametros = new OracleParameter[] {
            OracleDataAccess.CreateParameter("P_ID_OS", OracleDbType.Int32,50, ParameterDirection.Input, Convert.ToInt32(idOs))
           ,OracleDataAccess.CreateParameter("P_MUR_SINALIZ_HORIZONTAL", OracleDbType.RefCursor, -1, ParameterDirection.Output, null)};
            DataTable dt = OracleDataAccess.ExecuteDataTable("GEOSIGA.PKG_MUR_SINALIZ_HORIZONTAL.SP_SELECT_SERVICOS_OS", parametros);

            return dt;

        }
        public string IncluirServicoOS(string idOs, List<int> idsServicos)
        {
            try
            {
                OracleParameter pIdOs = new OracleParameter("P_ID_OS", OracleDbType.Int32);
                pIdOs.Value = ParamHelper.Int("Id_Os", idOs).Value;

                // Configuração para enviar uma lista/array para o Oracle
                OracleParameter pLista = new OracleParameter("P_LISTA_SERVICOS", OracleDbType.Int32);
                pLista.Direction = ParameterDirection.Input;
                pLista.CollectionType = OracleCollectionType.PLSQLAssociativeArray; // Indica que é uma lista
                pLista.Value = idsServicos.ToArray();
                pLista.Size = idsServicos.Count;

                OracleParameter[] parametros = new OracleParameter[] { pIdOs, pLista };

                // Executa a procedure que faz o Delete + Inserts em massa internamente
                OracleDataAccess.ExecuteDataTable("GEOSIGA.PKG_MUR_SINALIZ_HORIZONTAL.SP_INSERT_SERVICOS_OS", parametros);

                return "";
            }
            catch (Exception ex)
            {
                StringBuilder sb = new StringBuilder();                

                sb.AppendLine("===== ERRO SP_INSERT_SERVICOS_OS =====");
                sb.AppendLine($"Data: {DateTime.Now:dd/MM/yyyy HH:mm:ss}");
                sb.AppendLine($"ID_OS: {idOs}");
                sb.AppendLine($"Quantidade de Serviços: {idsServicos?.Count ?? 0}");
                sb.AppendLine($"Lista de Serviços: {(idsServicos == null ? "NULL" : string.Join(", ", idsServicos))}");
                sb.AppendLine();

                sb.AppendLine("EXCEPTION:");
                sb.AppendLine(ex.Message);
                sb.AppendLine();

                sb.AppendLine("STACK TRACE:");
                sb.AppendLine(ex.StackTrace);

                if (ex.InnerException != null)
                {
                    sb.AppendLine();
                    sb.AppendLine("INNER EXCEPTION:");
                    sb.AppendLine(ex.InnerException.ToString());
                }

                return sb.ToString();
            }

        }


        public string RenovarTrava(int pId, string pDscEmailUsr)
        {
            OracleParameter pResposta = OracleDataAccess.CreateParameter("P_RESULTADO", OracleDbType.Int32, 50, ParameterDirection.Output, null);

            OracleParameter[] parametros = new OracleParameter[] {
                OracleDataAccess.CreateParameter("P_ID", OracleDbType.Int32,50, ParameterDirection.Input, pId)
                ,OracleDataAccess.CreateParameter("P_DSC_EMAIL_USR_EDICAO", OracleDbType.Varchar2,500, ParameterDirection.Input, pDscEmailUsr)
                ,pResposta
            };
            
            DataTable dt = OracleDataAccess.ExecuteDataTable("GEOSIGA.PKG_MUR_SINALIZ_HORIZONTAL.SP_RENOVAR_TRAVA", parametros);
            if (pResposta.Value != null && pResposta.Value != DBNull.Value)
            {
                return pResposta.Value.ToString();
            }
            else
            {
                return null;
            }
        }
        public void LimparTrava(string pId)
        {
            OracleConnection conn = OracleDataAccess.GetOracleConnection();
            conn.Open();
            OracleTransaction trans = conn.BeginTransaction();

            try
            {
                OracleParameter[] parametros = new OracleParameter[] {
                 OracleDataAccess.CreateParameter("P_ID", OracleDbType.Int32,50, ParameterDirection.Input, Convert.ToInt32(pId))};
                OracleDataAccess.ExecuteNonQuery("GEOSIGA.PKG_MUR_SINALIZ_HORIZONTAL.SP_LIMPAR_TRAVA", parametros, conn, trans);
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

        #region Localizacao

        public string ValidarLocalizacao(string tpoGeometria, string lat, string lgt, string codLog1, string numLog, string codLog2 = "")
        {
            OracleConnection conn = OracleDataAccess.GetOracleConnection();
            conn.Open();
            OracleTransaction trans = conn.BeginTransaction();
            string resultadoGeometria = "";
            OracleParameter mensagem = OracleDataAccess.CreateParameter(
                "P_MENSAGEM",
                OracleDbType.Varchar2,
                100,
                ParameterDirection.Output,
                null
            );
            OracleParameter sucesso = OracleDataAccess.CreateParameter(
                "P_SUCESSO",
                OracleDbType.Int32,
                10,
                ParameterDirection.Output,
                null
            );

            try
            {

                OracleParameter[] parametros = new OracleParameter[] {
                OracleDataAccess.CreateParameter("P_TPO_GEOMETRIA", OracleDbType.Varchar2, 150, ParameterDirection.Input, tpoGeometria),
                OracleDataAccess.CreateParameter("P_DSC_LATITUDE", OracleDbType.Varchar2, 50, ParameterDirection.Input, lat),
                OracleDataAccess.CreateParameter("P_DSC_LONGITUDE", OracleDbType.Varchar2, 50, ParameterDirection.Input, lgt),
                OracleDataAccess.CreateParameter("P_COD_LOGRADOURO_1", OracleDbType.Int32, 10, ParameterDirection.Input,
                    string.IsNullOrWhiteSpace(codLog1) ? (object)DBNull.Value : Convert.ToInt32(codLog1)),
                OracleDataAccess.CreateParameter("P_COD_LOGRADOURO_2", OracleDbType.Int32, 10, ParameterDirection.Input,
                    string.IsNullOrWhiteSpace(codLog2) ? (object)DBNull.Value : Convert.ToInt32(codLog2)),
                OracleDataAccess.CreateParameter("P_NUM_LOG_INICIO", OracleDbType.Int32, 10, ParameterDirection.Input,
                    string.IsNullOrWhiteSpace(numLog) ? (object)DBNull.Value : Convert.ToInt32(numLog)),
                sucesso,
                mensagem
                };


                OracleDataAccess.ExecuteNonQuery("GEOSIGA.PKG_MUR_SINALIZ_HORIZONTAL.PR_VALIDA_GEOMETRIA", parametros, conn, trans);
                trans.Commit();
            }
            catch (Exception ex)
            {
                trans.Rollback();
                throw ex;
            }
            finally
            {
                if (sucesso.Value != null && sucesso.Value.ToString() == "1")
                {
                    resultadoGeometria = mensagem.Value.ToString();
                }
                conn.Close();
                conn.Dispose();
            }

            return resultadoGeometria;
        }
        #endregion

        #region Dados dos Materiais
        public DataTable Listar_Material(int indOs, string tpoSinalizacao)
        {
            OracleParameter[] parametros = new OracleParameter[] {
             OracleDataAccess.CreateParameter("P_IND_OS", OracleDbType.Int32,50, ParameterDirection.Input, indOs)
            ,OracleDataAccess.CreateParameter("P_TPO_SINALIZACAO", OracleDbType.Varchar2,100, ParameterDirection.Input, tpoSinalizacao)
            ,OracleDataAccess.CreateParameter("P_MUR_SINALIZ_HORIZONTAL", OracleDbType.RefCursor, -1, ParameterDirection.Output, null)};
            DataTable dt = OracleDataAccess.ExecuteDataTable("GEOSIGA.PKG_MUR_SINALIZ_HORIZONTAL.SP_LIST_MATERIAL", parametros);
            return dt;
        }
        public DataTable Selecionar_Material(int pId)
        {
            OracleParameter[] parametros = new OracleParameter[] {
             OracleDataAccess.CreateParameter("P_ID", OracleDbType.Int32,50, ParameterDirection.Input, pId)
            ,OracleDataAccess.CreateParameter("P_MUR_SINALIZ_HORIZONTAL", OracleDbType.RefCursor, -1, ParameterDirection.Output, null)};
            DataTable dt = OracleDataAccess.ExecuteDataTable("GEOSIGA.PKG_MUR_SINALIZ_HORIZONTAL.SP_SELECT_MATERIAL", parametros);
            return dt;
        }
        public void Incluir_Material(MaterialHorizontalInfo material)
        {
            OracleConnection conn = OracleDataAccess.GetOracleConnection();
            conn.Open();
            OracleTransaction trans = conn.BeginTransaction();

            try
            {
                OracleParameter[] parametros = new OracleParameter[] {
                 OracleDataAccess.CreateParameter("P_IND_OS", OracleDbType.Int32,50, ParameterDirection.Input, material.ID_OS)
                ,OracleDataAccess.CreateParameter("P_TPO_SINALIZACAO", OracleDbType.Varchar2,100, ParameterDirection.Input, material.TPO_SINALIZACAO)
                ,OracleDataAccess.CreateParameter("P_NOM_COR", OracleDbType.Varchar2,100, ParameterDirection.Input, material.NOM_COR)
                ,OracleDataAccess.CreateParameter("P_TPO_MATERIAL", OracleDbType.Varchar2,100, ParameterDirection.Input, material.TPO_MATERIAL)
                ,OracleDataAccess.CreateParameter("P_NUM_QTD_SERVICO", OracleDbType.BinaryFloat,50, ParameterDirection.Input, material.NUM_QTD_SERVICO)
                ,OracleDataAccess.CreateParameter("P_NUM_ML_SERVICO", OracleDbType.BinaryFloat,50, ParameterDirection.Input, material.NUM_ML_SERVICO)
                ,OracleDataAccess.CreateParameter("P_NUM_LARGURA_SERVICO", OracleDbType.BinaryFloat,50, ParameterDirection.Input, material.NUM_LARGURA_SERVICO)
                ,OracleDataAccess.CreateParameter("P_NUM_M2_MATERIAL", OracleDbType.BinaryFloat,50, ParameterDirection.Input, material.NUM_M2_MATERIAL)};
                OracleDataAccess.ExecuteNonQuery("GEOSIGA.PKG_MUR_SINALIZ_HORIZONTAL.SP_INSERT_MATERIAL", parametros, conn, trans);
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
        public void Alterar_Material(MaterialHorizontalInfo material)
        {
            OracleConnection conn = OracleDataAccess.GetOracleConnection();
            conn.Open();
            OracleTransaction trans = conn.BeginTransaction();

            try
            {
                OracleParameter[] parametros = new OracleParameter[] {
                 OracleDataAccess.CreateParameter("P_ID", OracleDbType.Int32,50, ParameterDirection.Input, material.ID)
                ,OracleDataAccess.CreateParameter("P_TPO_SINALIZACAO", OracleDbType.Varchar2,100, ParameterDirection.Input, material.TPO_SINALIZACAO)
                ,OracleDataAccess.CreateParameter("P_NOM_COR", OracleDbType.Varchar2,100, ParameterDirection.Input, material.NOM_COR)
                ,OracleDataAccess.CreateParameter("P_TPO_MATERIAL", OracleDbType.Varchar2,100, ParameterDirection.Input, material.TPO_MATERIAL)
                ,OracleDataAccess.CreateParameter("P_NUM_QTD_SERVICO", OracleDbType.BinaryFloat,50, ParameterDirection.Input, material.NUM_QTD_SERVICO == 0 ?
                    (object)DBNull.Value : material.NUM_QTD_SERVICO)
                ,OracleDataAccess.CreateParameter("P_NUM_ML_SERVICO", OracleDbType.BinaryFloat,50, ParameterDirection.Input, material.NUM_ML_SERVICO)
                ,OracleDataAccess.CreateParameter("P_NUM_LARGURA_SERVICO", OracleDbType.BinaryFloat,50, ParameterDirection.Input, material.NUM_LARGURA_SERVICO)
                ,OracleDataAccess.CreateParameter("P_NUM_M2_MATERIAL", OracleDbType.BinaryFloat,50, ParameterDirection.Input, material.NUM_M2_MATERIAL)};
                OracleDataAccess.ExecuteNonQuery("GEOSIGA.PKG_MUR_SINALIZ_HORIZONTAL.SP_UPDATE_MATERIAL", parametros, conn, trans);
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
        public void Excluir_Material(int pCodigo)
        {
            OracleParameter[] parametros = new OracleParameter[] {
            OracleDataAccess.CreateParameter("P_ID", OracleDbType.Int32, 10, ParameterDirection.Input, Convert.ToInt32(pCodigo))};
            OracleDataAccess.ExecuteNonQuery("GEOSIGA.PKG_MUR_SINALIZ_HORIZONTAL.SP_DELETE_MATERIAL", parametros);
        }
        #endregion

        #region Dados das O.S. Complementares
        public string IncluirComplementar(HorizontalInfo Info)
        {
            OracleParameter pIdNovo = OracleDataAccess.CreateParameter("P_ID_NOVO", OracleDbType.Int32, 50, ParameterDirection.Output, null);

            OracleParameter[] parametros = new OracleParameter[] {
                OracleDataAccess.CreateParameter("P_ID_OS_MAE", OracleDbType.Varchar2,10, ParameterDirection.Input, Info.Id)
                ,OracleDataAccess.CreateParameter("P_NUM_OS", OracleDbType.Varchar2,10, ParameterDirection.Input, Info.NumOS)
                ,OracleDataAccess.CreateParameter("P_IND_RESP_OS", OracleDbType.Int32,50, ParameterDirection.Input, Convert.ToInt32(Info.ResponsavelOS))
                ,OracleDataAccess.CreateParameter("P_DTA_CRIACAO", OracleDbType.Varchar2,10, ParameterDirection.Input, Info.DtaCriacao)
                ,OracleDataAccess.CreateParameter("P_DSC_PERIODO", OracleDbType.Varchar2,10, ParameterDirection.Input, Info.Periodo)
                ,OracleDataAccess.CreateParameter("P_IND_RESP_GERAL", OracleDbType.Int32,50, ParameterDirection.Input, Convert.ToInt32(Info.ResponsavelGER))
                ,OracleDataAccess.CreateParameter("P_IND_PROCEDENCIA", OracleDbType.Int32,50, ParameterDirection.Input, Convert.ToInt32(Info.IndProcedencia))
                ,OracleDataAccess.CreateParameter("P_DSC_PROCEDENCIA", OracleDbType.Varchar2,120, ParameterDirection.Input, Info.DscProcedencia)
                ,OracleDataAccess.CreateParameter("P_DSC_DOCUMENTO", OracleDbType.Varchar2,250, ParameterDirection.Input, Info.DscDocumento)
                ,pIdNovo
            };
            DataTable dt = OracleDataAccess.ExecuteDataTable("GEOSIGA.PKG_MUR_SINALIZ_HORIZONTAL.SP_INSERT_COMP", parametros);
            if (pIdNovo.Value != null && pIdNovo.Value != DBNull.Value)
            {
                return pIdNovo.Value.ToString();
            }
            else
            {
                return null;
            }
        }
        public DataTable ListarComplementar(string pNumOS)
        {
            OracleParameter[] parametros = new OracleParameter[] {
            OracleDataAccess.CreateParameter("P_NUM_OS", OracleDbType.Varchar2,10, ParameterDirection.Input, pNumOS)
            ,OracleDataAccess.CreateParameter("P_MUR_SINALIZ_HORIZONTAL", OracleDbType.RefCursor, -1, ParameterDirection.Output, null)};
            DataTable dt = OracleDataAccess.ExecuteDataTable("GEOSIGA.PKG_MUR_SINALIZ_HORIZONTAL.SP_LIST_COMPLEMENTAR", parametros);
            return dt;
        }
        #endregion
    }

    public static class ParamHelper
    {
        public static OracleParameter Int(string nome, string valor, int size = 10)
        {
            try
            {                  
                if (int.TryParse(valor, out int result))
                    return Criar(nome, OracleDbType.Int32, size, result);

                throw new Exception($"Erro ao converter {nome} e valor: {valor}");
            }
            catch(Exception ex)
            {
                throw new Exception($"Erro ao converter {nome} e valor: {valor}", ex);
            }
        }

        public static OracleParameter Date(string nome, string valor)
        {
            if (string.IsNullOrWhiteSpace(valor))
                return Criar(nome, OracleDbType.Date, 0, DBNull.Value);

            if (DateTime.TryParse(valor, out DateTime result))
                return Criar(nome, OracleDbType.Date, 0, result);

            throw new Exception($"Erro ao converter parâmetro {nome} para Date. Valor: {valor}");
        }

        public static OracleParameter Varchar(string nome, string valor, int size)
        {
            if (string.IsNullOrWhiteSpace(valor))
                return Criar(nome, OracleDbType.Varchar2, size, DBNull.Value);

            return Criar(nome, OracleDbType.Varchar2, size, valor);
        }

        private static OracleParameter Criar(string nome, OracleDbType tipo, int size, object valor)
        {
            var p = new OracleParameter
            {
                ParameterName = nome,
                OracleDbType = tipo,
                Direction = ParameterDirection.Input,
                Value = valor ?? DBNull.Value
            };

            if (size > 0)
                p.Size = size;

            System.Diagnostics.Debug.WriteLine($"PARAM -> {nome}: {p.Value}");

            return p;
        }
    }
}