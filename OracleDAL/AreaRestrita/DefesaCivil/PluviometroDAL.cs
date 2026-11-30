using Oracle.ManagedDataAccess.Client;
using System;
using PortalSiga.OracleDAL;
using System.Data;

namespace PortalSiga.OracleDAL.AreaRestrita.DefesaCivil
{
    public class PluviometroDAL
    {
        public PluviometroInfo Selecionar(string pCodigo)
        {
            OracleParameter[] parametros = new OracleParameter[]
            {
                OracleDataAccess.CreateParameter("P_ID", OracleDbType.Int32, 20,ParameterDirection.Input, Convert.ToInt32(pCodigo))
                ,OracleDataAccess.CreateParameter("P_DCI_PLUVIOMETRO", OracleDbType.RefCursor, -1, ParameterDirection.Output, null)
            };
            DataTable dt = OracleDataAccess.ExecuteDataTable("GEOSIGA.PKG_DCI_PLUVIOMETRO.SP_SELECT", parametros);

            if (dt.Rows.Count > 0)
            {
                DataRow dr = dt.Rows[0];
                return new PluviometroInfo(dr["ID"].ToString()
                                         , dr["NOM_LOCALIZACAO"].ToString()
                                         , null
                                         , dr["TIPO"].ToString()
                                         , dr["COD_BAIRRO"].ToString()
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
        public void Incluir(PluviometroInfo Info)
        {
            OracleConnection conn = OracleDataAccess.GetOracleConnection();
            conn.Open();
            OracleTransaction trans = conn.BeginTransaction();

            try
            {
                OracleParameter[] parametros = new OracleParameter[]
                {
                    OracleDataAccess.CreateParameter("P_NOM_LOCALIZACAO", OracleDbType.Varchar2, 150, ParameterDirection.Input, Info.NomLocalizacao)
                    ,OracleDataAccess.CreateParameter("P_DSC_ENDERECO", OracleDbType.Varchar2, 254, ParameterDirection.Input, Info.DscEndereco)
                    ,OracleDataAccess.CreateParameter("P_ID_TIPO", OracleDbType.Int32, 20, ParameterDirection.Input, Convert.ToInt32(Info.IdTipo))
                    ,OracleDataAccess.CreateParameter("P_COD_BAIRRO", OracleDbType.Int32, 20, ParameterDirection.Input, Convert.ToInt32(Info.CodBairro))
                    ,OracleDataAccess.CreateParameter("P_COD_LOGRADOURO", OracleDbType.Int32, 20, ParameterDirection.Input, Convert.ToInt32(Info.CodLogradouro))
                    ,OracleDataAccess.CreateParameter("P_NUM_LOGRADOURO", OracleDbType.Int32, 20, ParameterDirection.Input, Convert.ToInt32(Info.NumLogradouro))
                    ,OracleDataAccess.CreateParameter("P_DSC_LATITUDE", OracleDbType.Varchar2, 50, ParameterDirection.Input, Info.DscLatitude)
                    ,OracleDataAccess.CreateParameter("P_DSC_LONGITUDE", OracleDbType.Varchar2, 50, ParameterDirection.Input, Info.DscLongitude)
                    ,OracleDataAccess.CreateParameter("P_TPO_GEOMETRIA", OracleDbType.Varchar2, 50, ParameterDirection.Input, Info.TpoGeometria)
                };
                OracleDataAccess.ExecuteNonQuery("GEOSIGA.PKG_DCI_PLUVIOMETRO.SP_INSERT", parametros);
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
        public void Alterar(PluviometroInfo Info)
        {
            OracleConnection conn = OracleDataAccess.GetOracleConnection();
            conn.Open();
            OracleTransaction trans = conn.BeginTransaction();

            try
            {
                OracleParameter[] parametros = new OracleParameter[]
                {
                    OracleDataAccess.CreateParameter("P_ID", OracleDbType.Int32, 20, ParameterDirection.Input, Convert.ToInt32(Info.Id))
                    ,OracleDataAccess.CreateParameter("P_NOM_LOCALIZACAO", OracleDbType.Varchar2, 150, ParameterDirection.Input, Info.NomLocalizacao)
                    ,OracleDataAccess.CreateParameter("P_DSC_ENDERECO", OracleDbType.Varchar2, 254, ParameterDirection.Input, Info.DscEndereco)
                    ,OracleDataAccess.CreateParameter("P_COD_BAIRRO", OracleDbType.Int32, 20, ParameterDirection.Input, Convert.ToInt32(Info.CodBairro))
                    ,OracleDataAccess.CreateParameter("P_ID_TIPO", OracleDbType.Int32, 20, ParameterDirection.Input, Convert.ToInt32(Info.IdTipo))
                    ,OracleDataAccess.CreateParameter("P_COD_LOGRADOURO", OracleDbType.Int32, 20, ParameterDirection.Input, Convert.ToInt32(Info.CodLogradouro))
                    ,OracleDataAccess.CreateParameter("P_NUM_LOGRADOURO", OracleDbType.Int32, 20, ParameterDirection.Input, Convert.ToInt32(Info.NumLogradouro))
                    ,OracleDataAccess.CreateParameter("P_DSC_LATITUDE", OracleDbType.Varchar2, 50, ParameterDirection.Input, Info.DscLatitude)
                    ,OracleDataAccess.CreateParameter("P_DSC_LONGITUDE", OracleDbType.Varchar2, 50, ParameterDirection.Input, Info.DscLongitude)
                    ,OracleDataAccess.CreateParameter("P_TPO_GEOMETRIA", OracleDbType.Varchar2, 50, ParameterDirection.Input, Info.TpoGeometria)
                };
                OracleDataAccess.ExecuteNonQuery("GEOSIGA.PKG_DCI_PLUVIOMETRO.SP_UPDATE", parametros);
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
            OracleDataAccess.CreateParameter("P_NOME", OracleDbType.Varchar2, 150, ParameterDirection.Input, (pCodigo))
            ,OracleDataAccess.CreateParameter("P_DCI_ATEND_EMERGENCIAL", OracleDbType.RefCursor, -1, ParameterDirection.Output, null) };
            DataTable dt = OracleDataAccess.ExecuteDataTable("GEOSIGA.PKG_DCI_PLUVIOMETRO.SP_SEARCH", parametros);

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
                OracleDataAccess.CreateParameter("P_ID", OracleDbType.Int32, 20, ParameterDirection.Input, Convert.ToInt32(pCodigo))};
                OracleDataAccess.ExecuteNonQuery("GEOSIGA.PKG_DCI_PLUVIOMETRO.SP_DELETE", parametros, conn, trans);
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
            OracleDataAccess.CreateParameter("P_DCI_PLUVIOMETRO", OracleDbType.RefCursor, -1, ParameterDirection.Output, null)};
            DataTable dt = OracleDataAccess.ExecuteDataTable("GEOSIGA.PKG_DCI_PLUVIOMETRO.SP_LIST", parametros);
            return dt;
        }
        public DataTable ComboTipos()
        {
            OracleParameter[] parametros = new OracleParameter[]
            {
                OracleDataAccess.CreateParameter("P_DCI_PLUVIOMETRO", OracleDbType.RefCursor, -1, ParameterDirection.Output, null)
            };
            return OracleDataAccess.ExecuteDataTable("GEOSIGA.PKG_DCI_PLUVIOMETRO.SP_COMBO", parametros);
        }
    }
}