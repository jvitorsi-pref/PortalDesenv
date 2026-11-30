using Oracle.ManagedDataAccess.Client;
using PortalSiga.Model.AreaRestrita.Transito;
using System;
using System.Data;

namespace PortalSiga.OracleDAL.AreaRestrita.Transito
{
    public class RelatorioDAL
    {
        public RelatorioInfo RelatorioManutencao(string pDtaIni, string pDtaFim)
        {
            OracleParameter[] parametros = new OracleParameter[] {
            OracleDataAccess.CreateParameter("P_DATA_INI", OracleDbType.Date,10, ParameterDirection.Input, Convert.ToDateTime(pDtaIni))
            ,OracleDataAccess.CreateParameter("P_DATA_FIM", OracleDbType.Date,10, ParameterDirection.Input, Convert.ToDateTime(pDtaFim))
            ,OracleDataAccess.CreateParameter("P_DST_RELATORIO", OracleDbType.RefCursor, -1, ParameterDirection.Output, null)};

            DataTable dtDocumento = OracleDataAccess.ExecuteDataTable("GEOSIGA.PKG_MUR_SEMAFOROS_RELATORIO.SP_SELECTREL_MANUTENCAO", parametros);

            if (dtDocumento.Rows.Count > 0)
            {
                DataRow drDocumento = dtDocumento.Rows[0];

                return new RelatorioInfo((drDocumento["COND_SEM_AMAR_PISC"].ToString() == "" ? "0" : drDocumento["COND_SEM_AMAR_PISC"].ToString()),
                                            (drDocumento["COND_SEM_APAGADO"].ToString() == "" ? "0" : drDocumento["COND_SEM_APAGADO"].ToString()),
                                            (drDocumento["COND_SEM_NORMAL"].ToString() == "" ? "0" : drDocumento["COND_SEM_NORMAL"].ToString()),
                                            (drDocumento["COND_SEM_OPERANDO"].ToString() == "" ? "0" : drDocumento["COND_SEM_OPERANDO"].ToString()),
                                            (drDocumento["SERV_ACIDENTE"].ToString() == "" ? "0" : drDocumento["SERV_ACIDENTE"].ToString()),
                                            (drDocumento["SERV_FURTO"].ToString() == "" ? "0" : drDocumento["SERV_FURTO"].ToString()),
                                            (drDocumento["SERV_IMPLANTACAO"].ToString() == "" ? "0" : drDocumento["SERV_IMPLANTACAO"].ToString()),
                                            (drDocumento["SERV_MANUTENCAO"].ToString() == "" ? "0" : drDocumento["SERV_MANUTENCAO"].ToString()),
                                            (drDocumento["SERV_REFORMA"].ToString() == "" ? "0" : drDocumento["SERV_REFORMA"].ToString()),
                                            (drDocumento["SERV_VANDALISMO"].ToString() == "" ? "0" : drDocumento["SERV_VANDALISMO"].ToString()),
                                            (drDocumento["EQUIPE_UM"].ToString() == "" ? "0" : drDocumento["EQUIPE_UM"].ToString()),
                                            (drDocumento["EQUIPE_DOIS"].ToString() == "" ? "0" : drDocumento["EQUIPE_DOIS"].ToString()),
                                            (drDocumento["EQUIPE_TRES"].ToString() == "" ? "0" : drDocumento["EQUIPE_TRES"].ToString()),
                                            (drDocumento["EQUIPE_QUATRO"].ToString() == "" ? "0" : drDocumento["EQUIPE_QUATRO"].ToString()),
                                            (drDocumento["EQUIPE_MARIO"].ToString() == "" ? "0" : drDocumento["EQUIPE_MARIO"].ToString()),
                                            (drDocumento["ABRACADEIRA"].ToString() == "" ? "0" : drDocumento["ABRACADEIRA"].ToString()),
                                            (drDocumento["ANTEPARO"].ToString() == "" ? "0" : drDocumento["ANTEPARO"].ToString()),
                                            (drDocumento["BOTOEIRAS"].ToString() == "" ? "0" : drDocumento["BOTOEIRAS"].ToString()),
                                            (drDocumento["BRACOPROJETADO"].ToString() == "" ? "0" : drDocumento["BRACOPROJETADO"].ToString()),
                                            (drDocumento["BRAQUETES"].ToString() == "" ? "0" : drDocumento["BRAQUETES"].ToString()),
                                            (drDocumento["CAIXAPASSAGEM"].ToString() == "" ? "0" : drDocumento["CAIXAPASSAGEM"].ToString()),
                                            (drDocumento["COBREFOCOVEIC"].ToString() == "" ? "0" : drDocumento["COBREFOCOVEIC"].ToString()),
                                            (drDocumento["COBREFOCOPED"].ToString() == "" ? "0" : drDocumento["COBREFOCOPED"].ToString()),
                                            (drDocumento["COL_101MM"].ToString() == "" ? "0" : drDocumento["COL_101MM"].ToString()),
                                            (drDocumento["COL_114MM"].ToString() == "" ? "0" : drDocumento["COL_114MM"].ToString()),
                                            (drDocumento["DUTOS100"].ToString() == "" ? "0" : drDocumento["DUTOS100"].ToString()),
                                            (drDocumento["FUZIVEL"].ToString() == "" ? "0" : drDocumento["FUZIVEL"].ToString()),
                                            (drDocumento["RECEPTACULO"].ToString() == "" ? "0" : drDocumento["RECEPTACULO"].ToString()),
                                            (drDocumento["RELE"].ToString() == "" ? "0" : drDocumento["RELE"].ToString()),
                                            (drDocumento["ROLDANA"].ToString() == "" ? "0" : drDocumento["ROLDANA"].ToString()),
                                            (drDocumento["SUPORTE_101"].ToString() == "" ? "0" : drDocumento["SUPORTE_101"].ToString()),
                                            (drDocumento["SUPORTE_114"].ToString() == "" ? "0" : drDocumento["SUPORTE_114"].ToString()),
                                            (drDocumento["SUPORTEBASCUL"].ToString() == "" ? "0" : drDocumento["SUPORTEBASCUL"].ToString()),
                                            (drDocumento["TRIAC"].ToString() == "" ? "0" : drDocumento["TRIAC"].ToString()),
                                            (drDocumento["CABO_2X10MM"].ToString() == "" ? "0" : drDocumento["CABO_2X10MM"].ToString()),
                                            (drDocumento["CABO_2X40MM"].ToString() == "" ? "0" : drDocumento["CABO_2X40MM"].ToString()),
                                            (drDocumento["CABO_4X15MM"].ToString() == "" ? "0" : drDocumento["CABO_4X15MM"].ToString()),
                                            (drDocumento["CABO_2X25MM"].ToString() == "" ? "0" : drDocumento["CABO_2X25MM"].ToString()),
                                            (drDocumento["CABO_FLAT"].ToString() == "" ? "0" : drDocumento["CABO_FLAT"].ToString()),
                                            (drDocumento["LIGACAO_SEMAFORO"].ToString() == "" ? "0" : drDocumento["LIGACAO_SEMAFORO"].ToString()),
                                            (drDocumento["REPAROBRACO"].ToString() == "" ? "0" : drDocumento["REPAROBRACO"].ToString()),
                                            (drDocumento["REPAROCAIXAPASSAGEM"].ToString() == "" ? "0" : drDocumento["REPAROCAIXAPASSAGEM"].ToString()),
                                            (drDocumento["REPARO101"].ToString() == "" ? "0" : drDocumento["REPARO101"].ToString()),
                                            (drDocumento["REPARO104"].ToString() == "" ? "0" : drDocumento["REPARO104"].ToString()),
                                            (drDocumento["ReparoGrupoFocPed"].ToString() == "" ? "0" : drDocumento["ReparoGrupoFocPed"].ToString()),
                                            (drDocumento["ReparoGrupoFocProj"].ToString() == "" ? "0" : drDocumento["ReparoGrupoFocProj"].ToString()),
                                            (drDocumento["ReparoGrupoFocRep"].ToString() == "" ? "0" : drDocumento["ReparoGrupoFocRep"].ToString()),
                                            (drDocumento["REPROGRAMACAO"].ToString() == "" ? "0" : drDocumento["REPROGRAMACAO"].ToString()),
                                            (drDocumento["REPARO_CONTROLAD"].ToString() == "" ? "0" : drDocumento["REPARO_CONTROLAD"].ToString()),
                                            (drDocumento["RESETAR"].ToString() == "" ? "0" : drDocumento["RESETAR"].ToString()),
                                            (drDocumento["SINCRONISMO"].ToString() == "" ? "0" : drDocumento["SINCRONISMO"].ToString()),
                                            (drDocumento["TrocaGrupoFocPed"].ToString() == "" ? "0" : drDocumento["TrocaGrupoFocPed"].ToString()),
                                            (drDocumento["TrocaGrupoFocProj"].ToString() == "" ? "0" : drDocumento["TrocaGrupoFocProj"].ToString()),
                                            (drDocumento["TrocaGrupoFocRep"].ToString() == "" ? "0" : drDocumento["TrocaGrupoFocRep"].ToString()),
                                            (drDocumento["ILUM_100X127"].ToString() == "" ? "0" : drDocumento["ILUM_100X127"].ToString()),
                                            (drDocumento["ILUM_100X220"].ToString() == "" ? "0" : drDocumento["ILUM_100X220"].ToString()),
                                            (drDocumento["ILUM_50X12"].ToString() == "" ? "0" : drDocumento["ILUM_50X12"].ToString()),
                                            (drDocumento["ILUM_60X127"].ToString() == "" ? "0" : drDocumento["ILUM_60X127"].ToString()),
                                            (drDocumento["ILUM_60X220"].ToString() == "" ? "0" : drDocumento["ILUM_60X220"].ToString()),
                                            (drDocumento["ILUM_LEDVM"].ToString() == "" ? "0" : drDocumento["ILUM_LEDVM"].ToString()),
                                            (drDocumento["ILUM_LEDAM"].ToString() == "" ? "0" : drDocumento["ILUM_LEDAM"].ToString()),
                                            (drDocumento["ILUM_LEDVD"].ToString() == "" ? "0" : drDocumento["ILUM_LEDVD"].ToString()),
                                            (drDocumento["ILUM_PEDVM"].ToString() == "" ? "0" : drDocumento["ILUM_PEDVM"].ToString()),
                                            (drDocumento["ILUM_PEDVD"].ToString() == "" ? "0" : drDocumento["ILUM_PEDVD"].ToString()),
                                            (drDocumento["CONTROL_FLEXIII12F"].ToString() == "" ? "0" : drDocumento["CONTROL_FLEXIII12F"].ToString()),
                                            (drDocumento["CONTROL_FLEXIII4F"].ToString() == "" ? "0" : drDocumento["CONTROL_FLEXIII4F"].ToString()),
                                            (drDocumento["CONTROL_FLEXIII8F"].ToString() == "" ? "0" : drDocumento["CONTROL_FLEXIII8F"].ToString()),
                                            (drDocumento["MODULO_MFT"].ToString() == "" ? "0" : drDocumento["MODULO_MFT"].ToString()),
                                            (drDocumento["MODULO_MPT"].ToString() == "" ? "0" : drDocumento["MODULO_MPT"].ToString()),
                                            (drDocumento["MODULO_MCXFT"].ToString() == "" ? "0" : drDocumento["MODULO_MCXFT"].ToString()),
                                            (drDocumento["MODULO_MCX"].ToString() == "" ? "0" : drDocumento["MODULO_MCX"].ToString()),
                                            (drDocumento["MODULO_MCP"].ToString() == "" ? "0" : drDocumento["MODULO_MCP"].ToString()),
                                            (drDocumento["MODULO_GPS"].ToString() == "" ? "0" : drDocumento["MODULO_GPS"].ToString()),
                                            (drDocumento["REPARO_FIACAO"].ToString() == "" ? "0" : drDocumento["REPARO_FIACAO"].ToString())
                                            );
            }
            else
            {
                return null;
            }
        }
        public DataTable RelatorioManutencaoTabela(string pDtaIni, string pDtaFim)
        {
            OracleParameter[] parametros = new OracleParameter[] {
            OracleDataAccess.CreateParameter("P_DATA_INI", OracleDbType.Date,10, ParameterDirection.Input, Convert.ToDateTime(pDtaIni))
            ,OracleDataAccess.CreateParameter("P_DATA_FIM", OracleDbType.Date,10, ParameterDirection.Input, Convert.ToDateTime(pDtaFim))
            ,OracleDataAccess.CreateParameter("P_DST_RELATORIO", OracleDbType.RefCursor, -1, ParameterDirection.Output, null)};
            DataTable dt = OracleDataAccess.ExecuteDataTable("GEOSIGA.PKG_MUR_SEMAFOROS_RELATORIO.SP_SELECTREL_MANUTENCAO", parametros);
            return dt;
        }
        public DataRow RelatorioCountManutencao(string pDtaIni, string pDtaFim)
        {
            OracleParameter[] parametros = new OracleParameter[] {
            OracleDataAccess.CreateParameter("P_DATA_INI", OracleDbType.Date,10, ParameterDirection.Input, Convert.ToDateTime(pDtaIni))
            ,OracleDataAccess.CreateParameter("P_DATA_FIM", OracleDbType.Date,10, ParameterDirection.Input, Convert.ToDateTime(pDtaFim))
            ,OracleDataAccess.CreateParameter("P_DST_RELATORIO", OracleDbType.RefCursor, -1, ParameterDirection.Output, null)};

            DataTable dtDocumento = OracleDataAccess.ExecuteDataTable("GEOSIGA.PKG_MUR_SEMAFOROS_RELATORIO.SP_SELECTCOUNT_MANUTENCAO", parametros);

            if (dtDocumento.Rows.Count > 0)
            {
                DataRow drDocumento = dtDocumento.Rows[0];
                return drDocumento;
            }
            else
            {
                return null;
            }
        }
        public RelatorioInfo RelatorioManutencaoCruza(string pDtaIni, string pDtaFim, string pSeqCruza)
        {
            OracleParameter[] parametros = new OracleParameter[] {
            OracleDataAccess.CreateParameter("P_DATA_INI", OracleDbType.Date,10, ParameterDirection.Input, Convert.ToDateTime(pDtaIni))
            ,OracleDataAccess.CreateParameter("P_DATA_FIM", OracleDbType.Date,10, ParameterDirection.Input, Convert.ToDateTime(pDtaFim))
            ,OracleDataAccess.CreateParameter("P_SEQ_CRUZ", OracleDbType.Varchar2,10, ParameterDirection.Input, pSeqCruza)
            ,OracleDataAccess.CreateParameter("P_DST_RELATORIO", OracleDbType.RefCursor, -1, ParameterDirection.Output, null)};

            DataTable dtDocumento = OracleDataAccess.ExecuteDataTable("GEOSIGA.PKG_MUR_SEMAFOROS_RELATORIO.SP_REL_MANUT_CRUZAMENTO", parametros);

            if (dtDocumento.Rows.Count > 0)
            {
                DataRow drDocumento = dtDocumento.Rows[0];

                return new RelatorioInfo((drDocumento["COND_SEM_AMAR_PISC"].ToString() == "" ? "0" : drDocumento["COND_SEM_AMAR_PISC"].ToString()),
                                            (drDocumento["COND_SEM_APAGADO"].ToString() == "" ? "0" : drDocumento["COND_SEM_APAGADO"].ToString()),
                                            (drDocumento["COND_SEM_NORMAL"].ToString() == "" ? "0" : drDocumento["COND_SEM_NORMAL"].ToString()),
                                            (drDocumento["COND_SEM_OPERANDO"].ToString() == "" ? "0" : drDocumento["COND_SEM_OPERANDO"].ToString()),
                                            (drDocumento["SERV_ACIDENTE"].ToString() == "" ? "0" : drDocumento["SERV_ACIDENTE"].ToString()),
                                            (drDocumento["SERV_FURTO"].ToString() == "" ? "0" : drDocumento["SERV_FURTO"].ToString()),
                                            (drDocumento["SERV_IMPLANTACAO"].ToString() == "" ? "0" : drDocumento["SERV_IMPLANTACAO"].ToString()),
                                            (drDocumento["SERV_MANUTENCAO"].ToString() == "" ? "0" : drDocumento["SERV_MANUTENCAO"].ToString()),
                                            (drDocumento["SERV_REFORMA"].ToString() == "" ? "0" : drDocumento["SERV_REFORMA"].ToString()),
                                            (drDocumento["SERV_VANDALISMO"].ToString() == "" ? "0" : drDocumento["SERV_VANDALISMO"].ToString()),
                                            (drDocumento["EQUIPE_UM"].ToString() == "" ? "0" : drDocumento["EQUIPE_UM"].ToString()),
                                            (drDocumento["EQUIPE_DOIS"].ToString() == "" ? "0" : drDocumento["EQUIPE_DOIS"].ToString()),
                                            (drDocumento["EQUIPE_TRES"].ToString() == "" ? "0" : drDocumento["EQUIPE_TRES"].ToString()),
                                            (drDocumento["EQUIPE_QUATRO"].ToString() == "" ? "0" : drDocumento["EQUIPE_QUATRO"].ToString()),
                                            (drDocumento["EQUIPE_MARIO"].ToString() == "" ? "0" : drDocumento["EQUIPE_MARIO"].ToString()),
                                            (drDocumento["ABRACADEIRA"].ToString() == "" ? "0" : drDocumento["ABRACADEIRA"].ToString()),
                                            (drDocumento["ANTEPARO"].ToString() == "" ? "0" : drDocumento["ANTEPARO"].ToString()),
                                            (drDocumento["BOTOEIRAS"].ToString() == "" ? "0" : drDocumento["BOTOEIRAS"].ToString()),
                                            (drDocumento["BRACOPROJETADO"].ToString() == "" ? "0" : drDocumento["BRACOPROJETADO"].ToString()),
                                            (drDocumento["BRAQUETES"].ToString() == "" ? "0" : drDocumento["BRAQUETES"].ToString()),
                                            (drDocumento["CAIXAPASSAGEM"].ToString() == "" ? "0" : drDocumento["CAIXAPASSAGEM"].ToString()),
                                            (drDocumento["COBREFOCOVEIC"].ToString() == "" ? "0" : drDocumento["COBREFOCOVEIC"].ToString()),
                                            (drDocumento["COBREFOCOPED"].ToString() == "" ? "0" : drDocumento["COBREFOCOPED"].ToString()),
                                            (drDocumento["COL_101MM"].ToString() == "" ? "0" : drDocumento["COL_101MM"].ToString()),
                                            (drDocumento["COL_114MM"].ToString() == "" ? "0" : drDocumento["COL_114MM"].ToString()),
                                            (drDocumento["DUTOS100"].ToString() == "" ? "0" : drDocumento["DUTOS100"].ToString()),
                                            (drDocumento["FUZIVEL"].ToString() == "" ? "0" : drDocumento["FUZIVEL"].ToString()),
                                            (drDocumento["RECEPTACULO"].ToString() == "" ? "0" : drDocumento["RECEPTACULO"].ToString()),
                                            (drDocumento["RELE"].ToString() == "" ? "0" : drDocumento["RELE"].ToString()),
                                            (drDocumento["ROLDANA"].ToString() == "" ? "0" : drDocumento["ROLDANA"].ToString()),
                                            (drDocumento["SUPORTE_101"].ToString() == "" ? "0" : drDocumento["SUPORTE_101"].ToString()),
                                            (drDocumento["SUPORTE_114"].ToString() == "" ? "0" : drDocumento["SUPORTE_114"].ToString()),
                                            (drDocumento["SUPORTEBASCUL"].ToString() == "" ? "0" : drDocumento["SUPORTEBASCUL"].ToString()),
                                            (drDocumento["TRIAC"].ToString() == "" ? "0" : drDocumento["TRIAC"].ToString()),
                                            (drDocumento["CABO_2X10MM"].ToString() == "" ? "0" : drDocumento["CABO_2X10MM"].ToString()),
                                            (drDocumento["CABO_2X40MM"].ToString() == "" ? "0" : drDocumento["CABO_2X40MM"].ToString()),
                                            (drDocumento["CABO_4X15MM"].ToString() == "" ? "0" : drDocumento["CABO_4X15MM"].ToString()),
                                            (drDocumento["CABO_2X25MM"].ToString() == "" ? "0" : drDocumento["CABO_2X25MM"].ToString()),
                                            (drDocumento["CABO_FLAT"].ToString() == "" ? "0" : drDocumento["CABO_FLAT"].ToString()),
                                            (drDocumento["LIGACAO_SEMAFORO"].ToString() == "" ? "0" : drDocumento["LIGACAO_SEMAFORO"].ToString()),
                                            (drDocumento["REPAROBRACO"].ToString() == "" ? "0" : drDocumento["REPAROBRACO"].ToString()),
                                            (drDocumento["REPAROCAIXAPASSAGEM"].ToString() == "" ? "0" : drDocumento["REPAROCAIXAPASSAGEM"].ToString()),
                                            (drDocumento["REPARO101"].ToString() == "" ? "0" : drDocumento["REPARO101"].ToString()),
                                            (drDocumento["REPARO104"].ToString() == "" ? "0" : drDocumento["REPARO104"].ToString()),
                                            (drDocumento["ReparoGrupoFocPed"].ToString() == "" ? "0" : drDocumento["ReparoGrupoFocPed"].ToString()),
                                            (drDocumento["ReparoGrupoFocProj"].ToString() == "" ? "0" : drDocumento["ReparoGrupoFocProj"].ToString()),
                                            (drDocumento["ReparoGrupoFocRep"].ToString() == "" ? "0" : drDocumento["ReparoGrupoFocRep"].ToString()),
                                            (drDocumento["REPROGRAMACAO"].ToString() == "" ? "0" : drDocumento["REPROGRAMACAO"].ToString()),
                                            (drDocumento["REPARO_CONTROLAD"].ToString() == "" ? "0" : drDocumento["REPARO_CONTROLAD"].ToString()),
                                            (drDocumento["RESETAR"].ToString() == "" ? "0" : drDocumento["RESETAR"].ToString()),
                                            (drDocumento["SINCRONISMO"].ToString() == "" ? "0" : drDocumento["SINCRONISMO"].ToString()),
                                            (drDocumento["TrocaGrupoFocPed"].ToString() == "" ? "0" : drDocumento["TrocaGrupoFocPed"].ToString()),
                                            (drDocumento["TrocaGrupoFocProj"].ToString() == "" ? "0" : drDocumento["TrocaGrupoFocProj"].ToString()),
                                            (drDocumento["TrocaGrupoFocRep"].ToString() == "" ? "0" : drDocumento["TrocaGrupoFocRep"].ToString()),
                                            (drDocumento["ILUM_100X127"].ToString() == "" ? "0" : drDocumento["ILUM_100X127"].ToString()),
                                            (drDocumento["ILUM_100X220"].ToString() == "" ? "0" : drDocumento["ILUM_100X220"].ToString()),
                                            (drDocumento["ILUM_50X12"].ToString() == "" ? "0" : drDocumento["ILUM_50X12"].ToString()),
                                            (drDocumento["ILUM_60X127"].ToString() == "" ? "0" : drDocumento["ILUM_60X127"].ToString()),
                                            (drDocumento["ILUM_60X220"].ToString() == "" ? "0" : drDocumento["ILUM_60X220"].ToString()),
                                            (drDocumento["ILUM_LEDAM"].ToString() == "" ? "0" : drDocumento["ILUM_LEDAM"].ToString()),
                                            (drDocumento["ILUM_LEDVD"].ToString() == "" ? "0" : drDocumento["ILUM_LEDVD"].ToString()),
                                            (drDocumento["ILUM_LEDVM"].ToString() == "" ? "0" : drDocumento["ILUM_LEDVM"].ToString()),
                                            (drDocumento["ILUM_PEDVD"].ToString() == "" ? "0" : drDocumento["ILUM_PEDVD"].ToString()),
                                            (drDocumento["ILUM_PEDVM"].ToString() == "" ? "0" : drDocumento["ILUM_PEDVM"].ToString()),
                                            (drDocumento["CONTROL_FLEXIII12F"].ToString() == "" ? "0" : drDocumento["CONTROL_FLEXIII12F"].ToString()),
                                            (drDocumento["CONTROL_FLEXIII4F"].ToString() == "" ? "0" : drDocumento["CONTROL_FLEXIII4F"].ToString()),
                                            (drDocumento["CONTROL_FLEXIII8F"].ToString() == "" ? "0" : drDocumento["CONTROL_FLEXIII8F"].ToString()),
                                            (drDocumento["MODULO_MFT"].ToString() == "" ? "0" : drDocumento["MODULO_MFT"].ToString()),
                                            (drDocumento["MODULO_MPT"].ToString() == "" ? "0" : drDocumento["MODULO_MPT"].ToString()),
                                            (drDocumento["MODULO_MCXFT"].ToString() == "" ? "0" : drDocumento["MODULO_MCXFT"].ToString()),
                                            (drDocumento["MODULO_MCX"].ToString() == "" ? "0" : drDocumento["MODULO_MCX"].ToString()),
                                            (drDocumento["MODULO_MCP"].ToString() == "" ? "0" : drDocumento["MODULO_MCP"].ToString()),
                                            (drDocumento["MODULO_GPS"].ToString() == "" ? "0" : drDocumento["MODULO_GPS"].ToString()),
                                            (drDocumento["REPARO_FIACAO"].ToString() == "" ? "0" : drDocumento["REPARO_FIACAO"].ToString())
                                            );
            }
            else
            {
                return null;
            }
        }
        public DataTable RelatorioManutencaoCruzaTabela(string pDtaIni, string pDtaFim, string pSeqCruza)
        {
            OracleParameter[] parametros = new OracleParameter[] {
            OracleDataAccess.CreateParameter("P_DATA_INI", OracleDbType.Date,10, ParameterDirection.Input, Convert.ToDateTime(pDtaIni))
            ,OracleDataAccess.CreateParameter("P_DATA_FIM", OracleDbType.Date,10, ParameterDirection.Input, Convert.ToDateTime(pDtaFim))
            ,OracleDataAccess.CreateParameter("P_SEQ_CRUZ", OracleDbType.Varchar2,10, ParameterDirection.Input, pSeqCruza)
            ,OracleDataAccess.CreateParameter("P_DST_RELATORIO", OracleDbType.RefCursor, -1, ParameterDirection.Output, null)};
            DataTable dt = OracleDataAccess.ExecuteDataTable("GEOSIGA.PKG_MUR_SEMAFOROS_RELATORIO.SP_REL_MANUT_CRUZAMENTO", parametros);
            return dt;
        }
        public DataRow RelatorioCountManutencaoCruza(string pDtaIni, string pDtaFim, string pSeqCruza)
        {
            OracleParameter[] parametros = new OracleParameter[] {
            OracleDataAccess.CreateParameter("P_DATA_INI", OracleDbType.Date,10, ParameterDirection.Input, Convert.ToDateTime(pDtaIni))
            ,OracleDataAccess.CreateParameter("P_DATA_FIM", OracleDbType.Date,10, ParameterDirection.Input, Convert.ToDateTime(pDtaFim))
            ,OracleDataAccess.CreateParameter("P_SEQ_CRUZ", OracleDbType.Varchar2,10, ParameterDirection.Input, pSeqCruza)
            ,OracleDataAccess.CreateParameter("P_DST_RELATORIO", OracleDbType.RefCursor, -1, ParameterDirection.Output, null)};

            DataTable dtDocumento = OracleDataAccess.ExecuteDataTable("GEOSIGA.PKG_MUR_SEMAFOROS_RELATORIO.SP_SELECTCOUNT_MANUTENCAOCRUZA", parametros);

            if (dtDocumento.Rows.Count > 0)
            {
                DataRow drDocumento = dtDocumento.Rows[0];
                return drDocumento;
            }
            else
            {
                return null;
            }
        }
        public DataTable RelatorioCruzamento()
        {
            OracleParameter[] parametros = new OracleParameter[] {
            OracleDataAccess.CreateParameter("P_DST_RELATORIO", OracleDbType.RefCursor, -1, ParameterDirection.Output, null)};

            DataTable dtDocumento = OracleDataAccess.ExecuteDataTable("GEOSIGA.PKG_MUR_SEMAFOROS_RELATORIO.SP_SELECT_CRUZAMENTO", parametros);

            if (dtDocumento.Rows.Count > 0)
            {
                return dtDocumento;
            }
            else
            {
                return null;
            }
        }
        public DataTable RelatorioManutencaoGeral(string pDtaInicial, string pDtaFinal)
        {
            OracleParameter[] parametros = new OracleParameter[] {
            OracleDataAccess.CreateParameter("P_DATA_INI", OracleDbType.Date,10, ParameterDirection.Input, Convert.ToDateTime(pDtaInicial))
            ,OracleDataAccess.CreateParameter("P_DATA_FIM", OracleDbType.Date,10, ParameterDirection.Input, Convert.ToDateTime(pDtaFinal))
            ,OracleDataAccess.CreateParameter("P_DST_RELATORIO", OracleDbType.RefCursor, -1, ParameterDirection.Output, null)};

            DataTable dtDocumento = OracleDataAccess.ExecuteDataTable("GEOSIGA.PKG_MUR_SEMAFOROS_RELATORIO.SP_REL_MANUTENCAO", parametros);

            if (dtDocumento.Rows.Count > 0)
            {
                return dtDocumento;
            }
            else
            {
                return null;
            }
        }
        public DataTable RelatorioServicos(string pDtaInicial, string pDtaFinal)
        {
            OracleParameter[] parametros = new OracleParameter[] {
            OracleDataAccess.CreateParameter("P_DATA_INI", OracleDbType.Date,10, ParameterDirection.Input, Convert.ToDateTime(pDtaInicial))
            ,OracleDataAccess.CreateParameter("P_DATA_FIM", OracleDbType.Date,10, ParameterDirection.Input, Convert.ToDateTime(pDtaFinal))
            ,OracleDataAccess.CreateParameter("P_DST_RELATORIO", OracleDbType.RefCursor, -1, ParameterDirection.Output, null)};

            DataTable dtDocumento = OracleDataAccess.ExecuteDataTable("GEOSIGA.PKG_MUR_SEMAFOROS_RELATORIO.SP_SELECTREL_SERVICOS", parametros);

            if (dtDocumento.Rows.Count > 0)
            {
                return dtDocumento;
            }
            else
            {
                return null;
            }
        }
        public DataTable CruzamServicos(string pDtaInicial, string pDtaFinal)
        {
            OracleParameter[] parametros = new OracleParameter[] {
            OracleDataAccess.CreateParameter("P_DATA_INI", OracleDbType.Date,10, ParameterDirection.Input, Convert.ToDateTime(pDtaInicial))
            ,OracleDataAccess.CreateParameter("P_DATA_FIM", OracleDbType.Date,10, ParameterDirection.Input, Convert.ToDateTime(pDtaFinal))
            ,OracleDataAccess.CreateParameter("P_DST_RELATORIO", OracleDbType.RefCursor, -1, ParameterDirection.Output, null)};

            DataTable dtDocumento = OracleDataAccess.ExecuteDataTable("GEOSIGA.PKG_MUR_SEMAFOROS_RELATORIO.SP_CRUZAM_SERVICOS", parametros);

            if (dtDocumento.Rows.Count > 0)
            {
                return dtDocumento;
            }
            else
            {
                return null;
            }
        }
        public DataTable ValoresServicos(string pDta)
        {
            OracleParameter[] parametros = new OracleParameter[] {
            OracleDataAccess.CreateParameter("P_DATA", OracleDbType.Date,10, ParameterDirection.Input, Convert.ToDateTime(pDta))
            ,OracleDataAccess.CreateParameter("P_DST_RELATORIO", OracleDbType.RefCursor, -1, ParameterDirection.Output, null)};

            DataTable dtDocumento = OracleDataAccess.ExecuteDataTable("GEOSIGA.PKG_MUR_SEMAFOROS_RELATORIO.SP_VALORREL_SERVICOS", parametros);

            if (dtDocumento.Rows.Count > 0)
            {
                return dtDocumento;
            }
            else
            {
                return null;
            }
        }
        public DataTable CruzamentosServicos(string pDtaInicial, string pDtaFinal)
        {
            OracleParameter[] parametros = new OracleParameter[] {
            OracleDataAccess.CreateParameter("P_DATA_INI", OracleDbType.Date,10, ParameterDirection.Input, Convert.ToDateTime(pDtaInicial))
            ,OracleDataAccess.CreateParameter("P_DATA_FIM", OracleDbType.Date,10, ParameterDirection.Input, Convert.ToDateTime(pDtaFinal))
            ,OracleDataAccess.CreateParameter("P_DST_RELATORIO", OracleDbType.RefCursor, -1, ParameterDirection.Output, null)};

            DataTable dtDocumento = OracleDataAccess.ExecuteDataTable("GEOSIGA.PKG_MUR_SEMAFOROS_RELATORIO.SP_CRUZAM_DADOS_SERVICOS", parametros);

            if (dtDocumento.Rows.Count > 0)
            {
                return dtDocumento;
            }
            else
            {
                return null;
            }
        }
    }
}