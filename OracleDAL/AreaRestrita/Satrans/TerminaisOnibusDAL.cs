using Oracle.ManagedDataAccess.Client;
using PortalSiga.Model.AreaRestrita.Satrans;
using PortalSiga.OracleDAL;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;

namespace PortalSiga.OracleDAL.AreaRestrita.Satrans
{
    public class TerminaisOnibusDAL
    {
        public TerminaisOnibusInfo Selecionar(string pCodigo)
        {
            OracleParameter[] parametros = new OracleParameter[] {
            OracleDataAccess.CreateParameter("P_ID", OracleDbType.Int32, 20, ParameterDirection.Input, Convert.ToInt32(pCodigo))
            ,OracleDataAccess.CreateParameter("P_MUR_TERMINAIS_BUS", OracleDbType.RefCursor, -1, ParameterDirection.Output, null)};
            DataTable dt = OracleDataAccess.ExecuteDataTable("GEOSIGA.PKG_MUR_TERMINAIS_BUS.SP_SELECT", parametros);

            if (dt.Rows.Count > 0)
            {
                DataRow dr = dt.Rows[0];
                return new TerminaisOnibusInfo(dr["ID"].ToString()
                                            , dr["NOM_TERMINAL"].ToString()
                                            , dr["DSC_ENDERECO"].ToString()
                                            , dr["NOM_BAIRRO"].ToString()
                                            , dr["NOM_LINHAS_MUNIC"].ToString()
                                            , dr["NOM_LINHAS_INTERMUNIC"].ToString()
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
        public void Incluir(TerminaisOnibusInfo Info)
        {
            OracleConnection conn = OracleDataAccess.GetOracleConnection();
            conn.Open();
            OracleTransaction trans = conn.BeginTransaction();

            try
            {
                OracleParameter[] parametros = new OracleParameter[] {
                OracleDataAccess.CreateParameter("P_NOM_TERMINAL", OracleDbType.Varchar2,150, ParameterDirection.Input, Info.NomTerminal)
                ,OracleDataAccess.CreateParameter("P_DSC_ENDERECO", OracleDbType.Varchar2,150, ParameterDirection.Input, Info.DscEndereco)
                ,OracleDataAccess.CreateParameter("P_NOM_BAIRRO", OracleDbType.Varchar2,254, ParameterDirection.Input, Info.NomBairro)
                ,OracleDataAccess.CreateParameter("P_NOM_LINHAS_MUNIC", OracleDbType.Varchar2,150, ParameterDirection.Input, Info.NomLinhasMunic)
                ,OracleDataAccess.CreateParameter("P_NOM_LINHAS_INTERMUNIC", OracleDbType.Varchar2,150, ParameterDirection.Input, Info.NomLinhasIntermunic)
                ,OracleDataAccess.CreateParameter("P_COD_BAIRRO", OracleDbType.Int32,20, ParameterDirection.Input,Convert.ToInt32(Info.CodBairro))
                ,OracleDataAccess.CreateParameter("P_COD_LOGRADOURO", OracleDbType.Int32,20, ParameterDirection.Input, Convert.ToInt32(Info.CodLogradouro))
                ,OracleDataAccess.CreateParameter("P_NUM_LOGRADOURO", OracleDbType.Int32,20, ParameterDirection.Input, Convert.ToInt32(Info.NumLogradouro))
                ,OracleDataAccess.CreateParameter("P_DSC_LATITUDE", OracleDbType.Varchar2,50, ParameterDirection.Input, Info.Latitude)
                ,OracleDataAccess.CreateParameter("P_DSC_LONGITUDE", OracleDbType.Varchar2,50, ParameterDirection.Input, Info.Longitude)
                ,OracleDataAccess.CreateParameter("P_TPO_GEOMETRIA", OracleDbType.Varchar2, 150, ParameterDirection.Input,Info.TipoGeometria)};
                OracleDataAccess.ExecuteNonQuery("GEOSIGA.PKG_MUR_TERMINAIS_BUS.SP_INSERT", parametros, conn, trans);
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
        public void Alterar(TerminaisOnibusInfo Info)
        {
            OracleConnection conn = OracleDataAccess.GetOracleConnection();
            conn.Open();
            OracleTransaction trans = conn.BeginTransaction();

            try
            {
                OracleParameter[] parametros = new OracleParameter[] {
                OracleDataAccess.CreateParameter("P_ID", OracleDbType.Int32,20, ParameterDirection.Input, Convert.ToInt32(Info.Id))
                ,OracleDataAccess.CreateParameter("P_NOM_TERMINAL", OracleDbType.Varchar2,150, ParameterDirection.Input, Info.NomTerminal)
                ,OracleDataAccess.CreateParameter("P_DSC_ENDERECO", OracleDbType.Varchar2,150, ParameterDirection.Input, Info.DscEndereco)
                ,OracleDataAccess.CreateParameter("P_NOM_BAIRRO", OracleDbType.Varchar2,254, ParameterDirection.Input, Info.NomBairro)
                ,OracleDataAccess.CreateParameter("P_NOM_LINHAS_MUNIC", OracleDbType.Varchar2,150, ParameterDirection.Input, Info.NomLinhasMunic)
                ,OracleDataAccess.CreateParameter("P_NOM_LINHAS_INTERMUNIC", OracleDbType.Varchar2,150, ParameterDirection.Input, Info.NomLinhasIntermunic)
                ,OracleDataAccess.CreateParameter("P_COD_BAIRRO", OracleDbType.Int32,20, ParameterDirection.Input,Convert.ToInt32(Info.CodBairro))
                ,OracleDataAccess.CreateParameter("P_COD_LOGRADOURO", OracleDbType.Int32,20, ParameterDirection.Input, Convert.ToInt32(Info.CodLogradouro))
                ,OracleDataAccess.CreateParameter("P_NUM_LOGRADOURO", OracleDbType.Int32,20, ParameterDirection.Input, Convert.ToInt32(Info.NumLogradouro))
                ,OracleDataAccess.CreateParameter("P_DSC_LATITUDE", OracleDbType.Varchar2,50, ParameterDirection.Input, Info.Latitude)
                ,OracleDataAccess.CreateParameter("P_DSC_LONGITUDE", OracleDbType.Varchar2,50, ParameterDirection.Input, Info.Longitude)
                ,OracleDataAccess.CreateParameter("P_TPO_GEOMETRIA", OracleDbType.Varchar2, 150, ParameterDirection.Input,Info.TipoGeometria)};
                OracleDataAccess.ExecuteNonQuery("GEOSIGA.PKG_MUR_TERMINAIS_BUS.SP_UPDATE", parametros, conn, trans);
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
            OracleDataAccess.CreateParameter("P_MUR_TERMINAIS_BUS", OracleDbType.RefCursor, -1, ParameterDirection.Output, null)};
            DataTable dt = OracleDataAccess.ExecuteDataTable("GEOSIGA.PKG_MUR_TERMINAIS_BUS.SP_LIST", parametros);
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
                OracleDataAccess.ExecuteNonQuery("GEOSIGA.PKG_MUR_TERMINAIS_BUS.SP_DELETE", parametros, conn, trans);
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
        public DataTable Relatorio(string pNomePonto)
        {
            OracleParameter[] parametros = new OracleParameter[] {
            OracleDataAccess.CreateParameter("P_NOM_TERMINAL", OracleDbType.Varchar2, 500, ParameterDirection.Input, pNomePonto)
            ,OracleDataAccess.CreateParameter("P_MUR_TERMINAIS_BUS", OracleDbType.RefCursor, -1, ParameterDirection.Output, null)};
            DataTable dt = OracleDataAccess.ExecuteDataTable("GEOSIGA.PKG_MUR_TERMINAIS_BUS.SP_RELATORIO", parametros);

            return dt;
        }
    }
}