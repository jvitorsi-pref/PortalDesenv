using System;
using System.Data;
using Oracle.ManagedDataAccess.Client;
using PortalSiga.OracleDAL;

namespace PortalSiga.OracleDAL.AreaRestrita.Consultas
{
    public class ConsultaClassFiscal
    {
        public DataTable ValidaSQL(string pSetor, string pQuadra, string pLote)
        {
            OracleParameter[] parametros = new OracleParameter[] {
            OracleDataAccess.CreateParameter("P_SETOR", OracleDbType.Int32, 2, ParameterDirection.Input, Convert.ToInt32(pSetor))
            ,OracleDataAccess.CreateParameter("P_QUADRA", OracleDbType.Int32, 3, ParameterDirection.Input, Convert.ToInt32(pQuadra))
            ,OracleDataAccess.CreateParameter("P_LOTE", OracleDbType.Int32, 3, ParameterDirection.Input, Convert.ToInt32(pLote))
            ,OracleDataAccess.CreateParameter("P_CONSULTA_CLASS_FISCAL", OracleDbType.RefCursor, -1, ParameterDirection.Output, null)};

            DataTable dtListar = OracleDataAccess.ExecuteDataTable("GEOSIGA.PKG_CONSULTA_CLASS_FISCAL.SP_SELECT_SQL", parametros);
            return dtListar;
        }
        public DataTable RetornaLogradouro(string pSetor, string pQuadra, string pLote)
        {
            OracleParameter[] parametros = new OracleParameter[] {
            OracleDataAccess.CreateParameter("P_SETOR", OracleDbType.Int32, 2, ParameterDirection.Input, Convert.ToInt32(pSetor))
            ,OracleDataAccess.CreateParameter("P_QUADRA", OracleDbType.Int32, 3, ParameterDirection.Input, Convert.ToInt32(pQuadra))
            ,OracleDataAccess.CreateParameter("P_LOTE", OracleDbType.Int32, 3, ParameterDirection.Input, Convert.ToInt32(pLote))
            ,OracleDataAccess.CreateParameter("P_CONSULTA_CLASS_FISCAL", OracleDbType.RefCursor, -1, ParameterDirection.Output, null)};

            DataTable dtLogradouro = OracleDataAccess.ExecuteDataTable("GEOSIGA.PKG_CONSULTA_CLASS_FISCAL.SP_LOGRADOURO_SQL", parametros);
            return dtLogradouro;
        }
    }
}