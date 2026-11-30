using System;
using System.Data;
using Oracle.ManagedDataAccess.Client;
using PortalSiga.Model.AreaRestrita.ControleAcesso;
using PortalSiga.OracleDAL;

namespace PortalSiga.OracleDAL.AreaRestrita.ControleAcesso
{
    public class UsuariosDAL
    {
        public UsuariosInfo ConsultaAcesso(string pEmail)
        {
            OracleParameter[] parametros = new OracleParameter[] {
             OracleDataAccess.CreateParameter("P_DSC_EMAIL", OracleDbType.Varchar2, 500, ParameterDirection.Input, pEmail)
            ,OracleDataAccess.CreateParameter("P_SCA_USUARIO", OracleDbType.RefCursor, -1, ParameterDirection.Output, null)};
            DataTable dtUsuarios = OracleDataAccess.ExecuteDataTable("GEOSIGA.PKG_SCA_USUARIO.SP_CONSULTA_ACESSO", parametros);

            if (dtUsuarios.Rows.Count > 0)
            {
                DataRow drUsuarios = dtUsuarios.Rows[0];
                return new UsuariosInfo(drUsuarios["DSC_EMAIL"].ToString()
                                      , drUsuarios["NOM_USUARIO"].ToString()
                                      , drUsuarios["PSW_USUARIO"].ToString()
                                      , drUsuarios["DTA_CRIACAO"].ToString()
                                      , drUsuarios["IND_TROCA"].ToString()
                                      , drUsuarios["IND_ATIVO"].ToString()
                                      , drUsuarios["USR_BANCO"].ToString());
            }
            else
            {
                return null;
            }
        }
        public UsuariosInfo Selecionar(string pEmail)
        {
            OracleParameter[] parametros = new OracleParameter[] {
             OracleDataAccess.CreateParameter("P_DSC_EMAIL", OracleDbType.Varchar2, 500, ParameterDirection.Input, pEmail)
            ,OracleDataAccess.CreateParameter("P_SCA_USUARIO", OracleDbType.RefCursor, -1, ParameterDirection.Output, null)};
            DataTable dtUsuarios = OracleDataAccess.ExecuteDataTable("GEOSIGA.PKG_SCA_USUARIO.SP_SELECT", parametros);

            if (dtUsuarios.Rows.Count > 0)
            {
                DataRow drUsuarios = dtUsuarios.Rows[0];
                return new UsuariosInfo(drUsuarios["DSC_EMAIL"].ToString()
                                      , drUsuarios["NOM_USUARIO"].ToString()
                                      , drUsuarios["PSW_USUARIO"].ToString()
                                      , drUsuarios["DTA_CRIACAO"].ToString()
                                      , drUsuarios["IND_TROCA"].ToString()
                                      , drUsuarios["IND_ATIVO"].ToString()
                                      , drUsuarios["USR_BANCO"].ToString());
            }
            else
            {
                return null;
            }
        }
        public void Incluir(UsuariosInfo Usuarios)
        {
            OracleConnection conn = OracleDataAccess.GetOracleConnection();
            conn.Open();
            OracleTransaction trans = conn.BeginTransaction();

            try
            {
                OracleParameter[] parametros = new OracleParameter[] {
                OracleDataAccess.CreateParameter("P_NOM_USUARIO", OracleDbType.Varchar2,200, ParameterDirection.Input, Usuarios.Nome)
                ,OracleDataAccess.CreateParameter("P_DSC_EMAIL", OracleDbType.Varchar2,500, ParameterDirection.Input, Usuarios.Email)
                ,OracleDataAccess.CreateParameter("P_COD_USR_QGIS", OracleDbType.Varchar2,100, ParameterDirection.Input, Usuarios.UsrBanco)
                ,OracleDataAccess.CreateParameter("P_IND_ATIVO", OracleDbType.Varchar2,100, ParameterDirection.Input, Usuarios.Ativo)};
                OracleDataAccess.ExecuteNonQuery("GEOSIGA.PKG_SCA_USUARIO.SP_INSERT", parametros, conn, trans);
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
        public void Alterar(UsuariosInfo Usuarios)
        {
            OracleConnection conn = OracleDataAccess.GetOracleConnection();
            conn.Open();
            OracleTransaction trans = conn.BeginTransaction();

            try
            {
                OracleParameter[] parametros = new OracleParameter[] {
                 OracleDataAccess.CreateParameter("P_DSC_EMAIL", OracleDbType.Varchar2,500, ParameterDirection.Input, Usuarios.Email)
                ,OracleDataAccess.CreateParameter("P_NOM_USUARIO", OracleDbType.Varchar2,200,ParameterDirection.Input,Usuarios.Nome)
                ,OracleDataAccess.CreateParameter("P_COD_USR_QGIS", OracleDbType.Varchar2,100, ParameterDirection.Input, Usuarios.UsrBanco)
                ,OracleDataAccess.CreateParameter("P_IND_ATIVO", OracleDbType.Varchar2,1, ParameterDirection.Input, Usuarios.Ativo)};
                OracleDataAccess.ExecuteNonQuery("GEOSIGA.PKG_SCA_USUARIO.SP_UPDATE", parametros, conn, trans);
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
        public bool Existe(string pEmail)
        {
            OracleParameter[] parametros = new OracleParameter[] {
             OracleDataAccess.CreateParameter("P_DSC_EMAIL", OracleDbType.Varchar2, 500, ParameterDirection.Input, pEmail)
            ,OracleDataAccess.CreateParameter("P_SCA_USUARIO", OracleDbType.RefCursor, -1, ParameterDirection.Output, null)};
            DataTable dtUsuarios = OracleDataAccess.ExecuteDataTable("GEOSIGA.PKG_SCA_USUARIO.SP_SELECT", parametros);

            if (dtUsuarios.Rows.Count > 0)
            {
                return true;
            }
            else
            {
                return false;
            }
        }
        public DataTable Pesquisar(string pNome)
        {
            OracleParameter[] parametros = new OracleParameter[] {
            OracleDataAccess.CreateParameter("P_NOM_USUARIO", OracleDbType.Varchar2, 200, ParameterDirection.Input, pNome)
            ,OracleDataAccess.CreateParameter("P_SCA_USUARIO", OracleDbType.RefCursor,-1,ParameterDirection.Output ,null)};
            DataTable dtUsuarios = OracleDataAccess.ExecuteDataTable("GEOSIGA.PKG_SCA_USUARIO.SP_SEARCH", parametros);
            return dtUsuarios;
        }
        public DataTable Listar()
        {
            OracleParameter[] parametros = new OracleParameter[] {
            OracleDataAccess.CreateParameter("P_SCA_USUARIO", OracleDbType.RefCursor, -1, ParameterDirection.Output, null)};
            DataTable dtUsuario = OracleDataAccess.ExecuteDataTable("GEOSIGA.PKG_SCA_USUARIO.SP_LIST", parametros);
            return dtUsuario;
        }
        public DataTable ListarCodQGIS()
        {
            OracleParameter[] parametros = new OracleParameter[] {
            OracleDataAccess.CreateParameter("P_SCA_USUARIO", OracleDbType.RefCursor, -1, ParameterDirection.Output, null)};
            DataTable dtUsuario = OracleDataAccess.ExecuteDataTable("GEOSIGA.PKG_SCA_USUARIO.SP_LIST_COD_QGIS", parametros);
            return dtUsuario;
        }
        public void AlterarSenha(string pEmail, string pSenha, string pUsrBanco, string pSenhaBanco)
        {
            OracleConnection conn = OracleDataAccess.GetOracleConnection();
            conn.Open();
            OracleTransaction trans = conn.BeginTransaction();

            try
            {
                OracleParameter[] parametros = new OracleParameter[] {
                OracleDataAccess.CreateParameter("P_PSW_USUARIO", OracleDbType.Varchar2, 500, ParameterDirection.Input, pSenha)
                ,OracleDataAccess.CreateParameter("P_DSC_EMAIL", OracleDbType.Varchar2, 500, ParameterDirection.Input, pEmail)
                ,OracleDataAccess.CreateParameter("P_USR_BANCO", OracleDbType.Varchar2, 100, ParameterDirection.Input, pUsrBanco)
                ,OracleDataAccess.CreateParameter("P_PSW_BANCO", OracleDbType.Varchar2, 100, ParameterDirection.Input, pSenhaBanco)
                };
                OracleDataAccess.ExecuteNonQuery("GEOSIGA.PKG_SCA_USUARIO.SP_TROCA_SENHA", parametros);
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
        public void AlterarSenhaEsqueci(string pEmail, string pSenha)
        {
            OracleConnection conn = OracleDataAccess.GetOracleConnection();
            conn.Open();
            OracleTransaction trans = conn.BeginTransaction();

            try
            {
                OracleParameter[] parametros = new OracleParameter[] {
                OracleDataAccess.CreateParameter("P_PSW_USUARIO", OracleDbType.Varchar2, 500, ParameterDirection.Input, pSenha)
                ,OracleDataAccess.CreateParameter("P_DSC_EMAIL", OracleDbType.Varchar2, 500, ParameterDirection.Input, pEmail)};
                OracleDataAccess.ExecuteNonQuery("GEOSIGA.PKG_SCA_USUARIO.SP_TROCA_SENHA_ESQUECI", parametros);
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
        public DataTable GerarSenha()
        {
            OracleParameter[] parametros = new OracleParameter[] {
            OracleDataAccess.CreateParameter("P_SCA_USUARIO", OracleDbType.RefCursor,-1,ParameterDirection.Output ,null)};

            DataTable dtUsuarios = OracleDataAccess.ExecuteDataTable("GEOSIGA.PKG_SCA_USUARIO.SP_GERAR_SENHA", parametros);
            return dtUsuarios;
        }
        public DataTable DadosPessoais(string pEmail)
        {
            OracleParameter[] parametros = new OracleParameter[] {
             OracleDataAccess.CreateParameter("P_DSC_EMAIL", OracleDbType.Varchar2, 500, ParameterDirection.Input, pEmail)
            ,OracleDataAccess.CreateParameter("P_SCA_USUARIO", OracleDbType.RefCursor, -1, ParameterDirection.Output, null)};
            return OracleDataAccess.ExecuteDataTable("GEOSIGA.PKG_SCA_USUARIO_DADOS.SP_SELECT", parametros);
        }
        public void AlterarDadosPessoais(string pEmail, string pNumIf, string pCargo, string pDepto, string pLocal, string pFone, string pCelular)
        {
            OracleConnection conn = OracleDataAccess.GetOracleConnection();
            conn.Open();
            OracleTransaction trans = conn.BeginTransaction();

            try
            {
                OracleParameter[] parametros = new OracleParameter[] {
                 OracleDataAccess.CreateParameter("P_DSC_EMAIL", OracleDbType.Varchar2,500, ParameterDirection.Input, pEmail)
                ,OracleDataAccess.CreateParameter("P_NUM_IF", OracleDbType.Varchar2,20,ParameterDirection.Input, pNumIf)
                ,OracleDataAccess.CreateParameter("P_DSC_CARGO", OracleDbType.Varchar2,200, ParameterDirection.Input, pCargo)
                ,OracleDataAccess.CreateParameter("P_DSC_DEPTO", OracleDbType.Varchar2,500, ParameterDirection.Input, pDepto)
                ,OracleDataAccess.CreateParameter("P_DSC_LOCAL", OracleDbType.Varchar2,200, ParameterDirection.Input, pLocal)
                ,OracleDataAccess.CreateParameter("P_NUM_TELEFONE", OracleDbType.Varchar2,20, ParameterDirection.Input, pFone)
                ,OracleDataAccess.CreateParameter("P_NUM_CELULAR", OracleDbType.Varchar2,20, ParameterDirection.Input, pCelular)};
                OracleDataAccess.ExecuteNonQuery("GEOSIGA.PKG_SCA_USUARIO_DADOS.SP_UPDATE", parametros, conn, trans);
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
        public void AlterarSenhaParaUsuario(string pEmail, string pUsrBanco)
        {
            OracleConnection conn = OracleDataAccess.GetOracleConnection();
            conn.Open();
            OracleTransaction trans = conn.BeginTransaction();

            try
            {
                OracleParameter[] parametros = new OracleParameter[] {
                OracleDataAccess.CreateParameter("P_DSC_EMAIL", OracleDbType.Varchar2, 500, ParameterDirection.Input, pEmail)
                ,OracleDataAccess.CreateParameter("P_USR_BANCO", OracleDbType.Varchar2, 100, ParameterDirection.Input, pUsrBanco)};
                OracleDataAccess.ExecuteNonQuery("GEOSIGA.PKG_SCA_USUARIO.SP_TROCA_SENHA_PARA_USUARIO", parametros);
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
        //public DataTable ListarCodQGIS()
        //{
        //    OracleParameter[] parametros = new OracleParameter[] {
        //    OracleDataAccess.CreateParameter("P_SCA_USUARIO", OracleDbType.RefCursor, -1, ParameterDirection.Output, null)};
        //    DataTable dtUsuario = OracleDataAccess.ExecuteDataTable("GEOSIGA.PKG_SCA_USUARIO.SP_LIST_COD_QGIS", parametros);
        //    return dtUsuario;
        //}


    }
}