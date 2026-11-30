using Oracle.ManagedDataAccess.Client;
using System;
using PortalSiga.OracleDAL;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using PortalSiga.Model.AreaRestrita.SDGE;

namespace PortalSiga.OracleDAL.AreaRestrita.SDGE
{
    public class AntenaDAL
    {
        public AntenaInfo Selecionar(string pCodigo)
        {
            OracleParameter[] parametros = new OracleParameter[]
            {
                OracleDataAccess.CreateParameter("P_ID", OracleDbType.Int32, 20, ParameterDirection.Input, Convert.ToInt32(pCodigo))
                ,OracleDataAccess.CreateParameter("P_DGE_ESTACAO_ANTENA", OracleDbType.RefCursor, -1, ParameterDirection.Output, null)};
            DataTable dt = OracleDataAccess.ExecuteDataTable("GEOSIGA.PKG_DGE_ESTACAO_ANTENA.SP_SELECT", parametros);

            if (dt.Rows.Count > 0)
            {
                DataRow dr = dt.Rows[0];
                return new AntenaInfo(dr["ID"].ToString()
                                    , dr["ID_ENTIDADE_ANTENA"].ToString()
                                    , dr["NOM_ANTENA"].ToString()
                                    , dr["NOM_BAIRRO"].ToString()
                                    , dr["DSC_LOGRADOURO"].ToString()
                                    , null
                                    , dr["DTA_CADASTRO"].ToString()
                                    , dr["DTA_PRIM_LICENCA"].ToString()
                                    , dr["DTA_ULT_LICENCA"].ToString()
                                    , dr["DSC_ESTACAO"].ToString()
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
        public void Incluir(AntenaInfo Info)
        {
            OracleConnection conn = OracleDataAccess.GetOracleConnection();
            conn.Open();
            OracleTransaction trans = conn.BeginTransaction();

            try
            {
                OracleParameter[] parametros = new OracleParameter[]
                {
                    OracleDataAccess.CreateParameter("P_ID_ENTIDADE_ANTENA", OracleDbType.Int32, 20, ParameterDirection.Input, Convert.ToInt32(Info.IdEntidadeAntena))
                    ,OracleDataAccess.CreateParameter("P_NOM_ANTENA", OracleDbType.Varchar2, 120, ParameterDirection.Input, Info.NomAntena)
                    ,OracleDataAccess.CreateParameter("P_NOM_BAIRRO", OracleDbType.Varchar2, 50, ParameterDirection.Input, Info.NomBairro)
                    ,OracleDataAccess.CreateParameter("P_DSC_LOGRADOURO", OracleDbType.Varchar2, 120, ParameterDirection.Input, Info.DscLogradouro)
                    ,OracleDataAccess.CreateParameter("P_DTA_CADASTRO", OracleDbType.Date, 20, ParameterDirection.Input, Convert.ToDateTime(Info.DtaCadastro))
                    ,OracleDataAccess.CreateParameter("P_DTA_PRIM_LICENCA", OracleDbType.Date, 20, ParameterDirection.Input, Convert.ToDateTime(Info.DtaPrimLicenca))
                    ,OracleDataAccess.CreateParameter("P_DTA_ULT_LICENCA", OracleDbType.Date, 20, ParameterDirection.Input, Convert.ToDateTime(Info.DtaUltLicenca))
                    ,OracleDataAccess.CreateParameter("P_DSC_ESTACAO", OracleDbType.Varchar2, 30, ParameterDirection.Input, Info.DscEstacao)
                    ,OracleDataAccess.CreateParameter("P_COD_LOGRADOURO", OracleDbType.Int32, 20, ParameterDirection.Input, Convert.ToInt32(Info.CodLogradouro))
                    ,OracleDataAccess.CreateParameter("P_NUM_LOGRADOURO", OracleDbType.Varchar2, 25, ParameterDirection.Input, Info.NumLogradouro)
                    ,OracleDataAccess.CreateParameter("P_DSC_LATITUDE", OracleDbType.Varchar2, 50, ParameterDirection.Input, Info.DscLatitude)
                    ,OracleDataAccess.CreateParameter("P_DSC_LONGITUDE", OracleDbType.Varchar2, 50, ParameterDirection.Input, Info.DscLongitude)
                    ,OracleDataAccess.CreateParameter("P_TPO_GEOMETRIA", OracleDbType.Varchar2, 50, ParameterDirection.Input, Info.TpoGeometria)};
                OracleDataAccess.ExecuteNonQuery("GEOSIGA.PKG_DGE_ESTACAO_ANTENA.SP_INSERT", parametros, conn, trans);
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
        public void Alterar(AntenaInfo Info)
        {
            OracleConnection conn = OracleDataAccess.GetOracleConnection();
            conn.Open();
            OracleTransaction trans = conn.BeginTransaction();

            try
            {
                OracleParameter[] parametros = new OracleParameter[]
                {
                    OracleDataAccess.CreateParameter("P_ID", OracleDbType.Int32, 20, ParameterDirection.Input, Convert.ToInt32(Info.Id))
                    ,OracleDataAccess.CreateParameter("P_ID_ENTIDADE_ANTENA", OracleDbType.Int32, 20, ParameterDirection.Input, Convert.ToInt32(Info.IdEntidadeAntena))
                    ,OracleDataAccess.CreateParameter("P_NOM_ANTENA", OracleDbType.Varchar2, 120, ParameterDirection.Input, Info.NomAntena)
                    ,OracleDataAccess.CreateParameter("P_NOM_BAIRRO", OracleDbType.Varchar2, 50, ParameterDirection.Input, Info.NomBairro)
                    ,OracleDataAccess.CreateParameter("P_DSC_LOGRADOURO", OracleDbType.Varchar2, 120, ParameterDirection.Input, Info.DscLogradouro)
                    ,OracleDataAccess.CreateParameter("P_DTA_CADASTRO", OracleDbType.Date, 20, ParameterDirection.Input, Convert.ToDateTime(Info.DtaCadastro))
                    ,OracleDataAccess.CreateParameter("P_DTA_PRIM_LICENCA", OracleDbType.Date, 20, ParameterDirection.Input, Convert.ToDateTime(Info.DtaPrimLicenca))
                    ,OracleDataAccess.CreateParameter("P_DTA_ULT_LICENCA", OracleDbType.Date, 20, ParameterDirection.Input, Convert.ToDateTime(Info.DtaUltLicenca))
                    ,OracleDataAccess.CreateParameter("P_DSC_ESTACAO", OracleDbType.Varchar2, 30, ParameterDirection.Input, Info.DscEstacao)
                    ,OracleDataAccess.CreateParameter("P_COD_LOGRADOURO", OracleDbType.Int32, 20, ParameterDirection.Input, Convert.ToInt32(Info.CodLogradouro))
                    ,OracleDataAccess.CreateParameter("P_NUM_LOGRADOURO", OracleDbType.Varchar2, 25, ParameterDirection.Input, Info.NumLogradouro)
                    ,OracleDataAccess.CreateParameter("P_DSC_LATITUDE", OracleDbType.Varchar2, 50, ParameterDirection.Input, Info.DscLatitude)
                    ,OracleDataAccess.CreateParameter("P_DSC_LONGITUDE", OracleDbType.Varchar2, 50, ParameterDirection.Input, Info.DscLongitude)
                    ,OracleDataAccess.CreateParameter("P_TPO_GEOMETRIA", OracleDbType.Varchar2, 50, ParameterDirection.Input, Info.TpoGeometria)};
            OracleDataAccess.ExecuteNonQuery("GEOSIGA.PKG_DGE_ESTACAO_ANTENA.SP_UPDATE", parametros, conn, trans);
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
            OracleDataAccess.CreateParameter("P_DGE_ESTACAO_ANTENA", OracleDbType.RefCursor, -1, ParameterDirection.Output, null)};
            DataTable dt = OracleDataAccess.ExecuteDataTable("GEOSIGA.PKG_DGE_ESTACAO_ANTENA.SP_LIST", parametros);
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
                OracleDataAccess.ExecuteNonQuery("GEOSIGA.PKG_DGE_ESTACAO_ANTENA.SP_DELETE", parametros, conn, trans);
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
        public DataTable ComboEntidades()
        {
            OracleParameter[] parametros = new OracleParameter[] {
            OracleDataAccess.CreateParameter("P_DGE_ESTACAO_ANTENA", OracleDbType.RefCursor,-1,ParameterDirection.Output ,null)};
            return OracleDataAccess.ExecuteDataTable("GEOSIGA.PKG_DGE_ESTACAO_ANTENA.SP_PESQUISA_ENTIDADE", parametros);
        }
    }

}
