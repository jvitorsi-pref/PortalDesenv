using Oracle.ManagedDataAccess.Client;
using PortalSiga.Model.AreaRestrita.Satrans;
using PortalSiga.OracleDAL;
using System;
using System.Data;

namespace PortalSiga.OracleDAL.AreaRestrita.Satrans
{
    public class PontosOnibusDAL
    {
        public SatransInfo Selecionar(string pCodigo)
        {
            OracleParameter[] parametros = new OracleParameter[] {
            OracleDataAccess.CreateParameter("P_ID", OracleDbType.Int32, 20, ParameterDirection.Input, Convert.ToInt32(pCodigo))
            ,OracleDataAccess.CreateParameter("P_MUR_PTO_BUS_MUNICIPAL", OracleDbType.RefCursor, -1, ParameterDirection.Output, null)};
            DataTable dt = OracleDataAccess.ExecuteDataTable("GEOSIGA.PKG_MUR_PTO_BUS_MUNICIPAL.SP_SELECT", parametros);

            if (dt.Rows.Count > 0)
            {
                DataRow dr = dt.Rows[0];
                return new SatransInfo(dr["NOM_PONTO"].ToString()
                                        , dr["NUM_LINHAS"].ToString()
                                        , dr["ID"].ToString()
                                        , dr["COD_LOGRADOURO"].ToString()
                                        , dr["NUM_LOGRADOURO"].ToString()
                                        , dr["NOM_LOGRADOURO"].ToString()
                                        , dr["NUM_PONTO"].ToString()
                                        , dr["TPO_MODELO"].ToString()
                                        , dr["NUM_LINHAS_INTERMUNIC"].ToString()
                                        , dr["DSC_LATITUDE"].ToString()
                                        , dr["DSC_LONGITUDE"].ToString()
                                        , null);
            }
            else
            {
                return null;
            }
        }
        public void Incluir(SatransInfo Info)
        {
            OracleConnection conn = OracleDataAccess.GetOracleConnection();
            conn.Open();
            OracleTransaction trans = conn.BeginTransaction();

            try
            {
                OracleParameter[] parametros = new OracleParameter[] {
                OracleDataAccess.CreateParameter("P_NOM_PONTO", OracleDbType.Varchar2,150, ParameterDirection.Input, Info.NomPonto)
                ,OracleDataAccess.CreateParameter("P_NUM_LINHAS", OracleDbType.Varchar2,300, ParameterDirection.Input, Info.NumLinhas)
                ,OracleDataAccess.CreateParameter("P_COD_LOGRADOURO", OracleDbType.Int32,20, ParameterDirection.Input, Convert.ToInt32(Info.CodLogradouro))
                ,OracleDataAccess.CreateParameter("P_NUM_LOGRADOURO", OracleDbType.Int32,20, ParameterDirection.Input, Convert.ToInt32(Info.NumLogradouro))
                ,OracleDataAccess.CreateParameter("P_NUM_PONTO", OracleDbType.Int32,20, ParameterDirection.Input, Convert.ToInt32(Info.NumPonto))
                ,OracleDataAccess.CreateParameter("P_TPO_MODELO", OracleDbType.Varchar2,150, ParameterDirection.Input, Info.TpoModelo)
                ,OracleDataAccess.CreateParameter("P_NUM_LINHAS_INTERMUNIC", OracleDbType.Varchar2,300, ParameterDirection.Input, Info.NumLinhasIntermunic)
                ,OracleDataAccess.CreateParameter("P_DSC_LATITUDE", OracleDbType.Varchar2,50, ParameterDirection.Input, Info.Latitude)
                ,OracleDataAccess.CreateParameter("P_DSC_LONGITUDE", OracleDbType.Varchar2,50, ParameterDirection.Input, Info.Longitude)
                ,OracleDataAccess.CreateParameter("P_TPO_GEOMETRIA", OracleDbType.Varchar2, 150, ParameterDirection.Input,Info.TipoGeometria)};
                OracleDataAccess.ExecuteNonQuery("GEOSIGA.PKG_MUR_PTO_BUS_MUNICIPAL.SP_INSERT", parametros, conn, trans);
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
        public void Alterar(SatransInfo Info)
        {
            OracleConnection conn = OracleDataAccess.GetOracleConnection();
            conn.Open();
            OracleTransaction trans = conn.BeginTransaction();

            try
            {
                OracleParameter[] parametros = new OracleParameter[] {
                 OracleDataAccess.CreateParameter("P_ID",                    OracleDbType.Int32,150, ParameterDirection.Input, Convert.ToInt32(Info.Id))
                ,OracleDataAccess.CreateParameter("P_NOM_PONTO",             OracleDbType.Varchar2,300, ParameterDirection.Input, Info.NomPonto)
                ,OracleDataAccess.CreateParameter("P_NUM_LINHAS",            OracleDbType.Varchar2,150, ParameterDirection.Input, Info.NumLinhas)
                ,OracleDataAccess.CreateParameter("P_COD_LOGRADOURO",        OracleDbType.Int32,20, ParameterDirection.Input, Convert.ToInt32(Info.CodLogradouro))
                ,OracleDataAccess.CreateParameter("P_NUM_LOGRADOURO",        OracleDbType.Int32,20, ParameterDirection.Input, Convert.ToInt32(Info.NumLogradouro))
                ,OracleDataAccess.CreateParameter("P_NUM_PONTO",             OracleDbType.Int32,20, ParameterDirection.Input, Convert.ToInt32(Info.NumPonto))
                ,OracleDataAccess.CreateParameter("P_TPO_MODELO",            OracleDbType.Varchar2,150, ParameterDirection.Input, Info.TpoModelo)
                ,OracleDataAccess.CreateParameter("P_NUM_LINHAS_INTERMUNIC", OracleDbType.Varchar2,300, ParameterDirection.Input, Info.NumLinhasIntermunic)
                ,OracleDataAccess.CreateParameter("P_DSC_LATITUDE",          OracleDbType.Varchar2,50, ParameterDirection.Input, Info.Latitude)
                ,OracleDataAccess.CreateParameter("P_DSC_LONGITUDE",         OracleDbType.Varchar2,50, ParameterDirection.Input, Info.Longitude)
                ,OracleDataAccess.CreateParameter("P_TPO_GEOMETRIA",         OracleDbType.Varchar2, 150, ParameterDirection.Input,Info.TipoGeometria)};
                OracleDataAccess.ExecuteNonQuery("GEOSIGA.PKG_MUR_PTO_BUS_MUNICIPAL.SP_UPDATE", parametros, conn, trans);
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
            OracleDataAccess.CreateParameter("P_MUR_PTO_BUS_MUNICIPAL", OracleDbType.RefCursor, -1, ParameterDirection.Output, null)};
            DataTable dt = OracleDataAccess.ExecuteDataTable("GEOSIGA.PKG_MUR_PTO_BUS_MUNICIPAL.SP_LIST", parametros);
            return dt;
        }
        public DataTable ComboModelos()
        {
            OracleParameter[] parametros = new OracleParameter[] {
            OracleDataAccess.CreateParameter("P_MUR_PTO_BUS_MUNICIPAL", OracleDbType.RefCursor,-1,ParameterDirection.Output ,null)};
            return OracleDataAccess.ExecuteDataTable("GEOSIGA.PKG_MUR_PTO_BUS_MUNICIPAL.SP_COMBO_PIQUETE", parametros);
        }
        public DataTable ComboLinhas()
        {
            OracleParameter[] parametros = new OracleParameter[] {
            OracleDataAccess.CreateParameter("P_MUR_PTO_BUS_MUNICIPAL", OracleDbType.RefCursor,-1,ParameterDirection.Output ,null)};
            return OracleDataAccess.ExecuteDataTable("GEOSIGA.PKG_MUR_PTO_BUS_MUNICIPAL.SP_COMBO_LINHAS", parametros);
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
                OracleDataAccess.ExecuteNonQuery("GEOSIGA.PKG_MUR_PTO_BUS_MUNICIPAL.SP_DELETE", parametros, conn, trans);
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
        public DataTable Relatorio(string pLinhas, string pModelo)
        {
            OracleParameter[] parametros = new OracleParameter[] {
             OracleDataAccess.CreateParameter("P_NUM_LINHAS", OracleDbType.Varchar2, 500, ParameterDirection.Input, pLinhas)
            ,OracleDataAccess.CreateParameter("P_TPO_MODELO", OracleDbType.Varchar2, 500, ParameterDirection.Input, pModelo)
            ,OracleDataAccess.CreateParameter("P_MUR_PTO_BUS_MUNICIPAL", OracleDbType.RefCursor, -1, ParameterDirection.Output, null)};
            DataTable dt = OracleDataAccess.ExecuteDataTable("GEOSIGA.PKG_MUR_PTO_BUS_MUNICIPAL.SP_RELATORIO", parametros);

            return dt;
        }
    }
}
