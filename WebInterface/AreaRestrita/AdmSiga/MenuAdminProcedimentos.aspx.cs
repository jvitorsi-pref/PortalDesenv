using PortalSiga.WebControls;
using System;

namespace WebInterface.AreaRestrita.AdmSiga
{
    public partial class MenuAdminProcedimentos : PageBase
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            // Define qual permissão é necessária para acessar essa página
            PermissaoNecessaria = "AdminSiga";

            if (!IsPostBack)
            {
            }
        }
    }
}