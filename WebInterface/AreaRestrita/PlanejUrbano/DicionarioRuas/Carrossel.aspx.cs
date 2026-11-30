using PortalSiga.Model.AreaRestrita.PlanejUrbano;
using PortalSiga.OracleDAL.AreaRestrita.PlanejUrbano;
using PortalSiga.WebControls;
using System;
using System.Data;
using System.IO;
using System.Text;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace WebInterface.AreaRestrita.PlanejUrbano.DicionarioRuas
{
    public partial class Carrossel : PageBase
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            // Define qual permissão é necessária para acessar essa página
            PermissaoNecessaria = "PlanejamentoUrbanoDicionario";
            //Botão Voltar
            BotaoVoltar.Click += BotaoVoltar_Click;

            if (!IsPostBack)
            {
                LimparCampos();
                CarregarGrid();
                VerificarChecked();
                divListar.Visible = true;
                divEditar.Visible = false;
                divCarrossel.Visible = false;
            }
        }
        protected void BotaoVoltar_Click(object sender, EventArgs e)
        {
            LimparCampos();

            if (divCarrossel.Visible && divListar.Visible)
            {
                VerificarChecked();
                divCarrossel.Visible = false;
                bntCarrossel.Visible = true;
            }
            else if (divEditar.Visible)
            {
                divEditar.Visible = false;
                divListar.Visible = true;
                divCarrossel.Visible = false;
                bntCarrossel.Visible = true;
            }
            else if (divListar.Visible)
            {
                Response.Redirect("~/AreaRestrita/PlanejUrbano/MenuDicionario.aspx");
            }
        }
        private void LimparCampos()
        {
            txtNomImg.Text = string.Empty;
            txtIdImg.Text = string.Empty;
            txtUrlImg.Text = string.Empty;
            ddlDisponivel.SelectedIndex = -1;
            FileUploadImg.Enabled = true;
            ddlDisponivel.Enabled = true;
            btnIncluir.Enabled = true;
        }
        protected void btnAdicionar_Click(object sender, EventArgs e)
        {
            divListar.Visible = false;
            divEditar.Visible = true;
            divCarrossel.Visible = false;
        }
        protected void bntCarrossel_Click(object sender, EventArgs e)
        {
            VerificarChecked();
            if (bntCarrossel.Text == "Atualizar grid")
            {
                VerificarChecked();
            }
            else
            {
                StringBuilder carrosselHTML = new StringBuilder();
                DataTable dt = new DicSiteImgDAL().Listar();

                foreach (DataRow row in dt.Rows)
                {
                    if (row["IND_DISPONIVEL"].ToString() == "SIM")
                    {
                        DicSiteImgInfo info = new DicSiteImgInfo();
                        info = new DicSiteImgDAL().Selecionar(row["ID"].ToString());

                        // Concatenar a estrutura HTML para cada imagem do carrossel
                        carrosselHTML.Append("<div class='mySlides fade'>");
                        carrosselHTML.Append("<img src='https://siga.santoandre.sp.gov.br/DICIONARIO/CARROSSEL/" + info.DscURL + "' style='width: 100%' alt='' />");
                        carrosselHTML.Append("</div>");
                    }
                }
                // Atualizar o HTML do carrossel
                lblCarrossel.Text = carrosselHTML.ToString();

                // Exibir o carrossel
                divCarrossel.Visible = true;
                bntCarrossel.Visible = false;
            }
        }
        private void CarregarGrid()
        {
            DataTable dt = new DicSiteImgDAL().Listar();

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
        private void VerificarChecked()
        {
            int intContar = 0;
            DataTable dt = new DicSiteImgDAL().Listar();

            foreach (DataRow row in dt.Rows)
            {
                if (row["IND_DISPONIVEL"].ToString() == "SIM")
                {
                    intContar++;
                }
            }

            if (intContar > 3)
            {
                bntCarrossel.Text = "Atualizar grid";
                // Exibe um aviso se mais de três CheckBoxes estiverem marcados
                // e interrompe a execução
                ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                    "swalPadrao('Atenção!', 'Selecione somente três imagens por vez.', 'warning')", true);
                return;
            }
            else
            {
                //habilita botao ver carrosel
                bntCarrossel.Text = "Ver Carrosel";
            }
            // Atualiza os dados depois de terminar a iteração
            // AtualizarDados();
        }
        protected void btnIncluir_Click(object sender, EventArgs e)
        {
            DicSiteImgInfo info = new DicSiteImgInfo();
            info.DscURL = txtUrlImg.Text;
            info.NomImg = txtNomImg.Text;
            info.IndDisponivel = ddlDisponivel.SelectedItem.Text;
            new DicSiteImgDAL().Incluir(info);
            ClientScript.RegisterClientScriptBlock(GetType(), "alert",
            "swalPadrao('Sucesso!', 'Inclusão efetuada com sucesso', 'success')", true);
            divListar.Visible = true;
            divEditar.Visible = false;
            divCarrossel.Visible = false;
            btnIncluir.Visible = true;
            LimparCampos();
            CarregarGrid();
            VerificarChecked();
        }
        private bool Valida()
        {
            if (txtNomImg.Text == "")
            {
                ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                "swalPadrao('Atenção!', 'O nome da imagem precisa ser inserido.', 'warning')", true);
                return false;
            }
            if (ddlDisponivel.SelectedIndex == 0)
            {
                ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                "swalPadrao('Atenção!', 'Disponibilidade deve ser informada.', 'warning')", true);
                    return false;
            }
            return true;
        }
        protected void btnGravar_Click(object sender, EventArgs e)
        {
            divListar.Visible = true;
            divEditar.Visible = false;
            divCarrossel.Visible = false;
            btnIncluir.Visible = true;
            bntCarrossel.Visible = true;
            LimparCampos();
            CarregarGrid();
            VerificarChecked();
        }
        protected void btnCarregar_Click(object sender, EventArgs e)
        {
            string strNomeArq = string.Empty;
            try
            {
                if (FileUploadImg.PostedFile != null)
                {
                    strNomeArq = FileUploadImg.FileName;

                    // Caminho para salvar o arquivo
                    //TESTE
                    //string savePath = "S://PORTAL//DICIONARIO//CARROSSEL//" + strNomeArq;
                    //PRODUÇÃO
                    string savePath = "D://Sites//PORTAL//DICIONARIO//CARROSSEL//" + strNomeArq;
                    System.Drawing.Image image = System.Drawing.Image.FromStream(FileUploadImg.PostedFile.InputStream);
                    int largura = image.Width;
                    int altura = image.Height;

                    // Verifica se as dimensões excedem o limite
                    if (largura > 2048 || altura > 843)
                    {
                        // Mostra um swal informando que a imagem é muito grande
                        string script = "swalPadrao('Tamanho inválido!', 'A imagem deve ter no máximo 2048x843.', 'error')";
                        ClientScript.RegisterStartupScript(this.GetType(), "Popup", script, true);
                    }
                    else if (!File.Exists(savePath))
                    {
                        FileUploadImg.SaveAs(savePath);

                        // Exibe o caminho na TextBox
                        txtUrlImg.Text = strNomeArq;// savePath;

                        // Recupera os dados existentes da DataTable
                        DataTable dt = new DicSiteImgDAL().Listar();

                        // Verifica se a DataTable possui dados
                        if (dt.Rows.Count > 0)
                        {
                            // Verifica se a coluna "URLImg" já existe na DataTable
                            if (!dt.Columns.Contains("URLImg"))
                            {
                                // Adiciona a coluna "URLImg" se não existir
                                dt.Columns.Add("URLImg", typeof(string));
                            }

                            // Itera por cada linha na DataTable para adicionar a URL do arquivo
                            foreach (DataRow row in dt.Rows)
                            {
                                string nomeArquivo = txtNomImg.Text; // Obtém o nome do arquivo da coluna existente "NOME"
                                string urlImg = nomeArquivo; // Cria a URL do arquivo
                                //string urlImg = "D://Sites//PORTAL//ARQUIVOS//DICIONARIO//CARROSSEL//" + nomeArquivo;

                                // Define a URL do arquivo na coluna "URLImg"
                                row["URLImg"] = urlImg;
                            }

                            // Define a fonte de dados e exibe na gdvGrid
                            rptTabelaDados1.DataSource = dt;
                            rptTabelaDados1.DataBind();
                        }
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
        }
        protected void btnVoltarEdit_Click(object sender, EventArgs e)
        {
            VerificarChecked();
            divCarrossel.Visible = false;
            bntCarrossel.Visible = true;
        }

        protected void chkRowDispSite_CheckedChanged(object sender, EventArgs e)
        {
            DicSiteImgInfo Info = new DicSiteImgInfo();

            CheckBox chk = (CheckBox)sender;

            string id = chk.Attributes["data-id"];

            int isChecked = Convert.ToInt32(chk.Checked);

            string novoValor = isChecked == 1 ? "SIM" : "NAO";
            string tpoOperacao = novoValor == "SIM" ? "adicionado ao" : "retirado do";

            Info.Id = Convert.ToInt32(id);
            Info.IndDisponivel = novoValor;

            new DicSiteImgDAL().Alterar(Info);
            
            ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                $"swalPadrao('Sucesso!', 'Arquivo {tpoOperacao} carrossel.', 'success')", true);

            CarregarGrid();

            VerificarChecked();
            divCarrossel.Visible = false;
            bntCarrossel.Visible = true;
            ScriptManager.RegisterStartupScript(this, GetType(), "esconderLoading", "esconderLoading();", true);
        }
    }
}