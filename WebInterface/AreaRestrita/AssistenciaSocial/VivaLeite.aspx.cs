using PortalSiga.Model.AreaRestrita.AssistenciaSocial;
using PortalSiga.OracleDAL.AreaRestrita;
using PortalSiga.OracleDAL.AreaRestrita.AssistenciaSocial;
using PortalSiga.OracleDAL.AreaRestrita.Consultas;
using PortalSiga.WebControls;
using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using System.Text;
using System.Globalization;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace WebInterface.AreaRestrita.AssistenciaSocial
{
    public partial class VivaLeite : PageBase
    {
        protected string latitude;
        protected string longitude;

        // Normaliza o valor da coluna COMSEA exibido na listagem. Aceita "S"/"N", "Sim"/"Não"
        // e também o texto que chega do banco com acento corrompido (ex.: "NÃ£o"), devolvendo sempre "Sim" ou "Não".
        protected static string FormataComsea(object valor)
        {
            string v = Convert.ToString(valor);
            if (string.IsNullOrWhiteSpace(v)) return string.Empty;
            v = v.Trim();
            if (v.StartsWith("S", StringComparison.OrdinalIgnoreCase)) return "Sim";
            if (v.StartsWith("N", StringComparison.OrdinalIgnoreCase)) return "Não";
            return v;
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            // Define qual permissão é necessária para acessar essa página
            PermissaoNecessaria = "AssistenciaSocial";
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
                lblTitulo.Text = "Gerenciar Viva Leite";
                ScriptManager.RegisterStartupScript(this, GetType(), "esconderLoading", "esconderLoading();", true);
            }
        }
        protected void BotaoVoltar_Click(object sender, EventArgs e)
        {
            if (divListar.Visible)
            {
                Response.Redirect("~/AreaRestrita/MenuAssistenciaSocial.aspx");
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

                    ddlBairro.Enabled = true;
                    txtNomEntidade.Enabled = true;
                    txtNomResponsavel.Enabled = true;
                    txtTelefone.Enabled = true;
                    ddlComsea.Enabled = true;
                    btnAlertRadio.Visible = true;
                    txtTotalBeneficiario.Enabled = true;
                    txtNomLog.Enabled = true;
                    txtNumLog.Enabled = true;
                    txtLatitude.Enabled = true;
                    txtLongitude.Enabled = true;
                }
                else
                {
                    CarregarGrid();
                    lblTitulo.Text = "Gerenciar Viva Leite";
                    divEditar.Visible = false;
                    divListar.Visible = true;
                    divMapa.Visible = false;
                    divBotoes.Visible = false;
                    btnAlertRadio.Visible = false;
                }
            }
        }
        protected void btnAdicionar_Click(object sender, EventArgs e)
        {
            txtTipo.Text = "adicionar";
            divListar.Visible = false;
            divEditar.Visible = true;
            divMapa.Visible = false;
            divBotoes.Visible = false;
            btnAcaoDireta.Visible = true;
            btnAcaoDireta.Text = "Adicionar";
            btnAcaoMapa.Text = "Adicionar";
            lblTitulo.Text = "Adicionar";
            btnAlertRadio.Visible = true;
            txtLatitude.Text = "-23,";
            txtLongitude.Text = "-46,";
            LimparCampos();
        }
        // Auto-complete Logradouro
        [System.Web.Services.WebMethodAttribute(), System.Web.Script.Services.ScriptMethodAttribute()]
        public static string[] GetCompletionLogradouro(string prefixText, int count, string contextKey)
        {
            List<string> txtItems = new List<string>();
            string dbValues;
            if (prefixText.Length >= 3)
            {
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
            if (txtNomLog.Text.Contains(" - "))
            {
                string nome_log = txtNomLog.Text;
                int posicaoCaractere = nome_log.LastIndexOf("- ");
                string conteudoAntes = nome_log.Substring(0, posicaoCaractere).Trim();
                nome_log = nome_log.Substring(posicaoCaractere + 1);
                txtCodLog.Text = nome_log.Trim();
                txtNomLog.Text = conteudoAntes;
                ViewState["NomLogSel"] = conteudoAntes;
            }
            else if (!string.Equals(txtNomLog.Text.Trim(), Convert.ToString(ViewState["NomLogSel"]).Trim(), StringComparison.OrdinalIgnoreCase))
            {
                txtCodLog.Text = string.Empty;
                ddlBairro.Items.Clear();
            }
            if (txtCodLog.Text != "")
            {
                CarregarBairros(txtCodLog.Text);
            }
            descerpag(1200);
            ScriptManager.RegisterStartupScript(this, GetType(), "esconderLoading", "esconderLoading();", true);
        }
        protected void btnAcao_Click(object sender, EventArgs e)
        {
            if (!Valida()) return;
            Formatacao formatacao = new Formatacao();
            string cepDigital = CepDigital.CodificarCurto(txtLatitude.Text, txtLongitude.Text);

            VivaLeiteInfo Info = new VivaLeiteInfo();
            Info.Id = txtID.Text;
            Info.NomEntidade = txtNomEntidade.Text;
            Info.NomResponsavel = txtNomResponsavel.Text;
            Info.NumTelefone = txtTelefone.Text;
            Info.IndComsea = ddlComsea.SelectedValue;
            Info.TotalBeneficiario = txtTotalBeneficiario.Text;
            Info.CodLogradouro = txtCodLog.Text;
            Info.NomLogradouro = txtNomLog.Text;
            Info.NumLogradouro = txtNumLog.Text;
            Info.CodBairro = ddlBairro.SelectedValue;
            Info.Latitude = formatacao.FormataCoordenadas(txtLatitude.Text);
            Info.Longitude = formatacao.FormataCoordenadas(txtLongitude.Text);
            Info.TipoGeometria = hdfSelecao.Value;

            switch (txtTipo.Text)
            {
                case "adicionar":
                    btnAcaoMapa.Text = "Adicionar";
                    new VivaLeiteDAL().Incluir(Info, cepDigital);
                    ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                    "swalPadrao('Sucesso!', 'Inclusão efetuada com sucesso', 'success')", true);
                    break;
                case "editar":
                    btnAcaoMapa.Text = "Atualizar";
                    new VivaLeiteDAL().Alterar(Info, cepDigital);
                    ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                    "swalPadrao('Sucesso!', 'Alteração efetuada com sucesso', 'success')", true);
                    break;
            }
            lblTitulo.Text = "Gerenciar Viva Leite";
            divListar.Visible = true;
            divEditar.Visible = false;
            divMapa.Visible = false;
            divBotoes.Visible = false;
            txtNomLog.Enabled = true;
            btnAlertRadio.Visible = true;
            CarregarGrid();
            ScriptManager.RegisterStartupScript(this, GetType(), "esconderLoading", "esconderLoading();", true);
        }
        protected void btnMapa_Click(object sender, EventArgs e)
        {
            txtNomLog.Enabled = true;
            if (divMapa.Visible && divEditar.Visible)
            {
                divEditar.Visible = true;
                divMapa.Visible = false;
                divBotoes.Visible = false;
                ddlBairro.Enabled = true;
                txtNomEntidade.Enabled = true;
                txtNomResponsavel.Enabled = true;
                txtTelefone.Enabled = true;
                ddlComsea.Enabled = true;
                txtTotalBeneficiario.Enabled = true;
                txtNomLog.Enabled = true;
                txtNumLog.Enabled = true;
                txtLatitude.Enabled = true;
                txtLongitude.Enabled = true;
                btnAcaoDireta.Visible = true;
                btnAcaoMapa.Visible = true;
                btnAlertRadio.Visible = true;
                hdfSelecao.Value = "";
                lblEnderecoAproximado.Visible = false;
            }
            else if (divEditar.Visible)
            {
                if (Valida() && hdfSelecao.Value != "undefined")
                {
                    divEditar.Visible = true;
                    divMapa.Visible = true;
                    divBotoes.Visible = true;
                    btnAcaoMapa.Visible = true;
                    btnAcaoDireta.Visible = false;
                    LatLong();
                    MostrarEnderecoAproximado();
                    MostrarAvisoEndereco();
                    txtLatitude.Text = latitude;
                    txtLongitude.Text = longitude;
                    ddlBairro.Enabled = false;
                    txtNomEntidade.Enabled = false;
                    txtNomResponsavel.Enabled = false;
                    txtTelefone.Enabled = false;
                    ddlComsea.Enabled = false;
                    txtTotalBeneficiario.Enabled = false;
                    txtNomLog.Enabled = false;
                    txtNumLog.Enabled = false;
                    txtLatitude.Enabled = false;
                    txtLongitude.Enabled = false;
                    btnAlertRadio.Visible = false;
                }
            }
            descerpag(1200);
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
        protected void btnOkMapa_Click(object sender, EventArgs e)
        {
            if (!string.IsNullOrWhiteSpace(txtLatitude.Text))
                latitude = txtLatitude.Text;
            if (!string.IsNullOrWhiteSpace(txtLongitude.Text))
                longitude = txtLongitude.Text;

            if (string.IsNullOrWhiteSpace(hdfSelecao.Value) || hdfSelecao.Value == "undefined")
                hdfSelecao.Value = "LatLong";

            PreencherEnderecoPeloPonto();
            ScriptManager.RegisterStartupScript(this, GetType(), @"mostrarMapa", "closeModal(); document.getElementById('" + btnAcao.ClientID + @"').click();", true);
        }
        private void CarregarGrid()
        {
            DataTable dt = new VivaLeiteDAL().Listar();
            if (dt != null && dt.Rows.Count > 0)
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
        private bool SemEnderecoOficial()
        {
            bool viaCepDigital = hdfSelecao.Value == "LatLong";
            bool gravadoAnteriormenteSemRua = txtTipo.Text == "editar" && txtLatitude.Text.Length > 5 && txtLatitude.Text != "-23,";
            
            return (viaCepDigital || gravadoAnteriormenteSemRua)
                && string.IsNullOrWhiteSpace(txtCodLog.Text)
                && string.IsNullOrWhiteSpace(txtNomLog.Text);
        }
        private void LimparEnderecoOficial()
        {
            txtCodLog.Text = string.Empty;
            txtNomLog.Text = string.Empty;
            ViewState["NomLogSel"] = null;
            txtNumLog.Text = string.Empty;
            ddlBairro.Items.Clear();
        }
        private bool Valida()
        {
            Validacao validador = new Validacao();
            bool semEnd = SemEnderecoOficial();

            if (hdfSelecao.Value == "LogNum")
            {
                if (!validador.ValidaTXT(this, txtNomLog, "O nome do logradouro deve ser informado")) return false;
                if (!validador.ValidaTXT(this, txtNumLog, "O número do logradouro deve ser informado")) return false;
                if (!validador.ValidaTXT(this, txtCodLog, "O nome do logradouro deve ser informado")) return false;
                string[] logradouroItems = GetCompletionLogradouro(txtNomLog.Text, 10, "contextKey");
                if (!logradouroItems.Any(item => item.Contains(txtNomLog.Text.ToUpper())))
                {
                    ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                    "swalPadrao('Atenção!', 'Nome de Logradouro não existe', 'warning')", true);
                    divMapa.Visible = false;
                    divBotoes.Visible = false;
                    return false;
                }
            }
            else if (hdfSelecao.Value == "LatLong")
            {
                if (!validador.ValidaTXT(this, txtLatitude, "A latitude deve ser informada")) return false;
                if (!validador.ValidaTXT(this, txtLongitude, "A longitude deve ser informada")) return false;
            }
            if (txtTipo.Text == "editar")
            {
                if (!validador.ValidaTXT(this, txtID, "A identificação do registro (ID) deve ser informada")) return false;
            }
            bool isLatLong = (hdfSelecao.Value == "LatLong") || (txtTipo.Text == "editar" && txtLatitude.Text.Length > 5 && txtLatitude.Text != "-23,");

            if (!validador.ValidaTXT(this, txtNomEntidade, "Nome do ponto deve ser informado")) return false;
            if (!validador.ValidaTXT(this, txtNomResponsavel, "Nome do responsável deve ser informado")) return false;
            if (!semEnd && !isLatLong && !validador.ValidaDDL(this, ddlBairro, "O bairro deve ser informado")) return false;
            if (!validador.ValidaDDL(this, ddlComsea, "O COMSEA deve ser informado")) return false;
            if (!validador.ValidaTXT(this, txtTotalBeneficiario, "O total de beneficiário deve ser informado")) return false;
            if (!validador.ValidaTXT(this, txtTelefone, "O telefone deve ser informado")) return false;
            // Telefone(s), separados por "/", com ramal opcional ("R123"): cada um precisa ter DDD + 8 dígitos (fixo)
            // ou DDD + 9 dígitos (celular, começando com 9). O ramal, quando há "R", precisa ter ao menos 1 dígito.
            foreach (string telefone in txtTelefone.Text.Split('/'))
            {
                string[] partes = telefone.Split(new[] { 'R', 'r' }, 2);
                string digitosTel = new string(partes[0].Where(char.IsDigit).ToArray());
                if (digitosTel.Length == 0 && partes.Length == 1) continue;
                bool telefoneOk = digitosTel.Length == 10 || (digitosTel.Length == 11 && digitosTel[2] == '9');
                if (telefoneOk && partes.Length > 1 && !partes[1].Any(char.IsDigit)) telefoneOk = false;
                if (!telefoneOk)
                {
                    ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                    "swalPadrao('Atenção!', 'Telefone inválido. Informe o DDD + 8 dígitos (fixo) ou 9 dígitos (celular); o ramal (R) precisa ter número.', 'warning')", true);
                    return false;
                }
            }
            if (!semEnd && !isLatLong && !validador.ValidaTXT(this, txtNomLog, "O nome do logradouro deve ser informado")) return false;
            if (!semEnd && !isLatLong && !validador.ValidaTXT(this, txtNumLog, "O número do logradouro deve ser informado")) return false;
            if (!semEnd && !isLatLong && !validador.ValidaTXT(this, txtCodLog, "O nome do logradouro deve ser selecionado da lista")) return false;

            return true;
        }
        private void Deletar()
        {
            ClientScript.RegisterClientScriptBlock(GetType(), "alert",
            "swalPadrao('Sucesso!', 'Exclusão Efetuada com sucesso', 'success')", true);
            new VivaLeiteDAL().Deletar(txtID.Text);
            
            lblTitulo.Text = "Gerenciar Viva Leite";
            divListar.Visible = true;
            divEditar.Visible = false;
            divMapa.Visible = false;
            divBotoes.Visible = false;
            txtNomLog.Enabled = true;
            CarregarGrid();
            ScriptManager.RegisterStartupScript(this, GetType(), "esconderLoading", "esconderLoading();", true);
        }
        private void NaoDeletou()
        {
            ClientScript.RegisterClientScriptBlock(GetType(), "alert",
            "swalPadrao('Cancelado', 'Seu item está seguro :)', 'info');", true);
            lblTitulo.Text = "Gerenciar Viva Leite";
            divListar.Visible = true;
            divEditar.Visible = false;
            divMapa.Visible = false;
            divBotoes.Visible = false;
            txtNomLog.Enabled = true;
            CarregarGrid();
            ScriptManager.RegisterStartupScript(this, GetType(), "esconderLoading", "esconderLoading();", true);
        }
        private void LimparCampos()
        {
            txtID.Text = string.Empty;
            txtNomEntidade.Text = string.Empty;
            txtNomResponsavel.Text = string.Empty;
            txtTotalBeneficiario.Text = string.Empty;
            ddlComsea.SelectedIndex = -1;
            txtTelefone.Text = string.Empty;
            txtNomLog.Text = string.Empty;
            txtCodLog.Text = string.Empty;
            txtNumLog.Text = string.Empty;
            ddlBairro.SelectedIndex = -1;
            txtLatitude.Text = "-23,";
            txtLongitude.Text = "-46,";
            lblEnderecoAproximado.Visible = false;

            txtNomEntidade.Enabled = true;
            txtNomResponsavel.Enabled = true;
            ddlComsea.Enabled = true;
            txtTotalBeneficiario.Enabled = true;
            txtTelefone.Enabled = true;
            ddlBairro.Enabled = true;
            txtNomLog.Enabled = true;
            txtNumLog.Enabled = true;
            txtLatitude.Enabled = true;
            txtLongitude.Enabled = true;
            ddlBairro.Items.Clear();

            // Limpar a grid
            rptTabelaDados1.DataSource = null;
            rptTabelaDados1.DataBind();
            
        }
        public void descerpag(int n)
        {
            ScriptManager.RegisterStartupScript(this, GetType(), "scrollDown", $"window.scrollBy(0,{n});", true);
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
                    if (dt != null && dt.Rows.Count > 0)
                    {
                        latitude = dt.Rows[0]["Latitude"].ToString();
                        longitude = dt.Rows[0]["Longitude"].ToString();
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
        private void CarregarBairros(string codLog)
        {
            DataTable dt1 = new ConsultaBairrosDAL().ComboBairrosRua(codLog);
            ddlBairro.DataSource = dt1;
            ddlBairro.DataBind();
            ddlBairro.Items.Insert(0, new ListItem("Selecione", ""));
        }
        protected void btnCliqueMapa_Click(object sender, EventArgs e)
        {
            if (Valida())
                ScriptManager.RegisterStartupScript(this, GetType(), @"AbrirModal", "openModal();", true);
        }
        protected void btnTabelaDados1_Click(object sender, EventArgs e)
        {
            LimparCampos();
            txtTipo.Text = hfAcao1.Value;
            txtID.Text = hfIdRegistro1.Value;

            if (hfAcao1.Value == "excluir")
            {
                divListar.Visible = true;
                divEditar.Visible = false;
                
                string scriptSwal = @"
                    swalExclusao().then(function(result) { 
                        if (result.isConfirmed) { 
                            document.getElementById('" + txtConfirmacao.ClientID + @"').value = 'Sim'; 
                            document.getElementById('" + btnExcluir.ClientID + @"').click(); 
                        } else { 
                            document.getElementById('" + txtConfirmacao.ClientID + @"').value = 'Nao'; 
                            document.getElementById('" + btnExcluir.ClientID + @"').click(); 
                        } 
                    });";
                ScriptManager.RegisterStartupScript(this, GetType(), "swal_excluir_direta", scriptSwal, true);
                ScriptManager.RegisterStartupScript(this, GetType(), "esconderLoading", "esconderLoading();", true);
                return;
            }

            divListar.Visible = false;
            divEditar.Visible = true;
            divMapa.Visible = false;
            divBotoes.Visible = false;
            VivaLeiteInfo Info = new VivaLeiteDAL().Selecionar(txtID.Text);
            if (Info == null)
            {
                ClientScript.RegisterClientScriptBlock(GetType(), "alert", "swalPadrao(\'Atenção!\', \'Registro não encontrado. Ele pode ter sido excluído por outro usuário.\', \'warning\')", true);
                CarregarGrid();
                divListar.Visible = true;
                divEditar.Visible = false;
                divMapa.Visible = false;
                divBotoes.Visible = false;
                ScriptManager.RegisterStartupScript(this, GetType(), "esconderLoading", "esconderLoading();", true);
                return;
            }
hdfSelecao.Value = string.IsNullOrWhiteSpace(Info.TipoGeometria) ? "LatLong" : Info.TipoGeometria;

            if (Info.CodLogradouro != "")
                CarregarBairros(Info.CodLogradouro);
            txtNomEntidade.Text = Info.NomEntidade;
            txtNomResponsavel.Text = Info.NomResponsavel;
            txtTelefone.Text = Info.NumTelefone;
            
            ddlComsea.ClearSelection();
            ListItem itemComsea = ddlComsea.Items.FindByValue((Info.IndComsea ?? string.Empty).Trim());
            if (itemComsea != null) itemComsea.Selected = true;

            txtTotalBeneficiario.Text = Info.TotalBeneficiario;
            txtCodLog.Text = Info.CodLogradouro;
            txtNomLog.Text = Info.NomLogradouro;
            ViewState["NomLogSel"] = Info.NomLogradouro;
            txtNumLog.Text = Info.NumLogradouro;
            
            ddlBairro.ClearSelection();
            ListItem itemBairro = string.IsNullOrEmpty(Info.CodBairro) ? null : ddlBairro.Items.FindByValue((Info.CodBairro ?? string.Empty).Trim());
            if (itemBairro != null) itemBairro.Selected = true;

            txtLatitude.Text = string.IsNullOrWhiteSpace(Info.Latitude) ? "-23," : Info.Latitude;
            txtLongitude.Text = string.IsNullOrWhiteSpace(Info.Longitude) ? "-46," : Info.Longitude;

            string cepSalvo = (string.IsNullOrEmpty(Info.Id) ? string.Empty : new VivaLeiteDAL().ObterCepDigital(Info.Id));
            if (string.IsNullOrEmpty(cepSalvo)) cepSalvo = CepDigital.CodificarCurto(Info.Latitude, Info.Longitude);
            MostrarCepDigitalNoCampo(cepSalvo);

            if (txtTipo.Text == "editar")
            {
                btnAcaoDireta.Visible = true;
                btnAcaoDireta.Text = "Alterar";
                btnAcaoMapa.Text = "Atualizar";
                lblTitulo.Text = "Atualizar";
                btnAlertRadio.Visible = true;
                // [CORRECAO-NULLREF] btnMapa nao existe mais no .aspx (so no designer antigo); a linha
                // "btnMapa.Visible = false;" causava NullReferenceException ao abrir o formulario para editar.
                btnAcaoMapa.Visible = true;
            }

            ScriptManager.RegisterStartupScript(this, GetType(), "esconderLoading", "esconderLoading();", true);
        }

        private static string NormalizaBairro(string s)
        {
            if (string.IsNullOrEmpty(s)) return string.Empty;
            string n = s.Normalize(NormalizationForm.FormD);
            StringBuilder sb = new StringBuilder();
            foreach (char c in n)
                if (CharUnicodeInfo.GetUnicodeCategory(c) != UnicodeCategory.NonSpacingMark) sb.Append(c);
            
            string x = sb.ToString().Trim().ToUpperInvariant().Replace('.', ' ').Replace('-', ' ');
            string[] partes = x.Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
            for (int i = 0; i < partes.Length; i++)
            {
                switch (partes[i])
                {
                    case "VL": partes[i] = "VILA"; break;
                    case "JD": partes[i] = "JARDIM"; break;
                    case "PQ": partes[i] = "PARQUE"; break;
                    case "CJ": case "CONJ": partes[i] = "CONJUNTO"; break;
                    case "RES": partes[i] = "RESIDENCIAL"; break;
                    case "STA": partes[i] = "SANTA"; break;
                    case "STO": partes[i] = "SANTO"; break;
                }
            }
            return string.Join(" ", partes);
        }

        private void PreencherEnderecoPeloPonto()
        {
            ViewState["AvisoEndereco"] = null;
            Formatacao f = new Formatacao();
            DataTable dt = new VivaLeiteDAL().ObterEnderecoPorPonto(f.FormataCoordenadas(txtLatitude.Text), f.FormataCoordenadas(txtLongitude.Text));
            if (dt == null || dt.Rows.Count == 0)
            {
                LimparEnderecoOficial();
                return;
            }

            DataRow dr = dt.Rows[0];
            string codLog = dr["COD_LOGRADOURO"].ToString().Trim();
            string nomLog = dr["NOM_LOGRADOURO"].ToString().Trim().ToUpperInvariant();

            txtCodLog.Text = codLog;
            txtNomLog.Text = nomLog;
            ViewState["NomLogSel"] = nomLog;

            decimal numAprox;
            txtNumLog.Text = (decimal.TryParse(dr["NUM_APROXIMADO"].ToString(), out numAprox) && numAprox > 0)
                ? Convert.ToInt64(numAprox).ToString() : string.Empty;

            CarregarBairros(codLog);
            string nomBairro = dr["NOM_BAIRRO"].ToString().Trim();
            ListItem achado = null;
            foreach (ListItem it in ddlBairro.Items)
                if (it.Value != "" && NormalizaBairro(it.Text) == NormalizaBairro(nomBairro)) { achado = it; break; }
            ddlBairro.ClearSelection();
            if (achado != null) achado.Selected = true;

            ViewState["AvisoEndereco"] = null;
        }

        private void MostrarCepDigitalNoCampo(string codigoCurtoOuCompleto)
        {
            string completo = CepDigital.Completar(codigoCurtoOuCompleto);
            if (string.IsNullOrEmpty(completo)) return;
            ScriptManager.RegisterStartupScript(this, GetType(), "cepDigitalCampo",
                "(function(){var c=document.getElementById('txtPlusCode'); if (c) { c.value = '" + HttpUtility.JavaScriptStringEncode(completo) + "'; }})();", true);
        }

        private void MostrarEnderecoAproximado()
        {
            string enderecoAproximado = new VivaLeiteDAL().ObterEnderecoProximo(latitude, longitude);
            string cepDigital = CepDigital.Completar(CepDigital.CodificarCurto(latitude, longitude));
            string texto = string.Empty;
            if (!string.IsNullOrEmpty(enderecoAproximado))
            {
                texto = "\U0001F4CD Próximo à " + Server.HtmlEncode(enderecoAproximado);
                if (cepDigital != "") texto += " &middot; Cep Digital: " + cepDigital;
                lblEnderecoAproximado.ToolTip = "Referência aproximada (lote mais próximo do ponto). Não substitui o endereço informado.";
            }
            else if (cepDigital != "")
            {
                texto = "\U0001F4CD Sem endereço oficial a até 200 m &middot; Cep Digital: " + cepDigital;
                lblEnderecoAproximado.ToolTip = "Local sem endereço oficial: será gravado com a coordenada e o Cep Digital.";
            }
            if (texto != "")
            {
                lblEnderecoAproximado.Text = texto;
                lblEnderecoAproximado.Visible = true;
                MostrarCepDigitalNoCampo(cepDigital);
            }
            else
            {
                lblEnderecoAproximado.Visible = false;
            }
        }

        private void MostrarAvisoEndereco()
        {
            string aviso = Convert.ToString(ViewState["AvisoEndereco"]);
            if (string.IsNullOrEmpty(aviso)) return;
            ViewState["AvisoEndereco"] = null;
            ClientScript.RegisterClientScriptBlock(GetType(), "alertEndereco",
                "swalPadrao('Atenção!', '" + HttpUtility.JavaScriptStringEncode(aviso) + "', 'warning')", true);
        }
    }
}