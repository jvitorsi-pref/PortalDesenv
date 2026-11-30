using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace PortalSiga.Model.AreaRestrita.Satrans
{
    public class TerminaisOnibusInfo
    {
        public TerminaisOnibusInfo()
        {
        }
        public TerminaisOnibusInfo(string pId
                          , string pNomTerminal
                          , string pDscEndereco
                          , string pNomBairro
                          , string pNomLinhasMunic
                          , string pNomLinhasIntermunic
                          , string pCodBairro
                          , string pCodLogradouro
                          , string pNomLogradouro
                          , string pNumLogradouro
                          , string pLatitude
                          , string pLongitude
                          , string pTipoGeometria)

        {
            Id = pId;
            NomTerminal = pNomTerminal;
            DscEndereco = pDscEndereco;
            NomBairro = pNomBairro;
            NomLinhasMunic = pNomLinhasMunic;
            NomLinhasIntermunic = pNomLinhasIntermunic;
            CodBairro = pCodBairro;
            CodLogradouro = pCodLogradouro;
            NomLogradouro = pNomLogradouro;
            NumLogradouro = pNumLogradouro;
            Latitude = pLatitude;
            Longitude = pLongitude;
            TipoGeometria = pTipoGeometria;
        }
        public string Id { get; set; }
        public string NomTerminal { get; set; }
        public string DscEndereco { get; set; }
        public string NomBairro { get; set; }
        public string NomLinhasMunic { get; set; }
        public string NomLinhasIntermunic { get; set; }
        public string CodBairro { get; set; }
        public string CodLogradouro { get; set; }
        public string NomLogradouro { get; set; }
        public string NumLogradouro { get; set; }
        public string Latitude { get; set; }
        public string Longitude { get; set; }
        public string TipoGeometria { get; set; }
    }
}