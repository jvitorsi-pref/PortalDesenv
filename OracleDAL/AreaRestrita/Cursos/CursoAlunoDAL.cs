using System;
using System.Data;
using System.Collections.Generic;
using Oracle.ManagedDataAccess.Client;
using PortalSiga.Model.AreaRestrita.Cursos;

namespace PortalSiga.OracleDAL.AreaRestrita.Cursos
{
    /// <summary>
    /// Acesso Oracle aos dados do aluno, inscrições, lista de espera e materiais.
    /// Mantém a Minha Área nesta DAL, no mesmo padrão das demais consultas.
    /// As regras de capacidade, cancelamento e frequência ficam nas packages.
    /// </summary>
    public class CursoAlunoDAL
    {
        // Nome da package. Confirme o owner: o DAL anterior usava GEOSIGA.
        private const string PKG_SIGA_CURSO_USUARIO = "GEOSIGA.PKG_SIGA_CURSO_USUARIO.";
        private const string PKG_SIGA_CURSO_INSCRICAO = "GEOSIGA.PKG_SIGA_CURSO_INSCRICAO.";
        private const string PKG_SIGA_CURSO_MATERIAL = "GEOSIGA.PKG_SIGA_CURSO_MATERIAL.";

        #region USUARIO

        public CursoAlunoInfo Selecionar(string pCodigo, out string result)
        {
            DataTable dt = new DataTable();
            try
            {
                OracleParameter[] parametros = new OracleParameter[] {
                    OracleDataAccess.CreateParameter("P_ID", OracleDbType.Int32, 10, ParameterDirection.Input,
                                                     Convert.ToInt32(pCodigo)),
                    OracleDataAccess.CreateParameter("P_CURSOR", OracleDbType.RefCursor, -1,
                                                     ParameterDirection.Output, null)
                };

                dt = OracleDataAccess.ExecuteDataTable(PKG_SIGA_CURSO_USUARIO + "SP_SELECT", parametros);
            }
            catch (Exception ex)
            {
                result = ex is OracleException excOra ? ExtrairMensagemLimpa(excOra)
                                                      : "Houve um erro na requisição.";
                return null;
            }

            result = "";
            return dt.Rows.Count == 0 ? null : MontarInfo(dt.Rows[0]);
        }

        /// <summary>Busca por CPF normalizado. Usa SP_SELECT_CPF da PKG_SIGA_CURSO_USUARIO.</summary>
        public CursoAlunoInfo SelecionarPorCpf(string pCpf, out string result)
        {
            DataTable dt = new DataTable();

            if (string.IsNullOrEmpty(pCpf))
            {
                result = "Cpf vazio.";
                return null;
            }

            try
            {

                OracleParameter[] parametros = new OracleParameter[] {
                    OracleDataAccess.CreateParameter("P_CPF", OracleDbType.Varchar2, 11,
                                                     ParameterDirection.Input, pCpf.Trim()),
                    OracleDataAccess.CreateParameter("P_CURSOR", OracleDbType.RefCursor, -1,
                                                     ParameterDirection.Output, null)
                };

                dt = OracleDataAccess.ExecuteDataTable(PKG_SIGA_CURSO_USUARIO + "SP_SELECT_CPF", parametros);
            }
            catch (Exception ex)
            {
                result = ex is OracleException excOra ? ExtrairMensagemLimpa(excOra)
                                                      : "Houve um erro na requisição.";
                return null;
            }

            result = "";
            return dt.Rows.Count == 0 ? null : MontarInfo(dt.Rows[0]);
        }

