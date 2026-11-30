using System;
using System.Data;
using Oracle.ManagedDataAccess.Client;

namespace PortalSiga.OracleDAL.AreaRestrita.Metadados
{
    public class ExtensaoGeograficaDAL
    {
        public DataTable ExtensaoRetanguloEnvolvente(string pId_Metadado)
        {
            OracleParameter[] parametros = new OracleParameter[] {
            OracleDataAccess.CreateParameter("P_ID_METADADO", OracleDbType.Int32, 50, ParameterDirection.Input, string.IsNullOrEmpty(pId_Metadado) ? DBNull.Value : (object)Convert.ToInt32(pId_Metadado))
            ,OracleDataAccess.CreateParameter("P_CTL_EXTENSAO_GEOGRAFICA", OracleDbType.RefCursor, -1, ParameterDirection.Output, null)};
            DataTable dt = OracleDataAccess.ExecuteDataTable("GEOSIGA.PKG_CTL_EXTENSAO_GEOGRAFICA.SP_CALCULA_RETANGULO", parametros);
            return dt;
        }
    }
}