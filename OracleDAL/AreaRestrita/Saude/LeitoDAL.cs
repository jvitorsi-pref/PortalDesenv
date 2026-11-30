using Oracle.ManagedDataAccess.Client;
using PortalSiga.Model.AreaRestrita.Saude;
using PortalSiga.OracleDAL;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;

namespace PortalSiga.OracleDAL.AreaRestrita.Saude
{
    public class LeitoDAL
    {
        public LeitoInfo Selecionar(string pCodigo)
        {
            OracleParameter[] parametros = new OracleParameter[]
            {OracleDataAccess.CreateParameter("P_ID", OracleDbType.Int32,20,ParameterDirection.Input,Convert.ToInt32(pCodigo))
              ,OracleDataAccess.CreateParameter("P_SAU_LEITO",OracleDbType.RefCursor, -1,ParameterDirection.Output, null)};
            DataTable dt = OracleDataAccess.ExecuteDataTable("GEOSIGA.PKG_SAU_LEITO.SP_SELECT", parametros);

            if (dt.Rows.Count > 0)
            {
                DataRow dr = dt.Rows[0];
                return new LeitoInfo(dr["ID"].ToString()
                                    , dr["ID_EQUIPAMENTO"].ToString()
                                    , dr["NUM_TOT_LEITO_INTERN"].ToString()
                                    , dr["NUM_TOT_LEITO_UTI"].ToString()
                                    , dr["DSC_OBS_LEITO_UTI"].ToString()
                                    , dr["DSC_TPO_EQUIPAMENTO"].ToString()
                                    , null);
                                    
            }
            else
            {
                return null;
            }

        }
        public void Incluir(LeitoInfo Info)
        {
            OracleConnection conn = OracleDataAccess.GetOracleConnection();
            conn.Open();
            OracleTransaction transacao = conn.BeginTransaction();

            try
            {
                                    OracleParameter[] parametros = new OracleParameter[] {
                         OracleDataAccess.CreateParameter("P_ID_EQUIPAMENTO",            OracleDbType.Varchar2, 100,   ParameterDirection.Input,Info.IDEquipamento)
                        ,OracleDataAccess.CreateParameter("P_NUM_TOT_LEITO_INTERN",      OracleDbType.Int32, 10,       ParameterDirection.Input, Convert.ToInt32(Info.NumTotLeitoIntern))
                        ,OracleDataAccess.CreateParameter("P_NUM_TOT_LEITO_UTI",         OracleDbType.Int32, 10,       ParameterDirection.Input, Convert.ToInt32 (Info.NumTotLeitoUTI))
                        ,OracleDataAccess.CreateParameter("P_DSC_OBS_LEITO_UTI",         OracleDbType.Varchar2,100,    ParameterDirection.Input,Info.DscObsLeitoUTI)
                        ,OracleDataAccess.CreateParameter("P_DSC_TPO_EQUIPAMENTO",       OracleDbType.Varchar2,100,    ParameterDirection.Input,Info.DscTpoEquipamento)
                        ,OracleDataAccess.CreateParameter("P_ID_TPO_EQUIPAMENTO",        OracleDbType.Int32, 10,       ParameterDirection.Input, Convert.ToInt32(Info.IDTpoEquipamento))};
                        OracleDataAccess.ExecuteNonQuery("GEOSIGA.PKG_SAU_LEITO.SP_INSERT", parametros, conn, transacao);
                transacao.Commit();
            }
            catch (Exception ex)
            {
                transacao.Rollback();
                throw ex;
            }
            finally
            {
                conn.Close();
                conn.Dispose();
            }

        }
        public void Alterar(LeitoInfo Info)
        {
            OracleConnection conn = OracleDataAccess.GetOracleConnection();
            conn.Open();
            OracleTransaction transacao = conn.BeginTransaction();

            try
            {
                OracleParameter[] parametros = new OracleParameter[] {
                         OracleDataAccess.CreateParameter("P_ID",                        OracleDbType.Int32,150,       ParameterDirection.Input, Convert.ToInt32(Info.ID))
                        ,OracleDataAccess.CreateParameter("P_ID_EQUIPAMENTO",            OracleDbType.Varchar2, 100,   ParameterDirection.Input,Info.IDEquipamento)
                        ,OracleDataAccess.CreateParameter("P_NUM_TOT_LEITO_INTERN",      OracleDbType.Int32, 10,       ParameterDirection.Input, Convert.ToInt32(Info.NumTotLeitoIntern))
                        ,OracleDataAccess.CreateParameter("P_NUM_TOT_LEITO_UTI",         OracleDbType.Int32, 10,       ParameterDirection.Input, Convert.ToInt32 (Info.NumTotLeitoUTI))
                        ,OracleDataAccess.CreateParameter("P_DSC_OBS_LEITO_UTI",         OracleDbType.Varchar2,100,    ParameterDirection.Input,Info.DscObsLeitoUTI)
                        ,OracleDataAccess.CreateParameter("P_DSC_TPO_EQUIPAMENTO",       OracleDbType.Varchar2,100,    ParameterDirection.Input,Info.DscTpoEquipamento)
                        ,OracleDataAccess.CreateParameter("P_ID_TPO_EQUIPAMENTO",        OracleDbType.Int32, 10,       ParameterDirection.Input, Convert.ToInt32(Info.IDTpoEquipamento))};
                OracleDataAccess.ExecuteNonQuery("GEOSIGA.PKG_SAU_LEITO.SP_UPDATE", parametros, conn, transacao);
                transacao.Commit();
            }
            catch (Exception ex)
            {
                transacao.Rollback();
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
                    OracleDataAccess.CreateParameter("P_SAU_LEITO", OracleDbType.RefCursor, -1, ParameterDirection.Output, null)};
            DataTable dt = OracleDataAccess.ExecuteDataTable("GEOSIGA.PKG_SAU_LEITO.SP_LIST", parametros);
            return dt;
        }
        public DataTable Pesquisar(string pCodigo)
        {
            OracleParameter[] parametros = new OracleParameter[] {
            OracleDataAccess.CreateParameter("P_ID_EQUIPAMENTO", OracleDbType.Varchar2, 150, ParameterDirection.Input,(pCodigo))
            ,OracleDataAccess.CreateParameter("P_SAU_LEITO", OracleDbType.RefCursor, -1, ParameterDirection.Output, null)};
            DataTable dt = OracleDataAccess.ExecuteDataTable("GEOSIGA.PKG_SAU_LEITO.SP_SEARCH", parametros);

            return dt;
        }