        /// <summary>
        /// Inclui o usuário e devolve o ID gerado (P_ID OUT do SP_INSERT).
        /// A package sinaliza e-mail/CPF duplicado e secretaria
        /// inexistente.
        /// </summary>
        public string Incluir(CursoAlunoInfo Info)
        {
            string result = "";
            OracleConnection conn = OracleDataAccess.GetOracleConnection();
            conn.Open();
            OracleTransaction trans = conn.BeginTransaction();

            try
            {
                OracleParameter[] parametros = new OracleParameter[] {
                    OracleDataAccess.CreateParameter("P_DSC_NOME", OracleDbType.Varchar2, 200,
                                                     ParameterDirection.Input, Info.Nome),
                    OracleDataAccess.CreateParameter("P_ID_SECRETARIA", OracleDbType.Int32, 10,
                                                     ParameterDirection.Input,
                                                     ParseStringToInt(Info.IdSecretaria)),
                    OracleDataAccess.CreateParameter("P_NOM_AREA", OracleDbType.Varchar2, 200,
                                                     ParameterDirection.Input, Info.Area),
                    OracleDataAccess.CreateParameter("P_DSC_EMAIL", OracleDbType.Varchar2, 200,
                                                     ParameterDirection.Input, Info.Email),
                    OracleDataAccess.CreateParameter("P_DSC_TELEFONE", OracleDbType.Varchar2, 30,
                                                     ParameterDirection.Input, Info.Telefone),
                    OracleDataAccess.CreateParameter("P_ID_NIVEL_GEO", OracleDbType.Int32, 5,
                                                     ParameterDirection.Input,
                                                     ParseStringToInt(Info.NivelGeo)),
                    OracleDataAccess.CreateParameter("P_ID_NIVEL_QGIS", OracleDbType.Int32, 5,
                                                     ParameterDirection.Input,
                                                     ParseStringToInt(Info.NivelQgis)),
                    OracleDataAccess.CreateParameter("P_DSC_OBSERVACOES", OracleDbType.Varchar2, 4000,
                                                     ParameterDirection.Input, Info.Observacoes),
                    OracleDataAccess.CreateParameter("P_CPF_USUARIO", OracleDbType.Varchar2, 14,
                                                     ParameterDirection.Input, Info.Cpf),
                    OracleDataAccess.CreateParameter("P_ID", OracleDbType.Int32, 10,
                                                     ParameterDirection.Output, null)
                };

                OracleDataAccess.ExecuteNonQuery(PKG_SIGA_CURSO_USUARIO + "SP_INSERT", parametros, conn,
                                                 trans);

                // O Resultado será o Id gerado
                result = ValorSaida(parametros[9]);
                trans.Commit();
            }
            catch
            {
                try { trans.Rollback(); }
                catch (Exception rollback) { System.Diagnostics.Trace.TraceError("Rollback cadastro: " + rollback.GetType().FullName); }
                throw; // O chamador apresenta apenas os códigos programados, com fallback seguro.
            }
            finally
            {
                conn.Close();
                conn.Dispose();
            }

            return result;
        }

        public string Alterar(CursoAlunoInfo Info)
        {
            string result = "";
            OracleConnection conn = OracleDataAccess.GetOracleConnection();
            conn.Open();
            OracleTransaction trans = conn.BeginTransaction();

            try
            {
                OracleParameter[] parametros = new OracleParameter[] {
                    OracleDataAccess.CreateParameter("P_ID", OracleDbType.Int32, 10, ParameterDirection.Input,
                                                     Convert.ToInt32(Info.Id)),
                    OracleDataAccess.CreateParameter("P_DSC_NOME", OracleDbType.Varchar2, 200,
                                                     ParameterDirection.Input, Info.Nome),
                    OracleDataAccess.CreateParameter("P_ID_SECRETARIA", OracleDbType.Int32, 10,
                                                     ParameterDirection.Input,
                                                     ParseStringToInt(Info.IdSecretaria)),
                    OracleDataAccess.CreateParameter("P_NOM_AREA", OracleDbType.Varchar2, 200,
                                                     ParameterDirection.Input, Info.Area),
                    OracleDataAccess.CreateParameter("P_DSC_EMAIL", OracleDbType.Varchar2, 200,
                                                     ParameterDirection.Input, Info.Email),
                    OracleDataAccess.CreateParameter("P_DSC_TELEFONE", OracleDbType.Varchar2, 30,
                                                     ParameterDirection.Input, Info.Telefone),
                    OracleDataAccess.CreateParameter("P_ID_NIVEL_GEO", OracleDbType.Int32, 5,
                                                     ParameterDirection.Input,
                                                     ParseStringToInt(Info.NivelGeo)),
                    OracleDataAccess.CreateParameter("P_ID_NIVEL_QGIS", OracleDbType.Int32, 5,
                                                     ParameterDirection.Input,
                                                     ParseStringToInt(Info.NivelQgis)),
                    OracleDataAccess.CreateParameter("P_DSC_OBSERVACOES", OracleDbType.Varchar2, 4000,
                                                     ParameterDirection.Input, Info.Observacoes),
                    OracleDataAccess.CreateParameter("P_CPF_USUARIO", OracleDbType.Varchar2, 14,
                                                     ParameterDirection.Input, Info.Cpf)
                };
                OracleDataAccess.ExecuteNonQuery(PKG_SIGA_CURSO_USUARIO + "SP_UPDATE", parametros, conn,
                                                 trans);
                trans.Commit();
            }
            catch
            {
                try { trans.Rollback(); }
                catch (Exception rollback) { System.Diagnostics.Trace.TraceError("Rollback alteração: " + rollback.GetType().FullName); }
                throw; // Preserva a exceção para o tratamento centralizado da interface.
            }
            finally
            {
                conn.Close();
                conn.Dispose();
            }

            return result;
        }

