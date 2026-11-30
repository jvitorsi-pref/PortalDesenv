using PortalSiga.OracleDAL.AreaRestrita.Metadados;
using PortalSiga.WebControls;
using System;
using System.Data;
using System.Web;
using System.Web.UI.WebControls;

namespace WebInterface.AreaRestrita.AdmSiga.Metadados
{
    public partial class VincularViewSubView : PageBase
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            // Define qual permissão é necessária para acessar essa página
            PermissaoNecessaria = "AdminSiga";
            //Botão Voltar
            BotaoVoltar.Click += BotaoVoltar_Click;
            btnTabelaDados1.Attributes["data-clientid"] = btnTabelaDados1.ClientID;

            if (!IsPostBack)
            {
                ddlView.Enabled = true;
                ddlSubView.Enabled = false;
                CarregaCombo();

                divListar.Visible = true;
                divCadastrar.Visible = false;
            }
        }
        protected void BotaoVoltar_Click(object sender, EventArgs e)
        {
            if (divCadastrar.Visible)
            {
                divListar.Visible = true;
                divCadastrar.Visible = false;
            }
            else
            {
                Response.Redirect("~/AreaRestrita/AdmSiga/MenuAdminMetadados.aspx");
            }
        }
        protected void ddlView_SelectedIndexChanged(object sender, EventArgs e)
        {
            divCombo1.Visible = true;
            divCombo2.Visible = true;

            //ddlView.Enabled = false;
            DataTable dt = new MetadadoViewDAL().ComboMetaViews();
            ddlSubView.DataSource = dt;
            ddlSubView.DataBind();
            ddlSubView.Items.Insert(0, new ListItem("Selecione", ""));

            PesquisarRelacional();
        }
        private void PesquisarRelacional()
        {
            DataTable dt1 = new MetadadoSubViewDAL().Pesquisar(ddlView.SelectedItem.Value);
            if (dt1.Rows.Count > 0)
            {
                gdvDadosRelacional.DataSource = dt1;
                gdvDadosRelacional.DataBind();
                divRelacional.Visible = true;
            }
            else
            {
                gdvDadosRelacional.DataSource = null;
                gdvDadosRelacional.DataBind();
                divRelacional.Visible = false;
            }
        }
        protected void btnIncluir_Click(object sender, EventArgs e)
        {
            int existe = new MetadadoSubViewDAL().ExisteSubView(ddlSubView.SelectedItem.Text);

            if (existe > 0)
            {
                ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                    "swalPadrao('Atenção!', 'Esta subview já está vinculada a um metadados.', 'warning')", true);
            }
            else
            {
                try
                {
                    new MetadadoSubViewDAL().Incluir(ddlView.SelectedItem.Value, ddlSubView.SelectedItem.Text);
                    PesquisarRelacional();
                    ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                        "swalPadrao('Sucesso!', 'Inclusão efetuada com sucesso.', 'success')", true);
                }
                catch (Exception ex)
                {
                    ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                        "swalPadrao('Erro!', 'Erro:" + ex.Message + "', 'error')", true);
                    return;
                }
            }
        }
        protected void btnLimpar_Click(object sender, EventArgs e)
        {
            ddlView.Enabled = true;
            ddlSubView.Enabled = false;
            CarregaCombo();
            divListar.Visible = true;
            divCadastrar.Visible = false;
            gdvDadosRelacional.DataSource = null;
            gdvDadosRelacional.DataBind();
            divRelacional.Visible = false;
            btnIncluir.Visible = false;
            btnLimpar.Visible = false;
        }
        private void CarregaCombo()
        {
            DataTable dt = new MetadadoSubViewDAL().ComboIdMetadView();
            ddlView.DataSource = dt;
            ddlView.DataBind();
            ddlView.Items.Insert(0, new ListItem("Selecione", ""));
            ddlSubView.Enabled = true;

            ddlViewListar.DataSource = dt;
            ddlViewListar.DataBind();
            ddlViewListar.Items.Insert(0, new ListItem("Selecione", ""));
        }
        protected void btnTabelaDados1_Click(object sender, EventArgs e)
        {
            string acao = hfAcao1.Value;
            string id = hfIdRegistro1.Value;

            if (acao == "excluir")
            {
                new MetadadoSubViewDAL().Excluir(id);
                Pesquisar();
                ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                    "swalPadrao('Sucesso!', 'Excluído com sucesso.', 'success')", true);
            }
        }
        protected void ddlViewListar_SelectedIndexChanged(object sender, EventArgs e)
        {
            Pesquisar();
        }
        private void Pesquisar()
        {
            DataTable dt1 = new MetadadoSubViewDAL().Pesquisar(ddlViewListar.SelectedItem.Value);
            if (dt1.Rows.Count > 0)
            {
                rptTabelaDados1.DataSource = dt1;
                rptTabelaDados1.DataBind();
            }
        }
        protected void btnAdicionar_Click(object sender, EventArgs e)
        {
            divListar.Visible = false;
            divCadastrar.Visible = true;
            divCombo1.Visible = true;
            divCombo2.Visible = false;
            gdvDadosRelacional.DataSource = null;
            gdvDadosRelacional.DataBind();
            divRelacional.Visible = false;
            btnIncluir.Visible = false;
            btnLimpar.Visible = false;
        }
        protected void ddlSubView_SelectedIndexChanged(object sender, EventArgs e)
        {
            btnIncluir.Visible = true;
            btnLimpar.Visible = true;
        }
    }
}