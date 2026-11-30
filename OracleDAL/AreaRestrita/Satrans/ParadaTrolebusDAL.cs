using Oracle.ManagedDataAccess.Client;
using PortalSiga.Model.AreaRestrita.Satrans;
using PortalSiga.OracleDAL;
using System;
using System.Data;

namespace PortalsSiga.OracleDAL.AreaRestrita.Satrans
{
    public class ParadaTrolebusDAL
    {
        public ParadaTrolebusInfo Selecionar(string pCodigo)
        {
            OracleParameter[] parametros = new OracleParameter[] {
            OracleDataAccess.CreateParameter("P_ID", OracleDbType.Int32, 20, ParameterDirection.Input, Convert.ToInt32(pCodigo))
            ,OracleDataAccess.CreateParameter("P_MUR_PARADA_TROLEBUS", OracleDbType.RefCursor, -1, ParameterDirection.Output, null)};
            DataTable dt = OracleDataAccess.ExecuteDataTable("GEOSIGA.PKG_MUR_PARADA_TROLEBUS.SP_SELECT", parametros);

            if (dt.Rows.Count > 0)
            {
                DataRow dr = dt.Rows[0];
                return new ParadaTrolebusInfo(dr["ID"].ToString()
                                            , dr["NOM_PARADA"].ToString()
                                            , dr["NUM_LINHAS"].ToString()
                                            , dr["DSC_LINHAS"].ToString()
                                            , dr["DSC_LINK_SITE"].ToString()
                                            , dr["DSC_SENTIDO"].ToString()
                                            , dr["COD_LOGRADOURO"].ToString()
                                            , dr["NUM_LOGRADOURO"].ToString()
                                            , dr["NOM_LOGRADOURO"].ToString()
                                            , dr["DSC_LATITUDE"].ToString()
                                            , dr["DSC_LONGITUDE"].ToString()
                                            , null);
            }
            else
            {
                return null;
            }
        }

