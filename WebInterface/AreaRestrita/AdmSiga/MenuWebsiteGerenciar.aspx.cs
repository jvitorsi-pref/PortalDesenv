using PortalSiga.WebControls;
using System;

namespace WebInterface.AreaRestrita.AdmSiga
{
    public partial class MenuWebsiteGerenciar : PageBase
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                // Define qual permissão é necessária para acessar essa página
                PermissaoNecessaria = "AdminSiga";
            }
        }
    }
}