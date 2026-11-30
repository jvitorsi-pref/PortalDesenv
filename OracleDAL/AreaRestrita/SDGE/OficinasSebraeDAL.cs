using Oracle.ManagedDataAccess.Client;
using System;
using System.Collections.Generic;
using PortalSiga.Model.AreaRestrita.SDGE;
using System.Data;
using System.Globalization;

namespace PortalSiga.OracleDAL.AreaRestrita.SDGE
{
    public class OficinasSebraeDAL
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

        // Introspecção direta no catálogo do Oracle (ALL_ARGUMENTS) para descobrir
        // a assinatura exata (nomes, tipos, ordem e IN/OUT) da procedure compilada no banco,
        // eliminando definitivamente o erro PLS-00306 em qualquer ambiente (Teste ou Produção).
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

                        OracleDbType dbType = OracleDbType.Varchar2;
                        int size = 4000;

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
                        if (dir == ParameterDirection.Output || argName == "P_ID_NOVO" || argName == "P_ID")
                        {
                            if (dir == ParameterDirection.Output)
                                paramIdNovo = p;
                        }
                        lista.Add(p);
                    }
                }
                return lista.ToArray();
            }
        }

        // Erros de regra de negócio do package (RAISE_APPLICATION_ERROR -20001 / -20002)
        // viram OficinasSebraeNegocioException, com a mensagem limpa para mostrar na tela.
        private static Exception TraduzirErroNegocio(Exception ex)
        {
            for (Exception e = ex; e != null; e = e.InnerException)
            {
                OracleException oex = e as OracleException;
                if (oex != null && (oex.Number == 20001 || oex.Number == 20002))
                {
                    string msg = oex.Message ?? string.Empty;
                    int ini = msg.IndexOf(": ", StringComparison.Ordinal);   // "ORA-20002: texto..."
                    string texto = ini >= 0 ? msg.Substring(ini + 2) : msg;
                    int fim = texto.IndexOf("ORA-", StringComparison.Ordinal); // "ORA-06512: at ..." (pilha)
                    if (fim >= 0) texto = texto.Substring(0, fim);
                    return new OficinasSebraeNegocioException(texto.Trim(), ex);
                }
            }
            return null;
        }

        public OficinasSebraeInfo Selecionar(string pId)
        {
            OracleParameter[] parametros = new OracleParameter[]
            {
                OracleDataAccess.CreateParameter("P_ID", OracleDbType.Int32, 20, ParameterDirection.Input, Convert.ToInt32(pId))
               ,OracleDataAccess.CreateParameter("P_DGE_OFICINAS_SEBRAE", OracleDbType.RefCursor, -1, ParameterDirection.Output, null)
            };
            DataTable dt = OracleDataAccess.ExecuteDataTable("GEOSIGA.PKG_DGE_OFICINAS_SEBRAE.SP_SELECT", parametros);

            if (dt.Rows.Count > 0)
            {
                DataRow dr = dt.Rows[0];
                return new OficinasSebraeInfo(dr["ID"].ToString()
                                            , dr["DSC_LOCAL"].ToString()
                                            , dr["DATA_EVENTO"].ToString()
                                            , dr["NUM_INSCRITOS"].ToString()
                                            , dr["NUM_PARTICIPANTES"].ToString()
                                            , dr["DSC_MODO"].ToString()
                                            , dr["LINK_FOTO"].ToString()
                                            , dr["COD_LOGRADOURO"].ToString()
                                            , dr["NOM_LOG"].ToString()
                                            , dr["NUM_LOGRADOURO"].ToString()
                                            , dr["COD_BAIRRO"].ToString()
                                            , dr["DSC_LATITUDE"].ToString()
                                            , dr["DSC_LONGITUDE"].ToString()
                                            , dr["LINK_PORTAL"].ToString()
                                            , dr["IND_CANCELADO"].ToString()
                                            , null);
            }
            else
            {
                return null;
            }
        }

        public string ObterCepDigital(string pId)
        {
            try
            {
                if (!int.TryParse(pId, out int id)) return string.Empty;
                OracleParameter[] parametros = new OracleParameter[]
                {
                    OracleDataAccess.CreateParameter("P_ID", OracleDbType.Int32, 20, ParameterDirection.Input, id)
                   ,OracleDataAccess.CreateParameter("P_DGE_OFICINAS_SEBRAE", OracleDbType.RefCursor, -1, ParameterDirection.Output, null)
                };
                DataTable dt = OracleDataAccess.ExecuteDataTable("GEOSIGA.PKG_DGE_OFICINAS_SEBRAE.SP_SELECT", parametros);
                if (dt.Rows.Count > 0 && dt.Columns.Contains("DSC_CEP_DIGITAL"))
                    return dt.Rows[0]["DSC_CEP_DIGITAL"].ToString().Trim();
            }
            catch { }
            return string.Empty;
        }

        public string Incluir(OficinasSebraeInfo Info)
        {
            return Incluir(Info, null);
        }

        public string Incluir(OficinasSebraeInfo Info, string cepDigital)
        {
            string id = "";
            OracleConnection conn = OracleDataAccess.GetOracleConnection();
            conn.Open();
            OracleTransaction trans = conn.BeginTransaction();

            object valCep = string.IsNullOrWhiteSpace(cepDigital) ? (object)DBNull.Value : cepDigital.Trim().ToUpperInvariant();
            object valTpoGeom = (Info.TpoGeometria == "LogNum" || Info.TpoGeometria == "LatLong") ? Info.TpoGeometria : (object)DBNull.Value;
            object valData = DateTime.TryParse(Info.DtaEvento, out DateTime dtEv) ? (object)dtEv : Convert.ToDateTime(Info.DtaEvento);
            object valFoto = string.IsNullOrEmpty(Info.LinkFoto) ? (object)DBNull.Value : Info.LinkFoto;
            object valCancelado = string.IsNullOrWhiteSpace(Info.IndCancelado) || Info.IndCancelado == "-1" ? "N" : Info.IndCancelado.Trim();

            var mapaValores = new Dictionary<string, object>(StringComparer.OrdinalIgnoreCase)
            {
                ["P_DSC_LOCAL"] = Info.DscLocal,
                ["P_DATA_EVENTO"] = valData,
                ["P_DTA_EVENTO"] = valData,
                ["P_NUM_INSCRITOS"] = ToInt32OrNull(Info.NumIns),
                ["P_NUM_PARTICIPANTES"] = ToInt32OrNull(Info.NumPart),
                ["P_DSC_MODO"] = Info.DscModo,
                ["P_COD_LOGRADOURO"] = ToInt32OrNull(Info.CodLog),
                ["P_NOM_LOGRADOURO"] = string.IsNullOrWhiteSpace(Info.NomLog) ? (object)DBNull.Value : Info.NomLog,
                ["P_NOM_LOG"] = string.IsNullOrWhiteSpace(Info.NomLog) ? (object)DBNull.Value : Info.NomLog,
                ["P_NUM_LOGRADOURO"] = ToInt32OrNull(Info.NumLog),
                ["P_COD_BAIRRO"] = ToInt32OrNull(Info.CodBairro),
                ["P_DSC_LATITUDE"] = NormalizarCoordenada(Info.DscLatitude),
                ["P_DSC_LONGITUDE"] = NormalizarCoordenada(Info.DscLongitude),
                ["P_LINK_FOTO"] = valFoto,
                ["P_DSC_LINK_FOTO"] = valFoto,
                ["P_LINK_PORTAL"] = Info.LinkPortal,
                ["P_DSC_LINK_PORTAL"] = Info.LinkPortal,
                ["P_IND_CANCELADO"] = valCancelado,
                ["P_TPO_GEOMETRIA"] = valTpoGeom,
                ["P_DSC_CEP_DIGITAL"] = valCep,
                ["P_CEP_DIGITAL"] = valCep
            };

            try
            {
                OracleParameter[] parametros = MontarParametrosDinamicos(
                    conn, trans, "PKG_DGE_OFICINAS_SEBRAE", "SP_INSERT", mapaValores, out OracleParameter paramOut);

                if (parametros == null || parametros.Length == 0)
                {
                    // Fallback estático caso ALL_ARGUMENTS não retorne linhas
                    paramOut = OracleDataAccess.CreateParameter("P_ID_NOVO", OracleDbType.Varchar2, 150, ParameterDirection.Output, null);
                    parametros = new OracleParameter[]
                    {
                        OracleDataAccess.CreateParameter("P_DSC_LOCAL", OracleDbType.Varchar2, 4000, ParameterDirection.Input, Info.DscLocal),
                        OracleDataAccess.CreateParameter("P_DATA_EVENTO", OracleDbType.Date, 10, ParameterDirection.Input, valData),
                        OracleDataAccess.CreateParameter("P_NUM_INSCRITOS", OracleDbType.Int32, 70, ParameterDirection.Input, ToInt32OrNull(Info.NumIns)),
                        OracleDataAccess.CreateParameter("P_NUM_PARTICIPANTES", OracleDbType.Int32, 70, ParameterDirection.Input, ToInt32OrNull(Info.NumPart)),
                        OracleDataAccess.CreateParameter("P_DSC_MODO", OracleDbType.Varchar2, 200, ParameterDirection.Input, Info.DscModo),
                        OracleDataAccess.CreateParameter("P_COD_LOGRADOURO", OracleDbType.Int32, 20, ParameterDirection.Input, ToInt32OrNull(Info.CodLog)),
                        OracleDataAccess.CreateParameter("P_NUM_LOGRADOURO", OracleDbType.Int32, 20, ParameterDirection.Input, ToInt32OrNull(Info.NumLog)),
                        OracleDataAccess.CreateParameter("P_COD_BAIRRO", OracleDbType.Int32, 20, ParameterDirection.Input, ToInt32OrNull(Info.CodBairro)),
                        OracleDataAccess.CreateParameter("P_DSC_LATITUDE", OracleDbType.Varchar2, 50, ParameterDirection.Input, NormalizarCoordenada(Info.DscLatitude)),
                        OracleDataAccess.CreateParameter("P_DSC_LONGITUDE", OracleDbType.Varchar2, 50, ParameterDirection.Input, NormalizarCoordenada(Info.DscLongitude)),
                        OracleDataAccess.CreateParameter("P_LINK_FOTO", OracleDbType.Varchar2, 1000, ParameterDirection.Input, valFoto),
                        OracleDataAccess.CreateParameter("P_LINK_PORTAL", OracleDbType.Varchar2, 1000, ParameterDirection.Input, Info.LinkPortal),
                        OracleDataAccess.CreateParameter("P_TPO_GEOMETRIA", OracleDbType.Varchar2, 150, ParameterDirection.Input, valTpoGeom),
                        paramOut
                    };
                }

                OracleDataAccess.ExecuteNonQuery("GEOSIGA.PKG_DGE_OFICINAS_SEBRAE.SP_INSERT", parametros, conn, trans);
                trans.Commit();

                if (paramOut != null && paramOut.Value != null && paramOut.Value != DBNull.Value)
                {
                    id = paramOut.Value.ToString();
                }
                return id;
            }
            catch (Exception ex)
            {
                trans.Rollback();
                Exception negocio = TraduzirErroNegocio(ex);
                if (negocio != null) throw negocio;
                throw ex;
            }
            finally
            {
                conn.Close();
                conn.Dispose();
            }
        }

        public void Alterar(OficinasSebraeInfo Info)
        {
            Alterar(Info, null);
        }

        public void Alterar(OficinasSebraeInfo Info, string cepDigital)
        {
            OracleConnection conn = OracleDataAccess.GetOracleConnection();
            conn.Open();
            OracleTransaction trans = conn.BeginTransaction();

            object valCep = string.IsNullOrWhiteSpace(cepDigital) ? (object)DBNull.Value : cepDigital.Trim().ToUpperInvariant();
            object valTpoGeom = (Info.TpoGeometria == "LogNum" || Info.TpoGeometria == "LatLong") ? Info.TpoGeometria : (object)DBNull.Value;
            object valData = DateTime.TryParse(Info.DtaEvento, out DateTime dtEv) ? (object)dtEv : Convert.ToDateTime(Info.DtaEvento);
            object valFoto = string.IsNullOrEmpty(Info.LinkFoto) ? (object)DBNull.Value : Info.LinkFoto;
            object valCancelado = string.IsNullOrWhiteSpace(Info.IndCancelado) || Info.IndCancelado == "-1" ? "N" : Info.IndCancelado.Trim();

            var mapaValores = new Dictionary<string, object>(StringComparer.OrdinalIgnoreCase)
            {
                ["P_ID"] = Convert.ToInt32(Info.Id),
                ["P_DSC_LOCAL"] = Info.DscLocal,
                ["P_DATA_EVENTO"] = valData,
                ["P_DTA_EVENTO"] = valData,
                ["P_NUM_INSCRITOS"] = ToInt32OrNull(Info.NumIns),
                ["P_NUM_PARTICIPANTES"] = ToInt32OrNull(Info.NumPart),
                ["P_DSC_MODO"] = Info.DscModo,
                ["P_LINK_FOTO"] = valFoto,
                ["P_DSC_LINK_FOTO"] = valFoto,
                ["P_COD_LOGRADOURO"] = ToInt32OrNull(Info.CodLog),
                ["P_NOM_LOGRADOURO"] = string.IsNullOrWhiteSpace(Info.NomLog) ? (object)DBNull.Value : Info.NomLog,
                ["P_NOM_LOG"] = string.IsNullOrWhiteSpace(Info.NomLog) ? (object)DBNull.Value : Info.NomLog,
                ["P_NUM_LOGRADOURO"] = ToInt32OrNull(Info.NumLog),
                ["P_COD_BAIRRO"] = ToInt32OrNull(Info.CodBairro),
                ["P_DSC_LATITUDE"] = NormalizarCoordenada(Info.DscLatitude),
                ["P_DSC_LONGITUDE"] = NormalizarCoordenada(Info.DscLongitude),
                ["P_LINK_PORTAL"] = Info.LinkPortal,
                ["P_DSC_LINK_PORTAL"] = Info.LinkPortal,
                ["P_IND_CANCELADO"] = valCancelado,
                ["P_TPO_GEOMETRIA"] = valTpoGeom,
                ["P_DSC_CEP_DIGITAL"] = valCep,
                ["P_CEP_DIGITAL"] = valCep
            };

            try
            {
                OracleParameter[] parametros = MontarParametrosDinamicos(
                    conn, trans, "PKG_DGE_OFICINAS_SEBRAE", "SP_UPDATE", mapaValores, out _);

                if (parametros == null || parametros.Length == 0)
                {
                    parametros = new OracleParameter[]
                    {
                        OracleDataAccess.CreateParameter("P_ID", OracleDbType.Int32, 20, ParameterDirection.Input, Convert.ToInt32(Info.Id)),
                        OracleDataAccess.CreateParameter("P_DSC_LOCAL", OracleDbType.Varchar2, 4000, ParameterDirection.Input, Info.DscLocal),
                        OracleDataAccess.CreateParameter("P_DATA_EVENTO", OracleDbType.Date, 10, ParameterDirection.Input, valData),
                        OracleDataAccess.CreateParameter("P_NUM_INSCRITOS", OracleDbType.Int32, 70, ParameterDirection.Input, ToInt32OrNull(Info.NumIns)),
                        OracleDataAccess.CreateParameter("P_NUM_PARTICIPANTES", OracleDbType.Int32, 70, ParameterDirection.Input, ToInt32OrNull(Info.NumPart)),
                        OracleDataAccess.CreateParameter("P_DSC_MODO", OracleDbType.Varchar2, 200, ParameterDirection.Input, Info.DscModo),
                        OracleDataAccess.CreateParameter("P_LINK_FOTO", OracleDbType.Varchar2, 4000, ParameterDirection.Input, valFoto),
                        OracleDataAccess.CreateParameter("P_COD_LOGRADOURO", OracleDbType.Int32, 20, ParameterDirection.Input, ToInt32OrNull(Info.CodLog)),
                        OracleDataAccess.CreateParameter("P_NUM_LOGRADOURO", OracleDbType.Int32, 20, ParameterDirection.Input, ToInt32OrNull(Info.NumLog)),
                        OracleDataAccess.CreateParameter("P_COD_BAIRRO", OracleDbType.Int32, 20, ParameterDirection.Input, ToInt32OrNull(Info.CodBairro)),
                        OracleDataAccess.CreateParameter("P_DSC_LATITUDE", OracleDbType.Varchar2, 50, ParameterDirection.Input, NormalizarCoordenada(Info.DscLatitude)),
                        OracleDataAccess.CreateParameter("P_DSC_LONGITUDE", OracleDbType.Varchar2, 50, ParameterDirection.Input, NormalizarCoordenada(Info.DscLongitude)),
                        OracleDataAccess.CreateParameter("P_LINK_PORTAL", OracleDbType.Varchar2, 1000, ParameterDirection.Input, Info.LinkPortal),
                        OracleDataAccess.CreateParameter("P_IND_CANCELADO", OracleDbType.Char, 1, ParameterDirection.Input, valCancelado),
                        OracleDataAccess.CreateParameter("P_TPO_GEOMETRIA", OracleDbType.Varchar2, 150, ParameterDirection.Input, valTpoGeom)
                    };
                }

                OracleDataAccess.ExecuteNonQuery("GEOSIGA.PKG_DGE_OFICINAS_SEBRAE.SP_UPDATE", parametros, conn, trans);
                trans.Commit();
            }
            catch (Exception ex)
            {
                trans.Rollback();
                Exception negocio = TraduzirErroNegocio(ex);
                if (negocio != null) throw negocio;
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
            OracleParameter[] parametros = new OracleParameter[]
            {
                OracleDataAccess.CreateParameter("P_DGE_OFICINAS_SEBRAE", OracleDbType.RefCursor, -1, ParameterDirection.Output, null)
            };
            DataTable dt = OracleDataAccess.ExecuteDataTable("GEOSIGA.PKG_DGE_OFICINAS_SEBRAE.SP_LIST", parametros);
            return dt;
        }

        public void Desativar(string pId)
        {
            OracleConnection conn = OracleDataAccess.GetOracleConnection();
            conn.Open();
            OracleTransaction trans = conn.BeginTransaction();

            try
            {
                OracleParameter[] parametros = new OracleParameter[]
                {
                    OracleDataAccess.CreateParameter("P_ID", OracleDbType.Int32, 500, ParameterDirection.Input, Convert.ToInt32(pId))
                };
                OracleDataAccess.ExecuteNonQuery("GEOSIGA.PKG_DGE_OFICINAS_SEBRAE.SP_DISABLE", parametros, conn, trans);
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

        public void Reativar(string pId)
        {
            OracleConnection conn = OracleDataAccess.GetOracleConnection();
            conn.Open();
            OracleTransaction trans = conn.BeginTransaction();

            try
            {
                OracleParameter[] parametros = new OracleParameter[]
                {
                    OracleDataAccess.CreateParameter("P_ID", OracleDbType.Int32, 500, ParameterDirection.Input, Convert.ToInt32(pId))
                };
                OracleDataAccess.ExecuteNonQuery("GEOSIGA.PKG_DGE_OFICINAS_SEBRAE.SP_ENABLE", parametros, conn, trans);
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

        public void InserirLink(string pId, string pDscLinkFoto)
        {
            OracleConnection conn = OracleDataAccess.GetOracleConnection();
            conn.Open();
            OracleTransaction trans = conn.BeginTransaction();

            try
            {
                OracleParameter[] parametros = new OracleParameter[]
                {
                    OracleDataAccess.CreateParameter("P_ID", OracleDbType.Int32, 20, ParameterDirection.Input, Convert.ToInt32(pId))
                   ,OracleDataAccess.CreateParameter("P_LINK_FOTO", OracleDbType.Varchar2, 1000, ParameterDirection.Input, string.IsNullOrEmpty(pDscLinkFoto) ? (object)DBNull.Value : pDscLinkFoto)
                };
                OracleDataAccess.ExecuteNonQuery("GEOSIGA.PKG_DGE_OFICINAS_SEBRAE.SP_UPDATE_LINK", parametros, conn, trans);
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
    /// Erro de regra de negócio vindo do package (ex.: número de logradouro inexistente,
    /// localização não determinada). A mensagem é própria para exibir ao usuário.
    /// </summary>
    public class OficinasSebraeNegocioException : Exception
    {
        public OficinasSebraeNegocioException(string mensagem) : base(mensagem) { }
        public OficinasSebraeNegocioException(string mensagem, Exception interna) : base(mensagem, interna) { }
    }
}
