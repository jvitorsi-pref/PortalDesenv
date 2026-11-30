using Oracle.ManagedDataAccess.Client;
using PortalSiga.Model.AreaRestrita.SDGE;
using PortalSiga.OracleDAL;
using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;

namespace PortalSiga.OracleDAL.AreaRestrita.SDGE
{
    public class AtendimentoMovelDAL
    {
        private const string PACOTE = "PKG_DGE_ATENDIMENTO_MOVEL";

        // ------------------------------------------------------------------
        // Helpers (mesma logica do OficinasSebraeDAL)
        // ------------------------------------------------------------------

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

        // Data digitada no formato dd/MM/yyyy. Nao depende da cultura do servidor.
        private static DateTime ParseData(string valor)
        {
            CultureInfo br = new CultureInfo("pt-BR");
            DateTime dt;
            string v = (valor ?? string.Empty).Trim();
            if (DateTime.TryParseExact(v, "dd/MM/yyyy", br, DateTimeStyles.None, out dt)) return dt;
            if (DateTime.TryParse(v, br, DateTimeStyles.None, out dt)) return dt;
            throw new AtendimentoMovelNegocioException("A data do evento e invalida. Use o formato dd/mm/aaaa.");
        }

        // Introspeccao no catalogo do Oracle (ALL_ARGUMENTS): descobre a assinatura exata da procedure
        // compilada no banco (Teste ou Producao). Parametros que nao existem no package sao simplesmente
        // ignorados, entao o C# pode ser publicado antes ou depois da alteracao do package.
        private static OracleParameter[] MontarParametrosDinamicos(
            OracleConnection conn,
            OracleTransaction trans,
            string packageName,
            string procName,
            Dictionary<string, object> valores,
            out OracleParameter paramIdNovo)
        {
            paramIdNovo = null;
            using (OracleCommand cmd = conn.CreateCommand())
            {
                cmd.Transaction = trans;
                cmd.BindByName = true;
                cmd.CommandText = @"
                    SELECT ARGUMENT_NAME, DATA_TYPE, IN_OUT, POSITION
                      FROM ALL_ARGUMENTS
                     WHERE OWNER = 'GEOSIGA'
                       AND PACKAGE_NAME = :p_pkg
                       AND OBJECT_NAME = :p_proc
                       AND DATA_LEVEL = 0
                       AND ARGUMENT_NAME IS NOT NULL
                     ORDER BY POSITION";
                cmd.Parameters.Add(new OracleParameter("p_pkg", OracleDbType.Varchar2, packageName, ParameterDirection.Input));
                cmd.Parameters.Add(new OracleParameter("p_proc", OracleDbType.Varchar2, procName, ParameterDirection.Input));

                var lista = new List<OracleParameter>();
                using (OracleDataReader dr = cmd.ExecuteReader())
                {
                    while (dr.Read())
                    {
                        string argName = dr["ARGUMENT_NAME"].ToString().Trim().ToUpperInvariant();
                        string dataType = dr["DATA_TYPE"].ToString().Trim().ToUpperInvariant();
                        string inOut = dr["IN_OUT"].ToString().Trim().ToUpperInvariant();

                        ParameterDirection dir = ParameterDirection.Input;
                        if (inOut == "OUT") dir = ParameterDirection.Output;
                        else if (inOut == "IN/OUT") dir = ParameterDirection.InputOutput;

                        OracleDbType dbType;
                        int size;

                        if (dataType == "DATE" || dataType.Contains("TIMESTAMP"))
                        {
                            dbType = OracleDbType.Date;
                            size = 10;
                        }
                        else if (dataType == "NUMBER" || dataType == "INTEGER" || dataType == "BINARY_INTEGER" || dataType == "PLS_INTEGER" || dataType == "FLOAT")
                        {
                            dbType = OracleDbType.Int32;
                            size = 20;
                        }
                        else if (dataType == "CHAR")
                        {
                            dbType = OracleDbType.Char;
                            size = 1;
                        }
                        else if (dataType.Contains("CURSOR"))
                        {
                            dbType = OracleDbType.RefCursor;
                            size = -1;
                        }
                        else
                        {
                            dbType = OracleDbType.Varchar2;
                            size = (dir == ParameterDirection.Output) ? 200 : 4000;
                        }

                        object val = DBNull.Value;
                        if (dir != ParameterDirection.Output)
                        {
                            if (valores.TryGetValue(argName, out object v) && v != null)
                            {
                                val = v;
                                if (dbType == OracleDbType.Int32 && !(val is int) && val != DBNull.Value)
                                {
                                    val = ToInt32OrNull(val.ToString());
                                }
                                else if (dbType == OracleDbType.Varchar2 && val != DBNull.Value && !(val is string))
                                {
                                    val = Convert.ToString(val);
                                }
                            }
                        }
                        else
                        {
                            val = null;
                        }

                        OracleParameter p = OracleDataAccess.CreateParameter(argName, dbType, size, dir, val);
                        if (dir == ParameterDirection.Output)
                            paramIdNovo = p;
                        lista.Add(p);
                    }
                }
                return lista.ToArray();
            }
        }

