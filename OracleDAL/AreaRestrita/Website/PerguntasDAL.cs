using System;
using System.Data;
using PortalSiga.Model.AreaRestrita.Website;
using Oracle.ManagedDataAccess.Client;

namespace PortalSiga.OracleDAL.AreaRestrita.Website
{
    public class PerguntasDAL
    {
        public PerguntasInfo Selecionar(string pCodigo)
        {
            OracleParameter[] parametros = new OracleParameter[] {
            OracleDataAccess.CreateParameter("P_ID", OracleDbType.Int32, 20, ParameterDirection.Input, Convert.ToInt32(pCodigo))
            ,OracleDataAccess.CreateParameter("P_SIGA_PERGUNTA", OracleDbType.RefCursor, -1, ParameterDirection.Output, null)};
            DataTable dt = OracleDataAccess.ExecuteDataTable("GEOSIGA.PKG_SIGA_PERGUNTA.SP_SELECT", parametros);

            if (dt.Rows.Count > 0)
            {
                DataRow dr = dt.Rows[0];
                return new PerguntasInfo(dr["ID"].ToString()
                                        ,dr["DSC_TITULO"].ToString()
                                        ,dr["DSC_URL"].ToString()
                                        ,dr["IND_DESTAQUE"].ToString());
            }
            else
            {
                return null;
            }
        }
        public void Incluir(PerguntasInfo Info)
        {
            OracleConnection conn = OracleDataAccess.GetOracleConnection();
            conn.Open();
            OracleTransaction trans = conn.BeginTransaction();

            try
            {
                OracleParameter[] parametros = new OracleParameter[] {
                OracleDataAccess.CreateParameter("P_DSC_TITULO", OracleDbType.Varchar2,1000, ParameterDirection.Input, Info.Titulo)
                ,OracleDataAccess.CreateParameter("P_DSC_URL", OracleDbType.Varchar2,1000, ParameterDirection.Input, Info.Url)
                ,OracleDataAccess.CreateParameter("P_IND_DESTAQUE", OracleDbType.Varchar2,3, ParameterDirection.Input, Info.Disponivel)};
                OracleDataAccess.ExecuteNonQuery("GEOSIGA.PKG_SIGA_PERGUNTA.SP_INSERT", parametros, conn, trans);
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
        public void Alterar(PerguntasInfo Info)
        {
            OracleConnection conn = OracleDataAccess.GetOracleConnection();
            conn.Open();
            OracleTransaction trans = conn.BeginTransaction();

            try
            {
                OracleParameter[] parametros = new OracleParameter[] {
                OracleDataAccess.CreateParameter("P_ID", OracleDbType.Varchar2,60, ParameterDirection.Input, Info.Codigo)
                ,OracleDataAccess.CreateParameter("P_DSC_TITULO", OracleDbType.Varchar2,1000, ParameterDirection.Input, Info.Titulo)
                ,OracleDataAccess.CreateParameter("P_DSC_URL", OracleDbType.Varchar2,1000, ParameterDirection.Input, Info.Url)
                ,OracleDataAccess.CreateParameter("P_IND_DESTAQUE", OracleDbType.Varchar2,3, ParameterDirection.Input, Info.Disponivel)};
                OracleDataAccess.ExecuteNonQuery("GEOSIGA.PKG_SIGA_PERGUNTA.SP_UPDATE", parametros, conn, trans);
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
            OracleDataAccess.ExecuteNonQuery("GEOSIGA.PKG_SIGA_PERGUNTA.SP_DELETE", parametros);
        }
        public DataTable Listar()
        {
            OracleParameter[] parametros = new OracleParameter[] {
            OracleDataAccess.CreateParameter("P_SIGA_PERGUNTA", OracleDbType.RefCursor, -1, ParameterDirection.Output, null)};
            DataTable dt = OracleDataAccess.ExecuteDataTable("GEOSIGA.PKG_SIGA_PERGUNTA.SP_LIST", parametros);
            return dt;
        }

    }
}