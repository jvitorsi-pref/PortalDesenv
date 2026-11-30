using Oracle.ManagedDataAccess.Client;
using PortalSiga.Model.AreaRestrita.Cultura;
using System;
using System.Data;

namespace PortalSiga.OracleDAL.AreaRestrita.Cultura
{
    public class EquipamentosDAL
    {
        public EquipamentosInfo Selecionar(string pCodigo)
        {
            OracleParameter[] parametros = new OracleParameter[] {
            OracleDataAccess.CreateParameter("P_ID", OracleDbType.Int32, 20, ParameterDirection.Input, Convert.ToInt32(pCodigo))
            ,OracleDataAccess.CreateParameter("P_CUL_EQUIPAMENTO", OracleDbType.RefCursor, -1, ParameterDirection.Output, null)};
            DataTable dt = OracleDataAccess.ExecuteDataTable("GEOSIGA.PKG_CUL_EQUIPAMENTO.SP_SELECT", parametros);

            if (dt.Rows.Count > 0)
            {
                DataRow dr = dt.Rows[0];
                return new EquipamentosInfo(dr["ID"].ToString()
                                          , dr["TIPO"].ToString()
                                          , dr["NOM_EQUIPAMENTO"].ToString()
                                          , dr["NOM_NOME_COMPLETO"].ToString()
                                          , dr["NUM_TELEFONE"].ToString()
                                          , dr["DSC_FUNCIONAMENTO"].ToString()
                                          , dr["DSC_EMAIL"].ToString()
                                          , dr["DSC_OBS"].ToString()
                                          , dr["DSC_EQUIP"].ToString()
                                          , dr["DSC_SITE1"].ToString()
                                          , dr["DSC_SITE2"].ToString()
                                          , dr["COD_SETOR"].ToString()
                                          , dr["COD_QUADRA"].ToString()
                                          , dr["COD_LOTE"].ToString()
                                          , dr["COD_BAIRRO"].ToString()
                                          , dr["COD_LOGRADOURO"].ToString()
                                          , dr["NOM_LOGRADOURO"].ToString()
                                          , dr["NUM_LOGRADOURO"].ToString()
                                          , dr["DSC_LATITUDE"].ToString()
                                          , dr["DSC_LONGITUDE"].ToString()
                                          , dr["IND_ATIVA"].ToString()
                                          , null);
            }
            else
            {
                return null;
            }
        }
        public void Incluir(EquipamentosInfo Info)
        {
            OracleConnection conn = OracleDataAccess.GetOracleConnection();
            conn.Open();
            OracleTransaction trans = conn.BeginTransaction();

            try
            {
                OracleParameter[] parametros = new OracleParameter[] {
                OracleDataAccess.CreateParameter("P_TIPO", OracleDbType.Int32,20, ParameterDirection.Input, Convert.ToInt32(Info.Tipo))
                ,OracleDataAccess.CreateParameter("P_NOM_EQUIPAMENTO", OracleDbType.Varchar2,254, ParameterDirection.Input, Info.NomEquipamento)
                ,OracleDataAccess.CreateParameter("P_NOM_NOME_COMPLETO", OracleDbType.Varchar2,254, ParameterDirection.Input, Info.NomComplemento)
                ,OracleDataAccess.CreateParameter("P_NUM_TELEFONE", OracleDbType.Varchar2,254, ParameterDirection.Input, Info.NumTelefone)
                ,OracleDataAccess.CreateParameter("P_DSC_FUNCIONAMENTO", OracleDbType.Varchar2,254, ParameterDirection.Input, Info.DscFuncionamento)
                ,OracleDataAccess.CreateParameter("P_DSC_EMAIL", OracleDbType.Varchar2,254, ParameterDirection.Input, Info.DscEmail)
                ,OracleDataAccess.CreateParameter("P_DSC_OBS", OracleDbType.Varchar2,1000, ParameterDirection.Input, Info.DscObs)
                ,OracleDataAccess.CreateParameter("P_DSC_EQUIP", OracleDbType.Varchar2,100, ParameterDirection.Input, Info.DscEquip)
                ,OracleDataAccess.CreateParameter("P_DSC_SITE1", OracleDbType.Varchar2,150, ParameterDirection.Input, Info.DscSite1)
                ,OracleDataAccess.CreateParameter("P_DSC_SITE2", OracleDbType.Varchar2,150, ParameterDirection.Input, Info.DscSite2)
                ,OracleDataAccess.CreateParameter("P_COD_SETOR", OracleDbType.Int32,20, ParameterDirection.Input,Convert.ToInt32(Info.CodSetor))
                ,OracleDataAccess.CreateParameter("P_COD_QUADRA", OracleDbType.Int32,20, ParameterDirection.Input,Convert.ToInt32(Info.CodQuadra))
                ,OracleDataAccess.CreateParameter("P_COD_LOTE", OracleDbType.Int32,20, ParameterDirection.Input,Convert.ToInt32(Info.CodLote))
                ,OracleDataAccess.CreateParameter("P_COD_BAIRRO", OracleDbType.Int32,20, ParameterDirection.Input,Convert.ToInt32(Info.CodBairro))
                ,OracleDataAccess.CreateParameter("P_COD_LOGRADOURO", OracleDbType.Int32,20, ParameterDirection.Input, Convert.ToInt32(Info.CodLogradouro))
                ,OracleDataAccess.CreateParameter("P_NUM_LOGRADOURO", OracleDbType.Int32,20, ParameterDirection.Input, Convert.ToInt32(Info.NumLogradouro))
                ,OracleDataAccess.CreateParameter("P_DSC_LATITUDE", OracleDbType.Varchar2,50, ParameterDirection.Input, Info.Latitude)
                ,OracleDataAccess.CreateParameter("P_DSC_LONGITUDE", OracleDbType.Varchar2,50, ParameterDirection.Input, Info.Longitude)
                ,OracleDataAccess.CreateParameter("P_TPO_GEOMETRIA", OracleDbType.Varchar2, 150, ParameterDirection.Input,Info.TipoGeometria)};
                OracleDataAccess.ExecuteNonQuery("GEOSIGA.PKG_CUL_EQUIPAMENTO.SP_INSERT", parametros, conn, trans);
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
        public void Alterar(EquipamentosInfo Info)
        {
            OracleConnection conn = OracleDataAccess.GetOracleConnection();
            conn.Open();
            OracleTransaction trans = conn.BeginTransaction();

            try
            {
                OracleParameter[] parametros = new OracleParameter[] {
                 OracleDataAccess.CreateParameter("P_ID", OracleDbType.Int32,20, ParameterDirection.Input, Convert.ToInt32(Info.Id))
                ,OracleDataAccess.CreateParameter("P_TIPO", OracleDbType.Int32,20, ParameterDirection.Input, Convert.ToInt32(Info.Tipo))
                ,OracleDataAccess.CreateParameter("P_NOM_EQUIPAMENTO", OracleDbType.Varchar2,254, ParameterDirection.Input, Info.NomEquipamento)
                ,OracleDataAccess.CreateParameter("P_NOM_NOME_COMPLETO", OracleDbType.Varchar2,254, ParameterDirection.Input, Info.NomComplemento)
                ,OracleDataAccess.CreateParameter("P_NUM_TELEFONE", OracleDbType.Varchar2,254, ParameterDirection.Input, Info.NumTelefone)
                ,OracleDataAccess.CreateParameter("P_DSC_FUNCIONAMENTO", OracleDbType.Varchar2,254, ParameterDirection.Input, Info.DscFuncionamento)
                ,OracleDataAccess.CreateParameter("P_DSC_EMAIL", OracleDbType.Varchar2,254, ParameterDirection.Input, Info.DscEmail)
                ,OracleDataAccess.CreateParameter("P_DSC_OBS", OracleDbType.Varchar2,1000, ParameterDirection.Input, Info.DscObs)
                ,OracleDataAccess.CreateParameter("P_DSC_EQUIP", OracleDbType.Varchar2,100, ParameterDirection.Input, Info.DscEquip)
                ,OracleDataAccess.CreateParameter("P_DSC_SITE1", OracleDbType.Varchar2,150, ParameterDirection.Input, Info.DscSite1)
                ,OracleDataAccess.CreateParameter("P_DSC_SITE2", OracleDbType.Varchar2,150, ParameterDirection.Input, Info.DscSite2)
                ,OracleDataAccess.CreateParameter("P_COD_SETOR", OracleDbType.Int32,20, ParameterDirection.Input,Convert.ToInt32(Info.CodSetor))
                ,OracleDataAccess.CreateParameter("P_COD_QUADRA", OracleDbType.Int32,20, ParameterDirection.Input,Convert.ToInt32(Info.CodQuadra))
                ,OracleDataAccess.CreateParameter("P_COD_LOTE", OracleDbType.Int32,20, ParameterDirection.Input,Convert.ToInt32(Info.CodLote))
                ,OracleDataAccess.CreateParameter("P_COD_BAIRRO", OracleDbType.Int32,20, ParameterDirection.Input,Convert.ToInt32(Info.CodBairro))
                ,OracleDataAccess.CreateParameter("P_COD_LOGRADOURO", OracleDbType.Int32,20, ParameterDirection.Input, Convert.ToInt32(Info.CodLogradouro))
                ,OracleDataAccess.CreateParameter("P_NUM_LOGRADOURO", OracleDbType.Int32,20, ParameterDirection.Input, Convert.ToInt32(Info.NumLogradouro))
                ,OracleDataAccess.CreateParameter("P_DSC_LATITUDE", OracleDbType.Varchar2,50, ParameterDirection.Input, Info.Latitude)
                ,OracleDataAccess.CreateParameter("P_DSC_LONGITUDE", OracleDbType.Varchar2,50, ParameterDirection.Input, Info.Longitude)
                ,OracleDataAccess.CreateParameter("P_IND_ATIVA", OracleDbType.Varchar2,50, ParameterDirection.Input, Info.IndAtiva)
                ,OracleDataAccess.CreateParameter("P_TPO_GEOMETRIA", OracleDbType.Varchar2, 150, ParameterDirection.Input,Info.TipoGeometria)};
                OracleDataAccess.ExecuteNonQuery("GEOSIGA.PKG_CUL_EQUIPAMENTO.SP_UPDATE", parametros, conn, trans);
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
            OracleDataAccess.CreateParameter("P_CUL_EQUIPAMENTO", OracleDbType.RefCursor, -1, ParameterDirection.Output, null)};
            DataTable dt = OracleDataAccess.ExecuteDataTable("GEOSIGA.PKG_CUL_EQUIPAMENTO.SP_LIST", parametros);
            return dt;
        }
        public void Disativar(string pCodigo)
        {
            OracleConnection conn = OracleDataAccess.GetOracleConnection();
            conn.Open();
            OracleTransaction trans = conn.BeginTransaction();

            try
            {
                OracleParameter[] parametros = new OracleParameter[] {
                OracleDataAccess.CreateParameter("P_ID", OracleDbType.Int32, 500, ParameterDirection.Input, Convert.ToInt32(pCodigo))};
                OracleDataAccess.ExecuteNonQuery("GEOSIGA.PKG_CUL_EQUIPAMENTO.SP_DISABLE", parametros, conn, trans);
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
        public DataTable ComboTipos()
        {
            OracleParameter[] parametros = new OracleParameter[] {
            OracleDataAccess.CreateParameter("P_CUL_EQUIPAMENTO", OracleDbType.RefCursor,-1,ParameterDirection.Output ,null)};
            return OracleDataAccess.ExecuteDataTable("GEOSIGA.PKG_CUL_EQUIPAMENTO.SP_COMBO_TIPO", parametros);
        }
        public DataTable Relatorio(string pNome, string pTipo)
        {
            OracleParameter[] parametros = new OracleParameter[] {
            OracleDataAccess.CreateParameter("P_NOME", OracleDbType.Varchar2, 500, ParameterDirection.Input, pNome)
            ,OracleDataAccess.CreateParameter("P_TIPO", OracleDbType.Int32, 500, ParameterDirection.Input, Convert.ToInt32(pTipo))
            ,OracleDataAccess.CreateParameter("P_CUL_EQUIPAMENTO", OracleDbType.RefCursor, -1, ParameterDirection.Output, null)};
            DataTable dt = OracleDataAccess.ExecuteDataTable("GEOSIGA.PKG_CUL_EQUIPAMENTO.SP_RELATORIO", parametros);

            return dt;
        }
    }
}
