using System;
using System.Collections.Generic;
using System.Data;
using Oracle.ManagedDataAccess.Client;

namespace PortalSiga.OracleDAL.AreaRestrita.Cursos
{
    /// <summary>
    /// Acesso Oracle às rotinas administrativas de cursos.
    /// Cada operação declara os parâmetros da respectiva procedure, como no padrão
    /// do EduEquipamentoDAL. A transação é compartilhada apenas entre operações
    /// que precisam ser atômicas (inclusive a baixa completa de presença).
    /// </summary>
    public class AdministracaoCursoDAL
    {
        #region Execução com transação

        private static int ExecutarTransacao(string procedure, OracleParameter[] parametros, bool possuiIdSaida)
        {
            using (OracleConnection conn = OracleDataAccess.GetOracleConnection())
            {
                conn.Open();
                using (OracleTransaction trans = conn.BeginTransaction())
                {
                    try
                    {
                        OracleDataAccess.ExecuteNonQuery(procedure, parametros, conn, trans);
                        int id = possuiIdSaida
                            ? Convert.ToInt32(parametros[parametros.Length - 1].Value.ToString())
                            : 0;
                        trans.Commit();
                        return id;
                    }
                    catch
                    {
                        trans.Rollback();
                        throw; // Preserva a stack trace original.
                    }
                }
            }
        }

        #endregion

        /// <summary>Avaliações identificadas para a área administrativa (sem CPF).</summary>
        public DataTable Avaliacoes()
        {
            OracleParameter[] parametros = new OracleParameter[] {
                OracleDataAccess.CreateParameter("P_CURSOR", OracleDbType.RefCursor, -1,
                                                 ParameterDirection.Output, null)
            };
            return OracleDataAccess.ExecuteDataTable("GEOSIGA.PKG_SIGA_CURSO_AVALIACAO.SP_LIST", parametros);
        }

        #region Cursos e turmas

        // As packages recusam exclusão de cursos/turmas com dependências e histórico.
        public void ExcluirCurso(int id)
        {
            OracleParameter[] parametros = new OracleParameter[]
            {
                OracleDataAccess.CreateParameter("P_ID", OracleDbType.Int32, 10, ParameterDirection.Input, id)
            };
            ExecutarTransacao("GEOSIGA.PKG_SIGA_CURSO.SP_DELETE", parametros, false);
        }

        public DataTable Cursos()
        {
            OracleParameter[] parametros = new OracleParameter[]
            {
                OracleDataAccess.CreateParameter("P_CURSOR", OracleDbType.RefCursor, -1,
                                                 ParameterDirection.Output, null)
            };
            return OracleDataAccess.ExecuteDataTable("GEOSIGA.PKG_SIGA_CURSO.SP_LIST", parametros);
        }

        public DataTable Curso(int id)
        {
            OracleParameter[] parametros = new OracleParameter[]
            {
                OracleDataAccess.CreateParameter("P_ID", OracleDbType.Int32, 10, ParameterDirection.Input, id),
                OracleDataAccess.CreateParameter("P_CURSOR", OracleDbType.RefCursor, -1,
                                                 ParameterDirection.Output, null)
            };
            return OracleDataAccess.ExecuteDataTable("GEOSIGA.PKG_SIGA_CURSO.SP_SELECT", parametros);
        }

        public int SalvarCurso(int? id, string nome, string descricao, int? pre)
        {
            if (id.HasValue)
            {
                OracleParameter[] parametrosAtualizacao = new OracleParameter[]
                {
                    OracleDataAccess.CreateParameter("P_ID", OracleDbType.Int32, 10,
                                                     ParameterDirection.Input, id.Value),
                    OracleDataAccess.CreateParameter("P_NOM_CURSO", OracleDbType.Varchar2, 150,
                                                     ParameterDirection.Input, nome),
                    OracleDataAccess.CreateParameter("P_DSC_CURSO", OracleDbType.Varchar2, 500,
                                                     ParameterDirection.Input, descricao),
                    OracleDataAccess.CreateParameter("P_ID_CURSO_PREREQUISITO", OracleDbType.Int32, 10,
                                                     ParameterDirection.Input, pre.HasValue ? (object)pre.Value : DBNull.Value)
                };
                ExecutarTransacao("GEOSIGA.PKG_SIGA_CURSO.SP_UPDATE", parametrosAtualizacao, false);
                return id.Value;
            }

            OracleParameter[] parametrosInclusao = new OracleParameter[]
            {
                OracleDataAccess.CreateParameter("P_NOM_CURSO", OracleDbType.Varchar2, 150,
                                                 ParameterDirection.Input, nome),
                OracleDataAccess.CreateParameter("P_DSC_CURSO", OracleDbType.Varchar2, 500,
                                                 ParameterDirection.Input, descricao),
                OracleDataAccess.CreateParameter("P_ID_CURSO_PREREQUISITO", OracleDbType.Int32, 10,
                                                 ParameterDirection.Input, pre.HasValue ? (object)pre.Value : DBNull.Value),
                OracleDataAccess.CreateParameter("P_ID", OracleDbType.Int32, 10, ParameterDirection.Output, null)
            };
            return ExecutarTransacao("GEOSIGA.PKG_SIGA_CURSO.SP_INSERT", parametrosInclusao, true);
        }

