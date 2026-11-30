using Oracle.ManagedDataAccess.Client;
using PortalSiga.Model.AreaRestrita.FundoSocial;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;

namespace PortalSiga.OracleDAL.AreaRestrita.FundoSocial
{
    public class EntidadesDAL
    {
        public EntidadeInfo Selecionar(string pCodigo)
        {
            OracleParameter[] parametros = new OracleParameter[] {
                OracleDataAccess.CreateParameter("P_ID", OracleDbType.Int32,100, ParameterDirection.Input, Convert.ToInt32(pCodigo))
                ,OracleDataAccess.CreateParameter("P_FSS_ENTIDADE", OracleDbType.RefCursor, -1, ParameterDirection.Output, null)};
            DataTable dtInfo = OracleDataAccess.ExecuteDataTable("GEOSIGA.PKG_FSS_ENTIDADE.SP_SELECT", parametros);

            if (dtInfo.Rows.Count > 0)
            {
                DataRow drInfo = dtInfo.Rows[0];
                return new EntidadeInfo(drInfo["ID"].ToString()
                                            , drInfo["NOM_ENTIDADE"].ToString()
                                            , drInfo["COD_LOGRADOURO"].ToString()
                                            , drInfo["NUM_LOGRADOURO"].ToString()
                                            , drInfo["NOM_LOG"].ToString()
                                            , drInfo["COD_BAIRRO"].ToString()
                                            , drInfo["NOM_BAIRRO"].ToString()
                                            , drInfo["IND_PUBLICO"].ToString()
                                            , drInfo["COD_CATEGORIA"].ToString()
                                            , drInfo["DSC_CATEGORIA"].ToString()
                                            , drInfo["DSC_LATITUDE"].ToString()
                                            , drInfo["DSC_LONGITUDE"].ToString()
                                            , drInfo["DSC_CEP_DIGITAL"].ToString());
            }
            else
            {
                return null;
            }
        }

