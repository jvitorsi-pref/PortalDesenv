using PortalSiga.WebControls;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace WebInterface.AreaRestrita
{
    public partial class MenuPlanejamentoUrbano : PageBase
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            // Define qual permissão é necessária para acessar essa página
            PermissaoNecessaria = "SDGEProcessoViabilidade;InserirEadeco;PlanejamentoUrbanoEadeco;PlanejamentoUrbanoDicionario;PlanejamentoUrbanoMobUrbano;PlanejamentoResolucaoCMPU;PlanejamentoUrbanoLegislacao";

            if (!IsPostBack)
            {
                Desabilita();
                ValidaPermissoesHabilita();
            }
        }
        private void Desabilita()
        {
            linkProcessosVRE.Attributes["style"] = "pointer-events: none; opacity: 0.5;";
            linkEadeco.Attributes["style"] = "pointer-events: none; opacity: 0.5;";
            linkDicionario.Attributes["style"] = "pointer-events: none; opacity: 0.5;";
            linkMobUrbano.Attributes["style"] = "pointer-events: none; opacity: 0.5;";
            linkLegislacao.Attributes["style"] = "pointer-events: none; opacity: 0.5;";
            linkResolucoesCMPU.Attributes["style"] = "pointer-events: none; opacity: 0.5;";
        }
        private void ValidaPermissoesHabilita()
        {
            List<string> list2 = SessaoUsuario.PermissoesTelas.Split(';').ToList();

            foreach (var role in list2)
            {
                switch (role)
                {
                    case "SDGEProcessoViabilidade":
                        linkProcessosVRE.Attributes["style"] = "pointer-events: auto; opacity: 1.0;";
                        break;
                    case "PlanejamentoUrbanoEadeco":
                    case "InserirEadeco":
                        linkEadeco.Attributes["style"] = "pointer-events: auto; opacity: 1.0;";
                        break;
                    case "PlanejamentoUrbanoDicionario":
                        linkDicionario.Attributes["style"] = "pointer-events: auto; opacity: 1.0;";
                        break;
                    case "PlanejamentoUrbanoMobUrbano":
                        linkMobUrbano.Attributes["style"] = "pointer-events: auto; opacity: 1.0;";
                        break;
                    case "PlanejamentoUrbanoLegislacao":
                        linkLegislacao.Attributes["style"] = "pointer-events: auto; opacity: 1.0;";
                        break;
                    case "PlanejamentoResolucaoCMPU":
                        linkResolucoesCMPU.Attributes["style"] = "pointer-events: auto; opacity: 1.0;";
                        break;
                }
            }
        }
    }
}