using PortalSiga.Model.AreaRestrita.PlanejUrbano;
using PortalSiga.OracleDAL.AreaRestrita.PlanejUrbano;
using PortalSiga.OracleDAL.AreaRestrita.Consultas;
using System;
using System.Collections.Generic;
using System.Data;
using System.Web.UI;
using System.IO;
using PortalSiga.WebControls;
using System.Web.UI.WebControls;
using System.Text;
using iTextSharp.text.pdf;
using iTextSharp.text;
using System.Web;

namespace WebInterface.AreaRestrita.PlanejUrbano.DicionarioRuas
{
    public partial class DadosLogradouro : PageBase
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            // Define qual permissão é necessária para acessar essa página
            PermissaoNecessaria = "PlanejamentoUrbanoDicionario";
            //Botão Voltar
            BotaoVoltar.Click += BotaoVoltar_Click;
            btnTabelaDados1.Attributes["data-clientid"] = btnTabelaDados1.ClientID;

            if (!IsPostBack)
            {
                CarregarGrid();
                divEditar.Visible = false;
                divAdicionarImagens.Visible = false;
                divCarrossel.Visible = false;
                lblTitulo.Text = "Gerenciar Logradouros";
            }
        }
        protected void BotaoVoltar_Click(object sender, EventArgs e)
        {
            if (divListar.Visible)
            {
                Response.Redirect("~/AreaRestrita/PlanejUrbano/MenuDicionario.aspx");
            }
            else if (divEditar.Visible)
            {
                if (divCarrossel.Visible)
                {
                    VerificarChecked();
                    divCarrossel.Visible = false;
                    btnCarrossel.Visible = true;
                }
                else
                {
                    LimparCampos();
                    divEditar.Visible = false;
                    lblTitulo.Text = "Gerenciar";
                    divListar.Visible = true;
                    divAdicionarImagens.Visible = false;
                    divCarrossel.Visible = false;
                }
            }
            else if (divAdicionarImagens.Visible)
            {
                CarregarGridImgs(txtCodLogImg.Text);
                divEditar.Visible = true;
                lblTitulo.Text = "Atualizar";
                txtNomLog.Enabled = false;
                divListar.Visible = false;
                divAdicionarImagens.Visible = false;
                divCarrossel.Visible = false;
            }
        }
        private void CarregarGrid()
        {
            DataTable dt = new DicionarioDAL().Listar();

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

            DataTable dt2 = new DicionarioDAL().Metrica();
            lblTotalComTexto.Text = "Logradouros COM texto: " + dt2.Rows[0]["NUM_LOGS_COM_TEXTO"].ToString();
            lblTotalSemTexto.Text = "Logradouros SEM texto: " + dt2.Rows[0]["NUM_LOGS_SEM_TEXTO"].ToString();
        }
        private void CarregarGridImgs(string pCodigo)
        {
            DataTable dt = new DicionarioImgDAL().SelecionarLogradouro(pCodigo);

            rptTabelaDados2.DataSource = null;
            rptTabelaDados2.DataBind();

            if (dt.Rows.Count > 0)
            {
                rptTabelaDados2.DataSource = dt;
                rptTabelaDados2.DataBind();
                btnCarrossel.Visible = true;
            }
        }
        protected void btnTabelaDados1_Click(object sender, EventArgs e)
        {
            LimparCampos();
            string acao = hfAcao1.Value;
            txtTipo.Text = (acao == "") ? txtTipo.Text : acao;
            string id = hfIdRegistro1.Value;
            txtCodLog.Text = id;

            divListar.Visible = false;
            divEditar.Visible = true;
            DicionarioInfo Info = new DicionarioInfo();
            if (txtTipo.Text == "editar")
            {
                btnAcao.Text = "Atualizar Textos";
                btnAcao.Width = 150;
                lblTitulo.Text = "Atualizar";
                txtCodLogImg.Text = txtCodLog.Text;
                Info = new DicionarioDAL().Selecionar(txtCodLog.Text);
                CarregarGridImgs(txtCodLog.Text);
                txtNomLog.Text = Info.NomeLogradCompleto;
                txtHistoria.Text = Info.DscHistoria;
                txtFonte.Text = Info.DscFonte;
                txtTags.Text = Info.DscTags;
                txtNomLog.Enabled = false;
            }
        }
        protected void btnAcao_Click(object sender, EventArgs e)
        {
            DicionarioInfo Info = new DicionarioInfo();
            DicionarioImgInfo infos = new DicionarioImgInfo();
            switch (txtTipo.Text)
            {
                case "adicionar":
                    if (Valida())
                    {
                        Info.CodLogradouro = Convert.ToInt32(txtCodLog.Text);
                        Info.NomeLogradCompleto = txtNomLog.Text;
                        Info.DscHistoria = txtHistoria.Text;
                        Info.DscFonte = txtFonte.Text;
                        Info.DscTags = txtTags.Text;
                        new DicionarioDAL().Incluir(Info);
                        ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                        "swalPadrao('Sucesso!', 'Inclusão efetuada com sucesso', 'success')", true);
                        lblTitulo.Text = "Gerenciar Logradouros";
                        divListar.Visible = true;
                        divEditar.Visible = false;
                        txtNomLog.Enabled = true;
                        btnAcao.Visible = true;
                        CarregarGrid();
                        LimparCampos();
                    }
                    break;
                case "editar":
                    if (Valida())
                    {
                        Info.CodLogradouro = Convert.ToInt32(txtCodLog.Text);
                        Info.NomeLogradCompleto = txtNomLog.Text;
                        Info.DscHistoria = txtHistoria.Text;
                        Info.DscFonte = txtFonte.Text;
                        Info.DscTags = txtTags.Text;
                        new DicionarioDAL().Alterar(Info);
                        ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                        "swalPadrao('Sucesso!', 'Alteração efetuada com sucesso', 'success')", true);
                        lblTitulo.Text = "Atualizar Dados do Logradouro";
                        btnAcao.Visible = true;
                        txtNomLog.Enabled = true;
                        CarregarGrid();
                    }
                    break;
                case "adicionarImg":
                    if (Valida())
                    {
                        infos.CodLogradouro = txtCodLogImg.Text;
                        infos.DscURL = txtUrlImg.Text;
                        infos.IndDisponivel = ddlDisponivel.SelectedItem.Text;
                        infos.NomImagem = txtNomImg.Text;
                        infos.DscImagem = txtDscImg.Text;
                        new DicionarioImgDAL().Incluir(infos);
                        ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                        "swalPadrao('Sucesso!', 'Inclusão de Imagem efetuada com sucesso', 'success')", true);
                        lblTitulo.Text = "Gerenciar Logradouros";
                        divEditar.Visible = true;
                        divAdicionarImagens.Visible = false;
                        txtNomLog.Enabled = true;
                        btnAcao.Visible = true;
                        CarregarGridImgs(txtCodLogImg.Text);
                    }
                    break;
                case "editarImg":
                    if (ValidaImg())
                    {
                        infos.CodLogradouro = txtCodLogImg.Text;
                        infos.DscURL = txtUrlImg.Text;
                        infos.IndDisponivel = ddlDisponivel.SelectedItem.Text;
                        infos.NomImagem = txtNomImg.Text;
                        infos.DscImagem = txtDscImg.Text;
                        btnExcluir.Visible = false;
                        btnConfirmar.Visible = false;
                        new DicionarioImgDAL().Incluir(infos);
                        ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                        "swalPadrao('Sucesso!', 'Alteração de Imagem efetuada com sucesso', 'success')", true);
                        lblTitulo.Text = "Gerenciar Logradouros";
                        divEditar.Visible = true;
                        divAdicionarImagens.Visible = false;
                        txtNomLog.Enabled = true;
                        btnAcao.Visible = true;
                        CarregarGridImgs(txtCodLogImg.Text);
                    }
                    break;
                case "excluirImg":
                    if (ValidaImg())
                    {
                        ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                           "swalPadrao('Atenção!', 'Apos clicar em Excluir não é possivel recuperar as imagens', 'warning')", true);
                        divAdicionarImagens.Visible = true;
                        btnAcaoImg.Visible = false;
                        txtNomImg.Enabled = false;
                        txtCodLogImg.Enabled = false;
                        FileUploadImg.Enabled = false;
                        txtUrlImg.Enabled = false;
                        txtNomLog.Enabled = false;
                        ddlDisponivel.Enabled = false;
                        txtDscImg.Enabled = false;
                        btnAcao.Visible = false;
                        btnExcluir.Visible = true;
                        btnConfirmar.Visible = true;
                    }
                    break;
            }
        }
        private void LimparCampos()
        {
            txtNomLog.Text = string.Empty;
            txtID.Text = string.Empty;
            txtHistoria.Text = string.Empty;
            txtFonte.Text = string.Empty;
            txtTags.Text = string.Empty;
            txtNomLog.Enabled = true;
            txtHistoria.Enabled = true;
            txtFonte.Enabled = true;
            txtTags.Enabled = true;
            btnAcao.Enabled = true;
        }
        private bool Valida()
        {
            Validacao validador = new Validacao();
            if (!validador.ValidaTXT(this, txtHistoria, "A história deve ser informada")) return false;
            if (!validador.ValidaTXT(this, txtFonte, "A fonte deve ser informada")) return false;
            return true;
        }
        private bool ValidaImg()
        {
            Validacao validador = new Validacao();
            if (!validador.ValidaTXT(this, txtNomImg, "O nome da imagem deve ser informado")) return false;
            if (!validador.ValidaDDL(this, ddlDisponivel, "O disponibilidade deve ser selecionado")) return false;
            return true;
        }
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
                int posicaoCaractere = nome_log.IndexOf("- ");
                nome_log = nome_log.Substring(posicaoCaractere + 1);
                txtCodLog.Text = nome_log.Trim();
            }
            txtNomLog.Enabled = false;
        }
        public void descerpag(int n)
        {
            ScriptManager.RegisterStartupScript(this, GetType(), "scrollDown", $"window.scrollBy(0,{n});", true);
        }

        protected void btnCarrossel_Click(object sender, EventArgs e)
        {
            VerificarChecked();
            if (btnCarrossel.Text == "Atualizar grid")
            {
                VerificarChecked();
            }
            else
            {
                StringBuilder carrosselHTML = new StringBuilder();
                carrosselHTML.Append("<div class='ImgCarrossel'>");
                DataTable dt = new DicionarioImgDAL().SelecionarLogradouro(txtCodLog.Text);

                foreach (DataRow row in dt.Rows)
                {
                    if (row["IND_DISPONIVEL"].ToString() == "SIM")
                    {
                        DicionarioImgInfo info = new DicionarioImgInfo();
                        info = new DicionarioImgDAL().SelecionarLogradouroImagem(row["ID"].ToString());

                        // Concatenar a estrutura HTML para cada imagem do carrossel

                        carrosselHTML.Append("<img src='https://siga.santoandre.sp.gov.br/DICIONARIO/IMAGENS/" + info.DscURL + "' class='image-item' style='width: 100%' alt='Imagem' onclick='ampliarImagem(this)' />");

                    }
                }
                // Atualizar o HTML do carrossel
                carrosselHTML.Append("</div>");
                lblCarrossel.Text = carrosselHTML.ToString();

                // Exibir o carrossel
                divCarrossel.Visible = true;
                btnCarrossel.Visible = false;
            }
        }
        protected void btnAddImg_Click(object sender, EventArgs e)
        {
            txtTipo.Text = "adicionarImg";
            divEditar.Visible = false;
            btnAcaoImg.Text = "Adicionar";
            lblTitulo.Text = "Adicionar Nova Imagem";
            divAdicionarImagens.Visible = true;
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
                    //string savePath = "S://PORTAL//DICIONARIO//IMAGENS//" + strNomeArq;
                    //PRODUÇÃO
                    string savePath = "D://Sites//PORTAL//ARQUIVOS//DICIONARIO//IMAGENS//" + strNomeArq;

                    //System.Drawing.Image image = System.Drawing.Image.FromStream(FileUploadImg.PostedFile.InputStream);
                    //int largura = image.Width;
                    //int altura = image.Height;

                    //// Verifica se as dimensões excedem o limite
                    //if (largura > 600 || altura > 250)
                    //{
                    //    // Mostra um swal informando que a imagem é muito grande
                    //    string script = "swalPadrao('Tamanho inválido!', 'A imagem deve ter no máximo 600x250.', 'error')";
                    //    ClientScript.RegisterStartupScript(this.GetType(), "Popup", script, true);
                    //}
                    if (!File.Exists(savePath))
                    {
                        FileUploadImg.SaveAs(savePath);

                        // Exibe o caminho na TextBox
                        txtUrlImg.Text = strNomeArq;// savePath;

                        // Recupera os dados existentes da DataTable
                        DataTable dt = new DicionarioImgDAL().SelecionarLogradouro(txtCodLogImg.Text);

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
                                // Define a URL do arquivo na coluna "URLImg"
                                row["URLImg"] = urlImg;
                            }
                            // Define a fonte de dados e exibe na gdvGrid
                            rptTabelaDados2.DataSource = dt;
                            rptTabelaDados2.DataBind();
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
        private void VerificarChecked()
        {
            //int intContar = 0;
            //foreach (DataGridItem row in gdvImgs.Items)
            //{
            //    if (((CheckBox)row.FindControl("chkRowDispSite")).Checked)
            //    {
            //        intContar++;
            //    }
            //}

            //if (intContar > 3)
            //{
            //    btnCarrossel.Text = "Atualizar grid";
            //    // Exibe um aviso se mais de três CheckBoxes estiverem marcados
            //    // e interrompe a execução
            //    ClientScript.RegisterClientScriptBlock(GetType(), "alert",
            //        "swalPadrao('Atenção!', 'Selecione somente três imagens.', 'warning')", true);
            //    return;
            //}
            //else
            //{
            //habilita botao ver carrosel
            btnCarrossel.Text = "Ver Carrosel";
            //}

            // Atualiza os dados depois de terminar a iteração
            // AtualizarDados();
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
            new DicionarioImgDAL().Deletar(txtIdImg.Text);
            btnAcaoImg.Text = "Excluir";
            lblTitulo.Text = "Atualizar Dados do Logradouro";
            divEditar.Visible = true;
            divAdicionarImagens.Visible = false;
            txtNomLog.Enabled = false;
            btnAcao.Visible = true;
            CarregarGridImgs(txtCodLogImg.Text);
        }
        private void NaoDeletou()
        {
            ClientScript.RegisterClientScriptBlock(GetType(), "alert",
            "swalPadrao('Cancelado', 'Seu item está seguro :)', 'info');", true);
            lblTitulo.Text = "Gerenciar Logradouros";
            divEditar.Visible = true;
            divAdicionarImagens.Visible = false;
            txtNomLog.Enabled = false;
            btnAcao.Visible = true;
        }
        protected void btnDownload_Click(object sender, ImageClickEventArgs e)
        {
            string nomeArquivo = Server.MapPath(".") + "\\dicionario.csv";
            DataTable dt = new DicionarioDAL().Listar();
            CarregarDados(dt, nomeArquivo, "1");
            Response.Clear();
            Response.ContentType = "application/octet-stream";
            Response.AddHeader("content-disposition", "attachment;filename=Resultado_Laudos.CSV");
            System.IO.FileStream sourceFile = new System.IO.FileStream(nomeArquivo, System.IO.FileMode.Open);
            long fileSize = sourceFile.Length;
            Response.AddHeader("Content-Length", fileSize.ToString());
            byte[] getContent = new byte[(int)fileSize];
            sourceFile.Read(getContent, 0, Convert.ToInt32(fileSize));
            sourceFile.Close();
            Response.BinaryWrite(getContent);
            Response.Flush();
            Response.Clear();
            Response.Close();
            // Exclui o arquivo gerado
            if (File.Exists(nomeArquivo))
            {
                File.Delete(nomeArquivo);
            }
        }
        protected void CarregarDados(DataTable dtDados, string pNomeArq, string strTipo)
        {
            FileStream fs = new FileStream(pNomeArq, FileMode.Create);
            StreamWriter sw = new StreamWriter(fs, Encoding.UTF8);
            StringBuilder titulo = new StringBuilder();
            strTipo = "DICIONARIO";
            titulo.Append(strTipo.ToString().Trim() + ";");
            sw.WriteLine(titulo.ToString());

            //Header
            StringBuilder header = new StringBuilder();
            header.Append("COD_LOGRADOURO;");
            header.Append("NOME_LOGRAD_COMPLETO;");
            header.Append("NOME DSC_HISTORIA;");
            header.Append("DSC_FONTE;");
            header.Append("COD DSC_TAGS;");
            header.Append("NOME DSC_BAIRROS;");
            sw.WriteLine(header.ToString());

            // Body
            foreach (DataRow dr in dtDados.Rows)
            {
                StringBuilder body = new StringBuilder();
                body.Append(dr["COD_LOGRADOURO"].ToString().Trim() + ";");
                body.Append(EscapeCsvField(dr["NOME_LOGRAD_COMPLETO"].ToString()) + ";");
                body.Append(EscapeCsvField(dr["DSC_HISTORIA"].ToString()) + ";");
                body.Append(EscapeCsvField(dr["DSC_FONTE"].ToString()) + ";");
                body.Append(EscapeCsvField(dr["DSC_TAGS"].ToString()) + ";");
                body.Append(EscapeCsvField(dr["DSC_BAIRROS"].ToString()) + ";");
                sw.WriteLine(body.ToString());
            }
            sw.Close();
        }
        private string EscapeCsvField(string input)
        {
            if (string.IsNullOrEmpty(input)) return "";

            bool containsSpecialChar = input.Contains(";") || input.Contains("\"") || input.Contains("\r") || input.Contains("\n");

            if (containsSpecialChar)
            {
                // Escapa aspas e envolve o campo com aspas duplas
                input = input.Replace("\"", "\"\"");
                return "\"" + input + "\"";
            }

            return input;
        }


        protected void chkRowDispSite_CheckedChanged(object sender, EventArgs e)
        {
            DicionarioImgInfo Info = new DicionarioImgInfo();

            CheckBox chk = (CheckBox)sender;

            string id = chk.Attributes["data-id"];

            int isChecked = Convert.ToInt32(chk.Checked);

            string novoValor = isChecked == 1 ? "SIM" : "NAO";
            string tpoOperacao = novoValor == "SIM" ? "adicionado ao" : "retirado do";

            Info.Id = id;
            Info.IndDisponivel = novoValor;

            new DicionarioImgDAL().AlterarCarrossel(Info);
            
            descerpag(3000);
            ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                $"swalPadrao('Sucesso!', 'Arquivo {tpoOperacao} carrossel.', 'success')", true);


            divCarrossel.Visible = true;
            btnCarrossel.Visible = false;

            CarregarGridImgs(txtCodLog.Text);
            VerificarChecked();
            ScriptManager.RegisterStartupScript(this, GetType(), "esconderLoading", "esconderLoading();", true);

        }
        protected void btnTabelaDados2_Click(object sender, EventArgs e)
        {
            string acao = hfAcao2.Value;
            txtIdImg.Text = hfIdRegistro2.Value;

            divListar.Visible = false;
            divEditar.Visible = false;
            divAdicionarImagens.Visible = true;
            DicionarioImgInfo Info = new DicionarioImgInfo();

            Info = new DicionarioImgDAL().Selecionar(txtIdImg.Text);
            txtCodLog.Text = Info.CodLogradouro;
            txtCodLogImg.Text = Info.CodLogradouro;
            txtNomImg.Text = Info.NomImagem;
            txtUrlImg.Text = Info.DscURL;
            ddlDisponivel.SelectedItem.Text = Info.IndDisponivel;
            txtDscImg.Text = Info.DscImagem;

            switch (acao)
            {
                case "editar":
                    txtTipo.Text = "AtualizarImg";
                    btnAcaoImg.Text = "Atualizar Imagem";
                    btnAcaoImg.Width = 180;
                    lblTitulo.Text = "Atualizar Dados da Imagem";

                    txtNomImg.Enabled = true;
                    txtUrlImg.Enabled = true;
                    txtCodLog.Enabled = true;
                    ddlDisponivel.Enabled = true;
                    txtDscImg.Enabled = true;

                    btnExcluir.Visible = false;
                    btnConfirmar.Visible = false;
                    break;
                case "excluir":
                    ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                           "swalPadrao('Atenção!', 'Verifique os Dados Antes de Prosseguir', 'warning')", true);
                    txtTipo.Text = "DeletarImg";
                    btnAcaoImg.Visible = false;
                    btnExcluir.Visible = true;
                    btnConfirmar.Visible = true;
                    btnAcaoImg.Width = 150;
                    lblTitulo.Text = "Deletar Dados da Imagem";
                    txtNomImg.Enabled = false;
                    txtUrlImg.Enabled = false;
                    txtCodLog.Enabled = false;
                    ddlDisponivel.Enabled = false;
                    txtDscImg.Enabled = false;
                    break;
            }

        }

        protected void btnFechar_Click(object sender, EventArgs e)
        {
            divListar.Visible = true;
            divEditar.Visible = false;
            divCarrossel.Visible = false;
            btnAcao.Visible = true;
            btnCarrossel.Visible = true;
        }
    }
}   