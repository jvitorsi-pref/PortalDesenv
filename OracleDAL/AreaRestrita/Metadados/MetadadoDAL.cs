using System;
using System.Data;
using Oracle.ManagedDataAccess.Client;
using PortalSiga.Model.AreaRestrita.Metadados;

namespace PortalSiga.OracleDAL.AreaRestrita.Metadados
{
    public class MetadadoDAL
    {
        public DataTable ComboResponsavel()
        {
            OracleParameter[] parametros = new OracleParameter[] {
            OracleDataAccess.CreateParameter("P_CTL_METADADO", OracleDbType.RefCursor, -1, ParameterDirection.Output, null)};
            DataTable dt = OracleDataAccess.ExecuteDataTable("GEOSIGA.PKG_CTL_METADADO.SP_COMBO_RESP", parametros);
            return dt;
        }
        public DataTable ListaMetadado(string pCodTema, string pCodCamada, string pNomResponsavel, string pPalavra, string pSituacao, string pInde)
        {
            OracleParameter[] parametros = new OracleParameter[] {
            OracleDataAccess.CreateParameter("P_ID_TEMA", OracleDbType.Int32, 50, ParameterDirection.Input, string.IsNullOrEmpty(pCodTema) ? DBNull.Value : (object)Convert.ToInt32(pCodTema))
            ,OracleDataAccess.CreateParameter("P_ID_CAMADA", OracleDbType.Int32, 50, ParameterDirection.Input, string.IsNullOrEmpty(pCodCamada) ? DBNull.Value : (object)Convert.ToInt32(pCodCamada))
            ,OracleDataAccess.CreateParameter("P_NOM_RESPONSAVEL", OracleDbType.Varchar2, 500, ParameterDirection.Input, pNomResponsavel)
            ,OracleDataAccess.CreateParameter("P_PALAVRA", OracleDbType.Varchar2, 500, ParameterDirection.Input, pPalavra)
            ,OracleDataAccess.CreateParameter("P_SITUACAO", OracleDbType.Varchar2, 500, ParameterDirection.Input, pSituacao)
            ,OracleDataAccess.CreateParameter("P_INDE", OracleDbType.Varchar2, 3, ParameterDirection.Input, pInde)
            ,OracleDataAccess.CreateParameter("P_CTL_METADADO", OracleDbType.RefCursor, -1, ParameterDirection.Output, null)};
            DataTable dt = OracleDataAccess.ExecuteDataTable("GEOSIGA.PKG_CTL_METADADO.SP_LIST_METADADO2", parametros);
            return dt;
        }
        public DataTable ListaMetadadoAprovado(string pCodTema, string pCodCamada, string pNomResponsavel, string pPalavra)
        {
            OracleParameter[] parametros = new OracleParameter[] {
            OracleDataAccess.CreateParameter("P_ID_TEMA", OracleDbType.Int32, 50, ParameterDirection.Input, pCodTema)
            ,OracleDataAccess.CreateParameter("P_ID_CAMADA", OracleDbType.Int32, 50, ParameterDirection.Input, pCodCamada)
            ,OracleDataAccess.CreateParameter("P_NOM_RESPONSAVEL", OracleDbType.Varchar2, 500, ParameterDirection.Input, pNomResponsavel)
            ,OracleDataAccess.CreateParameter("P_PALAVRA", OracleDbType.Varchar2, 500, ParameterDirection.Input, pPalavra)
            ,OracleDataAccess.CreateParameter("P_CTL_METADADO", OracleDbType.RefCursor, -1, ParameterDirection.Output, null)};
            DataTable dt = OracleDataAccess.ExecuteDataTable("GEOSIGA.PKG_CTL_METADADO.SP_LIST_METADADO_APROVADO", parametros);
            return dt;
        }
        public DataTable ListaMetadadoPublicadoEsse(string pCodTema, string pCodCamada, string pNomResponsavel, string pPalavra)
        {
            OracleParameter[] parametros = new OracleParameter[] {
            OracleDataAccess.CreateParameter("P_ID_TEMA", OracleDbType.Int32, 50, ParameterDirection.Input, string.IsNullOrEmpty(pCodTema) ? DBNull.Value : (object)Convert.ToInt32(pCodTema))
            ,OracleDataAccess.CreateParameter("P_ID_CAMADA", OracleDbType.Int32, 50, ParameterDirection.Input, string.IsNullOrEmpty(pCodCamada) ? DBNull.Value : (object)Convert.ToInt32(pCodCamada))
            ,OracleDataAccess.CreateParameter("P_NOM_RESPONSAVEL", OracleDbType.Varchar2, 500, ParameterDirection.Input, pNomResponsavel)
            ,OracleDataAccess.CreateParameter("P_PALAVRA", OracleDbType.Varchar2, 500, ParameterDirection.Input, pPalavra)
            ,OracleDataAccess.CreateParameter("P_CTL_METADADO", OracleDbType.RefCursor, -1, ParameterDirection.Output, null)};
            DataTable dt = OracleDataAccess.ExecuteDataTable("GEOSIGA.PKG_CTL_METADADO.SP_LIST_METADADO_PUBLICADO", parametros);
            return dt;
        }
        public DataTable ListaMetadadoRestrito(string pCodTema, string pCodCamada, string pNomResponsavel, string pPalavra)
        {
            OracleParameter[] parametros = new OracleParameter[] {
            OracleDataAccess.CreateParameter("P_ID_TEMA", OracleDbType.Int32, 50, ParameterDirection.Input, pCodTema)
            ,OracleDataAccess.CreateParameter("P_ID_CAMADA", OracleDbType.Int32, 50, ParameterDirection.Input, pCodCamada)
            ,OracleDataAccess.CreateParameter("P_NOM_RESPONSAVEL", OracleDbType.Varchar2, 500, ParameterDirection.Input, pNomResponsavel)
            ,OracleDataAccess.CreateParameter("P_PALAVRA", OracleDbType.Varchar2, 500, ParameterDirection.Input, pPalavra)
            ,OracleDataAccess.CreateParameter("P_CTL_METADADO", OracleDbType.RefCursor, -1, ParameterDirection.Output, null)};
            DataTable dt = OracleDataAccess.ExecuteDataTable("GEOSIGA.PKG_CTL_METADADO.SP_LIST_METADADO_RESTRITO", parametros);
            return dt;
        }
        public MetadadoInfo SelecionaMetadadoCompleto(string pIdMetadado)
        {
            OracleParameter[] parametros = new OracleParameter[] {
            OracleDataAccess.CreateParameter("P_ID", OracleDbType.Int32, 50, ParameterDirection.Input, Convert.ToInt32(pIdMetadado))
            ,OracleDataAccess.CreateParameter("P_CTL_METADADO", OracleDbType.RefCursor, -1, ParameterDirection.Output, null)};
            DataTable dt = OracleDataAccess.ExecuteDataTable("GEOSIGA.PKG_CTL_METADADO.SP_SELECT_METADADO_COMPLETO", parametros);

            if (dt.Rows.Count > 0)
            {
                DataRow dr = dt.Rows[0];
                return new MetadadoInfo(dr["ID_METADADO"].ToString()
                                      , dr["ID_TEMA"].ToString()
                                      , dr["NOM_TEMA"].ToString()
                                      , dr["ID_CAMADA"].ToString()
                                      , dr["NOM_CAMADA"].ToString()
                                      , dr["ID_STATUS_VISUAL"].ToString()
                                      , dr["DSC_STATUS_VISUAL"].ToString()
                                      , dr["CIT_TITULO"].ToString()
                                      , dr["CIT_DATA"].ToString()
                                      , dr["CIT_ID_TPO_DATA"].ToString()
                                      , dr["CIT_DSC_TPO_DATA"].ToString()
                                      , dr["CIT_RESUMO"].ToString()
                                      , dr["CIT_ID_STATUS"].ToString()
                                      , dr["CIT_DSC_STATUS"].ToString()
                                      , dr["RESP_NOME"].ToString()
                                      , dr["RESP_EMAIL"].ToString()
                                      , dr["RESP_ID_FUNCAO"].ToString()
                                      , dr["RESP_ORGANIZ"].ToString()
                                      , dr["RESP_TELEFONE"].ToString()
                                      , dr["RESP_ENDERECO"].ToString()
                                      , dr["RESP_CIDADE"].ToString()
                                      , dr["RESP_AREA_ADM"].ToString()
                                      , dr["RESP_CEP"].ToString()
                                      , dr["RESP_PAIS"].ToString()
                                      , dr["PAL_ID_TIPO"].ToString()
                                      , dr["PAL_DSC_TIPO"].ToString()
                                      , dr["PAL_PAL_CHAVE"].ToString()
                                      , dr["CDG_ID_REPESPACIAL"].ToString()
                                      , dr["CDG_DSC_REPESPACIAL"].ToString()
                                      , dr["CDG_ESCALA_EQUIV"].ToString()
                                      , dr["CDG_ID_IDIOMA"].ToString()
                                      , dr["CDG_DSC_IDIOMA"].ToString()
                                      , dr["CDG_ID_CODIF"].ToString()
                                      , dr["CDG_DSC_CODIF"].ToString()
                                      , dr["CDG_ID_CAT_TEM"].ToString()
                                      , dr["CDG_DSC_CAT_TEM"].ToString()
                                      , dr["EX_LAT_N"].ToString()
                                      , dr["EX_LAT_S"].ToString()
                                      , dr["EX_LOG_L"].ToString()
                                      , dr["EX_LOG_O"].ToString()
                                      , dr["QUAL_DECLAR"].ToString()
                                      , dr["MANUT_FREQ"].ToString()
                                      , dr["DSC_MANUT_FREQ"].ToString()
                                      , dr["ID_DIS_NOM_FORMATO"].ToString()
                                      , dr["DIS_NOM_FORMATO"].ToString()
                                      , dr["DIS_VER_FORMATO"].ToString()
                                      , dr["DIS_URL"].ToString()
                                      , dr["SREF_PROJ"].ToString()
                                      , dr["SREF_ELIP"].ToString()
                                      , dr["SREF_DATUM"].ToString()
                                      , dr["SREF_IDENT"].ToString()
                                      , dr["MMETA_NOME"].ToString()
                                      , dr["MMETA_EMAIL"].ToString()
                                      , dr["MMETA_ID_FUNCAO"].ToString()
                                      , dr["MMETA_ORGANIZ"].ToString()
                                      , dr["MMETA_TELEFONE"].ToString()
                                      , dr["MMETA_ENDERECO"].ToString()
                                      , dr["MMETA_CIDADE"].ToString()
                                      , dr["MMETA_AREA_ADM"].ToString()
                                      , dr["MMETA_CEP"].ToString()
                                      , dr["MMETA_PAIS"].ToString()
                                      , dr["MMETA_NORMA_PERFIL"].ToString()
                                      , dr["MMETA_VERSAO_NORMA"].ToString()
                                      , dr["MMETA_DTA_META"].ToString()
                                      , dr["MMETA_IDENTIFICADOR"].ToString()
                                      , dr["META_VIEW"].ToString()
                                      , dr["META_TABELA"].ToString()
                                      , dr["META_PAGINA_VALIDACAO"].ToString()
                                      , dr["IND_DISP_DOWNLOAD"].ToString()
                                      , dr["IND_DISP_INDE"].ToString());
            }
            else
            {
                return null;
            }
        }

