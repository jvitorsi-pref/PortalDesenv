using PortalSiga.WebControls;
using System;

namespace WebInterface.AreaRestrita.MapaSiga
{
    public partial class MapaComparativo : PageBase
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                string pUser = SessaoUsuario.LoginUsuario;
                if (string.IsNullOrEmpty(pUser))
                {
                    Response.Redirect("~/AreaRestrita/Login.aspx");
                    return;
                }
                txtUser.Text = pUser.Split('@')[0].ToString();
            }
        }
    }
}
