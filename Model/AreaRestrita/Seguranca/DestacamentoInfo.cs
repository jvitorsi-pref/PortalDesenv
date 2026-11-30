using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace PortalSiga.Model.AreaRestrita.Seguranca
{
    public class DestacamentoInfo
    {
        public DestacamentoInfo()
        {

        }

        public DestacamentoInfo(  string pId
                                , string pNomDestac
                                , string pNomInspetorChefe
                                , string pNumTelefone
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
            NomDestac = pNomDestac;
            NomInspetorChefe = pNomInspetorChefe;
            NumTelefone = pNumTelefone;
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
        public string NomDestac { get; set; }
        public string NomInspetorChefe { get; set; }
        public string NumTelefone { get; set; }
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