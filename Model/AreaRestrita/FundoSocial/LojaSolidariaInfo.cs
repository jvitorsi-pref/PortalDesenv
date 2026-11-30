using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace PortalSiga.Model.AreaRestrita.FundoSocial
{
    public class LojaSolidariaInfo
    {
        public LojaSolidariaInfo()
        {
        }
        public LojaSolidariaInfo(
            string pId
           ,string pNomLoja
           ,string pDscLoja
           ,string pDscEmail
           ,string pNumTelefone
           ,string pDscFuncionamento
           ,string pCodLogradouro
           , string pNomLogradouro
           , string pNumLogradouro
           ,string pCodBairro
           ,string pLatitude
           ,string pLongitude
           ,string pTipoGeometria
           ,string pIndAtivo
           ,string pCepDigital)
        {
            Id = pId;
            NomLoja = pNomLoja;
            DscLoja = pDscLoja;
            DscEmail = pDscEmail;
            NumTelefone = pNumTelefone;
            DscFuncionamento = pDscFuncionamento;
            CodLogradouro = pCodLogradouro;
            NomLogradouro = pNomLogradouro;
            NumLogradouro = pNumLogradouro;
            CodBairro = pCodBairro;
            Latitude = pLatitude;
            Longitude = pLongitude;
            TipoGeometria = pTipoGeometria;
            IndAtivo = pIndAtivo;
            CepDigital = pCepDigital;
        }

        public string Id { get; set; }
        public string NomLoja { get; set; }
        public string DscLoja { get; set; }
        public string DscEmail { get; set; }
        public string NumTelefone { get; set; }
        public string DscFuncionamento { get; set; }
        public string CodLogradouro { get; set; }
        public string NomLogradouro { get; set; }
        public string NumLogradouro { get; set; }
        public string CodBairro { get; set; }
        public string Latitude { get; set; }
        public string Longitude { get; set; }
        public string TipoGeometria { get; set; }
        public string IndAtivo { get; set; }
        public string CepDigital { get; set; }
    }
}