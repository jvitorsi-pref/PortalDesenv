using Oracle.ManagedDataAccess.Client;
using PortalSiga.Model.AreaRestrita.PlanejUrbano;
using PortalSiga.OracleDAL;
using System;
using System.Data;

namespace PortalSiga.OracleDAL.AreaRestrita.PlanejUrbano
{
    public class MobiliarioDAL
    {
        public MobiliarioInfo Selecionar(string pCodigo)
        {
            OracleParameter[] parametros = new OracleParameter[]
            {
                OracleDataAccess.CreateParameter("P_ID", OracleDbType.Int32, 20, ParameterDirection.Input, Convert.ToInt32(pCodigo))
                ,OracleDataAccess.CreateParameter("P_PLA_BANCA_JORNAL", OracleDbType.RefCursor, -1, ParameterDirection.Output, null)
            };
            DataTable dt = OracleDataAccess.ExecuteDataTable("GEOSIGA.PKG_PLA_BANCA_JORNAL.SP_SELECT", parametros);

            if (dt.Rows.Count > 0)
            {
                DataRow dr = dt.Rows[0];
                return new MobiliarioInfo(dr["ID"].ToString()
                                          , dr["NOM_PONTO"].ToString()
                                          , dr["NUM_CMC"].ToString()
                                          , dr["NOM_LOGRADOURO"].ToString()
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

        public void Incluir(MobiliarioInfo Info)
        {
            OracleConnection conn = OracleDataAccess.GetOracleConnection();
            conn.Open();
            OracleTransaction trans = conn.BeginTransaction();

            try
            {
                OracleParameter[] parametros = new OracleParameter[]
                {
                    OracleDataAccess.CreateParameter("P_NOM_PONTO", OracleDbType.Varchar2, 30, ParameterDirection.Input, Info.NomPonto)
                    , OracleDataAccess.CreateParameter("P_NUM_CMC", OracleDbType.Varchar2, 30, ParameterDirection.Input, Info.NumCMC)
                    , OracleDataAccess.CreateParameter("P_DSC_LOGRADOURO", OracleDbType.Varchar2, 120, ParameterDirection.Input, Info.NomLogradouro)
                    , OracleDataAccess.CreateParameter("P_COD_BAIRRO", OracleDbType.Int32, 20, ParameterDirection.Input, Convert.ToInt32(Info.CodBairro))
                    , OracleDataAccess.CreateParameter("P_COD_LOGRADOURO", OracleDbType.Int32, 20, ParameterDirection.Input, Convert.ToInt32(Info.CodLogradouro))
                    , OracleDataAccess.CreateParameter("P_NUM_LOGRADOURO", OracleDbType.Int32, 20, ParameterDirection.Input, Convert.ToInt32(Info.NumLogradouro))
                    , OracleDataAccess.CreateParameter("P_DSC_LATITUDE", OracleDbType.Varchar2, 50, ParameterDirection.Input, Info.DscLatitude)
                    , OracleDataAccess.CreateParameter("P_DSC_LONGITUDE", OracleDbType.Varchar2, 50, ParameterDirection.Input, Info.DscLongitude)
                    , OracleDataAccess.CreateParameter("P_TPO_GEOMETRIA", OracleDbType.Varchar2, 50, ParameterDirection.Input, Info.TpoGeometria)
                };
                OracleDataAccess.ExecuteNonQuery("GEOSIGA.PKG_PLA_BANCA_JORNAL.SP_INSERT", parametros, conn, trans);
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

        public void Alterar(MobiliarioInfo Info)
        {
            OracleConnection conn = OracleDataAccess.GetOracleConnection();
            conn.Open();
            OracleTransaction trans = conn.BeginTransaction();

            try
            {
                OracleParameter[] parametros = new OracleParameter[]
                {
                    OracleDataAccess.CreateParameter("P_ID", OracleDbType.Int32, 20, ParameterDirection.Input, Convert.ToInt32(Info.Id))
                    , OracleDataAccess.CreateParameter("P_NOM_PONTO", OracleDbType.Varchar2, 30, ParameterDirection.Input, Info.NomPonto)
                    , OracleDataAccess.CreateParameter("P_NUM_CMC", OracleDbType.Varchar2, 30, ParameterDirection.Input, Info.NumCMC)
                    , OracleDataAccess.CreateParameter("P_DSC_LOGRADOURO", OracleDbType.Varchar2, 120, ParameterDirection.Input, Info.NomLogradouro)
                    , OracleDataAccess.CreateParameter("P_COD_BAIRRO", OracleDbType.Int32, 20, ParameterDirection.Input, Convert.ToInt32(Info.CodBairro))
                    , OracleDataAccess.CreateParameter("P_COD_LOGRADOURO", OracleDbType.Int32, 20, ParameterDirection.Input, Convert.ToInt32(Info.CodLogradouro))
                    , OracleDataAccess.CreateParameter("P_NUM_LOGRADOURO", OracleDbType.Int32, 20, ParameterDirection.Input, Convert.ToInt32(Info.NumLogradouro))
                    , OracleDataAccess.CreateParameter("P_DSC_LATITUDE", OracleDbType.Varchar2, 50, ParameterDirection.Input, Info.DscLatitude)
                    , OracleDataAccess.CreateParameter("P_DSC_LONGITUDE", OracleDbType.Varchar2, 50, ParameterDirection.Input, Info.DscLongitude)
                    , OracleDataAccess.CreateParameter("P_TPO_GEOMETRIA", OracleDbType.Varchar2, 50, ParameterDirection.Input, Info.TpoGeometria)
                };
                OracleDataAccess.ExecuteNonQuery("GEOSIGA.PKG_PLA_BANCA_JORNAL.SP_UPDATE", parametros, conn, trans);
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
            OracleParameter[] parametros = new OracleParameter[]
            {
                OracleDataAccess.CreateParameter("P_NOME", OracleDbType.Varchar2, 150, ParameterDirection.Input, (pCodigo))
                ,OracleDataAccess.CreateParameter("P_PLA_BANCA_JORNAL", OracleDbType.RefCursor, -1, ParameterDirection.Output, null)
            };
            DataTable dt = OracleDataAccess.ExecuteDataTable("GEOSIGA.PKG_PLA_BANCA_JORNAL.SP_SEARCH", parametros);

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
                OracleDataAccess.ExecuteNonQuery("GEOSIGA.PKG_PLA_BANCA_JORNAL.SP_DELETE", parametros, conn, trans);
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
            OracleDataAccess.CreateParameter("P_PLA_BANCA_JORNAL", OracleDbType.RefCursor, -1, ParameterDirection.Output, null)
            };
            DataTable dt = OracleDataAccess.ExecuteDataTable("GEOSIGA.PKG_PLA_BANCA_JORNAL.SP_LIST", parametros);
            return dt;
        }
    }
}