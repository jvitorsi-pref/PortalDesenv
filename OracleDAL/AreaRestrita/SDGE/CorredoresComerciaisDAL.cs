using Oracle.ManagedDataAccess.Client;
using PortalSiga.Model.AreaRestrita.SDGE;
using System;
using System.Data;

namespace PortalSiga.OracleDAL.AreaRestrita.SDGE
{
    public class CorredoresComerciaisDAL
    {
        public CorredoresComerciaisInfo Selecionar(string pCodigo)
        {
            OracleParameter[] parametros = new OracleParameter[] {
            OracleDataAccess.CreateParameter("P_ID", OracleDbType.Int32, 20, ParameterDirection.Input, Convert.ToInt32(pCodigo))
            ,OracleDataAccess.CreateParameter("P_PLA_CORREDOR_COMERCIAL", OracleDbType.RefCursor, -1, ParameterDirection.Output, null)};
            DataTable dt = OracleDataAccess.ExecuteDataTable("GEOSIGA.PKG_PLA_CORREDOR_COMERCIAL.SP_SELECT", parametros);

            if (dt.Rows.Count > 0)
            {
                DataRow dr = dt.Rows[0];
                return new CorredoresComerciaisInfo(dr["ID"].ToString()
                                                  , dr["NOM_COMERCIO"].ToString()
                                                  , dr["DSC_ENDERECO"].ToString()
                                                  , dr["DSC_EDIFICACAO"].ToString()
                                                  , dr["DSC_ATIVIDADE"].ToString()
                                                  , dr["DSC_SEGMENTO"].ToString()
                                                  , dr["DSC_SEGMENTO_GERAL"].ToString()
                                                  , dr["NOM_RESPONSAVEL"].ToString()
                                                  , dr["DSC_TELEFONE"].ToString()
                                                  , dr["DSC_EMAIL"].ToString()
                                                  , dr["NOM_CORREDOR"].ToString()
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
        public void Incluir(CorredoresComerciaisInfo Info)
        {
            OracleConnection conn = OracleDataAccess.GetOracleConnection();
            conn.Open();
            OracleTransaction trans = conn.BeginTransaction();

            try
            {
                OracleParameter[] parametros = new OracleParameter[] {
                 OracleDataAccess.CreateParameter("P_NOM_COMERCIO", OracleDbType.Varchar2,254, ParameterDirection.Input, Info.NomComercio)
                ,OracleDataAccess.CreateParameter("P_DSC_ENDERECO", OracleDbType.Varchar2,254, ParameterDirection.Input, Info.DscEndereco)
                ,OracleDataAccess.CreateParameter("P_DSC_EDIFICACAO", OracleDbType.Varchar2,254, ParameterDirection.Input, Info.DscEdificacao)
                ,OracleDataAccess.CreateParameter("P_DSC_ATIVIDADE", OracleDbType.Varchar2,254, ParameterDirection.Input, Info.DscAtividade)
                ,OracleDataAccess.CreateParameter("P_DSC_SEGMENTO", OracleDbType.Varchar2,254, ParameterDirection.Input, Info.DscSegmento)
                ,OracleDataAccess.CreateParameter("P_DSC_SEGMENTO_GERAL", OracleDbType.Varchar2,254, ParameterDirection.Input, Info.DscSegmentoGeral)
                ,OracleDataAccess.CreateParameter("P_NOM_RESPONSAVEL", OracleDbType.Varchar2,254, ParameterDirection.Input, Info.NomResponsavel)
                ,OracleDataAccess.CreateParameter("P_DSC_TELEFONE", OracleDbType.Varchar2,254, ParameterDirection.Input, Info.DscTelefone)
                ,OracleDataAccess.CreateParameter("P_DSC_EMAIL", OracleDbType.Varchar2,254, ParameterDirection.Input, Info.DscEmail)
                ,OracleDataAccess.CreateParameter("P_ID_CORREDOR_TIPO", OracleDbType.Varchar2,254, ParameterDirection.Input, Info.IdCorredor)
                ,OracleDataAccess.CreateParameter("P_COD_LOGRADOURO", OracleDbType.Int32,20, ParameterDirection.Input, Convert.ToInt32(Info.CodLogradouro))
                ,OracleDataAccess.CreateParameter("P_NUM_LOGRADOURO", OracleDbType.Int32,20, ParameterDirection.Input, Convert.ToInt32(Info.NumLogradouro))
                ,OracleDataAccess.CreateParameter("P_DSC_LATITUDE", OracleDbType.Varchar2,50, ParameterDirection.Input, Info.Latitude)
                ,OracleDataAccess.CreateParameter("P_DSC_LONGITUDE", OracleDbType.Varchar2,50, ParameterDirection.Input, Info.Longitude)
                ,OracleDataAccess.CreateParameter("P_TPO_GEOMETRIA", OracleDbType.Varchar2, 150, ParameterDirection.Input,Info.TipoGeometria)};
                OracleDataAccess.ExecuteNonQuery("GEOSIGA.PKG_PLA_CORREDOR_COMERCIAL.SP_INSERT", parametros, conn, trans);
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
        public void Alterar(CorredoresComerciaisInfo Info)
        {
            OracleConnection conn = OracleDataAccess.GetOracleConnection();
            conn.Open();
            OracleTransaction trans = conn.BeginTransaction();

            try
            {
                OracleParameter[] parametros = new OracleParameter[] {
                OracleDataAccess.CreateParameter("P_ID",                    OracleDbType.Int32,150, ParameterDirection.Input, Convert.ToInt32(Info.Id))
                ,OracleDataAccess.CreateParameter("P_NOM_COMERCIO", OracleDbType.Varchar2,254, ParameterDirection.Input, Info.NomComercio)
                ,OracleDataAccess.CreateParameter("P_DSC_ENDERECO", OracleDbType.Varchar2,254, ParameterDirection.Input, Info.DscEndereco)
                ,OracleDataAccess.CreateParameter("P_DSC_EDIFICACAO", OracleDbType.Varchar2,254, ParameterDirection.Input, Info.DscEdificacao)
                ,OracleDataAccess.CreateParameter("P_DSC_ATIVIDADE", OracleDbType.Varchar2,254, ParameterDirection.Input, Info.DscAtividade)
                ,OracleDataAccess.CreateParameter("P_DSC_SEGMENTO", OracleDbType.Varchar2,254, ParameterDirection.Input, Info.DscSegmento)
                ,OracleDataAccess.CreateParameter("P_DSC_SEGMENTO_GERAL", OracleDbType.Varchar2,254, ParameterDirection.Input, Info.DscSegmentoGeral)
                ,OracleDataAccess.CreateParameter("P_NOM_RESPONSAVEL", OracleDbType.Varchar2,254, ParameterDirection.Input, Info.NomResponsavel)
                ,OracleDataAccess.CreateParameter("P_DSC_TELEFONE", OracleDbType.Varchar2,254, ParameterDirection.Input, Info.DscTelefone)
                ,OracleDataAccess.CreateParameter("P_DSC_EMAIL", OracleDbType.Varchar2,254, ParameterDirection.Input, Info.DscEmail)
                ,OracleDataAccess.CreateParameter("P_ID_CORREDOR_TIPO", OracleDbType.Varchar2,254, ParameterDirection.Input, Info.IdCorredor)
                ,OracleDataAccess.CreateParameter("P_COD_LOGRADOURO", OracleDbType.Int32,20, ParameterDirection.Input, Convert.ToInt32(Info.CodLogradouro))
                ,OracleDataAccess.CreateParameter("P_NUM_LOGRADOURO", OracleDbType.Int32,20, ParameterDirection.Input, Convert.ToInt32(Info.NumLogradouro))
                ,OracleDataAccess.CreateParameter("P_DSC_LATITUDE", OracleDbType.Varchar2,50, ParameterDirection.Input, Info.Latitude)
                ,OracleDataAccess.CreateParameter("P_DSC_LONGITUDE", OracleDbType.Varchar2,50, ParameterDirection.Input, Info.Longitude)
                ,OracleDataAccess.CreateParameter("P_TPO_GEOMETRIA", OracleDbType.Varchar2, 150, ParameterDirection.Input,Info.TipoGeometria)};
                OracleDataAccess.ExecuteNonQuery("GEOSIGA.PKG_PLA_CORREDOR_COMERCIAL.SP_UPDATE", parametros, conn, trans);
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
            OracleDataAccess.CreateParameter("P_PLA_CORREDOR_COMERCIAL", OracleDbType.RefCursor, -1, ParameterDirection.Output, null)};
            DataTable dt = OracleDataAccess.ExecuteDataTable("GEOSIGA.PKG_PLA_CORREDOR_COMERCIAL.SP_LIST", parametros);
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
                OracleDataAccess.ExecuteNonQuery("GEOSIGA.PKG_PLA_CORREDOR_COMERCIAL.SP_DELETE", parametros, conn, trans);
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

        public DataTable ComboTipo()
        {
            OracleParameter[] parametros = new OracleParameter[] {
            OracleDataAccess.CreateParameter("P_PLA_CORREDOR_COMERCIAL", OracleDbType.RefCursor,-1,ParameterDirection.Output ,null)};
            return OracleDataAccess.ExecuteDataTable("GEOSIGA.PKG_PLA_CORREDOR_COMERCIAL.SP_COMBO_TIPO", parametros);
        }
        public void IncluirTipo(string pNomCorredor)
        {
            OracleConnection conn = OracleDataAccess.GetOracleConnection();
            conn.Open();
            OracleTransaction trans = conn.BeginTransaction();

            try
            {
                OracleParameter[] parametros = new OracleParameter[] {
                OracleDataAccess.CreateParameter("P_NOM_CORREDOR", OracleDbType.Varchar2,100, ParameterDirection.Input, pNomCorredor)};
                OracleDataAccess.ExecuteNonQuery("GEOSIGA.PKG_PLA_CORREDOR_COMERCIAL.SP_INSERT_TIPO", parametros, conn, trans);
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
        public DataTable ListarTipo()
        {
            OracleParameter[] parametros = new OracleParameter[] {
            OracleDataAccess.CreateParameter("P_PLA_CORREDOR_COMERCIAL", OracleDbType.RefCursor, -1, ParameterDirection.Output, null)};
            DataTable dt = OracleDataAccess.ExecuteDataTable("GEOSIGA.PKG_PLA_CORREDOR_COMERCIAL.SP_LIST_TIPO", parametros);
            return dt;
        }
        public void AlterarTipo(string pId, string pNomNovo)
        {
            OracleConnection conn = OracleDataAccess.GetOracleConnection();
            conn.Open();
            OracleTransaction trans = conn.BeginTransaction();

            try
            {
                OracleParameter[] parametros = new OracleParameter[] {
                OracleDataAccess.CreateParameter("P_ID", OracleDbType.Int32,50, ParameterDirection.Input, Convert.ToInt32(pId))
               ,OracleDataAccess.CreateParameter("P_NOM_CORREDOR", OracleDbType.Varchar2,100, ParameterDirection.Input, pNomNovo)};
                OracleDataAccess.ExecuteNonQuery("GEOSIGA.PKG_PLA_CORREDOR_COMERCIAL.SP_UPDATE_TIPO", parametros, conn, trans);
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
        public void DeletarTipo(string pIdTipo)
        {
            OracleConnection conn = OracleDataAccess.GetOracleConnection();
            conn.Open();
            OracleTransaction trans = conn.BeginTransaction();

            try
            {
                OracleParameter[] parametros = new OracleParameter[] {
                OracleDataAccess.CreateParameter("P_ID_TIPO", OracleDbType.Int32, 500, ParameterDirection.Input, Convert.ToInt32(pIdTipo))};
                OracleDataAccess.ExecuteNonQuery("GEOSIGA.PKG_PLA_CORREDOR_COMERCIAL.SP_DELETE_TIPO", parametros, conn, trans);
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