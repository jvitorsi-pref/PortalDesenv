using Model.AreaRestrita.Website;
using Oracle.ManagedDataAccess.Client;
using PortalSiga.OracleDAL;
using System;
using System.Data;
using System.Web;

namespace PortalSiga.OracleDAL.AreaRestrita.Website
{
    public class GlossarioDAL
    {
        public GlossarioInfo Selecionar(string pCodigo)
        {
            OracleParameter[] parametros = new OracleParameter[] {
            OracleDataAccess.CreateParameter("P_ID", OracleDbType.Int32, 20, ParameterDirection.Input, Convert.ToInt32(pCodigo))
            ,OracleDataAccess.CreateParameter("P_SIGA_TUTORIAIS", OracleDbType.RefCursor, -1, ParameterDirection.Output, null)};
            DataTable dt = OracleDataAccess.ExecuteDataTable("GEOSIGA.PKG_SIGA_GLOSSARIO.SP_SELECT", parametros);

            if (dt.Rows.Count > 0)
            {
                DataRow dr = dt.Rows[0];
                return new GlossarioInfo(dr["ID"].ToString()
                                      , dr["DSC_TITULO"].ToString()
                                      , dr["DSC_DESCRICAO"].ToString()
                                      , dr["IND_DESTAQUE"].ToString());
            }
            else
            {
                return null;
            }
        }
        public void Incluir(GlossarioInfo Info)
        {
            OracleConnection conn = OracleDataAccess.GetOracleConnection();
            conn.Open();
            OracleTransaction trans = conn.BeginTransaction();

            try
            {
                OracleParameter[] parametros = new OracleParameter[] {
                OracleDataAccess.CreateParameter("P_DSC_TITULO", OracleDbType.Varchar2,500, ParameterDirection.Input, Info.Titulo)
                ,OracleDataAccess.CreateParameter("P_DSC_DESCRICAO", OracleDbType.Varchar2,1000, ParameterDirection.Input, Info.Descricao)
                ,OracleDataAccess.CreateParameter("P_IND_DESTAQUE", OracleDbType.Varchar2,3, ParameterDirection.Input, Info.Disponivel)};
                OracleDataAccess.ExecuteNonQuery("GEOSIGA.PKG_SIGA_GLOSSARIO.SP_INSERT", parametros, conn, trans);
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
        public void Alterar(GlossarioInfo Info)
        {
            OracleConnection conn = OracleDataAccess.GetOracleConnection();
            conn.Open();
            OracleTransaction trans = conn.BeginTransaction();

            try
            {
                OracleParameter[] parametros = new OracleParameter[] {
                OracleDataAccess.CreateParameter("P_ID", OracleDbType.Varchar2,60, ParameterDirection.Input, Info.Codigo)
                ,OracleDataAccess.CreateParameter("P_DSC_TITULO", OracleDbType.Varchar2,500, ParameterDirection.Input, Info.Titulo)
                ,OracleDataAccess.CreateParameter("P_DSC_DESCRICAO", OracleDbType.Varchar2,1000, ParameterDirection.Input, Info.Descricao)
                ,OracleDataAccess.CreateParameter("P_IND_DESTAQUE", OracleDbType.Varchar2,3, ParameterDirection.Input, Info.Disponivel)};
                OracleDataAccess.ExecuteNonQuery("GEOSIGA.PKG_SIGA_GLOSSARIO.SP_UPDATE", parametros, conn, trans);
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
            OracleDataAccess.ExecuteNonQuery("GEOSIGA.PKG_SIGA_GLOSSARIO.SP_DELETE", parametros);
        }
        public DataTable Listar()
        {
            OracleParameter[] parametros = new OracleParameter[] {
            OracleDataAccess.CreateParameter("P_SIGA_NOTICIAS", OracleDbType.RefCursor, -1, ParameterDirection.Output, null)};
            DataTable dt = OracleDataAccess.ExecuteDataTable("GEOSIGA.PKG_SIGA_GLOSSARIO.SP_LIST", parametros);
            return dt;
        }

    }
}