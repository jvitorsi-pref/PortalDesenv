using PortalSiga.WebControls;
using System;

namespace WebInterface.AreaRestrita.Transito.Semaforos
{
    public partial class MenuRelatorios : PageBase
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            // Define qual permissão é necessária para acessar essa página
            PermissaoNecessaria = "TransitoSemaforos;TransitoSemaforosOperacional";

            if (!IsPostBack)
            {
            }
        }
    }
}