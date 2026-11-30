using System;
using System.Data;
using Oracle.ManagedDataAccess.Client;
using PortalSiga.OracleDAL;
using PortalSiga.Model.AreaRestrita.Metadados;

namespace PortalSiga.OracleDAL.AreaRestrita.Metadados
{
    public class DirecionamentoMetadadoDAL
    {
        public DirecionamentoMetadadoInfo Selecionar(string pCodigo)
        {
            OracleParameter[] parametros = new OracleParameter[] {
            OracleDataAccess.CreateParameter("P_ID", OracleDbType.Int32, 20, ParameterDirection.Input, Convert.ToInt32(pCodigo))
            ,OracleDataAccess.CreateParameter("P_CTL_METADADO_DIRECIONAL", OracleDbType.RefCursor, -1, ParameterDirection.Output, null)};
            DataTable dt = OracleDataAccess.ExecuteDataTable("GEOSIGA.PKG_CTL_METADADO_DIRECIONAL.SP_SELECT", parametros);

            if (dt.Rows.Count > 0)
            {
                DataRow dr = dt.Rows[0];
                return new DirecionamentoMetadadoInfo(dr["ID"].ToString()
                                                    , dr["NOME_TEMA"].ToString()
                                                    , dr["NOME_CAMADA"].ToString()
                                                    , dr["ID_TEMA"].ToString()
                                                    , dr["ID_CAMADA"].ToString()
                                                    , dr["ID_METADADO"].ToString()
                                                    , dr["NOME_CAMADA_ORIGINAL"].ToString());
            }
            else
            {
                return null;
            }
        }
        public void Incluir(DirecionamentoMetadadoInfo Info)
        {
            OracleConnection conn = OracleDataAccess.GetOracleConnection();
            conn.Open();
            OracleTransaction trans = conn.BeginTransaction();

            try
            {
                OracleParameter[] parametros = new OracleParameter[] {
                OracleDataAccess.CreateParameter("P_ID_TEMA", OracleDbType.Int32,10, ParameterDirection.Input, Convert.ToInt32(Info.IdTema))
                ,OracleDataAccess.CreateParameter("P_ID_CAMADA", OracleDbType.Int32,10, ParameterDirection.Input, Convert.ToInt32(Info.IdCamada))
                ,OracleDataAccess.CreateParameter("P_ID_METADADO", OracleDbType.Int32,10, ParameterDirection.Input, Convert.ToInt32(Info.IdMetadado))};
                OracleDataAccess.ExecuteNonQuery("GEOSIGA.PKG_CTL_METADADO_DIRECIONAL.SP_INSERT", parametros, conn, trans);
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
        public void Alterar(DirecionamentoMetadadoInfo Info)
        {
            OracleConnection conn = OracleDataAccess.GetOracleConnection();
            conn.Open();
            OracleTransaction trans = conn.BeginTransaction();

            try
            {
                OracleParameter[] parametros = new OracleParameter[] {
                OracleDataAccess.CreateParameter("P_ID", OracleDbType.Int32,10, ParameterDirection.Input, Convert.ToInt32(Info.Id))
                ,OracleDataAccess.CreateParameter("P_ID_TEMA", OracleDbType.Int32,10, ParameterDirection.Input, Convert.ToInt32(Info.IdTema))
                ,OracleDataAccess.CreateParameter("P_ID_CAMADA", OracleDbType.Int32,10, ParameterDirection.Input, Convert.ToInt32(Info.IdCamada))
                ,OracleDataAccess.CreateParameter("P_ID_METADADO", OracleDbType.Varchar2,3, ParameterDirection.Input, Info.IdMetadado)};
                OracleDataAccess.ExecuteNonQuery("GEOSIGA.PKG_CTL_METADADO_DIRECIONAL.SP_UPDATE", parametros, conn, trans);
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
            OracleDataAccess.ExecuteNonQuery("GEOSIGA.PKG_CTL_METADADO_DIRECIONAL.SP_DELETE", parametros);
        }
        public DataTable Listar()
        {
            OracleParameter[] parametros = new OracleParameter[] {
            OracleDataAccess.CreateParameter("P_CTL_METADADO_DIRECIONAL", OracleDbType.RefCursor, -1, ParameterDirection.Output, null)};
            DataTable dt = OracleDataAccess.ExecuteDataTable("GEOSIGA.PKG_CTL_METADADO_DIRECIONAL.SP_LIST", parametros);
            return dt;
        }
        public DataTable ComboCamadaMetadado()
        {
            OracleParameter[] parametros = new OracleParameter[] {
            OracleDataAccess.CreateParameter("P_CTL_METADADO_DIRECIONAL", OracleDbType.RefCursor, -1, ParameterDirection.Output, null)};
            DataTable dt = OracleDataAccess.ExecuteDataTable("GEOSIGA.PKG_CTL_METADADO_DIRECIONAL.SP_COMBO_CAMADA_METADADO", parametros);
            return dt;
        }
        public DataTable Existe(DirecionamentoMetadadoInfo Info)
        {
            OracleParameter[] parametros = new OracleParameter[] {
            OracleDataAccess.CreateParameter("P_ID_TEMA", OracleDbType.Int32,10, ParameterDirection.Input, Convert.ToInt32(Info.IdTema))
            ,OracleDataAccess.CreateParameter("P_ID_CAMADA", OracleDbType.Int32,10, ParameterDirection.Input, Convert.ToInt32(Info.IdCamada))
            ,OracleDataAccess.CreateParameter("P_CTL_METADADO_DIRECIONAL", OracleDbType.RefCursor, -1, ParameterDirection.Output, null)};
            DataTable dt = OracleDataAccess.ExecuteDataTable("GEOSIGA.PKG_CTL_METADADO_DIRECIONAL.SP_EXISTE", parametros);
            return dt;
        }
        public DataTable ComboCamadaSemMeta(string pCodigo)
        {
            OracleParameter[] parametros = new OracleParameter[] {
            OracleDataAccess.CreateParameter("P_ID_TEMA", OracleDbType.Int32,10, ParameterDirection.Input, Convert.ToInt32(pCodigo))
            ,OracleDataAccess.CreateParameter("P_CTL_METADADO_DIRECIONAL", OracleDbType.RefCursor, -1, ParameterDirection.Output, null)};
            DataTable dt = OracleDataAccess.ExecuteDataTable("GEOSIGA.PKG_CTL_METADADO_DIRECIONAL.SP_COMBO_CAMADA_SEM_META", parametros);
            return dt;
        }
    }
}