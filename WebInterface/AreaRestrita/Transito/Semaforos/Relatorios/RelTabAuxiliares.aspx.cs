using PortalSiga.OracleDAL.AreaRestrita.Transito;
using PortalSiga.WebControls;
using System;
using System.Data;
using System.Web.UI.WebControls;

namespace WebInterface.AreaRestrita.Transito.Semaforos.Relatorios
{
    public partial class RelTabAuxiliares : PageBase
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            // Define qual permissão é necessária para acessar essa página
            PermissaoNecessaria = "TransitoSemaforos;TransitoSemaforosOperacional";
            //Botão Voltar
            BotaoVoltar.Click += BotaoVoltar_Click;

            if (!IsPostBack)
            {
                LimparCampos();
                divPesquisar.Visible = true;
                divVisualizar.Visible = false;
                divBotao.Visible = false;
            }
        }
        protected void BotaoVoltar_Click(object sender, EventArgs e)
        {
            if (divVisualizar.Visible)
            {
                LimparCampos();
            }
            else
            {
                Response.Redirect("~/AreaRestrita/Transito/Semaforos/MenuRelatorios.aspx");
            }
        }
        protected void ddlTabelas_SelectedIndexChanged(object sender, EventArgs e)
        {
            txt_Tpo_Tabela.Text = ddlTabelas.SelectedItem.Value;
            Pesquisar();
            divVisualizar.Visible = true;
            divBotao.Visible = true;
            ddlTabelas.Enabled = false;
        }
        protected void btnLimpar_Click(object sender, EventArgs e)
        {
            LimparCampos();
        }
        private void LimparCampos()
        {
            txt_Tpo_Tabela.Text = string.Empty;
            txt_Tpo_Tabela.Enabled = false;
            ddlTabelas.Enabled = true;
            ddlTabelas.SelectedValue = "-1";
            divVisualizar.Visible = false;
            divBotao.Visible = false;
        }
        private void Pesquisar()
        {
            
            DataTable dtTabela = new SemaforoTabAuxDAL().Listar(txt_Tpo_Tabela.Text);
            if (dtTabela.Rows.Count > 0)
            {
                rptTabelaDados1.DataSource = dtTabela;
                rptTabelaDados1.DataBind();
            }
            else
            {
                rptTabelaDados1.DataSource = null;
                rptTabelaDados1.DataBind();
                ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                "swalPadrao('Atenção!', 'Nenhum registro encontrado.', 'warning')", true);
            }

        }
    }
}