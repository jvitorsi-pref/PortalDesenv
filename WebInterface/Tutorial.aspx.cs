using System;
using System.Data;
using PortalSiga.OracleDAL.AreaRestrita.Website;
using PortalSiga.WebControls;

namespace WebInterface
{
    public partial class Tutorial : PageBase
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            string strTutoriais = string.Empty;
            DataTable dt = new TutorialDAL().Listar();

            if (dt.Rows.Count > 0)
            {
                DataView dvTutorial = new DataView(dt);
                dvTutorial.RowFilter = "IND_DESTAQUE = 'SIM'";
                rpTutoriais.DataSource = dvTutorial;
                rpTutoriais.DataBind();
            }
            else
            {
                ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                "swalPadrao('Atenção!', 'Nenhum registro encontrado.', 'warning')", true);
            }
        }
    }
}