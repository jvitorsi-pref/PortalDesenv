using PortalSiga.WebControls;
using System;
using System.Data;
using System.Web;
using PortalSiga.OracleDAL.AreaRestrita.Website;
using System.Net;
using System.IO;
using System.Text;
using PortalSiga.Model.AreaRestrita.Website;
using System.Collections.Generic;
using PortalSiga.OracleDAL.AreaRestrita.Metadados;
using System.Web.UI.WebControls;
using System.Linq;

namespace WebInterface.AreaRestrita.AdmSiga.Website
{
    public partial class GerenciarNoticias : PageBase
    {
        private const string URL_BASE_IMAGENS = "https://siga.santoandre.sp.gov.br/ARQUIVOS/NOTICIAS/IMAGENS/";
        protected void Page_Load(object sender, EventArgs e)
        {
            // Define qual permissão é necessária para acessar essa página
            PermissaoNecessaria = "AdminSiga";
            //Botão Voltar
            BotaoVoltar.Click += BotaoVoltar_Click;
            btnTabelaDados1.Attributes["data-clientid"] = btnTabelaDados1.ClientID;
            CKEditor1.BasePath = "/ckeditor/";
            CKEditor1.CustomConfig = ResolveUrl("~/ckeditor/config.js?v=1");

            if (!IsPostBack)
            {
                divListar.Visible = true;
                divEditar.Visible = false;
                CarregaCombos();
                Pesquisar();
            }
        }
        protected void BotaoVoltar_Click(object sender, EventArgs e)
        {
            LimparCampos();
            if (divListar.Visible)
            {
                Response.Redirect("~/AreaRestrita/AdmSiga/MenuWebsiteGerenciar.aspx");
            }
            else if (divEditar.Visible)
            {
                divListar.Visible = true;
                divEditar.Visible = false;
            }
        }
        // Listar //
        protected void btnAdicionar_Click(object sender, EventArgs e)
        {
            ddlTema.Enabled = true;
            txtTags.Enabled = true;
            ddlDisponivel.Enabled = true;
            txtDataNoticia.Enabled = true;
            FileUpload.Enabled = true;
            btnCarregar.Enabled = true;
            CKEditor1.Enabled = true;
            txtTipo.Text = "Adicionar";
            divListar.Visible = false;
            divEditar.Visible = true;
            btnAcao.Text = "Adicionar";
            lblTitulo.Text = "Adicionar Notícia";
            divDadosInclusao.Visible = false;
            txtTitulo.Enabled = true;
            LimparCampos();
        }
        private void Pesquisar()
        {
            DataTable dt = new NoticiasDAL().Listar();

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
            divListar.Visible = false;
            divEditar.Visible = true;
            string acao = hfAcao1.Value;
            txtTipo.Text = (acao == "") ? txtTipo.Text : acao;
            string id = hfIdRegistro1.Value;
            txtID.Text = id;

            NoticiasInfo Info = new NoticiasInfo();
            string pHTML = string.Empty;

            Info = new NoticiasDAL().Selecionar(txtID.Text);
            txtTitulo.Text = Info.Titulo;
            txtTitulo.Enabled = false;
            ddlTema.SelectedIndex = ddlTema.Items.IndexOf(ddlTema.Items.FindByText(Info.NomTema));
            txtTags.Text = Info.Tags;
            ddlDisponivel.SelectedIndex = ddlDisponivel.Items.IndexOf(ddlDisponivel.Items.FindByText(Info.Disponivel));
            lblUsrInclusao.Text = Info.Usuario;
            lblDtaInclusao.Text = Info.DtaCriacao;
            txtDataNoticia.Text = Info.DtaNoticia;
            pHTML = "D://SITES//PORTAL//ARQUIVOS//NOTICIAS//" + Info.Url;
            Converter(pHTML);
            lblUrl.Text = "D://SITES//PORTAL//ARQUIVOS//NOTICIAS//" + Info.Url;

            // Verifique se existe uma URL de imagem no objeto Info que veio do banco
            if (!string.IsNullOrEmpty(Info.UrlImagem)) // Supondo que a propriedade se chame ImagemUrl
            {
                // 1. Guarda APENAS O NOME do arquivo no HiddenField.
                hfNomeArquivoImagem.Value = Info.UrlImagem;

                // 2. Monta a URL COMPLETA para a visualização na hora.
                imgPreview.ImageUrl = URL_BASE_IMAGENS + Info.UrlImagem;
                imgPreview.Visible = true;
            }
            else
            {
                // Garante que se não houver imagem no banco, o campo e a preview fiquem limpos
                hfNomeArquivoImagem.Value = string.Empty;
                imgPreview.Visible = false;
            }

            if (acao == "editar")
            {
                ddlTema.Enabled = true;
                txtTags.Enabled = true;
                ddlDisponivel.Enabled = true;
                txtDataNoticia.Enabled = true;
                FileUpload.Enabled = true;
                btnCarregar.Enabled = true;
                CKEditor1.Enabled = true;
                txtTipo.Text = "Atualizar";
                btnAcao.Text = "Atualizar";
                lblTitulo.Text = "Atualizar Notícia";
                divDadosInclusao.Visible = true;
            }
            else if (acao == "excluir")
            {
                ddlTema.Enabled = false;
                txtTags.Enabled = false;
                ddlDisponivel.Enabled = false;
                txtDataNoticia.Enabled = false;
                FileUpload.Enabled = false;
                btnCarregar.Enabled = false;
                CKEditor1.Enabled = false;
                txtTipo.Text = "Excluir";
                btnAcao.Text = "Excluir";
                lblTitulo.Text = "Excluir Notícia";
                divDadosInclusao.Visible = true;
            }
        }
        // Adicionar-Editar-Excluir //
        protected void btnAcao_Click(object sender, EventArgs e)
        {
            NoticiasInfo Info = new NoticiasInfo();
            switch (txtTipo.Text)
            {
                case "Adicionar":
                    if (Valida())
                    {
                        string strNomeArq = new FuncoesGenericas().SomenteTexto(txtTitulo.Text).Replace("  ", " ").Replace(" ", "-") + ".html";
                        string caminho = "D://SITES//PORTAL//ARQUIVOS//NOTICIAS//" + strNomeArq;
                        if (File.Exists(caminho))
                        {
                            ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                                "swalPadrao('Atenção!', 'Já existe um arquivo com este nome. Altere o nome do título da notícia.', 'warning')", true);
                            return;
                        }
                        if (Carregar())
                        {
                            Info.Titulo = txtTitulo.Text.Replace("  ", " ");
                            List<string> listNome = SessaoUsuario.NomeUsuario.Split(' ').ToList();
                            Info.Usuario = listNome[0] + " " + listNome[listNome.Count - 1];
                            Info.NomTema = (ddlTema.SelectedItem.Text == "Selecione" ? "" : ddlTema.SelectedItem.Text);
                            Info.Tags = txtTags.Text;
                            Info.Url = new FuncoesGenericas().SomenteTexto(txtTitulo.Text).Replace("  ", " ").Replace(" ", "-") + ".html";
                            Info.Disponivel = ddlDisponivel.SelectedItem.Value;
                            Info.DtaNoticia = txtDataNoticia.Text;
                            Info.UrlImagem = hfNomeArquivoImagem.Value;
                            new NoticiasDAL().Incluir(Info);
                            ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                            "swalPadrao('Sucesso!', 'Inclusão efetuada com sucesso', 'success')", true);
                            divListar.Visible = true;
                            divEditar.Visible = false;
                            Pesquisar();
                        }
                    }
                    break;
                case "Atualizar":
                    if (Valida())
                    {
                        if (Carregar())
                        {
                            Info.Codigo = txtID.Text;
                            Info.Titulo = txtTitulo.Text.Replace("  ", " ");
                            Info.NomTema = (ddlTema.SelectedItem.Text == "Selecione" ? "" : ddlTema.SelectedItem.Text);
                            Info.Tags = txtTags.Text;
                            Info.Disponivel = ddlDisponivel.SelectedItem.Value;
                            Info.DtaNoticia = txtDataNoticia.Text;
                            Info.UrlImagem = hfNomeArquivoImagem.Value;
                            new NoticiasDAL().Alterar(Info);
                            ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                            "swalPadrao('Sucesso!', 'Alteração efetuada com sucesso', 'success')", true);
                            divListar.Visible = true;
                            divEditar.Visible = false;
                            Pesquisar();
                        }
                    }
                    break;
                case "Excluir":
                    if (File.Exists(lblUrl.Text))
                    {
                        File.Delete(lblUrl.Text);
                    }
                    new NoticiasDAL().Excluir(txtID.Text);
                    ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                    "swalPadrao('Sucesso!', 'Exclusão efetuada com sucesso', 'success')", true);
                    divListar.Visible = true;
                    divEditar.Visible = false;
                    Pesquisar();
                    break;
            }
        }
        private bool Valida()
        {
            if (txtTitulo.Text == "")
            {
                ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                    "swalPadrao('Atenção!', 'Título deve ser informado.', 'warning')", true);
                return false;
            }
            if (txtTags.Text == "")
            {
                ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                    "swalPadrao('Atenção!', 'Tags devem ser informadas.', 'warning')", true);
                return false;
            }
            if (txtDataNoticia.Text == "")
            {
                ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                    "swalPadrao('Atenção!', 'Informe a data da notícia.', 'warning')", true);
                return false;
            }
            if (ddlDisponivel.SelectedIndex == 0)
            {
                ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                    "swalPadrao('Atenção!', 'Disponibilidade deve ser informada.', 'warning')", true);
                return false;
            }
            if (CKEditor1.Text == "")
            {
                ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                    "swalPadrao('Atenção!', 'Não há notícia descrita.', 'warning')", true);
                return false;
            }
            if (string.IsNullOrWhiteSpace(hfNomeArquivoImagem.Value))
            {
                ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                    "swalPadrao('Atenção!', 'É obrigatório carregar uma imagem para a notícia.', 'warning')", true);
                return false;
            }
            return true;
        }
        private void Converter(string pHTML)
        {
            using (WebClient client = new WebClient())
            {
                string strhtml = client.DownloadString(pHTML);
                CKEditor1.Text = strhtml;
            }
        }
        protected bool Carregar()
        {
            try
            {
                string strNomeArq = new FuncoesGenericas().SomenteTexto(txtTitulo.Text).Replace("  ", " ").Replace(" ", "-") + ".html";
                string caminho = "D://SITES//PORTAL//ARQUIVOS//NOTICIAS//" + strNomeArq;
                string pHTML = string.Empty;

                if (lblUrl.Text != "")
                {
                    pHTML = CKEditor1.Text.ToString();
                    pHTML = "<html><body>" + pHTML + "</body></html>";

                    using (FileStream fs = File.Create(caminho, (int)pHTML.Length))
                    {
                        Byte[] info = new UTF8Encoding(true).GetBytes(pHTML.ToString());
                        fs.Write(info, 0, info.Length);
                    }

                    if (lblUrl.Text != caminho)
                    {
                        File.Delete(lblUrl.Text);
                    }
                }
                else
                {
                    if (File.Exists(caminho))
                    {
                        ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                        "swalPadrao('Atenção!', 'Já existe um arquivo com este nome. Altere o nome do título da notícia.', 'warning')", true);
                        return false;
                    }

                    pHTML = CKEditor1.Text.ToString();
                    pHTML = "<html><body>" + pHTML + "</body></html>";

                    using (FileStream fs = File.Create(caminho, (int)pHTML.Length))
                    {
                        Byte[] info = new UTF8Encoding(true).GetBytes(pHTML.ToString());
                        fs.Write(info, 0, info.Length);
                    }
                }
                return true;
            }
            catch (Exception ex)
            {
                ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                "swalPadrao('Erro!', 'Erro:" + ex.Message + "', 'error')", true);
                return false;
            }
        }
        private void CarregaCombos()
        {
            DataTable dt = new TemaDAL().ComboTema();
            ddlTema.DataSource = dt;
            ddlTema.DataBind();
            ddlTema.Items.Insert(0, new ListItem("Selecione", ""));
        }
        private void LimparCampos()
        {
            txtTitulo.Text = string.Empty;
            ddlTema.SelectedIndex = -1;
            txtTags.Text = string.Empty;
            ddlDisponivel.SelectedIndex = -1;
            lblUsrInclusao.Text = string.Empty;
            lblDtaInclusao.Text = string.Empty;
            lblUrl.Text = string.Empty;
            CKEditor1.Text = string.Empty;
            txtDataNoticia.Text = string.Empty;
        }
        protected void btnCarregar_Click(object sender, EventArgs e)
        {
            if (!FileUpload.HasFile)
            {
                ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                    "swalPadrao('Atenção!', 'Selecione um arquivo de imagem para carregar.', 'warning')", true);
                return;
            }

            try
            {
                string strNomeArq = new FuncoesGenericas().SomenteTexto(txtTitulo.Text).Replace(" ", "-") + ".jpg";
                string savePath = @"D://Sites/PORTAL/ARQUIVOS/NOTICIAS/IMAGENS/" + strNomeArq;

                FileUpload.SaveAs(savePath);

                // --- MUDANÇA PRINCIPAL AQUI ---
                // Guarda o caminho relativo (URL) no campo oculto para ser salvo depois
                string urlImagem = @"D://Sites/PORTAL/ARQUIVOS/NOTICIAS/IMAGENS/" + strNomeArq;
                hfNomeArquivoImagem.Value = strNomeArq;

                // Atualiza a visualização
                // Adicionamos "?v=" + DateTime.Now.Ticks para forçar o navegador a recarregar a imagem
                imgPreview.ImageUrl = URL_BASE_IMAGENS + strNomeArq + "?v=" + DateTime.Now.Ticks;
                imgPreview.Visible = true;

                ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                    "swalPadrao('Sucesso!', 'Arquivo carregado. A imagem será salva junto com a notícia.', 'success')", true);
            }
            catch (Exception ex)
            {
                ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                    "swalPadrao('Erro!', 'Ocorreu um erro ao carregar o arquivo: " + ex.Message.Replace("'", "") + "', 'error')", true);
            }
        }
    }
}