        public void ExcluirTurma(int id)
        {
            OracleParameter[] parametros = new OracleParameter[]
            {
                OracleDataAccess.CreateParameter("P_ID", OracleDbType.Int32, 10, ParameterDirection.Input, id)
            };
            ExecutarTransacao("GEOSIGA.PKG_SIGA_CURSO_TURMA.SP_DELETE", parametros, false);
        }

        // Uma unica chamada Oracle escolhe entre DELETE e cancelamento sob lock.
        public string ExcluirOuCancelarTurma(int id)
        {
            OracleParameter[] parametros = new OracleParameter[]
            {
                OracleDataAccess.CreateParameter("P_ID", OracleDbType.Int32, 10, ParameterDirection.Input, id),
                OracleDataAccess.CreateParameter("P_ACAO", OracleDbType.Varchar2, 20, ParameterDirection.Output, null)
            };
            ExecutarTransacao("GEOSIGA.PKG_SIGA_CURSO_TURMA.SP_EXCLUIR_OU_CANCELAR", parametros, false);
            return Convert.ToString(parametros[1].Value);
        }

        public void CancelarTurma(int id)
        {
            OracleParameter[] parametros = new OracleParameter[]
            {
                OracleDataAccess.CreateParameter("P_ID", OracleDbType.Int32, 10, ParameterDirection.Input, id)
            };
            ExecutarTransacao("GEOSIGA.PKG_SIGA_CURSO_TURMA.SP_CANCELAR", parametros, false);
        }

        public DataTable Turmas(int curso)
        {
            OracleParameter[] parametros = new OracleParameter[]
            {
                OracleDataAccess.CreateParameter("P_ID_CURSO", OracleDbType.Int32, 10,
                                                 ParameterDirection.Input, curso),
                OracleDataAccess.CreateParameter("P_CURSOR", OracleDbType.RefCursor, -1,
                                                 ParameterDirection.Output, null)
            };
            return OracleDataAccess.ExecuteDataTable("GEOSIGA.PKG_SIGA_CURSO_TURMA.SP_LIST_BY_COURSE", parametros);
        }

        public DataTable Turma(int id)
        {
            OracleParameter[] parametros = new OracleParameter[]
            {
                OracleDataAccess.CreateParameter("P_ID", OracleDbType.Int32, 10, ParameterDirection.Input, id),
                OracleDataAccess.CreateParameter("P_CURSOR", OracleDbType.RefCursor, -1,
                                                 ParameterDirection.Output, null)
            };
            return OracleDataAccess.ExecuteDataTable("GEOSIGA.PKG_SIGA_CURSO_TURMA.SP_SELECT", parametros);
        }

        public DataTable TurmasAbertas(int curso)
        {
            OracleParameter[] parametros = new OracleParameter[]
            {
                OracleDataAccess.CreateParameter("P_ID_CURSO", OracleDbType.Int32, 10,
                                                 ParameterDirection.Input, curso),
                OracleDataAccess.CreateParameter("P_CURSOR", OracleDbType.RefCursor, -1,
                                                 ParameterDirection.Output, null)
            };
            return OracleDataAccess.ExecuteDataTable("GEOSIGA.PKG_SIGA_CURSO_TURMA.SP_LIST_ABERTAS_BY_COURSE", parametros);
        }