        // Erros de regra de negocio do package (RAISE_APPLICATION_ERROR -20001 / -20002)
        // viram AtendimentoMovelNegocioException, com mensagem limpa para a tela.
        private static Exception TraduzirErroNegocio(Exception ex)
        {
            for (Exception e = ex; e != null; e = e.InnerException)
            {
                OracleException oex = e as OracleException;
                if (oex != null && (oex.Number == 20001 || oex.Number == 20002))
                {
                    string msg = oex.Message ?? string.Empty;
                    int ini = msg.IndexOf(": ", StringComparison.Ordinal);
                    string texto = ini >= 0 ? msg.Substring(ini + 2) : msg;
                    int fim = texto.IndexOf("ORA-", StringComparison.Ordinal);
                    if (fim >= 0) texto = texto.Substring(0, fim);
                    return new AtendimentoMovelNegocioException(texto.Trim(), ex);
                }
            }
            return null;
        }

        private static Dictionary<string, object> MontarMapaValores(AtendimentoMovelInfo Info, string cepDigital, DateTime data, bool alteracao)
        {
            object valCep = string.IsNullOrWhiteSpace(cepDigital) ? (object)DBNull.Value : cepDigital.Trim().ToUpperInvariant();
            object valTpoGeom = (Info.TpoGeometria == "LogNum" || Info.TpoGeometria == "LatLong") ? Info.TpoGeometria : (object)DBNull.Value;
            object valFoto = string.IsNullOrWhiteSpace(Info.LinkFoto) ? (object)DBNull.Value : Info.LinkFoto;
            object valNomLog = string.IsNullOrWhiteSpace(Info.NomLogradouro) ? (object)DBNull.Value : Info.NomLogradouro;
            object valCancelado = (string.IsNullOrWhiteSpace(Info.IndCancelado) || Info.IndCancelado == "-1") ? "N" : Info.IndCancelado.Trim();

            var mapa = new Dictionary<string, object>(StringComparer.OrdinalIgnoreCase)
            {
                ["P_COD_LOGRADOURO"]    = ToInt32OrNull(Info.CodLogradouro),
                ["P_NOM_LOGRADOURO"]    = valNomLog,
                ["P_NOM_LOG"]           = valNomLog,
                ["P_NUM_LOGRADOURO"]    = ToInt32OrNull(Info.NumLogradouro),
                ["P_DSC_LOCAL"]         = Info.DscLocal,
                ["P_COD_BAIRRO"]        = ToInt32OrNull(Info.CodBairro),
                ["P_DSC_MODO"]          = Info.DscModo,
                ["P_LINK_FOTO"]         = valFoto,
                ["P_DSC_LINK_FOTO"]     = valFoto,
                ["P_DSC_LATITUDE"]      = NormalizarCoordenada(Info.Latitude),
                ["P_DSC_LONGITUDE"]     = NormalizarCoordenada(Info.Longitude),
                ["P_DSC_EVENTO"]        = Info.DscEvento,
                ["P_NUM_INSCRITOS"]     = ToInt32OrNull(Info.NumInscritos),
                ["P_NUM_PARTICIPANTES"] = ToInt32OrNull(Info.NumParticipantes),
                ["P_DATA_EVENTO"]       = data,
                ["P_DTA_EVENTO"]        = data,
                ["P_LINK_PORTAL"]       = Info.LinkPortal,
                ["P_DSC_LINK_PORTAL"]   = Info.LinkPortal,
                ["P_IND_CANCELADO"]     = valCancelado,
                ["P_TPO_GEOMETRIA"]     = valTpoGeom,
                ["P_DSC_CEP_DIGITAL"]   = valCep,
                ["P_CEP_DIGITAL"]       = valCep
            };
            if (alteracao)
                mapa["P_ID"] = Convert.ToInt32(Info.Id);
            return mapa;
        }

