using PortalSiga.WebControls;
using System;

namespace WebInterface.AreaRestrita.PlanejUrbano
{
    public partial class MenuDicionario : PageBase
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            // Define qual permissão é necessária para acessar essa página
            PermissaoNecessaria = "PlanejamentoUrbanoDicionario";

            if (!IsPostBack)
            {
            }
        }
    }
}