        public void IncluirMetadadoCompleto(MetadadoInfo info)
        {
            OracleParameter[] parametros = new OracleParameter[] {
            OracleDataAccess.CreateParameter("P_ID_CAMADA", OracleDbType.Int32, 50, ParameterDirection.Input, info.IdCamada)
            ,OracleDataAccess.CreateParameter("P_ID_STATUS_VISUAL", OracleDbType.Int32, 50, ParameterDirection.Input, info.IdStatusVisual)
            ,OracleDataAccess.CreateParameter("P_CIT_TITULO", OracleDbType.Varchar2, 100, ParameterDirection.Input, info.CitTitulo)
            ,OracleDataAccess.CreateParameter("P_CIT_DATA", OracleDbType.Varchar2, 50, ParameterDirection.Input, info.CitData)
            ,OracleDataAccess.CreateParameter("P_CIT_ID_TPO_DATA", OracleDbType.Int32, 50, ParameterDirection.Input, info.CitIdTpoData)
            ,OracleDataAccess.CreateParameter("P_CIT_RESUMO", OracleDbType.Varchar2, 1000, ParameterDirection.Input, info.CitResumo)
            ,OracleDataAccess.CreateParameter("P_CIT_ID_STATUS", OracleDbType.Int32, 50, ParameterDirection.Input, info.CidIdStatus)
            ,OracleDataAccess.CreateParameter("P_RESP_NOME", OracleDbType.Varchar2, 1000, ParameterDirection.Input, info.RespNome)
            ,OracleDataAccess.CreateParameter("P_RESP_EMAIL", OracleDbType.Varchar2, 1000, ParameterDirection.Input, info.RespEmail)
            ,OracleDataAccess.CreateParameter("P_RESP_ID_FUNCAO", OracleDbType.Varchar2, 1000, ParameterDirection.Input, info.RespIdFuncao)
            ,OracleDataAccess.CreateParameter("P_RESP_ORGANIZ", OracleDbType.Varchar2, 1000, ParameterDirection.Input, info.RespOrganiz)
            ,OracleDataAccess.CreateParameter("P_RESP_TELEFONE", OracleDbType.Varchar2, 1000, ParameterDirection.Input, info.RespTelefone)
            ,OracleDataAccess.CreateParameter("P_RESP_ENDERECO", OracleDbType.Varchar2, 1000, ParameterDirection.Input, info.RespEndereco)
            ,OracleDataAccess.CreateParameter("P_RESP_CIDADE", OracleDbType.Varchar2, 1000, ParameterDirection.Input, info.RespCidade)
            ,OracleDataAccess.CreateParameter("P_RESP_AREA_ADM", OracleDbType.Varchar2, 1000, ParameterDirection.Input, info.RespAreaAdm)
            ,OracleDataAccess.CreateParameter("P_RESP_CEP", OracleDbType.Varchar2, 1000, ParameterDirection.Input, info.RespCep)
            ,OracleDataAccess.CreateParameter("P_RESP_PAIS", OracleDbType.Varchar2, 1000, ParameterDirection.Input, info.RespPais)
            ,OracleDataAccess.CreateParameter("P_PAL_ID_TIPO", OracleDbType.Int32, 50, ParameterDirection.Input, info.PalIdTpo)
            ,OracleDataAccess.CreateParameter("P_PAL_PAL_CHAVE", OracleDbType.Varchar2, 1000, ParameterDirection.Input, info.PalPalChave)
            ,OracleDataAccess.CreateParameter("P_CDG_ID_REPESPACIAL", OracleDbType.Int32, 50, ParameterDirection.Input, info.CdgIdRepEspacial)
            ,OracleDataAccess.CreateParameter("P_CDG_ESCALA_EQUIV", OracleDbType.Varchar2, 100, ParameterDirection.Input, info.CdgEscalaEquiv)
            ,OracleDataAccess.CreateParameter("P_CDG_ID_IDIOMA", OracleDbType.Varchar2, 100, ParameterDirection.Input, info.CdgIdIdioma)
            ,OracleDataAccess.CreateParameter("P_CDG_ID_CODIF", OracleDbType.Varchar2, 100, ParameterDirection.Input, info.CdgIdCodif)
            ,OracleDataAccess.CreateParameter("P_CDG_ID_CAT_TEM", OracleDbType.Int32, 50, ParameterDirection.Input, info.CdgIdCatTema)
            ,OracleDataAccess.CreateParameter("P_EX_LAT_N", OracleDbType.Varchar2, 100, ParameterDirection.Input, info.ExLatNorte)
            ,OracleDataAccess.CreateParameter("P_EX_LAT_S", OracleDbType.Varchar2, 100, ParameterDirection.Input, info.ExLatSul)
            ,OracleDataAccess.CreateParameter("P_EX_LOG_L", OracleDbType.Varchar2, 100, ParameterDirection.Input, info.ExLonLeste)
            ,OracleDataAccess.CreateParameter("P_EX_LOG_O", OracleDbType.Varchar2, 100, ParameterDirection.Input, info.ExLonOeste)
            ,OracleDataAccess.CreateParameter("P_QUAL_DECLAR", OracleDbType.Varchar2, 4000, ParameterDirection.Input, info.QualDeclar)
            ,OracleDataAccess.CreateParameter("P_MANUT_FREQ", OracleDbType.Int32, 50, ParameterDirection.Input, info.ManutFreq)
            ,OracleDataAccess.CreateParameter("P_DIS_NOM_FORMATO", OracleDbType.Varchar2, 100, ParameterDirection.Input, info.IdDisNomFormato)
            ,OracleDataAccess.CreateParameter("P_DIS_VER_FORMATO", OracleDbType.Varchar2, 100, ParameterDirection.Input, info.DisVerFormato)
            ,OracleDataAccess.CreateParameter("P_DIS_URL", OracleDbType.Varchar2, 100, ParameterDirection.Input, info.DisUrl)
            ,OracleDataAccess.CreateParameter("P_SREF_PROJ", OracleDbType.Varchar2, 1000, ParameterDirection.Input, info.SisRefProj)
            ,OracleDataAccess.CreateParameter("P_SREF_ELIP", OracleDbType.Varchar2, 1000, ParameterDirection.Input, info.SisRefElip)
            ,OracleDataAccess.CreateParameter("P_SREF_DATUM", OracleDbType.Varchar2, 1000, ParameterDirection.Input, info.SisRefDatum)
            ,OracleDataAccess.CreateParameter("P_SREF_IDENT", OracleDbType.Varchar2, 1000, ParameterDirection.Input, info.SisRefIdent)
            ,OracleDataAccess.CreateParameter("P_MMETA_NOME", OracleDbType.Varchar2, 1000, ParameterDirection.Input, info.MMetaNome)
            ,OracleDataAccess.CreateParameter("P_MMETA_EMAIL", OracleDbType.Varchar2, 1000, ParameterDirection.Input, info.MMetaEmail)
            ,OracleDataAccess.CreateParameter("P_MMETA_ID_FUNCAO", OracleDbType.Int32, 1000, ParameterDirection.Input, info.MMetaIdFuncao)
            ,OracleDataAccess.CreateParameter("P_MMETA_ORGANIZ", OracleDbType.Varchar2, 1000, ParameterDirection.Input, info.MMetaOraniz)
            ,OracleDataAccess.CreateParameter("P_MMETA_TELEFONE", OracleDbType.Varchar2, 1000, ParameterDirection.Input, info.MMetaTelefone)
            ,OracleDataAccess.CreateParameter("P_MMETA_ENDERECO", OracleDbType.Varchar2, 1000, ParameterDirection.Input, info.MMetaEndereco)
            ,OracleDataAccess.CreateParameter("P_MMETA_CIDADE", OracleDbType.Varchar2, 1000, ParameterDirection.Input, info.MMetaCidade)
            ,OracleDataAccess.CreateParameter("P_MMETA_AREA_ADM", OracleDbType.Varchar2, 1000, ParameterDirection.Input, info.MMetaAreaAdm)
            ,OracleDataAccess.CreateParameter("P_MMETA_CEP", OracleDbType.Varchar2, 1000, ParameterDirection.Input, info.MMetaCep)
            ,OracleDataAccess.CreateParameter("P_MMETA_PAIS", OracleDbType.Varchar2, 1000, ParameterDirection.Input, info.MMetaPais)
            ,OracleDataAccess.CreateParameter("P_MMETA_NORMA_PERFIL", OracleDbType.Varchar2, 100, ParameterDirection.Input, info.MMetaNormaPerfil)
            ,OracleDataAccess.CreateParameter("P_MMETA_VERSAO_NORMA", OracleDbType.Varchar2, 100, ParameterDirection.Input, info.MMetaVersaoNorma)
            ,OracleDataAccess.CreateParameter("P_META_VIEW", OracleDbType.Varchar2, 1000, ParameterDirection.Input, info.MetaView)
            ,OracleDataAccess.CreateParameter("P_META_TABELA", OracleDbType.Varchar2, 1000, ParameterDirection.Input, info.MetaTabela)
            ,OracleDataAccess.CreateParameter("P_META_NOM_PAGINA_VALIDA", OracleDbType.Varchar2, 1000, ParameterDirection.Input, info.MMetaNomePagValida)
            ,OracleDataAccess.CreateParameter("P_IND_DISP_DOWNLOAD", OracleDbType.Varchar2, 3, ParameterDirection.Input, info.DispDownload)
            ,OracleDataAccess.CreateParameter("P_IND_DISP_INDE", OracleDbType.Varchar2, 3, ParameterDirection.Input, info.DispInde)};
            OracleDataAccess.ExecuteNonQuery("GEOSIGA.PKG_CTL_METADADO.SP_INSERT_METADADO_COMPLETO", parametros);
        }
        public void AlterarMetadadoCompleto(MetadadoInfo info)
        {
            OracleParameter[] parametros = new OracleParameter[] {
            OracleDataAccess.CreateParameter("P_ID_METADADO", OracleDbType.Int32, 50, ParameterDirection.Input, info.IdMetadado)
            ,OracleDataAccess.CreateParameter("P_ID_CAMADA", OracleDbType.Int32, 50, ParameterDirection.Input, info.IdCamada)
            ,OracleDataAccess.CreateParameter("P_ID_STATUS_VISUAL", OracleDbType.Int32, 50, ParameterDirection.Input, info.IdStatusVisual)
            ,OracleDataAccess.CreateParameter("P_CIT_TITULO", OracleDbType.Varchar2, 100, ParameterDirection.Input, info.CitTitulo)
            ,OracleDataAccess.CreateParameter("P_CIT_DATA", OracleDbType.Varchar2, 50, ParameterDirection.Input, info.CitData)
            ,OracleDataAccess.CreateParameter("P_CIT_ID_TPO_DATA", OracleDbType.Int32, 50, ParameterDirection.Input, info.CitIdTpoData)
            ,OracleDataAccess.CreateParameter("P_CIT_RESUMO", OracleDbType.Varchar2, 1000, ParameterDirection.Input, info.CitResumo)
            ,OracleDataAccess.CreateParameter("P_CIT_ID_STATUS", OracleDbType.Int32, 50, ParameterDirection.Input, info.CidIdStatus)
            ,OracleDataAccess.CreateParameter("P_RESP_NOME", OracleDbType.Varchar2, 1000, ParameterDirection.Input, info.RespNome)
            ,OracleDataAccess.CreateParameter("P_RESP_EMAIL", OracleDbType.Varchar2, 1000, ParameterDirection.Input, info.RespEmail)
            ,OracleDataAccess.CreateParameter("P_RESP_ID_FUNCAO", OracleDbType.Varchar2, 1000, ParameterDirection.Input, info.RespIdFuncao)
            ,OracleDataAccess.CreateParameter("P_RESP_ORGANIZ", OracleDbType.Varchar2, 1000, ParameterDirection.Input, info.RespOrganiz)
            ,OracleDataAccess.CreateParameter("P_RESP_TELEFONE", OracleDbType.Varchar2, 1000, ParameterDirection.Input, info.RespTelefone)
            ,OracleDataAccess.CreateParameter("P_RESP_ENDERECO", OracleDbType.Varchar2, 1000, ParameterDirection.Input, info.RespEndereco)
            ,OracleDataAccess.CreateParameter("P_RESP_CIDADE", OracleDbType.Varchar2, 1000, ParameterDirection.Input, info.RespCidade)
            ,OracleDataAccess.CreateParameter("P_RESP_AREA_ADM", OracleDbType.Varchar2, 1000, ParameterDirection.Input, info.RespAreaAdm)
            ,OracleDataAccess.CreateParameter("P_RESP_CEP", OracleDbType.Varchar2, 1000, ParameterDirection.Input, info.RespCep)
            ,OracleDataAccess.CreateParameter("P_RESP_PAIS", OracleDbType.Varchar2, 1000, ParameterDirection.Input, info.RespPais)
            ,OracleDataAccess.CreateParameter("P_PAL_ID_TIPO", OracleDbType.Int32, 50, ParameterDirection.Input, info.PalIdTpo)
            ,OracleDataAccess.CreateParameter("P_PAL_PAL_CHAVE", OracleDbType.Varchar2, 1000, ParameterDirection.Input, info.PalPalChave)
            ,OracleDataAccess.CreateParameter("P_CDG_ID_REPESPACIAL", OracleDbType.Int32, 50, ParameterDirection.Input, info.CdgIdRepEspacial)
            ,OracleDataAccess.CreateParameter("P_CDG_ESCALA_EQUIV", OracleDbType.Varchar2, 100, ParameterDirection.Input, info.CdgEscalaEquiv)
            ,OracleDataAccess.CreateParameter("P_CDG_ID_IDIOMA", OracleDbType.Varchar2, 100, ParameterDirection.Input, info.CdgIdIdioma)
            ,OracleDataAccess.CreateParameter("P_CDG_ID_CODIF", OracleDbType.Varchar2, 100, ParameterDirection.Input, info.CdgIdCodif)
            ,OracleDataAccess.CreateParameter("P_CDG_ID_CAT_TEM", OracleDbType.Int32, 50, ParameterDirection.Input, info.CdgIdCatTema)
            ,OracleDataAccess.CreateParameter("P_EX_LAT_N", OracleDbType.Varchar2, 100, ParameterDirection.Input, info.ExLatNorte)
            ,OracleDataAccess.CreateParameter("P_EX_LAT_S", OracleDbType.Varchar2, 100, ParameterDirection.Input, info.ExLatSul)
            ,OracleDataAccess.CreateParameter("P_EX_LOG_L", OracleDbType.Varchar2, 100, ParameterDirection.Input, info.ExLonLeste)
            ,OracleDataAccess.CreateParameter("P_EX_LOG_O", OracleDbType.Varchar2, 100, ParameterDirection.Input, info.ExLonOeste)
            ,OracleDataAccess.CreateParameter("P_QUAL_DECLAR", OracleDbType.Varchar2, 4000, ParameterDirection.Input, info.QualDeclar)
            ,OracleDataAccess.CreateParameter("P_MANUT_FREQ", OracleDbType.Int32, 50, ParameterDirection.Input, info.ManutFreq)
            ,OracleDataAccess.CreateParameter("P_DIS_NOM_FORMATO", OracleDbType.Varchar2, 100, ParameterDirection.Input, info.IdDisNomFormato)
            ,OracleDataAccess.CreateParameter("P_DIS_VER_FORMATO", OracleDbType.Varchar2, 100, ParameterDirection.Input, info.DisVerFormato)
            ,OracleDataAccess.CreateParameter("P_DIS_URL", OracleDbType.Varchar2, 100, ParameterDirection.Input, info.DisUrl)
            ,OracleDataAccess.CreateParameter("P_SREF_PROJ", OracleDbType.Varchar2, 1000, ParameterDirection.Input, info.SisRefProj)
            ,OracleDataAccess.CreateParameter("P_SREF_ELIP", OracleDbType.Varchar2, 1000, ParameterDirection.Input, info.SisRefElip)
            ,OracleDataAccess.CreateParameter("P_SREF_DATUM", OracleDbType.Varchar2, 1000, ParameterDirection.Input, info.SisRefDatum)
            ,OracleDataAccess.CreateParameter("P_SREF_IDENT", OracleDbType.Varchar2, 1000, ParameterDirection.Input, info.SisRefIdent)
            ,OracleDataAccess.CreateParameter("P_MMETA_NOME", OracleDbType.Varchar2, 1000, ParameterDirection.Input, info.MMetaNome)
            ,OracleDataAccess.CreateParameter("P_MMETA_EMAIL", OracleDbType.Varchar2, 1000, ParameterDirection.Input, info.MMetaEmail)
            ,OracleDataAccess.CreateParameter("P_MMETA_ID_FUNCAO", OracleDbType.Int32, 1000, ParameterDirection.Input, info.MMetaIdFuncao)
            ,OracleDataAccess.CreateParameter("P_MMETA_ORGANIZ", OracleDbType.Varchar2, 1000, ParameterDirection.Input, info.MMetaOraniz)
            ,OracleDataAccess.CreateParameter("P_MMETA_TELEFONE", OracleDbType.Varchar2, 1000, ParameterDirection.Input, info.MMetaTelefone)
            ,OracleDataAccess.CreateParameter("P_MMETA_ENDERECO", OracleDbType.Varchar2, 1000, ParameterDirection.Input, info.MMetaEndereco)
            ,OracleDataAccess.CreateParameter("P_MMETA_CIDADE", OracleDbType.Varchar2, 1000, ParameterDirection.Input, info.MMetaCidade)
            ,OracleDataAccess.CreateParameter("P_MMETA_AREA_ADM", OracleDbType.Varchar2, 1000, ParameterDirection.Input, info.MMetaAreaAdm)
            ,OracleDataAccess.CreateParameter("P_MMETA_CEP", OracleDbType.Varchar2, 1000, ParameterDirection.Input, info.MMetaCep)
            ,OracleDataAccess.CreateParameter("P_MMETA_PAIS", OracleDbType.Varchar2, 1000, ParameterDirection.Input, info.MMetaPais)
            ,OracleDataAccess.CreateParameter("P_META_VIEW", OracleDbType.Varchar2, 1000, ParameterDirection.Input, info.MetaView)
            ,OracleDataAccess.CreateParameter("P_META_TABELA", OracleDbType.Varchar2, 1000, ParameterDirection.Input, info.MetaTabela)
            ,OracleDataAccess.CreateParameter("P_META_NOM_PAGINA_VALIDA", OracleDbType.Varchar2, 1000, ParameterDirection.Input, info.MMetaNomePagValida)
            ,OracleDataAccess.CreateParameter("P_IND_DISP_DOWNLOAD", OracleDbType.Varchar2, 3, ParameterDirection.Input, info.DispDownload)
            ,OracleDataAccess.CreateParameter("P_IND_DISP_INDE", OracleDbType.Varchar2, 3, ParameterDirection.Input, info.DispInde)};
            OracleDataAccess.ExecuteNonQuery("GEOSIGA.PKG_CTL_METADADO.SP_EDIT_METADADO_COMPLETO", parametros);
        }
        public void ExcluirMetadadoCompleto(MetadadoInfo info)
        {
            OracleConnection conn = OracleDataAccess.GetOracleConnection();
            conn.Open();
            OracleTransaction trans = conn.BeginTransaction();

            try
            {
                OracleParameter[] parametros = new OracleParameter[] {
                OracleDataAccess.CreateParameter("P_ID_METADADO", OracleDbType.Int32, 50, ParameterDirection.Input, info.IdMetadado) };
                OracleDataAccess.ExecuteNonQuery("GEOSIGA.PKG_CTL_METADADO.SP_DELETE_METADADO_COMPLETO", parametros, conn, trans);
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

        public DataTable ListaMetadadosUsuario(string pUsuario)
        {
            OracleParameter[] parametros = new OracleParameter[] {
            OracleDataAccess.CreateParameter("P_DSC_EMAIL", OracleDbType.Varchar2, 500, ParameterDirection.Input, pUsuario)
            ,OracleDataAccess.CreateParameter("P_CTL_METADADO", OracleDbType.RefCursor, -1, ParameterDirection.Output, null)};
            DataTable dt = OracleDataAccess.ExecuteDataTable("GEOSIGA.PKG_CTL_METADADO.SP_LIST_METADADO_USUARIO", parametros);
            return dt;
        }
        public void AlterarMetadadoUsuario(MetadadoInfo info)
        {
            OracleParameter[] parametros = new OracleParameter[] {
            OracleDataAccess.CreateParameter("P_ID_METADADO", OracleDbType.Int32, 50, ParameterDirection.Input, info.IdMetadado)
            ,OracleDataAccess.CreateParameter("P_CIT_DATA", OracleDbType.Varchar2, 50, ParameterDirection.Input, info.CitData)
            ,OracleDataAccess.CreateParameter("P_CIT_ID_TPO_DATA", OracleDbType.Int32, 50, ParameterDirection.Input, info.CitIdTpoData)
            ,OracleDataAccess.CreateParameter("P_CIT_RESUMO", OracleDbType.Varchar2, 1000, ParameterDirection.Input, info.CitResumo)
            ,OracleDataAccess.CreateParameter("P_RESP_NOME", OracleDbType.Varchar2, 1000, ParameterDirection.Input, info.RespNome)
            ,OracleDataAccess.CreateParameter("P_RESP_EMAIL", OracleDbType.Varchar2, 1000, ParameterDirection.Input, info.RespEmail)
            ,OracleDataAccess.CreateParameter("P_PAL_PAL_CHAVE", OracleDbType.Varchar2, 1000, ParameterDirection.Input, info.PalPalChave)
            ,OracleDataAccess.CreateParameter("P_QUAL_DECLAR", OracleDbType.Varchar2, 4000, ParameterDirection.Input, info.QualDeclar)
            ,OracleDataAccess.CreateParameter("P_MANUT_FREQ", OracleDbType.Int32, 50, ParameterDirection.Input, info.ManutFreq)
            ,OracleDataAccess.CreateParameter("P_MMETA_NOME", OracleDbType.Varchar2, 1000, ParameterDirection.Input, info.MMetaNome)
            ,OracleDataAccess.CreateParameter("P_MMETA_EMAIL", OracleDbType.Varchar2, 1000, ParameterDirection.Input, info.MMetaEmail)
            ,OracleDataAccess.CreateParameter("P_MMETA_ORGANIZ", OracleDbType.Varchar2, 1000, ParameterDirection.Input, info.MMetaOraniz)
            ,OracleDataAccess.CreateParameter("P_MMETA_TELEFONE", OracleDbType.Varchar2, 1000, ParameterDirection.Input, info.MMetaTelefone)
            ,OracleDataAccess.CreateParameter("P_MMETA_ENDERECO", OracleDbType.Varchar2, 1000, ParameterDirection.Input, info.MMetaEndereco)
            ,OracleDataAccess.CreateParameter("P_MMETA_CIDADE", OracleDbType.Varchar2, 1000, ParameterDirection.Input, info.MMetaCidade)
            ,OracleDataAccess.CreateParameter("P_MMETA_AREA_ADM", OracleDbType.Varchar2, 1000, ParameterDirection.Input, info.MMetaAreaAdm)
            ,OracleDataAccess.CreateParameter("P_MMETA_CEP", OracleDbType.Varchar2, 1000, ParameterDirection.Input, info.MMetaCep)
            ,OracleDataAccess.CreateParameter("P_MMETA_PAIS", OracleDbType.Varchar2, 1000, ParameterDirection.Input, info.MMetaPais)};
            OracleDataAccess.ExecuteNonQuery("GEOSIGA.PKG_CTL_METADADO.SP_EDIT_METADADO_USUARIO", parametros);
        }
        public void AlterarSituacaoMetadado(string pIdMetadado, string pSituacao)
        {
            OracleParameter[] parametros = new OracleParameter[] {
            OracleDataAccess.CreateParameter("P_ID_METADADO", OracleDbType.Int32, 50, ParameterDirection.Input, Convert.ToInt32(pIdMetadado))
            ,OracleDataAccess.CreateParameter("P_SITUACAO", OracleDbType.Int32, 50, ParameterDirection.Input, Convert.ToInt32(pSituacao))};
            OracleDataAccess.ExecuteNonQuery("GEOSIGA.PKG_CTL_METADADO.SP_EDIT_METADADO_SITUACAO", parametros);
        }

        public class ListaMetadadoPublicado : DataTable
        {
            private string value1;
            private string value2;
            private string v;
            private object p;

            public ListaMetadadoPublicado(string value1, string value2, string v, object p)
            {
                this.value1 = value1;
                this.value2 = value2;
                this.v = v;
                this.p = p;
            }
        }
    }
}