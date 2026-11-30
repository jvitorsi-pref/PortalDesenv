using System;
using Oracle.ManagedDataAccess.Client;
using PortalSiga.Model.AreaRestrita.FundoSocial;
using System.Data;

namespace PortalSiga.OracleDAL.AreaRestrita.FundoSocial
{
    public class EscolaOuroDAL
    {
        public EscolaOuroInfo Selecionar(string pCodigo)
        {
            OracleParameter[] parametros = new OracleParameter[]
            {
                OracleDataAccess.CreateParameter("P_ID", OracleDbType.Int32, 20, ParameterDirection.Input, Convert.ToInt32(pCodigo))
                ,OracleDataAccess.CreateParameter("P_NIS_ESCOLA_OURO", OracleDbType.RefCursor, -1, ParameterDirection.Output, null)
            };
            DataTable dt = OracleDataAccess.ExecuteDataTable("GEOSIGA.PKG_NIS_ESCOLA_OURO.SP_SELECT", parametros);

            if (dt.Rows.Count > 0)
            {
                DataRow dr = dt.Rows[0];

                string tipoGeometria = null;
                if (dt.Columns.Contains("TPO_GEOMETRIA"))
                    tipoGeometria = dr["TPO_GEOMETRIA"].ToString();
                if (tipoGeometria != "LogNum" && tipoGeometria != "LatLong")
                {
                    string lat = dr["DSC_LATITUDE"].ToString();
                    string lon = dr["DSC_LONGITUDE"].ToString();
                    string codLog = dr["COD_LOGRADOURO"].ToString();
                    string numLog = dr["NUM_LOGRADOURO"].ToString();
                    if (!string.IsNullOrWhiteSpace(lat) && !string.IsNullOrWhiteSpace(lon))
                        tipoGeometria = "LatLong";
                    else if (!string.IsNullOrWhiteSpace(codLog) && !string.IsNullOrWhiteSpace(numLog))
                        tipoGeometria = "LogNum";
                }

                return new EscolaOuroInfo(dr["ID"].ToString()
                                        , dr["DSC_LOCAL"].ToString()
                                        , dr["NUM_TELEFONE"].ToString()
                                        , dr["DSC_EMAIL"].ToString()
                                        , dr["DSC_INFORMACOES"].ToString()
                                        , dr["COD_LOGRADOURO"].ToString()
                                        , dr["NOM_LOGRADOURO"].ToString()
                                        , dr["NUM_LOGRADOURO"].ToString()
                                        , dr["COD_BAIRRO"].ToString()
                                        , dr["DSC_LATITUDE"].ToString()
                                        , dr["DSC_LONGITUDE"].ToString()
                                        , dr["IND_ATIVO"].ToString()
                                        , dr["DSC_CEP_DIGITAL"].ToString()
                                        , tipoGeometria);
            }
            else
            {
                return null;
            }
        }
        public void Incluir(EscolaOuroInfo Info)
        {
            OracleConnection conn = OracleDataAccess.GetOracleConnection();
            conn.Open();
            OracleTransaction trans = conn.BeginTransaction();
            try
            {
                OracleParameter[] parametros = new OracleParameter[]
                {
                    OracleDataAccess.CreateParameter("P_DSC_LOCAL", OracleDbType.Varchar2, 1000, ParameterDirection.Input, Info.DscLocal)
                    ,OracleDataAccess.CreateParameter("P_NUM_TELEFONE", OracleDbType.Varchar2, 150, ParameterDirection.Input, Info.NumTelefone)
                    ,OracleDataAccess.CreateParameter("P_DSC_EMAIL", OracleDbType.Varchar2, 150, ParameterDirection.Input, Info.DscEmail)
                    ,OracleDataAccess.CreateParameter("P_DSC_INFORMACOES", OracleDbType.Varchar2, 1000, ParameterDirection.Input, Info.DscInformacoes)
                    ,OracleDataAccess.CreateParameter("P_COD_LOGRADOURO", OracleDbType.Int32, 20, ParameterDirection.Input, Convert.ToInt32(Info.CodLogradouro))
                    ,OracleDataAccess.CreateParameter("P_NUM_LOGRADOURO", OracleDbType.Int32, 20, ParameterDirection.Input, Convert.ToInt32(Info.NumLogradouro))
                    ,OracleDataAccess.CreateParameter("P_COD_BAIRRO", OracleDbType.Int32, 20, ParameterDirection.Input, Convert.ToInt32(Info.CodBairro))
                    ,OracleDataAccess.CreateParameter("P_DSC_LATITUDE", OracleDbType.Varchar2, 50, ParameterDirection.Input, Info.Latitude)
                    ,OracleDataAccess.CreateParameter("P_DSC_LONGITUDE", OracleDbType.Varchar2, 50, ParameterDirection.Input, Info.Longitude)
                    ,OracleDataAccess.CreateParameter("P_TPO_GEOMETRIA", OracleDbType.Varchar2, 150, ParameterDirection.Input, Info.TipoGeometria)
                    ,OracleDataAccess.CreateParameter("P_IND_ATIVO", OracleDbType.Varchar2, 10, ParameterDirection.Input, Info.IndAtivo)
                    ,OracleDataAccess.CreateParameter("P_DSC_CEP_DIGITAL", OracleDbType.Varchar2, 150, ParameterDirection.Input, Info.CepDigital)
                };
                OracleDataAccess.ExecuteNonQuery("GEOSIGA.PKG_NIS_ESCOLA_OURO.SP_INSERT", parametros, conn, trans);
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
        public void Alterar(EscolaOuroInfo Info)
        {
            OracleConnection conn = OracleDataAccess.GetOracleConnection();
            conn.Open();
            OracleTransaction trans = conn.BeginTransaction();
            try
            {
                OracleParameter[] parametros = new OracleParameter[]
                {
                    OracleDataAccess.CreateParameter("P_ID", OracleDbType.Int32, 20, ParameterDirection.Input, Convert.ToInt32(Info.Id))
                    ,OracleDataAccess.CreateParameter("P_DSC_LOCAL", OracleDbType.Varchar2, 1000, ParameterDirection.Input, Info.DscLocal)
                    ,OracleDataAccess.CreateParameter("P_NUM_TELEFONE", OracleDbType.Varchar2, 150, ParameterDirection.Input, Info.NumTelefone)
                    ,OracleDataAccess.CreateParameter("P_DSC_EMAIL", OracleDbType.Varchar2, 150, ParameterDirection.Input, Info.DscEmail)
                    ,OracleDataAccess.CreateParameter("P_DSC_INFORMACOES", OracleDbType.Varchar2, 1000, ParameterDirection.Input, Info.DscInformacoes)
                    ,OracleDataAccess.CreateParameter("P_COD_LOGRADOURO", OracleDbType.Int32, 20, ParameterDirection.Input, Convert.ToInt32(Info.CodLogradouro))
                    ,OracleDataAccess.CreateParameter("P_NUM_LOGRADOURO", OracleDbType.Int32, 20, ParameterDirection.Input, Convert.ToInt32(Info.NumLogradouro))
                    ,OracleDataAccess.CreateParameter("P_COD_BAIRRO", OracleDbType.Int32, 20, ParameterDirection.Input, Convert.ToInt32(Info.CodBairro))
                    ,OracleDataAccess.CreateParameter("P_DSC_LATITUDE", OracleDbType.Varchar2, 50, ParameterDirection.Input, Info.Latitude)
                    ,OracleDataAccess.CreateParameter("P_DSC_LONGITUDE", OracleDbType.Varchar2, 50, ParameterDirection.Input, Info.Longitude)
                    ,OracleDataAccess.CreateParameter("P_TPO_GEOMETRIA", OracleDbType.Varchar2, 150, ParameterDirection.Input, Info.TipoGeometria)
                    ,OracleDataAccess.CreateParameter("P_IND_ATIVO", OracleDbType.Varchar2, 10, ParameterDirection.Input, Info.IndAtivo)
                    ,OracleDataAccess.CreateParameter("P_DSC_CEP_DIGITAL", OracleDbType.Varchar2, 150, ParameterDirection.Input, Info.CepDigital)
                };
                OracleDataAccess.ExecuteNonQuery("GEOSIGA.PKG_NIS_ESCOLA_OURO.SP_UPDATE", parametros, conn, trans);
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
            OracleParameter[] parametros = new OracleParameter[]
            {
                OracleDataAccess.CreateParameter("P_NIS_ESCOLA_OURO", OracleDbType.RefCursor, -1, ParameterDirection.Output, null)
            };
            DataTable dt = OracleDataAccess.ExecuteDataTable("GEOSIGA.PKG_NIS_ESCOLA_OURO.SP_LIST", parametros);
            return dt;
        }
        public void Deletar(string pCodigo)
        {
            OracleConnection conn = OracleDataAccess.GetOracleConnection();
            conn.Open();
            OracleTransaction trans = conn.BeginTransaction();

            try
            {
                OracleParameter[] parametros = new OracleParameter[]
                {
                    OracleDataAccess.CreateParameter("P_ID", OracleDbType.Int32, 20, ParameterDirection.Input, Convert.ToInt32(pCodigo))
                };
                OracleDataAccess.ExecuteNonQuery("GEOSIGA.PKG_NIS_ESCOLA_OURO.SP_DELETE", parametros, conn, trans);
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