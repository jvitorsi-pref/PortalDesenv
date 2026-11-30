using PortalSiga.WebControls;
using System;

namespace WebInterface.AreaRestrita
{
    public partial class MenuCadastroFiscal : PageBase
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            // Define qual permissão é necessária para acessar essa página
            PermissaoNecessaria = "CadastroFiscal";

            if (!IsPostBack)
            {
            }
        }
    }
}