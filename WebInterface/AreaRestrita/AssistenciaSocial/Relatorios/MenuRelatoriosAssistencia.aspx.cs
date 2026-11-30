using System;
using PortalSiga.WebControls;

namespace WebInterface.AreaRestrita.AssistenciaSocial.Relatorios
{
    public partial class MenuRelatoriosAssistencia : PageBase
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            // Define qual permissão é necessária para acessar essa página
            PermissaoNecessaria = "AssistenciaSocial";

            if (!IsPostBack)
            {
            }
        }
    }
}