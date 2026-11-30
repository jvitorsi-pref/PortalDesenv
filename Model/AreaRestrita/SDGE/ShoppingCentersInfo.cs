using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace PortalSiga.Model.AreaRestrita.SDGE
{
    public class ShoppingCentersInfo
    {
        public ShoppingCentersInfo()
        {
        }
        public ShoppingCentersInfo(string pID
                           , string pNomShopping
                           , string pCodLog
                           , string pNumLog
                           , string pCodBairro
                           , string pNomAdministradora
                           , string pDscFuncionamento
                           , string pNumAnoInauguracao
                           , string pNumVagasVeic
                           , string pDscAcessibilidade
                           , string pDscBicicletario
                           , string pDscPtoRecargaVeic
                           , string pNumTelefones
                           , string pUrlSiteOfc
                           , string pDscLatitude
                           , string pDscLongitude
                           , string pDscEmailContato
                           , string pNomLog
                           , string pTpoGeometria)

        {
            ID = pID;
            NomShopping = pNomShopping;
            CodLog = pCodLog;
            NumLog = pNumLog;
            CodBairro = pCodBairro;
            NomAdministradora = pNomAdministradora;
            DscFuncionamento = pDscFuncionamento;
            NumAnoInauguracao = pNumAnoInauguracao;
            NumVagasVeic = pNumVagasVeic;
            DscAcessibilidade = pDscAcessibilidade;
            DscBicicletario = pDscBicicletario;
            DscPtoRecargaVeic = pDscPtoRecargaVeic;
            NumTelefones = pNumTelefones;
            UrlSiteOfc = pUrlSiteOfc;
            DscLatitude = pDscLatitude;
            DscLongitude = pDscLongitude;
            DscEmailContato = pDscEmailContato;
            NomLog = pNomLog;
            TpoGeometria = pTpoGeometria;

        }
        public string ID { get; set; }
        public string NomShopping { get; set; }
        public string CodLog { get; set; }
        public string NumLog { get; set; }
        public string CodBairro { get; set; }
        public string NomAdministradora { get; set; }
        public string DscFuncionamento { get; set; }
        public string NumAnoInauguracao { get; set; }
        public string NumVagasVeic { get; set; }
        public string DscAcessibilidade { get; set; }
        public string DscBicicletario { get; set; }
        public string DscPtoRecargaVeic { get; set; }
        public string NumTelefones { get; set; }
        public string UrlSiteOfc { get; set; }
        public string DscLatitude { get; set; }
        public string DscLongitude { get; set; }
        public string DscEmailContato { get; set; }
        public string NomLog { get; set; }
        public string TpoGeometria { get; set; }
    }
}