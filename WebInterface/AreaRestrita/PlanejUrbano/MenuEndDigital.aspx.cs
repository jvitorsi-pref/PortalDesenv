using PortalSiga.WebControls;
using System;

namespace WebInterface.AreaRestrita.PlanejUrbano
{
    public partial class MenuEndDigital : PageBase
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            // Define qual permissão é necessária para acessar essa página
            PermissaoNecessaria = "TecnologiaEndDigital";
        }
    }
}