

using Oracle.ManagedDataAccess.Client;
using PortalSiga.Model.AreaRestrita.PlanejUrbano;
using PortalSiga.OracleDAL;
using System;
using System.Data;

namespace PotalSiga.OracleDAL.AreaRestrita.PlanejUrbano
{
    public class EivDAL
    {
        public EivInfo Selecionar(string pCodigo)
        {
            OracleParameter[] parametros = new OracleParameter[] {
            OracleDataAccess.CreateParameter("P_SEQ_ID", OracleDbType.Int32,100, ParameterDirection.Input, Convert.ToInt32(pCodigo))
            ,OracleDataAccess.CreateParameter("P_DPU_EADECO", OracleDbType.RefCursor, -1, ParameterDirection.Output, null)};
            DataTable dtInfo = OracleDataAccess.ExecuteDataTable("GEOSIGA.PKG_PLA_EIV.SP_SELECT", parametros);

            if (dtInfo.Rows.Count > 0)
            {
                DataRow drInfo = dtInfo.Rows[0];
                return new EivInfo(drInfo["ID"].ToString()
                                , drInfo["COD_SETOR"].ToString()
                                , drInfo["COD_QUADRA"].ToString()
                                , drInfo["COD_LOTE"].ToString()
                                , drInfo["NUM_PROCESSO"].ToString()
                                , drInfo["NUM_ANO_PROCESSO"].ToString()
                                , drInfo["DTA_PROTOCOLO"].ToString()
                                , drInfo["DSC_INTERESSADO"].ToString()
                                , drInfo["COD_LOGRADOURO"].ToString()
                                , drInfo["DSC_LOGRADOURO"].ToString()
                                , drInfo["NUM_LOGRADOURO"].ToString()
                                , drInfo["COD_BAIRRO"].ToString()
                                , drInfo["DSC_USO"].ToString()
                                , drInfo["DSC_ATIVIDADE"].ToString()
                                , drInfo["DSC_TIPOLOGIA"].ToString()
                                , drInfo["NUM_AREA_LOTE"].ToString()
                                , drInfo["NUM_AREA_CONSTRUIDA"].ToString()
                                , drInfo["NUM_VAGA"].ToString()
                                , drInfo["NUM_PAVIMENTO"].ToString()
                                , drInfo["NUM_UNIDADE"].ToString()
                                , drInfo["DSC_PARECER"].ToString()
                                , drInfo["DSC_STATUS"].ToString()
                                , drInfo["URL_EIV"].ToString()
                                , drInfo["URL_RIT"].ToString()
                                , drInfo["DSC_CLASS_FISCAL_SEC"].ToString());
            }
            else
            {
                return null;
            }
        }
        public void Incluir(EivInfo Info)
        {
            OracleConnection conn = OracleDataAccess.GetOracleConnection();
            conn.Open();
            OracleTransaction trans = conn.BeginTransaction();

            try
            {
                OracleParameter[] parametros = new OracleParameter[] {
                 OracleDataAccess.CreateParameter("P_COD_SETOR", OracleDbType.Int32,2, ParameterDirection.Input, Convert.ToInt32(Info.COD_SETOR))
                ,OracleDataAccess.CreateParameter("P_COD_QUADRA", OracleDbType.Int32,3, ParameterDirection.Input, Convert.ToInt32(Info.COD_QUADRA))
                ,OracleDataAccess.CreateParameter("P_COD_LOTE", OracleDbType.Int32,3, ParameterDirection.Input, Convert.ToInt32(Info.COD_LOTE))
                ,OracleDataAccess.CreateParameter("P_NUM_PROCESSO", OracleDbType.Int32,10, ParameterDirection.Input, Convert.ToInt32(Info.NUM_PROCESSO))
                ,OracleDataAccess.CreateParameter("P_NUM_ANO_PROCESSO", OracleDbType.Int32,4, ParameterDirection.Input, Convert.ToInt32(Info.NUM_ANO_PROCESSO))
                ,OracleDataAccess.CreateParameter("P_DTA_PROTOCOLO", OracleDbType.Date,30, ParameterDirection.Input, Convert.ToDateTime(Info.DTA_PROTOCOLO))
                ,OracleDataAccess.CreateParameter("P_DSC_INTERRESADO", OracleDbType.Varchar2,500, ParameterDirection.Input, Info.DSC_INTERESSADO)
                ,OracleDataAccess.CreateParameter("P_COD_LOGRADOURO", OracleDbType.Varchar2,10, ParameterDirection.Input, Info.COD_LOGRADOURO)
                ,OracleDataAccess.CreateParameter("P_DSC_LOGRADOURO", OracleDbType.Varchar2,200, ParameterDirection.Input, Info.DSC_LOGRADOURO)
                ,OracleDataAccess.CreateParameter("P_NUM_LOGRADOURO", OracleDbType.Varchar2,10, ParameterDirection.Input, Info.NUM_LOGRADOURO)
                ,OracleDataAccess.CreateParameter("P_COD_BAIRRO", OracleDbType.Int32,5, ParameterDirection.Input, Convert.ToInt32(Info.COD_BAIRRO))
                ,OracleDataAccess.CreateParameter("P_DSC_USO", OracleDbType.Varchar2,200, ParameterDirection.Input, Info.DSC_USO)
                ,OracleDataAccess.CreateParameter("P_DSC_ATIVIDADE", OracleDbType.Varchar2,200, ParameterDirection.Input, Info.DSC_ATIVIDADE)
                ,OracleDataAccess.CreateParameter("P_DSC_TIPOLOGIA", OracleDbType.Varchar2,200, ParameterDirection.Input, Info.DSC_TIPOLOGIA)
                ,OracleDataAccess.CreateParameter("P_NUM_AREA_LOTE", OracleDbType.Varchar2,200, ParameterDirection.Input, Info.NUM_AREA_LOTE)
                ,OracleDataAccess.CreateParameter("P_NUM_AREA_CONSTRUIDA", OracleDbType.Varchar2,200, ParameterDirection.Input, Info.NUM_AREA_CONSTRUIDA)
                ,OracleDataAccess.CreateParameter("P_NUM_VAGA", OracleDbType.Varchar2,200, ParameterDirection.Input, Info.NUM_VAGA)
                ,OracleDataAccess.CreateParameter("P_NUM_PAVIMENTO", OracleDbType.Varchar2,200, ParameterDirection.Input, Info.NUM_PAVIMENTO)
                ,OracleDataAccess.CreateParameter("P_NUM_UNIDADE", OracleDbType.Varchar2, 200, ParameterDirection.Input,Info.NUM_UNIDADE)
                ,OracleDataAccess.CreateParameter("P_DSC_PARECER", OracleDbType.Varchar2,200, ParameterDirection.Input, Info.DSC_PARECER)
                ,OracleDataAccess.CreateParameter("P_DSC_STATUS", OracleDbType.Varchar2,200, ParameterDirection.Input,Info.DSC_STATUS)
                ,OracleDataAccess.CreateParameter("P_URL_EIV", OracleDbType.Varchar2,500, ParameterDirection.Input, Info.URL_EIV)
                ,OracleDataAccess.CreateParameter("P_URL_RIT", OracleDbType.Varchar2,500, ParameterDirection.Input, Info.URL_RIT)
                ,OracleDataAccess.CreateParameter("P_DSC_CLASS_FISCAL_SEC", OracleDbType.Varchar2, 2000, ParameterDirection.Input,Info.DSC_CLASS_FISCAL_SEC)};
                OracleDataAccess.ExecuteNonQuery("GEOSIGA.PKG_PLA_EIV.SP_INSERT", parametros, conn, trans);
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
        public void Alterar(EivInfo Info)
        {
            OracleConnection conn = OracleDataAccess.GetOracleConnection();
            conn.Open();
            OracleTransaction trans = conn.BeginTransaction();

            try
            {
                OracleParameter[] parametros = new OracleParameter[] {
                OracleDataAccess.CreateParameter("P_ID",            OracleDbType.Int32,150, ParameterDirection.Input, Convert.ToInt32(Info.ID))
                ,OracleDataAccess.CreateParameter("P_COD_SETOR", OracleDbType.Int32,2, ParameterDirection.Input, Convert.ToInt32(Info.COD_SETOR))
                ,OracleDataAccess.CreateParameter("P_COD_QUADRA", OracleDbType.Int32,3, ParameterDirection.Input, Convert.ToInt32(Info.COD_QUADRA))
                ,OracleDataAccess.CreateParameter("P_COD_LOTE", OracleDbType.Int32,3, ParameterDirection.Input, Convert.ToInt32(Info.COD_LOTE))
                ,OracleDataAccess.CreateParameter("P_NUM_PROCESSO", OracleDbType.Int32,10, ParameterDirection.Input, Convert.ToInt32(Info.NUM_PROCESSO))
                ,OracleDataAccess.CreateParameter("P_NUM_ANO_PROCESSO", OracleDbType.Int32,4, ParameterDirection.Input, Convert.ToInt32(Info.NUM_ANO_PROCESSO))
                ,OracleDataAccess.CreateParameter("P_DTA_PROTOCOLO", OracleDbType.Date,30, ParameterDirection.Input, Convert.ToDateTime(Info.DTA_PROTOCOLO))
                ,OracleDataAccess.CreateParameter("P_DSC_INTERRESADO", OracleDbType.Varchar2,500, ParameterDirection.Input, Info.DSC_INTERESSADO)
                ,OracleDataAccess.CreateParameter("P_COD_LOGRADOURO", OracleDbType.Varchar2,10, ParameterDirection.Input, Info.COD_LOGRADOURO)
                ,OracleDataAccess.CreateParameter("P_DSC_LOGRADOURO", OracleDbType.Varchar2,200, ParameterDirection.Input, Info.DSC_LOGRADOURO)
                ,OracleDataAccess.CreateParameter("P_NUM_LOGRADOURO", OracleDbType.Varchar2,10, ParameterDirection.Input, Info.NUM_LOGRADOURO)
                ,OracleDataAccess.CreateParameter("P_COD_BAIRRO", OracleDbType.Int32,5, ParameterDirection.Input, Convert.ToInt32(Info.COD_BAIRRO))
                ,OracleDataAccess.CreateParameter("P_DSC_USO", OracleDbType.Varchar2,200, ParameterDirection.Input, Info.DSC_USO)
                ,OracleDataAccess.CreateParameter("P_DSC_ATIVIDADE", OracleDbType.Varchar2,200, ParameterDirection.Input, Info.DSC_ATIVIDADE)
                ,OracleDataAccess.CreateParameter("P_DSC_TIPOLOGIA", OracleDbType.Varchar2,200, ParameterDirection.Input, Info.DSC_TIPOLOGIA)
                ,OracleDataAccess.CreateParameter("P_NUM_AREA_LOTE", OracleDbType.Varchar2,200, ParameterDirection.Input, Info.NUM_AREA_LOTE)
                ,OracleDataAccess.CreateParameter("P_NUM_AREA_CONSTRUIDA", OracleDbType.Varchar2,200, ParameterDirection.Input, Info.NUM_AREA_CONSTRUIDA)
                ,OracleDataAccess.CreateParameter("P_NUM_VAGA", OracleDbType.Varchar2,200, ParameterDirection.Input, Info.NUM_VAGA)
                ,OracleDataAccess.CreateParameter("P_NUM_UNIDADE", OracleDbType.Varchar2, 200, ParameterDirection.Input,Info.NUM_UNIDADE)
                ,OracleDataAccess.CreateParameter("P_DSC_PARECER", OracleDbType.Varchar2,200, ParameterDirection.Input, Info.DSC_PARECER)
                ,OracleDataAccess.CreateParameter("P_DSC_STATUS", OracleDbType.Varchar2,200, ParameterDirection.Input,Info.DSC_STATUS)
                ,OracleDataAccess.CreateParameter("P_URL_EIV", OracleDbType.Varchar2,500, ParameterDirection.Input, Info.URL_EIV)
                ,OracleDataAccess.CreateParameter("P_URL_RIT", OracleDbType.Varchar2,500, ParameterDirection.Input, Info.URL_RIT)
                ,OracleDataAccess.CreateParameter("P_DSC_CLASS_FISCAL_SEC", OracleDbType.Varchar2, 2000, ParameterDirection.Input,Info.DSC_CLASS_FISCAL_SEC)};
                OracleDataAccess.ExecuteNonQuery("GEOSIGA.PKG_PLA_EIV.SP_UPDATE", parametros, conn, trans);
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
            OracleDataAccess.CreateParameter("P_PLA_EIV", OracleDbType.RefCursor, -1, ParameterDirection.Output, null)};
            DataTable dt = OracleDataAccess.ExecuteDataTable("GEOSIGA.PKG_PLA_EIV.SP_LIST", parametros);
            return dt;
        }
        public DataTable Pesquisar(string pCodigo)
        {
            OracleParameter[] parametros = new OracleParameter[] {
            OracleDataAccess.CreateParameter("P_CODIGO", OracleDbType.Varchar2, 150, ParameterDirection.Input,(pCodigo))
            ,OracleDataAccess.CreateParameter("P_PLA_EIV", OracleDbType.RefCursor, -1, ParameterDirection.Output, null)};
            DataTable dt = OracleDataAccess.ExecuteDataTable("GEOSIGA.PKG_PLA_EIV.SP_SEARCH", parametros);

            return dt;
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
                OracleDataAccess.ExecuteNonQuery("GEOSIGA.PKG_PLA_EIV.SP_DELETE", parametros, conn, trans);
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
    }
}