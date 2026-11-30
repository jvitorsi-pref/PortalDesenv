using PortalSiga.WebControls;
using System;
using System.Data;
using System.Web.UI;
using PortalSiga.OracleDAL.AreaRestrita.Metadados;
using PortalSiga.Model.AreaRestrita.Metadados;

namespace WebInterface.AreaRestrita.AdmSiga.Metadados
{
    public partial class CodificacaoCaracteresListar : PageBase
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
                lblTitulo.Text = "Codificação Caracteres";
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
                lblTitulo.Text = "Codificação Caracteres";
                divEditar.Visible = false;
                divListar.Visible = true;
                btnAcao.Visible = false;
            }
        }
        private void LimparCampos()
        {
            txtID.Text = string.Empty;
            txtCodificacao.Text = string.Empty;

            txtCodificacao.Enabled = true;

        }
        private bool Valida()
        {
            Validacao validador = new Validacao();
            if (!validador.ValidaTXT(this, txtCodificacao, "A codificação deve ser informada.")) return false;
            return true;
        }
        
        // =-Tabela-= //
        private void CarregarGrid()
        {
            DataTable dt = new CodificacaoCaracteresDAL().Listar();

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
            CodificacaoCaracteresInfo Info = new CodificacaoCaracteresDAL().Selecionar(txtID.Text);
            txtCodificacao.Text = Info.Codificacao;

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
                    txtCodificacao.Enabled = false;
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
            new CodificacaoCaracteresDAL().Excluir(txtID.Text);
            btnAcao.Visible = false;
            lblTitulo.Text = "Codificação Caracteres";
            divListar.Visible = true;
            divEditar.Visible = false;
            CarregarGrid();
            ScriptManager.RegisterStartupScript(this, GetType(), "esconderLoading", "esconderLoading();", true);
        }
        private void NaoDeletou()
        {
            ClientScript.RegisterClientScriptBlock(GetType(), "alert",
            "swalPadrao('Cancelado', 'Seu item está seguro :)', 'info');", true);
            lblTitulo.Text = "Codificação Caracteres";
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
            CodificacaoCaracteresInfo Info = new CodificacaoCaracteresInfo();
            Info.Codigo = txtID.Text;
            Info.Codificacao = txtCodificacao.Text;

            switch (txtTipo.Text)
            {
                case "adicionar":
                    new CodificacaoCaracteresDAL().Incluir(Info);
                    ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                    "swalPadrao('Sucesso!', 'Inclusão efetuada com sucesso', 'success')", true);
                    break;
                case "editar":
                    new CodificacaoCaracteresDAL().Alterar(Info);
                    ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                    "swalPadrao('Sucesso!', 'Alteração efetuada com sucesso', 'success')", true);
                    break;
            }
            lblTitulo.Text = "Codificação Caracteres";
            divListar.Visible = true;
            divEditar.Visible = false;
            btnAcao.Visible = false;
            CarregarGrid();
            ScriptManager.RegisterStartupScript(this, GetType(), "esconderLoading", "esconderLoading();", true);
        }


    }
}