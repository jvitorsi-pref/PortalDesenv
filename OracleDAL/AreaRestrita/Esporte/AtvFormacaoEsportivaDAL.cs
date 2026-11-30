using Oracle.ManagedDataAccess.Client;
using PortalSiga.Model.AreaRestrita.Esporte;
using System;
using System.Data;

namespace PortalSiga.OracleDAL.AreaRestrita.Esporte // PKG_ESP_ATIVIDADE_FORMA_SPORT
{
    public class AtvFormacaoEsportivaDAL
    {
        public AtvFormacaoEsportivaInfo Selecionar(string pCodigo)
        {
            OracleParameter[] parametros = new OracleParameter[] {
            OracleDataAccess.CreateParameter("P_ID", OracleDbType.Int32,100, ParameterDirection.Input, Convert.ToInt32(pCodigo))
            ,OracleDataAccess.CreateParameter("P_ESP_ATV_FORMA_SPORT", OracleDbType.RefCursor, -1, ParameterDirection.Output, null)};
            DataTable dtInfo = OracleDataAccess.ExecuteDataTable("GEOSIGA.PKG_ESP_ATIVIDADE_FORMA_SPORT.SP_SELECT", parametros);

            if (dtInfo.Rows.Count > 0)
            {
                DataRow drInfo = dtInfo.Rows[0];
                return new AtvFormacaoEsportivaInfo(drInfo["ID"].ToString()
                                        , drInfo["ID_MODALIDADE"].ToString()
                                        , drInfo["DSC_LOCAL"].ToString()
                                        , drInfo["ID_DOMINIO"].ToString()
                                        , drInfo["NOM_LOGRADOURO"].ToString()
                                        , drInfo["COD_LOGRADOURO"].ToString()
                                        , drInfo["NUM_LOGRADOURO"].ToString()
                                        , drInfo["COD_BAIRRO"].ToString()
                                        , drInfo["NUM_TELEFONE"].ToString()
                                        , drInfo["DSC_EMAIL"].ToString()
                                        , drInfo["DSC_INFORMACOES"].ToString()
                                        , drInfo["DSC_LATITUDE"].ToString()
                                        , drInfo["DSC_LONGITUDE"].ToString()
                                        , null);
            }
            else
            {
                return null;
            }
        }
        public void Incluir(AtvFormacaoEsportivaInfo Info)
        {
            OracleConnection conn = OracleDataAccess.GetOracleConnection();
            conn.Open();
            OracleTransaction trans = conn.BeginTransaction();

            try
            {
                OracleParameter[] parametros = new OracleParameter[] {
                OracleDataAccess.CreateParameter(" P_ID_MODALIDADE", OracleDbType.Int32,50, ParameterDirection.Input, Convert.ToInt32(Info.IDModalidade))
                ,OracleDataAccess.CreateParameter("P_DSC_LOCAL", OracleDbType.Varchar2,254, ParameterDirection.Input, Info.DscLocal)
                ,OracleDataAccess.CreateParameter("P_ID_DOMINIO", OracleDbType.Int32,50, ParameterDirection.Input, Convert.ToInt32(Info.IDDominio))
                ,OracleDataAccess.CreateParameter("P_COD_LOGRADOURO", OracleDbType.Int32,50, ParameterDirection.Input, Convert.ToInt32(Info.CodLog))
                ,OracleDataAccess.CreateParameter("P_NUM_LOGRADOURO", OracleDbType.Int32,50, ParameterDirection.Input, Convert.ToInt32(Info.NumLogradouro))
                ,OracleDataAccess.CreateParameter("P_COD_BAIRRO", OracleDbType.Int32,50, ParameterDirection.Input, Convert.ToInt32(Info.CodBairro))
                ,OracleDataAccess.CreateParameter("P_NUM_TELEFONE", OracleDbType.Varchar2,254, ParameterDirection.Input, Info.NumTelefone)
                ,OracleDataAccess.CreateParameter("P_DSC_EMAIL", OracleDbType.Varchar2,4000, ParameterDirection.Input, Info.DscEmail)
                ,OracleDataAccess.CreateParameter("P_DSC_INFORMACOES", OracleDbType.Varchar2,254, ParameterDirection.Input, Info.DscInformacao)
                ,OracleDataAccess.CreateParameter("P_DSC_LATITUDE", OracleDbType.Varchar2,50, ParameterDirection.Input, Info.DscLatitude)
                ,OracleDataAccess.CreateParameter("P_DSC_LONGITUDE", OracleDbType.Varchar2,50, ParameterDirection.Input, Info.DscLongitude)
                ,OracleDataAccess.CreateParameter("P_TPO_GEOMETRIA", OracleDbType.Varchar2, 150, ParameterDirection.Input, Info.TpoGeometria)};
                OracleDataAccess.ExecuteNonQuery("GEOSIGA.PKG_ESP_ATIVIDADE_FORMA_SPORT.SP_INSERT", parametros, conn, trans);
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
        public void Alterar(AtvFormacaoEsportivaInfo Info)
        {
            OracleConnection conn = OracleDataAccess.GetOracleConnection();
            conn.Open();
            OracleTransaction trans = conn.BeginTransaction();

            try
            {
                OracleParameter[] parametros = new OracleParameter[] {
                OracleDataAccess.CreateParameter("P_ID", OracleDbType.Int32,50, ParameterDirection.Input, Convert.ToInt32(Info.ID))
                ,OracleDataAccess.CreateParameter(" P_ID_MODALIDADE", OracleDbType.Int32,50, ParameterDirection.Input, Convert.ToInt32(Info.IDModalidade))
                ,OracleDataAccess.CreateParameter("P_DSC_LOCAL", OracleDbType.Varchar2,254, ParameterDirection.Input, Info.DscLocal)
                ,OracleDataAccess.CreateParameter("P_ID_DOMINIO", OracleDbType.Int32,50, ParameterDirection.Input, Convert.ToInt32(Info.IDDominio))
                ,OracleDataAccess.CreateParameter("P_COD_LOGRADOURO", OracleDbType.Int32,50, ParameterDirection.Input, Convert.ToInt32(Info.CodLog))
                ,OracleDataAccess.CreateParameter("P_NUM_LOGRADOURO", OracleDbType.Int32,50, ParameterDirection.Input, Convert.ToInt32(Info.NumLogradouro))
                ,OracleDataAccess.CreateParameter("P_COD_BAIRRO", OracleDbType.Int32,50, ParameterDirection.Input, Convert.ToInt32(Info.CodBairro))
                ,OracleDataAccess.CreateParameter("P_NUM_TELEFONE", OracleDbType.Varchar2,254, ParameterDirection.Input, Info.NumTelefone)
                ,OracleDataAccess.CreateParameter("P_DSC_EMAIL", OracleDbType.Varchar2,4000, ParameterDirection.Input, Info.DscEmail)
                ,OracleDataAccess.CreateParameter("P_DSC_INFORMACOES", OracleDbType.Varchar2,254, ParameterDirection.Input, Info.DscInformacao)
                ,OracleDataAccess.CreateParameter("P_DSC_LATITUDE", OracleDbType.Varchar2,50, ParameterDirection.Input, Info.DscLatitude)
                ,OracleDataAccess.CreateParameter("P_DSC_LONGITUDE", OracleDbType.Varchar2,50, ParameterDirection.Input, Info.DscLongitude)
                ,OracleDataAccess.CreateParameter("P_TPO_GEOMETRIA", OracleDbType.Varchar2, 150, ParameterDirection.Input, Info.TpoGeometria)};
                OracleDataAccess.ExecuteNonQuery("GEOSIGA.PKG_ESP_ATIVIDADE_FORMA_SPORT.SP_UPDATE", parametros, conn, trans);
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
                OracleDataAccess.CreateParameter("P_ID", OracleDbType.Int32, 500, ParameterDirection.Input, Convert.ToInt32(pCodigo))};
                OracleDataAccess.ExecuteNonQuery("GEOSIGA.PKG_ESP_ATIVIDADE_FORMA_SPORT.SP_DELETE", parametros, conn, trans);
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
            OracleDataAccess.CreateParameter("P_ESP_ATV_FORMA_SPORT", OracleDbType.RefCursor, -1, ParameterDirection.Output, null)};
            DataTable dt = OracleDataAccess.ExecuteDataTable("GEOSIGA.PKG_ESP_ATIVIDADE_FORMA_SPORT.SP_LIST", parametros);
            return dt;
        }
        public DataTable Pesquisar(string pCodigo)
        {
            OracleParameter[] parametros = new OracleParameter[] {
            OracleDataAccess.CreateParameter("P_NOME", OracleDbType.Varchar2, 150, ParameterDirection.Input,(pCodigo))
            ,OracleDataAccess.CreateParameter("P_ESP_ATV_FORMA_SPORT", OracleDbType.RefCursor, -1, ParameterDirection.Output, null)};
            DataTable dt = OracleDataAccess.ExecuteDataTable("GEOSIGA.PKG_ESP_ATIVIDADE_FORMA_SPORT.SP_SEARCH", parametros);

            return dt;
        }
        public DataTable ListarModalidade()
        {
            OracleParameter[] parametros = new OracleParameter[] {
            OracleDataAccess.CreateParameter("P_ESP_ATV_FORMA_SPORT", OracleDbType.RefCursor,-1,ParameterDirection.Output ,null)};
            DataTable dtLista = OracleDataAccess.ExecuteDataTable("GEOSIGA.PKG_ESP_ATIVIDADE_FORMA_SPORT.SP_LISTAR_MODALIDADES", parametros);
            return dtLista;
        }
        public DataTable ListarDominios()
        {
            OracleParameter[] parametros = new OracleParameter[] {
            OracleDataAccess.CreateParameter("P_ESP_ATV_FORMA_SPORT", OracleDbType.RefCursor,-1,ParameterDirection.Output ,null)};
            DataTable dtLista = OracleDataAccess.ExecuteDataTable("GEOSIGA.PKG_ESP_ATIVIDADE_FORMA_SPORT.SP_LISTAR_DOMINIOS", parametros);
            return dtLista;
        }
    }
}