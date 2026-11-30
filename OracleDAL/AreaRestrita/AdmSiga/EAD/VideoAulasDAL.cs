using Oracle.ManagedDataAccess.Client;
using PortalSiga.Model.AreaRestrita.AdmSiga.EAD;
using System;
using System.Data;

namespace PortalSiga.OracleDAL.AreaRestrita.AdmSiga.EAD
{
    public class VideoAulasDAL
    {
        public VideoaulasInfo Selecionar(string pCodigo)
        {
            OracleParameter[] parametros = new OracleParameter[] {
            OracleDataAccess.CreateParameter("P_ID", OracleDbType.Int32,100, ParameterDirection.Input, Convert.ToInt32(pCodigo))
            ,OracleDataAccess.CreateParameter("P_SIGA_VIDEO_AULA", OracleDbType.RefCursor, -1, ParameterDirection.Output, null)};
            DataTable dtInfo = OracleDataAccess.ExecuteDataTable("GEOSIGA.PKG_SIGA_VIDEO_AULA.SP_SELECT", parametros);

            if (dtInfo.Rows.Count > 0)
            {
                DataRow drInfo = dtInfo.Rows[0];
                return new VideoaulasInfo(drInfo["ID"].ToString()
                                     , drInfo["DSC_NOM_VIDEO"].ToString()
                                     , drInfo["DSC_DESCRICAO"].ToString()
                                     , drInfo["DSC_ARQ_VIDEO"].ToString()
                                     , drInfo["IND_TIPO"].ToString());
            }
            else
            {
                return null;
            }
        }
        public DataTable Listar()
        {
            OracleParameter[] parametros = new OracleParameter[] {
            OracleDataAccess.CreateParameter("P_SIGA_VIDEO_AULA", OracleDbType.RefCursor, -1, ParameterDirection.Output, null)};
            DataTable dt = OracleDataAccess.ExecuteDataTable("GEOSIGA.PKG_SIGA_VIDEO_AULA.SP_LIST", parametros);
            return dt;
        }
        public DataTable ListarPorTipo(string pTipo)
        {
            OracleParameter[] parametros = new OracleParameter[] {
            OracleDataAccess.CreateParameter("P_IND_TIPO", OracleDbType.Varchar2,10, ParameterDirection.Input, pTipo)
            ,OracleDataAccess.CreateParameter("P_SIGA_VIDEO_AULA", OracleDbType.RefCursor, -1, ParameterDirection.Output, null)};
            DataTable dt = OracleDataAccess.ExecuteDataTable("GEOSIGA.PKG_SIGA_VIDEO_AULA.SP_LIST_BY_TYPE", parametros);
            return dt;
        }
        public void Alterar(VideoaulasInfo Info)
        {
            OracleConnection conn = OracleDataAccess.GetOracleConnection();
            conn.Open();
            OracleTransaction trans = conn.BeginTransaction();

            try
            {
                OracleParameter[] parametros = new OracleParameter[] {
                  OracleDataAccess.CreateParameter("P_ID", OracleDbType.Int32,50, ParameterDirection.Input, Convert.ToInt32(Info.Id))
                , OracleDataAccess.CreateParameter("P_DSC_NOM_VIDEO", OracleDbType.Varchar2,100, ParameterDirection.Input, Info.DscNome)
                , OracleDataAccess.CreateParameter("P_DSC_DESCRICAO", OracleDbType.Varchar2,1000, ParameterDirection.Input, Info.DscDescricao)
                , OracleDataAccess.CreateParameter("P_IND_TIPO", OracleDbType.Varchar2,10, ParameterDirection.Input, Info.IndTipo)};
                OracleDataAccess.ExecuteNonQuery("GEOSIGA.PKG_SIGA_VIDEO_AULA.SP_UPDATE", parametros, conn, trans);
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
        public void Incluir(VideoaulasInfo Info)
        {
            OracleConnection conn = OracleDataAccess.GetOracleConnection();
            conn.Open();
            OracleTransaction trans = conn.BeginTransaction();

            try
            {
                OracleParameter[] parametros = new OracleParameter[] {
                  OracleDataAccess.CreateParameter("P_DSC_NOM_VIDEO", OracleDbType.Varchar2,100, ParameterDirection.Input, Info.DscNome)
                , OracleDataAccess.CreateParameter("P_DSC_DESCRICAO", OracleDbType.Varchar2,1000, ParameterDirection.Input, Info.DscDescricao)
                , OracleDataAccess.CreateParameter("P_DSC_ARQ_VIDE", OracleDbType.Varchar2,2048, ParameterDirection.Input, Info.DscArqVideo)
                , OracleDataAccess.CreateParameter("P_IND_TIPO", OracleDbType.Varchar2,10, ParameterDirection.Input, Info.IndTipo)};
                OracleDataAccess.ExecuteNonQuery("GEOSIGA.PKG_SIGA_VIDEO_AULA.SP_INSERT", parametros, conn, trans);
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
        public DataTable Pesquisar(string pCodigo)
        {
            OracleParameter[] parametros = new OracleParameter[] {
            OracleDataAccess.CreateParameter("P_NOME", OracleDbType.Varchar2, 150, ParameterDirection.Input,(pCodigo))
            ,OracleDataAccess.CreateParameter("P_SIGA_VIDEO_AULA", OracleDbType.RefCursor, -1, ParameterDirection.Output, null)};
            DataTable dt = OracleDataAccess.ExecuteDataTable("GEOSIGA.PKG_SIGA_VIDEO_AULA.SP_SEARCH", parametros);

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
                OracleDataAccess.ExecuteNonQuery("GEOSIGA.PKG_SIGA_VIDEO_AULA.SP_DELETE", parametros, conn, trans);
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
    }
}