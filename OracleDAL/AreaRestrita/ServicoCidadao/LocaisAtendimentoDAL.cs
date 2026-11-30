using Oracle.ManagedDataAccess.Client;
using System;
using PortalSiga.OracleDAL;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using PortalSiga.Model.AreaRestrita.ServicoCidadao;

namespace PortalSiga.OracleDAL.AreaRestrita.ServicoCidadao
{
    public class LocaisAtendimentoDAL
    {
        public LocaisAtendimentoInfo Selecionar(string pCodigo)
        {
            OracleParameter[] parametros = new OracleParameter[]
            {
              OracleDataAccess.CreateParameter("P_ID", OracleDbType.Int32,20,ParameterDirection.Input,Convert.ToInt32(pCodigo))
              ,OracleDataAccess.CreateParameter("P_PCA_ATEND_EQUIPAMENTO",OracleDbType.RefCursor, -1,ParameterDirection.Output, null)};
            DataTable dt = OracleDataAccess.ExecuteDataTable("GEOSIGA.PKG_PCA_ATEND_EQUIPAMENTO.SP_SELECT", parametros);

            if (dt.Rows.Count > 0)
            {
                DataRow dr = dt.Rows[0];
                return new LocaisAtendimentoInfo(dr["ID"].ToString()
                                    , dr["NOM_EQUIPAMENTO"].ToString()
                                    , dr["DSC_ENDERECO"].ToString()
                                    , dr["DSC_COMPLEMENTO"].ToString()
                                    , dr["NOM_BAIRRO"].ToString()
                                    , dr["NUM_TELEFONE0800"].ToString()     
                                    , dr["DSC_HORARIO_ATENDIM"].ToString()
                                    , dr["DSC_INFORMACAO_COMPL"].ToString()
                                    , dr["DSC_LINK_PORTAL_SERV_CID"].ToString()
                                    , dr["DSC_LINK_GUIA_SERV"].ToString()
                                    , dr["NUM_FONE_FACIL"].ToString()
                                    , null
                                    , dr["NUM_CEP"].ToString()
                                    , dr["COD_SETOR"].ToString()
                                    , dr["COD_QUADRA"].ToString()
                                    , dr["COD_LOTE"].ToString()
                                    , dr["COD_BAIRRO"].ToString()
                                    , dr["IND_ATIVO"].ToString()
                                    , dr["COD_LOGRADOURO"].ToString()
                                    , dr["NUM_LOGRADOURO"].ToString()
                                    , dr["DSC_LATITUDE"].ToString()
                                    , dr["DSC_LONGITUDE"].ToString()
                                   , null);
            }

            else
            {
                return null;
            }
        }
        public void Incluir(LocaisAtendimentoInfo Info)
        {
            OracleConnection conn = OracleDataAccess.GetOracleConnection();
            conn.Open();
            OracleTransaction transacao = conn.BeginTransaction();

            try
            {
                OracleParameter[] parametros = new OracleParameter[] {
                    OracleDataAccess.CreateParameter("P_NOM_EQUIPAMENTO", OracleDbType.Varchar2,150, ParameterDirection.Input, Info.NomEquipamento)
                ,OracleDataAccess.CreateParameter("P_DSC_ENDERECO", OracleDbType.Varchar2,150, ParameterDirection.Input, Info.DscEndereco)
                ,OracleDataAccess.CreateParameter("P_DSC_COMPLEMENTO", OracleDbType.Varchar2,30, ParameterDirection.Input, Info.DscComplemento)
                ,OracleDataAccess.CreateParameter("P_NOM_BAIRRO", OracleDbType.Varchar2,50, ParameterDirection.Input, Info.NomBairro)
                ,OracleDataAccess. CreateParameter("P_NUM_TELEFONE0800", OracleDbType.Varchar2,20, ParameterDirection.Input, Info.NumTelefone0800)
                ,OracleDataAccess.CreateParameter("P_DSC_HORARIO_ATENDIM", OracleDbType.Varchar2,254, ParameterDirection.Input, Info.DscHorarioAtendim)
                ,OracleDataAccess.CreateParameter("P_DSC_INFORMACAO_COMPL", OracleDbType.Varchar2,254, ParameterDirection.Input,Info.DscInformacaoCompl)
                ,OracleDataAccess.CreateParameter("P_DSC_LINK_PORTAL_SERV_CID", OracleDbType.Varchar2, 150, ParameterDirection.Input,Info.DscLinkPortalServCid)
                ,OracleDataAccess.CreateParameter("P_DSC_LINK_GUIA_SERV  ", OracleDbType.Varchar2, 150, ParameterDirection.Input,Info.DscLinkGuiaServ)
                ,OracleDataAccess.CreateParameter("P_NUM_FONE_FACIL", OracleDbType.Varchar2, 5, ParameterDirection.Input,Info.NumFoneFacil)
                ,OracleDataAccess.CreateParameter("P_NUM_NUMERO", OracleDbType.Int32, 10, ParameterDirection.Input,Convert.ToInt32 (Info.NumNumero))
                ,OracleDataAccess.CreateParameter("P_NUM_CEP", OracleDbType.Int32, 20, ParameterDirection.Input,Convert.ToInt32 (Info.NumCep))
                ,OracleDataAccess.CreateParameter("P_COD_SETOR", OracleDbType.Int32, 20, ParameterDirection.Input,Convert.ToInt32 (Info.CodSetor))
                ,OracleDataAccess.CreateParameter("P_COD_QUADRA", OracleDbType.Int32, 20, ParameterDirection.Input,Convert.ToInt32 (Info.CodQuadra))
                ,OracleDataAccess.CreateParameter("P_COD_LOTE", OracleDbType.Int32, 20, ParameterDirection.Input,Convert.ToInt32 (Info.CodLote))
                ,OracleDataAccess.CreateParameter("P_COD_BAIRRO", OracleDbType.Int32, 20, ParameterDirection.Input,Convert.ToInt32 (Info.CodBairro))
                ,OracleDataAccess.CreateParameter("P_IND_ATIVO", OracleDbType.Varchar2, 6, ParameterDirection.Input, Info.IndAtivo)
                ,OracleDataAccess.CreateParameter("P_COD_LOGRADOURO", OracleDbType.Int32, 20, ParameterDirection.Input, Convert.ToInt32(Info.CodLogradouro))
                ,OracleDataAccess.CreateParameter("P_NUM_LOGRADOURO", OracleDbType.Int32, 20, ParameterDirection.Input, Convert.ToInt32(Info.NumLogradouro))
                ,OracleDataAccess.CreateParameter("P_DSC_LATITUDE", OracleDbType.Varchar2, 50, ParameterDirection.Input, Info.DscLatitude)
                ,OracleDataAccess.CreateParameter("P_DSC_LONGITUDE", OracleDbType.Varchar2, 50, ParameterDirection.Input, Info.DscLongitude)
                ,OracleDataAccess.CreateParameter("P_TPO_GEOMETRIA", OracleDbType.Varchar2, 50, ParameterDirection.Input, Info.TpoGeometria)};
                OracleDataAccess.ExecuteNonQuery("GEOSIGA.PKG_PCA_ATEND_EQUIPAMENTO.SP_INSERT", parametros, conn, transacao);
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
        public void Alterar(LocaisAtendimentoInfo Info)
        {
            OracleConnection conn = OracleDataAccess.GetOracleConnection();
            conn.Open();
            OracleTransaction transacao = conn.BeginTransaction();

            try
            {
                OracleParameter[] parametros = new OracleParameter[] {
                     OracleDataAccess.CreateParameter("P_ID",OracleDbType.Int32,150, ParameterDirection.Input, Convert.ToInt32(Info.ID))
                    ,OracleDataAccess.CreateParameter("P_NOM_EQUIPAMENTO", OracleDbType.Varchar2,150, ParameterDirection.Input, Info.NomEquipamento)
                    ,OracleDataAccess.CreateParameter("P_DSC_ENDERECO", OracleDbType.Varchar2,150, ParameterDirection.Input, Info.DscEndereco)
                    ,OracleDataAccess.CreateParameter("P_DSC_COMPLEMENTO", OracleDbType.Varchar2,30, ParameterDirection.Input, Info.DscComplemento)
                    ,OracleDataAccess.CreateParameter("P_NOM_BAIRRO", OracleDbType.Varchar2,50, ParameterDirection.Input, Info.NomBairro)
                    ,OracleDataAccess. CreateParameter("P_NUM_TELEFONE0800", OracleDbType.Varchar2,20, ParameterDirection.Input, Info.NumTelefone0800)
                    ,OracleDataAccess.CreateParameter("P_DSC_HORARIO_ATENDIM", OracleDbType.Varchar2,254, ParameterDirection.Input, Info.DscHorarioAtendim)
                    ,OracleDataAccess.CreateParameter("P_DSC_INFORMACAO_COMPL", OracleDbType.Varchar2,254, ParameterDirection.Input,Info.DscInformacaoCompl)
                    ,OracleDataAccess.CreateParameter("P_DSC_LINK_PORTAL_SERV_CID", OracleDbType.Varchar2, 150, ParameterDirection.Input,Info.DscLinkPortalServCid)
                    ,OracleDataAccess.CreateParameter("P_DSC_LINK_GUIA_SERV  ", OracleDbType.Varchar2, 150, ParameterDirection.Input,Info.DscLinkGuiaServ)
                    ,OracleDataAccess.CreateParameter("P_NUM_FONE_FACIL", OracleDbType.Varchar2, 5, ParameterDirection.Input,Info.NumFoneFacil)
                    ,OracleDataAccess.CreateParameter("P_NUM_NUMERO", OracleDbType.Int32, 10, ParameterDirection.Input,Convert.ToInt32 (Info.NumNumero))
                    ,OracleDataAccess.CreateParameter("P_NUM_CEP", OracleDbType.Int32, 20, ParameterDirection.Input,Convert.ToInt32 (Info.NumCep))
                    ,OracleDataAccess.CreateParameter("P_COD_SETOR", OracleDbType.Int32, 20, ParameterDirection.Input,Convert.ToInt32 (Info.CodSetor))
                    ,OracleDataAccess.CreateParameter("P_COD_QUADRA", OracleDbType.Int32, 20, ParameterDirection.Input,Convert.ToInt32 (Info.CodQuadra))
                    ,OracleDataAccess.CreateParameter("P_COD_LOTE", OracleDbType.Int32, 20, ParameterDirection.Input,Convert.ToInt32 (Info.CodLote))
                    ,OracleDataAccess.CreateParameter("P_COD_BAIRRO", OracleDbType.Int32, 20, ParameterDirection.Input,Convert.ToInt32 (Info.CodBairro))
                    ,OracleDataAccess.CreateParameter("P_IND_ATIVO", OracleDbType.Varchar2, 6, ParameterDirection.Input, Info.IndAtivo)
                    ,OracleDataAccess.CreateParameter("P_COD_LOGRADOURO", OracleDbType.Int32, 20, ParameterDirection.Input, Convert.ToInt32(Info.CodLogradouro))
                    ,OracleDataAccess.CreateParameter("P_NUM_LOGRADOURO", OracleDbType.Int32, 20, ParameterDirection.Input, Convert.ToInt32(Info.NumLogradouro))
                    ,OracleDataAccess.CreateParameter("P_DSC_LATITUDE", OracleDbType.Varchar2, 50, ParameterDirection.Input, Info.DscLatitude)
                    ,OracleDataAccess.CreateParameter("P_DSC_LONGITUDE", OracleDbType.Varchar2, 50, ParameterDirection.Input, Info.DscLongitude)
                    ,OracleDataAccess.CreateParameter("P_TPO_GEOMETRIA", OracleDbType.Varchar2, 50, ParameterDirection.Input, Info.TpoGeometria)};
                OracleDataAccess.ExecuteNonQuery("GEOSIGA.PKG_PCA_ATEND_EQUIPAMENTO.SP_UPDATE", parametros, conn, transacao);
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

        public DataTable Pesquisar(string pCodigo)
        {
            OracleParameter[] parametros = new OracleParameter[] {
            OracleDataAccess.CreateParameter("P_NOME", OracleDbType.Varchar2, 150, ParameterDirection.Input,(pCodigo))
            ,OracleDataAccess.CreateParameter("P_PCA_ATEND_EQUIPAMENTO", OracleDbType.RefCursor, -1, ParameterDirection.Output, null)};
            DataTable dt = OracleDataAccess.ExecuteDataTable("GEOSIGA.PKG_PCA_ATEND_EQUIPAMENTO.SP_SEARCH", parametros);

            return dt;
        }



        public DataTable Listar()
        {
            OracleParameter[] parametros = new OracleParameter[] {
                    OracleDataAccess.CreateParameter("P_PCA_ATEND_EQUIPAMENTO", OracleDbType.RefCursor, -1, ParameterDirection.Output, null)};
            DataTable dt = OracleDataAccess.ExecuteDataTable("GEOSIGA.PKG_PCA_ATEND_EQUIPAMENTO.SP_LIST", parametros);
            return dt;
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
                OracleDataAccess.ExecuteNonQuery("GEOSIGA.PKG_PCA_ATEND_EQUIPAMENTO.SP_DELETE", parametros, conn, transacao);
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
        public DataTable Relatorio(string pNomePonto, string pLinhas)
        {
            OracleParameter[] parametros = new OracleParameter[] {
            OracleDataAccess.CreateParameter("P_NOM_EQUIPAMENTO", OracleDbType.Varchar2, 150, ParameterDirection.Input, pNomePonto)
            ,OracleDataAccess.CreateParameter("P_DSC_ENDERECO", OracleDbType.Varchar2, 150, ParameterDirection.Input, pLinhas)
            ,OracleDataAccess.CreateParameter("P_PCA_ATEND_EQUIPAMENTO", OracleDbType.RefCursor, -1, ParameterDirection.Output, null)};
            DataTable dt = OracleDataAccess.ExecuteDataTable("GEOSIGA.PKG_PCA_ATEND_EQUIPAMENTO.SP_RELATORIO", parametros);

            return dt;
        }


    }
}
