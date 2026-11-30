using PortalSiga.Model.AreaRestrita.PlanejUrbano;
using Oracle.ManagedDataAccess.Client;
using System;
using System.Data;
using PortalSiga.OracleDAL;

namespace PortalSiga.OracleDAL.AreaRestrita.PlanejUrbano
{
    public class DicSiteDAL
    {
        public DicSiteInfo Selecionar(string pCodigo)
        {
            OracleParameter[] parametros = new OracleParameter[] {
            OracleDataAccess.CreateParameter("P_ID", OracleDbType.Int32, 10, ParameterDirection.Input, Convert.ToInt32(pCodigo))
            ,OracleDataAccess.CreateParameter("C_DPU_DICIONARIO_SITE", OracleDbType.RefCursor, -1, ParameterDirection.Output, null)};
            DataTable dt = OracleDataAccess.ExecuteDataTable("GEOSIGA.PKG_DPU_DICIONARIO_SITE.SP_SELECT", parametros);
            if (dt.Rows.Count > 0)
            {
                DataRow dr = dt.Rows[0];
                return new DicSiteInfo(dr["ID"].ToString()
                                        , dr["DSC_SOBRE"].ToString()
                                        , dr["DSC_PROJETO"].ToString());
            }
            else
            {
                return null;
            }
        }
        public void Incluir(DicSiteInfo Info)
        {
            OracleConnection conn = OracleDataAccess.GetOracleConnection();
            conn.Open();
            OracleTransaction trans = conn.BeginTransaction();
            try
            {
                OracleParameter[] parametros = new OracleParameter[] {
                OracleDataAccess.CreateParameter("P_DSC_PROJETO", OracleDbType.Varchar2,4000, ParameterDirection.Input, Info.DscSobre)
                ,OracleDataAccess.CreateParameter("P_DSC_PROJETO", OracleDbType.Varchar2,4000, ParameterDirection.Input, Info.DscProjeto)};
                OracleDataAccess.ExecuteNonQuery("GEOSIGA.PKG_DPU_DICIONARIO_SITE.SP_INSERT", parametros, conn, trans);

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

        public void Alterar(DicSiteInfo Info)
        {
            OracleConnection conn = OracleDataAccess.GetOracleConnection();
            conn.Open();
            OracleTransaction trans = conn.BeginTransaction();
            try
            {
                OracleParameter[] parametros = new OracleParameter[] {
                OracleDataAccess.CreateParameter("P_ID", OracleDbType.Int32,100, ParameterDirection.Input, Convert.ToInt32(Info.Id))
                ,OracleDataAccess.CreateParameter("P_DSC_SOBRE", OracleDbType.Varchar2,4000, ParameterDirection.Input, Info.DscSobre)
                ,OracleDataAccess.CreateParameter("P_DSC_PROJETO", OracleDbType.Varchar2,4000, ParameterDirection.Input, Info.DscProjeto)};
                OracleDataAccess.ExecuteNonQuery("GEOSIGA.PKG_DPU_DICIONARIO_SITE.SP_UPDATE", parametros, conn, trans);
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
            OracleDataAccess.CreateParameter("C_DPU_DICIONARIO_SITE", OracleDbType.RefCursor, -1, ParameterDirection.Output, null)};
            DataTable dt = OracleDataAccess.ExecuteDataTable("GEOSIGA.PKG_DPU_DICIONARIO_SITE.SP_LIST", parametros);
            return dt;
        }

    }
}