using Oracle.ManagedDataAccess.Client;
using Oracle.ManagedDataAccess.Types;
using PortalSiga.Model.AreaRestrita.AssistenciaSocial;
using PortalSiga.OracleDAL;
using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.Linq;
using System.Web;

namespace PortalSiga.OracleDAL.AreaRestrita.AssistenciaSocial
{
    public class EquipamentosDAL
    {
        private static object NormalizarCoordenada(string valor)
        {
            if (string.IsNullOrWhiteSpace(valor))
                return DBNull.Value;

            string comPonto = valor.Trim().Replace(',', '.');

            if (comPonto.EndsWith("."))
                return DBNull.Value;

            if (!double.TryParse(comPonto, NumberStyles.AllowLeadingSign | NumberStyles.AllowDecimalPoint,
                                 CultureInfo.InvariantCulture, out _))
                return DBNull.Value;

            return comPonto.Replace('.', ',');
        }

        private static object ToInt32OrNull(string valor)
        {
            if (string.IsNullOrWhiteSpace(valor))
                return DBNull.Value;
            if (int.TryParse(valor.Trim(), out int resultado))
                return resultado;
            return DBNull.Value;
        }

        public EquipamentosInfo Selecionar(string pCodigo)
        {
            OracleParameter[] parametros = new OracleParameter[] {
            OracleDataAccess.CreateParameter("P_ID", OracleDbType.Int32, 20, ParameterDirection.Input, Convert.ToInt32(pCodigo))
            ,OracleDataAccess.CreateParameter("P_ASO_EQUIPAMENTO", OracleDbType.RefCursor, -1, ParameterDirection.Output, null)};
            DataTable dt = OracleDataAccess.ExecuteDataTable("GEOSIGA.PKG_ASO_EQUIPAMENTO.SP_SELECT", parametros);

            if (dt.Rows.Count > 0)
            {
                DataRow dr = dt.Rows[0];

                string tipoGeometria = null;
                if (dt.Columns.Contains("TPO_GEOMETRIA"))
                {
                    tipoGeometria = dr["TPO_GEOMETRIA"].ToString();
                }
                string lat    = dr.Table.Columns.Contains("DSC_LATITUDE") ? dr["DSC_LATITUDE"].ToString() : "";
                string lon    = dr.Table.Columns.Contains("DSC_LONGITUDE") ? dr["DSC_LONGITUDE"].ToString() : "";
                string codLog = dr.Table.Columns.Contains("COD_LOGRADOURO") ? dr["COD_LOGRADOURO"].ToString() : "";
                string numLog = dr.Table.Columns.Contains("NUM_LOGRADOURO") ? dr["NUM_LOGRADOURO"].ToString() : "";

                if (tipoGeometria != "LogNum" && tipoGeometria != "LatLong")
                {
                    if (!string.IsNullOrWhiteSpace(lat) && !string.IsNullOrWhiteSpace(lon))
                        tipoGeometria = "LatLong";
                    else if (!string.IsNullOrWhiteSpace(codLog) && !string.IsNullOrWhiteSpace(numLog))
                        tipoGeometria = "LogNum";
                }

                return new EquipamentosInfo(
                    dr.Table.Columns.Contains("ID") ? dr["ID"].ToString() : "",
                    dr.Table.Columns.Contains("NOM_EQUIPAMENTO") ? dr["NOM_EQUIPAMENTO"].ToString() : "",
                    dr.Table.Columns.Contains("NUM_TELEFONE") ? dr["NUM_TELEFONE"].ToString() : "",
                    dr.Table.Columns.Contains("DSC_EMAIL") ? dr["DSC_EMAIL"].ToString() : "",
                    dr.Table.Columns.Contains("DSC_FUNCIONAMENTO") ? dr["DSC_FUNCIONAMENTO"].ToString() : "",
                    dr.Table.Columns.Contains("DSC_BAIRROS_ABRANGE") ? dr["DSC_BAIRROS_ABRANGE"].ToString() : "",
                    dr.Table.Columns.Contains("DSC_LINK_IMAGEM") ? dr["DSC_LINK_IMAGEM"].ToString() : "",
                    dr.Table.Columns.Contains("COD_SETOR") ? dr["COD_SETOR"].ToString() : "",
                    dr.Table.Columns.Contains("COD_QUADRA") ? dr["COD_QUADRA"].ToString() : "",
                    dr.Table.Columns.Contains("COD_LOTE") ? dr["COD_LOTE"].ToString() : "",
                    dr.Table.Columns.Contains("IND_ATIVO") ? dr["IND_ATIVO"].ToString() : "",
                    dr.Table.Columns.Contains("COD_BAIRRO") ? dr["COD_BAIRRO"].ToString() : "",
                    codLog,
                    dr.Table.Columns.Contains("NOM_LOGRADOURO") ? dr["NOM_LOGRADOURO"].ToString() : "",
                    numLog,
                    lat,
                    lon,
                    tipoGeometria
                );
            }
            else
            {
                return null;
            }
        }

