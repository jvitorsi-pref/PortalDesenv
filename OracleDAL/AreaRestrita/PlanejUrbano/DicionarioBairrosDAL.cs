using PortalSiga.Model.AreaRestrita.PlanejUrbano;
using Oracle.ManagedDataAccess.Client;
using System;
using System.Data;

namespace PortalSiga.OracleDAL.AreaRestrita.PlanejUrbano
{
    public class DicionarioBairrosDAL
    {
        public DicionarioBairrosInfo Selecionar(string pCodigo)
        {
            OracleParameter[] parametros = new OracleParameter[] {
            OracleDataAccess.CreateParameter("P_COD_BAIRRO", OracleDbType.Int32, 20, ParameterDirection.Input, Convert.ToInt32(pCodigo))
            ,OracleDataAccess.CreateParameter("P_DPU_BAIRRO", OracleDbType.RefCursor, -1, ParameterDirection.Output, null)};
            DataTable dt = OracleDataAccess.ExecuteDataTable("GEOSIGA.PKG_DPU_BAIRRO.SP_SELECT", parametros);
            if (dt.Rows.Count > 0)
            {
                DataRow dr = dt.Rows[0];
                return new DicionarioBairrosInfo(dr["COD_BAIRRO"].ToString()
                                               , dr["NOM_BAIRRO"].ToString()
                                               , dr["DSC_HISTORIA"].ToString()
                                               , dr["DSC_LEGISLACAO"].ToString()
                                               , dr["DSC_LOTEAMENTO"].ToString()
                                               , dr["DSC_FONTE"].ToString());
            }
            else
            {
                return null;
            }
        }
        public void Incluir(DicionarioBairrosInfo Info)
        {
            OracleConnection conn = OracleDataAccess.GetOracleConnection();
            conn.Open();
            OracleTransaction trans = conn.BeginTransaction();
            try
            {
                OracleParameter[] parametros = new OracleParameter[] {
                OracleDataAccess.CreateParameter("P_COD_BAIRRO", OracleDbType.Int32,100, ParameterDirection.Input, Convert.ToInt32(Info.CodBairro))
                ,OracleDataAccess.CreateParameter("P_DSC_HISTORIA", OracleDbType.Varchar2,4000, ParameterDirection.Input, Info.DscHistoria)
                ,OracleDataAccess.CreateParameter("P_DSC_LEGISLACAO", OracleDbType.Varchar2,4000, ParameterDirection.Input, Info.DscLegislacao)
                ,OracleDataAccess.CreateParameter("P_DSC_LOTEAMENTO", OracleDbType.Varchar2,4000, ParameterDirection.Input, Info.DscLoteamentos)
                ,OracleDataAccess.CreateParameter("P_DSC_FONTE", OracleDbType.Varchar2,4000, ParameterDirection.Input, Info.DscFonte)};
                OracleDataAccess.ExecuteNonQuery("GEOSIGA.PKG_DPU_BAIRRO.SP_INSERT", parametros, conn, trans);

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
        public void Alterar(DicionarioBairrosInfo Info)
        {
            OracleConnection conn = OracleDataAccess.GetOracleConnection();
            conn.Open();
            OracleTransaction trans = conn.BeginTransaction();
            try
            {
                OracleParameter[] parametros = new OracleParameter[] {
                OracleDataAccess.CreateParameter("P_COD_BAIRRO", OracleDbType.Int32,100, ParameterDirection.Input, Convert.ToInt32(Info.CodBairro))
                ,OracleDataAccess.CreateParameter("P_DSC_HISTORIA", OracleDbType.Varchar2,4000, ParameterDirection.Input, Info.DscHistoria)
                ,OracleDataAccess.CreateParameter("P_DSC_LEGISLACAO", OracleDbType.Varchar2,4000, ParameterDirection.Input, Info.DscLegislacao)
                ,OracleDataAccess.CreateParameter("P_DSC_LOTEAMENTO", OracleDbType.Varchar2,4000, ParameterDirection.Input, Info.DscLoteamentos)
                ,OracleDataAccess.CreateParameter("P_DSC_FONTE", OracleDbType.Varchar2,4000, ParameterDirection.Input, Info.DscFonte)};
                OracleDataAccess.ExecuteNonQuery("GEOSIGA.PKG_DPU_BAIRRO.SP_UPDATE", parametros, conn, trans);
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
            OracleDataAccess.CreateParameter("P_DPU_BAIRRO", OracleDbType.RefCursor, -1, ParameterDirection.Output, null)};
            DataTable dt = OracleDataAccess.ExecuteDataTable("GEOSIGA.PKG_DPU_BAIRRO.SP_LIST", parametros);
            return dt;
        }
        public DataTable Pesquisar(string pNome)
        {
            OracleParameter[] parametros = new OracleParameter[] {
            OracleDataAccess.CreateParameter("P_NOME", OracleDbType.Varchar2, 1000, ParameterDirection.Input, pNome)
            ,OracleDataAccess.CreateParameter("P_DPU_BAIRRO", OracleDbType.RefCursor,-1,ParameterDirection.Output ,null)};
            DataTable dtLista = OracleDataAccess.ExecuteDataTable("GEOSIGA.PKG_DPU_BAIRRO.SP_SEARCH", parametros);
            return dtLista;
        }
    }
}