        // ------------------------------------------------------------------
        // Consultas
        // ------------------------------------------------------------------

        public AtendimentoMovelInfo Selecionar(string pCodigo)
        {
            OracleParameter[] parametros = new OracleParameter[] {
            OracleDataAccess.CreateParameter("P_ID", OracleDbType.Int32, 20, ParameterDirection.Input, Convert.ToInt32(pCodigo))
            ,OracleDataAccess.CreateParameter("P_DGE_ATENDIMENTO_MOVEL", OracleDbType.RefCursor, -1, ParameterDirection.Output, null)};
            DataTable dt = OracleDataAccess.ExecuteDataTable("GEOSIGA.PKG_DGE_ATENDIMENTO_MOVEL.SP_SELECT", parametros);

            if (dt.Rows.Count > 0)
            {
                DataRow dr = dt.Rows[0];
                return new AtendimentoMovelInfo(dr["ID"].ToString()
                                              , dr["COD_LOGRADOURO"].ToString()
                                              , dr["NUM_LOGRADOURO"].ToString()
                                              , dr["NOM_LOG"].ToString()
                                              , dr["DSC_LOCAL"].ToString()
                                              , dr["COD_BAIRRO"].ToString()
                                              , dr["DSC_MODO"].ToString()
                                              , dr["LINK_FOTO"].ToString()
                                              , dr["DSC_LATITUDE"].ToString()
                                              , dr["DSC_LONGITUDE"].ToString()
                                              , dr["DSC_EVENTO"].ToString()
                                              , dr["NUM_INSCRITOS"].ToString()
                                              , dr["NUM_PARTICIPANTES"].ToString()
                                              , dr["DATA_EVENTO"].ToString()
                                              , dr["IND_CANCELADO"].ToString()
                                              , dr["LINK_PORTAL"].ToString()
                                              , null);
            }
            else
            {
                return null;
            }
        }

        // Le o Cep Digital gravado (coluna DSC_CEP_DIGITAL do SP_SELECT, se existir no package).
        public string ObterCepDigital(string pId)
        {
            try
            {
                if (!int.TryParse(pId, out int id)) return string.Empty;
                OracleParameter[] parametros = new OracleParameter[]
                {
                    OracleDataAccess.CreateParameter("P_ID", OracleDbType.Int32, 20, ParameterDirection.Input, id)
                   ,OracleDataAccess.CreateParameter("P_DGE_ATENDIMENTO_MOVEL", OracleDbType.RefCursor, -1, ParameterDirection.Output, null)
                };
                DataTable dt = OracleDataAccess.ExecuteDataTable("GEOSIGA.PKG_DGE_ATENDIMENTO_MOVEL.SP_SELECT", parametros);
                if (dt.Rows.Count > 0 && dt.Columns.Contains("DSC_CEP_DIGITAL"))
                    return dt.Rows[0]["DSC_CEP_DIGITAL"].ToString().Trim();
            }
            catch { }
            return string.Empty;
        }

        public DataTable Listar()
        {
            OracleParameter[] parametros = new OracleParameter[] {
            OracleDataAccess.CreateParameter("P_DGE_ATENDIMENTO_MOVEL", OracleDbType.RefCursor, -1, ParameterDirection.Output, null)};
            DataTable dt = OracleDataAccess.ExecuteDataTable("GEOSIGA.PKG_DGE_ATENDIMENTO_MOVEL.SP_LIST", parametros);
            return dt;
        }

        // ------------------------------------------------------------------
        // Gravacao
        // ------------------------------------------------------------------

        public string Incluir(AtendimentoMovelInfo Info)
        {
            return Incluir(Info, null);
        }

