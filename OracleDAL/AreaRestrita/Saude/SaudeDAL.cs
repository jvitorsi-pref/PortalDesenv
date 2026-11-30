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
    public class SaudeDAL
    {
        public EquipamentoInfo Selecionar(string pCodigo)
        {
            OracleParameter[] parametros = new OracleParameter[]
            {OracleDataAccess.CreateParameter("P_ID", OracleDbType.Int32,20,ParameterDirection.Input,Convert.ToInt32(pCodigo))
              ,OracleDataAccess.CreateParameter("P_SAU_EQUIPAMENTO",OracleDbType.RefCursor, -1,ParameterDirection.Output, null)};
            DataTable dt = OracleDataAccess.ExecuteDataTable("GEOSIGA.PKG_SAU_EQUIPAMENTO.SP_SELECT", parametros);

            if (dt.Rows.Count > 0)
            {
                DataRow dr = dt.Rows[0];
                return new EquipamentoInfo(dr["ID"].ToString()
                                    , dr["NOM_EQUIPAMENTO"].ToString()
                                    , dr["FLUXO_CLIENTELA"].ToString()
                                    , dr["HORARIO_FUNCIONAM"].ToString()
                                    , dr["DSC_ENDERECO"].ToString()
                                    , dr["NUM_TELEFONE"].ToString()
                                    , dr["GESTAO"].ToString()
                                    , dr["NUM_RAMAL"].ToString()
                                    , dr["COD_BAIRRO"].ToString()
                                    , dr["IND_SITUACAO"].ToString()
                                    , dr["COD_LOGRADOURO"].ToString()
                                    , dr["NOM_LOGRADOURO"].ToString()
                                    , dr["NUM_LOGRADOURO"].ToString()
                                    , dr["DSC_LATITUDE"].ToString()
                                    , dr["DSC_LONGITUDE"].ToString()
                                   , null);
            }
            else
            {
                return null;
            }

        }
        public void Incluir(EquipamentoInfo Info)
        {
            OracleConnection conn = OracleDataAccess.GetOracleConnection();
            conn.Open();
            OracleTransaction transacao = conn.BeginTransaction();

            try
            {
                OracleParameter[] parametros = new OracleParameter[] {
                         OracleDataAccess.CreateParameter("P_NOM_EQUIPAMENTO",    OracleDbType.Varchar2,150, ParameterDirection.Input, Info.NomEquipamento)
                        ,OracleDataAccess.CreateParameter("P_FLUXO_CLIENTELA",    OracleDbType.Int32,50,     ParameterDirection.Input,Convert.ToInt32(Info.FluxoClientela))
                        ,OracleDataAccess.CreateParameter("P_HORARIO_FUNCIONAM",  OracleDbType.Int32,30,     ParameterDirection.Input,Convert.ToInt32(Info.HorarioFuncionam))
                        ,OracleDataAccess.CreateParameter("P_DSC_ENDERECO",       OracleDbType.Varchar2,100, ParameterDirection.Input, Info.DscEndereco)
                        ,OracleDataAccess.CreateParameter("P_NUM_TELEFONE",       OracleDbType.Varchar2,20,  ParameterDirection.Input, Info.NumTelefone)
                        ,OracleDataAccess.CreateParameter("P_GESTAO",             OracleDbType.Int32,1,      ParameterDirection.Input,Convert.ToInt32( Info.Gestao))
                        ,OracleDataAccess.CreateParameter("P_NUM_RAMAL",          OracleDbType.Varchar2,40,  ParameterDirection.Input,Info.NumRamal)
                        ,OracleDataAccess.CreateParameter("P_COD_BAIRRO",         OracleDbType.Int32, 20,    ParameterDirection.Input,Convert.ToInt32 (Info.CodBairro))
                        ,OracleDataAccess.CreateParameter("P_IND_SITUACAO",       OracleDbType.Varchar2, 6,  ParameterDirection.Input, Info.IndSituacao)
                        ,OracleDataAccess.CreateParameter("P_COD_LOGRADOURO",     OracleDbType.Int32, 20,    ParameterDirection.Input, Convert.ToInt32(Info.CodLogradouro))
                        ,OracleDataAccess.CreateParameter("P_NUM_LOGRADOURO",     OracleDbType.Int32, 20,    ParameterDirection.Input, Convert.ToInt32(Info.NumLogradouro))
                        ,OracleDataAccess.CreateParameter("P_DSC_LATITUDE",       OracleDbType.Varchar2, 50, ParameterDirection.Input, Info.DscLatitude)
                        ,OracleDataAccess.CreateParameter("P_DSC_LONGITUDE",      OracleDbType.Varchar2, 50, ParameterDirection.Input, Info.DscLongitude)
                        ,OracleDataAccess.CreateParameter("P_TPO_GEOMETRIA",      OracleDbType.Varchar2, 50, ParameterDirection.Input, Info.TpoGeometria)};
                OracleDataAccess.ExecuteNonQuery("GEOSIGA.PKG_SAU_EQUIPAMENTO.SP_INSERT", parametros, conn, transacao);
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
        public void Alterar(EquipamentoInfo Info)
        {
            OracleConnection conn = OracleDataAccess.GetOracleConnection();
            conn.Open();
            OracleTransaction transacao = conn.BeginTransaction();

            try
            {
                OracleParameter[] parametros = new OracleParameter[] {
                         OracleDataAccess.CreateParameter("P_ID",                     OracleDbType.Int32,150,    ParameterDirection.Input, Convert.ToInt32(Info.ID))
                        ,OracleDataAccess.CreateParameter("P_NOM_EQUIPAMENTO",        OracleDbType.Varchar2,100, ParameterDirection.Input, Info.NomEquipamento)
                        ,OracleDataAccess.CreateParameter("P_FLUXO_CLIENTELA",        OracleDbType.Int32,50,     ParameterDirection.Input,Convert.ToInt32(Info.FluxoClientela))
                        ,OracleDataAccess.CreateParameter("P_HORARIO_FUNCIONAMENTO",  OracleDbType.Int32,50,     ParameterDirection.Input,Convert.ToInt32(Info.HorarioFuncionam))
                        ,OracleDataAccess.CreateParameter("P_DSC_ENDERECO",           OracleDbType.Varchar2,100, ParameterDirection.Input, Info.DscEndereco)
                        ,OracleDataAccess.CreateParameter("P_NUM_TELEFONE",           OracleDbType.Varchar2,20,  ParameterDirection.Input, Info.NumTelefone)
                        ,OracleDataAccess.CreateParameter("P_GESTAO",                 OracleDbType.Int32,1,      ParameterDirection.Input,Convert.ToInt32(Info.Gestao))
                        ,OracleDataAccess.CreateParameter("P_NUM_RAMAL",              OracleDbType.Varchar2,40,  ParameterDirection.Input,Info.NumRamal)
                        ,OracleDataAccess.CreateParameter("P_COD_BAIRRO",             OracleDbType.Int32, 20,    ParameterDirection.Input,Convert.ToInt32 (Info.CodBairro))
                        ,OracleDataAccess.CreateParameter("P_IND_SITUACAO",           OracleDbType.Varchar2, 6,  ParameterDirection.Input, Info.IndSituacao)
                        ,OracleDataAccess.CreateParameter("P_COD_LOGRADOURO",         OracleDbType.Int32, 20,    ParameterDirection.Input, Convert.ToInt32(Info.CodLogradouro))
                        ,OracleDataAccess.CreateParameter("P_NUM_LOGRADOURO",         OracleDbType.Int32, 20,    ParameterDirection.Input, Convert.ToInt32(Info.NumLogradouro))
                        ,OracleDataAccess.CreateParameter("P_DSC_LATITUDE",           OracleDbType.Varchar2, 50, ParameterDirection.Input, Info.DscLatitude)
                        ,OracleDataAccess.CreateParameter("P_DSC_LONGITUDE",          OracleDbType.Varchar2, 50, ParameterDirection.Input, Info.DscLongitude)
                        ,OracleDataAccess.CreateParameter("P_TPO_GEOMETRIA",          OracleDbType.Varchar2, 50, ParameterDirection.Input, Info.TpoGeometria)};
                OracleDataAccess.ExecuteNonQuery("GEOSIGA.PKG_SAU_EQUIPAMENTO.SP_UPDATE", parametros, conn, transacao);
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
        public DataTable Pesquisar(string pCodigo)
        {
            OracleParameter[] parametros = new OracleParameter[] {
            OracleDataAccess.CreateParameter("P_NOME", OracleDbType.Varchar2, 150, ParameterDirection.Input,(pCodigo))
            ,OracleDataAccess.CreateParameter("P_PCA_SAU_EQUIPAMENTO", OracleDbType.RefCursor, -1, ParameterDirection.Output, null)};
            DataTable dt = OracleDataAccess.ExecuteDataTable("GEOSIGA.PKG_SAU_EQUIPAMENTO.SP_SEARCH", parametros);

            return dt;
        }
        public DataTable Listar()
        {
            OracleParameter[] parametros = new OracleParameter[] {
                    OracleDataAccess.CreateParameter("P_PCA_SAU_EQUIPAMENTO", OracleDbType.RefCursor, -1, ParameterDirection.Output, null)};
            DataTable dt = OracleDataAccess.ExecuteDataTable("GEOSIGA.PKG_SAU_EQUIPAMENTO.SP_LIST", parametros);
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
                OracleDataAccess.ExecuteNonQuery("GEOSIGA.PKG_SAU_EQUIPAMENTO.SP_DELETE", parametros, conn, transacao);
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


         public DataTable ComboFluxoClientela()
        {
            OracleParameter[] parametros = new OracleParameter[] {
            OracleDataAccess.CreateParameter("P_SAU_EQUIPAMENTO ", OracleDbType.RefCursor,-1,ParameterDirection.Output ,null)};
            return OracleDataAccess.ExecuteDataTable("GEOSIGA.PKG_SAU_EQUIPAMENTO.SP_COMBO_FLUXO_CLIENTELA", parametros);
        }
        public DataTable ComboHorarioFuncionam()
        {
            OracleParameter[] parametros = new OracleParameter[] {
            OracleDataAccess.CreateParameter("P_SAU_EQUIPAMENTO", OracleDbType.RefCursor,-1,ParameterDirection.Output ,null)};
            return OracleDataAccess.ExecuteDataTable("GEOSIGA.PKG_SAU_EQUIPAMENTO.SP_COMBO_HORARIO_FUNCIONAMENTO", parametros);
        }
        public DataTable ComboGestao()
        {
            OracleParameter[] parametros = new OracleParameter[] {
            OracleDataAccess.CreateParameter("P_SAU_EQUIPAMENTO", OracleDbType.RefCursor,-1,ParameterDirection.Output ,null)};
            return OracleDataAccess.ExecuteDataTable("GEOSIGA.PKG_SAU_EQUIPAMENTO.SP_COMBO_GESTAO", parametros);
        }
                                

    }
} 
