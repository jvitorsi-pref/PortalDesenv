using Oracle.ManagedDataAccess.Client;
using PortalSiga.Model.AreaRestrita.DefesaCivil;
using System;
using System.Data;

namespace PortalSiga.OracleDAL.AreaRestrita.DefesaCivil
{
    public class AbrigosDAL
    {
        public AbrigosInfo Selecionar(string pCodigo)
        {
            OracleParameter[] parametros = new OracleParameter[] {
            OracleDataAccess.CreateParameter("P_ID", OracleDbType.Int32,100, ParameterDirection.Input, Convert.ToInt32(pCodigo))
            ,OracleDataAccess.CreateParameter("P_DCI_ABRIGOS", OracleDbType.RefCursor, -1, ParameterDirection.Output, null)};
            DataTable dt = OracleDataAccess.ExecuteDataTable("GEOSIGA.PKG_DCI_ABRIGOS.SP_SELECT", parametros);

            if (dt.Rows.Count > 0)
            {
                DataRow dr = dt.Rows[0];
                return new AbrigosInfo(dr["ID"].ToString()
                                        , dr["NOM_ABRIGO"].ToString()
                                        , dr["ENDERECO"].ToString()
                                        , dr["NUM_TELEFONE"].ToString()
                                        , dr["DSC_EMAIL"].ToString()
                                        , dr["TPO_EQUIPAMENTO"].ToString()
                                        , dr["NUM_ABRIGO"].ToString()
                                        , dr["COD_LOGRADOURO"].ToString()
                                        , dr["NUM_LOGRADOURO"].ToString()
                                        , dr["COD_BAIRRO"].ToString()
                                        , dr["DSC_LATITUDE"].ToString()
                                        , dr["DSC_LONGITUDE"].ToString()
                                        , null);
            }
            else
            {
                return null;
            }
        }
        public void Incluir(AbrigosInfo Info)
        {
            OracleConnection conn = OracleDataAccess.GetOracleConnection();
            conn.Open();
            OracleTransaction trans = conn.BeginTransaction();

            try
            {
                OracleParameter[] parametros = new OracleParameter[] {
                 OracleDataAccess.CreateParameter("P_NOM_ABRIGO", OracleDbType.Varchar2,254, ParameterDirection.Input, Info.NomAbrigo)
                ,OracleDataAccess.CreateParameter("P_ENDERECO", OracleDbType.Varchar2,254, ParameterDirection.Input, Info.Endereco)
                ,OracleDataAccess.CreateParameter("P_NUM_TELEFONE", OracleDbType.Varchar2,254, ParameterDirection.Input, Info.NumTelefone)
                ,OracleDataAccess.CreateParameter("P_DSC_EMAIL", OracleDbType.Varchar2,254, ParameterDirection.Input, Info.DscEmail)
                ,OracleDataAccess.CreateParameter("P_TPO_EQUIPAMENTO", OracleDbType.Varchar2,250, ParameterDirection.Input, Info.TpoEquipamento)
                ,OracleDataAccess.CreateParameter("P_NUM_ABRIGO", OracleDbType.Int32,100, ParameterDirection.Input, Convert.ToInt32(Info.NumAbrigo))
                ,OracleDataAccess.CreateParameter("P_COD_LOGRADOURO", OracleDbType.Int32,100, ParameterDirection.Input, Convert.ToInt32(Info.CodLogradouro))
                ,OracleDataAccess.CreateParameter("P_NUM_LOGRADOURO", OracleDbType.Int32,100, ParameterDirection.Input, Convert.ToInt32(Info.NumLogradouro))
                ,OracleDataAccess.CreateParameter("P_COD_BAIRRO", OracleDbType.Int32, 100, ParameterDirection.Input, Convert.ToInt32(Info.CodBairro))
                ,OracleDataAccess.CreateParameter("P_DSC_LATITUDE", OracleDbType.Varchar2,100, ParameterDirection.Input, Info.DscLatitude)
                ,OracleDataAccess.CreateParameter("P_DSC_LONGITUDE", OracleDbType.Varchar2,100, ParameterDirection.Input, Info.DscLongitude)
                ,OracleDataAccess.CreateParameter("P_TPO_GEOMETRIA", OracleDbType.Varchar2, 150, ParameterDirection.Input, Info.TpoGeometria)};
                OracleDataAccess.ExecuteNonQuery("GEOSIGA.PKG_DCI_ABRIGOS.SP_INSERT", parametros, conn, trans);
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
        public void Alterar(AbrigosInfo Info)
        {
            OracleConnection conn = OracleDataAccess.GetOracleConnection();
            conn.Open();
            OracleTransaction trans = conn.BeginTransaction();

            try
            {
                OracleParameter[] parametros = new OracleParameter[] {

                 OracleDataAccess.CreateParameter("P_ID", OracleDbType.Int32,100, ParameterDirection.Input, Convert.ToInt32(Info.Id))
                ,OracleDataAccess.CreateParameter("P_NOM_ABRIGO", OracleDbType.Varchar2,254, ParameterDirection.Input, Info.NomAbrigo)
                ,OracleDataAccess.CreateParameter("P_ENDERECO", OracleDbType.Varchar2,254, ParameterDirection.Input, Info.Endereco)
                ,OracleDataAccess.CreateParameter("P_NUM_TELEFONE", OracleDbType.Varchar2,254, ParameterDirection.Input, Info.NumTelefone)
                ,OracleDataAccess.CreateParameter("P_DSC_EMAIL", OracleDbType.Varchar2,254, ParameterDirection.Input, Info.DscEmail)
                ,OracleDataAccess.CreateParameter("P_TPO_EQUIPAMENTO", OracleDbType.Varchar2,250, ParameterDirection.Input, Info.TpoEquipamento)
                ,OracleDataAccess.CreateParameter("P_NUM_ABRIGO", OracleDbType.Int32,100, ParameterDirection.Input, Convert.ToInt32(Info.NumAbrigo))
                ,OracleDataAccess.CreateParameter("P_COD_LOGRADOURO", OracleDbType.Int32,100, ParameterDirection.Input, Convert.ToInt32(Info.CodLogradouro))
                ,OracleDataAccess.CreateParameter("P_NUM_LOGRADOURO", OracleDbType.Int32,100, ParameterDirection.Input, Convert.ToInt32(Info.NumLogradouro))
                ,OracleDataAccess.CreateParameter("P_COD_BAIRRO", OracleDbType.Int32, 100, ParameterDirection.Input, Convert.ToInt32(Info.CodBairro))
                ,OracleDataAccess.CreateParameter("P_DSC_LATITUDE", OracleDbType.Varchar2,100, ParameterDirection.Input, Info.DscLatitude)
                ,OracleDataAccess.CreateParameter("P_DSC_LONGITUDE", OracleDbType.Varchar2,100, ParameterDirection.Input, Info.DscLongitude)
                ,OracleDataAccess.CreateParameter("P_TPO_GEOMETRIA", OracleDbType.Varchar2, 150, ParameterDirection.Input, Info.TpoGeometria)};
                OracleDataAccess.ExecuteNonQuery("GEOSIGA.PKG_DCI_ABRIGOS.SP_UPDATE", parametros, conn, trans);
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
                OracleDataAccess.ExecuteNonQuery("GEOSIGA.PKG_DCI_ABRIGOS.SP_DELETE", parametros, conn, trans);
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
            OracleDataAccess.CreateParameter("P_DCI_ABRIGOS", OracleDbType.RefCursor, -1, ParameterDirection.Output, null)};
            DataTable dt = OracleDataAccess.ExecuteDataTable("GEOSIGA.PKG_DCI_ABRIGOS.SP_LIST", parametros);
            return dt;
        }
        public DataTable Pesquisar(string pCodigo)
        {
            OracleParameter[] parametros = new OracleParameter[] {
            OracleDataAccess.CreateParameter("P_NOME", OracleDbType.Varchar2, 150, ParameterDirection.Input,(pCodigo))
            ,OracleDataAccess.CreateParameter("P_DCI_ABRIGOS", OracleDbType.RefCursor, -1, ParameterDirection.Output, null)};
            DataTable dt = OracleDataAccess.ExecuteDataTable("GEOSIGA.PKG_DCI_ABRIGOS.SP_SEARCH", parametros);

            return dt;
        }

    }
}