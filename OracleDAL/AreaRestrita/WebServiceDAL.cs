using System.Data;
using Oracle.ManagedDataAccess.Client;

namespace PortalSiga.OracleDAL.AreaRestrita
{
    public class WebServiceDAL
    {
        public DataTable RetornaLatLongEndereco(int cod_log, int num_log)
        {
            OracleParameter[] parametros = new OracleParameter[] {
            OracleDataAccess.CreateParameter("P_COD_LOGRAD", OracleDbType.Int32, 20, ParameterDirection.Input, cod_log)
            ,OracleDataAccess.CreateParameter("P_NUM_PORTA", OracleDbType.Int32, 20, ParameterDirection.Input, num_log)
            ,OracleDataAccess.CreateParameter("P_WEBSERVICE", OracleDbType.RefCursor, -1, ParameterDirection.Output, null)};
            DataTable dt = OracleDataAccess.ExecuteDataTable("GEOSIGA.PKG_WEBSERVICE.SP_RETORN_LAT_LONG", parametros);
            return dt;
        }
        public DataTable RetornaLatLongCruza(int cod_log1, int cod_log2)
        {
            OracleParameter[] parametros = new OracleParameter[] {
            OracleDataAccess.CreateParameter("P_COD_LOGRAD1", OracleDbType.Int32, 20, ParameterDirection.Input, cod_log1)
            ,OracleDataAccess.CreateParameter("P_COD_LOGRAD2", OracleDbType.Int32, 20, ParameterDirection.Input, cod_log2)
            ,OracleDataAccess.CreateParameter("P_WEBSERVICE", OracleDbType.RefCursor, -1, ParameterDirection.Output, null)};
            DataTable dt = OracleDataAccess.ExecuteDataTable("GEOSIGA.PKG_WEBSERVICE.SP_RETORN_LAT_LONG_CRUZA", parametros);
            return dt;
        }
        public DataTable RetornaSQL(int cod_log, int num_log)
        {
            OracleParameter[] parametros = new OracleParameter[] {
            OracleDataAccess.CreateParameter("P_LOGRADOURO", OracleDbType.Int32, 20, ParameterDirection.Input, cod_log)
            ,OracleDataAccess.CreateParameter("P_NUMERO", OracleDbType.Int32, 20, ParameterDirection.Input, num_log)
            ,OracleDataAccess.CreateParameter("P_WEBSERVICE", OracleDbType.RefCursor, -1, ParameterDirection.Output, null)};
            DataTable dt = OracleDataAccess.ExecuteDataTable("GEOSIGA.PKG_WEBSERVICE.SP_RETORNA_SQL", parametros);
            return dt;
        }
        public DataTable RetornaDadosLotePublico(int cod_setor, int cod_quadra, int cod_lote)
        {
            OracleParameter[] parametros = new OracleParameter[] {
            OracleDataAccess.CreateParameter("P_COD_SETOR", OracleDbType.Int32, 2, ParameterDirection.Input, cod_setor)
            ,OracleDataAccess.CreateParameter("P_COD_QUADRA", OracleDbType.Int32, 3, ParameterDirection.Input, cod_quadra)
            ,OracleDataAccess.CreateParameter("P_COD_LOTE", OracleDbType.Int32, 3, ParameterDirection.Input, cod_lote)
            ,OracleDataAccess.CreateParameter("P_WEBSERVICE", OracleDbType.RefCursor, -1, ParameterDirection.Output, null)};
            DataTable dt = OracleDataAccess.ExecuteDataTable("GEOSIGA.PKG_WEBSERVICE.SP_RETORNADADOSLOTE_PUB", parametros);
            return dt;
        }
        public DataTable RetornaDadosLoteRestrito(int cod_setor, int cod_quadra, int cod_lote)
        {
            OracleParameter[] parametros = new OracleParameter[] {
            OracleDataAccess.CreateParameter("P_COD_SETOR", OracleDbType.Int32, 2, ParameterDirection.Input, cod_setor)
            ,OracleDataAccess.CreateParameter("P_COD_QUADRA", OracleDbType.Int32, 3, ParameterDirection.Input, cod_quadra)
            ,OracleDataAccess.CreateParameter("P_COD_LOTE", OracleDbType.Int32, 3, ParameterDirection.Input, cod_lote)
            ,OracleDataAccess.CreateParameter("P_WEBSERVICE", OracleDbType.RefCursor, -1, ParameterDirection.Output, null)};
            DataTable dt = OracleDataAccess.ExecuteDataTable("GEOSIGA.PKG_WEBSERVICE.SP_RETORNADADOSLOTE_RESTRITO", parametros);
            return dt;
        }
        public DataTable RetornaLatLongClassFiscal(int cod_setor, int cod_quadra, int cod_lote)
        {
            OracleParameter[] parametros = new OracleParameter[] {
            OracleDataAccess.CreateParameter("P_COD_SETOR", OracleDbType.Int32, 2, ParameterDirection.Input, cod_setor)
            ,OracleDataAccess.CreateParameter("P_COD_QUADRA", OracleDbType.Int32, 3, ParameterDirection.Input, cod_quadra)
            ,OracleDataAccess.CreateParameter("P_COD_LOTE", OracleDbType.Int32, 3, ParameterDirection.Input, cod_lote)
            ,OracleDataAccess.CreateParameter("P_WEBSERVICE", OracleDbType.RefCursor, -1, ParameterDirection.Output, null)};
            DataTable dt = OracleDataAccess.ExecuteDataTable("GEOSIGA.PKG_WEBSERVICE.SP_RETORN_LAT_LONG_CLASSFISCAL", parametros);
            return dt;
        }

