using Oracle.ManagedDataAccess.Client;
using PortalSiga.Model.AreaRestrita.PlanejUrbano;
using PortalSiga.OracleDAL;
using System;
using System.Data;
using System.Globalization;

namespace PortalSiga.OracleDAL.AreaRestrita.PlanejUrbano
{
    public class ResolucoesCMPU_DAL
    {
        public ResolucoesCMPU_Info Selecionar(string pCodigo)
        {
            OracleParameter[] parametros = new OracleParameter[] {
            OracleDataAccess.CreateParameter("P_ID", OracleDbType.Int32,100, ParameterDirection.Input, Convert.ToInt32(pCodigo))
            ,OracleDataAccess.CreateParameter("P_PLA_RESOLUCOES_CMPU", OracleDbType.RefCursor, -1, ParameterDirection.Output, null)};
            DataTable dt = OracleDataAccess.ExecuteDataTable("GEOSIGA.PKG_PLA_RESOLUCOES_CMPU.SP_SELECT", parametros);

            if (dt.Rows.Count > 0)
            {
                DataRow dr = dt.Rows[0];
                return new ResolucoesCMPU_Info(dr["ID"].ToString()
                                              , dr["DTA_CMPU"].ToString()
                                              , dr["NUM_RESOLUCAO"].ToString()
                                              , dr["DTA_PUBLICACAO"].ToString()
                                              , dr["DSC_NATUREZA_DELIBERACAO"].ToString()
                                              , dr["DSC_MOTIVO"].ToString()
                                              , dr["DSC_AREA_PLEITEANTE"].ToString()
                                              , dr["NOM_EQUIPAMENTO"].ToString()
                                              , dr["DSC_EQUIPAMENTO"].ToString()
                                              , dr["DSC_LOGRADOURO"].ToString()
                                              , dr["COD_LOGRADOURO"].ToString()
                                              , dr["NUM_LOGRADOURO"].ToString()
                                              , dr["NOM_BAIRRO"].ToString()
                                              , dr["PER_PROGRESSO"].ToString()
                                              , dr["DSC_ENTREGA_INAUGURACAO"].ToString()
                                              , dr["DSC_VISITAS"].ToString()
                                              , dr["DSC_LATITUDE"].ToString()
                                              , dr["DSC_LONGITUDE"].ToString()
                                              , dr["DSC_IMAGEM_ANTES"].ToString()
                                              , dr["DSC_IMAGEM_DURANTE"].ToString()
                                              , dr["DSC_IMAGEM_DEPOIS"].ToString()
                                              , dr["DSC_IMAGEM_COMPLEMENTARES"].ToString()
                                              , dr["NUM_ANO"].ToString()
                                              , dr["DSC_BIENIO"].ToString()
                                              , dr["VLR_DELIBERACAO_TOTAL"].ToString()
                                              , dr["VLR_ACAO_ESPECIFICA"].ToString()
                                              , dr["DSC_STATUS"].ToString()
                                              , dr["DSC_BASE_LEGAL"].ToString()
                                              , dr["DSC_BASE_LEGAL_URL"].ToString()
                                              , dr["DSC_APRESENTACAO_PROJETO"].ToString()
                                              , dr["DSC_ARQUIVO_RESOLUCAO"].ToString()
                                              , null);
            }
            else
            {
                return null;
            }
        }
        
        private static int ParaInt(object valor)
        {
            if (valor == null || valor == DBNull.Value)
                throw new InvalidOperationException("A procedure não retornou valor.");

            if (valor is Oracle.ManagedDataAccess.Types.OracleDecimal)
            {
                Oracle.ManagedDataAccess.Types.OracleDecimal od = (Oracle.ManagedDataAccess.Types.OracleDecimal)valor;
                if (od.IsNull)
                    throw new InvalidOperationException("A procedure não retornou valor.");
                return od.ToInt32();
            }

            return Convert.ToInt32(valor);
        }

