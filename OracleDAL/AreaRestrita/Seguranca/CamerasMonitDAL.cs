using PortalSiga.Model.AreaRestrita.Seguranca;
using System.Data;
using Oracle.ManagedDataAccess.Client;
using PortalSiga.OracleDAL;
using System;

namespace PortalSiga.OracleDAL.AreaRestrita.Seguranca
{
    public class CamerasMonitDAL
    {
        public CamerasMonitInfo Selecionar(string pCodigo)
        {
            OracleParameter[] parametros = new OracleParameter[] {
            OracleDataAccess.CreateParameter("P_ID", OracleDbType.Int32,100, ParameterDirection.Input, Convert.ToInt32(pCodigo))
           ,OracleDataAccess.CreateParameter("P_SEG_CAMERAS_MONITORA", OracleDbType.RefCursor, -1, ParameterDirection.Output, null)};
            DataTable dtInfo = OracleDataAccess.ExecuteDataTable("GEOSIGA.PKG_SEG_CIDADA_CAM_MONITORA.SP_SELECT", parametros);

            if (dtInfo.Rows.Count > 0)
            {
                DataRow drInfo = dtInfo.Rows[0];
                return new CamerasMonitInfo(drInfo["ID"].ToString()
                                          , drInfo["NOM_CAMERA"].ToString()
                                          , drInfo["DSC_RESPONSAVEL"].ToString()
                                          , drInfo["DSC_CAMERA"].ToString()
                                          , drInfo["DSC_ENDERECO"].ToString()
                                          , drInfo["DSC_LATITUDE"].ToString()
                                          , drInfo["DSC_LONGITUDE"].ToString()
                                          , drInfo["COD_LOG1"].ToString()
                                          , drInfo["NOM_LOG1"].ToString()
                                          , drInfo["COD_LOG2"].ToString()
                                          , drInfo["NOM_LOG2"].ToString()
                                          , drInfo["NUM_LOG1"].ToString()
                                          , drInfo["NOM_BAIRRO"].ToString()
                                          , drInfo["COD_BAIRRO"].ToString()
                                          , drInfo["DSC_LINK_IMAGEM"].ToString()
                                          , drInfo["IND_ONLINE"].ToString()
                                          , drInfo["IND_INTERNET"].ToString()
                                          , null
                                        );
            }
            else
            {
                return null;
            }
        }
        public void Incluir(CamerasMonitInfo Info)
        {
            OracleConnection conn = OracleDataAccess.GetOracleConnection();
            conn.Open();
            OracleTransaction trans = conn.BeginTransaction();

            try
            {
                OracleParameter[] parametros = new OracleParameter[] {
                 OracleDataAccess.CreateParameter("P_NOM_CAMERA", OracleDbType.Varchar2,50, ParameterDirection.Input, Info.NomCamera)
                ,OracleDataAccess.CreateParameter("P_DSC_CAMERA", OracleDbType.Varchar2,100, ParameterDirection.Input, Info.DscLocal)
                ,OracleDataAccess.CreateParameter("P_DSC_RESPONSAVEL", OracleDbType.Varchar2,100, ParameterDirection.Input, Info.DscResponsavel)
                ,OracleDataAccess.CreateParameter("P_URL_CAMERA", OracleDbType.Varchar2,200, ParameterDirection.Input, Info.DscUrlCamera)
                ,OracleDataAccess.CreateParameter("P_IND_INTERNET", OracleDbType.Varchar2,3, ParameterDirection.Input, Info.IndInternet)
                ,OracleDataAccess.CreateParameter("P_IND_ONLINE", OracleDbType.Varchar2,1, ParameterDirection.Input, Info.IndOnline)
                ,OracleDataAccess.CreateParameter("P_DSC_ENDERECO", OracleDbType.Varchar2,100, ParameterDirection.Input, Info.DscEndereco)
                ,OracleDataAccess.CreateParameter("P_NOM_BAIRRO", OracleDbType.Varchar2,80, ParameterDirection.Input, Info.NomBairro)
                ,OracleDataAccess.CreateParameter("P_COD_BAIRRO", OracleDbType.Int32,50, ParameterDirection.Input, Convert.ToInt32(Info.CodBairro))
                ,OracleDataAccess.CreateParameter("P_COD_LOG1", OracleDbType.Int32,50, ParameterDirection.Input, Info.CodLog1)
                ,OracleDataAccess.CreateParameter("P_NUM_LOG1", OracleDbType.Int32,50, ParameterDirection.Input, Info.NumLog1 == "" ? (object)DBNull.Value  : Convert.ToInt32(Info.NumLog1))
                ,OracleDataAccess.CreateParameter("P_COD_LOG2", OracleDbType.Int32,50, ParameterDirection.Input, Info.CodLog2 == "" ? (object)DBNull.Value  : Convert.ToInt32(Info.CodLog2))
                ,OracleDataAccess.CreateParameter("P_LATITUDE", OracleDbType.Varchar2,50, ParameterDirection.Input, Info.Latitude)
                ,OracleDataAccess.CreateParameter("P_LONGITUDE", OracleDbType.Varchar2,50, ParameterDirection.Input, Info.Longitude)
                ,OracleDataAccess.CreateParameter("P_TPO_GEOMETRIA", OracleDbType.Varchar2,100, ParameterDirection.Input, Info.TipoGeometria)};
                OracleDataAccess.ExecuteNonQuery("GEOSIGA.PKG_SEG_CIDADA_CAM_MONITORA.SP_INSERT", parametros, conn, trans);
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
        public void Alterar(CamerasMonitInfo Info)
        {
            OracleConnection conn = OracleDataAccess.GetOracleConnection();
            conn.Open();
            OracleTransaction trans = conn.BeginTransaction();

            try
            {
                OracleParameter[] parametros = new OracleParameter[] {
                OracleDataAccess.CreateParameter("P_ID", OracleDbType.Int32,50, ParameterDirection.Input, Convert.ToInt32(Info.ID))
                ,OracleDataAccess.CreateParameter("P_NOM_CAMERA", OracleDbType.Varchar2,50, ParameterDirection.Input, Info.NomCamera)
                ,OracleDataAccess.CreateParameter("P_DSC_CAMERA", OracleDbType.Varchar2,100, ParameterDirection.Input, Info.DscLocal)
                ,OracleDataAccess.CreateParameter("P_DSC_RESPONSAVEL", OracleDbType.Varchar2,100, ParameterDirection.Input, Info.DscResponsavel)
                ,OracleDataAccess.CreateParameter("P_URL_CAMERA", OracleDbType.Varchar2,200, ParameterDirection.Input, Info.DscUrlCamera)
                ,OracleDataAccess.CreateParameter("P_IND_INTERNET", OracleDbType.Varchar2,3, ParameterDirection.Input, Info.IndInternet)
                ,OracleDataAccess.CreateParameter("P_IND_ONLINE", OracleDbType.Varchar2,1, ParameterDirection.Input, Info.IndOnline)
                ,OracleDataAccess.CreateParameter("P_DSC_ENDERECO", OracleDbType.Varchar2,100, ParameterDirection.Input, Info.DscEndereco)
                ,OracleDataAccess.CreateParameter("P_NOM_BAIRRO", OracleDbType.Varchar2,80, ParameterDirection.Input, Info.NomBairro)
                ,OracleDataAccess.CreateParameter("P_COD_BAIRRO", OracleDbType.Int32,50, ParameterDirection.Input, Convert.ToInt32(Info.CodBairro))
                ,OracleDataAccess.CreateParameter("P_COD_LOG1", OracleDbType.Int32,50, ParameterDirection.Input, Info.CodLog1)
                ,OracleDataAccess.CreateParameter("P_NUM_LOG1", OracleDbType.Int32,50, ParameterDirection.Input, Info.NumLog1 == "" ? (object)DBNull.Value  : Convert.ToInt32(Info.NumLog1))
                ,OracleDataAccess.CreateParameter("P_COD_LOG2", OracleDbType.Int32,50, ParameterDirection.Input, Info.CodLog2 == "" ? (object)DBNull.Value  : Convert.ToInt32(Info.CodLog2))
                ,OracleDataAccess.CreateParameter("P_LATITUDE", OracleDbType.Varchar2,50, ParameterDirection.Input, Info.Latitude)
                ,OracleDataAccess.CreateParameter("P_LONGITUDE", OracleDbType.Varchar2,50, ParameterDirection.Input, Info.Longitude)
                ,OracleDataAccess.CreateParameter("P_TPO_GEOMETRIA", OracleDbType.Varchar2,100, ParameterDirection.Input, Info.TipoGeometria)};
                OracleDataAccess.ExecuteNonQuery("GEOSIGA.PKG_SEG_CIDADA_CAM_MONITORA.SP_UPDATE", parametros, conn, trans);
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
            OracleDataAccess.ExecuteNonQuery("GEOSIGA.PKG_SEG_CIDADA_CAM_MONITORA.SP_DELETE", parametros);
        }
        public DataTable Listar()
        {
            OracleParameter[] parametros = new OracleParameter[] {
            OracleDataAccess.CreateParameter("P_SEG_CAMERAS_MONITORA", OracleDbType.RefCursor, -1, ParameterDirection.Output, null)};
            DataTable dt = OracleDataAccess.ExecuteDataTable("GEOSIGA.PKG_SEG_CIDADA_CAM_MONITORA.SP_LIST", parametros);
            return dt;
        }

    }
}