        public string Incluir(AtendimentoMovelInfo Info, string cepDigital)
        {
            string id = "";
            OracleConnection conn = OracleDataAccess.GetOracleConnection();
            conn.Open();
            OracleTransaction trans = conn.BeginTransaction();

            try
            {
                DateTime data = ParseData(Info.DataEvento);
                Dictionary<string, object> mapa = MontarMapaValores(Info, cepDigital, data, false);

                OracleParameter paramOut;
                OracleParameter[] parametros = MontarParametrosDinamicos(conn, trans, PACOTE, "SP_INSERT", mapa, out paramOut);

                if (parametros == null || parametros.Length == 0)
                {
                    // Fallback estatico (assinatura original) caso ALL_ARGUMENTS nao retorne linhas
                    paramOut = OracleDataAccess.CreateParameter("P_ID_GERADO", OracleDbType.Varchar2, 150, ParameterDirection.Output, null);
                    parametros = new OracleParameter[]
                    {
                        OracleDataAccess.CreateParameter("P_COD_LOGRADOURO", OracleDbType.Int32, 50, ParameterDirection.Input, mapa["P_COD_LOGRADOURO"]),
                        OracleDataAccess.CreateParameter("P_NUM_LOGRADOURO", OracleDbType.Int32, 50, ParameterDirection.Input, mapa["P_NUM_LOGRADOURO"]),
                        OracleDataAccess.CreateParameter("P_DSC_LOCAL", OracleDbType.Varchar2, 4000, ParameterDirection.Input, Info.DscLocal),
                        OracleDataAccess.CreateParameter("P_COD_BAIRRO", OracleDbType.Int32, 50, ParameterDirection.Input, mapa["P_COD_BAIRRO"]),
                        OracleDataAccess.CreateParameter("P_DSC_MODO", OracleDbType.Varchar2, 200, ParameterDirection.Input, Info.DscModo),
                        OracleDataAccess.CreateParameter("P_LINK_FOTO", OracleDbType.Varchar2, 4000, ParameterDirection.Input, mapa["P_LINK_FOTO"]),
                        OracleDataAccess.CreateParameter("P_DSC_LATITUDE", OracleDbType.Varchar2, 100, ParameterDirection.Input, mapa["P_DSC_LATITUDE"]),
                        OracleDataAccess.CreateParameter("P_DSC_LONGITUDE", OracleDbType.Varchar2, 100, ParameterDirection.Input, mapa["P_DSC_LONGITUDE"]),
                        OracleDataAccess.CreateParameter("P_DSC_EVENTO", OracleDbType.Varchar2, 4000, ParameterDirection.Input, Info.DscEvento),
                        OracleDataAccess.CreateParameter("P_NUM_INSCRITOS", OracleDbType.Int32, 50, ParameterDirection.Input, mapa["P_NUM_INSCRITOS"]),
                        OracleDataAccess.CreateParameter("P_NUM_PARTICIPANTES", OracleDbType.Int32, 50, ParameterDirection.Input, mapa["P_NUM_PARTICIPANTES"]),
                        OracleDataAccess.CreateParameter("P_DATA_EVENTO", OracleDbType.Date, 20, ParameterDirection.Input, data),
                        OracleDataAccess.CreateParameter("P_LINK_PORTAL", OracleDbType.Varchar2, 1000, ParameterDirection.Input, Info.LinkPortal),
                        OracleDataAccess.CreateParameter("P_TPO_GEOMETRIA", OracleDbType.Varchar2, 150, ParameterDirection.Input, mapa["P_TPO_GEOMETRIA"]),
                        paramOut
                    };
                }

                OracleDataAccess.ExecuteNonQuery("GEOSIGA.PKG_DGE_ATENDIMENTO_MOVEL.SP_INSERT", parametros, conn, trans);
                trans.Commit();

                if (paramOut != null && paramOut.Value != null && paramOut.Value != DBNull.Value)
                {
                    if (paramOut.Value is Oracle.ManagedDataAccess.Types.OracleString)
                    {
                        Oracle.ManagedDataAccess.Types.OracleString os = (Oracle.ManagedDataAccess.Types.OracleString)paramOut.Value;
                        if (!os.IsNull) id = os.Value;
                    }
                    else
                    {
                        id = paramOut.Value.ToString();
                    }
                }
                return id;
            }
            catch (Exception ex)
            {
                trans.Rollback();
                Exception negocio = (ex is AtendimentoMovelNegocioException) ? ex : TraduzirErroNegocio(ex);
                if (negocio != null) throw negocio;
                throw;
            }
            finally
            {
                conn.Close();
                conn.Dispose();
            }
        }

        public void Alterar(AtendimentoMovelInfo Info)
        {
            Alterar(Info, null);
        }

