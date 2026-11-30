using System.Data;
using Oracle.ManagedDataAccess.Client;

namespace PortalSiga.OracleDAL.AreaRestrita
{
    public class WebServiceFichaLoteDAL
    {
        public DataTable RetornaDadosLotePublico(int cod_setor, int cod_quadra, int cod_lote)
        {
            OracleParameter[] parametros = new OracleParameter[] {
            OracleDataAccess.CreateParameter("P_COD_SETOR", OracleDbType.Int32, 2, ParameterDirection.Input, cod_setor)
            ,OracleDataAccess.CreateParameter("P_COD_QUADRA", OracleDbType.Int32, 3, ParameterDirection.Input, cod_quadra)
            ,OracleDataAccess.CreateParameter("P_COD_LOTE", OracleDbType.Int32, 3, ParameterDirection.Input, cod_lote)
            ,OracleDataAccess.CreateParameter("P_WEBSERVICE", OracleDbType.RefCursor, -1, ParameterDirection.Output, null)};
            DataTable dt = OracleDataAccess.ExecuteDataTable("GEOSIGA.PKG_WEBSERVICE_FICHA_LOTE.SP_RETORNADADOSLOTE_PUB_2004", parametros);
            return dt;
        }
        public DataTable RetornaDadosLoteRestrito(int cod_setor, int cod_quadra, int cod_lote)
        {
            OracleParameter[] parametros = new OracleParameter[] {
            OracleDataAccess.CreateParameter("P_COD_SETOR", OracleDbType.Int32, 2, ParameterDirection.Input, cod_setor)
            ,OracleDataAccess.CreateParameter("P_COD_QUADRA", OracleDbType.Int32, 3, ParameterDirection.Input, cod_quadra)
            ,OracleDataAccess.CreateParameter("P_COD_LOTE", OracleDbType.Int32, 3, ParameterDirection.Input, cod_lote)
            ,OracleDataAccess.CreateParameter("P_WEBSERVICE", OracleDbType.RefCursor, -1, ParameterDirection.Output, null)};
            DataTable dt = OracleDataAccess.ExecuteDataTable("GEOSIGA.PKG_WEBSERVICE_FICHA_LOTE.SP_RETORNADADOSLOTE_RESTR_2004", parametros);
            return dt;
        }
        public DataTable RetornaDadosLotePublico2026(int cod_setor, int cod_quadra, int cod_lote)
        {
            OracleParameter[] parametros = new OracleParameter[] {
            OracleDataAccess.CreateParameter("P_COD_SETOR", OracleDbType.Int32, 2, ParameterDirection.Input, cod_setor)
            ,OracleDataAccess.CreateParameter("P_COD_QUADRA", OracleDbType.Int32, 3, ParameterDirection.Input, cod_quadra)
            ,OracleDataAccess.CreateParameter("P_COD_LOTE", OracleDbType.Int32, 3, ParameterDirection.Input, cod_lote)
            ,OracleDataAccess.CreateParameter("P_WEBSERVICE", OracleDbType.RefCursor, -1, ParameterDirection.Output, null)};
            DataTable dt = OracleDataAccess.ExecuteDataTable("GEOSIGA.PKG_WEBSERVICE_FICHA_LOTE.SP_RETORNADADOSLOTE_PUB_2026", parametros);
            return dt;
        }
        public DataTable RetornaDadosLoteRestrito2026(int cod_setor, int cod_quadra, int cod_lote)
        {
            OracleParameter[] parametros = new OracleParameter[] {
            OracleDataAccess.CreateParameter("P_COD_SETOR", OracleDbType.Int32, 2, ParameterDirection.Input, cod_setor)
            ,OracleDataAccess.CreateParameter("P_COD_QUADRA", OracleDbType.Int32, 3, ParameterDirection.Input, cod_quadra)
            ,OracleDataAccess.CreateParameter("P_COD_LOTE", OracleDbType.Int32, 3, ParameterDirection.Input, cod_lote)
            ,OracleDataAccess.CreateParameter("P_WEBSERVICE", OracleDbType.RefCursor, -1, ParameterDirection.Output, null)};
            DataTable dt = OracleDataAccess.ExecuteDataTable("GEOSIGA.PKG_WEBSERVICE_FICHA_LOTE.SP_RETORNADADOSLOTE_RESTR_2026", parametros);
            return dt;
        }
    }
}