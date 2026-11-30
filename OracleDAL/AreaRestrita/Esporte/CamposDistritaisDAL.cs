using Oracle.ManagedDataAccess.Client;
using PortalSiga.Model.AreaRestrita.Esporte;
using System;
using System.Data;

namespace PortalSiga.OracleDAL.AreaRestrita.Esporte
{
    public class CamposDistritaisDAL
    {
        public CamposDistritaisInfo Selecionar(string pCodigo)
        {
            OracleParameter[] parametros = new OracleParameter[] {
            OracleDataAccess.CreateParameter("P_ID", OracleDbType.Int32,100, ParameterDirection.Input, Convert.ToInt32(pCodigo))
            ,OracleDataAccess.CreateParameter("P_ESP_CAMP_DISTRITAIS_ESPORT", OracleDbType.RefCursor, -1, ParameterDirection.Output, null)};
            DataTable dtInfo = OracleDataAccess.ExecuteDataTable("GEOSIGA.PKG_ESP_CAMPOS_DIS_ESPORTE.SP_SELECT", parametros);

            if (dtInfo.Rows.Count > 0)
            {
                DataRow dr = dtInfo.Rows[0];
                return new CamposDistritaisInfo(dr["ID"].ToString()
                                     , dr["OBSERVACAO"].ToString()
                                     , dr["NOM_EQUIPAMENTO"].ToString()
                                     , dr["NOM_LOGRADOURO"].ToString()
                                     , dr["COD_LOGRADOURO"].ToString()
                                     , dr["NUM_LOGRADOURO"].ToString()
                                     , dr["COD_BAIRRO"].ToString()
                                     , dr["COD_SETOR"].ToString()
                                     , dr["COD_QUADRA"].ToString()
                                     , dr["COD_LOTE"].ToString()
                                     , dr["DSC_LATITUDE"].ToString()
                                     , dr["DSC_LONGITUDE"].ToString()
                                     , null
                                     , dr["ID_DOMINIO"].ToString());
            }
            else
            {
                return null;
            }
        }
        public void Incluir(CamposDistritaisInfo Info)
        {
            OracleConnection conn = OracleDataAccess.GetOracleConnection();
            conn.Open();
            OracleTransaction trans = conn.BeginTransaction();

            try
            {
                OracleParameter[] parametros = new OracleParameter[] {
                OracleDataAccess.CreateParameter(" P_DSC_OBSERVACAO", OracleDbType.Varchar2,50, ParameterDirection.Input, Info.Observacao)
                ,OracleDataAccess.CreateParameter("P_NOM_EQUIPAMENTO", OracleDbType.Varchar2,200, ParameterDirection.Input, Info.NomEquipamento)
                ,OracleDataAccess.CreateParameter("P_ID_DOMINIO", OracleDbType.Int32,50, ParameterDirection.Input, Convert.ToInt32(Info.IdDominio))
                ,OracleDataAccess.CreateParameter("P_COD_LOGRADOURO", OracleDbType.Int32,50, ParameterDirection.Input, Convert.ToInt32(Info.CodLogradouro))
                ,OracleDataAccess.CreateParameter("P_NUM_LOGRADOURO", OracleDbType.Int32,50, ParameterDirection.Input, Convert.ToInt32(Info.NumLogradouro))
                ,OracleDataAccess.CreateParameter("P_COD_BAIRRO", OracleDbType.Int32,50, ParameterDirection.Input, Convert.ToInt32(Info.CodBairro))
                ,OracleDataAccess.CreateParameter("P_COD_SETOR", OracleDbType.Int32,50, ParameterDirection.Input, Convert.ToInt32(Info.CodSetor))
                ,OracleDataAccess.CreateParameter("P_COD_QUADRA", OracleDbType.Int32, 50, ParameterDirection.Input, Convert.ToInt32(Info.CodQuadra))
                ,OracleDataAccess.CreateParameter("P_COD_LOTE", OracleDbType.Int32, 50, ParameterDirection.Input, Convert.ToInt32(Info.CodLote))
                ,OracleDataAccess.CreateParameter("P_DSC_LATITUDE", OracleDbType.Varchar2, 50, ParameterDirection.Input, Info.DscLatitude)
                ,OracleDataAccess.CreateParameter("P_DSC_LONGITUDE", OracleDbType.Varchar2, 50, ParameterDirection.Input, Info.DscLongitude)
                ,OracleDataAccess.CreateParameter("P_TPO_GEOMETRIA", OracleDbType.Varchar2, 150, ParameterDirection.Input, Info.TpoGeometria)};
                OracleDataAccess.ExecuteNonQuery("GEOSIGA.PKG_ESP_CAMPOS_DIS_ESPORTE.SP_INSERT", parametros, conn, trans);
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
        public void Alterar(CamposDistritaisInfo Info)
        {
            OracleConnection conn = OracleDataAccess.GetOracleConnection();
            conn.Open();
            OracleTransaction trans = conn.BeginTransaction();

            try
            {
                OracleParameter[] parametros = new OracleParameter[]{
                OracleDataAccess.CreateParameter("P_ID", OracleDbType.Int32, 20, ParameterDirection.Input, Convert.ToInt32(Info.Id))
                ,OracleDataAccess.CreateParameter(" P_DSC_OBSERVACAO", OracleDbType.Varchar2,50, ParameterDirection.Input, Info.Observacao)
                ,OracleDataAccess.CreateParameter("P_NOM_EQUIPAMENTO", OracleDbType.Varchar2,200, ParameterDirection.Input, Info.NomEquipamento)
                ,OracleDataAccess.CreateParameter("P_ID_DOMINIO", OracleDbType.Int32,50, ParameterDirection.Input, Convert.ToInt32(Info.IdDominio))
                ,OracleDataAccess.CreateParameter("P_COD_LOGRADOURO", OracleDbType.Int32,50, ParameterDirection.Input, Convert.ToInt32(Info.CodLogradouro))
                ,OracleDataAccess.CreateParameter("P_NUM_LOGRADOURO", OracleDbType.Int32,50, ParameterDirection.Input, Convert.ToInt32(Info.NumLogradouro))
                ,OracleDataAccess.CreateParameter("P_COD_BAIRRO", OracleDbType.Int32,50, ParameterDirection.Input, Convert.ToInt32(Info.CodBairro))
                ,OracleDataAccess.CreateParameter("P_COD_SETOR", OracleDbType.Int32,50, ParameterDirection.Input, Convert.ToInt32(Info.CodSetor))
                ,OracleDataAccess.CreateParameter("P_COD_QUADRA", OracleDbType.Int32, 50, ParameterDirection.Input, Convert.ToInt32(Info.CodQuadra))
                ,OracleDataAccess.CreateParameter("P_COD_LOTE", OracleDbType.Int32, 50, ParameterDirection.Input, Convert.ToInt32(Info.CodLote))
                ,OracleDataAccess.CreateParameter("P_DSC_LATITUDE", OracleDbType.Varchar2, 50, ParameterDirection.Input, Info.DscLatitude)
                ,OracleDataAccess.CreateParameter("P_DSC_LONGITUDE", OracleDbType.Varchar2, 50, ParameterDirection.Input, Info.DscLongitude)
                ,OracleDataAccess.CreateParameter("P_TPO_GEOMETRIA", OracleDbType.Varchar2, 150, ParameterDirection.Input, Info.TpoGeometria)};
                OracleDataAccess.ExecuteNonQuery("GEOSIGA.PKG_ESP_CAMPOS_DIS_ESPORTE.SP_UPDATE", parametros, conn, trans);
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
                OracleParameter[] parametros = new OracleParameter[]
                {
                    OracleDataAccess.CreateParameter("P_ID", OracleDbType.Int32, 20, ParameterDirection.Input, Convert.ToInt32(pCodigo))
                };
                OracleDataAccess.ExecuteNonQuery("GEOSIGA.PKG_ESP_CAMPOS_DIS_ESPORTE.SP_DELETE", parametros, conn, trans);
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
            OracleParameter[] parametros = new OracleParameter[]
            {
                OracleDataAccess.CreateParameter("P_ESP_CAMP_DISTRITAIS_ESPORT", OracleDbType.RefCursor, -1, ParameterDirection.Output, null)
            };
            DataTable dt = OracleDataAccess.ExecuteDataTable("GEOSIGA.PKG_ESP_CAMPOS_DIS_ESPORTE.SP_LIST", parametros);

            return dt;
        }
        public DataTable Pesquisar(string pCodigo)
        {
            OracleParameter[] parametros = new OracleParameter[]
            {
                  OracleDataAccess.CreateParameter("P_NOME", OracleDbType.Varchar2, 150, ParameterDirection.Input, (pCodigo))
                , OracleDataAccess.CreateParameter("P_ESP_CAMP_DISTRITAIS_ESPORT", OracleDbType.RefCursor, -1, ParameterDirection.Output, null)
            };
            DataTable dt = OracleDataAccess.ExecuteDataTable("GEOSIGA.PKG_ESP_CAMPOS_DIS_ESPORTE.SP_SEARCH", parametros);

            return dt;
        }
        public DataTable ListarDominios()
        {
            OracleParameter[] parametros = new OracleParameter[] {
            OracleDataAccess.CreateParameter("P_ESP_CAMP_DISTRITAIS_ESPORT", OracleDbType.RefCursor,-1,ParameterDirection.Output ,null)};
            DataTable dtLista = OracleDataAccess.ExecuteDataTable("GEOSIGA.PKG_ESP_CAMPOS_DIS_ESPORTE.SP_LISTAR_DOMINIOS", parametros);
            return dtLista;
        }
    }
}