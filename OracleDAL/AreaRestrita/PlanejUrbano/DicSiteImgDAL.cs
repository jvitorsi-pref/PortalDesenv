using Oracle.ManagedDataAccess.Client;
using PortalSiga.Model.AreaRestrita.PlanejUrbano;
using PortalSiga.OracleDAL;
using System;
using System.Data;

namespace PortalSiga.OracleDAL.AreaRestrita.PlanejUrbano
{
    public class DicSiteImgDAL
    {
        public DicSiteImgInfo Selecionar(string pCodigo)
        {
            OracleParameter[] parametros = new OracleParameter[] {
            OracleDataAccess.CreateParameter("P_ID", OracleDbType.Int32, 10, ParameterDirection.Input, Convert.ToInt32(pCodigo))
            ,OracleDataAccess.CreateParameter("C_DPU_DICIONARIO_SITE_IMGS", OracleDbType.RefCursor, -1, ParameterDirection.Output, null)};
            DataTable dt = OracleDataAccess.ExecuteDataTable("GEOSIGA.PKG_DPU_DICIONARIO_SITE_IMGS.SP_SELECT", parametros);
            if (dt.Rows.Count > 0)
            {
                DataRow dr = dt.Rows[0];
                return new DicSiteImgInfo(dr["ID"].ToString()
                                        , dr["DSC_URL"].ToString()
                                        , dr["IND_DISPONIVEL"].ToString()
                                        , dr["NOM_IMAGEM"].ToString());
            }
            else
            {
                return null;
            }
        }
        public void Incluir(DicSiteImgInfo Info)
        {
            OracleConnection conn = OracleDataAccess.GetOracleConnection();
            conn.Open();
            OracleTransaction trans = conn.BeginTransaction();
            try
            {
                OracleParameter[] parametros = new OracleParameter[] {
                OracleDataAccess.CreateParameter("P_DSC_URL", OracleDbType.Varchar2,1000, ParameterDirection.Input, Info.DscURL)
                ,OracleDataAccess.CreateParameter("P_IND_DISPONIVEL", OracleDbType.Varchar2,3, ParameterDirection.Input, Info.IndDisponivel)
                ,OracleDataAccess.CreateParameter("P_NOM_IMAGEM", OracleDbType.Varchar2,1000, ParameterDirection.Input, Info.NomImg)};
                OracleDataAccess.ExecuteNonQuery("GEOSIGA.PKG_DPU_DICIONARIO_SITE_IMGS.SP_INSERT", parametros, conn, trans);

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

        public void Alterar(DicSiteImgInfo Info)
        {
            OracleConnection conn = OracleDataAccess.GetOracleConnection();
            conn.Open();
            OracleTransaction trans = conn.BeginTransaction();
            try
            {
                OracleParameter[] parametros = new OracleParameter[] {
                OracleDataAccess.CreateParameter("P_ID", OracleDbType.Int32,10, ParameterDirection.Input, Convert.ToInt32(Info.Id))
                ,OracleDataAccess.CreateParameter("P_IND_DISPONIVEL", OracleDbType.Varchar2,3, ParameterDirection.Input, Info.IndDisponivel)};
                OracleDataAccess.ExecuteNonQuery("GEOSIGA.PKG_DPU_DICIONARIO_SITE_IMGS.SP_UPDATE", parametros, conn, trans);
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
            OracleDataAccess.CreateParameter("C_DPU_DICIONARIO_SITE_IMGS", OracleDbType.RefCursor, -1, ParameterDirection.Output, null)};
            DataTable dt = OracleDataAccess.ExecuteDataTable("GEOSIGA.PKG_DPU_DICIONARIO_SITE_IMGS.SP_LIST", parametros);
            return dt;
        }
    }
}