using System.Data;
using Oracle.ManagedDataAccess.Client;
using System;
using System.Web;
using PortalSiga.WebControls;

namespace PortalSiga.OracleDAL.AreaRestrita.Transito
{
    public class AcidentesDAL
    {
        //Mapeamento - BoletinsNaoMapeados.aspx
        public DataTable ListarStatus()
        {
            OracleParameter[] parametros = new OracleParameter[] {
            OracleDataAccess.CreateParameter("P_EAT_TRANSITO", OracleDbType.RefCursor,-1,ParameterDirection.Output ,null)};
            DataTable dt = OracleDataAccess.ExecuteDataTable("GEOSIGA.PKG_MUR_EAT_SINISTROS.SP_STATUS_MAPEAMENTO", parametros);
            return dt;
        }
        public void MapearLog1()
        {
            OracleConnection conn = OracleDataAccess.GetOracleConnection();
            conn.Open();
            OracleTransaction trans = conn.BeginTransaction();
            try
            {
                OracleParameter[] parametros = new OracleParameter[] { };
                OracleDataAccess.ExecuteNonQuery("GEOSIGA.PKG_MUR_EAT_SINISTROS.SP_MAPEAR_NOVOS_VIA_LOG1", parametros, conn, trans);
                trans.Commit();
            }
            catch (Exception ex)
            {
                new EnvioEmail().EnviarmailErro_ParaGeo(SessaoUsuario.LoginUsuario, SessaoUsuario.NomeUsuario
                      , "Página: PortalSiga.OracleDAL.AreaRestrita.Transito.AcidentesDAL.MapearLog1(PKG_MUR_EAT_SINISTROS.SP_MAPEAR_NOVOS_VIA_LOG1)<br />Erro:" + ex.ToString());

                // Desfaz a transacao
                trans.Rollback();

                // Propaga a excecao
                throw ex;
            }
            finally
            {
                conn.Close();
                conn.Dispose();
            }
        }
        public void MapearLog1Log2()
        {
            OracleConnection conn = OracleDataAccess.GetOracleConnection();
            conn.Open();
            OracleTransaction trans = conn.BeginTransaction();
            try
            {
                OracleParameter[] parametros = new OracleParameter[] { };
                OracleDataAccess.ExecuteNonQuery("GEOSIGA.PKG_MUR_EAT_SINISTROS.SP_MAPEAR_NOVOS_CRUZA_LOG1LOG2", parametros, conn, trans);
                trans.Commit();
            }
            catch (Exception ex)
            {
                new EnvioEmail().EnviarmailErro_ParaGeo(SessaoUsuario.LoginUsuario, SessaoUsuario.NomeUsuario
                      , "Página: PortalSiga.OracleDAL.AreaRestrita.Transito.AcidentesDAL.MapearLog1(PKG_MUR_EAT_SINISTROS.SP_MAPEAR_NOVOS_CRUZA_LOG1LOG2)<br />Erro:" + ex.ToString());

                // Desfaz a transacao
                trans.Rollback();

                // Propaga a excecao
                throw ex;
            }
            finally
            {
                conn.Close();
                conn.Dispose();
            }
        }
        public void ReMapearLog1()
        {
            OracleConnection conn = OracleDataAccess.GetOracleConnection();
            conn.Open();
            OracleTransaction trans = conn.BeginTransaction();
            try
            {
                OracleParameter[] parametros = new OracleParameter[] { };
                OracleDataAccess.ExecuteNonQuery("GEOSIGA.PKG_MUR_EAT_SINISTROS.SP_REMAPEAR_VIA_LOG1", parametros, conn, trans);
                trans.Commit();
            }
            catch (Exception ex)
            {
                new EnvioEmail().EnviarmailErro_ParaGeo(SessaoUsuario.LoginUsuario, SessaoUsuario.NomeUsuario
                      , "Página: PortalSiga.OracleDAL.AreaRestrita.Transito.AcidentesDAL.MapearLog1(PKG_MUR_EAT_SINISTROS.SP_REMAPEAR_VIA_LOG1)<br />Erro:" + ex.ToString());

                // Desfaz a transacao
                trans.Rollback();

                // Propaga a excecao
                throw ex;
            }
            finally
            {
                conn.Close();
                conn.Dispose();
            }
        }
        public void ReMapearLog1Log2()
        {
            OracleConnection conn = OracleDataAccess.GetOracleConnection();
            conn.Open();
            OracleTransaction trans = conn.BeginTransaction();
            try
            {
                OracleParameter[] parametros = new OracleParameter[] { };
                OracleDataAccess.ExecuteNonQuery("GEOSIGA.PKG_MUR_EAT_SINISTROS.SP_REMAPEAR_CRUZA_LOG1LOG2", parametros, conn, trans);
                trans.Commit();
            }
            catch (Exception ex)
            {
                new EnvioEmail().EnviarmailErro_ParaGeo(SessaoUsuario.LoginUsuario, SessaoUsuario.NomeUsuario
                      , "Página: PortalSiga.OracleDAL.AreaRestrita.Transito.AcidentesDAL.MapearLog1(PKG_MUR_EAT_SINISTROS.SP_REMAPEAR_CRUZA_LOG1LOG2)<br />Erro:" + ex.ToString());

                // Desfaz a transacao
                trans.Rollback();

                // Propaga a excecao
                throw ex;
            }
            finally
            {
                conn.Close();
                conn.Dispose();
            }
        }
        public void MapearVitimaVeiculo()
        {
            OracleConnection conn = OracleDataAccess.GetOracleConnection();
            conn.Open();
            OracleTransaction trans = conn.BeginTransaction();
            try
            {
                // Declara a coleção de parametros da stored procedure 
                OracleParameter[] parametros = new OracleParameter[] { };
                OracleDataAccess.ExecuteNonQuery("GEOSIGA.PKG_MUR_EAT_SINISTROS.SP_INSERT_VITIMA_VEICULO", parametros, conn, trans);
                trans.Commit();
            }
            catch (Exception ex)
            {
                new EnvioEmail().EnviarmailErro_ParaGeo(SessaoUsuario.LoginUsuario, SessaoUsuario.NomeUsuario
                      , "Página: PortalSiga.OracleDAL.AreaRestrita.Transito.AcidentesDAL.MapearLog1(PKG_MUR_EAT_SINISTROS.SP_INSERT_VITIMA_VEICULO)<br />Erro:" + ex.ToString());

                // Desfaz a transacao
                trans.Rollback();

                // Propaga a excecao
                throw ex;
            }
            finally
            {
                conn.Close();
                conn.Dispose();
            }
        }
        public void ReMapearTrocaLog_Via()
        {
            OracleConnection conn = OracleDataAccess.GetOracleConnection();
            conn.Open();
            OracleTransaction trans = conn.BeginTransaction();
            try
            {
                OracleParameter[] parametros = new OracleParameter[] { };
                OracleDataAccess.ExecuteNonQuery("GEOSIGA.PKG_MUR_EAT_SINISTROS.SP_REMAPEAR_TROCALOG_VIA", parametros, conn, trans);
                trans.Commit();
            }
            catch (Exception ex)
            {
                new EnvioEmail().EnviarmailErro_ParaGeo(HttpContext.Current.Session.Contents["LoginUsuario"].ToString()
                      , HttpContext.Current.Session.Contents["NomeUsuario"].ToString()
                      , "Página: PortalSiga.OracleDAL.AreaRestrita.Transito.AcidentesDAL.MapearLog1(PKG_MUR_EAT_SINISTROS.SP_REMAPEAR_TROCALOG_VIA)<br />Erro:" + ex.ToString());

                // Desfaz a transacao
                trans.Rollback();

                // Propaga a excecao
                throw ex;
            }
            finally
            {
                conn.Close();
                conn.Dispose();
            }
        }
        public void ReMapearTrocaLog_Cruza()
        {
            OracleConnection conn = OracleDataAccess.GetOracleConnection();
            conn.Open();
            OracleTransaction trans = conn.BeginTransaction();
            try
            {
                OracleParameter[] parametros = new OracleParameter[] { };
                OracleDataAccess.ExecuteNonQuery("GEOSIGA.PKG_MUR_EAT_SINISTROS.SP_REMAPEAR_TROCALOG_CRUZA", parametros, conn, trans);
                trans.Commit();
            }
            catch (Exception ex)
            {
                new EnvioEmail().EnviarmailErro_ParaGeo(HttpContext.Current.Session.Contents["LoginUsuario"].ToString()
                      , HttpContext.Current.Session.Contents["NomeUsuario"].ToString()
                      , "Página: PortalSiga.OracleDAL.AreaRestrita.Transito.AcidentesDAL.MapearLog1(PKG_MUR_EAT_SINISTROS.SP_REMAPEAR_TROCALOG_CRUZA)<br />Erro:" + ex.ToString());

                // Desfaz a transacao
                trans.Rollback();

                // Propaga a excecao
                throw ex;
            }
            finally
            {
                conn.Close();
                conn.Dispose();
            }
        }

