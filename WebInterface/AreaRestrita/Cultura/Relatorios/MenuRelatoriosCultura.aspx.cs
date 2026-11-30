using System;
using PortalSiga.WebControls;

namespace WebInterface.AreaRestrita.Cultura.Relatorios
{
    public partial class MenuRelatoriosCultura : PageBase
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            // Define qual permissão é necessária para acessar essa página
            PermissaoNecessaria = "Cultura";

            if (!IsPostBack)
            {
            }
        }
    }
}