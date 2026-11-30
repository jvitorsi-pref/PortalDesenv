using System;
using System.Data;
using Oracle.ManagedDataAccess.Client;
using PortalSiga.OracleDAL;
using PortalSiga.Model.AreaRestrita.Cursos;

namespace PortalSiga.OracleDAL.AreaRestrita.Cursos
{
    public class CursosMatriculaDAL
    {
        public CursosMatriculaInfo Selecionar(string pCodigo)
        {
            OracleParameter[] parametros = new OracleParameter[] {
            OracleDataAccess.CreateParameter("P_ID", OracleDbType.Int32, 10, ParameterDirection.Input, Convert.ToInt32(pCodigo))
            ,OracleDataAccess.CreateParameter("P_SIGA_CTL_CURSO_MATRICULA", OracleDbType.RefCursor, -1, ParameterDirection.Output, null)};
            DataTable dt = OracleDataAccess.ExecuteDataTable("GEOSIGA.PKG_SIGA_CTL_CURSO_MATRICULA.SP_SELECT", parametros);

            if (dt.Rows.Count > 0)
            {
                DataRow dr = dt.Rows[0];
                return new CursosMatriculaInfo( dr["ID"].ToString()
                                              , dr["ID_USUARIO"].ToString()
                                              , dr["ID_DATAS"].ToString()
                                              , dr["ID_INSCRITO"].ToString());
            }
            else
            {
                return null;
            }
        }
        public string Existe(string pIdusuario, string pIdDatas, string pIdInscrito)
        {
            OracleParameter[] parametros = new OracleParameter[] {
            OracleDataAccess.CreateParameter("P_ID_USUARIO", OracleDbType.Int32,50, ParameterDirection.Input, Convert.ToInt32(pIdusuario))
            ,OracleDataAccess.CreateParameter("P_ID_DATAS", OracleDbType.Int32,50, ParameterDirection.Input, Convert.ToInt32(pIdDatas))
            ,OracleDataAccess.CreateParameter("P_ID_INSCRITO", OracleDbType.Int32,50, ParameterDirection.Input, Convert.ToInt32(pIdInscrito))
            ,OracleDataAccess.CreateParameter("P_SIGA_CTL_CURSO_MATRICULA", OracleDbType.RefCursor, -1, ParameterDirection.Output, null)};
            DataTable dt = OracleDataAccess.ExecuteDataTable("GEOSIGA.PKG_SIGA_CTL_CURSO_MATRICULA.SP_EXISTE", parametros);
            if (dt.Rows.Count > 0)
                return dt.Rows[0]["ID"].ToString();
            else
                return "";
            
        }
        public void Incluir(CursosMatriculaInfo Info)
        {
            OracleConnection conn = OracleDataAccess.GetOracleConnection();
            conn.Open();
            OracleTransaction trans = conn.BeginTransaction();

            try
            {
                OracleParameter[] parametros = new OracleParameter[] {
                OracleDataAccess.CreateParameter("P_ID_USUARIO", OracleDbType.Int32,50, ParameterDirection.Input, Convert.ToInt32(Info.Idusuario))
                ,OracleDataAccess.CreateParameter("P_ID_DATAS", OracleDbType.Int32,50, ParameterDirection.Input, Convert.ToInt32(Info.IdDatas))
                ,OracleDataAccess.CreateParameter("P_ID_INSCRITO", OracleDbType.Int32,50, ParameterDirection.Input, Convert.ToInt32(Info.IdInscrito))};
                OracleDataAccess.ExecuteNonQuery("GEOSIGA.PKG_SIGA_CTL_CURSO_MATRICULA.SP_INSERT", parametros, conn, trans);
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
        public void Alterar(CursosMatriculaInfo Info)
        {
            OracleConnection conn = OracleDataAccess.GetOracleConnection();
            conn.Open();
            OracleTransaction trans = conn.BeginTransaction();

            try
            {
                OracleParameter[] parametros = new OracleParameter[] {
                OracleDataAccess.CreateParameter("P_ID", OracleDbType.Int32,50, ParameterDirection.Input, Convert.ToInt32(Info.Id))
                ,OracleDataAccess.CreateParameter("P_ID_USUARIO", OracleDbType.Int32,50, ParameterDirection.Input, Convert.ToInt32(Info.Idusuario))
                ,OracleDataAccess.CreateParameter("P_ID_DATAS", OracleDbType.Int32,50, ParameterDirection.Input, Convert.ToInt32(Info.IdDatas))
                ,OracleDataAccess.CreateParameter("P_ID_INSCRITO", OracleDbType.Int32,50, ParameterDirection.Input, Convert.ToInt32(Info.IdInscrito))};
                OracleDataAccess.ExecuteNonQuery("GEOSIGA.PKG_SIGA_CTL_CURSO_MATRICULA.SP_UPDATE", parametros, conn, trans);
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
            OracleDataAccess.ExecuteNonQuery("GEOSIGA.PKG_SIGA_CTL_CURSO_MATRICULA.SP_DELETE", parametros);
        }
        public void ExcluirUsr(string pIdusuario, string pIdDatas, string pIdInscrito)
        {
            OracleParameter[] parametros = new OracleParameter[] {
            OracleDataAccess.CreateParameter("P_ID_USUARIO", OracleDbType.Int32,50, ParameterDirection.Input, Convert.ToInt32(pIdusuario))
            ,OracleDataAccess.CreateParameter("P_ID_DATAS", OracleDbType.Int32,50, ParameterDirection.Input, Convert.ToInt32(pIdDatas))
            ,OracleDataAccess.CreateParameter("P_ID_INSCRITO", OracleDbType.Int32,50, ParameterDirection.Input, Convert.ToInt32(pIdInscrito))};
            OracleDataAccess.ExecuteNonQuery("GEOSIGA.PKG_SIGA_CTL_CURSO_MATRICULA.SP_DELETE_USR", parametros);
        }
        public void ExcluirUsrMatricula(string pIdusuario, string pIdInscrito)
        {
            OracleParameter[] parametros = new OracleParameter[] {
            OracleDataAccess.CreateParameter("P_ID_USUARIO", OracleDbType.Int32,50, ParameterDirection.Input, Convert.ToInt32(pIdusuario))
            ,OracleDataAccess.CreateParameter("P_ID_INSCRITO", OracleDbType.Int32,50, ParameterDirection.Input, Convert.ToInt32(pIdInscrito))};
            OracleDataAccess.ExecuteNonQuery("GEOSIGA.PKG_SIGA_CTL_CURSO_MATRICULA.SP_DELETE_USR_MATRICULA", parametros);
        }
        public DataTable Listar()
        {
            OracleParameter[] parametros = new OracleParameter[] {
            OracleDataAccess.CreateParameter("P_SIGA_CTL_CURSO_MATRICULA", OracleDbType.RefCursor, -1, ParameterDirection.Output, null)};
            DataTable dt = OracleDataAccess.ExecuteDataTable("GEOSIGA.PKG_SIGA_CTL_CURSO_MATRICULA.SP_LIST", parametros);
            return dt;
        }
        public DataTable DatasMatriculado(string pUsuario, string pIdInscrito)
        {
            OracleParameter[] parametros = new OracleParameter[] {
            OracleDataAccess.CreateParameter("P_ID_USUARIO", OracleDbType.Varchar2,50, ParameterDirection.Input, pUsuario)
            ,OracleDataAccess.CreateParameter("P_ID_INSCRITO", OracleDbType.Int32,50, ParameterDirection.Input, Convert.ToInt32(pIdInscrito))
            ,OracleDataAccess.CreateParameter("P_SIGA_CTL_CURSO_MATRICULA", OracleDbType.RefCursor, -1, ParameterDirection.Output, null)};
            DataTable dt = OracleDataAccess.ExecuteDataTable("GEOSIGA.PKG_SIGA_CTL_CURSO_MATRICULA.SP_USR_MATRIC", parametros);
            return dt;
        }
        public int QtdDatasMatriculados(string pData)
        {
            OracleParameter[] parametros = new OracleParameter[] {
            OracleDataAccess.CreateParameter("P_ID_DATAS", OracleDbType.Int32,50, ParameterDirection.Input, Convert.ToInt32(pData))
            ,OracleDataAccess.CreateParameter("P_SIGA_CTL_CURSO_MATRICULA", OracleDbType.RefCursor, -1, ParameterDirection.Output, null)};
            DataTable dt = OracleDataAccess.ExecuteDataTable("GEOSIGA.PKG_SIGA_CTL_CURSO_MATRICULA.SP_QTD_MATRIC_DTA", parametros);
            int iQtd = Convert.ToInt32(dt.Rows[0]["QTD"]);
            return iQtd;
        }
        public DataTable ListaAlunosMatriculadosDta(string pData)
        {
            OracleParameter[] parametros = new OracleParameter[] {
            OracleDataAccess.CreateParameter("P_ID_DATAS", OracleDbType.Int32,50, ParameterDirection.Input, Convert.ToInt32(pData))
            ,OracleDataAccess.CreateParameter("P_SIGA_CTL_CURSO_MATRICULA", OracleDbType.RefCursor, -1, ParameterDirection.Output, null)};
            DataTable dt = OracleDataAccess.ExecuteDataTable("GEOSIGA.PKG_SIGA_CTL_CURSO_MATRICULA.SP_LIST_MATRIC_DTA", parametros);
            return dt;
        }
        public DataTable ListaAlunosMatriculadosDtaConfirmacao(string pData)
        {
            OracleParameter[] parametros = new OracleParameter[] {
            OracleDataAccess.CreateParameter("P_ID_DATAS", OracleDbType.Int32,50, ParameterDirection.Input, Convert.ToInt32(pData))
            ,OracleDataAccess.CreateParameter("P_SIGA_CTL_CURSO_MATRICULA", OracleDbType.RefCursor, -1, ParameterDirection.Output, null)};
            DataTable dt = OracleDataAccess.ExecuteDataTable("GEOSIGA.PKG_SIGA_CTL_CURSO_MATRICULA.SP_LIST_MATRIC_DTA_CONFIRMA", parametros);
            return dt;
        }
        public DataTable VerificaAlunoConfirmado(string pIdusuario, string pData, string pIdInscrito)
        {
            OracleParameter[] parametros = new OracleParameter[] {
            OracleDataAccess.CreateParameter("P_ID_USUARIO", OracleDbType.Int32,50, ParameterDirection.Input, Convert.ToInt32(pIdusuario))
            ,OracleDataAccess.CreateParameter("P_ID_DATAS", OracleDbType.Int32,50, ParameterDirection.Input, Convert.ToInt32(pData))
            ,OracleDataAccess.CreateParameter("P_ID_INSCRITO", OracleDbType.Int32,50, ParameterDirection.Input, Convert.ToInt32(pIdInscrito))
            ,OracleDataAccess.CreateParameter("P_SIGA_CTL_CURSO_MATRICULA", OracleDbType.RefCursor, -1, ParameterDirection.Output, null)};
            DataTable dt = OracleDataAccess.ExecuteDataTable("GEOSIGA.PKG_SIGA_CTL_CURSO_MATRICULA.SP_USR_CONFIRMADO", parametros);
            return dt;
        }
        public void ConfirmaPresenca(string pIdusuario, string pIdDatas, string pConfirma, string pIdCurso, string pIdInscrito)
        {
            OracleParameter[] parametros = new OracleParameter[] {
            OracleDataAccess.CreateParameter("P_ID_USUARIO", OracleDbType.Int32,50, ParameterDirection.Input, Convert.ToInt32(pIdusuario))
            ,OracleDataAccess.CreateParameter("P_ID_DATAS", OracleDbType.Int32,50, ParameterDirection.Input, Convert.ToInt32(pIdDatas))
            ,OracleDataAccess.CreateParameter("P_CONFIRMA", OracleDbType.Varchar2,50, ParameterDirection.Input, pConfirma)
            ,OracleDataAccess.CreateParameter("P_ID_CURSO", OracleDbType.Int32,50, ParameterDirection.Input, Convert.ToInt32(pIdCurso))
            ,OracleDataAccess.CreateParameter("P_ID_INSCRITO", OracleDbType.Int32,50, ParameterDirection.Input, Convert.ToInt32(pIdInscrito))};
            OracleDataAccess.ExecuteNonQuery("GEOSIGA.PKG_SIGA_CTL_CURSO_MATRICULA.SP_CONFIRMACAO", parametros);
        }

    }
}