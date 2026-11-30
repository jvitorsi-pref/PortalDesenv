using System;
using PortalSiga.Model.AreaRestrita.Satrans;
using PortalSiga.OracleDAL;
using Oracle.ManagedDataAccess.Client;
using System.Data;

namespace PortalSiga.OracleDAL.AreaRestrita.Transito
{
    public class PontosRecargaDAL
    {
        public RecargaSatransInfo Selecionar(string pCodigo)
        {
            OracleParameter[] parametros = new OracleParameter[] {
            OracleDataAccess.CreateParameter("P_ID", OracleDbType.Int32, 20, ParameterDirection.Input, Convert.ToInt32(pCodigo))
            ,OracleDataAccess.CreateParameter("P_MUR_PONTO_RECARGA", OracleDbType.RefCursor, -1, ParameterDirection.Output, null)};
            DataTable dt = OracleDataAccess.ExecuteDataTable("GEOSIGA.PKG_MUR_PONTO_RECARGA.SP_SELECT", parametros);

            if (dt.Rows.Count > 0)
            {
                DataRow dr = dt.Rows[0];
                return new RecargaSatransInfo(dr["ID"].ToString()
                                            , dr["NOM_PONTO"].ToString()
                                            , dr["DSC_ENDERECO"].ToString()
                                            , dr["NUM_LOGRADOURO"].ToString()
                                            , dr["DSC_FUNCIONAMENTO"].ToString()
                                            , dr["COD_LOGRADOURO"].ToString()
                                            , dr["COD_BAIRRO"].ToString()
                                            , dr["DSC_LATITUDE"].ToString()
                                            , dr["DSC_LONGITUDE"].ToString()
                                            , dr["NOM_LOGRADOURO"].ToString()
                                            , dr["NOM_BAIRRO"].ToString()
                                            , null
                                            , null);
            }
            else
            {
                return null;
            }
        }

