using PortalSiga.WebControls;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI.WebControls;

namespace WebInterface.AreaRestrita
{
    public partial class MenuTecnologia : PageBase
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            // Define qual permissão é necessária para acessar essa página
            PermissaoNecessaria = "TecnologiaWifiIndoor;TecnologiaGateway;TecnologiaWifiLivre;TecnologiaEndDigital;TecnologiaCameraMonit;TecnologiaFluviometro";

            if (!IsPostBack)
            {
                Desabilita();
                ValidaPermissoesHabilita();
            }
        }
        private void Desabilita()
        {
            linkGateway.Attributes["style"] = "pointer-events: none; opacity: 0.5;";
            linkWifiLivre.Attributes["style"] = "pointer-events: none; opacity: 0.5;";
            linkEndDigital.Attributes["style"] = "pointer-events: none; opacity: 0.5;";
            linkMonitoramento.Attributes["style"] = "pointer-events: none; opacity: 0.5;";
            linkFluviometro.Attributes["style"] = "pointer-events: none; opacity: 0.5;";
            linkWifiIndoor.Attributes["style"] = "pointer-events: none; opacity: 0.5;";
        }
        private void ValidaPermissoesHabilita()
        {
            List<string> list2 = SessaoUsuario.PermissoesTelas.Split(';').ToList();

            foreach (var role in list2)
            {
                switch (role)
                {
                    case "TecnologiaGateway":
                        linkGateway.Attributes["style"] = "pointer-events: auto; opacity: 1.0;";
                        break;
                    case "TecnologiaWifiLivre":
                        linkWifiLivre.Attributes["style"] = "pointer-events: auto; opacity: 1.0;";
                        break;
                    case "TecnologiaWifiIndoor":
                        linkWifiIndoor.Attributes["style"] = "pointer-events: auto; opacity: 1.0;";
                        break;
                    case "TecnologiaEndDigital":
                        linkEndDigital.Attributes["style"] = "pointer-events: auto; opacity: 1.0;";
                        break;
                    case "TecnologiaCameraMonit":
                        linkMonitoramento.Attributes["style"] = "pointer-events: auto; opacity: 1.0;";
                        break;
                    case "TecnologiaFluviometro":
                        linkFluviometro.Attributes["style"] = "pointer-events: auto; opacity: 1.0;";
                        break;
                }
            }
        }
    }
}