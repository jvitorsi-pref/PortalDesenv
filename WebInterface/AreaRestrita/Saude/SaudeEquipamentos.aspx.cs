using PortalSiga.Model.AreaRestrita.Saude;
using PortalSiga.OracleDAL.AreaRestrita;
using PortalSiga.OracleDAL.AreaRestrita.Consultas;
using PortalSiga.OracleDAL.AreaRestrita.Saude;
using PortalSiga.WebControls;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace WebInterface.AreaRestrita.Saude
{
    public partial class SaudeEquipamentos : PageBase
    {
        protected string latitude;
        protected string longitude;
        protected string ClassFiscal;
        protected void Page_Load(object sender, EventArgs e)
        {
            // Define qual permissão é necessária para acessar essa página
            PermissaoNecessaria = "Saude";
            //Botão Voltar
            BotaoVoltar.Click += BotaoVoltar_Click;

            if (!IsPostBack)
            {
                CarregarGrid();
                divListar.Visible = true;
                divEditar.Visible = false;
                divMapa.Visible = false;
                divBotoesMapa.Visible = false;
                lblTitulo.Text = "Gerenciar Equipamentos";
                ScriptManager.RegisterStartupScript(this, GetType(), "esconderLoading", "esconderLoading();", true);
            }
        }
        protected void BotaoVoltar_Click(object sender, EventArgs e)
        {
            if (divListar.Visible)
            {
                Response.Redirect("~/AreaRestrita/MenuSaude.aspx");
                LimparCampos();
            }
            else if (divEditar.Visible)
            {
                if (divMapa.Visible)
                {
                    if (txtTipo.Text == "Deletar")
                    {
                        divListar.Visible = true;
                        lblTitulo.Text = "Gerenciar Equipamento";
                        divEditar.Visible = false;
                        divMapa.Visible = false;
                        divBotoesMapa.Visible = false;
                        btnAlertRadio.Visible = true;

                        txtNomEquipamento.Enabled = false;
                        ddlTpoEquipamento.Enabled = false;
                        txtDscSite.Enabled = false;
                        txtDscTelefones.Enabled = false;
                        txtDscRamal.Enabled = false;
                        txtDscTotalLeitosInter.Enabled = false;
                        txtDscTotalLeitosUti.Enabled = false;
                        txtDscObsLeitosUti.Enabled = false;
                        ddlCategoria.Enabled = false;
                        ddlFuncionamento.Enabled = false;
                        ddlGestao.Enabled = false;
                        ddlFluxoClientela.Enabled = false;
                        ddlAtendimento.Enabled = false;
                        txtNomLog.Enabled = false;
                        txtNumLog.Enabled = false;
                        ddlBairro.Enabled = false;
                        txtLatitude.Enabled = false;
                        txtLongitude.Enabled = false;
                        ddlAtivo.Enabled = false;
                    }
                    else
                    {
                        divEditar.Visible = true;
                        divMapa.Visible = false;
                        divBotoesMapa.Visible = false;
                        btnAlertRadio.Visible = true;

                        txtNomEquipamento.Enabled = true;
                        ddlTpoEquipamento.Enabled = true;
                        txtDscSite.Enabled = true;
                        txtDscTelefones.Enabled = true;
                        txtDscRamal.Enabled = true;
                        txtDscTotalLeitosInter.Enabled = true;
                        txtDscTotalLeitosUti.Enabled = true;
                        txtDscObsLeitosUti.Enabled = true;
                        ddlCategoria.Enabled = true;
                        ddlFuncionamento.Enabled = true;
                        ddlGestao.Enabled = true;
                        ddlFluxoClientela.Enabled = true;
                        ddlAtendimento.Enabled = true;
                        txtNomLog.Enabled = true;
                        txtNumLog.Enabled = true;
                        ddlBairro.Enabled = true;
                        txtLatitude.Enabled = true;
                        txtLongitude.Enabled = true;
                        ddlAtivo.Enabled = true;
                    };
                }
                else
                {
                    LimparCampos();
                    divListar.Visible = true;
                    lblTitulo.Text = "Gerenciar Equipamentos";
                    divEditar.Visible = false;

                }
            }
        }
        protected void btnAdicionar_Click(object sender, EventArgs e)
        {
            txtTipo.Text = "Adicionar";
            divListar.Visible = false;
            divEditar.Visible = true;
            divMapa.Visible = false;
            divBotoesMapa.Visible = false;
            btnAcaoMapa.Text = "Adicionar";
            lblTitulo.Text = "Adicionar Novo Equipamento";
            btnAlertRadio.Visible = true;
            CarregarCombos();

            divAtivoInativo.Visible = false;
            LimparCampos();
            ddlAtivo.SelectedValue = "S";
        }
        protected void btnTabelaDados1_Click(object sender, EventArgs e)
        {
            LimparCampos();
            CarregarCombos();
            divListar.Visible = false;
            divEditar.Visible = true;
            divMapa.Visible = false;
            divBotoesMapa.Visible = false;
            txtID.Text = hfIdRegistro1.Value;
            SaudeEquipamentosInfo Info = new SaudeEquipamentosDAL().Selecionar(txtID.Text);
            if (Info.CodLog != "")
               CarregarBairros(Info.CodLog);
            
            DefinirTpoEquipamento(Info.IndTpoEquipamento);
            if (Info.DscAtendimento != "")
                DefinirAtendimento(Info.DscAtendimento);
            
            txtNomEquipamento.Text = Info.NomEquipamento;
            ddlTpoEquipamento.SelectedValue = Info.IndTpoEquipamento;
            txtDscSite.Text = Info.DscSite;
            txtDscTelefones.Text = Info.DscTelefones;
            txtDscRamal.Text = Info.DscRamal;
            txtDscTotalLeitosInter.Text = Info.DscTotalLeitosInter;
            txtDscTotalLeitosUti.Text = Info.DscTotalLeitosUti;
            txtDscObsLeitosUti.Text = Info.DscObsLeitosUti;
            ddlCategoria.SelectedValue = Info.DscCategoria == "" ? "-1" : Info.DscCategoria;
            ddlFuncionamento.SelectedValue = Info.IndFuncionamento == "" ? "-1" : Info.IndFuncionamento;
            ddlGestao.SelectedValue = Info.IndGestao == "" ? "-1" : Info.IndGestao;
            ddlFluxoClientela.SelectedValue = Info.IndFluxoClientela == "" ? "-1" : Info.IndFluxoClientela;
            ddlAtendimento.SelectedValue = Info.DscAtendimento == "" ? "-1" : Info.DscAtendimento;
            txtNomLog.Text = Info.NomLog;
            txtCodLog.Text = Info.CodLog;
            txtNumLog.Text = Info.NumLog;
            ddlBairro.SelectedValue = Info.CodBairro;
            ddlAtivo.SelectedValue = Info.IndAtivo;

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
            divAtivoInativo.Visible = true;
            switch (hfAcao1.Value)
            {
                case "editar":
                    txtTipo.Text = "Atualizar";
                    btnAcaoMapa.Text = "Atualizar";
                    lblTitulo.Text = "Atualizar Equipamento";
                    btnMapa.Visible = true;
                    btnAcaoMapa.Visible = true;
                    break;
                case "excluir":
                    ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                       "swalPadrao('Atenção!', 'Verifique os Dados Antes de Prosseguir', 'warning')", true);
                    txtTipo.Text = "Deletar";
                    btnAcaoMapa.Visible = false;
                    btnMapa.Visible = false;
                    btnAcaoMapa.Text = "Desativar";
                    lblTitulo.Text = "Desativar Equipamento";

                    txtNomEquipamento.Enabled = false;
                    ddlTpoEquipamento.Enabled = false;
                    txtDscSite.Enabled = false;
                    txtDscTelefones.Enabled = false;
                    txtDscRamal.Enabled = false;
                    txtDscTotalLeitosInter.Enabled = false;
                    txtDscTotalLeitosUti.Enabled = false;
                    txtDscObsLeitosUti.Enabled = false;
                    ddlCategoria.Enabled = false;
                    ddlFuncionamento.Enabled = false;
                    ddlGestao.Enabled = false;
                    ddlFluxoClientela.Enabled = false;
                    ddlAtendimento.Enabled = false;
                    txtNomLog.Enabled = false;
                    txtNumLog.Enabled = false;
                    ddlBairro.Enabled = false;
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
            ddlBairro.Items.Clear();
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
            if (txtCodLog.Text != "")
            {
                CarregarBairros(txtCodLog.Text);
            }
            descerpag(1000);
            ScriptManager.RegisterStartupScript(this, GetType(), "esconderLoading", "esconderLoading();", true);
        }
        protected void btnMapa_Click(object sender, EventArgs e)
        {
            txtNomLog.Enabled = true;
            if (divMapa.Visible && divEditar.Visible)
            {
                divEditar.Visible = true;
                divMapa.Visible = false;
                divBotoesMapa.Visible = false;
                btnAcaoMapa.Visible = true;
                btnAlertRadio.Visible = true;

                txtNomEquipamento.Enabled = true;
                ddlTpoEquipamento.Enabled = true;
                txtDscSite.Enabled = true;
                txtDscTelefones.Enabled = true;
                txtDscRamal.Enabled = true;
                txtDscTotalLeitosInter.Enabled = true;
                txtDscTotalLeitosUti.Enabled = true;
                txtDscObsLeitosUti.Enabled = true;
                ddlCategoria.Enabled = true;
                ddlFuncionamento.Enabled = true;
                ddlGestao.Enabled = true;
                ddlFluxoClientela.Enabled = true;
                ddlAtendimento.Enabled = true;
                txtNomLog.Enabled = true;
                txtNumLog.Enabled = true;
                ddlBairro.Enabled = true;
                txtLatitude.Enabled = true;
                txtLongitude.Enabled = true;
                ddlAtivo.Enabled = true;

                hdfSelecao.Value = "";
                ScriptManager.RegisterStartupScript(this, GetType(), "esconderLoading", "esconderLoading();", true);
            }
            else if (divEditar.Visible)
            {

                if (txtTipo.Text == "Deletar")
                {
                    ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                       "swalPadrao('Atenção!', 'Após clicar em desativar os dados continuarão salvos, mas não serão mostrados no mapa.', 'warning')", true);
                    divEditar.Visible = true;
                    divMapa.Visible = true;
                    divBotoesMapa.Visible = true;
                    btnAcaoMapa.Visible = false;
                    LatLong();
                    txtLatitude.Text = latitude;
                    txtLongitude.Text = longitude;
                    btnAlertRadio.Visible = false;
                    btnConfirmar.Visible = true;
                    btnDesativar.Visible = true;

                    txtNomEquipamento.Enabled = false;
                    ddlTpoEquipamento.Enabled = false;
                    txtDscSite.Enabled = false;
                    txtDscTelefones.Enabled = false;
                    txtDscRamal.Enabled = false;
                    txtDscTotalLeitosInter.Enabled = false;
                    txtDscTotalLeitosUti.Enabled = false;
                    txtDscObsLeitosUti.Enabled = false;
                    ddlCategoria.Enabled = false;
                    ddlFuncionamento.Enabled = false;
                    ddlGestao.Enabled = false;
                    ddlFluxoClientela.Enabled = false;
                    ddlAtendimento.Enabled = false;
                    txtNomLog.Enabled = false;
                    txtNumLog.Enabled = false;
                    ddlBairro.Enabled = false;
                    txtLatitude.Enabled = false;
                    txtLongitude.Enabled = false;
                    ddlAtivo.Enabled = false;
                    ScriptManager.RegisterStartupScript(this, GetType(), "esconderLoading", "esconderLoading();", true);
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
                    txtLatitude.Text = latitude;
                    txtLongitude.Text = longitude;
                    btnAlertRadio.Visible = false;
                    btnConfirmar.Visible = false;
                    btnDesativar.Visible = false;

                    txtNomEquipamento.Enabled = false;
                    ddlTpoEquipamento.Enabled = false;
                    txtDscSite.Enabled = false;
                    txtDscTelefones.Enabled = false;
                    txtDscRamal.Enabled = false;
                    txtDscTotalLeitosInter.Enabled = false;
                    txtDscTotalLeitosUti.Enabled = false;
                    txtDscObsLeitosUti.Enabled = false;
                    ddlCategoria.Enabled = false;
                    ddlFuncionamento.Enabled = false;
                    ddlGestao.Enabled = false;
                    ddlFluxoClientela.Enabled = false;
                    ddlAtendimento.Enabled = false;
                    txtNomLog.Enabled = false;
                    txtNumLog.Enabled = false;
                    ddlBairro.Enabled = false;
                    txtLatitude.Enabled = false;
                    txtLongitude.Enabled = false;
                    ddlAtivo.Enabled = false;
                    ScriptManager.RegisterStartupScript(this, GetType(), "esconderLoading", "esconderLoading();", true);
                }
                descerpag(1000);
            }
        }
        protected void btnAcao_Click(object sender, EventArgs e)
        {
            Formatacao formatacao = new Formatacao();
            SaudeEquipamentosInfo Info = new SaudeEquipamentosInfo();
            if (Valida())
            {
                Info.NomEquipamento = txtNomEquipamento.Text;
                Info.IndTpoEquipamento = ddlTpoEquipamento.SelectedValue;
                Info.DscSite = txtDscSite.Text;
                Info.DscTelefones = txtDscTelefones.Text;
                Info.DscRamal = txtDscRamal.Text;
                Info.DscTotalLeitosInter = txtDscTotalLeitosInter.Text;
                Info.DscTotalLeitosUti = txtDscTotalLeitosUti.Text;
                Info.DscObsLeitosUti = txtDscObsLeitosUti.Text;
                Info.DscCategoria = ddlCategoria.SelectedValue;
                Info.IndFuncionamento = ddlFuncionamento.SelectedValue;
                Info.IndGestao = ddlGestao.SelectedValue;
                Info.IndFluxoClientela = ddlFluxoClientela.SelectedValue;
                Info.DscAtendimento = ddlAtendimento.SelectedValue;
                Info.NomLog = txtNomLog.Text;
                Info.CodLog = txtCodLog.Text;
                Info.NumLog = txtNumLog.Text;
                Info.CodBairro = ddlBairro.SelectedValue;
                Info.DscLatitude = formatacao.FormataCoordenadas(txtLatitude.Text);
                Info.DscLongitude = formatacao.FormataCoordenadas(txtLongitude.Text);
                Info.TpoGeometria = hdfSelecao.Value;

                Info.IndAtivo = ddlAtivo.SelectedValue;

                switch (txtTipo.Text)
                {
                    case "Adicionar":
                        btnAcaoMapa.Text = "Adicionar";
                        new SaudeEquipamentosDAL().Incluir(Info);
                        ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                        "swalPadrao('Sucesso!', 'Inclusão efetuada com sucesso', 'success')", true);
                        break;
                    case "Atualizar":
                        btnAcaoMapa.Text = "Atualizar";
                        new SaudeEquipamentosDAL().Alterar(Info);
                        ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                        "swalPadrao('Sucesso!', 'Alteração efetuada com sucesso', 'success')", true);
                        break;
                }

                LimparCampos();
                lblTitulo.Text = "Gerenciar Equipamentos";
                divListar.Visible = true;
                divEditar.Visible = false;
                divMapa.Visible = false;
                divBotoesMapa.Visible = false;
                btnAlertRadio.Visible = true;
                CarregarGrid();
                ScriptManager.RegisterStartupScript(this, GetType(), "esconderLoading", "esconderLoading();", true);
            }
        }
        protected void btnDesativar_Click(object sender, EventArgs e)
        {
            string hdhConfirmacao = txtConfirmacao.Value;
            if (hdhConfirmacao == "Sim")
                Desativar();
            else if (hdhConfirmacao == "Nao")
                NaoDesativou();
        }
        private void Desativar()
        {
            ClientScript.RegisterClientScriptBlock(GetType(), "alert",
            "swalPadrao('Sucesso!', 'Desativação Efetuada com sucesso! Este item não irá aparecer no mapa.', 'success')", true);
            new SaudeEquipamentosDAL().Desativar(txtID.Text);
            btnAcaoMapa.Text = "Desativar";
            lblTitulo.Text = "Gerenciar Equipamentos";
            divListar.Visible = true;
            divEditar.Visible = false;
            divMapa.Visible = false;
            divBotoesMapa.Visible = false;
            txtNomLog.Enabled = true;
            CarregarGrid();
            ScriptManager.RegisterStartupScript(this, GetType(), "esconderLoading", "esconderLoading();", true);
        }
        private void NaoDesativou()
        {
            ClientScript.RegisterClientScriptBlock(GetType(), "alert",
            "swalPadrao('Cancelado', 'Seu item está seguro :)', 'info');", true);
            lblTitulo.Text = "Gerenciar Equipamentos";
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
            txtNomEquipamento.Text = string.Empty;
            ddlTpoEquipamento.SelectedIndex = -1;
            txtDscSite.Text = string.Empty;
            txtDscTelefones.Text = string.Empty;
            txtDscRamal.Text = string.Empty;
            txtDscTotalLeitosInter.Text = string.Empty;
            txtDscTotalLeitosUti.Text = string.Empty;
            txtDscObsLeitosUti.Text = string.Empty;
            ddlCategoria.SelectedIndex = -1;
            ddlFuncionamento.SelectedIndex = -1;
            ddlGestao.SelectedIndex = -1;
            ddlFluxoClientela.SelectedIndex = -1;
            ddlAtendimento.SelectedIndex = -1;
            txtCodLog.Text = string.Empty;
            txtNomLog.Text = string.Empty;
            txtNumLog.Text = string.Empty;
            ddlBairro.SelectedIndex = -1;
            txtLatitude.Text = "-23,";
            txtLongitude.Text = "-46,";
            ddlAtivo.SelectedIndex = -1;

            DefinirTpoEquipamento("");

            txtNomEquipamento.Visible = true;
            ddlTpoEquipamento.Visible = true;
            txtDscSite.Visible = true;
            txtDscTelefones.Visible = true;
            txtDscRamal.Visible = true;
            txtDscTotalLeitosInter.Visible = true;
            txtDscTotalLeitosUti.Visible = true;
            txtDscObsLeitosUti.Visible = true;
            ddlCategoria.Visible = true;
            ddlFuncionamento.Visible = true;
            ddlGestao.Visible = true;
            ddlFluxoClientela.Visible = true;
            ddlAtendimento.Visible = true;
            txtNomLog.Visible = true;
            txtNumLog.Visible = true;
            ddlBairro.Visible = true;
            txtLatitude.Visible = true;
            txtLongitude.Visible = true;
            ddlAtivo.Enabled = true;
            divAtivoInativo.Visible = true;
            ddlBairro.Items.Clear();
            ddlTpoEquipamento.Items.Clear();
            ddlFuncionamento.Items.Clear();
            ddlGestao.Items.Clear();
            ddlFluxoClientela.Items.Clear();
        }
        private bool Valida()
        {
            Validacao validador = new Validacao();
            if (txtTipo.Text == "Atualizar")
            {
                if (!validador.ValidaTXT(this, txtID, "A identificação do registro (ID) deve ser informada")) return false;
                if (!validador.ValidaDDL(this, ddlAtivo, "È necessário informar se o registro está ativo ou inativo.")) return false;
            }
            if (!validador.ValidaTXT(this, txtNomEquipamento, "O nome do equipamento deve ser informado.")) return false;
            if (!validador.ValidaDDL(this, ddlTpoEquipamento, "O tipo do equipamento deve ser informado.")) return false;


            switch (ddlTpoEquipamento.SelectedValue)
            {
                case "Centro Hospitalar":
                    if (!validador.ValidaDDL(this, ddlFluxoClientela, "O fluxo de clientela deve ser informado.")) return false;
                    if (!validador.ValidaDDL(this, ddlFuncionamento, "O funcionamento deve ser informado.")) return false;
                    if (!validador.ValidaDDL(this, ddlGestao, "O campo gestão deve ser preenchido.")) return false;
                    if (!validador.ValidaTXT(this, txtDscTotalLeitosInter, "A quantidade de leitos de internação deve ser informada.")) return false;
                    if (!validador.ValidaTXT(this, txtDscTotalLeitosUti, "A quantidade de leitos de UTI deve ser informada.")) return false;
                    break;
                case "Unidade Basica de Saúde":
                    if (!validador.ValidaDDL(this, ddlFluxoClientela, "O fluxo de clientela deve ser informado.")) return false;
                    if (!validador.ValidaDDL(this, ddlFuncionamento, "O funcionamento deve ser informado.")) return false;
                    if (!validador.ValidaDDL(this, ddlGestao, "O campo gestão deve ser preenchido.")) return false;
                    break;
                case "Unidade de Pronto Atendimento":
                    if (!validador.ValidaTXT(this, txtDscObsLeitosUti, "A observação dos leitos de UTI deve ser informada.")) return false;
                    if (!validador.ValidaDDL(this, ddlFluxoClientela, "O fluxo de clientela deve ser informado.")) return false;
                    if (!validador.ValidaDDL(this, ddlFuncionamento, "O funcionamento deve ser informado.")) return false;
                    if (!validador.ValidaDDL(this, ddlGestao, "O campo gestão deve ser preenchido.")) return false;
                    if (!validador.ValidaTXT(this, txtDscTotalLeitosInter, "A quantidade de leitos de internação deve ser informada.")) return false;
                    if (!validador.ValidaTXT(this, txtDscTotalLeitosUti, "A quantidade de leitos de UTI deve ser informada.")) return false;
                    break;
                case "NUPE":
                    if (!validador.ValidaDDL(this, ddlFluxoClientela, "O fluxo de clientela deve ser informado.")) return false;
                    if (!validador.ValidaDDL(this, ddlFuncionamento, "O funcionamento deve ser informado.")) return false;
                    if (!validador.ValidaDDL(this, ddlGestao, "O campo gestão deve ser preenchido.")) return false;
                    break;
                case "Centro de Especialidade":
                    if (!validador.ValidaDDL(this, ddlFluxoClientela, "O fluxo de clientela deve ser informado.")) return false;
                    if (!validador.ValidaDDL(this, ddlFuncionamento, "O funcionamento deve ser informado.")) return false;
                    if (!validador.ValidaDDL(this, ddlGestao, "O campo gestão deve ser preenchido.")) return false;
                    break;
                case "Centro de Atenção Psicossocial":
                    if (!validador.ValidaDDL(this, ddlFluxoClientela, "O fluxo de clientela deve ser informado.")) return false;
                    if (!validador.ValidaDDL(this, ddlFuncionamento, "O funcionamento deve ser informado.")) return false;
                    if (!validador.ValidaDDL(this, ddlGestao, "O campo gestão deve ser preenchido.")) return false;
                    break;
                case "Atenção Domiciliar":
                    if (!validador.ValidaDDL(this, ddlFluxoClientela, "O fluxo de clientela deve ser informado.")) return false;
                    if (!validador.ValidaDDL(this, ddlFuncionamento, "O funcionamento deve ser informado.")) return false;
                    if (!validador.ValidaDDL(this, ddlGestao, "O campo gestão deve ser preenchido.")) return false;
                    break;
                case "Hospital":
                    if (!validador.ValidaDDL(this, ddlAtendimento, "O atendimento deve ser informado.")) return false;

                    switch (ddlAtendimento.SelectedValue)
                    {
                        case "SUS Estadual":
                        case "Particular":
                            if (!validador.ValidaDDL(this, ddlCategoria, "A categoria do equipamento deve ser informada.")) return false;
                            if (!validador.ValidaTXT(this, txtDscSite, "O site deve ser informado.")) return false;
                            break;
                        case "Hospital da Mulher":
                            if (!validador.ValidaDDL(this, ddlFluxoClientela, "O fluxo de clientela deve ser informado.")) return false;
                            if (!validador.ValidaDDL(this, ddlFuncionamento, "O funcionamento deve ser informado.")) return false;
                            if (!validador.ValidaDDL(this, ddlGestao, "O campo gestão deve ser preenchido.")) return false;
                            if (!validador.ValidaTXT(this, txtDscTotalLeitosInter, "A quantidade de leitos de internação deve ser informada.")) return false;
                            if (!validador.ValidaTXT(this, txtDscTotalLeitosUti, "A quantidade de leitos de UTI deve ser informada.")) return false;
                            break;
                    }
                    break;
                case "Clinica Especializada":
                    if (!validador.ValidaDDL(this, ddlFluxoClientela, "O fluxo de clientela deve ser informado.")) return false;
                    if (!validador.ValidaDDL(this, ddlFuncionamento, "O funcionamento deve ser informado.")) return false;
                    if (!validador.ValidaDDL(this, ddlGestao, "O campo gestão deve ser preenchido.")) return false;
                    break;
                case "Especialidade Assistêncial":
                    if (!validador.ValidaDDL(this, ddlFluxoClientela, "O fluxo de clientela deve ser informado.")) return false;
                    if (!validador.ValidaDDL(this, ddlFuncionamento, "O funcionamento deve ser informado.")) return false;
                    if (!validador.ValidaDDL(this, ddlGestao, "O campo gestão deve ser preenchido.")) return false;
                    break;
                case "Pronto Socorro":
                    if (!validador.ValidaTXT(this, txtDscTotalLeitosInter, "A quantidade de leitos de internação deve ser informada.")) return false;
                    if (!validador.ValidaTXT(this, txtDscTotalLeitosUti, "A quantidade de leitos de UTI deve ser informada.")) return false;
                    break;
            }
            if (!validador.ValidaTXT(this, txtDscTelefones, "Os telefones devem ser informados.")) return false;
            if (!validador.ValidaTXT(this, txtDscRamal, "Os ramais devem ser informados.")) return false;
            if (hdfSelecao.Value == "LogNum")
            {
                if (!validador.ValidaTXT(this, txtNomLog, "O nome do Logradouro deve ser informado.")) return false;
                if (!validador.ValidaTXT(this, txtNumLog, "O número do Logradouro deve ser informado.")) return false;
                if (!validador.ValidaDDL(this, ddlBairro, "O nome do Bairro deve ser informado.")) return false;
                if (!validador.ValidaTXT(this, txtCodLog, "O nome do Logradouro deve ser selecionado pela lista.")) { txtNomLog.Text = string.Empty; return false; }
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
        private void CarregarBairros(string codLog)
        {
            DataTable dt1 = new ConsultaBairrosDAL().ComboBairrosRua(codLog);
            ddlBairro.DataSource = dt1;
            ddlBairro.DataBind();
            ddlBairro.Items.Insert(0, new ListItem("Selecione", ""));
        }
        private void CarregarCombos()
        {
            DataTable dt1 = new SaudeEquipamentosDAL().ComboTpoEquipamento();
            ddlTpoEquipamento.DataSource = dt1;
            ddlTpoEquipamento.DataBind();
            ddlTpoEquipamento.Items.Insert(0, new ListItem("Selecione", "-1"));

            DataTable dt2 = new SaudeEquipamentosDAL().ComboFluxoClientela();
            ddlFluxoClientela.DataSource = dt2;
            ddlFluxoClientela.DataBind();
            ddlFluxoClientela.Items.Insert(0, new ListItem("Selecione", "-1"));

            DataTable dt3 = new SaudeEquipamentosDAL().ComboHorarioFuncionam();
            ddlFuncionamento.DataSource = dt3;
            ddlFuncionamento.DataBind();
            ddlFuncionamento.Items.Insert(0, new ListItem("Selecione", "-1"));

            DataTable dt4 = new SaudeEquipamentosDAL().ComboGestao();
            ddlGestao.DataSource = dt4;
            ddlGestao.DataBind();
            ddlGestao.Items.Insert(0, new ListItem("Selecione", "-1"));
        }
        private void CarregarGrid()
        {
            DataTable dt = new SaudeEquipamentosDAL().Listar();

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
        private void LatLong()
        {
            Formatacao formatacao = new Formatacao();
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
        private void DefinirTpoEquipamento(string pEquipamento)
        {
            divAtendimento.Visible = false;
            divCategSite.Visible = false;
            divTotalLeitosInter.Visible = false;
            divTotalLeitosUti.Visible = false;
            divObsLeitosUti.Visible = false;
            divGestaoFuncFlux.Visible = false;

            switch (pEquipamento)
            {
                case "Centro Hospitalar":
                    divTotalLeitosInter.Visible = true;
                    divTotalLeitosUti.Visible = true;
                    divGestaoFuncFlux.Visible = true;
                    break;
                case "Unidade Basica de Saúde":
                    divGestaoFuncFlux.Visible = true;
                    break;
                case "Unidade de Pronto Atendimento":
                    divObsLeitosUti.Visible = true;
                    divTotalLeitosInter.Visible = true;
                    divTotalLeitosUti.Visible = true;
                    divGestaoFuncFlux.Visible = true;
                    break;
                case "NUPE":
                    divGestaoFuncFlux.Visible = true;
                    break;
                case "Centro de Especialidade":
                    divGestaoFuncFlux.Visible = true;
                    break;
                case "Centro de Atenção Psicossocial":
                    divGestaoFuncFlux.Visible = true;
                    break;
                case "Atenção Domiciliar":
                    divGestaoFuncFlux.Visible = true;
                    break;
                case "Hospital":
                    divAtendimento.Visible = true;
                    break;
                case "Clinica Especializada":
                    divGestaoFuncFlux.Visible = true;
                    break;
                case "Especialidade Assistêncial":
                    divGestaoFuncFlux.Visible = true;
                    break;
                case "Pronto Socorro":
                    divTotalLeitosInter.Visible = true;
                    divTotalLeitosUti.Visible = true;
                    divGestaoFuncFlux.Visible = true;
                    break;
                case "-1":
                    ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                       "swalPadrao('Atenção!', 'Selecione um valor válido.', 'warning')", true);
                    break;
            }
        }
        protected void ddlTpoEquipamento_SelectedIndexChanged(object sender, EventArgs e)
        {
            string tpo = ddlTpoEquipamento.SelectedItem.Text;
            DefinirTpoEquipamento(tpo);
        }
        protected void ddlAtendimento_SelectedIndexChanged(object sender, EventArgs e)
        {
            string tpo = ddlAtendimento.SelectedValue;
            DefinirAtendimento(tpo);
        }
        private void DefinirAtendimento(string pTipo)
        {
            switch (pTipo)
            {
                case "SUS Estadual":
                    divCategSite.Visible = true;
                    break;
                case "Particular":
                    divCategSite.Visible = true;
                    break;
                case "Hospital da Mulher":
                    divGestaoFuncFlux.Visible = true;
                    divTotalLeitosInter.Visible = true;
                    divTotalLeitosUti.Visible = true;
                    break;
                case "-1":
                    ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                       "swalPadrao('Atenção!', 'Selecione um valor válido.', 'warning')", true);
                    break;

            }
        }

        protected void MsgInformativa_Click(object sender, ImageClickEventArgs e)
        {
            ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                       "swalPadrao('Aviso!', 'O registro será exibido no mapa apenas se estiver ativo.', 'warning')", true);
        }

        protected void rptTabelaDados1_ItemDataBound(object sender, RepeaterItemEventArgs e)
        {
            if (e.Item.ItemType == ListItemType.Item || e.Item.ItemType == ListItemType.AlternatingItem)
            {
                string status = DataBinder.Eval(e.Item.DataItem, "IND_ATIVO").ToString();

                Image imgStatus = (Image)e.Item.FindControl("imgStatus");

                // Define a imagem e a dica de texto com base no valor de "status"
                if (status == "S")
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
    }
}