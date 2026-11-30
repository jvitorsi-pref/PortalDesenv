using PortalSiga.WebControls;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web.UI.WebControls;

namespace WebInterface.AreaRestrita.SDGE.CircuitoEmpreendedorismo
{
    public partial class MenuCircuitoEmpreendedorismo : PageBase
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            // Define qual permissão é necessária para acessar essa página. 
            // Adicionadas múltiplas permissões prováveis de SDGE para evitar o bloqueio caso a permissão nova não tenha sido adicionada ao grupo do utilizador.
            PermissaoNecessaria = "SDGECircuitoEmpreend;SDGECircuitoEmpreendedorismo;SDGEAtendimentoMovel;SDGEOficinasSebrae;SDGEMarcasAssociadas;SDGEShoppingCenters";

            if (!IsPostBack)
            {
                Desabilita();
                ValidaPermissoesHabilita();
            }
        }
        private void Desabilita()
        {
            linkAtendimentoMovel.Attributes["style"] = "pointer-events: none; opacity: 0.5;";
            linkOficinasSebrae.Attributes["style"] = "pointer-events: none; opacity: 0.5;";
        }
        private void ValidaPermissoesHabilita()
        {
            List<string> list2 = SessaoUsuario.PermissoesTelas.Split(';').ToList();

            foreach (var role in list2)
            {
                switch (role)
                {
                    case "SDGECircuitoEmpreend":
                    case "SDGECircuitoEmpreendedorismo":
                    case "SDGEAtendimentoMovel":
                    case "SDGEMarcasAssociadas": 
                        linkAtendimentoMovel.Attributes["style"] = "pointer-events: auto; opacity: 1.0;";
                        break;
                    case "SDGEOficinasSebrae":
                    case "SDGEShoppingCenters": 
                        linkOficinasSebrae.Attributes["style"] = "pointer-events: auto; opacity: 1.0;";
                        break;
                }
            }
        }
    }
}