        public int Inserir(ResolucoesCMPU_Info Info)
        {
            OracleConnection conn = OracleDataAccess.GetOracleConnection();
            conn.Open();
            OracleTransaction trans = conn.BeginTransaction();
            int novoId;

            try
            {
                OracleParameter[] parametros = new OracleParameter[] {
                OracleDataAccess.CreateParameter("RETORNO", OracleDbType.Int32, 50, ParameterDirection.ReturnValue, null),
                OracleDataAccess.CreateParameter("P_DTA_CMPU", OracleDbType.Date, 50, ParameterDirection.Input, Convert.ToDateTime(Info.DtaCMPU)),
                OracleDataAccess.CreateParameter("P_NUM_RESOLUCAO", OracleDbType.Int32, 254, ParameterDirection.Input, Convert.ToInt32(Info.NumResolucao)),
                OracleDataAccess.CreateParameter("P_DTA_PUBLICACAO", OracleDbType.Date, 50, ParameterDirection.Input, Convert.ToDateTime(Info.DtaPublicacao)),
                OracleDataAccess.CreateParameter("P_DSC_NATUREZA_DELIBERACAO", OracleDbType.Varchar2, 50, ParameterDirection.Input, Info.DscNaturezaDelib),
                OracleDataAccess.CreateParameter("P_DSC_MOTIVO", OracleDbType.Varchar2, 4000, ParameterDirection.Input, Info.DscMotivo),
                OracleDataAccess.CreateParameter("P_DSC_AREA_PLEITEANTE", OracleDbType.Varchar2, 100, ParameterDirection.Input, Info.DscAreaPleiteante),
                OracleDataAccess.CreateParameter("P_DSC_NOM_EQUIPAMENTO", OracleDbType.Varchar2, 100, ParameterDirection.Input, Info.DscNomEquipamento),
                OracleDataAccess.CreateParameter("P_DSC_EQUIPAMENTO", OracleDbType.Varchar2, 4000, ParameterDirection.Input, Info.DscEquipamento),
                OracleDataAccess.CreateParameter("P_DSC_LOGRADOURO", OracleDbType.Varchar2, 500, ParameterDirection.Input, Info.DscEndereco),
                OracleDataAccess.CreateParameter("P_NOM_BAIRRO", OracleDbType.Varchar2, 100, ParameterDirection.Input, Info.NomBairro),
                OracleDataAccess.CreateParameter("P_PER_PROGRESSO", OracleDbType.Single, 50, ParameterDirection.Input, float.Parse(Info.Progresso)),
                OracleDataAccess.CreateParameter("P_DSC_ENTREGA_INAUGURACAO", OracleDbType.Varchar2, 1000, ParameterDirection.Input, Info.DscEntregaInauguracao),
                OracleDataAccess.CreateParameter("P_DSC_VISITAS", OracleDbType.Varchar2, 1000, ParameterDirection.Input, Info.DscVisitas),
                OracleDataAccess.CreateParameter("P_DSC_LATITUDE", OracleDbType.Varchar2, 50, ParameterDirection.Input, Info.DscLatitude),
                OracleDataAccess.CreateParameter("P_DSC_LONGITUDE", OracleDbType.Varchar2, 50, ParameterDirection.Input, Info.DscLongitude),
                OracleDataAccess.CreateParameter("P_COD_LOGRADOURO", OracleDbType.Int32, 50, ParameterDirection.Input, string.IsNullOrEmpty(Info.CodLog) ? (object)null : Convert.ToInt32(Info.CodLog)),
                OracleDataAccess.CreateParameter("P_NUM_LOGRADOURO", OracleDbType.Int32, 50, ParameterDirection.Input, string.IsNullOrEmpty(Info.NumLogradouro) ? (object)null : Convert.ToInt32(Info.NumLogradouro)),
                OracleDataAccess.CreateParameter("P_NUM_ANO", OracleDbType.Int32, 4, ParameterDirection.Input, string.IsNullOrEmpty(Info.NumAno) ? (object)null : Convert.ToInt32(Info.NumAno)),
                OracleDataAccess.CreateParameter("P_DSC_BIENIO", OracleDbType.Varchar2, 20, ParameterDirection.Input, Info.DscBienio),
                OracleDataAccess.CreateParameter("P_VLR_DELIBERACAO_TOTAL", OracleDbType.Varchar2, 50, ParameterDirection.Input, Info.VlrDeliberacaoTotal),
                OracleDataAccess.CreateParameter("P_VLR_ACAO_ESPECIFICA", OracleDbType.Varchar2, 50, ParameterDirection.Input, Info.VlrAcaoEspecifica),
                OracleDataAccess.CreateParameter("P_DSC_STATUS", OracleDbType.Varchar2, 50, ParameterDirection.Input, Info.DscStatus),
                OracleDataAccess.CreateParameter("P_DSC_BASE_LEGAL", OracleDbType.Varchar2, 4000, ParameterDirection.Input, Info.DscBaseLegal),
                OracleDataAccess.CreateParameter("P_DSC_BASE_LEGAL_URL", OracleDbType.Varchar2, 500, ParameterDirection.Input, Info.DscBaseLegalUrl),
                OracleDataAccess.CreateParameter("P_TPO_GEOMETRIA", OracleDbType.Varchar2, 100, ParameterDirection.Input, Info.TipoGeometria)};

                object retorno = OracleDataAccess.ExecuteScalar("GEOSIGA.PKG_PLA_RESOLUCOES_CMPU.SP_INSERT", parametros, conn, trans);
                novoId = ParaInt(retorno);
                trans.Commit();
            }
            catch (Exception ex)
            {
                trans.Rollback();
                throw;
            }
            finally
            {
                conn.Close();
                conn.Dispose();
            }

            return novoId;
        }
        
