using System;
using System.Data;
using Oracle.ManagedDataAccess.Client;
using PortalSiga.OracleDAL;
using PortalSiga.Model.AreaRestrita.Cursos;

namespace PortalSiga.OracleDAL.AreaRestrita.Cursos
{
    public class CursoDatasDAL
    {
        public CursoDatasInfo Selecionar(string pCodigo)
        {
            OracleParameter[] parametros = new OracleParameter[] {
            OracleDataAccess.CreateParameter("P_ID", OracleDbType.Int32, 10, ParameterDirection.Input, Convert.ToInt32(pCodigo))
            ,OracleDataAccess.CreateParameter("P_SIGA_CTL_CURSO_DATAS", OracleDbType.RefCursor, -1, ParameterDirection.Output, null)};
            DataTable dt = OracleDataAccess.ExecuteDataTable("GEOSIGA.PKG_SIGA_CTL_CURSO_DATAS.SP_SELECT", parametros);

            if (dt.Rows.Count > 0)
            {
                DataRow dr = dt.Rows[0];
                return new CursoDatasInfo(dr["ID"].ToString()
                                          , dr["ID_MODULO"].ToString()
                                          , dr["DTA_MODULO"].ToString()
                                          , dr["HRA_INICIAL"].ToString()
                                          , dr["HRA_FINAL"].ToString()
                                          , dr["NUM_CAPACIDADE"].ToString()
                                          , dr["DSC_FORMATO"].ToString());
            }
            else
            {
                return null;
            }
        }
        public void Incluir(CursoDatasInfo Info)
        {
            OracleConnection conn = OracleDataAccess.GetOracleConnection();
            conn.Open();
            OracleTransaction trans = conn.BeginTransaction();

            try
            {
                OracleParameter[] parametros = new OracleParameter[] {
                OracleDataAccess.CreateParameter("P_ID_MODULO", OracleDbType.Int32,50, ParameterDirection.Input, Convert.ToInt32(Info.IdModulo))
                ,OracleDataAccess.CreateParameter("P_DTA_MODULO", OracleDbType.Date, 10, ParameterDirection.Input, Convert.ToDateTime(Info.Data))
                ,OracleDataAccess.CreateParameter("P_HRA_INICIAL", OracleDbType.Varchar2,10, ParameterDirection.Input, Info.HoraInicial)
                ,OracleDataAccess.CreateParameter("P_HRA_FINAL", OracleDbType.Varchar2,10, ParameterDirection.Input, Info.HoraFinal)
                ,OracleDataAccess.CreateParameter("P_NUM_CAPACIDADE", OracleDbType.Int32,10, ParameterDirection.Input, Convert.ToInt32(Info.Capacidade))
                ,OracleDataAccess.CreateParameter("P_DSC_FORMATO", OracleDbType.Varchar2,50, ParameterDirection.Input, Info.Formato)};
                OracleDataAccess.ExecuteNonQuery("GEOSIGA.PKG_SIGA_CTL_CURSO_DATAS.SP_INSERT", parametros, conn, trans);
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
        public void Alterar(CursoDatasInfo Info)
        {
            OracleConnection conn = OracleDataAccess.GetOracleConnection();
            conn.Open();
            OracleTransaction trans = conn.BeginTransaction();

            try
            {
                OracleParameter[] parametros = new OracleParameter[] {
                OracleDataAccess.CreateParameter("P_ID", OracleDbType.Int32,50, ParameterDirection.Input, Convert.ToInt32(Info. Id))
                ,OracleDataAccess.CreateParameter("P_ID_MODULO", OracleDbType.Int32,50, ParameterDirection.Input, Convert.ToInt32(Info.IdModulo))
                ,OracleDataAccess.CreateParameter("P_DTA_MODULO", OracleDbType.Date, 10, ParameterDirection.Input, Convert.ToDateTime(Info.Data))
                ,OracleDataAccess.CreateParameter("P_HRA_INICIAL", OracleDbType.Varchar2,1000, ParameterDirection.Input, Info.HoraInicial)
                ,OracleDataAccess.CreateParameter("P_HRA_FINAL", OracleDbType.Varchar2,1000, ParameterDirection.Input, Info.HoraFinal)
                ,OracleDataAccess.CreateParameter("P_NUM_CAPACIDADE", OracleDbType.Int32,1000, ParameterDirection.Input, Convert.ToInt32(Info.Capacidade))
                ,OracleDataAccess.CreateParameter("P_DSC_FORMATO", OracleDbType.Varchar2,1000, ParameterDirection.Input, Info.Formato)};
                OracleDataAccess.ExecuteNonQuery("GEOSIGA.PKG_SIGA_CTL_CURSO_DATAS.SP_UPDATE", parametros, conn, trans);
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
        public void Excluir(string pCodigo)
        {
            OracleParameter[] parametros = new OracleParameter[] {
            OracleDataAccess.CreateParameter("P_ID", OracleDbType.Int32, 10, ParameterDirection.Input, Convert.ToInt32(pCodigo))};
            OracleDataAccess.ExecuteNonQuery("GEOSIGA.PKG_SIGA_CTL_CURSO_DATAS.SP_DELETE", parametros);
        }
        public DataTable Listar()
        {
            OracleParameter[] parametros = new OracleParameter[] {
            OracleDataAccess.CreateParameter("P_SIGA_CTL_CURSO_DATAS", OracleDbType.RefCursor, -1, ParameterDirection.Output, null)};
            DataTable dt = OracleDataAccess.ExecuteDataTable("GEOSIGA.PKG_SIGA_CTL_CURSO_DATAS.SP_LIST", parametros);
            return dt;
        }
        public DataTable ListarPorModulo(string pCodigo)
        {
            OracleParameter[] parametros = new OracleParameter[] {
            OracleDataAccess.CreateParameter("P_ID_MODULO", OracleDbType.Int32, 10, ParameterDirection.Input, Convert.ToInt32(pCodigo))
            ,OracleDataAccess.CreateParameter("P_SIGA_CTL_CURSO_DATAS", OracleDbType.RefCursor, -1, ParameterDirection.Output, null)};
            DataTable dt = OracleDataAccess.ExecuteDataTable("GEOSIGA.PKG_SIGA_CTL_CURSO_DATAS.SP_LISTMODULO", parametros);
            return dt;
        }
        public string SelecionaIdPorData(string pIdCurso, string pData)
        {
            OracleParameter[] parametros = new OracleParameter[] {
            OracleDataAccess.CreateParameter("P_ID_CURSO", OracleDbType.Int32, 10, ParameterDirection.Input, Convert.ToInt32(pIdCurso))
            ,OracleDataAccess.CreateParameter("P_DTA_MODULO", OracleDbType.Date, 10, ParameterDirection.Input, Convert.ToDateTime(pData))
            ,OracleDataAccess.CreateParameter("P_SIGA_CTL_CURSO_DATAS", OracleDbType.RefCursor, -1, ParameterDirection.Output, null)};
            DataTable dt = OracleDataAccess.ExecuteDataTable("GEOSIGA.PKG_SIGA_CTL_CURSO_DATAS.SP_SELECT_ID_DATA", parametros);
            if (dt.Rows.Count > 0)
                return dt.Rows[0]["ID"].ToString();
            else
                return "";
        }

        public void ExcluirPorModulo(string pIdModulo)
        {
            OracleParameter[] parametros = new OracleParameter[] {
                  OracleDataAccess.CreateParameter("P_ID_MODULO", OracleDbType.Int32, 10, ParameterDirection.Input, Convert.ToInt32(pIdModulo))
            };

            OracleDataAccess.ExecuteNonQuery("GEOSIGA.PKG_SIGA_CTL_CURSO_DATAS.SP_DELETE_MODULO", parametros);
        }
    }
}