        #endregion

        #region COMBOS

        /// <summary>Secretarias ativas (colunas COD/DSC).</summary>
        public DataTable ComboSecretaria()
        {
            OracleParameter[] parametros = new OracleParameter[] { OracleDataAccess.CreateParameter(
                "P_CURSOR", OracleDbType.RefCursor, -1, ParameterDirection.Output, null) };
            return PadronizarCombo(
                OracleDataAccess.ExecuteDataTable(PKG_SIGA_CURSO_USUARIO + "SP_COMBO_SECRETARIA", parametros),
                "DSC_SECRETARIA");
        }

        /// <summary>Níveis de conhecimento em geoprocessamento (colunas COD/DSC).</summary>
        public DataTable ComboNivelGeo()
        {
            OracleParameter[] parametros = new OracleParameter[] { OracleDataAccess.CreateParameter(
                "P_CURSOR", OracleDbType.RefCursor, -1, ParameterDirection.Output, null) };
            return PadronizarCombo(
                OracleDataAccess.ExecuteDataTable(PKG_SIGA_CURSO_USUARIO + "SP_COMBO_NIVEL_GEO", parametros),
                "DSC_NVLGEO");
        }

        /// <summary>Níveis de conhecimento do QGIS (colunas COD/DSC).</summary>
        public DataTable ComboNivelQgis()
        {
            OracleParameter[] parametros = new OracleParameter[] { OracleDataAccess.CreateParameter(
                "P_CURSOR", OracleDbType.RefCursor, -1, ParameterDirection.Output, null) };
            return PadronizarCombo(
                OracleDataAccess.ExecuteDataTable(PKG_SIGA_CURSO_USUARIO + "SP_COMBO_NIVEL_QGIS", parametros),
                "DSC_NVLQGIS");
        }

        #endregion

        #region ERROS DA PACKAGE

        // Lista fechada de códigos das packages desta entrega. Erros de conexão,
        // constraint, PL/SQL stack e códigos de outros objetos nunca chegam à interface.
        private static readonly HashSet<int> CodigosProgramados = new HashSet<int>
        {
            20001, 20002, 20003, 20004, 20005, 20101, 20102, 20103, 20104,
            20201, 20202, 20203, 20204, 20205, 20206, 20208, 20209, 20301,
            20302, 20303, 20304, 20305, 20306, 20401, 20402, 20403, 20406,
            20407, 20408, 20409, 20410, 20412, 20413, 20415, 20417, 20418,
            20419, 20420, 20421, 20501, 20502, 20701, 20702, 20703,
            20801, 20802, 20803, 20804
        };

        public static string MensagemErro(Exception ex, string alternativa)
        {
            for (Exception atual = ex; atual != null; atual = atual.InnerException)
            {
                OracleException oracle = atual as OracleException;
                if (oracle == null) continue;
                int codigo = oracle.Number;
                if (codigo < 0) codigo = -codigo;
                if (!CodigosProgramados.Contains(codigo)) break;
                string prefixo = "ORA-" + codigo.ToString("00000") + ":";
                foreach (string texto in oracle.Message.Split('\n'))
                {
                    string linha = texto.Trim();
                    if (!linha.StartsWith(prefixo, StringComparison.OrdinalIgnoreCase)) continue;
                    string mensagem = linha.Substring(prefixo.Length).Trim();
                    // Sem dados técnicos, stack trace, SQL ou texto excessivo.
                    if (mensagem.Length > 0 && mensagem.Length <= 300 &&
                        mensagem.IndexOf("ORA-", StringComparison.OrdinalIgnoreCase) < 0)
                        return mensagem;
                }
                break;
            }
            return alternativa;
        }

        /// <summary>Compatibilidade: mensagem de negócio segura ou explicação genérica.</summary>
        public static string ExtrairMensagemLimpa(OracleException ex)
        {
            return MensagemErro(ex, "Não foi possível concluir a solicitação.");
        }

