using PortalSiga.Model.AreaRestrita.PlanejUrbano;
using Oracle.ManagedDataAccess.Client;
using System;
using System.Data;

namespace PortalSiga.OracleDAL.AreaRestrita.PlanejUrbano
{
    public class DicionarioDAL
    {
        public DicionarioInfo Selecionar(string pCodigo)
        {
            OracleParameter[] parametros = new OracleParameter[] {
            OracleDataAccess.CreateParameter("P_COD_LOGRADOURO", OracleDbType.Int32, 20, ParameterDirection.Input, Convert.ToInt32(pCodigo))
            ,OracleDataAccess.CreateParameter("P_DPU_DICIONARIO", OracleDbType.RefCursor, -1, ParameterDirection.Output, null)};
            DataTable dt = OracleDataAccess.ExecuteDataTable("GEOSIGA.PKG_DPU_DICIONARIO.SP_SELECT", parametros);
            if (dt.Rows.Count > 0)
            {
                DataRow dr = dt.Rows[0];
                return new DicionarioInfo(dr["COD_LOGRADOURO"].ToString()
                                        , dr["DSC_HISTORIA"].ToString()
                                        , dr["DSC_FONTE"].ToString()
                                        , dr["DSC_TAGS"].ToString()
                                        , dr["NOME_LOGRAD_COMPLETO"].ToString());
            }
            else
            {
                return null;
            }
        }
        public void Incluir(DicionarioInfo Info)
        {
            OracleConnection conn = OracleDataAccess.GetOracleConnection();
            conn.Open();
            OracleTransaction trans = conn.BeginTransaction();
            try
            {
                OracleParameter[] parametros = new OracleParameter[] {
                OracleDataAccess.CreateParameter("P_COD_LOGRADOURO", OracleDbType.Int32,100, ParameterDirection.Input, Convert.ToInt32(Info.CodLogradouro))
                ,OracleDataAccess.CreateParameter("P_DSC_HISTORIA", OracleDbType.Varchar2,4000, ParameterDirection.Input, Info.DscHistoria)
                ,OracleDataAccess.CreateParameter("P_DSC_FONTE", OracleDbType.Varchar2,4000, ParameterDirection.Input, Info.DscFonte)
                ,OracleDataAccess.CreateParameter("P_DSC_TAGS", OracleDbType.Varchar2,2000, ParameterDirection.Input, Info.DscTags)};
                OracleDataAccess.ExecuteNonQuery("GEOSIGA.PKG_DPU_DICIONARIO.SP_INSERT", parametros, conn, trans);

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
        public void Alterar(DicionarioInfo Info)
        {
            OracleConnection conn = OracleDataAccess.GetOracleConnection();
            conn.Open();
            OracleTransaction trans = conn.BeginTransaction();
            try
            {
                OracleParameter[] parametros = new OracleParameter[] {
                OracleDataAccess.CreateParameter("P_COD_LOGRADOURO", OracleDbType.Int32,100, ParameterDirection.Input, Convert.ToInt32(Info.CodLogradouro))
                ,OracleDataAccess.CreateParameter("P_DSC_HISTORIA", OracleDbType.Varchar2,4000, ParameterDirection.Input, Info.DscHistoria)
                ,OracleDataAccess.CreateParameter("P_DSC_FONTE", OracleDbType.Varchar2,4000, ParameterDirection.Input, Info.DscFonte)
                ,OracleDataAccess.CreateParameter("P_DSC_TAGS", OracleDbType.Varchar2,2000, ParameterDirection.Input, Info.DscTags)};
                OracleDataAccess.ExecuteNonQuery("GEOSIGA.PKG_DPU_DICIONARIO.SP_UPDATE", parametros, conn, trans);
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
            OracleDataAccess.CreateParameter("P_DPU_DICIONARIO", OracleDbType.RefCursor, -1, ParameterDirection.Output, null)};
            DataTable dt = OracleDataAccess.ExecuteDataTable("GEOSIGA.PKG_DPU_DICIONARIO.SP_LIST", parametros);
            return dt;
        }
        public DataTable Pesquisar(string pNome)
        {
            OracleParameter[] parametros = new OracleParameter[] {
            OracleDataAccess.CreateParameter("P_NOME", OracleDbType.Varchar2, 1000, ParameterDirection.Input, pNome)
            ,OracleDataAccess.CreateParameter("P_DPU_DICIONARIO", OracleDbType.RefCursor,-1,ParameterDirection.Output ,null)};
            DataTable dtLista = OracleDataAccess.ExecuteDataTable("GEOSIGA.PKG_DPU_DICIONARIO.SP_SEARCH", parametros);
            return dtLista;
        }

        public DataTable Detalhes(string pCodigo)
        {
            OracleParameter[] parametros = new OracleParameter[] {
            OracleDataAccess.CreateParameter("P_COD_LOGRADOURO", OracleDbType.Int32, 20, ParameterDirection.Input, Convert.ToInt32(pCodigo))
            ,OracleDataAccess.CreateParameter("P_DPU_DICIONARIO", OracleDbType.RefCursor, -1, ParameterDirection.Output, null)};
            DataTable dt = OracleDataAccess.ExecuteDataTable("GEOSIGA.PKG_DPU_DICIONARIO.SP_DETALHES", parametros);
            return dt;
        }
        public void Acesso(string pNome)
        {
            OracleParameter[] parametros = new OracleParameter[] {
            OracleDataAccess.CreateParameter("P_NOME", OracleDbType.Varchar2, 1000, ParameterDirection.Input, pNome)};
            OracleDataAccess.ExecuteNonQuery("GEOSIGA.PKG_DPU_DICIONARIO.SP_ACESSO", parametros);
        }
        public DataTable Metrica()
        {
            OracleParameter[] parametros = new OracleParameter[] {
            OracleDataAccess.CreateParameter("P_DPU_DICIONARIO", OracleDbType.RefCursor, -1, ParameterDirection.Output, null)};
            DataTable dt = OracleDataAccess.ExecuteDataTable("GEOSIGA.PKG_DPU_DICIONARIO.SP_METRICA", parametros);
            return dt;
        }

    }
}