using iTextSharp.text.pdf;
using PortalSiga.OracleDAL.AreaRestrita.Satrans;
using System;
using System.Data;
using System.Web;
using System.Web.UI;
using System.IO;
using System.Text;
using iTextSharp.text;
using PortalSiga.WebControls;
using System.Web.UI.WebControls;

namespace WebInterface.AreaRestrita.Satrans.Relatorios
{
    public partial class RelatoriosOnibus1 : PageBase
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
        private void CarregarCombo()
        {
            DataTable dt1 = new PontosOnibusDAL().ComboModelos();
            ddlModelo.DataSource = dt1;
            ddlModelo.DataBind();
            ddlModelo.Items.Insert(0, new System.Web.UI.WebControls.ListItem("Selecione", ""));

            DataTable dt2 = new PontosOnibusDAL().ComboLinhas();
            ddlLinhas.DataSource = dt2;
            ddlLinhas.DataBind();
            ddlLinhas.Items.Insert(0, new System.Web.UI.WebControls.ListItem("Selecione", ""));

        }
        public void descerpag(int n)
        {
            ScriptManager.RegisterStartupScript(this, GetType(), "scrollDown", $"window.scrollBy(0,{n});", true);
        }

        protected void btnPesquisar_Click(object sender, EventArgs e)
        {
            string campoLinha = ddlLinhas.SelectedItem.Text == "Selecione" ? null : ddlLinhas.SelectedItem.Text;
            string campoModelo = ddlModelo.SelectedItem.Text == "Selecione" ? null : ddlModelo.SelectedItem.Text;

            DataTable dt;
            if (campoLinha == null && campoModelo == null)
            {
                dt = new PontosOnibusDAL().Listar();
            }
            else
            {
                dt = new PontosOnibusDAL().Relatorio(campoLinha, campoModelo);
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
            ScriptManager.RegisterStartupScript(this, GetType(), "esconderLoading", "esconderLoading();", true);
        }
    }
}