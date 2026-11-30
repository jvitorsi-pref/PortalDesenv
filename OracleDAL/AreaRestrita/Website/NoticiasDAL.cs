using System;
using System.Data;
using PortalSiga.Model.AreaRestrita.Website;
using Oracle.ManagedDataAccess.Client;

namespace PortalSiga.OracleDAL.AreaRestrita.Website
{
    public class NoticiasDAL
    {
        public NoticiasInfo Selecionar(string pCodigo)
        {
            OracleParameter[] parametros = new OracleParameter[] {
            OracleDataAccess.CreateParameter("P_ID", OracleDbType.Int32, 20, ParameterDirection.Input, Convert.ToInt32(pCodigo))
            ,OracleDataAccess.CreateParameter("P_SIGA_TUTORIAIS", OracleDbType.RefCursor, -1, ParameterDirection.Output, null)};
            DataTable dt = OracleDataAccess.ExecuteDataTable("GEOSIGA.PKG_SIGA_NOTICIAS.SP_SELECT", parametros);

            if (dt.Rows.Count > 0)
            {
                DataRow dr = dt.Rows[0];
                return new NoticiasInfo(dr["ID"].ToString()
                                      , dr["DSC_TITULO"].ToString()
                                      , dr["USR_CRIACAO"].ToString()
                                      , dr["DTA_CRIACAO"].ToString()
                                      , dr["NOM_TEMA"].ToString()
                                      , dr["DSC_TAGS"].ToString()
                                      , dr["DSC_URL"].ToString()
                                      , dr["IND_DESTAQUE"].ToString()
                                      , dr["NUM_ACESSO"].ToString()
                                      , dr["DTA_NOTICIA"].ToString()
                                      , dr["URL_IMAGEM"].ToString());
            }
            else
            {
                return null;
            }
        }
        public void Incluir(NoticiasInfo Info)
        {
            OracleConnection conn = OracleDataAccess.GetOracleConnection();
            conn.Open();
            OracleTransaction trans = conn.BeginTransaction();

            try
            {
                OracleParameter[] parametros = new OracleParameter[] {
                OracleDataAccess.CreateParameter("P_DSC_TITULO", OracleDbType.Varchar2,1000, ParameterDirection.Input, Info.Titulo)
                ,OracleDataAccess.CreateParameter("P_USR_CRIACAO", OracleDbType.Varchar2,1000, ParameterDirection.Input, Info.Usuario)
                ,OracleDataAccess.CreateParameter("P_NOM_TEMA", OracleDbType.Varchar2,1000, ParameterDirection.Input, Info.NomTema)
                ,OracleDataAccess.CreateParameter("P_DSC_TAGS", OracleDbType.Varchar2,1000, ParameterDirection.Input, Info.Tags)
                ,OracleDataAccess.CreateParameter("P_DSC_URL", OracleDbType.Varchar2,1000, ParameterDirection.Input, Info.Url)
                ,OracleDataAccess.CreateParameter("P_IND_DESTAQUE", OracleDbType.Varchar2,30, ParameterDirection.Input, Info.Disponivel)
                ,OracleDataAccess.CreateParameter("P_DTA_NOTICIA", OracleDbType.Varchar2,10, ParameterDirection.Input, Info.DtaNoticia)
                ,OracleDataAccess.CreateParameter("P_URL_IMAGEM", OracleDbType.Varchar2,4000, ParameterDirection.Input, Info.UrlImagem)};
                OracleDataAccess.ExecuteNonQuery("GEOSIGA.PKG_SIGA_NOTICIAS.SP_INSERT", parametros, conn, trans);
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
        public void Alterar(NoticiasInfo Info)
        {
            OracleConnection conn = OracleDataAccess.GetOracleConnection();
            conn.Open();
            OracleTransaction trans = conn.BeginTransaction();

            try
            {
                OracleParameter[] parametros = new OracleParameter[] {
                OracleDataAccess.CreateParameter("P_ID", OracleDbType.Int32,60, ParameterDirection.Input, Convert.ToInt32(Info.Codigo))
                ,OracleDataAccess.CreateParameter("P_DSC_TITULO", OracleDbType.Varchar2,1000, ParameterDirection.Input, Info.Titulo)
                ,OracleDataAccess.CreateParameter("P_NOM_TEMA", OracleDbType.Varchar2,1000, ParameterDirection.Input, Info.NomTema)
                ,OracleDataAccess.CreateParameter("P_DSC_TAGS", OracleDbType.Varchar2,1000, ParameterDirection.Input, Info.Tags)
                ,OracleDataAccess.CreateParameter("P_IND_DESTAQUE", OracleDbType.Varchar2,30, ParameterDirection.Input, Info.Disponivel)
                ,OracleDataAccess.CreateParameter("P_DTA_NOTICIA", OracleDbType.Varchar2,10, ParameterDirection.Input, Info.DtaNoticia)
                ,OracleDataAccess.CreateParameter("P_URL_IMAGEM", OracleDbType.Varchar2,4000, ParameterDirection.Input, Info.UrlImagem)};
                OracleDataAccess.ExecuteNonQuery("GEOSIGA.PKG_SIGA_NOTICIAS.SP_UPDATE", parametros, conn, trans);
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
            OracleDataAccess.CreateParameter("P_ID", OracleDbType.Int32, 60, ParameterDirection.Input, Convert.ToInt32(pCodigo))};
            OracleDataAccess.ExecuteNonQuery("GEOSIGA.PKG_SIGA_NOTICIAS.SP_DELETE", parametros);
        }
        public DataTable Listar()
        {
            OracleParameter[] parametros = new OracleParameter[] {
            OracleDataAccess.CreateParameter("P_SIGA_NOTICIAS", OracleDbType.RefCursor, -1, ParameterDirection.Output, null)};
            DataTable dt = OracleDataAccess.ExecuteDataTable("GEOSIGA.PKG_SIGA_NOTICIAS.SP_LIST", parametros);
            return dt;
        }
        public void Contador(string pCodigo)
        {
            OracleParameter[] parametros = new OracleParameter[] {
            OracleDataAccess.CreateParameter("P_ID", OracleDbType.Int32, 60, ParameterDirection.Input, Convert.ToInt32(pCodigo))};
            OracleDataAccess.ExecuteNonQuery("GEOSIGA.PKG_SIGA_NOTICIAS.SP_CONTADOR", parametros);
        }
        public DataTable ListarNoticias()
        {
            OracleParameter[] parametros = new OracleParameter[] {
            OracleDataAccess.CreateParameter("P_SIGA_NOTICIAS", OracleDbType.RefCursor, -1, ParameterDirection.Output, null)};
            DataTable dt = OracleDataAccess.ExecuteDataTable("GEOSIGA.PKG_SIGA_NOTICIAS.SP_LIST_WEB", parametros);
            return dt;
        }
        public DataTable SelecionarNoticia(string pID)
        {
            OracleParameter[] parametros = new OracleParameter[] {
            OracleDataAccess.CreateParameter("P_SIGA_NOTICIAS", OracleDbType.Int32, -1, ParameterDirection.Input, Convert.ToInt32(pID))
            ,OracleDataAccess.CreateParameter("P_SIGA_NOTICIAS", OracleDbType.RefCursor, -1, ParameterDirection.Output, null)};
            DataTable dt = OracleDataAccess.ExecuteDataTable("GEOSIGA.PKG_SIGA_NOTICIAS.SP_SELECT", parametros);
            return dt;
        }
        public DataTable ListarUltimas10Noticias()
        {
            OracleParameter[] parametros = new OracleParameter[] {
            OracleDataAccess.CreateParameter("P_SIGA_NOTICIAS", OracleDbType.RefCursor, -1, ParameterDirection.Output, null)};
            DataTable dt = OracleDataAccess.ExecuteDataTable("GEOSIGA.PKG_SIGA_NOTICIAS.SP_LIST_WEB_10_LAST", parametros);
            return dt;
        }
    }
}