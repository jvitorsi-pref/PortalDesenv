using PortalSiga.WebControls;
using System;

namespace WebInterface.AreaRestrita.Seguranca
{
    public partial class MenuPoliciaMilitar : PageBase
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            // Define qual permissão é necessária para acessar essa página
            PermissaoNecessaria = "Seguranca";

            if (!IsPostBack)
            {
            }
        }
    }
}