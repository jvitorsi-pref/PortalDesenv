using Oracle.ManagedDataAccess.Client;
using PortalSiga.Model.AreaRestrita.PlanejUrbano;
using PortalSiga.OracleDAL;
using System;
using System.Data;

namespace PortalSiga.OracleDAL.AreaRestrita.PlanejUrbano
{
    public class DicionarioImgDAL
    {
        public DicionarioImgInfo Selecionar(string pCodigo)
        {
            OracleParameter[] parametros = new OracleParameter[] {
            OracleDataAccess.CreateParameter("P_ID", OracleDbType.Int32, 10, ParameterDirection.Input, Convert.ToInt32(pCodigo))
            ,OracleDataAccess.CreateParameter("C_DPU_DICIONARIO_IMGS", OracleDbType.RefCursor, -1, ParameterDirection.Output, null)};
            DataTable dt = OracleDataAccess.ExecuteDataTable("GEOSIGA.PKG_DPU_DICIONARIO_IMGS.SP_SELECT", parametros);
            if (dt.Rows.Count > 0)
            {
                DataRow dr = dt.Rows[0];
                return new DicionarioImgInfo(dr["ID"].ToString()
                                        , dr["COD_LOGRADOURO"].ToString()
                                        , dr["DSC_URL"].ToString()
                                        , dr["IND_DISPONIVEL"].ToString()
                                        , dr["NOM_IMAGEM"].ToString()
                                        , dr["NOME_LOGRAD_COMPLETO"].ToString()
                                        , dr["DSC_IMAGEM"].ToString());
            }
            else
            {
                return null;
            }
        }