        public void Alterar(AtendimentoMovelInfo Info, string cepDigital)
        {
            OracleConnection conn = OracleDataAccess.GetOracleConnection();
            conn.Open();
            OracleTransaction trans = conn.BeginTransaction();

            try
            {
                DateTime data = ParseData(Info.DataEvento);
                Dictionary<string, object> mapa = MontarMapaValores(Info, cepDigital, data, true);

                OracleParameter paramIgnorado;
                OracleParameter[] parametros = MontarParametrosDinamicos(conn, trans, PACOTE, "SP_UPDATE", mapa, out paramIgnorado);

                if (parametros == null || parametros.Length == 0)
                {
                    parametros = new OracleParameter[]
                    {
                        OracleDataAccess.CreateParameter("P_ID", OracleDbType.Int32, 150, ParameterDirection.Input, mapa["P_ID"]),
                        OracleDataAccess.CreateParameter("P_COD_LOGRADOURO", OracleDbType.Int32, 50, ParameterDirection.Input, mapa["P_COD_LOGRADOURO"]),
                        OracleDataAccess.CreateParameter("P_NUM_LOGRADOURO", OracleDbType.Int32, 50, ParameterDirection.Input, mapa["P_NUM_LOGRADOURO"]),
                        OracleDataAccess.CreateParameter("P_DSC_LOCAL", OracleDbType.Varchar2, 4000, ParameterDirection.Input, Info.DscLocal),
                        OracleDataAccess.CreateParameter("P_COD_BAIRRO", OracleDbType.Int32, 50, ParameterDirection.Input, mapa["P_COD_BAIRRO"]),
                        OracleDataAccess.CreateParameter("P_DSC_MODO", OracleDbType.Varchar2, 200, ParameterDirection.Input, Info.DscModo),
                        OracleDataAccess.CreateParameter("P_LINK_FOTO", OracleDbType.Varchar2, 4000, ParameterDirection.Input, mapa["P_LINK_FOTO"]),
                        OracleDataAccess.CreateParameter("P_DSC_LATITUDE", OracleDbType.Varchar2, 100, ParameterDirection.Input, mapa["P_DSC_LATITUDE"]),
                        OracleDataAccess.CreateParameter("P_DSC_LONGITUDE", OracleDbType.Varchar2, 100, ParameterDirection.Input, mapa["P_DSC_LONGITUDE"]),
                        OracleDataAccess.CreateParameter("P_DSC_EVENTO", OracleDbType.Varchar2, 4000, ParameterDirection.Input, Info.DscEvento),
                        OracleDataAccess.CreateParameter("P_NUM_INSCRITOS", OracleDbType.Int32, 50, ParameterDirection.Input, mapa["P_NUM_INSCRITOS"]),
                        OracleDataAccess.CreateParameter("P_NUM_PARTICIPANTES", OracleDbType.Int32, 50, ParameterDirection.Input, mapa["P_NUM_PARTICIPANTES"]),
                        OracleDataAccess.CreateParameter("P_DATA_EVENTO", OracleDbType.Date, 20, ParameterDirection.Input, data),
                        OracleDataAccess.CreateParameter("P_LINK_PORTAL", OracleDbType.Varchar2, 1000, ParameterDirection.Input, Info.LinkPortal),
                        OracleDataAccess.CreateParameter("P_IND_CANCELADO", OracleDbType.Char, 1, ParameterDirection.Input, mapa["P_IND_CANCELADO"]),
                        OracleDataAccess.CreateParameter("P_TPO_GEOMETRIA", OracleDbType.Varchar2, 150, ParameterDirection.Input, mapa["P_TPO_GEOMETRIA"])
                    };
                }

                OracleDataAccess.ExecuteNonQuery("GEOSIGA.PKG_DGE_ATENDIMENTO_MOVEL.SP_UPDATE", parametros, conn, trans);
                trans.Commit();
            }
            catch (Exception ex)
            {
                trans.Rollback();
                Exception negocio = (ex is AtendimentoMovelNegocioException) ? ex : TraduzirErroNegocio(ex);
                if (negocio != null) throw negocio;
                throw;
            }
            finally
            {
                conn.Close();
                conn.Dispose();
            }
        }

