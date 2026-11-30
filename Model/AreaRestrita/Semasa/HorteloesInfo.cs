using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace PortalSiga.Model.AreaRestrita.Semasa
{
    public class HorteloesInfo
    {
        public HorteloesInfo()
        {
        }

        public HorteloesInfo(string pID
                                , string pCod
                                , string pNumSbj
                                , string pNomMacrozona
                                , string pNomHorta
                                , string pDscLogradouro
                                , string pCodLog
                                , string pNumLogradouro
                                , string pNomBairro
                                , string pDscComplemento
                                , string pRespPelaHorta
                                , string pNomResponsavel
                                , string pNumTelefone
                                , string pDscPtoReferencia
                                , string pTempoHortelao
                                , string pQtdeFuncionarios
                                , string pDscSurgiuHorta1
                                , string pDscSurgiuHorta2
                                , string pDscSurgiuHorta3
                                , string pDscDesafios1
                                , string pDscDesafios2
                                , string pDscDesafios3
                                , string pDscDesafios4
                                , string pDscDesafios5
                                , string pTeveImpacto
                                , string pDscImpactos
                                , string pDscTpoProducao1
                                , string pDscTpoProducao2
                                , string pDscTpoProducao3
                                , string pDscTpoProducao4
                                , string pDscTpoProducao5
                                , string pDscTpoProducao6
                                , string pSabePanc
                                , string pDscCultivaPanc
                                , string pDscPossuiViveiro
                                , string pUnPlantadasMes
                                , string pDscOrigemAgua
                                , string pDscTpoIrrigacao
                                , string pDscDiasTrabalho
                                , string pDscHorarioTrabalho
                                , string pDscLatitude
                                , string pDscLongitude
                                , string pDscMeasure
                                , string pCodBairro
                                , string pTpoGeometria)
        {
            ID = pID;
            Cod = pCod;
            NumSbj = pNumSbj;
            NomMacrozona = pNomMacrozona;
            NomHorta = pNomHorta;
            DscLogradouro = pDscLogradouro;
            NumLogradouro = pNumLogradouro;
            NomBairro = pNomBairro;
            DscComplemento = pDscComplemento;
            CodLog = pCodLog;
            RespPelaHorta = pRespPelaHorta;
            NomResponsavel = pNomResponsavel;
            NumTelefone = pNumTelefone;
            DscPtoReferencia = pDscPtoReferencia;
            TempoHortelao = pTempoHortelao;
            QtdeFuncionarios = pQtdeFuncionarios;
            DscSurgiuHorta1 = pDscSurgiuHorta1;
            DscSurgiuHorta2 = pDscSurgiuHorta2;
            DscSurgiuHorta3 = pDscSurgiuHorta3;
            DscDesafios1 = pDscDesafios1;
            DscDesafios2 = pDscDesafios2;
            DscDesafios3 = pDscDesafios3;
            DscDesafios4 = pDscDesafios4;
            DscDesafios5 = pDscDesafios5;
            TeveImpacto = pTeveImpacto;
            DscImpactos = pDscImpactos;
            DscTpoProducao1 = pDscTpoProducao1;
            DscTpoProducao2 = pDscTpoProducao2;
            DscTpoProducao3 = pDscTpoProducao3;
            DscTpoProducao4 = pDscTpoProducao4;
            DscTpoProducao5 = pDscTpoProducao5;
            DscTpoProducao6 = pDscTpoProducao6;
            SabePanc = pSabePanc;
            DscCultivaPanc = pDscCultivaPanc;
            DscPossuiViveiro = pDscPossuiViveiro;
            UnPlantadasMes = pUnPlantadasMes;
            DscOrigemAgua = pDscOrigemAgua;
            DscTpoIrrigacao = pDscTpoIrrigacao;
            DscDiasTrabalho = pDscDiasTrabalho;
            DscHorarioTrabalho = pDscHorarioTrabalho;
            DscLatitude = pDscLatitude;
            DscLongitude = pDscLongitude;
            DscMeasure = pDscMeasure;
            CodBairro = pCodBairro;
            TpoGeometria = pTpoGeometria;
        }

        public string ID { get; set; }
        public string Cod { get; set; }
        public string NumSbj { get; set; }
        public string NomMacrozona { get; set; }
        public string NomHorta { get; set; }
        public string DscLogradouro { get; set; }
        public string CodLog { get; set; }
        public string NumLogradouro { get; set; }
        public string NomBairro { get; set; }
        public string DscComplemento { get; set; }
        public string RespPelaHorta { get; set; }
        public string NomResponsavel { get; set; }
        public string NumTelefone { get; set; }
        public string DscPtoReferencia { get; set; }
        public string TempoHortelao { get; set; }
        public string QtdeFuncionarios { get; set; }
        public string DscSurgiuHorta1 { get; set; }
        public string DscSurgiuHorta2 { get; set; }
        public string DscSurgiuHorta3 { get; set; }
        public string DscDesafios1 { get; set; }
        public string DscDesafios2 { get; set; }
        public string DscDesafios3 { get; set; }
        public string DscDesafios4 { get; set; }
        public string DscDesafios5 { get; set; }
        public string TeveImpacto { get; set; }
        public string DscImpactos { get; set; }
        public string DscTpoProducao1 { get; set; }
        public string DscTpoProducao2 { get; set; }
        public string DscTpoProducao3 { get; set; }
        public string DscTpoProducao4 { get; set; }
        public string DscTpoProducao5 { get; set; }
        public string DscTpoProducao6 { get; set; }
        public string SabePanc { get; set; }
        public string DscCultivaPanc { get; set; }
        public string DscPossuiViveiro { get; set; }
        public string UnPlantadasMes { get; set; }
        public string DscOrigemAgua { get; set; }
        public string DscTpoIrrigacao { get; set; }
        public string DscDiasTrabalho { get; set; }
        public string DscHorarioTrabalho { get; set; }
        public string DscLatitude { get; set; }
        public string DscLongitude { get; set; }
        public string DscMeasure { get; set; }
        public string CodBairro { get; set; }
        public string TpoGeometria { get; set; }
    }
}