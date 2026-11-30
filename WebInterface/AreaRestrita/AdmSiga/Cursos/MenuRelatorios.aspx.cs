using PortalSiga.WebControls;
using System;

namespace WebInterface.AreaRestrita.AdmSiga.Cursos
{
    public partial class MenuRelatorios : PageBase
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