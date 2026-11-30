using System;
using System.Data;
using Oracle.ManagedDataAccess.Client;
using PortalSiga.OracleDAL;

namespace PortalSiga.OracleDAL.AreaRestrita.Consultas
{
    public class ConsultaEducacao
    {
        public DataTable ListarEducacaoMetros(string pSetor, string pQuadra, string pLote, string pMetros)
        {
            OracleParameter[] parametros = new OracleParameter[] {
            OracleDataAccess.CreateParameter("P_SETOR", OracleDbType.Int32, 2, ParameterDirection.Input, Convert.ToInt32(pSetor))
            ,OracleDataAccess.CreateParameter("P_QUADRA", OracleDbType.Int32, 3, ParameterDirection.Input, Convert.ToInt32(pQuadra))
            ,OracleDataAccess.CreateParameter("P_LOTE", OracleDbType.Int32, 3, ParameterDirection.Input, Convert.ToInt32(pLote))
            ,OracleDataAccess.CreateParameter("P_METROS", OracleDbType.Int32, 10, ParameterDirection.Input, Convert.ToInt32(pMetros))
            ,OracleDataAccess.CreateParameter("P_CONSULTA_EDUCACAO", OracleDbType.RefCursor, -1, ParameterDirection.Output, null)};

            DataTable dtListar = OracleDataAccess.ExecuteDataTable("GEOSIGA.PKG_CONSULTA_EDUCACAO.SP_SELECT_EDUCACAO_M", parametros);
            return dtListar;
        }
    }
}