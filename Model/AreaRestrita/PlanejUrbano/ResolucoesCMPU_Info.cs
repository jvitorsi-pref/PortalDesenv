using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace PortalSiga.Model.AreaRestrita.PlanejUrbano
{
    public class ResolucoesCMPU_Info
    {
        public ResolucoesCMPU_Info()
        {
        }
        public ResolucoesCMPU_Info(string pId
                                  , string pDtaCMPU
                                  , string pNumResolucao
                                  , string pDtaPublicacao
                                  , string pDscNaturezaDelib
                                  , string pDscMotivo
                                  , string pDscAreaPleiteante
                                  , string pDscNomEquipamento
                                  , string pDscEquipamento
                                  , string pDscEndereco
                                  , string pCodLog
                                  , string pNumLogradouro
                                  , string pNomBairro
                                  , string pProgresso
                                  , string pDscEntregaInauguracao
                                  , string pDscVisitas
                                  , string pDscLatitude
                                  , string pDscLongitude
                                  , string pDscImgAntes
                                  , string pDscImgDurante
                                  , string pDscImgDepois
                                  , string pDscImgComp
                                  , string pNumAno
                                  , string pDscBienio
                                  , string pVlrDeliberacaoTotal
                                  , string pVlrAcaoEspecifica
                                  , string pDscStatus
                                  , string pDscBaseLegal
                                  , string pDscBaseLegalUrl
                                  , string pDscApresentacaoProjeto
                                  , string pDscArquivoResolucao
                                  , string pTipoGeometria)

        {
            Id = pId;
            DtaCMPU = pDtaCMPU;
            NumResolucao = pNumResolucao;
            DtaPublicacao = pDtaPublicacao;
            DscNaturezaDelib = pDscNaturezaDelib;
            DscMotivo = pDscMotivo;
            DscAreaPleiteante = pDscAreaPleiteante;
            DscNomEquipamento = pDscNomEquipamento;
            DscEquipamento = pDscEquipamento;
            DscEndereco = pDscEndereco;
            CodLog = pCodLog;
            NumLogradouro = pNumLogradouro;
            NomBairro = pNomBairro;
            Progresso = pProgresso;
            DscEntregaInauguracao = pDscEntregaInauguracao;
            DscVisitas = pDscVisitas;
            DscLatitude = pDscLatitude;
            DscLongitude = pDscLongitude;
            DscImgAntes = pDscImgAntes;
            DscImgDurante = pDscImgDurante;
            DscImgDepois = pDscImgDepois;
            DscImgComp = pDscImgComp;
            NumAno = pNumAno;
            DscBienio = pDscBienio;
            VlrDeliberacaoTotal = pVlrDeliberacaoTotal;
            VlrAcaoEspecifica = pVlrAcaoEspecifica;
            DscStatus = pDscStatus;
            DscBaseLegal = pDscBaseLegal;
            DscBaseLegalUrl = pDscBaseLegalUrl;
            DscApresentacaoProjeto = pDscApresentacaoProjeto;
            DscArquivoResolucao = pDscArquivoResolucao;
            TipoGeometria = pTipoGeometria;
        }
        public string Id { get; set; }
        public string DtaCMPU { get; set; }
        public string NumResolucao { get; set; }
        public string DtaPublicacao { get; set; }
        public string DscNaturezaDelib { get; set; }
        public string DscMotivo { get; set; }
        public string DscAreaPleiteante { get; set; }
        public string DscNomEquipamento { get; set; }
        public string DscEquipamento { get; set; }
        public string DscEndereco { get; set; }
        public string CodLog { get; set; }
        public string NumLogradouro { get; set; }
        public string NomBairro { get; set; }
        public string Progresso { get; set; }
        public string DscEntregaInauguracao { get; set; }
        public string DscVisitas { get; set; }
        public string DscLatitude { get; set; }
        public string DscLongitude { get; set; }
        public string DscImgAntes { get; set; }
        public string DscImgDurante { get; set; }
        public string DscImgDepois { get; set; }
        public string DscImgComp { get; set; }
        // Campos novos - atualização Resoluções CMPU (e-mail Karla Sanches, 18/08/2026)
        public string NumAno { get; set; }
        public string DscBienio { get; set; }
        public string VlrDeliberacaoTotal { get; set; }
        public string VlrAcaoEspecifica { get; set; }
        public string DscStatus { get; set; }
        public string DscBaseLegal { get; set; }
        public string DscBaseLegalUrl { get; set; }
        public string DscApresentacaoProjeto { get; set; }
        public string DscArquivoResolucao { get; set; }
        public string TipoGeometria { get; set; }
    }
}
