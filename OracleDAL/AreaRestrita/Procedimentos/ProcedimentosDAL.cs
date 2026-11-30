using System;
using System.Data;
using Oracle.ManagedDataAccess.Client;
using PortalSiga.Model.AreaRestrita.Procedimentos;

namespace PortalSiga.OracleDAL.AreaRestrita.Procedimentos
{
    public class ProcedimentosDAL
    {
        public void Incluir(ProcedimentosInfo Documento)
        {
            OracleConnection conn = OracleDataAccess.GetOracleConnection();
            conn.Open();
            OracleTransaction trans = conn.BeginTransaction();

            try
            {
                OracleParameter[] parametros = new OracleParameter[] {
                OracleDataAccess.CreateParameter("P_DSC_TITULO", OracleDbType.Varchar2,500, ParameterDirection.Input, Documento.NomTitulo)
                ,OracleDataAccess.CreateParameter("P_NOM_ARQUIVO", OracleDbType.Varchar2,500, ParameterDirection.Input, Documento.NomArq)
                ,OracleDataAccess.CreateParameter("P_TPO_PROC", OracleDbType.Varchar2,200, ParameterDirection.Input, Documento.TpoProc)
                ,OracleDataAccess.CreateParameter("P_DSC_TERMO", OracleDbType.Varchar2,500, ParameterDirection.Input, Documento.DscTermos)
                ,OracleDataAccess.CreateParameter("P_TPO_EMAIL", OracleDbType.Varchar2,200, ParameterDirection.Input, Documento.TpoEmail)};

                OracleDataAccess.ExecuteNonQuery("GEOSIGA.PKG_DOC_PROCEDIMENTO.SP_INSERT", parametros, conn, trans);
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
        public void Alterar(string pTermo, string pTpoEmail, string pAnexo, string pCodProc)
        {
            OracleConnection conn = OracleDataAccess.GetOracleConnection();
            conn.Open();
            OracleTransaction trans = conn.BeginTransaction();

            try
            {
                OracleParameter[] parametros = new OracleParameter[] {
                OracleDataAccess.CreateParameter("P_DSC_TERMO", OracleDbType.Varchar2,500, ParameterDirection.Input, pTermo)
                ,OracleDataAccess.CreateParameter("P_TPO_EMAIL", OracleDbType.Varchar2,500, ParameterDirection.Input, pTpoEmail)
                ,OracleDataAccess.CreateParameter("P_ANEXO", OracleDbType.Varchar2,500, ParameterDirection.Input, pAnexo)
                ,OracleDataAccess.CreateParameter("P_COD_PROC", OracleDbType.Varchar2,500, ParameterDirection.Input, pCodProc)};
                OracleDataAccess.ExecuteNonQuery("GEOSIGA.PKG_DOC_PROCEDIMENTO.SP_UPDATE", parametros, conn, trans);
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
        public DataTable Listar(string pTermos, string pTipo, string pOrdem, string pProc)
        {
            OracleParameter[] parametros = new OracleParameter[] {
                OracleDataAccess.CreateParameter("P_DSC_TERMO", OracleDbType.Varchar2, 500, ParameterDirection.Input, pTermos)
                ,OracleDataAccess.CreateParameter("P_TPO_PROC", OracleDbType.Varchar2, 500, ParameterDirection.Input, pTipo)
                ,OracleDataAccess.CreateParameter("P_ORDEM", OracleDbType.Varchar2, 500, ParameterDirection.Input, pOrdem)
                ,OracleDataAccess.CreateParameter("P_QGIS", OracleDbType.Varchar2, 500, ParameterDirection.Input, pProc)
                ,OracleDataAccess.CreateParameter("P_DOC_PROCEDIMENTO", OracleDbType.RefCursor,-1,ParameterDirection.Output ,null)};

            DataTable dtDocumento = OracleDataAccess.ExecuteDataTable("GEOSIGA.PKG_DOC_PROCEDIMENTO.SP_LISTAR", parametros);
            return dtDocumento;
        }
        public DataTable ListarProcedimentos(string pTipo)
        {
            OracleParameter[] parametros = new OracleParameter[] {
            OracleDataAccess.CreateParameter("P_TPO_PROC", OracleDbType.Varchar2, 500, ParameterDirection.Input, pTipo)
            ,OracleDataAccess.CreateParameter("P_DOC_PROCEDIMENTO", OracleDbType.RefCursor,-1,ParameterDirection.Output ,null)};

            DataTable dtDocumento = OracleDataAccess.ExecuteDataTable("GEOSIGA.PKG_DOC_PROCEDIMENTO.SP_LISTAR_PROCED", parametros);
            return dtDocumento;
        }
        public void AlterarTermos(string pTermo, string pCodProc)
        {
            OracleConnection conn = OracleDataAccess.GetOracleConnection();
            conn.Open();
            OracleTransaction trans = conn.BeginTransaction();

            try
            {
                OracleParameter[] parametros = new OracleParameter[] {
                OracleDataAccess.CreateParameter("P_DSC_TERMO", OracleDbType.Varchar2,500, ParameterDirection.Input, pTermo)
                ,OracleDataAccess.CreateParameter("P_COD_PROC", OracleDbType.Varchar2,500, ParameterDirection.Input, pCodProc)};
                OracleDataAccess.ExecuteNonQuery("GEOSIGA.PKG_DOC_PROCEDIMENTO.SP_UPDATE_TERMO", parametros, conn, trans);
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
        public string RetornaCodProc(string pNomArq)
        {
            OracleParameter[] parametros = new OracleParameter[] {
            OracleDataAccess.CreateParameter("P_NOM_ARQUIVO", OracleDbType.Varchar2, 500, ParameterDirection.Input, pNomArq)
            ,OracleDataAccess.CreateParameter("P_DOC_PROCEDIMENTO", OracleDbType.RefCursor,-1,ParameterDirection.Output ,null)};

            DataTable dtDocumento = OracleDataAccess.ExecuteDataTable("GEOSIGA.PKG_DOC_PROCEDIMENTO.SP_COD_PROC", parametros);
            if (dtDocumento.Rows.Count > 0)
            {
                return dtDocumento.Rows[0][0].ToString();
            }
            else
            {
                return null;
            }
        }
        public void JuntarProcArq(string pCodArq, string pNomArq)
        {
            OracleConnection conn = OracleDataAccess.GetOracleConnection();
            conn.Open();
            OracleTransaction trans = conn.BeginTransaction();

            try
            {
                OracleParameter[] parametros = new OracleParameter[] {
                OracleDataAccess.CreateParameter("P_COD_PROC", OracleDbType.Varchar2, 500, ParameterDirection.Input, pCodArq)
               ,OracleDataAccess.CreateParameter("P_NOM_ARQUIVO", OracleDbType.Varchar2, 500, ParameterDirection.Input, pNomArq)};

                OracleDataAccess.ExecuteNonQuery("GEOSIGA.PKG_DOC_PROCEDIMENTO.SP_JUNTAPROCARQ", parametros, conn, trans);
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
        public DataTable ListarProcArq(string pCodArq)
        {
            OracleParameter[] parametros = new OracleParameter[] {
            OracleDataAccess.CreateParameter("P_COD_PROC", OracleDbType.Int32, 500, ParameterDirection.Input, Convert.ToInt32(pCodArq))
            ,OracleDataAccess.CreateParameter("P_DOC_PROCEDIMENTO", OracleDbType.RefCursor,-1,ParameterDirection.Output ,null)};

            DataTable dtDocumento = OracleDataAccess.ExecuteDataTable("GEOSIGA.PKG_DOC_PROCEDIMENTO.SP_LISTARPROCARQ", parametros);
            return dtDocumento;
        }
        public void DeleteProcArq(string pCodArq, string pNomArq)
        {
            OracleConnection conn = OracleDataAccess.GetOracleConnection();
            conn.Open();
            OracleTransaction trans = conn.BeginTransaction();

            try
            {
                OracleParameter[] parametros = new OracleParameter[] {
                OracleDataAccess.CreateParameter("P_COD_PROC", OracleDbType.Varchar2, 500, ParameterDirection.Input, pCodArq)
               ,OracleDataAccess.CreateParameter("P_NOM_ARQUIVO", OracleDbType.Varchar2, 500, ParameterDirection.Input, pNomArq)};

                OracleDataAccess.ExecuteNonQuery("GEOSIGA.PKG_DOC_PROCEDIMENTO.SP_DELETEPROCARQ", parametros, conn, trans);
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
        public DataTable ListarMailAnexo(string pCodArq)
        {
            OracleParameter[] parametros = new OracleParameter[] {
            OracleDataAccess.CreateParameter("P_COD_PROC", OracleDbType.Int32, 500, ParameterDirection.Input, Convert.ToInt32(pCodArq))
            ,OracleDataAccess.CreateParameter("P_DOC_PROCEDIMENTO", OracleDbType.RefCursor,-1,ParameterDirection.Output ,null)};

            DataTable dtDocumento = OracleDataAccess.ExecuteDataTable("GEOSIGA.PKG_DOC_PROCEDIMENTO.SP_LISTA_MAIL_ANEXO", parametros);
            return dtDocumento;
        }
        public DataTable Selecionar(string pProc)
        {
            OracleParameter[] parametros = new OracleParameter[] {
            OracleDataAccess.CreateParameter("P_COD_PROC", OracleDbType.Int32, 500, ParameterDirection.Input, Convert.ToInt32(pProc))
            ,OracleDataAccess.CreateParameter("P_DOC_PROCEDIMENTO", OracleDbType.RefCursor,-1,ParameterDirection.Output ,null)};
            DataTable dtDocumento = OracleDataAccess.ExecuteDataTable("GEOSIGA.PKG_DOC_PROCEDIMENTO.SP_SELECT", parametros);
            return dtDocumento;
        }

    }
}