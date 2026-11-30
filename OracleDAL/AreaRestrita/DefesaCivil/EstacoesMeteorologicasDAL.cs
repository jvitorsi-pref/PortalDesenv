using Oracle.ManagedDataAccess.Client;
using PortalSiga.Model.AreaRestrita.DefesaCivil;
using PortalSiga.OracleDAL;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;

namespace PortalSiga.OracleDAL.AreaRestrita.DefesaCivil
{
    public class EstacoesMeteorologicasDAL
    {
        public EstacoesMeteorologicasInfo Selecionar(string pCodigo)
        {
            OracleParameter[] parametros = new OracleParameter[]
            {
                OracleDataAccess.CreateParameter("P_ID", OracleDbType.Int32, 20,ParameterDirection.Input, Convert.ToInt32(pCodigo))
                ,OracleDataAccess.CreateParameter("P_DCI_ESTACOES_METEOR", OracleDbType.RefCursor, -1, ParameterDirection.Output, null)
            };
            DataTable dt = OracleDataAccess.ExecuteDataTable("GEOSIGA.PKG_DCI_ESTACOES_METEOR.SP_SELECT", parametros);

            if (dt.Rows.Count > 0)
            {
                DataRow dr = dt.Rows[0];
                return new EstacoesMeteorologicasInfo(dr["ID"].ToString()
                                                   , dr["NOM_EQUIPAMENTO"].ToString()
                                                   , dr["NOM_LOCALIZACAO"].ToString()
                                                   , dr["LINK_ACESSO"].ToString()
                                                   , dr["COD_SETOR"].ToString()
                                                   , dr["COD_QUADRA"].ToString()
                                                   , dr["COD_LOTE"].ToString()
                                                   , dr["COD_LOGRADOURO"].ToString()
                                                   , dr["NOM_LOGRADOURO"].ToString()
                                                   , dr["NUM_LOGRADOURO"].ToString()
                                                   , dr["COD_BAIRRO"].ToString()
                                                   , dr["ID_TIPO"].ToString()
                                                   , dr["DSC_LATITUDE"].ToString()
                                                   , dr["DSC_LONGITUDE"].ToString()
                                                   , dr["MEASURE"].ToString()
                                                   , null);
            }
            else
            {
                return null;
            }
        }

        public void Incluir(EstacoesMeteorologicasInfo Info)
        {
            OracleConnection conn = OracleDataAccess.GetOracleConnection();
            conn.Open();
            OracleTransaction trans = conn.BeginTransaction();

            try
            {
                OracleParameter[] parametros = new OracleParameter[]
                {
                    OracleDataAccess.CreateParameter("P_NOM_EQUIPAMENTO", OracleDbType.Varchar2, 254, ParameterDirection.Input, Info.NomEquipamento),
                    OracleDataAccess.CreateParameter("P_NOM_LOCALIZACAO", OracleDbType.Varchar2, 254, ParameterDirection.Input, Info.NomLocalizacao),
                    OracleDataAccess.CreateParameter("P_LINK_ACESSO", OracleDbType.Varchar2, 254, ParameterDirection.Input, Info.LinkAcesso),
                    OracleDataAccess.CreateParameter("P_COD_SETOR", OracleDbType.Int32, 20, ParameterDirection.Input, Convert.ToInt32(Info.CodSetor)),
                    OracleDataAccess.CreateParameter("P_COD_QUADRA", OracleDbType.Int32, 20, ParameterDirection.Input, Convert.ToInt32(Info.CodQuadra)),
                    OracleDataAccess.CreateParameter("P_COD_LOTE", OracleDbType.Int32, 20, ParameterDirection.Input, Convert.ToInt32(Info.CodLote)),
                    OracleDataAccess.CreateParameter("P_COD_LOGRADOURO", OracleDbType.Int32, 20, ParameterDirection.Input, Convert.ToInt32(Info.CodLogradouro)),
                    OracleDataAccess.CreateParameter("P_NUM_LOGRADOURO", OracleDbType.Int32, 20, ParameterDirection.Input, Convert.ToInt32(Info.NumLogradouro)),
                    OracleDataAccess.CreateParameter("P_COD_BAIRRO", OracleDbType.Int32, 20, ParameterDirection.Input, Convert.ToInt32(Info.CodBairro)),
                    OracleDataAccess.CreateParameter("P_ID_TIPO", OracleDbType.Int32, 20, ParameterDirection.Input, Convert.ToInt32(Info.IdTipo)),
                    OracleDataAccess.CreateParameter("P_DSC_LATITUDE", OracleDbType.Varchar2, 50, ParameterDirection.Input, Info.DscLatitude),
                    OracleDataAccess.CreateParameter("P_DSC_LONGITUDE", OracleDbType.Varchar2, 50, ParameterDirection.Input, Info.DscLongitude),
                    OracleDataAccess.CreateParameter("P_MEASURE", OracleDbType.BinaryFloat, 50, ParameterDirection.Input, Info.DscMedida),
                    OracleDataAccess.CreateParameter("P_TPO_GEOMETRIA", OracleDbType.Varchar2, 50, ParameterDirection.Input, Info.TpoGeometria)
                 };

                OracleDataAccess.ExecuteNonQuery("GEOSIGA.PKG_DCI_ESTACOES_METEOR.SP_INSERT", parametros, conn, trans);
                trans.Commit();
            }
            catch (Exception)
            {
                trans.Rollback();
                throw;
            }
            finally
            {
                conn.Close();
                conn.Dispose();
            }
        }


