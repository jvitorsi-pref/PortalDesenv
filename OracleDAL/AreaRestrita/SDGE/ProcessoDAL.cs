using Oracle.ManagedDataAccess.Client;
using System;
using System.Data;

namespace PortalSiga.OracleDAL.AreaRestrita.SDGE
{
    public class ProcessoDAL
    {
        public DataTable Insert_Consulta(string pUsuario, string pNumProc, string pAnoProc, string pSetor, string pQuadra, string pLote, string pArquivo, string pSituacao, string pObservacao)
        {
            OracleParameter[] parametros = new OracleParameter[] {
            OracleDataAccess.CreateParameter("P_NUM_PROC", OracleDbType.Varchar2, 100, ParameterDirection.Input, pNumProc)
            ,OracleDataAccess.CreateParameter("P_ANO_PROC", OracleDbType.Varchar2, 100, ParameterDirection.Input, pAnoProc)
            ,OracleDataAccess.CreateParameter("P_SETOR", OracleDbType.Int32, 3, ParameterDirection.Input, Convert.ToInt32(pSetor))
            ,OracleDataAccess.CreateParameter("P_QUADRA", OracleDbType.Int32, 2, ParameterDirection.Input, Convert.ToInt32(pQuadra))
            ,OracleDataAccess.CreateParameter("P_LOTE", OracleDbType.Int32, 3, ParameterDirection.Input, Convert.ToInt32(pLote))
            ,OracleDataAccess.CreateParameter("P_ARQUIVO", OracleDbType.Varchar2, 1000, ParameterDirection.Input, pArquivo)
            ,OracleDataAccess.CreateParameter("P_SITUACAO", OracleDbType.Varchar2, 100, ParameterDirection.Input, pSituacao)
            ,OracleDataAccess.CreateParameter("P_USUARIO", OracleDbType.Varchar2, 100, ParameterDirection.Input, pUsuario)
            ,OracleDataAccess.CreateParameter("P_OBSERVACAO", OracleDbType.Varchar2, 1000, ParameterDirection.Input, pObservacao)
            ,OracleDataAccess.CreateParameter("P_VRE_DEFERE", OracleDbType.RefCursor, -1, ParameterDirection.Output, null)};

            DataTable dtListar = OracleDataAccess.ExecuteDataTable("GEOSIGA.PKG_VRE_DEFERE.SP_INSERT", parametros);
            return dtListar;
        }
        public void Update_Consulta(string pSequencia, string pObservacao, string pSituacao)
        {
            OracleParameter[] parametros = new OracleParameter[] {
            OracleDataAccess.CreateParameter("P_SEQUENCIA", OracleDbType.Varchar2, 100, ParameterDirection.Input, pSequencia)
            ,OracleDataAccess.CreateParameter("P_OBSERVACAO", OracleDbType.Varchar2, 1000, ParameterDirection.Input, pObservacao)
            ,OracleDataAccess.CreateParameter("P_SITUACAO", OracleDbType.Varchar2, 100, ParameterDirection.Input, pSituacao)};

            OracleDataAccess.ExecuteNonQuery("GEOSIGA.PKG_VRE_DEFERE.SP_UPDATE", parametros);
        }
        public DataTable ValidaSQL(string pSetor, string pQuadra, string pLote)
        {
            OracleParameter[] parametros = new OracleParameter[] {
            OracleDataAccess.CreateParameter("P_SETOR", OracleDbType.Int32, 2, ParameterDirection.Input, Convert.ToInt32(pSetor))
            ,OracleDataAccess.CreateParameter("P_QUADRA", OracleDbType.Int32, 3, ParameterDirection.Input, Convert.ToInt32(pQuadra))
            ,OracleDataAccess.CreateParameter("P_LOTE", OracleDbType.Int32, 3, ParameterDirection.Input, Convert.ToInt32(pLote))
            ,OracleDataAccess.CreateParameter("P_VRE_DEFERE", OracleDbType.RefCursor, -1, ParameterDirection.Output, null)};

            DataTable dtListar = OracleDataAccess.ExecuteDataTable("GEOSIGA.PKG_VRE_DEFERE.SP_SELECT_SQL", parametros);
            return dtListar;
        }
        public DataTable ListarConsultas(string pSetor, string pQuadra, string pLote)
        {
            OracleParameter[] parametros = new OracleParameter[] {
            OracleDataAccess.CreateParameter("P_SETOR", OracleDbType.Int32, 2, ParameterDirection.Input, Convert.ToInt32(pSetor))
            ,OracleDataAccess.CreateParameter("P_QUADRA", OracleDbType.Int32, 3, ParameterDirection.Input, Convert.ToInt32(pQuadra))
            ,OracleDataAccess.CreateParameter("P_LOTE", OracleDbType.Int32, 3, ParameterDirection.Input, Convert.ToInt32(pLote))
            ,OracleDataAccess.CreateParameter("P_VRE_DEFERE", OracleDbType.RefCursor, -1, ParameterDirection.Output, null)};

            DataTable dtListar = OracleDataAccess.ExecuteDataTable("GEOSIGA.PKG_VRE_DEFERE.SP_SELECT_CONSULTAS", parametros);
            return dtListar;
        }
        public DataTable ListarEducacao(string pSetor, string pQuadra, string pLote)
        {
            OracleParameter[] parametros = new OracleParameter[] {
            OracleDataAccess.CreateParameter("P_SETOR", OracleDbType.Int32, 2, ParameterDirection.Input, Convert.ToInt32(pSetor))
            ,OracleDataAccess.CreateParameter("P_QUADRA", OracleDbType.Int32, 3, ParameterDirection.Input, Convert.ToInt32(pQuadra))
            ,OracleDataAccess.CreateParameter("P_LOTE", OracleDbType.Int32, 3, ParameterDirection.Input, Convert.ToInt32(pLote))
            ,OracleDataAccess.CreateParameter("P_VRE_DEFERE", OracleDbType.RefCursor, -1, ParameterDirection.Output, null)};

            DataTable dtListar = OracleDataAccess.ExecuteDataTable("GEOSIGA.PKG_VRE_DEFERE.SP_SELECT_EDUCACAO", parametros);
            return dtListar;
        }
        public DataTable ListarSaude(string pSetor, string pQuadra, string pLote)
        {
            OracleParameter[] parametros = new OracleParameter[] {
            OracleDataAccess.CreateParameter("P_SETOR", OracleDbType.Int32, 2, ParameterDirection.Input, Convert.ToInt32(pSetor))
            ,OracleDataAccess.CreateParameter("P_QUADRA", OracleDbType.Int32, 3, ParameterDirection.Input, Convert.ToInt32(pQuadra))
            ,OracleDataAccess.CreateParameter("P_LOTE", OracleDbType.Int32, 3, ParameterDirection.Input, Convert.ToInt32(pLote))
            ,OracleDataAccess.CreateParameter("P_VRE_DEFERE", OracleDbType.RefCursor, -1, ParameterDirection.Output, null)};

            DataTable dtListar = OracleDataAccess.ExecuteDataTable("GEOSIGA.PKG_VRE_DEFERE.SP_SELECT_SAUDE", parametros);
            return dtListar;
        }
        public DataTable ListaArquivo(string pSeq)
        {
            OracleParameter[] parametros = new OracleParameter[] {
            OracleDataAccess.CreateParameter("P_ID", OracleDbType.Varchar2, 100, ParameterDirection.Input, pSeq)
            ,OracleDataAccess.CreateParameter("P_VRE_DEFERE", OracleDbType.RefCursor, -1, ParameterDirection.Output, null)};

            DataTable dtListar = OracleDataAccess.ExecuteDataTable("GEOSIGA.PKG_VRE_DEFERE.SP_SELECT_SEQ_CONSULTA", parametros);
            return dtListar;
        }
        public DataTable ListarEducacaoMetros(string pSetor, string pQuadra, string pLote, string pMetros)
        {
            OracleParameter[] parametros = new OracleParameter[] {
            OracleDataAccess.CreateParameter("P_SETOR", OracleDbType.Int32, 2, ParameterDirection.Input, Convert.ToInt32(pSetor))
            ,OracleDataAccess.CreateParameter("P_QUADRA", OracleDbType.Int32, 3, ParameterDirection.Input, Convert.ToInt32(pQuadra))
            ,OracleDataAccess.CreateParameter("P_LOTE", OracleDbType.Int32, 3, ParameterDirection.Input, Convert.ToInt32(pLote))
            ,OracleDataAccess.CreateParameter("P_METROS", OracleDbType.Int32, 10, ParameterDirection.Input, Convert.ToInt32(pMetros))
            ,OracleDataAccess.CreateParameter("P_VRE_DEFERE", OracleDbType.RefCursor, -1, ParameterDirection.Output, null)};

            DataTable dtListar = OracleDataAccess.ExecuteDataTable("GEOSIGA.PKG_VRE_DEFERE.SP_SELECT_EDUCACAO_M", parametros);
            return dtListar;
        }
        public DataTable ListarSaudeMetros(string pSetor, string pQuadra, string pLote, string pMetros)
        {
            OracleParameter[] parametros = new OracleParameter[] {
            OracleDataAccess.CreateParameter("P_SETOR", OracleDbType.Int32, 2, ParameterDirection.Input, Convert.ToInt32(pSetor))
            ,OracleDataAccess.CreateParameter("P_QUADRA", OracleDbType.Int32, 3, ParameterDirection.Input, Convert.ToInt32(pQuadra))
            ,OracleDataAccess.CreateParameter("P_LOTE", OracleDbType.Int32, 3, ParameterDirection.Input, Convert.ToInt32(pLote))
            ,OracleDataAccess.CreateParameter("P_METROS", OracleDbType.Int32, 10, ParameterDirection.Input, Convert.ToInt32(pMetros))
            ,OracleDataAccess.CreateParameter("P_VRE_DEFERE", OracleDbType.RefCursor, -1, ParameterDirection.Output, null)};

            DataTable dtListar = OracleDataAccess.ExecuteDataTable("GEOSIGA.PKG_VRE_DEFERE.SP_SELECT_SAUDE_M", parametros);
            return dtListar;
        }
    }
}