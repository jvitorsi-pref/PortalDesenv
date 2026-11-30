using PortalSiga.WebControls;
using System;
using System.Data;
using PortalSiga.OracleDAL.AreaRestrita.Metadados;
using PortalSiga.Model.AreaRestrita.Metadados;
using System.Web.UI;

namespace WebInterface.AreaRestrita.AdmSiga.Metadados
{
    public partial class IdiomaMetadadoListar : PageBase
    {
        // =-Padrão-= //
        protected void Page_Load(object sender, EventArgs e)
        {
            // Define qual permissão é necessária para acessar essa página
            PermissaoNecessaria = "AdminSiga";
            //Botão Voltar
            BotaoVoltar.Click += BotaoVoltar_Click;
            btnTabelaDados1.Attributes["data-clientid"] = btnTabelaDados1.ClientID;

            if (!IsPostBack)
            {
                CarregarGrid();
                divEditar.Visible = false;
                lblTitulo.Text = "Idioma Metadado";
            }
        }
        protected void BotaoVoltar_Click(object sender, EventArgs e)
        {
            if (divListar.Visible)
            {
                Response.Redirect("~/AreaRestrita/AdmSiga/MenuAdminMetadadosAux.aspx");
                return;
            }

            if (divEditar.Visible)
            {
                CarregarGrid();
                lblTitulo.Text = "Idioma Metadado";
                divEditar.Visible = false;
                divListar.Visible = true;
                btnAcao.Visible = false;
            }
        }
        private void LimparCampos()
        {
            txtID.Text = string.Empty;
            txtIdioma.Text = string.Empty;

            txtIdioma.Enabled = true;

        }
        private bool Valida()
        {
            Validacao validador = new Validacao();
            if (!validador.ValidaTXT(this, txtIdioma, "O idioma deve ser informado.")) return false;

            return true;
        }
        
        // =-Tabela-= //
        private void CarregarGrid()
        {
            DataTable dt = new IdiomaMetadadoDAL().Listar();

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
        protected void btnTabelaDados1_Click(object sender, EventArgs e)
        {
            LimparCampos();
            txtTipo.Text = hfAcao1.Value;
            txtID.Text = hfIdRegistro1.Value;

            divListar.Visible = false;
            divEditar.Visible = true;
            IdiomaMetadadoInfo Info = new IdiomaMetadadoDAL().Selecionar(txtID.Text);
            txtIdioma.Text = Info.Idioma;

            switch (txtTipo.Text)
            {
                case "editar":
                    btnAcao.Text = "Atualizar";
                    btnConfirmar.Visible = false;
                    lblTitulo.Text = "Atualizar";
                    btnAcao.Visible = true;
                    break;

                case "excluir":
                    ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                       "swalPadrao('Atenção!', 'Verifique os Dados Antes de Prosseguir', 'warning')", true);
                    btnAcao.Visible = false;
                    btnConfirmar.Visible = true;
                    lblTitulo.Text = "Excluir";
                    txtIdioma.Enabled = false;
                    break;
            }
            ScriptManager.RegisterStartupScript(this, GetType(), "esconderLoading", "esconderLoading();", true);
        }

        // =-Deletar-= //
        protected void btnExcluir_Click(object sender, EventArgs e)
        {
            string hdhConfirmacao = txtConfirmacao.Value;
            if (hdhConfirmacao == "Sim")
            {
                Deletar();
            }
            else if (hdhConfirmacao == "Nao")
            {

                NaoDeletou();
            }
        }
        private void Deletar()
        {
            ClientScript.RegisterClientScriptBlock(GetType(), "alert",
            "swalPadrao('Sucesso!', 'Exclusão Efetuada com sucesso', 'success')", true);
            new IdiomaMetadadoDAL().Excluir(txtID.Text);
            btnAcao.Visible = false;
            lblTitulo.Text = "Idioma Metadado";
            divListar.Visible = true;
            divEditar.Visible = false;
            CarregarGrid();
            ScriptManager.RegisterStartupScript(this, GetType(), "esconderLoading", "esconderLoading();", true);
        }
        private void NaoDeletou()
        {
            ClientScript.RegisterClientScriptBlock(GetType(), "alert",
            "swalPadrao('Cancelado', 'Seu item está seguro :)', 'info');", true);
            lblTitulo.Text = "Idioma Metadado";
            divListar.Visible = true;
            divEditar.Visible = false;
            btnAcao.Visible = false;
            CarregarGrid();
            ScriptManager.RegisterStartupScript(this, GetType(), "esconderLoading", "esconderLoading();", true);
        }
        
        // =-Botões-= //
        protected void btnAdicionar_Click(object sender, EventArgs e)
        {
            txtTipo.Text = "adicionar";
            divListar.Visible = false;
            divEditar.Visible = true;
            btnConfirmar.Visible = false;
            btnAcao.Visible = true;
            btnAcao.Text = "Adicionar";
            lblTitulo.Text = "Adicionar";
            LimparCampos();

        }
        protected void btnAcao_Click(object sender, EventArgs e)
        {
            if (!Valida()) return;
            IdiomaMetadadoInfo Info = new IdiomaMetadadoInfo();
            Info.Codigo = txtID.Text;
            Info.Idioma = txtIdioma.Text;

            switch (txtTipo.Text)
            {
                case "adicionar":
                    new IdiomaMetadadoDAL().Incluir(Info);
                    ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                    "swalPadrao('Sucesso!', 'Inclusão efetuada com sucesso', 'success')", true);
                    break;
                case "editar":
                    new IdiomaMetadadoDAL().Alterar(Info);
                    ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                    "swalPadrao('Sucesso!', 'Alteração efetuada com sucesso', 'success')", true);
                    break;
            }
            lblTitulo.Text = "Idioma Metadado";
            divListar.Visible = true;
            divEditar.Visible = false;
            btnAcao.Visible = false;
            CarregarGrid();
            ScriptManager.RegisterStartupScript(this, GetType(), "esconderLoading", "esconderLoading();", true);
        }
    }
}