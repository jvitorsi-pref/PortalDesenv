using PortalSiga.WebControls;
using System;

namespace WebInterface.AreaRestrita.Transito.Sinalizacao
{
    public partial class TravessiaElevada : PageBase
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            // Define qual permissão é necessária para acessar essa página
            PermissaoNecessaria = "TransitoSinalizacao";

            if (!IsPostBack)
            {
            }
        }
    }
}