        public int SalvarTurma(int? id, int curso, int cap, string formato)
        {
            if (id.HasValue)
            {
                OracleParameter[] parametrosAtualizacao = new OracleParameter[]
                {
                    OracleDataAccess.CreateParameter("P_ID", OracleDbType.Int32, 10,
                                                     ParameterDirection.Input, id.Value),
                    OracleDataAccess.CreateParameter("P_NUM_CAPACIDADE", OracleDbType.Int32, 10,
                                                     ParameterDirection.Input, cap),
                    OracleDataAccess.CreateParameter("P_DSC_FORMATO", OracleDbType.Varchar2, 20,
                                                     ParameterDirection.Input, formato)
                };
                ExecutarTransacao("GEOSIGA.PKG_SIGA_CURSO_TURMA.SP_UPDATE", parametrosAtualizacao, false);
                return id.Value;
            }

            OracleParameter[] parametrosInclusao = new OracleParameter[]
            {
                OracleDataAccess.CreateParameter("P_ID_CURSO", OracleDbType.Int32, 10,
                                                 ParameterDirection.Input, curso),
                OracleDataAccess.CreateParameter("P_NUM_CAPACIDADE", OracleDbType.Int32, 10,
                                                 ParameterDirection.Input, cap),
                OracleDataAccess.CreateParameter("P_DSC_FORMATO", OracleDbType.Varchar2, 20,
                                                 ParameterDirection.Input, formato),
                OracleDataAccess.CreateParameter("P_ID", OracleDbType.Int32, 10, ParameterDirection.Output, null)
            };
            return ExecutarTransacao("GEOSIGA.PKG_SIGA_CURSO_TURMA.SP_INSERT", parametrosInclusao, true);
        }
        #endregion

        #region Aulas, inscrições e lista de espera
        public void ExcluirAula(int id)
        {
            OracleParameter[] parametros = new OracleParameter[]
            {
                OracleDataAccess.CreateParameter("P_ID", OracleDbType.Int32, 10, ParameterDirection.Input, id)
            };
            ExecutarTransacao("GEOSIGA.PKG_SIGA_CURSO_AULA.SP_DELETE", parametros, false);
        }

        public DataTable Aulas(int turma)
        {
            OracleParameter[] parametros = new OracleParameter[]
            {
                OracleDataAccess.CreateParameter("P_ID_TURMA", OracleDbType.Int32, 10,
                                                 ParameterDirection.Input, turma),
                OracleDataAccess.CreateParameter("P_CURSOR", OracleDbType.RefCursor, -1,
                                                 ParameterDirection.Output, null)
            };
            return OracleDataAccess.ExecuteDataTable("GEOSIGA.PKG_SIGA_CURSO_AULA.SP_LIST_BY_TURMA", parametros);
        }

        public DataTable Aula(int id)
        {
            OracleParameter[] parametros = new OracleParameter[]
            {
                OracleDataAccess.CreateParameter("P_ID", OracleDbType.Int32, 10, ParameterDirection.Input, id),
                OracleDataAccess.CreateParameter("P_CURSOR", OracleDbType.RefCursor, -1,
                                                 ParameterDirection.Output, null)
            };
            return OracleDataAccess.ExecuteDataTable("GEOSIGA.PKG_SIGA_CURSO_AULA.SP_SELECT", parametros);
        }

        public int SalvarAula(int? id, int turma, DateTime inicio, DateTime fim)
        {
            if (id.HasValue)
            {
                OracleParameter[] parametrosAtualizacao = new OracleParameter[]
                {
                    OracleDataAccess.CreateParameter("P_ID", OracleDbType.Int32, 10,
                                                     ParameterDirection.Input, id.Value),
                    OracleDataAccess.CreateParameter("P_HORA_INICIO", OracleDbType.Date, 0,
                                                     ParameterDirection.Input, inicio),
                    OracleDataAccess.CreateParameter("P_HORA_FIM", OracleDbType.Date, 0, ParameterDirection.Input, fim)
                };
                ExecutarTransacao("GEOSIGA.PKG_SIGA_CURSO_AULA.SP_UPDATE", parametrosAtualizacao, false);
                return id.Value;
            }

            OracleParameter[] parametrosInclusao = new OracleParameter[]
            {
                OracleDataAccess.CreateParameter("P_ID_TURMA", OracleDbType.Int32, 10,
                                                 ParameterDirection.Input, turma),
                OracleDataAccess.CreateParameter("P_HORA_INICIO", OracleDbType.Date, 0,
                                                 ParameterDirection.Input, inicio),
                OracleDataAccess.CreateParameter("P_HORA_FIM", OracleDbType.Date, 0, ParameterDirection.Input, fim),
                OracleDataAccess.CreateParameter("P_ID", OracleDbType.Int32, 10, ParameterDirection.Output, null)
            };
            return ExecutarTransacao("GEOSIGA.PKG_SIGA_CURSO_AULA.SP_INSERT", parametrosInclusao, true);
        }

