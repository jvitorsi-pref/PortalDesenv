using PortalSiga.OracleDAL.AreaRestrita.SDGE;
using PortalSiga.OracleDAL.AreaRestrita;
using PortalSiga.OracleDAL.AreaRestrita.Consultas;
using PortalSiga.WebControls;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using PortalSiga.Model.AreaRestrita.SDGE;
using System.Globalization;
using System.Text;

namespace WebInterface.AreaRestrita.SDGE
{
    public partial class OficinasSebrae : PageBase
    {
        protected string latitude;
        protected string longitude;
        private const string BaseUrlImagensProducao = "https://sigamapa.santoandre.sp.gov.br/files-siga/desenv_economico/oficinas_sebrae/";
        private const string SavePathImagens = "D://Sites//SIGA//producao//files-siga//desenv_economico//oficinas_sebrae//";

        protected void Page_Load(object sender, EventArgs e)
        {
            // Handler interno para servir a imagem do disco local (D:\Sites\...) no ambiente de desenvolvimento (localhost),
            // onde a URL pública https://sigamapa.santoandre.sp.gov.br/... ainda não enxerga o arquivo recém-salvo na máquina local.
            string imgPreviewParam = Request.QueryString["imgPreview"];
            if (!string.IsNullOrWhiteSpace(imgPreviewParam))
            {
                ServirImagemLocal(imgPreviewParam);
                return;
            }

            PermissaoNecessaria = "SDGECircuitoEmpreend;SDGECircuitoEmpreendedorismo;SDGEOficinasSebrae;SDGEShoppingCenters";
            BotaoVoltar.Click += BotaoVoltar_Click;
            btnTabelaDados1.Attributes["data-clientid"] = btnTabelaDados1.ClientID;

            if (!IsPostBack)
            {
                CarregarGrid();
                divListar.Visible = true;
                divEditar.Visible = false;
                divMapa.Visible = false;
                divBotoes.Visible = false;
                lblTitulo.Text = "Gerenciar Oficinas Sebrae";
                ScriptManager.RegisterStartupScript(this, GetType(), "esconderLoading", "esconderLoading();", true);
            }
        }

        private void ServirImagemLocal(string nomeArquivo)
        {
            try
            {
                string safeName = Path.GetFileName(nomeArquivo);
                string fullPath = Path.Combine(SavePathImagens, safeName);
                if (File.Exists(fullPath))
                {
                    string ext = Path.GetExtension(safeName).ToLowerInvariant();
                    string contentType = "image/jpeg";
                    if (ext == ".png") contentType = "image/png";
                    else if (ext == ".gif") contentType = "image/gif";
                    else if (ext == ".webp") contentType = "image/webp";

                    Response.Clear();
                    Response.ContentType = contentType;
                    Response.Cache.SetCacheability(HttpCacheability.NoCache);
                    Response.WriteFile(fullPath);
                    Response.Flush();
                    HttpContext.Current.ApplicationInstance.CompleteRequest();
                }
                else
                {
                    Response.StatusCode = 404;
                    Response.End();
                }
            }
            catch
            {
            }
        }

        // Retorna a URL para exibir no <img> do card e no modal:
        // Se o arquivo existir no disco local (D:\Sites\...) e estivermos em localhost/teste, serve pelo handler local da própria página;
        // caso contrário, usa a URL pública do sigamapa (para imagens antigas que estão só no servidor de produção).
        private string ObterUrlPreviewImagem(string linkOuNome)
        {
            if (string.IsNullOrWhiteSpace(linkOuNome)) return string.Empty;

            string limpo = linkOuNome.Trim();
            string nomeArq = limpo.Replace(BaseUrlImagensProducao, "").Trim();
            if (nomeArq.Contains("/"))
                nomeArq = nomeArq.Substring(nomeArq.LastIndexOf('/') + 1);

            string caminhoLocal = Path.Combine(SavePathImagens, nomeArq);
            if (File.Exists(caminhoLocal))
            {
                return ResolveUrl("~/AreaRestrita/SDGE/CircuitoEmpreendedorismo/OficinasSebrae.aspx?imgPreview=")
                       + HttpUtility.UrlEncode(nomeArq) + "&t=" + DateTime.Now.Ticks;
            }

            if (limpo.StartsWith("http://", StringComparison.OrdinalIgnoreCase) ||
                limpo.StartsWith("https://", StringComparison.OrdinalIgnoreCase))
            {
                return limpo.Replace(" ", "%20");
            }

            return BaseUrlImagensProducao + nomeArq.Replace(" ", "%20");
        }

