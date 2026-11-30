using Oracle.ManagedDataAccess.Client;
using PortalSiga.Model.AreaRestrita.Transito;
using PortalSiga.OracleDAL;
using System;
using System.Data;

namespace PortalSiga.OracleDAL.AreaRestrita.Transito
{
    public class InfoSigaDAL
    {

        public void Incluir(InfoSigaInfo Infosiga)
        {
            OracleConnection conn = OracleDataAccess.GetOracleConnection();
            conn.Open();
            OracleTransaction trans = conn.BeginTransaction();
            try
            {
                OracleParameter[] parametros = new OracleParameter[] {
                 OracleDataAccess.CreateParameter("P_NUM_DELEGACIA", OracleDbType.Int32, 100, ParameterDirection.Input, Convert.ToInt32(Infosiga.NUM_DELEGACIA))
                ,OracleDataAccess.CreateParameter("P_NUM_BO_RDO", OracleDbType.Int32, 100, ParameterDirection.Input, Convert.ToInt32(Infosiga.NUM_BO_RDO))
                ,OracleDataAccess.CreateParameter("P_ANO_BO_RDO", OracleDbType.Int32, 100, ParameterDirection.Input, Convert.ToInt32(Infosiga.ANO_BO_RDO))
                ,OracleDataAccess.CreateParameter("P_DTA_OBITO", OracleDbType.Date, 10, ParameterDirection.Input, Convert.ToDateTime(Infosiga.DTA_OBITO))
                ,OracleDataAccess.CreateParameter("P_DTA_ACIDENTE", OracleDbType.Date, 10, ParameterDirection.Input, Convert.ToDateTime(Infosiga.DTA_ACIDENTE))
                ,OracleDataAccess.CreateParameter("P_DIA_SEMANA", OracleDbType.Varchar2, 100, ParameterDirection.Input, Infosiga.DIA_SEMANA)
                ,OracleDataAccess.CreateParameter("P_HORA_ACIDENTE", OracleDbType.Varchar2, 100, ParameterDirection.Input, Infosiga.HORA_ACIDENTE)
                ,OracleDataAccess.CreateParameter("P_DSC_LOGRADOURO", OracleDbType.Varchar2, 100, ParameterDirection.Input, Infosiga.DSC_LOGRADOURO)
                ,OracleDataAccess.CreateParameter("P_NUM_KM", OracleDbType.Varchar2, 100, ParameterDirection.Input, Infosiga.NUM_KM)
                ,OracleDataAccess.CreateParameter("P_LATITUDE", OracleDbType.Varchar2, 100, ParameterDirection.Input, Infosiga.LATITUDE)
                ,OracleDataAccess.CreateParameter("P_LONGITUDE", OracleDbType.Varchar2, 100, ParameterDirection.Input, Infosiga.LONGITUDE)
                ,OracleDataAccess.CreateParameter("P_TPO_VEICULO_VITIMA", OracleDbType.Varchar2, 100, ParameterDirection.Input, Infosiga.TPO_VEICULO_VITIMA)
                ,OracleDataAccess.CreateParameter("P_TPO_VITIMA", OracleDbType.Varchar2, 100, ParameterDirection.Input, Infosiga.TPO_VITIMA)
                ,OracleDataAccess.CreateParameter("P_DSC_LOCAL_OBITO", OracleDbType.Varchar2, 100, ParameterDirection.Input, Infosiga.DSC_LOCAL_OBITO)
                ,OracleDataAccess.CreateParameter("P_TPO_ACIDENTE", OracleDbType.Varchar2, 100, ParameterDirection.Input, Infosiga.TPO_ACIDENTE)
                ,OracleDataAccess.CreateParameter("P_SUBTPO_ACIDENTE", OracleDbType.Varchar2, 100, ParameterDirection.Input, Infosiga.SUBTPO_ACIDENTE)
                ,OracleDataAccess.CreateParameter("P_DSC_SEXO", OracleDbType.Varchar2, 100, ParameterDirection.Input, Infosiga.DSC_SEXO)
                ,OracleDataAccess.CreateParameter("P_DSC_FAIXA_ETARIA", OracleDbType.Varchar2, 100, ParameterDirection.Input, Infosiga.DSC_FAIXA_ETARIA)
                ,OracleDataAccess.CreateParameter("P_NUM_IDADE", OracleDbType.Varchar2, 100, ParameterDirection.Input, Infosiga.NUM_IDADE)
                ,OracleDataAccess.CreateParameter("P_OUTRO_VEICULO_ENVOLVIDO", OracleDbType.Varchar2, 100, ParameterDirection.Input, Infosiga.OUTRO_VEICULO_ENVOLVIDO)
                ,OracleDataAccess.CreateParameter("P_TEMPO_ACIDENTE_OBITO", OracleDbType.Varchar2, 100, ParameterDirection.Input, Infosiga.TEMPO_ACIDENTE_OBITO)};
                OracleDataAccess.ExecuteNonQuery("GEOSIGA.PKG_EAT_INFOSIGA.SP_CARREGA_INFOSIGA", parametros);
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
        public DataTable Quantitativo()
        {
            OracleParameter[] parametros = new OracleParameter[] {
            OracleDataAccess.CreateParameter("P_INFOSIGA", OracleDbType.RefCursor, -1, ParameterDirection.Output, null)};
            DataTable dtInfosiga = OracleDataAccess.ExecuteDataTable("GEOSIGA.PKG_EAT_INFOSIGA.SP_QUANTITATIVO", parametros);
            return dtInfosiga;
        }
        public DataTable ListaMapeado()
        {
            OracleParameter[] parametros = new OracleParameter[] {
            OracleDataAccess.CreateParameter("P_INFOSIGA", OracleDbType.RefCursor, -1, ParameterDirection.Output, null)};
            DataTable dtInfosiga = OracleDataAccess.ExecuteDataTable("GEOSIGA.PKG_EAT_INFOSIGA.SP_SEL_COM_GEOM", parametros);
            return dtInfosiga;
        }
        public DataTable ListaNaoMapeado()
        {
            OracleParameter[] parametros = new OracleParameter[] {
            OracleDataAccess.CreateParameter("P_INFOSIGA", OracleDbType.RefCursor, -1, ParameterDirection.Output, null)};
            DataTable dtInfosiga = OracleDataAccess.ExecuteDataTable("GEOSIGA.PKG_EAT_INFOSIGA.SP_SEL_SEM_GEOM", parametros);
            return dtInfosiga;
        }
    }
}