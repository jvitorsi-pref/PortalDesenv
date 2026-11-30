using Oracle.ManagedDataAccess.Client;
using PortalSiga.Model.AreaRestrita.SDGE;
using PortalSiga.OracleDAL;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;

namespace PortalSiga.OracleDAL.AreaRestrita.SDGE
{
    public class ShoppingCentersDAL
    {
        public ShoppingCentersInfo Selecionar(string pCodigo)
        {
            OracleParameter[] parametros = new OracleParameter[] {
            OracleDataAccess.CreateParameter("P_ID", OracleDbType.Int32,100, ParameterDirection.Input, Convert.ToInt32(pCodigo))
            ,OracleDataAccess.CreateParameter("P_DGE_SHOPPING_CENTERS", OracleDbType.RefCursor, -1, ParameterDirection.Output, null)};
            DataTable dtInfo = OracleDataAccess.ExecuteDataTable("GEOSIGA.PKG_DGE_SHOPPING_CENTERS.SP_SELECT", parametros);

            if (dtInfo.Rows.Count > 0)
            {
                DataRow drInfo = dtInfo.Rows[0];
                return new ShoppingCentersInfo(   drInfo["ID"].ToString()
                                                , drInfo["NOM_SHOPPING"].ToString()
                                                , drInfo["COD_LOGRADOURO"].ToString()
                                                , drInfo["NUM_LOGRADOURO"].ToString()
                                                , drInfo["COD_BAIRRO"].ToString()
                                                , drInfo["NOM_ADMINISTRADORA"].ToString()
                                                , drInfo["DSC_FUNCIONAMENTO"].ToString()
                                                , drInfo["NUM_ANO_INAUGURACAO"].ToString()
                                                , drInfo["NUM_VAGAS_VEIC"].ToString()
                                                , drInfo["DSC_ACESSIBILIDADE"].ToString()
                                                , drInfo["DSC_BICICLETARIO"].ToString()
                                                , drInfo["DSC_PTO_RECARGA_VEIC"].ToString()
                                                , drInfo["NUM_TELEFONES"].ToString()
                                                , drInfo["URL_SITE_OFICIAL"].ToString()
                                                , drInfo["DSC_LATITUDE"].ToString()
                                                , drInfo["DSC_LONGITUDE"].ToString()
                                                , drInfo["DSC_EMAIL_CONTATO"].ToString()
                                                , drInfo["NOM_LOGRADOURO"].ToString()
                                                , null);
            }
            else
            {
                return null;
            }
        }
        public void Incluir(ShoppingCentersInfo Info)
        {
            OracleConnection conn = OracleDataAccess.GetOracleConnection();
            conn.Open();
            OracleTransaction trans = conn.BeginTransaction();

            try
            {
                OracleParameter[] parametros = new OracleParameter[] {
                 OracleDataAccess.CreateParameter("P_NOM_SHOPPING", OracleDbType.Varchar2,200, ParameterDirection.Input, Info.NomShopping)
                ,OracleDataAccess.CreateParameter("P_COD_LOGRADOURO", OracleDbType.Int32,50, ParameterDirection.Input, Convert.ToInt32(Info.CodLog))
                ,OracleDataAccess.CreateParameter("P_NUM_LOGRADOURO", OracleDbType.Int32,50, ParameterDirection.Input, Convert.ToInt32(Info.NumLog))
                ,OracleDataAccess.CreateParameter("P_COD_BAIRRO", OracleDbType.Int32,50, ParameterDirection.Input, Convert.ToInt32(Info.CodBairro))
                ,OracleDataAccess.CreateParameter("P_NOM_ADMINISTRADORA", OracleDbType.Varchar2,1000, ParameterDirection.Input, Info.NomAdministradora)
                ,OracleDataAccess.CreateParameter("P_DSC_FUNCIONAMENTO", OracleDbType.Varchar2,1000, ParameterDirection.Input, Info.DscFuncionamento)
                ,OracleDataAccess.CreateParameter("P_NUM_ANO_INAUGURACAO", OracleDbType.Int32,1000, ParameterDirection.Input, Convert.ToInt32(Info.NumAnoInauguracao))
                ,OracleDataAccess.CreateParameter("P_NUM_VAGAS_VEIC", OracleDbType.Int32,1000, ParameterDirection.Input, Convert.ToInt32(Info.NumVagasVeic))
                ,OracleDataAccess.CreateParameter("P_DSC_ACESSIBILIDADE", OracleDbType.Varchar2,3, ParameterDirection.Input, Info.DscAcessibilidade)
                ,OracleDataAccess.CreateParameter("P_DSC_BICICLETARIO", OracleDbType.Varchar2,3, ParameterDirection.Input, Info.DscBicicletario)
                ,OracleDataAccess.CreateParameter("P_DSC_PTO_RECARGA_VEIC", OracleDbType.Varchar2,3, ParameterDirection.Input, Info.DscPtoRecargaVeic)
                ,OracleDataAccess.CreateParameter("P_NUM_TELEFONES", OracleDbType.Varchar2,100, ParameterDirection.Input, Info.NumTelefones)
                ,OracleDataAccess.CreateParameter("P_URL_SITE_OFICIAL", OracleDbType.Varchar2,200, ParameterDirection.Input, Info.UrlSiteOfc)
                ,OracleDataAccess.CreateParameter("P_DSC_LATITUDE", OracleDbType.Varchar2,100, ParameterDirection.Input, Info.DscLatitude)
                ,OracleDataAccess.CreateParameter("P_DSC_LONGITUDE", OracleDbType.Varchar2,100, ParameterDirection.Input, Info.DscLongitude)
                ,OracleDataAccess.CreateParameter("P_DSC_EMAIL_CONTATO", OracleDbType.Varchar2,100, ParameterDirection.Input, Info.DscEmailContato)
                ,OracleDataAccess.CreateParameter("P_TPO_GEOMETRIA", OracleDbType.Varchar2, 150, ParameterDirection.Input, Info.TpoGeometria)};
                OracleDataAccess.ExecuteNonQuery("GEOSIGA.PKG_DGE_SHOPPING_CENTERS.SP_INSERT", parametros, conn, trans);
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
        public void Alterar(ShoppingCentersInfo Info)
        {
            OracleConnection conn = OracleDataAccess.GetOracleConnection();
            conn.Open();
            OracleTransaction trans = conn.BeginTransaction();

            try
            {
                OracleParameter[] parametros = new OracleParameter[] {
                 OracleDataAccess.CreateParameter("P_ID", OracleDbType.Int32,50, ParameterDirection.Input, Convert.ToInt32(Info.ID))
                ,OracleDataAccess.CreateParameter("P_NOM_SHOPPING", OracleDbType.Varchar2,200, ParameterDirection.Input, Info.NomShopping)
                ,OracleDataAccess.CreateParameter("P_COD_LOGRADOURO", OracleDbType.Int32,50, ParameterDirection.Input, Convert.ToInt32(Info.CodLog))
                ,OracleDataAccess.CreateParameter("P_NUM_LOGRADOURO", OracleDbType.Int32,50, ParameterDirection.Input, Convert.ToInt32(Info.NumLog))
                ,OracleDataAccess.CreateParameter("P_COD_BAIRRO", OracleDbType.Int32,50, ParameterDirection.Input, Convert.ToInt32(Info.CodBairro))
                ,OracleDataAccess.CreateParameter("P_NOM_ADMINISTRADORA", OracleDbType.Varchar2,1000, ParameterDirection.Input, Info.NomAdministradora)
                ,OracleDataAccess.CreateParameter("P_DSC_FUNCIONAMENTO", OracleDbType.Varchar2,1000, ParameterDirection.Input, Info.DscFuncionamento)
                ,OracleDataAccess.CreateParameter("P_NUM_ANO_INAUGURACAO", OracleDbType.Int32,1000, ParameterDirection.Input, Convert.ToInt32(Info.NumAnoInauguracao))
                ,OracleDataAccess.CreateParameter("P_NUM_VAGAS_VEIC", OracleDbType.Int32,1000, ParameterDirection.Input, Convert.ToInt32(Info.NumVagasVeic))
                ,OracleDataAccess.CreateParameter("P_DSC_ACESSIBILIDADE", OracleDbType.Varchar2,3, ParameterDirection.Input, Info.DscAcessibilidade)
                ,OracleDataAccess.CreateParameter("P_DSC_BICICLETARIO", OracleDbType.Varchar2,3, ParameterDirection.Input, Info.DscBicicletario)
                ,OracleDataAccess.CreateParameter("P_DSC_PTO_RECARGA_VEIC", OracleDbType.Varchar2,3, ParameterDirection.Input, Info.DscPtoRecargaVeic)
                ,OracleDataAccess.CreateParameter("P_NUM_TELEFONES", OracleDbType.Varchar2,100, ParameterDirection.Input, Info.NumTelefones)
                ,OracleDataAccess.CreateParameter("P_URL_SITE_OFICIAL", OracleDbType.Varchar2,200, ParameterDirection.Input, Info.UrlSiteOfc)
                ,OracleDataAccess.CreateParameter("P_DSC_LATITUDE", OracleDbType.Varchar2,100, ParameterDirection.Input, Info.DscLatitude)
                ,OracleDataAccess.CreateParameter("P_DSC_LONGITUDE", OracleDbType.Varchar2,100, ParameterDirection.Input, Info.DscLongitude)
                ,OracleDataAccess.CreateParameter("P_DSC_EMAIL_CONTATO", OracleDbType.Varchar2,100, ParameterDirection.Input, Info.DscEmailContato)
                ,OracleDataAccess.CreateParameter("P_TPO_GEOMETRIA", OracleDbType.Varchar2, 150, ParameterDirection.Input, Info.TpoGeometria)};
                OracleDataAccess.ExecuteNonQuery("GEOSIGA.PKG_DGE_SHOPPING_CENTERS.SP_UPDATE", parametros, conn, trans);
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
                OracleDataAccess.ExecuteNonQuery("GEOSIGA.PKG_DGE_SHOPPING_CENTERS.SP_DELETE", parametros, conn, trans);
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
            OracleDataAccess.CreateParameter("P_DGE_SHOPPING_CENTERS", OracleDbType.RefCursor, -1, ParameterDirection.Output, null)};
            DataTable dt = OracleDataAccess.ExecuteDataTable("GEOSIGA.PKG_DGE_SHOPPING_CENTERS.SP_LIST", parametros);
            return dt;
        }
    }
}