using PortalSiga.WebControls;
using System;

namespace WebInterface.AreaRestrita
{
    public partial class MenuFundoSocial : PageBase
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            PermissaoNecessaria = "FundoSocial";

            if (!IsPostBack)
            {
            }
        }
    }
}