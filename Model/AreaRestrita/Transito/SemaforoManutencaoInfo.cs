using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace PortalSiga.Model.AreaRestrita.Transito
{
    public class SemaforoManutencaoInfo
    {
        public SemaforoManutencaoInfo()
        {
        }
        public SemaforoManutencaoInfo(string P_ID,
                                string P_ID_COD_SEMAFORO,
                                string P_COD_LOGRAD1,
                                string P_NOM_LOGRAD1,
                                string P_COD_LOGRAD2,
                                string P_NOM_LOGRAD2,
                                string P_DTA_CADASTRO,
                                string P_DTA_CADASTROFINAL,
                                string P_HRA_CADASTRO,
                                string P_HRA_CADASTROFINAL,
                                string P_COD_EQUIPE,
                                string P_CONDICAO_SEMAFORO,
                                string P_SERV_SERVICO,
                                string P_OBSERVACAO,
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
                                string P_REPAROGRUPOFOCPED,
                                string P_REPAROGRUPOFOCPROJ,
                                string P_REPAROGRUPOFOCREP,
                                string P_REPROGRAMACAO,
                                string P_REPARO_CONTROLAD,
                                string P_RESETAR,
                                string P_SINCRONISMO,
                                string P_TROCAGRUPOFOCPED,
                                string P_TROCAGRUPOFOCPROJ,
                                string P_TROCAGRUPOFOCREP,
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
                                string P_REPARO_FIACAO,
                                string P_MODULO_MCP3NT,
                                string P_GERADOR01,
                                string P_GERADOR02,
                                string P_GERADOR03,
                                string P_GERADOR04,
                                string P_GERADOR05,
                                string P_GERADOR06,
                                string P_GERADOR07,
                                string P_GERADOR08,
                                string P_GERADOR09)
        {
            ID = P_ID;
            ID_COD_SEMAFORO = P_ID_COD_SEMAFORO;
            COD_LOGRAD1 = P_COD_LOGRAD1;
            NOM_LOGRAD1 = P_NOM_LOGRAD1;
            COD_LOGRAD2 = P_COD_LOGRAD2;
            NOM_LOGRAD2 = P_NOM_LOGRAD2;
            DTA_CADASTRO = P_DTA_CADASTRO;
            DTA_CADASTROFINAL = P_DTA_CADASTROFINAL;
            HRA_CADASTRO = P_HRA_CADASTRO;
            HRA_CADASTROFINAL = P_HRA_CADASTROFINAL;
            COD_EQUIPE = P_COD_EQUIPE;
            CONDICAO_SEMAFORO = P_CONDICAO_SEMAFORO;
            SERV_SERVICO = P_SERV_SERVICO;
            OBSERVACAO = P_OBSERVACAO;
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
            REPAROGRUPOFOCPED = P_REPAROGRUPOFOCPED;
            REPAROGRUPOFOCPROJ = P_REPAROGRUPOFOCPROJ;
            REPAROGRUPOFOCREP = P_REPAROGRUPOFOCREP;
            REPROGRAMACAO = P_REPROGRAMACAO;
            REPARO_CONTROLAD = P_REPARO_CONTROLAD;
            RESETAR = P_RESETAR;
            SINCRONISMO = P_SINCRONISMO;
            TROCAGRUPOFOCPED = P_TROCAGRUPOFOCPED;
            TROCAGRUPOFOCPROJ = P_TROCAGRUPOFOCPROJ;
            TROCAGRUPOFOCREP = P_TROCAGRUPOFOCREP;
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
            MODULO_MCP3NT = P_MODULO_MCP3NT;
            GERADOR01 = P_GERADOR01;
            GERADOR02 = P_GERADOR02;
            GERADOR03 = P_GERADOR03;
            GERADOR04 = P_GERADOR04;
            GERADOR05 = P_GERADOR05;
            GERADOR06 = P_GERADOR06;
            GERADOR07 = P_GERADOR07;
            GERADOR08 = P_GERADOR08;
            GERADOR09 = P_GERADOR09;

        }
        public string ID { get; set; }
        public string ID_COD_SEMAFORO { get; set; }
        public string COD_LOGRAD1 { get; set; }
        public string NOM_LOGRAD1 { get; set; }
        public string COD_LOGRAD2 { get; set; }
        public string NOM_LOGRAD2 { get; set; }
        public string DTA_CADASTRO { get; set; }
        public string DTA_CADASTROFINAL { get; set; }
        public string HRA_CADASTRO { get; set; }
        public string HRA_CADASTROFINAL { get; set; }
        public string COD_EQUIPE { get; set; }
        public string CONDICAO_SEMAFORO { get; set; }
        public string SERV_SERVICO { get; set; }
        public string OBSERVACAO { get; set; }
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
        public string REPAROGRUPOFOCPED { get; set; }
        public string REPAROGRUPOFOCPROJ { get; set; }
        public string REPAROGRUPOFOCREP { get; set; }
        public string REPROGRAMACAO { get; set; }
        public string REPARO_CONTROLAD { get; set; }
        public string RESETAR { get; set; }
        public string SINCRONISMO { get; set; }
        public string TROCAGRUPOFOCPED { get; set; }
        public string TROCAGRUPOFOCPROJ { get; set; }
        public string TROCAGRUPOFOCREP { get; set; }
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
        public string REPARO_FIACAO { get; set; }
        public string MODULO_MCP3NT { get; set; }
        public string GERADOR01 { get; set; }
        public string GERADOR02 { get; set; }
        public string GERADOR03 { get; set; }
        public string GERADOR04 { get; set; }
        public string GERADOR05 { get; set; }
        public string GERADOR06 { get; set; }
        public string GERADOR07 { get; set; }
        public string GERADOR08 { get; set; }
        public string GERADOR09 { get; set; }
    }
}