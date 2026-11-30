using PortalSiga.WebControls;
using System;
using System.Collections.Generic;
using System.Linq;

namespace WebInterface.AreaRestrita
{
    public partial class MenuDesenvGerEmprego : PageBase
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            // Define qual permissão é necessária para acessar essa página
            PermissaoNecessaria = "SDGEAntenasTelefonia;SDGEShoppingCenters;SDGECorredoresComerciais;SDGEMarcasAssociadas";

            if (!IsPostBack)
            {
                Desabilita();
                ValidaPermissoesHabilita();
            }
        }
        private void Desabilita()
        {
            linkAntenas.Attributes["style"] = "pointer-events: none; opacity: 0.5;";
            linkCorredores.Attributes["style"] = "pointer-events: none; opacity: 0.5;";
            linkShoppingCenters.Attributes["style"] = "pointer-events: none; opacity: 0.5;";
            linkMarcasAssociadas.Attributes["style"] = "pointer-events: none; opacity: 0.5;";
        }
        private void ValidaPermissoesHabilita()
        {
            List<string> list2 = SessaoUsuario.PermissoesTelas.Split(';').ToList();

            foreach (var role in list2)
            {
                switch (role)
                {
                    case "SDGEAntenasTelefonia":
                        linkAntenas.Attributes["style"] = "pointer-events: auto; opacity: 1.0;";
                        break;
                    case "SDGEShoppingCenters":
                        linkShoppingCenters.Attributes["style"] = "pointer-events: auto; opacity: 1.0;";
                        break;
                    case "SDGECorredoresComerciais":
                        linkCorredores.Attributes["style"] = "pointer-events: auto; opacity: 1.0;";
                        break;
                    case "SDGEMarcasAssociadas":
                        linkMarcasAssociadas.Attributes["style"] = "pointer-events: auto; opacity: 1.0;";
                        break;
                }
            }
        }
    }
}