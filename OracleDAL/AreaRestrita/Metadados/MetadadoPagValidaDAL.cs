using System;
using System.Data;
using Oracle.ManagedDataAccess.Client;
using PortalSiga.OracleDAL;

namespace PortalSiga.OracleDAL.AreaRestrita.Metadados
{
    public class MetadadoPagValidaDAL
    {
        public DataTable SelecionaNomePagina(string pCodMetadado)
        {
            OracleParameter[] parametros = new OracleParameter[] {
            OracleDataAccess.CreateParameter("P_ID", OracleDbType.Int32, 50, ParameterDirection.Input, Convert.ToInt32(pCodMetadado))
            ,OracleDataAccess.CreateParameter("P_CTL_METADADO_PAGINA_VALIDA", OracleDbType.RefCursor, -1, ParameterDirection.Output, null)};
            DataTable dt = OracleDataAccess.ExecuteDataTable("GEOSIGA.PKG_CTL_METADADO_PAGINA_VALIDA.SP_SELECT", parametros);
            return dt;
        }
        public void ConfirmaAcessoPagValida(int pId, int pIdMeta)
        {
            OracleParameter[] parametros = new OracleParameter[] {
            OracleDataAccess.CreateParameter("P_ID", OracleDbType.Int32, 50, ParameterDirection.Input, pId)
            ,OracleDataAccess.CreateParameter("P_ID_METADADO", OracleDbType.Int32, 50, ParameterDirection.Input, pIdMeta)};
            OracleDataAccess.ExecuteNonQuery("GEOSIGA.PKG_CTL_METADADO_PAGINA_VALIDA.SP_IND_ACESSO", parametros);
        }
    }
}