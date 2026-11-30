using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace PortalSiga.Model.AreaRestrita.Cultura
{
    public class BustoEstatuaOutrosInfo
    {
        public BustoEstatuaOutrosInfo()
        {
        }

        public BustoEstatuaOutrosInfo(string pID
                              , string pTxtDscDenominacao
                              , string pTxtDscLogradouro
                              , string pTxtNumLogradouro
                              , string pCodBairro  
                              , string pTxtDscInformacao
                              , string pTxtDscTipo
                              , string pTxtDscAutor
                              , string pDscAcesso
                              , string pTxtCodSetor
                              , string pTxtCodQuadra
                              , string pTxtCodLote
                              , string pTxtDscLink
                              , string pTxtDscLatitude
                              , string pTxtDscLongitude
                              , string pTpoGeometria)
        {
            ID = pID;
            DscDenominacao = pTxtDscDenominacao;
            DscLogradouro = pTxtDscLogradouro;
            NumLogradouro = pTxtNumLogradouro;
            CodBairro = pCodBairro; 
            DscInformacao = pTxtDscInformacao;
            DscTipo = pTxtDscTipo;
            DscAutor = pTxtDscAutor;
            DscAcesso = pDscAcesso;
            CodSetor = pTxtCodSetor;
            CodQuadra = pTxtCodQuadra;
            CodLote = pTxtCodLote;
            DscLink = pTxtDscLink;
            DscLatitude = pTxtDscLatitude;
            DscLongitude = pTxtDscLongitude;
            TpoGeometria = pTpoGeometria;
        }

        public string ID { get; set; }
        public string DscDenominacao { get; set; }
        public string DscLogradouro { get; set; }
        public string NumLogradouro { get; set; }
        public string CodBairro { get; set; }
        public string DscInformacao { get; set; }
        public string DscTipo { get; set; }
        public string DscAutor { get; set; }
        public string DscAcesso { get; set; }
        public string CodSetor { get; set; }
        public string CodQuadra { get; set; }
        public string CodLote { get; set; }
        public string DscLink { get; set; }
        public string DscLatitude { get; set; }
        public string DscLongitude { get; set; }
        public string TpoGeometria { get; set; }


    }
}