        public DataTable Inscritos(int turma)
        {
            OracleParameter[] parametros = new OracleParameter[]
            {
                OracleDataAccess.CreateParameter("P_ID_TURMA", OracleDbType.Int32, 10,
                                                 ParameterDirection.Input, turma),
                OracleDataAccess.CreateParameter("P_CURSOR", OracleDbType.RefCursor, -1,
                                                 ParameterDirection.Output, null)
            };
            return OracleDataAccess.ExecuteDataTable("GEOSIGA.PKG_SIGA_CURSO_INSCRICAO.SP_LIST_BY_TURMA", parametros);
        }

        public void Cancelar(int inscricao)
        {
            OracleParameter[] parametros = new OracleParameter[]
            {
                OracleDataAccess.CreateParameter("P_ID_INSCRICAO", OracleDbType.Int32, 10,
                                                 ParameterDirection.Input, inscricao)
            };
            ExecutarTransacao("GEOSIGA.PKG_SIGA_CURSO_INSCRICAO.SP_CANCEL", parametros, false);
        }

        public DataTable Espera(int curso)
        {
            OracleParameter[] parametros = new OracleParameter[]
            {
                OracleDataAccess.CreateParameter("P_ID_CURSO", OracleDbType.Int32, 10,
                                                 ParameterDirection.Input, curso),
                OracleDataAccess.CreateParameter("P_CURSOR", OracleDbType.RefCursor, -1,
                                                 ParameterDirection.Output, null)
            };
            return OracleDataAccess.ExecuteDataTable("GEOSIGA.PKG_SIGA_CURSO_INSCRICAO.SP_LIST_WAIT_BY_COURSE", parametros);
        }

        #endregion

        #region Presenças e certificados
        public DataTable Presencas(int aula)
        {
            OracleParameter[] parametros = new OracleParameter[]
            {
                OracleDataAccess.CreateParameter("P_ID_AULA", OracleDbType.Int32, 10, ParameterDirection.Input, aula),
                OracleDataAccess.CreateParameter("P_CURSOR", OracleDbType.RefCursor, -1,
                                                 ParameterDirection.Output, null)
            };
            return OracleDataAccess.ExecuteDataTable("GEOSIGA.PKG_SIGA_CURSO_PRESENCA.SP_LIST_BY_AULA", parametros);
        }

        public void SalvarPresencas(int aula, int turma, IDictionary<int, bool> lancamentos)
        {
            using (OracleConnection conn = OracleDataAccess.GetOracleConnection())
            {
                conn.Open();
                using (OracleTransaction trans = conn.BeginTransaction())
                {
                    try
                    {
                        foreach (KeyValuePair<int, bool> lancamento in lancamentos)
                        {
                            OracleParameter[] parametros = new OracleParameter[]
                            {
                                OracleDataAccess.CreateParameter("P_ID_AULA", OracleDbType.Int32, 10,
                                                                 ParameterDirection.Input, aula),
                                OracleDataAccess.CreateParameter("P_ID_INSCRICAO", OracleDbType.Int32, 10,
                                                                 ParameterDirection.Input, lancamento.Key),
                                OracleDataAccess.CreateParameter("P_IND_PRESENTE", OracleDbType.Varchar2, 1,
                                                                 ParameterDirection.Input, lancamento.Value ? "S" : "N")
                            };
                            OracleDataAccess.ExecuteNonQuery("GEOSIGA.PKG_SIGA_CURSO_PRESENCA.SP_SALVAR",
                                                             parametros, conn, trans);
                        }

                        OracleParameter[] recalculo = new OracleParameter[]
                        {
                            OracleDataAccess.CreateParameter("P_ID_TURMA", OracleDbType.Int32, 10,
                                                             ParameterDirection.Input, turma)
                        };
                        OracleDataAccess.ExecuteNonQuery("GEOSIGA.PKG_SIGA_CURSO_PRESENCA.SP_RECALCULAR_TURMA",
                                                         recalculo, conn, trans);
                        trans.Commit();
                    }
                    catch
                    {
                        trans.Rollback();
                        throw;
                    }
                }
            }
        }

