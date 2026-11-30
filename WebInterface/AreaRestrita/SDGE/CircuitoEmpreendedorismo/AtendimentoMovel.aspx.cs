using PortalSiga.Model.AreaRestrita.SDGE;
using PortalSiga.OracleDAL.AreaRestrita;
using PortalSiga.OracleDAL.AreaRestrita.Consultas;
using PortalSiga.OracleDAL.AreaRestrita.SDGE;
using PortalSiga.WebControls;
using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace WebInterface.AreaRestrita.SDGE.CircuitoEmpreendedorismo
{
    public partial class AtendimentoMovel : PageBase
    {
        protected string latitude;
        protected string longitude;
        private const string BaseUrlImagens = "https://sigamapa.santoandre.sp.gov.br/files-siga/desenv_economico/atendimento_movel/";
        private const string SavePathImagens = "D://SITES//SIGA//Producao//files-siga//desenv_economico//atendimento_movel//";
        private const string LinkPortalPadrao = "https://www3.santoandre.sp.gov.br/portaldoempreendedor/index.php/capacite-se/circuito-andreense-de-empreendedorismo/";
        private const string TituloLista = "Gerenciar Atendimentos Móveis";
        private const string SessFotoBytes = "AM_FOTO_BYTES";
        private const string SessFotoExt = "AM_FOTO_EXT";

        protected void Page_Load(object sender, EventArgs e)
        {
            // Define qual permissão é necessária para acessar essa página
            // (definida ANTES do handler de imagem, para que ele também respeite a permissão)
            PermissaoNecessaria = "SDGECircuitoEmpreend;SDGECircuitoEmpreendedorismo;SDGEAtendimentoMovel;SDGEMarcasAssociadas";

            // Serve a imagem do disco local (ambiente de desenvolvimento / servidor onde a URL pública ainda não enxerga o arquivo recém-salvo)
            string imgPreviewParam = Request.QueryString["imgPreview"];
            if (!string.IsNullOrWhiteSpace(imgPreviewParam))
            {
                ServirImagemLocal(imgPreviewParam);
                return;
            }

            if (Request.QueryString["imgPendente"] == "1")
            {
                ServirImagemPendente();
                return;
            }

            BotaoVoltar.Click += BotaoVoltar_Click;
            btnTabelaDados1.Attributes["data-clientid"] = btnTabelaDados1.ClientID;

            // Arquivo escolhido (o navegador envia o arquivo em qualquer postback): guarda para o preview e para gravar junto com o registro
            if (IsPostBack && fileUpload.HasFile)
                GuardarFotoPendente();

            if (!IsPostBack)
            {
                CarregarGrid();
                divListar.Visible = true;
                divEditar.Visible = false;
                divMapa.Visible = false;
                divBotoesMapa.Visible = false;
                lblTitulo.Text = TituloLista;
                ScriptManager.RegisterStartupScript(this, GetType(), "esconderLoading", "esconderLoading();", true);
            }
        }

        // Garante as coordenadas do iframe do mapa em QUALQUER postback (os campos latitude/longitude
        // não persistem entre requisições; sem isso o mapa recarregava sem coordenadas e exibia o pop-up "Busca").
        protected override void OnPreRender(EventArgs e)
        {
            if (divMapa.Visible && (string.IsNullOrWhiteSpace(latitude) || string.IsNullOrWhiteSpace(longitude)))
            {
                Formatacao f = new Formatacao();
                latitude = f.FormataCoordenadas(txtDscLatitude.Text);
                longitude = f.FormataCoordenadas(txtDscLongitude.Text);
            }
            if (divEditar.Visible && TemFotoPendente())
            {
                btnImgPreview.ImageUrl = ResolveUrl("~/AreaRestrita/SDGE/CircuitoEmpreendedorismo/AtendimentoMovel.aspx?imgPendente=1&t=") + DateTime.Now.Ticks;
                btnImgPreview.Visible = true;
                btnExcluirImg.Visible = true;
                lblImagem.Style["display"] = "none";
            }
            base.OnPreRender(e);
        }

        // ------------------------------------------------------------------
        // Imagem (preview local, upload, exclusão)
        // ------------------------------------------------------------------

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

        private void ServirImagemPendente()
        {
            try
            {
                byte[] bytes = Session[SessFotoBytes] as byte[];
                string ext = Convert.ToString(Session[SessFotoExt]);
                if (bytes == null || bytes.Length == 0)
                {
                    Response.StatusCode = 404;
                    Response.End();
                    return;
                }
                Response.Clear();
                Response.ContentType = ext == ".png" ? "image/png" : "image/jpeg";
                Response.Cache.SetCacheability(HttpCacheability.NoCache);
                Response.BinaryWrite(bytes);
                Response.Flush();
                HttpContext.Current.ApplicationInstance.CompleteRequest();
            }
            catch
            {
            }
        }

        private bool TemFotoPendente()
        {
            byte[] b = Session[SessFotoBytes] as byte[];
            return b != null && b.Length > 0;
        }

        private void LimparFotoPendente()
        {
            Session.Remove(SessFotoBytes);
            Session.Remove(SessFotoExt);
        }

        // Valida e guarda em sessão o arquivo escolhido. Retorna false (com aviso) se inválido.
        private bool GuardarFotoPendente()
        {
            if (!fileUpload.HasFile) return false;
            string ext = Path.GetExtension(fileUpload.FileName).ToLowerInvariant();
            if (Array.IndexOf(new[] { ".jpg", ".jpeg", ".png" }, ext) < 0)
            {
                ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                    "swalPadrao('Atenção!', 'Envie somente imagens JPG ou PNG.', 'warning')", true);
                return false;
            }
            if (fileUpload.PostedFile.ContentLength > 8 * 1024 * 1024)
            {
                ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                    "swalPadrao('Atenção!', 'A imagem deve ter no máximo 8 MB.', 'warning')", true);
                return false;
            }
            Session[SessFotoBytes] = fileUpload.FileBytes;
            Session[SessFotoExt] = ext;
            return true;
        }

        // Grava o arquivo em disco, atualiza o link no banco e o preview. Exige registro já salvo (txtID).
        private void SalvarFotoDoRegistro(byte[] bytes, string ext)
        {
            string textoBairro = (ddlBairro.SelectedItem != null && !string.IsNullOrWhiteSpace(ddlBairro.SelectedValue))
                ? ddlBairro.SelectedItem.Text
                : "SemBairro";
            string strNomeArq = $"{txtID.Text}_{FormatarNomeArquivo(textoBairro)}_{DateTime.Now:ddMMyyyy_HHmmss}{ext}";

            if (!Directory.Exists(SavePathImagens))
                Directory.CreateDirectory(SavePathImagens);

            // Substituição: remove o arquivo anterior
            if (!string.IsNullOrWhiteSpace(hdnUrlImg.Value))
            {
                try
                {
                    string arqAntigo = Path.Combine(SavePathImagens, Path.GetFileName(hdnUrlImg.Value));
                    if (File.Exists(arqAntigo)) File.Delete(arqAntigo);
                }
                catch { }
            }

            File.WriteAllBytes(Path.Combine(SavePathImagens, strNomeArq), bytes);

            string nomeCompleto = BaseUrlImagens + strNomeArq;
            new AtendimentoMovelDAL().IncluirImagem(txtID.Text, nomeCompleto);

            hdnUrlImg.Value = strNomeArq;
            hdnAtualizarImagem.Value = "nao";
            txtLinkFoto.Text = nomeCompleto;
            LimparFotoPendente();
            MostrarImagem(nomeCompleto);
        }

        private string ObterUrlPreviewImagem(string linkOuNome)
        {
            if (string.IsNullOrWhiteSpace(linkOuNome)) return string.Empty;

            string limpo = linkOuNome.Trim();
            string nomeArq = limpo.Replace(BaseUrlImagens, "").Trim();
            if (nomeArq.Contains("/"))
                nomeArq = nomeArq.Substring(nomeArq.LastIndexOf('/') + 1);

            string caminhoLocal = Path.Combine(SavePathImagens, nomeArq);
            if (File.Exists(caminhoLocal))
            {
                return ResolveUrl("~/AreaRestrita/SDGE/CircuitoEmpreendedorismo/AtendimentoMovel.aspx?imgPreview=")
                       + HttpUtility.UrlEncode(nomeArq) + "&t=" + DateTime.Now.Ticks;
            }

            if (limpo.StartsWith("http://", StringComparison.OrdinalIgnoreCase) ||
                limpo.StartsWith("https://", StringComparison.OrdinalIgnoreCase))
            {
                return limpo.Replace(" ", "%20");
            }

            return BaseUrlImagens + nomeArq.Replace(" ", "%20");
        }

        private void MostrarImagem(string nomeOuLink)
        {
            if (!string.IsNullOrWhiteSpace(nomeOuLink))
            {
                btnImgPreview.ImageUrl = ObterUrlPreviewImagem(nomeOuLink);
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
        }

        // A foto pode ser escolhida ANTES de salvar o registro (fica em sessão e é gravada junto).
        // Só é bloqueada na tela de cancelamento.
        private void AlternarEstadoControlesImagem(bool habilitado)
        {
            bool ativo = habilitado || txtTipo.Text != "Cancelar";
            fileUpload.Enabled = ativo;
            btnCarregarFoto.Enabled = ativo;
            btnIncluirVisivel.Visible = ativo;
        }

        protected void IncluirImagem_Click(object sender, EventArgs e)
        {
            try
            {
                if (fileUpload.HasFile && !GuardarFotoPendente())
                    return;

                if (!TemFotoPendente())
                {
                    ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                        "swalPadrao('Atenção!', 'Nenhum arquivo foi selecionado!', 'warning')", true);
                    return;
                }

                if (string.IsNullOrWhiteSpace(txtID.Text))
                {
                    // Registro ainda não salvo: a foto fica em espera e é gravada junto ao clicar em Adicionar
                    ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                        "swalPadrao('Foto selecionada', 'A imagem será gravada junto com o registro quando você clicar em Adicionar.', 'info')", true);
                    return;
                }

                SalvarFotoDoRegistro((byte[])Session[SessFotoBytes], Convert.ToString(Session[SessFotoExt]));
                ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                    "swalPadrao('Sucesso!', 'Imagem salva com sucesso.', 'success')", true);
            }
            catch (Exception ex)
            {
                ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                    $"swalPadrao('Erro!', 'Ocorreu um erro ao salvar a imagem: {SemAspas(ex.Message)}', 'error')", true);
            }
            finally
            {
                descerpag(1400);
                ScriptManager.RegisterStartupScript(this, GetType(), "esconderLoading", "esconderLoading();", true);
            }
        }

        protected void btnExcluirImagem_Click(object sender, ImageClickEventArgs e)
        {
            try
            {
                // Se há uma foto escolhida ainda não gravada, o X apenas descarta a escolha
                if (TemFotoPendente())
                {
                    LimparFotoPendente();
                    MostrarImagem(string.IsNullOrWhiteSpace(hdnUrlImg.Value) ? string.Empty : BaseUrlImagens + hdnUrlImg.Value);
                    return;
                }

                if (string.IsNullOrWhiteSpace(txtID.Text)) return;

                string strNomeArq = hdnUrlImg.Value;
                if (!string.IsNullOrWhiteSpace(strNomeArq))
                {
                    string fullPath = Path.Combine(SavePathImagens, Path.GetFileName(strNomeArq));
                    if (File.Exists(fullPath))
                        File.Delete(fullPath);
                }

                new AtendimentoMovelDAL().IncluirImagem(txtID.Text, string.Empty);

                hdnUrlImg.Value = string.Empty;
                hdnAtualizarImagem.Value = "nao";
                txtLinkFoto.Text = string.Empty;
                MostrarImagem(string.Empty);

                ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                    "swalPadrao('Sucesso!', 'Exclusão da imagem efetuada com sucesso.', 'success')", true);
            }
            catch (Exception ex)
            {
                ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                    $"swalPadrao('Erro!', 'Ocorreu um erro ao excluir: {SemAspas(ex.Message)}', 'error')", true);
            }
            finally
            {
                descerpag(1400);
                ScriptManager.RegisterStartupScript(this, GetType(), "esconderLoading", "esconderLoading();", true);
            }
        }

        protected void MsgInformativa_Click(object sender, ImageClickEventArgs e)
        {
            ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                "Swal.fire('Foto', 'Escolha a imagem (JPG ou PNG, até 8 MB) para pré-visualizar. Em um registro novo ela é gravada junto quando você clicar em Adicionar; em um registro existente, clique em Incluir.', 'info');", true);
            descerpag(1400);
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

        // ------------------------------------------------------------------
        // Navegação / estado da tela
        // ------------------------------------------------------------------

        private void LimparSelecaoGrid()
        {
            hfAcao1.Value = string.Empty;
            hfIdRegistro1.Value = string.Empty;
        }

        private void HabilitarCampos(bool habilitado)
        {
            ddlModo.Enabled = habilitado;
            txtDscEvento.Enabled = habilitado;
            txtDscLocal.Enabled = habilitado;
            txtDataEvento.Enabled = habilitado;
            txtNumInscritos.Enabled = habilitado;
            txtNumParticipantes.Enabled = habilitado;
            txtLinkPortal.Enabled = habilitado;
            txtDscLogradouro.Enabled = habilitado;
            txtNumLogradouro.Enabled = habilitado;
            ddlBairro.Enabled = habilitado;
            txtDscLatitude.Enabled = habilitado;
            txtDscLongitude.Enabled = habilitado;
            ddlCancelado.Enabled = habilitado;
        }

        private void VoltarParaLista()
        {
            LimparCampos();
            LimparSelecaoGrid();
            CarregarGrid();
            lblTitulo.Text = TituloLista;
            divListar.Visible = true;
            divEditar.Visible = false;
            divMapa.Visible = false;
            divBotoesMapa.Visible = false;
            btnAlertRadio.Visible = false;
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
                    // Volta do mapa para o formulário SEM apagar os dados digitados
                    divMapa.Visible = false;
                    divBotoesMapa.Visible = false;
                    lblEnderecoAproximado.Visible = false;

                    if (txtTipo.Text == "Cancelar")
                    {
                        HabilitarCampos(false);
                        AlternarEstadoControlesImagem(false);
                        btnAlertRadio.Visible = false;
                        btnAcaoDireta.Visible = false;
                    }
                    else
                    {
                        HabilitarCampos(true);
                        AlternarEstadoControlesImagem(!string.IsNullOrEmpty(txtID.Text));
                        if (txtTipo.Text == "adicionar") ddlCancelado.Enabled = false;
                        btnAlertRadio.Visible = true;
                        btnAcaoDireta.Visible = true;
                    }
                }
                else
                {
                    VoltarParaLista();
                }
                ScriptManager.RegisterStartupScript(this, GetType(), "esconderLoading", "esconderLoading();", true);
            }
        }

        protected void btnAdicionar_Click(object sender, EventArgs e)
        {
            LimparSelecaoGrid();
            LimparCampos();
            txtTipo.Text = "adicionar";
            divListar.Visible = false;
            divEditar.Visible = true;
            divMapa.Visible = false;
            divBotoesMapa.Visible = false;
            btnAcaoMapa.Text = "Adicionar";
            btnAcaoDireta.Text = "Adicionar";
            btnAcaoDireta.Visible = true;
            lblTitulo.Text = "Adicionar Atendimento Móvel";
            btnAlertRadio.Visible = true;
            ddlCancelado.Enabled = false;
            AlternarEstadoControlesImagem(false);
        }

        // ------------------------------------------------------------------
        // Grid
        // ------------------------------------------------------------------

        private void CarregarGrid()
        {
            DataTable dt = new AtendimentoMovelDAL().Listar();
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
                string status = (Convert.ToString(DataBinder.Eval(e.Item.DataItem, "IND_CANCELADO")) ?? string.Empty).Trim().ToUpper();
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

        // Coluna "Endereço" da lista: sem logradouro oficial, mostra o Cep Digital
        // (gravado ou calculado a partir da coordenada). Tolera colunas ausentes no SP_LIST.
        protected string FormatarEnderecoItem(object dataItem)
        {
            DataRowView drv = dataItem as DataRowView;
            if (drv == null) return string.Empty;
            DataColumnCollection cols = drv.Row.Table.Columns;
            Func<string, string> col = nome => cols.Contains(nome) ? Convert.ToString(drv[nome]) : string.Empty;

            string end = col("ENDERECO");
            string cod = col("COD_LOGRADOURO");
            bool semLogradouro = (cols.Contains("COD_LOGRADOURO") && (string.IsNullOrWhiteSpace(cod) || cod.Trim() == "0"))
                                 || end.TrimStart().StartsWith(",");
            if (!semLogradouro) return Server.HtmlEncode(end);

            string cep = col("DSC_CEP_DIGITAL");
            if (string.IsNullOrWhiteSpace(cep))
                cep = CepDigital.CodificarCurto(col("DSC_LATITUDE"), col("DSC_LONGITUDE"));
            cep = CepDigital.Completar(cep);
            return string.IsNullOrEmpty(cep) ? Server.HtmlEncode(end) : "CEP DIGITAL: " + Server.HtmlEncode(cep);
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
                divBotoesMapa.Visible = false;
                lblTitulo.Text = TituloLista;

                // O ícone da grid é sempre data-action="excluir" (o JS global do SIGA detecta o clique por ele).
                // O banco decide: já cancelado -> reativar; ativo -> cancelar.
                AtendimentoMovelInfo infoAtual = null;
                int idNum;
                if (int.TryParse(id, out idNum))
                    infoAtual = new AtendimentoMovelDAL().Selecionar(id);
                bool jaCancelado = infoAtual != null && (infoAtual.IndCancelado ?? string.Empty).Trim().ToUpper() == "S";

                if (idNum > 0 && infoAtual != null)
                {
                    if (jaCancelado)
                    {
                        ScriptManager.RegisterStartupScript(this, GetType(), "confirmarReativacao",
                            "swalConfirmarGenerico('Deseja reativar este evento para que volte a ser mostrado no mapa?', 'Sim, reativar!', 'Voltar').then(function(result) { " +
                            "  if (result.isConfirmed) { " +
                            "      document.getElementById('" + hfAcao1.ClientID + "').value = 'reativar_confirmado'; " +
                            "      document.getElementById('" + hfIdRegistro1.ClientID + "').value = '" + idNum + "'; " +
                            "      document.getElementById('" + btnTabelaDados1.ClientID + "').click(); " +
                            "  } " +
                            "});", true);
                    }
                    else
                    {
                        ScriptManager.RegisterStartupScript(this, GetType(), "confirmarCancelamento",
                            "swalConfirmarGenerico('Após clicar em cancelar, o registro não será mostrado no mapa.', 'Sim, cancelar!', 'Voltar').then(function(result) { " +
                            "  if (result.isConfirmed) { " +
                            "      document.getElementById('" + hfAcao1.ClientID + "').value = 'excluir_confirmado'; " +
                            "      document.getElementById('" + hfIdRegistro1.ClientID + "').value = '" + idNum + "'; " +
                            "      document.getElementById('" + btnTabelaDados1.ClientID + "').click(); " +
                            "  } " +
                            "});", true);
                    }
                }
                else
                {
                    ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                        "swalPadrao('Atenção!', 'Registro não encontrado.', 'warning')", true);
                }
                ScriptManager.RegisterStartupScript(this, GetType(), "esconderLoading", "esconderLoading();", true);
                return;
            }
            else if (txtTipo.Text == "reativar_confirmado" || txtTipo.Text == "excluir_confirmado")
            {
                bool reativar = txtTipo.Text == "reativar_confirmado";
                try
                {
                    if (reativar) new AtendimentoMovelDAL().Reativar(id);
                    else new AtendimentoMovelDAL().Desativar(id);
                    ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                        "swalPadrao('Sucesso!', '" + (reativar ? "Evento reativado com sucesso" : "Evento cancelado com sucesso") + "', 'success')", true);
                }
                catch (Exception ex)
                {
                    ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                        "swalPadrao('Erro!', '" + (reativar ? "Erro ao reativar: " : "Erro ao cancelar: ") + SemAspas(ex.Message) + "', 'error')", true);
                }
                LimparCampos();
                LimparSelecaoGrid();
                CarregarGrid();
                divListar.Visible = true;
                divEditar.Visible = false;
                lblTitulo.Text = TituloLista;
                ScriptManager.RegisterStartupScript(this, GetType(), "esconderLoading", "esconderLoading();", true);
                return;
            }

            // ---- Editar ----
            divListar.Visible = false;
            divEditar.Visible = true;
            divMapa.Visible = false;
            divBotoesMapa.Visible = false;

            AtendimentoMovelInfo Info = int.TryParse(id, out int idEd) ? new AtendimentoMovelDAL().Selecionar(id) : null;
            if (Info == null)
            {
                ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                    "swalPadrao('Atenção!', 'Registro não encontrado.', 'warning')", true);
                VoltarParaLista();
                ScriptManager.RegisterStartupScript(this, GetType(), "esconderLoading", "esconderLoading();", true);
                return;
            }

            if (!string.IsNullOrWhiteSpace(Info.CodLogradouro))
                CarregarBairros(Info.CodLogradouro);

            txtID.Text = Info.Id;
            ddlModo.ClearSelection();
            foreach (ListItem itModo in ddlModo.Items)
            {
                if (string.Equals(itModo.Value, Info.DscModo, StringComparison.OrdinalIgnoreCase)) { itModo.Selected = true; break; }
            }
            txtDscEvento.Text = Info.DscEvento;
            txtLinkPortal.Text = string.IsNullOrWhiteSpace(Info.LinkPortal) ? LinkPortalPadrao : Info.LinkPortal;
            txtDataEvento.Text = Info.DataEvento;
            txtNumInscritos.Text = Info.NumInscritos;
            txtNumParticipantes.Text = Info.NumParticipantes;
            txtDscLocal.Text = Info.DscLocal;
            txtDscLogradouro.Text = Info.NomLogradouro;
            ViewState["NomLogSel"] = Info.NomLogradouro;
            txtCodLog.Text = Info.CodLogradouro;
            txtCodBairro.Text = Info.CodBairro;
            txtNumLogradouro.Text = Info.NumLogradouro;

            ddlBairro.ClearSelection();
            ListItem itBairro = string.IsNullOrWhiteSpace(Info.CodBairro) ? null : ddlBairro.Items.FindByValue(Info.CodBairro.Trim());
            if (itBairro != null) itBairro.Selected = true;

            ddlCancelado.ClearSelection();
            ListItem itCanc = ddlCancelado.Items.FindByValue(string.IsNullOrWhiteSpace(Info.IndCancelado) ? "N" : Info.IndCancelado.Trim());
            if (itCanc != null) itCanc.Selected = true;

            txtDscLatitude.Text = string.IsNullOrWhiteSpace(Info.Latitude) ? "-23," : Info.Latitude;
            txtDscLongitude.Text = string.IsNullOrWhiteSpace(Info.Longitude) ? "-46," : Info.Longitude;

            // Foto
            string nomeFoto = (Info.LinkFoto ?? string.Empty).Replace(BaseUrlImagens, "").Trim();
            if (nomeFoto.Contains("/"))
                nomeFoto = nomeFoto.Substring(nomeFoto.LastIndexOf('/') + 1);
            hdnUrlImg.Value = nomeFoto;
            txtLinkFoto.Text = Info.LinkFoto;
            MostrarImagem(string.IsNullOrEmpty(nomeFoto) ? string.Empty : Info.LinkFoto);

            // Cep Digital: o gravado; se não houver, calcula a partir da coordenada
            string cepSalvo = new AtendimentoMovelDAL().ObterCepDigital(Info.Id);
            if (string.IsNullOrEmpty(cepSalvo)) cepSalvo = CepDigital.CodificarCurto(Info.Latitude, Info.Longitude);
            MostrarCepDigitalNoCampo(cepSalvo);

            btnAcaoMapa.Text = "Atualizar";
            btnAcaoDireta.Text = "Alterar";
            btnAcaoDireta.Visible = true;
            lblTitulo.Text = "Atualizar Atendimento Móvel";
            AlternarEstadoControlesImagem(true);
            btnAlertRadio.Visible = true;
            btnMapa.Visible = false;
            btnAcaoMapa.Visible = true;
            ddlCancelado.Enabled = true;
            ScriptManager.RegisterStartupScript(this, GetType(), "esconderLoading", "esconderLoading();", true);
        }

        // ------------------------------------------------------------------
        // Logradouro (autocomplete)
        // ------------------------------------------------------------------

        [System.Web.Services.WebMethodAttribute(), System.Web.Script.Services.ScriptMethodAttribute()]
        public static string[] GetCompletionLogradouro(string prefixText, int count, string contextKey)
        {
            List<string> txtItems = new List<string>();
            if (prefixText != null && prefixText.Length >= 3)
            {
                DataTable dt = new ConsultaLogradourosDAL().AutoCompleteLogradouros(prefixText.ToUpper());
                foreach (DataRow row in dt.Rows)
                    txtItems.Add(row["NOM_LOG"].ToString().ToUpper() + " - " + row["COD_LOG"].ToString().ToUpper());
            }
            return txtItems.ToArray();
        }

        protected void txtDscLogradouro_TextChanged(object sender, EventArgs e)
        {
            string texto = txtDscLogradouro.Text ?? string.Empty;

            if (texto.Contains(" - "))
            {
                // Seleção vinda da lista de sugestões: "NOME - CODIGO". Usa o ÚLTIMO " - " (nomes podem ter hífen).
                int pos = texto.LastIndexOf(" - ");
                string nome = texto.Substring(0, pos).Trim();
                string cod = texto.Substring(pos + 3).Trim();
                txtCodLog.Text = cod;
                txtDscLogradouro.Text = nome;
                ViewState["NomLogSel"] = nome;
                // logradouro novo: o número, o bairro e as coordenadas antigas deixam de valer
                txtNumLogradouro.Text = string.Empty;
                ddlBairro.Items.Clear();
                txtDscLatitude.Text = "-23,";
                txtDscLongitude.Text = "-46,";
            }
            else if (!string.Equals(texto.Trim(), Convert.ToString(ViewState["NomLogSel"]).Trim(), StringComparison.OrdinalIgnoreCase))
            {
                txtCodLog.Text = string.Empty;
                txtNumLogradouro.Text = string.Empty;
                ddlBairro.Items.Clear();
                txtDscLatitude.Text = "-23,";
                txtDscLongitude.Text = "-46,";

                if (!string.IsNullOrWhiteSpace(texto))
                {
                    string[] logradouroItems = GetCompletionLogradouro(texto, 10, "contextKey");
                    if (!logradouroItems.Any(item => item.Contains(texto.ToUpper())))
                    {
                        ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                            "swalPadrao('Atenção!', 'O nome de Logradouro não existe', 'warning');", true);
                        txtDscLogradouro.Text = string.Empty;
                        txtCodLog.Text = string.Empty;
                    }
                }
            }

            if (txtCodLog.Text != "")
                CarregarBairros(txtCodLog.Text);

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

        // ------------------------------------------------------------------
        // Salvar
        // ------------------------------------------------------------------

        private string TipoGeometriaParaGravar(AtendimentoMovelInfo info)
        {
            string tpo = hdfSelecao.Value;
            if (tpo == "LatLong" || tpo == "LogNum") return tpo;

            bool temCoordenada = txtDscLatitude.Text.Length > 5 && txtDscLatitude.Text != "-23,"
                              && txtDscLongitude.Text.Length > 5 && txtDscLongitude.Text != "-46,";
            if (temCoordenada) return "LatLong";
            if (!string.IsNullOrWhiteSpace(info.CodLogradouro) && !string.IsNullOrWhiteSpace(info.NumLogradouro)) return "LogNum";
            return tpo;
        }

        protected void btnAcao_Click(object sender, EventArgs e)
        {
            if (!Valida()) return;
            Formatacao formatacao = new Formatacao();
            string cepDigital = CepDigital.CodificarCurto(txtDscLatitude.Text, txtDscLongitude.Text);

            AtendimentoMovelInfo Info = new AtendimentoMovelInfo();
            Info.Id = txtID.Text;
            Info.DscModo = ddlModo.SelectedItem == null ? string.Empty : ddlModo.SelectedItem.Text;
            Info.DscEvento = txtDscEvento.Text;
            Info.LinkPortal = txtLinkPortal.Text;
            Info.DataEvento = txtDataEvento.Text;
            Info.NumInscritos = txtNumInscritos.Text;
            Info.NumParticipantes = txtNumParticipantes.Text;
            Info.DscLocal = txtDscLocal.Text;
            // preserva a foto atual (o formulário não altera a foto; ela é tratada em IncluirImagem_Click / btnExcluirImagem_Click)
            Info.LinkFoto = string.IsNullOrEmpty(hdnUrlImg.Value) ? null : BaseUrlImagens + hdnUrlImg.Value;
            Info.NomLogradouro = txtDscLogradouro.Text;
            Info.CodLogradouro = txtCodLog.Text;
            Info.NumLogradouro = txtNumLogradouro.Text;
            Info.CodBairro = ddlBairro.SelectedItem == null ? string.Empty : ddlBairro.SelectedItem.Value;
            Info.Latitude = formatacao.FormataCoordenadas(txtDscLatitude.Text);
            Info.Longitude = formatacao.FormataCoordenadas(txtDscLongitude.Text);
            Info.TpoGeometria = TipoGeometriaParaGravar(Info);
            Info.IndCancelado = ddlCancelado.SelectedValue;

            try
            {
                switch (txtTipo.Text)
                {
                    case "adicionar":
                        txtID.Text = new AtendimentoMovelDAL().Incluir(Info, cepDigital);
                        string avisoFoto = GravarFotoPendenteSeHouver();
                        // Registro e foto (se escolhida) já gravados: volta para a lista
                        ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                            "swalPadrao('Sucesso!', '" + (TemAvisoFoto(avisoFoto) ? "Inclusão efetuada com sucesso! " + avisoFoto : "Inclusão efetuada com sucesso") + "', 'success')", true);
                        VoltarParaLista();
                        btnAlertRadio.Visible = true;
                        break;
                    case "editar":
                        new AtendimentoMovelDAL().Alterar(Info, cepDigital);
                        string avisoFotoAlt = GravarFotoPendenteSeHouver();
                        ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                            "swalPadrao('Sucesso!', '" + (TemAvisoFoto(avisoFotoAlt) ? "Alteração efetuada com sucesso! " + avisoFotoAlt : "Alteração efetuada com sucesso") + "', 'success')", true);
                        VoltarParaLista();
                        btnAlertRadio.Visible = true;
                        break;
                }
            }
            catch (AtendimentoMovelNegocioException ex)
            {
                ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                    "swalPadrao('Atenção!', '" + SemAspas(ex.Message) + "', 'warning')", true);
            }
            ScriptManager.RegisterStartupScript(this, GetType(), "esconderLoading", "esconderLoading();", true);
        }

        // Grava a foto escolhida antes do salvamento (se houver). Retorna aviso de texto (vazio = nada a avisar).
        private string GravarFotoPendenteSeHouver()
        {
            if (!TemFotoPendente()) return string.Empty;
            try
            {
                SalvarFotoDoRegistro((byte[])Session[SessFotoBytes], Convert.ToString(Session[SessFotoExt]));
                return "Foto gravada.";
            }
            catch (Exception ex)
            {
                return "O registro foi salvo, mas a foto não: " + SemAspas(ex.Message);
            }
        }

        private static bool TemAvisoFoto(string aviso)
        {
            return !string.IsNullOrEmpty(aviso);
        }

        private static string SemAspas(string s)
        {
            return (s ?? string.Empty).Replace("'", "").Replace("\r", " ").Replace("\n", " ");
        }

        // ------------------------------------------------------------------
        // Mapa
        // ------------------------------------------------------------------

        protected void btnCliqueMapa_Click(object sender, EventArgs e)
        {
            ScriptManager.RegisterStartupScript(this, GetType(), "abrirModal", "openModal();", true);
            ScriptManager.RegisterStartupScript(this, GetType(), "esconderLoading", "esconderLoading();", true);
        }

        protected void btnOkMapa_Click(object sender, EventArgs e)
        {
            if (!string.IsNullOrWhiteSpace(txtDscLatitude.Text)) latitude = txtDscLatitude.Text;
            if (!string.IsNullOrWhiteSpace(txtDscLongitude.Text)) longitude = txtDscLongitude.Text;

            if (string.IsNullOrWhiteSpace(hdfSelecao.Value) || hdfSelecao.Value == "undefined")
                hdfSelecao.Value = "LatLong";

            PreencherEnderecoPeloPonto();
            ScriptManager.RegisterStartupScript(this, GetType(), "mostrarMapa",
                "closeModal(); document.getElementById('" + btnAcao.ClientID + "').click();", true);
        }

        protected void btnMapa_Click(object sender, EventArgs e)
        {
            txtDscLogradouro.Enabled = true;
            if (divMapa.Visible && divEditar.Visible)
            {
                // Fechar mapa
                divMapa.Visible = false;
                divBotoesMapa.Visible = false;
                btnAcaoDireta.Visible = true;
                HabilitarCampos(true);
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
                    MostrarMapa(somenteVisualizar: true);
                    btnConfirmar.Visible = true;
                }
                else if (hdfSelecao.Value != "undefined" && ValidaParaMapa())
                {
                    MostrarMapa(somenteVisualizar: false);
                    btnConfirmar.Visible = false;
                    btnMapa.Visible = false;
                }
            }
            descerpag(1400);
            ScriptManager.RegisterStartupScript(this, GetType(), "esconderLoading", "esconderLoading();", true);
        }

        private void MostrarMapa(bool somenteVisualizar)
        {
            divEditar.Visible = true;
            divMapa.Visible = true;
            divBotoesMapa.Visible = true;
            btnAcaoMapa.Visible = !somenteVisualizar;
            btnAcaoDireta.Visible = false;
            LatLong();
            MostrarEnderecoAproximado();
            if (!string.IsNullOrWhiteSpace(latitude)) txtDscLatitude.Text = latitude;
            if (!string.IsNullOrWhiteSpace(longitude)) txtDscLongitude.Text = longitude;
            HabilitarCampos(false);
            AlternarEstadoControlesImagem(false);
            btnAlertRadio.Visible = false;
        }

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
                        "swalPadrao('Atenção!', 'Informe a latitude e a longitude completas (ex.: -23,6543 e -46,5321) ou use a opção Clique no mapa.', 'warning');", true);
                    ScriptManager.RegisterStartupScript(this, GetType(), "esconderLoading", "esconderLoading();", true);
                    return false;
                }
                return true;
            }
            if (hdfSelecao.Value == "LogNum")
            {
                if (!validador.ValidaTXT(this, txtDscLogradouro, "O nome do logradouro deve ser informado.")) return false;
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

        private void LatLong()
        {
            Formatacao formatacao = new Formatacao();
            string modo = hdfSelecao.Value;
            if (modo == "LogNum")
            {
                if (int.TryParse(txtCodLog.Text, out int codLog) && int.TryParse(txtNumLogradouro.Text, out int numLog))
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
            else if (modo == "LatLong")
            {
                latitude = formatacao.FormataCoordenadas(txtDscLatitude.Text);
                longitude = formatacao.FormataCoordenadas(txtDscLongitude.Text);
            }
        }

        private void MostrarEnderecoAproximado()
        {
            string enderecoAproximado = new AtendimentoMovelDAL().ObterEnderecoProximo(latitude, longitude);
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

        // Após clicar no mapa: preenche logradouro/número/bairro com o lote mais próximo (se houver)
        private void PreencherEnderecoPeloPonto()
        {
            Formatacao f = new Formatacao();
            DataTable dt = new AtendimentoMovelDAL().ObterEnderecoPorPonto(f.FormataCoordenadas(txtDscLatitude.Text), f.FormataCoordenadas(txtDscLongitude.Text));
            if (dt == null || dt.Rows.Count == 0)
            {
                txtCodLog.Text = string.Empty;
                txtDscLogradouro.Text = string.Empty;
                ViewState["NomLogSel"] = null;
                txtNumLogradouro.Text = string.Empty;
                ddlBairro.Items.Clear();
                return;
            }

            DataRow dr = dt.Rows[0];
            string codLog = dr["COD_LOGRADOURO"].ToString().Trim();
            string nomLog = dr["NOM_LOGRADOURO"].ToString().Trim().ToUpperInvariant();

            txtCodLog.Text = codLog;
            txtDscLogradouro.Text = nomLog;
            ViewState["NomLogSel"] = nomLog;

            decimal numAprox;
            txtNumLogradouro.Text = (decimal.TryParse(dr["NUM_APROXIMADO"].ToString(), out numAprox) && numAprox > 0)
                ? Convert.ToInt64(numAprox).ToString() : string.Empty;

            CarregarBairros(codLog);
            string nomBairro = dr["NOM_BAIRRO"].ToString().Trim();
            ListItem achado = null;
            foreach (ListItem it in ddlBairro.Items)
                if (it.Value != "" && NormalizaBairro(it.Text) == NormalizaBairro(nomBairro)) { achado = it; break; }
            ddlBairro.ClearSelection();
            if (achado != null) achado.Selected = true;
        }

        // ------------------------------------------------------------------
        // Cancelar (botão dentro do mapa) — mantido do fluxo original
        // ------------------------------------------------------------------

        protected void btnCancelar_Click(object sender, EventArgs e)
        {
            string conf = txtConfirmacao.Value;
            if (conf == "Sim") Cancelar();
            else if (conf == "Nao") NaoCancelou();
        }

        private void Cancelar()
        {
            string id = txtID.Text;
            try
            {
                new AtendimentoMovelDAL().Desativar(id);
                ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                    "swalPadrao('Sucesso!', 'Evento cancelado com sucesso', 'success')", true);
            }
            catch (Exception ex)
            {
                ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                    "swalPadrao('Erro!', 'Erro ao cancelar: " + SemAspas(ex.Message) + "', 'error')", true);
            }
            VoltarParaLista();
            ScriptManager.RegisterStartupScript(this, GetType(), "esconderLoading", "esconderLoading();", true);
        }

        private void NaoCancelou()
        {
            ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                "swalPadrao('Não cancelado', 'Seu item está seguro :)', 'info');", true);
            VoltarParaLista();
            ScriptManager.RegisterStartupScript(this, GetType(), "esconderLoading", "esconderLoading();", true);
        }

        // ------------------------------------------------------------------
        // Validação
        // ------------------------------------------------------------------

        private bool Valida()
        {
            bool ok = ValidaCampos();
            if (!ok)
                ScriptManager.RegisterStartupScript(this, GetType(), "esconderLoading", "esconderLoading();", true);
            return ok;
        }

        // Ponto gravado só por coordenada / Cep Digital (sem logradouro oficial)
        private bool SemEnderecoOficial()
        {
            bool viaCepDigital = hdfSelecao.Value == "LatLong";
            bool gravadoAnteriormenteSemRua = txtTipo.Text == "editar" && txtDscLatitude.Text.Length > 5 && txtDscLatitude.Text != "-23,";

            return (viaCepDigital || gravadoAnteriormenteSemRua)
                && string.IsNullOrWhiteSpace(txtCodLog.Text)
                && string.IsNullOrWhiteSpace(txtDscLogradouro.Text);
        }

        private bool ValidaCampos()
        {
            Validacao validador = new Validacao();
            if (txtTipo.Text == "editar")
            {
                if (!validador.ValidaTXT(this, txtID, "A identificação do registro (ID) deve ser informada")) return false;
            }
            if (!validador.ValidaDDL(this, ddlModo, "O modo do atendimento deve ser informado.")) return false;
            if (!validador.ValidaDDL(this, ddlCancelado, "É necessário informar se o evento foi cancelado ou não.")) return false;
            if (!validador.ValidaTXT(this, txtDscEvento, "A descrição do evento deve ser informada.")) return false;
            if (!validador.ValidaTXT(this, txtDscLocal, "A descrição do local deve ser informada.")) return false;
            if ((txtDscEvento.Text ?? string.Empty).Length > 1000)
            {
                ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                    "swalPadrao('Atenção!', 'A descrição do evento aceita no máximo 1000 caracteres.', 'warning')", true);
                return false;
            }
            if ((txtDscLocal.Text ?? string.Empty).Length > 500)
            {
                ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                    "swalPadrao('Atenção!', 'A descrição do local aceita no máximo 500 caracteres.', 'warning')", true);
                return false;
            }
            if (!validador.ValidaTXT(this, txtDataEvento, "A data do evento deve ser informada.")) return false;
            if (!validador.ValidaTXT(this, txtNumInscritos, "O número de inscritos deve ser informado, caso não tenha, digite 0.")) return false;
            if (!validador.ValidaTXT(this, txtNumParticipantes, "O número de participantes deve ser informado, caso não tenha, digite 0.")) return false;
            if (!validador.ValidaTXT(this, txtLinkPortal, "O link do portal deve ser informado.")) return false;

            bool semEnd = SemEnderecoOficial();
            if (semEnd && string.IsNullOrEmpty(CepDigital.CodificarCurto(txtDscLatitude.Text, txtDscLongitude.Text)))
            {
                ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                    "swalPadrao('Atenção!', 'A latitude/longitude está incompleta ou fora de Santo André. Confira o ponto ou o Cep Digital.', 'warning')", true);
                return false;
            }

            bool isLatLong = (hdfSelecao.Value == "LatLong")
                          || (txtTipo.Text == "editar" && txtDscLatitude.Text.Length > 5 && txtDscLatitude.Text != "-23,");

            if (hdfSelecao.Value == "LogNum" || (!semEnd && !isLatLong))
            {
                if (!validador.ValidaTXT(this, txtDscLogradouro, "O Logradouro deve ser informado.")) return false;
                if (!validador.ValidaTXT(this, txtNumLogradouro, "Número do Logradouro deve ser informado.")) return false;
                if (!validador.ValidaTXT(this, txtCodLog, "Código do Logradouro deve ser informado.")) return false;
                if (!validador.ValidaDDL(this, ddlBairro, "O bairro deve ser informado")) return false;
                string[] logradouroItems = GetCompletionLogradouro(txtDscLogradouro.Text, 10, "contextKey");
                if (!logradouroItems.Any(item => item.Contains(txtDscLogradouro.Text.ToUpper())))
                {
                    ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                        "swalPadrao('Atenção!', 'Nome de Logradouro não existe', 'warning')", true);
                    divMapa.Visible = false;
                    divBotoesMapa.Visible = false;
                    return false;
                }
            }
            else if (isLatLong)
            {
                if (!validador.ValidaTXT(this, txtDscLatitude, "Latitude deve ser informada.")) return false;
                if (!validador.ValidaTXT(this, txtDscLongitude, "Longitude deve ser informada.")) return false;
            }

            return true;
        }

        // ------------------------------------------------------------------
        // Utilitários
        // ------------------------------------------------------------------

        private void LimparCampos()
        {
            LimparFotoPendente();
            txtID.Text = string.Empty;
            ddlModo.SelectedIndex = -1;
            txtDscEvento.Text = string.Empty;
            txtDataEvento.Text = string.Empty;
            txtNumInscritos.Text = string.Empty;
            txtNumParticipantes.Text = string.Empty;
            txtDscLocal.Text = string.Empty;
            txtDscLogradouro.Text = string.Empty;
            ViewState["NomLogSel"] = null;
            txtCodLog.Text = string.Empty;
            txtCodBairro.Text = string.Empty;
            txtNumLogradouro.Text = string.Empty;
            txtLinkFoto.Text = string.Empty;
            hdfSelecao.Value = string.Empty;
            lblEnderecoAproximado.Visible = false;
            hdnUrlImg.Value = string.Empty;
            hdnAtualizarImagem.Value = "nao";
            MostrarImagem(string.Empty);
            ddlBairro.SelectedIndex = -1;
            txtDscLatitude.Text = "-23,";
            txtDscLongitude.Text = "-46,";
            txtLinkPortal.Text = LinkPortalPadrao;
            ddlCancelado.SelectedValue = "N";

            HabilitarCampos(true);
            AlternarEstadoControlesImagem(false);
            ddlBairro.Items.Clear();
        }

        public void descerpag(int n)
        {
            ScriptManager.RegisterStartupScript(this, GetType(), "scrollDown", $"window.scrollBy(0,{n});", true);
        }
    }
}
