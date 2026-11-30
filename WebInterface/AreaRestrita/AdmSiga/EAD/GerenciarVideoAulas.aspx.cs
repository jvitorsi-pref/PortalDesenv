using PortalSiga.Model.AreaRestrita.AdmSiga.EAD;
using PortalSiga.OracleDAL.AreaRestrita.AdmSiga.EAD;
using PortalSiga.WebControls;
using System;
using System.Data;
using System.IO;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace WebInterface.AreaRestrita.AdmSiga.EAD
{
    public partial class GerenciarVideoAulas : PageBase
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            // Define qual permissão é necessária para acessar essa página
            PermissaoNecessaria = "AdminSiga";
            //Botão Voltar
            BotaoVoltar.Click += BotaoVoltar_Click;

            if (!IsPostBack)
            {
                CarregarGrid();
                divListar.Visible = true;
                divEditar.Visible = false;
                lblTitulo.Text = "Gerenciar videoaulas";
                ScriptManager.RegisterStartupScript(this, GetType(), "esconderLoading", "esconderLoading();", true);
            }
        }
        protected void BotaoVoltar_Click(object sender, EventArgs e)
        {
            if (divListar.Visible)
            {
                Response.Redirect("~/AreaRestrita/admSiga/MenuAdminCursos.aspx");
            }
            else if (divEditar.Visible)
            {
                if (txtNomeVideo.Text == string.Empty &&
                   txtDescricao.Text == string.Empty)
                {
                    if (txtID.Text != string.Empty)
                        new VideoAulasDAL().Deletar(txtID.Text);
                }
                LimparCampos();
                lblTitulo.Text = "Gerenciar videoaula";
                divListar.Visible = true;
                divEditar.Visible = false;
            }
        }
        protected void btnCarregar_Click(object sender, EventArgs e)
        {
            string strNomeArq = string.Empty;
            try
            {
                if (FileUploadVideo.HasFile) // Verifica se o arquivo foi enviado
                {
                    // Remove acentos, espaços e caracteres inválidos do nome do arquivo
                    string nomeArquivo = new FuncoesGenericas().SomenteTexto(txtNomeVideo.Text).Replace(" ", "_");

                    // Obtém a extensão do arquivo
                    string extensao = Path.GetExtension(FileUploadVideo.FileName).ToLower();

                    // Monta o nome final do arquivo tratado
                    strNomeArq = nomeArquivo + extensao;

                    // Caminho para salvar o arquivo
                    string savePath = "D://Sites//PORTAL//ARQUIVOS//VIDEO_AULAS//";
                    string fullPath = Path.Combine(savePath, strNomeArq);

                    // Cria o diretório caso não exista
                    if (!Directory.Exists(savePath))
                    {
                        Directory.CreateDirectory(savePath);
                    }

                    // Verifica se um arquivo com o mesmo nome já existe
                    if (File.Exists(fullPath))
                    {
                        // Remove o arquivo existente antes de salvar o novo
                        File.Delete(fullPath);
                    }

                    // Salva o novo arquivo
                    FileUploadVideo.SaveAs(fullPath);
                    hdnArquivo.Value = strNomeArq;
                    // Exibe o caminho na Label
                    lblLinkArq.Text = "Vídeo carregado com sucesso: " + strNomeArq;
                }
                else
                {
                    ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                        "swalPadrao('Erro!', 'Nenhum arquivo foi selecionado', 'error')", true);
                }
            }
            catch (UnauthorizedAccessException ex)
            {
                WebUtil.Alert("Erro de permissão: " + ex.Message, Page);
            }
            catch (Exception ex)
            {
                WebUtil.Alert("Erro ao salvar o arquivo: " + ex.Message, Page);
            }
        }
        protected void btnAcao_Click(object sender, EventArgs e)
        {
            VideoaulasInfo Info = new VideoaulasInfo();
            Info.Id = txtID.Text;
            Info.DscNome = txtNomeVideo.Text;
            Info.DscDescricao = txtDescricao.Text;
            Info.DscArqVideo = hdnArquivo.Value;
            Info.IndTipo = ddlIndTipo.SelectedValue;

            switch (txtTipo.Text)
            {
                case "Adicionar":
                    if (Valida())
                    {
                        new VideoAulasDAL().Incluir(Info);
                        ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                        "swalPadrao('Sucesso!', 'Inclusão efetuada com sucesso', 'success')", true);
                        LimparCampos();
                        divListar.Visible = true;
                        divEditar.Visible = false;
                        btnAcao.Visible = true;
                        CarregarGrid();
                        ScriptManager.RegisterStartupScript(this, GetType(), "esconderLoading", "esconderLoading();", true);
                    }
                    break;
                case "editar":
                    if (Valida())
                    {
                        new VideoAulasDAL().Alterar(Info);
                        ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                        "swalPadrao('Sucesso!', 'Atualização efetuada com sucesso', 'success')", true);
                        LimparCampos();
                        divListar.Visible = true;
                        divEditar.Visible = false;
                        btnAcao.Visible = true;
                        CarregarGrid();
                        ScriptManager.RegisterStartupScript(this, GetType(), "esconderLoading", "esconderLoading();", true);
                    }
                    break;
            }
            lblTitulo.Text = "Gerenciar videoaulas";
        }
        protected void btnAdicionar_Click(object sender, EventArgs e)
        {
            LimparCampos();
            txtTipo.Text = "Adicionar";
            divListar.Visible = false;
            divEditar.Visible = true;
            btnAcao.Text = "Adicionar";
            lblTitulo.Text = "Adicionar Videoaula";
            FileUploadVideo.Enabled = true;
            btnCarregar.Visible = true;
        }
        public void descerpag(int n)
        {
            ScriptManager.RegisterStartupScript(this, GetType(), "scrollDown", $"window.scrollBy(0,{n});", true);
        }
        private void LimparCampos()
        {
            txtID.Text = string.Empty;
            txtNomeVideo.Text = string.Empty;
            txtDescricao.Text = string.Empty;
            lblLinkArq.Text = string.Empty;
            hdnArquivo.Value = string.Empty;
            ddlIndTipo.SelectedValue = "";

            txtID.Enabled = true;
            txtNomeVideo.Enabled = true;
            txtDescricao.Enabled = true;
            FileUploadVideo.Enabled = true;
            btnCarregar.Visible = true;
            ddlIndTipo.Enabled = true;
            btnAcao.Style.Add("display", "true");
            btnAcao.Visible = true;
            btnConfirmar.Visible = false;
        }
        private void CarregarGrid()
        {
            DataTable dt = new VideoAulasDAL().Listar();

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
            if (!validador.ValidaTXT(this, txtNomeVideo, "O nome da videoaula deve ser informada.")) return false;
            if (!validador.ValidaTXT(this, txtDescricao, "A descrição da videoaula deve ser informada.")) return false;
            if (!validador.ValidaDDL(this, ddlIndTipo, "O tipo de videoaula deve ser informado.")) return false;
            
            if (hdnArquivo.Value == "")
            {
                ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                "swalPadrao('Atenção!', 'Arquivo da videoaula precisa ser informado.', 'warning')", true);
                return false;
            }

            return true;
        }

        protected void btnTabelaDados1_Click(object sender, EventArgs e)
        {
            LimparCampos();
            txtTipo.Text = hfAcao1.Value;
            txtID.Text = hfIdRegistro1.Value;

            divListar.Visible = false;
            divEditar.Visible = true;

            VideoaulasInfo Info = new VideoAulasDAL().Selecionar(txtID.Text);
            txtNomeVideo.Text = Info.DscNome;
            txtDescricao.Text = Info.DscDescricao;
            ddlIndTipo.SelectedValue = Info.IndTipo;
            lblLinkArq.Text = "Essa videoaula já possui um vídeo adicionado: " + Info.DscArqVideo;
            hdnArquivo.Value = Info.DscArqVideo;

            switch (txtTipo.Text)
            {
                case "editar":
                    lblTitulo.Text = "Atualizar";
                    btnAcao.Text = "Atualizar";
                    FileUploadVideo.Enabled = false;
                    btnCarregar.Visible = false;
                    ScriptManager.RegisterStartupScript(this, GetType(), "esconderLoading", "esconderLoading();", true);
                    break;

                case "excluir":
                    ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                       "swalPadrao('Atenção!', 'Verifique os Dados Antes de Prosseguir', 'warning')", true);
                    btnAcao.Text = "Deletar";
                    lblTitulo.Text = "Deletar";
                    txtNomeVideo.Enabled = false;
                    txtDescricao.Enabled = false;
                    ddlIndTipo.Enabled = false;
                    btnCarregar.Visible = false;
                    FileUploadVideo.Enabled = false;
                    btnAcao.Visible = true;
                    btnAcao.Style.Add("display", "none");
                    btnConfirmar.Visible = true;
                    break;
            }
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
        private void Deletar()
        {
            ClientScript.RegisterClientScriptBlock(GetType(), "alert",
            "swalPadrao('Sucesso!', 'Exclusão Efetuada com sucesso', 'success')", true);
            new VideoAulasDAL().Deletar(txtID.Text);
            lblTitulo.Text = "Gerenciar videoaulas";
            divListar.Visible = true;
            divEditar.Visible = false;
            CarregarGrid();
            ScriptManager.RegisterStartupScript(this, GetType(), "esconderLoading", "esconderLoading();", true);
        }
        private void NaoDeletou()
        {
            ClientScript.RegisterClientScriptBlock(GetType(), "alert",
            "swalPadrao('Cancelado', 'Seu item está seguro :)', 'info');", true);
            lblTitulo.Text = "Gerenciar Fundo Social";
            divListar.Visible = true;
            divEditar.Visible = false;
            CarregarGrid();
            ScriptManager.RegisterStartupScript(this, GetType(), "esconderLoading", "esconderLoading();", true);
        }
    }
}