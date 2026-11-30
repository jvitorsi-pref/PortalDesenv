using PortalSiga.WebControls;
using System;

namespace WebInterface.AreaRestrita.Transito
{
    public partial class MenuAcidentes : PageBase
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            // Define qual permissão é necessária para acessar essa página
            PermissaoNecessaria = "TransitoAcidentes";

            if (!IsPostBack)
            {
            }
        }
    }
}