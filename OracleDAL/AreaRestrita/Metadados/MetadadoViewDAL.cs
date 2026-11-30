using System.Data;
using Oracle.ManagedDataAccess.Client;
using PortalSiga.OracleDAL;

namespace PortalSiga.OracleDAL.AreaRestrita.Metadados
{
    public class MetadadoViewDAL
    {
        public DataTable ComboMetaViews()
        {
            OracleParameter[] parametros = new OracleParameter[] {
            OracleDataAccess.CreateParameter("P_CTL_METADADO", OracleDbType.RefCursor, -1, ParameterDirection.Output, null)};
            DataTable dt = OracleDataAccess.ExecuteDataTable("GEOSIGA.PKG_CTL_METADADO_VIEW.SP_COMBO_VIEW", parametros);
            return dt;
        }
        public DataTable ComboMetaTabelas()
        {
            /*PRECISA VERIFICAR ESTE SELECT - TEM ALGO ERRADO*/
            OracleParameter[] parametros = new OracleParameter[] {
            OracleDataAccess.CreateParameter("P_CTL_METADADO", OracleDbType.RefCursor, -1, ParameterDirection.Output, null)};
            DataTable dt = OracleDataAccess.ExecuteDataTable("GEOSIGA.PKG_CTL_METADADO_VIEW.SP_COMBO_TABELA", parametros);
            return dt;
        }

    }
}