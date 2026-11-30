using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace PortalSiga.Model.AreaRestrita.SDGE
{
    public class AtendimentoMovelInfo
    {
        public AtendimentoMovelInfo()
        {

        }
        public AtendimentoMovelInfo(  string pId
                                    , string pCodLogradouro
                                    , string pNumLogradouro
                                    , string pNomLogradouro
                                    , string pDscLocal
                                    , string pCodBairro
                                    , string pDscModo
                                    , string pLinkFoto
                                    , string pLatitude
                                    , string pLongitude
                                    , string pDscEvento
                                    , string pNumInscritos
                                    , string pNumParticipantes
                                    , string pDataEvento
                                    , string pIndCancelado
                                    , string pLinkPortal
                                    , string pTpoGeometria)
        {
            Id = pId;
            CodLogradouro = pCodLogradouro;
            NumLogradouro = pNumLogradouro;
            NomLogradouro = pNomLogradouro;
            DscLocal = pDscLocal;
            CodBairro = pCodBairro;
            DscModo = pDscModo;
            LinkFoto = pLinkFoto;
            Latitude = pLatitude;
            Longitude = pLongitude;
            DscEvento = pDscEvento;
            NumInscritos = pNumInscritos;
            NumParticipantes = pNumParticipantes;
            DataEvento = pDataEvento;
            IndCancelado = pIndCancelado;
            LinkPortal = pLinkPortal;
            TpoGeometria = pTpoGeometria;

        }
        public string Id { get; set; }
        public string CodLogradouro { get; set; }
        public string NumLogradouro { get; set; }
        public string NomLogradouro { get; set; }
        public string DscLocal { get; set; }
        public string CodBairro { get; set; }
        public string DscModo { get; set; }
        public string LinkFoto { get; set; }
        public string Latitude { get; set; }
        public string Longitude { get; set; }
        public string DscEvento { get; set; }
        public string NumInscritos { get; set; }
        public string NumParticipantes { get; set; }
        public string DataEvento { get; set; }
        public string IndCancelado { get; set; }
        public string LinkPortal { get; set; }
        public string TpoGeometria { get; set; }
    }
}