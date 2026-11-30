using PortalSiga.Model.AreaRestrita.Seguranca;
using PortalSiga.OracleDAL.AreaRestrita;
using PortalSiga.OracleDAL.AreaRestrita.Consultas;
using PortalSiga.OracleDAL.AreaRestrita.Seguranca;
using PortalSiga.WebControls;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace WebInterface.AreaRestrita.Seguranca.Bombeiros
{
    public partial class Hidrante : PageBase
    {
        protected string latitude;
        protected string longitude;
        protected void Page_Load(object sender, EventArgs e)
        {
            // Define qual permissão é necessária para acessar essa página
            PermissaoNecessaria = "Seguranca";
            //Botão Voltar
            BotaoVoltar.Click += BotaoVoltar_Click;

            if (!IsPostBack)
            {
                CarregarGrid();
                CarregarCombos();
                divListar.Visible = true;
                divEditar.Visible = false;
                divMapa.Visible = false;
                divBotoesMapa.Visible = false;
                lblTitulo.Text = "Gerenciar Hidrantes";
                ScriptManager.RegisterStartupScript(this, GetType(), "esconderLoading", "esconderLoading();", true);
            }
        }
        protected void BotaoVoltar_Click(object sender, EventArgs e)
        {
            if (divListar.Visible)
            {
                Response.Redirect("~/AreaRestrita/Seguranca/MenuBombeiro.aspx");
                LimparCampos();
            }

            else if (divEditar.Visible)
            {
                if (divMapa.Visible)
                {
                    if (txtTipo.Text == "Deletar")
                    {
                        divListar.Visible = true;
                        lblTitulo.Text = "Gerenciar Hidrantes";
                        divEditar.Visible = false;
                        divMapa.Visible = false;
                        divBotoesMapa.Visible = false;
                        ddlTpoHidrante.Enabled = false;
                        ddlEstacaoHidrante.Enabled = false;
                        txtFormulario.Enabled = false;
                        txtHistorico.Enabled = false;
                        txtNomLog.Enabled = false;
                        txtNumLog.Enabled = false;
                        txtLatitude.Enabled = false;
                        txtLongitude.Enabled = false;
                    }
                    else
                    {
                        divEditar.Visible = true;
                        divMapa.Visible = false;
                        divBotoesMapa.Visible = false;
                        ddlTpoHidrante.Enabled = true;
                        ddlEstacaoHidrante.Enabled = true;
                        txtFormulario.Enabled = true;
                        txtHistorico.Enabled = true;
                        txtNomLog.Enabled = true;
                        txtNumLog.Enabled = true;
                        txtLatitude.Enabled = true;
                        txtLongitude.Enabled = true;
                    };
                }
                else
                {
                    LimparCampos();
                    divListar.Visible = true;
                    lblTitulo.Text = "Gerenciar Hidrantes";
                    divEditar.Visible = false;

                }
            }
        }
        private void CarregarGrid()
        {
            DataTable dt = new HidranteDAL().Listar();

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
        public void CarregarCombos()
        {
            DataTable dt1 = new HidranteDAL().ComboEstacao();
            ddlEstacaoHidrante.DataSource = dt1;
            ddlEstacaoHidrante.DataTextField = "DSC"; // Nome da coluna para exibição
            ddlEstacaoHidrante.DataValueField = "COD"; // Nome da coluna para o valor
            ddlEstacaoHidrante.DataBind();
            ddlEstacaoHidrante.Items.Insert(0, new System.Web.UI.WebControls.ListItem("Selecione", ""));

            DataTable dt = new HidranteDAL().ComboTipo();
            ddlTpoHidrante.DataSource = dt;
            ddlTpoHidrante.DataTextField = "DSC"; // Nome da coluna para exibição
            ddlTpoHidrante.DataValueField = "COD"; // Nome da coluna para o valor
            ddlTpoHidrante.DataBind();
            ddlTpoHidrante.Items.Insert(0, new System.Web.UI.WebControls.ListItem("Selecione", ""));
        }
        protected void btnAdicionar_Click(object sender, EventArgs e)
        {
            txtTipo.Text = "Adicionar";
            divListar.Visible = false;
            divEditar.Visible = true;
            divMapa.Visible = false;
            divBotoesMapa.Visible = false;
            btnAcaoMapa.Text = "Adicionar";
            lblTitulo.Text = "Adicionar Novo Hidrante";

            txtLatitude.Text = "-23,";
            txtLongitude.Text = "-46,";
            LimparCampos();
            btnAlertRadio.Visible = true;
        }
        protected void btnTabelaDados1_Click(object sender, EventArgs e)
        {
            LimparCampos();
            divListar.Visible = false;
            divEditar.Visible = true;
            divMapa.Visible = false;
            divBotoesMapa.Visible = false;
            txtID.Text = hfIdRegistro1.Value;
            HidranteInfo Info = new HidranteDAL().Selecionar(txtID.Text);
            txtFormulario.Text = Info.DscFormulario;
            txtHistorico.Text = Info.DscHistorico;
            ddlTpoHidrante.SelectedIndex = ddlTpoHidrante.Items.IndexOf(ddlTpoHidrante.Items.FindByValue(Info.IdTipo));
            ddlEstacaoHidrante.SelectedIndex = ddlEstacaoHidrante.Items.IndexOf(ddlEstacaoHidrante.Items.FindByValue(Info.IdEstacao));
            txtCodLog.Text = Info.CodLogradouro;
            txtNumLog.Text = Info.NumLogradouro;
            if (Info.DscLatitude == "")
            {
                txtLatitude.Text = "-23,";
            }
            else
            {
                txtLatitude.Text = Info.DscLatitude;
            }
            if (Info.DscLongitude == "")
            {
                txtLongitude.Text = "-46,";
            }
            else
            {
                txtLongitude.Text = Info.DscLongitude;
            }

            switch (hfAcao1.Value)
            {
                case "editar":
                    txtTipo.Text = "Atualizar";
                    btnAcaoMapa.Text = "Atualizar";
                    lblTitulo.Text = "Atualizar Hidrante";
                    btnMapa.Visible = true;
                    btnAcaoMapa.Visible = true;
                    break;
                case "excluir":
                    ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                       "swalPadrao('Atenção!', 'Verifique os Dados Antes de Prosseguir', 'warning')", true);
                    txtTipo.Text = "Deletar";
                    btnAcaoMapa.Visible = false;
                    btnMapa.Visible = false;
                    btnAcaoMapa.Text = "Excluir";
                    lblTitulo.Text = "Excluir Hidrante";

                    ddlTpoHidrante.Enabled = false;
                    ddlEstacaoHidrante.Enabled = false;
                    txtFormulario.Enabled = false;
                    txtHistorico.Enabled = false;
                    txtCodLog.Enabled = false;
                    txtNomLog.Enabled = false;
                    txtNumLog.Enabled = false;
                    txtLatitude.Enabled = false;
                    txtLongitude.Enabled = false;
                    break;
            }
            btnAlertRadio.Visible = true;
            ScriptManager.RegisterStartupScript(this, GetType(), "esconderLoading", "esconderLoading();", true);
        }
        protected void btnOkMapa_Click(object sender, EventArgs e)
        {
            latitude = txtLatitude.Text;
            longitude = txtLongitude.Text;

            ScriptManager.RegisterStartupScript(this, GetType(), @"mostrarMapa", "document.getElementById('" + btnAcao.ClientID + @"').click();", true);
        }
        protected void btnCliqueMapa_Click(object sender, EventArgs e)
        {
            if (Valida())
            {
                ScriptManager.RegisterStartupScript(this, GetType(), @"AbrirModal", "openModal();", true);

            }
        }

        // Auto-complete Logradouro
        [System.Web.Services.WebMethodAttribute(), System.Web.Script.Services.ScriptMethodAttribute()]
        public static string[] GetCompletionLogradouro(string prefixText, int count, string contextKey)
        {
            List<string> txtItems = new List<string>();
            string dbValues;
            if (prefixText.Length >= 3)
            {
                DataTable Result = new DataTable();
                DataTable dt = new ConsultaLogradourosDAL().AutoCompleteLogradouros(prefixText.ToUpper());

                foreach (DataRow row in dt.Rows)
                {
                    dbValues = row["NOM_LOG"].ToString().ToUpper() + " - " + row["COD_LOG"].ToString().ToUpper();
                    txtItems.Add(dbValues);
                }
            }
            return txtItems.ToArray();
        }
        protected void txtNomLog_TextChanged(object sender, EventArgs e)
        {
            txtCodLog.Text = string.Empty;
            txtNumLog.Text = string.Empty;
            txtLatitude.Text = "-23,";
            txtLongitude.Text = "-46,";
            if (txtNomLog.Text.Contains(" - "))
            {
                string nome_log = txtNomLog.Text;
                int posicaoCaractere = nome_log.LastIndexOf("- ");
                string conteudoAntes = nome_log.Substring(0, posicaoCaractere).Trim();
                nome_log = nome_log.Substring(posicaoCaractere + 1);
                txtCodLog.Text = nome_log.Trim();
                txtNomLog.Text = conteudoAntes;

                string[] logradouroItems = GetCompletionLogradouro(txtNomLog.Text, 10, "contextKey");
                if (!logradouroItems.Any(item => item.Contains(txtNomLog.Text.ToUpper())))
                {
                    ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                    "swalPadrao('Atenção!', 'O nome de Logradouro não existe', 'warning');", true);

                    txtNomLog.Text = string.Empty;
                    txtCodLog.Text = string.Empty;
                }
            }
            else
            {
                string[] logradouroItems = GetCompletionLogradouro(txtNomLog.Text, 10, "contextKey");
                if (!logradouroItems.Any(item => item.Contains(txtNomLog.Text.ToUpper())))
                {
                    ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                    "swalPadrao('Atenção!', 'O nome de Logradouro não existe', 'warning');", true);

                    txtNomLog.Text = string.Empty;
                    txtCodLog.Text = string.Empty;
                }
            }
            descerpag(1000);
            ScriptManager.RegisterStartupScript(this, GetType(), "esconderLoading", "esconderLoading();", true);
        }
        protected void btnAcao_Click(object sender, EventArgs e)
        {
            Formatacao formatacao = new Formatacao();
            HidranteInfo Info = new HidranteInfo();

            if (Valida())
            {
                btnAcaoMapa.Text = "Adicionar";
                Info.Id = txtID.Text;
                Info.IdTipo = ddlTpoHidrante.SelectedValue;
                Info.IdEstacao = ddlEstacaoHidrante.SelectedValue;
                Info.DscFormulario = txtFormulario.Text;
                Info.DscHistorico = txtHistorico.Text;
                Info.CodLogradouro = txtCodLog.Text;
                Info.NumLogradouro = txtNumLog.Text == "" ? "0" : txtNumLog.Text;
                Info.DscLatitude = formatacao.FormataCoordenadas(txtLatitude.Text);
                Info.DscLongitude = formatacao.FormataCoordenadas(txtLongitude.Text);
                Info.TpoGeometria = hdfSelecao.Value;

                switch (txtTipo.Text)
                {
                    case "Adicionar":
                        new HidranteDAL().Incluir(Info);
                        ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                        "swalPadrao('Sucesso!', 'Inclusão efetuada com sucesso', 'success')", true);                    
                        break;
                    case "Atualizar":
                        btnAcaoMapa.Text = "Atualizar";
                        new HidranteDAL().Alterar(Info);
                        ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                        "swalPadrao('Sucesso!', 'Alteração efetuada com sucesso', 'success')", true);                    
                        break;
                }

                LimparCampos();
                lblTitulo.Text = "Gerenciar Hidrantes";
                divListar.Visible = true;
                divEditar.Visible = false;
                divMapa.Visible = false;
                divBotoesMapa.Visible = false;
                ddlTpoHidrante.Visible = true;
                ddlEstacaoHidrante.Visible = true;
                txtNomLog.Visible = true;
                CarregarGrid();
                ScriptManager.RegisterStartupScript(this, GetType(), "esconderLoading", "esconderLoading();", true);
            }
        }
        protected void btnMapa_Click(object sender, EventArgs e)
        {
            txtNomLog.Enabled = true;
            if (divMapa.Visible && divEditar.Visible)
            {
                divEditar.Visible = true;
                divMapa.Visible = false;
                divBotoesMapa.Visible = false;
                ddlTpoHidrante.Enabled = true;
                ddlEstacaoHidrante.Enabled = true;
                txtFormulario.Enabled = true;
                txtHistorico.Enabled = true;
                txtCodLog.Enabled = true;
                txtNomLog.Enabled = true;
                txtNumLog.Enabled = true;
                txtLatitude.Enabled = true;
                txtLongitude.Enabled = true;
                btnAcaoMapa.Visible = true;
                btnAlertRadio.Visible = true;

            }
            else if (divEditar.Visible)
            {

                if (txtTipo.Text == "Deletar")
                {
                    ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                       "swalPadrao('Atenção!', 'Apos clicar em Excluir não é possivel recuperar os dados', 'warning')", true);
                    divEditar.Visible = true;
                    divMapa.Visible = true;
                    divBotoesMapa.Visible = true;
                    btnAcaoMapa.Visible = false;
                    LatLong();
                    ddlTpoHidrante.Enabled = false;
                    ddlEstacaoHidrante.Enabled = false;
                    txtFormulario.Enabled = false;
                    txtHistorico.Enabled = false;
                    txtCodLog.Enabled = false;
                    txtNomLog.Enabled = false;
                    txtNumLog.Enabled = false;
                    txtLatitude.Enabled = false;
                    txtLongitude.Enabled = false;
                    btnConfirmar.Visible = true;
                    btnExcluir.Visible = true;
                    btnAlertRadio.Visible = false;
                }
                else if (Valida() && hdfSelecao.Value != "undefined")
                {
                    if (hdfSelecao.Value == "LatLong")
                    {
                        if (txtLatitude.Text.Length < 6 || txtLongitude.Text.Length < 6)
                        {
                            ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                            "swalPadrao('Atenção!', 'Latitude e longitude incompletas, digite valores válidos.', 'warning');", true);
                            return;
                        }
                    }

                    divEditar.Visible = true;
                    divMapa.Visible = true;
                    divBotoesMapa.Visible = true;
                    btnAcaoMapa.Visible = true;
                    LatLong();
                    ddlTpoHidrante.Enabled = false;
                    ddlEstacaoHidrante.Enabled = false;
                    txtFormulario.Enabled = false;
                    txtHistorico.Enabled = false;
                    txtCodLog.Enabled = false;
                    txtNomLog.Enabled = false;
                    txtNumLog.Enabled = false;
                    txtLatitude.Enabled = false;
                    txtLongitude.Enabled = false;
                    btnConfirmar.Visible = false;
                    btnExcluir.Visible = false;
                    btnAlertRadio.Visible = false;
                }
                descerpag(1000);
                ScriptManager.RegisterStartupScript(this, GetType(), "esconderLoading", "esconderLoading();", true);
            }
        }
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
            new HidranteDAL().Deletar(txtID.Text);
            btnAcaoMapa.Text = "Excluir";
            lblTitulo.Text = "Gerenciar Hidrantes";
            divListar.Visible = true;
            divEditar.Visible = false;
            divMapa.Visible = false;
            divBotoesMapa.Visible = false;
            txtNomLog.Enabled = true;
            CarregarGrid();
            ScriptManager.RegisterStartupScript(this, GetType(), "esconderLoading", "esconderLoading();", true);
        }
        private void NaoDeletou()
        {
            ClientScript.RegisterClientScriptBlock(GetType(), "alert",
            "swalPadrao('Cancelado', 'Seu item está seguro :)', 'info');", true);
            lblTitulo.Text = "Gerenciar Hidrantes";
            divListar.Visible = true;
            divEditar.Visible = false;
            divMapa.Visible = false;
            divBotoesMapa.Visible = false;
            txtNomLog.Enabled = true;
            CarregarGrid();
            ScriptManager.RegisterStartupScript(this, GetType(), "esconderLoading", "esconderLoading();", true);
        }
        public void descerpag(int n)
        {
            ScriptManager.RegisterStartupScript(this, GetType(), "scrollDown", $"window.scrollBy(0,{n});", true);
        }
        private void LimparCampos()
        {
            txtID.Text = string.Empty;
            ddlTpoHidrante.SelectedIndex = -1;
            ddlEstacaoHidrante.SelectedIndex = -1;
            txtFormulario.Text = string.Empty;
            txtHistorico.Text = string.Empty;
            txtNomLog.Text = string.Empty;
            txtNumLog.Text = string.Empty;
            txtLatitude.Text = "-23,";
            txtLongitude.Text = "-46,";
            ddlTpoHidrante.Enabled = true;
            ddlEstacaoHidrante.Enabled = true;
            txtHistorico.Enabled = true;
            txtFormulario.Enabled = true;
            txtNomLog.Enabled = true;
            txtNumLog.Enabled = true;
            txtLatitude.Enabled = true;
            txtLongitude.Enabled = true;
        }
        private bool Valida()
        {
            Validacao validador = new Validacao();
            if (txtTipo.Text == "Atualizar")
            {
                if (!validador.ValidaTXT(this, txtID, "A identificação do registro (ID) deve ser informada.")) return false;
            }
            if (!validador.ValidaDDL(this, ddlTpoHidrante, "O tipo do Hidrante deve ser informado.")) return false;
            if (!validador.ValidaDDL(this, ddlEstacaoHidrante, "A estação do Hidrante deve ser informado.")) return false;
            if (!validador.ValidaTXT(this, txtFormulario, "O site do Formulário deve ser informado.")) return false;
            if (!validador.ValidaTXT(this, txtHistorico, "O site do Histórico deve ser informado.")) return false;
            if (hdfSelecao.Value == "LogNum")
            {
                if (!validador.ValidaTXT(this, txtNomLog, "Nome do Logradouro deve ser informado.")) return false;
                if (!validador.ValidaTXT(this, txtCodLog, "O nome do Logradouro deve ser selecionado pela lista.")) return false;
                if (!validador.ValidaTXT(this, txtNumLog, "Número do Logradouro deve ser informado.")) return false;
            }
            else if (hdfSelecao.Value == "LatLong")
            {
                if (!validador.ValidaTXT(this, txtLatitude, "A Latitude deve ser informada.")) return false;
                if (!validador.ValidaTXT(this, txtLongitude, "A Longitude deve ser informado.")) return false;
            }
            string[] logradouroItems = GetCompletionLogradouro(txtNomLog.Text, 10, "contextKey");
            if (!logradouroItems.Any(item => item.Contains(txtNomLog.Text.ToUpper())))
            {
                ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                "swalPadrao('Atenção!', 'Nome de Logradouro não existe', 'warning')", true);
                divMapa.Visible = false;
                divBotoesMapa.Visible = false;
                return false;
            }
            return true;
        }
        private void LatLong()
        {
            Formatacao formatacao = new Formatacao();
            Valida();
            string txtLatLong = hdfSelecao.Value;
            if (txtLatLong == "LogNum")
            {
                if (int.TryParse(txtCodLog.Text, out int codLog) && int.TryParse(txtNumLog.Text, out int numLog))
                {

                    DataTable dt = new WebServiceDAL().RetornaLatLongEndereco(codLog, numLog);

                    if (dt.Rows.Count > 0)
                    {
                        latitude = dt.Rows[0]["Latitude"].ToString();
                        longitude = dt.Rows[0]["Longitude"].ToString();

                        txtLatitude.Text = latitude;
                        txtLongitude.Text = longitude;
                    }
                    else
                    {
                        ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                        "swalPadrao('Atenção!', 'Nenhum registro encontrado.', 'warning')", true);
                    }
                }

                else
                {
                    ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                    "swalPadrao('Atenção!', 'O endereço não foi encontrado.', 'warning')", true);
                }

            }
            else if (txtLatLong == "LatLong")
            {
                latitude = formatacao.FormataCoordenadas(txtLatitude.Text);
                longitude = formatacao.FormataCoordenadas(txtLongitude.Text);
            }
        }
    }
}