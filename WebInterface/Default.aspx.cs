using System;
using System.Data;
using PortalSiga.OracleDAL.AreaRestrita.Website;
using PortalSiga.WebControls;

namespace WebInterface
{
    public partial class Default : PageBase
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            //int i = 1;
            string stringNoticias = string.Empty;
            string stringNoticias2 = string.Empty;
            DataTable dt = new NoticiasDAL().ListarUltimas10Noticias();
            repeaterNoticias.DataSource = dt;
            repeaterNoticias.DataBind();
        }
    }
}