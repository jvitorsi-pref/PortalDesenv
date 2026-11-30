using PortalSiga.Model.AreaRestrita.ControleAcesso;
using PortalSiga.OracleDAL.AreaRestrita.ControleAcesso;
using PortalSiga.WebControls;
using System;
using System.Data;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace WebInterface.AreaRestrita.AdmSiga.ControleAcesso
{
    public partial class CadastroPagina : PageBase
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
                    CanalInfo Info = new CanalInfo();
                    Info.Codigo = txtCodigo.Text;
                    Info.Descricao = txtDescricao.Text;

                    bool Existe = new CanalDAL().Existe(Info.Codigo);

                    if (Existe)
                    {
                        new CanalDAL().Alterar(Info);
                        ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                        "swalPadrao('Sucesso!', 'Alteração efetuada com sucesso', 'success')", true);
                    }
                    else
                    {
                        new CanalDAL().Incluir(Info);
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
            bool Existe = new CanalDAL().Existe(txtCodigo.Text);

            if (Existe)
            {
                try
                {
                    new CanalDAL().Excluir(txtCodigo.Text);
                    ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                    "swalPadrao('Sucesso!', 'Registro excluído com sucesso', 'success')", true);
                    btnExcluir.Visible = false;
                    Limpar();
                }
                catch (Exception ex)
                {
                    string mensagem;

                    if (ex.Message.Contains("ORA-02292"))
                    {
                        mensagem = "Não é possível excluir este canal, pois ele está vinculado a um grupo.";
                    }
                    else
                    {
                        mensagem = "Erro ao excluir o canal.";
                    }

                    // evita quebrar o JS
                    mensagem = mensagem.Replace("'", "").Replace("\r", " ").Replace("\n", " ");

                    ScriptManager.RegisterStartupScript(this, GetType(), "alert",
                        $"swalPadrao('Atenção!', '{mensagem}', 'warning');", true);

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
            CanalInfo Info = new CanalDAL().Selecionar(txtCodigo.Text);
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

            DataTable dt = new CanalDAL().Pesquisar("");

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