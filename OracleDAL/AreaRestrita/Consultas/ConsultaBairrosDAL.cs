using System;
using System.Data;
using Oracle.ManagedDataAccess.Client;
using PortalSiga.OracleDAL;

namespace PortalSiga.OracleDAL.AreaRestrita.Consultas
{
    public class ConsultaBairrosDAL
    {
        public DataTable ComboBairros()
        {
            OracleParameter[] parametros = new OracleParameter[] {
            OracleDataAccess.CreateParameter("P_CONSULTA_BAIRROS", OracleDbType.RefCursor,-1,ParameterDirection.Output ,null)};
            return OracleDataAccess.ExecuteDataTable("GEOSIGA.PKG_CONSULTA_BAIRROS.SP_COMBO_BAIRROS", parametros);
        }
        public DataTable CarregaBairro(string pSetor, string pQuadra, string pLote)
        {
            OracleParameter[] parametros = new OracleParameter[] {
            OracleDataAccess.CreateParameter("P_COD_SETOR", OracleDbType.Varchar2, 15, ParameterDirection.Input, pSetor)
            ,OracleDataAccess.CreateParameter("P_COD_QUADRA", OracleDbType.Varchar2, 15, ParameterDirection.Input, pQuadra)
            ,OracleDataAccess.CreateParameter("P_COD_LOTE", OracleDbType.Varchar2, 15, ParameterDirection.Input, pLote)
            ,OracleDataAccess.CreateParameter("P_CONSULTA_BAIRROS", OracleDbType.RefCursor,-1,ParameterDirection.Output ,null)};
            return OracleDataAccess.ExecuteDataTable("GEOSIGA.PKG_CONSULTA_BAIRROS.SP_LISTA_BAIRRO_CF", parametros);
        }
        public DataTable CarregaBairroCruza(string pCodLog1, string pCodLog2)
        {
            OracleParameter[] parametros = new OracleParameter[] {
            OracleDataAccess.CreateParameter("P_COD_LOG1", OracleDbType.Int32, 100, ParameterDirection.Input, Convert.ToInt32(pCodLog1))
            ,OracleDataAccess.CreateParameter("P_COD_LOG2", OracleDbType.Int32, 100, ParameterDirection.Input, Convert.ToInt32(pCodLog2))
            ,OracleDataAccess.CreateParameter("P_CONSULTA_BAIRROS", OracleDbType.RefCursor,-1,ParameterDirection.Output ,null)};
            return OracleDataAccess.ExecuteDataTable("GEOSIGA.PKG_CONSULTA_BAIRROS.SP_LISTA_BAIRRO_CRUZA", parametros);
        }
        public DataTable ComboBairrosRua(string pCodigo)
        {
            OracleParameter[] parametros = new OracleParameter[] {
            OracleDataAccess.CreateParameter("P_COD_LOGRADOURO", OracleDbType.Int32, 100, ParameterDirection.Input, Convert.ToInt32(pCodigo))
           ,OracleDataAccess.CreateParameter("P_CONSULTA_BAIRROS", OracleDbType.RefCursor,-1,ParameterDirection.Output ,null)};
            return OracleDataAccess.ExecuteDataTable("GEOSIGA.PKG_CONSULTA_BAIRROS.SP_BAIRROS_LOGRAD", parametros);
        }
        public DataTable DadosBairro(string pCodigo)
        {
            OracleParameter[] parametros = new OracleParameter[] {
            OracleDataAccess.CreateParameter("P_COD_BAIRRO", OracleDbType.Int32, 100, ParameterDirection.Input, Convert.ToInt32(pCodigo))
           ,OracleDataAccess.CreateParameter("P_CONSULTA_BAIRROS", OracleDbType.RefCursor,-1,ParameterDirection.Output ,null)};
            return OracleDataAccess.ExecuteDataTable("GEOSIGA.PKG_CONSULTA_BAIRROS.SP_DADOS_BAIRRO", parametros);
        }
    }
}