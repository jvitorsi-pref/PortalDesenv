using Oracle.ManagedDataAccess.Client;
using PortalSiga.Model.AreaRestrita.Transito;
using PortalSiga.OracleDAL;
using System;
using System.Data;

namespace PortalSiga.OracleDAL.AreaRestrita.Transito
{
    public class ContagemVeicularDAL
    {
        public ContagemVeicularInfo Selecionar(string pCodigo)
        {
            OracleParameter[] parametros = new OracleParameter[] {
            OracleDataAccess.CreateParameter("P_ID", OracleDbType.Int32, 20, ParameterDirection.Input, Convert.ToInt32(pCodigo))
            ,OracleDataAccess.CreateParameter("P_MUR_CONTAGEM_VEICULAR", OracleDbType.RefCursor, -1, ParameterDirection.Output, null)};
            DataTable dt = OracleDataAccess.ExecuteDataTable("GEOSIGA.PKG_MUR_CONTAGEM_VEICULAR.SP_SELECT", parametros);

            if (dt.Rows.Count > 0)
            {
                DataRow dr = dt.Rows[0];
                return new ContagemVeicularInfo(dr["ID"].ToString()
                                            , dr["DSC_POSTOS"].ToString()
                                            , dr["DSC_LOCAL"].ToString()
                                            , dr["DSC_COMPLEMENTO"].ToString()
                                            , dr["NUM_TOTAL_AUTO"].ToString()
                                            , dr["NUM_TOTAL_MOTO"].ToString()
                                            , dr["NUM_TOTAL_CAMI"].ToString()
                                            , dr["NUM_TOTAL_ONIB"].ToString()
                                            , dr["NUM_TOTAL"].ToString()
                                            , dr["DSC_PERIODO"].ToString()
                                            , dr["DSC_LINK_PLANILHA"].ToString()
                                            , dr["DTA_CONTAGEM"].ToString()
                                            , dr["COD_LOGRADOURO1"].ToString()
                                            , dr["NOM_LOGRADOURO1"].ToString()
                                            , dr["NUM_LOGRADOURO1"].ToString()
                                            , dr["DSC_LATITUDE"].ToString()
                                            , dr["DSC_LONGITUDE"].ToString()
                                            , dr["COD_LOGRADOURO2"].ToString()
                                            , dr["NOM_LOGRADOURO2"].ToString()
                                            , dr["NUM_TOTAL_BICICLETA"].ToString()
                                            , null);
            }
            else
            {
                return null;
            }
        }

