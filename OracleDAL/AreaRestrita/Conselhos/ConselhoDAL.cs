using Oracle.ManagedDataAccess.Client;
using PortalSiga.Model.AreaRestrita.Conselhos;
using PortalSiga.OracleDAL;
using System;
using System.Data;
using System.Globalization;

namespace PortalSiga.OracleDAL.AreaRestrita.Conselhos
{
    public class ConselhoDAL
    {
        // Normaliza coordenada para o formato que PKG_CON_TUTELAR espera: VÍRGULA decimal (padrão BR).
        // CORREÇÃO BUG 14 (ORA-06502): PKG_CALCULO_GEOMETRIA.FN_LATLON_SIRGAS faz TO_NUMBER(varchar) direto,
        // com a configuração numérica do Oracle (vírgula). Antes esta rotina trocava vírgula por PONTO,
        // e o TO_NUMBER estourava "character to number conversion error" ao gravar por Lat/Long.
        // Retorna DBNull.Value se inválido, evitando geometria com SRID incorreto (ORA-13365).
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

        // Converte string para Int32 como parâmetro Oracle.
        // Retorna DBNull.Value se nula, vazia ou não numérica,
        // evitando FormatException em registros com campos de endereço em branco.
        private static object ToInt32OrNull(string valor)
        {
            if (string.IsNullOrWhiteSpace(valor))
                return DBNull.Value;
            if (int.TryParse(valor.Trim(), out int resultado))
                return resultado;
            return DBNull.Value;
        }

        public ConselhoInfo Selecionar(string pCodigo)
        {
            OracleParameter[] parametros = new OracleParameter[] {
            OracleDataAccess.CreateParameter("P_ID", OracleDbType.Int32, 100, ParameterDirection.Input, Convert.ToInt32(pCodigo))
            ,OracleDataAccess.CreateParameter("P_CON_TUTELAR", OracleDbType.RefCursor, -1, ParameterDirection.Output, null)};
            DataTable dtInfo = OracleDataAccess.ExecuteDataTable("GEOSIGA.PKG_CON_TUTELAR.SP_SELECT", parametros);

            if (dtInfo.Rows.Count > 0)
            {
                DataRow drInfo = dtInfo.Rows[0];

                // Determina TpoGeometria a partir dos dados retornados
                string tipoGeometria = null;
                if (dtInfo.Columns.Contains("TPO_GEOMETRIA"))
                    tipoGeometria = drInfo["TPO_GEOMETRIA"].ToString();

                if (tipoGeometria != "LogNum" && tipoGeometria != "LatLong")
                {
                    string lat    = drInfo["DSC_LATITUDE"].ToString();
                    string lon    = drInfo["DSC_LONGITUDE"].ToString();
                    string codLog = drInfo["COD_LOGRADOURO"].ToString();
                    string numLog = drInfo["NUM_LOGRADOURO"].ToString();
                    if (!string.IsNullOrWhiteSpace(lat) && !string.IsNullOrWhiteSpace(lon))
                        tipoGeometria = "LatLong";
                    else if (!string.IsNullOrWhiteSpace(codLog) && !string.IsNullOrWhiteSpace(numLog))
                        tipoGeometria = "LogNum";
                }

                return new ConselhoInfo(drInfo["ID"].ToString()
                                        , drInfo["DSC_ENDERECO"].ToString()
                                        , drInfo["NOM_BAIRRO"].ToString()
                                        , drInfo["NOM_EQUIPAMENTO"].ToString()
                                        , drInfo["NUM_TELEFONE"].ToString()
                                        , drInfo["DSC_EMAIL"].ToString()
                                        , drInfo["DSC_FUNCIONAMENTO"].ToString()
                                        , drInfo["DSC_BAIRROS_ABRANGE"].ToString()
                                        , drInfo["DSC_LINK_IMAGEM"].ToString()
                                        , drInfo["COD_SETOR"].ToString()
                                        , drInfo["COD_QUADRA"].ToString()
                                        , drInfo["COD_LOTE"].ToString()
                                        , drInfo["IND_ATIVO"].ToString()
                                        , drInfo["COD_BAIRRO"].ToString()
                                        , drInfo["COD_LOGRADOURO"].ToString()
                                        , drInfo["NOM_LOGRADOURO"].ToString()
                                        , drInfo["NUM_LOGRADOURO"].ToString()
                                        , drInfo["DSC_LATITUDE"].ToString()
                                        , drInfo["DSC_LONGITUDE"].ToString()
                                        , drInfo["DSC_ATENDIMENTO"].ToString()
                                        , tipoGeometria
                                         );
            }
            else
            {
                return null;
            }
        }

