using PortalSiga.Model.AreaRestrita.Esporte;
using Oracle.ManagedDataAccess.Client;
using System;
using System.Data;

namespace PortalSiga.OracleDAL.AreaRestrita.Esporte
{
    public class EquipamentoEsporteDAL
    {
        public EquipamentoEsporteInfo Selecionar(string pCodigo)
        {
            OracleParameter[] parametros = new OracleParameter[] {
            OracleDataAccess.CreateParameter("P_ID", OracleDbType.Int32,100, ParameterDirection.Input, Convert.ToInt32(pCodigo))
            ,OracleDataAccess.CreateParameter("P_ESP_EQUIPAMENTO", OracleDbType.RefCursor, -1, ParameterDirection.Output, null)};
            DataTable dtInfo = OracleDataAccess.ExecuteDataTable("GEOSIGA.PKG_ESP_EQUIPAMENTO_ESPORT.SP_SELECT", parametros);

            if (dtInfo.Rows.Count > 0)
            {
                DataRow drInfo = dtInfo.Rows[0];
                return new EquipamentoEsporteInfo(drInfo["ID"].ToString()
                                        , drInfo["NOM_EQUIPAMENTO"].ToString()
                                        , drInfo["ID_DOMINIO"].ToString()
                                        , drInfo["NOM_LOGRADOURO"].ToString()
                                        , drInfo["COD_LOGRADOURO"].ToString()
                                        , drInfo["NUM_LOGRADOURO"].ToString()
                                        , drInfo["COD_BAIRRO"].ToString()
                                        , drInfo["NUM_TELEFONE"].ToString()
                                        , drInfo["DSC_EMAIL"].ToString()
                                        , drInfo["COD_SETOR"].ToString()
                                        , drInfo["COD_QUADRA"].ToString()
                                        , drInfo["COD_LOTE"].ToString()
                                        , drInfo["DSC_LATITUDE"].ToString()
                                        , drInfo["DSC_LONGITUDE"].ToString()
                                        , null);
            }
            else
            {
                return null;
            }
        }
        public void Incluir(EquipamentoEsporteInfo Info)
        {
            OracleConnection conn = OracleDataAccess.GetOracleConnection();
            conn.Open();
            OracleTransaction trans = conn.BeginTransaction();

            try
            {
                OracleParameter[] parametros = new OracleParameter[] {
                OracleDataAccess.CreateParameter("NOM_EQUIPAMENTO", OracleDbType.Varchar2,1000, ParameterDirection.Input, Info.DscNomEquipamento)
                ,OracleDataAccess.CreateParameter("ID_DOMINIO", OracleDbType.Int32,50, ParameterDirection.Input, Convert.ToInt32(Info.IDDominio))
                ,OracleDataAccess.CreateParameter("COD_LOGRADOURO", OracleDbType.Int32,50, ParameterDirection.Input, Convert.ToInt32(Info.CodLog))
                ,OracleDataAccess.CreateParameter("NUM_LOGRADOURO", OracleDbType.Int32,50, ParameterDirection.Input, Convert.ToInt32(Info.NumLogradouro))
                ,OracleDataAccess.CreateParameter("COD_BAIRRO", OracleDbType.Int32,50, ParameterDirection.Input, Convert.ToInt32(Info.CodBairro))
                ,OracleDataAccess.CreateParameter("NUM_TELEFONE", OracleDbType.Varchar2,20, ParameterDirection.Input, Info.NumTelefone)
                ,OracleDataAccess.CreateParameter("DSC_EMAIL", OracleDbType.Varchar2,100, ParameterDirection.Input, Info.DscEmail)
                ,OracleDataAccess.CreateParameter("COD_SETOR", OracleDbType.Int32,50, ParameterDirection.Input, Convert.ToInt32(Info.CodSetor))
                ,OracleDataAccess.CreateParameter("COD_QUADRA", OracleDbType.Int32,50, ParameterDirection.Input, Convert.ToInt32(Info.CodQuadra))
                ,OracleDataAccess.CreateParameter("COD_LOTE", OracleDbType.Int32,50, ParameterDirection.Input, Convert.ToInt32(Info.CodLote))
                ,OracleDataAccess.CreateParameter("DSC_LATITUDE", OracleDbType.Varchar2,50, ParameterDirection.Input, Info.DscLatitude)
                ,OracleDataAccess.CreateParameter("DSC_LONGITUDE", OracleDbType.Varchar2,50, ParameterDirection.Input, Info.DscLongitude)
                ,OracleDataAccess.CreateParameter("P_TPO_GEOMETRIA", OracleDbType.Varchar2, 150, ParameterDirection.Input, Info.TpoGeometria)};
                OracleDataAccess.ExecuteNonQuery("GEOSIGA.PKG_ESP_EQUIPAMENTO_ESPORT.SP_INSERT", parametros, conn, trans);
            }
            catch (Exception ex)
            {
                trans.Rollback();
                throw ex;
            }
            finally
            {
                conn.Close();
                conn.Dispose();
            }

        }
        public void Alterar(EquipamentoEsporteInfo Info)
        {
            OracleConnection conn = OracleDataAccess.GetOracleConnection();
            conn.Open();
            OracleTransaction trans = conn.BeginTransaction();

            try
            {
                OracleParameter[] parametros = new OracleParameter[] {
                OracleDataAccess.CreateParameter("P_ID", OracleDbType.Int32,50, ParameterDirection.Input, Convert.ToInt32(Info.ID))
                ,OracleDataAccess.CreateParameter("NOM_EQUIPAMENTO", OracleDbType.Varchar2,1000, ParameterDirection.Input, Info.DscNomEquipamento)
                ,OracleDataAccess.CreateParameter("ID_DOMINIO", OracleDbType.Int32,50, ParameterDirection.Input, Convert.ToInt32(Info.IDDominio))
                ,OracleDataAccess.CreateParameter("COD_LOGRADOURO", OracleDbType.Int32,50, ParameterDirection.Input, Convert.ToInt32(Info.CodLog))
                ,OracleDataAccess.CreateParameter("NUM_LOGRADOURO", OracleDbType.Int32,50, ParameterDirection.Input, Convert.ToInt32(Info.NumLogradouro))
                ,OracleDataAccess.CreateParameter("COD_BAIRRO", OracleDbType.Int32,50, ParameterDirection.Input, Convert.ToInt32(Info.CodBairro))
                ,OracleDataAccess.CreateParameter("NUM_TELEFONE", OracleDbType.Varchar2,20, ParameterDirection.Input, Info.NumTelefone)
                ,OracleDataAccess.CreateParameter("DSC_EMAIL", OracleDbType.Varchar2,100, ParameterDirection.Input, Info.DscEmail)
                ,OracleDataAccess.CreateParameter("COD_SETOR", OracleDbType.Int32,50, ParameterDirection.Input, Convert.ToInt32(Info.CodSetor))
                ,OracleDataAccess.CreateParameter("COD_QUADRA", OracleDbType.Int32,50, ParameterDirection.Input, Convert.ToInt32(Info.CodQuadra))
                ,OracleDataAccess.CreateParameter("COD_LOTE", OracleDbType.Int32,50, ParameterDirection.Input, Convert.ToInt32(Info.CodLote))
                ,OracleDataAccess.CreateParameter("DSC_LATITUDE", OracleDbType.Varchar2,50, ParameterDirection.Input, Info.DscLatitude)
                ,OracleDataAccess.CreateParameter("DSC_LONGITUDE", OracleDbType.Varchar2,50, ParameterDirection.Input, Info.DscLongitude)
                ,OracleDataAccess.CreateParameter("P_TPO_GEOMETRIA", OracleDbType.Varchar2, 150, ParameterDirection.Input, Info.TpoGeometria)};
                OracleDataAccess.ExecuteNonQuery("GEOSIGA.PKG_ESP_EQUIPAMENTO_ESPORT.SP_UPDATE", parametros, conn, trans);
                trans.Commit();
            }
            catch (Exception ex)
            {
                trans.Rollback();
                throw ex;
            }
            finally
            {
                conn.Close();
                conn.Dispose();
            }
        }
        public void Deletar(string pCodigo)
        {
            OracleConnection conn = OracleDataAccess.GetOracleConnection();
            conn.Open();
            OracleTransaction trans = conn.BeginTransaction();

            try
            {
                OracleParameter[] parametros = new OracleParameter[] {
                OracleDataAccess.CreateParameter("P_ID", OracleDbType.Int32, 500, ParameterDirection.Input, Convert.ToInt32(pCodigo))};
                OracleDataAccess.ExecuteNonQuery("GEOSIGA.PKG_ESP_EQUIPAMENTO_ESPORT.SP_DELETE", parametros, conn, trans);
                trans.Commit();
            }
            catch (Exception ex)
            {
                trans.Rollback();
                throw ex;
            }
            finally
            {
                conn.Close();
                conn.Dispose();
            }
        }
        public DataTable Listar()
        {
            OracleParameter[] parametros = new OracleParameter[] {
            OracleDataAccess.CreateParameter("P_ESP_EQUIPAMENTO", OracleDbType.RefCursor, -1, ParameterDirection.Output, null)};
            DataTable dt = OracleDataAccess.ExecuteDataTable("GEOSIGA.PKG_ESP_EQUIPAMENTO_ESPORT.SP_LIST", parametros);
            return dt;
        }
        public DataTable Pesquisar(string pCodigo)
        {
            OracleParameter[] parametros = new OracleParameter[] {
            OracleDataAccess.CreateParameter("P_NOME", OracleDbType.Varchar2, 150, ParameterDirection.Input,(pCodigo))
            ,OracleDataAccess.CreateParameter("P_ESP_EQUIPAMENTO", OracleDbType.RefCursor, -1, ParameterDirection.Output, null)};
            DataTable dt = OracleDataAccess.ExecuteDataTable("GEOSIGA.PKG_ESP_EQUIPAMENTO_ESPORT.SP_SEARCH", parametros);

            return dt;
        }
        public DataTable ListarDominios()
        {
            OracleParameter[] parametros = new OracleParameter[] {
            OracleDataAccess.CreateParameter("P_ESP_EQUIPAMENTO", OracleDbType.RefCursor,-1,ParameterDirection.Output ,null)};
            DataTable dtLista = OracleDataAccess.ExecuteDataTable("GEOSIGA.PKG_ESP_EQUIPAMENTO_ESPORT.SP_LISTAR_DOMINIOS", parametros);
            return dtLista;
        }
    }
}