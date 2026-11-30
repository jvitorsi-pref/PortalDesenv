using System;
using System.Data;
using Oracle.ManagedDataAccess.Client;
using PortalSiga.OracleDAL;
using PortalSiga.Model.AreaRestrita.Metadados;

namespace PortalSiga.OracleDAL.AreaRestrita.Metadados
{
    public class CategoriasTematicasDAL
    {
        public CategoriasTematicasInfo Selecionar(string pCodigo)
        {
            OracleParameter[] parametros = new OracleParameter[] {
            OracleDataAccess.CreateParameter("P_ID", OracleDbType.Int32, 20, ParameterDirection.Input, Convert.ToInt32(pCodigo))
            ,OracleDataAccess.CreateParameter("P_CTL_CATEG_TEMA_METADADOS", OracleDbType.RefCursor, -1, ParameterDirection.Output, null)};
            DataTable dt = OracleDataAccess.ExecuteDataTable("GEOSIGA.PKG_CTL_CATEG_TEMA_METADADOS.SP_SELECT", parametros);

            if (dt.Rows.Count > 0)
            {
                DataRow dr = dt.Rows[0];
                return new CategoriasTematicasInfo(dr["ID"].ToString()
                                                  ,dr["CATEGORIA"].ToString()
                                                  ,dr["SIGLA_CATEGORIA"].ToString());
            }
            else
            {
                return null;
            }
        }
        public void Incluir(CategoriasTematicasInfo Info)
        {
            OracleConnection conn = OracleDataAccess.GetOracleConnection();
            conn.Open();
            OracleTransaction trans = conn.BeginTransaction();

            try
            {
                OracleParameter[] parametros = new OracleParameter[] {
                OracleDataAccess.CreateParameter("P_CATEGORIA", OracleDbType.Varchar2,150, ParameterDirection.Input, Info.Categoria)
                ,OracleDataAccess.CreateParameter("P_SIGLA_CATEGORIA", OracleDbType.Varchar2,150, ParameterDirection.Input, Info.Sigla)};
                OracleDataAccess.ExecuteNonQuery("GEOSIGA.PKG_CTL_CATEG_TEMA_METADADOS.SP_INSERT", parametros, conn, trans);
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
        public void Alterar(CategoriasTematicasInfo Info)
        {
            OracleConnection conn = OracleDataAccess.GetOracleConnection();
            conn.Open();
            OracleTransaction trans = conn.BeginTransaction();

            try
            {
                OracleParameter[] parametros = new OracleParameter[] {
                OracleDataAccess.CreateParameter("P_ID", OracleDbType.Varchar2,60, ParameterDirection.Input, Info.Codigo)
                ,OracleDataAccess.CreateParameter("P_CATEGORIA", OracleDbType.Varchar2,150, ParameterDirection.Input, Info.Categoria)
                ,OracleDataAccess.CreateParameter("P_SIGLA_CATEGORIA", OracleDbType.Varchar2,150, ParameterDirection.Input, Info.Sigla)};
                OracleDataAccess.ExecuteNonQuery("GEOSIGA.PKG_CTL_CATEG_TEMA_METADADOS.SP_UPDATE", parametros, conn, trans);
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
            OracleDataAccess.CreateParameter("P_ID", OracleDbType.Int32, 20, ParameterDirection.Input, Convert.ToInt32(pCodigo))};
            OracleDataAccess.ExecuteNonQuery("GEOSIGA.PKG_CTL_CATEG_TEMA_METADADOS.SP_DELETE", parametros);
        }
        public DataTable Listar()
        {
            OracleParameter[] parametros = new OracleParameter[] {
            OracleDataAccess.CreateParameter("P_CTL_CATEG_TEMA_METADADOS", OracleDbType.RefCursor, -1, ParameterDirection.Output, null)};
            DataTable dt = OracleDataAccess.ExecuteDataTable("GEOSIGA.PKG_CTL_CATEG_TEMA_METADADOS.SP_LIST", parametros);
            return dt;
        }
        public DataTable Pesquisar(string pNome)
        {
            OracleParameter[] parametros = new OracleParameter[] {
            OracleDataAccess.CreateParameter("P_NOME", OracleDbType.Varchar2, 200, ParameterDirection.Input, pNome)
            ,OracleDataAccess.CreateParameter("P_CTL_CATEG_TEMA_METADADOS", OracleDbType.RefCursor, -1, ParameterDirection.Output, null)};
            DataTable dt = OracleDataAccess.ExecuteDataTable("GEOSIGA.PKG_CTL_CATEG_TEMA_METADADOS.SP_SEARCH", parametros);
            return dt;
        }
        public DataTable ListaCategorias(string pCodigo)
        {
            OracleParameter[] parametros = new OracleParameter[] {
            OracleDataAccess.CreateParameter("P_ID_TEMA", OracleDbType.Varchar2, 200, ParameterDirection.Input, pCodigo)
            ,OracleDataAccess.CreateParameter("P_CTL_CATEG_TEMA_METADADOS", OracleDbType.RefCursor, -1, ParameterDirection.Output, null)};
            DataTable dt = OracleDataAccess.ExecuteDataTable("GEOSIGA.PKG_CTL_CATEG_TEMA_METADADOS.SP_LIST_CATEGORIAS", parametros);
            return dt;
        }
        public DataTable ComboCategoria()
        {
            OracleParameter[] parametros = new OracleParameter[] {
            OracleDataAccess.CreateParameter("P_CTL_CATEG_TEMA_METADADOS", OracleDbType.RefCursor, -1, ParameterDirection.Output, null)};
            DataTable dt = OracleDataAccess.ExecuteDataTable("GEOSIGA.PKG_CTL_CATEG_TEMA_METADADOS.SP_COMBO_CATEGORIA", parametros);
            return dt;
        }
        public void IncluirCategoria(string idTema, string idCategoria)
        {
            OracleConnection conn = OracleDataAccess.GetOracleConnection();
            conn.Open();
            OracleTransaction trans = conn.BeginTransaction();

            try
            {
                OracleParameter[] parametros = new OracleParameter[] {
                OracleDataAccess.CreateParameter("P_ID_TEMA", OracleDbType.Int32,150, ParameterDirection.Input, Convert.ToUInt32(idTema))
                ,OracleDataAccess.CreateParameter("P_ID_CATEGORIA", OracleDbType.Int32,150, ParameterDirection.Input, Convert.ToUInt32(idCategoria))};
                OracleDataAccess.ExecuteNonQuery("GEOSIGA.PKG_CTL_CATEG_TEMA_METADADOS.SP_INSERT_CATEGORIA", parametros, conn, trans);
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
        public void ExcluirCategoria(string idTema, string idCategoria)
        {
            OracleParameter[] parametros = new OracleParameter[] {
            OracleDataAccess.CreateParameter("P_ID_TEMA", OracleDbType.Int32,150, ParameterDirection.Input, Convert.ToUInt32(idTema))
                ,OracleDataAccess.CreateParameter("P_ID_CATEGORIA", OracleDbType.Int32,150, ParameterDirection.Input, Convert.ToUInt32(idCategoria))};
            OracleDataAccess.ExecuteNonQuery("GEOSIGA.PKG_CTL_CATEG_TEMA_METADADOS.SP_DELETE_CATEGORIA", parametros);
        }


    }
}