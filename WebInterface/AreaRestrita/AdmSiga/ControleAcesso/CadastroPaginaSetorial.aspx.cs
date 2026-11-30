using PortalSiga.Model.AreaRestrita.ControleAcesso;
using PortalSiga.OracleDAL.AreaRestrita.ControleAcesso;
using PortalSiga.WebControls;
using System;
using System.Data;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace WebInterface.AreaRestrita.AdmSiga.ControleAcesso
{
    public partial class CadastroPaginaSetorial : PageBase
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
                CarregarCombo();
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
        private void CarregarCombo()
        {
            DataTable dtLista = new CanalDAL().ComboPaginaMapa();
            lstPagina.DataSource = dtLista;
            lstPagina.DataBind();
            lstPagina.Items.Insert(0, new ListItem("Selecione", ""));
        }
        protected void btnGravar_Click(object sender, EventArgs e)
        {
            if (Valida())
            {
                try
                {
                    UrlPagInfo Info = new UrlPagInfo();
                    Info.Codigo = lstPagina.SelectedValue;
                    Info.Descricao = txtDescricao.Text;

                    bool Existe = new UrlPagDAL().Existe(Info.Codigo);

                    if (Existe)
                    {
                        new UrlPagDAL().Alterar(Info);
                        ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                        "swalPadrao('Sucesso!', 'Alteração efetuada com sucesso', 'success')", true);
                    }
                    else
                    {
                        new UrlPagDAL().Incluir(Info);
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
            bool Existe = new UrlPagDAL().Existe(lstPagina.SelectedValue);

            if (Existe)
            {
                try
                {
                    new UrlPagDAL().Excluir(lstPagina.SelectedValue);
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
            lstPagina.SelectedItem.Text = "Selecione";
            txtDescricao.Text = string.Empty;
            lstPagina.Enabled = true;
            btnExcluir.Visible = false;
            lstPagina.Focus();
        }
        private void Selecionar()
        {
            UrlPagInfo Info = new UrlPagDAL().Selecionar(lstPagina.SelectedItem.Text);
            if (Info != null)
            {
                lstPagina.SelectedIndex = lstPagina.Items.IndexOf(lstPagina.Items.FindByValue(Info.Codigo));
                txtDescricao.Text = Info.Descricao;
                lstPagina.Enabled = false;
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
            if (lstPagina.SelectedItem.Value == string.Empty)
            {
                ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                "swalPadrao('Atenção!', 'Página deve ser selecionada.', 'warning')", true);
                return false;
            }
            if (txtDescricao.Text == string.Empty)
            {
                ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                "swalPadrao('Atenção!', 'Url deve ser informada.', 'warning')", true);
                return false;
            }
            return true;
        }
        protected void btnTabelaDados1_Click(object sender, EventArgs e)
        {
            string acao = hfAcao1.Value;
            string id = hfIdRegistro1.Value;

            if (acao == "select")
            {
                lstPagina.SelectedItem.Text = id;
                Selecionar();
                divCadastro.Visible = true;
                divPesquisa.Visible = false;
            }
        }
        private void Pesquisar()
        {
            rptTabelaDados1.DataSource = null;
            rptTabelaDados1.DataBind();
            
            DataTable dt = new UrlPagDAL().Pesquisar("");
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
        protected void lstPagina_SelectedIndexChanged(object sender, EventArgs e)
        {
            Selecionar();
        }
    }
}