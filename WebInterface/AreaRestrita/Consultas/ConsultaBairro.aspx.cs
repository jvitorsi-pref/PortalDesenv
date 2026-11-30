using PortalSiga.OracleDAL.AreaRestrita.Consultas;
using PortalSiga.WebControls;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace WebInterface.AreaRestrita.Consultas
{
    public partial class ConsultaBairro : PageBase
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                divResultado.Visible = false;
                btnLimpar.Visible = false;
                CarregarBairros();
                ScriptManager.RegisterStartupScript(this, GetType(), "esconderLoading", "esconderLoading();", true);
            }
        }

        private void CarregarBairros()
        {
            DataTable dt1 = new ConsultaBairrosDAL().ComboBairros();
            ddlBairro.DataSource = dt1;
            ddlBairro.DataBind();
            ddlBairro.Items.Insert(0, new ListItem("Selecione", "-1"));
        }

        protected void ddlBairro_SelectedIndexChanged(object sender, EventArgs e)
        {
            if(ddlBairro.SelectedValue == "-1")
            {
                ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                        "swalPadrao('Atenção!', 'Selecione um bairro.', 'warning');", true);

                btnLimpar_Click(sender, e);
                return;
            }

            lblCodBairro.Text = ddlBairro.SelectedValue;
            DataTable dtDados = new ConsultaBairrosDAL().DadosBairro(lblCodBairro.Text);
            lblNumPopulacao.Text = dtDados.Rows[0]["NUM_POPULACAO"].ToString() + " habitantes";
            lblNumArea.Text = dtDados.Rows[0]["AREA_M2_FORMATADA"].ToString() + " M² / " + dtDados.Rows[0]["AREA_KM2"].ToString() + " KM²";
            divResultado.Visible = true;
            btnLimpar.Visible = true;
            ScriptManager.RegisterStartupScript(this, GetType(), "esconderLoading", "esconderLoading();", true);
        }

        protected void btnLimpar_Click(object sender, EventArgs e)
        {
            ddlBairro.SelectedValue = "-1";
            lblCodBairro.Text = string.Empty;
            lblNumPopulacao.Text = string.Empty;
            lblNumArea.Text = string.Empty;

            btnLimpar.Visible = false;
            divResultado.Visible = false;
        }
    }
}