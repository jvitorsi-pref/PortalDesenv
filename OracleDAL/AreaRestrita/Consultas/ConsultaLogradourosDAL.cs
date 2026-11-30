using System.Data;
using Oracle.ManagedDataAccess.Client;
using PortalSiga.OracleDAL;

namespace PortalSiga.OracleDAL.AreaRestrita.Consultas
{
    public class ConsultaLogradourosDAL
    {
        /*Retorna Logradouros para campo de Auto Complete*/
        public DataTable AutoCompleteLogradouros(string pNome)
        {
            OracleParameter[] parametros = new OracleParameter[] {
            OracleDataAccess.CreateParameter("P_NOME", OracleDbType.Varchar2, 100, ParameterDirection.Input, pNome)
            ,OracleDataAccess.CreateParameter("P_CONSULTA_LOGRADOURO", OracleDbType.RefCursor,-1,ParameterDirection.Output ,null)};
            return OracleDataAccess.ExecuteDataTable("GEOSIGA.PKG_CONSULTA_LOGRADOURO.SP_LIST_LOGRAD_AUTO_COMPLETE", parametros);
        }
        /*Retorna listagem de Numeração - Complemento - Class Fiscal*/
        public DataTable ListaNumComplem(string pCodigo)
        {
            OracleParameter[] parametros = new OracleParameter[] {
            OracleDataAccess.CreateParameter("P_COD_LOGRADOURO", OracleDbType.Varchar2, 15, ParameterDirection.Input, pCodigo)
            ,OracleDataAccess.CreateParameter("P_CONSULTA_LOGRADOURO", OracleDbType.RefCursor,-1,ParameterDirection.Output ,null)};

            DataTable dtDocumento = OracleDataAccess.ExecuteDataTable("GEOSIGA.PKG_CONSULTA_LOGRADOURO.SP_LISTA_NUMCOMPLEM", parametros);
            return dtDocumento;
        }
        public DataTable CompleteNomLogradouros(string pNome, string pNumero)
        {
            OracleParameter[] parametros = new OracleParameter[] {
            OracleDataAccess.CreateParameter("P_LOGRADOURO", OracleDbType.Varchar2, 100, ParameterDirection.Input, pNome),
            OracleDataAccess.CreateParameter("P_NUMERO", OracleDbType.Varchar2, 15, ParameterDirection.Input, pNumero)
            ,OracleDataAccess.CreateParameter("P_CONSULTA_LOGRADOURO", OracleDbType.RefCursor,-1,ParameterDirection.Output ,null)};
            return OracleDataAccess.ExecuteDataTable("GEOSIGA.PKG_CONSULTA_LOGRADOURO.SP_SEL_ENDERECO", parametros);
        }
        public DataTable NomLogradouroCompleto(string pCodLog)
        {
            OracleParameter[] parametros = new OracleParameter[] {
            OracleDataAccess.CreateParameter("P_COD_LOGRADOURO", OracleDbType.Varchar2, 100, ParameterDirection.Input, pCodLog)
            ,OracleDataAccess.CreateParameter("P_CONSULTA_LOGRADOURO", OracleDbType.RefCursor,-1,ParameterDirection.Output ,null)};
            return OracleDataAccess.ExecuteDataTable("GEOSIGA.PKG_CONSULTA_LOGRADOURO.SP_SEL_ENDERECO_COMPLETO", parametros);
        }

    }
}