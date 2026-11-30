using PortalSiga.WebControls;
using System;
using System.Data;
using PortalSiga.OracleDAL.AreaRestrita.Website;
using PortalSiga.Model.AreaRestrita.Website;
using System.Web.UI.WebControls;
using System.Web.UI;

namespace WebInterface.AreaRestrita.AdmSiga.Website
{
    public partial class GerenciarBiblioteca : PageBase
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
                CarregaCombo();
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
        private void CarregaCombo()
        {
            DataTable dt = new BibliotecaDAL().ComboTema();
            ddlTema.DataSource = dt;
            ddlTema.DataBind();
            ddlTema.Items.Insert(0, new ListItem("Selecione", ""));
        }
        // Listar //
        protected void btnTabelaDados1_Click(object sender, EventArgs e)
        {
            string acao = hfAcao1.Value;
            txtTipo.Text = (acao == "") ? txtTipo.Text : acao;
            string id = hfIdRegistro1.Value;
            txtID.Text = id;

            divListar.Visible = false;
            divEditar.Visible = true;
            txtID.Text = id;

            BibliotecaInfo Info = new BibliotecaInfo();

            if (acao == "editar")
            {
                txtTipo.Text = "Atualizar";
                Info = new BibliotecaDAL().Selecionar(txtID.Text);
                txtTitulo.Text = Info.Titulo;
                txtUrl.Text = Info.Url;
                ddlDisponivel.SelectedIndex = ddlDisponivel.Items.IndexOf(ddlDisponivel.Items.FindByText(Info.Disponivel));
                ddlTema.SelectedIndex = ddlTema.Items.IndexOf(ddlTema.Items.FindByValue(Info.CodTema));
                txtTitulo.Enabled = true;
                txtUrl.Enabled = true;
                ddlDisponivel.Enabled = true;
                ddlTema.Enabled = true;
                btnAcao.Text = "Atualizar";
                lblTitulo.Text = "Atualizar Biblioteca";
            }
            else if (acao == "excluir")
            {
                txtTipo.Text = "Excluir";
                Info = new BibliotecaDAL().Selecionar(txtID.Text);
                txtTitulo.Text = Info.Titulo;
                txtUrl.Text = Info.Url;
                ddlDisponivel.SelectedIndex = ddlDisponivel.Items.IndexOf(ddlDisponivel.Items.FindByText(Info.Disponivel));
                ddlTema.SelectedIndex = ddlTema.Items.IndexOf(ddlTema.Items.FindByValue(Info.CodTema));
                txtTitulo.Enabled = false;
                txtUrl.Enabled = false;
                ddlDisponivel.Enabled = false;
                ddlTema.Enabled = false;
                btnAcao.Text = "Excluir";
                lblTitulo.Text = "Excluir Biblioteca";
            }
        }
        protected void btnAdicionar_Click(object sender, EventArgs e)
        {
            txtTipo.Text = "Adicionar";
            divListar.Visible = false;
            divEditar.Visible = true;
            btnAcao.Text = "Adicionar";
            lblTitulo.Text = "Adicionar Biblioteca";
            txtTitulo.Enabled = true;
            txtUrl.Enabled = true;
            ddlDisponivel.Enabled = true;
            ddlTema.Enabled = true;
            LimparCampos();
        }
        private void Pesquisar()
        {
            DataTable dt = new BibliotecaDAL().Listar();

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
            BibliotecaInfo Info = new BibliotecaInfo();
            switch (txtTipo.Text)
            {
                case "Adicionar":
                    if (Valida())
                    {
                        Info.Titulo = txtTitulo.Text;
                        Info.Url = txtUrl.Text;
                        Info.Disponivel = ddlDisponivel.SelectedItem.Value;
                        Info.CodTema = ddlTema.SelectedItem.Value;
                        new BibliotecaDAL().Incluir(Info);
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
                        Info.Titulo = txtTitulo.Text;
                        Info.Url = txtUrl.Text;
                        Info.Disponivel = ddlDisponivel.SelectedItem.Value;
                        Info.CodTema = ddlTema.SelectedItem.Value;
                        new BibliotecaDAL().Alterar(Info);
                        ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                        "swalPadrao('Sucesso!', 'Alteração efetuada com sucesso', 'success')", true);
                        divListar.Visible = true;
                        divEditar.Visible = false;
                        Pesquisar();
                    }
                    break;
                case "Excluir":
                    new BibliotecaDAL().Excluir(txtID.Text);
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
            if (!validador.ValidaTXT(this, txtTitulo, "O título deve ser informado")) return false;
            if (!validador.ValidaTXT(this, txtUrl, "A URL deve ser informada")) return false;
            if (!validador.ValidaDDL(this, ddlDisponivel, "O tipo de disponibilidade deve ser selecionado")) return false;
            if (!validador.ValidaDDL(this, ddlTema, "O tipo de tema deve ser selecionado")) return false;

            return true;
        }
        private void LimparCampos()
        {
            txtTitulo.Text = string.Empty;
            txtUrl.Text = string.Empty;
            ddlDisponivel.SelectedIndex = -1;
            ddlTema.SelectedIndex = -1;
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