        protected void BotaoVoltar_Click(object sender, EventArgs e)
        {
            if (divListar.Visible)
            {
                Response.Redirect("~/AreaRestrita/SDGE/CircuitoEmpreendedorismo/MenuCircuitoEmpreendedorismo.aspx");
                return;
            }

            if (divEditar.Visible)
            {
                if (divMapa.Visible)
                {
                    divEditar.Visible = true;
                    divMapa.Visible = false;
                    divBotoes.Visible = false;
                    lblEnderecoAproximado.Visible = false;

                    if (txtTipo.Text == "Cancelar")
                    {
                        btnAlertRadio.Visible = false;
                        btnAcaoDireta.Visible = false;
                        ddlBairro.Enabled = false;
                        txtDscLocal.Enabled = false;
                        txtLinkPortal.Enabled = false;
                        txtDtaEvento.Enabled = false;
                        txtNumInscritos.Enabled = false;
                        txtNumParticipantes.Enabled = false;
                        ddlModo.Enabled = false;
                        AlternarEstadoControlesImagem(false);
                        txtNomLog.Enabled = false;
                        txtNumLog.Enabled = false;
                        txtLatitude.Enabled = false;
                        txtLongitude.Enabled = false;
                        ddlCancelado.Enabled = false;
                    }
                    else
                    {
                        btnAlertRadio.Visible = true;
                        btnAcaoDireta.Visible = true;
                        ddlBairro.Enabled = true;
                        txtDscLocal.Enabled = true;
                        txtLinkPortal.Enabled = true;
                        txtDtaEvento.Enabled = true;
                        txtNumInscritos.Enabled = true;
                        txtNumParticipantes.Enabled = true;
                        ddlModo.Enabled = true;
                        AlternarEstadoControlesImagem(!string.IsNullOrEmpty(txtID.Text));
                        txtNomLog.Enabled = true;
                        txtNumLog.Enabled = true;
                        txtLatitude.Enabled = true;
                        txtLongitude.Enabled = true;
                        if (txtTipo.Text != "adicionar")
                            ddlCancelado.Enabled = true;
                    }
                }
                else
                {
                    LimparSelecaoGrid();
                    CarregarGrid();
                    lblTitulo.Text = "Gerenciar Oficinas Sebrae";
                    divEditar.Visible = false;
                    divListar.Visible = true;
                    divMapa.Visible = false;
                    divBotoes.Visible = false;
                    btnAlertRadio.Visible = false;
                }
            }
        }

        private void LimparSelecaoGrid()
        {
            hfAcao1.Value = string.Empty;
            hfIdRegistro1.Value = string.Empty;
        }

        private void AlternarEstadoControlesImagem(bool habilitado)
        {
            FileUploadImg.Enabled = habilitado;
            btnCarregar.Enabled = habilitado;
            btnIncluirVisivel.Visible = habilitado;
        }

        protected void btnAdicionar_Click(object sender, EventArgs e)
        {
            LimparSelecaoGrid();
            txtTipo.Text = "adicionar";
            divListar.Visible = false;
            divEditar.Visible = true;
            divMapa.Visible = false;
            divBotoes.Visible = false;
            btnAcaoMapa.Text = "Adicionar";
            btnAcaoDireta.Text = "Adicionar";
            btnAcaoDireta.Visible = true;
            lblTitulo.Text = "Adicionar";
            btnAlertRadio.Visible = true;
            LimparCampos();
            ddlCancelado.Enabled = false;
            AlternarEstadoControlesImagem(false);
        }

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
                txtNumLog.Text = string.Empty;
                ddlBairro.Items.Clear();
                txtLatitude.Text = "-23,";
                txtLongitude.Text = "-46,";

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
            descerpag(1200);
            ScriptManager.RegisterStartupScript(this, GetType(), "esconderLoading", "esconderLoading();", true);
        }

        private string TipoGeometriaParaGravar(OficinasSebraeInfo info)
        {
            string tpo = hdfSelecao.Value;
            if (tpo == "LatLong" || tpo == "LogNum") return tpo;

            bool temCoordenada = txtLatitude.Text.Length > 5 && txtLatitude.Text != "-23,"
                              && txtLongitude.Text.Length > 5 && txtLongitude.Text != "-46,";
            if (temCoordenada) return "LatLong";
            if (!string.IsNullOrWhiteSpace(info.CodLog) && !string.IsNullOrWhiteSpace(info.NumLog)) return "LogNum";
            return tpo;
        }

