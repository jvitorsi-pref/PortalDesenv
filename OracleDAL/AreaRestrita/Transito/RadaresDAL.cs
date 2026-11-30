using Oracle.ManagedDataAccess.Client;
using PortalSiga.Model.AreaRestrita.Transito;
using System;
using System.Data;

namespace PortalSiga.OracleDAL.AreaRestrita.Transito
{
    public class RadaresDAL
    {
        public RadaresInfo Selecionar(string pCodigo)
        {
            OracleParameter[] parametros = new OracleParameter[] {
            OracleDataAccess.CreateParameter("P_ID", OracleDbType.Int32, 20, ParameterDirection.Input, Convert.ToInt32(pCodigo))
            ,OracleDataAccess.CreateParameter("P_MUR_RADARES", OracleDbType.RefCursor, -1, ParameterDirection.Output, null)};
            DataTable dt = OracleDataAccess.ExecuteDataTable("GEOSIGA.PKG_MUR_RADARES.SP_SELECT", parametros);

            if (dt.Rows.Count > 0)
            {
                DataRow dr = dt.Rows[0];
                return new RadaresInfo(dr["ID"].ToString()
                                     , dr["DSC_TIPO"].ToString()
                                     , dr["DSC_ESPECIE"].ToString()
                                     , dr["MAX_KM_HORA"].ToString()
                                     , dr["NUM_REG_IMMETRO"].ToString()
                                     , dr["NUM_SERIE_FABR"].ToString()
                                     , dr["DSC_LOCAL"].ToString()
                                     , dr["COD_LOG1"].ToString()
                                     , dr["NOM_LOG1"].ToString()
                                     , dr["NUM_LOG1"].ToString()
                                     , dr["COD_LOG2"].ToString()
                                     , dr["NOM_LOG2"].ToString()
                                     , dr["IND_SITUACAO"].ToString()
                                     , dr["DTA_INSTALACAO"].ToString()
                                     , dr["DSC_SENTIDO"].ToString()
                                     , dr["DSC_SITE"].ToString()
                                     , dr["DSC_PLANILHA"].ToString()
                                     , dr["NUM_INTERNO"].ToString()
                                     , dr["NUM_FAIXAS"].ToString()
                                     , dr["DSC_TPO_CAMERA"].ToString()
                                     , dr["DSC_MARCA"].ToString()
                                     , dr["DSC_MODELO"].ToString()
                                     , dr["DSC_TPO_FISCALIZACAO"].ToString()
                                     , dr["DSC_ABRANGENCIA"].ToString()
                                     , dr["DSC_LATITUDE"].ToString()
                                     , dr["DSC_LONGITUDE"].ToString()
                                     , null);
            }
            else
            {
                return null;
            }
        }
        public void Incluir(RadaresInfo Info)
        {
            OracleConnection conn = OracleDataAccess.GetOracleConnection();
            conn.Open();
            OracleTransaction trans = conn.BeginTransaction();

            try
            {

                OracleParameter[] parametros = new OracleParameter[] {
                 OracleDataAccess.CreateParameter("P_DSC_TIPO", OracleDbType.Varchar2,100, ParameterDirection.Input, Info.DscTipo)
                ,OracleDataAccess.CreateParameter("P_DSC_ESPECIE", OracleDbType.Varchar2,100, ParameterDirection.Input, Info.DscEspecie)
                ,OracleDataAccess.CreateParameter("P_MAX_KM_HORA", OracleDbType.Varchar2,50, ParameterDirection.Input, Info.MaxKMHora)
                ,OracleDataAccess.CreateParameter("P_NUM_REG_IMMETRO", OracleDbType.Varchar2,100, ParameterDirection.Input, Info.NumRegInmetro)
                ,OracleDataAccess.CreateParameter("P_NUM_SERIE_FABR", OracleDbType.Varchar2,100, ParameterDirection.Input, Info.NumSerieFabr)
                ,OracleDataAccess.CreateParameter("P_DSC_LOCAL", OracleDbType.Varchar2,500, ParameterDirection.Input, Info.DscLocal)
                ,OracleDataAccess.CreateParameter("P_COD_LOG1", OracleDbType.Int32,20, ParameterDirection.Input, Info.CodLog1 == "" ? (object)DBNull.Value :Convert.ToInt32(Info.CodLog1))
                ,OracleDataAccess.CreateParameter("P_NOM_LOG1", OracleDbType.Varchar2,100, ParameterDirection.Input, Info.NomLog1)
                ,OracleDataAccess.CreateParameter("P_NUM_LOG1", OracleDbType.Int32,20, ParameterDirection.Input,Info.NumLog1 == "" ? (object)DBNull.Value :Convert.ToInt32(Info.NumLog1))
                ,OracleDataAccess.CreateParameter("P_COD_LOG2", OracleDbType.Int32,20, ParameterDirection.Input, Info.CodLog2 == "" ? (object)DBNull.Value :Convert.ToInt32(Info.CodLog2))
                ,OracleDataAccess.CreateParameter("P_NOM_LOG2", OracleDbType.Varchar2,20, ParameterDirection.Input, Info.NomLog2)
                ,OracleDataAccess.CreateParameter("P_IND_SITUACAO", OracleDbType.Varchar2,100, ParameterDirection.Input, Info.IndSituacao)
                ,OracleDataAccess.CreateParameter("P_DTA_INSTALACAO", OracleDbType.Date,30, ParameterDirection.Input, Info.DtaInstalacao == "" ? (object)DBNull.Value : Convert.ToDateTime(Info.DtaInstalacao))
                ,OracleDataAccess.CreateParameter("P_DSC_SENTIDO", OracleDbType.Varchar2,500, ParameterDirection.Input, Info.DscSentido)
                ,OracleDataAccess.CreateParameter("P_DSC_SITE", OracleDbType.Varchar2,255, ParameterDirection.Input, Info.DscSite)
                ,OracleDataAccess.CreateParameter("P_DSC_PLANILHA", OracleDbType.Varchar2,150, ParameterDirection.Input, Info.Planilha)
                ,OracleDataAccess.CreateParameter("P_NUM_INTERNO", OracleDbType.Int32,20, ParameterDirection.Input, Info.NumInterno == "" ? (object)DBNull.Value :Convert.ToInt32(Info.NumInterno))
                ,OracleDataAccess.CreateParameter("P_NUM_FAIXAS", OracleDbType.Int32,20, ParameterDirection.Input, Info.NumFaixas == "" ? (object)DBNull.Value :Convert.ToInt32(Info.NumFaixas))

                ,OracleDataAccess.CreateParameter("P_DSC_TPO_CAMERA", OracleDbType.Varchar2,50, ParameterDirection.Input, Info.DscTpoCamera)
                ,OracleDataAccess.CreateParameter("P_DSC_MARCA", OracleDbType.Varchar2,50, ParameterDirection.Input, Info.DscMarca)
                ,OracleDataAccess.CreateParameter("P_DSC_MODELO", OracleDbType.Varchar2,50, ParameterDirection.Input, Info.DscModelo)
                ,OracleDataAccess.CreateParameter("P_DSC_TPO_FISCALIZACAO", OracleDbType.Varchar2,100, ParameterDirection.Input, Info.DscTpoFiscalizacao)
                ,OracleDataAccess.CreateParameter("P_DSC_ABRANGENCIA", OracleDbType.Varchar2,500, ParameterDirection.Input, Info.DscAbrangencia)
                
                ,OracleDataAccess.CreateParameter("P_DSC_LATITUDE", OracleDbType.Varchar2,500, ParameterDirection.Input, Info.DscLatitude)
                ,OracleDataAccess.CreateParameter("P_DSC_LONGITUDE", OracleDbType.Varchar2,500, ParameterDirection.Input, Info.DscLongitude)
                ,OracleDataAccess.CreateParameter("P_TPO_GEOMETRIA", OracleDbType.Varchar2, 150, ParameterDirection.Input,Info.TipoGeometria)};
                OracleDataAccess.ExecuteNonQuery("GEOSIGA.PKG_MUR_RADARES.SP_INSERT", parametros, conn, trans);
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
        public void Alterar(RadaresInfo Info)
        {
            
            OracleConnection conn = OracleDataAccess.GetOracleConnection();
            conn.Open();
            OracleTransaction trans = conn.BeginTransaction();

            try
            {
                OracleParameter[] parametros = new OracleParameter[] {
                OracleDataAccess.CreateParameter("P_ID",                    OracleDbType.Int32,150, ParameterDirection.Input, Convert.ToInt32(Info.Id))
                ,OracleDataAccess.CreateParameter("P_DSC_TIPO", OracleDbType.Varchar2,100, ParameterDirection.Input, Info.DscTipo)
                ,OracleDataAccess.CreateParameter("P_DSC_ESPECIE", OracleDbType.Varchar2,100, ParameterDirection.Input, Info.DscEspecie)
                ,OracleDataAccess.CreateParameter("P_MAX_KM_HORA", OracleDbType.Varchar2,50, ParameterDirection.Input, Info.MaxKMHora)
                ,OracleDataAccess.CreateParameter("P_NUM_REG_IMMETRO", OracleDbType.Varchar2,100, ParameterDirection.Input, Info.NumRegInmetro)
                ,OracleDataAccess.CreateParameter("P_NUM_SERIE_FABR", OracleDbType.Varchar2,100, ParameterDirection.Input, Info.NumSerieFabr)
                ,OracleDataAccess.CreateParameter("P_DSC_LOCAL", OracleDbType.Varchar2,500, ParameterDirection.Input, Info.DscLocal)
                ,OracleDataAccess.CreateParameter("P_COD_LOG1", OracleDbType.Int32,20, ParameterDirection.Input, Info.CodLog1 == "" ? (object)DBNull.Value :Convert.ToInt32(Info.CodLog1))
                ,OracleDataAccess.CreateParameter("P_NOM_LOG1", OracleDbType.Varchar2,100, ParameterDirection.Input, Info.NomLog1)
                ,OracleDataAccess.CreateParameter("P_NUM_LOG1", OracleDbType.Int32,20, ParameterDirection.Input,Info.NumLog1 == "" ? (object)DBNull.Value :Convert.ToInt32(Info.NumLog1))
                ,OracleDataAccess.CreateParameter("P_COD_LOG2", OracleDbType.Int32,20, ParameterDirection.Input, Info.CodLog2 == "" ? (object)DBNull.Value :Convert.ToInt32(Info.CodLog2))
                ,OracleDataAccess.CreateParameter("P_NOM_LOG2", OracleDbType.Varchar2,20, ParameterDirection.Input, Info.NomLog2)
                ,OracleDataAccess.CreateParameter("P_IND_SITUACAO", OracleDbType.Varchar2,100, ParameterDirection.Input, Info.IndSituacao)
                ,OracleDataAccess.CreateParameter("P_DTA_INSTALACAO", OracleDbType.Date,30, ParameterDirection.Input, Info.DtaInstalacao == "" ? (object)DBNull.Value : Convert.ToDateTime(Info.DtaInstalacao))
                ,OracleDataAccess.CreateParameter("P_DSC_SENTIDO", OracleDbType.Varchar2,500, ParameterDirection.Input, Info.DscSentido)
                ,OracleDataAccess.CreateParameter("P_DSC_SITE", OracleDbType.Varchar2,255, ParameterDirection.Input, Info.DscSite)
                ,OracleDataAccess.CreateParameter("P_DSC_PLANILHA", OracleDbType.Varchar2,150, ParameterDirection.Input, Info.Planilha)
                ,OracleDataAccess.CreateParameter("P_NUM_INTERNO", OracleDbType.Int32,20, ParameterDirection.Input, Info.NumInterno == "" ? (object)DBNull.Value :Convert.ToInt32(Info.NumInterno))
                ,OracleDataAccess.CreateParameter("P_NUM_FAIXAS", OracleDbType.Int32,20, ParameterDirection.Input, Info.NumFaixas == "" ? (object)DBNull.Value :Convert.ToInt32(Info.NumFaixas))

                ,OracleDataAccess.CreateParameter("P_DSC_TPO_CAMERA", OracleDbType.Varchar2,50, ParameterDirection.Input, Info.DscTpoCamera)
                ,OracleDataAccess.CreateParameter("P_DSC_MARCA", OracleDbType.Varchar2,50, ParameterDirection.Input, Info.DscMarca)
                ,OracleDataAccess.CreateParameter("P_DSC_MODELO", OracleDbType.Varchar2,50, ParameterDirection.Input, Info.DscModelo)
                ,OracleDataAccess.CreateParameter("P_DSC_TPO_FISCALIZACAO", OracleDbType.Varchar2,100, ParameterDirection.Input, Info.DscTpoFiscalizacao)
                ,OracleDataAccess.CreateParameter("P_DSC_ABRANGENCIA", OracleDbType.Varchar2,500, ParameterDirection.Input, Info.DscAbrangencia)

                ,OracleDataAccess.CreateParameter("P_DSC_LATITUDE", OracleDbType.Varchar2,500, ParameterDirection.Input, Info.DscLatitude)
                ,OracleDataAccess.CreateParameter("P_DSC_LONGITUDE", OracleDbType.Varchar2,500, ParameterDirection.Input, Info.DscLongitude)
                ,OracleDataAccess.CreateParameter("P_TPO_GEOMETRIA", OracleDbType.Varchar2, 150, ParameterDirection.Input,Info.TipoGeometria)};
                
                OracleDataAccess.ExecuteNonQuery("GEOSIGA.PKG_MUR_RADARES.SP_UPDATE", parametros, conn, trans);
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
            OracleDataAccess.CreateParameter("P_MUR_RADARES", OracleDbType.RefCursor, -1, ParameterDirection.Output, null)};
            DataTable dt = OracleDataAccess.ExecuteDataTable("GEOSIGA.PKG_MUR_RADARES.SP_LIST", parametros);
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
                OracleDataAccess.ExecuteNonQuery("GEOSIGA.PKG_MUR_RADARES.SP_DELETE", parametros, conn, trans);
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