using System;
using System.Data;
using System.Linq;
using PortalSiga.Model.AreaRestrita.Tecnologia;
using Newtonsoft.Json;
using Oracle.ManagedDataAccess.Client;

namespace PortalSiga.OracleDAL.AreaRestrita.Tecnologia
{
    public class WifiIndoorDAL
    {
        string GetString(object value)
        {
            return value == DBNull.Value ? null : value.ToString();
        }

        int TryParseInt(string valor)
        {
            return int.TryParse(valor, out int resultado) ? resultado : 0;
        }

        public WifiIndoorInfo Selecionar(string pCodigo)
        {
            OracleParameter[] parametros = new OracleParameter[] {
            OracleDataAccess.CreateParameter("P_ID", OracleDbType.Int32,100, ParameterDirection.Input, Convert.ToInt32(pCodigo))
            ,OracleDataAccess.CreateParameter("P_TEC_WIFI_INDOOR", OracleDbType.RefCursor, -1, ParameterDirection.Output, null)};
            DataTable dtInfo = OracleDataAccess.ExecuteDataTable("GEOSIGA.PKG_TEC_WIFI_INDOOR.SP_SELECT", parametros);

            if (dtInfo.Rows.Count > 0)
            {
                DataRow drInfo = dtInfo.Rows[0];
                return new WifiIndoorInfo(
                        id: GetString(drInfo["ID"]),
                        totalAparelho: GetString(drInfo["TOTAL_APARELHO"]),
                        totalAparelhoOn: GetString(drInfo["TOTAL_APARELHO_ON"]),
                        totalAparelhoOff: GetString(drInfo["TOTAL_APARELHO_OFF"]),
                        codLogradouro: GetString(drInfo["COD_LOGRADOURO"]),
                        numLogradouro: GetString(drInfo["NUM_LOGRADOURO"]),
                        codBairro: GetString(drInfo["COD_BAIRRO"]),
                        tpoLocal: GetString(drInfo["TPO_LOCAL"]),
                        nomLocal: GetString(drInfo["NOM_LOCAL"]),
                        dscLatitude: GetString(drInfo["DSC_LATITUDE"]),
                        dscLongitude: GetString(drInfo["DSC_LONGITUDE"]),
                        tpoEquipamento: GetString(drInfo["TPO_EQUIPAMENTO"])
                    );
            }
            else
            {
                return null;
            }
        }
        public void Incluir(WifiIndoorInfo Info)
        {
            OracleConnection conn = OracleDataAccess.GetOracleConnection();
            conn.Open();
            OracleTransaction trans = conn.BeginTransaction();
            var json = JsonConvert.SerializeObject(Info);
            Info.DscLatitude = Info.DscLatitude.Replace(',', '.');
            Info.DscLongitude = Info.DscLongitude.Replace(',', '.');

            try
            {
                OracleParameter[] parametros = new OracleParameter[] {

                    OracleDataAccess.CreateParameter("P_TOTAL_APARELHO", OracleDbType.Int32, 50, ParameterDirection.Input,
                        TryParseInt(Info.TotalAparelho)),

                    OracleDataAccess.CreateParameter("P_TOTAL_APARELHO_ON", OracleDbType.Int32, 50, ParameterDirection.Input,
                        TryParseInt(Info.TotalAparelhoOn)),

                    OracleDataAccess.CreateParameter("P_TOTAL_APARELHO_OFF", OracleDbType.Int32, 50, ParameterDirection.Input,
                        TryParseInt(Info.TotalAparelhoOff)),

                    OracleDataAccess.CreateParameter("P_COD_LOGRADOURO", OracleDbType.Int32, 50, ParameterDirection.Input,
                        TryParseInt(Info.CodLogradouro)),

                    OracleDataAccess.CreateParameter("P_NUM_LOGRADOURO", OracleDbType.Int32, 50, ParameterDirection.Input,
                        TryParseInt(Info.NumLogradouro)),

                    OracleDataAccess.CreateParameter("P_COD_BAIRRO", OracleDbType.Int32, 50, ParameterDirection.Input,
                        TryParseInt(Info.CodBairro)),

                    OracleDataAccess.CreateParameter("P_TPO_LOCAL", OracleDbType.Varchar2, 500, ParameterDirection.Input,
                        !string.IsNullOrEmpty(Info.TpoLocal) ? Info.TpoLocal : ""),

                    OracleDataAccess.CreateParameter("P_NOM_LOCAL", OracleDbType.Varchar2, 1000, ParameterDirection.Input,
                        !string.IsNullOrEmpty(Info.NomLocal) ? Info.NomLocal : ""),

                    OracleDataAccess.CreateParameter("P_DSC_LATITUDE", OracleDbType.Varchar2, 1000, ParameterDirection.Input,
                        !string.IsNullOrEmpty(Info.DscLatitude) ? Info.DscLatitude : ""),

                    OracleDataAccess.CreateParameter("P_DSC_LONGITUDE", OracleDbType.Varchar2, 1000, ParameterDirection.Input,
                        !string.IsNullOrEmpty(Info.DscLongitude) ? Info.DscLongitude : ""),

                    OracleDataAccess.CreateParameter("P_TPO_EQUIPAMENTO", OracleDbType.Varchar2, 1000, ParameterDirection.Input,
                        !string.IsNullOrEmpty(Info.TpoEquipamento) ? Info.TpoEquipamento : ""),

                    OracleDataAccess.CreateParameter("P_TPO_GEOMETRIA", OracleDbType.Varchar2, 150, ParameterDirection.Input,
                        !string.IsNullOrEmpty(Info.TpoGeometria) ? Info.TpoGeometria : "")
                    };

                var dict = parametros.ToDictionary(p => p.ParameterName, p => p.Value == DBNull.Value ? null : p.Value);
                var jsonParams = JsonConvert.SerializeObject(dict);

                OracleDataAccess.ExecuteNonQuery(
                    "GEOSIGA.PKG_TEC_WIFI_INDOOR.SP_INSERT",
                    parametros,
                    conn,
                    trans
                );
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
        public void Alterar(WifiIndoorInfo Info)
        {
            OracleConnection conn = OracleDataAccess.GetOracleConnection();
            conn.Open();
            OracleTransaction trans = conn.BeginTransaction();

            try
            {
                OracleParameter[] parametros = new OracleParameter[] {
                    OracleDataAccess.CreateParameter("P_ID", OracleDbType.Int32,50, ParameterDirection.Input, Info.Id),

                    OracleDataAccess.CreateParameter("P_TOTAL_APARELHO", OracleDbType.Int32, 50, ParameterDirection.Input,
                        TryParseInt(Info.TotalAparelho)),

                    OracleDataAccess.CreateParameter("P_TOTAL_APARELHO_ON", OracleDbType.Int32, 50, ParameterDirection.Input,
                        TryParseInt(Info.TotalAparelhoOn)),

                    OracleDataAccess.CreateParameter("P_TOTAL_APARELHO_OFF", OracleDbType.Int32, 50, ParameterDirection.Input,
                        TryParseInt(Info.TotalAparelhoOff)),

                    OracleDataAccess.CreateParameter("P_COD_LOGRADOURO", OracleDbType.Int32, 50, ParameterDirection.Input,
                        TryParseInt(Info.CodLogradouro)),

                    OracleDataAccess.CreateParameter("P_NUM_LOGRADOURO", OracleDbType.Int32, 50, ParameterDirection.Input,
                        TryParseInt(Info.NumLogradouro)),

                    OracleDataAccess.CreateParameter("P_COD_BAIRRO", OracleDbType.Int32, 50, ParameterDirection.Input,
                        TryParseInt(Info.CodBairro)),

                    OracleDataAccess.CreateParameter("P_DSC_LATITUDE", OracleDbType.Varchar2, 1000, ParameterDirection.Input,
                        !string.IsNullOrEmpty(Info.DscLatitude) ? Info.DscLatitude : ""),

                    OracleDataAccess.CreateParameter("P_DSC_LONGITUDE", OracleDbType.Varchar2, 1000, ParameterDirection.Input,
                        !string.IsNullOrEmpty(Info.DscLongitude) ? Info.DscLongitude : ""),

                    OracleDataAccess.CreateParameter("P_TPO_LOCAL", OracleDbType.Varchar2, 500, ParameterDirection.Input,
                        !string.IsNullOrEmpty(Info.TpoLocal) ? Info.TpoLocal : ""),

                    OracleDataAccess.CreateParameter("P_NOM_LOCAL", OracleDbType.Varchar2, 1000, ParameterDirection.Input,
                        !string.IsNullOrEmpty(Info.NomLocal) ? Info.NomLocal : ""),

                    OracleDataAccess.CreateParameter("P_TPO_EQUIPAMENTO", OracleDbType.Varchar2, 1000, ParameterDirection.Input,
                        !string.IsNullOrEmpty(Info.TpoEquipamento) ? Info.TpoEquipamento : ""),

                    OracleDataAccess.CreateParameter("P_TPO_GEOMETRIA", OracleDbType.Varchar2, 150, ParameterDirection.Input,
                        !string.IsNullOrEmpty(Info.TpoGeometria) ? Info.TpoGeometria : "")
                    };

                OracleDataAccess.ExecuteNonQuery("GEOSIGA.PKG_TEC_WIFI_INDOOR.SP_UPDATE", parametros, conn, trans);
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
        public void Deletar(string pCodigo)
        {
            OracleConnection conn = OracleDataAccess.GetOracleConnection();
            conn.Open();
            OracleTransaction trans = conn.BeginTransaction();

            try
            {
                OracleParameter[] parametros = new OracleParameter[] {
                OracleDataAccess.CreateParameter("P_ID", OracleDbType.Int32, 500, ParameterDirection.Input, Convert.ToInt32(pCodigo))};
                OracleDataAccess.ExecuteNonQuery("GEOSIGA.PKG_TEC_WIFI_INDOOR.SP_DELETE", parametros, conn, trans);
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
            OracleDataAccess.CreateParameter("P_TEC_WIFI_INDOOR", OracleDbType.RefCursor, -1, ParameterDirection.Output, null)};
            DataTable dt = OracleDataAccess.ExecuteDataTable("GEOSIGA.PKG_TEC_WIFI_INDOOR.SP_LIST", parametros);
            return dt;
        }
    }
}