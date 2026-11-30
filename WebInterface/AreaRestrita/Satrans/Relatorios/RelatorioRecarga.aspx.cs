using System.Web;
using System.Web.UI;
using System.IO;
using System.Text;
using iTextSharp.text;
using iTextSharp.text.pdf;
using PortalSiga.WebControls;
using System.Web.UI.WebControls;
using System;
using System.Data;
using PortalSiga.OracleDAL.AreaRestrita.Consultas;
using PortalSiga.OracleDAL.AreaRestrita.Satrans;

namespace WebInterface.AreaRestrita.Satrans
{
    public partial class RelatorioRecarga : PageBase
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            // Define qual permissão é necessária para acessar essa página
            PermissaoNecessaria = "SaTrans";
            //Botão Voltar
            BotaoVoltar.Click += BotaoVoltar_Click;

            if (!IsPostBack)
            {
                divPesquisa.Visible = true;
                divVisualizar.Visible = false;
                CarregarCombo();
            }
        }
        protected void BotaoVoltar_Click(object sender, EventArgs e)
        {
            if (divPesquisa.Visible)
            {
                Response.Redirect("~/AreaRestrita/Satrans/MenuRelatorios.aspx");
            }
            else if (divVisualizar.Visible)
            {
                divPesquisa.Visible = true;
                divVisualizar.Visible = false;
            }
        }
        protected void ddlBairro_SelectedIndexChanged(object sender, EventArgs e)
        {
            DataTable dt;
            if (ddlBairro.SelectedItem.Text != "Selecione")
            {
                dt = new PontosRecargaDAL().Relatorio(ddlBairro.SelectedValue);
            }
            else
            {
                dt = new PontosRecargaDAL().Listar();
            }
            if (dt.Rows.Count > 0)
            {
                rptTabelaDados1.DataSource = dt;
                rptTabelaDados1.DataBind();

                // Atualizar controles de paginação após a pesquisa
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
            DataTable dt1 = new ConsultaBairrosDAL().ComboBairros();
            ddlBairro.DataSource = dt1;
            ddlBairro.DataBind();
            ddlBairro.Items.Insert(0, new System.Web.UI.WebControls.ListItem("Selecione", ""));

        }
        public void descerpag(int n)
        {
            ScriptManager.RegisterStartupScript(this, GetType(), "scrollDown", $"window.scrollBy(0,{n});", true);
        }
    }
}