        public void InserirIMG(int pIdResolucao, string pNomImagem, string pTpoImagem)
        {
            OracleConnection conn = OracleDataAccess.GetOracleConnection();
            conn.Open();
            OracleTransaction trans = conn.BeginTransaction();

            try
            {
                OracleParameter[] parametros = new OracleParameter[] {
                OracleDataAccess.CreateParameter("P_ID", OracleDbType.Int32, 50, ParameterDirection.Input, pIdResolucao),
                OracleDataAccess.CreateParameter("P_NOM_IMAGEM", OracleDbType.Varchar2, 1000, ParameterDirection.Input, pNomImagem),
                OracleDataAccess.CreateParameter("P_TPO_IMAGEM", OracleDbType.Varchar2, 254, ParameterDirection.Input, pTpoImagem)};
                OracleDataAccess.ExecuteNonQuery("GEOSIGA.PKG_PLA_RESOLUCOES_CMPU.SP_INSERT_IMG", parametros, conn, trans);
                trans.Commit();
            }
            catch (Exception ex)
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
        public void substituirIMG(int pIdResolucao, string pNomImagem, string pNomImagemNova, string pTpoImagem)
        {
            OracleConnection conn = OracleDataAccess.GetOracleConnection();
            conn.Open();
            OracleTransaction trans = conn.BeginTransaction();

            try
            {
                OracleParameter[] parametros = new OracleParameter[] {
                OracleDataAccess.CreateParameter("P_ID", OracleDbType.Int32, 50, ParameterDirection.Input, pIdResolucao),
                OracleDataAccess.CreateParameter("P_NOM_IMG", OracleDbType.Varchar2, 1000, ParameterDirection.Input, pNomImagem),
                OracleDataAccess.CreateParameter("P_NOM_IMG_NOVA", OracleDbType.Varchar2, 1000, ParameterDirection.Input, pNomImagemNova),
                OracleDataAccess.CreateParameter("P_TPO_IMAGEM", OracleDbType.Varchar2, 254, ParameterDirection.Input, pTpoImagem)};
                OracleDataAccess.ExecuteNonQuery("GEOSIGA.PKG_PLA_RESOLUCOES_CMPU.SP_SUBST_IMG", parametros, conn, trans);
                trans.Commit();
            }
            catch (Exception ex)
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
        
        public void Alterar(ResolucoesCMPU_Info Info)
        {
            OracleConnection conn = OracleDataAccess.GetOracleConnection();
            conn.Open();
            OracleTransaction trans = conn.BeginTransaction();

            try
            {
                OracleParameter[] parametros = new OracleParameter[] {
                OracleDataAccess.CreateParameter("P_ID", OracleDbType.Int32, 50, ParameterDirection.Input, Convert.ToInt32(Info.Id)),
                OracleDataAccess.CreateParameter("P_DTA_CMPU", OracleDbType.Date, 50, ParameterDirection.Input, Convert.ToDateTime(Info.DtaCMPU)),
                OracleDataAccess.CreateParameter("P_NUM_RESOLUCAO", OracleDbType.Int32, 254, ParameterDirection.Input, Convert.ToInt32(Info.NumResolucao)),
                OracleDataAccess.CreateParameter("P_DTA_PUBLICACAO", OracleDbType.Date, 50, ParameterDirection.Input, Convert.ToDateTime(Info.DtaPublicacao)),
                OracleDataAccess.CreateParameter("P_DSC_NATUREZA_DELIBERACAO", OracleDbType.Varchar2, 50, ParameterDirection.Input, Info.DscNaturezaDelib),
                OracleDataAccess.CreateParameter("P_DSC_MOTIVO", OracleDbType.Varchar2, 4000, ParameterDirection.Input, Info.DscMotivo),
                OracleDataAccess.CreateParameter("P_DSC_AREA_PLEITEANTE", OracleDbType.Varchar2, 100, ParameterDirection.Input, Info.DscAreaPleiteante),
                OracleDataAccess.CreateParameter("P_DSC_NOM_EQUIPAMENTO", OracleDbType.Varchar2, 100, ParameterDirection.Input, Info.DscNomEquipamento),
                OracleDataAccess.CreateParameter("P_DSC_EQUIPAMENTO", OracleDbType.Varchar2, 4000, ParameterDirection.Input, Info.DscEquipamento),
                OracleDataAccess.CreateParameter("P_DSC_LOGRADOURO", OracleDbType.Varchar2, 500, ParameterDirection.Input, Info.DscEndereco),
                OracleDataAccess.CreateParameter("P_NOM_BAIRRO", OracleDbType.Varchar2, 100, ParameterDirection.Input, Info.NomBairro),
                OracleDataAccess.CreateParameter("P_PER_PROGRESSO", OracleDbType.Single, 50, ParameterDirection.Input, float.Parse(Info.Progresso)),
                OracleDataAccess.CreateParameter("P_DSC_ENTREGA_INAUGURACAO", OracleDbType.Varchar2, 1000, ParameterDirection.Input, Info.DscEntregaInauguracao),
                OracleDataAccess.CreateParameter("P_DSC_VISITAS", OracleDbType.Varchar2, 1000, ParameterDirection.Input, Info.DscVisitas),
                OracleDataAccess.CreateParameter("P_DSC_LATITUDE", OracleDbType.Varchar2, 50, ParameterDirection.Input, Info.DscLatitude),
                OracleDataAccess.CreateParameter("P_DSC_LONGITUDE", OracleDbType.Varchar2, 50, ParameterDirection.Input, Info.DscLongitude),
                OracleDataAccess.CreateParameter("P_COD_LOGRADOURO", OracleDbType.Int32, 50, ParameterDirection.Input, string.IsNullOrEmpty(Info.CodLog) ? (object)null : Convert.ToInt32(Info.CodLog)),
                OracleDataAccess.CreateParameter("P_NUM_LOGRADOURO", OracleDbType.Int32, 50, ParameterDirection.Input, string.IsNullOrEmpty(Info.NumLogradouro) ? (object)null : Convert.ToInt32(Info.NumLogradouro)),
                OracleDataAccess.CreateParameter("P_NUM_ANO", OracleDbType.Int32, 4, ParameterDirection.Input, string.IsNullOrEmpty(Info.NumAno) ? (object)null : Convert.ToInt32(Info.NumAno)),
                OracleDataAccess.CreateParameter("P_DSC_BIENIO", OracleDbType.Varchar2, 20, ParameterDirection.Input, Info.DscBienio),
                OracleDataAccess.CreateParameter("P_VLR_DELIBERACAO_TOTAL", OracleDbType.Varchar2, 50, ParameterDirection.Input, Info.VlrDeliberacaoTotal),
                OracleDataAccess.CreateParameter("P_VLR_ACAO_ESPECIFICA", OracleDbType.Varchar2, 50, ParameterDirection.Input, Info.VlrAcaoEspecifica),
                OracleDataAccess.CreateParameter("P_DSC_STATUS", OracleDbType.Varchar2, 50, ParameterDirection.Input, Info.DscStatus),
                OracleDataAccess.CreateParameter("P_DSC_BASE_LEGAL", OracleDbType.Varchar2, 4000, ParameterDirection.Input, Info.DscBaseLegal),
                OracleDataAccess.CreateParameter("P_DSC_BASE_LEGAL_URL", OracleDbType.Varchar2, 500, ParameterDirection.Input, Info.DscBaseLegalUrl),
                OracleDataAccess.CreateParameter("P_TPO_GEOMETRIA", OracleDbType.Varchar2, 100, ParameterDirection.Input, Info.TipoGeometria)};
                OracleDataAccess.ExecuteNonQuery("GEOSIGA.PKG_PLA_RESOLUCOES_CMPU.SP_UPDATE", parametros, conn, trans);
                trans.Commit();
            }
            catch (Exception ex)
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
        
        public void Deletar(string pCodigo)
        {
            OracleConnection conn = OracleDataAccess.GetOracleConnection();
            conn.Open();
            OracleTransaction trans = conn.BeginTransaction();

            try
            {
                int idResolucao = Convert.ToInt32(pCodigo);

                OracleParameter[] paramVazio = new OracleParameter[0];

                try { OracleDataAccess.ExecuteNonQuery("DELETE FROM GEO.PLA_RESOLUCOES_CMPU_PONTO WHERE ID_RESOLUCAO = " + idResolucao, paramVazio, conn, trans); } catch { }
                try { OracleDataAccess.ExecuteNonQuery("DELETE FROM GEO.PLA_RESOLUCOES_CMPU_OP WHERE ID_RESOLUCAO = " + idResolucao, paramVazio, conn, trans); } catch { }
                try { OracleDataAccess.ExecuteNonQuery("DELETE FROM GEO.PLA_RESOLUCOES_CMPU_IMG WHERE ID = " + idResolucao, paramVazio, conn, trans); } catch { }

                OracleParameter[] parametros = new OracleParameter[] {
                OracleDataAccess.CreateParameter("P_ID", OracleDbType.Int32, 500, ParameterDirection.Input, idResolucao)};
                OracleDataAccess.ExecuteNonQuery("GEOSIGA.PKG_PLA_RESOLUCOES_CMPU.SP_DELETE", parametros, conn, trans);
                trans.Commit();
            }
            catch (Exception ex)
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

        public void DeletarIMG(int pIdResolucao, int pNumImg, string pTpoImagem)
        {
            OracleConnection conn = OracleDataAccess.GetOracleConnection();
            conn.Open();
            OracleTransaction trans = conn.BeginTransaction();

            try
            {
                OracleParameter[] parametros = new OracleParameter[] {
                OracleDataAccess.CreateParameter("P_ID", OracleDbType.Int32, 50, ParameterDirection.Input, pIdResolucao),
                OracleDataAccess.CreateParameter("P_NUM_IMG", OracleDbType.Int32, 50, ParameterDirection.Input, pNumImg),
                OracleDataAccess.CreateParameter("P_TPO_IMAGEM", OracleDbType.Varchar2, 254, ParameterDirection.Input, pTpoImagem)};
                OracleDataAccess.ExecuteNonQuery("GEOSIGA.PKG_PLA_RESOLUCOES_CMPU.SP_DELETE_IMG", parametros, conn, trans);
                trans.Commit();
            }
            catch (Exception ex)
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
        public DataTable Listar()
        {
            OracleParameter[] parametros = new OracleParameter[] {
            OracleDataAccess.CreateParameter("P_PLA_RESOLUCOES_CMPU", OracleDbType.RefCursor, -1, ParameterDirection.Output, null)};
            DataTable dt = OracleDataAccess.ExecuteDataTable("GEOSIGA.PKG_PLA_RESOLUCOES_CMPU.SP_LIST", parametros);
            return dt;
        }

        public void AtualizarArquivoUnico(int pIdResolucao, string pNomArquivo, string pTpoArquivo)
        {
            OracleConnection conn = OracleDataAccess.GetOracleConnection();
            conn.Open();
            OracleTransaction trans = conn.BeginTransaction();

            try
            {
                OracleParameter[] parametros = new OracleParameter[] {
                OracleDataAccess.CreateParameter("P_ID", OracleDbType.Int32, 50, ParameterDirection.Input, pIdResolucao),
                OracleDataAccess.CreateParameter("P_NOM_ARQUIVO", OracleDbType.Varchar2, 1000, ParameterDirection.Input, pNomArquivo),
                OracleDataAccess.CreateParameter("P_TPO_ARQUIVO", OracleDbType.Varchar2, 20, ParameterDirection.Input, pTpoArquivo)};
                OracleDataAccess.ExecuteNonQuery("GEOSIGA.PKG_PLA_RESOLUCOES_CMPU.SP_UPDATE_ARQUIVO_UNICO", parametros, conn, trans);
                trans.Commit();
            }
            catch (Exception ex)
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

        public DataTable ListarOP(int pIdResolucao)
        {
            OracleParameter[] parametros = new OracleParameter[] {
            OracleDataAccess.CreateParameter("P_ID_RESOLUCAO", OracleDbType.Int32, 50, ParameterDirection.Input, pIdResolucao),
            OracleDataAccess.CreateParameter("P_PLA_RESOLUCOES_CMPU_OP", OracleDbType.RefCursor, -1, ParameterDirection.Output, null)};
            DataTable dt = OracleDataAccess.ExecuteDataTable("GEOSIGA.PKG_PLA_RESOLUCOES_CMPU.SP_LIST_OP", parametros);
            return dt;
        }

        public void InserirOP(int pIdResolucao, string pNumOrdemPagamento, string pNomArquivoPdf)
        {
            OracleConnection conn = OracleDataAccess.GetOracleConnection();
            conn.Open();
            OracleTransaction trans = conn.BeginTransaction();

            try
            {
                OracleParameter[] parametros = new OracleParameter[] {
                OracleDataAccess.CreateParameter("P_ID_RESOLUCAO", OracleDbType.Int32, 50, ParameterDirection.Input, pIdResolucao),
                OracleDataAccess.CreateParameter("P_NUM_ORDEM_PAGAMENTO", OracleDbType.Varchar2, 100, ParameterDirection.Input, pNumOrdemPagamento),
                OracleDataAccess.CreateParameter("P_NOM_ARQUIVO_PDF", OracleDbType.Varchar2, 1000, ParameterDirection.Input, pNomArquivoPdf)};
                OracleDataAccess.ExecuteNonQuery("GEOSIGA.PKG_PLA_RESOLUCOES_CMPU.SP_INSERT_OP", parametros, conn, trans);
                trans.Commit();
            }
            catch (Exception ex)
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

        public void DeletarOP(int pId)
        {
            OracleConnection conn = OracleDataAccess.GetOracleConnection();
            conn.Open();
            OracleTransaction trans = conn.BeginTransaction();

            try
            {
                OracleParameter[] parametros = new OracleParameter[] {
                OracleDataAccess.CreateParameter("P_ID", OracleDbType.Int32, 50, ParameterDirection.Input, pId)};
                OracleDataAccess.ExecuteNonQuery("GEOSIGA.PKG_PLA_RESOLUCOES_CMPU.SP_DELETE_OP", parametros, conn, trans);
                trans.Commit();
            }
            catch (Exception ex)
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

        public DataTable ListarPontos(int pIdResolucao)
        {
            OracleParameter[] parametros = new OracleParameter[] {
            OracleDataAccess.CreateParameter("P_ID_RESOLUCAO", OracleDbType.Int32, 50, ParameterDirection.Input, pIdResolucao),
            OracleDataAccess.CreateParameter("P_PLA_RESOLUCOES_CMPU_PONTO", OracleDbType.RefCursor, -1, ParameterDirection.Output, null)};
            DataTable dt = OracleDataAccess.ExecuteDataTable("GEOSIGA.PKG_PLA_RESOLUCOES_CMPU.SP_LIST_PONTO", parametros);
            return dt;
        }

        public int InserirPonto(ResolucoesCMPU_Ponto_Info Ponto)
        {
            return InserirPonto(Ponto, null);
        }

        public int InserirPonto(ResolucoesCMPU_Ponto_Info Ponto, string cepDigital)
        {
            OracleConnection conn = OracleDataAccess.GetOracleConnection();
            conn.Open();
            OracleTransaction trans = conn.BeginTransaction();
            int retornoPonto;

            try
            {
                OracleParameter[] parametros = new OracleParameter[] {
                OracleDataAccess.CreateParameter("RETORNO", OracleDbType.Int32, 10, ParameterDirection.ReturnValue, null),
                OracleDataAccess.CreateParameter("P_ID_RESOLUCAO", OracleDbType.Int32, 50, ParameterDirection.Input, Convert.ToInt32(Ponto.IdResolucao)),
                OracleDataAccess.CreateParameter("P_DSC_LOGRADOURO", OracleDbType.Varchar2, 500, ParameterDirection.Input, Ponto.DscLogradouro),
                OracleDataAccess.CreateParameter("P_NOM_BAIRRO", OracleDbType.Varchar2, 100, ParameterDirection.Input, Ponto.NomBairro),
                OracleDataAccess.CreateParameter("P_COD_LOGRADOURO", OracleDbType.Int32, 50, ParameterDirection.Input, string.IsNullOrEmpty(Ponto.CodLogradouro) ? (object)null : Convert.ToInt32(Ponto.CodLogradouro)),
                OracleDataAccess.CreateParameter("P_NUM_LOGRADOURO", OracleDbType.Int32, 50, ParameterDirection.Input, string.IsNullOrEmpty(Ponto.NumLogradouro) ? (object)null : Convert.ToInt32(Ponto.NumLogradouro)),
                OracleDataAccess.CreateParameter("P_DSC_LATITUDE", OracleDbType.Varchar2, 50, ParameterDirection.Input, Ponto.DscLatitude),
                OracleDataAccess.CreateParameter("P_DSC_LONGITUDE", OracleDbType.Varchar2, 50, ParameterDirection.Input, Ponto.DscLongitude),
                OracleDataAccess.CreateParameter("P_TPO_GEOMETRIA", OracleDbType.Varchar2, 100, ParameterDirection.Input, Ponto.TipoGeometria),
                OracleDataAccess.CreateParameter("P_DSC_REFERENCIA_APROXIMADA", OracleDbType.Varchar2, 300, ParameterDirection.Input, Ponto.DscReferenciaAproximada),
                OracleDataAccess.CreateParameter("P_DSC_CEP_DIGITAL", OracleDbType.Varchar2, 20, ParameterDirection.Input,
                    string.IsNullOrWhiteSpace(cepDigital) ? (object)DBNull.Value : cepDigital.Trim().ToUpperInvariant())};
                object retorno = OracleDataAccess.ExecuteScalar("GEOSIGA.PKG_PLA_RESOLUCOES_CMPU.SP_INSERT_PONTO", parametros, conn, trans);
                retornoPonto = ParaInt(retorno);
                trans.Commit();
            }
            catch (Exception ex)
            {
                trans.Rollback();
                throw;
            }
            finally
            {
                conn.Close();
                conn.Dispose();
            }

            return retornoPonto;
        }

        public int AlterarPonto(ResolucoesCMPU_Ponto_Info Ponto)
        {
            return AlterarPonto(Ponto, null);
        }

        public int AlterarPonto(ResolucoesCMPU_Ponto_Info Ponto, string cepDigital)
        {
            OracleConnection conn = OracleDataAccess.GetOracleConnection();
            conn.Open();
            OracleTransaction trans = conn.BeginTransaction();
            int retornoPonto;

            try
            {
                OracleParameter[] parametros = new OracleParameter[] {
                OracleDataAccess.CreateParameter("RETORNO", OracleDbType.Int32, 10, ParameterDirection.ReturnValue, null),
                OracleDataAccess.CreateParameter("P_ID", OracleDbType.Int32, 50, ParameterDirection.Input, Convert.ToInt32(Ponto.Id)),
                OracleDataAccess.CreateParameter("P_DSC_LOGRADOURO", OracleDbType.Varchar2, 500, ParameterDirection.Input, Ponto.DscLogradouro),
                OracleDataAccess.CreateParameter("P_NOM_BAIRRO", OracleDbType.Varchar2, 100, ParameterDirection.Input, Ponto.NomBairro),
                OracleDataAccess.CreateParameter("P_COD_LOGRADOURO", OracleDbType.Int32, 50, ParameterDirection.Input, string.IsNullOrEmpty(Ponto.CodLogradouro) ? (object)null : Convert.ToInt32(Ponto.CodLogradouro)),
                OracleDataAccess.CreateParameter("P_NUM_LOGRADOURO", OracleDbType.Int32, 50, ParameterDirection.Input, string.IsNullOrEmpty(Ponto.NumLogradouro) ? (object)null : Convert.ToInt32(Ponto.NumLogradouro)),
                OracleDataAccess.CreateParameter("P_DSC_LATITUDE", OracleDbType.Varchar2, 50, ParameterDirection.Input, Ponto.DscLatitude),
                OracleDataAccess.CreateParameter("P_DSC_LONGITUDE", OracleDbType.Varchar2, 50, ParameterDirection.Input, Ponto.DscLongitude),
                OracleDataAccess.CreateParameter("P_TPO_GEOMETRIA", OracleDbType.Varchar2, 100, ParameterDirection.Input, Ponto.TipoGeometria),
                OracleDataAccess.CreateParameter("P_DSC_REFERENCIA_APROXIMADA", OracleDbType.Varchar2, 300, ParameterDirection.Input, Ponto.DscReferenciaAproximada),
                OracleDataAccess.CreateParameter("P_DSC_CEP_DIGITAL", OracleDbType.Varchar2, 20, ParameterDirection.Input,
                    string.IsNullOrWhiteSpace(cepDigital) ? (object)DBNull.Value : cepDigital.Trim().ToUpperInvariant())};
                object retorno = OracleDataAccess.ExecuteScalar("GEOSIGA.PKG_PLA_RESOLUCOES_CMPU.SP_UPDATE_PONTO", parametros, conn, trans);
                retornoPonto = ParaInt(retorno);
                trans.Commit();
            }
            catch (Exception ex)
            {
                trans.Rollback();
                throw;
            }
            finally
            {
                conn.Close();
                conn.Dispose();
            }

            return retornoPonto;
        }

        public void DeletarPonto(int pId)
        {
            OracleConnection conn = OracleDataAccess.GetOracleConnection();
            conn.Open();
            OracleTransaction trans = conn.BeginTransaction();

            try
            {
                OracleParameter[] parametros = new OracleParameter[] {
                OracleDataAccess.CreateParameter("P_ID", OracleDbType.Int32, 50, ParameterDirection.Input, pId)};
                OracleDataAccess.ExecuteNonQuery("GEOSIGA.PKG_PLA_RESOLUCOES_CMPU.SP_DELETE_PONTO", parametros, conn, trans);
                trans.Commit();
            }
            catch (Exception ex)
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

        private static bool CoordenadaNaRegiao(string pLatitude, string pLongitude)
        {
            double la, lo;
            NumberStyles ns = NumberStyles.AllowLeadingSign | NumberStyles.AllowDecimalPoint;
            if (!double.TryParse((pLatitude ?? "").Trim().Replace(',', '.'), ns, CultureInfo.InvariantCulture, out la)) return false;
            if (!double.TryParse((pLongitude ?? "").Trim().Replace(',', '.'), ns, CultureInfo.InvariantCulture, out lo)) return false;
            return la >= -24.1 && la <= -23.3 && lo >= -46.9 && lo <= -46.2;
        }

        public string ObterEnderecoProximo(string pLatitude, string pLongitude)
        {
            string resultado = string.Empty;
            try
            {
                if (string.IsNullOrWhiteSpace(pLatitude) || string.IsNullOrWhiteSpace(pLongitude))
                    return resultado;

                string lat = pLatitude.Trim().Replace('.', ',');
                string lon = pLongitude.Trim().Replace('.', ',');
                if (lat.EndsWith(",") || lon.EndsWith(","))
                    return resultado;   
                if (!CoordenadaNaRegiao(lat, lon))
                    return resultado;   

                OracleParameter[] parametros = new OracleParameter[] {
                OracleDataAccess.CreateParameter("RETORNO", OracleDbType.Varchar2, 300, ParameterDirection.ReturnValue, null),
                OracleDataAccess.CreateParameter("P_DSC_LATITUDE", OracleDbType.Varchar2, 50, ParameterDirection.Input, lat),
                OracleDataAccess.CreateParameter("P_DSC_LONGITUDE", OracleDbType.Varchar2, 50, ParameterDirection.Input, lon)};
                object retorno = OracleDataAccess.ExecuteScalar("GEOSIGA.PKG_GEOCODIFICACAO_REVERSA.FN_ENDERECO_PROXIMO", parametros);
                
                if (retorno is Oracle.ManagedDataAccess.Types.OracleString)
                {
                    Oracle.ManagedDataAccess.Types.OracleString os = (Oracle.ManagedDataAccess.Types.OracleString)retorno;
                    if (!os.IsNull) resultado = os.Value;
                }
                else if (retorno != null && retorno != DBNull.Value)
                {
                    resultado = retorno.ToString();
                }
                if (string.Equals(resultado.Trim(), "null", StringComparison.OrdinalIgnoreCase))
                    resultado = string.Empty;
            }
            catch (Exception)
            {
                resultado = string.Empty;
            }
            return resultado;
        }
    }
}