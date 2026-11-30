using Oracle.ManagedDataAccess.Client;
using PortalSiga.Model.AreaRestrita.AdmSiga.GGI;
using System;
using System.Data;

namespace PortalSiga.OracleDAL.AreaRestrita.AdmSiga.GGI
{
    public class GGINomeacaoDAL
    {
        public GGINomeacaoInfo Selecionar(string pCodigo)
        {
            OracleParameter[] parametros = new OracleParameter[] {
            OracleDataAccess.CreateParameter("P_ID", OracleDbType.Int32,100, ParameterDirection.Input, Convert.ToInt32(pCodigo))
            ,OracleDataAccess.CreateParameter("P_SIGA_GGI_NOMEADOS", OracleDbType.RefCursor, -1, ParameterDirection.Output, null)};
            DataTable dtInfo = OracleDataAccess.ExecuteDataTable("GEOSIGA.PKG_SIGA_GGI_NOMEADOS.SP_SELECT", parametros);

            if (dtInfo.Rows.Count > 0)
            {
                DataRow drInfo = dtInfo.Rows[0];
                return new GGINomeacaoInfo(drInfo["ID"].ToString()
                                         , drInfo["NOM_SECRETARIA"].ToString()
                                         , drInfo["NOM_SECRETARIO"].ToString()
                                         , drInfo["DTA_NOMEACAO"].ToString()
                                         , drInfo["NOM_NOMEADO"].ToString()
                                         , drInfo["DSC_EMAIL_NOMEADO"].ToString()
                                         , drInfo["DTA_REVOGACAO"].ToString()
                                         , drInfo["TPO_REPRESENTANTE"].ToString()
                                         , drInfo["DSC_TELEFONE"].ToString());
            }
            else
            {
                return null;
            }
        }
        public void Incluir(GGINomeacaoInfo Info)
        {
            OracleConnection conn = OracleDataAccess.GetOracleConnection();
            conn.Open();
            OracleTransaction trans = conn.BeginTransaction();

            try
            {
                OracleParameter[] parametros = new OracleParameter[] {
                  OracleDataAccess.CreateParameter("P_NOM_SECRETARIA", OracleDbType.Varchar2,1000, ParameterDirection.Input, Info.NomSecretaria)
                , OracleDataAccess.CreateParameter("P_NOM_SECRETARIO", OracleDbType.Varchar2,1000, ParameterDirection.Input, Info.NomSecretario)
                , OracleDataAccess.CreateParameter("P_DTA_NOMEACAO", OracleDbType.Date,100, ParameterDirection.Input, Convert.ToDateTime(Info.DtaNomeacao))
                , OracleDataAccess.CreateParameter("P_NOM_NOMEADO", OracleDbType.Varchar2,1000, ParameterDirection.Input, Info.NomNomeado)
                , OracleDataAccess.CreateParameter("P_DSC_EMAIL_NOMEADO", OracleDbType.Varchar2,1000, ParameterDirection.Input, Info.DscEmailNomeado)
                , OracleDataAccess.CreateParameter("P_TPO_REPRESENTANTE", OracleDbType.Varchar2,1000, ParameterDirection.Input, Info.TpoRepresentante)
                , OracleDataAccess.CreateParameter("DSC_TELEFONE", OracleDbType.Varchar2,100, ParameterDirection.Input, Info.DscTelefone)};
                OracleDataAccess.ExecuteNonQuery("GEOSIGA.PKG_SIGA_GGI_NOMEADOS.SP_INSERT", parametros, conn, trans);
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
        public void Alterar(GGINomeacaoInfo Info)
        {
            OracleConnection conn = OracleDataAccess.GetOracleConnection();
            conn.Open();
            OracleTransaction trans = conn.BeginTransaction();

            try
            {
                OracleParameter[] parametros = new OracleParameter[] {
                  OracleDataAccess.CreateParameter("P_ID", OracleDbType.Int32,50, ParameterDirection.Input, Convert.ToInt32(Info.Id))
                , OracleDataAccess.CreateParameter("P_NOM_SECRETARIA", OracleDbType.Varchar2,1000, ParameterDirection.Input, Info.NomSecretaria)
                , OracleDataAccess.CreateParameter("P_NOM_SECRETARIO", OracleDbType.Varchar2,1000, ParameterDirection.Input, Info.NomSecretario)
                , OracleDataAccess.CreateParameter("P_DTA_NOMEACAO", OracleDbType.Date,100, ParameterDirection.Input, Convert.ToDateTime(Info.DtaNomeacao))
                , OracleDataAccess.CreateParameter("P_NOM_NOMEADO", OracleDbType.Varchar2,1000, ParameterDirection.Input, Info.NomNomeado)
                , OracleDataAccess.CreateParameter("P_DSC_EMAIL_NOMEADO", OracleDbType.Varchar2,1000, ParameterDirection.Input, Info.DscEmailNomeado)
                , OracleDataAccess.CreateParameter("P_TPO_REPRESENTANTE", OracleDbType.Varchar2,1000, ParameterDirection.Input, Info.TpoRepresentante)
                , OracleDataAccess.CreateParameter("DSC_TELEFONE", OracleDbType.Varchar2,100, ParameterDirection.Input, Info.DscTelefone)};
                OracleDataAccess.ExecuteNonQuery("GEOSIGA.PKG_SIGA_GGI_NOMEADOS.SP_UPDATE", parametros, conn, trans);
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
        public void Revogar(string pCodigo, string pDtaNomeacao)
        {
            OracleConnection conn = OracleDataAccess.GetOracleConnection();
            conn.Open();
            OracleTransaction trans = conn.BeginTransaction();

            try
            {
                OracleParameter[] parametros = new OracleParameter[] {
                OracleDataAccess.CreateParameter("P_ID", OracleDbType.Int32, 500, ParameterDirection.Input, Convert.ToInt32(pCodigo))
                , OracleDataAccess.CreateParameter("P_DTA_NOMEACAO", OracleDbType.Date,100, ParameterDirection.Input, Convert.ToDateTime(pDtaNomeacao))};
                OracleDataAccess.ExecuteNonQuery("GEOSIGA.PKG_SIGA_GGI_NOMEADOS.SP_REVOGACAO", parametros, conn, trans);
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
            OracleDataAccess.CreateParameter("P_SIGA_GGI_NOMEADOS", OracleDbType.RefCursor, -1, ParameterDirection.Output, null)};
            DataTable dt = OracleDataAccess.ExecuteDataTable("GEOSIGA.PKG_SIGA_GGI_NOMEADOS.SP_LIST", parametros);
            return dt;
        }
        public DataTable ListarAtivos()
        {
            OracleParameter[] parametros = new OracleParameter[] {
            OracleDataAccess.CreateParameter("P_SIGA_GGI_NOMEADOS", OracleDbType.RefCursor, -1, ParameterDirection.Output, null)};
            DataTable dt = OracleDataAccess.ExecuteDataTable("GEOSIGA.PKG_SIGA_GGI_NOMEADOS.SP_LIST_ATIVOS", parametros);
            return dt;
        }
        public DataTable ComboSecretarias()
        {
            OracleParameter[] parametros = new OracleParameter[] {
            OracleDataAccess.CreateParameter("P_SIGA_GGI_NOMEADOS", OracleDbType.RefCursor, -1, ParameterDirection.Output, null)};
            DataTable dt = OracleDataAccess.ExecuteDataTable("GEOSIGA.PKG_SIGA_GGI_NOMEADOS.SP_COMBO_SECRET_GGI", parametros);
            return dt;
        }
        public DataTable ComboSecretariasAtivas()
        {
            OracleParameter[] parametros = new OracleParameter[] {
            OracleDataAccess.CreateParameter("P_SIGA_GGI_NOMEADOS", OracleDbType.RefCursor, -1, ParameterDirection.Output, null)};
            DataTable dt = OracleDataAccess.ExecuteDataTable("GEOSIGA.PKG_SIGA_GGI_NOMEADOS.SP_COMBO_SECRET_GGI_ATIVAS", parametros);
            return dt;
        }
    }
}