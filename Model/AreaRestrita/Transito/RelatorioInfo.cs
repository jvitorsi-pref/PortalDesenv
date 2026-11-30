using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace PortalSiga.Model.AreaRestrita.Transito
{
    public class RelatorioInfo
    {
        public RelatorioInfo()
        {
        }
        public RelatorioInfo(string P_COND_SEM_AMAR_PISC,
                                string P_COND_SEM_APAGADO,
                                string P_COND_SEM_NORMAL,
                                string P_COND_SEM_OPERANDO,
                                string P_SERV_ACIDENTE,
                                string P_SERV_FURTO,
                                string P_SERV_IMPLANTACAO,
                                string P_SERV_MANUTENCAO,
                                string P_SERV_REFORMA,
                                string P_SERV_VANDALISMO,
                                string P_EQUIPE_UM,
                                string P_EQUIPE_DOIS,
                                string P_EQUIPE_TRES,
                                string P_EQUIPE_QUATRO,
                                string P_EQUIPE_MARIO,
                                string P_ABRACADEIRA,
                                string P_ANTEPARO,
                                string P_BOTOEIRAS,
                                string P_BRACOPROJETADO,
                                string P_BRAQUETES,
                                string P_CAIXAPASSAGEM,
                                string P_COBREFOCOVEIC,
                                string P_COBREFOCOPED,
                                string P_COL_101MM,
                                string P_COL_114MM,
                                string P_DUTOS100,
                                string P_FUZIVEL,
                                string P_RECEPTACULO,
                                string P_RELE,
                                string P_ROLDANA,
                                string P_SUPORTE_101,
                                string P_SUPORTE_114,
                                string P_SUPORTEBASCUL,
                                string P_TRIAC,
                                string P_CABO_2X10MM,
                                string P_CABO_2X40MM,
                                string P_CABO_4X15MM,
                                string P_CABO_2X25MM,
                                string P_CABO_FLAT,
                                string P_LIGACAO_SEMAFORO,
                                string P_REPAROBRACO,
                                string P_REPAROCAIXAPASSAGEM,
                                string P_REPARO101,
                                string P_REPARO114,
                                string P_ReparoGrupoFocPed,
                                string P_ReparoGrupoFocProj,
                                string P_ReparoGrupoFocRep,
                                string P_REPROGRAMACAO,
                                string P_REPARO_CONTROLAD,
                                string P_RESETAR,
                                string P_SINCRONISMO,
                                string P_TrocaGrupoFocPed,
                                string P_TrocaGrupoFocProj,
                                string P_TrocaGrupoFocRep,
                                string P_ILUM_100X127,
                                string P_ILUM_100X220,
                                string P_ILUM_50X12,
                                string P_ILUM_60X127,
                                string P_ILUM_60X220,
                                string P_ILUM_LEDAM,
                                string P_ILUM_LEDVD,
                                string P_ILUM_LEDVM,
                                string P_ILUM_PEDVD,
                                string P_ILUM_PEDVM,
                                string P_CONTROL_FLEXIII12F,
                                string P_CONTROL_FLEXIII4F,
                                string P_CONTROL_FLEXIII8F,
                                string P_MODULO_MFT,
                                string P_MODULO_MPT,
                                string P_MODULO_MCXFT,
                                string P_MODULO_MCX,
                                string P_MODULO_MCP,
                                string P_MODULO_GPS,
                                string P_REPARO_FIACAO)
        {
            COND_SEM_AMAR_PISC = P_COND_SEM_AMAR_PISC;
            COND_SEM_APAGADO = P_COND_SEM_APAGADO;
            COND_SEM_NORMAL = P_COND_SEM_NORMAL;
            COND_SEM_OPERANDO = P_COND_SEM_OPERANDO;
            SERV_ACIDENTE = P_SERV_ACIDENTE;
            SERV_FURTO = P_SERV_FURTO;
            SERV_IMPLANTACAO = P_SERV_IMPLANTACAO;
            SERV_MANUTENCAO = P_SERV_MANUTENCAO;
            SERV_REFORMA = P_SERV_REFORMA;
            SERV_VANDALISMO = P_SERV_VANDALISMO;
            EQUIPE_UM = P_EQUIPE_UM;
            EQUIPE_DOIS = P_EQUIPE_DOIS;
            EQUIPE_TRES = P_EQUIPE_TRES;
            EQUIPE_QUATRO = P_EQUIPE_QUATRO;
            EQUIPE_MARIO = P_EQUIPE_MARIO;
            ABRACADEIRA = P_ABRACADEIRA;
            ANTEPARO = P_ANTEPARO;
            BOTOEIRAS = P_BOTOEIRAS;
            BRACOPROJETADO = P_BRACOPROJETADO;
            BRAQUETES = P_BRAQUETES;
            CAIXAPASSAGEM = P_CAIXAPASSAGEM;
            COBREFOCOVEIC = P_COBREFOCOVEIC;
            COBREFOCOPED = P_COBREFOCOPED;
            COL_101MM = P_COL_101MM;
            COL_114MM = P_COL_114MM;
            DUTOS100 = P_DUTOS100;
            FUZIVEL = P_FUZIVEL;
            RECEPTACULO = P_RECEPTACULO;
            RELE = P_RELE;
            ROLDANA = P_ROLDANA;
            SUPORTE_101 = P_SUPORTE_101;
            SUPORTE_114 = P_SUPORTE_114;
            SUPORTEBASCUL = P_SUPORTEBASCUL;
            TRIAC = P_TRIAC;
            CABO_2X10MM = P_CABO_2X10MM;
            CABO_2X40MM = P_CABO_2X40MM;
            CABO_4X15MM = P_CABO_4X15MM;
            CABO_2X25MM = P_CABO_2X25MM;
            CABO_FLAT = P_CABO_FLAT;
            LIGACAO_SEMAFORO = P_LIGACAO_SEMAFORO;
            REPAROBRACO = P_REPAROBRACO;
            REPAROCAIXAPASSAGEM = P_REPAROCAIXAPASSAGEM;
            REPARO101 = P_REPARO101;
            REPARO114 = P_REPARO114;
            ReparoGrupoFocPed = P_ReparoGrupoFocPed;
            ReparoGrupoFocProj = P_ReparoGrupoFocProj;
            ReparoGrupoFocRep = P_ReparoGrupoFocRep;
            REPROGRAMACAO = P_REPROGRAMACAO;
            REPARO_CONTROLAD = P_REPARO_CONTROLAD;
            RESETAR = P_RESETAR;
            SINCRONISMO = P_SINCRONISMO;
            TrocaGrupoFocPed = P_TrocaGrupoFocPed;
            TrocaGrupoFocProj = P_TrocaGrupoFocProj;
            TrocaGrupoFocRep = P_TrocaGrupoFocRep;
            ILUM_100X127 = P_ILUM_100X127;
            ILUM_100X220 = P_ILUM_100X220;
            ILUM_50X12 = P_ILUM_50X12;
            ILUM_60X127 = P_ILUM_60X127;
            ILUM_60X220 = P_ILUM_60X220;
            ILUM_LEDAM = P_ILUM_LEDAM;
            ILUM_LEDVD = P_ILUM_LEDVD;
            ILUM_LEDVM = P_ILUM_LEDVM;
            ILUM_PEDVD = P_ILUM_PEDVD;
            ILUM_PEDVM = P_ILUM_PEDVM;
            CONTROL_FLEXIII12F = P_CONTROL_FLEXIII12F;
            CONTROL_FLEXIII4F = P_CONTROL_FLEXIII4F;
            CONTROL_FLEXIII8F = P_CONTROL_FLEXIII8F;
            MODULO_MFT = P_MODULO_MFT;
            MODULO_MPT = P_MODULO_MPT;
            MODULO_MCXFT = P_MODULO_MCXFT;
            MODULO_MCX = P_MODULO_MCX;
            MODULO_MCP = P_MODULO_MCP;
            MODULO_GPS = P_MODULO_GPS;
            REPARO_FIACAO = P_REPARO_FIACAO;
        }
        public string ABRACADEIRA { get; set; }
        public string ANTEPARO { get; set; }
        public string BOTOEIRAS { get; set; }
        public string BRACOPROJETADO { get; set; }
        public string BRAQUETES { get; set; }
        public string CAIXAPASSAGEM { get; set; }
        public string COBREFOCOVEIC { get; set; }
        public string COBREFOCOPED { get; set; }
        public string COL_101MM { get; set; }
        public string COL_114MM { get; set; }
        public string DUTOS100 { get; set; }
        public string FUZIVEL { get; set; }
        public string RECEPTACULO { get; set; }
        public string RELE { get; set; }
        public string ROLDANA { get; set; }
        public string SUPORTE_101 { get; set; }
        public string SUPORTE_114 { get; set; }
        public string SUPORTEBASCUL { get; set; }
        public string TRIAC { get; set; }
        public string CABO_2X10MM { get; set; }
        public string CABO_2X40MM { get; set; }
        public string CABO_4X15MM { get; set; }
        public string CABO_2X25MM { get; set; }
        public string CABO_FLAT { get; set; }
        public string LIGACAO_SEMAFORO { get; set; }
        public string REPAROBRACO { get; set; }
        public string REPAROCAIXAPASSAGEM { get; set; }
        public string REPARO101 { get; set; }
        public string REPARO114 { get; set; }
        public string ReparoGrupoFocPed { get; set; }
        public string ReparoGrupoFocProj { get; set; }
        public string ReparoGrupoFocRep { get; set; }
        public string REPROGRAMACAO { get; set; }
        public string REPARO_CONTROLAD { get; set; }
        public string RESETAR { get; set; }
        public string SINCRONISMO { get; set; }
        public string TrocaGrupoFocPed { get; set; }
        public string TrocaGrupoFocProj { get; set; }
        public string TrocaGrupoFocRep { get; set; }
        public string ILUM_100X127 { get; set; }
        public string ILUM_100X220 { get; set; }
        public string ILUM_50X12 { get; set; }
        public string ILUM_60X127 { get; set; }
        public string ILUM_60X220 { get; set; }
        public string ILUM_LEDAM { get; set; }
        public string ILUM_LEDVD { get; set; }
        public string ILUM_LEDVM { get; set; }
        public string ILUM_PEDVD { get; set; }
        public string ILUM_PEDVM { get; set; }
        public string CONTROL_FLEXIII12F { get; set; }
        public string CONTROL_FLEXIII4F { get; set; }
        public string CONTROL_FLEXIII8F { get; set; }
        public string MODULO_MFT { get; set; }
        public string MODULO_MPT { get; set; }
        public string MODULO_MCXFT { get; set; }
        public string MODULO_MCX { get; set; }
        public string MODULO_MCP { get; set; }
        public string MODULO_GPS { get; set; }
        public string COND_SEM_AMAR_PISC { get; set; }
        public string COND_SEM_APAGADO { get; set; }
        public string COND_SEM_NORMAL { get; set; }
        public string COND_SEM_OPERANDO { get; set; }
        public string SERV_ACIDENTE { get; set; }
        public string SERV_FURTO { get; set; }
        public string SERV_IMPLANTACAO { get; set; }
        public string SERV_MANUTENCAO { get; set; }
        public string SERV_REFORMA { get; set; }
        public string SERV_VANDALISMO { get; set; }
        public string EQUIPE_UM { get; set; }
        public string EQUIPE_DOIS { get; set; }
        public string EQUIPE_TRES { get; set; }
        public string EQUIPE_QUATRO { get; set; }
        public string EQUIPE_MARIO { get; set; }
        public string REPARO_FIACAO { get; set; }
    }

}