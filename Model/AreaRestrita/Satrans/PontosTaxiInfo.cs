using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace PortalSiga.Model.AreaRestrita.Satrans
{
    public class PontosTaxiInfo
    {
        public PontosTaxiInfo()
        {
        }
        public PontosTaxiInfo(string pId
                          , string pNumPonto
                          , string pNomPonto
                          , string pDscEndereco
                          , string pNumTelefone
                          , string pNomBairro
                          , string pCodBairro
                          , string pCodLogradouro
                          , string pNomLogradouro
                          , string pNumLogradouro
                          , string pLatitude
                          , string pLongitude
                          , string pTipoGeometria)

        {
            Id = pId;
            NomPonto = pNomPonto;
            NumPonto = pNumPonto;
            DscEndereco = pDscEndereco;
            NumTelefone = pNumTelefone;
            NomBairro = pNomBairro;
            CodBairro = pCodBairro;
            CodLogradouro = pCodLogradouro;
            NomLogradouro = pNomLogradouro;
            NumLogradouro = pNumLogradouro;
            Latitude = pLatitude;
            Longitude = pLongitude;
            TipoGeometria = pTipoGeometria;
        }
        public string Id { get; set; }
        public string NomPonto { get; set; }
        public string NumPonto { get; set; }
        public string DscEndereco { get; set; }
        public string NumTelefone { get; set; }
        public string NomBairro { get; set; }
        public string CodBairro { get; set; }
        public string CodLogradouro { get; set; }
        public string NomLogradouro { get; set; }
        public string NumLogradouro { get; set; }
        public string Latitude { get; set; }
        public string Longitude { get; set; }
        public string TipoGeometria { get; set; }
    }
}