        public DataTable CertificadoDados(int inscricao, int usuario)
        {
            OracleParameter[] parametros = new OracleParameter[]
            {
                OracleDataAccess.CreateParameter("P_ID_INSCRICAO", OracleDbType.Int32, 10,
                                                 ParameterDirection.Input, inscricao),
                OracleDataAccess.CreateParameter("P_ID_USUARIO", OracleDbType.Int32, 10,
                                                 ParameterDirection.Input, usuario),
                OracleDataAccess.CreateParameter("P_CURSOR", OracleDbType.RefCursor, -1,
                                                 ParameterDirection.Output, null)
            };
            return OracleDataAccess.ExecuteDataTable("GEOSIGA.PKG_SIGA_CURSO_PRESENCA.SP_DADOS_CERTIFICADO", parametros);
        }

        public DataTable CertificadoAulas(int inscricao, int usuario)
        {
            OracleParameter[] parametros = new OracleParameter[]
            {
                OracleDataAccess.CreateParameter("P_ID_INSCRICAO", OracleDbType.Int32, 10,
                                                 ParameterDirection.Input, inscricao),
                OracleDataAccess.CreateParameter("P_ID_USUARIO", OracleDbType.Int32, 10,
                                                 ParameterDirection.Input, usuario),
                OracleDataAccess.CreateParameter("P_CURSOR", OracleDbType.RefCursor, -1,
                                                 ParameterDirection.Output, null)
            };
            return OracleDataAccess.ExecuteDataTable("GEOSIGA.PKG_SIGA_CURSO_PRESENCA.SP_AULAS_CERTIFICADO", parametros);
        }
        #endregion

        #region Materiais
        public DataTable Materiais()
        {
            OracleParameter[] parametros = new OracleParameter[]
            {
                OracleDataAccess.CreateParameter("P_CURSOR", OracleDbType.RefCursor, -1,
                                                 ParameterDirection.Output, null)
            };
            return OracleDataAccess.ExecuteDataTable("GEOSIGA.PKG_SIGA_CURSO_MATERIAL.SP_LIST", parametros);
        }

        public DataTable Material(int id)
        {
            OracleParameter[] parametros = new OracleParameter[]
            {
                OracleDataAccess.CreateParameter("P_ID", OracleDbType.Int32, 10, ParameterDirection.Input, id),
                OracleDataAccess.CreateParameter("P_CURSOR", OracleDbType.RefCursor, -1,
                                                 ParameterDirection.Output, null)
            };
            return OracleDataAccess.ExecuteDataTable("GEOSIGA.PKG_SIGA_CURSO_MATERIAL.SP_SELECT", parametros);
        }

        public int SalvarMaterial(int? id, int curso, string titulo, string descricao, string arquivo, bool disponivel)
        {
            if (id.HasValue)
            {
                OracleParameter[] parametrosAtualizacao = new OracleParameter[]
                {
                    OracleDataAccess.CreateParameter("P_ID", OracleDbType.Int32, 10,
                                                     ParameterDirection.Input, id.Value),
                    OracleDataAccess.CreateParameter("P_ID_CURSO", OracleDbType.Int32, 10,
                                                     ParameterDirection.Input, curso),
                    OracleDataAccess.CreateParameter("P_DSC_TITULO", OracleDbType.Varchar2, 200,
                                                     ParameterDirection.Input, titulo),
                    OracleDataAccess.CreateParameter("P_DSC_DESCRICAO", OracleDbType.Varchar2, 500,
                                                     ParameterDirection.Input, descricao),
                    OracleDataAccess.CreateParameter("P_DSC_LINK_MATERIAL", OracleDbType.Varchar2, 255,
                                                     ParameterDirection.Input, arquivo),
                    OracleDataAccess.CreateParameter("P_IND_DISPONIVEL", OracleDbType.Varchar2, 1,
                                                     ParameterDirection.Input, disponivel ? "S" : "N")
                };
                ExecutarTransacao("GEOSIGA.PKG_SIGA_CURSO_MATERIAL.SP_UPDATE", parametrosAtualizacao, false);
                return id.Value;
            }

            OracleParameter[] parametrosInclusao = new OracleParameter[]
            {
                OracleDataAccess.CreateParameter("P_ID_CURSO", OracleDbType.Int32, 10,
                                                 ParameterDirection.Input, curso),
                OracleDataAccess.CreateParameter("P_DSC_TITULO", OracleDbType.Varchar2, 200,
                                                 ParameterDirection.Input, titulo),
                OracleDataAccess.CreateParameter("P_DSC_DESCRICAO", OracleDbType.Varchar2, 500,
                                                 ParameterDirection.Input, descricao),
                OracleDataAccess.CreateParameter("P_DSC_LINK_MATERIAL", OracleDbType.Varchar2, 255,
                                                 ParameterDirection.Input, arquivo),
                OracleDataAccess.CreateParameter("P_IND_DISPONIVEL", OracleDbType.Varchar2, 1,
                                                 ParameterDirection.Input, disponivel ? "S" : "N"),
                OracleDataAccess.CreateParameter("P_ID", OracleDbType.Int32, 10, ParameterDirection.Output, null)
            };
            return ExecutarTransacao("GEOSIGA.PKG_SIGA_CURSO_MATERIAL.SP_INSERT", parametrosInclusao, true);
        }

