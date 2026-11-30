using System;
using PortalSiga.OracleDAL.AreaRestrita;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace PortalSiga.Model.AreaRestrita.AssistenciaSocial
{
    public class VivaLeiteInfo
    {
        public VivaLeiteInfo()
        {
        }
        public VivaLeiteInfo(
            string pId
           ,string pNomEntidade
           ,string pNomResponsavel
           ,string pIndComsea
           ,string pNumTelefone
           ,string pTotalBeneficiario
           ,string pCodLogradouro
           ,string pNomLogradouro
           ,string pNumLogradouro
           ,string pCodBairro
           ,string pLatitude
           ,string pLongitude
           ,string pTipoGeometria)
        {
            Id = pId;
            NomEntidade = pNomEntidade;
            NomResponsavel = pNomResponsavel;
            IndComsea = pIndComsea;
            NumTelefone = pNumTelefone;
            TotalBeneficiario = pTotalBeneficiario;
            CodLogradouro = pCodLogradouro;
            NomLogradouro = pNomLogradouro;
            NumLogradouro = pNumLogradouro;
            CodBairro = pCodBairro;
            Latitude = pLatitude;
            Longitude = pLongitude;
            TipoGeometria = pTipoGeometria;
        }
        public string Id { get; set; }
        public string NomEntidade { get; set; }
        public string NomResponsavel { get; set; }
        public string IndComsea { get; set; }
        public string NumTelefone { get; set; }
        public string TotalBeneficiario { get; set; }
        public string CodLogradouro { get; set; }
        public string NomLogradouro { get; set; }
        public string NumLogradouro { get; set; }
        public string CodBairro { get; set; }
        public string Latitude { get; set; }
        public string Longitude { get; set; }
        public string TipoGeometria { get; set; }
        
    }
}