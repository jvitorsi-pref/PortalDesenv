using Oracle.ManagedDataAccess.Client;
using PortalSiga.OracleDAL;
using System;
using System.Data;

namespace PortalSiga.OracleDAL.AreaRestrita.CadastroFiscal
{
    public class LoteDAL
    {
        public DataTable ListarNaoDesenhado()
        {
            // Declara a coleção de parametros da stored procedure
            OracleParameter[] parametros = new OracleParameter[] {
            OracleDataAccess.CreateParameter("P_LOTE", OracleDbType.RefCursor, -1, ParameterDirection.Output, null)};

            DataTable dtListar = OracleDataAccess.ExecuteDataTable("GEOSIGA.PKG_LOTE.SP_LISTA_NAO_DESENHADO", parametros);
            return dtListar;
        }
        public DataTable ListarLoteDestino(string pSetor, string pQuadra, string pLote)
        {
            OracleParameter[] parametros = new OracleParameter[] {
            OracleDataAccess.CreateParameter("P_COD_SETOR_ORIGEM", OracleDbType.Int32, 2, ParameterDirection.Input, Convert.ToInt32(pSetor))
            ,OracleDataAccess.CreateParameter("P_COD_QUADRA_ORIGEM", OracleDbType.Int32, 3, ParameterDirection.Input, Convert.ToInt32(pQuadra))
            ,OracleDataAccess.CreateParameter("P_COD_LOTE_ORIGEM", OracleDbType.Int32, 3, ParameterDirection.Input, Convert.ToInt32(pLote))
            ,OracleDataAccess.CreateParameter("P_LOTE", OracleDbType.RefCursor, -1, ParameterDirection.Output, null)};

            DataTable dtListar = OracleDataAccess.ExecuteDataTable("GEOSIGA.PKG_LOTE.SP_LISTA_LOTE_DESTINO", parametros);
            return dtListar;
        }
        public DataTable ExisteLoteOrig(string pSetor, string pQuadra, string pLote)
        {
            OracleParameter[] parametros = new OracleParameter[] {
            OracleDataAccess.CreateParameter("P_COD_SETOR_ORIGEM", OracleDbType.Int32, 2, ParameterDirection.Input, Convert.ToInt32(pSetor))
            ,OracleDataAccess.CreateParameter("P_COD_QUADRA_ORIGEM", OracleDbType.Int32, 3, ParameterDirection.Input, Convert.ToInt32(pQuadra))
            ,OracleDataAccess.CreateParameter("P_COD_LOTE_ORIGEM", OracleDbType.Int32, 3, ParameterDirection.Input, Convert.ToInt32(pLote))
            ,OracleDataAccess.CreateParameter("P_LOTE", OracleDbType.RefCursor, -1, ParameterDirection.Output, null)};

            DataTable dtListar = OracleDataAccess.ExecuteDataTable("GEOSIGA.PKG_LOTE.SP_EXISTE_LOTE_ORIG", parametros);
            return dtListar;
        }
        public void GerarLoteDestino(int pSetorD, int pQuadraD, int pLoteD, int pSetorO, int pQuadraO, int pLoteO)
        {
            OracleParameter[] parametros = new OracleParameter[] {
            OracleDataAccess.CreateParameter("P_COD_SETOR_DEST", OracleDbType.Int32, 2, ParameterDirection.Input, pSetorD)
            ,OracleDataAccess.CreateParameter("P_COD_QUADRA_DEST", OracleDbType.Int32, 3, ParameterDirection.Input, pQuadraD)
            ,OracleDataAccess.CreateParameter("P_COD_LOTE_DEST", OracleDbType.Int32, 3, ParameterDirection.Input, pLoteD)
            ,OracleDataAccess.CreateParameter("P_COD_SETOR_ORIG", OracleDbType.Int32, 2, ParameterDirection.Input, pSetorO)
            ,OracleDataAccess.CreateParameter("P_COD_QUADRA_ORIG", OracleDbType.Int32, 3, ParameterDirection.Input, pQuadraO)
            ,OracleDataAccess.CreateParameter("P_COD_LOTE_ORIG", OracleDbType.Int32, 3, ParameterDirection.Input, pLoteO)};

            OracleDataAccess.ExecuteNonQuery("GEOSIGA.PKG_LOTE.SP_GERAR_LOTE", parametros);
        }
        public DataTable ExisteLoteHist(string pSetor, string pQuadra, string pLote)
        {
            OracleParameter[] parametros = new OracleParameter[] {
            OracleDataAccess.CreateParameter("P_COD_SETOR_ORIGEM", OracleDbType.Int32, 2, ParameterDirection.Input, Convert.ToInt32(pSetor))
            ,OracleDataAccess.CreateParameter("P_COD_QUADRA_ORIGEM", OracleDbType.Int32, 3, ParameterDirection.Input, Convert.ToInt32(pQuadra))
            ,OracleDataAccess.CreateParameter("P_COD_LOTE_ORIGEM", OracleDbType.Int32, 3, ParameterDirection.Input, Convert.ToInt32(pLote))
            ,OracleDataAccess.CreateParameter("P_LOTE", OracleDbType.RefCursor, -1, ParameterDirection.Output, null)};

            DataTable dtListar = OracleDataAccess.ExecuteDataTable("GEOSIGA.PKG_LOTE.SP_EXISTE_LOTE_HIST", parametros);
            return dtListar;
        }
        public void GerarLoteHistorico(int pSetor, int pQuadra, int pLote)
        {
            OracleParameter[] parametros = new OracleParameter[] {
            OracleDataAccess.CreateParameter("P_COD_SETOR_ORIG", OracleDbType.Int32, 2, ParameterDirection.Input, pSetor)
            ,OracleDataAccess.CreateParameter("P_COD_QUADRA_ORIG", OracleDbType.Int32, 3, ParameterDirection.Input, pQuadra)
            ,OracleDataAccess.CreateParameter("P_COD_LOTE_ORIG", OracleDbType.Int32, 3, ParameterDirection.Input, pLote)};

            OracleDataAccess.ExecuteNonQuery("GEOSIGA.PKG_LOTE.SP_GERAR_LOTE_HIST", parametros);
        }
        public DataTable ExisteLote(string pSetor, string pQuadra, string pLote)
        {
            OracleParameter[] parametros = new OracleParameter[] {
            OracleDataAccess.CreateParameter("P_COD_SETOR", OracleDbType.Int32, 2, ParameterDirection.Input, Convert.ToInt32(pSetor))
            ,OracleDataAccess.CreateParameter("P_COD_QUADRA", OracleDbType.Int32, 3, ParameterDirection.Input, Convert.ToInt32(pQuadra))
            ,OracleDataAccess.CreateParameter("P_COD_LOTE", OracleDbType.Int32, 3, ParameterDirection.Input, Convert.ToInt32(pLote))
            ,OracleDataAccess.CreateParameter("P_LOTE", OracleDbType.RefCursor, -1, ParameterDirection.Output, null)};

            DataTable dtListar = OracleDataAccess.ExecuteDataTable("GEOSIGA.PKG_LOTE.SP_LOTE_EXISTE", parametros);
            return dtListar;
        }
    }
}