        public DataTable RetornaLogradCEP(int CEP)
        {
            OracleParameter[] parametros = new OracleParameter[] {
            OracleDataAccess.CreateParameter("P_NUM_CEP", OracleDbType.Int32, 2, ParameterDirection.Input, CEP)
            ,OracleDataAccess.CreateParameter("P_WEBSERVICE", OracleDbType.RefCursor, -1, ParameterDirection.Output, null)};
            DataTable dt = OracleDataAccess.ExecuteDataTable("GEOSIGA.PKG_WEBSERVICE.SP_RETORNALOGRADCEP", parametros);
            return dt;
        }

        public DataTable RetornaCEPLograd(int Cod_Log)
        {
            OracleParameter[] parametros = new OracleParameter[] {
            OracleDataAccess.CreateParameter("P_COD_LOG", OracleDbType.Int32, 2, ParameterDirection.Input, Cod_Log)
            ,OracleDataAccess.CreateParameter("P_WEBSERVICE", OracleDbType.RefCursor, -1, ParameterDirection.Output, null)};
            DataTable dt = OracleDataAccess.ExecuteDataTable("GEOSIGA.PKG_WEBSERVICE.SP_RETORNACEPLOGRAD", parametros);
            return dt;
        }

        public DataRow RetornaIndicadoresSiga()
        {
            OracleParameter[] parametros = new OracleParameter[] {
            OracleDataAccess.CreateParameter("P_WEBSERVICE", OracleDbType.RefCursor, -1, ParameterDirection.Output, null)};
            DataTable dt = OracleDataAccess.ExecuteDataTable("GEOSIGA.PKG_WEBSERVICE.SP_TOTAL_INDICADRES", parametros);
            return dt.Rows[0];
        }

        public DataTable RetornaRankingCamadas()
        {
            OracleParameter[] parametros = new OracleParameter[] {
            OracleDataAccess.CreateParameter("P_SIGA_COUNT_CAMADAS", OracleDbType.RefCursor, -1, ParameterDirection.Output, null)};
            DataTable dt = OracleDataAccess.ExecuteDataTable("GEOSIGA.PKG_SIGA_COUNT_CAMADAS.SP_SELECT_RELATORIO", parametros);
            return dt;
        }
        
    }
}