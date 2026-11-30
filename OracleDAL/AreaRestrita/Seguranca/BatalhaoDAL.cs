using Oracle.ManagedDataAccess.Client;
using PortalSiga.Model.AreaRestrita.Seguranca;
using PortalSiga.OracleDAL;
using System;
using System.Data;

namespace PortalSiga.OracleDAL.AreaRestrita.Seguranca
{
    public class BatalhaoDAL
    {
        public BatalhaoInfo Selecionar(string pCodigo)
        {
            OracleParameter[] parametros = new OracleParameter[] {
            OracleDataAccess.CreateParameter("P_ID", OracleDbType.Int32, 20, ParameterDirection.Input, Convert.ToInt32(pCodigo))
            ,OracleDataAccess.CreateParameter("P_SEG_PMILITAR_BATALHAO", OracleDbType.RefCursor, -1, ParameterDirection.Output, null)};
            DataTable dt = OracleDataAccess.ExecuteDataTable("GEOSIGA.PKG_SEG_PMILITAR_BATALHAO.SP_SELECT", parametros);

            if (dt.Rows.Count > 0)
            {
                DataRow dr = dt.Rows[0];
                return new BatalhaoInfo(dr["ID"].ToString()
                                      , dr["NOM_POSTO"].ToString()
                                      , dr["NOM_COMANDANTE"].ToString()
                                      , dr["NOM_LOGRADOURO"].ToString()
                                      , dr["NUM_TELEFONE"].ToString()
                                      , dr["DSC_FUNCIONAMENTO"].ToString()
                                      , dr["DSC_SITE"].ToString()
                                      , dr["ID_COMANDO"].ToString()
                                      , dr["COD_SETOR"].ToString()
                                      , dr["COD_QUADRA"].ToString()
                                      , dr["COD_LOTE"].ToString()
                                      , dr["COD_BAIRRO"].ToString()
                                      , dr["COD_LOGRADOURO"].ToString()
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
        public void Incluir(BatalhaoInfo Info)
        {
            OracleConnection conn = OracleDataAccess.GetOracleConnection();
            conn.Open();
            OracleTransaction trans = conn.BeginTransaction();

            try
            {
                OracleParameter[] parametros = new OracleParameter[] {
                 OracleDataAccess.CreateParameter("P_NOM_POSTO", OracleDbType.Varchar2,254, ParameterDirection.Input, Info.NomPosto)
                ,OracleDataAccess.CreateParameter("P_NOM_COMANDANTE", OracleDbType.Varchar2,254, ParameterDirection.Input, Info.NomComandante)
                ,OracleDataAccess.CreateParameter("P_NUM_TELEFONE", OracleDbType.Varchar2,254, ParameterDirection.Input, Info.NumTelefone)
                ,OracleDataAccess.CreateParameter("P_DSC_FUNCIONAMENTO", OracleDbType.Varchar2,254, ParameterDirection.Input, Info.DscFuncionamento)
                ,OracleDataAccess.CreateParameter("P_DSC_SITE", OracleDbType.Varchar2,254, ParameterDirection.Input, Info.DscSite)
                ,OracleDataAccess.CreateParameter("P_ID_COMANDO", OracleDbType.Int32,2, ParameterDirection.Input, Convert.ToInt32(Info.IdComando))
                ,OracleDataAccess.CreateParameter("P_COD_SETOR", OracleDbType.Int32,3, ParameterDirection.Input, Convert.ToInt32(Info.CodSetor))
                ,OracleDataAccess.CreateParameter("P_COD_QUADRA", OracleDbType.Int32,3, ParameterDirection.Input, Convert.ToInt32(Info.CodQuadra))
                ,OracleDataAccess.CreateParameter("P_COD_LOTE", OracleDbType.Int32,3, ParameterDirection.Input, Convert.ToInt32(Info.CodLote))
                ,OracleDataAccess.CreateParameter("P_COD_BAIRRO", OracleDbType.Int32,2, ParameterDirection.Input, Convert.ToInt32(Info.CodBairro))
                ,OracleDataAccess.CreateParameter("P_COD_LOGRADOURO", OracleDbType.Int32,20, ParameterDirection.Input, Convert.ToInt32(Info.CodLogradouro))
                ,OracleDataAccess.CreateParameter("P_COD_LOGRADOURO", OracleDbType.Int32,20, ParameterDirection.Input, Convert.ToInt32(Info.NumLogradouro))
                ,OracleDataAccess.CreateParameter("P_DSC_LATITUDE", OracleDbType.Varchar2,50, ParameterDirection.Input, Info.Latitude)
                ,OracleDataAccess.CreateParameter("P_DSC_LONGITUDE", OracleDbType.Varchar2,50, ParameterDirection.Input, Info.Longitude)
                ,OracleDataAccess.CreateParameter("P_TPO_GEOMETRIA", OracleDbType.Varchar2, 150, ParameterDirection.Input,Info.TipoGeometria)};
                OracleDataAccess.ExecuteNonQuery("GEOSIGA.PKG_SEG_PMILITAR_BATALHAO.SP_INSERT", parametros, conn, trans);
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
        public void Alterar(BatalhaoInfo Info)
        {
            OracleConnection conn = OracleDataAccess.GetOracleConnection();
            conn.Open();
            OracleTransaction trans = conn.BeginTransaction();

            try
            {
                OracleParameter[] parametros = new OracleParameter[] {
                 OracleDataAccess.CreateParameter("P_ID",            OracleDbType.Int32,150, ParameterDirection.Input, Convert.ToInt32(Info.ID))
                ,OracleDataAccess.CreateParameter("P_NOM_POSTO", OracleDbType.Varchar2,254, ParameterDirection.Input, Info.NomPosto)
                ,OracleDataAccess.CreateParameter("P_NOM_COMANDANTE", OracleDbType.Varchar2,254, ParameterDirection.Input, Info.NomComandante)
                ,OracleDataAccess.CreateParameter("P_NUM_TELEFONE", OracleDbType.Varchar2,254, ParameterDirection.Input, Info.NumTelefone)
                ,OracleDataAccess.CreateParameter("P_DSC_FUNCIONAMENTO", OracleDbType.Varchar2,254, ParameterDirection.Input, Info.DscFuncionamento)
                ,OracleDataAccess.CreateParameter("P_DSC_SITE", OracleDbType.Varchar2,254, ParameterDirection.Input, Info.DscSite)
                ,OracleDataAccess.CreateParameter("P_ID_COMANDO", OracleDbType.Int32,10, ParameterDirection.Input, Convert.ToInt32(Info.IdComando))
                ,OracleDataAccess.CreateParameter("P_COD_SETOR", OracleDbType.Int32,3, ParameterDirection.Input, Convert.ToInt32(Info.CodSetor))
                ,OracleDataAccess.CreateParameter("P_COD_QUADRA", OracleDbType.Int32,3, ParameterDirection.Input, Convert.ToInt32(Info.CodQuadra))
                ,OracleDataAccess.CreateParameter("P_COD_LOTE", OracleDbType.Int32,3, ParameterDirection.Input, Convert.ToInt32(Info.CodLote))
                ,OracleDataAccess.CreateParameter("P_COD_BAIRRO", OracleDbType.Int32,2, ParameterDirection.Input, Convert.ToInt32(Info.CodBairro))
                ,OracleDataAccess.CreateParameter("P_COD_LOGRADOURO", OracleDbType.Int32,20, ParameterDirection.Input, Convert.ToInt32(Info.CodLogradouro))
                ,OracleDataAccess.CreateParameter("P_COD_LOGRADOURO", OracleDbType.Int32,20, ParameterDirection.Input, Convert.ToInt32(Info.NumLogradouro))
                ,OracleDataAccess.CreateParameter("P_DSC_LATITUDE", OracleDbType.Varchar2,50, ParameterDirection.Input, Info.Latitude)
                ,OracleDataAccess.CreateParameter("P_DSC_LONGITUDE", OracleDbType.Varchar2,50, ParameterDirection.Input, Info.Longitude)
                ,OracleDataAccess.CreateParameter("P_TPO_GEOMETRIA", OracleDbType.Varchar2, 150, ParameterDirection.Input,Info.TipoGeometria)};
                OracleDataAccess.ExecuteNonQuery("GEOSIGA.PKG_SEG_PMILITAR_BATALHAO.SP_UPDATE", parametros, conn, trans);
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
            OracleDataAccess.CreateParameter("P_SEG_PMILITAR_BATALHAO", OracleDbType.RefCursor, -1, ParameterDirection.Output, null)};
            DataTable dt = OracleDataAccess.ExecuteDataTable("GEOSIGA.PKG_SEG_PMILITAR_BATALHAO.SP_LIST", parametros);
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
                OracleDataAccess.ExecuteNonQuery("GEOSIGA.PKG_SEG_PMILITAR_BATALHAO.SP_DELETE", parametros, conn, trans);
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
        public DataTable Relatorio(string pNomePonto, string pBairro)
        {
            OracleParameter[] parametros = new OracleParameter[] {
            OracleDataAccess.CreateParameter("P_NOME", OracleDbType.Varchar2, 500, ParameterDirection.Input, pNomePonto)
            ,OracleDataAccess.CreateParameter("P_BAIRRO", OracleDbType.Varchar2, 500, ParameterDirection.Input, pBairro)
            ,OracleDataAccess.CreateParameter("P_SEG_PMILITAR_BATALHAO", OracleDbType.RefCursor, -1, ParameterDirection.Output, null)};
            DataTable dt = OracleDataAccess.ExecuteDataTable("GEOSIGA.PKG_SEG_PMILITAR_BATALHAO.SP_RELATORIO", parametros);

            return dt;
        }
        public DataTable ComboComando()
        {
            OracleParameter[] parametros = new OracleParameter[] {
            OracleDataAccess.CreateParameter("P_SEG_PMILITAR_BATALHAO", OracleDbType.RefCursor,-1,ParameterDirection.Output ,null)};
            return OracleDataAccess.ExecuteDataTable("GEOSIGA.PKG_SEG_PMILITAR_BATALHAO.SP_COMBO_COMANDO", parametros);
        }
    }
}