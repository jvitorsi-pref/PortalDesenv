using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace PortalSiga.Model.AreaRestrita.Saude
{
    public class SaudeEquipamentosInfo
    {
        public SaudeEquipamentosInfo()
        {
        }
        public SaudeEquipamentosInfo( string pID
                                    , string pNomEquipamento
                                    , string pIndTpoEquipamento
                                    , string pIndGestao
                                    , string pDscSite
                                    , string pDscTelefones
                                    , string pDscRamal
                                    , string pDscTotalLeitosInter
                                    , string pDscTotalLeitosUti
                                    , string pDscObsLeitosUti
                                    , string pDscCategoria
                                    , string pIndFuncionamento
                                    , string pIndFluxoClientela
                                    , string pDscAtendimento
                                    , string pCodLog
                                    , string pNomLog
                                    , string pNumLog
                                    , string pCodBairro
                                    , string pDscLatitude
                                    , string pDscLongitude
                                    , string pIndAtivo
                                    , string pTpoGeometria)
        {
            ID = pID;
            NomEquipamento = pNomEquipamento;
            IndTpoEquipamento = pIndTpoEquipamento;
            IndGestao = pIndGestao;
            DscSite = pDscSite;
            DscTelefones = pDscTelefones;
            DscRamal = pDscRamal;
            DscTotalLeitosInter = pDscTotalLeitosInter;
            DscTotalLeitosUti = pDscTotalLeitosUti;
            DscObsLeitosUti = pDscObsLeitosUti;
            DscCategoria = pDscCategoria;
            IndFuncionamento = pIndFuncionamento;
            IndFluxoClientela = pIndFluxoClientela;
            DscAtendimento = pDscAtendimento;
            NomLog = pNomLog;
            CodLog = pCodLog;
            NumLog = pNumLog;
            CodBairro = pCodBairro;
            DscLatitude = pDscLatitude;
            DscLongitude = pDscLongitude;
            IndAtivo = pIndAtivo;
            TpoGeometria = pTpoGeometria; 
        }

        public string ID { get; set; }
        public string NomEquipamento { get; set; }
        public string IndTpoEquipamento { get; set; }
        public string IndGestao { get; set; }
        public string DscSite { get; set; }
        public string DscTelefones { get; set; }
        public string DscRamal { get; set; }
        public string DscTotalLeitosInter { get; set; }
        public string DscTotalLeitosUti { get; set; }
        public string DscObsLeitosUti { get; set; }
        public string DscCategoria { get; set; }
        public string IndFuncionamento { get; set; }
        public string IndFluxoClientela { get; set; }
        public string DscAtendimento { get; set; }
        public string NomLog { get; set; }
        public string CodLog { get; set; }
        public string NumLog { get; set; }
        public string CodBairro { get; set; }
        public string DscLatitude { get; set; }
        public string DscLongitude { get; set; }
        public string IndAtivo { get; set; }
        public string TpoGeometria { get; set; }
    }
}