        public void Incluir(EntidadeInfo Info)
        {
            OracleConnection conn = OracleDataAccess.GetOracleConnection();
            conn.Open();
            OracleTransaction trans = conn.BeginTransaction();

            try
            {
                OracleParameter[] parametros = new OracleParameter[] {
                OracleDataAccess.CreateParameter("P_NOM_ENTIDADE", OracleDbType.Varchar2,250, ParameterDirection.Input, Info.NomEntidade)
                ,OracleDataAccess.CreateParameter("P_COD_LOGRADOURO", OracleDbType.Int32,20, ParameterDirection.Input, Convert.ToInt32(Info.CodLog))
                ,OracleDataAccess.CreateParameter("P_NUM_LOGRADOURO", OracleDbType.Int32,20, ParameterDirection.Input, Convert.ToInt32(Info.NumLog))
                ,OracleDataAccess.CreateParameter("P_COD_BAIRRO", OracleDbType.Int32,20, ParameterDirection.Input, Convert.ToInt32(Info.CodBairro))
                ,OracleDataAccess.CreateParameter("P_COD_CATEGORIA", OracleDbType.Varchar2,20, ParameterDirection.Input, Info.CodCategoria)
                ,OracleDataAccess.CreateParameter("P_IND_PUBLICO", OracleDbType.Varchar2,20, ParameterDirection.Input, Info.IndPublico)
                ,OracleDataAccess.CreateParameter("P_DSC_LATITUDE", OracleDbType.Varchar2,50, ParameterDirection.Input, Info.Latitude)
                ,OracleDataAccess.CreateParameter("P_DSC_LONGITUDE", OracleDbType.Varchar2,50, ParameterDirection.Input, Info.Longitude)
                ,OracleDataAccess.CreateParameter("P_DSC_CEP_DIGITAL", OracleDbType.Varchar2,50, ParameterDirection.Input, Info.CepDigital)
                };
                OracleDataAccess.ExecuteNonQuery("GEOSIGA.PKG_FSS_ENTIDADE.SP_INSERT", parametros, conn, trans);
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

        public void Alterar(EntidadeInfo Info)
        {
            OracleConnection conn = OracleDataAccess.GetOracleConnection();
            conn.Open();
            OracleTransaction trans = conn.BeginTransaction();

            try
            {
                OracleParameter[] parametros = new OracleParameter[] {
                OracleDataAccess.CreateParameter("P_ID", OracleDbType.Int32,50, ParameterDirection.Input, Convert.ToInt32(Info.ID))
                ,OracleDataAccess.CreateParameter("P_NOM_ENTIDADE", OracleDbType.Varchar2,250, ParameterDirection.Input, Info.NomEntidade)
                ,OracleDataAccess.CreateParameter("P_COD_LOGRADOURO", OracleDbType.Int32,20, ParameterDirection.Input, Convert.ToInt32(Info.CodLog))
                ,OracleDataAccess.CreateParameter("P_NUM_LOGRADOURO", OracleDbType.Int32,20, ParameterDirection.Input, Convert.ToInt32(Info.NumLog))
                ,OracleDataAccess.CreateParameter("P_COD_BAIRRO", OracleDbType.Int32,20, ParameterDirection.Input, Convert.ToInt32(Info.CodBairro))
                ,OracleDataAccess.CreateParameter("P_COD_CATEGORIA", OracleDbType.Int32,20, ParameterDirection.Input, Info.CodCategoria)
                ,OracleDataAccess.CreateParameter("P_IND_PUBLICO", OracleDbType.Int32,20, ParameterDirection.Input, Info.IndPublico)
                ,OracleDataAccess.CreateParameter("P_DSC_LATITUDE", OracleDbType.Varchar2,50, ParameterDirection.Input, Info.Latitude)
                ,OracleDataAccess.CreateParameter("P_DSC_LONGITUDE", OracleDbType.Varchar2,50, ParameterDirection.Input, Info.Longitude)
                ,OracleDataAccess.CreateParameter("P_DSC_CEP_DIGITAL", OracleDbType.Varchar2,50, ParameterDirection.Input, Info.CepDigital)
                };
                OracleDataAccess.ExecuteNonQuery("GEOSIGA.PKG_FSS_ENTIDADE.SP_UPDATE", parametros, conn, trans);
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

        public void Deletar(string pCodigo)
        {
            OracleConnection conn = OracleDataAccess.GetOracleConnection();
            conn.Open();
            OracleTransaction trans = conn.BeginTransaction();

            try
            {
                OracleParameter[] parametros = new OracleParameter[] {
                OracleDataAccess.CreateParameter("P_ID", OracleDbType.Int32, 500, ParameterDirection.Input, Convert.ToInt32(pCodigo))};
                OracleDataAccess.ExecuteNonQuery("GEOSIGA.PKG_FSS_ENTIDADE.SP_DELETE", parametros, conn, trans);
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

        public DataTable Listar()
        {
            OracleParameter[] parametros = new OracleParameter[] {
            OracleDataAccess.CreateParameter("P_FSS_ENTIDADE", OracleDbType.RefCursor, -1, ParameterDirection.Output, null)};
            DataTable dt = OracleDataAccess.ExecuteDataTable("GEOSIGA.PKG_FSS_ENTIDADE.SP_LIST", parametros);
            return dt;
        }
        public DataTable Pesquisar(string pCodigo)
        {
            OracleParameter[] parametros = new OracleParameter[] {
            OracleDataAccess.CreateParameter("P_NOME", OracleDbType.Varchar2, 150, ParameterDirection.Input,(pCodigo))
            ,OracleDataAccess.CreateParameter("P_FSS_ENTIDADE", OracleDbType.RefCursor, -1, ParameterDirection.Output, null)};
            DataTable dt = OracleDataAccess.ExecuteDataTable("GEOSIGA.PKG_FSS_ENTIDADE.SP_SEARCH", parametros);

            return dt;
        }

        public DataTable ListarCategorias()
        {
            OracleParameter[] parametros = new OracleParameter[]
            {
                OracleDataAccess.CreateParameter("P_FSS_ENTIDADE", OracleDbType.RefCursor, -1, ParameterDirection.Output, null)
            };
            DataTable dt = OracleDataAccess.ExecuteDataTable("GEOSIGA.PKG_FSS_ENTIDADE.SP_LIST_CATEGORIAS", parametros);

            return dt;
        }
        public DataTable Relatorio(string pCampos, string pNome, string pCodCategoria, string pIndPublico, string pCodBairro)
        {
            OracleParameter[] parametros = new OracleParameter[] {
                 OracleDataAccess.CreateParameter("P_CAMPOS", OracleDbType.Varchar2, 500, ParameterDirection.Input, pCampos)
                ,OracleDataAccess.CreateParameter("P_NOME", OracleDbType.Varchar2, 250, ParameterDirection.Input, TextoOuNull(pNome))
                ,OracleDataAccess.CreateParameter("P_COD_CATEGORIA", OracleDbType.Int32, 20, ParameterDirection.Input, NumeroOuNull(pCodCategoria))
                ,OracleDataAccess.CreateParameter("P_IND_PUBLICO", OracleDbType.Int32, 20, ParameterDirection.Input, NumeroOuNull(pIndPublico))
                ,OracleDataAccess.CreateParameter("P_COD_BAIRRO", OracleDbType.Int32, 20, ParameterDirection.Input, NumeroOuNull(pCodBairro))
                ,OracleDataAccess.CreateParameter("P_FSS_ENTIDADE", OracleDbType.RefCursor, -1, ParameterDirection.Output, null)};

            return OracleDataAccess.ExecuteDataTable("GEOSIGA.PKG_FSS_ENTIDADE.SP_RELATORIO", parametros);
        }               

        /// <summary>String vazia vira NULL (a SP trata NULL como "sem filtro").</summary>
        private static object TextoOuNull(string valor)
        {
            return string.IsNullOrWhiteSpace(valor) ? (object)DBNull.Value : valor.Trim();
        }

        /// <summary>Número vazio/inválido vira NULL. Diferente do ToInt(), que devolve 0.</summary>
        private static object NumeroOuNull(string valor)
        {
            int numero;
            return int.TryParse((valor ?? "").Trim(), out numero) ? (object)numero : (object)DBNull.Value;
        }


    }
}