        #endregion

        #region MINHA AREA - consultas e operações do aluno

        /// <summary>Um curso real por linha, com status e ação calculados no Oracle.</summary>
        public DataTable ListarCatalogoPortal(int idUsuario)
        {
            OracleParameter[] parametros = new OracleParameter[] {
                OracleDataAccess.CreateParameter("P_ID_USUARIO", OracleDbType.Int32, 10,
                                                 ParameterDirection.Input, idUsuario),
                OracleDataAccess.CreateParameter("P_CURSOR", OracleDbType.RefCursor, -1,
                                                 ParameterDirection.Output, null)
            };
            return OracleDataAccess.ExecuteDataTable(PKG_SIGA_CURSO_INSCRICAO + "SP_LIST_PORTAL_BY_USER",
                                                     parametros);
        }

        /// <summary>Somente o dono da inscrição FINALIZADO pode avaliar; a PK impede segundo envio.</summary>
        public void EnviarAvaliacao(int inscricao, int usuario, int nota, string texto)
        {
            OracleParameter[] parametros = new OracleParameter[] {
                OracleDataAccess.CreateParameter("P_ID_INSCRICAO", OracleDbType.Int32, 10,
                                                 ParameterDirection.Input, inscricao),
                OracleDataAccess.CreateParameter("P_ID_USUARIO", OracleDbType.Int32, 10,
                                                 ParameterDirection.Input, usuario),
                OracleDataAccess.CreateParameter("P_NUM_NOTA", OracleDbType.Int32, 1,
                                                 ParameterDirection.Input, nota),
                OracleDataAccess.CreateParameter("P_DSC_AVALIACAO", OracleDbType.Varchar2, 4000,
                                                 ParameterDirection.Input, texto)
            };
            using (OracleConnection conn = OracleDataAccess.GetOracleConnection())
            {
                conn.Open();
                using (OracleTransaction tx = conn.BeginTransaction())
                {
                    try
                    {
                        OracleDataAccess.ExecuteNonQuery("GEOSIGA.PKG_SIGA_CURSO_AVALIACAO.SP_ENVIAR",
                                                         parametros, conn, tx);
                        tx.Commit();
                    }
                    catch
                    {
                        tx.Rollback();
                        throw;
                    }
                }
            }
        }

        /// <summary>Consulta exclusiva da própria avaliação, nunca pelo ID sem usuário.</summary>
        public DataTable AvaliacaoMinha(int inscricao, int usuario)
        {
            OracleParameter[] parametros = new OracleParameter[] {
                OracleDataAccess.CreateParameter("P_ID_INSCRICAO", OracleDbType.Int32, 10,
                                                 ParameterDirection.Input, inscricao),
                OracleDataAccess.CreateParameter("P_ID_USUARIO", OracleDbType.Int32, 10,
                                                 ParameterDirection.Input, usuario),
                OracleDataAccess.CreateParameter("P_CURSOR", OracleDbType.RefCursor, -1,
                                                 ParameterDirection.Output, null)
            };
            return OracleDataAccess.ExecuteDataTable("GEOSIGA.PKG_SIGA_CURSO_AVALIACAO.SP_SELECT_BY_USER", parametros);
        }

        /// <summary>Agenda de uma turma previamente validada no catálogo do próprio aluno.</summary>
        public DataTable AulasMinhaTurma(int idTurma)
        {
            OracleParameter[] parametros = new OracleParameter[] {
                OracleDataAccess.CreateParameter("P_ID_TURMA", OracleDbType.Int32, 10,
                                                 ParameterDirection.Input, idTurma),
                OracleDataAccess.CreateParameter("P_CURSOR", OracleDbType.RefCursor, -1,
                                                 ParameterDirection.Output, null)
            };
            return OracleDataAccess.ExecuteDataTable("GEOSIGA.PKG_SIGA_CURSO_AULA.SP_LIST_BY_TURMA",
                                                     parametros);
        }

        /// <summary>Materiais ativos disponíveis no menu sem consulta por CPF.</summary>
        public DataTable ListarMateriaisPublicos()
        {
            OracleParameter[] parametros = new OracleParameter[] {
                OracleDataAccess.CreateParameter("P_CURSOR", OracleDbType.RefCursor, -1,
                                                 ParameterDirection.Output, null)
            };
            return OracleDataAccess.ExecuteDataTable(PKG_SIGA_CURSO_MATERIAL + "SP_LIST_PUBLIC", parametros);
        }

