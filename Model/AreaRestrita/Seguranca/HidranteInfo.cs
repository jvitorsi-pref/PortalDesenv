using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace PortalSiga.Model.AreaRestrita.Seguranca
{
    public class HidranteInfo
    {
        public HidranteInfo()
        {

        }

        public HidranteInfo(string pId
                            , string pDscFormulario
                            , string pIdTipo
                            , string pNomLogradouro
                            , string pIdEstacao
                            , string pDscHistorico
                            , string pCodLogradouro
                            , string pNumLogradouro
                            , string pDscLatitude
                            , string pDscLongitude
                            , string pTpoGeometria)
        {
            Id = pId;
            DscFormulario = pDscFormulario;
            IdTipo = pIdTipo;
            IdEstacao = pIdEstacao;
            DscHistorico = pDscHistorico;
            CodLogradouro = pCodLogradouro;
            NomLogradouro = pNomLogradouro;
            NumLogradouro = pNumLogradouro;
            DscLatitude = pDscLatitude;
            DscLongitude = pDscLongitude;
            TpoGeometria = pTpoGeometria;
        }

        public string Id { get; set; }
        public string DscFormulario { get; set; }
        public string IdTipo { get; set; }
        public string IdEstacao { get; set; }
        public string DscHistorico { get; set; }
        public string CodLogradouro { get; set; }
        public string NomLogradouro { get; set; }
        public string NumLogradouro { get; set; }
        public string DscLatitude { get; set; }
        public string DscLongitude { get; set; }
        public string TpoGeometria { get; set; }
    }
}