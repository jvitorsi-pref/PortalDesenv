using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace PortalSiga.Model.AreaRestrita.Seguranca
{
    public class BombeiroInfo
    {
        public BombeiroInfo()
        {

        }

        public BombeiroInfo(string pId
                            , string pNomAgrupamento
                            , string pNumTelefones
                            , string pDscFuncionamento
                            , string pDscSite
                            , string pCodSetor
                            , string pCodQuadra
                            , string pCodLote
                            , string pCodBairro
                            , string pCodLogradouro
                            , string pNomLogradouro
                            , string pNumLogradouro
                            , string pDscLatitude
                            , string pDscLongitude
                            , string pTpoGeometria)
        {
            Id = pId;
            NomAgrupamento = pNomAgrupamento;
            NumTelefones = pNumTelefones;
            DscFuncionamento = pDscFuncionamento;
            DscSite = pDscSite;
            CodSetor = pCodSetor;
            CodQuadra = pCodQuadra;
            CodLote = pCodLote;
            CodBairro = pCodBairro;
            CodLogradouro = pCodLogradouro;
            NomLogradouro = pNomLogradouro;
            NumLogradouro = pNumLogradouro;
            DscLatitude = pDscLatitude;
            DscLongitude = pDscLongitude;
            TpoGeometria = pTpoGeometria;
        }

        public string Id { get; set; }
        public string NomAgrupamento { get; set; }
        public string NumTelefones { get; set; }
        public string DscFuncionamento { get; set; }
        public string DscSite { get; set; }
        public string CodSetor { get; set; }
        public string CodQuadra { get; set; }
        public string CodLote { get; set; }
        public string CodBairro { get; set; }
        public string CodLogradouro { get; set; }
        public string NomLogradouro { get; set; }
        public string NumLogradouro { get; set; }
        public string DscLatitude { get; set; }
        public string DscLongitude { get; set; }
        public string TpoGeometria { get; set; }
    }
}