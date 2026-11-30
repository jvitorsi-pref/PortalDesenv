using iTextSharp.text;
using iTextSharp.text.pdf;
using PortalSiga.WebControls;
using PortalsSiga.OracleDAL.AreaRestrita.Satrans;
using System;
using System.Data;
using System.IO;
using System.Text;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace WebInterface.AreaRestrita.Satrans.Relatorios
{
    public partial class RelatorioTrolebus : PageBase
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
        protected void ddlSentido_SelectedIndexChanged(object sender, EventArgs e)
        {
            DataTable dt = new ParadaTrolebusDAL().Relatorio(ddlSentido.Text);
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
            DataTable dt4 = new ParadaTrolebusDAL().ComboSentido();
            ddlSentido.DataSource = dt4;
            ddlSentido.DataBind();
            ddlSentido.Items.Insert(0, new System.Web.UI.WebControls.ListItem("Selecione", ""));
        }
    }
}