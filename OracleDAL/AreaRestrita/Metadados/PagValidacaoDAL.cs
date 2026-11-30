using System;
using System.Data;
using Oracle.ManagedDataAccess.Client;
using PortalSiga.OracleDAL;

namespace PortalSiga.OracleDAL.AreaRestrita.Metadados
{
    public class PagValidacaoDAL
    {
        public DataTable ListaPagValidaUsuario(string pUsuario)
        {
            OracleParameter[] parametros = new OracleParameter[] {
            OracleDataAccess.CreateParameter("P_DSC_EMAIL", OracleDbType.Varchar2, 500, ParameterDirection.Input, pUsuario)
            ,OracleDataAccess.CreateParameter("P_CTL_METADADO", OracleDbType.RefCursor, -1, ParameterDirection.Output, null)};
            DataTable dt = OracleDataAccess.ExecuteDataTable("GEOSIGA.PKG_SCA_USUARIO_PAGVALIDA.SP_LIST_PAGVALIDA_USR", parametros);
            return dt;
        }
        public DataTable Existe(string pUsuario, string pCamada)
        {
            OracleParameter[] parametros = new OracleParameter[] {
            OracleDataAccess.CreateParameter("P_DSC_EMAIL",  OracleDbType.Varchar2,500, ParameterDirection.Input, pUsuario)
            ,OracleDataAccess.CreateParameter("P_ID_CAMADA", OracleDbType.Int32, 50, ParameterDirection.Input, Convert.ToInt32(pCamada))
            ,OracleDataAccess.CreateParameter("P_SCA_USUARIO_META", OracleDbType.RefCursor, -1, ParameterDirection.Output, null)};
            DataTable dt = OracleDataAccess.ExecuteDataTable("GEOSIGA.PKG_SCA_USUARIO_PAGVALIDA.SP_SELECT", parametros);
            return dt;
        }
        public DataTable Listar(string pUsuario)
        {
            OracleParameter[] parametros = new OracleParameter[] {
            OracleDataAccess.CreateParameter("P_DSC_EMAIL",  OracleDbType.Varchar2,500, ParameterDirection.Input, pUsuario)
            ,OracleDataAccess.CreateParameter("P_CTL_METADADO", OracleDbType.RefCursor, -1, ParameterDirection.Output, null)};
            DataTable dt = OracleDataAccess.ExecuteDataTable("GEOSIGA.PKG_SCA_USUARIO_PAGVALIDA.SP_LIST", parametros);
            return dt;
        }
        public void Incluir(string pUsuario, string pCamada)
        {
            OracleParameter[] parametros = new OracleParameter[] {
            OracleDataAccess.CreateParameter("P_DSC_EMAIL",  OracleDbType.Varchar2,500, ParameterDirection.Input, pUsuario)
            ,OracleDataAccess.CreateParameter("P_ID_CAMADA", OracleDbType.Int32, 50, ParameterDirection.Input, Convert.ToInt32(pCamada))};
            OracleDataAccess.ExecuteNonQuery("GEOSIGA.PKG_SCA_USUARIO_PAGVALIDA.SP_INSERT", parametros);
        }
        public void Remover(string pUsuario, string pCamada)
        {
            OracleParameter[] parametros = new OracleParameter[] {
            OracleDataAccess.CreateParameter("P_DSC_EMAIL",  OracleDbType.Varchar2,500, ParameterDirection.Input, pUsuario)
            ,OracleDataAccess.CreateParameter("P_ID_CAMADA", OracleDbType.Int32, 50, ParameterDirection.Input, Convert.ToInt32(pCamada))};
            OracleDataAccess.ExecuteNonQuery("GEOSIGA.PKG_SCA_USUARIO_PAGVALIDA.SP_DELETE", parametros);
        }
        public DataTable ListarUsuarioCamada(string pCamada, string pTema)
        {
            OracleParameter[] parametros = new OracleParameter[] {
            OracleDataAccess.CreateParameter("P_ID_CAMADA", OracleDbType.Int32, 50, ParameterDirection.Input, Convert.ToInt32(pCamada))
            ,OracleDataAccess.CreateParameter("P_ID_TEMA",  OracleDbType.Varchar2,500, ParameterDirection.Input, pTema)
            ,OracleDataAccess.CreateParameter("P_SCA_USUARIO_META", OracleDbType.RefCursor, -1, ParameterDirection.Output, null)};
            DataTable dt = OracleDataAccess.ExecuteDataTable("GEOSIGA.PKG_SCA_USUARIO_PAGVALIDA.SP_LIST_USR_CAMADA", parametros);
            return dt;
        }
    }
}