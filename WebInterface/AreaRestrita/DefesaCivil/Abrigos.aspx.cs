using PortalSiga.OracleDAL.AreaRestrita;
using PortalSiga.OracleDAL.AreaRestrita.Consultas;
using PortalSiga.OracleDAL.AreaRestrita.DefesaCivil;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web.UI;
using System.Web.UI.WebControls;
using PortalSiga.WebControls;
using PortalSiga.Model.AreaRestrita.DefesaCivil;

namespace WebInterface.AreaRestrita.DefesaCivil
{
    public partial class Abrigos : PageBase
    {
        protected string latitude;
        protected string longitude;
        protected void Page_Load(object sender, EventArgs e)
        {
            // Define qual permissão é necessária para acessar essa página
            PermissaoNecessaria = "DefesaCivil";
            //Botão Voltar
            BotaoVoltar.Click += BotaoVoltar_Click;
            btnTabelaDados1.Attributes["data-clientid"] = btnTabelaDados1.ClientID;

            if (!IsPostBack)
            {
                CarregarGrid();
                divListar.Visible = true;
                divEditar.Visible = false;
                divMapa.Visible = false;
                divBotoes.Visible = false;
                lblTitulo.Text = "Gerenciar Abrigos";
                ScriptManager.RegisterStartupScript(this, GetType(), "esconderLoading", "esconderLoading();", true);
            }
        }
        protected void BotaoVoltar_Click(object sender, EventArgs e)
        {
            if (divListar.Visible)
            {
                Response.Redirect("~/AreaRestrita/MenuDefesaCivil.aspx");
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
                        txtNomAbrigo.Enabled = false;
                        txtDscEndereco.Enabled = false;
                        txtNumTelefone.Enabled = false;
                        txtDscEmail.Enabled = false;
                        txtTpoEquipamento.Enabled = false;
                        txtNumAbrigo.Enabled = false;
                        txtNumLogradouro.Enabled = false;
                        ddlBairro.Enabled = false;
                        txtDscLatitude.Enabled = false;
                        txtDscLongitude.Enabled = false;
                    }
                    else
                    {
                        txtNomAbrigo.Enabled = false;
                        txtDscEndereco.Enabled = false;
                        txtNumTelefone.Enabled = false;
                        txtDscEmail.Enabled = false;
                        txtTpoEquipamento.Enabled = false;
                        txtNumAbrigo.Enabled = false;
                        txtNumLogradouro.Enabled = false;
                        ddlBairro.Enabled = false;
                        txtDscLatitude.Enabled = false;
                        txtDscLongitude.Enabled = false;
                    }
                }
                else
                {
                    lblTitulo.Text = "Gerenciar Abrigos";
                    divEditar.Visible = false;
                    divListar.Visible = true;
                    divMapa.Visible = false;
                    divBotoes.Visible = false;
                    btnAlertRadio.Visible = false;
                }
            }
        }
        private void CarregarGrid()
        {
            DataTable dt = new AbrigosDAL().Listar();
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
            string acao = hfAcao1.Value;
            txtTipo.Text = (acao == "") ? txtTipo.Text : acao;
            string id = hfIdRegistro1.Value;
            txtID.Text = id;

            divListar.Visible = false;
            divEditar.Visible = true;
            divMapa.Visible = false;
            divBotoes.Visible = false;
            // Preenche campos comuns
            AbrigosInfo info = new AbrigosDAL().Selecionar(txtID.Text);
            txtCodLog.Text = info.CodLogradouro;
            if (txtCodLog.Text != "")
                CarregarBairros(txtCodLog.Text);
            txtNomAbrigo.Text = info.NomAbrigo;
            // retira o número e o bairro do endereço
            string enderecoCompleto = info.Endereco.ToString();
            string endereco = enderecoCompleto.Split(',')[0].Trim();
            txtDscEndereco.Text = endereco;
            txtNumTelefone.Text = info.NumTelefone;
            txtDscEmail.Text = info.DscEmail;
            txtTpoEquipamento.Text = info.TpoEquipamento;
            txtNumAbrigo.Text = info.NumAbrigo;
            txtNumLogradouro.Text = info.NumLogradouro;
            txtCodBairro.Text = info.CodBairro;
            ddlBairro.SelectedValue = txtCodBairro.Text;
            txtDscLatitude.Text = info.DscLatitude;
            txtDscLongitude.Text = info.DscLongitude;

            switch (txtTipo.Text)
            {
                case "editar":
                    lblTitulo.Text = "Atualizar";
                    btnAcaoMapa.Text = "Atualizar";
                    btnAcao.Text = "Ver Mapa";
                    btnAlertRadio.Visible = true;
                    btnMapa.Visible = true;
                    btnAcaoMapa.Visible = true;
                    break;

                case "excluir":
                    btnAcaoMapa.Text = "Excluir";
                    lblTitulo.Text = "Excluir";
                    btnAcao.Text = "Ver Mapa";
                    btnAcaoMapa.Visible = false;
                    btnMapa.Visible = false;
                    btnAlertRadio.Visible = true;
                    txtNomAbrigo.Enabled = false;
                    txtDscEndereco.Enabled = false;
                    txtNumTelefone.Enabled = false;
                    txtDscEmail.Enabled = false;
                    txtTpoEquipamento.Enabled = false;
                    txtNumAbrigo.Enabled = false;
                    txtNumLogradouro.Enabled = false;
                    ddlBairro.Enabled = false;
                    txtDscLatitude.Enabled = false;
                    txtDscLongitude.Enabled = false;
                    ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                           "swalPadrao('Atenção!', 'Verifique os Dados Antes de Prosseguir', 'warning')", true);
                    break;
            }
            ScriptManager.RegisterStartupScript(this, GetType(), "esconderLoading", "esconderLoading();", true);
        }
        protected void btnAdicionar_Click(object sender, EventArgs e)
        {
            LimparCampos();
            txtTipo.Text = "adicionar";
            divListar.Visible = false;
            divEditar.Visible = true;
            btnAcao.Visible = true;
            btnAlertRadio.Visible = true;
            divMapa.Visible = false;
            divBotoes.Visible = false;
            btnAcao.Text = "Adicionar";
            btnAcaoMapa.Text = "Adicionar";
            lblTitulo.Text = "Adicionar";
        }
        protected void btnOkMapa_Click(object sender, EventArgs e)
        {
            latitude = txtDscLatitude.Text;
            longitude = txtDscLongitude.Text;
            ScriptManager.RegisterStartupScript(this, GetType(), @"mostrarMapa", "document.getElementById('" + btnAcao.ClientID + @"').click();", true);
        }
        protected void btnAcao_Click(object sender, EventArgs e)
        {
            if (!Valida()) return;
            Formatacao formatacao = new Formatacao();
            AbrigosInfo Info = new AbrigosInfo();
            Info.Id = txtID.Text;
            Info.NomAbrigo = txtNomAbrigo.Text;
            Info.NumAbrigo = txtNumAbrigo.Text;
            Info.TpoEquipamento = txtTpoEquipamento.Text;
            Info.NumTelefone = txtNumTelefone.Text;
            Info.DscEmail = txtDscEmail.Text;
            //string enderecoCompleto = Info.Endereco;
            //string endereco = enderecoCompleto.Split(',')[0].Trim();
            Info.Endereco = txtDscEndereco.Text;
            Info.CodLogradouro = txtCodLog.Text;
            Info.NumLogradouro = txtNumLogradouro.Text;
            Info.CodBairro = ddlBairro.SelectedValue;
            Info.DscLatitude = formatacao.FormataCoordenadas(txtDscLatitude.Text);
            Info.DscLongitude = formatacao.FormataCoordenadas(txtDscLongitude.Text);
            Info.TpoGeometria = hdfSelecao.Value;

            switch (txtTipo.Text)
            {
                case "adicionar":
                    btnAcaoMapa.Text = "Adicionar";
                    new AbrigosDAL().Incluir(Info);
                    ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                    "swalPadrao('Sucesso!', 'Inclusão efetuada com sucesso', 'success')", true);
                    break;
                case "editar":
                    btnAcaoMapa.Text = "Atualizar";
                    new AbrigosDAL().Alterar(Info);
                    ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                    "swalPadrao('Sucesso!', 'Alteração efetuada com sucesso', 'success')", true);
                    break;
            }
            LimparCampos();
            lblTitulo.Text = "Gerenciar Estações";
            divListar.Visible = true;
            divEditar.Visible = false;
            divMapa.Visible = false;
            divBotoes.Visible = false;
            ddlBairro.Visible = true;
            txtDscEndereco.Visible = true;
            btnAlertRadio.Visible = true;
            CarregarGrid();
            ScriptManager.RegisterStartupScript(this, GetType(), "esconderLoading", "esconderLoading();", true);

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
        protected void txtDscEndereco_TextChanged(object sender, EventArgs e)
        {
            txtCodLog.Text = string.Empty;
            txtNumLogradouro.Text = string.Empty;
            txtDscLatitude.Text = "-23,";
            txtDscLongitude.Text = "-46,";
            ddlBairro.Items.Clear();

            if (txtDscEndereco.Text.Contains(" - "))
            {
                string nome_log = txtDscEndereco.Text;
                int posicaoCaractere = nome_log.LastIndexOf("- ");
                string conteudoAntes = nome_log.Substring(0, posicaoCaractere).Trim();
                nome_log = nome_log.Substring(posicaoCaractere + 1);
                txtCodLog.Text = nome_log.Trim();
                txtDscEndereco.Text = conteudoAntes;

                string[] logradouroItems = GetCompletionLogradouro(txtDscEndereco.Text, 10, "contextKey");
                if (!logradouroItems.Any(item => item.Contains(txtDscEndereco.Text.ToUpper())))
                {
                    ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                    "swalPadrao('Atenção!', 'O nome de logradouro não existe.', 'warning');", true);
                    txtDscEndereco.Text = string.Empty;
                    txtCodLog.Text = string.Empty;
                }
            }
            else
            {
                ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                    "swalPadrao('Atenção!', 'O nome de logradouro não existe.', 'warning');", true);
                txtDscEndereco.Text = string.Empty;
                txtCodLog.Text = string.Empty;
            }
            if (txtCodLog.Text != "")
            {
                CarregarBairros(txtCodLog.Text);
            }
            descerpag(1000);
            ScriptManager.RegisterStartupScript(this, GetType(), "esconderLoading", "esconderLoading();", true);
        }
        private void CarregarBairros(string codLog)
        {
            DataTable dt1 = new ConsultaBairrosDAL().ComboBairrosRua(codLog);
            ddlBairro.DataSource = dt1;
            ddlBairro.DataBind();
            ddlBairro.Items.Insert(0, new ListItem("Selecione", ""));
        }
        protected void btnMapa_Click(object sender, EventArgs e)
        {
            if (divMapa.Visible && divEditar.Visible)
            {
                divEditar.Visible = true;
                divMapa.Visible = false;
                divBotoes.Visible = false;
                txtNomAbrigo.Enabled = true;
                txtDscEndereco.Enabled = true;
                txtNumTelefone.Enabled = true;
                txtDscEmail.Enabled = true;
                txtTpoEquipamento.Enabled = true;
                txtNumAbrigo.Enabled = true;
                txtNumLogradouro.Enabled = true;
                ddlBairro.Enabled = true;
                txtDscLatitude.Enabled = true;
                txtDscLongitude.Enabled = true;
                btnAcaoMapa.Visible = true;
                btnAlertRadio.Visible = true;
                hdfSelecao.Value = "";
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
                    txtNomAbrigo.Enabled = false;
                    txtDscEndereco.Enabled = false;
                    txtNumTelefone.Enabled = false;
                    txtDscEmail.Enabled = false;
                    txtTpoEquipamento.Enabled = false;
                    txtNumAbrigo.Enabled = false;
                    txtNumLogradouro.Enabled = false;
                    ddlBairro.Enabled = false;
                    txtDscLatitude.Enabled = false;
                    txtDscLongitude.Enabled = false;
                    btnAcao.Visible = true;
                    btnAlertRadio.Visible = false;
                    btnConfirmar.Visible = true;
                    LatLong();
                }
                else if (Valida() && hdfSelecao.Value != "undefined")
                {
                    if (hdfSelecao.Value == "LatLong")
                    {
                        if (txtDscLatitude.Text.Length < 6 && txtDscLongitude.Text.Length < 6)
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
                    txtNomAbrigo.Enabled = false;
                    txtDscEndereco.Enabled = false;
                    txtNumTelefone.Enabled = false;
                    txtDscEmail.Enabled = false;
                    txtTpoEquipamento.Enabled = false;
                    txtNumAbrigo.Enabled = false;
                    txtNumLogradouro.Enabled = false;
                    ddlBairro.Enabled = false;
                    txtDscLatitude.Enabled = false;
                    txtDscLongitude.Enabled = false;
                    btnAcao.Visible = true;
                    btnAlertRadio.Visible = false;
                    btnConfirmar.Visible = false;
                    LatLong();
                }
            }

            descerpag(1000);
            ScriptManager.RegisterStartupScript(this, GetType(), "esconderLoading", "esconderLoading();", true);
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
        private void LimparCampos()
        {
            txtID.Text = string.Empty;
            txtNomAbrigo.Text = string.Empty;
            txtDscEndereco.Text = string.Empty;
            txtNumTelefone.Text = string.Empty;
            txtDscEmail.Text = string.Empty;
            txtTpoEquipamento.Text = string.Empty;
            txtNumAbrigo.Text = string.Empty;
            txtCodLog.Text = string.Empty;
            txtNumLogradouro.Text = string.Empty;
            txtCodBairro.Text = string.Empty;
            txtDscLatitude.Text = "-23,";
            txtDscLongitude.Text = "-46,";
            ddlBairro.SelectedIndex = -1;
            ddlBairro.Items.Clear();
            //DESABILITAR
            txtNomAbrigo.Enabled = true;
            txtDscEndereco.Enabled = true;
            txtNumTelefone.Enabled = true;
            txtDscEmail.Enabled = true;
            txtTpoEquipamento.Enabled = true;
            txtNumAbrigo.Enabled = true;
            //txtCodLog.Enabled = true;
            txtNumLogradouro.Enabled = true;
            //txtCodBairro.Enabled = true;
            ddlBairro.Enabled = true;
            txtDscLatitude.Enabled = true;
            txtDscLongitude.Enabled = true;

        }
        private void LimparPesquisa()
        {
            rptTabelaDados1.DataSource = null;
            rptTabelaDados1.DataBind();
        }
        private bool Valida()
        {
            Validacao validador = new Validacao();
            if (txtTipo.Text == "editar")
                if (!validador.ValidaTXT(this, txtID, "A identificação do registro (ID) deve ser informada.")) return false;

            if (!validador.ValidaTXT(this, txtNumAbrigo, "O número do abrigo deve ser informado.")) return false;
            if (!validador.ValidaTXT(this, txtNomAbrigo, "O nome do abrigo deve ser informado.")) return false;
            if (!validador.ValidaTXT(this, txtTpoEquipamento, "O tipo do equipamento deve ser informado.")) return false;
            if (!validador.ValidaTXT(this, txtNumTelefone, "O número do telefone deve ser informado.")) return false;
            if (!validador.ValidaEMAIL(this, txtDscEmail, "Informe um e-mail válido.")) return false;

            if (hdfSelecao.Value == "LogNum")
            {
                if (!validador.ValidaTXT(this, txtDscEndereco, "O nome do logradouro deve ser informado.")) return false;
                if (!validador.ValidaTXT(this, txtNumLogradouro, "O número do logradouro deve ser informado.")) return false;
                if (!validador.ValidaDDL(this, ddlBairro, "O bairro deve ser selecionado.")) return false;
                if (!validador.ValidaTXT(this, txtCodLog, "O nome do logradouro deve ser selecionado pela lista.")) return false;
            }

            if (hdfSelecao.Value == "LatLong")
            {
                if (!validador.ValidaTXT(this, txtDscLatitude, "A latitude deve ser informada.")) return false;
                if (!validador.ValidaTXT(this, txtDscLongitude, "A longitude deve ser informada.")) return false;
            }


            string[] logradouroItems1 = GetCompletionLogradouro(txtDscEndereco.Text, 10, "contextKey");
            if (!logradouroItems1.Any(item => item.Contains(txtDscEndereco.Text.ToUpper())))
            {
                ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                "swalPadrao('Atenção!', 'Nome de Logradouro não existe', 'warning')", true);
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
            new AbrigosDAL().Deletar(txtID.Text);
            btnAcaoMapa.Text = "Excluir";
            lblTitulo.Text = "Gerenciar Abrigos";
            divListar.Visible = true;
            divEditar.Visible = false;
            divMapa.Visible = false;
            divBotoes.Visible = false;
            btnAcao.Visible = true;
            //btnAlertRadio.Visible = true;
            txtDscEndereco.Enabled = true;
            CarregarGrid();
            LimparCampos();
            ScriptManager.RegisterStartupScript(this, GetType(), "esconderLoading", "esconderLoading();", true);
        }
        private void NaoDeletou()
        {
            ClientScript.RegisterClientScriptBlock(GetType(), "alert",
            "swalPadrao('Cancelado', 'Seu item está seguro :)', 'info');", true);
            lblTitulo.Text = "Gerenciar Abrigos";
            divListar.Visible = true;
            divEditar.Visible = false;
            divMapa.Visible = false;
            divBotoes.Visible = false;
            btnAcao.Visible = true;
            txtDscEndereco.Enabled = true;
            CarregarGrid();
            LimparCampos();
            ScriptManager.RegisterStartupScript(this, GetType(), "esconderLoading", "esconderLoading();", true);
        }
        public void descerpag(int n)
        {
            ScriptManager.RegisterStartupScript(this, GetType(), "scrollDown", $"window.scrollBy(0,{n});", true);
        }
        private void LatLong()
        {
            Valida();
            string txtLatLong = hdfSelecao.Value;
            if (txtLatLong == "LogNum")
            {
                if (int.TryParse(txtCodLog.Text, out int codLog) && int.TryParse(txtNumLogradouro.Text, out int numLog))
                {
                    DataTable dt = new WebServiceDAL().RetornaLatLongEndereco(codLog, numLog);
                    if (dt.Rows.Count > 0)
                    {
                        latitude = dt.Rows[0]["Latitude"].ToString();
                        longitude = dt.Rows[0]["Longitude"].ToString();
                        txtDscLatitude.Text = latitude;
                        txtDscLongitude.Text = longitude;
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
                if (txtDscLongitude.Text != "" || txtDscLongitude.Text != "")
                {
                    Formatacao formatacao = new Formatacao();
                    latitude = formatacao.FormataCoordenadas(txtDscLatitude.Text);
                    longitude = formatacao.FormataCoordenadas(txtDscLongitude.Text);
                }
                else
                {
                    divEditar.Visible = true;
                    divMapa.Visible = false;
                    divBotoes.Visible = false;
                    txtNomAbrigo.Enabled = true;
                    txtDscEndereco.Enabled = true;
                    txtNumTelefone.Enabled = true;
                    txtDscEmail.Enabled = true;
                    txtTpoEquipamento.Enabled = true;
                    txtNumAbrigo.Enabled = true;
                    //txtCodLog.Enabled = true;
                    txtNumLogradouro.Enabled = true;
                    //txtCodBairro.Enabled = true;
                    ddlBairro.Enabled = true;
                    txtDscLatitude.Enabled = true;
                    txtDscLongitude.Enabled = true;
                    btnAcaoMapa.Visible = true;
                    btnAlertRadio.Visible = true;
                    hdfSelecao.Value = "";
                    if (txtDscLatitude.Text == "")
                        ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                        "swalPadrao('Atenção!', 'Latitude deve ser informada.', 'warning')", true);
                    if (txtDscLongitude.Text == "")
                        ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                        "swalPadrao('Atenção!', 'Longitude deve ser informada.', 'warning')", true);
                }
            }
            descerpag(2000);
        }
        protected void btnCliqueMapa_Click(object sender, EventArgs e)
        {
            if (Valida())
            {
                ScriptManager.RegisterStartupScript(this, GetType(), @"AbrirModal", "openModal();", true);
            }
        }
    }
}