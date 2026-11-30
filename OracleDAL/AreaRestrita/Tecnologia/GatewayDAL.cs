using Oracle.ManagedDataAccess.Client;
using PortalSiga.Model.AreaRestrita.Tecnologia;
using PortalSiga.OracleDAL;
using System;
using System.Data;

namespace PortalSiga.OracleDAL.AreaRestrita.Tecnologia
{
    public class GatewayDAL
    {
        public GatewayInfo Selecionar(string pCodigo)
        {
            OracleParameter[] parametros = new OracleParameter[] {
            OracleDataAccess.CreateParameter("P_ID", OracleDbType.Int32,100, ParameterDirection.Input, Convert.ToInt32(pCodigo))
            ,OracleDataAccess.CreateParameter("P_TEC_GATEWAY", OracleDbType.RefCursor, -1, ParameterDirection.Output, null)};
            DataTable dtInfo = OracleDataAccess.ExecuteDataTable("GEOSIGA.PKG_TEC_GATEWAY.SP_SELECT", parametros);

            if (dtInfo.Rows.Count > 0)
            {
                DataRow drInfo = dtInfo.Rows[0];
                return new GatewayInfo(drInfo["ID"].ToString()
                                     , drInfo["COD_GATEWAY"].ToString()
                                     , drInfo["LATITUDE"].ToString()
                                     , drInfo["LONGITUDE"].ToString()
                                     , drInfo["COD_LOG1"].ToString()
                                     , drInfo["COD_LOG2"].ToString()
                                     , drInfo["NOM_LOG1"].ToString()
                                     , drInfo["NOM_LOG2"].ToString()
                                     , drInfo["NUM_LOG1"].ToString()
                                     , drInfo["COD_BAIRRO"].ToString()
                                     , null);
            }
            else
            {
                return null;
            }
        }
        public void Incluir(GatewayInfo Info)
        {
            OracleConnection conn = OracleDataAccess.GetOracleConnection();
            conn.Open();
            OracleTransaction trans = conn.BeginTransaction();

            try
            {
                OracleParameter[] parametros = new OracleParameter[] {
                  OracleDataAccess.CreateParameter("P_COD_GATEWAY", OracleDbType.Int32,100, ParameterDirection.Input, Convert.ToInt32(Info.CodGateway))
                , OracleDataAccess.CreateParameter("P_DSC_LATITUDE", OracleDbType.Varchar2,1000, ParameterDirection.Input, Info.Latitude)
                , OracleDataAccess.CreateParameter("P_DSC_LONGITUDE", OracleDbType.Varchar2,1000, ParameterDirection.Input, Info.Longitude)
                , OracleDataAccess.CreateParameter("P_COD_LOG1", OracleDbType.Int32,50, ParameterDirection.Input, Convert.ToInt32(Info.CodLog1))
                , OracleDataAccess.CreateParameter("P_COD_LOG2", OracleDbType.Int32,50, ParameterDirection.Input, Info.CodLog2 == "" ? (object)DBNull.Value : Convert.ToInt32(Info.CodLog2))
                , OracleDataAccess.CreateParameter("P_NUM_LOG1", OracleDbType.Int32,50, ParameterDirection.Input, Info.NumLog1 == "" ? (object)DBNull.Value : Convert.ToInt32(Info.NumLog1))
                , OracleDataAccess.CreateParameter("P_COD_BAIRRO", OracleDbType.Int32,50, ParameterDirection.Input, Convert.ToInt32(Info.CodBairro))
                , OracleDataAccess.CreateParameter("P_TPO_GEOMETRIA", OracleDbType.Varchar2, 150, ParameterDirection.Input, Info.TpoGeometria)};
                OracleDataAccess.ExecuteNonQuery("GEOSIGA.PKG_TEC_GATEWAY.SP_INSERT", parametros, conn, trans);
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
        public void Alterar(GatewayInfo Info)
        {
            OracleConnection conn = OracleDataAccess.GetOracleConnection();
            conn.Open();
            OracleTransaction trans = conn.BeginTransaction();

            try
            {
                OracleParameter[] parametros = new OracleParameter[] {
                  OracleDataAccess.CreateParameter("P_ID", OracleDbType.Int32,50, ParameterDirection.Input, Convert.ToInt32(Info.ID))
                , OracleDataAccess.CreateParameter("P_COD_GATEWAY", OracleDbType.Int32,100, ParameterDirection.Input, Convert.ToInt32(Info.CodGateway))
                , OracleDataAccess.CreateParameter("P_DSC_LATITUDE", OracleDbType.Varchar2,1000, ParameterDirection.Input, Info.Latitude)
                , OracleDataAccess.CreateParameter("P_DSC_LONGITUDE", OracleDbType.Varchar2,1000, ParameterDirection.Input, Info.Longitude)
                , OracleDataAccess.CreateParameter("P_COD_LOG1", OracleDbType.Int32,50, ParameterDirection.Input, Convert.ToInt32(Info.CodLog1))
                , OracleDataAccess.CreateParameter("P_COD_LOG2", OracleDbType.Int32,50, ParameterDirection.Input, Info.CodLog2 == "" ? (object)DBNull.Value : Convert.ToInt32(Info.CodLog2))
                , OracleDataAccess.CreateParameter("P_NUM_LOG1", OracleDbType.Int32,50, ParameterDirection.Input, Info.NumLog1 == "" ? (object)DBNull.Value : Convert.ToInt32(Info.NumLog1))
                , OracleDataAccess.CreateParameter("P_COD_BAIRRO", OracleDbType.Int32,50, ParameterDirection.Input, Convert.ToInt32(Info.CodBairro))
                , OracleDataAccess.CreateParameter("P_TPO_GEOMETRIA", OracleDbType.Varchar2, 150, ParameterDirection.Input, Info.TpoGeometria)};
                OracleDataAccess.ExecuteNonQuery("GEOSIGA.PKG_TEC_GATEWAY.SP_UPDATE", parametros, conn, trans);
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
                OracleDataAccess.ExecuteNonQuery("GEOSIGA.PKG_TEC_GATEWAY.SP_DELETE", parametros, conn, trans);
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
            OracleDataAccess.CreateParameter("P_TEC_GATEWAY", OracleDbType.RefCursor, -1, ParameterDirection.Output, null)};
            DataTable dt = OracleDataAccess.ExecuteDataTable("GEOSIGA.PKG_TEC_GATEWAY.SP_LIST", parametros);
            return dt;
        }
    }
}