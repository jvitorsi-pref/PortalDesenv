using PortalSiga.WebControls;
using System;

namespace WebInterface.AreaRestrita
{
    public partial class MenuDefis : PageBase
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            // Define qual permissão é necessária para acessar essa página
            PermissaoNecessaria = "Defis";

            if (!IsPostBack)
            {
            }
        }
    }
}