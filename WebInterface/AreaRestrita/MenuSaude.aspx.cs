using PortalSiga.WebControls;
using System;

namespace WebInterface.AreaRestrita
{
    public partial class MenuSaude : PageBase
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            // Define qual permissão é necessária para acessar essa página
            PermissaoNecessaria = "Saude";

            if (!IsPostBack)
            {
            }
        }
    }
}