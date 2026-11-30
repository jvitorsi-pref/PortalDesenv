using Oracle.ManagedDataAccess.Client;
using PortalSiga.Model.AreaRestrita.Tecnologia;
using PortalSiga.OracleDAL;
using System;
using System.Data;

namespace PortalSiga.OracleDAL.AreaRestrita.Tecnologia
{
    public class MonitoramentoDAL
    {
        public MonitoramentoInfo Selecionar(string pCodigo)
        {
            OracleParameter[] parametros = new OracleParameter[] {
            OracleDataAccess.CreateParameter("P_ID", OracleDbType.Int32,100, ParameterDirection.Input, Convert.ToInt32(pCodigo))
           ,OracleDataAccess.CreateParameter("P_SEG_CAMERAS_MONITORA", OracleDbType.RefCursor, -1, ParameterDirection.Output, null)};
            DataTable dtInfo = OracleDataAccess.ExecuteDataTable("GEOSIGA.PKG_SEG_CAMERAS_MONITORA.SP_SELECT", parametros);

            if (dtInfo.Rows.Count > 0)
            {
                DataRow drInfo = dtInfo.Rows[0];
                return new MonitoramentoInfo(drInfo["ID"].ToString()
                                          , drInfo["COD_CAMERA"].ToString()
                                          , drInfo["DSC_LOCAL"].ToString()
                                          , drInfo["IND_TIPO"].ToString()
                                          , drInfo["DSC_ENDERECO"].ToString()
                                          , drInfo["LATITUDE"].ToString()
                                          , drInfo["LONGITUDE"].ToString()
                                          , drInfo["COD_LOG1"].ToString()
                                          , drInfo["NOM_LOG1"].ToString()
                                          , drInfo["COD_LOG2"].ToString()
                                          , drInfo["NOM_LOG2"].ToString()
                                          , drInfo["NUM_LOG1"].ToString()
                                          , drInfo["COD_BAIRRO"].ToString()
                                          , drInfo["URL_CAMERA"].ToString()
                                          , drInfo["IND_ONLINE"].ToString()
                                          , null
                                        );
            }
            else
            {
                return null;
            }
        }
        public void Incluir(MonitoramentoInfo Info)
        {
            OracleConnection conn = OracleDataAccess.GetOracleConnection();
            conn.Open();
            OracleTransaction trans = conn.BeginTransaction();

            try
            {
                OracleParameter[] parametros = new OracleParameter[] {
                OracleDataAccess.CreateParameter("P_COD_CAMERA", OracleDbType.Varchar2,1000, ParameterDirection.Input, Info.CodCamera)
               ,OracleDataAccess.CreateParameter("P_DSC_LOCAL", OracleDbType.Varchar2,1000, ParameterDirection.Input, Info.DscLocal)
               ,OracleDataAccess.CreateParameter("P_IND_TIPO", OracleDbType.Varchar2,1000, ParameterDirection.Input, Info.IndTipoCamera)
               ,OracleDataAccess.CreateParameter("P_DSC_ENDERECO", OracleDbType.Varchar2,1000, ParameterDirection.Input, Info.DscEndereco)
               ,OracleDataAccess.CreateParameter("P_LATITUDE", OracleDbType.Varchar2,1000, ParameterDirection.Input, Info.Latitude)
               ,OracleDataAccess.CreateParameter("P_LONGITUDE", OracleDbType.Varchar2,1000, ParameterDirection.Input, Info.Longitude)
               ,OracleDataAccess.CreateParameter("P_COD_LOG1", OracleDbType.Int32,50, ParameterDirection.Input, Info.CodLog1 == "" ? 0 : Convert.ToInt32(Info.CodLog1))
               ,OracleDataAccess.CreateParameter("P_COD_LOG2", OracleDbType.Int32,50, ParameterDirection.Input, Info.CodLog2 == "" ? 0 : Convert.ToInt32(Info.CodLog2))
               ,OracleDataAccess.CreateParameter("P_NUM_LOG1", OracleDbType.Int32,50, ParameterDirection.Input, Info.NumLog1 == "" ? 0 : Convert.ToInt32(Info.NumLog1))
               ,OracleDataAccess.CreateParameter("P_COD_BAIRRO", OracleDbType.Int32,50, ParameterDirection.Input, Info.CodBairro == "" ? 0 : Convert.ToInt32(Info.CodBairro))
               ,OracleDataAccess.CreateParameter("P_URL_CAMERA", OracleDbType.Varchar2,4000, ParameterDirection.Input, Info.DscUrlCamera)
               ,OracleDataAccess.CreateParameter("P_IND_ATIVO", OracleDbType.Varchar2,1, ParameterDirection.Input, Info.IndAtivo)
               ,OracleDataAccess.CreateParameter("P_TPO_GEOMETRIA", OracleDbType.Varchar2,100, ParameterDirection.Input, Info.TipoGeometria)};
                OracleDataAccess.ExecuteNonQuery("GEOSIGA.PKG_SEG_CAMERAS_MONITORA.SP_INSERT", parametros, conn, trans);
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
        public void Alterar(MonitoramentoInfo Info)
        {
            OracleConnection conn = OracleDataAccess.GetOracleConnection();
            conn.Open();
            OracleTransaction trans = conn.BeginTransaction();

            try
            {
                OracleParameter[] parametros = new OracleParameter[] {
                OracleDataAccess.CreateParameter("P_ID", OracleDbType.Int32,50, ParameterDirection.Input, Convert.ToInt32(Info.ID))
               ,OracleDataAccess.CreateParameter("P_COD_CAMERA", OracleDbType.Varchar2,1000, ParameterDirection.Input, Info.CodCamera)
               ,OracleDataAccess.CreateParameter("P_DSC_LOCAL", OracleDbType.Varchar2,1000, ParameterDirection.Input, Info.DscLocal)
               ,OracleDataAccess.CreateParameter("P_IND_TIPO", OracleDbType.Varchar2,1000, ParameterDirection.Input, Info.IndTipoCamera)
               ,OracleDataAccess.CreateParameter("P_DSC_ENDERECO", OracleDbType.Varchar2,1000, ParameterDirection.Input, Info.DscEndereco)
               ,OracleDataAccess.CreateParameter("P_LATITUDE", OracleDbType.Varchar2,1000, ParameterDirection.Input, Info.Latitude)
               ,OracleDataAccess.CreateParameter("P_LONGITUDE", OracleDbType.Varchar2,1000, ParameterDirection.Input, Info.Longitude)
               ,OracleDataAccess.CreateParameter("P_COD_LOG1", OracleDbType.Int32,50, ParameterDirection.Input, Info.CodLog1)
               ,OracleDataAccess.CreateParameter("P_COD_LOG2", OracleDbType.Int32,50, ParameterDirection.Input, Info.CodLog2 == "" ? 0 : Convert.ToInt32(Info.CodLog2))
               ,OracleDataAccess.CreateParameter("P_NUM_LOG1", OracleDbType.Int32,50, ParameterDirection.Input, Info.NumLog1 == "" ? 0 : Convert.ToInt32(Info.NumLog1))
               ,OracleDataAccess.CreateParameter("P_COD_BAIRRO", OracleDbType.Int32,50, ParameterDirection.Input, Convert.ToInt32(Info.CodBairro))
               ,OracleDataAccess.CreateParameter("P_URL_CAMERA", OracleDbType.Varchar2,4000, ParameterDirection.Input, Info.DscUrlCamera)
               ,OracleDataAccess.CreateParameter("P_IND_ATIVO", OracleDbType.Varchar2,1, ParameterDirection.Input, Info.IndAtivo)
               ,OracleDataAccess.CreateParameter("P_TPO_GEOMETRIA", OracleDbType.Varchar2,100, ParameterDirection.Input, Info.TipoGeometria)};
                OracleDataAccess.ExecuteNonQuery("GEOSIGA.PKG_SEG_CAMERAS_MONITORA.SP_UPDATE", parametros, conn, trans);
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
        public void Excluir(string pCodigo)
        {
            OracleParameter[] parametros = new OracleParameter[] {
            OracleDataAccess.CreateParameter("P_ID", OracleDbType.Int32, 10, ParameterDirection.Input, Convert.ToInt32(pCodigo))};
            OracleDataAccess.ExecuteNonQuery("GEOSIGA.PKG_SEG_CAMERAS_MONITORA.SP_DELETE", parametros);
        }
        public DataTable Listar()
        {
            OracleParameter[] parametros = new OracleParameter[] {
            OracleDataAccess.CreateParameter("P_SEG_CAMERAS_MONITORA", OracleDbType.RefCursor, -1, ParameterDirection.Output, null)};
            DataTable dt = OracleDataAccess.ExecuteDataTable("GEOSIGA.PKG_SEG_CAMERAS_MONITORA.SP_LIST", parametros);
            return dt;
        }
        public DataTable ComboTipo()
        {
            OracleParameter[] parametros = new OracleParameter[] {
            OracleDataAccess.CreateParameter("P_SEG_CAMERAS_MONITORA", OracleDbType.RefCursor,-1,ParameterDirection.Output ,null)};
            return OracleDataAccess.ExecuteDataTable("GEOSIGA.PKG_SEG_CAMERAS_MONITORA.SP_COMBO_TIPO", parametros);
        }
        public void Incluir_Tipo(string pDscCam)
        {
            OracleConnection conn = OracleDataAccess.GetOracleConnection();
            conn.Open();
            OracleTransaction trans = conn.BeginTransaction();

            try
            {
                OracleParameter[] parametros = new OracleParameter[] {
                OracleDataAccess.CreateParameter("P_DSC_TIPO", OracleDbType.Varchar2,100, ParameterDirection.Input, pDscCam)};
                OracleDataAccess.ExecuteNonQuery("GEOSIGA.PKG_SEG_CAMERAS_MONITORA.SP_INSERT_TIPO", parametros, conn, trans);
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
        public DataTable Listar_Tipo()
        {
            OracleParameter[] parametros = new OracleParameter[] {
            OracleDataAccess.CreateParameter("P_SEG_CAMERAS_MONITORA", OracleDbType.RefCursor, -1, ParameterDirection.Output, null)};
            DataTable dt = OracleDataAccess.ExecuteDataTable("GEOSIGA.PKG_SEG_CAMERAS_MONITORA.SP_LIST_TIPO", parametros);
            return dt;
        }
        public void Alterar_Tipo(string pId, string pNovoValor)
        {
            OracleConnection conn = OracleDataAccess.GetOracleConnection();
            conn.Open();
            OracleTransaction trans = conn.BeginTransaction();

            try
            {
                OracleParameter[] parametros = new OracleParameter[] {
                OracleDataAccess.CreateParameter("P_ID", OracleDbType.Int32,50, ParameterDirection.Input, Convert.ToInt32(pId))
               ,OracleDataAccess.CreateParameter("P_DSC_TIPO", OracleDbType.Varchar2,100, ParameterDirection.Input, pNovoValor)};
                OracleDataAccess.ExecuteNonQuery("GEOSIGA.PKG_SEG_CAMERAS_MONITORA.SP_UPDATE_TIPO", parametros, conn, trans);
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
        public void Excluir_Tipo(string pCodigo)
        {
            OracleParameter[] parametros = new OracleParameter[] {
            OracleDataAccess.CreateParameter("P_ID", OracleDbType.Int32, 10, ParameterDirection.Input, Convert.ToInt32(pCodigo))};
            OracleDataAccess.ExecuteNonQuery("GEOSIGA.PKG_SEG_CAMERAS_MONITORA.SP_DELETE_TIPO", parametros);
        }
    }
}