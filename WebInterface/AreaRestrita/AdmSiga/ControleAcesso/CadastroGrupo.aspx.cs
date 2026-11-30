using PortalSiga.Model.AreaRestrita.ControleAcesso;
using PortalSiga.OracleDAL.AreaRestrita.ControleAcesso;
using PortalSiga.WebControls;
using System;
using System.Data;
using System.Web.UI.WebControls;

namespace WebInterface.AreaRestrita.AdmSiga.ControleAcesso
{
    public partial class CadastroGrupo : PageBase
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
                divCadastro.Visible = true;
                divPesquisa.Visible = false;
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
            if (Valida())
            {
                try
                {
                    GrupoInfo Info = new GrupoInfo();
                    Info.Codigo = txtCodigo.Text;
                    Info.Descricao = txtDescricao.Text;

                    bool Existe = new GrupoDAL().Existe(Info.Codigo);

                    if (Existe)
                    {
                        new GrupoDAL().Alterar(Info);
                        ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                        "swalPadrao('Sucesso!', 'Alteração efetuada com sucesso', 'success')", true);
                    }
                    else
                    {
                        new GrupoDAL().Incluir(Info);
                        ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                        "swalPadrao('Sucesso!', 'Inclusão efetuada com sucesso', 'success')", true);
                    }
                    Limpar();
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
            Limpar();
        }
        protected void btnPesquisar_Click(object sender, EventArgs e)
        {
            divCadastro.Visible = false;
            divPesquisa.Visible = true;
            Pesquisar();
        }
        protected void btnExcluir_Click(object sender, EventArgs e)
        {
            if (new GrupoDAL().Existe(txtCodigo.Text))
            {
                try
                {
                    new GrupoDAL().Excluir(txtCodigo.Text);
                    ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                    "swalPadrao('Sucesso!', 'Registro excluído com sucesso', 'success')", true);
                    btnExcluir.Visible = false;
                    Limpar();
                }
                catch (Exception ex)
                {
                    ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                    "swalPadrao('Erro!', 'Erro:" + ex.Message + "', 'error')", true);
                    return;
                }
            }
        }
        private void Limpar()
        {
            txtCodigo.Text = string.Empty;
            txtDescricao.Text = string.Empty;
            txtCodigo.Enabled = true;
            btnExcluir.Visible = false;
            txtCodigo.Focus();
        }
        private void Selecionar()
        {
            GrupoInfo Info = new GrupoDAL().Selecionar(txtCodigo.Text);
            if (Info != null)
            {
                txtCodigo.Text = Info.Codigo;
                txtDescricao.Text = Info.Descricao;
                txtCodigo.Enabled = false;
                btnExcluir.Visible = true;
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
            if (!validador.ValidaTXT(this, txtCodigo, "O código deve ser informado")) return false;
            if (!validador.ValidaTXT(this, txtDescricao, "A descrição deve ser informada")) return false;

            return true;
        }
        protected void btnTabelaDados1_Click(object sender, EventArgs e)
        {
            string acao = hfAcao1.Value;
            string id = hfIdRegistro1.Value;

            if (acao == "select")
            {
                txtCodigo.Text = id;
                Selecionar();
                divCadastro.Visible = true;
                divPesquisa.Visible = false;
            }
        }
        private void Pesquisar()
        {
            rptTabelaDados1.DataSource = null;
            rptTabelaDados1.DataBind();
            
            DataTable dt = new GrupoDAL().Pesquisar("");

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

    }
}