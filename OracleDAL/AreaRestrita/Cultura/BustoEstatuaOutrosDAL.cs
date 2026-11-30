using PortalSiga.Model.AreaRestrita.Cultura;
using Oracle.ManagedDataAccess.Client;
using PortalSiga.OracleDAL;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;

namespace PortalSiga.OracleDAL.AreaRestrita.Cultura
{
    public class BustoEstatuaOutrosDAL
    {
        public BustoEstatuaOutrosInfo Selecionar(string pCodigo)
        {
            OracleParameter[] parametros = new OracleParameter[] {
            OracleDataAccess.CreateParameter("P_ID", OracleDbType.Int32,100, ParameterDirection.Input, Convert.ToInt32(pCodigo))
            ,OracleDataAccess.CreateParameter("P_CUL_BUSTO_ESTATUA_OUTRO", OracleDbType.RefCursor, -1, ParameterDirection.Output, null)};
            DataTable dtInfo = OracleDataAccess.ExecuteDataTable("GEOSIGA.PKG_CUL_BUSTO_ESTATUA_OUTRO.SP_SELECT", parametros);

            if (dtInfo.Rows.Count > 0)
            {
                DataRow drInfo = dtInfo.Rows[0];
                return new BustoEstatuaOutrosInfo(drInfo["ID"].ToString()
                                        , drInfo["DSC_DENOMINACAO"].ToString()
                                        , drInfo["DSC_LOGRADOURO"].ToString()
                                        , drInfo["NUM_LOGRADOURO"].ToString()
                                        , drInfo["COD_BAIRRO"].ToString()
                                        , drInfo["DSC_INFORMACAO"].ToString()
                                        , drInfo["DSC_TIPO"].ToString()
                                        , drInfo["DSC_AUTOR"].ToString()
                                        , drInfo["DSC_ACESSO"].ToString()
                                        , drInfo["COD_SETOR"].ToString()
                                        , drInfo["COD_QUADRA"].ToString()
                                        , drInfo["COD_LOTE"].ToString()
                                        , drInfo["DSC_LINK"].ToString()
                                        , drInfo["DSC_LATITUDE"].ToString()
                                        , drInfo["DSC_LONGITUDE"].ToString()
                                        , null
                                         );
            }
            else
            {
                return null;
            }
        }
        public void Incluir(BustoEstatuaOutrosInfo Info)
        {
            OracleConnection conn = OracleDataAccess.GetOracleConnection();
            conn.Open();
            OracleTransaction trans = conn.BeginTransaction();

            try
            {
                OracleParameter[] parametros = new OracleParameter[] {
                OracleDataAccess.CreateParameter("DSC_DENOMINACAO", OracleDbType.Varchar2,254, ParameterDirection.Input, Info.DscDenominacao)
                ,OracleDataAccess.CreateParameter("DSC_INFORMACAO", OracleDbType.Varchar2,254, ParameterDirection.Input, Info.DscInformacao)
                ,OracleDataAccess.CreateParameter("DSC_TIPO", OracleDbType.Varchar2,254, ParameterDirection.Input, Info.DscTipo)
                ,OracleDataAccess.CreateParameter("DSC_AUTOR", OracleDbType.Varchar2,254, ParameterDirection.Input, Info.DscAutor)
                ,OracleDataAccess.CreateParameter("DSC_ACESSO", OracleDbType.Varchar2,254, ParameterDirection.Input, Info.DscAcesso)
                ,OracleDataAccess.CreateParameter("DSC_LOGRADOURO", OracleDbType.Varchar2,254, ParameterDirection.Input, Info.DscLogradouro)
                ,OracleDataAccess.CreateParameter("DSC_LINK", OracleDbType.Varchar2,254, ParameterDirection.Input, Info.DscLink)
                ,OracleDataAccess.CreateParameter("COD_SETOR", OracleDbType.Int32,20, ParameterDirection.Input, Convert.ToInt32(Info.CodSetor))
                ,OracleDataAccess.CreateParameter("COD_QUADRA", OracleDbType.Int32,20, ParameterDirection.Input, Convert.ToInt32(Info.CodQuadra))
                ,OracleDataAccess.CreateParameter("COD_LOTE", OracleDbType.Int32,20, ParameterDirection.Input, Convert.ToInt32(Info.CodLote))
                ,OracleDataAccess.CreateParameter("NUM_LOGRADOURO", OracleDbType.Int32,20, ParameterDirection.Input, Convert.ToInt32(Info.NumLogradouro))
                ,OracleDataAccess.CreateParameter("COD_BAIRRO", OracleDbType.Varchar2,254, ParameterDirection.Input, Info.CodBairro)
                ,OracleDataAccess.CreateParameter("DSC_LATITUDE", OracleDbType.Varchar2,50, ParameterDirection.Input, Info.DscLatitude)
                ,OracleDataAccess.CreateParameter("DSC_LONGITUDE", OracleDbType.Varchar2,50, ParameterDirection.Input, Info.DscLongitude)
                ,OracleDataAccess.CreateParameter("P_TPO_GEOMETRIA", OracleDbType.Varchar2, 150, ParameterDirection.Input, Info.TpoGeometria)};
                OracleDataAccess.ExecuteNonQuery("GEOSIGA.PKG_CUL_BUSTO_ESTATUA_OUTRO.SP_INSERT", parametros, conn, trans);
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
        public void Alterar(BustoEstatuaOutrosInfo Info)
        {
            OracleConnection conn = OracleDataAccess.GetOracleConnection();
            conn.Open();
            OracleTransaction trans = conn.BeginTransaction();

            try
            {
                OracleParameter[] parametros = new OracleParameter[] {
                OracleDataAccess.CreateParameter("P_ID", OracleDbType.Int32,50, ParameterDirection.Input, Convert.ToInt32(Info.ID))
                ,OracleDataAccess.CreateParameter("DSC_DENOMINACAO", OracleDbType.Varchar2,254, ParameterDirection.Input, Info.DscDenominacao)
                ,OracleDataAccess.CreateParameter("DSC_INFORMACAO", OracleDbType.Varchar2,254, ParameterDirection.Input, Info.DscInformacao)
                ,OracleDataAccess.CreateParameter("DSC_TIPO", OracleDbType.Varchar2,254, ParameterDirection.Input, Info.DscTipo)
                ,OracleDataAccess.CreateParameter("DSC_AUTOR", OracleDbType.Varchar2,254, ParameterDirection.Input, Info.DscAutor)
                ,OracleDataAccess.CreateParameter("DSC_ACESSO", OracleDbType.Varchar2,254, ParameterDirection.Input, Info.DscAcesso)
                ,OracleDataAccess.CreateParameter("DSC_LOGRADOURO", OracleDbType.Varchar2,254, ParameterDirection.Input, Info.DscLogradouro)
                ,OracleDataAccess.CreateParameter("DSC_LINK", OracleDbType.Varchar2,254, ParameterDirection.Input, Info.DscLink)
                ,OracleDataAccess.CreateParameter("COD_SETOR", OracleDbType.Int32,20, ParameterDirection.Input, Convert.ToInt32(Info.CodSetor))
                ,OracleDataAccess.CreateParameter("COD_QUADRA", OracleDbType.Int32,20, ParameterDirection.Input, Convert.ToInt32(Info.CodQuadra))
                ,OracleDataAccess.CreateParameter("COD_LOTE", OracleDbType.Int32,20, ParameterDirection.Input, Convert.ToInt32(Info.CodLote))
                ,OracleDataAccess.CreateParameter("NUM_LOGRADOURO", OracleDbType.Int32,20, ParameterDirection.Input, Convert.ToInt32(Info.NumLogradouro))
                ,OracleDataAccess.CreateParameter("COD_BAIRRO", OracleDbType.Varchar2,254, ParameterDirection.Input, Info.CodBairro)
                ,OracleDataAccess.CreateParameter("DSC_LATITUDE", OracleDbType.Varchar2,50, ParameterDirection.Input, Info.DscLatitude)
                ,OracleDataAccess.CreateParameter("DSC_LONGITUDE", OracleDbType.Varchar2,50, ParameterDirection.Input, Info.DscLongitude)
                ,OracleDataAccess.CreateParameter("P_TPO_GEOMETRIA", OracleDbType.Varchar2, 150, ParameterDirection.Input, Info.TpoGeometria)};
                OracleDataAccess.ExecuteNonQuery("GEOSIGA.PKG_CUL_BUSTO_ESTATUA_OUTRO.SP_UPDATE", parametros, conn, trans);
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
            ,OracleDataAccess.CreateParameter("P_CUL_BUSTO_ESTATUA_OUTRO", OracleDbType.RefCursor, -1, ParameterDirection.Output, null)};
            DataTable dt = OracleDataAccess.ExecuteDataTable("GEOSIGA.PKG_CUL_BUSTO_ESTATUA_OUTRO.SP_SEARCH", parametros);

            return dt;
        }
        public DataTable Listar()
        {
            OracleParameter[] parametros = new OracleParameter[] {
            OracleDataAccess.CreateParameter("P_CUL_BUSTO_ESTATUA_OUTRO", OracleDbType.RefCursor, -1, ParameterDirection.Output, null)};
            DataTable dt = OracleDataAccess.ExecuteDataTable("GEOSIGA.PKG_CUL_BUSTO_ESTATUA_OUTRO.SP_LIST", parametros);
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
                OracleDataAccess.ExecuteNonQuery("GEOSIGA.PKG_CUL_BUSTO_ESTATUA_OUTRO.SP_DELETE", parametros, conn, trans);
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