        public DataTable SelecionarMaterialPublico(int material)
        {
            OracleParameter[] parametros = new OracleParameter[] {
                OracleDataAccess.CreateParameter("P_ID_MATERIAL", OracleDbType.Int32, 10,
                                                 ParameterDirection.Input, material),
                OracleDataAccess.CreateParameter("P_CURSOR", OracleDbType.RefCursor, -1,
                                                 ParameterDirection.Output, null)
            };
            return OracleDataAccess.ExecuteDataTable(PKG_SIGA_CURSO_MATERIAL + "SP_SELECT_PUBLIC", parametros);
        }

        /// <summary>
        /// Matricula em turma real na mesma transação que encerra a espera no curso fantasma.
        /// A regra é executada pela package de inscrição.
        /// </summary>
        public string InscreverEmTurma(int idUsuario, int idTurma)
        {
            OracleParameter[] parametros = new OracleParameter[] {
                OracleDataAccess.CreateParameter("P_ID_TURMA", OracleDbType.Int32, 10,
                                                 ParameterDirection.Input, idTurma),
                OracleDataAccess.CreateParameter("P_ID_USUARIO", OracleDbType.Int32, 10,
                                                 ParameterDirection.Input, idUsuario),
                OracleDataAccess.CreateParameter("P_ID", OracleDbType.Int32, 10, ParameterDirection.Output,
                                                 null),
                OracleDataAccess.CreateParameter("P_STATUS_RESULTADO", OracleDbType.Varchar2, 30,
                                                 ParameterDirection.Output, null)
            };
            using (OracleConnection conn = OracleDataAccess.GetOracleConnection())
            {
                conn.Open();
                using (OracleTransaction trans = conn.BeginTransaction())
                {
                    try
                    {
                        OracleDataAccess.ExecuteNonQuery(PKG_SIGA_CURSO_INSCRICAO + "SP_INSERT", parametros,
                                                         conn, trans);
                        string status = ValorSaida(parametros[3]);
                        trans.Commit();
                        return status;
                    }
                    catch
                    {
                        trans.Rollback();
                        throw;
                    }
                }
            }
        }



        /// <summary>Cancela apenas a matrícula CONFIRMADO do aluno indicado, sem DELETE.</summary>
        public void CancelarMinhaInscricao(int idUsuario, int idInscricao)
        {
            OracleParameter[] parametros = new OracleParameter[] {
                OracleDataAccess.CreateParameter("P_ID_INSCRICAO", OracleDbType.Int32, 10,
                                                 ParameterDirection.Input, idInscricao),
                OracleDataAccess.CreateParameter("P_ID_USUARIO", OracleDbType.Int32, 10,
                                                 ParameterDirection.Input, idUsuario)
            };
            using (OracleConnection conn = OracleDataAccess.GetOracleConnection())
            {
                conn.Open();
                using (OracleTransaction tx = conn.BeginTransaction())
                {
                    try
                    {
                        OracleDataAccess.ExecuteNonQuery(PKG_SIGA_CURSO_INSCRICAO + "SP_CANCEL_BY_USER", parametros,
                                                         conn, tx);
                        tx.Commit();
                    }
                    catch
                    {
                        try { tx.Rollback(); }
                        catch (Exception rollback) { System.Diagnostics.Trace.TraceError("Rollback cancelamento aluno: " + rollback.GetType().FullName); }
                        throw;
                    }
                }
            }
        }

        public void EntrarEspera(int idUsuario, int idCurso)
        {
            OracleParameter[] parametros = new OracleParameter[]
            {
                OracleDataAccess.CreateParameter("P_ID_CURSO", OracleDbType.Int32, 10,
                                                 ParameterDirection.Input, idCurso),
                OracleDataAccess.CreateParameter("P_ID_USUARIO", OracleDbType.Int32, 10,
                                                 ParameterDirection.Input, idUsuario),
                OracleDataAccess.CreateParameter("P_ID", OracleDbType.Int32, 10,
                                                 ParameterDirection.Output, null)
            };
            using (OracleConnection conn = OracleDataAccess.GetOracleConnection())
            {
                conn.Open();
                using (OracleTransaction tx = conn.BeginTransaction())
                {
                    try
                    {
                        OracleDataAccess.ExecuteNonQuery(PKG_SIGA_CURSO_INSCRICAO + "SP_JOIN_WAIT", parametros, conn,
                                                         tx);
                        tx.Commit();
                    }
                    catch
                    {
                        tx.Rollback();
                        throw;
                    }
                }
            }
        }

