using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace PortalSiga.Model.AreaRestrita.Transito
{
    public class HorizontalTabAuxInfo
    {
        public HorizontalTabAuxInfo()
        {
        }
        public HorizontalTabAuxInfo(string pCodigo
                                , string pNome)

        {
            Codigo = pCodigo;
            Nome = pNome;
        }
        public string Codigo { get; set; }
        public string Nome { get; set; }
    }
}