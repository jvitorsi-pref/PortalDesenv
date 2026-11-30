using iTextSharp.text;
using iTextSharp.text.pdf;
using PortalSiga.OracleDAL.AreaRestrita.Consultas;
using PortalSiga.OracleDAL.AreaRestrita.Satrans;
using PortalSiga.WebControls;
using System;
using System.Data;
using System.IO;
using System.Text;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace WebInterface.AreaRestrita.Satrans.Relatorios
{
    public partial class RelatorioTaxi : PageBase
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            // Define qual permissão é necessária para acessar essa página
            PermissaoNecessaria = "SaTrans";
            //Botão Voltar
            BotaoVoltar.Click += BotaoVoltar_Click;

            if (!IsPostBack)
            {
                divListar.Visible = true;
                divVisualizar.Visible = false;
                CarregarCombo();
            }
        }
        protected void BotaoVoltar_Click(object sender, EventArgs e)
        {
            if (divListar.Visible)
            {
                Response.Redirect("~/AreaRestrita/Satrans/MenuRelatorios.aspx");
            }
            else if (divVisualizar.Visible)
            {
                divListar.Visible = true;
                divVisualizar.Visible = false;
            }
        }
        protected void ddlBairros_SelectedIndexChanged(object sender, EventArgs e)
        {
            DataTable dt;

            if (ddlBairros.SelectedItem.Text == "Selecione")
            {
                dt = new PontosTaxiDAL().Listar();
            }
            else
            {
                dt = new PontosTaxiDAL().Relatorio(ddlBairros.SelectedItem.Text);
            }

            if (dt.Rows.Count > 0)
            {
                rptTabelaDados1.DataSource = dt;
                rptTabelaDados1.DataBind();
                divVisualizar.Visible = true;
            }
            else
            {
                ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                "swalPadrao('Atenção!', 'Nenhum registro encontrado.', 'warning')", true);
                divVisualizar.Visible = false;
            }
        }
        private void CarregarCombo()
        {
            DataTable dt4 = new ConsultaBairrosDAL().ComboBairros();
            ddlBairros.DataSource = dt4;
            ddlBairros.DataBind();
            ddlBairros.Items.Insert(0, new System.Web.UI.WebControls.ListItem("Selecione", ""));
        }
        public void descerpag(int n)
        {
            ScriptManager.RegisterStartupScript(this, GetType(), "scrollDown", $"window.scrollBy(0,{n});", true);
        }
    }
}