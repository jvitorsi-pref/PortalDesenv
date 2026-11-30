using PortalSiga.Model.AreaRestrita.ControleAcesso;
using PortalSiga.OracleDAL.AreaRestrita.ControleAcesso;
using PortalSiga.WebControls;
using System;
using System.Data;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace WebInterface.AreaRestrita.AdmSiga.ControleAcesso
{
    public partial class CadastroUsuario : PageBase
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
                lblEditar.Text = "N";
                divCadastro.Visible = true;
                divPesquisa.Visible = false;
                ddlAtivo.SelectedIndex = ddlAtivo.Items.IndexOf(ddlAtivo.Items.FindByValue("S"));
            }
        }
        protected void BotaoVoltar_Click(object sender, EventArgs e)
        {
            if (divCadastro.Visible)
            {
                Response.Redirect("~/AreaRestrita/AdmSiga/MenuControleAcesso.aspx");
            }
            else if (divPesquisa.Visible)
            {
                divCadastro.Visible = true;
                divPesquisa.Visible = false;
            }
        }
        protected void btnGravar_Click(object sender, EventArgs e)
        {
            if(Valida())
            {
                UsuariosInfo usuario = new UsuariosInfo();
                usuario.Nome = txtNomeUsuario.Text;
                usuario.Email = txtEmail.Text;
                usuario.UsrBanco = txtUsrBanco.Text;
                usuario.Ativo = ddlAtivo.SelectedItem.Value;

                bool Existe = new UsuariosDAL().Existe(usuario.Email);

                if (Existe)
                {
                    if (lblEditar.Text == "S")
                    {
                        new UsuariosDAL().Alterar(usuario);
                        ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                        "swalPadrao('Sucesso!', 'Alteração efetuada com sucesso', 'success')", true);
                    }
                    else
                    {
                        ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                        "swalPadrao('Atenção!', 'Usuário já existe, faça a edição', 'warning')", true);
                    }
                }
                else
                {
                    new UsuariosDAL().Incluir(usuario);
                    ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                    "swalPadrao('Sucesso!', 'Inclusão efetuada com sucesso', 'success')", true);
                }
                Limpar();
            }
        }
        protected void btnLimpar_Click(object sender, EventArgs e)
        {
            Limpar();
        }
        protected void btnPesquisar_Click(object sender, EventArgs e)
        {
            LimparCampos();
            divCadastro.Visible = false;
            divPesquisa.Visible = true;
            Pesquisar();
        }
        private void Limpar()
        {
            lblEditar.Text = "N";
            txtNomeUsuario.Text = string.Empty;
            txtEmail.Text = string.Empty;
            txtUsrBanco.Text = string.Empty;
            ddlAtivo.SelectedIndex = ddlAtivo.Items.IndexOf(ddlAtivo.Items.FindByValue("S"));
            txtNomeUsuario.Focus();
        }
        private void Selecionar()
        {
            UsuariosInfo Info = new UsuariosDAL().Selecionar(txtEmail.Text);
            if (Info != null)
            {
                txtNomeUsuario.Text = Info.Nome;
                txtEmail.Text = Info.Email;
                txtUsrBanco.Text = Info.UsrBanco;
                ddlAtivo.SelectedIndex = ddlAtivo.Items.IndexOf(ddlAtivo.Items.FindByValue(Info.Ativo));
                if (SessaoUsuario.LoginUsuario == "fptoller@santoandre.sp.gov.br")
                {
                    if (txtEmail.Text != "")
                    {
                        UsuariosInfo usuario = new UsuariosDAL().ConsultaAcesso(txtEmail.Text);
                        Security sec = new Security();
                        lblSenha.Text = sec.DecryptString(usuario.Senha);
                        lblSenha.Visible = true;
                    }
                }
                else
                {
                    lblSenha.Visible = false;
                }
            }
            else
            {
                ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                "swalPadrao('Atenção!', 'Nenhum registro encontrado.', 'warning')", true);
            }
        }
        private bool Valida()
        {
            Validacao validador = new Validacao();
            if (!validador.ValidaTXT(this, txtNomeUsuario, "O nome deve ser informado")) return false;
            if (!validador.ValidaEMAIL(this, txtEmail, "Informe um e-mail válido")) return false;

            if (!txtEmail.Text.EndsWith("@santoandre.sp.gov.br", StringComparison.OrdinalIgnoreCase) &&
                    !txtEmail.Text.EndsWith("@semasa.sp.gov.br", StringComparison.OrdinalIgnoreCase) &&
                    !txtEmail.Text.EndsWith("@craisa.com.br", StringComparison.OrdinalIgnoreCase) &&
                    !txtEmail.Text.EndsWith("@sfmsa.sp.gov.br", StringComparison.OrdinalIgnoreCase) &&
                    !txtEmail.Text.EndsWith("@emhap.com.br", StringComparison.OrdinalIgnoreCase))
            {
                ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                "Swal.fire('Atenção!', 'E-mail não é de nenhum dos domínios permitidos: @santoandre.sp.gov.br, @semasa.sp.gov.br, @craisa.com.br, @sfmsa.sp.gov.br.', 'warning')", true);
                return false;
            }
            if (!validador.ValidaDDL(this, ddlAtivo, "Selecione se o usuário está ativo ou não")) return false;

            return true;
        }
        protected void btnTabelaDados1_Click(object sender, EventArgs e)
        {
            string acao = hfAcao1.Value;
            string id = hfIdRegistro1.Value;

            if (acao == "select")
            {
                txtEmail.Text = id;
                Selecionar();
                lblEditar.Text = "S";
                divCadastro.Visible = true;
                divPesquisa.Visible = false;
            }
        }
        private void LimparCampos()
        {
            lblEditar.Text = "N";
        }
        private void Pesquisar()
        {
            rptTabelaDados1.DataSource = null;
            rptTabelaDados1.DataBind();
            
            DataTable dtUsuarios = new UsuariosDAL().Pesquisar("");

            if (dtUsuarios.Rows.Count > 0)
            {
                rptTabelaDados1.DataSource = dtUsuarios;
                rptTabelaDados1.DataBind();
            }
            else
            {
                ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                "swalPadrao('Atenção!', 'Nenhum registro encontrado.', 'warning')", true);
            }
        }
        protected void rptTabelaDados1_ItemDataBound(object sender, RepeaterItemEventArgs e)
        {
            if (e.Item.ItemType == ListItemType.Item || e.Item.ItemType == ListItemType.AlternatingItem)
            {
                string status = DataBinder.Eval(e.Item.DataItem, "SITUAÇÃO").ToString();

                Image imgStatus = (Image)e.Item.FindControl("imgStatus");

                // Define a imagem e a dica de texto com base no valor de "status"
                if (status == "ATIVO")
                {
                    imgStatus.ImageUrl = "~/Includes/Icones/ico_Aprovado.png";
                    imgStatus.ToolTip = "Ativo";
                }
                else
                {
                    imgStatus.ImageUrl = "~/Includes/Icones/ico_Reprovado.png";
                    imgStatus.ToolTip = "Inativo";
                }
            }
        }
        protected void Msg1_Click(object sender, ImageClickEventArgs e)
        {
            string Mensagem = "Coloque o usuário apenas se já foi criado no banco de dados do Oracle.";
            Mensagem += "<br />Caso contrário, <b>deixe em branco</b>.";

            ClientScript.RegisterClientScriptBlock(GetType(), "alert",
            "swalPadrao('Informação!', '" + Mensagem + "', 'info')", true);
        }
    }
}