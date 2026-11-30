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
    public class SaudeEquipamentosDAL
    {
        public SaudeEquipamentosInfo Selecionar(string pCodigo)
        {
            OracleParameter[] parametros = new OracleParameter[]
            {OracleDataAccess.CreateParameter("P_ID", OracleDbType.Int32,20,ParameterDirection.Input,Convert.ToInt32(pCodigo))
              ,OracleDataAccess.CreateParameter("P_SAU_EQUIPAMENTO",OracleDbType.RefCursor, -1,ParameterDirection.Output, null)};
            DataTable dt = OracleDataAccess.ExecuteDataTable("GEOSIGA.PKG_SAU_EQUIPAMENTOS.SP_SELECT", parametros);

            if (dt.Rows.Count > 0)
            {
                DataRow dr = dt.Rows[0];
                return new SaudeEquipamentosInfo( dr["ID"].ToString()
                                                , dr["NOM_EQUIPAMENTO"].ToString()
                                                , dr["IND_TPO_EQUIPAMENTO"].ToString()
                                                , dr["IND_GESTAO"].ToString()
                                                , dr["DSC_SITE"].ToString()
                                                , dr["DSC_TELEFONES"].ToString()
                                                , dr["DSC_RAMAL"].ToString()
                                                , dr["DSC_TOTAL_LEITOS_INTER"].ToString()
                                                , dr["DSC_TOTAL_LEITOS_UTI"].ToString()
                                                , dr["DSC_OBS_LEITO_UTI"].ToString()
                                                , dr["DSC_CATEGORIA"].ToString()
                                                , dr["IND_FUNCIONAMENTO"].ToString()
                                                , dr["IND_FLUXO_CLIENTELA"].ToString()
                                                , dr["DSC_ATENDIMENTO"].ToString()
                                                , dr["COD_LOGRADOURO"].ToString()
                                                , dr["NOM_LOGRADOURO"].ToString()
                                                , dr["NUM_LOGRADOURO"].ToString()
                                                , dr["COD_BAIRRO"].ToString()
                                                , dr["DSC_LATITUDE"].ToString()
                                                , dr["DSC_LONGITUDE"].ToString()
                                                , dr["IND_ATIVO"].ToString()
                                                , null);
            }
            else
            {
                return null;
            }

        }
        public void Incluir(SaudeEquipamentosInfo Info)
        {
            OracleConnection conn = OracleDataAccess.GetOracleConnection();
            conn.Open();
            OracleTransaction transacao = conn.BeginTransaction();

            try
            {
                OracleParameter[] parametros = new OracleParameter[] {
                     OracleDataAccess.CreateParameter("P_NOM_EQUIPAMENTO",        OracleDbType.Varchar2,256, ParameterDirection.Input, Info.NomEquipamento)
                    ,OracleDataAccess.CreateParameter("P_IND_GESTAO",             OracleDbType.Int32,256, ParameterDirection.Input,  Info.IndGestao == "" ? (object)DBNull.Value : Convert.ToInt32(Info.IndGestao))
                    ,OracleDataAccess.CreateParameter("P_DSC_SITE",               OracleDbType.Varchar2,256, ParameterDirection.Input, Info.DscSite)
                    ,OracleDataAccess.CreateParameter("P_DSC_TELEFONES",          OracleDbType.Varchar2,256, ParameterDirection.Input, Info.DscTelefones)
                    ,OracleDataAccess.CreateParameter("P_DSC_RAMAL",              OracleDbType.Varchar2,256, ParameterDirection.Input, Info.DscRamal)
                    ,OracleDataAccess.CreateParameter("P_DSC_TOTAL_LEITOS_INTER", OracleDbType.Varchar2,256, ParameterDirection.Input, Info.DscTotalLeitosInter)
                    ,OracleDataAccess.CreateParameter("P_DSC_TOTAL_LEITOS_UTI",   OracleDbType.Varchar2,256, ParameterDirection.Input, Info.DscTotalLeitosUti)
                    ,OracleDataAccess.CreateParameter("P_DSC_OBS_LEITO_UTI",      OracleDbType.Varchar2,256, ParameterDirection.Input, Info.DscObsLeitosUti)
                    ,OracleDataAccess.CreateParameter("P_DSC_CATEGORIA",          OracleDbType.Varchar2,256, ParameterDirection.Input, Info.DscCategoria)
                    ,OracleDataAccess.CreateParameter("P_IND_FUNCIONAMENTO",      OracleDbType.Int32,256, ParameterDirection.Input, Info.IndFuncionamento == "" ? (object)DBNull.Value : Convert.ToInt32(Info.IndFuncionamento))
                    ,OracleDataAccess.CreateParameter("P_IND_FLUXO_CLIENTELA",    OracleDbType.Int32,256, ParameterDirection.Input, Info.IndFluxoClientela == "" ? (object)DBNull.Value : Convert.ToInt32(Info.IndFluxoClientela))
                    ,OracleDataAccess.CreateParameter("P_DSC_ATENDIMENTO",        OracleDbType.Varchar2,256, ParameterDirection.Input, Info.DscAtendimento)
                    ,OracleDataAccess.CreateParameter("P_COD_LOGRADOURO",         OracleDbType.Int32,256, ParameterDirection.Input, Convert.ToInt32(Info.CodLog))
                    ,OracleDataAccess.CreateParameter("P_NUM_LOGRADOURO",         OracleDbType.Int32,256, ParameterDirection.Input, Convert.ToInt32(Info.NumLog))
                    ,OracleDataAccess.CreateParameter("P_COD_BAIRRO",             OracleDbType.Int32,256, ParameterDirection.Input, Convert.ToInt32(Info.CodBairro))
                    ,OracleDataAccess.CreateParameter("P_DSC_LATITUDE",           OracleDbType.Varchar2,256, ParameterDirection.Input, Info.DscLatitude)
                    ,OracleDataAccess.CreateParameter("P_DSC_LONGITUDE",          OracleDbType.Varchar2,256, ParameterDirection.Input, Info.DscLongitude)
                    ,OracleDataAccess.CreateParameter("P_IND_ATIVO",              OracleDbType.Varchar2,1, ParameterDirection.Input, Info.IndAtivo)
                    ,OracleDataAccess.CreateParameter("P_IND_TPO_EQUIPAMENTO",    OracleDbType.Int32,256, ParameterDirection.Input, Convert.ToInt32(Info.IndTpoEquipamento))
                    ,OracleDataAccess.CreateParameter("P_TPO_GEOMETRIA",          OracleDbType.Varchar2,256, ParameterDirection.Input, Info.TpoGeometria)};
                OracleDataAccess.ExecuteNonQuery("GEOSIGA.PKG_SAU_EQUIPAMENTOS.SP_INSERT", parametros, conn, transacao);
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
        public void Alterar(SaudeEquipamentosInfo Info)
        {
            OracleConnection conn = OracleDataAccess.GetOracleConnection();
            conn.Open();
            OracleTransaction transacao = conn.BeginTransaction();

            try
            {
                OracleParameter[] parametros = new OracleParameter[] {
                     OracleDataAccess.CreateParameter("P_ID",                     OracleDbType.Int32,150,    ParameterDirection.Input, Convert.ToInt32(Info.ID))
                    ,OracleDataAccess.CreateParameter("P_NOM_EQUIPAMENTO",        OracleDbType.Varchar2,256, ParameterDirection.Input, Info.NomEquipamento)
                    ,OracleDataAccess.CreateParameter("P_IND_GESTAO",             OracleDbType.Int32,256, ParameterDirection.Input,  Info.IndGestao == "" ? (object)DBNull.Value : Convert.ToInt32(Info.IndGestao))
                    ,OracleDataAccess.CreateParameter("P_DSC_SITE",               OracleDbType.Varchar2,256, ParameterDirection.Input, Info.DscSite)
                    ,OracleDataAccess.CreateParameter("P_DSC_TELEFONES",          OracleDbType.Varchar2,256, ParameterDirection.Input, Info.DscTelefones)
                    ,OracleDataAccess.CreateParameter("P_DSC_RAMAL",              OracleDbType.Varchar2,256, ParameterDirection.Input, Info.DscRamal)
                    ,OracleDataAccess.CreateParameter("P_DSC_TOTAL_LEITOS_INTER", OracleDbType.Varchar2,256, ParameterDirection.Input, Info.DscTotalLeitosInter)
                    ,OracleDataAccess.CreateParameter("P_DSC_TOTAL_LEITOS_UTI",   OracleDbType.Varchar2,256, ParameterDirection.Input, Info.DscTotalLeitosUti)
                    ,OracleDataAccess.CreateParameter("P_DSC_OBS_LEITO_UTI",      OracleDbType.Varchar2,256, ParameterDirection.Input, Info.DscObsLeitosUti)
                    ,OracleDataAccess.CreateParameter("P_DSC_CATEGORIA",          OracleDbType.Varchar2,256, ParameterDirection.Input, Info.DscCategoria)
                    ,OracleDataAccess.CreateParameter("P_IND_FUNCIONAMENTO",      OracleDbType.Int32,256, ParameterDirection.Input, Info.IndFuncionamento == "" ? (object)DBNull.Value : Convert.ToInt32(Info.IndFuncionamento))
                    ,OracleDataAccess.CreateParameter("P_IND_FLUXO_CLIENTELA",    OracleDbType.Int32,256, ParameterDirection.Input, Info.IndFluxoClientela == "" ? (object)DBNull.Value : Convert.ToInt32(Info.IndFluxoClientela))
                    ,OracleDataAccess.CreateParameter("P_DSC_ATENDIMENTO",        OracleDbType.Varchar2,256, ParameterDirection.Input, Info.DscAtendimento)
                    ,OracleDataAccess.CreateParameter("P_COD_LOGRADOURO",         OracleDbType.Int32,256, ParameterDirection.Input, Convert.ToInt32(Info.CodLog))
                    ,OracleDataAccess.CreateParameter("P_NUM_LOGRADOURO",         OracleDbType.Int32,256, ParameterDirection.Input, Convert.ToInt32(Info.NumLog))
                    ,OracleDataAccess.CreateParameter("P_COD_BAIRRO",             OracleDbType.Int32,256, ParameterDirection.Input, Convert.ToInt32(Info.CodBairro))
                    ,OracleDataAccess.CreateParameter("P_DSC_LATITUDE",           OracleDbType.Varchar2,256, ParameterDirection.Input, Info.DscLatitude)
                    ,OracleDataAccess.CreateParameter("P_DSC_LONGITUDE",          OracleDbType.Varchar2,256, ParameterDirection.Input, Info.DscLongitude)
                    ,OracleDataAccess.CreateParameter("P_IND_ATIVO",              OracleDbType.Varchar2,1, ParameterDirection.Input, Info.IndAtivo)
                    ,OracleDataAccess.CreateParameter("P_IND_TPO_EQUIPAMENTO",    OracleDbType.Int32,256, ParameterDirection.Input, Convert.ToInt32(Info.IndTpoEquipamento))
                    ,OracleDataAccess.CreateParameter("P_TPO_GEOMETRIA",          OracleDbType.Varchar2,256, ParameterDirection.Input, Info.TpoGeometria)};
                OracleDataAccess.ExecuteNonQuery("GEOSIGA.PKG_SAU_EQUIPAMENTOS.SP_UPDATE", parametros, conn, transacao);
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
                    OracleDataAccess.CreateParameter("P_SAU_EQUIPAMENTOS", OracleDbType.RefCursor, -1, ParameterDirection.Output, null)};
            DataTable dt = OracleDataAccess.ExecuteDataTable("GEOSIGA.PKG_SAU_EQUIPAMENTOS.SP_LIST", parametros);
            return dt;
        }

        public void Desativar(string pCodigo)
        {
            OracleConnection conn = OracleDataAccess.GetOracleConnection();
            conn.Open();
            OracleTransaction transacao = conn.BeginTransaction();

            try
            {
                OracleParameter[] parametros = new OracleParameter[] {
                OracleDataAccess.CreateParameter("P_ID", OracleDbType.Int32, 500, ParameterDirection.Input, Convert.ToInt32(pCodigo))};
                OracleDataAccess.ExecuteNonQuery("GEOSIGA.PKG_SAU_EQUIPAMENTOS.SP_DISABLE", parametros, conn, transacao);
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


        public DataTable ComboTpoEquipamento()
        {
            OracleParameter[] parametros = new OracleParameter[] {
            OracleDataAccess.CreateParameter("P_SAU_EQUIPAMENTO", OracleDbType.RefCursor,-1,ParameterDirection.Output ,null)};
            return OracleDataAccess.ExecuteDataTable("GEOSIGA.PKG_SAU_EQUIPAMENTOS.SP_COMBO_TPO_EQUIPAMENTO", parametros);
        }
        public DataTable ComboFluxoClientela()
        {
            OracleParameter[] parametros = new OracleParameter[] {
            OracleDataAccess.CreateParameter("P_SAU_EQUIPAMENTO ", OracleDbType.RefCursor,-1,ParameterDirection.Output ,null)};
            return OracleDataAccess.ExecuteDataTable("GEOSIGA.PKG_SAU_EQUIPAMENTOS.SP_COMBO_FLUXO_CLIENTELA", parametros);
        }
        public DataTable ComboHorarioFuncionam()
        {
            OracleParameter[] parametros = new OracleParameter[] {
            OracleDataAccess.CreateParameter("P_SAU_EQUIPAMENTO", OracleDbType.RefCursor,-1,ParameterDirection.Output ,null)};
            return OracleDataAccess.ExecuteDataTable("GEOSIGA.PKG_SAU_EQUIPAMENTOS.SP_COMBO_HORARIO_FUNCIONAM", parametros);
        }
        public DataTable ComboGestao()
        {
            OracleParameter[] parametros = new OracleParameter[] {
            OracleDataAccess.CreateParameter("P_SAU_EQUIPAMENTO", OracleDbType.RefCursor,-1,ParameterDirection.Output ,null)};
            return OracleDataAccess.ExecuteDataTable("GEOSIGA.PKG_SAU_EQUIPAMENTOS.SP_COMBO_GESTAO", parametros);
        }
    }
}