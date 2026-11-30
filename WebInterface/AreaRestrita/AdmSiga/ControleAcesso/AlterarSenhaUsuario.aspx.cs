using PortalSiga.Model.AreaRestrita.ControleAcesso;
using PortalSiga.OracleDAL.AreaRestrita.ControleAcesso;
using PortalSiga.WebControls;
using System;
using System.Data;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace WebInterface.AreaRestrita.AdmSiga.ControleAcesso
{
    public partial class AlterarSenhaUsuario : PageBase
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
                divPesquisa.Visible = true;
                divUsuario.Visible = false;
                Pesquisar();
            }
        }
        protected void BotaoVoltar_Click(object sender, EventArgs e)
        {
            if (divPesquisa.Visible)
            {
                Response.Redirect("~/AreaRestrita/AdmSiga/MenuControleAcesso.aspx");
            }
            else if (divUsuario.Visible)
            {
                divPesquisa.Visible = true;
                divUsuario.Visible = false;
            }
        }
        protected void btnAlterarSenha_Click(object sender, EventArgs e)
        {
            UsuariosInfo usuario = new UsuariosInfo();
            usuario.Nome = txtNomeUsuario.Text;
            usuario.Email = txtEmail.Text;
            usuario.UsrBanco = txtUsrBanco.Text;
            usuario.Ativo = ddlAtivo.SelectedItem.Value;

            try
            {
                new UsuariosDAL().AlterarSenhaParaUsuario(usuario.Email, usuario.UsrBanco);
                ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                    "swalPadrao('Sucesso!', 'Nova senha é prefeitura', 'success')", true);
            }
            catch (Exception ex)
            {
                ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                    "swalPadrao('Atenção!', 'Erro ao gerar nova senha.<br />Erro: " + ex.ToString() + "', 'error')", true);

                new EnvioEmail().EnviarmailErro_ParaGeo(SessaoUsuario.LoginUsuario, SessaoUsuario.NomeUsuario
                              , "Página: WebInterface.AreaRestrita.AdmSiga.ControleAcesso.AlterarSenhaUsuario<br />Usuário: " + usuario.Nome + "<br />Erro: " + ex.Message);
            }
        }
        protected void btnTabelaDados1_Click(object sender, EventArgs e)
        {
            string acao = hfAcao1.Value;
            string id = hfIdRegistro1.Value;

            if (acao == "select")
            {
                divPesquisa.Visible = false;
                divUsuario.Visible = true;
                txtEmail.Text = id;
                Selecionar();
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
        private void Selecionar()
        {
            UsuariosInfo Info = new UsuariosDAL().Selecionar(txtEmail.Text);
            if (Info != null)
            {
                txtNomeUsuario.Text = Info.Nome;
                txtEmail.Text = Info.Email;
                txtUsrBanco.Text = Info.UsrBanco;
                ddlAtivo.SelectedIndex = ddlAtivo.Items.IndexOf(ddlAtivo.Items.FindByValue(Info.Ativo));
            }
            else
            {
                ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                "swalPadrao('Atenção!', 'Nenhum registro encontrado.', 'warning')", true);
            }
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


    }
}