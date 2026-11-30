using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace PortalSiga.Model.AreaRestrita.FundoSocial
{
    public class EntidadeInfo
    {

        public EntidadeInfo() { }

        public EntidadeInfo(
            string pId
            ,string pNomEntidade
            ,string pCodLog
            ,string pNumLog
            ,string pNomLog
            ,string pCodBairro
            ,string pNomBairro
            ,string pIndPublico
            ,string pCodCategoria
            ,string pDscCategoria
            ,string pLatitude
            ,string pLongitude
            ,string pCepDigital)
        {
            ID = pId;
            NomEntidade = pNomEntidade;
            CodLog = pCodLog;
            NumLog = pNumLog;
            NomLog = pNomLog;
            CodBairro = pCodBairro;
            NomBairro = pNomBairro;
            IndPublico = pIndPublico;
            CodCategoria = pCodCategoria;
            DscCategoria = pDscCategoria;
            Latitude = pLatitude;
            Longitude = pLongitude;
            CepDigital = pCepDigital;
        }

        public string ID { get; set; }
        public string NomEntidade { get; set; }
        public string CodLog { get; set; }
        public string NumLog { get; set; }
        public string NomLog { get; set; }
        public string CodBairro { get; set; }
        public string NomBairro { get; set; }
        public string IndPublico { get; set; }
        public string CodCategoria { get; set; }
        public string DscCategoria { get; set; }
        public string Latitude { get; set; }
        public string Longitude { get; set; }
        public string CepDigital { get; set; }
    }
}