using System.Data;
using Oracle.ManagedDataAccess.Client;
using PortalSiga.OracleDAL;

namespace PortalSiga.OracleDAL.AreaRestrita.ControleAcesso
{
    public class ObjetosDAL
    {
        public string PaginasPorUsuario(string pEmail)
        {
            // Declara a coleção de parametros da stored procedure
            OracleParameter[] parametros = new OracleParameter[] {
            OracleDataAccess.CreateParameter("P_DSC_EMAIL", OracleDbType.Varchar2,500, ParameterDirection.Input, pEmail.ToLower())
           ,OracleDataAccess.CreateParameter("P_SCA_CANAL", OracleDbType.RefCursor, -1, ParameterDirection.Output, null)};
            DataTable dtObjetos = OracleDataAccess.ExecuteDataTable("GEOSIGA.PKG_SCA_OBJETOS.SP_SELECT_GRUPO_PAGINAS", parametros);
            return dtObjetos.Rows[0][0].ToString();
        }
    }
}