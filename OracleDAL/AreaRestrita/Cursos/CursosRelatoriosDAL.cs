using System;
using System.Data;
using Oracle.ManagedDataAccess.Client;
using PortalSiga.OracleDAL;

namespace OracleDAL.AreaRestrita.Cursos
{
    public class CursosRelatoriosDAL
    {
        //Inscrito / 2	Matriculado / 3	Matricula Confirmada / 4	Matricula Cancelada
        public DataTable ListarCursoSecretariaInscrito(string pSecretaria)
        {
            OracleParameter[] parametros = new OracleParameter[] {
            OracleDataAccess.CreateParameter("P_NOM_SECRETARIA", OracleDbType.Varchar2,1000, ParameterDirection.Input, pSecretaria)
            ,OracleDataAccess.CreateParameter("P_SIGA_CTL_CURSO_INSCRITO", OracleDbType.RefCursor, -1, ParameterDirection.Output, null)};
            DataTable dt = OracleDataAccess.ExecuteDataTable("GEOSIGA.PKG_SIGA_CTL_CURSO_RELATORIO.SP_CURSO_SECRET_INSCRITO", parametros);
            return dt;
        }
        //6	Realizado Total / 7	Realizado Parcial
        public DataTable ListarCursoSecretariaRealizado(string pSecretaria)
        {
            OracleParameter[] parametros = new OracleParameter[] {
            OracleDataAccess.CreateParameter("P_NOM_SECRETARIA", OracleDbType.Varchar2,1000, ParameterDirection.Input, pSecretaria)
            ,OracleDataAccess.CreateParameter("P_SIGA_CTL_CURSO_INSCRITO", OracleDbType.RefCursor, -1, ParameterDirection.Output, null)};
            DataTable dt = OracleDataAccess.ExecuteDataTable("GEOSIGA.PKG_SIGA_CTL_CURSO_RELATORIO.SP_CURSO_SECRET_REALIZADO", parametros);
            return dt;
        }
        //8	Ausente/5	Cancelado
        public DataTable ListarCursoSecretariaAusente(string pSecretaria)
        {
            OracleParameter[] parametros = new OracleParameter[] {
            OracleDataAccess.CreateParameter("P_NOM_SECRETARIA", OracleDbType.Varchar2,1000, ParameterDirection.Input, pSecretaria)
            ,OracleDataAccess.CreateParameter("P_SIGA_CTL_CURSO_INSCRITO", OracleDbType.RefCursor, -1, ParameterDirection.Output, null)};
            DataTable dt = OracleDataAccess.ExecuteDataTable("GEOSIGA.PKG_SIGA_CTL_CURSO_RELATORIO.SP_CURSO_SECRET_AUSENTE", parametros);
            return dt;
        }
    }
}