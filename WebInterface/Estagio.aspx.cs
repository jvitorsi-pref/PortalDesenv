using PortalSiga.WebControls;
using System;

namespace WebInterface
{
    public partial class Estagio : PageBase
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if(!IsPostBack)
            {
                divInfo.Visible = true;
                divGeral.Visible = false;
                divPlanejamento.Visible = false;
                divTecnologia.Visible = false;
            }
        }
        protected void btnCadastrar_Click(object sender, EventArgs e)
        {
            divInfo.Visible = false;
            divGeral.Visible = true;
        }
        protected void ddlArea_SelectedIndexChanged(object sender, EventArgs e)
        {
            if(ddlArea.SelectedItem.Value == "Tecnologia")
            {
                divTecnologia.Visible = true;
                divTecnologia.Focus();
            }
            else if (ddlArea.SelectedItem.Value == "Planejamento")
            {
                divPlanejamento.Visible = true;
            }
            else
            {
                divPlanejamento.Visible = false;
                divTecnologia.Visible = false;
            }
        }
        protected void btnSalvarTI_Click(object sender, EventArgs e)
        {

        }
        protected void btnSalvarPU_Click(object sender, EventArgs e)
        {

        }
    }
}