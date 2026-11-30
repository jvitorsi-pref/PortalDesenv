using PortalSiga.WebControls;
using System;
using System.Data;
using PortalSiga.OracleDAL.AreaRestrita.Metadados;
using PortalSiga.Model.AreaRestrita.Metadados;
using System.Web.UI;

namespace WebInterface.AreaRestrita.AdmSiga.Metadados
{
    public partial class CategoriasTematicasListar : PageBase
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
                lblTitulo.Text = "Categorias Temáticas";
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
                lblTitulo.Text = "Categorias Temáticas";
                divEditar.Visible = false;
                divListar.Visible = true;
                btnAcao.Visible = false;
            }
        }
        private void LimparCampos()
        {
            txtID.Text = string.Empty;
            txtCategoria.Text = string.Empty;
            txtSigla.Text = string.Empty;

            txtCategoria.Enabled = true;
            txtSigla.Enabled = true;

        }
        private bool Valida()
        {
            Validacao validador = new Validacao();
            if (!validador.ValidaTXT(this, txtCategoria, "A categoria deve ser informada.")) return false;
            if (!validador.ValidaTXT(this, txtSigla, "A sigla deve ser informada.")) return false;

            return true;
        }

        // =-Tabela-= //
        private void CarregarGrid()
        {
            DataTable dt = new CategoriasTematicasDAL().Listar();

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
            CategoriasTematicasInfo Info = new CategoriasTematicasDAL().Selecionar(txtID.Text);
            txtCategoria.Text = Info.Categoria;
            txtSigla.Text = Info.Sigla;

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
                    txtCategoria.Enabled = false;
                    txtSigla.Enabled = false;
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
            new CategoriasTematicasDAL().Excluir(txtID.Text);
            btnAcao.Visible = false;
            lblTitulo.Text = "Categorias Temáticas";
            divListar.Visible = true;
            divEditar.Visible = false;
            CarregarGrid();
            ScriptManager.RegisterStartupScript(this, GetType(), "esconderLoading", "esconderLoading();", true);
        }
        private void NaoDeletou()
        {
            ClientScript.RegisterClientScriptBlock(GetType(), "alert",
            "swalPadrao('Cancelado', 'Seu item está seguro :)', 'info');", true);
            lblTitulo.Text = "Categorias Temáticas";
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
            CategoriasTematicasInfo Info = new CategoriasTematicasInfo();
            Info.Codigo = txtID.Text;
            Info.Categoria = txtCategoria.Text;
            Info.Sigla = txtSigla.Text;

            switch (txtTipo.Text)
            {
                case "adicionar":
                    new CategoriasTematicasDAL().Incluir(Info);
                    ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                    "swalPadrao('Sucesso!', 'Inclusão efetuada com sucesso', 'success')", true);
                    break;
                case "editar":
                    new CategoriasTematicasDAL().Alterar(Info);
                    ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                    "swalPadrao('Sucesso!', 'Alteração efetuada com sucesso', 'success')", true);
                    break;
            }
            lblTitulo.Text = "Categorias Temáticas";
            divListar.Visible = true;
            divEditar.Visible = false;
            btnAcao.Visible = false;
            CarregarGrid();
            ScriptManager.RegisterStartupScript(this, GetType(), "esconderLoading", "esconderLoading();", true);
        }

    }
}