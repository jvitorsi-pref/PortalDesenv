using System;
using System.Data;
using Oracle.ManagedDataAccess.Client;
using PortalSiga.OracleDAL;
using PortalSiga.Model.AreaRestrita.Cursos;

namespace PortalSiga.OracleDAL.AreaRestrita.Cursos
{
    public class CursoCadastroDAL
    {
        public CursoCadastroInfo Selecionar(string pCodigo)
        {
            OracleParameter[] parametros = new OracleParameter[] {
            OracleDataAccess.CreateParameter("P_ID", OracleDbType.Int32, 10, ParameterDirection.Input, Convert.ToInt32(pCodigo))
            ,OracleDataAccess.CreateParameter("P_SIGA_CTL_CURSO_CADASTRO", OracleDbType.RefCursor, -1, ParameterDirection.Output, null)};
            DataTable dt = OracleDataAccess.ExecuteDataTable("GEOSIGA.PKG_SIGA_CTL_CURSO_CADASTRO.SP_SELECT", parametros);

            if (dt.Rows.Count > 0)
            {
                DataRow dr = dt.Rows[0];
                return new CursoCadastroInfo(dr["ID"].ToString()
                                          , dr["NOM_CURSO"].ToString()
                                          , dr["DSC_CURSO"].ToString()
                                          , dr["IND_DISPONIVEL"].ToString()
                                          , dr["DSC_DISPONIVEL"].ToString()
                                          , dr["ID_CURSO_DEPENDENTE"].ToString()
                                          , dr["IND_LISTA_ESPERA"].ToString());
            }
            else
            {
                return null;
            }
        }
        public DataTable SelecionarDescritivo(string pCodigo)
        {
            OracleParameter[] parametros = new OracleParameter[] {
            OracleDataAccess.CreateParameter("P_ID", OracleDbType.Int32, 10, ParameterDirection.Input, Convert.ToInt32(pCodigo))
            ,OracleDataAccess.CreateParameter("P_SIGA_CTL_CURSO_CADASTRO", OracleDbType.RefCursor, -1, ParameterDirection.Output, null)};
            DataTable dt = OracleDataAccess.ExecuteDataTable("GEOSIGA.PKG_SIGA_CTL_CURSO_CADASTRO.SP_SELECT", parametros);
            return dt;
        }
        public void Incluir(CursoCadastroInfo Info)
        {
            OracleConnection conn = OracleDataAccess.GetOracleConnection();
            conn.Open();
            OracleTransaction trans = conn.BeginTransaction();

            try
            {
                OracleParameter[] parametros = new OracleParameter[] {
                OracleDataAccess.CreateParameter("P_NOM_CURSO", OracleDbType.Varchar2,1000, ParameterDirection.Input, Info.NomeCurso)
                ,OracleDataAccess.CreateParameter("P_DSC_CURSO", OracleDbType.Varchar2,1000, ParameterDirection.Input, Info.DscCurso)
                ,OracleDataAccess.CreateParameter("P_IND_DISPONIVEL", OracleDbType.Varchar2,10, ParameterDirection.Input, Info.IndDisponivel)
                ,OracleDataAccess.CreateParameter("P_IND_LISTA_ESPERA", OracleDbType.Varchar2, 10, ParameterDirection.Input, Info.IndListaEspera)
                ,OracleDataAccess.CreateParameter("P_ID_CURSO_DEPENDENTE", OracleDbType.Int32,50, ParameterDirection.Input, Convert.ToInt32(Info.IdCursoDependente))};
                OracleDataAccess.ExecuteNonQuery("GEOSIGA.PKG_SIGA_CTL_CURSO_CADASTRO.SP_INSERT", parametros, conn, trans);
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
        public void Alterar(CursoCadastroInfo Info)
        {
            OracleConnection conn = OracleDataAccess.GetOracleConnection();
            conn.Open();
            OracleTransaction trans = conn.BeginTransaction();

            try
            {
                OracleParameter[] parametros = new OracleParameter[] {
                OracleDataAccess.CreateParameter("P_ID", OracleDbType.Int32,50, ParameterDirection.Input, Convert.ToInt32(Info.Id))
                ,OracleDataAccess.CreateParameter("P_NOM_CURSO", OracleDbType.Varchar2,1000, ParameterDirection.Input, Info.NomeCurso)
                ,OracleDataAccess.CreateParameter("P_DSC_CURSO", OracleDbType.Varchar2,1000, ParameterDirection.Input, Info.DscCurso)
                ,OracleDataAccess.CreateParameter("P_IND_DISPONIVEL", OracleDbType.Varchar2,10, ParameterDirection.Input, Info.IndDisponivel)
                ,OracleDataAccess.CreateParameter("P_IND_LISTA_ESPERA", OracleDbType.Varchar2,10, ParameterDirection.Input, Info.IndListaEspera)
                ,OracleDataAccess.CreateParameter("P_ID_CURSO_DEPENDENTE", OracleDbType.Int32,50, ParameterDirection.Input, Convert.ToInt32(Info.IdCursoDependente))};
                OracleDataAccess.ExecuteNonQuery("GEOSIGA.PKG_SIGA_CTL_CURSO_CADASTRO.SP_UPDATE", parametros, conn, trans);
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
            OracleDataAccess.ExecuteNonQuery("GEOSIGA.PKG_SIGA_CTL_CURSO_CADASTRO.SP_DELETE", parametros);
        }
        public DataTable Listar()
        {
            OracleParameter[] parametros = new OracleParameter[] {
            OracleDataAccess.CreateParameter("P_SIGA_CTL_CURSO_CADASTRO", OracleDbType.RefCursor, -1, ParameterDirection.Output, null)};
            DataTable dt = OracleDataAccess.ExecuteDataTable("GEOSIGA.PKG_SIGA_CTL_CURSO_CADASTRO.SP_LIST", parametros);
            return dt;
        }
        public DataTable ComboCursos()
        {
            OracleParameter[] parametros = new OracleParameter[] {
            OracleDataAccess.CreateParameter("P_SIGA_CTL_CURSO_CADASTRO", OracleDbType.RefCursor, -1, ParameterDirection.Output, null)};
            DataTable dt = OracleDataAccess.ExecuteDataTable("GEOSIGA.PKG_SIGA_CTL_CURSO_CADASTRO.SP_COMBO_CURSOS", parametros);
            return dt;
        }
        public DataTable ComboCursosTodos()
        {
            OracleParameter[] parametros = new OracleParameter[] {
            OracleDataAccess.CreateParameter("P_SIGA_CTL_CURSO_CADASTRO", OracleDbType.RefCursor, -1, ParameterDirection.Output, null)};
            DataTable dt = OracleDataAccess.ExecuteDataTable("GEOSIGA.PKG_SIGA_CTL_CURSO_CADASTRO.SP_COMBO_CURSOS_TODOS", parametros);
            return dt;
        }
        public DataTable ListarDatasDisponivel(string pCodigo)
        {
            OracleParameter[] parametros = new OracleParameter[] {
            OracleDataAccess.CreateParameter("P_ID", OracleDbType.Int32, 10, ParameterDirection.Input, Convert.ToInt32(pCodigo))
            ,OracleDataAccess.CreateParameter("P_SIGA_CTL_CURSO_CADASTRO", OracleDbType.RefCursor, -1, ParameterDirection.Output, null)};
            DataTable dt = OracleDataAccess.ExecuteDataTable("GEOSIGA.PKG_SIGA_CTL_CURSO_CADASTRO.SP_LIST_DISP", parametros);
            return dt;
        }
        public DataTable ComboCursosDependentes(string pIdCurso)
        {
            OracleParameter[] parametros = new OracleParameter[] {
            OracleDataAccess.CreateParameter("P_ID_CURSO", OracleDbType.Int32, 10, ParameterDirection.Input, Convert.ToInt32(pIdCurso))
            ,OracleDataAccess.CreateParameter("P_SIGA_CTL_CURSO_CADASTRO", OracleDbType.RefCursor, -1, ParameterDirection.Output, null)};
            DataTable dt = OracleDataAccess.ExecuteDataTable("GEOSIGA.PKG_SIGA_CTL_CURSO_CADASTRO.SP_COMBO_CURSOS_DEPEND", parametros);
            return dt;
        }
        public string ExisteCursoDependente(string pIdCurso)
        {
            OracleParameter[] parametros = new OracleParameter[] {
            OracleDataAccess.CreateParameter("P_ID_CURSO", OracleDbType.Int32, 10, ParameterDirection.Input, Convert.ToInt32(pIdCurso))
            ,OracleDataAccess.CreateParameter("P_SIGA_CTL_CURSO_CADASTRO", OracleDbType.RefCursor, -1, ParameterDirection.Output, null)};
            DataTable dt = OracleDataAccess.ExecuteDataTable("GEOSIGA.PKG_SIGA_CTL_CURSO_CADASTRO.SP_EXISTE_CURSOS_DEPEND", parametros);
            if (dt.Rows.Count > 0)
                return dt.Rows[0]["NOM_CURSO_DEPENDENTE"].ToString();
            else
                return "";
        }
        public DataTable ListaDatasCursos(string pIdCurso)
        {
            OracleParameter[] parametros = new OracleParameter[] {
             OracleDataAccess.CreateParameter("P_ID_CURSO", OracleDbType.Int32, 10, ParameterDirection.Input, Convert.ToInt32(pIdCurso))
            ,OracleDataAccess.CreateParameter("P_SIGA_CTL_CURSO_CADASTRO", OracleDbType.RefCursor, -1, ParameterDirection.Output, null)};
            DataTable dt = OracleDataAccess.ExecuteDataTable("GEOSIGA.PKG_SIGA_CTL_CURSO_CADASTRO.SP_LISTA_CURSOS_DTA", parametros);
            return dt;
        }

        public bool ExisteCurso(string pNomeCurso, string pIdAtual)
        {
            OracleParameter[] parametros = new OracleParameter[]
            {
               OracleDataAccess.CreateParameter("P_NOM_CURSO", OracleDbType.Varchar2, 200, ParameterDirection.Input, pNomeCurso.Trim()),
               OracleDataAccess.CreateParameter("P_ID", OracleDbType.Int32, 10, ParameterDirection.Input,
                string.IsNullOrEmpty(pIdAtual) ? (object)DBNull.Value : Convert.ToInt32(pIdAtual)),
               OracleDataAccess.CreateParameter("P_SIGA_CTL_CURSO_CADASTRO", OracleDbType.RefCursor, -1, ParameterDirection.Output, null)
            };

            DataTable dt = OracleDataAccess.ExecuteDataTable("GEOSIGA.PKG_SIGA_CTL_CURSO_CADASTRO.SP_EXISTE_CURSO", parametros);

            return dt.Rows.Count > 0;
        }

    }
}