using Oracle.ManagedDataAccess.Client;
using PortalSiga.OracleDAL;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;

namespace PortalSiga.OracleDAL.AreaRestrita.Transito
{
    public class HorizontalRelatorioDAL
    {
        // Funções para manipular dados dos relatórios


        public DataTable SelectGeral(int pCodigo)
        {
            OracleParameter[] parametros = new OracleParameter[] {
             OracleDataAccess.CreateParameter("P_ID", OracleDbType.Int32, 50, ParameterDirection.Input, pCodigo)
            ,OracleDataAccess.CreateParameter("P_MUR_SINALIZ_HORIZONTAL", OracleDbType.RefCursor, -1, ParameterDirection.Output, null)};
            DataTable dt = OracleDataAccess.ExecuteDataTable("GEOSIGA.PKG_MUR_SINALIZ_HORIZ_REL.SP_SELECT", parametros);

            if (dt.Rows.Count > 0)
            {
                return dt;
            }
            else
            {
                return null;
            }
        }
        public DataTable Relatorio_Material(int pCodigo)
        {
            OracleParameter[] parametros = new OracleParameter[] {
             OracleDataAccess.CreateParameter("P_IND_OS", OracleDbType.Int32, 50, ParameterDirection.Input, pCodigo)
            ,OracleDataAccess.CreateParameter("P_MUR_SINALIZ_HORIZONTAL", OracleDbType.RefCursor, -1, ParameterDirection.Output, null)};
            DataTable dt = OracleDataAccess.ExecuteDataTable("GEOSIGA.PKG_MUR_SINALIZ_HORIZ_REL.SP_RELATORIO_MATERIAL", parametros);

            if (dt.Rows.Count > 0)
            {
                return dt;
            }
            else
            {
                return null;
            }
        }
        public DataTable Relatorio_Geral(string ptpoFiltro, string pfiltro1, string pfiltro2, string pTpoConteudo)
        {
            OracleParameter[] parametros = new OracleParameter[] {
            OracleDataAccess.CreateParameter("P_TPO_FILTRO", OracleDbType.Varchar2,100, ParameterDirection.Input, ptpoFiltro)
           ,OracleDataAccess.CreateParameter("P_FILTRO_1", OracleDbType.Varchar2,100, ParameterDirection.Input, pfiltro1)
           ,OracleDataAccess.CreateParameter("P_FILTRO_2", OracleDbType.Varchar2,100, ParameterDirection.Input, pfiltro2)
           ,OracleDataAccess.CreateParameter("P_TPO_CONTEUDO", OracleDbType.Varchar2,100, ParameterDirection.Input, pTpoConteudo)
           ,OracleDataAccess.CreateParameter("P_MUR_SINALIZ_HORIZONTAL", OracleDbType.RefCursor, -1, ParameterDirection.Output, null)};
            DataTable dt = OracleDataAccess.ExecuteDataTable("GEOSIGA.PKG_MUR_SINALIZ_HORIZ_REL.SP_RELATORIO_GERAL", parametros);
            return dt;

        }
    }
}