using Oracle.ManagedDataAccess.Client;
using PortalSiga.Model.AreaRestrita.Tecnologia;
using PortalSiga.OracleDAL;
using System;
using System.Data;

namespace PortalSiga.OracleDAL.AreaRestrita.Tecnologia
{
    public class FluviometroDAL
    {
        public FluviometroInfo Selecionar(string pCodigo)
        {
            OracleParameter[] parametros = new OracleParameter[] {
            OracleDataAccess.CreateParameter("P_ID", OracleDbType.Int32,100, ParameterDirection.Input, Convert.ToInt32(pCodigo))
           ,OracleDataAccess.CreateParameter("P_TEC_FLUVIOMETROS", OracleDbType.RefCursor, -1, ParameterDirection.Output, null)};
            DataTable dtInfo = OracleDataAccess.ExecuteDataTable("GEOSIGA.PKG_TEC_FLUVIOMETROS.SP_SELECT", parametros);

            if (dtInfo.Rows.Count > 0)
            {
                DataRow drInfo = dtInfo.Rows[0];
                return new FluviometroInfo(drInfo["ID"].ToString()
                                          , drInfo["COD_FLUVIOMETRO"].ToString()
                                          , null
                                          , drInfo["DSC_LATITUDE"].ToString()
                                          , drInfo["DSC_LONGITUDE"].ToString()
                                          , drInfo["COD_LOGRADOURO1"].ToString()
                                          , drInfo["NOM_LOG1"].ToString()
                                          , drInfo["NUM_LOGRADOURO1"].ToString()
                                          , drInfo["COD_LOGRADOURO2"].ToString()
                                          , drInfo["NOM_LOG2"].ToString()
                                          , null
                                        );
            }
            else
            {
                return null;
            }
        }
        public void Incluir(FluviometroInfo Info)
        {
            OracleConnection conn = OracleDataAccess.GetOracleConnection();
            conn.Open();
            OracleTransaction trans = conn.BeginTransaction();

            try
            {
                OracleParameter[] parametros = new OracleParameter[] {
                OracleDataAccess.CreateParameter("P_COD_FLUVIOMETRO", OracleDbType.Varchar2,254, ParameterDirection.Input, Info.CodFluviometro)
               ,OracleDataAccess.CreateParameter("P_DSC_ENDERECO", OracleDbType.Varchar2,254, ParameterDirection.Input, Info.DscEndereco)
               ,OracleDataAccess.CreateParameter("P_DSC_LATITUDE", OracleDbType.Varchar2,50, ParameterDirection.Input, Info.Latitude)
               ,OracleDataAccess.CreateParameter("P_DSC_LONGITUDE", OracleDbType.Varchar2,50, ParameterDirection.Input, Info.Longitude)
               ,OracleDataAccess.CreateParameter("P_COD_LOG1", OracleDbType.Int32,50, ParameterDirection.Input, Info.CodLog1)
               ,OracleDataAccess.CreateParameter("P_COD_LOG2", OracleDbType.Int32,50, ParameterDirection.Input, Info.CodLog2 == "" ? 0 : Convert.ToInt32(Info.CodLog2))
               ,OracleDataAccess.CreateParameter("P_NUM_LOG1", OracleDbType.Int32,50, ParameterDirection.Input, Info.NumLog1 == "" ? 0 : Convert.ToInt32(Info.NumLog1))
               ,OracleDataAccess.CreateParameter("P_TPO_GEOMETRIA", OracleDbType.Varchar2,100, ParameterDirection.Input, Info.TipoGeometria)};
                OracleDataAccess.ExecuteNonQuery("GEOSIGA.PKG_TEC_FLUVIOMETROS.SP_INSERT", parametros, conn, trans);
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
        public void Alterar(FluviometroInfo Info)
        {
            OracleConnection conn = OracleDataAccess.GetOracleConnection();
            conn.Open();
            OracleTransaction trans = conn.BeginTransaction();

            try
            {
                OracleParameter[] parametros = new OracleParameter[] {
                OracleDataAccess.CreateParameter("P_ID", OracleDbType.Int32,50, ParameterDirection.Input, Convert.ToInt32(Info.ID))
               ,OracleDataAccess.CreateParameter("P_COD_FLUVIOMETRO", OracleDbType.Varchar2,254, ParameterDirection.Input, Info.CodFluviometro)
               ,OracleDataAccess.CreateParameter("P_DSC_ENDERECO", OracleDbType.Varchar2,254, ParameterDirection.Input, Info.DscEndereco)
               ,OracleDataAccess.CreateParameter("P_DSC_LATITUDE", OracleDbType.Varchar2,50, ParameterDirection.Input, Info.Latitude)
               ,OracleDataAccess.CreateParameter("P_DSC_LONGITUDE", OracleDbType.Varchar2,50, ParameterDirection.Input, Info.Longitude)
               ,OracleDataAccess.CreateParameter("P_COD_LOG1", OracleDbType.Int32,50, ParameterDirection.Input, Info.CodLog1)
               ,OracleDataAccess.CreateParameter("P_COD_LOG2", OracleDbType.Int32,50, ParameterDirection.Input, Info.CodLog2 == "" ? 0 : Convert.ToInt32(Info.CodLog2))
               ,OracleDataAccess.CreateParameter("P_NUM_LOG1", OracleDbType.Int32,50, ParameterDirection.Input, Info.NumLog1 == "" ? 0 : Convert.ToInt32(Info.NumLog1))
               ,OracleDataAccess.CreateParameter("P_TPO_GEOMETRIA", OracleDbType.Varchar2,100, ParameterDirection.Input, Info.TipoGeometria)};
                OracleDataAccess.ExecuteNonQuery("GEOSIGA.PKG_TEC_FLUVIOMETROS.SP_UPDATE", parametros, conn, trans);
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
            OracleDataAccess.ExecuteNonQuery("GEOSIGA.PKG_TEC_FLUVIOMETROS.SP_DELETE", parametros);
        }
        public DataTable Listar()
        {
            OracleParameter[] parametros = new OracleParameter[] {
            OracleDataAccess.CreateParameter("P_TEC_FLUVIOMETROS", OracleDbType.RefCursor, -1, ParameterDirection.Output, null)};
            DataTable dt = OracleDataAccess.ExecuteDataTable("GEOSIGA.PKG_TEC_FLUVIOMETROS.SP_LIST", parametros);
            return dt;
        }
    }
}