        public void Incluir(ParadaTrolebusInfo Info)
        {
            OracleConnection conn = OracleDataAccess.GetOracleConnection();
            conn.Open();
            OracleTransaction trans = conn.BeginTransaction();

            try
            {
                OracleParameter[] parametros = new OracleParameter[] {
                OracleDataAccess.CreateParameter("P_NOM_PARADA", OracleDbType.Varchar2,254, ParameterDirection.Input, Info.NomParada)
                ,OracleDataAccess.CreateParameter("P_NUM_LINHAS", OracleDbType.Varchar2,254, ParameterDirection.Input, Info.NumLinhas)
                ,OracleDataAccess.CreateParameter("P_DSC_LINHAS", OracleDbType.Varchar2,254, ParameterDirection.Input, Info.DscLinhas)
                ,OracleDataAccess.CreateParameter("P_DSC_LINK_SITE", OracleDbType.Varchar2,120, ParameterDirection.Input, Info.DscLink)
                ,OracleDataAccess.CreateParameter("P_DSC_SENTIDO", OracleDbType.Varchar2,150, ParameterDirection.Input, Info.DscSentido)
                ,OracleDataAccess.CreateParameter("P_COD_LOGRADOURO", OracleDbType.Int32,20, ParameterDirection.Input, Convert.ToInt32(Info.CodLogradouro))
                ,OracleDataAccess.CreateParameter("P_NOM_LOGRADOURO", OracleDbType.Varchar2,254, ParameterDirection.Input, Info.NomLogradouro)
                ,OracleDataAccess.CreateParameter("P_NUM_LOGRADOURO", OracleDbType.Int32,20, ParameterDirection.Input, Convert.ToInt32(Info.NumLogradouro))
                ,OracleDataAccess.CreateParameter("P_DSC_LATITUDE", OracleDbType.Varchar2,50, ParameterDirection.Input, Info.Latitude)
                ,OracleDataAccess.CreateParameter("P_DSC_LONGITUDE", OracleDbType.Varchar2,50, ParameterDirection.Input, Info.Longitude)
                ,OracleDataAccess.CreateParameter("P_TPO_GEOMETRIA", OracleDbType.Varchar2, 150, ParameterDirection.Input,Info.TipoGeometria)};
                OracleDataAccess.ExecuteNonQuery("GEOSIGA.PKG_MUR_PARADA_TROLEBUS.SP_INSERT", parametros, conn, trans);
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
        public void Alterar(ParadaTrolebusInfo Info)
        {
            OracleConnection conn = OracleDataAccess.GetOracleConnection();
            conn.Open();
            OracleTransaction trans = conn.BeginTransaction();

            try
            {
                OracleParameter[] parametros = new OracleParameter[] {
                 OracleDataAccess.CreateParameter("P_ID",                    OracleDbType.Int32,150, ParameterDirection.Input, Convert.ToInt32(Info.Id))
                ,OracleDataAccess.CreateParameter("P_NOM_PARADA", OracleDbType.Varchar2,254, ParameterDirection.Input, Info.NomParada)
                ,OracleDataAccess.CreateParameter("P_NUM_LINHAS", OracleDbType.Varchar2,254, ParameterDirection.Input, Info.NumLinhas)
                ,OracleDataAccess.CreateParameter("P_DSC_LINHAS", OracleDbType.Varchar2,254, ParameterDirection.Input, Info.DscLinhas)
                ,OracleDataAccess.CreateParameter("P_DSC_LINK_SITE", OracleDbType.Varchar2,120, ParameterDirection.Input, Info.DscLink)
                ,OracleDataAccess.CreateParameter("P_DSC_SENTIDO", OracleDbType.Varchar2,150, ParameterDirection.Input, Info.DscSentido)
                ,OracleDataAccess.CreateParameter("P_COD_LOGRADOURO", OracleDbType.Int32,20, ParameterDirection.Input, Convert.ToInt32(Info.CodLogradouro))
                ,OracleDataAccess.CreateParameter("P_NOM_LOGRADOURO", OracleDbType.Varchar2,254, ParameterDirection.Input, Info.NomLogradouro)
                ,OracleDataAccess.CreateParameter("P_NUM_LOGRADOURO", OracleDbType.Int32,20, ParameterDirection.Input, Convert.ToInt32(Info.NumLogradouro))
                ,OracleDataAccess.CreateParameter("P_DSC_LATITUDE", OracleDbType.Varchar2,50, ParameterDirection.Input, Info.Latitude)
                ,OracleDataAccess.CreateParameter("P_DSC_LONGITUDE", OracleDbType.Varchar2,50, ParameterDirection.Input, Info.Longitude)
                ,OracleDataAccess.CreateParameter("P_TPO_GEOMETRIA", OracleDbType.Varchar2, 150, ParameterDirection.Input,Info.TipoGeometria)};
                OracleDataAccess.ExecuteNonQuery("GEOSIGA.PKG_MUR_PARADA_TROLEBUS.SP_UPDATE", parametros, conn, trans);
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
            OracleDataAccess.CreateParameter("P_MUR_PARADA_TROLEBUS", OracleDbType.RefCursor, -1, ParameterDirection.Output, null)};
            DataTable dt = OracleDataAccess.ExecuteDataTable("GEOSIGA.PKG_MUR_PARADA_TROLEBUS.SP_LIST", parametros);
            return dt;
        }
        public DataTable ComboSentido()
        {
            OracleParameter[] parametros = new OracleParameter[] {
            OracleDataAccess.CreateParameter("P_MUR_PARADA_TROLEBUS", OracleDbType.RefCursor,-1,ParameterDirection.Output ,null)};
            return OracleDataAccess.ExecuteDataTable("GEOSIGA.PKG_MUR_PARADA_TROLEBUS.SP_COMBO_SENTIDO", parametros);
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
                OracleDataAccess.ExecuteNonQuery("GEOSIGA.PKG_MUR_PARADA_TROLEBUS.SP_DELETE", parametros, conn, trans);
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
        public DataTable Relatorio(string pLinhas)
        {
            OracleParameter[] parametros = new OracleParameter[] {
             OracleDataAccess.CreateParameter("P_DSC_SENTIDO", OracleDbType.Varchar2, 500, ParameterDirection.Input, pLinhas)
            ,OracleDataAccess.CreateParameter("P_MUR_PARADA_TROLEBUS", OracleDbType.RefCursor, -1, ParameterDirection.Output, null)};
            DataTable dt = OracleDataAccess.ExecuteDataTable("GEOSIGA.PKG_MUR_PARADA_TROLEBUS.SP_RELATORIO", parametros);

            return dt;
        }
    }
}