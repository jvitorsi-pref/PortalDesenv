using Oracle.ManagedDataAccess.Client;
using PortalSiga.Model.AreaRestrita.Satrans;
using PortalSiga.OracleDAL;
using System;
using System.Data;

namespace PortalSiga.OracleDAL.AreaRestrita.Satrans
{
    public class PontosTaxiDAL
    {
        public PontosTaxiInfo Selecionar(string pCodigo)
        {
            OracleParameter[] parametros = new OracleParameter[] {
            OracleDataAccess.CreateParameter("P_ID", OracleDbType.Int32, 20, ParameterDirection.Input, Convert.ToInt32(pCodigo))
            ,OracleDataAccess.CreateParameter("P_MUR_PTO_TAXI", OracleDbType.RefCursor, -1, ParameterDirection.Output, null)};
            DataTable dt = OracleDataAccess.ExecuteDataTable("GEOSIGA.PKG_MUR_PTO_TAXI.SP_SELECT", parametros);

            if (dt.Rows.Count > 0)
            {
                DataRow dr = dt.Rows[0];
                return new PontosTaxiInfo(dr["ID"].ToString()
                                        , dr["NUM_PONTO"].ToString()
                                        , dr["NOM_PONTO"].ToString()
                                        , dr["DSC_ENDERECO"].ToString()
                                        , dr["NUM_TELEFONE"].ToString()
                                        , dr["NOM_BAIRRO"].ToString()
                                        , dr["COD_BAIRRO"].ToString()
                                        , dr["COD_LOGRADOURO"].ToString()
                                        , dr["NOM_LOGRADOURO"].ToString()
                                        , dr["NUM_LOGRADOURO"].ToString()
                                        , dr["DSC_LATITUDE"].ToString()
                                        , dr["DSC_LONGITUDE"].ToString()
                                        , null);
            }
            else
            {
                return null;
            }
        }
        public void Incluir(PontosTaxiInfo Info)
        {
            OracleConnection conn = OracleDataAccess.GetOracleConnection();
            conn.Open();
            OracleTransaction trans = conn.BeginTransaction();

            try
            {
                OracleParameter[] parametros = new OracleParameter[] {
                 OracleDataAccess.CreateParameter("P_NUM_PONTO", OracleDbType.Varchar2,80, ParameterDirection.Input, Info.NumPonto)
                ,OracleDataAccess.CreateParameter("P_NOM_PONTO", OracleDbType.Varchar2,80, ParameterDirection.Input, Info.NomPonto)
                ,OracleDataAccess.CreateParameter("P_DSC_ENDERECO", OracleDbType.Varchar2,250, ParameterDirection.Input, Info.DscEndereco)
                ,OracleDataAccess.CreateParameter("P_NUM_TELEFONE", OracleDbType.Varchar2,30, ParameterDirection.Input, Info.NumTelefone)
                ,OracleDataAccess.CreateParameter("P_NOM_BAIRRO", OracleDbType.Varchar2,80, ParameterDirection.Input, Info.NomBairro)
                ,OracleDataAccess.CreateParameter("P_COD_BAIRRO", OracleDbType.Int32,20, ParameterDirection.Input,Convert.ToInt32(Info.CodBairro))
                ,OracleDataAccess.CreateParameter("P_COD_LOGRADOURO", OracleDbType.Int32,20, ParameterDirection.Input, Convert.ToInt32(Info.CodLogradouro))
                ,OracleDataAccess.CreateParameter("P_NOM_LOGRADOURO", OracleDbType.Varchar2,254, ParameterDirection.Input, Info.NomLogradouro)
                ,OracleDataAccess.CreateParameter("P_NUM_LOGRADOURO", OracleDbType.Int32,20, ParameterDirection.Input, Convert.ToInt32(Info.NumLogradouro))
                ,OracleDataAccess.CreateParameter("P_DSC_LATITUDE", OracleDbType.Varchar2,50, ParameterDirection.Input, Info.Latitude)
                ,OracleDataAccess.CreateParameter("P_DSC_LONGITUDE", OracleDbType.Varchar2,50, ParameterDirection.Input, Info.Longitude)
                ,OracleDataAccess.CreateParameter("P_TPO_GEOMETRIA", OracleDbType.Varchar2, 150, ParameterDirection.Input,Info.TipoGeometria)};
                OracleDataAccess.ExecuteNonQuery("GEOSIGA.PKG_MUR_PTO_TAXI.SP_INSERT", parametros, conn, trans);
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
        public void Alterar(PontosTaxiInfo Info)
        {
            OracleConnection conn = OracleDataAccess.GetOracleConnection();
            conn.Open();
            OracleTransaction trans = conn.BeginTransaction();

            try
            {
                OracleParameter[] parametros = new OracleParameter[] {
                 OracleDataAccess.CreateParameter("P_ID", OracleDbType.Int32,150, ParameterDirection.Input, Convert.ToInt32(Info.Id))
                ,OracleDataAccess.CreateParameter("P_NUM_PONTO", OracleDbType.Varchar2,150, ParameterDirection.Input, Info.NumPonto)
                ,OracleDataAccess.CreateParameter("P_NOM_PONTO", OracleDbType.Varchar2,150, ParameterDirection.Input, Info.NomPonto)
                ,OracleDataAccess.CreateParameter("P_DSC_ENDERECO", OracleDbType.Varchar2,150, ParameterDirection.Input, Info.DscEndereco)
                ,OracleDataAccess.CreateParameter("P_NUM_TELEFONE", OracleDbType.Varchar2,150, ParameterDirection.Input, Info.NumTelefone)
                ,OracleDataAccess.CreateParameter("P_NOM_BAIRRO", OracleDbType.Varchar2,254, ParameterDirection.Input, Info.NomBairro)
                ,OracleDataAccess.CreateParameter("P_COD_BAIRRO", OracleDbType.Int32,20, ParameterDirection.Input,Convert.ToInt32(Info.CodBairro))
                ,OracleDataAccess.CreateParameter("P_COD_LOGRADOURO", OracleDbType.Int32,20, ParameterDirection.Input, Convert.ToInt32(Info.CodLogradouro))
                ,OracleDataAccess.CreateParameter("P_NOM_LOGRADOURO", OracleDbType.Varchar2,254, ParameterDirection.Input, Info.NomLogradouro)
                ,OracleDataAccess.CreateParameter("P_NUM_LOGRADOURO", OracleDbType.Int32,20, ParameterDirection.Input, Convert.ToInt32(Info.NumLogradouro))
                ,OracleDataAccess.CreateParameter("P_DSC_LATITUDE", OracleDbType.Varchar2,50, ParameterDirection.Input, Info.Latitude)
                ,OracleDataAccess.CreateParameter("P_DSC_LONGITUDE", OracleDbType.Varchar2,50, ParameterDirection.Input, Info.Longitude)
                ,OracleDataAccess.CreateParameter("P_TPO_GEOMETRIA", OracleDbType.Varchar2, 150, ParameterDirection.Input,Info.TipoGeometria)};
                OracleDataAccess.ExecuteNonQuery("GEOSIGA.PKG_MUR_PTO_TAXI.SP_UPDATE", parametros, conn, trans);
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
            OracleDataAccess.CreateParameter("P_MUR_PTO_TAXI", OracleDbType.RefCursor, -1, ParameterDirection.Output, null)};
            DataTable dt = OracleDataAccess.ExecuteDataTable("GEOSIGA.PKG_MUR_PTO_TAXI.SP_LIST", parametros);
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
                OracleDataAccess.ExecuteNonQuery("GEOSIGA.PKG_MUR_PTO_TAXI.SP_DELETE", parametros, conn, trans);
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
        public DataTable Relatorio(string pBairro)
        {
            OracleParameter[] parametros = new OracleParameter[] {
             OracleDataAccess.CreateParameter("P_NOM_BAIRRO", OracleDbType.Varchar2, 500, ParameterDirection.Input, pBairro)
            ,OracleDataAccess.CreateParameter("P_MUR_PTO_TAXI", OracleDbType.RefCursor, -1, ParameterDirection.Output, null)};
            DataTable dt = OracleDataAccess.ExecuteDataTable("GEOSIGA.PKG_MUR_PTO_TAXI.SP_RELATORIO", parametros);

            return dt;
        }
    }
}