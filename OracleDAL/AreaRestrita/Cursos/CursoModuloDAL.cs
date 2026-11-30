using System;
using System.Data;
using Oracle.ManagedDataAccess.Client;
using PortalSiga.OracleDAL;
using PortalSiga.Model.AreaRestrita.Cursos;

namespace PortalSiga.OracleDAL.AreaRestrita.Cursos
{
    public class CursoModuloDAL
    {
        public CursoModuloInfo Selecionar(string pCodigo)
        {
            OracleParameter[] parametros = new OracleParameter[] {
            OracleDataAccess.CreateParameter("P_ID", OracleDbType.Int32, 10, ParameterDirection.Input, Convert.ToInt32(pCodigo))
            ,OracleDataAccess.CreateParameter("P_SIGA_CTL_CURSO_MODULO", OracleDbType.RefCursor, -1, ParameterDirection.Output, null)};
            DataTable dt = OracleDataAccess.ExecuteDataTable("GEOSIGA.PKG_SIGA_CTL_CURSO_MODULO.SP_SELECT", parametros);

            if (dt.Rows.Count > 0)
            {
                DataRow dr = dt.Rows[0];
                return new CursoModuloInfo(dr["ID"].ToString()
                                          , dr["ID_CURSO"].ToString()
                                          , dr["NOM_CURSO"].ToString()
                                          , dr["DSC_CURSO"].ToString()
                                          , dr["NUM_MODULO"].ToString()
                                          , dr["NOM_MODULO"].ToString()
                                          , dr["DSC_MODULO"].ToString());
            }
            else
            {
                return null;
            }
        }
        public void Incluir(CursoModuloInfo Info)
        {
            OracleConnection conn = OracleDataAccess.GetOracleConnection();
            conn.Open();
            OracleTransaction trans = conn.BeginTransaction();

            try
            {
                OracleParameter[] parametros = new OracleParameter[] {
                OracleDataAccess.CreateParameter("P_ID_CURSO", OracleDbType.Int32,50, ParameterDirection.Input, Convert.ToInt32(Info.IdCurso))
                ,OracleDataAccess.CreateParameter("P_NUM_MODULO", OracleDbType.Varchar2,1000, ParameterDirection.Input, Info.NumModulo)
                ,OracleDataAccess.CreateParameter("P_NOM_MODULO", OracleDbType.Varchar2,1000, ParameterDirection.Input, Info.NomModulo)
                ,OracleDataAccess.CreateParameter("P_DSC_MODULO", OracleDbType.Varchar2,1000, ParameterDirection.Input, Info.DscModulo)};
                OracleDataAccess.ExecuteNonQuery("GEOSIGA.PKG_SIGA_CTL_CURSO_MODULO.SP_INSERT", parametros, conn, trans);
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
        public void Alterar(CursoModuloInfo Info)
        {
            OracleConnection conn = OracleDataAccess.GetOracleConnection();
            conn.Open();
            OracleTransaction trans = conn.BeginTransaction();

            try
            {
                OracleParameter[] parametros = new OracleParameter[] {
                OracleDataAccess.CreateParameter("P_ID", OracleDbType.Int32,50, ParameterDirection.Input, Convert.ToInt32(Info. Id))
                ,OracleDataAccess.CreateParameter("P_ID_CURSO", OracleDbType.Int32,50, ParameterDirection.Input, Convert.ToInt32(Info.IdCurso))
                ,OracleDataAccess.CreateParameter("P_NUM_MODULO", OracleDbType.Varchar2,1000, ParameterDirection.Input, Info.NumModulo)
                ,OracleDataAccess.CreateParameter("P_NOM_MODULO", OracleDbType.Varchar2,1000, ParameterDirection.Input, Info.NomModulo)
                ,OracleDataAccess.CreateParameter("P_DSC_MODULO", OracleDbType.Varchar2,1000, ParameterDirection.Input, Info.DscModulo)};
                OracleDataAccess.ExecuteNonQuery("GEOSIGA.PKG_SIGA_CTL_CURSO_MODULO.SP_UPDATE", parametros, conn, trans);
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
            OracleDataAccess.ExecuteNonQuery("GEOSIGA.PKG_SIGA_CTL_CURSO_MODULO.SP_DELETE", parametros);
        }
        public DataTable Listar()
        {
            OracleParameter[] parametros = new OracleParameter[] {
            OracleDataAccess.CreateParameter("P_SIGA_CTL_CURSO_MODULO", OracleDbType.RefCursor, -1, ParameterDirection.Output, null)};
            DataTable dt = OracleDataAccess.ExecuteDataTable("GEOSIGA.PKG_SIGA_CTL_CURSO_MODULO.SP_LIST", parametros);
            return dt;
        }
        public DataTable ListarPorCurso(string pIdCurso)
        {
            OracleParameter[] parametros = new OracleParameter[] {
            OracleDataAccess.CreateParameter("P_ID_CURSO", OracleDbType.Int32, 10, ParameterDirection.Input, Convert.ToInt32(pIdCurso))
            ,OracleDataAccess.CreateParameter("P_SIGA_CTL_CURSO_MODULO", OracleDbType.RefCursor, -1, ParameterDirection.Output, null)};
            DataTable dt = OracleDataAccess.ExecuteDataTable("GEOSIGA.PKG_SIGA_CTL_CURSO_MODULO.SP_LISTCURSO", parametros);
            return dt;
        }

    }
}