        public void Deletar(string pCodigo)
        {
            OracleConnection conn = OracleDataAccess.GetOracleConnection();
            conn.Open();
            OracleTransaction transacao = conn.BeginTransaction();

            try
            {
                OracleParameter[] parametros = new OracleParameter[] {
                OracleDataAccess.CreateParameter("P_ID", OracleDbType.Int32, 500, ParameterDirection.Input, Convert.ToInt32(pCodigo))};
                OracleDataAccess.ExecuteNonQuery("GEOSIGA.PKG_SAU_LEITO.SP_DELETE", parametros, conn, transacao);
                transacao.Commit();
            }
            catch (Exception ex)
            {
                transacao.Rollback();
                throw ex;
            }
            finally
            {
                conn.Close();
                conn.Dispose();
            }


        }

        public DataTable ComboDscEquipamento()
        {
            OracleParameter[] parametros = new OracleParameter[] {
            OracleDataAccess.CreateParameter("P_SAU_LEITO", OracleDbType.RefCursor,-1,ParameterDirection.Output ,null)};
            return OracleDataAccess.ExecuteDataTable("GEOSIGA.PKG_SAU_LEITO.SP_COMBO_EQUIPAMENTO_DSC", parametros);
        }
      
        public DataTable ComboEquipamento_ID()
        {
            OracleParameter[] parametros = new OracleParameter[] {
            OracleDataAccess.CreateParameter("P_SAU_LEITO", OracleDbType.RefCursor,-1,ParameterDirection.Output ,null)};
            return OracleDataAccess.ExecuteDataTable("GEOSIGA.PKG_SAU_LEITO.SP_COMBO_EQUIPAMENTO_ID", parametros);
        }

    


    }
}