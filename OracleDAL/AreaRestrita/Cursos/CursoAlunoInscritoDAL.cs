using System;
using System.Data;
using Oracle.ManagedDataAccess.Client;
using PortalSiga.OracleDAL;
using PortalSiga.Model.AreaRestrita.Cursos;

namespace PortalSiga.OracleDAL.AreaRestrita.Cursos
{
    public class CursoAlunoInscritoDAL
    {
        public CursoAlunoInscritoInfo Selecionar(string pCodigo)
        {
            OracleParameter[] parametros = new OracleParameter[] {
            OracleDataAccess.CreateParameter("P_ID", OracleDbType.Int32, 10, ParameterDirection.Input, Convert.ToInt32(pCodigo))
            ,OracleDataAccess.CreateParameter("P_SIGA_CTL_CURSO_INSCRITO", OracleDbType.RefCursor, -1, ParameterDirection.Output, null)};
            DataTable dt = OracleDataAccess.ExecuteDataTable("GEOSIGA.PKG_SIGA_CTL_CURSO_INSCRITO.SP_SELECT", parametros);

            if (dt.Rows.Count > 0)
            {
                DataRow dr = dt.Rows[0];
                return new CursoAlunoInscritoInfo(dr["ID"].ToString()
                                          , dr["ID_USUARIO"].ToString()
                                          , dr["DSC_NIVEL_GEO"].ToString()
                                          , dr["DSC_NIVEL_QGIS"].ToString()
                                          , dr["ID_CURSO"].ToString()
                                          , dr["DSC_ASSUNTO"].ToString()
                                          , dr["IND_SITUACAO"].ToString()
                                          , dr["DSC_SITUACAO"].ToString()
                                          , dr["DTA_INSCRITO"].ToString());
            }
            else
            {
                return null;
            }
        }
        public int TotalInscritosCurso(string pCodigo)
        {
            OracleParameter[] parametros = new OracleParameter[] {
            OracleDataAccess.CreateParameter("P_ID", OracleDbType.Int32, 10, ParameterDirection.Input, Convert.ToInt32(pCodigo))
            ,OracleDataAccess.CreateParameter("P_SIGA_CTL_CURSO_INSCRITO", OracleDbType.RefCursor, -1, ParameterDirection.Output, null)};
            DataTable dt = OracleDataAccess.ExecuteDataTable("GEOSIGA.PKG_SIGA_CTL_CURSO_INSCRITO.SP_TOTAL_INSC_CURSO", parametros);
            return dt.Rows.Count;
        }
        public void Incluir(CursoAlunoInscritoInfo Info)
        {
            OracleConnection conn = OracleDataAccess.GetOracleConnection();
            conn.Open();
            OracleTransaction trans = conn.BeginTransaction();

            try
            {
                OracleParameter[] parametros = new OracleParameter[] {
                OracleDataAccess.CreateParameter("P_ID_USUARIO", OracleDbType.Varchar2,50, ParameterDirection.Input, Info.IdUsuario)
                ,OracleDataAccess.CreateParameter("P_DSC_NIVEL_GEO", OracleDbType.Varchar2,1000, ParameterDirection.Input, Info.NivelGeo)
                ,OracleDataAccess.CreateParameter("P_DSC_NIVEL_QGIS", OracleDbType.Varchar2,1000, ParameterDirection.Input, Info.NivelQgis)
                ,OracleDataAccess.CreateParameter("P_ID_CURSO", OracleDbType.Int32,50, ParameterDirection.Input, Convert.ToInt32(Info.IdCurso))
                ,OracleDataAccess.CreateParameter("P_DSC_ASSUNTO", OracleDbType.Varchar2,1000, ParameterDirection.Input, Info.Assunto)
                ,OracleDataAccess.CreateParameter("P_IND_SITUACAO", OracleDbType.Varchar2,100, ParameterDirection.Input, Info.IndSituacao)};
                OracleDataAccess.ExecuteNonQuery("GEOSIGA.PKG_SIGA_CTL_CURSO_INSCRITO.SP_INSERT", parametros, conn, trans);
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
        public void Alterar(CursoAlunoInscritoInfo Info)
        {
            OracleConnection conn = OracleDataAccess.GetOracleConnection();
            conn.Open();
            OracleTransaction trans = conn.BeginTransaction();

            try
            {
                OracleParameter[] parametros = new OracleParameter[] {
                OracleDataAccess.CreateParameter("P_ID", OracleDbType.Int32,50, ParameterDirection.Input, Convert.ToInt32(Info.Id))
                ,OracleDataAccess.CreateParameter("P_ID_USUARIO", OracleDbType.Varchar2,50, ParameterDirection.Input, Info.IdUsuario)
                ,OracleDataAccess.CreateParameter("P_DSC_NIVEL_GEO", OracleDbType.Varchar2,1000, ParameterDirection.Input, Info.NivelGeo)
                ,OracleDataAccess.CreateParameter("P_DSC_NIVEL_QGIS", OracleDbType.Varchar2,1000, ParameterDirection.Input, Info.NivelQgis)
                ,OracleDataAccess.CreateParameter("P_ID_CURSO", OracleDbType.Int32,50, ParameterDirection.Input, Convert.ToInt32(Info.IdCurso))
                ,OracleDataAccess.CreateParameter("P_DSC_ASSUNTO", OracleDbType.Varchar2,1000, ParameterDirection.Input, Info.Assunto)
                ,OracleDataAccess.CreateParameter("P_IND_SITUACAO", OracleDbType.Varchar2,100, ParameterDirection.Input, Info.IndSituacao)};
                OracleDataAccess.ExecuteNonQuery("GEOSIGA.PKG_SIGA_CTL_CURSO_INSCRITO.SP_UPDATE", parametros, conn, trans);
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
        public void AlterarCurso(string pCodigo, string pIdInscrito, string pIdCurso)
        {
            OracleParameter[] parametros = new OracleParameter[] {
            OracleDataAccess.CreateParameter("P_ID_USUARIO", OracleDbType.Int32, 10, ParameterDirection.Input, Convert.ToInt32(pCodigo))
            ,OracleDataAccess.CreateParameter("P_ID_CURSO", OracleDbType.Int32,50, ParameterDirection.Input, Convert.ToInt32(pIdCurso))
            ,OracleDataAccess.CreateParameter("P_ID_INSCRITO", OracleDbType.Int32, 10, ParameterDirection.Input, Convert.ToInt32(pIdInscrito))};
            OracleDataAccess.ExecuteNonQuery("GEOSIGA.PKG_SIGA_CTL_CURSO_INSCRITO.SP_UPDATE_CURSO", parametros);
        }
        public void Excluir(string pCodigo)
        {
            OracleParameter[] parametros = new OracleParameter[] {
            OracleDataAccess.CreateParameter("P_ID", OracleDbType.Int32, 10, ParameterDirection.Input, Convert.ToInt32(pCodigo))};
            OracleDataAccess.ExecuteNonQuery("GEOSIGA.PKG_SIGA_CTL_CURSO_INSCRITO.SP_DELETE", parametros);
        }
        public DataTable ListarSituacao(string pSituacao, string pCurso)
        {
            OracleParameter[] parametros = new OracleParameter[] {
            OracleDataAccess.CreateParameter("P_IND_SITUACAO", OracleDbType.Varchar2,100, ParameterDirection.Input, pSituacao)
            ,OracleDataAccess.CreateParameter("P_ID_CURSO", OracleDbType.Varchar2,100, ParameterDirection.Input, pCurso)
            ,OracleDataAccess.CreateParameter("P_SIGA_CTL_CURSO_INSCRITO", OracleDbType.RefCursor, -1, ParameterDirection.Output, null)};
            DataTable dt = OracleDataAccess.ExecuteDataTable("GEOSIGA.PKG_SIGA_CTL_CURSO_INSCRITO.SP_LIST_SIT", parametros);
            return dt;
        }
        public DataTable SelecionarSituacao(string pId)
        {
            OracleParameter[] parametros = new OracleParameter[] {
            OracleDataAccess.CreateParameter("P_ID", OracleDbType.Int32,20, ParameterDirection.Input, pId)
            ,OracleDataAccess.CreateParameter("P_SIGA_CTL_CURSO_INSCRITO", OracleDbType.RefCursor, -1, ParameterDirection.Output, null)};
            DataTable dt = OracleDataAccess.ExecuteDataTable("GEOSIGA.PKG_SIGA_CTL_CURSO_INSCRITO.SP_SELECT_SIT", parametros);
            return dt;
        }
        public DataTable SelecionarSituacaoInscrito(string pIdInscrito)
        {
            OracleParameter[] parametros = new OracleParameter[] {
                OracleDataAccess.CreateParameter("P_ID_INSCRITO", OracleDbType.Int32, 10, ParameterDirection.Input, Convert.ToInt32(pIdInscrito)),
                OracleDataAccess.CreateParameter("P_SIGA_CTL_CURSO_INSCRITO", OracleDbType.RefCursor, -1, ParameterDirection.Output, null)
            };

            DataTable dt = OracleDataAccess.ExecuteDataTable(
                "GEOSIGA.PKG_SIGA_CTL_CURSO_INSCRITO.SP_SELECT_SIT_INSCRITO",
                parametros
            );

            return dt;
        }
        public DataTable ComboNivelGeo()
        {
            OracleParameter[] parametros = new OracleParameter[] {
            OracleDataAccess.CreateParameter("P_SIGA_CTL_CURSO_INSCRITO", OracleDbType.RefCursor, -1, ParameterDirection.Output, null)};
            DataTable dt = OracleDataAccess.ExecuteDataTable("GEOSIGA.PKG_SIGA_CTL_CURSO_INSCRITO.SP_COMBO_NIVEL_GEO", parametros);
            return dt;
        }
        public DataTable ComboNivelQgis()
        {
            OracleParameter[] parametros = new OracleParameter[] {
            OracleDataAccess.CreateParameter("P_SIGA_CTL_CURSO_INSCRITO", OracleDbType.RefCursor, -1, ParameterDirection.Output, null)};
            DataTable dt = OracleDataAccess.ExecuteDataTable("GEOSIGA.PKG_SIGA_CTL_CURSO_INSCRITO.SP_COMBO_NIVEL_QGIS", parametros);
            return dt;
        }
        public DataTable ComboSituacao()
        {
            OracleParameter[] parametros = new OracleParameter[] {
            OracleDataAccess.CreateParameter("P_SIGA_CTL_CURSO_INSCRITO", OracleDbType.RefCursor, -1, ParameterDirection.Output, null)};
            DataTable dt = OracleDataAccess.ExecuteDataTable("GEOSIGA.PKG_SIGA_CTL_CURSO_INSCRITO.SP_COMBO_SITUACAO", parametros);
            return dt;
        }
        public DataTable UsuarioInscritoAberto(string pIdUsuario, string pIdCurso)
        {
            OracleParameter[] parametros = new OracleParameter[] {
            OracleDataAccess.CreateParameter("P_ID_USUARIO", OracleDbType.Int32, 10, ParameterDirection.Input, Convert.ToInt32(pIdUsuario))
            ,OracleDataAccess.CreateParameter("P_ID_CURSO", OracleDbType.Int32, 10, ParameterDirection.Input, Convert.ToInt32(pIdCurso))
            ,OracleDataAccess.CreateParameter("P_SIGA_CTL_CURSO_INSCRITO", OracleDbType.RefCursor, -1, ParameterDirection.Output, null)};
            DataTable dt = OracleDataAccess.ExecuteDataTable("GEOSIGA.PKG_SIGA_CTL_CURSO_INSCRITO.SP_USR_INSCR_ABERTO", parametros);
            return dt;
        }
        public void AlterarSituacaoInscrito(string pIdUsuario, string pIdCurso, string pIdInscrito, string pSituacao)
        {
            OracleParameter[] parametros = new OracleParameter[] {
            OracleDataAccess.CreateParameter("P_ID_USUARIO", OracleDbType.Int32, 10, ParameterDirection.Input, Convert.ToInt32(pIdUsuario))
            ,OracleDataAccess.CreateParameter("P_ID_CURSO", OracleDbType.Int32, 10, ParameterDirection.Input, Convert.ToInt32(pIdCurso))
            ,OracleDataAccess.CreateParameter("P_ID_INSCRITO", OracleDbType.Int32, 10, ParameterDirection.Input, Convert.ToInt32(pIdInscrito))
            ,OracleDataAccess.CreateParameter("P_IND_SITUACAO", OracleDbType.Varchar2,100, ParameterDirection.Input, pSituacao)};
            OracleDataAccess.ExecuteNonQuery("GEOSIGA.PKG_SIGA_CTL_CURSO_INSCRITO.SP_ALTERA_SIT", parametros);
        }
        public DataTable DadosAlunoCurso(string pIdUsuario, string pIdCurso, string pIdInscrito)
        {
            OracleParameter[] parametros = new OracleParameter[] {
            OracleDataAccess.CreateParameter("P_ID_USUARIO", OracleDbType.Int32, 10, ParameterDirection.Input, Convert.ToInt32(pIdUsuario))
            ,OracleDataAccess.CreateParameter("P_ID_CURSO", OracleDbType.Int32, 10, ParameterDirection.Input, Convert.ToInt32(pIdCurso))
            ,OracleDataAccess.CreateParameter("P_ID_INSCRITO", OracleDbType.Int32, 10, ParameterDirection.Input, Convert.ToInt32(pIdInscrito))
            ,OracleDataAccess.CreateParameter("P_SIGA_CTL_CURSO_INSCRITO", OracleDbType.RefCursor, -1, ParameterDirection.Output, null)};
            DataTable dt = OracleDataAccess.ExecuteDataTable("GEOSIGA.PKG_SIGA_CTL_CURSO_INSCRITO.SP_DADOS_USR_CURSO", parametros);
            return dt;
        }
        public DataTable ListaModulosCertificado(string pIdCurso, string pIdAluno, string pIdInscricao)
        {
            int idCurso = 0;
            int idAluno = 0;
            int idInscricao = 0;

            int.TryParse(pIdCurso, out idCurso);
            int.TryParse(pIdAluno, out idAluno);
            int.TryParse(pIdInscricao, out idInscricao);

            OracleParameter[] parametros = new OracleParameter[] {
                OracleDataAccess.CreateParameter("P_ID_CURSO", OracleDbType.Int32, 10, ParameterDirection.Input, idCurso),
                OracleDataAccess.CreateParameter("P_ID_USUARIO", OracleDbType.Int32, 10, ParameterDirection.Input, idAluno),
                OracleDataAccess.CreateParameter("P_ID_INSCRITO", OracleDbType.Int32, 10, ParameterDirection.Input, idInscricao),
                OracleDataAccess.CreateParameter("P_SIGA_CTL_CURSO_MATRICULA", OracleDbType.RefCursor, -1, ParameterDirection.Output, null)
            };

            DataTable dt = OracleDataAccess.ExecuteDataTable(
                "GEOSIGA.PKG_SIGA_CTL_CURSO_INSCRITO.SP_LISTA_MODULOS_CERTIFICADO",
                parametros
            );

            return dt;
        }
    }
}