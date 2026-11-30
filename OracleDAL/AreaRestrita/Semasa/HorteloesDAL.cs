using PortalSiga.Model.AreaRestrita.Semasa;
using Oracle.ManagedDataAccess.Client;
using PortalSiga.OracleDAL;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
namespace PortalSiga.OracleDAL.AreaRestrita.Semasa
{
    public class HorteloesDAL
    {
        public HorteloesInfo Selecionar(string pCodigo)
        {
            OracleParameter[] parametros = new OracleParameter[] {
            OracleDataAccess.CreateParameter("P_ID", OracleDbType.Int32,100, ParameterDirection.Input, Convert.ToInt32(pCodigo))
            ,OracleDataAccess.CreateParameter("P_SEM_HORTELOES", OracleDbType.RefCursor, -1, ParameterDirection.Output, null)};
            DataTable dtInfo = OracleDataAccess.ExecuteDataTable("GEOSIGA.PKG_SEM_HORTELOES.SP_SELECT", parametros);

            if (dtInfo.Rows.Count > 0)
            {
                DataRow drInfo = dtInfo.Rows[0];
                return new HorteloesInfo(drInfo["ID"].ToString()
                                        , drInfo["COD"].ToString()
                                        , drInfo["NUM_SBJ"].ToString()
                                        , drInfo["NOM_MACROZONA"].ToString()
                                        , drInfo["NOM_HORTA"].ToString()
                                        , drInfo["DSC_LOGRADOURO"].ToString()
                                        , drInfo["COD_LOG"].ToString()
                                        , drInfo["NUM_LOGRADOURO"].ToString()
                                        , drInfo["NOM_BAIRRO"].ToString()
                                        , drInfo["DSC_COMPLEMENTO"].ToString()
                                        , drInfo["RESP_PELA_HORTA"].ToString()
                                        , drInfo["NOM_RESPONSAVEL"].ToString()
                                        , drInfo["NUM_TELEFONE"].ToString()
                                        , drInfo["DSC_PTO_REFERENCIA"].ToString()
                                        , drInfo["TEMPO_HORTELAO"].ToString()
                                        , drInfo["QTDE_FUNCIONARIOS"].ToString()
                                        , drInfo["DSC_SURGIU_HORTA_1"].ToString()
                                        , drInfo["DSC_SURGIU_HORTA_2"].ToString()
                                        , drInfo["DSC_SURGIU_HORTA_3"].ToString()
                                        , drInfo["DSC_DESAFIOS_1"].ToString()
                                        , drInfo["DSC_DESAFIOS_2"].ToString()
                                        , drInfo["DSC_DESAFIOS_3"].ToString()
                                        , drInfo["DSC_DESAFIOS_4"].ToString()
                                        , drInfo["DSC_DESAFIOS_5"].ToString()
                                        , drInfo["TEVE_IMPACTO"].ToString()
                                        , drInfo["DSC_IMPACTOS"].ToString()
                                        , drInfo["DSC_TPO_PRODUCAO_1"].ToString()
                                        , drInfo["DSC_TPO_PRODUCAO_2"].ToString()
                                        , drInfo["DSC_TPO_PRODUCAO_3"].ToString()
                                        , drInfo["DSC_TPO_PRODUCAO_4"].ToString()
                                        , drInfo["DSC_TPO_PRODUCAO_5"].ToString()
                                        , drInfo["DSC_TPO_PRODUCAO_6"].ToString()
                                        , drInfo["SABE_PANC"].ToString()
                                        , drInfo["DSC_CULTIVA_PANC"].ToString()
                                        , drInfo["DSC_POSSUI_VIVEIRO"].ToString()
                                        , drInfo["UN_PLANTADAS_MES"].ToString()
                                        , drInfo["DSC_ORIGEM_AGUA"].ToString()
                                        , drInfo["DSC_TPO_IRRIGACAO"].ToString()
                                        , drInfo["DSC_DIAS_TRABALHO"].ToString()
                                        , drInfo["DSC_HORARIO_TRABALHO"].ToString()
                                        , drInfo["DSC_LATITUDE"].ToString()
                                        , drInfo["DSC_LONGITUDE"].ToString()
                                        , drInfo["DSC_MEASURE"].ToString()
                                        , drInfo["COD_BAIRRO"].ToString()
                                        , null
                                         );
            }
            else
            {
                return null;
            }
        }
        public void Incluir(HorteloesInfo Info)
        {
            OracleConnection conn = OracleDataAccess.GetOracleConnection();
            conn.Open();
            OracleTransaction trans = conn.BeginTransaction();

            try
            {
                OracleParameter[] parametros = new OracleParameter[] {
                  OracleDataAccess.CreateParameter("P_COD", OracleDbType.Int32,20, ParameterDirection.Input, Convert.ToInt32(Info.Cod))
                , OracleDataAccess.CreateParameter("P_NUM_SBJ", OracleDbType.Int32,20, ParameterDirection.Input, Convert.ToInt32(Info.NumSbj))
                , OracleDataAccess.CreateParameter("P_NOM_MACROZONA", OracleDbType.Varchar2,254, ParameterDirection.Input, Info.NomMacrozona)
                , OracleDataAccess.CreateParameter("P_NOM_HORTA", OracleDbType.Varchar2,254, ParameterDirection.Input, Info.NomHorta)
                , OracleDataAccess.CreateParameter("P_DSC_LOGRADOURO", OracleDbType.Varchar2,254, ParameterDirection.Input, Info.DscLogradouro)
                , OracleDataAccess.CreateParameter("P_COD_LOG", OracleDbType.Int32,20, ParameterDirection.Input, Convert.ToInt32(Info.CodLog))
                , OracleDataAccess.CreateParameter("P_NUM_LOGRADOURO", OracleDbType.Varchar2,254, ParameterDirection.Input, Info.NumLogradouro)
                , OracleDataAccess.CreateParameter("P_NOM_BAIRRO", OracleDbType.Varchar2,254, ParameterDirection.Input, Info.NomBairro)
                , OracleDataAccess.CreateParameter("P_DSC_COMPLEMENTO", OracleDbType.Varchar2,254, ParameterDirection.Input, Info.DscComplemento)
                , OracleDataAccess.CreateParameter("P_RESP_PELA_HORTA", OracleDbType.Varchar2,254, ParameterDirection.Input, Info.RespPelaHorta)
                , OracleDataAccess.CreateParameter("P_NOM_RESPONSAVEL", OracleDbType.Varchar2,254, ParameterDirection.Input, Info.NomResponsavel)
                , OracleDataAccess.CreateParameter("P_NUM_TELEFONE", OracleDbType.Int64,20, ParameterDirection.Input, Convert.ToInt64(Info.NumTelefone))
                , OracleDataAccess.CreateParameter("P_DSC_PTO_REFERENCIA", OracleDbType.Varchar2,254, ParameterDirection.Input, Info.DscPtoReferencia)
                , OracleDataAccess.CreateParameter("P_TEMPO_HORTELAO", OracleDbType.Varchar2,254, ParameterDirection.Input, Info.TempoHortelao)
                , OracleDataAccess.CreateParameter("P_QTDE_FUNCIONARIOS", OracleDbType.Varchar2,254, ParameterDirection.Input, Info.QtdeFuncionarios)
                , OracleDataAccess.CreateParameter("P_DSC_SURGIU_HORTA_1", OracleDbType.Varchar2,254, ParameterDirection.Input, Info.DscSurgiuHorta1)
                , OracleDataAccess.CreateParameter("P_DSC_SURGIU_HORTA_2", OracleDbType.Varchar2,254, ParameterDirection.Input, Info.DscSurgiuHorta2)
                , OracleDataAccess.CreateParameter("P_DSC_SURGIU_HORTA_3", OracleDbType.Varchar2,254, ParameterDirection.Input, Info.DscSurgiuHorta3)
                , OracleDataAccess.CreateParameter("P_DSC_DESAFIOS_1", OracleDbType.Varchar2,254, ParameterDirection.Input, Info.DscDesafios1)
                , OracleDataAccess.CreateParameter("P_DSC_DESAFIOS_2", OracleDbType.Varchar2,254, ParameterDirection.Input, Info.DscDesafios2)
                , OracleDataAccess.CreateParameter("P_DSC_DESAFIOS_3", OracleDbType.Varchar2,254, ParameterDirection.Input, Info.DscDesafios3)
                , OracleDataAccess.CreateParameter("P_DSC_DESAFIOS_4", OracleDbType.Varchar2,254, ParameterDirection.Input, Info.DscDesafios4)
                , OracleDataAccess.CreateParameter("P_DSC_DESAFIOS_5", OracleDbType.Varchar2,254, ParameterDirection.Input, Info.DscDesafios5)
                , OracleDataAccess.CreateParameter("P_TEVE_IMPACTO", OracleDbType.Varchar2,254, ParameterDirection.Input, Info.TeveImpacto)
                , OracleDataAccess.CreateParameter("P_DSC_IMPACTOS", OracleDbType.Varchar2,254, ParameterDirection.Input, Info.DscImpactos)
                , OracleDataAccess.CreateParameter("P_DSC_TPO_PRODUCAO_1", OracleDbType.Varchar2,254, ParameterDirection.Input, Info.DscTpoProducao1)
                , OracleDataAccess.CreateParameter("P_DSC_TPO_PRODUCAO_2", OracleDbType.Varchar2,254, ParameterDirection.Input, Info.DscTpoProducao2)
                , OracleDataAccess.CreateParameter("P_DSC_TPO_PRODUCAO_3", OracleDbType.Varchar2,254, ParameterDirection.Input, Info.DscTpoProducao3)
                , OracleDataAccess.CreateParameter("P_DSC_TPO_PRODUCAO_4", OracleDbType.Varchar2,254, ParameterDirection.Input, Info.DscTpoProducao4)
                , OracleDataAccess.CreateParameter("P_DSC_TPO_PRODUCAO_5", OracleDbType.Varchar2,254, ParameterDirection.Input, Info.DscTpoProducao5)
                , OracleDataAccess.CreateParameter("P_DSC_TPO_PRODUCAO_6", OracleDbType.Varchar2,254, ParameterDirection.Input, Info.DscTpoProducao6)
                , OracleDataAccess.CreateParameter("P_SABE_PANC", OracleDbType.Varchar2,254, ParameterDirection.Input, Info.SabePanc)
                , OracleDataAccess.CreateParameter("P_DSC_CULTIVA_PANC", OracleDbType.Varchar2,254, ParameterDirection.Input, Info.DscCultivaPanc)
                , OracleDataAccess.CreateParameter("P_DSC_POSSUI_VIVEIRO", OracleDbType.Varchar2,254, ParameterDirection.Input, Info.DscPossuiViveiro)
                , OracleDataAccess.CreateParameter("P_UN_PLANTADAS_MES", OracleDbType.Varchar2,254, ParameterDirection.Input, Info.UnPlantadasMes)
                , OracleDataAccess.CreateParameter("P_DSC_ORIGEM_AGUA", OracleDbType.Varchar2,254, ParameterDirection.Input, Info.DscOrigemAgua)
                , OracleDataAccess.CreateParameter("P_DSC_TPO_IRRIGACAO", OracleDbType.Varchar2,254, ParameterDirection.Input, Info.DscTpoIrrigacao)
                , OracleDataAccess.CreateParameter("P_DSC_DIAS_TRABALHO", OracleDbType.Varchar2,254, ParameterDirection.Input, Info.DscDiasTrabalho)
                , OracleDataAccess.CreateParameter("P_DSC_HORARIO_TRABALHO", OracleDbType.Varchar2,254, ParameterDirection.Input, Info.DscHorarioTrabalho)
                , OracleDataAccess.CreateParameter("P_DSC_LATITUDE", OracleDbType.Double,254, ParameterDirection.Input, Convert.ToDouble(Info.DscLatitude))
                , OracleDataAccess.CreateParameter("P_DSC_LONGITUDE", OracleDbType.Double,254, ParameterDirection.Input, Convert.ToDouble(Info.DscLongitude))
                , OracleDataAccess.CreateParameter("P_COD_BAIRRO", OracleDbType.Int32,50, ParameterDirection.Input, Convert.ToInt32(Info.CodBairro))
                , OracleDataAccess.CreateParameter("P_TPO_GEOMETRIA", OracleDbType.Varchar2,254, ParameterDirection.Input, Info.TpoGeometria)};
                //, OracleDataAccess.CreateParameter("DSC_MEASURE", OracleDbType.Double,254, ParameterDirection.Input, Convert.ToDouble(Info.DscMeasure))
                OracleDataAccess.ExecuteNonQuery("GEOSIGA.PKG_SEM_HORTELOES.SP_INSERT", parametros, conn, trans);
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
        public void Alterar(HorteloesInfo Info)
        {
            OracleConnection conn = OracleDataAccess.GetOracleConnection();
            conn.Open();
            OracleTransaction trans = conn.BeginTransaction();

            try
            {
                OracleParameter[] parametros = new OracleParameter[] {
                  OracleDataAccess.CreateParameter("P_ID", OracleDbType.Int32,20, ParameterDirection.Input, Convert.ToInt32(Info.ID))
                , OracleDataAccess.CreateParameter("P_COD", OracleDbType.Int32,20, ParameterDirection.Input, Convert.ToInt32(Info.Cod))
                , OracleDataAccess.CreateParameter("P_NUM_SBJ", OracleDbType.Int32,20, ParameterDirection.Input, Convert.ToInt32(Info.NumSbj))
                , OracleDataAccess.CreateParameter("P_NOM_MACROZONA", OracleDbType.Varchar2,254, ParameterDirection.Input, Info.NomMacrozona)
                , OracleDataAccess.CreateParameter("P_NOM_HORTA", OracleDbType.Varchar2,254, ParameterDirection.Input, Info.NomHorta)
                , OracleDataAccess.CreateParameter("P_DSC_LOGRADOURO", OracleDbType.Varchar2,254, ParameterDirection.Input, Info.DscLogradouro)
                , OracleDataAccess.CreateParameter("P_COD_LOG", OracleDbType.Int32,20, ParameterDirection.Input, Convert.ToInt32(Info.CodLog))
                , OracleDataAccess.CreateParameter("P_NUM_LOGRADOURO", OracleDbType.Varchar2,254, ParameterDirection.Input, Info.NumLogradouro)
                , OracleDataAccess.CreateParameter("P_NOM_BAIRRO", OracleDbType.Varchar2,254, ParameterDirection.Input, Info.NomBairro)
                , OracleDataAccess.CreateParameter("P_DSC_COMPLEMENTO", OracleDbType.Varchar2,254, ParameterDirection.Input, Info.DscComplemento)
                , OracleDataAccess.CreateParameter("P_RESP_PELA_HORTA", OracleDbType.Varchar2,254, ParameterDirection.Input, Info.RespPelaHorta)
                , OracleDataAccess.CreateParameter("P_NOM_RESPONSAVEL", OracleDbType.Varchar2,254, ParameterDirection.Input, Info.NomResponsavel)
                , OracleDataAccess.CreateParameter("P_NUM_TELEFONE", OracleDbType.Int64,20, ParameterDirection.Input, Convert.ToInt64(Info.NumTelefone))
                , OracleDataAccess.CreateParameter("P_DSC_PTO_REFERENCIA", OracleDbType.Varchar2,254, ParameterDirection.Input, Info.DscPtoReferencia)
                , OracleDataAccess.CreateParameter("P_TEMPO_HORTELAO", OracleDbType.Varchar2,254, ParameterDirection.Input, Info.TempoHortelao)
                , OracleDataAccess.CreateParameter("P_QTDE_FUNCIONARIOS", OracleDbType.Varchar2,254, ParameterDirection.Input, Info.QtdeFuncionarios)
                , OracleDataAccess.CreateParameter("P_DSC_SURGIU_HORTA_1", OracleDbType.Varchar2,254, ParameterDirection.Input, Info.DscSurgiuHorta1)
                , OracleDataAccess.CreateParameter("P_DSC_SURGIU_HORTA_2", OracleDbType.Varchar2,254, ParameterDirection.Input, Info.DscSurgiuHorta2)
                , OracleDataAccess.CreateParameter("P_DSC_SURGIU_HORTA_3", OracleDbType.Varchar2,254, ParameterDirection.Input, Info.DscSurgiuHorta3)
                , OracleDataAccess.CreateParameter("P_DSC_DESAFIOS_1", OracleDbType.Varchar2,254, ParameterDirection.Input, Info.DscDesafios1)
                , OracleDataAccess.CreateParameter("P_DSC_DESAFIOS_2", OracleDbType.Varchar2,254, ParameterDirection.Input, Info.DscDesafios2)
                , OracleDataAccess.CreateParameter("P_DSC_DESAFIOS_3", OracleDbType.Varchar2,254, ParameterDirection.Input, Info.DscDesafios3)
                , OracleDataAccess.CreateParameter("P_DSC_DESAFIOS_4", OracleDbType.Varchar2,254, ParameterDirection.Input, Info.DscDesafios4)
                , OracleDataAccess.CreateParameter("P_DSC_DESAFIOS_5", OracleDbType.Varchar2,254, ParameterDirection.Input, Info.DscDesafios5)
                , OracleDataAccess.CreateParameter("P_TEVE_IMPACTO", OracleDbType.Varchar2,254, ParameterDirection.Input, Info.TeveImpacto)
                , OracleDataAccess.CreateParameter("P_DSC_IMPACTOS", OracleDbType.Varchar2,254, ParameterDirection.Input, Info.DscImpactos)
                , OracleDataAccess.CreateParameter("P_DSC_TPO_PRODUCAO_1", OracleDbType.Varchar2,254, ParameterDirection.Input, Info.DscTpoProducao1)
                , OracleDataAccess.CreateParameter("P_DSC_TPO_PRODUCAO_2", OracleDbType.Varchar2,254, ParameterDirection.Input, Info.DscTpoProducao2)
                , OracleDataAccess.CreateParameter("P_DSC_TPO_PRODUCAO_3", OracleDbType.Varchar2,254, ParameterDirection.Input, Info.DscTpoProducao3)
                , OracleDataAccess.CreateParameter("P_DSC_TPO_PRODUCAO_4", OracleDbType.Varchar2,254, ParameterDirection.Input, Info.DscTpoProducao4)
                , OracleDataAccess.CreateParameter("P_DSC_TPO_PRODUCAO_5", OracleDbType.Varchar2,254, ParameterDirection.Input, Info.DscTpoProducao5)
                , OracleDataAccess.CreateParameter("P_DSC_TPO_PRODUCAO_6", OracleDbType.Varchar2,254, ParameterDirection.Input, Info.DscTpoProducao6)
                , OracleDataAccess.CreateParameter("P_SABE_PANC", OracleDbType.Varchar2,254, ParameterDirection.Input, Info.SabePanc)
                , OracleDataAccess.CreateParameter("P_DSC_CULTIVA_PANC", OracleDbType.Varchar2,254, ParameterDirection.Input, Info.DscCultivaPanc)
                , OracleDataAccess.CreateParameter("P_DSC_POSSUI_VIVEIRO", OracleDbType.Varchar2,254, ParameterDirection.Input, Info.DscPossuiViveiro)
                , OracleDataAccess.CreateParameter("P_UN_PLANTADAS_MES", OracleDbType.Varchar2,254, ParameterDirection.Input, Info.UnPlantadasMes)
                , OracleDataAccess.CreateParameter("P_DSC_ORIGEM_AGUA", OracleDbType.Varchar2,254, ParameterDirection.Input, Info.DscOrigemAgua)
                , OracleDataAccess.CreateParameter("P_DSC_TPO_IRRIGACAO", OracleDbType.Varchar2,254, ParameterDirection.Input, Info.DscTpoIrrigacao)
                , OracleDataAccess.CreateParameter("P_DSC_DIAS_TRABALHO", OracleDbType.Varchar2,254, ParameterDirection.Input, Info.DscDiasTrabalho)
                , OracleDataAccess.CreateParameter("P_DSC_HORARIO_TRABALHO", OracleDbType.Varchar2,254, ParameterDirection.Input, Info.DscHorarioTrabalho)
                , OracleDataAccess.CreateParameter("P_DSC_LATITUDE", OracleDbType.Double,254, ParameterDirection.Input, Convert.ToDouble(Info.DscLatitude))
                , OracleDataAccess.CreateParameter("P_DSC_LONGITUDE", OracleDbType.Double,254, ParameterDirection.Input, Convert.ToDouble(Info.DscLongitude))
                , OracleDataAccess.CreateParameter("P_COD_BAIRRO", OracleDbType.Int32,50, ParameterDirection.Input, Convert.ToInt32(Info.CodBairro))
                , OracleDataAccess.CreateParameter("P_TPO_GEOMETRIA", OracleDbType.Varchar2,254, ParameterDirection.Input, Info.TpoGeometria)};
                //, OracleDataAccess.CreateParameter("DSC_MEASURE", OracleDbType.Double,254, ParameterDirection.Input, Convert.ToDouble(Info.DscMeasure))
                OracleDataAccess.ExecuteNonQuery("GEOSIGA.PKG_SEM_HORTELOES.SP_UPDATE", parametros, conn, trans);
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
            OracleDataAccess.CreateParameter("P_SEM_HORTELOES", OracleDbType.RefCursor, -1, ParameterDirection.Output, null)};
            DataTable dt = OracleDataAccess.ExecuteDataTable("GEOSIGA.PKG_SEM_HORTELOES.SP_LIST", parametros);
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
                OracleDataAccess.ExecuteNonQuery("GEOSIGA.PKG_SEM_HORTELOES.SP_DELETE", parametros, conn, trans);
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