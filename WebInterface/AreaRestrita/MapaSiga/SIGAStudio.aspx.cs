using PortalSiga.WebControls;
using System;

namespace WebInterface.AreaRestrita.MapaSiga
{
    public partial class SIGAStudio : PageBase
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                string pUser = SessaoUsuario.LoginUsuario;
                txtUser.Text = pUser.Split('@')[0].ToString();
            }
        }
    }
}