        // Cancela o evento (IND_CANCELADO = 'S'): deixa de aparecer no mapa.
        public void Desativar(string pCodigo)
        {
            OracleConnection conn = OracleDataAccess.GetOracleConnection();
            conn.Open();
            OracleTransaction trans = conn.BeginTransaction();

            try
            {
                OracleParameter[] parametros = new OracleParameter[] {
                OracleDataAccess.CreateParameter("P_ID", OracleDbType.Int32, 500, ParameterDirection.Input, Convert.ToInt32(pCodigo))};
                OracleDataAccess.ExecuteNonQuery("GEOSIGA.PKG_DGE_ATENDIMENTO_MOVEL.SP_DISABLE", parametros, conn, trans);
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

        // Reativa o evento (IND_CANCELADO = 'N'): volta a aparecer no mapa.
        // Exige a procedure SP_ENABLE no package PKG_DGE_ATENDIMENTO_MOVEL.
        public void Reativar(string pCodigo)
        {
            OracleConnection conn = OracleDataAccess.GetOracleConnection();
            conn.Open();
            OracleTransaction trans = conn.BeginTransaction();

            try
            {
                OracleParameter[] parametros = new OracleParameter[] {
                OracleDataAccess.CreateParameter("P_ID", OracleDbType.Int32, 500, ParameterDirection.Input, Convert.ToInt32(pCodigo))};
                OracleDataAccess.ExecuteNonQuery("GEOSIGA.PKG_DGE_ATENDIMENTO_MOVEL.SP_ENABLE", parametros, conn, trans);
                trans.Commit();
            }
            catch (OracleException oex)
            {
                trans.Rollback();
                // ORA-06550 / PLS-00302: SP_ENABLE ainda nao existe no package
                string m = oex.Message ?? string.Empty;
                if (oex.Number == 6550 && m.IndexOf("SP_ENABLE", StringComparison.OrdinalIgnoreCase) >= 0)
                    throw new AtendimentoMovelNegocioException(
                        "A procedure SP_ENABLE ainda nao existe no package PKG_DGE_ATENDIMENTO_MOVEL. Aplique a alteracao no banco antes de reativar.", oex);
                throw;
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

        public void IncluirImagem(string pId, string pLinkFoto)
        {
            OracleConnection conn = OracleDataAccess.GetOracleConnection();
            conn.Open();
            OracleTransaction trans = conn.BeginTransaction();

            try
            {
                OracleParameter[] parametros = new OracleParameter[] {
                 OracleDataAccess.CreateParameter("P_ID", OracleDbType.Int32, 150, ParameterDirection.Input, Convert.ToInt32(pId))
                ,OracleDataAccess.CreateParameter("P_LINK_FOTO", OracleDbType.Varchar2, 4000, ParameterDirection.Input, pLinkFoto)};
                OracleDataAccess.ExecuteNonQuery("GEOSIGA.PKG_DGE_ATENDIMENTO_MOVEL.SP_UPDATE_IMG", parametros, conn, trans);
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

        // ------------------------------------------------------------------
        // Geocodificacao reversa (mesmas chamadas do OficinasSebraeDAL)
        // ------------------------------------------------------------------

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
                    OracleDataAccess.CreateParameter("P_DSC_LONGITUDE", OracleDbType.Varchar2, 50, ParameterDirection.Input, lon)
                };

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
            catch { }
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
                    OracleDataAccess.CreateParameter("P_DSC_LATITUDE",  OracleDbType.Varchar2, 50, ParameterDirection.Input, lat),
                    OracleDataAccess.CreateParameter("P_DSC_LONGITUDE", OracleDbType.Varchar2, 50, ParameterDirection.Input, lon),
                    OracleDataAccess.CreateParameter("P_ENDERECO",      OracleDbType.RefCursor, -1, ParameterDirection.Output, null)
                };

                return OracleDataAccess.ExecuteDataTable("GEOSIGA.PKG_GEOCODIFICACAO_REVERSA.SP_ENDERECO_PROXIMO_DETALHE", parametros);
            }
            catch
            {
                return new DataTable();
            }
        }
    }

    /// <summary>
    /// Erro de regra de negocio (do package ou da propria DAL) com mensagem propria para exibir ao usuario.
    /// </summary>
    public class AtendimentoMovelNegocioException : Exception
    {
        public AtendimentoMovelNegocioException(string mensagem) : base(mensagem) { }
        public AtendimentoMovelNegocioException(string mensagem, Exception interna) : base(mensagem, interna) { }
    }
}
