using Oracle.ManagedDataAccess.Client;
using PortalSiga.OracleDAL;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;

namespace PortalSiga.OracleDAL.AreaRestrita.Transito
{
    public class TransitoDAL
    {
        public DataTable SelecionarLog1()
        {
            // Declara a coleção de parametros da stored procedure 
            OracleParameter[] parametros = new OracleParameter[] {
            OracleDataAccess.CreateParameter("P_EAT_TRANSITO", OracleDbType.RefCursor,-1,ParameterDirection.Output ,null)};

            DataTable dtDocumento = OracleDataAccess.ExecuteDataTable("GEOSIGA.PKG_EAT_TRANSITO.SP_SELECIONA_LOG1", parametros);
            return dtDocumento;
        }
        public DataTable SelecionarLog1e2()
        {
            // Declara a coleção de parametros da stored procedure 
            OracleParameter[] parametros = new OracleParameter[] {
            OracleDataAccess.CreateParameter("P_EAT_TRANSITO", OracleDbType.RefCursor,-1,ParameterDirection.Output ,null)};

            DataTable dtDocumento = OracleDataAccess.ExecuteDataTable("GEOSIGA.PKG_EAT_TRANSITO.SP_SELECIONA_LOG1E2", parametros);
            return dtDocumento;
        }
        public DataTable SelecionarNaoMapLog1()
        {
            // Declara a coleção de parametros da stored procedure 
            OracleParameter[] parametros = new OracleParameter[] {
            OracleDataAccess.CreateParameter("P_EAT_TRANSITO", OracleDbType.RefCursor,-1,ParameterDirection.Output ,null)};

            DataTable dtDocumento = OracleDataAccess.ExecuteDataTable("GEOSIGA.PKG_EAT_TRANSITO.SELECIONA_NAO_MAP_LOG1", parametros);
            return dtDocumento;
        }
        public DataTable SelecionarNaoMapLog1e2()
        {
            // Declara a coleção de parametros da stored procedure 
            OracleParameter[] parametros = new OracleParameter[] {
            OracleDataAccess.CreateParameter("P_EAT_TRANSITO", OracleDbType.RefCursor,-1,ParameterDirection.Output ,null)};

            DataTable dtDocumento = OracleDataAccess.ExecuteDataTable("GEOSIGA.PKG_EAT_TRANSITO.SELECIONA_NAO_MAP_LOG1E2", parametros);
            return dtDocumento;
        }
        public DataTable ListarNaoMapeadoViaFixa()
        {
            // Declara a coleção de parametros da stored procedure 
            OracleParameter[] parametros = new OracleParameter[] {
            OracleDataAccess.CreateParameter("P_EAT_TRANSITO", OracleDbType.RefCursor,-1,ParameterDirection.Output ,null)};

            DataTable dtDocumento = OracleDataAccess.ExecuteDataTable("GEOSIGA.PKG_EAT_TRANSITO.SP_LISTAR_NAO_MAPEADO_VIA_FIXA", parametros);
            return dtDocumento;
        }
        public DataTable ListarNaoMapeadoVia()
        {
            // Declara a coleção de parametros da stored procedure 
            OracleParameter[] parametros = new OracleParameter[] {
            OracleDataAccess.CreateParameter("P_EAT_TRANSITO", OracleDbType.RefCursor,-1,ParameterDirection.Output ,null)};

            DataTable dtDocumento = OracleDataAccess.ExecuteDataTable("GEOSIGA.PKG_EAT_TRANSITO.SP_LISTAR_NAO_MAPEADO_VIA", parametros);
            return dtDocumento;
        }
        public DataTable ListarNaoMapeadoCruza()
        {
            // Declara a coleção de parametros da stored procedure 
            OracleParameter[] parametros = new OracleParameter[] {
            OracleDataAccess.CreateParameter("P_EAT_TRANSITO", OracleDbType.RefCursor,-1,ParameterDirection.Output ,null)};

            DataTable dtDocumento = OracleDataAccess.ExecuteDataTable("GEOSIGA.PKG_EAT_TRANSITO.SP_LISTAR_NAO_MAPEADO_CRUZA", parametros);
            return dtDocumento;
        }
        public DataTable ListarNaoMapeadoCruzaFixa()
        {
            // Declara a coleção de parametros da stored procedure 
            OracleParameter[] parametros = new OracleParameter[] {
            OracleDataAccess.CreateParameter("P_EAT_TRANSITO", OracleDbType.RefCursor,-1,ParameterDirection.Output ,null)};

            DataTable dtDocumento = OracleDataAccess.ExecuteDataTable("GEOSIGA.PKG_EAT_TRANSITO.SP_LISTAR_NAO_MAP_CRUZA_FIXA", parametros);
            return dtDocumento;
        }
        public DataTable ListarParaMapear()
        {
            // Declara a coleção de parametros da stored procedure 
            OracleParameter[] parametros = new OracleParameter[] {
            OracleDataAccess.CreateParameter("P_EAT_TRANSITO", OracleDbType.RefCursor,-1,ParameterDirection.Output ,null)};

            DataTable dtDocumento = OracleDataAccess.ExecuteDataTable("GEOSIGA.PKG_EAT_TRANSITO.SP_LISTAR_PARA_MAPEAR", parametros);
            return dtDocumento;
        }
        public DataTable ListarStatus()
        {
            // Declara a coleção de parametros da stored procedure 
            OracleParameter[] parametros = new OracleParameter[] {
            OracleDataAccess.CreateParameter("P_EAT_TRANSITO", OracleDbType.RefCursor,-1,ParameterDirection.Output ,null)};

            DataTable dtDocumento = OracleDataAccess.ExecuteDataTable("GEOSIGA.PKG_EAT_TRANSITO.SP_STATUS_MAPEAMENTO", parametros);
            //DataTable dtDocumento = OracleDataAccess.ExecuteDataTable("GEOSIGA.PKG_EAT_TRANSITO.SP_LISTAR_STATUS", parametros);
            return dtDocumento;
        }
        public DataTable DivergeNaoMapeado()
        {
            // Declara a coleção de parametros da stored procedure 
            OracleParameter[] parametros = new OracleParameter[] {
            OracleDataAccess.CreateParameter("P_EAT_TRANSITO", OracleDbType.RefCursor,-1,ParameterDirection.Output ,null)};

            DataTable dtDocumento = OracleDataAccess.ExecuteDataTable("GEOSIGA.PKG_EAT_TRANSITO.SP_NAO_MAPEADOS_LOGRADOURO", parametros);
            return dtDocumento;
        }
        public void MapearVitimaVeiculo()
        {
            // Declara a coleção de parametros da stored procedure 
            OracleParameter[] parametros = new OracleParameter[] { };

            OracleDataAccess.ExecuteNonQuery("GEOSIGA.PKG_EAT_TRANSITO.SP_INSERT_VITIMA_VEICULO", parametros);
        }
    }
}