        public void Incluir(DicionarioImgInfo Info)
        {
            OracleConnection conn = OracleDataAccess.GetOracleConnection();
            conn.Open();
            OracleTransaction trans = conn.BeginTransaction();
            try
            {
                OracleParameter[] parametros = new OracleParameter[] {
                OracleDataAccess.CreateParameter("P_COD_LOGRADOURO", OracleDbType.Int32, 6, ParameterDirection.Input, Convert.ToInt32(Info.CodLogradouro))
                ,OracleDataAccess.CreateParameter("P_DSC_URL", OracleDbType.Varchar2, 1000, ParameterDirection.Input, Info.DscURL)
                ,OracleDataAccess.CreateParameter("P_IND_DISPONIVEL", OracleDbType.Varchar2, 3, ParameterDirection.Input, Info.IndDisponivel)
                ,OracleDataAccess.CreateParameter("P_NOM_IMAGEM", OracleDbType.Varchar2, 1000, ParameterDirection.Input, Info.NomImagem)
                ,OracleDataAccess.CreateParameter("P_DSC_IMAGEM", OracleDbType.Varchar2, 500, ParameterDirection.Input, Info.DscImagem)};
                OracleDataAccess.ExecuteNonQuery("GEOSIGA.PKG_DPU_DICIONARIO_IMGS.SP_INSERT", parametros, conn, trans);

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

        public void Alterar(DicionarioImgInfo Info)
        {
            OracleConnection conn = OracleDataAccess.GetOracleConnection();
            conn.Open();
            OracleTransaction trans = conn.BeginTransaction();
            try
            {
                OracleParameter[] parametros = new OracleParameter[] {
                OracleDataAccess.CreateParameter("P_ID", OracleDbType.Int32,10, ParameterDirection.Input, Convert.ToInt32(Info.Id))
                ,OracleDataAccess.CreateParameter("P_DSC_URL", OracleDbType.Varchar2, 1000, ParameterDirection.Input, Info.DscURL)
                ,OracleDataAccess.CreateParameter("P_IND_DISPONIVEL", OracleDbType.Varchar2,10, ParameterDirection.Input, Info.IndDisponivel)
                ,OracleDataAccess.CreateParameter("P_NOM_IMAGEM", OracleDbType.Varchar2, 1000, ParameterDirection.Input, Info.NomImagem)
                ,OracleDataAccess.CreateParameter("P_DSC_IMAGEM", OracleDbType.Varchar2, 500, ParameterDirection.Input, Info.DscImagem)};
                OracleDataAccess.ExecuteNonQuery("GEOSIGA.PKG_DPU_DICIONARIO_IMGS.SP_UPDATE", parametros, conn, trans);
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
        public void Deletar(string pCodigo)
        {
            OracleConnection conn = OracleDataAccess.GetOracleConnection();
            conn.Open();
            OracleTransaction trans = conn.BeginTransaction();

            try
            {
                OracleParameter[] parametros = new OracleParameter[] {
                OracleDataAccess.CreateParameter("P_ID", OracleDbType.Int32, 20, ParameterDirection.Input, Convert.ToInt32(pCodigo))};
                OracleDataAccess.ExecuteNonQuery("GEOSIGA.PKG_DPU_DICIONARIO_IMGS.SP_DELETE", parametros, conn, trans);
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
        public DataTable SelecionarLogradouro(string pCodigo)
        {
            OracleParameter[] parametros = new OracleParameter[] {
            OracleDataAccess.CreateParameter("P_COD_LOGRADOURO", OracleDbType.Int32, 6, ParameterDirection.Input, pCodigo)
            ,OracleDataAccess.CreateParameter("C_DPU_DICIONARIO_IMGS", OracleDbType.RefCursor, -1, ParameterDirection.Output, null)};
            DataTable dt = OracleDataAccess.ExecuteDataTable("GEOSIGA.PKG_DPU_DICIONARIO_IMGS.SP_SELECT_LOGRADOURO", parametros);
            return dt;
        }
        public DicionarioImgInfo SelecionarLogradouroImagem(string pCodigo)
        {
            OracleParameter[] parametros = new OracleParameter[] {
            OracleDataAccess.CreateParameter("P_COD_LOGRADOURO", OracleDbType.Int32, 10, ParameterDirection.Input, Convert.ToInt32(pCodigo))
            ,OracleDataAccess.CreateParameter("C_DPU_DICIONARIO_IMGS", OracleDbType.RefCursor, -1, ParameterDirection.Output, null)};
            DataTable dt = OracleDataAccess.ExecuteDataTable("GEOSIGA.PKG_DPU_DICIONARIO_IMGS.SP_SELECT", parametros);
            if (dt.Rows.Count > 0)
            {
                DataRow dr = dt.Rows[0];
                return new DicionarioImgInfo(dr["ID"].ToString()
                                        , dr["COD_LOGRADOURO"].ToString()
                                        , dr["DSC_URL"].ToString()
                                        , dr["IND_DISPONIVEL"].ToString()
                                        , dr["NOM_IMAGEM"].ToString()
                                        , dr["NOME_LOGRAD_COMPLETO"].ToString()
                                        , dr["DSC_IMAGEM"].ToString());
            }
            else
            {
                return null;
            }
        }
        public void AlterarCarrossel(DicionarioImgInfo Info)
        {
            OracleConnection conn = OracleDataAccess.GetOracleConnection();
            conn.Open();
            OracleTransaction trans = conn.BeginTransaction();
            try
            {
                OracleParameter[] parametros = new OracleParameter[] {
                OracleDataAccess.CreateParameter("P_ID", OracleDbType.Int32,10, ParameterDirection.Input, Convert.ToInt32(Info.Id))
                ,OracleDataAccess.CreateParameter("P_IND_DISPONIVEL", OracleDbType.Varchar2,10, ParameterDirection.Input, Info.IndDisponivel)};
                OracleDataAccess.ExecuteNonQuery("GEOSIGA.PKG_DPU_DICIONARIO_IMGS.SP_UPDATE_CARROSSEL", parametros, conn, trans);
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
            OracleDataAccess.CreateParameter("C_DPU_DICIONARIO_IMGS", OracleDbType.RefCursor, -1, ParameterDirection.Output, null)};
            DataTable dt = OracleDataAccess.ExecuteDataTable("GEOSIGA.PKG_DPU_DICIONARIO_IMGS.SP_LIST", parametros);
            return dt;
        }
    }
}