        public int Incluir(EquipamentosInfo Info, string cepDigital)
        {
            try
            {
                OracleParameter[] parametros = new OracleParameter[] {
                 OracleDataAccess.CreateParameter("P_NOM_EQUIPAMENTO",    OracleDbType.Varchar2, 254,  ParameterDirection.Input, Info.NomEquipamento)
                ,OracleDataAccess.CreateParameter("P_NUM_TELEFONE",       OracleDbType.Varchar2, 254,  ParameterDirection.Input, Info.NumTelefone)
                ,OracleDataAccess.CreateParameter("P_DSC_EMAIL",          OracleDbType.Varchar2, 254,  ParameterDirection.Input, Info.DscEmail)
                ,OracleDataAccess.CreateParameter("P_DSC_FUNCIONAMENTO",  OracleDbType.Varchar2, 254,  ParameterDirection.Input, Info.DscFuncionamento)
                ,OracleDataAccess.CreateParameter("P_DSC_BAIRROS_ABRANGE",OracleDbType.Varchar2, 1254, ParameterDirection.Input, Info.DscBairrosAbrange)
                ,OracleDataAccess.CreateParameter("P_DSC_LINK_IMAGEM",    OracleDbType.Varchar2, 254,  ParameterDirection.Input, Info.DscLinkImagem)
                ,OracleDataAccess.CreateParameter("P_COD_SETOR",          OracleDbType.Int32,    20,   ParameterDirection.Input, ToInt32OrNull(Info.CodSetor))
                ,OracleDataAccess.CreateParameter("P_COD_QUADRA",         OracleDbType.Int32,    20,   ParameterDirection.Input, ToInt32OrNull(Info.CodQuadra))
                ,OracleDataAccess.CreateParameter("P_COD_LOTE",           OracleDbType.Int32,    20,   ParameterDirection.Input, ToInt32OrNull(Info.CodLote))
                ,OracleDataAccess.CreateParameter("P_IND_ATIVO",          OracleDbType.Int32,    2,    ParameterDirection.Input, ToInt32OrNull(Info.IndAtivo))
                ,OracleDataAccess.CreateParameter("P_COD_BAIRRO",         OracleDbType.Int32,    20,   ParameterDirection.Input, ToInt32OrNull(Info.CodBairro))
                ,OracleDataAccess.CreateParameter("P_COD_LOGRADOURO",     OracleDbType.Int32,    20,   ParameterDirection.Input, ToInt32OrNull(Info.CodLogradouro))
                ,OracleDataAccess.CreateParameter("P_NUM_LOGRADOURO",     OracleDbType.Int32,    20,   ParameterDirection.Input, ToInt32OrNull(Info.NumLogradouro))
                ,OracleDataAccess.CreateParameter("P_DSC_LATITUDE",       OracleDbType.Varchar2, 50, ParameterDirection.Input, NormalizarCoordenada(Info.Latitude))
                ,OracleDataAccess.CreateParameter("P_DSC_LONGITUDE",      OracleDbType.Varchar2, 50, ParameterDirection.Input, NormalizarCoordenada(Info.Longitude))
                ,OracleDataAccess.CreateParameter("P_TPO_GEOMETRIA",      OracleDbType.Varchar2, 150, ParameterDirection.Input,
                    (Info.TipoGeometria == "LogNum" || Info.TipoGeometria == "LatLong") ? Info.TipoGeometria : (object)DBNull.Value)
                ,OracleDataAccess.CreateParameter("P_DSC_CEP_DIGITAL",    OracleDbType.Varchar2, 20, ParameterDirection.Input, string.IsNullOrEmpty(cepDigital) ? (object)DBNull.Value : cepDigital)
                ,OracleDataAccess.CreateParameter("P_ASO_EQUIPAMENTO", OracleDbType.RefCursor, -1, ParameterDirection.Output, null)};

                DataTable dt = OracleDataAccess.ExecuteDataTable("GEOSIGA.PKG_ASO_EQUIPAMENTO.SP_INSERT", parametros);
                if (dt.Rows.Count > 0)
                {
                    return Convert.ToInt32(dt.Rows[0][0]);
                }
                else
                {
                    return -1;
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public void Alterar(EquipamentosInfo Info, string cepDigital)
        {
            OracleConnection conn = OracleDataAccess.GetOracleConnection();
            conn.Open();
            OracleTransaction trans = conn.BeginTransaction();

            try
            {
                OracleParameter[] parametros = new OracleParameter[] {
                 OracleDataAccess.CreateParameter("P_ID",                 OracleDbType.Int32,    20,   ParameterDirection.Input, Convert.ToInt32(Info.Id))
                ,OracleDataAccess.CreateParameter("P_NOM_EQUIPAMENTO",    OracleDbType.Varchar2, 254,  ParameterDirection.Input, Info.NomEquipamento)
                ,OracleDataAccess.CreateParameter("P_NUM_TELEFONE",       OracleDbType.Varchar2, 254,  ParameterDirection.Input, Info.NumTelefone)
                ,OracleDataAccess.CreateParameter("P_DSC_EMAIL",          OracleDbType.Varchar2, 254,  ParameterDirection.Input, Info.DscEmail)
                ,OracleDataAccess.CreateParameter("P_DSC_FUNCIONAMENTO",  OracleDbType.Varchar2, 254,  ParameterDirection.Input, Info.DscFuncionamento)
                ,OracleDataAccess.CreateParameter("P_DSC_BAIRROS_ABRANGE",OracleDbType.Varchar2, 1254, ParameterDirection.Input, Info.DscBairrosAbrange)
                ,OracleDataAccess.CreateParameter("P_DSC_LINK_IMAGEM",    OracleDbType.Varchar2, 254,  ParameterDirection.Input, Info.DscLinkImagem)
                ,OracleDataAccess.CreateParameter("P_COD_SETOR",          OracleDbType.Int32,    20,   ParameterDirection.Input, ToInt32OrNull(Info.CodSetor))
                ,OracleDataAccess.CreateParameter("P_COD_QUADRA",         OracleDbType.Int32,    20,   ParameterDirection.Input, ToInt32OrNull(Info.CodQuadra))
                ,OracleDataAccess.CreateParameter("P_COD_LOTE",           OracleDbType.Int32,    20,   ParameterDirection.Input, ToInt32OrNull(Info.CodLote))
                ,OracleDataAccess.CreateParameter("P_IND_ATIVO",          OracleDbType.Int32,    2,    ParameterDirection.Input, ToInt32OrNull(Info.IndAtivo))
                ,OracleDataAccess.CreateParameter("P_COD_BAIRRO",         OracleDbType.Int32,    20,   ParameterDirection.Input, ToInt32OrNull(Info.CodBairro))
                ,OracleDataAccess.CreateParameter("P_COD_LOGRADOURO",     OracleDbType.Int32,    20,   ParameterDirection.Input, ToInt32OrNull(Info.CodLogradouro))
                ,OracleDataAccess.CreateParameter("P_NUM_LOGRADOURO",     OracleDbType.Int32,    20,   ParameterDirection.Input, ToInt32OrNull(Info.NumLogradouro))
                ,OracleDataAccess.CreateParameter("P_DSC_LATITUDE",       OracleDbType.Varchar2, 50, ParameterDirection.Input, NormalizarCoordenada(Info.Latitude))
                ,OracleDataAccess.CreateParameter("P_DSC_LONGITUDE",      OracleDbType.Varchar2, 50, ParameterDirection.Input, NormalizarCoordenada(Info.Longitude))
                ,OracleDataAccess.CreateParameter("P_TPO_GEOMETRIA",      OracleDbType.Varchar2, 150, ParameterDirection.Input,
                    (Info.TipoGeometria == "LogNum" || Info.TipoGeometria == "LatLong") ? Info.TipoGeometria : (object)DBNull.Value)
                ,OracleDataAccess.CreateParameter("P_DSC_CEP_DIGITAL",    OracleDbType.Varchar2, 20, ParameterDirection.Input, string.IsNullOrEmpty(cepDigital) ? (object)DBNull.Value : cepDigital)};

                OracleDataAccess.ExecuteNonQuery("GEOSIGA.PKG_ASO_EQUIPAMENTO.SP_UPDATE", parametros, conn, trans);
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

        public string ObterCepDigital(string pCodigo)
        {
            try
            {
                int id;
                if (!int.TryParse(pCodigo, out id)) return string.Empty;
                DataTable dt = SelecionarImagens(pCodigo);
                if (dt.Rows.Count > 0 && dt.Columns.Contains("DSC_CEP_DIGITAL"))
                    return dt.Rows[0]["DSC_CEP_DIGITAL"].ToString().Trim();
            }
            catch { }
            return string.Empty;
        }

        public DataTable SelecionarImagens(string pCodigo)
        {
            OracleParameter[] parametros = new OracleParameter[] {
            OracleDataAccess.CreateParameter("P_ID", OracleDbType.Int32, 20, ParameterDirection.Input, Convert.ToInt32(pCodigo))
            ,OracleDataAccess.CreateParameter("P_ASO_EQUIPAMENTO", OracleDbType.RefCursor, -1, ParameterDirection.Output, null)};
            DataTable dt = OracleDataAccess.ExecuteDataTable("GEOSIGA.PKG_ASO_EQUIPAMENTO.SP_SELECT", parametros);
            return dt;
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
                if (lat.EndsWith(",") || lon.EndsWith(",")) return resultado;
                if (!CoordenadaNaRegiao(lat, lon)) return resultado;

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
            catch
            {
                resultado = string.Empty;
            }
            return resultado;
        }

        public DataTable ObterEnderecoPorPonto(string pLatitude, string pLongitude)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(pLatitude) || string.IsNullOrWhiteSpace(pLongitude))
                    return new DataTable();

                string lat = pLatitude.Trim().Replace('.', ',');
                string lon = pLongitude.Trim().Replace('.', ',');
                if (lat.EndsWith(",") || lon.EndsWith(",")) return new DataTable();
                if (!CoordenadaNaRegiao(lat, lon)) return new DataTable();

                OracleParameter[] parametros = new OracleParameter[] {
                OracleDataAccess.CreateParameter("P_DSC_LATITUDE",  OracleDbType.Varchar2, 50, ParameterDirection.Input, lat)
                ,OracleDataAccess.CreateParameter("P_DSC_LONGITUDE", OracleDbType.Varchar2, 50, ParameterDirection.Input, lon)
                ,OracleDataAccess.CreateParameter("P_ENDERECO",      OracleDbType.RefCursor, -1, ParameterDirection.Output, null)};
                return OracleDataAccess.ExecuteDataTable("GEOSIGA.PKG_GEOCODIFICACAO_REVERSA.SP_ENDERECO_PROXIMO_DETALHE", parametros);
            }
            catch
            {
                return new DataTable();
            }
        }

        public DataTable Listar()
        {
            OracleParameter[] parametros = new OracleParameter[] {
            OracleDataAccess.CreateParameter("P_ASO_EQUIPAMENTO", OracleDbType.RefCursor, -1, ParameterDirection.Output, null)};
            DataTable dt = OracleDataAccess.ExecuteDataTable("GEOSIGA.PKG_ASO_EQUIPAMENTO.SP_LIST", parametros);
            return dt;
        }

        public void Desabilitar(string pCodigo)
        {
            OracleConnection conn = OracleDataAccess.GetOracleConnection();
            conn.Open();
            OracleTransaction trans = conn.BeginTransaction();

            try
            {
                OracleParameter[] parametros = new OracleParameter[] {
                OracleDataAccess.CreateParameter("P_ID", OracleDbType.Int32, 500, ParameterDirection.Input, Convert.ToInt32(pCodigo))};
                OracleDataAccess.ExecuteNonQuery("GEOSIGA.PKG_ASO_EQUIPAMENTO.SP_DISABLE", parametros, conn, trans);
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

        public DataTable ComboTipos()
        {
            OracleParameter[] parametros = new OracleParameter[] {
            OracleDataAccess.CreateParameter("P_ASO_EQUIPAMENTO", OracleDbType.RefCursor, -1, ParameterDirection.Output, null)};
            return OracleDataAccess.ExecuteDataTable("GEOSIGA.PKG_ASO_EQUIPAMENTO.SP_COMBO_TIPO", parametros);
        }

        public void IncluirTipo(string pIdEquip, string pIdTipo)
        {
            OracleParameter[] parametros = new OracleParameter[] {
            OracleDataAccess.CreateParameter("P_ID_EQUIP", OracleDbType.Int32, 100, ParameterDirection.Input, Convert.ToInt32(pIdEquip))
            ,OracleDataAccess.CreateParameter("P_ID_TIPO",  OracleDbType.Int32, 100, ParameterDirection.Input, Convert.ToInt32(pIdTipo))};
            OracleDataAccess.ExecuteNonQuery("GEOSIGA.PKG_ASO_EQUIPAMENTO.SP_INSERT_TIPO", parametros);
        }

        public void RemoverTipo(string pCodId)
        {
            OracleParameter[] parametros = new OracleParameter[] {
            OracleDataAccess.CreateParameter("P_ID", OracleDbType.Int32, 100, ParameterDirection.Input, Convert.ToInt32(pCodId))};
            OracleDataAccess.ExecuteNonQuery("GEOSIGA.PKG_ASO_EQUIPAMENTO.SP_DELETE_TIPO", parametros);
        }

        public DataTable ListarTipo(string pIdEquip)
        {
            OracleParameter[] parametros = new OracleParameter[] {
            OracleDataAccess.CreateParameter("P_ID_EQUIP",       OracleDbType.Int32,     100, ParameterDirection.Input,  Convert.ToInt32(pIdEquip))
            ,OracleDataAccess.CreateParameter("P_ASO_EQUIPAMENTO", OracleDbType.RefCursor, -1,  ParameterDirection.Output, null)};
            DataTable dtLista = OracleDataAccess.ExecuteDataTable("GEOSIGA.PKG_ASO_EQUIPAMENTO.SP_LIST_TIPO", parametros);
            return dtLista;
        }

        // NOVO: Função de Relatório restaurada para sanar o erro CS1061 do WebForms!
        public DataTable Relatorio(string pNome, string pTipo)
        {
            OracleParameter[] parametros = new OracleParameter[] {
            OracleDataAccess.CreateParameter("P_NOME", OracleDbType.Varchar2, 500, ParameterDirection.Input, string.IsNullOrEmpty(pNome) ? (object)DBNull.Value : pNome)
            ,OracleDataAccess.CreateParameter("P_TIPO", OracleDbType.Int32, 500, ParameterDirection.Input, pTipo == "" ? (object)DBNull.Value : Convert.ToInt32(pTipo))
            ,OracleDataAccess.CreateParameter("P_ASO_EQUIPAMENTO", OracleDbType.RefCursor, -1, ParameterDirection.Output, null)};
            return OracleDataAccess.ExecuteDataTable("GEOSIGA.PKG_ASO_EQUIPAMENTO.SP_RELATORIO", parametros);
        }
    }
}