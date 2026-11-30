using System;
using System.Data;
using System.Web;
using PortalSiga.WebControls;
using PortalSiga.OracleDAL.AreaRestrita.Website;
using Model.AreaRestrita.Website;
using System.Web.UI.WebControls;
using System.Web.UI;

namespace WebInterface.AreaRestrita.AdmSiga.Website
{
    public partial class GerenciarGlossario : PageBase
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
                divListar.Visible = true;
                divEditar.Visible = false;
                Pesquisar();
            }
        }
        protected void BotaoVoltar_Click(object sender, EventArgs e)
        {
            LimparCampos();
            if (divListar.Visible)
            {
                Response.Redirect("~/AreaRestrita/AdmSiga/MenuWebsiteGerenciar.aspx");
            }
            else if (divEditar.Visible)
            {
                divListar.Visible = true;
                divEditar.Visible = false;
            }
        }
        // Listar //
        protected void btnAdicionar_Click(object sender, EventArgs e)
        {
            txtTipo.Text = "Adicionar";
            divListar.Visible = false;
            divEditar.Visible = true;
            btnAcao.Text = "Adicionar";
            lblTitulo.Text = "Adicionar Glossário";
            ddlDisponivel.Enabled = true;
            txtTitulo.Enabled = true;
            txtDescricao.Enabled = true;
            LimparCampos();
        }
        protected void btnTabelaDados1_Click(object sender, EventArgs e)
        {
            LimparCampos();
            string acao = hfAcao1.Value;
            txtTipo.Text = (acao == "") ? txtTipo.Text : acao;
            string id = hfIdRegistro1.Value;
            txtID.Text = id;

            divListar.Visible = false;
            divEditar.Visible = true;
            GlossarioInfo Info = new GlossarioInfo();

            if (acao == "editar")
            {
                txtTipo.Text = "Atualizar";
                btnAcao.Text = "Atualizar";
                lblTitulo.Text = "Atualizar Glossário";
                Info = new GlossarioDAL().Selecionar(txtID.Text);
                txtTitulo.Text = Info.Titulo;
                txtDescricao.Text = Info.Descricao;
                ddlDisponivel.SelectedIndex = ddlDisponivel.Items.IndexOf(ddlDisponivel.Items.FindByText(Info.Disponivel));
                ddlDisponivel.Enabled = true;
                txtTitulo.Enabled = true;
                txtDescricao.Enabled = true;
            }
            else if (acao == "excluir")
            {
                txtTipo.Text = "Excluir";
                btnAcao.Text = "Excluir";
                lblTitulo.Text = "Excluir Glossário";
                Info = new GlossarioDAL().Selecionar(txtID.Text);
                txtTitulo.Text = Info.Titulo;
                txtDescricao.Text = Info.Descricao;
                ddlDisponivel.SelectedIndex = ddlDisponivel.Items.IndexOf(ddlDisponivel.Items.FindByText(Info.Disponivel));
                ddlDisponivel.Enabled = false;
                txtTitulo.Enabled = false;
                txtDescricao.Enabled = false;
            }
        }
        private void Pesquisar()
        {
            DataTable dt = new GlossarioDAL().Listar();

            if (dt.Rows.Count > 0)
            {
                rptTabelaDados1.DataSource = dt;
                rptTabelaDados1.DataBind();
            }
            else
            {
                ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                "swalPadrao('Atenção!', 'Nenhum registro encontrado.', 'warning')", true);
            }
        }
        // Adicionar-Editar-Excluir //
        protected void btnAcao_Click(object sender, EventArgs e)
        {
            GlossarioInfo Info = new GlossarioInfo();
            switch (txtTipo.Text)
            {
                case "Adicionar":
                    if (Valida())
                    {
                        Info.Titulo = txtTitulo.Text;
                        Info.Descricao = txtDescricao.Text;
                        Info.Disponivel = ddlDisponivel.SelectedItem.Value;
                        new GlossarioDAL().Incluir(Info);
                        ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                        "swalPadrao('Sucesso!', 'Inclusão efetuada com sucesso', 'success')", true);
                        divListar.Visible = true;
                        divEditar.Visible = false;
                        Pesquisar();
                    }
                    break;
                case "Atualizar":
                    if (Valida())
                    {
                        Info.Codigo = txtID.Text;
                        Info.Disponivel = ddlDisponivel.SelectedItem.Value;
                        Info.Titulo = txtTitulo.Text;
                        Info.Descricao = txtDescricao.Text;
                        new GlossarioDAL().Alterar(Info);
                        ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                        "swalPadrao('Sucesso!', 'Alteração efetuada com sucesso', 'success')", true);
                        divListar.Visible = true;
                        divEditar.Visible = false;
                        Pesquisar();
                    }
                    break;
                case "Excluir":
                    new GlossarioDAL().Excluir(txtID.Text);
                    ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                    "swalPadrao('Sucesso!', 'Exclusão efetuada com sucesso', 'success')", true);
                    divListar.Visible = true;
                    divEditar.Visible = false;
                    Pesquisar();
                    break;
            }
        }
        private bool Valida()
        {
            Validacao validador = new Validacao();
            if (!validador.ValidaTXT(this, txtTitulo, "O Termo/Palavra deve ser informado")) return false;
            if (!validador.ValidaTXT(this, txtDescricao, "A descrição deve ser informada")) return false;
            if (!validador.ValidaDDL(this, ddlDisponivel, "O tipo de disponibilidade deve ser selecionado")) return false;

            return true;
        }
        private void LimparCampos()
        {
            txtTitulo.Text = string.Empty;
            txtDescricao.Text = string.Empty;
            ddlDisponivel.SelectedIndex = -1;
        }
        protected void rptTabelaDados1_ItemDataBound(object sender, RepeaterItemEventArgs e)
        {
            if (e.Item.ItemType == ListItemType.Item || e.Item.ItemType == ListItemType.AlternatingItem)
            {
                string status = DataBinder.Eval(e.Item.DataItem, "IND_DESTAQUE").ToString();

                Image imgStatus = (Image)e.Item.FindControl("imgStatus");

                // Define a imagem e a dica de texto com base no valor de "status"
                if (status == "SIM")
                {
                    imgStatus.ImageUrl = "~/Includes/Icones/ico_Aprovado.png";
                    imgStatus.ToolTip = "Sim";
                }
                else
                {
                    imgStatus.ImageUrl = "~/Includes/Icones/ico_Reprovado.png";
                    imgStatus.ToolTip = "Não";
                }
            }
        }
    }
}