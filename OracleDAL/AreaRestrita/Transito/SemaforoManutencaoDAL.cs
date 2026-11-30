using PortalSiga.Model.AreaRestrita.Transito;
using System.Data;
using Oracle.ManagedDataAccess.Client;
using System;

namespace PortalSiga.OracleDAL.AreaRestrita.Transito
{
    public class SemaforoManutencaoDAL
    {
        public void Incluir(SemaforoManutencaoInfo Info)
        {
            OracleConnection conn = OracleDataAccess.GetOracleConnection();
            conn.Open();
            OracleTransaction trans = conn.BeginTransaction();

            try
            {
                OracleParameter[] parametros = new OracleParameter[] {
                 OracleDataAccess.CreateParameter("P_ID_COD_SEMAFORO", OracleDbType.Int32,50, ParameterDirection.Input, Convert.ToInt32(Info.ID_COD_SEMAFORO))
                ,OracleDataAccess.CreateParameter("P_DTA_INICIAL", OracleDbType.Date,10, ParameterDirection.Input, Convert.ToDateTime(Info.DTA_CADASTRO))
                ,OracleDataAccess.CreateParameter("P_DTA_FINAL", OracleDbType.Date,10, ParameterDirection.Input, Convert.ToDateTime(Info.DTA_CADASTROFINAL))
                ,OracleDataAccess.CreateParameter("P_HRA_INICIAL", OracleDbType.Varchar2,50, ParameterDirection.Input, Info.HRA_CADASTRO)
                ,OracleDataAccess.CreateParameter("P_HRA_FINAL", OracleDbType.Varchar2,50, ParameterDirection.Input, Info.HRA_CADASTROFINAL)
                ,OracleDataAccess.CreateParameter("P_COD_EQUIPE", OracleDbType.Varchar2,50, ParameterDirection.Input, Info.COD_EQUIPE)
                ,OracleDataAccess.CreateParameter("P_DSC_COND_SEMAFORO", OracleDbType.Varchar2,50, ParameterDirection.Input, Info.CONDICAO_SEMAFORO)
                ,OracleDataAccess.CreateParameter("P_DSC_SERVICO", OracleDbType.Varchar2,50, ParameterDirection.Input, Info.SERV_SERVICO)
                ,OracleDataAccess.CreateParameter("P_DSC_OBSERVACAO", OracleDbType.Varchar2,500, ParameterDirection.Input, Info.OBSERVACAO)
                ,OracleDataAccess.CreateParameter("P_NUM_ABRACADEIRA", OracleDbType.Decimal,50, ParameterDirection.Input, Convert.ToDecimal(Info.ABRACADEIRA))
                ,OracleDataAccess.CreateParameter("P_NUM_ANTEPARO", OracleDbType.Decimal,50, ParameterDirection.Input, Convert.ToDecimal(Info.ANTEPARO))
                ,OracleDataAccess.CreateParameter("P_NUM_BOTOEIRAS", OracleDbType.Decimal,50, ParameterDirection.Input, Convert.ToDecimal(Info.BOTOEIRAS))
                ,OracleDataAccess.CreateParameter("P_NUM_BRACOPROJETADO", OracleDbType.Decimal,50, ParameterDirection.Input, Convert.ToDecimal(Info.BRACOPROJETADO))
                ,OracleDataAccess.CreateParameter("P_NUM_BRAQUETES", OracleDbType.Decimal,50, ParameterDirection.Input, Convert.ToDecimal(Info.BRAQUETES))
                ,OracleDataAccess.CreateParameter("P_NUM_CAIXAPASSAGEM", OracleDbType.Decimal,50, ParameterDirection.Input, Convert.ToDecimal(Info.CAIXAPASSAGEM))
                ,OracleDataAccess.CreateParameter("P_NUM_COBREFOCOVEIC", OracleDbType.Decimal,50, ParameterDirection.Input, Convert.ToDecimal(Info.COBREFOCOVEIC))
                ,OracleDataAccess.CreateParameter("P_NUM_COBREFOCOPED", OracleDbType.Decimal,50, ParameterDirection.Input, Convert.ToDecimal(Info.COBREFOCOPED))
                ,OracleDataAccess.CreateParameter("P_NUM_COL_101MM", OracleDbType.Decimal,50, ParameterDirection.Input,  Convert.ToDecimal(Info.COL_101MM))
                ,OracleDataAccess.CreateParameter("P_NUM_COL_114MM", OracleDbType.Decimal,50, ParameterDirection.Input,  Convert.ToDecimal(Info.COL_114MM))
                ,OracleDataAccess.CreateParameter("P_NUM_DUTOS100", OracleDbType.Decimal,50, ParameterDirection.Input,  Convert.ToDecimal(Info.DUTOS100))
                ,OracleDataAccess.CreateParameter("P_NUM_FUZIVEL", OracleDbType.Decimal,50, ParameterDirection.Input,  Convert.ToDecimal(Info.FUZIVEL))
                ,OracleDataAccess.CreateParameter("P_NUM_RECEPTACULO", OracleDbType.Decimal,50, ParameterDirection.Input,  Convert.ToDecimal(Info.RECEPTACULO))
                ,OracleDataAccess.CreateParameter("P_NUM_RELE", OracleDbType.Decimal,50, ParameterDirection.Input,  Convert.ToDecimal(Info.RELE))
                ,OracleDataAccess.CreateParameter("P_NUM_ROLDANA", OracleDbType.Decimal,50, ParameterDirection.Input,  Convert.ToDecimal(Info.ROLDANA))
                ,OracleDataAccess.CreateParameter("P_NUM_SUPORTE_101", OracleDbType.Decimal,50, ParameterDirection.Input,  Convert.ToDecimal(Info.SUPORTE_101))
                ,OracleDataAccess.CreateParameter("P_NUM_SUPORTE_114", OracleDbType.Decimal,50, ParameterDirection.Input,  Convert.ToDecimal(Info.SUPORTE_114))
                ,OracleDataAccess.CreateParameter("P_NUM_SUPORTEBASCUL", OracleDbType.Decimal,50, ParameterDirection.Input,  Convert.ToDecimal(Info.SUPORTEBASCUL))
                ,OracleDataAccess.CreateParameter("P_NUM_TRIAC", OracleDbType.Decimal,50, ParameterDirection.Input,  Convert.ToDecimal(Info.TRIAC))
                ,OracleDataAccess.CreateParameter("P_NUM_CABO_2X10MM", OracleDbType.Decimal,50, ParameterDirection.Input,  Convert.ToDecimal(Info.CABO_2X10MM))
                ,OracleDataAccess.CreateParameter("P_NUM_CABO_2X40MM", OracleDbType.Decimal,50, ParameterDirection.Input,  Convert.ToDecimal(Info.CABO_2X40MM))
                ,OracleDataAccess.CreateParameter("P_NUM_CABO_4X15MM", OracleDbType.Decimal,50, ParameterDirection.Input,  Convert.ToDecimal(Info.CABO_4X15MM))
                ,OracleDataAccess.CreateParameter("P_NUM_CABO_2X25MM", OracleDbType.Decimal,50, ParameterDirection.Input,  Convert.ToDecimal(Info.CABO_2X25MM))
                ,OracleDataAccess.CreateParameter("P_NUM_CABO_FLAT", OracleDbType.Decimal,50, ParameterDirection.Input,  Convert.ToDecimal(Info.CABO_FLAT))
                ,OracleDataAccess.CreateParameter("P_NUM_LIGACAO_SEMAFORO", OracleDbType.Decimal,50, ParameterDirection.Input,  Convert.ToDecimal(Info.LIGACAO_SEMAFORO))
                ,OracleDataAccess.CreateParameter("P_NUM_REPAROBRACO", OracleDbType.Decimal,50, ParameterDirection.Input,  Convert.ToDecimal(Info.REPAROBRACO))
                ,OracleDataAccess.CreateParameter("P_NUM_REPAROCAIXAPASSAGEM", OracleDbType.Decimal,50, ParameterDirection.Input,  Convert.ToDecimal(Info.REPAROCAIXAPASSAGEM))
                ,OracleDataAccess.CreateParameter("P_NUM_REPARO101", OracleDbType.Decimal,50, ParameterDirection.Input,  Convert.ToDecimal(Info.REPARO101))
                ,OracleDataAccess.CreateParameter("P_NUM_REPARO104", OracleDbType.Decimal,50, ParameterDirection.Input,  Convert.ToDecimal(Info.REPARO114))
                ,OracleDataAccess.CreateParameter("P_NUM_REPAROGRUPOFOCPED", OracleDbType.Decimal,50, ParameterDirection.Input,  Convert.ToDecimal(Info.REPAROGRUPOFOCPED))
                ,OracleDataAccess.CreateParameter("P_NUM_REPAROGRUPOFOCPROJ", OracleDbType.Decimal,50, ParameterDirection.Input,  Convert.ToDecimal(Info.REPAROGRUPOFOCPROJ))
                ,OracleDataAccess.CreateParameter("P_NUM_REPAROGRUPOFOCREP", OracleDbType.Decimal,50, ParameterDirection.Input,  Convert.ToDecimal(Info.REPAROGRUPOFOCREP))
                ,OracleDataAccess.CreateParameter("P_NUM_REPROGRAMACAO", OracleDbType.Decimal,50, ParameterDirection.Input,  Convert.ToDecimal(Info.REPROGRAMACAO))
                ,OracleDataAccess.CreateParameter("P_NUM_REPARO_CONTROLAD", OracleDbType.Decimal,50, ParameterDirection.Input,  Convert.ToDecimal(Info.REPARO_CONTROLAD))
                ,OracleDataAccess.CreateParameter("P_NUM_RESETAR", OracleDbType.Decimal,50, ParameterDirection.Input,  Convert.ToDecimal(Info.RESETAR))
                ,OracleDataAccess.CreateParameter("P_NUM_SINCRONISMO", OracleDbType.Decimal,50, ParameterDirection.Input,  Convert.ToDecimal(Info.SINCRONISMO))
                ,OracleDataAccess.CreateParameter("P_NUM_TROCAGRUPOFOCPED", OracleDbType.Decimal,50, ParameterDirection.Input,  Convert.ToDecimal(Info.TROCAGRUPOFOCPED))
                ,OracleDataAccess.CreateParameter("P_NUM_TROCAGRUPOFOCPROJ", OracleDbType.Decimal,50, ParameterDirection.Input,  Convert.ToDecimal(Info.TROCAGRUPOFOCPROJ))
                ,OracleDataAccess.CreateParameter("P_NUM_TROCAGRUPOFOCREP", OracleDbType.Decimal,50, ParameterDirection.Input,  Convert.ToDecimal(Info.TROCAGRUPOFOCREP))
                ,OracleDataAccess.CreateParameter("P_NUM_ILUM_100X127", OracleDbType.Decimal,50, ParameterDirection.Input,  Convert.ToDecimal(Info.ILUM_100X127))
                ,OracleDataAccess.CreateParameter("P_NUM_ILUM_100X220", OracleDbType.Decimal,50, ParameterDirection.Input,  Convert.ToDecimal(Info.ILUM_100X220))
                ,OracleDataAccess.CreateParameter("P_NUM_ILUM_50X12", OracleDbType.Decimal,50, ParameterDirection.Input,  Convert.ToDecimal(Info.ILUM_50X12))
                ,OracleDataAccess.CreateParameter("P_NUM_ILUM_60X127", OracleDbType.Decimal,50, ParameterDirection.Input,  Convert.ToDecimal(Info.ILUM_60X127))
                ,OracleDataAccess.CreateParameter("P_NUM_ILUM_60X220", OracleDbType.Decimal,50, ParameterDirection.Input,  Convert.ToDecimal(Info.ILUM_60X220))
                ,OracleDataAccess.CreateParameter("P_NUM_ILUM_LEDVM", OracleDbType.Decimal,50, ParameterDirection.Input,  Convert.ToDecimal(Info.ILUM_LEDVM))
                ,OracleDataAccess.CreateParameter("P_NUM_ILUM_LEDAM", OracleDbType.Decimal,50, ParameterDirection.Input,  Convert.ToDecimal(Info.ILUM_LEDAM))
                ,OracleDataAccess.CreateParameter("P_NUM_ILUM_LEDVD", OracleDbType.Decimal,50, ParameterDirection.Input,  Convert.ToDecimal(Info.ILUM_PEDVD))
                ,OracleDataAccess.CreateParameter("P_NUM_ILUM_PEDVM", OracleDbType.Decimal,50, ParameterDirection.Input,  Convert.ToDecimal(Info.ILUM_PEDVM))
                ,OracleDataAccess.CreateParameter("P_NUM_ILUM_PEDVD", OracleDbType.Decimal,50, ParameterDirection.Input,  Convert.ToDecimal(Info.ILUM_PEDVD))
                ,OracleDataAccess.CreateParameter("P_NUM_CONTROL_FLEXIII12F", OracleDbType.Decimal,50, ParameterDirection.Input,  Convert.ToDecimal(Info.CONTROL_FLEXIII12F))
                ,OracleDataAccess.CreateParameter("P_NUM_CONTROL_FLEXIII4F", OracleDbType.Decimal,50, ParameterDirection.Input,  Convert.ToDecimal(Info.CONTROL_FLEXIII4F))
                ,OracleDataAccess.CreateParameter("P_NUM_CONTROL_FLEXIII8F", OracleDbType.Decimal,50, ParameterDirection.Input,  Convert.ToDecimal(Info.CONTROL_FLEXIII8F))
                ,OracleDataAccess.CreateParameter("P_NUM_MODULO_MFT", OracleDbType.Decimal,50, ParameterDirection.Input,  Convert.ToDecimal(Info.MODULO_MFT))
                ,OracleDataAccess.CreateParameter("P_NUM_MODULO_MPT", OracleDbType.Decimal,50, ParameterDirection.Input,  Convert.ToDecimal(Info.MODULO_MPT))
                ,OracleDataAccess.CreateParameter("P_NUM_MODULO_MCXFT", OracleDbType.Decimal,50, ParameterDirection.Input,  Convert.ToDecimal(Info.MODULO_MCXFT))
                ,OracleDataAccess.CreateParameter("P_NUM_MODULO_MCX", OracleDbType.Decimal,50, ParameterDirection.Input,  Convert.ToDecimal(Info.MODULO_MCX))
                ,OracleDataAccess.CreateParameter("P_NUM_MODULO_MCP", OracleDbType.Decimal,50, ParameterDirection.Input,  Convert.ToDecimal(Info.MODULO_MCP))
                ,OracleDataAccess.CreateParameter("P_NUM_MODULO_GPS", OracleDbType.Decimal,50, ParameterDirection.Input,  Convert.ToDecimal(Info.MODULO_GPS))
                ,OracleDataAccess.CreateParameter("P_NUM_REPARO_FIACAO", OracleDbType.Decimal,50, ParameterDirection.Input,  Convert.ToDecimal(Info.REPARO_FIACAO))
                ,OracleDataAccess.CreateParameter("P_NUM_MODULO_MCP3NT", OracleDbType.Decimal,50, ParameterDirection.Input,  Convert.ToDecimal(Info.MODULO_MCP3NT))
                ,OracleDataAccess.CreateParameter("P_NUM_GERADOR01", OracleDbType.Decimal,50, ParameterDirection.Input,  Convert.ToDecimal(Info.GERADOR01))
                ,OracleDataAccess.CreateParameter("P_NUM_GERADOR02", OracleDbType.Decimal,50, ParameterDirection.Input,  Convert.ToDecimal(Info.GERADOR02))
                ,OracleDataAccess.CreateParameter("P_NUM_GERADOR03", OracleDbType.Decimal,50, ParameterDirection.Input,  Convert.ToDecimal(Info.GERADOR03))
                ,OracleDataAccess.CreateParameter("P_NUM_GERADOR04", OracleDbType.Decimal,50, ParameterDirection.Input,  Convert.ToDecimal(Info.GERADOR04))
                ,OracleDataAccess.CreateParameter("P_NUM_GERADOR05", OracleDbType.Decimal,50, ParameterDirection.Input,  Convert.ToDecimal(Info.GERADOR05))
                ,OracleDataAccess.CreateParameter("P_NUM_GERADOR06", OracleDbType.Decimal,50, ParameterDirection.Input,  Convert.ToDecimal(Info.GERADOR06))
                ,OracleDataAccess.CreateParameter("P_NUM_GERADOR07", OracleDbType.Decimal,50, ParameterDirection.Input,  Convert.ToDecimal(Info.GERADOR07))
                ,OracleDataAccess.CreateParameter("P_NUM_GERADOR08", OracleDbType.Decimal,50, ParameterDirection.Input,  Convert.ToDecimal(Info.GERADOR08))
                ,OracleDataAccess.CreateParameter("P_NUM_GERADOR09", OracleDbType.Decimal,50, ParameterDirection.Input,  Convert.ToDecimal(Info.GERADOR09))
                };

                OracleDataAccess.ExecuteNonQuery("GEOSIGA.PKG_MUR_SEMAFOROS_MANUTENCAO.SP_INSERT", parametros, conn, trans);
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
        public void Alterar(SemaforoManutencaoInfo Info)
        {
            OracleConnection conn = OracleDataAccess.GetOracleConnection();
            conn.Open();
            OracleTransaction trans = conn.BeginTransaction();

            try
            {
                OracleParameter[] parametros = new OracleParameter[] {
                OracleDataAccess.CreateParameter("P_ID", OracleDbType.Int32,50, ParameterDirection.Input, Convert.ToInt32(Info.ID))
                ,OracleDataAccess.CreateParameter("P_ID_COD_SEMAFORO", OracleDbType.Int32,50, ParameterDirection.Input, Convert.ToInt32(Info.ID_COD_SEMAFORO))
                ,OracleDataAccess.CreateParameter("P_DTA_INICIAL", OracleDbType.Date,10, ParameterDirection.Input, Convert.ToDateTime(Info.DTA_CADASTRO))
                ,OracleDataAccess.CreateParameter("P_DTA_FINAL", OracleDbType.Date,10, ParameterDirection.Input, Convert.ToDateTime(Info.DTA_CADASTROFINAL))
                ,OracleDataAccess.CreateParameter("P_HRA_INICIAL", OracleDbType.Varchar2,50, ParameterDirection.Input, Info.HRA_CADASTRO)
                ,OracleDataAccess.CreateParameter("P_HRA_FINAL", OracleDbType.Varchar2,50, ParameterDirection.Input, Info.HRA_CADASTROFINAL)
                ,OracleDataAccess.CreateParameter("P_COD_EQUIPE", OracleDbType.Varchar2,50, ParameterDirection.Input, Info.COD_EQUIPE)
                ,OracleDataAccess.CreateParameter("P_DSC_COND_SEMAFORO", OracleDbType.Varchar2,50, ParameterDirection.Input, Info.CONDICAO_SEMAFORO)
                ,OracleDataAccess.CreateParameter("P_DSC_SERVICO", OracleDbType.Varchar2,50, ParameterDirection.Input, Info.SERV_SERVICO)
                ,OracleDataAccess.CreateParameter("P_DSC_OBSERVACAO", OracleDbType.Varchar2,500, ParameterDirection.Input, Info.OBSERVACAO)
                ,OracleDataAccess.CreateParameter("P_NUM_ABRACADEIRA", OracleDbType.Decimal,50, ParameterDirection.Input, Convert.ToDecimal(Info.ABRACADEIRA))
                ,OracleDataAccess.CreateParameter("P_NUM_ANTEPARO", OracleDbType.Decimal,50, ParameterDirection.Input, Convert.ToDecimal(Info.ANTEPARO))
                ,OracleDataAccess.CreateParameter("P_NUM_BOTOEIRAS", OracleDbType.Decimal,50, ParameterDirection.Input, Convert.ToDecimal(Info.BOTOEIRAS))
                ,OracleDataAccess.CreateParameter("P_NUM_BRACOPROJETADO", OracleDbType.Decimal,50, ParameterDirection.Input, Convert.ToDecimal(Info.BRACOPROJETADO))
                ,OracleDataAccess.CreateParameter("P_NUM_BRAQUETES", OracleDbType.Decimal,50, ParameterDirection.Input, Convert.ToDecimal(Info.BRAQUETES))
                ,OracleDataAccess.CreateParameter("P_NUM_CAIXAPASSAGEM", OracleDbType.Decimal,50, ParameterDirection.Input, Convert.ToDecimal(Info.CAIXAPASSAGEM))
                ,OracleDataAccess.CreateParameter("P_NUM_COBREFOCOVEIC", OracleDbType.Decimal,50, ParameterDirection.Input, Convert.ToDecimal(Info.COBREFOCOVEIC))
                ,OracleDataAccess.CreateParameter("P_NUM_COBREFOCOPED", OracleDbType.Decimal,50, ParameterDirection.Input, Convert.ToDecimal(Info.COBREFOCOPED))
                ,OracleDataAccess.CreateParameter("P_NUM_COL_101MM", OracleDbType.Decimal,50, ParameterDirection.Input,  Convert.ToDecimal(Info.COL_101MM))
                ,OracleDataAccess.CreateParameter("P_NUM_COL_114MM", OracleDbType.Decimal,50, ParameterDirection.Input,  Convert.ToDecimal(Info.COL_114MM))
                ,OracleDataAccess.CreateParameter("P_NUM_DUTOS100", OracleDbType.Decimal,50, ParameterDirection.Input,  Convert.ToDecimal(Info.DUTOS100))
                ,OracleDataAccess.CreateParameter("P_NUM_FUZIVEL", OracleDbType.Decimal,50, ParameterDirection.Input,  Convert.ToDecimal(Info.FUZIVEL))
                ,OracleDataAccess.CreateParameter("P_NUM_RECEPTACULO", OracleDbType.Decimal,50, ParameterDirection.Input,  Convert.ToDecimal(Info.RECEPTACULO))
                ,OracleDataAccess.CreateParameter("P_NUM_RELE", OracleDbType.Decimal,50, ParameterDirection.Input,  Convert.ToDecimal(Info.RELE))
                ,OracleDataAccess.CreateParameter("P_NUM_ROLDANA", OracleDbType.Decimal,50, ParameterDirection.Input,  Convert.ToDecimal(Info.ROLDANA))
                ,OracleDataAccess.CreateParameter("P_NUM_SUPORTE_101", OracleDbType.Decimal,50, ParameterDirection.Input,  Convert.ToDecimal(Info.SUPORTE_101))
                ,OracleDataAccess.CreateParameter("P_NUM_SUPORTE_114", OracleDbType.Decimal,50, ParameterDirection.Input,  Convert.ToDecimal(Info.SUPORTE_114))
                ,OracleDataAccess.CreateParameter("P_NUM_SUPORTEBASCUL", OracleDbType.Decimal,50, ParameterDirection.Input,  Convert.ToDecimal(Info.SUPORTEBASCUL))
                ,OracleDataAccess.CreateParameter("P_NUM_TRIAC", OracleDbType.Decimal,50, ParameterDirection.Input,  Convert.ToDecimal(Info.TRIAC))
                ,OracleDataAccess.CreateParameter("P_NUM_CABO_2X10MM", OracleDbType.Decimal,50, ParameterDirection.Input,  Convert.ToDecimal(Info.CABO_2X10MM))
                ,OracleDataAccess.CreateParameter("P_NUM_CABO_2X40MM", OracleDbType.Decimal,50, ParameterDirection.Input,  Convert.ToDecimal(Info.CABO_2X40MM))
                ,OracleDataAccess.CreateParameter("P_NUM_CABO_4X15MM", OracleDbType.Decimal,50, ParameterDirection.Input,  Convert.ToDecimal(Info.CABO_4X15MM))
                ,OracleDataAccess.CreateParameter("P_NUM_CABO_2X25MM", OracleDbType.Decimal,50, ParameterDirection.Input,  Convert.ToDecimal(Info.CABO_2X25MM))
                ,OracleDataAccess.CreateParameter("P_NUM_CABO_FLAT", OracleDbType.Decimal,50, ParameterDirection.Input,  Convert.ToDecimal(Info.CABO_FLAT))
                ,OracleDataAccess.CreateParameter("P_NUM_LIGACAO_SEMAFORO", OracleDbType.Decimal,50, ParameterDirection.Input,  Convert.ToDecimal(Info.LIGACAO_SEMAFORO))
                ,OracleDataAccess.CreateParameter("P_NUM_REPAROBRACO", OracleDbType.Decimal,50, ParameterDirection.Input,  Convert.ToDecimal(Info.REPAROBRACO))
                ,OracleDataAccess.CreateParameter("P_NUM_REPAROCAIXAPASSAGEM", OracleDbType.Decimal,50, ParameterDirection.Input,  Convert.ToDecimal(Info.REPAROCAIXAPASSAGEM))
                ,OracleDataAccess.CreateParameter("P_NUM_REPARO101", OracleDbType.Decimal,50, ParameterDirection.Input,  Convert.ToDecimal(Info.REPARO101))
                ,OracleDataAccess.CreateParameter("P_NUM_REPARO104", OracleDbType.Decimal,50, ParameterDirection.Input,  Convert.ToDecimal(Info.REPARO114))
                ,OracleDataAccess.CreateParameter("P_NUM_REPAROGRUPOFOCPED", OracleDbType.Decimal,50, ParameterDirection.Input,  Convert.ToDecimal(Info.REPAROGRUPOFOCPED))
                ,OracleDataAccess.CreateParameter("P_NUM_REPAROGRUPOFOCPROJ", OracleDbType.Decimal,50, ParameterDirection.Input,  Convert.ToDecimal(Info.REPAROGRUPOFOCPROJ))
                ,OracleDataAccess.CreateParameter("P_NUM_REPAROGRUPOFOCREP", OracleDbType.Decimal,50, ParameterDirection.Input,  Convert.ToDecimal(Info.REPAROGRUPOFOCREP))
                ,OracleDataAccess.CreateParameter("P_NUM_REPROGRAMACAO", OracleDbType.Decimal,50, ParameterDirection.Input,  Convert.ToDecimal(Info.REPROGRAMACAO))
                ,OracleDataAccess.CreateParameter("P_NUM_REPARO_CONTROLAD", OracleDbType.Decimal,50, ParameterDirection.Input,  Convert.ToDecimal(Info.REPARO_CONTROLAD))
                ,OracleDataAccess.CreateParameter("P_NUM_RESETAR", OracleDbType.Decimal,50, ParameterDirection.Input,  Convert.ToDecimal(Info.RESETAR))
                ,OracleDataAccess.CreateParameter("P_NUM_SINCRONISMO", OracleDbType.Decimal,50, ParameterDirection.Input,  Convert.ToDecimal(Info.SINCRONISMO))
                ,OracleDataAccess.CreateParameter("P_NUM_TROCAGRUPOFOCPED", OracleDbType.Decimal,50, ParameterDirection.Input,  Convert.ToDecimal(Info.TROCAGRUPOFOCPED))
                ,OracleDataAccess.CreateParameter("P_NUM_TROCAGRUPOFOCPROJ", OracleDbType.Decimal,50, ParameterDirection.Input,  Convert.ToDecimal(Info.TROCAGRUPOFOCPROJ))
                ,OracleDataAccess.CreateParameter("P_NUM_TROCAGRUPOFOCREP", OracleDbType.Decimal,50, ParameterDirection.Input,  Convert.ToDecimal(Info.TROCAGRUPOFOCREP))
                ,OracleDataAccess.CreateParameter("P_NUM_ILUM_100X127", OracleDbType.Decimal,50, ParameterDirection.Input,  Convert.ToDecimal(Info.ILUM_100X127))
                ,OracleDataAccess.CreateParameter("P_NUM_ILUM_100X220", OracleDbType.Decimal,50, ParameterDirection.Input,  Convert.ToDecimal(Info.ILUM_100X220))
                ,OracleDataAccess.CreateParameter("P_NUM_ILUM_50X12", OracleDbType.Decimal,50, ParameterDirection.Input,  Convert.ToDecimal(Info.ILUM_50X12))
                ,OracleDataAccess.CreateParameter("P_NUM_ILUM_60X127", OracleDbType.Decimal,50, ParameterDirection.Input,  Convert.ToDecimal(Info.ILUM_60X127))
                ,OracleDataAccess.CreateParameter("P_NUM_ILUM_60X220", OracleDbType.Decimal,50, ParameterDirection.Input,  Convert.ToDecimal(Info.ILUM_60X220))
                ,OracleDataAccess.CreateParameter("P_NUM_ILUM_LEDVM", OracleDbType.Decimal,50, ParameterDirection.Input,  Convert.ToDecimal(Info.ILUM_LEDVM))
                ,OracleDataAccess.CreateParameter("P_NUM_ILUM_LEDAM", OracleDbType.Decimal,50, ParameterDirection.Input,  Convert.ToDecimal(Info.ILUM_LEDAM))
                ,OracleDataAccess.CreateParameter("P_NUM_ILUM_LEDVD", OracleDbType.Decimal,50, ParameterDirection.Input,  Convert.ToDecimal(Info.ILUM_PEDVD))
                ,OracleDataAccess.CreateParameter("P_NUM_ILUM_PEDVM", OracleDbType.Decimal,50, ParameterDirection.Input,  Convert.ToDecimal(Info.ILUM_PEDVM))
                ,OracleDataAccess.CreateParameter("P_NUM_ILUM_PEDVD", OracleDbType.Decimal,50, ParameterDirection.Input,  Convert.ToDecimal(Info.ILUM_PEDVD))
                ,OracleDataAccess.CreateParameter("P_NUM_CONTROL_FLEXIII12F", OracleDbType.Decimal,50, ParameterDirection.Input,  Convert.ToDecimal(Info.CONTROL_FLEXIII12F))
                ,OracleDataAccess.CreateParameter("P_NUM_CONTROL_FLEXIII4F", OracleDbType.Decimal,50, ParameterDirection.Input,  Convert.ToDecimal(Info.CONTROL_FLEXIII4F))
                ,OracleDataAccess.CreateParameter("P_NUM_CONTROL_FLEXIII8F", OracleDbType.Decimal,50, ParameterDirection.Input,  Convert.ToDecimal(Info.CONTROL_FLEXIII8F))
                ,OracleDataAccess.CreateParameter("P_NUM_MODULO_MFT", OracleDbType.Decimal,50, ParameterDirection.Input,  Convert.ToDecimal(Info.MODULO_MFT))
                ,OracleDataAccess.CreateParameter("P_NUM_MODULO_MPT", OracleDbType.Decimal,50, ParameterDirection.Input,  Convert.ToDecimal(Info.MODULO_MPT))
                ,OracleDataAccess.CreateParameter("P_NUM_MODULO_MCXFT", OracleDbType.Decimal,50, ParameterDirection.Input,  Convert.ToDecimal(Info.MODULO_MCXFT))
                ,OracleDataAccess.CreateParameter("P_NUM_MODULO_MCX", OracleDbType.Decimal,50, ParameterDirection.Input,  Convert.ToDecimal(Info.MODULO_MCX))
                ,OracleDataAccess.CreateParameter("P_NUM_MODULO_MCP", OracleDbType.Decimal,50, ParameterDirection.Input,  Convert.ToDecimal(Info.MODULO_MCP))
                ,OracleDataAccess.CreateParameter("P_NUM_MODULO_GPS", OracleDbType.Decimal,50, ParameterDirection.Input,  Convert.ToDecimal(Info.MODULO_GPS))
                ,OracleDataAccess.CreateParameter("P_NUM_REPARO_FIACAO", OracleDbType.Decimal,50, ParameterDirection.Input,  Convert.ToDecimal(Info.REPARO_FIACAO))
                ,OracleDataAccess.CreateParameter("P_NUM_MODULO_MCP3NT", OracleDbType.Decimal,50, ParameterDirection.Input,  Convert.ToDecimal(Info.MODULO_MCP3NT))
                ,OracleDataAccess.CreateParameter("P_NUM_GERADOR01", OracleDbType.Decimal,50, ParameterDirection.Input,  Convert.ToDecimal(Info.GERADOR01))
                ,OracleDataAccess.CreateParameter("P_NUM_GERADOR02", OracleDbType.Decimal,50, ParameterDirection.Input,  Convert.ToDecimal(Info.GERADOR02))
                ,OracleDataAccess.CreateParameter("P_NUM_GERADOR03", OracleDbType.Decimal,50, ParameterDirection.Input,  Convert.ToDecimal(Info.GERADOR03))
                ,OracleDataAccess.CreateParameter("P_NUM_GERADOR04", OracleDbType.Decimal,50, ParameterDirection.Input,  Convert.ToDecimal(Info.GERADOR04))
                ,OracleDataAccess.CreateParameter("P_NUM_GERADOR05", OracleDbType.Decimal,50, ParameterDirection.Input,  Convert.ToDecimal(Info.GERADOR05))
                ,OracleDataAccess.CreateParameter("P_NUM_GERADOR06", OracleDbType.Decimal,50, ParameterDirection.Input,  Convert.ToDecimal(Info.GERADOR06))
                ,OracleDataAccess.CreateParameter("P_NUM_GERADOR07", OracleDbType.Decimal,50, ParameterDirection.Input,  Convert.ToDecimal(Info.GERADOR07))
                ,OracleDataAccess.CreateParameter("P_NUM_GERADOR08", OracleDbType.Decimal,50, ParameterDirection.Input,  Convert.ToDecimal(Info.GERADOR08))
                ,OracleDataAccess.CreateParameter("P_NUM_GERADOR09", OracleDbType.Decimal,50, ParameterDirection.Input,  Convert.ToDecimal(Info.GERADOR09))
                };

                OracleDataAccess.ExecuteNonQuery("GEOSIGA.PKG_MUR_SEMAFOROS_MANUTENCAO.SP_UPDATE", parametros, conn, trans);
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
        public SemaforoManutencaoInfo Selecionar(string P_ID)
        {
            OracleParameter[] parametros = new OracleParameter[] {
            OracleDataAccess.CreateParameter("P_ID", OracleDbType.Varchar2, 50, ParameterDirection.Input,P_ID)
           ,OracleDataAccess.CreateParameter("P_MUR_SEMAFOROS_MANUTENCAO", OracleDbType.RefCursor, -1, ParameterDirection.Output, null)};

            DataTable dtInfo = OracleDataAccess.ExecuteDataTable("GEOSIGA.PKG_MUR_SEMAFOROS_MANUTENCAO.SP_SELECT", parametros);

            if (dtInfo.Rows.Count > 0)
            {
                DataRow drInfo = dtInfo.Rows[0];

                return new SemaforoManutencaoInfo(drInfo["ID"].ToString(),
                                            drInfo["ID_COD_SEMAFORO"].ToString(),
                                            drInfo["COD_LOGRAD1"].ToString(),
                                            drInfo["NOM_LOGRAD1"].ToString(),
                                            drInfo["COD_LOGRAD2"].ToString(),
                                            drInfo["NOM_LOGRAD2"].ToString(),
                                            drInfo["DTA_INICIAL"].ToString(),
                                            drInfo["DTA_FINAL"].ToString(),
                                            drInfo["HRA_INICIAL"].ToString(),
                                            drInfo["HRA_FINAL"].ToString(),
                                            drInfo["COD_EQUIPE"].ToString(),
                                            drInfo["DSC_COND_SEMAFORO"].ToString(),
                                            drInfo["DSC_SERVICO"].ToString(),
                                            drInfo["DSC_OBSERVACAO"].ToString(),
                                            drInfo["NUM_ABRACADEIRA"].ToString(),
                                            drInfo["NUM_ANTEPARO"].ToString(),
                                            drInfo["NUM_BOTOEIRAS"].ToString(),
                                            drInfo["NUM_BRACOPROJETADO"].ToString(),
                                            drInfo["NUM_BRAQUETES"].ToString(),
                                            drInfo["NUM_CAIXAPASSAGEM"].ToString(),
                                            drInfo["NUM_COBREFOCOVEIC"].ToString(),
                                            drInfo["NUM_COBREFOCOPED"].ToString(),
                                            drInfo["NUM_COL_101MM"].ToString(),
                                            drInfo["NUM_COL_114MM"].ToString(),
                                            drInfo["NUM_DUTOS100"].ToString(),
                                            drInfo["NUM_FUZIVEL"].ToString(),
                                            drInfo["NUM_RECEPTACULO"].ToString(),
                                            drInfo["NUM_RELE"].ToString(),
                                            drInfo["NUM_ROLDANA"].ToString(),
                                            drInfo["NUM_SUPORTE_101"].ToString(),
                                            drInfo["NUM_SUPORTE_114"].ToString(),
                                            drInfo["NUM_SUPORTEBASCUL"].ToString(),
                                            drInfo["NUM_TRIAC"].ToString(),
                                            drInfo["NUM_CABO_2X10MM"].ToString(),
                                            drInfo["NUM_CABO_2X40MM"].ToString(),
                                            drInfo["NUM_CABO_4X15MM"].ToString(),
                                            drInfo["NUM_CABO_2X25MM"].ToString(),
                                            drInfo["NUM_CABO_FLAT"].ToString(),
                                            drInfo["NUM_LIGACAO_SEMAFORO"].ToString(),
                                            drInfo["NUM_REPAROBRACO"].ToString(),
                                            drInfo["NUM_REPAROCAIXAPASSAGEM"].ToString(),
                                            drInfo["NUM_REPARO101"].ToString(),
                                            drInfo["NUM_REPARO104"].ToString(),
                                            drInfo["NUM_REPAROGRUPOFOCPED"].ToString(),
                                            drInfo["NUM_REPAROGRUPOFOCPROJ"].ToString(),
                                            drInfo["NUM_REPAROGRUPOFOCREP"].ToString(),
                                            drInfo["NUM_REPROGRAMACAO"].ToString(),
                                            drInfo["NUM_REPARO_CONTROLAD"].ToString(),
                                            drInfo["NUM_RESETAR"].ToString(),
                                            drInfo["NUM_SINCRONISMO"].ToString(),
                                            drInfo["NUM_TROCAGRUPOFOCPED"].ToString(),
                                            drInfo["NUM_TROCAGRUPOFOCPROJ"].ToString(),
                                            drInfo["NUM_TROCAGRUPOFOCREP"].ToString(),
                                            drInfo["NUM_ILUM_100X127"].ToString(),
                                            drInfo["NUM_ILUM_100X220"].ToString(),
                                            drInfo["NUM_ILUM_50X12"].ToString(),
                                            drInfo["NUM_ILUM_60X127"].ToString(),
                                            drInfo["NUM_ILUM_60X220"].ToString(),
                                            drInfo["NUM_ILUM_LEDAM"].ToString(),
                                            drInfo["NUM_ILUM_LEDVD"].ToString(),
                                            drInfo["NUM_ILUM_LEDVM"].ToString(),
                                            drInfo["NUM_ILUM_PEDVD"].ToString(),
                                            drInfo["NUM_ILUM_PEDVM"].ToString(),
                                            drInfo["NUM_CONTROL_FLEXIII12F"].ToString(),
                                            drInfo["NUM_CONTROL_FLEXIII4F"].ToString(),
                                            drInfo["NUM_CONTROL_FLEXIII8F"].ToString(),
                                            drInfo["NUM_MODULO_MFT"].ToString(),
                                            drInfo["NUM_MODULO_MPT"].ToString(),
                                            drInfo["NUM_MODULO_MCXFT"].ToString(),
                                            drInfo["NUM_MODULO_MCX"].ToString(),
                                            drInfo["NUM_MODULO_MCP"].ToString(),
                                            drInfo["NUM_MODULO_GPS"].ToString(),
                                            drInfo["NUM_REPARO_FIACAO"].ToString(),
                                            drInfo["NUM_MODULO_MCP3NT"].ToString(),
                                            drInfo["NUM_GERADOR01"].ToString(),
                                            drInfo["NUM_GERADOR02"].ToString(),
                                            drInfo["NUM_GERADOR03"].ToString(),
                                            drInfo["NUM_GERADOR04"].ToString(),
                                            drInfo["NUM_GERADOR05"].ToString(),
                                            drInfo["NUM_GERADOR06"].ToString(),
                                            drInfo["NUM_GERADOR07"].ToString(),
                                            drInfo["NUM_GERADOR08"].ToString(),
                                            drInfo["NUM_GERADOR09"].ToString()
                                            );
            }
            else
            {
                return null;
            }
        }
        public void Excluir(string P_ID)
        {
            OracleParameter[] parametros = new OracleParameter[] {
            OracleDataAccess.CreateParameter("P_ID", OracleDbType.Varchar2, 50, ParameterDirection.Input,P_ID)};
            OracleDataAccess.ExecuteNonQuery("GEOSIGA.PKG_MUR_SEMAFOROS_MANUTENCAO.SP_DELETE", parametros);
        }
        public DataTable Pesquisar(string P_SEQ_MANUTENCAO, string P_SEQ_CRUZAMENTO, string P_DATA)
        {
            OracleParameter[] parametros = new OracleParameter[] {
             OracleDataAccess.CreateParameter("P_ID", OracleDbType.Varchar2, 50, ParameterDirection.Input, P_SEQ_MANUTENCAO)
            ,OracleDataAccess.CreateParameter("P_ID_COD_SEMAFORO", OracleDbType.Varchar2, 50, ParameterDirection.Input, P_SEQ_CRUZAMENTO)
            ,OracleDataAccess.CreateParameter("P_DATA", OracleDbType.Varchar2, 50, ParameterDirection.Input, P_DATA)
            ,OracleDataAccess.CreateParameter("P_MUR_SEMAFOROS_MANUTENCAO", OracleDbType.RefCursor,-1,ParameterDirection.Output ,null)};
            DataTable dtInfo = OracleDataAccess.ExecuteDataTable("GEOSIGA.PKG_MUR_SEMAFOROS_MANUTENCAO.SP_SEARCH", parametros);
            return dtInfo;
        }
        public DataTable Combo_Cruzam()
        {
            OracleParameter[] parametros = new OracleParameter[] {
            OracleDataAccess.CreateParameter("P_MUR_SEMAFOROS_MANUTENCAO", OracleDbType.RefCursor,-1,ParameterDirection.Output ,null)};
            DataTable dtSemaforica = OracleDataAccess.ExecuteDataTable("GEOSIGA.PKG_MUR_SEMAFOROS_MANUTENCAO.SP_COMBO_CRUZAM", parametros);
            return dtSemaforica;
        }
        public DataTable Text_ComboCruzam(string pCodigo)
        {
            OracleParameter[] parametros = new OracleParameter[] {
            OracleDataAccess.CreateParameter("P_ID_COD_SEMAFORO", OracleDbType.Varchar2, 50, ParameterDirection.Input, pCodigo)
            ,OracleDataAccess.CreateParameter("P_MUR_SEMAFOROS_MANUTENCAO", OracleDbType.RefCursor,-1,ParameterDirection.Output ,null)};
            DataTable dtSemaforica = OracleDataAccess.ExecuteDataTable("GEOSIGA.PKG_MUR_SEMAFOROS_MANUTENCAO.SP_TEXTO_COMBO_CRUZAM", parametros);
            return dtSemaforica;
        }
        public DataTable Lista_CodCruzPesquisa(string P_COD_LOG)
        {
            OracleParameter[] parametros = new OracleParameter[] {
            OracleDataAccess.CreateParameter("P_COD_LOG", OracleDbType.Varchar2, 50, ParameterDirection.Input, P_COD_LOG)
            ,OracleDataAccess.CreateParameter("P_MUR_SEMAFOROS_MANUTENCAO", OracleDbType.RefCursor,-1,ParameterDirection.Output ,null)};
            DataTable dtSemaforica = OracleDataAccess.ExecuteDataTable("GEOSIGA.PKG_MUR_SEMAFOROS_MANUTENCAO.SP_CODCRUZ_PESQUISA", parametros);
            return dtSemaforica;
        }
        public DataTable Valida(string P_ID)
        {
            OracleParameter[] parametros = new OracleParameter[] {
            OracleDataAccess.CreateParameter("P_ID", OracleDbType.Varchar2, 50, ParameterDirection.Input, P_ID)
            ,OracleDataAccess.CreateParameter("P_MUR_SEMAFOROS_MANUTENCAO", OracleDbType.RefCursor,-1,ParameterDirection.Output ,null)};
            DataTable dtInfo = OracleDataAccess.ExecuteDataTable("GEOSIGA.PKG_MUR_SEMAFOROS_MANUTENCAO.SP_VALIDA", parametros);
            return dtInfo;
        }
        public string Nome_Cruza(string P_CODIGO)
        {
            OracleParameter[] parametros = new OracleParameter[] {
            OracleDataAccess.CreateParameter("P_ID", OracleDbType.Varchar2, 50, ParameterDirection.Input, P_CODIGO)
            ,OracleDataAccess.CreateParameter("P_MUR_SEMAFOROS_MANUTENCAO", OracleDbType.RefCursor,-1,ParameterDirection.Output ,null)};
            DataTable dtSemaforica = OracleDataAccess.ExecuteDataTable("GEOSIGA.PKG_MUR_SEMAFOROS_MANUTENCAO.SP_NOME_CRUZA", parametros);
            return dtSemaforica.Rows[0]["DESCRICAO"].ToString();
        }
    }
}