        protected void btnAcao_Click(object sender, EventArgs e)
        {
            if (!Valida()) return;
            Formatacao formatacao = new Formatacao();
            string cepDigital = CepDigital.CodificarCurto(txtLatitude.Text, txtLongitude.Text);

            OficinasSebraeInfo Info = new OficinasSebraeInfo();
            Info.Id = txtID.Text;
            Info.DscLocal = txtDscLocal.Text;
            Info.LinkPortal = txtLinkPortal.Text;
            Info.DtaEvento = txtDtaEvento.Text;
            Info.NumIns = txtNumInscritos.Text;
            Info.NumPart = txtNumParticipantes.Text;
            Info.DscModo = ddlModo.SelectedItem == null ? string.Empty : ddlModo.SelectedItem.Text;
            Info.LinkFoto = string.IsNullOrEmpty(hdnUrlImg.Value) ? null : BaseUrlImagensProducao + hdnUrlImg.Value;
            Info.CodLog = txtCodLog.Text;
            Info.NomLog = txtNomLog.Text;
            Info.NumLog = txtNumLog.Text;
            Info.CodBairro = ddlBairro.SelectedValue;
            Info.DscLatitude = formatacao.FormataCoordenadas(txtLatitude.Text);
            Info.DscLongitude = formatacao.FormataCoordenadas(txtLongitude.Text);
            Info.TpoGeometria = TipoGeometriaParaGravar(Info);
            Info.IndCancelado = ddlCancelado.SelectedValue;

            switch (txtTipo.Text)
            {
                case "adicionar":
                    txtID.Text = new OficinasSebraeDAL().Incluir(Info, cepDigital);
                    txtTipo.Text = "editar";
                    lblTitulo.Text = "Atualizar";
                    btnAcaoMapa.Text = "Atualizar";
                    btnAcaoDireta.Text = "Alterar";
                    btnAcaoDireta.Visible = true;
                    btnAlertRadio.Visible = true;
                    divMapa.Visible = false;
                    divBotoes.Visible = false;
                    ReabilitarCamposFormulario();
                    AlternarEstadoControlesImagem(true);
                    ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                        "swalPadrao('Sucesso!', 'Inclusão efetuada com sucesso! Agora você pode incluir a foto abaixo.', 'success')", true);
                    descerpag(1200);
                    break;
                case "editar":
                    new OficinasSebraeDAL().Alterar(Info, cepDigital);
                    ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                        "swalPadrao('Sucesso!', 'Alteração efetuada com sucesso', 'success')", true);
                    LimparCampos();
                    LimparSelecaoGrid();
                    lblTitulo.Text = "Gerenciar Oficinas Sebrae";
                    divListar.Visible = true;
                    divEditar.Visible = false;
                    divMapa.Visible = false;
                    divBotoes.Visible = false;
                    txtNomLog.Enabled = true;
                    btnAlertRadio.Visible = true;
                    CarregarGrid();
                    break;
            }
            ScriptManager.RegisterStartupScript(this, GetType(), "esconderLoading", "esconderLoading();", true);
        }

        private void ReabilitarCamposFormulario()
        {
            ddlBairro.Enabled = true;
            txtDscLocal.Enabled = true;
            txtLinkPortal.Enabled = true;
            txtDtaEvento.Enabled = true;
            txtNumInscritos.Enabled = true;
            txtNumParticipantes.Enabled = true;
            ddlModo.Enabled = true;
            txtNomLog.Enabled = true;
            txtNumLog.Enabled = true;
            txtLatitude.Enabled = true;
            txtLongitude.Enabled = true;
            ddlCancelado.Enabled = true;
        }

        protected void btnMapa_Click(object sender, EventArgs e)
        {
            txtNomLog.Enabled = true;
            if (divMapa.Visible && divEditar.Visible)
            {
                divEditar.Visible = true;
                divMapa.Visible = false;
                divBotoes.Visible = false;
                btnAcaoDireta.Visible = true;
                ReabilitarCamposFormulario();
                AlternarEstadoControlesImagem(!string.IsNullOrEmpty(txtID.Text));
                if (txtTipo.Text == "adicionar") ddlCancelado.Enabled = false;
                btnAcaoMapa.Visible = true;
                btnAlertRadio.Visible = true;
                hdfSelecao.Value = "";
                lblEnderecoAproximado.Visible = false;
            }
            else if (divEditar.Visible)
            {
                if (txtTipo.Text == "Cancelar")
                {
                    ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                       "swalPadrao('Atenção!', 'Após clicar em cancelar, os dados continuarão salvos mas não serão exibidos no mapa.', 'warning')", true);
                    divEditar.Visible = true;
                    divMapa.Visible = true;
                    divBotoes.Visible = true;
                    btnAcaoMapa.Visible = false;
                    btnAcaoDireta.Visible = false;
                    LatLong();
                    MostrarEnderecoAproximado();
                    txtLatitude.Text = latitude;
                    txtLongitude.Text = longitude;
                    ddlBairro.Enabled = false;
                    txtDscLocal.Enabled = false;
                    txtLinkPortal.Enabled = false;
                    txtDtaEvento.Enabled = false;
                    txtNumInscritos.Enabled = false;
                    txtNumParticipantes.Enabled = false;
                    ddlModo.Enabled = false;
                    AlternarEstadoControlesImagem(false);
                    txtNomLog.Enabled = false;
                    txtNumLog.Enabled = false;
                    txtLatitude.Enabled = false;
                    txtLongitude.Enabled = false;
                    ddlCancelado.Enabled = false;
                    btnAlertRadio.Visible = false;
                    btnConfirmar.Visible = true;
                }
                else if (hdfSelecao.Value != "undefined" && ValidaParaMapa())
                {
                    divEditar.Visible = true;
                    divMapa.Visible = true;
                    divBotoes.Visible = true;
                    btnAcaoMapa.Visible = true;
                    btnMapa.Visible = false;
                    btnAcaoDireta.Visible = false;
                    LatLong();
                    MostrarEnderecoAproximado();
                    txtLatitude.Text = latitude;
                    txtLongitude.Text = longitude;
                    ddlBairro.Enabled = false;
                    txtDscLocal.Enabled = false;
                    txtLinkPortal.Enabled = false;
                    txtDtaEvento.Enabled = false;
                    txtNumInscritos.Enabled = false;
                    txtNumParticipantes.Enabled = false;
                    ddlModo.Enabled = false;
                    AlternarEstadoControlesImagem(false);
                    txtNomLog.Enabled = false;
                    txtNumLog.Enabled = false;
                    txtLatitude.Enabled = false;
                    txtLongitude.Enabled = false;
                    ddlCancelado.Enabled = false;
                    btnAlertRadio.Visible = false;
                    btnConfirmar.Visible = false;
                }
            }
            descerpag(1200);
            ScriptManager.RegisterStartupScript(this, GetType(), "esconderLoading", "esconderLoading();", true);
        }

        private bool ValidaParaMapa()
        {
            Validacao validador = new Validacao();
            if (hdfSelecao.Value == "LatLong")
            {
                Formatacao f = new Formatacao();
                if (!CoordenadaCompleta(f.FormataCoordenadas(txtLatitude.Text), 90) ||
                    !CoordenadaCompleta(f.FormataCoordenadas(txtLongitude.Text), 180))
                {
                    ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                    "swalPadrao('Atenção!', 'Informe a latitude e a longitude completas (ex.: -23,6543 e -46,5321) ou use a opção Clique no mapa.', 'warning');", true);
                    ScriptManager.RegisterStartupScript(this, GetType(), "esconderLoading", "esconderLoading();", true);
                    return false;
                }
                return true;
            }
            if (hdfSelecao.Value == "LogNum")
            {
                if (!validador.ValidaTXT(this, txtNomLog, "O nome do logradouro deve ser informado.")) return false;
                if (!validador.ValidaTXT(this, txtNumLog, "O número do logradouro deve ser informado.")) return false;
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

        private void MostrarEnderecoAproximado()
        {
            string enderecoAproximado = new OficinasSebraeDAL().ObterEnderecoProximo(latitude, longitude);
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

        private void MostrarCepDigitalNoCampo(string codigoCurtoOuCompleto)
        {
            string completo = CepDigital.Completar(codigoCurtoOuCompleto);
            if (string.IsNullOrEmpty(completo)) return;
            ScriptManager.RegisterStartupScript(this, GetType(), "cepDigitalCampo",
                "(function(){var c=document.getElementById('txtPlusCode'); if (c) { c.value = '" + HttpUtility.JavaScriptStringEncode(completo) + "'; }})();", true);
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

        private void PreencherEnderecoPeloPonto()
        {
            ViewState["AvisoEndereco"] = null;
            Formatacao f = new Formatacao();
            DataTable dt = new OficinasSebraeDAL().ObterEnderecoPorPonto(f.FormataCoordenadas(txtLatitude.Text), f.FormataCoordenadas(txtLongitude.Text));
            if (dt == null || dt.Rows.Count == 0)
            {
                txtCodLog.Text = string.Empty;
                txtNomLog.Text = string.Empty;
                ViewState["NomLogSel"] = null;
                txtNumLog.Text = string.Empty;
                ddlBairro.Items.Clear();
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
        }

        protected void btnCancelar_Click(object sender, EventArgs e)
        {
            string hdhConfirmacao = txtConfirmacao.Value;
            if (hdhConfirmacao == "Sim")
                Cancelar();
            else if (hdhConfirmacao == "Nao")
                NaoCancelou();
        }

        protected void btnOkMapa_Click(object sender, EventArgs e)
        {
            if (!string.IsNullOrWhiteSpace(txtLatitude.Text)) latitude = txtLatitude.Text;
            if (!string.IsNullOrWhiteSpace(txtLongitude.Text)) longitude = txtLongitude.Text;

            if (string.IsNullOrWhiteSpace(hdfSelecao.Value) || hdfSelecao.Value == "undefined")
                hdfSelecao.Value = "LatLong";

            PreencherEnderecoPeloPonto();
            ScriptManager.RegisterStartupScript(this, GetType(), @"mostrarMapa", "closeModal(); document.getElementById('" + btnAcao.ClientID + @"').click();", true);
        }

        // Coluna "Endereço" da lista: sem logradouro oficial, mostra o Cep Digital
        // (gravado ou calculado a partir da coordenada, como no formulário)
        protected string FormatarEndereco(object endereco, object codLogradouro, object cepCurto, object latitude, object longitude)
        {
            string end = Convert.ToString(endereco) ?? string.Empty;
            string cod = Convert.ToString(codLogradouro);
            bool semLogradouro = string.IsNullOrWhiteSpace(cod) || cod.Trim() == "0"
                                 || end.TrimStart().StartsWith(",");
            if (!semLogradouro) return end;

            string cep = Convert.ToString(cepCurto);
            if (string.IsNullOrWhiteSpace(cep))
                cep = CepDigital.CodificarCurto(Convert.ToString(latitude), Convert.ToString(longitude));
            cep = CepDigital.Completar(cep);
            return string.IsNullOrEmpty(cep) ? end : "CEP DIGITAL: " + cep;
        }

        private void CarregarGrid()
        {
            DataTable dt = new OficinasSebraeDAL().Listar();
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

        protected void rptTabelaDados1_ItemDataBound(object sender, RepeaterItemEventArgs e)
        {
            if (e.Item.ItemType == ListItemType.Item || e.Item.ItemType == ListItemType.AlternatingItem)
            {
                string status = Convert.ToString(DataBinder.Eval(e.Item.DataItem, "IND_CANCELADO"));
                Image imgStatus = (Image)e.Item.FindControl("imgStatus");

                if (status == "S")
                {
                    imgStatus.ImageUrl = "~/Includes/Icones/ico_Reprovado.png";
                    imgStatus.ToolTip = "Inativo";
                }
                else
                {
                    imgStatus.ImageUrl = "~/Includes/Icones/ico_Aprovado.png";
                    imgStatus.ToolTip = "Ativo";
                }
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

        private bool Valida()
        {
            bool ok = ValidaCampos();
            if (!ok)
                ScriptManager.RegisterStartupScript(this, GetType(), "esconderLoading", "esconderLoading();", true);
            return ok;
        }

        private bool ValidaCampos()
        {
            Validacao validador = new Validacao();
            if (txtTipo.Text == "editar")
            {
                if (!validador.ValidaTXT(this, txtID, "A identificação do registro (ID) deve ser informada.")) return false;
            }
            if (!validador.ValidaTXT(this, txtDscLocal, "A descrição do local deve ser informada.")) return false;
            if (!validador.ValidaDDL(this, ddlModo, "A modalidade deve ser informada.")) return false;
            if (!validador.ValidaDDL(this, ddlCancelado, "É necessário informar se o evento foi cancelado ou não.")) return false;
            if (!validador.ValidaTXT(this, txtDtaEvento, "A data do evento deve ser informada.")) return false;
            if (!validador.ValidaTXT(this, txtNumInscritos, "O número de inscritos deve ser informado.")) return false;
            if (!validador.ValidaTXT(this, txtNumParticipantes, "O número de participantes deve ser informado.")) return false;
            if (!validador.ValidaTXT(this, txtLinkPortal, "O link do portal deve ser informado.")) return false;

            bool semEnd = SemEnderecoOficial();
            if (semEnd && string.IsNullOrEmpty(CepDigital.CodificarCurto(txtLatitude.Text, txtLongitude.Text)))
            {
                ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                "swalPadrao('Atenção!', 'A latitude/longitude está incompleta ou fora de Santo André. Confira o ponto ou o Cep Digital.', 'warning')", true);
                return false;
            }

            bool isLatLong = (hdfSelecao.Value == "LatLong") || (txtTipo.Text == "editar" && txtLatitude.Text.Length > 5 && txtLatitude.Text != "-23,");

            if (hdfSelecao.Value == "LogNum" || (!semEnd && !isLatLong))
            {
                if (!validador.ValidaTXT(this, txtNomLog, "O nome do logradouro deve ser informado.")) return false;
                if (!validador.ValidaTXT(this, txtNumLog, "O número do logradouro deve ser informado.")) return false;
                if (!validador.ValidaTXT(this, txtCodLog, "O nome do logradouro deve ser informado.")) return false;
                if (!validador.ValidaDDL(this, ddlBairro, "O bairro deve ser informado.")) return false;
                string[] logradouroItems = GetCompletionLogradouro(txtNomLog.Text, 10, "contextKey");
                if (!logradouroItems.Any(item => item.Contains(txtNomLog.Text.ToUpper())))
                {
                    ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                    "swalPadrao('Atenção!', 'Nome de Logradouro não existe.', 'warning')", true);
                    divMapa.Visible = false;
                    divBotoes.Visible = false;
                    return false;
                }
            }
            else if (isLatLong)
            {
                if (!validador.ValidaTXT(this, txtLatitude, "A latitude deve ser informada.")) return false;
                if (!validador.ValidaTXT(this, txtLongitude, "A longitude deve ser informada.")) return false;
            }

            return true;
        }

        private void Cancelar()
        {
            new OficinasSebraeDAL().Desativar(txtID.Text);
            ClientScript.RegisterClientScriptBlock(GetType(), "alert",
            "swalPadrao('Sucesso!', 'Evento cancelado com sucesso', 'success')", true);
            btnAcaoMapa.Text = "Cancelar";
            lblTitulo.Text = "Gerenciar Oficinas Sebrae";
            divListar.Visible = true;
            divEditar.Visible = false;
            divMapa.Visible = false;
            divBotoes.Visible = false;
            txtNomLog.Enabled = true;
            LimparCampos();
            LimparSelecaoGrid();
            CarregarGrid();
            ScriptManager.RegisterStartupScript(this, GetType(), "esconderLoading", "esconderLoading();", true);
        }

        private void NaoCancelou()
        {
            ClientScript.RegisterClientScriptBlock(GetType(), "alert",
            "swalPadrao('Cancelado', 'Seu item está seguro :)', 'info');", true);
            lblTitulo.Text = "Gerenciar Oficinas Sebrae";
            divListar.Visible = true;
            divEditar.Visible = false;
            divMapa.Visible = false;
            divBotoes.Visible = false;
            txtNomLog.Enabled = true;
            LimparCampos();
            LimparSelecaoGrid();
            CarregarGrid();
            ScriptManager.RegisterStartupScript(this, GetType(), "esconderLoading", "esconderLoading();", true);
        }

        private void LimparCampos()
        {
            txtID.Text = string.Empty;
            txtDscLocal.Text = string.Empty;
            txtDtaEvento.Text = string.Empty;
            txtNumInscritos.Text = string.Empty;
            txtNumParticipantes.Text = string.Empty;
            ddlModo.SelectedIndex = -1;
            txtNomLog.Text = string.Empty;
            ViewState["NomLogSel"] = null;
            hdfSelecao.Value = string.Empty;
            lblEnderecoAproximado.Visible = false;
            txtCodLog.Text = string.Empty;
            txtNumLog.Text = string.Empty;
            hdnUrlImg.Value = string.Empty;
            hdnAtualizarImagem.Value = "nao";
            btnImgPreview.ImageUrl = string.Empty;
            btnImgPreview.Visible = false;
            btnExcluirImg.Visible = false;
            lblImagem.Style["display"] = "block";
            ddlBairro.SelectedIndex = -1;
            txtLatitude.Text = "-23,";
            txtLongitude.Text = "-46,";
            txtLinkPortal.Text = "https://www3.santoandre.sp.gov.br/portaldoempreendedor/index.php/capacite-se/circuito-andreense-de-empreendedorismo/";
            ddlCancelado.SelectedValue = "N";

            ReabilitarCamposFormulario();
            AlternarEstadoControlesImagem(false);
            ddlBairro.Items.Clear();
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
            ScriptManager.RegisterStartupScript(this, GetType(), @"AbrirModal", "openModal();", true);
            ScriptManager.RegisterStartupScript(this, GetType(), "esconderLoading", "esconderLoading();", true);
        }

        protected void btnTabelaDados1_Click(object sender, EventArgs e)
        {
            LimparCampos();
            string acao = hfAcao1.Value;
            txtTipo.Text = (acao == "") ? txtTipo.Text : acao;
            string id = hfIdRegistro1.Value;
            txtID.Text = id;

            if (txtTipo.Text == "excluir")
            {
                divListar.Visible = true;
                divEditar.Visible = false;
                divMapa.Visible = false;
                divBotoes.Visible = false;
                lblTitulo.Text = "Gerenciar Oficinas Sebrae";

                // O ícone da grid é SEMPRE data-action="excluir" (o JS global do SIGA detecta o clique por ele).
                // Aqui descobrimos pelo banco se o evento já está cancelado (-> reativar) ou ativo (-> cancelar).
                OficinasSebraeInfo infoAtual = string.IsNullOrWhiteSpace(id) ? null : new OficinasSebraeDAL().Selecionar(id);
                bool jaCancelado = infoAtual != null && (infoAtual.IndCancelado ?? string.Empty).Trim().ToUpper() == "S";

                if (jaCancelado)
                {
                    int idReativar;
                    if (int.TryParse(id, out idReativar))
                    {
                        ScriptManager.RegisterStartupScript(this, GetType(), "confirmarReativacao",
                            "swalConfirmarGenerico('Deseja reativar este evento para que volte a ser mostrado no mapa?', 'Sim, reativar!', 'Voltar').then(function(result) { " +
                            "  if (result.isConfirmed) { " +
                            "      document.getElementById('" + hfAcao1.ClientID + "').value = 'reativar_confirmado'; " +
                            "      document.getElementById('" + hfIdRegistro1.ClientID + "').value = '" + idReativar + "'; " +
                            "      document.getElementById('" + btnTabelaDados1.ClientID + "').click(); " +
                            "  } " +
                            "});", true);
                    }
                }
                else
                {
                    ScriptManager.RegisterStartupScript(this, GetType(), "confirmarCancelamento",
                        "swalConfirmarGenerico('Após clicar em cancelar, o registro não será mostrado no mapa.', 'Sim, cancelar!', 'Voltar').then(function(result) { " +
                        "  if (result.isConfirmed) { " +
                        "      document.getElementById('" + hfAcao1.ClientID + "').value = 'excluir_confirmado'; " +
                        "      document.getElementById('" + hfIdRegistro1.ClientID + "').value = '" + id + "'; " +
                        "      document.getElementById('" + btnTabelaDados1.ClientID + "').click(); " +
                        "  } " +
                        "});", true);
                }
                ScriptManager.RegisterStartupScript(this, GetType(), "esconderLoading", "esconderLoading();", true);
                return;
            }
            else if (txtTipo.Text == "reativar_confirmado")
            {
                try
                {
                    new OficinasSebraeDAL().Reativar(id);
                    ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                        "swalPadrao('Sucesso!', 'Evento reativado com sucesso', 'success')", true);
                }
                catch (Exception ex)
                {
                    ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                        "swalPadrao('Erro!', 'Erro ao reativar: " + ex.Message.Replace("'", "") + "', 'error')", true);
                }
                LimparSelecaoGrid();
                CarregarGrid();
                divListar.Visible = true;
                divEditar.Visible = false;
                lblTitulo.Text = "Gerenciar Oficinas Sebrae";
                ScriptManager.RegisterStartupScript(this, GetType(), "esconderLoading", "esconderLoading();", true);
                return;
            }
            else if (txtTipo.Text == "excluir_confirmado")
            {
                try
                {
                    new OficinasSebraeDAL().Desativar(id);
                    ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                        "swalPadrao('Sucesso!', 'Evento cancelado com sucesso', 'success')", true);
                }
                catch (Exception ex)
                {
                    ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                        "swalPadrao('Erro!', 'Erro ao cancelar: " + ex.Message.Replace("'", "") + "', 'error')", true);
                }
                LimparSelecaoGrid();
                CarregarGrid();
                divListar.Visible = true;
                divEditar.Visible = false;
                lblTitulo.Text = "Gerenciar Oficinas Sebrae";
                ScriptManager.RegisterStartupScript(this, GetType(), "esconderLoading", "esconderLoading();", true);
                return;
            }

            divListar.Visible = false;
            divEditar.Visible = true;
            divMapa.Visible = false;
            divBotoes.Visible = false;

            OficinasSebraeInfo Info = string.IsNullOrWhiteSpace(id) ? null : new OficinasSebraeDAL().Selecionar(id);
            if (Info == null)
            {
                ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                "swalPadrao('Atenção!', 'Registro não encontrado.', 'warning')", true);
                LimparSelecaoGrid();
                divListar.Visible = true;
                divEditar.Visible = false;
                lblTitulo.Text = "Gerenciar Oficinas Sebrae";
                CarregarGrid();
                ScriptManager.RegisterStartupScript(this, GetType(), "esconderLoading", "esconderLoading();", true);
                return;
            }

            if (!string.IsNullOrWhiteSpace(Info.CodLog))
                CarregarBairros(Info.CodLog);

            txtDscLocal.Text = Info.DscLocal;
            txtLinkPortal.Text = Info.LinkPortal;
            txtDtaEvento.Text = Info.DtaEvento;
            ddlCancelado.ClearSelection();
            ListItem itCanc = ddlCancelado.Items.FindByValue(string.IsNullOrWhiteSpace(Info.IndCancelado) ? "N" : Info.IndCancelado.Trim());
            if (itCanc != null) itCanc.Selected = true;

            string nomeFoto = (Info.LinkFoto ?? string.Empty).Replace(BaseUrlImagensProducao, "").Trim();
            if (nomeFoto.Contains("/"))
                nomeFoto = nomeFoto.Substring(nomeFoto.LastIndexOf('/') + 1);

            hdnUrlImg.Value = nomeFoto;
            if (!string.IsNullOrEmpty(nomeFoto))
            {
                btnImgPreview.ImageUrl = ObterUrlPreviewImagem(Info.LinkFoto);
                btnImgPreview.Visible = true;
                btnExcluirImg.Visible = true;
                lblImagem.Style["display"] = "none";
            }
            else
            {
                btnImgPreview.ImageUrl = string.Empty;
                btnImgPreview.Visible = false;
                btnExcluirImg.Visible = false;
                lblImagem.Style["display"] = "block";
            }

            txtNumInscritos.Text = Info.NumIns;
            txtNumParticipantes.Text = Info.NumPart;
            ddlModo.ClearSelection();
            foreach (ListItem itModo in ddlModo.Items)
            {
                if (string.Equals(itModo.Value, Info.DscModo, StringComparison.OrdinalIgnoreCase)) { itModo.Selected = true; break; }
            }
            txtCodLog.Text = Info.CodLog;
            txtNomLog.Text = Info.NomLog;
            ViewState["NomLogSel"] = Info.NomLog;
            txtNumLog.Text = Info.NumLog;

            ddlBairro.ClearSelection();
            ListItem itBairro = string.IsNullOrWhiteSpace(Info.CodBairro) ? null : ddlBairro.Items.FindByValue(Info.CodBairro.Trim());
            if (itBairro != null) itBairro.Selected = true;

            txtLatitude.Text = string.IsNullOrWhiteSpace(Info.DscLatitude) ? "-23," : Info.DscLatitude;
            txtLongitude.Text = string.IsNullOrWhiteSpace(Info.DscLongitude) ? "-46," : Info.DscLongitude;

            string cepSalvo = string.IsNullOrEmpty(Info.Id) ? string.Empty : new OficinasSebraeDAL().ObterCepDigital(Info.Id);
            if (string.IsNullOrEmpty(cepSalvo)) cepSalvo = CepDigital.CodificarCurto(Info.DscLatitude, Info.DscLongitude);
            MostrarCepDigitalNoCampo(cepSalvo);

            if (txtTipo.Text == "editar")
            {
                btnAcaoMapa.Text = "Atualizar";
                btnAcaoDireta.Text = "Alterar";
                btnAcaoDireta.Visible = true;
                lblTitulo.Text = "Atualizar";
                AlternarEstadoControlesImagem(true);
                btnAlertRadio.Visible = true;
                btnMapa.Visible = false;
                btnAcaoMapa.Visible = true;
                ddlCancelado.Enabled = true;
            }
            ScriptManager.RegisterStartupScript(this, GetType(), "esconderLoading", "esconderLoading();", true);
        }

        protected void btnCarregar_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtID.Text))
            {
                ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                    "swalPadrao('Atenção!', 'Salve os dados do formulário antes de incluir a foto.', 'warning')", true);
                ScriptManager.RegisterStartupScript(this, GetType(), "esconderLoading", "esconderLoading();", true);
                return;
            }

            if (!FileUploadImg.HasFile)
            {
                ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                    "swalPadrao('Atenção!', 'Nenhum arquivo foi selecionado!', 'warning')", true);
                ScriptManager.RegisterStartupScript(this, GetType(), "esconderLoading", "esconderLoading();", true);
                return;
            }

            try
            {
                string fileExtension = Path.GetExtension(FileUploadImg.FileName).ToLowerInvariant();
                if (Array.IndexOf(new[] { ".jpg", ".jpeg", ".png" }, fileExtension) < 0)
                {
                    ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                        "swalPadrao('Atenção!', 'Envie somente imagens JPG ou PNG.', 'warning')", true);
                    ScriptManager.RegisterStartupScript(this, GetType(), "esconderLoading", "esconderLoading();", true);
                    return;
                }

                string textoBairro = (ddlBairro.SelectedItem != null && !string.IsNullOrWhiteSpace(ddlBairro.SelectedValue))
                    ? ddlBairro.SelectedItem.Text
                    : "SemBairro";
                string bairro = FormatarNomeArquivo(textoBairro);

                string strNomeArq = $"{txtID.Text}-{bairro}_{DateTime.Now:ddMMyyyy_HHmmss}{fileExtension}";

                if (!Directory.Exists(SavePathImagens))
                {
                    Directory.CreateDirectory(SavePathImagens);
                }

                if (hdnAtualizarImagem.Value == "sim" && !string.IsNullOrWhiteSpace(hdnUrlImg.Value))
                {
                    try
                    {
                        string arqAntigo = Path.Combine(SavePathImagens, hdnUrlImg.Value);
                        if (File.Exists(arqAntigo)) File.Delete(arqAntigo);
                    }
                    catch { }
                }

                string savePath = Path.Combine(SavePathImagens, strNomeArq);
                FileUploadImg.SaveAs(savePath);

                hdnUrlImg.Value = strNomeArq;
                hdnAtualizarImagem.Value = "nao";
                string nomeCompleto = BaseUrlImagensProducao + strNomeArq;

                new OficinasSebraeDAL().InserirLink(txtID.Text, nomeCompleto);

                btnImgPreview.ImageUrl = ObterUrlPreviewImagem(nomeCompleto);
                btnImgPreview.Visible = true;
                btnExcluirImg.Visible = true;
                lblImagem.Style["display"] = "none";

                ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                    "swalPadrao('Sucesso!', 'Imagem salva com sucesso.', 'success')", true);
            }
            catch (Exception ex)
            {
                ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                    $"swalPadrao('Erro!', 'Ocorreu um erro ao salvar a imagem: {ex.Message.Replace("'", "\\'")}', 'error')", true);
            }
            finally
            {
                descerpag(1200);
                ScriptManager.RegisterStartupScript(this, GetType(), "esconderLoading", "esconderLoading();", true);
            }
        }

        protected void btnExcluirImagem_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtID.Text)) return;

            try
            {
                string strNomeArq = hdnUrlImg.Value;
                if (!string.IsNullOrWhiteSpace(strNomeArq))
                {
                    string fullPath = Path.Combine(SavePathImagens, strNomeArq);
                    if (File.Exists(fullPath))
                        File.Delete(fullPath);
                }

                new OficinasSebraeDAL().InserirLink(txtID.Text, string.Empty);

                hdnUrlImg.Value = string.Empty;
                hdnAtualizarImagem.Value = "nao";
                btnImgPreview.ImageUrl = string.Empty;
                btnImgPreview.Visible = false;
                btnExcluirImg.Visible = false;
                lblImagem.Style["display"] = "block";

                ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                    "swalPadrao('Sucesso!', 'Exclusão da imagem efetuada com sucesso.', 'success')", true);
            }
            catch (Exception ex)
            {
                ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                    $"swalPadrao('Erro!', 'Ocorreu um erro ao excluir: {ex.Message.Replace("'", "\\'")}', 'error')", true);
            }
            finally
            {
                descerpag(1200);
                ScriptManager.RegisterStartupScript(this, GetType(), "esconderLoading", "esconderLoading();", true);
            }
        }

        protected void Msg1_Click(object sender, ImageClickEventArgs e)
        {
            ClientScript.RegisterClientScriptBlock(GetType(), "alert",
            "swalPadrao('Atenção!', 'É necessário salvar todas as informações antes de incluir a imagem.', 'info')", true);
            descerpag(1200);
        }

        public static string FormatarNomeArquivo(string texto)
        {
            if (string.IsNullOrEmpty(texto)) return "SemBairro";
            string textoNormalizado = texto.Normalize(NormalizationForm.FormD);
            var stringBuilder = new StringBuilder();
            foreach (var c in textoNormalizado)
            {
                if (CharUnicodeInfo.GetUnicodeCategory(c) != UnicodeCategory.NonSpacingMark)
                    stringBuilder.Append(c);
            }
            return stringBuilder.ToString().Replace(" ", "_").Replace("-", "_");
        }
    }
}
