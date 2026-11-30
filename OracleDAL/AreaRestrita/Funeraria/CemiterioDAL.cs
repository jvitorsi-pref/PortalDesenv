using Oracle.ManagedDataAccess.Client;
using PortalSiga.Model.AreaRestrita.Funeraria;
using PortalSiga.OracleDAL;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;

namespace PortalSiga.OracleDAL.AreaRestrita.Funeraria
{   
    public class CemiterioDAL
    {
        public CemiterioInfo Selecionar(string pCodigo)
        {
            OracleParameter[] parametros = new OracleParameter[]
           {OracleDataAccess.CreateParameter("P_ID", OracleDbType.Int32,20,ParameterDirection.Input,Convert.ToInt32(pCodigo))
            ,OracleDataAccess.CreateParameter("P_SFU_CEMITERIO",OracleDbType.RefCursor, -1,ParameterDirection.Output, null)};
           DataTable dt = OracleDataAccess.ExecuteDataTable("GEOSIGA.PKG_SFU_CEMITERIO.SP_SELECT", parametros);

            if (dt.Rows.Count > 0)
            {

                DataRow dr = dt.Rows[0];
                return new CemiterioInfo(dr["ID"].ToString()
                                        , dr["NOM_CEMITERIO"].ToString()
                                        , dr["NOM_POPULAR"].ToString()
                                        , dr["DSC_ENDERECO"].ToString()
                                        , dr["NUM_TELEFONE"].ToString()
                                        , dr["TIP_CEMITERIO"].ToString()
                                        , dr["DSC_HORARIO"].ToString()
                                        , dr["DSC_EMAIL"].ToString()
                                        , dr["COD_BAIRRO"].ToString()
                                        , dr["COD_LOGRADOURO"].ToString()
                                        , dr["NUM_LOGRADOURO"].ToString()
                                        , dr["DSC_LATITUDE"].ToString()
                                        , dr["DSC_LONGITUDE"].ToString()
                                        , dr["NOM_LOGRADOURO"].ToString()
                                        , null);
            }
            else
            {
                return null;    
            }
        
        }
        public void Incluir(CemiterioInfo Info)
        {
            OracleConnection conn = OracleDataAccess.GetOracleConnection();
            conn.Open();
            OracleTransaction transacao = conn.BeginTransaction();

            try
            {
                OracleParameter[] parametros = new OracleParameter[] {
                         OracleDataAccess.CreateParameter("P_NOM_CEMITERIO",    OracleDbType.Varchar2,254,  ParameterDirection.Input, Info.NomCemiterio)
                        ,OracleDataAccess.CreateParameter("P_NOM_POPULAR",      OracleDbType.Varchar2,120,  ParameterDirection.Input, Info.NomPopular)
                        ,OracleDataAccess.CreateParameter("P_DSC_ENDERECO",     OracleDbType.Varchar2,120,  ParameterDirection.Input,Info.DscEndereco)
                        ,OracleDataAccess.CreateParameter("P_NUM_TELEFONE",     OracleDbType.Varchar2,30,   ParameterDirection.Input, Info.NumTelefone)
                        ,OracleDataAccess.CreateParameter("P_TIP_CEMITERIO",    OracleDbType.Varchar2,30,   ParameterDirection.Input, Info.TipCemiterio)
                        ,OracleDataAccess.CreateParameter("P_DSC_HORARIO",      OracleDbType.Varchar2,20,   ParameterDirection.Input, Info.DscHorario)
                        ,OracleDataAccess.CreateParameter("P_DSC_EMAIL",        OracleDbType.Varchar2,80,   ParameterDirection.Input,Info.DscEmail)
                        ,OracleDataAccess.CreateParameter("P_COD_BAIRRO",       OracleDbType.Int32, 100,    ParameterDirection.Input,Convert.ToInt32 (Info.CodBairro))
                        ,OracleDataAccess.CreateParameter("P_COD_LOGRADOURO",   OracleDbType.Int32, 100,    ParameterDirection.Input, Convert.ToInt32(Info.CodLogradouro))
                        ,OracleDataAccess.CreateParameter("P_NUM_LOGRADOURO",   OracleDbType.Int32, 100,    ParameterDirection.Input, Convert.ToInt32(Info.NumLogradouro))
                        ,OracleDataAccess.CreateParameter("P_DSC_LATITUDE",     OracleDbType.Varchar2, 50,  ParameterDirection.Input, Info.DscLatitude)
                        ,OracleDataAccess.CreateParameter("P_DSC_LONGITUDE",    OracleDbType.Varchar2, 50,  ParameterDirection.Input, Info.DscLongitude)
                        ,OracleDataAccess.CreateParameter("P_NOM_LOGRADOURO",   OracleDbType.Varchar2, 200, ParameterDirection.Input,Info.NomLogradouro)
                        ,OracleDataAccess.CreateParameter("P_TPO_GEOMETRIA",    OracleDbType.Varchar2, 50,  ParameterDirection.Input, Info.TpoGeometria)};
                OracleDataAccess.ExecuteNonQuery("GEOSIGA.PKG_SFU_CEMITERIO.SP_INSERT", parametros, conn, transacao);
                transacao.Commit();
            }
            catch (Exception ex)
            {
                transacao.Rollback();
                throw ex;
            }
            finally
            {
                conn.Close();
                conn.Dispose();
            }

        }
        public void Alterar(CemiterioInfo Info)
        {
            OracleConnection conn = OracleDataAccess.GetOracleConnection();
            conn.Open();
            OracleTransaction transacao = conn.BeginTransaction();

            try
            {
                OracleParameter[] parametros = new OracleParameter[] {
                        OracleDataAccess.CreateParameter("P_ID",OracleDbType.Int32,150, ParameterDirection.Input, Convert.ToInt32(Info.ID))
                        ,OracleDataAccess.CreateParameter("P_NOM_CEMITERIO",    OracleDbType.Varchar2,254, ParameterDirection.Input, Info.NomCemiterio)
                        ,OracleDataAccess.CreateParameter("P_NOM_POPULAR",      OracleDbType.Varchar2,120,     ParameterDirection.Input, Info.NomPopular)
                        ,OracleDataAccess.CreateParameter("P_DSC_ENDERECO",     OracleDbType.Varchar2,120, ParameterDirection.Input,Info.DscEndereco)
                        ,OracleDataAccess.CreateParameter("P_NUM_TELEFONE",     OracleDbType.Varchar2,30,     ParameterDirection.Input, Info.NumTelefone)
                        ,OracleDataAccess.CreateParameter("P_TIP_CEMITERIO",    OracleDbType.Varchar2,30,  ParameterDirection.Input, Info.TipCemiterio)
                        ,OracleDataAccess.CreateParameter("P_DSC_HORARIO",      OracleDbType.Varchar2,20,      ParameterDirection.Input, Info.DscHorario)
                        ,OracleDataAccess.CreateParameter("P_DSC_EMAIL",        OracleDbType.Varchar2,80,  ParameterDirection.Input,Info.DscEmail)
                        ,OracleDataAccess.CreateParameter("P_COD_BAIRRO",       OracleDbType.Int32, 100,    ParameterDirection.Input,Convert.ToInt32 (Info.CodBairro))
                        ,OracleDataAccess.CreateParameter("P_COD_LOGRADOURO",   OracleDbType.Int32, 100,    ParameterDirection.Input, Convert.ToInt32(Info.CodLogradouro))
                        ,OracleDataAccess.CreateParameter("P_NUM_LOGRADOURO",   OracleDbType.Int32, 100,    ParameterDirection.Input, Convert.ToInt32(Info.NumLogradouro))
                        ,OracleDataAccess.CreateParameter("P_DSC_LATITUDE",     OracleDbType.Varchar2, 50, ParameterDirection.Input, Info.DscLatitude)
                        ,OracleDataAccess.CreateParameter("P_DSC_LONGITUDE",    OracleDbType.Varchar2, 50, ParameterDirection.Input, Info.DscLongitude)
                        ,OracleDataAccess.CreateParameter("P_NOM_LOGRADOURO",   OracleDbType.Varchar2, 200,    ParameterDirection.Input,Info.NomLogradouro)
                        ,OracleDataAccess.CreateParameter("P_TPO_GEOMETRIA",    OracleDbType.Varchar2, 50, ParameterDirection.Input, Info.TpoGeometria)};
                OracleDataAccess.ExecuteNonQuery("GEOSIGA.PKG_SFU_CEMITERIO.SP_UPDATE", parametros, conn, transacao);
                transacao.Commit();
            }
            catch (Exception ex)
            {
                transacao.Rollback();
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
            OracleTransaction transacao = conn.BeginTransaction();

            try
            {
                OracleParameter[] parametros = new OracleParameter[] {
                OracleDataAccess.CreateParameter("P_ID", OracleDbType.Int32, 500, ParameterDirection.Input, Convert.ToInt32(pCodigo))};
                OracleDataAccess.ExecuteNonQuery("GEOSIGA.PKG_SFU_CEMITERIO.SP_DELETE", parametros, conn, transacao);
                transacao.Commit();
            }
            catch (Exception ex)
            {
                transacao.Rollback();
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
                    OracleDataAccess.CreateParameter("P_SFU_CEMITERIO", OracleDbType.RefCursor, -1, ParameterDirection.Output, null)};
            DataTable dt = OracleDataAccess.ExecuteDataTable("GEOSIGA.PKG_SFU_CEMITERIO.SP_LIST", parametros);
            return dt;
        }
        public DataTable Pesquisar(string pCodigo)
        {
            OracleParameter[] parametros = new OracleParameter[] {
            OracleDataAccess.CreateParameter("P_NOM_CEMITERIO", OracleDbType.Varchar2, 150, ParameterDirection.Input,(pCodigo))
            ,OracleDataAccess.CreateParameter("P_SFU_CEMITERIO", OracleDbType.RefCursor, -1, ParameterDirection.Output, null)};
            DataTable dt = OracleDataAccess.ExecuteDataTable("GEOSIGA.PKG_SFU_CEMITERIO.SP_SEARCH", parametros);

            return dt;
        }
        public DataTable Relatorio(string pNomCemiterio, string pNomPopular)
        {
            OracleParameter[] parametros = new OracleParameter[] {
            OracleDataAccess.CreateParameter("P_NOM_CEMITERIO", OracleDbType.Varchar2, 500, ParameterDirection.Input, pNomCemiterio)
            ,OracleDataAccess.CreateParameter("P_NOM_POPULAR", OracleDbType.Varchar2, 500, ParameterDirection.Input, pNomPopular)
            ,OracleDataAccess.CreateParameter("P_SFU_CEMITERIO", OracleDbType.RefCursor, -1, ParameterDirection.Output, null)};
            DataTable dt = OracleDataAccess.ExecuteDataTable("GEOSIGA.PKG_SFU_CEMITERIO.SP_RELATORIO", parametros);

            return dt;
        }


    }
}