        public void SairEspera(int idUsuario, int idInscricao)
        {
            OracleParameter[] parametros = new OracleParameter[] {
                OracleDataAccess.CreateParameter("P_ID_INSCRICAO", OracleDbType.Int32, 10,
                                                 ParameterDirection.Input, idInscricao),
                OracleDataAccess.CreateParameter("P_ID_USUARIO", OracleDbType.Int32, 10,
                                                 ParameterDirection.Input, idUsuario)
            };
            using (OracleConnection conn = OracleDataAccess.GetOracleConnection())
            {
                conn.Open();
                using (OracleTransaction tx = conn.BeginTransaction())
                {
                    try
                    {
                        OracleDataAccess.ExecuteNonQuery(PKG_SIGA_CURSO_INSCRICAO + "SP_LEAVE_WAIT", parametros, conn,
                                                         tx);
                        tx.Commit();
                    }
                    catch
                    {
                        tx.Rollback();
                        throw;
                    }
                }
            }
        }

        public DataTable CertificadoDados(int idInscricao, int idUsuario)
        {
            OracleParameter[] parametros = new OracleParameter[] {
                OracleDataAccess.CreateParameter("P_ID_INSCRICAO", OracleDbType.Int32, 10,
                                                 ParameterDirection.Input, idInscricao),
                OracleDataAccess.CreateParameter("P_ID_USUARIO", OracleDbType.Int32, 10,
                                                 ParameterDirection.Input, idUsuario),
                OracleDataAccess.CreateParameter("P_CURSOR", OracleDbType.RefCursor, -1,
                                                 ParameterDirection.Output, null)
            };
            return OracleDataAccess.ExecuteDataTable("GEOSIGA.PKG_SIGA_CURSO_PRESENCA.SP_DADOS_CERTIFICADO",
                                                     parametros);
        }

        public DataTable CertificadoAulas(int idInscricao, int idUsuario)
        {
            OracleParameter[] parametros = new OracleParameter[] {
                OracleDataAccess.CreateParameter("P_ID_INSCRICAO", OracleDbType.Int32, 10,
                                                 ParameterDirection.Input, idInscricao),
                OracleDataAccess.CreateParameter("P_ID_USUARIO", OracleDbType.Int32, 10,
                                                 ParameterDirection.Input, idUsuario),
                OracleDataAccess.CreateParameter("P_CURSOR", OracleDbType.RefCursor, -1,
                                                 ParameterDirection.Output, null)
            };
            return OracleDataAccess.ExecuteDataTable("GEOSIGA.PKG_SIGA_CURSO_PRESENCA.SP_AULAS_CERTIFICADO",
                                                     parametros);
        }



        #endregion

        #region Helpers

        // Mantém COD/DSC esperados pelas DropDownLists já existentes.
        private static DataTable PadronizarCombo(DataTable dados, string descricao)
        {
            if (dados.Columns.Contains("ID"))
                dados.Columns["ID"].ColumnName = "COD";
            if (dados.Columns.Contains(descricao))
                dados.Columns[descricao].ColumnName = "DSC";
            return dados;
        }

        private static CursoAlunoInfo MontarInfo(DataRow dr)
        {
            return new CursoAlunoInfo(dr["ID"].ToString(), dr["DSC_NOME"].ToString(),
                                      dr["ID_SECRETARIA"].ToString(), dr["NOM_AREA"].ToString(),
                                      dr["DSC_EMAIL"].ToString(), dr["DSC_TELEFONE"].ToString(),
                                      dr["ID_NIVEL_GEO"].ToString(), dr["ID_NIVEL_QGIS"].ToString(),
                                      dr["DSC_OBSERVACOES"].ToString(), dr["CPF_USUARIO"].ToString());
        }

        private static object ParseStringToInt(string pIdSecretaria)
        {
            if (int.TryParse(pIdSecretaria, out int idSecretaria))
            {
                return idSecretaria;
            }

            return DBNull.Value;
        }

        private static string ValorSaida(OracleParameter parametro)
        {
            if (parametro == null || parametro.Value == null || parametro.Value == DBNull.Value)
            {
                return string.Empty;
            }

            return parametro.Value.ToString();
        }

        #endregion
    }
}
