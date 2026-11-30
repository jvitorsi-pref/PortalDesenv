using System;
using System.Data;
using Oracle.ManagedDataAccess.Client;
using PortalSiga.OracleDAL;
using PortalSiga.Model.AreaRestrita.Metadados;

namespace PortalSiga.OracleDAL.AreaRestrita.Metadados
{
    public class CamadasDAL
    {
        public CamadasInfo Selecionar(string pCodigo)
        {
            OracleParameter[] parametros = new OracleParameter[] {
            OracleDataAccess.CreateParameter("P_ID", OracleDbType.Int32, 10, ParameterDirection.Input, Convert.ToInt32(pCodigo))
            ,OracleDataAccess.CreateParameter("P_CTL_CAMADA", OracleDbType.RefCursor, -1, ParameterDirection.Output, null)};
            DataTable dt = OracleDataAccess.ExecuteDataTable("GEOSIGA.PKG_CTL_CAMADA.SP_SELECT", parametros);

            if (dt.Rows.Count > 0)
            {
                DataRow dr = dt.Rows[0];
                return new CamadasInfo(dr["ID"].ToString()
                                     , dr["NOME"].ToString()
                                     , dr["ID_TEMA"].ToString()
                                     , dr["ATIVA"].ToString());
            }
            else
            {
                return null;
            }
        }
        public DataTable SelecionarNome(string pNome)
        {
            OracleParameter[] parametros = new OracleParameter[] {
            OracleDataAccess.CreateParameter("P_NOME", OracleDbType.Varchar2, 1000, ParameterDirection.Input, pNome)
            ,OracleDataAccess.CreateParameter("P_CTL_CAMADA", OracleDbType.RefCursor, -1, ParameterDirection.Output, null)};
            DataTable dt = OracleDataAccess.ExecuteDataTable("GEOSIGA.PKG_CTL_CAMADA.SP_SELECT_NOME", parametros);
            return dt;
        }
        public void Incluir(CamadasInfo Info)
        {
            OracleConnection conn = OracleDataAccess.GetOracleConnection();
            conn.Open();
            OracleTransaction trans = conn.BeginTransaction();

            try
            {
                OracleParameter[] parametros = new OracleParameter[] {
                OracleDataAccess.CreateParameter("P_NOME", OracleDbType.Varchar2,150, ParameterDirection.Input, Info.Nome)
                ,OracleDataAccess.CreateParameter("P_ID_TEMA", OracleDbType.Varchar2,10, ParameterDirection.Input, Info.Tema)
                ,OracleDataAccess.CreateParameter("P_ATIVO", OracleDbType.Varchar2,10, ParameterDirection.Input, Info.Ativo)};
                OracleDataAccess.ExecuteNonQuery("GEOSIGA.PKG_CTL_CAMADA.SP_INSERT", parametros, conn, trans);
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
        public void Alterar(CamadasInfo Info)
        {
            OracleConnection conn = OracleDataAccess.GetOracleConnection();
            conn.Open();
            OracleTransaction trans = conn.BeginTransaction();

            try
            {
                OracleParameter[] parametros = new OracleParameter[] {
                OracleDataAccess.CreateParameter("P_ID", OracleDbType.Int32,50, ParameterDirection.Input, Convert.ToInt32(Info.Codigo))
                ,OracleDataAccess.CreateParameter("P_ATIVO", OracleDbType.Varchar2,10, ParameterDirection.Input, Info.Ativo)};
                OracleDataAccess.ExecuteNonQuery("GEOSIGA.PKG_CTL_CAMADA.SP_UPDATE", parametros, conn, trans);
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
        public void AlterarTema(string pCodigo, string pCodTema)
        {
            OracleConnection conn = OracleDataAccess.GetOracleConnection();
            conn.Open();
            OracleTransaction trans = conn.BeginTransaction();

            try
            {
                OracleParameter[] parametros = new OracleParameter[] {
                OracleDataAccess.CreateParameter("P_ID", OracleDbType.Int32,50, ParameterDirection.Input, Convert.ToInt32(pCodigo))
                ,OracleDataAccess.CreateParameter("P_ID_TEMA", OracleDbType.Int32,50, ParameterDirection.Input, Convert.ToInt32(pCodTema))};
                OracleDataAccess.ExecuteNonQuery("GEOSIGA.PKG_CTL_CAMADA.SP_UPDATE_TEMA", parametros, conn, trans);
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
            OracleDataAccess.ExecuteNonQuery("GEOSIGA.PKG_CTL_CAMADA.SP_DELETE", parametros);
        }
        public DataTable Listar()
        {
            OracleParameter[] parametros = new OracleParameter[] {
            OracleDataAccess.CreateParameter("P_CTL_CAMADA", OracleDbType.RefCursor, -1, ParameterDirection.Output, null)};
            DataTable dt = OracleDataAccess.ExecuteDataTable("GEOSIGA.PKG_CTL_CAMADA.SP_LIST", parametros);
            return dt;
        }
        public DataTable Pesquisar(string pNome)
        {
            OracleParameter[] parametros = new OracleParameter[] {
            OracleDataAccess.CreateParameter("P_NOME", OracleDbType.Varchar2, 150, ParameterDirection.Input, pNome)
            ,OracleDataAccess.CreateParameter("P_CTL_CAMADA", OracleDbType.RefCursor, -1, ParameterDirection.Output, null)};
            DataTable dt = OracleDataAccess.ExecuteDataTable("GEOSIGA.PKG_CTL_CAMADA.SP_SEARCH", parametros);
            return dt;
        }
        public DataTable ListarTema(string pCodigo)
        {
            OracleParameter[] parametros = new OracleParameter[] {
            OracleDataAccess.CreateParameter("P_ID_TEMA", OracleDbType.Varchar2, 10, ParameterDirection.Input, pCodigo)
            ,OracleDataAccess.CreateParameter("P_CTL_CAMADA", OracleDbType.RefCursor, -1, ParameterDirection.Output, null)};
            DataTable dt = OracleDataAccess.ExecuteDataTable("GEOSIGA.PKG_CTL_CAMADA.SP_LIST_TEMA", parametros);
            return dt;
        }
        public DataTable ComboCamada()
        {
            OracleParameter[] parametros = new OracleParameter[] {
            OracleDataAccess.CreateParameter("P_CTL_CAMADA", OracleDbType.RefCursor, -1, ParameterDirection.Output, null)};
            DataTable dt = OracleDataAccess.ExecuteDataTable("GEOSIGA.PKG_CTL_CAMADA.SP_COMBO_CAMADA", parametros);
            return dt;
        }
        public DataTable ListarCamadas(string pCodigo)
        {
            OracleParameter[] parametros = new OracleParameter[] {
            OracleDataAccess.CreateParameter("P_ID_TEMA", OracleDbType.Varchar2, 10, ParameterDirection.Input, pCodigo)
            ,OracleDataAccess.CreateParameter("P_CTL_CAMADA", OracleDbType.RefCursor, -1, ParameterDirection.Output, null)};
            DataTable dt = OracleDataAccess.ExecuteDataTable("GEOSIGA.PKG_CTL_CAMADA.SP_LIST_CAMADAS", parametros);
            return dt;
        }
        public DataTable ListarCamadasTema(string pCodigo)
        {
            OracleParameter[] parametros = new OracleParameter[] {
            OracleDataAccess.CreateParameter("P_ID_TEMA", OracleDbType.Varchar2, 10, ParameterDirection.Input, pCodigo)
            ,OracleDataAccess.CreateParameter("P_CTL_CAMADA", OracleDbType.RefCursor, -1, ParameterDirection.Output, null)};
            DataTable dt = OracleDataAccess.ExecuteDataTable("GEOSIGA.PKG_CTL_CAMADA.SP_COMBO_CAMADA_TEMA", parametros);
            return dt;
        }
        public DataTable ExisteTemaCamada(string pTema, string pCamada)
        {
            OracleParameter[] parametros = new OracleParameter[] {
            OracleDataAccess.CreateParameter("P_ID_CAMADA", OracleDbType.Varchar2, 10, ParameterDirection.Input, pCamada)
            ,OracleDataAccess.CreateParameter("P_CTL_CAMADA", OracleDbType.RefCursor, -1, ParameterDirection.Output, null)};
            DataTable dt = OracleDataAccess.ExecuteDataTable("GEOSIGA.PKG_CTL_CAMADA.SP_TEMA_CAMADA", parametros);
            return dt;
        }

    }
}