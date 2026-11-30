using PortalSiga.Model.AreaRestrita.Conselhos;
using PortalSiga.OracleDAL.AreaRestrita;
using PortalSiga.OracleDAL.AreaRestrita.Consultas;
using PortalSiga.OracleDAL.AreaRestrita.Conselhos;
using PortalSiga.WebControls;
using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Globalization;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web;

namespace WebInterface.AreaRestrita.Conselhos
{
    public partial class Conselhos : PageBase
    {
        protected string latitude;
        protected string longitude;
        protected string ClassFiscal;
        protected void Page_Load(object sender, EventArgs e)
        {
            // Define qual permissão é necessária para acessar essa página
            PermissaoNecessaria = "Conselhos";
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
                lblTitulo.Text = "Gerenciar Conselhos";
                ScriptManager.RegisterStartupScript(this, GetType(), "esconderLoading", "esconderLoading();", true);
            }
        }
        protected void BotaoVoltar_Click(object sender, EventArgs e)
        {
            if (divListar.Visible)
            {
                Response.Redirect("~/AreaRestrita/MenuConselhos.aspx");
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
                    lblEnderecoAproximado.Visible = false;

                    if (txtTipo.Text == "excluir")
                    {
                        ddlBairroAbrange.Enabled = false;
                        txtNomLog.Enabled = false;
                        ddlBairro.Enabled = false;
                        txtNomEquipamento.Enabled = false;
                        Msg1.Enabled = false;
                        txtNumTelefone.Enabled = false;
                        txtDscEmail.Enabled = false;
                        ddlInternet.Enabled = false;
                        txtDscFuncionamento.Enabled = false;
                        txtCodSetor.Enabled = false;
                        txtCodQuadra.Enabled = false;
                        txtCodLote.Enabled = false;
                        txtCodLog.Enabled = false;
                        txtNumLogradouro.Enabled = false;
                        txtDscAtendimento.Enabled = false;
                        txtDscLatitude.Enabled = false;
                        txtDscLongitude.Enabled = false;
                        ddlBairroAbrange.Enabled = false;
                        txtBairrosAbrange.Enabled = false;
                        FileUploadImg.Enabled = false;
                        btnIncluirBairro.Enabled = false;
                        btnCarregar.Enabled = false;
                        txtDscLatitude.Enabled = false;
                        txtDscLongitude.Enabled = false;
                    }
                    else
                    {
                        txtNomLog.Enabled = true;
                        ddlBairro.Enabled = true;
                        txtNomEquipamento.Enabled = true;
                        Msg1.Enabled = true;
                        txtNumTelefone.Enabled = true;
                        txtDscEmail.Enabled = true;
                        ddlInternet.Enabled = true;
                        btnAlertRadio.Visible = true;
                        txtDscFuncionamento.Enabled = true;
                        ddlBairroAbrange.Enabled = true;
                        txtCodLog.Enabled = true;
                        txtNumLogradouro.Enabled = true;
                        txtDscAtendimento.Enabled = true;
                        txtDscLatitude.Enabled = true;
                        txtDscLongitude.Enabled = true;
                        ddlBairroAbrange.Enabled = true;
                        txtBairrosAbrange.Enabled = true;
                        FileUploadImg.Enabled = true;
                        btnIncluirBairro.Enabled = true;
                        btnCarregar.Enabled = true;
                        txtDscLatitude.Enabled = true;
                        txtDscLongitude.Enabled = true;
                    }
                }
                else
                {
                    LimparSelecaoGrid();
                    lblTitulo.Text = "Gerenciar Conselhos";
                    divEditar.Visible = false;
                    divListar.Visible = true;
                    divMapa.Visible = false;
                    divBotoes.Visible = false;
                    btnAlertRadio.Visible = false;
                }
            }
        }
        protected void btnIncluirBairro_Click(object sender, EventArgs e)
        {
            if (!string.IsNullOrEmpty(ddlBairroAbrange.SelectedValue))
            {
                string bairroSelecionado = ddlBairroAbrange.SelectedItem.Text;
                string[] bairrosAdicionados = txtBairrosAbrange.Text.Split(new[] { "; " }, StringSplitOptions.RemoveEmptyEntries);

                if (!bairrosAdicionados.Contains(bairroSelecionado))
                {
                    if (!string.IsNullOrEmpty(txtBairrosAbrange.Text))
                    {
                        txtBairrosAbrange.Text += "; ";
                    }
                    txtBairrosAbrange.Text += bairroSelecionado;
                }
                else
                {
                    ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                    "swalPadrao('Atenção!', 'Este bairro já foi adicionado.', 'warning')", true);
                }
            }
            ScriptManager.RegisterStartupScript(this, GetType(), "esconderLoading", "esconderLoading();", true);
            descerpag(200);
        }
        protected void Msg1_Click(object sender, ImageClickEventArgs e)
        {
            string Mensagem;
            if (txtTipo.Text == "adicionar")
            {
                Mensagem = "Selecione um bairro na lista ao lado e clique em Incluir.";
            }
            else
            {
                Mensagem = "Selecione um bairro na lista ao lado e clique em Incluir.";
            }
            descerpag(200);
            ClientScript.RegisterClientScriptBlock(GetType(), "alert",
            "swalPadrao('Informação!', '" + Mensagem + "', 'info')", true);
        }
        private void CarregarGrid()
        {
            DataTable dt = new ConselhoDAL().Listar();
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
        protected void btnAdicionar_Click(object sender, EventArgs e)
        {
            // CORREÇÃO BUG 1: zera a seleção anterior do grid, senão o "novo registro" era gravado como editar/excluir do último item clicado
            LimparSelecaoGrid();
            txtTipo.Text = "adicionar";
            divListar.Visible = false;
            divEditar.Visible = true;
            btnAlertRadio.Visible = true;
            //divMapa.Visible = false;
            //divBotoes.Visible = false;
            btnAcao.Text = "Adicionar";
            btnAcaoMapa.Text = "Adicionar";
            btnAcaoDireta.Text = "Adicionar";
            btnAcaoDireta.Visible = true;
            lblTitulo.Text = "Adicionar";
            LimparCampos();
        }
        protected void btnAcao_Click(object sender, EventArgs e)
        {
            if (!Valida()) return;
            Formatacao formatacao = new Formatacao();
            // CEP DIGITAL: calculado no servidor a partir da coordenada FINAL (a que vai para o banco), então nunca fica
            // fora de sincronia com ela. Grava só o código curto (sem o prefixo fixo 588M da cidade).
            string cepDigital = CepDigital.CodificarCurto(txtDscLatitude.Text, txtDscLongitude.Text);
            bool semEnderecoOficial = SemEnderecoOficial();
            string textoBairro = ddlBairro.SelectedItem == null ? string.Empty : ddlBairro.SelectedItem.Text;
            var info = new ConselhoInfo
            {
                ID = txtID.Text,   // CORREÇÃO BUG 1: usa o ID do formulário, não o hidden field do grid (que pode estar velho)
                // Local sem endereço oficial: o Cep Digital completo (588M....) faz o papel de endereço
                DscEndereco = semEnderecoOficial
                    ? "Cep Digital: " + CepDigital.Completar(cepDigital)
                    : $"{txtNomLog.Text}, {txtNumLogradouro.Text} - {textoBairro}",
                NomEquipamento = txtNomEquipamento.Text,
                NumTelefone = txtNumTelefone.Text,
                DscEmail = txtDscEmail.Text,
                IndInternet = ddlInternet.SelectedValue,
                DscFuncionamento = txtDscFuncionamento.Text,
                DscBairrosAbrange = txtBairrosAbrange.Text,
                DscLinkImagem = hdnUrlImg.Value,
                CodSetor = txtCodSetor.Text,
                Codquadra = txtCodQuadra.Text,
                CodLote = txtCodLote.Text,
                NomBairro = (textoBairro == "Selecione") ? "" : textoBairro,
                CodBairro = ddlBairro.SelectedItem == null ? string.Empty : ddlBairro.SelectedItem.Value,
                CodLogradouro = txtCodLog.Text,
                NumLogradouro = txtNumLogradouro.Text,
                DscAtendimento = txtDscAtendimento.Text,
                DscLatitude = formatacao.FormataCoordenadas(txtDscLatitude.Text),
                DscLongitude = formatacao.FormataCoordenadas(txtDscLongitude.Text),
                TpoGeometria = hdfSelecao.Value
            };
            info.TpoGeometria = TipoGeometriaParaGravar(info);

            // CORREÇÃO BUG 1: txtTipo já é definido em btnAdicionar_Click / btnTabelaDados1_Click.
            // Antes era sobrescrito por hfAcao1 (valor da última ação do grid), transformando "Novo registro" em editar/excluir.
            switch (txtTipo.Text)
            {
                case "adicionar":
                new ConselhoDAL().Incluir(info, cepDigital);
                ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                                "swalPadrao('Sucesso!', 'Inclusão efetuada com sucesso', 'success')", true);
                    break;
                case "editar":
                    new ConselhoDAL().Alterar(info, cepDigital);
                ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                                "swalPadrao('Sucesso!', 'Alteração efetuada com sucesso', 'success')", true);
                    break;
            }
            LimparCampos();
            LimparSelecaoGrid();
            CarregarGrid();
            lblTitulo.Text = "Gerenciar Conselhos";
            divListar.Visible = true;
            divEditar.Visible = false;
            divBotoes.Visible = false;
            divMapa.Visible = false;
            btnAlertRadio.Visible = true;
            ScriptManager.RegisterStartupScript(this, GetType(), "esconderLoading", "esconderLoading();", true);
        }
        // Define o tipo de geometria a enviar ao package: se o usuário escolheu pelo Ver Mapa / Cep Digital, vale o
        // hdfSelecao (LatLong ou LogNum). No salvar direto (hdfSelecao vazio): coordenada válida preenchida => LatLong;
        // senão logradouro + número => LogNum. Evita enviar tipo vazio ao package (ORA-06592).
        private string TipoGeometriaParaGravar(ConselhoInfo info)
        {
            string tpo = hdfSelecao.Value;
            if (tpo == "LatLong" || tpo == "LogNum") return tpo;

            bool temCoordenada = txtDscLatitude.Text.Length > 5 && txtDscLatitude.Text != "-23,"
                              && txtDscLongitude.Text.Length > 5 && txtDscLongitude.Text != "-46,";
            if (temCoordenada) return "LatLong";
            if (!string.IsNullOrWhiteSpace(info.CodLogradouro) && !string.IsNullOrWhiteSpace(info.NumLogradouro)) return "LogNum";
            return tpo;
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
                // CORREÇÃO BUG 12: nome digitado à mão (sem escolher na lista) não pode manter o código do logradouro anterior
                txtCodLog.Text = string.Empty;
                ddlBairro.Items.Clear();
                LimparClassificacaoFiscal();
            }
            if (txtCodLog.Text != "")
            {
                CarregarBairros(txtCodLog.Text);
            }
            if (txtNumLogradouro.Text != "" && txtCodLog.Text != "")
            {
                SQL();
            }
            descerpag(1000);
            ScriptManager.RegisterStartupScript(this, GetType(), "esconderLoading", "esconderLoading();", true);
        }
        protected void txtNumLogradouro_TextChanged(object sender, EventArgs e)
        {
            if (txtCodLog.Text != "")
                SQL();
            descerpag(1000);
            ScriptManager.RegisterStartupScript(this, GetType(), "esconderLoading", "esconderLoading();", true);
        }
        private void LimparClassificacaoFiscal()
        {
            txtCodSetor.Text = string.Empty;
            txtCodQuadra.Text = string.Empty;
            txtCodLote.Text = string.Empty;
        }
        private void SQL()
        {
            // CORREÇÃO BUG 2: ClassFiscal ficava null quando não achava registro (ou número inválido) e
            // ClassFiscal.Length estourava NullReferenceException; também mantinha setor/quadra/lote do endereço anterior.
            ClassFiscal = null;
            LimparClassificacaoFiscal();
            if (int.TryParse(txtCodLog.Text, out int codLog) && int.TryParse(txtNumLogradouro.Text, out int numLog))
            {
                DataTable dt = new WebServiceDAL().RetornaSQL(codLog, numLog);
                if (dt != null && dt.Rows.Count > 0)
                {
                    ClassFiscal = dt.Rows[0]["CLASS_FISCAL"].ToString();
                }
                else
                {
                    ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                    "swalPadrao('Atenção!', 'Nenhum registro encontrado.', 'warning')", true);
                }
            }
            if (!string.IsNullOrEmpty(ClassFiscal) && ClassFiscal.Length == 10 && ClassFiscal[2] == '.' && ClassFiscal[6] == '.')
            {
                // Divide a classe fiscal em partes (setor, quadra e lote) e atribui aos campos de texto correspondentes
                txtCodSetor.Text = ClassFiscal.Substring(0, 2).Trim();
                txtCodQuadra.Text = ClassFiscal.Substring(3, 3).Trim();
                txtCodLote.Text = ClassFiscal.Substring(7, 3).Trim();
            }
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
                btnAcaoDireta.Visible = true;
                txtNomLog.Enabled = true;
                ddlBairro.Enabled = true;
                txtNomEquipamento.Enabled = true;
                Msg1.Enabled = true;
                txtNumTelefone.Enabled = true;
                txtDscEmail.Enabled = true;
                ddlInternet.Enabled = true;
                txtDscFuncionamento.Enabled = true;
                txtCodLog.Enabled = true;
                txtNumLogradouro.Enabled = true;
                txtDscAtendimento.Enabled = true;
                ddlBairroAbrange.Enabled = true;
                txtBairrosAbrange.Enabled = true;
                FileUploadImg.Enabled = true;
                btnIncluirBairro.Enabled = true;
                btnCarregar.Enabled = true;
                txtDscLatitude.Enabled = true;
                txtDscLongitude.Enabled = true;
                txtDscLatitude.Enabled = true;
                txtDscLongitude.Enabled = true;
                btnAcaoMapa.Visible = true;
                btnAlertRadio.Visible = true;
                hdfSelecao.Value = "";
                lblEnderecoAproximado.Visible = false;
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
                    LatLong();
                    MostrarEnderecoAproximado();
                    txtNomLog.Enabled = false;
                    ddlBairro.Enabled = false;
                    txtNomEquipamento.Enabled = false;
                    Msg1.Enabled = false;
                    txtNumTelefone.Enabled = false;
                    txtDscEmail.Enabled = false;
                    ddlInternet.Enabled = false;
                    txtDscFuncionamento.Enabled = false;
                    ddlBairroAbrange.Enabled = false;
                    txtCodSetor.Enabled = false;
                    txtCodQuadra.Enabled = false;
                    txtCodLote.Enabled = false;
                    txtCodLog.Enabled = false;
                    txtNumLogradouro.Enabled = false;
                    txtDscAtendimento.Enabled = false;
                    txtDscLatitude.Enabled = false;
                    txtDscLongitude.Enabled = false;
                    ddlBairroAbrange.Enabled = false;
                    txtBairrosAbrange.Enabled = false;
                    FileUploadImg.Enabled = false;
                    btnIncluirBairro.Enabled = false;
                    btnCarregar.Enabled = false;
                    txtDscLatitude.Enabled = false;
                    txtDscLongitude.Enabled = false;
                    btnAlertRadio.Visible = false;
                    btnConfirmar.Visible = true;
                    descerpag(1000);
                    ScriptManager.RegisterStartupScript(this, GetType(), "esconderLoading", "esconderLoading();", true);
                }
                // CORREÇÃO BUG 15: para ABRIR o mapa só se exige o que o mapa precisa (lat/long ou logradouro+número);
                // a validação completa continua no botão de gravar (btnAcao_Click)
                else if (hdfSelecao.Value != "undefined" && ValidaParaMapa())
                {
                    divEditar.Visible = true;
                    divMapa.Visible = true;
                    divBotoes.Visible = true;
                    btnAcaoMapa.Visible = true;
                    btnMapa.Visible = false; // Removido do mapa a pedido do usuario
                    btnAcaoDireta.Visible = false;
                    LatLong();
                    MostrarEnderecoAproximado();
                    MostrarAvisoEndereco();
                    txtNomLog.Enabled = false;
                    ddlBairro.Enabled = false;
                    txtNomEquipamento.Enabled = false;
                    Msg1.Enabled = false;
                    txtNumTelefone.Enabled = false;
                    txtDscEmail.Enabled = false;
                    ddlInternet.Enabled = false;
                    txtDscFuncionamento.Enabled = false;
                    txtCodSetor.Enabled = false;
                    txtCodQuadra.Enabled = false;
                    txtCodLote.Enabled = false;
                    txtCodLog.Enabled = false;
                    txtNumLogradouro.Enabled = false;
                    txtDscAtendimento.Enabled = false;
                    txtDscLatitude.Enabled = false;
                    txtDscLongitude.Enabled = false;
                    ddlBairroAbrange.Enabled = false;
                    txtBairrosAbrange.Enabled = false;
                    FileUploadImg.Enabled = false;
                    btnIncluirBairro.Enabled = false;
                    btnCarregar.Enabled = false;
                    txtDscLatitude.Enabled = false;
                    txtDscLongitude.Enabled = false;
                    ScriptManager.RegisterStartupScript(this, GetType(), "esconderLoading", "esconderLoading();", true);
                    btnAlertRadio.Visible = false;
                    btnConfirmar.Visible = false;
                    descerpag(1000);
                }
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
        private void LimparCampos()
        {
            txtID.Text = string.Empty;
            txtNomLog.Text = string.Empty;
            ViewState["NomLogSel"] = null;
            hdfSelecao.Value = string.Empty;
            lblEnderecoAproximado.Visible = false;
            // CORREÇÃO BUG 3: imagem do cadastro anterior vazava para o novo registro
            hdnUrlImg.Value = string.Empty;
            lblUrlImg.Text = "Nenhum arquivo carregado.";
            ddlBairro.SelectedIndex = -1;
            txtNomEquipamento.Text = "Conselho Tutelar ";
            txtNumTelefone.Text = string.Empty;
            txtDscEmail.Text = string.Empty;
            ddlInternet.SelectedIndex = -1;
            ddlBairroAbrange.SelectedIndex = -1;
            txtBairrosAbrange.Text = string.Empty;
            txtDscFuncionamento.Text = string.Empty;
            ddlBairroAbrange.Text = string.Empty;
            txtCodSetor.Text = string.Empty;
            txtCodQuadra.Text = string.Empty;
            txtCodLote.Text = string.Empty;
            txtCodLog.Text = string.Empty;
            txtNumLogradouro.Text = string.Empty;
            txtDscAtendimento.Text = string.Empty;
            txtDscLatitude.Text = "-23,";
            txtDscLongitude.Text = "-46,";
            txtNomLog.Enabled = true;
            ddlBairro.Enabled = true;
            txtBairrosAbrange.Enabled = true;
            txtNumTelefone.Enabled = true;
            txtDscEmail.Enabled = true;
            ddlInternet.Enabled = true;
            txtDscFuncionamento.Enabled = true;
            ddlBairroAbrange.Enabled = true;
            txtCodLog.Enabled = true;
            txtNumLogradouro.Enabled = true;
            txtDscAtendimento.Enabled = true;
            txtDscLatitude.Enabled = true;
            txtDscLongitude.Enabled = true;
            ddlBairroAbrange.Enabled = true;
            txtBairrosAbrange.Enabled = true;
            FileUploadImg.Enabled = true;
            btnIncluirBairro.Enabled = true;
            btnCarregar.Enabled = true;
            txtDscLatitude.Enabled = true;
            txtDscLongitude.Enabled = true;
            // CORREÇÃO BUG 6: depois de visualizar uma exclusão o nome ficava travado (disabled) no "Novo registro"
            txtNomEquipamento.Enabled = true;
            Msg1.Enabled = true;
            ddlBairro.Items.Clear();
        }
        private void LimparSelecaoGrid()
        {
            hfAcao1.Value = string.Empty;
            hfIdRegistro1.Value = string.Empty;
        }
        // NOVO: legenda "Próximo à ..." abaixo do preview do mapa (geocodificação reversa).
        // Só informativo - não preenche nem altera nenhum campo de endereço.
        private void MostrarEnderecoAproximado()
        {
            string enderecoAproximado = new ConselhoDAL().ObterEnderecoProximo(latitude, longitude);
            string cepDigital = CepDigital.Completar(CepDigital.CodificarCurto(latitude, longitude));
            string texto = string.Empty;
            if (!string.IsNullOrEmpty(enderecoAproximado))
            {
                texto = "📍 Próximo à " + Server.HtmlEncode(enderecoAproximado);
                if (cepDigital != "") texto += " &middot; Cep Digital: " + cepDigital;
                lblEnderecoAproximado.ToolTip = "Referência aproximada (lote mais próximo do ponto). Não substitui o endereço informado.";
            }
            else if (cepDigital != "")
            {
                // Sem endereço oficial perto: o Cep Digital é a referência do local
                texto = "📍 Sem endereço oficial a até 200 m &middot; Cep Digital: " + cepDigital;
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
        private void LimparPesquisa()
        {
            rptTabelaDados1.DataSource = null;
            rptTabelaDados1.DataBind();
        }
        protected void btnCarregar_Click(object sender, EventArgs e)
        {
            string strNomeArq = string.Empty;
            try
            {
                if (FileUploadImg.HasFile)
                {
                    strNomeArq = FileUploadImg.FileName;
                    // CORREÇÃO BUG 8: só aceita imagem (antes aceitava qualquer extensão numa pasta publicada)
                    string extensao = Path.GetExtension(strNomeArq).ToLowerInvariant();
                    if (Array.IndexOf(new[] { ".jpg", ".jpeg", ".png", ".gif", ".webp" }, extensao) < 0)
                    {
                        ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                        "swalPadrao('Atenção!', 'Envie somente imagens (JPG, PNG, GIF ou WEBP).', 'warning')", true);
                        return;
                    }
                    // Caminho para salvar o arquivo
                    string savePath = "D://Sites//SIGA//producao//files-siga//assistencia_social//abrangencia//" + strNomeArq;
                    if (!File.Exists(savePath))
                    {
                        FileUploadImg.SaveAs(savePath);
                        lblUrlImg.Text = "O arquivo " + strNomeArq + " ja está Carregado.";
                        hdnUrlImg.Value = strNomeArq;
                        // CORREÇÃO BUG 7: removido o rebind de rptTabelaDados1 com o SP_SELECT de um único registro
                        // (corrompia a listagem ao voltar da edição depois de carregar uma imagem)
                    }
                    else
                    {
                        ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                        "swalPadrao('Atenção!', 'Já existe um arquivo com este nome.<br />Renomeie na sua máquina antes de carregar novamente.', 'warning')", true);
                        return;
                    }
                }
            }
            catch (UnauthorizedAccessException ex)
            {
                WebUtil.Alert("Erro:" + ex.Message, Page);
            }
            descerpag(1000);
        }
        private bool Valida()
        {
            bool ok = ValidaCampos();
            // CORREÇÃO BUG 10: se a validação falha, o overlay de "loading" (mostrarLoading no OnClientClick) ficava preso
            if (!ok)
                ScriptManager.RegisterStartupScript(this, GetType(), "esconderLoading", "esconderLoading();", true);
            return ok;
        }
        private bool ValidaCampos()
        {
            Validacao validador = new Validacao();
            if (hdfSelecao.Value == "LogNum")
            {
                if (!validador.ValidaTXT(this, txtNomLog, "O nome do logradouro deve ser informado.")) return false;
                if (!validador.ValidaTXT(this, txtNumLogradouro, "O número do logradouro deve ser informado.")) return false;
                if (!validador.ValidaTXT(this, txtCodLog, "O nome do logradouro deve ser informado.")) return false;
            }
            else if (hdfSelecao.Value == "LatLong")
            {
                if (!validador.ValidaTXT(this, txtDscLatitude, "A latitude deve ser informada.")) return false;
                if (!validador.ValidaTXT(this, txtDscLongitude, "A longitude deve ser informada.")) return false;
            }

            if (txtTipo.Text == "editar")
                if (!validador.ValidaTXT(this, txtID, "A identificação do registro (ID) deve ser informada.")) return false;

            // CEP DIGITAL: local sem endereço oficial (ponto marcado/convertido sem logradouro) é válido; o que o
            // identifica é a coordenada + o Cep Digital. Nesse caso o endereço, o bairro e a classificação fiscal
            // não são exigidos, mas a coordenada precisa estar completa e dentro da área do Cep Digital (588M).
            bool semEnd = SemEnderecoOficial();
            if (semEnd && string.IsNullOrEmpty(CepDigital.CodificarCurto(txtDscLatitude.Text, txtDscLongitude.Text)))
            {
                ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                "swalPadrao('Atenção!', 'A latitude/longitude está incompleta ou fora de Santo André. Confira o ponto ou o Cep Digital.', 'warning')", true);
                return false;
            }

            bool isLatLong = (hdfSelecao.Value == "LatLong") || (txtTipo.Text == "editar" && txtDscLatitude.Text.Length > 5 && txtDscLatitude.Text != "-23,");
            if (!semEnd && !isLatLong && !validador.ValidaDDL(this, ddlBairro, "O Bairro do Endereço Oficial (parte inferior do formulário) deve ser selecionado.")) return false;
            if (!semEnd && !isLatLong && !validador.ValidaTXT(this, txtNomLog, "O endereço deve ser informado.")) return false;
            if (!validador.ValidaTXT(this, txtNomEquipamento, "O nome do equipamento deve ser informado.")) return false;
            if (!validador.ValidaTXT(this, txtNumTelefone, "O telefone deve ser informado.")) return false;
            // Telefone(s) da unidade: o campo guarda informações de contato — vários telefones (com ou sem DDD)
            // separados por "/" e texto livre junto (ex.: "Plantão das 17h às 8h: 93342-3327").
            // Regra leve: cada parte precisa conter ao menos um número com 8 ou mais dígitos
            // (espaços, pontos, hífens e parênteses dentro do número não contam como separação).
            foreach (string parte in txtNumTelefone.Text.Split('/'))
            {
                if (string.IsNullOrWhiteSpace(parte)) continue; // separador sobrando no fim não invalida
                string semMascara = Regex.Replace(parte, @"[\s\.\-\(\)]", "");
                if (Regex.IsMatch(semMascara, @"\d{8,}")) continue;
                string trecho = Regex.Replace(parte.Trim(), @"\s+", " ");
                if (trecho.Length > 40) trecho = trecho.Substring(0, 40) + "...";
                string msg = "Informação de telefone inválida em: \"" + trecho + "\". Cada parte separada por \"/\" precisa conter um número com 8 ou mais dígitos (com ou sem DDD). Exemplos: 4455-5577, (11) 4455-5577, (11) 94455-5577.";
                msg = msg.Replace("\\", "\\\\").Replace("'", "\\'").Replace("\r", " ").Replace("\n", " ");
                ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                    "swalPadrao('Atenção!', '" + msg + "', 'warning')", true);
                return false;
            }
            if (!validador.ValidaTXT(this, txtDscEmail, "O e-mail deve ser informado.")) return false;
            if (!validador.ValidaTXT(this, txtBairrosAbrange, "Os bairros abrangidos devem ser informados.")) return false;
            if (!validador.ValidaDDL(this, ddlInternet, "Informe se a informação será disponibilizada na internet.")) return false;
            if (!validador.ValidaTXT(this, txtDscFuncionamento, "O funcionamento deve ser informado.")) return false;
            
            // Quando a origem é o CEP Digital (LatLong) e achamos um endereço próximo, não obrigamos número, setor, quadra e lote,
            // permitindo gravar apenas o nome da rua aproximada com as coordenadas.
            if (!semEnd && !isLatLong && !validador.ValidaTXT(this, txtCodSetor, "O código do setor deve ser informado.")) return false;
            if (!semEnd && !isLatLong && !validador.ValidaTXT(this, txtCodQuadra, "O código da quadra deve ser informado.")) return false;
            if (!semEnd && !isLatLong && !validador.ValidaTXT(this, txtCodLote, "O código do lote deve ser informado.")) return false;
            if (!semEnd && !isLatLong && !validador.ValidaTXT(this, txtNumLogradouro, "O número do logradouro deve ser informado.")) return false;
            
            if (!validador.ValidaTXT(this, txtDscAtendimento, "O descrição do atendimento deve ser informado.")) return false;

            if (semEnd) return true;

            if (!isLatLong)
            {
                string[] logradouroItems1 = GetCompletionLogradouro(txtNomLog.Text, 10, "contextKey");
                if (!logradouroItems1.Any(item => item.Contains(txtNomLog.Text.ToUpper())))
                {
                    ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                    "swalPadrao('Atenção!', 'O nome do logradouro não existe.', 'warning')", true);
                    divMapa.Visible = false;
                    divBotoes.Visible = false;
                    return false;
                }
            }
            return true;
        }
        private void Deletar()
        {
            // CORREÇÃO BUG 9: exclui primeiro; a mensagem de sucesso só é registrada se o DELETE não lançar erro
            new ConselhoDAL().Deletar(txtID.Text);
            ClientScript.RegisterClientScriptBlock(GetType(), "alert",
            "swalPadrao('Sucesso!', 'Exclusão Efetuada com sucesso', 'success')", true);
            btnAcaoMapa.Text = "Excluir";
            divListar.Visible = true;
            divEditar.Visible = false;
            divMapa.Visible = false;
            divBotoes.Visible = false;
            btnAlertRadio.Visible = false;
            txtNomLog.Enabled = true;
            lblTitulo.Text = "Gerenciar Conselhos";
            CarregarGrid();
            CarregarCombos();
            LimparCampos();
            LimparSelecaoGrid();
            ScriptManager.RegisterStartupScript(this, GetType(), "esconderLoading", "esconderLoading();", true);
        }
        private void NaoDeletou()
        {
            ClientScript.RegisterClientScriptBlock(GetType(), "alert",
            "swalPadrao('Cancelado', 'Seu item está seguro :)', 'info');", true);
            divListar.Visible = true;
            divEditar.Visible = false;
            divMapa.Visible = false;
            divBotoes.Visible = false;
            btnAlertRadio.Visible = false;
            txtNomLog.Enabled = true;
            lblTitulo.Text = "Gerenciar Conselhos";
            CarregarGrid();
            CarregarCombos();
            LimparCampos();
            LimparSelecaoGrid();
            ScriptManager.RegisterStartupScript(this, GetType(), "esconderLoading", "esconderLoading();", true);
        }
        private void CarregarCombos()
        {
            DataTable dt1 = new ConsultaBairrosDAL().ComboBairros();
            ddlBairroAbrange.DataSource = dt1;
            ddlBairroAbrange.DataBind();
            ddlBairroAbrange.Items.Insert(0, new ListItem("Selecione", ""));
        }
        public void descerpag(int n)
        {
            ScriptManager.RegisterStartupScript(this, GetType(), "scrollDown", $"window.scrollBy(0,{n});", true);
        }
        private void LatLong()
        {
            // CORREÇÃO BUG 15: removida a chamada Valida() daqui (o resultado era ignorado, mas disparava os
            // alertas de "campo obrigatório" e o loading preso ao abrir o mapa sem endereço preenchido)
            string txtLatLong = hdfSelecao.Value;
            if (txtLatLong == "LogNum")
            {
                if (int.TryParse(txtCodLog.Text, out int codLog) && int.TryParse(txtNumLogradouro.Text, out int numLog))
                {
                    DataTable dt = new WebServiceDAL().RetornaLatLongEndereco(codLog, numLog);
                    if (dt != null && dt.Rows.Count > 0)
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
                Formatacao formatacao = new Formatacao();
                latitude = formatacao.FormataCoordenadas(txtDscLatitude.Text);
                longitude = formatacao.FormataCoordenadas(txtDscLongitude.Text);
            }
        }
        protected void btnOkMapa_Click(object sender, EventArgs e)
        {
            if (!string.IsNullOrWhiteSpace(txtDscLatitude.Text))
                latitude = txtDscLatitude.Text;
            if (!string.IsNullOrWhiteSpace(txtDscLongitude.Text))
                longitude = txtDscLongitude.Text;

            if (string.IsNullOrWhiteSpace(hdfSelecao.Value) || hdfSelecao.Value == "undefined")
                hdfSelecao.Value = "LatLong";

            // NOVO: o ponto escolhido no mapa passa a definir o endereço (substitui logradouro, número, bairro e classificação fiscal)
            PreencherEnderecoPeloPonto();
            ScriptManager.RegisterStartupScript(this, GetType(), @"mostrarMapa", "closeModal(); document.getElementById('" + btnAcao.ClientID + @"').click();", true);
        }
        protected void btnCliqueMapa_Click(object sender, EventArgs e)
        {
            // CORREÇÃO BUG 15: sem trava - no "Clique no mapa" o endereço é justamente o que o clique vai preencher
            ScriptManager.RegisterStartupScript(this, GetType(), @"AbrirModal", "openModal();", true);
            ScriptManager.RegisterStartupScript(this, GetType(), "esconderLoading", "esconderLoading();", true);
        }
        // Validação mínima para abrir o preview do mapa
        private bool ValidaParaMapa()
        {
            Validacao validador = new Validacao();
            if (hdfSelecao.Value == "LatLong")
            {
                Formatacao f = new Formatacao();
                if (!CoordenadaCompleta(f.FormataCoordenadas(txtDscLatitude.Text), 90) ||
                    !CoordenadaCompleta(f.FormataCoordenadas(txtDscLongitude.Text), 180))
                {
                    ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                    "swalPadrao('Atenção!', 'Informe a latitude e a longitude completas (ex.: -23,6543 e -46,5321) ou use a opção Clique no mapa.', 'warning')", true);
                    ScriptManager.RegisterStartupScript(this, GetType(), "esconderLoading", "esconderLoading();", true);
                    return false;
                }
                return true;
            }
            if (hdfSelecao.Value == "LogNum")
            {
                if (!validador.ValidaTXT(this, txtNomLog, "O nome do logradouro deve ser informado.")) return false;
                if (!validador.ValidaTXT(this, txtNumLogradouro, "O número do logradouro deve ser informado.")) return false;
                if (!validador.ValidaTXT(this, txtCodLog, "Selecione o logradouro na lista de sugestões.")) return false;
                return true;
            }
            return Valida();
        }
        private static bool CoordenadaCompleta(string valor, double limite)
        {
            if (string.IsNullOrWhiteSpace(valor)) return false;
            string ponto = valor.Trim().Replace(',', '.');
            if (ponto.EndsWith(".")) return false;
            return double.TryParse(ponto, NumberStyles.AllowLeadingSign | NumberStyles.AllowDecimalPoint,
                                   CultureInfo.InvariantCulture, out double d) && Math.Abs(d) <= limite;
        }
        private static string SemAcento(string s)
        {
            if (string.IsNullOrEmpty(s)) return string.Empty;
            string n = s.Normalize(NormalizationForm.FormD);
            StringBuilder sb = new StringBuilder();
            foreach (char c in n)
                if (CharUnicodeInfo.GetUnicodeCategory(c) != UnicodeCategory.NonSpacingMark) sb.Append(c);
            return sb.ToString().Trim().ToUpperInvariant();
        }
        // Normaliza nome de bairro só para COMPARAR: sem acento, sem pontuação e com as abreviações comuns
        // expandidas (a base de lotes traz "VL. PRINCIPE DE GALES"; o combo pode trazer "VILA PRINCIPE DE GALES").
        private static string NormalizaBairro(string s)
        {
            string x = SemAcento(s).Replace('.', ' ').Replace('-', ' ');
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
        // CEP DIGITAL: local sem endereço oficial = ponto por coordenada (LatLong) e nenhum logradouro informado.
        // É o caso de áreas/locais que não existem na base de lotes; o Cep Digital passa a ser o identificador.
        private bool SemEnderecoOficial()
        {
            bool viaCepDigital = hdfSelecao.Value == "LatLong";
            bool gravadoAnteriormenteSemRua = txtTipo.Text == "editar" && txtDscLatitude.Text.Length > 5 && txtDscLatitude.Text != "-23,";
            
            return (viaCepDigital || gravadoAnteriormenteSemRua)
                && string.IsNullOrWhiteSpace(txtCodLog.Text)
                && string.IsNullOrWhiteSpace(txtNomLog.Text);
        }
        // Limpa o endereço oficial que estava no formulário (ele pertencia a outro ponto e não pode ser gravado
        // junto com a coordenada nova).
        private void LimparEnderecoOficial()
        {
            txtCodLog.Text = string.Empty;
            txtNomLog.Text = string.Empty;
            ViewState["NomLogSel"] = null;
            txtNumLogradouro.Text = string.Empty;
            ddlBairro.Items.Clear();
            LimparClassificacaoFiscal();
        }
        // Mostra o Cep Digital (completo) no campo "Cep Digital" da tela. O campo é HTML puro (sem runat=server).
        private void MostrarCepDigitalNoCampo(string codigoCurtoOuCompleto)
        {
            string completo = CepDigital.Completar(codigoCurtoOuCompleto);
            if (string.IsNullOrEmpty(completo)) return;
            ScriptManager.RegisterStartupScript(this, GetType(), "cepDigitalCampo",
                "(function(){var c=document.getElementById('txtPlusCode'); if (c) { c.value = '" + HttpUtility.JavaScriptStringEncode(completo) + "'; }})();", true);
        }
        // NOVO: usa o ponto do mapa para preencher/substituir os campos de endereço.
        // Só o que foi identificado é substituído; o que não deu para identificar fica para o usuário completar
        // (o aviso aparece junto com o preview, porque a página faz um novo postback logo em seguida).
        private void PreencherEnderecoPeloPonto()
        {
            ViewState["AvisoEndereco"] = null;
            Formatacao f = new Formatacao();
            DataTable dt = new ConselhoDAL().ObterEnderecoPorPonto(f.FormataCoordenadas(txtDscLatitude.Text), f.FormataCoordenadas(txtDscLongitude.Text));
            if (dt == null || dt.Rows.Count == 0)
            {
                // CEP DIGITAL: sem endereço oficial a até 200 m NÃO é erro. Não há aviso: o ponto é mantido, o endereço
                // antigo (de outro ponto) é limpo e o registro será gravado com coordenada + Cep Digital.
                LimparEnderecoOficial();
                return;
            }

            DataRow dr = dt.Rows[0];
            string codLog = dr["COD_LOGRADOURO"].ToString().Trim();
            string nomLog = dr["NOM_LOGRADOURO"].ToString().Trim().ToUpperInvariant();

            txtCodLog.Text = codLog;
            txtNomLog.Text = nomLog;
            ViewState["NomLogSel"] = nomLog;

            // número aproximado (lote mais próximo)
            decimal numAprox;
            txtNumLogradouro.Text = (decimal.TryParse(dr["NUM_APROXIMADO"].ToString(), out numAprox) && numAprox > 0)
                ? Convert.ToInt64(numAprox).ToString() : string.Empty;

            // bairros da rua + seleção por NOME (os códigos do combo e do cadastro oficial podem ser sistemas diferentes,
            // então não se casa por código para não escolher um bairro errado por coincidência)
            CarregarBairros(codLog);
            string nomBairro = dr["NOM_BAIRRO"].ToString().Trim();
            ListItem achado = null;
            foreach (ListItem it in ddlBairro.Items)
                if (it.Value != "" && NormalizaBairro(it.Text) == NormalizaBairro(nomBairro)) { achado = it; break; }
            ddlBairro.ClearSelection();
            if (achado != null) achado.Selected = true;

            // classificação fiscal: do próprio lote encontrado; se faltar, busca pelo logradouro + número
            int setor, quadra, lote;
            if (int.TryParse(dr["COD_SETOR"].ToString(), out setor) && int.TryParse(dr["COD_QUADRA"].ToString(), out quadra)
                && int.TryParse(dr["COD_LOTE"].ToString(), out lote))
            {
                txtCodSetor.Text = setor.ToString("00");
                txtCodQuadra.Text = quadra.ToString("000");
                txtCodLote.Text = lote.ToString("000");
            }
            else if (txtNumLogradouro.Text != "")
            {
                SQL();
            }
            else
            {
                LimparClassificacaoFiscal();
            }

            // Como a geometria vem de geocodificação aproximada (CEP Digital ou Mapa),
            // dispensamos o alerta de pendências para não interromper o fluxo do utilizador.
            ViewState["AvisoEndereco"] = null;
        }
        private void MostrarAvisoEndereco()
        {
            string aviso = Convert.ToString(ViewState["AvisoEndereco"]);
            if (string.IsNullOrEmpty(aviso)) return;
            ViewState["AvisoEndereco"] = null;
            ClientScript.RegisterClientScriptBlock(GetType(), "alertEndereco",
                "swalPadrao('Atenção!', '" + HttpUtility.JavaScriptStringEncode(aviso) + "', 'warning')", true);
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
            ConselhoInfo info = string.IsNullOrWhiteSpace(id) ? null : new ConselhoDAL().Selecionar(id);
            // CORREÇÃO BUG 4: Selecionar devolve null quando o registro não existe mais (ex.: excluído por outro usuário)
            if (info == null)
            {
                ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                "swalPadrao('Atenção!', 'Registro não encontrado. Ele pode ter sido excluído por outro usuário.', 'warning')", true);
                LimparSelecaoGrid();
                divListar.Visible = true;
                divEditar.Visible = false;
                lblTitulo.Text = "Gerenciar Conselhos";
                CarregarGrid();
                ScriptManager.RegisterStartupScript(this, GetType(), "esconderLoading", "esconderLoading();", true);
                return;
            }
            txtCodLog.Text = info.CodLogradouro;
            if (!string.IsNullOrWhiteSpace(txtCodLog.Text))
                CarregarBairros(txtCodLog.Text);
            txtID.Text = info.ID;
            txtNomLog.Text = info.NomLog;
            ViewState["NomLogSel"] = info.NomLog;
            txtNomEquipamento.Text = info.NomEquipamento;
            txtNumTelefone.Text = info.NumTelefone;
            txtDscEmail.Text = info.DscEmail;
            // CORREÇÃO BUG 5: DropDownList.Text não seleciona item; usa o Value
            ddlInternet.SelectedIndex = -1;
            ListItem itInternet = ddlInternet.Items.FindByValue((info.IndInternet ?? string.Empty).Trim());
            if (itInternet != null) itInternet.Selected = true;
            txtDscFuncionamento.Text = info.DscFuncionamento;
            txtBairrosAbrange.Text = info.DscBairrosAbrange;
            // CORREÇÃO BUG 3: hdnUrlImg não era preenchido na edição, então salvar sem reenviar a imagem APAGAVA o link;
            // e o DAL nunca devolve null (vem string vazia), então o texto sempre dizia "arquivo carregado".
            hdnUrlImg.Value = info.DscLinkImagem ?? string.Empty;
            lblUrlImg.Text = !string.IsNullOrWhiteSpace(info.DscLinkImagem)
                ? "O arquivo " + info.DscLinkImagem + " ja está Carregado."
                : "Nenhum arquivo carregado.";
            txtCodSetor.Text = info.CodSetor;
            txtCodQuadra.Text = info.Codquadra;
            txtCodLote.Text = info.CodLote;
            txtDscAtendimento.Text = info.DscAtendimento;
            txtDscLatitude.Text = string.IsNullOrWhiteSpace(info.DscLatitude) ? "-23," : info.DscLatitude;
            txtDscLongitude.Text = string.IsNullOrWhiteSpace(info.DscLongitude) ? "-46," : info.DscLongitude;
            // CORREÇÃO BUG 13: registro sem código de logradouro (só lat/long) ficava com o combo de bairro vazio
            ddlBairro.ClearSelection();
            ListItem itBairro = string.IsNullOrWhiteSpace(info.NomBairro) ? null : ddlBairro.Items.FindByText(info.NomBairro.Trim());
            if (itBairro == null && !string.IsNullOrWhiteSpace(info.CodBairro))
                itBairro = ddlBairro.Items.FindByValue(info.CodBairro.Trim());
            if (itBairro == null && !string.IsNullOrWhiteSpace(info.NomBairro))
            {
                itBairro = new ListItem(info.NomBairro, info.CodBairro ?? string.Empty);
                ddlBairro.Items.Add(itBairro);
            }
            if (itBairro != null) itBairro.Selected = true;
            else ddlBairro.SelectedIndex = -1;
            txtNumLogradouro.Text = info.NumLogradouro;
            // CEP DIGITAL salvo no registro (código curto); sem valor salvo, calcula pela coordenada
            string cepSalvo = string.IsNullOrEmpty(info.ID) ? string.Empty : new ConselhoDAL().ObterCepDigital(info.ID);
            if (string.IsNullOrEmpty(cepSalvo)) cepSalvo = CepDigital.CodificarCurto(info.DscLatitude, info.DscLongitude);
            MostrarCepDigitalNoCampo(cepSalvo);

            switch (txtTipo.Text)
            {
                case "editar":
                    lblTitulo.Text = "Atualizar";
                    btnAcao.Text = "Ver Mapa";
                    btnAcaoMapa.Text = "Atualizar";
                    btnAcaoDireta.Text = "Alterar";
                    btnAcaoDireta.Visible = true;
                    txtNomEquipamento.Enabled = true;
                    btnAlertRadio.Visible = true;
                    btnMapa.Visible = false;
                    btnAcaoMapa.Visible = true;
                    break;
                case "excluir":
                    // Dispara o alerta de confirmação sem sair da listagem (Padrão Assistência Social)
                    divListar.Visible = true;
                    divEditar.Visible = false;
                    divMapa.Visible = false;
                    divBotoes.Visible = false;
                    lblTitulo.Text = "Gerenciar Conselhos";
                    
                    ScriptManager.RegisterStartupScript(this, GetType(), "confirmarExclusao",
                        "swalExclusao().then(function(result) { " +
                        "  if (result.isConfirmed) { " +
                        "      document.getElementById('" + hfAcao1.ClientID + "').value = 'excluir_confirmado'; " +
                        "      document.getElementById('" + hfIdRegistro1.ClientID + "').value = '" + id + "'; " +
                        "      document.getElementById('" + btnTabelaDados1.ClientID + "').click(); " +
                        "  } " +
                        "});", true);
                    break;

                case "excluir_confirmado":
                    try
                    {
                        new ConselhoDAL().Deletar(id);
                        ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                            "swalPadrao('Sucesso!', 'Exclusão Efetuada com sucesso', 'success')", true);
                    }
                    catch (Exception ex)
                    {
                        ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                            "swalPadrao('Erro!', 'Erro ao excluir: " + ex.Message.Replace("'", "") + "', 'error')", true);
                    }
                    LimparSelecaoGrid();
                    CarregarGrid();
                    divListar.Visible = true;
                    divEditar.Visible = false;
                    lblTitulo.Text = "Gerenciar Conselhos";
                    ScriptManager.RegisterStartupScript(this, GetType(), "esconderLoading", "esconderLoading();", true);
                    return;
            }
            ScriptManager.RegisterStartupScript(this, GetType(), "esconderLoading", "esconderLoading();", true);
        }
    }
}