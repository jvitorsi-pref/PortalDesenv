using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace PortalSiga.Model.AreaRestrita.Satrans
{
    public class ParadaTrolebusInfo
    {
        public ParadaTrolebusInfo()
        {
        }
        public ParadaTrolebusInfo(string pId
                          , string pNomParada
                          , string pNumLinhas
                          , string pDscLinhas
                          , string pDscLink
                          , string pDscSentido
                          , string pCodLogradouro
                          , string pNumLogradouro
                          , string pNomLogradouro
                          , string pLatitude
                          , string pLongitude
                          , string pTipoGeometria)

        {
            Id = pId;
            NomParada = pNomParada;
            NumLinhas = pNumLinhas;
            DscLinhas = pDscLinhas;
            DscLink = pDscLink;
            DscSentido = pDscSentido;
            CodLogradouro = pCodLogradouro;
            NumLogradouro = pNumLogradouro;
            NomLogradouro = pNomLogradouro;
            Latitude = pLatitude;
            Longitude = pLongitude;
            TipoGeometria = pTipoGeometria;
        }
        public string Id { get; set; }
        public string NomParada { get; set; }
        public string NumLinhas { get; set; }
        public string DscLinhas { get; set; }
        public string DscLink { get; set; }
        public string DscSentido { get; set; }
        public string CodLogradouro { get; set; }
        public string NumLogradouro { get; set; }
        public string NomLogradouro { get; set; }
        public string Latitude { get; set; }
        public string Longitude { get; set; }
        public string TipoGeometria { get; set; }
    }
}