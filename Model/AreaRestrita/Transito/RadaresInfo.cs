using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace PortalSiga.Model.AreaRestrita.Transito
{
    public class RadaresInfo
    {
        public RadaresInfo()
        {
        }
        public RadaresInfo(string pId
                          , string pDscTipo
                          , string pDscEspecie
                          , string pMaxKMHora
                          , string pNumRegInmetro
                          , string pNumSerieFabr
                          , string pDscLocal
                          , string pCodLog1
                          , string pNomLog1
                          , string pNumLog1
                          , string pCodLog2
                          , string pNomLog2
                          , string pIndSituacao
                          , string pDtaInstalacao
                          , string pDscSentido
                          , string pDscSite
                          , string pPlanilha
                          , string pNumInterno
                          , string pNumFaixas

                          , string pDscTpoCamera
                          , string pDscMarca
                          , string pDscModelo
                          , string pDscTpoFiscalizacao
                          , string pDscAbrangencia
            
                          , string pDscLatitude
                          , string pDscLongitude
                          , string pTipoGeometria)
        {
            Id = pId;
            DscTipo = pDscTipo;
            DscEspecie = pDscEspecie;
            MaxKMHora = pMaxKMHora;
            NumRegInmetro = pNumRegInmetro;
            NumSerieFabr = pNumSerieFabr;
            DscLocal = pDscLocal;
            CodLog1 = pCodLog1;
            NomLog1 = pNomLog1;
            NumLog1 = pNumLog1;
            CodLog2 = pCodLog2;
            NomLog2 = pNomLog2;
            IndSituacao = pIndSituacao;
            DtaInstalacao = pDtaInstalacao;
            DscSentido = pDscSentido;
            DscSite = pDscSite;
            Planilha = pPlanilha;
            NumInterno = pNumInterno;
            NumFaixas = pNumFaixas;
            DscTpoCamera = pDscTpoCamera;
            DscMarca = pDscMarca;
            DscModelo = pDscModelo;
            DscTpoFiscalizacao = pDscTpoFiscalizacao;
            DscAbrangencia = pDscAbrangencia;
            DscLatitude = pDscLatitude;
            DscLongitude = pDscLongitude;
            TipoGeometria = pTipoGeometria;
        }

        public string Id { get; set; }
        public string DscTipo { get; set; }
        public string DscEspecie { get; set; }
        public string MaxKMHora { get; set; }
        public string NumRegInmetro { get; set; }
        public string NumSerieFabr { get; set; }
        public string DscLocal { get; set; }
        public string CodLog1 { get; set; }
        public string NomLog1 { get; set; }
        public string NumLog1 { get; set; }
        public string CodLog2 { get; set; }
        public string NomLog2 { get; set; }
        public string IndSituacao { get; set; }
        public string DtaInstalacao { get; set; }
        public string DscSentido { get; set; }
        public string DscSite { get; set; }
        public string Planilha { get; set; }
        public string NumInterno { get; set; }
        public string NumFaixas { get; set; }
        public string DscTpoCamera { get; set; }
        public string DscMarca { get; set; }
        public string DscModelo { get; set; }
        public string DscTpoFiscalizacao { get; set; }
        public string DscAbrangencia { get; set; }
        public string DscLatitude { get; set; }
        public string DscLongitude { get; set; }
        public string TipoGeometria { get; set; }
    }
}