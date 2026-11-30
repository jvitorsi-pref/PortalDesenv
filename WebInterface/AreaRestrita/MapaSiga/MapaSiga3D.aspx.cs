using PortalSiga.WebControls;
using System;

namespace WebInterface.AreaRestrita.MapaSiga
{
    public partial class MapaSiga3D : PageBase
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            // Define qual permissão é necessária para acessar essa página
            PermissaoNecessaria = "MapaSiga3D";
            if (!IsPostBack)
            {

            }
        }
    }
}