        public void Alterar(EstacoesMeteorologicasInfo Info)
        {
            OracleConnection conn = OracleDataAccess.GetOracleConnection();
            conn.Open();
            OracleTransaction trans = conn.BeginTransaction();

            try
            {
                OracleParameter[] parametros = new OracleParameter[]
                {
                    OracleDataAccess.CreateParameter("P_ID", OracleDbType.Int32, 20, ParameterDirection.Input, Convert.ToInt32(Info.Id)),
                    OracleDataAccess.CreateParameter("P_NOM_EQUIPAMENTO", OracleDbType.Varchar2, 254, ParameterDirection.Input, Info.NomEquipamento),
                    OracleDataAccess.CreateParameter("P_NOM_LOCALIZACAO", OracleDbType.Varchar2, 254, ParameterDirection.Input, Info.NomLocalizacao),
                    OracleDataAccess.CreateParameter("P_LINK_ACESSO", OracleDbType.Varchar2, 254, ParameterDirection.Input, Info.LinkAcesso),
                    OracleDataAccess.CreateParameter("P_COD_SETOR", OracleDbType.Int32, 20, ParameterDirection.Input, Convert.ToInt32(Info.CodSetor)),
                    OracleDataAccess.CreateParameter("P_COD_QUADRA", OracleDbType.Int32, 20, ParameterDirection.Input, Convert.ToInt32(Info.CodQuadra)),
                    OracleDataAccess.CreateParameter("P_COD_LOTE", OracleDbType.Int32, 20, ParameterDirection.Input, Convert.ToInt32(Info.CodLote)),
                    OracleDataAccess.CreateParameter("P_COD_LOGRADOURO", OracleDbType.Int32, 20, ParameterDirection.Input, Convert.ToInt32(Info.CodLogradouro)),
                    OracleDataAccess.CreateParameter("P_NUM_LOGRADOURO", OracleDbType.Int32, 20, ParameterDirection.Input, Convert.ToInt32(Info.NumLogradouro)),
                    OracleDataAccess.CreateParameter("P_COD_BAIRRO", OracleDbType.Int32, 20, ParameterDirection.Input, Convert.ToInt32(Info.CodBairro)),
                    OracleDataAccess.CreateParameter("P_ID_TIPO", OracleDbType.Int32, 20, ParameterDirection.Input, Convert.ToInt32(Info.IdTipo)),
                    OracleDataAccess.CreateParameter("P_DSC_LATITUDE", OracleDbType.Varchar2, 50, ParameterDirection.Input, Info.DscLatitude),
                    OracleDataAccess.CreateParameter("P_DSC_LONGITUDE", OracleDbType.Varchar2, 50, ParameterDirection.Input, Info.DscLongitude),
                    OracleDataAccess.CreateParameter("P_MEASURE", OracleDbType.BinaryFloat, 50, ParameterDirection.Input, Info.DscMedida),
                    OracleDataAccess.CreateParameter("P_TPO_GEOMETRIA", OracleDbType.Varchar2, 50, ParameterDirection.Input, Info.TpoGeometria)
                };
                OracleDataAccess.ExecuteNonQuery("GEOSIGA.PKG_DCI_ESTACOES_METEOR.SP_UPDATE", parametros, conn, trans);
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
                OracleParameter[] parametros = new OracleParameter[]
                {
                OracleDataAccess.CreateParameter("P_ID", OracleDbType.Int32, 20, ParameterDirection.Input, Convert.ToInt32(pCodigo))
                };
                OracleDataAccess.ExecuteNonQuery("GEOSIGA.PKG_DCI_ESTACOES_METEOR.SP_DELETE", parametros, conn, trans);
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

        public DataTable Pesquisar(string pCodigo)
        {
            OracleParameter[] parametros = new OracleParameter[]
            {
            OracleDataAccess.CreateParameter("P_NOME", OracleDbType.Varchar2, 150, ParameterDirection.Input, (pCodigo))
            ,OracleDataAccess.CreateParameter("P_DCI_ESTACOES_METEOR", OracleDbType.RefCursor, -1, ParameterDirection.Output, null)
            };
            DataTable dt = OracleDataAccess.ExecuteDataTable("GEOSIGA.PKG_DCI_ESTACOES_METEOR.SP_SEARCH", parametros);

            return dt;
        }

        public DataTable Listar()
        {
            OracleParameter[] parametros = new OracleParameter[]
            {
            OracleDataAccess.CreateParameter("P_DCI_ESTACOES_METEOR", OracleDbType.RefCursor, -1, ParameterDirection.Output, null)
            };
            DataTable dt = OracleDataAccess.ExecuteDataTable("GEOSIGA.PKG_DCI_ESTACOES_METEOR.SP_LIST", parametros);
            return dt;
        }

        public DataTable ComboTipo()
        {
            OracleParameter[] parametros = new OracleParameter[] {
            OracleDataAccess.CreateParameter("P_DCI_ESTACOES_METEOR", OracleDbType.RefCursor,-1,ParameterDirection.Output ,null)};
            return OracleDataAccess.ExecuteDataTable("GEOSIGA.PKG_DCI_ESTACOES_METEOR.SP_COMBO", parametros);
        }
    }
}