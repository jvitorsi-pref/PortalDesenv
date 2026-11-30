using System;
using System.Data;
using Oracle.ManagedDataAccess.Client;
using PortalSiga.Model.AreaRestrita.Cursos;

namespace PortalSiga.OracleDAL.AreaRestrita.Cursos
{
    public class CursoAlunoDAL
    {
        public CursoAlunoInfo Selecionar(string pCodigo)
        {
            OracleParameter[] parametros = new OracleParameter[] {
            OracleDataAccess.CreateParameter("P_ID", OracleDbType.Int32, 10, ParameterDirection.Input, Convert.ToInt32(pCodigo))
            ,OracleDataAccess.CreateParameter("P_SIGA_CTL_CURSO_USUARIO", OracleDbType.RefCursor, -1, ParameterDirection.Output, null)};
            DataTable dt = OracleDataAccess.ExecuteDataTable("GEOSIGA.PKG_SIGA_CTL_CURSO_USUARIO.SP_SELECT", parametros);

            if (dt.Rows.Count > 0)
            {
                DataRow dr = dt.Rows[0];
                return new CursoAlunoInfo(dr["ID"].ToString()
                                          , dr["DSC_NOME"].ToString()
                                          , dr["NOM_SECRETARIA"].ToString()
                                          , dr["NOM_AREA"].ToString()
                                          , dr["DSC_EMAIL"].ToString()
                                          , dr["DSC_TELEFONE"].ToString());
            }
            else
            {
                return null;
            }
        }
        public DataTable Incluir(CursoAlunoInfo Info)
        {
            OracleParameter[] parametros = new OracleParameter[] {
            OracleDataAccess.CreateParameter("P_DSC_NOME", OracleDbType.Varchar2,1000, ParameterDirection.Input, Info.Nome)
            ,OracleDataAccess.CreateParameter("P_NOM_SECRETARIA", OracleDbType.Varchar2,1000, ParameterDirection.Input, Info.Secretaria)
            ,OracleDataAccess.CreateParameter("P_NOM_AREA", OracleDbType.Varchar2,1000, ParameterDirection.Input, Info.Area)
            ,OracleDataAccess.CreateParameter("P_DSC_EMAIL", OracleDbType.Varchar2,1000, ParameterDirection.Input, Info.Email)
            ,OracleDataAccess.CreateParameter("P_DSC_TELEFONE", OracleDbType.Varchar2,100, ParameterDirection.Input, Info.Telefone)
            ,OracleDataAccess.CreateParameter("P_SIGA_CTL_CURSO_USUARIO", OracleDbType.RefCursor, -1, ParameterDirection.Output, null)};
            DataTable dt = OracleDataAccess.ExecuteDataTable("GEOSIGA.PKG_SIGA_CTL_CURSO_USUARIO.SP_INSERT", parametros);
            return dt;
        }
        public void Alterar(CursoAlunoInfo Info)
        {
            OracleConnection conn = OracleDataAccess.GetOracleConnection();
            conn.Open();
            OracleTransaction trans = conn.BeginTransaction();

            try
            {
                OracleParameter[] parametros = new OracleParameter[] {
                OracleDataAccess.CreateParameter("P_ID", OracleDbType.Int32,50, ParameterDirection.Input, Convert.ToInt32(Info. Id))
                ,OracleDataAccess.CreateParameter("P_DSC_NOME", OracleDbType.Varchar2,1000, ParameterDirection.Input, Info.Nome)
                ,OracleDataAccess.CreateParameter("P_NOM_SECRETARIA", OracleDbType.Varchar2,1000, ParameterDirection.Input, Info.Secretaria)
                ,OracleDataAccess.CreateParameter("P_NOM_AREA", OracleDbType.Varchar2,1000, ParameterDirection.Input, Info.Area)
                ,OracleDataAccess.CreateParameter("P_DSC_EMAIL", OracleDbType.Varchar2,1000, ParameterDirection.Input, Info.Email)
                ,OracleDataAccess.CreateParameter("P_DSC_TELEFONE", OracleDbType.Varchar2,100, ParameterDirection.Input, Info.Telefone)};
                OracleDataAccess.ExecuteNonQuery("GEOSIGA.PKG_SIGA_CTL_CURSO_USUARIO.SP_UPDATE", parametros, conn, trans);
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
            OracleDataAccess.ExecuteNonQuery("GEOSIGA.PKG_SIGA_CTL_CURSO_USUARIO.SP_DELETE", parametros);
        }
        public DataTable Listar()
        {
            OracleParameter[] parametros = new OracleParameter[] {
            OracleDataAccess.CreateParameter("P_SIGA_CTL_CURSO_USUARIO", OracleDbType.RefCursor, -1, ParameterDirection.Output, null)};
            DataTable dt = OracleDataAccess.ExecuteDataTable("GEOSIGA.PKG_SIGA_CTL_CURSO_USUARIO.SP_LIST", parametros);
            return dt;
        }
        public DataTable ComboSecretaria()
        {
            OracleParameter[] parametros = new OracleParameter[] {
            OracleDataAccess.CreateParameter("P_SIGA_CTL_CURSO_USUARIO", OracleDbType.RefCursor, -1, ParameterDirection.Output, null)};
            DataTable dt = OracleDataAccess.ExecuteDataTable("GEOSIGA.PKG_SIGA_CTL_CURSO_USUARIO.SP_COMBO_SECRETARIA", parametros);
            return dt;
        }
        public DataTable ExisteUsuario(string pEmail)
        {
            OracleParameter[] parametros = new OracleParameter[] {
            OracleDataAccess.CreateParameter("P_DSC_EMAIL", OracleDbType.Varchar2,1000, ParameterDirection.Input, pEmail)
            ,OracleDataAccess.CreateParameter("P_SIGA_CTL_CURSO_USUARIO", OracleDbType.RefCursor, -1, ParameterDirection.Output, null)};
            DataTable dt = OracleDataAccess.ExecuteDataTable("GEOSIGA.PKG_SIGA_CTL_CURSO_USUARIO.SP_EXISTE_USR", parametros);
            return dt;
        }

    }
}