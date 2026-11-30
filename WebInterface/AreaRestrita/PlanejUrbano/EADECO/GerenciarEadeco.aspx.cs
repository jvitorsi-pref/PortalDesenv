using PortalSiga.Model.AreaRestrita.PlanejUrbano;
using PortalSiga.OracleDAL.AreaRestrita.Consultas;
using PortalSiga.OracleDAL.AreaRestrita.PlanejUrbano;
using PortalSiga.WebControls;
using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace WebInterface.AreaRestrita.PlanejUrbano.EADECO
{
    public partial class GerenciarEadeco : PageBase
    {
        // Declarações dos controles de paginação (não gerados pelo designer automaticamente)
        protected global::System.Web.UI.WebControls.Button btnAnterior;
        protected global::System.Web.UI.WebControls.Button btnProximo;
        protected global::System.Web.UI.WebControls.Label lblPaginacao;

        // ═══════════════════════════════════════════════════════════════════
        // CAMINHOS DE BUSCA — ajuste aqui conforme o ambiente de execução
        //
        //  SERVIDOR (psasiga02 — produção):
        //    Os arquivos estão em D:\Sites\PORTAL\EADECO\ (disco local do servidor)
        //    O acervo fica em \\psageo01\CAD\GPU (UNC — servidor separado)
        //
        //  DESENVOLVIMENTO (máquina local com drives mapeados):
        //    V:\ = \\psasiga02\sites\portal
        //    U:\ = \\psageo01\CAD\GPU
        //    Trocar os prefixos abaixo pelos blocos comentados "DEV"
        // ═══════════════════════════════════════════════════════════════════
        private static readonly string[] PREFIXOS_BUSCA = new[]
        {
            // ── SERVIDOR: D:\Sites\PORTAL\EADECO\ (disco local do IIS) ──────────
            @"D:\Sites\PORTAL\EADECO\",                     // principal
            @"D:\Sites\PORTAL\EADECO\PRANCHAS\",           // subpasta PRANCHAS
            @"D:\Sites\PORTAL\EADECO\PRANCHAS\PRANCHAS\", // duplo PRANCHAS
            @"D:\Sites\PORTAL\EADECO\SANTO ANDRÉ\",        // acervo Santo André
            @"D:\Sites\PORTAL\EADECO\SANTO ANDRE_02\",     // variante sem acento
            @"D:\Sites\PORTAL\",                             // fallback raiz portal
            @"D:\Sites\PORTAL\PRANCHAS\",                   // fallback legado
            // ── ACERVO: \\psageo01\CAD\GPU (UNC — servidor separado) ────────────
            @"\\psageo01\CAD\GPU\ACERVO (PRANCHAS_EADECO)\", // subpasta do acervo
            @"\\psageo01\CAD\GPU\",                            // raiz acervo
            @"\\psageo01\CAD\GPU\PRANCHAS\",                  // subpasta PRANCHAS

            // ── DESENVOLVIMENTO (drives mapeados na máquina local) ───────────────
            // Descomente o bloco abaixo e comente o bloco SERVIDOR para rodar local:
            // @"V:\EADECO\",
            // @"V:\EADECO\PRANCHAS\",
            // @"V:\EADECO\PRANCHAS\PRANCHAS\",
            // @"V:\EADECO\SANTO ANDRÉ\",
            // @"V:\EADECO\SANTO ANDRE_02\",
            // @"V:\",
            // @"V:\PRANCHAS\",
            // @"U:\ACERVO (PRANCHAS_EADECO)\",
            // @"U:\",
            // @"U:\PRANCHAS\",
        };

        // Caminho base para gravação de novos arquivos (JPEG/PDF gerados)
        // No servidor: disco local D:\  |  Em dev: trocar para @"V:\EADECO\"
        private const string CAMINHO_BASE_EADECO = @"D:\Sites\PORTAL\EADECO\";

        // Monta a URL do handler que serve o PDF — funciona em localhost e produção sem Virtual Directory
        private string UrlPdf(string urlArquivo)
        {
            string relativo = urlArquivo.TrimStart('/', '\\').Replace('\\', '/')
                                        .Replace(".TIF", ".PDF").Replace(".tif", ".pdf");
            return ResolveUrl("~/AreaRestrita/PlanejUrbano/EADECO/VisualizarPdf.ashx?arquivo=" + Server.UrlEncode(relativo));
        }


        // Normaliza URL_ARQUIVO do banco e retorna o caminho físico completo.
        // Tenta a raiz primeiro; se não existir, tenta cada subpasta alternativa.
        private string CaminhoFisico(string urlArquivo)
        {
            if (string.IsNullOrEmpty(urlArquivo)) return string.Empty;
            string normalizado = urlArquivo.TrimStart('/', '\\').Replace('/', '\\');
            return CAMINHO_BASE_EADECO + normalizado;
        }

        // Retorna o caminho físico real do arquivo, testando todos os prefixos conhecidos.
        // Resolve casos de unidades diferentes (V:, U:) e subpastas intermediárias (PRANCHAS).
        private string ResolverCaminhoReal(string urlArquivo)
        {
            if (string.IsNullOrEmpty(urlArquivo)) return string.Empty;
            string normalizado = urlArquivo.TrimStart('/', '\\').Replace('/', '\\');
            foreach (string prefixo in PREFIXOS_BUSCA)
            {
                string candidato = prefixo + normalizado;
                if (ArquivoExisteNoCaminho(candidato)) return candidato;
            }
            // Fallback: retorna caminho padrão para manter mensagens de erro coerentes
            return CAMINHO_BASE_EADECO + normalizado;
        }

        // Verifica existência de arquivo testando todos os prefixos conhecidos (unidades + subpastas).
        // Ignora diferença de case na extensão (.TIF vs .tif).
        private bool ArquivoExiste(string caminhoFisico)
        {
            if (string.IsNullOrEmpty(caminhoFisico)) return false;

            // Extrai a parte relativa (ex: LOTE40076B\21514.TIF) removendo qualquer prefixo conhecido
            string relativo = caminhoFisico;
            foreach (string prefixo in PREFIXOS_BUSCA)
            {
                if (caminhoFisico.StartsWith(prefixo, StringComparison.OrdinalIgnoreCase))
                {
                    relativo = caminhoFisico.Substring(prefixo.Length);
                    break;
                }
            }

            // Testa o caminho exato recebido primeiro, depois todos os prefixos com o relativo
            if (ArquivoExisteNoCaminho(caminhoFisico)) return true;
            foreach (string prefixo in PREFIXOS_BUSCA)
            {
                string candidato = prefixo + relativo;
                if (candidato != caminhoFisico && ArquivoExisteNoCaminho(candidato)) return true;
            }
            return false;
        }

        private bool ArquivoExisteNoCaminho(string caminhoFisico)
        {
            if (string.IsNullOrEmpty(caminhoFisico)) return false;
            if (File.Exists(caminhoFisico)) return true;
            string dir = Path.GetDirectoryName(caminhoFisico);
            string nomeArq = Path.GetFileNameWithoutExtension(caminhoFisico);
            string ext = Path.GetExtension(caminhoFisico);
            if (!Directory.Exists(dir)) return false;
            foreach (string f in Directory.GetFiles(dir, nomeArq + ".*"))
                if (string.Equals(Path.GetExtension(f), ext, StringComparison.OrdinalIgnoreCase)) return true;
            return false;
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            // Define qual permissão é necessária para acessar essa página
            PermissaoNecessaria = "PlanejamentoUrbanoEadeco;";
            //Botão Voltar
            BotaoVoltar.Click += BotaoVoltar_Click;
            btnTabelaDados1.Attributes["data-clientid"] = btnTabelaDados1.ClientID;

            if (!IsPostBack)
            {
                CarregarCombos();
                divGrid.Visible = false;
                divPesquisa.Visible = true;
                divResultado.Visible = false;
            }
        }
        protected void BotaoVoltar_Click(object sender, EventArgs e)
        {
            if (divPesquisa.Visible)
            {
                Response.Redirect("~/AreaRestrita/PlanejUrbano/MenuEadeco.aspx");
            }
            else if (divResultado.Visible)
            {
                divVisualiza.Visible = false;
                divPesquisa.Visible = true;
                divResultado.Visible = false;
            }
        }
        protected void btnPesquisar_Click(object sender, EventArgs e)
        {
            Pesquisar();
            ScriptManager.RegisterStartupScript(this, GetType(), "esconderLoading", "esconderLoading();", true);
        }
        protected void btnLimpar_Click(object sender, EventArgs e)
        {
            Limpar();
        }
        protected void btnTabelaDados1_Click(object sender, EventArgs e)
        {
            string acao = hfAcao1.Value;
            txtTipoAcao.Text = (acao == "") ? txtTipoAcao.Text : acao;
            string id = hfIdRegistro1.Value;
            txtSeqId.Text = id;

            if (txtTipoAcao.Text == "select")
            {
                TituloPagina.Text = "Consultar registro - Eadeco";
                btnAcao.Visible = false;
                CarregarDados();
                HabilitaDesabilita(false);
                FileUpload.Visible = false;
                btnCarregar.Visible = false;
                btnVisualizar.Visible = true;
                divPesquisa.Visible = false;
                divResultado.Visible = true;
                btnIncluir.Visible = false;
            }
            else if (txtTipoAcao.Text == "editar")
            {
                TituloPagina.Text = "Atualizar registro - Eadeco";
                btnAcao.Text = "Atualizar";
                CarregarDados();
                HabilitaDesabilita(true);
                txtDtaCadastro.Enabled = false;
                btnVisualizar.Visible = true;
                divPesquisa.Visible = false;
                divResultado.Visible = true;
                btnIncluir.Visible = true;

                //habilitar ou não para permitir carregar arquivo - so deixa subir se não tem TIF
                //vai liberar aqui pra quando for adicionar um registro
                FileUpload.Visible = false;
                btnCarregar.Visible = false;
                if (!ArquivoExiste(ResolverCaminhoReal(txtUrlArq.Text)))
                {
                    FileUpload.Visible = true;
                    btnCarregar.Visible = true;
                    ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                     "swalPadrao('Atenção!', 'Não existe o arquivo TIF (" + txtNomArq.Text + ") salvo no servidor.', 'warning')", true);
                }
            }
        }
        protected void btnCarregar_Click(object sender, EventArgs e)
        {
            try
            {
                string strNomeArq = FileUpload.FileName;
                string savePath = CaminhoFisico(txtUrlArq.Text).TrimStart('/', '\\').Replace('/', '\\');
                if (!File.Exists(savePath))
                {
                    string dirSave = Path.GetDirectoryName(savePath);
                    if (!Directory.Exists(dirSave)) Directory.CreateDirectory(dirSave);
                    FileUpload.SaveAs(savePath);
                    FileUpload.Visible = false;
                    btnCarregar.Text = "Visualizar";
                    ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                     "swalPadrao('Sucesso!', 'Arquivo carregado com sucesso.', 'success')", true);
                }
                else
                {
                    ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                        "swalPadrao('Aviso!', 'Já existe um arquivo salvo com este nome.', 'warning')", true);
                }
            }
            catch (Exception ex)
            {
                ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                 "swalPadrao('Erro!', 'O administrador do sistema foi informado do erro!', 'error')", true);
                new EnvioEmail().EnviarmailErro_ParaGeo(SessaoUsuario.LoginUsuario, SessaoUsuario.NomeUsuario
                   , "Página: WebInterface.AreaRestrita.PlanejUrbano.GerenciarEadeco<br />Erro:" + ex.ToString());
            }
        }
        protected void btnAcao_Click(object sender, EventArgs e)
        {
            try
            {
                EadecoInfo info = new EadecoInfo();
                info.SEQ_ID = txtSeqId.Text;

                #region CarregarCampos
                info.COD_CATEGORIA = ddlCategoria2.SelectedItem.Value;
                info.TITULO = txtTituloEdit.Text;
                info.DESCRICAO = txtDescricaoEdit.Text;
                info.DSC_LOCALIZACAO = txtDscLocalizacao.Text;
                info.COD_LOGRAD = txtCodLogradouro.Text;
                info.NOM_LOGRAD = txtLogradouro.Text;
                info.COD_BAIRRO = ddlBairro.SelectedItem.Value;
                info.NOM_BAIRRO = ddlBairro.SelectedItem.Text == "Selecione" ? "" : ddlBairro.SelectedItem.Text;
                info.NOM_LOTEAMENTO = txtLoteamento.Text;
                info.COD_SETOR = txtSetor.Text;
                info.COD_QUADRA = txtQuadra.Text;
                info.COD_LOTE = txtLote.Text;
                info.MES_ARQUIVO = txtMesArquivo.Text;
                info.ANO_ARQUIVO = txtAnoArquivo.Text;
                info.NOM_TUBO = txtTubo.Text;
                info.NOM_AUTOR = txtAutor.Text;
                info.NOM_DESENHISTA = txtDesenhista.Text;
                info.COD_MATERIAL = ddlMaterialEdit.SelectedItem.Value;
                info.NOM_MATERIAL = ddlMaterialEdit.SelectedItem.Text == "Selecione" ? "" : ddlMaterialEdit.SelectedItem.Text;
                info.NOM_CLASSE = txtClasse.Text;
                info.NOM_TIPO = txtTipo.Text; info.FLH_REVISAO = txtFlhRev.Text;
                info.DTA_REVISAO = txtDtaRev.Text;
                info.NOM_ESCALA = txtEscala.Text;
                info.IND_EXIBE = ddlExibe.SelectedItem.Value;
                info.OBSERVACAO = txtObservacao.Text;
                info.COD_DESENHO = txtCodDesenho.Text;
                info.NOM_ARQUIVO = txtNomArq.Text;
                info.URL_ARQUIVO = txtUrlArq.Text;
                #endregion

                switch (btnAcao.Text)
                {
                    case "Atualizar":
                        new EadecoDAL().AlterarSemImagem(info);
                        ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                         "swalPadrao('Sucesso!', 'Dados alterados com sucesso.', 'success')", true);
                        break;
                }
            }
            catch (Exception ex)
            {
                ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                 "swalPadrao('Erro!', 'O administrador do sistema foi informado do erro!', 'error')", true);

                new EnvioEmail().EnviarmailErro_ParaGeo(SessaoUsuario.LoginUsuario, SessaoUsuario.NomeUsuario
                   , "Página: WebInterface.AreaRestrita.PlanejUrbano.GerenciarEadeco<br />Erro:" + ex.ToString());
            }
        }
        protected void btnVisualizar_Click(object sender, EventArgs e)
        {
            divVisualiza.Visible = true;
            lblVisualiza.Text = string.Empty;

            string extensaoArquivo = "";
            extensaoArquivo = Path.GetExtension(txtUrlArq.Text.Trim());

            var extensoesAceitas = new List<string> {
                ".html", ".htm", ".pdf", ".txt",
                ".jpg", ".jpeg", ".png", ".gif", ".svg", ".webp", ".tif"
            };

            // verifica se a extensão do arquivo salvo é suportado para a visualização
            if (extensoesAceitas.Contains(extensaoArquivo.ToLower()))
            {
                if (!ArquivoExiste(ResolverCaminhoReal(txtUrlArq.Text.Replace(".TIF", ".PDF").Replace(".tif", ".pdf"))))
                {//Não existe o PDF
                    if (!ArquivoExiste(ResolverCaminhoReal(txtUrlArq.Text)))
                    {//Não existe o TIF
                        ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                         "swalPadrao('Atenção!', 'Não existe o arquivo TIF original (" + txtNomArq.Text + ") salvo no servidor e também não existe o arquivo em PDF.', 'warning')", true);
                    }
                    else
                    {//Existe o TIF
                        GerarPDF();
                        lblVisualiza.Text = "<iframe src='" + UrlPdf(txtUrlArq.Text) + "' style='width:100%;height:850px;' frameborder='0'></iframe>";
                    }
                }
                else
                {//Existe o PDF
                    if (!ArquivoExiste(ResolverCaminhoReal(txtUrlArq.Text)))
                    {//Não existe o TIF
                        ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                         "swalPadrao('Atenção!', 'Não existe o arquivo TIF original (" + txtNomArq.Text + ") salvo no servidor. Existe apenas um PDF no servidor.', 'warning')", true);
                    }
                    lblVisualiza.Text = "<iframe src='" + UrlPdf(txtUrlArq.Text) + "' style='width:100%;height:850px;' frameborder='0'></iframe>";
                }
                btnVisualizar.Focus();
            }
            else
            {
                ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                    "swalPadrao('Atenção!', 'Tipo de arquivo não suportado para visualização. Baixe-o para visualizar.', 'warning')", true);
            }

        }
        protected void btnTabelaDados2_Click(object sender, EventArgs e)
        {
            txtTipoEquip.Text = hfAcao2.Value;
            string id = hfIdRegistro2.Value;

            if (txtTipoEquip.Text == "excluir")
            {
                try
                {
                    new EadecoDAL().RemoverSubCategoria(id);
                    CarregarSubCategorias();
                    ddlSubcategoria2.SelectedIndex = ddlSubcategoria2.Items.IndexOf(ddlSubcategoria2.Items.FindByValue(""));
                    ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                     "swalPadrao('Sucesso!', 'Excluído com sucesso', 'success')", true);
                }
                catch (Exception ex)
                {
                    ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                    "swalPadrao('Erro!', 'Erro:" + ex.Message + "', 'error')", true);
                    return;
                }
            }

        }
        protected void btnIncluir_Click(object sender, EventArgs e)
        {
            if (ddlSubcategoria2.SelectedItem.Value != "")
            {
                try
                {
                    new EadecoDAL().IncluirSubCategoria(txtSeqId.Text, ddlSubcategoria2.SelectedItem.Value);
                    CarregarSubCategorias();
                    ddlSubcategoria2.SelectedIndex = ddlSubcategoria2.Items.IndexOf(ddlSubcategoria2.Items.FindByValue(""));
                    ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                     "swalPadrao('Sucesso!', 'Incluídos com sucesso', 'success')", true);
                }
                catch (Exception ex)
                {
                    ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                    "swalPadrao('Erro!', 'Erro:" + ex.Message + "', 'error')", true);
                    return;
                }
            }
        }
        protected void btnDownload_Click(object sender, System.Web.UI.ImageClickEventArgs e)
        {
            string savePath = UrlPdf(txtUrlArq.Text);
            string _open = "window.open('" + savePath + "');";
            ScriptManager.RegisterStartupScript(this, GetType(), Guid.NewGuid().ToString(), _open, true);
        }
        private void CarregarCombos()
        {
            DataTable dt1 = new EadecoDAL().ComboCategoria();
            ddlCategoria1.DataSource = dt1;
            ddlCategoria1.DataBind();
            ddlCategoria1.Items.Insert(0, new ListItem("Selecione", ""));
            ddlCategoria2.DataSource = dt1;
            ddlCategoria2.DataBind();
            ddlCategoria2.Items.Insert(0, new ListItem("Selecione", ""));

            DataTable dt2 = new EadecoDAL().ComboSubCategoria();
            ddlSubcategoria1.DataSource = dt2;
            ddlSubcategoria1.DataBind();
            ddlSubcategoria1.Items.Insert(0, new ListItem("Selecione", ""));
            ddlSubcategoria2.DataSource = dt2;
            ddlSubcategoria2.DataBind();
            ddlSubcategoria2.Items.Insert(0, new ListItem("Selecione", ""));

            DataTable dt3 = new EadecoDAL().ComboMaterial();
            ddlMaterial.DataSource = dt3;
            ddlMaterial.DataBind();
            ddlMaterial.Items.Insert(0, new ListItem("Selecione", ""));
            ddlMaterialEdit.DataSource = dt3;
            ddlMaterialEdit.DataBind();
            ddlMaterialEdit.Items.Insert(0, new ListItem("Selecione", ""));

            DataTable dt4 = new ConsultaBairrosDAL().ComboBairros();
            ddlBairro.DataSource = dt4;
            ddlBairro.DataBind();
            ddlBairro.Items.Insert(0, new ListItem("Selecione", ""));

            DataTable dt5 = new EadecoDAL().ComboExibe();
            ddlExibe.DataSource = dt5;
            ddlExibe.DataBind();
            ddlExibe.Items.Insert(0, new ListItem("Selecione", ""));
        }
        private const int REGISTROS_POR_PAGINA = 50;

        private int PaginaAtual
        {
            get { return ViewState["PaginaAtual"] != null ? (int)ViewState["PaginaAtual"] : 1; }
            set { ViewState["PaginaAtual"] = value; }
        }
        private int TotalRegistros
        {
            get { return ViewState["TotalRegistros"] != null ? (int)ViewState["TotalRegistros"] : 0; }
            set { ViewState["TotalRegistros"] = value; }
        }
        private int TotalPaginas => (int)Math.Ceiling((double)TotalRegistros / REGISTROS_POR_PAGINA);

        // Armazena o resultado completo no ViewState para paginar sem voltar ao banco
        private DataTable ResultadoPesquisa
        {
            get { return ViewState["ResultadoPesquisa"] as DataTable; }
            set { ViewState["ResultadoPesquisa"] = value; }
        }

        private void Pesquisar(int pagina = 1)
        {
            Validacao validador = new Validacao();
            if (!validador.ValidaDDL(this, ddlCategoria1, "A categoria deve ser selecionada")) return;

            // Só vai ao banco na primeira página — nas demais usa o ViewState
            if (pagina == 1)
            {
                string pCategoria = ddlCategoria1.SelectedItem.Value == "" ? "0" : ddlCategoria1.SelectedItem.Value;
                string pSubCategoria = ddlSubcategoria1.SelectedItem.Value == "" ? "0" : ddlSubcategoria1.SelectedItem.Value;
                string pMaterial = ddlMaterial.SelectedItem.Value == "" ? "0" : ddlMaterial.SelectedItem.Value;

                DataTable dtCompleto = new EadecoDAL().Pesquisar(
                    pCategoria, txtTitulo.Text, txtDescricao.Text,
                    txtLocalizacao.Text, pMaterial, pSubCategoria);

                if (dtCompleto == null || dtCompleto.Rows.Count == 0)
                {
                    ResultadoPesquisa = null;
                    TotalRegistros = 0;
                    PaginaAtual = 1;
                    rptTabelaDados1.DataSource = null;
                    rptTabelaDados1.DataBind();
                    divGrid.Visible = false;
                    btnAnterior.Enabled = false;
                    btnProximo.Enabled = false;
                    lblPaginacao.Text = "";
                    ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                        "swalPadrao('Informação!', 'Nenhum dado encontrado para esta pesquisa.', 'info')", true);
                    return;
                }

                ResultadoPesquisa = dtCompleto;
                TotalRegistros = dtCompleto.Rows.Count;
            }

            DataTable dtCompleto2 = ResultadoPesquisa;
            if (dtCompleto2 == null) return;

            // Fatia a página atual
            int startRow = (pagina - 1) * REGISTROS_POR_PAGINA;
            DataTable dtPagina = dtCompleto2.AsEnumerable()
                .Skip(startRow)
                .Take(REGISTROS_POR_PAGINA)
                .CopyToDataTable();

            PaginaAtual = pagina;

            rptTabelaDados1.DataSource = dtPagina;
            rptTabelaDados1.DataBind();
            divGrid.Visible = true;

            // Atualiza controles de paginação
            btnAnterior.Enabled = PaginaAtual > 1;
            btnProximo.Enabled = PaginaAtual < TotalPaginas;
            lblPaginacao.Text = $"Página {PaginaAtual} de {TotalPaginas} ({TotalRegistros} registros)";
        }

        protected void btnAnterior_Click(object sender, EventArgs e)
        {
            if (PaginaAtual > 1)
                Pesquisar(PaginaAtual - 1);
            ScriptManager.RegisterStartupScript(this, GetType(), "esconderLoading", "esconderLoading();", true);
        }

        protected void btnProximo_Click(object sender, EventArgs e)
        {
            if (PaginaAtual < TotalPaginas)
                Pesquisar(PaginaAtual + 1);
            ScriptManager.RegisterStartupScript(this, GetType(), "esconderLoading", "esconderLoading();", true);
        }
        private void Limpar()
        {
            txtDescricao.Text = string.Empty;
            txtTitulo.Text = string.Empty;
            txtLocalizacao.Text = string.Empty;
            ddlCategoria1.SelectedIndex = ddlCategoria1.Items.IndexOf(ddlCategoria1.Items.FindByText(""));
            ddlSubcategoria1.SelectedIndex = ddlSubcategoria1.Items.IndexOf(ddlSubcategoria1.Items.FindByText(""));
            ddlMaterial.SelectedIndex = ddlMaterial.Items.IndexOf(ddlMaterial.Items.FindByText(""));

            rptTabelaDados1.DataSource = null;
            rptTabelaDados1.DataBind();

            divGrid.Visible = false;
            divPesquisa.Visible = true;
            divResultado.Visible = false;
        }
        private void HabilitaDesabilita(bool bnlValor)
        {
            ddlCategoria2.Enabled = bnlValor;
            ddlSubcategoria2.Enabled = bnlValor;
            Msg1.Visible = bnlValor;
            txtTituloEdit.Enabled = bnlValor;
            txtDescricaoEdit.Enabled = bnlValor;
            txtDscLocalizacao.Enabled = bnlValor;
            txtLogradouro.Enabled = bnlValor;
            txtCodLogradouro.Enabled = bnlValor;
            ddlBairro.Enabled = bnlValor;
            txtLoteamento.Enabled = bnlValor;
            txtSetor.Enabled = bnlValor;
            txtQuadra.Enabled = bnlValor;
            txtLote.Enabled = bnlValor;
            txtMesArquivo.Enabled = bnlValor;
            txtAnoArquivo.Enabled = bnlValor;
            txtTubo.Enabled = bnlValor;
            txtAutor.Enabled = bnlValor;
            txtDesenhista.Enabled = bnlValor;
            ddlMaterialEdit.Enabled = bnlValor;
            txtClasse.Enabled = bnlValor;
            txtTipo.Enabled = bnlValor;
            txtFlhRev.Enabled = bnlValor;
            txtDtaRev.Enabled = bnlValor;
            txtEscala.Enabled = bnlValor;
            ddlExibe.Enabled = bnlValor;
            txtObservacao.Enabled = bnlValor;
            txtCodDesenho.Enabled = bnlValor;
            txtDtaCadastro.Enabled = bnlValor;

            if (bnlValor)
            {
                ddlCategoria2.BackColor = Color.White;
                ddlSubcategoria2.BackColor = Color.White;
                txtTituloEdit.BackColor = Color.White;
                txtDescricaoEdit.BackColor = Color.White;
                txtDscLocalizacao.BackColor = Color.White;
                txtLogradouro.BackColor = Color.White;
                txtCodLogradouro.BackColor = Color.White;
                ddlBairro.BackColor = Color.White;
                txtLoteamento.BackColor = Color.White;
                txtSetor.BackColor = Color.White;
                txtQuadra.BackColor = Color.White;
                txtLote.BackColor = Color.White;
                txtMesArquivo.BackColor = Color.White;
                txtAnoArquivo.BackColor = Color.White;
                txtTubo.BackColor = Color.White;
                txtAutor.BackColor = Color.White;
                txtDesenhista.BackColor = Color.White;
                ddlMaterialEdit.BackColor = Color.White;
                txtClasse.BackColor = Color.White;
                txtTipo.BackColor = Color.White;
                txtFlhRev.BackColor = Color.White;
                txtDtaRev.BackColor = Color.White;
                txtEscala.BackColor = Color.White;
                ddlExibe.BackColor = Color.White;
                txtObservacao.BackColor = Color.White;
                txtCodDesenho.BackColor = Color.White;
                txtTituloEdit.ForeColor = Color.Black;
                txtDescricaoEdit.ForeColor = Color.Black;
                txtDscLocalizacao.ForeColor = Color.Black;
                txtLogradouro.ForeColor = Color.Black;
                txtCodLogradouro.ForeColor = Color.Black;
                txtLoteamento.ForeColor = Color.Black;

                txtQuadra.ForeColor = Color.Black;
                txtLote.ForeColor = Color.Black;
                txtMesArquivo.ForeColor = Color.Black;
                txtAnoArquivo.ForeColor = Color.Black;
                txtTubo.ForeColor = Color.Black;
                txtAutor.ForeColor = Color.Black;
                txtDesenhista.ForeColor = Color.Black;
                txtClasse.ForeColor = Color.Black;
                txtTipo.ForeColor = Color.Black;
                txtFlhRev.ForeColor = Color.Black;
                txtDtaRev.ForeColor = Color.Black;
                txtEscala.ForeColor = Color.Black;
                txtObservacao.ForeColor = Color.Black;
                txtCodDesenho.ForeColor = Color.Black;
            }
            else
            {
                txtTituloEdit.ForeColor = Color.DarkGray;
                txtDescricaoEdit.ForeColor = Color.DarkGray;
                txtDscLocalizacao.ForeColor = Color.DarkGray;
                txtLogradouro.ForeColor = Color.DarkGray;
                txtCodLogradouro.ForeColor = Color.DarkGray;
                txtLoteamento.ForeColor = Color.DarkGray;
                txtSetor.ForeColor = Color.DarkGray;
                txtQuadra.ForeColor = Color.DarkGray;
                txtLote.ForeColor = Color.DarkGray;
                txtMesArquivo.ForeColor = Color.DarkGray;
                txtAnoArquivo.ForeColor = Color.DarkGray;
                txtTubo.ForeColor = Color.DarkGray;
                txtAutor.ForeColor = Color.DarkGray;
                txtDesenhista.ForeColor = Color.DarkGray;
                txtClasse.ForeColor = Color.DarkGray;
                txtTipo.ForeColor = Color.DarkGray;
                txtFlhRev.ForeColor = Color.DarkGray;
                txtDtaRev.ForeColor = Color.DarkGray;
                txtEscala.ForeColor = Color.DarkGray;
                txtObservacao.ForeColor = Color.DarkGray;
                txtCodDesenho.ForeColor = Color.DarkGray;
            }
        }
        private void CarregarDados()
        {
            EadecoInfo info = new EadecoInfo();
            info = new EadecoDAL().Selecionar(txtSeqId.Text);

            #region carregar dados
            ddlCategoria2.SelectedIndex = ddlCategoria2.Items.IndexOf(ddlCategoria2.Items.FindByValue(info.COD_CATEGORIA));
            txtTituloEdit.Text = info.TITULO;
            txtDescricaoEdit.Text = info.DESCRICAO;
            txtDscLocalizacao.Text = info.DSC_LOCALIZACAO;
            txtLogradouro.Text = info.NOM_LOGRAD;
            txtCodLogradouro.Text = info.COD_LOGRAD;
            ddlBairro.SelectedIndex = ddlBairro.Items.IndexOf(ddlBairro.Items.FindByValue(info.COD_BAIRRO));
            txtLoteamento.Text = info.NOM_LOTEAMENTO;
            txtSetor.Text = info.COD_SETOR;
            txtQuadra.Text = info.COD_QUADRA;
            txtLote.Text = info.COD_LOTE;
            txtMesArquivo.Text = info.MES_ARQUIVO;
            txtAnoArquivo.Text = info.ANO_ARQUIVO;
            txtTubo.Text = info.NOM_TUBO;
            txtAutor.Text = info.NOM_AUTOR;
            txtDesenhista.Text = info.NOM_DESENHISTA;
            ddlMaterialEdit.SelectedIndex = ddlMaterialEdit.Items.IndexOf(ddlMaterialEdit.Items.FindByValue(info.COD_MATERIAL));
            txtClasse.Text = info.NOM_CLASSE;
            txtTipo.Text = info.NOM_TIPO;
            txtFlhRev.Text = info.FLH_REVISAO;
            txtDtaRev.Text = info.DTA_REVISAO;
            txtEscala.Text = info.NOM_ESCALA;
            ddlExibe.SelectedIndex = ddlExibe.Items.IndexOf(ddlExibe.Items.FindByValue(info.IND_EXIBE));
            txtObservacao.Text = info.OBSERVACAO;
            txtCodDesenho.Text = info.COD_DESENHO;
            txtDtaCadastro.Text = info.DTA_CADASTRO;
            #endregion

            CarregarSubCategorias();
            txtNomArq.Text = info.NOM_ARQUIVO;
            txtUrlArq.Text = info.URL_ARQUIVO;//.Replace("PRANCHAS/", "");
            lblCarregado.Text = info.URL_ARQUIVO;//.Replace("PRANCHAS/", "");
        }
        private void GerarPDF()
        {
            // Localiza o TIF em qualquer prefixo conhecido (V:\, U:\, etc.)
            string caminhoTif = ResolverCaminhoReal(txtUrlArq.Text);
            string arq = txtNomArq.Text;

            // JPEG e PDF são sempre gerados em V:\ (servidor web) para ficarem acessíveis via URL
            string relativo = txtUrlArq.Text.TrimStart('/', '\\').Replace('/', '\\');
            string caminhoJpeg = (CAMINHO_BASE_EADECO + relativo).ToUpper().Replace(".TIF", ".JPEG");
            string caminhoPdf = (CAMINHO_BASE_EADECO + relativo).ToUpper().Replace(".TIF", ".PDF");

            // Garante que a subpasta existe em V:\ antes de gravar
            string dirPdf = Path.GetDirectoryName(caminhoPdf);
            if (!Directory.Exists(dirPdf)) Directory.CreateDirectory(dirPdf);

            // Transformar TIF em JPEG com marca d'água — salva direto em V:\
            CarregarImagemMarcaDAgua(caminhoTif, arq, caminhoJpeg);

            // Gerar PDF usando o JPEG
            iTextSharp.text.Rectangle pageSize = null;

            using (var srcImage = new Bitmap(caminhoJpeg))
            {
                pageSize = new iTextSharp.text.Rectangle(0, 0, srcImage.Width, srcImage.Height);
            }
            using (var ms = new MemoryStream())
            {
                var document = new iTextSharp.text.Document(pageSize, 0, 0, 0, 0);
                iTextSharp.text.pdf.PdfWriter.GetInstance(document, ms).SetFullCompression();
                document.Open();
                var image = iTextSharp.text.Image.GetInstance(caminhoJpeg);

                document.Add(image);
                document.Close();

                File.WriteAllBytes(caminhoPdf, ms.ToArray());

                // Apagar JPEG temporário
                File.Delete(caminhoJpeg);
            }
        }
        private void CarregarSubCategorias()
        {
            DataTable dt1 = new EadecoDAL().ListarSubCategorias(txtSeqId.Text);
            if (dt1.Rows.Count > 0)
            {
                rptTabelaDados2.DataSource = dt1;
                rptTabelaDados2.DataBind();
            }
            else
            {
                rptTabelaDados2.DataSource = null;
                rptTabelaDados2.DataBind();
            }
        }
        protected void Msg1_Click(object sender, System.Web.UI.ImageClickEventArgs e)
        {
            string Mensagem = "Ao incluir ou excluir uma subcategoria, não é preciso salvar no final da página.";
            ClientScript.RegisterClientScriptBlock(GetType(), "alert",
            "swalPadrao('Informação!', '" + Mensagem + "', 'info')", true);
        }
        protected void ddlCategoria2_SelectedIndexChanged(object sender, EventArgs e)
        {
            // Aproveita dados já em ViewState se disponíveis, evitando query extra ao banco
            DataTable dt = ViewState["ComboSubCategoriaCache"] as DataTable;
            if (dt == null)
            {
                dt = new EadecoDAL().ComboSubCategoria();
                ViewState["ComboSubCategoriaCache"] = dt;
            }

            if (ddlCategoria2.SelectedItem.Text == "QUADRAS FISCAIS")
            {
                DataView dvFiltrado = new DataView(dt);
                dvFiltrado.RowFilter = "DSC LIKE '%QUADRAS FISCAIS%'";
                ddlSubcategoria2.DataSource = dvFiltrado;
            }
            else
            {
                ddlSubcategoria2.DataSource = dt;
            }
            ddlSubcategoria2.DataBind();
            ddlSubcategoria2.Items.Insert(0, new ListItem("Selecione", ""));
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
        protected void txtLogradouro_TextChanged(object sender, EventArgs e)
        {
            if (txtLogradouro.Text.Contains(" - "))
            {
                string nome_log = txtLogradouro.Text;
                int posicaoCaractere = nome_log.LastIndexOf("- ");
                nome_log = nome_log.Substring(posicaoCaractere + 1);
                txtCodLogradouro.Text = nome_log.Trim();
            }
            txtLogradouro.Enabled = false;
            ScriptManager.RegisterStartupScript(this, GetType(), "esconderLoading", "esconderLoading();", true);
        }

        #region TIF para PDF

        // Cache estático da marca d'água — carregada uma única vez por AppDomain
        private static System.Drawing.Image _marcaDaguaCache = null;
        private static readonly object _marcaDaguaLock = new object();

        private System.Drawing.Image ObterMarcaDagua()
        {
            if (_marcaDaguaCache == null)
            {
                lock (_marcaDaguaLock)
                {
                    if (_marcaDaguaCache == null)
                    {
                        string path = HttpContext.Current.Server.MapPath("~/Includes/Imagens/marcadagua.png");
                        _marcaDaguaCache = System.Drawing.Image.FromFile(path);
                    }
                }
            }
            return _marcaDaguaCache;
        }

        // Transformar TIF em JPEG com marca dágua
        public string dsCaminho = "";
        public System.Drawing.Image frame;
        public System.Drawing.Image playbutton;
        public Bitmap bitmap;
        public Graphics canvas;
        public void CarregarImagemMarcaDAgua(string camin, string nomeArq, string caminhoJpegDestino = null)
        {
            dsCaminho = string.Empty;
            frame = System.Drawing.Image.FromFile(camin);
            int width = 0;
            int height = 0;
            width = frame.Width;
            height = frame.Height;

            playbutton = ObterMarcaDagua();

            bitmap = new Bitmap(width, height);
            canvas = Graphics.FromImage(bitmap);

            try
            {
                using (frame)
                {
                    using (bitmap)
                    {
                        using (canvas)
                        {
                            canvas.InterpolationMode = InterpolationMode.Low;

                            canvas.DrawImage(frame,
                                         new System.Drawing.Rectangle(5,
                                                       5,
                                                       width,
                                                       height),
                                         new System.Drawing.Rectangle(8,
                                                       8,
                                                       frame.Width,
                                                       frame.Height),
                                         GraphicsUnit.Pixel);


                            canvas.DrawImage(playbutton, -1, -1, frame.Width, frame.Height);

                            canvas.Save();

                            // Usa destino explícito se informado (ex: sempre V:\), senão usa mesma pasta do TIF
                            string caminJpeg = !string.IsNullOrEmpty(caminhoJpegDestino)
                                ? caminhoJpegDestino
                                : camin.ToUpper().Replace(".TIF", ".JPEG");

                            bitmap.Save(caminJpeg, System.Drawing.Imaging.ImageFormat.Jpeg);

                            dsCaminho = caminJpeg;
                        }
                    }
                }
            }
            catch (Exception erro)
            {
                if (erro.Message == "Memória insuficiente.")
                {
                    LiberarMemoria(frame, playbutton, bitmap, canvas);
                    DiminuirTamanhoImagem(camin.ToUpper(), nomeArq.ToUpper());
                }
                else
                {
                    ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                    "swalPadrao('Erro!', 'O administrador do sistema foi informado do erro!', 'error')", true);

                    new EnvioEmail().EnviarmailErro_ParaGeo(SessaoUsuario.LoginUsuario, SessaoUsuario.NomeUsuario
                        , "Página: WebInterface.AreaRestrita.PlanejUrbano.GerenciarEadeco<br />Erro:" + erro.ToString());
                }
            }
            finally
            {
                LiberarMemoria(frame, playbutton, bitmap, canvas);
            }
        }
        public void LiberarMemoria(System.Drawing.Image image, System.Drawing.Image image2, Bitmap bitmap, Graphics graphic)
        {
            try
            {
                if (image != null)
                    image.Dispose();

                if (bitmap != null)
                    bitmap.Dispose();

                if (graphic != null)
                    graphic.Dispose();

                // image2 (marca d'água) é cacheada estaticamente — não deve ser disposed aqui
            }
            catch (Exception ex)
            {
                ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                     "swalPadrao('Erro!', 'O administrador do sistema foi informado do erro!', 'error')", true);

                new EnvioEmail().EnviarmailErro_ParaGeo(SessaoUsuario.LoginUsuario, SessaoUsuario.NomeUsuario
                  , "Página: WebInterface.AreaRestrita.PlanejUrbano.GerenciarEadeco<br />Erro:" + ex.ToString());
            }
        }
        public void DiminuirTamanhoImagem(string caminhoComArquivo, string arquivo)
        {
            int maxW = 10000;
            int maxH = 10000;
            string retCaminho = "";

            System.Drawing.Image myImage = null;
            Bitmap bitmap = null;

            try
            {
                myImage = System.Drawing.Image.FromFile(caminhoComArquivo);

                int w = (myImage.Width > maxW ? maxW : myImage.Width);
                int h = (myImage.Height > maxH ? maxH : myImage.Height);

                // Salva versão reduzida com sufixo _reduced para não sobrescrever o original
                string caminhoReduzido = caminhoComArquivo.ToUpper().Replace(".TIF", "_REDUCED.TIF");

                bitmap = new Bitmap(w, h, System.Drawing.Imaging.PixelFormat.Format16bppRgb555);

                using (myImage)
                {
                    using (bitmap)
                    {
                        Graphics newGraphic = Graphics.FromImage(bitmap);
                        newGraphic.DrawImage(myImage, 0, 0, w, h);
                        newGraphic.Dispose();
                        bitmap.Save(caminhoReduzido, System.Drawing.Imaging.ImageFormat.Tiff);
                        retCaminho = caminhoReduzido;
                    }
                }

                if (retCaminho != "")
                {
                    // Chama com o arquivo reduzido — não volta para este método (sem loop)
                    CarregarImagemMarcaDAgua(retCaminho, arquivo);

                    // Remove arquivo temporário reduzido após uso
                    if (File.Exists(retCaminho))
                        File.Delete(retCaminho);
                }
            }
            catch (Exception ex)
            {
                ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                 "swalPadrao('Erro!', 'O administrador do sistema foi informado do erro!', 'error')", true);

                new EnvioEmail().EnviarmailErro_ParaGeo(SessaoUsuario.LoginUsuario, SessaoUsuario.NomeUsuario
                    , "Página: WebInterface.AreaRestrita.PlanejUrbano.GerenciarEadeco<br />Erro:" + ex.ToString());
            }
            finally
            {
                LiberarMemoria(myImage, null, bitmap, null);
            }
        }
        #endregion
    }
}