        public void Incluir(ContagemVeicularInfo Info)
        {
            OracleConnection conn = OracleDataAccess.GetOracleConnection();
            conn.Open();
            OracleTransaction trans = conn.BeginTransaction();

            try
            {
                OracleParameter[] parametros = new OracleParameter[] {
                OracleDataAccess.CreateParameter("P_DSC_POSTOS", OracleDbType.Varchar2,50, ParameterDirection.Input, Info.DscPostos)
                ,OracleDataAccess.CreateParameter("P_DSC_LOCAL", OracleDbType.Varchar2,120, ParameterDirection.Input, Info.DscLocal)
                ,OracleDataAccess.CreateParameter("P_DSC_COMPLEMENTO", OracleDbType.Varchar2,100, ParameterDirection.Input, Info.DscComplemento)
                ,OracleDataAccess.CreateParameter("P_NUM_TOTAL_AUTO", OracleDbType.Int32,20, ParameterDirection.Input, Convert.ToInt32(Info.TotCarro))
                ,OracleDataAccess.CreateParameter("P_NUM_TOTAL_MOTO", OracleDbType.Int32,20, ParameterDirection.Input, Convert.ToInt32(Info.TotMoto))
                ,OracleDataAccess.CreateParameter("P_NUM_TOTAL_CAMI", OracleDbType.Int32,20, ParameterDirection.Input,Convert.ToInt32(Info.TotCaminhao))
                ,OracleDataAccess.CreateParameter("P_NUM_TOTAL_ONIB", OracleDbType.Int32,20, ParameterDirection.Input,Convert.ToInt32(Info.TotOnibus))
                ,OracleDataAccess.CreateParameter("P_NUM_TOTAL", OracleDbType.Int32,20, ParameterDirection.Input,Convert.ToInt32(Info.TotTotal))
                ,OracleDataAccess.CreateParameter("P_DSC_PERIODO", OracleDbType.Varchar2,20, ParameterDirection.Input, Info.Periodo)
                ,OracleDataAccess.CreateParameter("P_DSC_LINK_PLANILHA", OracleDbType.Varchar2,150, ParameterDirection.Input, Info.Planilha)
                ,OracleDataAccess.CreateParameter("P_DTA_CONTAGEM", OracleDbType.Varchar2,30, ParameterDirection.Input, Info.Data)
                ,OracleDataAccess.CreateParameter("P_COD_LOGRADOURO1", OracleDbType.Int32,20, ParameterDirection.Input, Convert.ToInt32(Info.CodLogradouro1))
                ,OracleDataAccess.CreateParameter("P_NUM_LOGRADOURO1", OracleDbType.Int32,20, ParameterDirection.Input, Info.NumLogradouro1 == "" ? (object)DBNull.Value :Convert.ToInt32(Info.NumLogradouro1))
                ,OracleDataAccess.CreateParameter("P_DSC_LATITUDE", OracleDbType.Varchar2,50, ParameterDirection.Input, Info.Latitude)
                ,OracleDataAccess.CreateParameter("P_DSC_LONGITUDE", OracleDbType.Varchar2,50, ParameterDirection.Input, Info.Longitude)
                ,OracleDataAccess.CreateParameter("P_COD_LOGRADOURO2", OracleDbType.Int32,20, ParameterDirection.Input, Info.CodLogradouro2 == "" ? (object)DBNull.Value :Convert.ToInt32(Info.CodLogradouro2))
                ,OracleDataAccess.CreateParameter("P_NUM_TOTAL_BICICLETA", OracleDbType.Int32,20, ParameterDirection.Input, Convert.ToInt32(Info.NumTotalBicicleta))
                ,OracleDataAccess.CreateParameter("P_TPO_GEOMETRIA", OracleDbType.Varchar2, 150, ParameterDirection.Input,Info.TipoGeometria)};
                OracleDataAccess.ExecuteNonQuery("GEOSIGA.PKG_MUR_CONTAGEM_VEICULAR.SP_INSERT", parametros, conn, trans);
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
        public void Alterar(ContagemVeicularInfo Info)
        {
            OracleConnection conn = OracleDataAccess.GetOracleConnection();
            conn.Open();
            OracleTransaction trans = conn.BeginTransaction();

            try
            {
                OracleParameter[] parametros = new OracleParameter[] {
                OracleDataAccess.CreateParameter("P_ID", OracleDbType.Int32, 500, ParameterDirection.Input, Convert.ToInt32(Info.Id))
                ,OracleDataAccess.CreateParameter("P_DSC_POSTOS", OracleDbType.Varchar2,50, ParameterDirection.Input, Info.DscPostos)
                ,OracleDataAccess.CreateParameter("P_DSC_LOCAL", OracleDbType.Varchar2,120, ParameterDirection.Input, Info.DscLocal)
                ,OracleDataAccess.CreateParameter("P_DSC_COMPLEMENTO", OracleDbType.Varchar2,100, ParameterDirection.Input, Info.DscComplemento)
                ,OracleDataAccess.CreateParameter("P_NUM_TOTAL_AUTO", OracleDbType.Int32,20, ParameterDirection.Input, Convert.ToInt32(Info.TotCarro))
                ,OracleDataAccess.CreateParameter("P_NUM_TOTAL_MOTO", OracleDbType.Int32,20, ParameterDirection.Input, Convert.ToInt32(Info.TotMoto))
                ,OracleDataAccess.CreateParameter("P_NUM_TOTAL_CAMI", OracleDbType.Int32,20, ParameterDirection.Input,Convert.ToInt32(Info.TotCaminhao))
                ,OracleDataAccess.CreateParameter("P_NUM_TOTAL_ONIB", OracleDbType.Int32,20, ParameterDirection.Input,Convert.ToInt32(Info.TotOnibus))
                ,OracleDataAccess.CreateParameter("P_NUM_TOTAL", OracleDbType.Int32,20, ParameterDirection.Input,Convert.ToInt32(Info.TotTotal))
                ,OracleDataAccess.CreateParameter("P_DSC_PERIODO", OracleDbType.Varchar2,20, ParameterDirection.Input, Info.Periodo)
                ,OracleDataAccess.CreateParameter("P_DSC_LINK_PLANILHA", OracleDbType.Varchar2,150, ParameterDirection.Input, Info.Planilha)
                ,OracleDataAccess.CreateParameter("P_DTA_CONTAGEM", OracleDbType.Varchar2,30, ParameterDirection.Input, Info.Data)
                ,OracleDataAccess.CreateParameter("P_COD_LOGRADOURO1", OracleDbType.Int32,20, ParameterDirection.Input, Convert.ToInt32(Info.CodLogradouro1))
                ,OracleDataAccess.CreateParameter("P_NUM_LOGRADOURO1", OracleDbType.Int32,20, ParameterDirection.Input, Info.NumLogradouro1 == "" ? (object)DBNull.Value :Convert.ToInt32(Info.NumLogradouro1))
                ,OracleDataAccess.CreateParameter("P_DSC_LATITUDE", OracleDbType.Varchar2,50, ParameterDirection.Input, Info.Latitude)
                ,OracleDataAccess.CreateParameter("P_DSC_LONGITUDE", OracleDbType.Varchar2,50, ParameterDirection.Input, Info.Longitude)
                ,OracleDataAccess.CreateParameter("P_COD_LOGRADOURO2", OracleDbType.Int32,20, ParameterDirection.Input, Info.CodLogradouro2 == "" ? (object)DBNull.Value :Convert.ToInt32(Info.CodLogradouro2))
                ,OracleDataAccess.CreateParameter("P_NUM_TOTAL_BICICLETA", OracleDbType.Int32,20, ParameterDirection.Input, Convert.ToInt32(Info.NumTotalBicicleta))
                ,OracleDataAccess.CreateParameter("P_TPO_GEOMETRIA", OracleDbType.Varchar2, 150, ParameterDirection.Input,Info.TipoGeometria)};
                OracleDataAccess.ExecuteNonQuery("GEOSIGA.PKG_MUR_CONTAGEM_VEICULAR.SP_UPDATE", parametros, conn, trans);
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

        public DataTable Pesquisar(string pCodigo)
        {
            OracleParameter[] parametros = new OracleParameter[] {
            OracleDataAccess.CreateParameter("P_NOME", OracleDbType.Varchar2, 150, ParameterDirection.Input,(pCodigo))
            ,OracleDataAccess.CreateParameter("P_MUR_CONTAGEM_VEICULAR", OracleDbType.RefCursor, -1, ParameterDirection.Output, null)};
            DataTable dt = OracleDataAccess.ExecuteDataTable("GEOSIGA.PKG_MUR_CONTAGEM_VEICULAR.SP_SEARCH", parametros);

            return dt;
        }

        public DataTable Listar()
        {
            OracleParameter[] parametros = new OracleParameter[] {
            OracleDataAccess.CreateParameter("P_MUR_CONTAGEM_VEICULAR", OracleDbType.RefCursor, -1, ParameterDirection.Output, null)};
            DataTable dt = OracleDataAccess.ExecuteDataTable("GEOSIGA.PKG_MUR_CONTAGEM_VEICULAR.SP_LIST", parametros);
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
                OracleDataAccess.ExecuteNonQuery("GEOSIGA.PKG_MUR_CONTAGEM_VEICULAR.SP_DELETE", parametros, conn, trans);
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