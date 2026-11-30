using Oracle.ManagedDataAccess.Client;
using PortalSiga.Model.AreaRestrita.Metadados;
using PortalSiga.OracleDAL.AreaRestrita.Metadados;
using PortalSiga.WebControls;
using System;
using System.Data;
using System.Web.UI;

namespace WebInterface.AreaRestrita.AdmSiga.Metadados
{
    public partial class TabelaAux : PageBase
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
                divGerenciar.Visible = true;
                divListar.Visible = false;
                divEditar.Visible = false;
                lblTitulo.Text = "Gerenciar Tabelas Auxiliares";
            }
        }
        protected void BotaoVoltar_Click(object sender, EventArgs e)
        {
            if (ddlTabelas.Enabled == true)
            {
                Response.Redirect("~/AreaRestrita/AdmSiga/MenuAdminMetadadosAux.aspx");
            }

            if (divListar.Visible)
            {
                lblTitulo.Text = "Gerenciar Tabelas Auxiliares";
                divListar.Visible = false;
                ddlTabelas.Enabled = true;
                ddlTabelas.SelectedIndex = ddlTabelas.Items.IndexOf(ddlTabelas.Items.FindByValue("-1"));
            }

            if (divEditar.Visible)
            {
                TituloCorreto();
                divGerenciar.Visible = true;
                divListar.Visible = true;
                divEditar.Visible = false;
            }
        }
        private void LimparCampos()
        {
            txtID.Text = string.Empty;
            txtCampo.Text = string.Empty;
            txtSegCampo.Text = string.Empty;

            txtCampo.Enabled = true;
            txtSegCampo.Enabled = true;

        }
        private bool Valida()
        {
            Validacao validador = new Validacao();
            if(ddlTabelas.SelectedItem.Value != "0" && ddlTabelas.SelectedItem.Value != "3")
            {
                if (!validador.ValidaTXT(this, txtCampo, "O campo deve ser informado.")) return false;
            }
            else
            {
                if (!validador.ValidaTXT(this, txtCampo, "O primeiro campo deve ser informado.")) return false;
                if (!validador.ValidaTXT(this, txtSegCampo, "O segundo campo deve ser informado.")) return false;
            }
            return true;
        }
        protected void ddlTabelas_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (ddlTabelas.SelectedItem.Value != "-1")
            {
                ddlTabelas.Enabled = false;
                CarregarGrid();
                divListar.Visible = true;

                switch (ddlTabelas.SelectedItem.Value)
                {
                    case "0"://Categorias Temáticas
                        lblTitulo.Text = "Categorias Temáticas";
                        lblCol1.Text = "Categoria";
                        lblCol2.Text = "Sigla";
                        lblCampo.Text = "Categoria:";
                        lblSegCampo.Text = "Sigla:";
                        break;
                    case "1": //Codificação Caracteres
                        lblTitulo.Text = "Codificação Caracteres";
                        lblCol1.Text = "Codificação";
                        lblCol2.Text = "";
                        lblCampo.Text = "Codificação:";
                        break;
                    case "2": //Frequência Manutenção
                        lblTitulo.Text = "Frequência Manutenção";
                        lblCol1.Text = "Frequência";
                        lblCol2.Text = "";
                        lblCampo.Text = "Frequência:";
                        break;
                    case "3"://Função Responsável
                        lblTitulo.Text = "Função Responsável";
                        lblCol1.Text = "Função";
                        lblCol2.Text = "Descrição";
                        lblCampo.Text = "Função:";
                        lblSegCampo.Text = "Descrição:";
                        break;
                    case "4"://Idioma Metadado
                        lblTitulo.Text = "Idioma Metadado";
                        lblCol1.Text = "Idioma";
                        lblCol2.Text = "";
                        lblCampo.Text = "Idioma:";
                        break;
                    case "5"://Representação Espacial
                        lblTitulo.Text = "Representação Espacial";
                        lblCol1.Text = "Tipo";
                        lblCol2.Text = "";
                        lblCampo.Text = "Tipo:";
                        break;
                    case "6"://Status Metadado
                        lblTitulo.Text = "Status Metadado";
                        lblCol1.Text = "Status";
                        lblCol2.Text = "";
                        lblCampo.Text = "Status:";
                        break;
                    case "7"://Tipo Data
                        lblTitulo.Text = "Tipo Data";
                        lblCol1.Text = "Tipo";
                        lblCol2.Text = "";
                        lblCampo.Text = "Tipo:";
                        break;
                    case "8"://Tipo Palavra Chave
                        lblTitulo.Text = "Tipo Palavra Chave";
                        lblCol1.Text = "Tipo";
                        lblCol2.Text = "";
                        lblCampo.Text = "Tipo:";
                        break;
                    case "9"://Situação Metadado
                        lblTitulo.Text = "Situação Metadado";
                        lblCol1.Text = "Status";
                        lblCol2.Text = "";
                        lblCampo.Text = "Status:";
                        break;
                }
            }
        }

        // =-Separação-= //
        protected void TituloCorreto()
        {
            switch (ddlTabelas.SelectedItem.Value)
            {
                case "0"://Categorias Temáticas
                    lblTitulo.Text = "Categorias Temáticas";
                    lblCol1.Text = "Categoria";
                    lblCol2.Text = "Sigla";
                    break;
                case "1": //Codificação Caracteres
                    lblTitulo.Text = "Codificação Caracteres";
                    lblCol1.Text = "Codificação";
                    lblCol2.Text = "";
                    break;
                case "2": //Frequência Manutenção
                    lblTitulo.Text = "Frequência Manutenção";
                    lblCol1.Text = "Frequência";
                    lblCol2.Text = "";
                    break;
                case "3"://Função Responsável
                    lblTitulo.Text = "Função Responsável";
                    lblCol1.Text = "Função";
                    lblCol2.Text = "Descrição";
                    break;
                case "4"://Idioma Metadado
                    lblTitulo.Text = "Idioma Metadado";
                    lblCol1.Text = "Idioma";
                    lblCol2.Text = "";
                    break;
                case "5"://Representação Espacial
                    lblTitulo.Text = "Representação Espacial";
                    lblCol1.Text = "Tipo";
                    lblCol2.Text = "";
                    break;
                case "6"://Status Metadado
                    lblTitulo.Text = "Status Metadado";
                    lblCol1.Text = "Status";
                    lblCol2.Text = "";
                    break;
                case "7"://Tipo Data
                    lblTitulo.Text = "Tipo Data";
                    lblCol1.Text = "Tipo";
                    lblCol2.Text = "";
                    break;
                case "8"://Tipo Palavra Chave
                    lblTitulo.Text = "Tipo Palavra Chave";
                    lblCol1.Text = "Tipo";
                    lblCol2.Text = "";
                    break;
                case "9"://Situação Metadado
                    lblTitulo.Text = "Situação Metadado";
                    lblCol1.Text = "Status";
                    lblCol2.Text = "";
                    break;
            }
        }
        protected void Campos()
        {
            switch (ddlTabelas.SelectedItem.Value)
            {
                case "0"://Categorias Temáticas
                    divSegundo.Visible = true;
                    break;
                case "1": //Codificação Caracteres
                    divSegundo.Visible = false;
                    break;
                case "2": //Frequência Manutenção
                    divSegundo.Visible = false;
                    break;
                case "3"://Função Responsável
                    divSegundo.Visible = true;
                    break;
                case "4"://Idioma Metadado
                    divSegundo.Visible = false;
                    break;
                case "5"://Representação Espacial
                    divSegundo.Visible = false;
                    break;
                case "6"://Status Metadado
                    divSegundo.Visible = false;
                    break;
                case "7"://Tipo Data
                    divSegundo.Visible = false;
                    break;
                case "8"://Tipo Palavra Chave
                    divSegundo.Visible = false;
                    break;
                case "9"://Situação Metadado
                    divSegundo.Visible = false;
                    break;
            }
        }

        // =-Tabela-= //
        private void CarregarGrid()
        {
            DataTable dt = new TabAuxMetadadoDAL().Listar(ddlTabelas.SelectedItem.Value);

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
            divGerenciar.Visible = false;
            divEditar.Visible = true;
            Campos();
            TabAuxMetadadoInfo Info = new TabAuxMetadadoDAL().Selecionar(ddlTabelas.SelectedItem.Value, txtID.Text);
            txtCampo.Text = Info.Campo;
            txtSegCampo.Text = Info.SegundoCampo;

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
                    txtCampo.Enabled = false;
                    txtSegCampo.Enabled = false;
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
            try
            {
                new TabAuxMetadadoDAL().Excluir(ddlTabelas.SelectedItem.Value, txtID.Text);
                btnAcao.Visible = false;
                TituloCorreto();
                divListar.Visible = true;
                divGerenciar.Visible = true;
                divEditar.Visible = false;
                CarregarGrid();
                ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                "swalPadrao('Sucesso!', 'Exclusão Efetuada com sucesso', 'success')", true);

            }
            catch (OracleException ex)
            {
                if (ex.Number == 20001)
                    ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                    "swalPadrao('Erro!', 'Não foi possível excluir o registro, pois tem referência em outra tabela.', 'error')", true);
                else
                    ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                    "swalPadrao('Erro!', 'Não foi possível excluir o registro, pois tem referência em outra tabela.', 'error')", true);
            }
            ScriptManager.RegisterStartupScript(this, GetType(), "esconderLoading", "esconderLoading();", true);
        }
        private void NaoDeletou()
        {
            ClientScript.RegisterClientScriptBlock(GetType(), "alert",
            "swalPadrao('Cancelado', 'Seu item está seguro :)', 'info');", true);
            TituloCorreto();
            divListar.Visible = true;
            divGerenciar.Visible = true;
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
            divGerenciar.Visible = false;
            divEditar.Visible = true;
            btnConfirmar.Visible = false;
            btnAcao.Visible = true;
            btnAcao.Text = "Adicionar";
            lblTitulo.Text = "Adicionar";
            LimparCampos();
            Campos();
        }
        protected void btnAcao_Click(object sender, EventArgs e)
        {
            if (!Valida()) return;
            TabAuxMetadadoInfo Info = new TabAuxMetadadoInfo();
            Info.Id = txtID.Text;
            Info.Campo = txtCampo.Text;
            Info.SegundoCampo = txtSegCampo.Text;
            
            DataTable dt = new TabAuxMetadadoDAL().Listar(ddlTabelas.SelectedItem.Value);
            bool existeRegistro = false;

            foreach (DataRow row in dt.Rows)
            {
                if (txtCampo.Text.Trim() == row["DSC_CAMPO"].ToString().Trim()
                    && txtID.Text != row["ID"].ToString())
                {
                    existeRegistro = true;
                }
            }

            switch (txtTipo.Text)
            {
                case "adicionar":
                    if (!existeRegistro)
                    {
                        new TabAuxMetadadoDAL().Incluir(Info, ddlTabelas.SelectedItem.Value);
                        ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                        "swalPadrao('Sucesso!', 'Inclusão efetuada com sucesso', 'success')", true);
                    }
                    else
                    {
                        ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                                "swalPadrao('Aviso!', 'Não é possível adicionar um tipo de corredor com esse nome, pois já existe um tipo com esse nome.', 'warning')", true);
                    }
                    break;
                case "editar":
                    if (existeRegistro)
                    {
                        ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                        "swalPadrao('Aviso!', 'Já existe um registro com esse nome.', 'warning')", true);
                        return;
                    }

                    new TabAuxMetadadoDAL().Alterar(Info, ddlTabelas.SelectedItem.Value);

                    ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                    "swalPadrao('Sucesso!', 'Alteração efetuada com sucesso', 'success')", true);

                    break;
            }
            TituloCorreto();
            divListar.Visible = true;
            divGerenciar.Visible = true;
            divEditar.Visible = false;
            btnAcao.Visible = false;
            CarregarGrid();
            ScriptManager.RegisterStartupScript(this, GetType(), "esconderLoading", "esconderLoading();", true);
        }
    }
}