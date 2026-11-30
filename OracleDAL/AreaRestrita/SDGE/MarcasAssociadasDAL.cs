using Oracle.ManagedDataAccess.Client;
using PortalSiga.Model.AreaRestrita.SDGE;
using System;
using System.Data;

namespace PortalSiga.OracleDAL.AreaRestrita.SDGE
{
    public class MarcasAssociadasDAL
    {
        public MarcasAssociadasInfo Selecionar(string pCodigo)
        {
            OracleParameter[] parametros = new OracleParameter[] {
            OracleDataAccess.CreateParameter("P_ID", OracleDbType.Int32, 20, ParameterDirection.Input, Convert.ToInt32(pCodigo))
            ,OracleDataAccess.CreateParameter("P_ABF_MARCAS_ASSOCIADAS", OracleDbType.RefCursor, -1, ParameterDirection.Output, null)};
            DataTable dt = OracleDataAccess.ExecuteDataTable("GEOSIGA.PKG_ABF_MARCAS_ASSOCIADAS.SP_SELECT", parametros);

            if (dt.Rows.Count > 0)
            {
                DataRow dr = dt.Rows[0];
                return new MarcasAssociadasInfo(dr["ID"].ToString()
                                              , dr["TPO_UNIDADE"].ToString()
                                              , dr["IND_SITUACAO"].ToString()
                                              , dr["NUM_CEP"].ToString()
                                              , dr["NUM_CNPJ_CPF"].ToString()
                                              , dr["COD_LOGRADOURO"].ToString()
                                              , dr["NOM_LOGRADOURO"].ToString()
                                              , dr["NUM_LOGRADOURO"].ToString()
                                              , dr["COD_BAIRRO"].ToString()
                                              , dr["NOM_MARCA"].ToString()
                                              , null
                                              , null
                                              , null);
            }
            else
            {
                return null;
            }
        }
        public void Incluir(MarcasAssociadasInfo Info)
        {
            OracleConnection conn = OracleDataAccess.GetOracleConnection();
            conn.Open();
            OracleTransaction trans = conn.BeginTransaction();

            try
            {
                OracleParameter[] parametros = new OracleParameter[] {
                 OracleDataAccess.CreateParameter("P_TPO_UNIDADE", OracleDbType.Varchar2,100, ParameterDirection.Input, Info.TpoUnidade)
                ,OracleDataAccess.CreateParameter("P_IND_SITUACAO", OracleDbType.Varchar2,10, ParameterDirection.Input, Info.IndSituacao)
                ,OracleDataAccess.CreateParameter("P_NUM_CEP", OracleDbType.Int32,10, ParameterDirection.Input, Convert.ToInt32(Info.NumCEP))
                ,OracleDataAccess.CreateParameter("P_NUM_CNPJ_CPF", OracleDbType.Varchar2,20, ParameterDirection.Input, Info.NumCNPJCPF)
                ,OracleDataAccess.CreateParameter("P_COD_LOGRADOURO", OracleDbType.Int32,20, ParameterDirection.Input, Convert.ToInt32(Info.CodLogradouro))
                ,OracleDataAccess.CreateParameter("P_NUM_LOGRADOURO", OracleDbType.Int32,20, ParameterDirection.Input, Convert.ToInt32(Info.NumLogradouro))
                ,OracleDataAccess.CreateParameter("P_COD_BAIRRO", OracleDbType.Int32,20, ParameterDirection.Input, Convert.ToInt32(Info.CodBairro))
                ,OracleDataAccess.CreateParameter("P_NOM_MARCA", OracleDbType.Varchar2,300, ParameterDirection.Input, Info.NomMarca)
                ,OracleDataAccess.CreateParameter("P_LATITUDE", OracleDbType.Varchar2,50, ParameterDirection.Input, Info.Latitude)
                ,OracleDataAccess.CreateParameter("P_LONGITUDE", OracleDbType.Varchar2,50, ParameterDirection.Input, Info.Longitude)
                ,OracleDataAccess.CreateParameter("P_TPO_GEOMETRIA", OracleDbType.Varchar2, 150, ParameterDirection.Input,Info.TpoGeometria)};
                OracleDataAccess.ExecuteNonQuery("GEOSIGA.PKG_ABF_MARCAS_ASSOCIADAS.SP_INSERT", parametros, conn, trans);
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
        public void Alterar(MarcasAssociadasInfo Info)
        {
            OracleConnection conn = OracleDataAccess.GetOracleConnection();
            conn.Open();
            OracleTransaction trans = conn.BeginTransaction();

            try
            {
                OracleParameter[] parametros = new OracleParameter[] {
                 OracleDataAccess.CreateParameter("P_ID",                    OracleDbType.Int32,150, ParameterDirection.Input, Convert.ToInt32(Info.Id))
                ,OracleDataAccess.CreateParameter("P_TPO_UNIDADE", OracleDbType.Varchar2,100, ParameterDirection.Input, Info.TpoUnidade)
                ,OracleDataAccess.CreateParameter("P_IND_SITUACAO", OracleDbType.Varchar2,10, ParameterDirection.Input, Info.IndSituacao)
                ,OracleDataAccess.CreateParameter("P_NUM_CEP", OracleDbType.Int32,10, ParameterDirection.Input, Convert.ToInt32(Info.NumCEP))
                ,OracleDataAccess.CreateParameter("P_NUM_CNPJ_CPF", OracleDbType.Varchar2,20, ParameterDirection.Input, Info.NumCNPJCPF)
                ,OracleDataAccess.CreateParameter("P_COD_LOGRADOURO", OracleDbType.Int32,20, ParameterDirection.Input, Convert.ToInt32(Info.CodLogradouro))
                ,OracleDataAccess.CreateParameter("P_NUM_LOGRADOURO", OracleDbType.Int32,20, ParameterDirection.Input, Convert.ToInt32(Info.NumLogradouro))
                ,OracleDataAccess.CreateParameter("P_COD_BAIRRO", OracleDbType.Int32,20, ParameterDirection.Input, Convert.ToInt32(Info.CodBairro))
                ,OracleDataAccess.CreateParameter("P_NOM_MARCA", OracleDbType.Varchar2,300, ParameterDirection.Input, Info.NomMarca)
                ,OracleDataAccess.CreateParameter("P_LATITUDE", OracleDbType.Varchar2,50, ParameterDirection.Input, Info.Latitude)
                ,OracleDataAccess.CreateParameter("P_LONGITUDE", OracleDbType.Varchar2,50, ParameterDirection.Input, Info.Longitude)
                ,OracleDataAccess.CreateParameter("P_TPO_GEOMETRIA", OracleDbType.Varchar2, 150, ParameterDirection.Input,Info.TpoGeometria)};
                OracleDataAccess.ExecuteNonQuery("GEOSIGA.PKG_ABF_MARCAS_ASSOCIADAS.SP_UPDATE", parametros, conn, trans);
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
            OracleDataAccess.CreateParameter("P_ABF_MARCAS_ASSOCIADAS", OracleDbType.RefCursor, -1, ParameterDirection.Output, null)};
            DataTable dt = OracleDataAccess.ExecuteDataTable("GEOSIGA.PKG_ABF_MARCAS_ASSOCIADAS.SP_LIST", parametros);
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
                OracleDataAccess.ExecuteNonQuery("GEOSIGA.PKG_ABF_MARCAS_ASSOCIADAS.SP_DELETE", parametros, conn, trans);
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