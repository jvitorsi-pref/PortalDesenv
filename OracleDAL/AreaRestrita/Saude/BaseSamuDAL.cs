using Oracle.ManagedDataAccess.Client;
using PortalSiga.Model.AreaRestrita.Saude;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;

namespace PortalSiga.OracleDAL.AreaRestrita.Saude
{
    public class BaseSamuDAL
    {
        public BaseSAMUInfo Selecionar(string pCodigo)
        {
            OracleParameter[] parametros = new OracleParameter[] {
             OracleDataAccess.CreateParameter("P_ID", OracleDbType.Int32,100, ParameterDirection.Input, Convert.ToInt32(pCodigo))
             ,OracleDataAccess.CreateParameter("P_SAU_BASE_SAMU", OracleDbType.RefCursor, -1, ParameterDirection.Output, null)};
            DataTable dtInfo = OracleDataAccess.ExecuteDataTable("GEOSIGA.PKG_SAU_BASE_SAMU.SP_SELECT", parametros);

            if (dtInfo.Rows.Count > 0)
            {
                DataRow drInfo = dtInfo.Rows[0];
                return new BaseSAMUInfo(  drInfo["ID"].ToString()
                                        , drInfo["NOM_EQUIPAMENTO"].ToString()
                                        , drInfo["NOM_DIRETOR_CLINICO"].ToString()
                                        , drInfo["ID_GESTAO"].ToString()
                                        , drInfo["ID_FLUXO_CLIENTELA"].ToString()
                                        , drInfo["NUM_TELEFONE"].ToString()
                                        , drInfo["ID_HORARIO_FUNCIONAMENTO"].ToString()
                                        , drInfo["TPO_AMBULANCIA_1"].ToString()
                                        , drInfo["TPO_AMBULANCIA_2"].ToString()
                                        , drInfo["NOM_LOG"].ToString()
                                        , drInfo["COD_LOGRADOURO"].ToString()
                                        , drInfo["NUM_LOGRADOURO"].ToString()
                                        , drInfo["COD_BAIRRO"].ToString()
                                        , drInfo["COD_SETOR"].ToString()
                                        , drInfo["COD_QUADRA"].ToString()
                                        , drInfo["COD_LOTE"].ToString()
                                        , drInfo["DSC_LATITUDE"].ToString()
                                        , drInfo["DSC_LONGITUDE"].ToString()
                                        , drInfo["IND_ATIVO"].ToString()
                                        , null);
            }
            else
            {
                return null;
            }
        }
        public void Incluir(BaseSAMUInfo Info)
        {
            OracleConnection conn = OracleDataAccess.GetOracleConnection();
            conn.Open();
            OracleTransaction trans = conn.BeginTransaction();

            try
            {
                OracleParameter[] parametros = new OracleParameter[] {
                OracleDataAccess.CreateParameter("P_NOM_EQUIPAMENTO", OracleDbType.Varchar2,254, ParameterDirection.Input, Info.NomEquipamento)
                ,OracleDataAccess.CreateParameter("P_NOM_DIRETOR_CLINICO", OracleDbType.Varchar2,254, ParameterDirection.Input, Info.NomDiretorClinico)
                ,OracleDataAccess.CreateParameter("P_NUM_LOGRADOURO", OracleDbType.Int32,50, ParameterDirection.Input, Convert.ToInt32(Info.NumLog))
                ,OracleDataAccess.CreateParameter("P_NUM_TELEFONE", OracleDbType.Int32,50, ParameterDirection.Input, Convert.ToInt32(Info.NumTelefone))
                ,OracleDataAccess.CreateParameter("P_TPO_AMBULANCIA_1", OracleDbType.Varchar2,254, ParameterDirection.Input, Info.TpoAmbulancia1)
                ,OracleDataAccess.CreateParameter("P_TPO_AMBULANCIA_2", OracleDbType.Varchar2,200, ParameterDirection.Input, Info.TpoAmbulancia2)
                ,OracleDataAccess.CreateParameter("P_COD_LOG", OracleDbType.Int32,50, ParameterDirection.Input, Convert.ToInt32(Info.CodLog))
                ,OracleDataAccess.CreateParameter("P_ID_FLUXO_CLIENTELA", OracleDbType.Int32,50, ParameterDirection.Input, Convert.ToInt32(Info.IdFluxoClientela))
                ,OracleDataAccess.CreateParameter("P_ID_GESTAO", OracleDbType.Int32,50, ParameterDirection.Input, Convert.ToInt32(Info.IdGestao))
                ,OracleDataAccess.CreateParameter("P_COD_BAIRRO", OracleDbType.Int32,50, ParameterDirection.Input, Convert.ToInt32(Info.CodBairro))
                ,OracleDataAccess.CreateParameter("P_COD_SETOR", OracleDbType.Int32,50, ParameterDirection.Input, Convert.ToInt32(Info.CodSetor))
                ,OracleDataAccess.CreateParameter("P_COD_QUADRA", OracleDbType.Int32,50, ParameterDirection.Input, Convert.ToInt32(Info.CodQuadra))
                ,OracleDataAccess.CreateParameter("P_COD_LOTE", OracleDbType.Int32,50, ParameterDirection.Input, Convert.ToInt32(Info.CodLote))
                ,OracleDataAccess.CreateParameter("P_DSC_LATITUDE", OracleDbType.Varchar2,20, ParameterDirection.Input, Info.DscLatitute)
                ,OracleDataAccess.CreateParameter("P_DSC_LONGITUDE", OracleDbType.Varchar2,20, ParameterDirection.Input, Info.DscLongitude)
                ,OracleDataAccess.CreateParameter("P_ID_HORARIO_FUNCIONAMENTO", OracleDbType.Int32,50, ParameterDirection.Input, Convert.ToInt32(Info.IdHorarioFuncionamento))
                ,OracleDataAccess.CreateParameter("P_TPO_GEOMETRIA", OracleDbType.Varchar2,10, ParameterDirection.Input, Info.TpoGeometria)};
                OracleDataAccess.ExecuteNonQuery("GEOSIGA.PKG_SAU_BASE_SAMU.SP_INSERT", parametros, conn, trans);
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
        public void Alterar(BaseSAMUInfo Info)
        {
            OracleConnection conn = OracleDataAccess.GetOracleConnection();
            conn.Open();
            OracleTransaction trans = conn.BeginTransaction();

            try
            {
                OracleParameter[] parametros = new OracleParameter[] {
                OracleDataAccess.CreateParameter("P_ID", OracleDbType.Int32,50, ParameterDirection.Input, Convert.ToInt32(Info.ID))
                ,OracleDataAccess.CreateParameter("P_NOM_EQUIPAMENTO", OracleDbType.Varchar2,254, ParameterDirection.Input, Info.NomEquipamento)
                ,OracleDataAccess.CreateParameter("P_NOM_DIRETOR_CLINICO", OracleDbType.Varchar2,254, ParameterDirection.Input, Info.NomDiretorClinico)
                ,OracleDataAccess.CreateParameter("P_NUM_LOGRADOURO", OracleDbType.Int32,50, ParameterDirection.Input, Convert.ToInt32(Info.NumLog))
                ,OracleDataAccess.CreateParameter("P_NUM_TELEFONE", OracleDbType.Int32,50, ParameterDirection.Input, Convert.ToInt32(Info.NumTelefone))
                ,OracleDataAccess.CreateParameter("P_TPO_AMBULANCIA_1", OracleDbType.Varchar2,254, ParameterDirection.Input, Info.TpoAmbulancia1)
                ,OracleDataAccess.CreateParameter("P_TPO_AMBULANCIA_2", OracleDbType.Varchar2,200, ParameterDirection.Input, Info.TpoAmbulancia2)
                ,OracleDataAccess.CreateParameter("P_COD_LOG", OracleDbType.Int32,50, ParameterDirection.Input, Convert.ToInt32(Info.CodLog))
                ,OracleDataAccess.CreateParameter("P_ID_FLUXO_CLIENTELA", OracleDbType.Int32,50, ParameterDirection.Input, Convert.ToInt32(Info.IdFluxoClientela))
                ,OracleDataAccess.CreateParameter("P_ID_GESTAO", OracleDbType.Int32,50, ParameterDirection.Input, Convert.ToInt32(Info.IdGestao))
                ,OracleDataAccess.CreateParameter("P_COD_BAIRRO", OracleDbType.Int32,50, ParameterDirection.Input, Convert.ToInt32(Info.CodBairro))
                ,OracleDataAccess.CreateParameter("P_COD_SETOR", OracleDbType.Int32,50, ParameterDirection.Input, Convert.ToInt32(Info.CodSetor))
                ,OracleDataAccess.CreateParameter("P_COD_QUADRA", OracleDbType.Int32,50, ParameterDirection.Input, Convert.ToInt32(Info.CodQuadra))
                ,OracleDataAccess.CreateParameter("P_COD_LOTE", OracleDbType.Int32,50, ParameterDirection.Input, Convert.ToInt32(Info.CodLote))
                ,OracleDataAccess.CreateParameter("P_DSC_LATITUDE", OracleDbType.Varchar2,20, ParameterDirection.Input, Info.DscLatitute)
                ,OracleDataAccess.CreateParameter("P_DSC_LONGITUDE", OracleDbType.Varchar2,20, ParameterDirection.Input, Info.DscLongitude)
                ,OracleDataAccess.CreateParameter("P_ID_HORARIO_FUNCIONAMENTO", OracleDbType.Int32,50, ParameterDirection.Input, Convert.ToInt32(Info.IdHorarioFuncionamento))
                ,OracleDataAccess.CreateParameter("P_IND_ATIVO", OracleDbType.Varchar2,1, ParameterDirection.Input, Info.IndAtivo)
                ,OracleDataAccess.CreateParameter("P_TPO_GEOMETRIA", OracleDbType.Varchar2,10, ParameterDirection.Input, Info.TpoGeometria)};
                OracleDataAccess.ExecuteNonQuery("GEOSIGA.PKG_SAU_BASE_SAMU.SP_UPDATE", parametros, conn, trans);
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
        public void Desativar(string pCodigo)
        {
            OracleConnection conn = OracleDataAccess.GetOracleConnection();
            conn.Open();
            OracleTransaction trans = conn.BeginTransaction();

            try
            {
                OracleParameter[] parametros = new OracleParameter[] {
                OracleDataAccess.CreateParameter("P_ID", OracleDbType.Int32, 500, ParameterDirection.Input, Convert.ToInt32(pCodigo))};
                OracleDataAccess.ExecuteNonQuery("GEOSIGA.PKG_SAU_BASE_SAMU.SP_DISABLE", parametros, conn, trans);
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
            OracleDataAccess.CreateParameter("P_SAU_BASE_SAMU", OracleDbType.RefCursor, -1, ParameterDirection.Output, null)};
            DataTable dt = OracleDataAccess.ExecuteDataTable("GEOSIGA.PKG_SAU_BASE_SAMU.SP_LIST", parametros);
            return dt;
        }

        // Tabelas auxiliares
        public DataTable ListarGestao()
        {
            OracleParameter[] parametros = new OracleParameter[] {
            OracleDataAccess.CreateParameter("P_SAU_BASE_SAMU", OracleDbType.RefCursor, -1, ParameterDirection.Output, null)};
            DataTable dt = OracleDataAccess.ExecuteDataTable("GEOSIGA.PKG_SAU_BASE_SAMU.SP_LIST_GESTAO", parametros);
            return dt;
        }
        public DataTable ListarHoraroFunc()
        {
            OracleParameter[] parametros = new OracleParameter[] {
            OracleDataAccess.CreateParameter("P_SAU_BASE_SAMU", OracleDbType.RefCursor, -1, ParameterDirection.Output, null)};
            DataTable dt = OracleDataAccess.ExecuteDataTable("GEOSIGA.PKG_SAU_BASE_SAMU.SP_LIST_HORARIO_FUNC", parametros);
            return dt;
        }
        public DataTable ListarFluxoClient()
        {
            OracleParameter[] parametros = new OracleParameter[] {
            OracleDataAccess.CreateParameter("P_SAU_BASE_SAMU", OracleDbType.RefCursor, -1, ParameterDirection.Output, null)};
            DataTable dt = OracleDataAccess.ExecuteDataTable("GEOSIGA.PKG_SAU_BASE_SAMU.SP_LIST_FLUXO_CLIENTELA", parametros);
            return dt;
        }
    }
}