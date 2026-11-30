using PortalSiga.WebControls;
using System;

namespace WebInterface.AreaRestrita
{
    public partial class MenuEsporte : PageBase
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            // Define qual permissão é necessária para acessar essa página
            PermissaoNecessaria = "Esporte";

            if (!IsPostBack)
            {
            }
        }
    }
}