        public void InativarMaterial(int id)
        {
            OracleParameter[] parametros = new OracleParameter[]
            {
                OracleDataAccess.CreateParameter("P_ID", OracleDbType.Int32, 10, ParameterDirection.Input, id)
            };
            ExecutarTransacao("GEOSIGA.PKG_SIGA_CURSO_MATERIAL.SP_INATIVAR", parametros, false);
        }
        #endregion

        #region Alunos e histórico
        public DataTable Alunos()
        {
            OracleParameter[] parametros = new OracleParameter[]
            {
                OracleDataAccess.CreateParameter("P_CURSOR", OracleDbType.RefCursor, -1,
                                                 ParameterDirection.Output, null)
            };
            return OracleDataAccess.ExecuteDataTable("GEOSIGA.PKG_SIGA_CURSO_USUARIO.SP_LIST", parametros);
        }

        public DataTable HistoricoAluno(int id)
        {
            OracleParameter[] parametros = new OracleParameter[]
            {
                OracleDataAccess.CreateParameter("P_ID_USUARIO", OracleDbType.Int32, 10, ParameterDirection.Input, id),
                OracleDataAccess.CreateParameter("P_CURSOR", OracleDbType.RefCursor, -1,
                                                 ParameterDirection.Output, null)
            };
            return OracleDataAccess.ExecuteDataTable("GEOSIGA.PKG_SIGA_CURSO_INSCRICAO.SP_LIST_CURSOS_BY_USER", parametros);
        }
        #endregion

        #region Compatibilidade com auxiliares anteriores

        // Mantidos para chamadas externas já compiladas; operações acima não dependem deles.
        public static OracleParameter Numero(string nome, int valor)
        {
            return OracleDataAccess.CreateParameter(nome, OracleDbType.Int32, 10, ParameterDirection.Input, valor);
        }

        public static OracleParameter Texto(string nome, string valor, int tamanho)
        {
            return OracleDataAccess.CreateParameter(nome, OracleDbType.Varchar2, tamanho,
                                             ParameterDirection.Input, valor);
        }

        public static OracleParameter Cursor()
        {
            return OracleDataAccess.CreateParameter("P_CURSOR", OracleDbType.RefCursor, -1,
                                             ParameterDirection.Output, null);
        }

        public static OracleParameter IdSaida()
        {
            return OracleDataAccess.CreateParameter("P_ID", OracleDbType.Int32, 10, ParameterDirection.Output, null);
        }

        public static DataTable Consultar(string pkg, string proc, params OracleParameter[] parametros)
        {
            return OracleDataAccess.ExecuteDataTable(pkg + "." + proc, parametros);
        }

        public static int Executar(string pkg, string proc, bool insere, params OracleParameter[] parametros)
        {
            return ExecutarTransacao(pkg + "." + proc, parametros, insere);
        }

        [Obsolete("Use Numero.")]
        public static OracleParameter N(string nome, int valor)
        {
            return Numero(nome, valor);
        }

        [Obsolete("Use Texto.")]
        public static OracleParameter S(string nome, string valor, int tamanho)
        {
            return Texto(nome, valor, tamanho);
        }

        [Obsolete("Use Cursor.")]
        public static OracleParameter Cur()
        {
            return Cursor();
        }

        [Obsolete("Use IdSaida.")]
        public static OracleParameter Out()
        {
            return IdSaida();
        }

        [Obsolete("Use Consultar.")]
        public static DataTable Q(string pkg, string proc, params OracleParameter[] parametrosCompatibilidade)
        {
            return Consultar(pkg, proc, parametrosCompatibilidade);
        }

        [Obsolete("Use Executar.")]
        public static int W(string pkg, string proc, bool insere, params OracleParameter[] parametrosCompatibilidade)
        {
            return Executar(pkg, proc, insere, parametrosCompatibilidade);
        }

        #endregion
    }
}
