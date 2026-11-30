using PortalSiga.WebControls;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace WebInterface.AreaRestrita.Transito.Sinalizacao.Horizontal
{
    public partial class MenuHorizontal : PageBase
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