        //Relatórios
        public DataTable ListarNaoMapeadoPos2010Via()
        {
            OracleParameter[] parametros = new OracleParameter[] {
            OracleDataAccess.CreateParameter("P_MUR_EAT_SINISTROS", OracleDbType.RefCursor,-1,ParameterDirection.Output ,null)};
            DataTable dtDocumento = OracleDataAccess.ExecuteDataTable("GEOSIGA.PKG_MUR_EAT_SINISTROS.SP_LIST_NAOMAPEADO_POS2010_VIA", parametros);
            return dtDocumento;
        }
        public DataTable ListarNaoMapeadoPos2010Cruza()
        {
            OracleParameter[] parametros = new OracleParameter[] {
            OracleDataAccess.CreateParameter("P_MUR_EAT_SINISTROS", OracleDbType.RefCursor,-1,ParameterDirection.Output ,null)};
            DataTable dtDocumento = OracleDataAccess.ExecuteDataTable("GEOSIGA.PKG_MUR_EAT_SINISTROS.SP_LIST_NAOMAPEADO_POS2010_CRU", parametros);
            return dtDocumento;
        }
        public DataTable ListarNaoMapeadoAte2009Via()
        {
            OracleParameter[] parametros = new OracleParameter[] {
            OracleDataAccess.CreateParameter("P_MUR_EAT_SINISTROS", OracleDbType.RefCursor,-1,ParameterDirection.Output ,null)};
            DataTable dtDocumento = OracleDataAccess.ExecuteDataTable("GEOSIGA.PKG_MUR_EAT_SINISTROS.SP_LIST_NAOMAPEADO_ATE2009_VIA", parametros);
            return dtDocumento;
        }
        public DataTable ListarNaoMapeadoAte2009Cruza()
        {
            OracleParameter[] parametros = new OracleParameter[] {
            OracleDataAccess.CreateParameter("P_MUR_EAT_SINISTROS", OracleDbType.RefCursor,-1,ParameterDirection.Output ,null)};
            DataTable dtDocumento = OracleDataAccess.ExecuteDataTable("GEOSIGA.PKG_MUR_EAT_SINISTROS.SP_LIST_NAOMAPEADO_ATE2009_CRU", parametros);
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
        public DataTable ListarParaMapear()
        {
            // Declara a coleção de parametros da stored procedure 
            OracleParameter[] parametros = new OracleParameter[] {
            OracleDataAccess.CreateParameter("P_EAT_TRANSITO", OracleDbType.RefCursor,-1,ParameterDirection.Output ,null)};
            DataTable dtDocumento = OracleDataAccess.ExecuteDataTable("GEOSIGA.PKG_EAT_TRANSITO.SP_LISTAR_PARA_MAPEAR", parametros);
            return dtDocumento;
        }

    }
}