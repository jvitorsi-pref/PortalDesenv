using System;
using PortalSiga.Model.AreaRestrita.Educacao;
using Oracle.ManagedDataAccess.Client;
using System.Data;

namespace PortalSiga.OracleDAL.AreaRestrita.Educacao
{
    public class EduRelatoriosDAL
    {

        public DataTable Relatorio(string pNome, string pTipo)
        {
            OracleParameter[] parametros = new OracleParameter[] {
                OracleDataAccess.CreateParameter("P_NOME", OracleDbType.Varchar2, 254, ParameterDirection.Input, string.IsNullOrEmpty(pNome) ? (object)DBNull.Value : pNome),
                OracleDataAccess.CreateParameter("P_TIPO", OracleDbType.Int32, 500, ParameterDirection.Input,string.IsNullOrEmpty(pTipo) ? (object)DBNull.Value : Convert.ToInt32(pTipo)),
                OracleDataAccess.CreateParameter("P_EDU_EQUIPAMENTO", OracleDbType.RefCursor, -1, ParameterDirection.Output, null)
            };
            DataTable dtResultado = OracleDataAccess.ExecuteDataTable("GEOSIGA.PKG_EDU_RELATORIO.SP_RELATORIO", parametros);
            return dtResultado;
        }
        public DataTable Listar()
        {
            OracleParameter[] parametros = new OracleParameter[] {
            OracleDataAccess.CreateParameter("P_EDU_EQUIPAMENTO", OracleDbType.RefCursor, -1, ParameterDirection.Output, null)};
            DataTable dt = OracleDataAccess.ExecuteDataTable("GEOSIGA.PKG_EDU_EQUIPAMENTO.SP_LIST", parametros);
            return dt;
        }
    }
}