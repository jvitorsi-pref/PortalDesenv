using Oracle.ManagedDataAccess.Client;
using Oracle.ManagedDataAccess.Types;
using PortalSiga.Model.AreaRestrita.Defis;
using PortalSiga.OracleDAL;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;

namespace PortalSiga.OracleDAL.AreaRestrita.Defis
{
    public class EquipamentosDAL
    {
        public EquipamentosInfo Selecionar(string pCodigo)
        {
            OracleParameter[] parametros = new OracleParameter[] {
            OracleDataAccess.CreateParameter("P_ID", OracleDbType.Int32, 20, ParameterDirection.Input, Convert.ToInt32(pCodigo))
            ,OracleDataAccess.CreateParameter("P_DEFIS_EQUIPAMENTO", OracleDbType.RefCursor, -1, ParameterDirection.Output, null)};
            DataTable dt = OracleDataAccess.ExecuteDataTable("GEOSIGA.PKG_DEFIS_EQUIPAMENTO.SP_SELECT", parametros);

            if (dt.Rows.Count > 0)
            {
                DataRow dr = dt.Rows[0];
                return new EquipamentosInfo(dr["ID"].ToString()
                                          , dr["NOM_EQUIPAMENTO"].ToString()
                                          , dr["DSC_EQUIPAMENTO"].ToString()
                                          , dr["COD_LOGRADOURO"].ToString()
                                          , dr["NOM_LOGRADOURO"].ToString()
                                          , dr["NUM_LOGRADOURO"].ToString()
                                          , dr["COD_BAIRRO"].ToString()
                                          , dr["NUM_TELEFONES"].ToString()
                                          , dr["DSC_HORARIO_ATENDIM"].ToString()
                                          , dr["DSC_EMAIL"].ToString()
                                          , dr["DSC_LEGISLACAO"].ToString()
                                          , dr["DSC_REQUISITOS"].ToString()
                                          , dr["URL_FORM_CADASTRO"].ToString()
                                          , dr["DSC_LATITUDE"].ToString()
                                          , dr["DSC_LONGITUDE"].ToString()
                                          , null);
            }
            else
            {
                return null;
            }
        }
        public void Incluir(EquipamentosInfo Info)
        {
            try
            {
                OracleParameter[] parametros = new OracleParameter[] {
                 OracleDataAccess.CreateParameter("P_NOM_EQUIPAMENTO", OracleDbType.Varchar2,254, ParameterDirection.Input, Info.NomEquipamento)
                ,OracleDataAccess.CreateParameter("P_DSC_EQUIPAMENTO", OracleDbType.Varchar2,254, ParameterDirection.Input, Info.DscEquipamento)
                ,OracleDataAccess.CreateParameter("P_COD_LOGRADOURO", OracleDbType.Int32,20, ParameterDirection.Input, Convert.ToInt32(Info.CodLogradouro))
                ,OracleDataAccess.CreateParameter("P_NUM_LOGRADOURO", OracleDbType.Int32,20, ParameterDirection.Input, Convert.ToInt32(Info.NumLogradouro))
                ,OracleDataAccess.CreateParameter("P_COD_BAIRRO", OracleDbType.Int32,20, ParameterDirection.Input,Convert.ToInt32(Info.CodBairro))
                ,OracleDataAccess.CreateParameter("P_NUM_TELEFONES", OracleDbType.Varchar2,254, ParameterDirection.Input, Info.NumTelefones)
                ,OracleDataAccess.CreateParameter("P_DSC_HORARIO_ATENDIM", OracleDbType.Varchar2,254, ParameterDirection.Input, Info.DscHorarioAtendim)
                ,OracleDataAccess.CreateParameter("P_DSC_EMAIL", OracleDbType.Varchar2,254, ParameterDirection.Input, Info.DscEmail)
                ,OracleDataAccess.CreateParameter("P_DSC_LEGISLACAO", OracleDbType.Varchar2,254, ParameterDirection.Input, Info.DscLegislacao)
                ,OracleDataAccess.CreateParameter("P_DSC_REQUISITOS", OracleDbType.Varchar2,254, ParameterDirection.Input, Info.DscRequisitos)
                ,OracleDataAccess.CreateParameter("P_URL_FORM_CADASTRO", OracleDbType.Varchar2,254, ParameterDirection.Input, Info.UrlFormCadastro)
                ,OracleDataAccess.CreateParameter("P_DSC_LATITUDE", OracleDbType.Varchar2,50, ParameterDirection.Input, Info.Latitude)
                ,OracleDataAccess.CreateParameter("P_DSC_LONGITUDE", OracleDbType.Varchar2,50, ParameterDirection.Input, Info.Longitude)
                ,OracleDataAccess.CreateParameter("P_TPO_GEOMETRIA", OracleDbType.Varchar2, 150, ParameterDirection.Input,Info.TipoGeometria)};
                DataTable dt = OracleDataAccess.ExecuteDataTable("GEOSIGA.PKG_DEFIS_EQUIPAMENTO.SP_INSERT", parametros);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        public void Alterar(EquipamentosInfo Info)
        {
            OracleConnection conn = OracleDataAccess.GetOracleConnection();
            conn.Open();
            OracleTransaction trans = conn.BeginTransaction();

            try
            {
                OracleParameter[] parametros = new OracleParameter[] {
                OracleDataAccess.CreateParameter("P_ID", OracleDbType.Int32,20, ParameterDirection.Input, Convert.ToInt32(Info.Id))
                ,OracleDataAccess.CreateParameter("P_NOM_EQUIPAMENTO", OracleDbType.Varchar2,254, ParameterDirection.Input, Info.NomEquipamento)
                ,OracleDataAccess.CreateParameter("P_DSC_EQUIPAMENTO", OracleDbType.Varchar2,254, ParameterDirection.Input, Info.DscEquipamento)
                ,OracleDataAccess.CreateParameter("P_COD_LOGRADOURO", OracleDbType.Int32,20, ParameterDirection.Input, Convert.ToInt32(Info.CodLogradouro))
                ,OracleDataAccess.CreateParameter("P_NUM_LOGRADOURO", OracleDbType.Int32,20, ParameterDirection.Input, Convert.ToInt32(Info.NumLogradouro))
                ,OracleDataAccess.CreateParameter("P_COD_BAIRRO", OracleDbType.Int32,20, ParameterDirection.Input,Convert.ToInt32(Info.CodBairro))
                ,OracleDataAccess.CreateParameter("P_NUM_TELEFONES", OracleDbType.Varchar2,254, ParameterDirection.Input, Info.NumTelefones)
                ,OracleDataAccess.CreateParameter("P_DSC_HORARIO_ATENDIM", OracleDbType.Varchar2,254, ParameterDirection.Input, Info.DscHorarioAtendim)
                ,OracleDataAccess.CreateParameter("P_DSC_EMAIL", OracleDbType.Varchar2,254, ParameterDirection.Input, Info.DscEmail)
                ,OracleDataAccess.CreateParameter("P_DSC_LEGISLACAO", OracleDbType.Varchar2,254, ParameterDirection.Input, Info.DscLegislacao)
                ,OracleDataAccess.CreateParameter("P_DSC_REQUISITOS", OracleDbType.Varchar2,254, ParameterDirection.Input, Info.DscRequisitos)
                ,OracleDataAccess.CreateParameter("P_URL_FORM_CADASTRO", OracleDbType.Varchar2,254, ParameterDirection.Input, Info.UrlFormCadastro)
                ,OracleDataAccess.CreateParameter("P_DSC_LATITUDE", OracleDbType.Varchar2,50, ParameterDirection.Input, Info.Latitude)
                ,OracleDataAccess.CreateParameter("P_DSC_LONGITUDE", OracleDbType.Varchar2,50, ParameterDirection.Input, Info.Longitude)
                ,OracleDataAccess.CreateParameter("P_TPO_GEOMETRIA", OracleDbType.Varchar2, 150, ParameterDirection.Input,Info.TipoGeometria)};
                OracleDataAccess.ExecuteNonQuery("GEOSIGA.PKG_DEFIS_EQUIPAMENTO.SP_UPDATE", parametros, conn, trans);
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
            OracleDataAccess.CreateParameter("P_DEFIS_EQUIPAMENTO", OracleDbType.RefCursor, -1, ParameterDirection.Output, null)};
            DataTable dt = OracleDataAccess.ExecuteDataTable("GEOSIGA.PKG_DEFIS_EQUIPAMENTO.SP_LIST", parametros);
            return dt;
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
                OracleDataAccess.ExecuteNonQuery("GEOSIGA.PKG_DEFIS_EQUIPAMENTO.SP_DELETE", parametros, conn, trans);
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
    } 
}