        // CEP DIGITAL (Plus Code): código curto, sem o prefixo fixo da cidade (ex.: "7GM4+Q8"), gravado em DSC_CEP_DIGITAL.
        public void Incluir(ConselhoInfo Info)
        {
            Incluir(Info, null);
        }

        public void Incluir(ConselhoInfo Info, string cepDigital)
        {
            OracleConnection conn = OracleDataAccess.GetOracleConnection();
            conn.Open();
            OracleTransaction trans = conn.BeginTransaction();

            try
            {
                OracleParameter[] parametros = new OracleParameter[] {
                OracleDataAccess.CreateParameter("P_DSC_ENDERECO",         OracleDbType.Varchar2, 254,  ParameterDirection.Input, Info.DscEndereco)
                ,OracleDataAccess.CreateParameter("P_NUM_NUMERO",          OracleDbType.Varchar2, 254,  ParameterDirection.Input, Info.NumLogradouro)
                ,OracleDataAccess.CreateParameter("P_NOM_BAIRRO",          OracleDbType.Varchar2, 254,  ParameterDirection.Input, Info.NomBairro)
                ,OracleDataAccess.CreateParameter("P_NOM_EQUIPAMENTO",     OracleDbType.Varchar2, 254,  ParameterDirection.Input, Info.NomEquipamento)
                ,OracleDataAccess.CreateParameter("P_NUM_TELEFONE",        OracleDbType.Varchar2, 254,  ParameterDirection.Input, Info.NumTelefone)
                ,OracleDataAccess.CreateParameter("P_DSC_EMAIL",           OracleDbType.Varchar2, 254,  ParameterDirection.Input, Info.DscEmail)
                ,OracleDataAccess.CreateParameter("P_DSC_FUNCIONAMENTO",   OracleDbType.Varchar2, 254,  ParameterDirection.Input, Info.DscFuncionamento)
                ,OracleDataAccess.CreateParameter("P_DSC_BAIRROS_ABRANGE", OracleDbType.Varchar2, 4000, ParameterDirection.Input, Info.DscBairrosAbrange)
                ,OracleDataAccess.CreateParameter("P_DSC_LINK_IMAGEM",     OracleDbType.Varchar2, 254,  ParameterDirection.Input, Info.DscLinkImagem)
                ,OracleDataAccess.CreateParameter("P_COD_SETOR",           OracleDbType.Int32,    20,   ParameterDirection.Input, ToInt32OrNull(Info.CodSetor))
                ,OracleDataAccess.CreateParameter("P_COD_QUADRA",          OracleDbType.Int32,    20,   ParameterDirection.Input, ToInt32OrNull(Info.Codquadra))
                ,OracleDataAccess.CreateParameter("P_COD_LOTE",            OracleDbType.Int32,    20,   ParameterDirection.Input, ToInt32OrNull(Info.CodLote))
                ,OracleDataAccess.CreateParameter("P_IND_ATIVO",           OracleDbType.Int32,    2,    ParameterDirection.Input, ToInt32OrNull(Info.IndInternet))
                ,OracleDataAccess.CreateParameter("P_COD_BAIRRO",          OracleDbType.Int32,    20,   ParameterDirection.Input, ToInt32OrNull(Info.CodBairro))
                ,OracleDataAccess.CreateParameter("P_COD_LOGRADOURO",      OracleDbType.Int32,    20,   ParameterDirection.Input, ToInt32OrNull(Info.CodLogradouro))
                ,OracleDataAccess.CreateParameter("P_NUM_LOGRADOURO",      OracleDbType.Int32,    20,   ParameterDirection.Input, ToInt32OrNull(Info.NumLogradouro))
                ,OracleDataAccess.CreateParameter("P_DSC_LATITUDE",        OracleDbType.Varchar2, 50,   ParameterDirection.Input, NormalizarCoordenada(Info.DscLatitude))
                ,OracleDataAccess.CreateParameter("P_DSC_LONGITUDE",       OracleDbType.Varchar2, 50,   ParameterDirection.Input, NormalizarCoordenada(Info.DscLongitude))
                ,OracleDataAccess.CreateParameter("P_DSC_ATENDIMENTO",     OracleDbType.Varchar2, 1000, ParameterDirection.Input, Info.DscAtendimento)
                ,OracleDataAccess.CreateParameter("P_TPO_GEOMETRIA",       OracleDbType.Varchar2, 150,  ParameterDirection.Input,
                    (Info.TpoGeometria == "LogNum" || Info.TpoGeometria == "LatLong") ? Info.TpoGeometria : (object)DBNull.Value)
                ,OracleDataAccess.CreateParameter("P_DSC_CEP_DIGITAL",     OracleDbType.Varchar2, 20,   ParameterDirection.Input,
                    string.IsNullOrWhiteSpace(cepDigital) ? (object)DBNull.Value : cepDigital.Trim().ToUpperInvariant())};

                OracleDataAccess.ExecuteNonQuery("GEOSIGA.PKG_CON_TUTELAR.SP_INSERT", parametros, conn, trans);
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

        public void Alterar(ConselhoInfo Info)
        {
            Alterar(Info, null);
        }

        public void Alterar(ConselhoInfo Info, string cepDigital)
        {
            OracleConnection conn = OracleDataAccess.GetOracleConnection();
            conn.Open();
            OracleTransaction trans = conn.BeginTransaction();

            try
            {
                OracleParameter[] parametros = new OracleParameter[] {
                OracleDataAccess.CreateParameter("P_ID",                   OracleDbType.Int32,    50,   ParameterDirection.Input, Convert.ToInt32(Info.ID))
                ,OracleDataAccess.CreateParameter("P_DSC_ENDERECO",        OracleDbType.Varchar2, 254,  ParameterDirection.Input, Info.DscEndereco)
                ,OracleDataAccess.CreateParameter("P_NUM_NUMERO",          OracleDbType.Varchar2, 254,  ParameterDirection.Input, Info.NumLogradouro)
                ,OracleDataAccess.CreateParameter("P_NOM_BAIRRO",          OracleDbType.Varchar2, 254,  ParameterDirection.Input, Info.NomBairro)
                ,OracleDataAccess.CreateParameter("P_NOM_EQUIPAMENTO",     OracleDbType.Varchar2, 254,  ParameterDirection.Input, Info.NomEquipamento)
                ,OracleDataAccess.CreateParameter("P_NUM_TELEFONE",        OracleDbType.Varchar2, 254,  ParameterDirection.Input, Info.NumTelefone)
                ,OracleDataAccess.CreateParameter("P_DSC_EMAIL",           OracleDbType.Varchar2, 254,  ParameterDirection.Input, Info.DscEmail)
                ,OracleDataAccess.CreateParameter("P_DSC_FUNCIONAMENTO",   OracleDbType.Varchar2, 254,  ParameterDirection.Input, Info.DscFuncionamento)
                ,OracleDataAccess.CreateParameter("P_DSC_BAIRROS_ABRANGE", OracleDbType.Varchar2, 4000, ParameterDirection.Input, Info.DscBairrosAbrange)
                ,OracleDataAccess.CreateParameter("P_DSC_LINK_IMAGEM",     OracleDbType.Varchar2, 254,  ParameterDirection.Input, Info.DscLinkImagem)
                ,OracleDataAccess.CreateParameter("P_COD_SETOR",           OracleDbType.Int32,    20,   ParameterDirection.Input, ToInt32OrNull(Info.CodSetor))
                ,OracleDataAccess.CreateParameter("P_COD_QUADRA",          OracleDbType.Int32,    20,   ParameterDirection.Input, ToInt32OrNull(Info.Codquadra))
                ,OracleDataAccess.CreateParameter("P_COD_LOTE",            OracleDbType.Int32,    20,   ParameterDirection.Input, ToInt32OrNull(Info.CodLote))
                ,OracleDataAccess.CreateParameter("P_IND_ATIVO",           OracleDbType.Int32,    2,    ParameterDirection.Input, ToInt32OrNull(Info.IndInternet))
                ,OracleDataAccess.CreateParameter("P_COD_BAIRRO",          OracleDbType.Int32,    20,   ParameterDirection.Input, ToInt32OrNull(Info.CodBairro))
                ,OracleDataAccess.CreateParameter("P_COD_LOGRADOURO",      OracleDbType.Int32,    20,   ParameterDirection.Input, ToInt32OrNull(Info.CodLogradouro))
                ,OracleDataAccess.CreateParameter("P_NUM_LOGRADOURO",      OracleDbType.Int32,    20,   ParameterDirection.Input, ToInt32OrNull(Info.NumLogradouro))
                ,OracleDataAccess.CreateParameter("P_DSC_LATITUDE",        OracleDbType.Varchar2, 50,   ParameterDirection.Input, NormalizarCoordenada(Info.DscLatitude))
                ,OracleDataAccess.CreateParameter("P_DSC_LONGITUDE",       OracleDbType.Varchar2, 50,   ParameterDirection.Input, NormalizarCoordenada(Info.DscLongitude))
                ,OracleDataAccess.CreateParameter("P_DSC_ATENDIMENTO",     OracleDbType.Varchar2, 1000, ParameterDirection.Input, Info.DscAtendimento)
                ,OracleDataAccess.CreateParameter("P_TPO_GEOMETRIA",       OracleDbType.Varchar2, 150,  ParameterDirection.Input,
                    (Info.TpoGeometria == "LogNum" || Info.TpoGeometria == "LatLong") ? Info.TpoGeometria : (object)DBNull.Value)
                ,OracleDataAccess.CreateParameter("P_DSC_CEP_DIGITAL",     OracleDbType.Varchar2, 20,   ParameterDirection.Input,
                    string.IsNullOrWhiteSpace(cepDigital) ? (object)DBNull.Value : cepDigital.Trim().ToUpperInvariant())};

                OracleDataAccess.ExecuteNonQuery("GEOSIGA.PKG_CON_TUTELAR.SP_UPDATE", parametros, conn, trans);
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

        // CEP DIGITAL salvo no registro (código curto). Vazio se não houver, ou se a coluna ainda não existir no SP_SELECT.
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

        public DataTable Listar()
        {
            OracleParameter[] parametros = new OracleParameter[] {
            OracleDataAccess.CreateParameter("P_CON_TUTELAR", OracleDbType.RefCursor, -1, ParameterDirection.Output, null)};
            DataTable dt = OracleDataAccess.ExecuteDataTable("GEOSIGA.PKG_CON_TUTELAR.SP_LIST", parametros);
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
                OracleDataAccess.ExecuteNonQuery("GEOSIGA.PKG_CON_TUTELAR.SP_DELETE", parametros, conn, trans);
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

        public DataTable SelecionarImagens(string pCodigo)
        {
            OracleParameter[] parametros = new OracleParameter[] {
            OracleDataAccess.CreateParameter("P_ID", OracleDbType.Int32, 20, ParameterDirection.Input, Convert.ToInt32(pCodigo))
            ,OracleDataAccess.CreateParameter("P_CON_TUTELAR", OracleDbType.RefCursor, -1, ParameterDirection.Output, null)};
            DataTable dt = OracleDataAccess.ExecuteDataTable("GEOSIGA.PKG_CON_TUTELAR.SP_SELECT", parametros);
            return dt;
        }

        // CORREÇÃO BUG 16: coordenada fora da região (ex.: 0,0 de registro sem localização) não tem endereço
        // e não deve nem chegar ao banco: o 0,0 virava um ponto absurdo em UTM e a consulta espacial demorava.
        // Caixa propositalmente larga (Grande ABC com folga); a base de lotes só cobre Santo André.
        private static bool CoordenadaNaRegiao(string pLatitude, string pLongitude)
        {
            double la, lo;
            NumberStyles ns = NumberStyles.AllowLeadingSign | NumberStyles.AllowDecimalPoint;
            if (!double.TryParse((pLatitude ?? "").Trim().Replace(',', '.'), ns, CultureInfo.InvariantCulture, out la)) return false;
            if (!double.TryParse((pLongitude ?? "").Trim().Replace(',', '.'), ns, CultureInfo.InvariantCulture, out lo)) return false;
            return la >= -24.1 && la <= -23.3 && lo >= -46.9 && lo <= -46.2;
        }

        // NOVO: Geocodificação reversa (ponto no mapa -> endereço mais próximo).
        // Mesmo método usado em Resoluções CMPU (package independente
        // GEOSIGA.PKG_GEOCODIFICACAO_REVERSA). Retorna algo como
        // "Rua Andradina, nº 412 - Vila Valparaíso", ou string vazia se não
        // achar nenhum endereço próximo o suficiente.
        // Falha aqui NUNCA pode travar o fluxo de salvar: se der erro, apenas
        // não mostra a legenda (mesmo comportamento de "não encontrado").
        public string ObterEnderecoProximo(string pLatitude, string pLongitude)
        {
            string resultado = string.Empty;
            try
            {
                if (string.IsNullOrWhiteSpace(pLatitude) || string.IsNullOrWhiteSpace(pLongitude))
                    return resultado;

                // O package espera vírgula decimal (padrão BR)
                string lat = pLatitude.Trim().Replace('.', ',');
                string lon = pLongitude.Trim().Replace('.', ',');
                if (lat.EndsWith(",") || lon.EndsWith(","))
                    return resultado;   // coordenada incompleta (ex.: "-23,")
                if (!CoordenadaNaRegiao(lat, lon))
                    return resultado;   // CORREÇÃO BUG 16: 0,0 / fora da região: nem consulta o banco

                OracleParameter[] parametros = new OracleParameter[] {
                OracleDataAccess.CreateParameter("RETORNO", OracleDbType.Varchar2, 300, ParameterDirection.ReturnValue, null),
                OracleDataAccess.CreateParameter("P_DSC_LATITUDE", OracleDbType.Varchar2, 50, ParameterDirection.Input, lat),
                OracleDataAccess.CreateParameter("P_DSC_LONGITUDE", OracleDbType.Varchar2, 50, ParameterDirection.Input, lon)};
                object retorno = OracleDataAccess.ExecuteScalar("GEOSIGA.PKG_GEOCODIFICACAO_REVERSA.FN_ENDERECO_PROXIMO", parametros);
                // CORREÇÃO BUG 17: quando a função devolve NULL, o ODP.NET entrega um OracleString "nulo" (não DBNull)
                // e o ToString() dele é a palavra "null" -> a legenda saía "Próximo à null"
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

        // NOVO: endereço estruturado do lote mais próximo do ponto (para preencher os campos do formulário).
        // Retorna DataTable vazio se não achar nada (ou se houver qualquer falha - nunca trava o fluxo).
        // Colunas: COD_LOGRADOURO, TIP_LOGRADOURO, NOM_LOGRADOURO, NUM_APROXIMADO, NOM_BAIRRO,
        //          COD_BAIRRO_OFICIAL, COD_SETOR, COD_QUADRA, COD_LOTE, DST_METROS
        public DataTable ObterEnderecoPorPonto(string pLatitude, string pLongitude)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(pLatitude) || string.IsNullOrWhiteSpace(pLongitude))
                    return new DataTable();

                string lat = pLatitude.Trim().Replace('.', ',');
                string lon = pLongitude.Trim().Replace('.', ',');
                if (lat.EndsWith(",") || lon.EndsWith(","))
                    return new DataTable();
                if (!CoordenadaNaRegiao(lat, lon))
                    return new DataTable();   // CORREÇÃO BUG 16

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

        public DataTable Pesquisar(string pCodigo)
        {
            OracleParameter[] parametros = new OracleParameter[] {
            OracleDataAccess.CreateParameter("P_NOME", OracleDbType.Varchar2, 150, ParameterDirection.Input, pCodigo)
            ,OracleDataAccess.CreateParameter("P_CON_TUTELAR", OracleDbType.RefCursor, -1, ParameterDirection.Output, null)};
            DataTable dt = OracleDataAccess.ExecuteDataTable("GEOSIGA.PKG_CON_TUTELAR.SP_SEARCH", parametros);
            return dt;
        }
    }
}
