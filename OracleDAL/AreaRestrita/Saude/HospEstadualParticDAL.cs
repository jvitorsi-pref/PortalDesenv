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
    public class HospEstadualParticDAL
    {
        public HospEstadualParticInfo Selecionar(string pCodigo)
        {
            OracleParameter[] parametros = new OracleParameter[]
            {OracleDataAccess.CreateParameter("P_ID", OracleDbType.Int32,20,ParameterDirection.Input,Convert.ToInt32(pCodigo))
             ,OracleDataAccess.CreateParameter("P_SAU_HOSP_PARTIC_ESTADUAL", OracleDbType.RefCursor, -1, ParameterDirection.Output, null)};
            DataTable dt = OracleDataAccess.ExecuteDataTable("GEOSIGA.PKG_SAU_HOSP_PARTIC_ESTADUAL.SP_SELECT", parametros);

            if (dt.Rows.Count > 0)
            {
                DataRow dr = dt.Rows[0];
                return new HospEstadualParticInfo(dr["ID"].ToString()
                                    , dr["NOM_HOSPITAL"].ToString()
                                    , dr["DSC_ENDERECO"].ToString()
                                    , dr["NUM_TELEFONE"].ToString()
                                    , dr["DSC_COMPLEMENTO"].ToString()
                                    , dr["ID_CATEGORIA"].ToString()
                                    , dr["DSC_SITE"].ToString()
                                    , dr["ID_TIPO_ATENDIMENTO"].ToString()
                                    , dr["COD_BAIRRO"].ToString()
                                    , dr["COD_LOGRADOURO"].ToString()
                                    , dr["NUM_LOGRADOURO"].ToString()
                                    , dr["COD_SETOR"].ToString()
                                    , dr["COD_QUADRA"].ToString()
                                    , dr["COD_LOTE"].ToString()
                                    ,null);
            }
            else
            {
                return null;
            }
        }
        public void Incluir(HospEstadualParticInfo Info)
        {
            OracleConnection conn = OracleDataAccess.GetOracleConnection();
            conn.Open();
            OracleTransaction transacao = conn.BeginTransaction();

            try
            {
                OracleParameter[] parametros = new OracleParameter[] {
                         OracleDataAccess.CreateParameter("P_NOM_HOSPITAL",              OracleDbType.Varchar2, 254,   ParameterDirection.Input,Info.NomHospital)
                         ,OracleDataAccess.CreateParameter("P_DSC_ENDERECO",             OracleDbType.Varchar2, 254,   ParameterDirection.Input,Info.DscEndereco)
                         ,OracleDataAccess.CreateParameter("P_NUM_TELEFONE",             OracleDbType.Varchar2, 50,   ParameterDirection.Input,Info.NumTelefone)
                         ,OracleDataAccess.CreateParameter("P_DSC_COMPLEMENTO",          OracleDbType.Varchar2, 50,   ParameterDirection.Input,Info.DscComplemento)
                         ,OracleDataAccess.CreateParameter("P_ID_CATEGORIA",             OracleDbType.Int32, 100,       ParameterDirection.Input, Convert.ToInt32 (Info.IDCategoria))
                        ,OracleDataAccess.CreateParameter("P_DSC_SITE",                  OracleDbType.Varchar2,100,    ParameterDirection.Input,Info.DscSite)
                        ,OracleDataAccess.CreateParameter("P_ID_TIPO_ATENDIMENTO",       OracleDbType.Int32, 100,       ParameterDirection.Input, Convert.ToInt32 (Info.IDTipoAtendimento))
                        ,OracleDataAccess.CreateParameter("P_COD_BAIRRO",                OracleDbType.Int32, 100,       ParameterDirection.Input, Convert.ToInt32(Info.CodBairro))
                        ,OracleDataAccess.CreateParameter("P_COD_LOGRADOURO",            OracleDbType.Int32, 100,       ParameterDirection.Input, Convert.ToInt32(Info.CodLogradouro))
                        ,OracleDataAccess.CreateParameter("P_NUM_LOGRADOURO",            OracleDbType.Int32, 100,       ParameterDirection.Input, Convert.ToInt32(Info.NumLogradouro))
                        ,OracleDataAccess.CreateParameter("P_COD_SETOR",                 OracleDbType.Int32, 100,       ParameterDirection.Input, Convert.ToInt32(Info.CodSetor))
                        ,OracleDataAccess.CreateParameter("P_COD_QUADRA",                OracleDbType.Int32, 100,       ParameterDirection.Input, Convert.ToInt32(Info.CodQuadra))
                        ,OracleDataAccess.CreateParameter("P_COD_LOTE",                  OracleDbType.Int32, 100,       ParameterDirection.Input, Convert.ToInt32(Info.CodLote))
                        ,OracleDataAccess.CreateParameter("P_TPO_GEOMETRIA",    OracleDbType.Varchar2, 50,  ParameterDirection.Input, Info.TpoGeometria)};
                OracleDataAccess.ExecuteNonQuery("GEOSIGA.PKG_SAU_HOSP_PARTIC_ESTADUAL.SP_INSERT", parametros, conn, transacao);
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
        public void Alterar(HospEstadualParticInfo Info)
        {
            OracleConnection conn = OracleDataAccess.GetOracleConnection();
            conn.Open();
            OracleTransaction transacao = conn.BeginTransaction();

            try
            {
                OracleParameter[] parametros = new OracleParameter[] {
                         OracleDataAccess.CreateParameter("P_ID",                        OracleDbType.Int32,150,       ParameterDirection.Input, Convert.ToInt32(Info.ID))
                        ,OracleDataAccess.CreateParameter("P_NOM_HOSPITAL",              OracleDbType.Varchar2, 254,   ParameterDirection.Input,Info.NomHospital)
                        ,OracleDataAccess.CreateParameter("P_DSC_ENDERECO",              OracleDbType.Varchar2, 254,   ParameterDirection.Input,Info.DscEndereco)
                        ,OracleDataAccess.CreateParameter("P_NUM_TELEFONE",              OracleDbType.Varchar2, 50,   ParameterDirection.Input,Info.NumTelefone)
                        ,OracleDataAccess.CreateParameter("P_DSC_COMPLEMENTO",           OracleDbType.Varchar2, 50,   ParameterDirection.Input,Info.DscComplemento)
                        ,OracleDataAccess.CreateParameter("P_ID_CATEGORIA",              OracleDbType.Int32, 100,       ParameterDirection.Input, Convert.ToInt32 (Info.IDCategoria))
                        ,OracleDataAccess.CreateParameter("P_DSC_SITE",                  OracleDbType.Varchar2,100,    ParameterDirection.Input,Info.DscSite)
                        ,OracleDataAccess.CreateParameter("P_ID_TIPO_ATENDIMENTO",       OracleDbType.Int32, 100,       ParameterDirection.Input, Convert.ToInt32 (Info.IDTipoAtendimento))
                        ,OracleDataAccess.CreateParameter("P_COD_BAIRRO",                OracleDbType.Int32, 100,       ParameterDirection.Input, Convert.ToInt32(Info.CodBairro))
                        ,OracleDataAccess.CreateParameter("P_COD_LOGRADOURO",            OracleDbType.Int32, 100,       ParameterDirection.Input, Convert.ToInt32(Info.CodLogradouro))
                        ,OracleDataAccess.CreateParameter("P_NUM_LOGRADOURO",            OracleDbType.Int32, 100,       ParameterDirection.Input, Convert.ToInt32(Info.NumLogradouro))
                        ,OracleDataAccess.CreateParameter("P_COD_SETOR",                 OracleDbType.Int32, 100,       ParameterDirection.Input, Convert.ToInt32(Info.CodSetor))
                        ,OracleDataAccess.CreateParameter("P_COD_QUADRA",                OracleDbType.Int32, 100,       ParameterDirection.Input, Convert.ToInt32(Info.CodQuadra))
                        ,OracleDataAccess.CreateParameter("P_COD_LOTE",                  OracleDbType.Int32, 100,       ParameterDirection.Input, Convert.ToInt32(Info.CodLote))
                        ,OracleDataAccess.CreateParameter("P_TPO_GEOMETRIA",    OracleDbType.Varchar2, 50,  ParameterDirection.Input, Info.TpoGeometria)};
                OracleDataAccess.ExecuteNonQuery("GEOSIGA.PKG_SAU_HOSP_PARTIC_ESTADUAL.SP_UPDATE", parametros, conn, transacao);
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
                    OracleDataAccess.CreateParameter("P_SAU_HOSP_PARTIC_ESTADUAL", OracleDbType.RefCursor, -1, ParameterDirection.Output, null)};
            DataTable dt = OracleDataAccess.ExecuteDataTable("GEOSIGA.PKG_SAU_HOSP_PARTIC_ESTADUAL.SP_LIST", parametros);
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
                OracleDataAccess.ExecuteNonQuery("GEOSIGA.PKG_SAU_HOSP_PARTIC_ESTADUAL.SP_DELETE", parametros, conn, transacao);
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
            OracleDataAccess.CreateParameter("P_NOM_HOSPITAL", OracleDbType.Varchar2, 150, ParameterDirection.Input,(pCodigo))
            ,OracleDataAccess.CreateParameter("P_SAU_HOSP_PARTIC_ESTADUAL", OracleDbType.RefCursor, -1, ParameterDirection.Output, null)};
            DataTable dt = OracleDataAccess.ExecuteDataTable("GEOSIGA.PKG_SAU_HOSP_PARTIC_ESTADUAL.SP_SEARCH", parametros);

            return dt;
        }
        public DataTable ComboHospCategoria()
        {
            OracleParameter[] parametros = new OracleParameter[] {
            OracleDataAccess.CreateParameter("P_SAU_HOSP_PARTIC_ESTADUAL", OracleDbType.RefCursor,-1,ParameterDirection.Output ,null)};
            return OracleDataAccess.ExecuteDataTable("GEOSIGA.PKG_SAU_HOSP_PARTIC_ESTADUAL.SP_COMBO_HOSP_CATEGORIA", parametros);
        }
        public DataTable ComboHospAtendimento()
        {
            OracleParameter[] parametros = new OracleParameter[] {
            OracleDataAccess.CreateParameter("P_SAU_HOSP_PARTIC_ESTADUAL", OracleDbType.RefCursor,-1,ParameterDirection.Output ,null)};
            return OracleDataAccess.ExecuteDataTable("GEOSIGA.PKG_SAU_HOSP_PARTIC_ESTADUAL.SP_COMBO_HOSP_ATENDIMENTO", parametros);
        }

    }
}