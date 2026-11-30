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
    public class TpoEquipamentoDAL
    {
        public TpoEquipamentoInfo Selecionar(string pCodigo)
        {
            OracleParameter[] parametros = new OracleParameter[]
            {OracleDataAccess.CreateParameter("P_ID", OracleDbType.Int32,20,ParameterDirection.Input,Convert.ToInt32(pCodigo))
              ,OracleDataAccess.CreateParameter("P_SAU_TPO_EQUIPAMENTO",OracleDbType.RefCursor, -1,ParameterDirection.Output, null)};
            DataTable dt = OracleDataAccess.ExecuteDataTable("GEOSIGA.PKG_SAU_TPO_EQUIPAMENTO.SP_SELECT", parametros);

            if (dt.Rows.Count > 0)
            {
                DataRow dr = dt.Rows[0];
                return new TpoEquipamentoInfo(dr["ID"].ToString()
                                    , dr["ID_EQUIPAMENTO"].ToString()
                                    , dr["ID_TPO_EQUIPAMENTO"].ToString()
                                    , dr["DSC_TPO_EQUIPAMENTO"].ToString());
            }
            else
            {
                return null;
            }

        }
        public void Incluir(TpoEquipamentoInfo Info)
        {
            OracleConnection conn = OracleDataAccess.GetOracleConnection();
            conn.Open();
            OracleTransaction transacao = conn.BeginTransaction();

            try
            {

                OracleParameter[] parametros = new OracleParameter[] {
                         OracleDataAccess.CreateParameter("P_ID_EQUIPAMENTO",            OracleDbType.Int32, 10,       ParameterDirection.Input, Convert.ToInt32(Info.IdEquipamento))
                        ,OracleDataAccess.CreateParameter("P_ID_TPO_EQUIPAMENTO",        OracleDbType.Int32, 10,       ParameterDirection.Input, Convert.ToInt32(Info.IdTpoEquipamento))
                        ,OracleDataAccess.CreateParameter("P_DSC_TPO_EQUIPAMENTO",       OracleDbType.Varchar2,100,    ParameterDirection.Input,Info.DscTpoEquipamento)};
                OracleDataAccess.ExecuteNonQuery("GEOSIGA.PKG_SAU_TPO_EQUIPAMENTO.SP_INSERT", parametros, conn, transacao);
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
        public void Alterar (TpoEquipamentoInfo Info)
        {
            OracleConnection conn = OracleDataAccess.GetOracleConnection();
            conn.Open();
            OracleTransaction transacao = conn.BeginTransaction();
                    
            try
            {

                 OracleParameter[] parametros = new OracleParameter[] {
                         OracleDataAccess.CreateParameter("P_ID",                        OracleDbType.Int32, 10,       ParameterDirection.Input, Convert.ToInt32(Info.ID))
                        ,OracleDataAccess.CreateParameter("P_ID_EQUIPAMENTO",            OracleDbType.Int32, 10,       ParameterDirection.Input, Convert.ToInt32(Info.IdEquipamento))
                        ,OracleDataAccess.CreateParameter("P_ID_TPO_EQUIPAMENTO",        OracleDbType.Int32, 10,       ParameterDirection.Input, Convert.ToInt32(Info.IdTpoEquipamento))
                        ,OracleDataAccess.CreateParameter("P_DSC_TPO_EQUIPAMENTO",       OracleDbType.Varchar2,100,    ParameterDirection.Input,Info.DscTpoEquipamento)};
                OracleDataAccess.ExecuteNonQuery("GEOSIGA.PKG_SAU_TPO_EQUIPAMENTO.SP_UPDATE", parametros, conn, transacao);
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
                    OracleDataAccess.CreateParameter("P_SAU_TPO_EQUIPAMENTO", OracleDbType.RefCursor, -1, ParameterDirection.Output, null)};
            DataTable dt = OracleDataAccess.ExecuteDataTable("GEOSIGA.PKG_SAU_TPO_EQUIPAMENTO.SP_LIST", parametros);
            return dt;
        }
        public DataTable Pesquisar(string pCodigo)
        {
            OracleParameter[] parametros = new OracleParameter[] {
            OracleDataAccess.CreateParameter("P_ID_EQUIPAMENTO", OracleDbType.Varchar2, 150, ParameterDirection.Input,(pCodigo))
            ,OracleDataAccess.CreateParameter("P_SAU_TPO_EQUIPAMENTO", OracleDbType.RefCursor, -1, ParameterDirection.Output, null)};
            DataTable dt = OracleDataAccess.ExecuteDataTable("GEOSIGA.PKG_SAU_TPO_EQUIPAMENTO.SP_SEARCH", parametros);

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
                OracleDataAccess.ExecuteNonQuery("GEOSIGA.PKG_SAU_TPO_EQUIPAMENTO.SP_DELETE", parametros, conn, transacao);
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
            OracleDataAccess.CreateParameter("P_SAU_TPO_EQUIPAMENTO", OracleDbType.RefCursor,-1,ParameterDirection.Output ,null)};
            return OracleDataAccess.ExecuteDataTable("GEOSIGA.PKG_SAU_TPO_EQUIPAMENTO.SP_COMBO_DSC_EQUIPAMENTO", parametros);
        }
        public DataTable ComboEquipamento_ID()
        {
            OracleParameter[] parametros = new OracleParameter[] {
            OracleDataAccess.CreateParameter("P_SAU_TPO_EQUIPAMENTO", OracleDbType.RefCursor,-1,ParameterDirection.Output ,null)};
            return OracleDataAccess.ExecuteDataTable("GEOSIGA.PKG_SAU_TPO_EQUIPAMENTO.SP_COMBO_EQUIPAMENTO_ID", parametros);
        }

    }
}
