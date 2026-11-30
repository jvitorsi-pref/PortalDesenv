using PortalSiga.Model.AreaRestrita.AdmSiga.GGI;
using PortalSiga.OracleDAL.AreaRestrita.AdmSiga.GGI;
using PortalSiga.WebControls;
using System;
using System.Data;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;

namespace WebInterface.AreaRestrita.AdmSiga.GGI
{
    public partial class NomeadosGGI : PageBase
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            // Define qual permissão é necessária para acessar essa página
            PermissaoNecessaria = "AdminSiga";
            //Botão Voltar
            BotaoVoltar.Click += BotaoVoltar_Click;
            rptNomeacoes.ItemDataBound += rptNomeacoes_ItemDataBound;

            if (!IsPostBack)
            {
                divListar.Visible = true;
                divEditar.Visible = false;
                CarregaCombo();
                Pesquisar();
            }
        }
        protected void BotaoVoltar_Click(object sender, EventArgs e)
        {
            if (divListar.Visible)
            {
                Response.Redirect("~/AreaRestrita/AdmSiga/MenuAdminGGI.aspx");
            }
            else if (divEditar.Visible)
            {
                divListar.Visible = true;
                divEditar.Visible = false;
            }
        }
        private void CarregaCombo()
        {
            DataTable dt = new GGINomeacaoDAL().ComboSecretarias();
            ddlSecretaria.DataSource = dt;
            ddlSecretaria.DataBind();
            ddlSecretaria.Items.Insert(0, new ListItem("Selecione", ""));
        }
        private void LimparCampos()
        {
            ddlSecretaria.SelectedIndex = -1;
            txtNomSecretario.Text = string.Empty;
            txtNomNomeado.Text = string.Empty;
            txtEmailNomeado.Text = string.Empty;
            ddlTpoRepresentante.SelectedIndex = -1;
            txtDataNomeacao.Text = string.Empty;
            txtDataRevogacao.Text = string.Empty;
        }
        protected void btnAdicionar_Click(object sender, EventArgs e)
        {
            txtTipo.Text = "adicionar";
            hfAcao.Value = "adicionar";
            hfIdRegistro.Value = ""; // novo registro, sem ID ainda
            divListar.Visible = false;
            divEditar.Visible = true;
            btnAcao.Text = "Adicionar";
            lblTitulo.Text = "Adicionar Nomeação";
            txtDataRevogacao.Enabled = false;
            LimparCampos();
        }
        private void Pesquisar()
        {
            DataTable dt = chkAtual.Checked ? new GGINomeacaoDAL().ListarAtivos() : new GGINomeacaoDAL().Listar();

            if (dt.Rows.Count > 0)
            {
                rptNomeacoes.DataSource = dt;
                rptNomeacoes.DataBind();
            }
            else
            {
                ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                    "swalPadrao('Atenção!', 'Nenhum registro encontrado.', 'warning')", true);
            }
        }
        protected void btnAcao_Click(object sender, EventArgs e)
        {
            string acao = hfAcao.Value;
            Validacao validador = new Validacao();
            GGINomeacaoInfo Info = new GGINomeacaoInfo();
            Info.Id = hfIdRegistro.Value;// txtID.Text;
            Info.NomSecretaria = ddlSecretaria.SelectedItem.Value;
            Info.NomSecretario = txtNomSecretario.Text;
            Info.DtaNomeacao = txtDataNomeacao.Text;
            Info.NomNomeado = txtNomNomeado.Text;
            Info.DscEmailNomeado = txtEmailNomeado.Text;
            Info.DtaRevogacao = txtDataRevogacao.Text;
            Info.TpoRepresentante = ddlTpoRepresentante.SelectedItem.Value;
            Info.DscTelefone = txtTelefone.Text;

            switch (acao)
            {
                case "adicionar":
                    if (Valida())
                    {
                        new GGINomeacaoDAL().Incluir(Info);
                        ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                        "swalPadrao('Sucesso!', 'Inclusão efetuada com sucesso', 'success')", true);
                    }
                    break;
                case "editar":
                    if (Valida())
                    {
                        new GGINomeacaoDAL().Alterar(Info);
                        ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                        "swalPadrao('Sucesso!', 'Alteração efetuada com sucesso', 'success')", true);
                    }
                    break;
                case "revogar":
                    if (!validador.ValidaTXT(this, txtDataRevogacao, "A data de revogação deve ser informada")) return;
                    new GGINomeacaoDAL().Revogar(txtID.Text, txtDataRevogacao.Text);
                    ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                    "swalPadrao('Sucesso!', 'Nomeação revogada com sucesso', 'success')", true);
                    break;
            }
            divListar.Visible = true;
            divEditar.Visible = false;
            Pesquisar();
        }
        private bool Valida()
        {
            Validacao validador = new Validacao();
            if (!validador.ValidaTXT(this, txtNomSecretario, "Nome do secretario(a) deve ser informado")) return false;
            if (!validador.ValidaTXT(this, txtNomNomeado, "O nome do nomeado(a) deve ser informado")) return false;
            if (!validador.ValidaTXT(this, txtEmailNomeado, "O Email do nomeado(a) deve ser informado")) return false;
            if (!validador.ValidaTXT(this, txtDataNomeacao, "Data de nomeação deve ser informada")) return false;
            if (!validador.ValidaDDL(this, ddlSecretaria, "Secretaria deve ser informada")) return false;
            if (!validador.ValidaDDL(this, ddlTpoRepresentante, "Tipo de representação deve ser informado")) return false;
            return true;
        }
        protected void chkAtual_CheckedChanged(object sender, EventArgs e)
        {
            Pesquisar();
            ScriptManager.RegisterStartupScript(this, GetType(), "esconderLoading", "esconderLoading();", true);
        }
        protected void btnCarregar_Click(object sender, EventArgs e)
        {
            string acao = hfAcao.Value;
            string id = hfIdRegistro.Value;

            LimparCampos();

            divListar.Visible = false;
            divEditar.Visible = true;
            txtID.Text = id;

            GGINomeacaoInfo Info = new GGINomeacaoDAL().Selecionar(id);

            ddlSecretaria.SelectedIndex = ddlSecretaria.Items.IndexOf(ddlSecretaria.Items.FindByText(Info.NomSecretaria));
            txtNomSecretario.Text = Info.NomSecretario;
            txtNomNomeado.Text = Info.NomNomeado;
            txtEmailNomeado.Text = Info.DscEmailNomeado;
            ddlTpoRepresentante.SelectedIndex = ddlTpoRepresentante.Items.IndexOf(ddlTpoRepresentante.Items.FindByText(Info.TpoRepresentante));
            txtDataNomeacao.Text = Info.DtaNomeacao;
            txtDataRevogacao.Text = Info.DtaRevogacao;
            txtTelefone.Text = Info.DscTelefone;

            if (acao == "editar")
            {
                txtTipo.Text = "editar";
                btnAcao.Text = "Atualizar";
                lblTitulo.Text = "Atualizar Nomeação";
                txtDataRevogacao.Enabled = false;
            }
            else if (acao == "revogar")
            {
                txtTipo.Text = "revogar";
                btnAcao.Text = "Revogar";
                lblTitulo.Text = "Revogar Nomeação";
                txtDataRevogacao.Enabled = true;
            }
        }
        protected void rptNomeacoes_ItemDataBound(object sender, RepeaterItemEventArgs e)
        {
            if (e.Item.ItemType == ListItemType.Item || e.Item.ItemType == ListItemType.AlternatingItem)
            {
                DataRowView row = (DataRowView)e.Item.DataItem;

                var imgRevogar = (HtmlImage)e.Item.FindControl("imgRevogar");

                if (row["DTA_REVOGACAO"] != DBNull.Value && !string.IsNullOrWhiteSpace(row["DTA_REVOGACAO"].ToString()))
                {
                    imgRevogar.Visible = false;
                }
            }
        }
    }
}