using PortalSiga.WebControls;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace WebInterface.AreaRestrita.PlanejUrbano
{
    public partial class MenuEadeco : PageBase
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            // Define qual permissão é necessária para acessar essa página
            PermissaoNecessaria = "InserirEadeco;PlanejamentoUrbanoEadeco";

            if (!IsPostBack)
            {
                Desabilita();
                ValidaPermissoesHabilita();
            }
        }
        private void Desabilita()
        {
            linkGerenciarEadeco.Attributes["style"] = "pointer-events: none; opacity: 0.5;";
            linkInserirEadeco.Attributes["style"] = "pointer-events: none; opacity: 0.5;";
        }
        private void ValidaPermissoesHabilita()
        {
            List<string> list2 = SessaoUsuario.PermissoesTelas.Split(';').ToList();

            foreach (var role in list2)
            {
                switch (role)
                {
                    case "PlanejamentoUrbanoEadeco":
                        linkGerenciarEadeco.Attributes["style"] = "pointer-events: auto; opacity: 1.0;";
                        linkInserirEadeco.Attributes["style"] = "pointer-events: auto; opacity: 1.0;";
                        break;
                    case "InserirEadeco":
                        linkInserirEadeco.Attributes["style"] = "pointer-events: auto; opacity: 1.0;";
                        break;
                }
            }
        }
    }
}