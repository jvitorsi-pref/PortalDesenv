using System;
using System.Data;
using PortalSiga.Model.AreaRestrita.Website;
using Oracle.ManagedDataAccess.Client;
using PortalSiga.OracleDAL;

namespace PortalSiga.OracleDAL.AreaRestrita.Website
{
    public class DownloadDAL
    {
        public DownloadInfo Selecionar(string pCodigo)
        {
            OracleParameter[] parametros = new OracleParameter[] {
            OracleDataAccess.CreateParameter("P_ID", OracleDbType.Int32, 20, ParameterDirection.Input, Convert.ToInt32(pCodigo))
            ,OracleDataAccess.CreateParameter("P_SIGA_DOWNLOAD", OracleDbType.RefCursor, -1, ParameterDirection.Output, null)};
            DataTable dt = OracleDataAccess.ExecuteDataTable("GEOSIGA.PKG_SIGA_DOWNLOAD.SP_SELECT", parametros);

            if (dt.Rows.Count > 0)
            {
                DataRow dr = dt.Rows[0];
                return new DownloadInfo(dr["ID"].ToString()
                                      , dr["ID_TEMA"].ToString()
                                      , dr["NOM_TEMA"].ToString()
                                      , dr["DSC_TITULO"].ToString()
                                      , dr["DSC_URL"].ToString()
                                      , dr["IND_DESTAQUE"].ToString()
                                      , dr["NOM_VIEW"].ToString());
            }
            else
            {
                return null;
            }
        }
        public void Incluir(DownloadInfo Info)
        {
            OracleConnection conn = OracleDataAccess.GetOracleConnection();
            conn.Open();
            OracleTransaction trans = conn.BeginTransaction();

            try
            {
                OracleParameter[] parametros = new OracleParameter[] {
                OracleDataAccess.CreateParameter("P_ID_TEMA", OracleDbType.Varchar2,100, ParameterDirection.Input, Info.CodTema)
                ,OracleDataAccess.CreateParameter("P_DSC_TITULO", OracleDbType.Varchar2,60, ParameterDirection.Input, Info.Titulo)
                ,OracleDataAccess.CreateParameter("P_DSC_URL", OracleDbType.Varchar2,100, ParameterDirection.Input, Info.Url)
                ,OracleDataAccess.CreateParameter("P_IND_DESTAQUE", OracleDbType.Varchar2,30, ParameterDirection.Input, Info.Disponivel)
                ,OracleDataAccess.CreateParameter("P_NOM_VIEW", OracleDbType.Varchar2, 1000, ParameterDirection.Input, Info.NomView)};
                OracleDataAccess.ExecuteNonQuery("GEOSIGA.PKG_SIGA_DOWNLOAD.SP_INSERT", parametros, conn, trans);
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
        public void Alterar(DownloadInfo Info)
        {
            OracleConnection conn = OracleDataAccess.GetOracleConnection();
            conn.Open();
            OracleTransaction trans = conn.BeginTransaction();

            try
            {
                OracleParameter[] parametros = new OracleParameter[] {
                OracleDataAccess.CreateParameter("P_ID", OracleDbType.Varchar2,60, ParameterDirection.Input, Info.Codigo)
                ,OracleDataAccess.CreateParameter("P_ID_TEMA", OracleDbType.Varchar2,100, ParameterDirection.Input, Info.CodTema)
                ,OracleDataAccess.CreateParameter("P_DSC_TITULO", OracleDbType.Varchar2,60, ParameterDirection.Input, Info.Titulo)
                ,OracleDataAccess.CreateParameter("P_DSC_URL", OracleDbType.Varchar2,100, ParameterDirection.Input, Info.Url)
                ,OracleDataAccess.CreateParameter("P_IND_DESTAQUE", OracleDbType.Varchar2,30, ParameterDirection.Input, Info.Disponivel)
                ,OracleDataAccess.CreateParameter("P_NOM_VIEW", OracleDbType.Varchar2, 1000, ParameterDirection.Input, Info.NomView)};
                OracleDataAccess.ExecuteNonQuery("GEOSIGA.PKG_SIGA_DOWNLOAD.SP_UPDATE", parametros, conn, trans);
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
            OracleDataAccess.CreateParameter("P_ID", OracleDbType.Int32, 20, ParameterDirection.Input, Convert.ToInt32(pCodigo))};
            OracleDataAccess.ExecuteNonQuery("GEOSIGA.PKG_SIGA_DOWNLOAD.SP_DELETE", parametros);
        }
        public DataTable Listar()
        {
            OracleParameter[] parametros = new OracleParameter[] {
            OracleDataAccess.CreateParameter("P_SIGA_DOWNLOAD", OracleDbType.RefCursor, -1, ParameterDirection.Output, null)};
            DataTable dt = OracleDataAccess.ExecuteDataTable("GEOSIGA.PKG_SIGA_DOWNLOAD.SP_LIST", parametros);
            return dt;
        }
        public DataTable ListarWebsite()
        {
            OracleParameter[] parametros = new OracleParameter[] {
            OracleDataAccess.CreateParameter("P_SIGA_DOWNLOAD", OracleDbType.RefCursor, -1, ParameterDirection.Output, null)};
            DataTable dt = OracleDataAccess.ExecuteDataTable("GEOSIGA.PKG_SIGA_DOWNLOAD.SP_LIST_SITE", parametros);
            return dt;
        }
        public DataTable ComboTema()
        {
            OracleParameter[] parametros = new OracleParameter[] {
            OracleDataAccess.CreateParameter("P_SIGA_DOWNLOAD", OracleDbType.RefCursor, -1, ParameterDirection.Output, null)};
            DataTable dt = OracleDataAccess.ExecuteDataTable("GEOSIGA.PKG_SIGA_DOWNLOAD.SP_COMBO_TEMA", parametros);
            return dt;
        }
        public DataTable DadosExcel(string pView)
        {
            OracleParameter[] parametros = new OracleParameter[] {
            OracleDataAccess.CreateParameter("P_NOM_VIEW", OracleDbType.Varchar2, 1000, ParameterDirection.Input, pView)
            ,OracleDataAccess.CreateParameter("P_SIGA_DOWNLOAD", OracleDbType.RefCursor, -1, ParameterDirection.Output, null)};
            DataTable dt = OracleDataAccess.ExecuteDataTable("GEOSIGA.PKG_SIGA_DOWNLOAD.SP_DADOS_GERAR_EXCEL", parametros);
            return dt;
        }
    }
}