        public void Incluir(RecargaSatransInfo Info)
        {
            OracleConnection conn = OracleDataAccess.GetOracleConnection();
            conn.Open();
            OracleTransaction trans = conn.BeginTransaction();

            try
            {
                OracleParameter[] parametros = new OracleParameter[] {
                OracleDataAccess.CreateParameter("P_NOM_PONTO", OracleDbType.Varchar2,254, ParameterDirection.Input, Info.NomPonto)
               ,OracleDataAccess.CreateParameter("P_DSC_ENDERECO", OracleDbType.Varchar2,254, ParameterDirection.Input, Info.DscEndereco)
               ,OracleDataAccess.CreateParameter("P_NUM_LOGRADOURO", OracleDbType.Int32,20, ParameterDirection.Input, Convert.ToInt32(Info.NumLogradouro))
               ,OracleDataAccess.CreateParameter("P_DSC_FUNCIONAMENTO", OracleDbType.Varchar2,254, ParameterDirection.Input, Info.DscFuncionamento)
               ,OracleDataAccess.CreateParameter("P_COD_LOGRADOURO", OracleDbType.Int32,20, ParameterDirection.Input,Convert.ToInt32(Info.CodLogradouro))
               ,OracleDataAccess.CreateParameter("P_COD_BAIRRO", OracleDbType.Int32,20, ParameterDirection.Input, Convert.ToInt32(Info.CodBairro))
               ,OracleDataAccess.CreateParameter("P_DSC_LATITUDE", OracleDbType.Varchar2,254, ParameterDirection.Input, Info.Latitude)
               ,OracleDataAccess.CreateParameter("P_DSC_LONGITUDE", OracleDbType.Varchar2,254, ParameterDirection.Input, Info.Longitude)
               ,OracleDataAccess.CreateParameter("P_NOM_LOGRADOURO", OracleDbType.Varchar2,254, ParameterDirection.Input, Info.NomLogradouro)
               ,OracleDataAccess.CreateParameter("P_DSC_COMPL_LOGRAD", OracleDbType.Varchar2,254, ParameterDirection.Input, Info.DscComplLograd )
               ,OracleDataAccess.CreateParameter("P_TPO_GEOMETRIA", OracleDbType.Varchar2, 150, ParameterDirection.Input,Info.TipoGeometria)};
                OracleDataAccess.ExecuteNonQuery("GEOSIGA.PKG_MUR_PONTO_RECARGA.SP_INSERT", parametros, conn, trans);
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
        public void Alterar(RecargaSatransInfo Info)
        {
            OracleConnection conn = OracleDataAccess.GetOracleConnection();
            conn.Open();
            OracleTransaction trans = conn.BeginTransaction();

            try
            {
                OracleParameter[] parametros = new OracleParameter[] {
                OracleDataAccess.CreateParameter("P_ID", OracleDbType.Int32,150, ParameterDirection.Input, Convert.ToInt32(Info.Id))
               ,OracleDataAccess.CreateParameter("P_NOM_PONTO", OracleDbType.Varchar2,254, ParameterDirection.Input, Info.NomPonto)
               ,OracleDataAccess.CreateParameter("P_DSC_ENDERECO", OracleDbType.Varchar2,254, ParameterDirection.Input, Info.DscEndereco)
               ,OracleDataAccess.CreateParameter("P_NUM_LOGRADOURO", OracleDbType.Int32,20, ParameterDirection.Input, Convert.ToInt32(Info.NumLogradouro))
               ,OracleDataAccess.CreateParameter("P_DSC_FUNCIONAMENTO", OracleDbType.Varchar2,254, ParameterDirection.Input, Info.DscFuncionamento)
               ,OracleDataAccess.CreateParameter("P_COD_LOGRADOURO", OracleDbType.Int32,20, ParameterDirection.Input,Convert.ToInt32(Info.CodLogradouro))
               ,OracleDataAccess.CreateParameter("P_COD_BAIRRO", OracleDbType.Int32,20, ParameterDirection.Input, Convert.ToInt32(Info.CodBairro))
               ,OracleDataAccess.CreateParameter("P_DSC_LATITUDE", OracleDbType.Varchar2,254, ParameterDirection.Input, Info.Latitude)
               ,OracleDataAccess.CreateParameter("P_DSC_LONGITUDE", OracleDbType.Varchar2,254, ParameterDirection.Input, Info.Longitude)
               ,OracleDataAccess.CreateParameter("P_NOM_LOGRADOURO", OracleDbType.Varchar2,254, ParameterDirection.Input, Info.NomLogradouro)
               ,OracleDataAccess.CreateParameter("P_DSC_COMPL_LOGRAD", OracleDbType.Varchar2,254, ParameterDirection.Input, Info.DscComplLograd )
               ,OracleDataAccess.CreateParameter("P_TPO_GEOMETRIA", OracleDbType.Varchar2, 150, ParameterDirection.Input,Info.TipoGeometria)};
                OracleDataAccess.ExecuteNonQuery("GEOSIGA.PKG_MUR_PONTO_RECARGA.SP_UPDATE", parametros, conn, trans);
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

        public DataTable Pesquisar(string pCodigo)
        {
            OracleParameter[] parametros = new OracleParameter[] {
            OracleDataAccess.CreateParameter("P_NOME", OracleDbType.Varchar2, 150, ParameterDirection.Input,(pCodigo))
            ,OracleDataAccess.CreateParameter("P_MUR_PONTO_RECARGA", OracleDbType.RefCursor, -1, ParameterDirection.Output, null)};
            DataTable dt = OracleDataAccess.ExecuteDataTable("GEOSIGA.PKG_MUR_PONTO_RECARGA.SP_SEARCH", parametros);

            return dt;
        }

        public DataTable Listar()
        {
            OracleParameter[] parametros = new OracleParameter[] {
            OracleDataAccess.CreateParameter("P_MUR_PONTO_RECARGA", OracleDbType.RefCursor, -1, ParameterDirection.Output, null)};
            DataTable dt = OracleDataAccess.ExecuteDataTable("GEOSIGA.PKG_MUR_PONTO_RECARGA.SP_LIST", parametros);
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
                OracleDataAccess.ExecuteNonQuery("GEOSIGA.PKG_MUR_PONTO_RECARGA.SP_DELETE", parametros, conn, trans);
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

        public DataTable Relatorio(string pNome, string pBairro)
        {
            OracleParameter[] parametros = new OracleParameter[] {
            OracleDataAccess.CreateParameter("P_NOM_PONTO", OracleDbType.Varchar2, 500, ParameterDirection.Input, pNome)
            ,OracleDataAccess.CreateParameter("P_COD_BAIRRO", OracleDbType.Int32, 20, ParameterDirection.Input, Convert.ToInt32(pBairro))
            ,OracleDataAccess.CreateParameter("P_MUR_PONTO_RECARGA", OracleDbType.RefCursor, -1, ParameterDirection.Output, null)};
            DataTable dt = OracleDataAccess.ExecuteDataTable("GEOSIGA.PKG_MUR_PONTO_RECARGA.SP_RELATORIO", parametros);

            return dt;
        }
    }
}