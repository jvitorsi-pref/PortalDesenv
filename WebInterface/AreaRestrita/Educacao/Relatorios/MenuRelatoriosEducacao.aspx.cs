using System;
using PortalSiga.WebControls;

namespace WebInterface.AreaRestrita.Educacao.Relatorios
{
    public partial class MenuRelatoriosEducacao : PageBase
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            // Define qual permissão é necessária para acessar essa página
            PermissaoNecessaria = "Educacao";

            if (!IsPostBack)
            {
            }
        }
    }
}