using Oracle.ManagedDataAccess.Client;
using PortalSiga.Model.AreaRestrita.Transito;
using PortalSiga.OracleDAL;
using System;
using System.Data;

namespace PortalSiga.OracleDAL.AreaRestrita.Transito
{
    public class HierarquizacaoViariaDAL
    {
        public HierarquizacaoViariaInfo Selecionar(string pCodigo)
        {
            OracleParameter[] parametros = new OracleParameter[] {
            OracleDataAccess.CreateParameter("P_ID", OracleDbType.Int32, 20, ParameterDirection.Input, Convert.ToInt32(pCodigo))
            ,OracleDataAccess.CreateParameter("P_MUR_HIERARQUIZACAO", OracleDbType.RefCursor, -1, ParameterDirection.Output, null)};
            DataTable dt = OracleDataAccess.ExecuteDataTable("GEOSIGA.PKG_MUR_HIERARQUIZACAO.SP_SELECT", parametros);

            if (dt.Rows.Count > 0)
            {
                DataRow dr = dt.Rows[0];
                return new HierarquizacaoViariaInfo(dr["ID"].ToString()
                                                  , dr["COD_LOGRADOURO"].ToString()
                                                  , dr["DSC_HIERARQUIZACAO"].ToString());
            }
            else
            {
                return null;
            }
        }

        public void Alterar(HierarquizacaoViariaInfo Info)
        {
            OracleConnection conn = OracleDataAccess.GetOracleConnection();
            conn.Open();
            OracleTransaction trans = conn.BeginTransaction();

            try
            {
                OracleParameter[] parametros = new OracleParameter[] {
                OracleDataAccess.CreateParameter("P_ID", OracleDbType.Int32, 150, ParameterDirection.Input, Convert.ToInt32(Info.Id))
                ,OracleDataAccess.CreateParameter("P_DSC_HIERARQUIZACAO", OracleDbType.Varchar2, 100, ParameterDirection.Input, Info.DscHierarquizacao)};
                OracleDataAccess.ExecuteNonQuery("GEOSIGA.PKG_MUR_HIERARQUIZACAO.SP_UPDATE", parametros, conn, trans);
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
            ,OracleDataAccess.CreateParameter("P_MUR_HIERARQUIZACAO", OracleDbType.RefCursor, -1, ParameterDirection.Output, null)};
            DataTable dt = OracleDataAccess.ExecuteDataTable("GEOSIGA.PKG_MUR_HIERARQUIZACAO.SP_SEARCH", parametros);

            return dt;
        }

        public DataTable Listar()
        {
            OracleParameter[] parametros = new OracleParameter[] {
            OracleDataAccess.CreateParameter("P_MUR_HIERARQUIZACAO", OracleDbType.RefCursor, -1, ParameterDirection.Output, null)};
            DataTable dt = OracleDataAccess.ExecuteDataTable("GEOSIGA.PKG_MUR_HIERARQUIZACAO.SP_LIST", parametros);
            return dt;
        }

        public DataTable ComboHierarquizacao()
        {
            OracleParameter[] parametros = new OracleParameter[] {
            OracleDataAccess.CreateParameter("P_MUR_HIERARQUIZACAO", OracleDbType.RefCursor,-1,ParameterDirection.Output ,null)};
            return OracleDataAccess.ExecuteDataTable("GEOSIGA.PKG_MUR_HIERARQUIZACAO.SP_HIERARQUIZACAO", parametros);
        }

        public DataTable ComboIDHierarquizacao(string pCodLogradouro)
        {
            OracleParameter[] parametros = new OracleParameter[] {
            OracleDataAccess.CreateParameter("P_COD_LOGRADOURO", OracleDbType.Int32, 60, ParameterDirection.Input, (pCodLogradouro)),
            OracleDataAccess.CreateParameter("P_MUR_HIERARQUIZACAO", OracleDbType.RefCursor, -1, ParameterDirection.Output, null)
            };

            return OracleDataAccess.ExecuteDataTable("GEOSIGA.PKG_MUR_HIERARQUIZACAO.SP_ID_HIERARQUIZACAO", parametros);
        }

        public DataTable ObterHierarquizacaoPorID(string pId)
        {
            OracleParameter[] parametros = new OracleParameter[] {
            OracleDataAccess.CreateParameter("P_ID", OracleDbType.Int32, 60, ParameterDirection.Input, (pId)),
            OracleDataAccess.CreateParameter("P_MUR_HIERARQUIZACAO", OracleDbType.RefCursor, -1, ParameterDirection.Output, null)
            };

            return OracleDataAccess.ExecuteDataTable("GEOSIGA.PKG_MUR_HIERARQUIZACAO.SP_DSC_HIERARQUIZACAO", parametros);
        }

    }
}