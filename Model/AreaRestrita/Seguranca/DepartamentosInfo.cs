using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace PortalSiga.Model.AreaRestrita.Seguranca
{
    public class DepartamentosInfo
    {
        public DepartamentosInfo()
        {
        }
        public DepartamentosInfo(string pID
                                , string pNomDepto
                                , string pNomLogradouro
                                , string pNumTelefone
                                , string pDscDepto
                                , string pDscComplemento
                                , string pCodSetor
                                , string pCodQuadra
                                , string pCodLote
                                , string pCodBairro
                                , string pCodLogradouro
                                , string pNumLogradouro
                                , string pLatitude
                                , string pLongitude
                                , string pTipoGeometria)
        {
            ID = pID;
            NomDepto = pNomDepto;
            NomLogradouro = pNomLogradouro;
            NumTelefone = pNumTelefone;
            DscDepto = pDscDepto;
            DscComplemento = pDscComplemento;
            CodSetor = pCodSetor;
            CodQuadra = pCodQuadra;
            CodLote = pCodLote;
            CodBairro = pCodBairro;
            CodLogradouro = pCodLogradouro;
            NumLogradouro = pNumLogradouro;
            Latitude = pLatitude;
            Longitude = pLongitude;
            TipoGeometria = pTipoGeometria;

        }
        public string ID { get; set; }
        public string NomDepto { get; set; }
        public string NomLogradouro { get; set; }
        public string NumTelefone { get; set; }
        public string DscDepto { get; set; }
        public string DscComplemento { get; set; }
        public string CodSetor { get; set; }
        public string CodQuadra { get; set; }
        public string CodLote { get; set; }
        public string CodBairro { get; set; }
        public string CodLogradouro { get; set; }
        public string NumLogradouro { get; set; }
        public string Latitude { get; set; }
        public string Longitude { get; set; }
        public string TipoGeometria { get; set; }
    }
}