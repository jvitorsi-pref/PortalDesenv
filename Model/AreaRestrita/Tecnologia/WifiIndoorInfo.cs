using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace PortalSiga.Model.AreaRestrita.Tecnologia
{
    public class WifiIndoorInfo
    {
        public string Id { get; set; }

        public string TotalAparelho { get; set; }
        public string TotalAparelhoOn { get; set; }
        public string TotalAparelhoOff { get; set; }

        public string CodLogradouro { get; set; }
        public string NumLogradouro { get; set; }
        public string CodBairro { get; set; }

        public string TpoLocal { get; set; }
        public string NomLocal { get; set; }

        public string DscLatitude { get; set; }
        public string DscLongitude { get; set; }

        public string TpoEquipamento { get; set; }

        public string TpoGeometria { get; set; }

        public WifiIndoorInfo()
        {
        }
        public WifiIndoorInfo(
            string id,
            string totalAparelho,
            string totalAparelhoOn,
            string totalAparelhoOff,
            string codLogradouro,
            string numLogradouro,
            string codBairro,
            string tpoLocal,
            string nomLocal,
            string dscLatitude,
            string dscLongitude,
            string tpoEquipamento)
        {
            Id = id;
            TotalAparelho = totalAparelho;
            TotalAparelhoOn = totalAparelhoOn;
            TotalAparelhoOff = totalAparelhoOff;
            CodLogradouro = codLogradouro;
            NumLogradouro = numLogradouro;
            CodBairro = codBairro;
            TpoLocal = tpoLocal;
            NomLocal = nomLocal;
            DscLatitude = dscLatitude;
            DscLongitude = dscLongitude;
            TpoEquipamento = tpoEquipamento;
        }
    }
}