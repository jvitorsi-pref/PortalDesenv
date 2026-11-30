using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace PortalSiga.Model.AreaRestrita.Funeraria
{
    public class CemiterioInfo
    {
        public CemiterioInfo()
        {
        }
        public CemiterioInfo(string pID
                    , string pNomCemiterio
                    , string pNomPopular
                    , string pDscEndereco
                    , string pNumTelefone
                    , string pTipCemiterio
                    , string pDscHorario
                    , string pDscEmail
                    , string pCodBairro
                    , string pCodLogradouro
                    , string pNumLogradouro
                    , string pDscLatitude
                    , string pDscLongitude
                    , string pNomLogradouro
                    , string pTpoGeometria
                
            )
        {
            ID = pID;
            NomCemiterio = pNomCemiterio;
            NomPopular = pNomPopular;
            DscEndereco = pDscEndereco;
            NumTelefone = pNumTelefone;
            TipCemiterio = pTipCemiterio;
            DscHorario = pDscHorario;
            DscEmail = pDscEmail;
            CodBairro = pCodBairro;
            CodLogradouro = pCodLogradouro;
            NumLogradouro = pNumLogradouro;
            DscLatitude = pDscLatitude;
            DscLongitude = pDscLongitude;
            NomLogradouro = pNomLogradouro;
            TpoGeometria = pTpoGeometria;

        }
        public string ID { get; set; }
        public string NomCemiterio { get; set; }
        public string NomPopular { get; set; }
        public string DscEndereco { get; set; }
        public string NumTelefone { get; set; }
        public string TipCemiterio {get;set;}
        public string DscHorario { get; set; }
        public string DscEmail { get; set; }
        public string CodBairro { get; set; }
        public string CodLogradouro { get; set; }
        public string NumLogradouro { get; set; }
        public string DscLatitude { get; set; }
        public string DscLongitude { get; set; }
        public string NomLogradouro { get; set; }
        public string TpoGeometria { get; set; }
    }
}