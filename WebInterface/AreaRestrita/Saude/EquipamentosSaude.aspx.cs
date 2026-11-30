using PortalSiga.Model.AreaRestrita.Saude;
using PortalSiga.OracleDAL.AreaRestrita;
using PortalSiga.OracleDAL.AreaRestrita.Consultas;
using System;
using System.Collections.Generic;
using System.Data;
using System.Web.UI;
using System.Web.UI.WebControls;
using PortalSiga.WebControls;
using PortalSiga.OracleDAL.AreaRestrita.Saude;
using System.Linq;

namespace WebInterface.AreaRestrita.Saude
{
    public partial class EquipamentosSaude : PageBase
    {
        protected string latitude;
        protected string longitude;
        protected void Page_Load(object sender, EventArgs e)
        {
            // Define qual permissão é necessária para acessar essa página
            PermissaoNecessaria = "Saude";
            //Botão Voltar
            BotaoVoltar.Click += BotaoVoltar_Click;
            btnTabelaDados1.Attributes["data-clientid"] = btnTabelaDados1.ClientID;

            if (!IsPostBack)
            {
                CarregarGrid();
                CarregarCombos();
                divListar.Visible = true;
                divEditar.Visible = false;
                divMapa.Visible = false;
                divBotoes.Visible = false;
                lblTitulo.Text = "Gerenciar Equipamentos";
                ScriptManager.RegisterStartupScript(this, GetType(), "escoderLoading", "esconderLoading();", true);
            }
        }
        protected void BotaoVoltar_Click(object sender, EventArgs e)
        {
            if (divListar.Visible)
            {
                Response.Redirect("~/AreaRestrita/MenuSaude.aspx");
                return;
            }

            if (divEditar.Visible)
            {
                if (divMapa.Visible)
                {
                    divEditar.Visible = true;
                    divMapa.Visible = false;
                    divBotoes.Visible = false;
                    btnAlertRadio.Visible = false;

                    if (txtTipo.Text == "excluir")
                    {
                        txtNomEquipamento.Enabled = false;
                        ddlClientela.Enabled = false;
                        ddlFuncionamento.Enabled = false;
                        txtTelefone.Enabled = false;
                        txtRamal.Enabled = false;
                        ddlGestao.Enabled = false;
                        ddlBairro.Enabled = false;
                        ddlSituacao.Enabled = false;
                        txtNomLog.Enabled = false;
                        txtNumLog.Enabled = false;
                        txtLatitude.Enabled = false;
                        txtLongitude.Enabled = false;
                        
                        btnAlertRadio.Visible = true;
                    }
                    else
                    {
                        txtNomEquipamento.Enabled = true;
                        ddlClientela.Enabled = true;
                        ddlFuncionamento.Enabled = true;
                        txtTelefone.Enabled = true;
                        txtRamal.Enabled = true;
                        ddlGestao.Enabled = true;
                        ddlBairro.Enabled = true;
                        ddlSituacao.Enabled = true;
                        txtNomLog.Enabled = true;
                        txtNumLog.Enabled = true;
                        txtLatitude.Enabled = true;
                        txtLongitude.Enabled = true;
                        
                        btnAlertRadio.Visible = true;
                    }
                }
                else
                {
                    CarregarGrid();
                    divListar.Visible = true;
                    divMapa.Visible = false;
                    divBotoes.Visible = false;
                    lblTitulo.Text = "Gerenciar Equipamentos";
                    divEditar.Visible = false;

                }
            }
        }
        protected void btnAdicionar_Click(object sender, EventArgs e)
        {
            txtTipo.Text = "adicionar";
            divListar.Visible = false;
            divEditar.Visible = true;
            divMapa.Visible = false;
            btnAcaoMapa.Text = "Adicionar";
            lblTitulo.Text = "Adicionar";
            btnAlertRadio.Visible = true;
            LimparCampos();
            CarregarCombos();
        }
        protected void btnTabelaDados1_Click(object sender, EventArgs e)
        {
            LimparCampos();
            string acao = hfAcao1.Value;
            txtTipo.Text = (acao == "") ? txtTipo.Text : acao;
            string id = hfIdRegistro1.Value;
            txtID.Text = id;
            CarregarCombos();
            divListar.Visible = false;
            divEditar.Visible = true;
            divMapa.Visible = false;
            divBotoes.Visible = false;

            EquipamentoInfo Info = new SaudeDAL().Selecionar(txtID.Text);
            if (Info.CodLogradouro != "")
            {
                CarregarBairros(Info.CodLogradouro);
            }

            txtNomEquipamento.Text = Info.NomEquipamento;
            ddlFuncionamento.SelectedValue = Info.HorarioFuncionam;
            txtTelefone.Text = Info.NumTelefone;
            txtRamal.Text = Info.NumRamal;
            ddlClientela.SelectedValue = Info.FluxoClientela;
            ddlGestao.SelectedValue = Info.Gestao;
            ddlSituacao.SelectedValue = Info.IndSituacao;
            txtNomLog.Text = Info.NomLogradouro;
            txtCodLog.Text = Info.CodLogradouro;
            txtNomLog.Text = Info.NomLogradouro;
            txtNumLog.Text = Info.NumLogradouro;
            ddlBairro.SelectedValue = Info.CodBairro;
            txtLatitude.Text = Info.DscLatitude;
            txtLongitude.Text = Info.DscLongitude;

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

            switch (txtTipo.Text)
            {
                case "editar":
                    lblTitulo.Text = "Atualizar";
                    txtTipo.Text = "editar";
                    btnAcaoMapa.Text = "Atualizar";
                    btnAlertRadio.Visible = true;
                    btnMapa.Visible = true;
                    btnAcaoMapa.Visible = true;
                    break;

                case "excluir":
                    ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                       "swalPadrao('Atenção!', 'Verifique os Dados Antes de Prosseguir', 'warning')", true);
                    txtTipo.Text = "excluir";
                    btnAcaoMapa.Visible = false;
                    btnMapa.Visible = false;
                    btnAcaoMapa.Text = "Excluir";
                    lblTitulo.Text = "Excluir";
                    btnAlertRadio.Visible = true;
                    txtNomEquipamento.Enabled = false;
                    ddlClientela.Enabled = false;
                    ddlFuncionamento.Enabled = false;
                    txtTelefone.Enabled = false;
                    txtRamal.Enabled = false;
                    ddlGestao.Enabled = false;
                    ddlSituacao.Enabled = false;
                    txtNomLog.Enabled = false;
                    txtCodLog.Enabled = false;
                    txtNumLog.Enabled = false;
                    ddlBairro.Enabled = false;
                    txtLatitude.Enabled = false;
                    txtLongitude.Enabled = false;
                    break;
            }
            ScriptManager.RegisterStartupScript(this, GetType(), "esconderLoading", "esconderLoading();", true);
        }
        protected void ddlBairro_SelectedIndexChanged(object sender, EventArgs e)
        {
            // Obtém o código do bairro do item selecionado
            string selectedCodigoBairro = ddlBairro.SelectedValue;

        }
        //   -complete Logradouro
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
            ddlBairro.Items.Clear();
            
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
                    "swalPadrao('Atenção!', 'O nome de logradouro não existe.', 'warning');", true);
                    txtNomLog.Text = string.Empty;
                    txtCodLog.Text = string.Empty;
                }
            }
            else
            {
                ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                    "swalPadrao('Atenção!', 'O nome de logradouro não existe.', 'warning');", true);
                txtNomLog.Text = string.Empty;
                txtCodLog.Text = string.Empty;
            }
            if (txtCodLog.Text != "")
            {
                CarregarBairros(txtCodLog.Text);
            }
            descerpag(1500);
            ScriptManager.RegisterStartupScript(this, GetType(), "esconderLoading", "esconderLoading();", true);
        }
        protected void btnAcao_Click(object sender, EventArgs e)
        {
            if (!Valida()) return;
            Formatacao formatacao = new Formatacao();
            EquipamentoInfo Info = new EquipamentoInfo();
            Info.ID = txtID.Text;
            Info.NomEquipamento = txtNomEquipamento.Text;
            Info.FluxoClientela = ddlClientela.SelectedItem.Value;
            Info.HorarioFuncionam = ddlFuncionamento.SelectedItem.Value;
            Info.NumTelefone = txtTelefone.Text;
            Info.NumRamal = txtRamal.Text;
            Info.Gestao = ddlGestao.SelectedItem.Value;
            Info.CodBairro = ddlBairro.SelectedValue;
            Info.IndSituacao = ddlSituacao.SelectedItem.Value;
            Info.CodLogradouro = txtCodLog.Text;
            Info.NomLogradouro = txtNomLog.Text;
            Info.NumLogradouro = txtNumLog.Text;
            Info.DscEndereco = txtNomLog.Text + ", " + txtNumLog.Text + " - " + ddlBairro.SelectedItem.Text;
            Info.DscLatitude = formatacao.FormataCoordenadas(txtLatitude.Text);
            Info.DscLongitude = formatacao.FormataCoordenadas(txtLongitude.Text);
            Info.TpoGeometria = hdfSelecao.Value;

            switch (txtTipo.Text)
            {
                case "adicionar":
                    new SaudeDAL().Incluir(Info);
                    ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                    "swalPadrao('Sucesso!', 'Inclusão efetuada com sucesso', 'success')", true);
                    break;
                case "editar":
                    new SaudeDAL().Alterar(Info);
                    ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                    "swalPadrao('Sucesso!', 'Alteração efetuada com sucesso', 'success')", true);                    
                    break;
            }
            LimparCampos();
            CarregarGrid();
            CarregarCombos();
            lblTitulo.Text = "Gerenciar Equipamentos";
            divListar.Visible = true;
            divEditar.Visible = false;
            divMapa.Visible = false;
            divBotoes.Visible = false;
            btnAlertRadio.Visible = true;
            ScriptManager.RegisterStartupScript(this, GetType(), "esconderLoading", "esconderLoanding();", true);
        }
        protected void btnMapa_Click(object sender, EventArgs e)
        {
            if (divMapa.Visible && divEditar.Visible)
            {
                divEditar.Visible = true;
                divMapa.Visible = false;
                divBotoes.Visible = false;

                txtNomEquipamento.Enabled = true;
                ddlClientela.Enabled = true;
                ddlFuncionamento.Enabled = true;
                txtTelefone.Enabled = true;
                txtRamal.Enabled = true;
                ddlGestao.Enabled = true;
                ddlBairro.Enabled = true;
                ddlSituacao.Enabled = true;
                txtNomLog.Enabled = true;
                txtNumLog.Enabled = true;
                txtLatitude.Enabled = true;
                txtLongitude.Enabled = true;


                btnAcaoMapa.Visible = true;
                btnAlertRadio.Visible = true;
                hdfSelecao.Value = "";
                ScriptManager.RegisterStartupScript(this, GetType(), "esconderLoading", "esconderLoading();", true);
            }
            else if (divEditar.Visible)
            {

                if (txtTipo.Text == "excluir")
                {
                    ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                       "swalPadrao('Atenção!', 'Apos clicar em Excluir não é possivel recuperar os dados', 'warning')", true);
                    divEditar.Visible = true;
                    divMapa.Visible = true;
                    divBotoes.Visible = true;
                    btnAcaoMapa.Visible = false;

                    txtNomEquipamento.Enabled = false;
                    ddlClientela.Enabled = false;
                    ddlFuncionamento.Enabled = false;
                    txtTelefone.Enabled = false;
                    txtRamal.Enabled = false;
                    ddlGestao.Enabled = false;
                    ddlBairro.Enabled = false;
                    ddlSituacao.Enabled = false;
                    txtNomLog.Enabled = false;
                    txtNumLog.Enabled = false;
                    txtLatitude.Enabled = false;
                    txtLongitude.Enabled = false;
                    
                    btnAlertRadio.Visible = false;
                    btnConfirmar.Visible = true;
                    LatLong();
                    descerpag(1000);
                    ScriptManager.RegisterStartupScript(this, GetType(), "esconderLoading", "esconderLoading();", true);
                }
                else if (Valida() && hdfSelecao.Value != "undefined")
                {
                    if (hdfSelecao.Value == "LatLong")
                    {
                        if (txtLatitude.Text.Length < 6 && txtLongitude.Text.Length < 6)
                        {
                            ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                            "swalPadrao('Atenção!', 'Latitude e longitude inválidas. Preencha os campos corretamente.', 'warning')", true);
                            descerpag(1000);
                            return;
                        }
                    }
                    divEditar.Visible = true;
                    divMapa.Visible = true;
                    divBotoes.Visible = true;
                    btnAcaoMapa.Visible = true;

                    txtNomEquipamento.Enabled = false;
                    ddlClientela.Enabled = false;
                    ddlFuncionamento.Enabled = false;
                    txtTelefone.Enabled = false;
                    txtRamal.Enabled = false;
                    ddlGestao.Enabled = false;
                    ddlBairro.Enabled = false;
                    ddlSituacao.Enabled = false;
                    txtNomLog.Enabled = false;
                    txtNumLog.Enabled = false;
                    txtLatitude.Enabled = false;
                    txtLongitude.Enabled = false;
                    
                    btnAlertRadio.Visible = false;
                    btnConfirmar.Visible = false;
                    LatLong();
                    descerpag(1000);
                    ScriptManager.RegisterStartupScript(this, GetType(), "esconderLoading", "esconderLoading();", true);
                }
            }
        }
        protected void btnOkMapa_Click(object sender, EventArgs e)
        {
            latitude = txtLatitude.Text;
            longitude = txtLongitude.Text;
            ScriptManager.RegisterStartupScript(this, GetType(), @"mostrarMapa", "document.getElementById('" + btnAcao.ClientID + @"').click();", true);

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
        private void CarregarGrid()
        {
            DataTable dt = new SaudeDAL().Listar();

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
        private bool Valida()
        {
            Validacao validador = new Validacao();
            if (txtTipo.Text == "editar")
            {
                if (!validador.ValidaTXT(this, txtID, "A identificação do registro (ID) deve ser informada.")) return false;
            }
            if (!validador.ValidaTXT(this, txtNomEquipamento, "O nome do equipamento deve ser informado.")) return false;
            if (!validador.ValidaDDL(this, ddlFuncionamento, "O funcionamento deve ser informado.")) return false;
            if (!validador.ValidaTXT(this, txtTelefone, "O telefone deve ser informado.")) return false;
            if (!validador.ValidaDDL(this, ddlClientela, "O tipo de clientela deve ser informado.")) return false;
            if (!validador.ValidaDDL(this, ddlGestao, "O tipo de gestão deve ser informado.")) return false;
            if (!validador.ValidaDDL(this, ddlSituacao, "A situação deve ser informada.")) return false;

            if (hdfSelecao.Value == "LogNum")
            {
                if (!validador.ValidaTXT(this, txtNomLog, "O nome do logradouro deve ser informado.")) return false;
                if (!validador.ValidaTXT(this, txtNumLog, "O número do logradouro deve ser informado.")) return false;
                if (!validador.ValidaDDL(this, ddlBairro, "O bairro deve ser informado.")) return false;
                if (!validador.ValidaTXT(this, txtCodLog, "O nome do logradouro deve ser informado.")) return false;
            }
            else if (hdfSelecao.Value == "LatLong")
            {
                if (!validador.ValidaTXT(this, txtLatitude, "A latitude deve ser informada.")) return false;
                if (!validador.ValidaTXT(this, txtLongitude, "A longitude deve ser informada.")) return false;
            }

            string[] logradouroItems = GetCompletionLogradouro(txtNomLog.Text, 10, "contextKey");
            if (!logradouroItems.Any(item => item.Contains(txtNomLog.Text.ToUpper())))
            {
                ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                "swalPadrao('Atenção!', 'O nome do logradouro não existe.', 'warning')", true);
                divMapa.Visible = false;
                divBotoes.Visible = false;
                return false;
            }
            return true;
        }
        private void Deletar()
        {
            ClientScript.RegisterClientScriptBlock(GetType(), "alert",
            "swalPadrao('Sucesso!', 'Exclusão Efetuada com sucesso', 'success')", true);
            new SaudeDAL().Deletar(txtID.Text);
            btnAcaoMapa.Text = "Excluir";
            lblTitulo.Text = "Gerenciar Equipamentos";
            divListar.Visible = true;
            divEditar.Visible = false;
            divMapa.Visible = false;
            divBotoes.Visible = false;
            CarregarGrid();
            CarregarCombos();
            LimparCampos();
            ScriptManager.RegisterStartupScript(this, GetType(), "esconderLoading", "esconderLoading();", true);
        }
        private void LimparCampos()
        {
            txtNomEquipamento.Text = string.Empty;
            ddlClientela.SelectedIndex = -1;
            ddlFuncionamento.SelectedIndex = -1;
            txtTelefone.Text = string.Empty;
            txtRamal.Text = string.Empty;
            ddlGestao.SelectedIndex = -1;
            ddlBairro.SelectedIndex = -1;
            ddlSituacao.SelectedIndex = -1;
            txtCodLog.Text = string.Empty;
            txtNomLog.Text = string.Empty;
            txtNumLog.Text = string.Empty;
            txtLatitude.Text = "-23,";
            txtLongitude.Text = "-46,";
            

            txtNomEquipamento.Enabled = true;
            ddlClientela.Enabled = true;
            ddlFuncionamento.Enabled = true;
            txtTelefone.Enabled = true;
            txtRamal.Enabled = true;
            ddlGestao.Enabled = true;
            ddlBairro.Enabled = true;
            ddlSituacao.Enabled = true;
            txtCodLog.Enabled = true;
            txtNomLog.Enabled = true;
            txtNumLog.Enabled = true;
            txtLatitude.Enabled = true;
            txtLongitude.Enabled = true;
            ddlBairro.Items.Clear();
        }
        public void descerpag(int n)
        {
            ScriptManager.RegisterStartupScript(this, GetType(), "scrollDown", $"window.scrollBy(0,{n});", true);
        }
        private void LatLong()
        {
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
                if(txtLatitude.Text != "" || txtLongitude.Text != "")
                {
                    Formatacao formatacao = new Formatacao();
                    latitude = formatacao.FormataCoordenadas(txtLatitude.Text);
                    longitude = formatacao.FormataCoordenadas(txtLongitude.Text);
                }
                else
                {
                    divEditar.Visible = true;
                    divMapa.Visible = false;
                    divBotoes.Visible = false;
                    txtNomEquipamento.Enabled = true;
                    ddlFuncionamento.Enabled = true;
                    txtTelefone.Enabled = true;
                    txtRamal.Enabled = true;
                    ddlClientela.Enabled = true;
                    ddlGestao.Enabled = true;
                    ddlSituacao.Enabled = true;
                    txtNomLog.Enabled = true;
                    txtNumLog.Enabled = true;
                    ddlBairro.Enabled = true;
                    txtLatitude.Enabled = true;
                    txtLongitude.Enabled = true;
                    btnAcaoMapa.Visible = true;
                    btnAlertRadio.Visible = true;
                    hdfSelecao.Value = "";
                    if (txtLatitude.Text == "")
                    {
                        ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                        "swalPadrao('Atenção!', 'Latitude deve ser informada.', 'warning')", true);
                    }
                    if (txtLongitude.Text == "")
                    {
                        ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                        "swalPadrao('Atenção!', 'Longitude deve ser informada.', 'warning')", true);
                    }
                }
            }
        }
        private void CarregarCombos()
        {
            DataTable dt1 = new SaudeDAL().ComboFluxoClientela();
            if (dt1.Rows.Count > 0)
            {
                ddlClientela.DataSource = dt1;
                ddlClientela.DataBind();
                ddlClientela.Items.Insert(0, new ListItem("Selecione", ""));
            }
            else
            {
                ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                       "swalPadrao('Atenção!', 'Nenhum tipo de fluxo de clientela encontrado.', 'warning')", true);
            }

            DataTable dt2 = new SaudeDAL().ComboHorarioFuncionam();
            if (dt2.Rows.Count > 0)
            {
                ddlFuncionamento.DataSource = dt2;
                ddlFuncionamento.DataBind();
                ddlFuncionamento.Items.Insert(0, new ListItem("Selecione", ""));
            }
            else
            {
                ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                       "swalPadrao('Atenção!', 'Nenhum tipo de horário encontrado.', 'warning')", true);
            }

            DataTable dt3 = new SaudeDAL().ComboGestao();
            if (dt3.Rows.Count > 0)
            {
                ddlGestao.DataSource = dt3;
                ddlGestao.DataBind();
                ddlGestao.Items.Insert(0, new ListItem("Selecione", ""));
            }
            else
            {
                ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                       "swalPadrao('Atenção!', 'Nenhum tipo de gestão encontrado.', 'warning')", true);
            }
        }
        private void CarregarBairros(string codLograd)
        {
            DataTable dt1 = new ConsultaBairrosDAL().ComboBairrosRua(codLograd);
            ddlBairro.DataSource = dt1;
            ddlBairro.DataBind();
            ddlBairro.Items.Insert(0, new ListItem("Selecione", ""));

        }
        private void NaoDeletou()
        {
            ClientScript.RegisterClientScriptBlock(GetType(), "alert",
            "swalPadrao('Cancelado', 'Seu item está seguro :)', 'info');", true);
            lblTitulo.Text = "Gerenciar Equipamentos";
            divListar.Visible = true;
            divEditar.Visible = false;
            divMapa.Visible = false;
            divBotoes.Visible = false;
            CarregarGrid();
            CarregarCombos();
            LimparCampos();
            ScriptManager.RegisterStartupScript(this, GetType(), "esconderLoading", "esconderLoading();", true);
        }
    }
}