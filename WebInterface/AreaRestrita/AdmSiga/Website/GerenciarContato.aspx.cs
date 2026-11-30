using PortalSiga.WebControls;
using System;
using System.Data;
using System.IO;
using System.Net.Mail;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Linq;
using PortalSiga.OracleDAL.AreaRestrita.Website;
using System.Web;
using System.Net;
using System.Text;

namespace WebInterface.AreaRestrita.AdmSiga.Website
{
    public partial class GerenciarContato : PageBase
    {
        string savePath = string.Empty;
        string statusRecebimento = string.Empty;
        protected void Page_Load(object sender, EventArgs e)
        {
            // Define qual permissão é necessária para acessar essa página
            PermissaoNecessaria = "AdminSiga";

            //Botão Voltar
            BotaoVoltar.Click += BotaoVoltar_Click;

            if (!IsPostBack)
            {
                divListar.Visible = true;
                divResposta.Visible = false;
                Pesquisar();
            }
        }
        protected void BotaoVoltar_Click(object sender, EventArgs e)
        {
            if (divListar.Visible)
            {
                Response.Redirect("~/AreaRestrita/AdmSiga/MenuWebsiteGerenciar.aspx");
            }
            else
            {
                LimparCampos();
                divListar.Visible = true;
                divResposta.Visible = false;
                Pesquisar();
            }
        }
        protected void btnTabelaDados1_Click(object sender, EventArgs e)
        {
            LimparCampos();
            txtTipo.Text = hfAcao1.Value;
            txtID.Text = hfIdRegistro1.Value;

            DataTable dt = new ContatoDAL().SelecionarMensagem(txtID.Text);
            statusRecebimento = dt.Rows[0]["STATUS_FINAL"].ToString();
            PesquisarRespostas(txtID.Text);
            lblEmailDe.Text = dt.Rows[0]["DSC_EMAIL_REMETENTE"].ToString();
            switch (txtTipo.Text)
            {
                case "editar":
                    carregarEdicao(dt);
                    break;
                case "ver":
                    carregarHistoricoRem();
                    break;
                case "enviar-email":
                    carregarEnvioEmail(dt);
                    break;
            }
        }

        #region Carregar funções
        private void carregarEdicao(DataTable dt)
        {
            btnIncluir.Text = "Incluir";
            divFileUpload.Visible = true;

            if (statusRecebimento == "Recebido")
            {
                new ContatoDAL().AlterarStatus(txtID.Text, 1);
            }

            lblID.Text = txtID.Text;
            lblDe.Text = dt.Rows[0]["NOM_REMETENTE"].ToString();
            lblGrupo.Text = dt.Rows[0]["TIPO_REMETENTE"].ToString();
            lblTelefoneDe.Text = dt.Rows[0]["NUM_TELEFONE"].ToString();
            lblAssunto.Text = dt.Rows[0]["DSC_ASSUNTO_CONTATO"].ToString();
            lblMsgDe.Text = dt.Rows[0]["DSC_MENSAGEM"].ToString();
            lblLinkArquivo.Text = dt.Rows[0]["DSC_LINK_ARQUIVO"].ToString();
            lblDtaDe.Text = dt.Rows[0]["DTA_RECEBIMENTO"].ToString();

            if (dt.Rows[0]["DSC_LINK_ARQUIVO"].ToString() == "Nenhum arquivo foi enviado")
            {
                linkArquivo.Visible = false;
            }
            else
            {
                linkArquivo.Visible = true;
            }

            divListar.Visible = false;
            divResposta.Visible = true;
        }
        private void carregarEnvioEmail(DataTable dt)
        {
            divEmailEnviar.Visible = true;
            divEmailHistorico.Visible = false;
            lblEmail.Text = dt.Rows[0]["DSC_EMAIL_REMETENTE"].ToString();
            lblAssunto.Text = dt.Rows[0]["DSC_ASSUNTO_CONTATO"].ToString();

            if (statusRecebimento == "Respondido")
            {
                btnEnviarEmail.Style["border-color"] = "#a0a0a0";
                btnEnviarEmail.Style["background-color"] = "#a0a0a0";
                btnEnviarEmail.Enabled = false;
            }
            else if (statusRecebimento == "Lido")
            {
                btnEnviarEmail.Style["border-color"] = "#48a638";
                btnEnviarEmail.Style["background-color"] = "#48A638";
                btnEnviarEmail.Enabled = true;
                if (txtResposta.Text == "")
                {
                    ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                    "Swal.fire('Atenção!', 'Nenhuma resposta cadastrada.', 'warning')", true);
                    return;
                }
            }

            if (hdnIdResposta.Value != "")
            {
                //Enviar email
                string strHTML = string.Empty;
                string strMes = string.Empty;
                string strData = string.Empty;
                strMes = WebUtil.MontaMesExtenso(Convert.ToInt16(DateTime.Today.ToString("MM")));
                strData = DateTime.Today.ToString("dd") + " de " + strMes + " de " + DateTime.Today.ToString("yyyy");

                strHTML = "<table class='tabela' id='Table1' cellspacing='1' cellpadding='1' align='center' border='0' width='90%'>";
                strHTML += "<tr><td><img src='https://siga.santoandre.sp.gov.br/Includes/Imagens/imgPSA.png' /></td></tr>";

                strHTML += "<tr><td align='right'><br /><b style='font-size:small;'>Santo André, " + strData + "</b></td></tr>";

                strHTML += "<tr><td align='left'>";

                strHTML += "<br /><br /><b>Assunto: </b>" + dt.Rows[0]["DSC_ASSUNTO_CONTATO"].ToString();
                strHTML += "<br /><b>Mensagem:</b> " + dt.Rows[0]["DSC_MENSAGEM"].ToString();

                strHTML += "<br /><br /><br />Recebemos sua dúvida na data: " + dt.Rows[0]["DTA_RECEBIMENTO"].ToString();
                strHTML += "<br /><br />Prezado(a) " + dt.Rows[0]["NOM_REMETENTE"].ToString();

                //strHTML += "<br /><br /><br /><b>Nossa resposta:</b>";
                strHTML += "<br /><br />" + txtResposta.Text;

                DataTable dtAnexos = new ContatoDAL().ListarAnexos(txtID.Text);
                if (dtAnexos != null)
                {
                    DataView dv = dtAnexos.DefaultView;

                    // Aplica o filtro 
                    dv.RowFilter = "IND_ANEXO = 0";

                    if (dv.Count > 0)
                    {
                        strHTML += "<br /><br /> Existem outros documentos relacionados a este chamado, acesse: https://siga.santoandre.sp.gov.br/FaleConosco.";
                    }
                }

                strHTML += "<br /><br />Atenciosamente,";
                strHTML += "<br /><br /><span style='color:blue'><b>Equipe Siga</b></span>";
                strHTML += "<br />Gerência de Geoinformação";
                strHTML += "<br />Secretaria de Inovação e Tecnologia";
                strHTML += "<br /><b>Prefeitura Municipal de Santo André</b>";

                strHTML += "</td></tr><tr><td align='center'>";
                strHTML += "<br /><br /><b style='font-size:small; color: Red;'>*** Favor não responder esse e-mail. ***</b></td></tr></table>";

                strHTML += "";

                lblDscEmail.Text = strHTML;
            }
            ScriptManager.RegisterStartupScript(this, GetType(), "openModalEmail", "openModalEmail();", true);
        }
        private void carregarHistoricoRem()
        {
            DataTable dtHist = new ContatoDAL().ListarRespostas(lblEmailDe.Text);

            if (dtHist.Rows.Count > 0)
            {
                rptRespostas.DataSource = dtHist;
                rptRespostas.DataBind();

                lblDeHist.Text = dtHist.Rows[0]["NOM_REMETENTE"].ToString();
                lblGrupoHist.Text = dtHist.Rows[0]["TIPO_REMETENTE"].ToString();
                lblEmailHist.Text = dtHist.Rows[0]["DSC_EMAIL_REMETENTE"].ToString();
                lblTelefoneHist.Text = dtHist.Rows[0]["NUM_TELEFONE"].ToString();

                divEmailEnviar.Visible = false;
                divEmailHistorico.Visible = true;
                ScriptManager.RegisterStartupScript(this, GetType(), "openModalEmail", "openModalEmail();", true);
                ScriptManager.RegisterStartupScript(this, GetType(), "esconderLoading", "esconderLoading();", true);
            }
            else
            {
                rptRespostas.DataSource = null;
                rptRespostas.DataBind();
                ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                "Swal.fire('Atenção!', 'Nenhuma resposta enviada anteriormente.', 'warning')", true);
            }
        }
        #endregion

        private void Pesquisar()
        {
            DataTable dt1 = new ContatoDAL().Listar();

            if (dt1.Rows.Count > 0)
            {
                rptTabelaDados1.DataSource = dt1;
                rptTabelaDados1.DataBind();
            }
            else
            {
                rptTabelaDados1.DataSource = null;
                rptTabelaDados1.DataBind();
                ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                "Swal.fire('Atenção!', 'Nenhum registro encontrado.', 'warning')", true);
            }
        }
        private void PesquisarRespostas(string IdContato)
        {
            DataTable dt2 = new ContatoDAL().SelecionarResposta(IdContato);
            //ID_CONTATO_REMETENTE
            if (dt2 != null)
            {
                hdnIdResposta.Value = dt2.Rows[0]["ID"].ToString();
                txtResposta.Text = dt2.Rows[0]["DSC_RESPOSTA"].ToString();
                lblDtaResposta.Text = dt2.Rows[0]["DTA_RESPOSTA"].ToString();
                PesquisarAnexos(txtID.Text, 0);
            }
            else
            {
                lblDtaResposta.Text = "Não ocorreu atualização.";
            }
            PesquisarObservacoes(IdContato);
        }
        protected void Msg1_Click(object sender, ImageClickEventArgs e)
        {
            ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                "Swal.fire('Aviso!', 'Está é a mensagem que o solicitante irá receber.', 'warning')", true);
        }
        private void LimparCampos()
        {
            txtID.Text = string.Empty;

            hdnIdResposta.Value = string.Empty;
            txtResposta.Text = string.Empty;
            lblDtaResposta.Text = string.Empty;
            lblDe.Text = string.Empty;
            lblGrupo.Text = string.Empty;
            lblEmailDe.Text = string.Empty;
            lblTelefoneDe.Text = string.Empty;
            lblDtaDe.Text = string.Empty;
            lblAssunto.Text = string.Empty;
            lblMsgDe.Text = string.Empty;
            lblLinkArquivo.Text = string.Empty;

        }
        public void descerpag(int n)
        {
            ScriptManager.RegisterStartupScript(this, GetType(), "scrollDown", $"window.scrollBy(0,{n});", true);
        }
        protected void btnSalvar_Click(object sender, EventArgs e)
        {
            if (lblDtaResposta.Text == "" || lblDtaResposta.Text == "Não ocorreu atualização.")
            {
                string tpoOperacao = "";

                if (txtResposta.Text != "")
                {
                    txtResposta.Text = txtResposta.Text.ToString();
                    if (hdnIdResposta.Value == "")
                    {
                        hdnIdResposta.Value = new ContatoDAL().InserirResposta(txtID.Text, txtResposta.Text);
                        tpoOperacao = "incluída";
                    }
                    else
                    {
                        new ContatoDAL().AlterarResposta(hdnIdResposta.Value, txtResposta.Text);
                        tpoOperacao = "alterada";
                    }
                    ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                            $"Swal.fire('Sucesso!', 'Resposta {tpoOperacao} com sucesso.', 'success');", true);
                }
                else
                {
                    ScriptManager.RegisterStartupScript(this, GetType(), "esconderLoading", "esconderLoading();", true);
                    ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                        $"Swal.fire('Aviso!', 'Digite a resposta.', 'warning');", true);
                    return;
                }
            }
            else
            {
                ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                        "Swal.fire('Aviso!', 'Essa solicitação já foi respondida, não é possível salvar outra resposta.', 'warning');", true);
            }
        }
        protected void btnEnviarEmail_Click(object sender, EventArgs e)
        {
            try
            {
                string strResults = "";
                MailMessage mensagemEmail = new MailMessage();
                try
                {
                    if (lblDscEmail.Text != string.Empty)
                    {
                        // Configuração do cliente SMTP
                        SmtpClient clienteSmtp = new SmtpClient("webmail.santoandre.sp.gov.br", 587); // Utilize o SMTP e porta do seu provedor
                        clienteSmtp.Credentials = new NetworkCredential("siga@santoandre.sp.gov.br", new Security().DecryptString(System.Configuration.ConfigurationManager.AppSettings["PWDSiga"].ToString()));
                        clienteSmtp.EnableSsl = true;  // Habilitar SSL dependendo do provedor

                        // Configuração da mensagem de e-mail
                        mensagemEmail.From = new MailAddress("siga@santoandre.sp.gov.br", "SIGA");
                        mensagemEmail.To.Add(lblEmail.Text);
                        mensagemEmail.Bcc.Add("geo@santoandre.sp.gov.br");
                        mensagemEmail.Subject = lblAssunto.Text + " - Equipe Siga";
                        mensagemEmail.Body = lblDscEmail.Text;
                        mensagemEmail.IsBodyHtml = true; // Defina como true se o corpo do e-mail for HTML
                        DataTable dtAnexoEnviar = PesquisarAnexos(txtID.Text, 1);
                        if (dtAnexoEnviar != null && dtAnexoEnviar.Rows.Count > 0)
                        {
                            foreach (DataRow linha in dtAnexoEnviar.Rows)
                            {
                                string nomeArquivo = linha["DSC_LINK_ARQUIVO"].ToString();

                                if (!string.IsNullOrWhiteSpace(nomeArquivo))
                                {
                                    string caminhoArquivo = $@"D:\SITES\PORTAL\ARQUIVOS\CONTATO\{txtID.Text}\{HttpUtility.HtmlDecode(nomeArquivo)}";

                                    if (File.Exists(caminhoArquivo))
                                    {
                                        Attachment anexo = new Attachment(caminhoArquivo);
                                        mensagemEmail.Attachments.Add(anexo);
                                    }
                                    else
                                    {
                                        ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                                            "Swal.fire('Sucesso!', 'Arquivo não encontrado.', 'success')", true);
                                    }

                                }
                            }
                        }
                        // Envio do e-mail
                        clienteSmtp.Send(mensagemEmail);

                        new ContatoDAL().AlterarStatus(txtID.Text, 2);

                        new ContatoDAL().AlterarResposta(hdnIdResposta.Value, null);
                    }
                    ScriptManager.RegisterStartupScript(this, GetType(), "esconderLoading", "esconderLoading();", true);
                    ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                            "Swal.fire('Sucesso!', 'E-mail enviado com sucesso.', 'success')", true);
                }
                catch (Exception erro)
                {
                    strResults = " 1ª - HelpLink ==> " + erro.HelpLink;
                    strResults += "\n\n 2ª - InnerException = " + erro.InnerException;
                    strResults += "\n\n 3ª - Message = " + erro.Message;
                    strResults += "\n\n 4ª - Source = " + erro.Source;
                    strResults += "\n\n 5ª - StackTrace = " + erro.StackTrace;
                    strResults += "\n\n 6ª - TargetSite = " + erro.TargetSite;
                    ScriptManager.RegisterStartupScript(this, GetType(), "esconderLoading", "esconderLoading();", true);
                    ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                            "Swal.fire('Erro!', 'Não foi possível enviar o E-mail.', 'error')", true);
                }
                finally
                {
                    mensagemEmail = null;
                }
                lblDscEmail.Text = string.Empty;
                Pesquisar();
            }
            catch (Exception ex)
            {
                ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                "Swal.fire('Erro!', 'Erro:" + ex.Message + "', 'error')", true);
                return;
            }
        }
        protected void btnLinkArquivo_Click(object sender, EventArgs e)
        {
            //// Manipular o arquivo enviado pelo usuário ////

            // URL do arquivo remoto

            string fileUrl = $"https://siga.santoandre.sp.gov.br/arquivos/contato/{txtID.Text}/" + lblLinkArquivo.Text; // teste.jpg

            // Nome do arquivo para download

            // Faça o download do arquivo remoto
            using (var webClient = new System.Net.WebClient())
            {
                byte[] fileData = webClient.DownloadData(fileUrl);

                // Configura o cabeçalho da resposta HTTP para forçar o download
                Response.Clear();
                Response.ContentType = "application/octet-stream";
                Response.AddHeader("Content-Disposition", $"attachment; filename={lblLinkArquivo.Text}");
                Response.BinaryWrite(fileData);
                Response.End();
            }
        }

        #region Observações
        //// Manipular observações ////
        private void PesquisarObservacoes(string IdContato)
        {
            DataTable dt = new ContatoDAL().ListarObservacoes(IdContato);
            if (dt != null)
            {
                rptTabelaDados4.DataSource = dt;
                rptTabelaDados4.DataBind();
                //trGrid.Style["display"] = "block";
            }
            else
            {
                rptTabelaDados4.DataSource = null;
                rptTabelaDados4.DataBind();
                //trGrid.Style["display"] = "none";
            }
        }
        protected void btnIncluir_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtObservacao.Text))
            {
                ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                    "Swal.fire('Atenção!', 'O campo Observação deve ser preenchido.', 'warning')", true);
                txtObservacao.Focus();
                return;
            }

            // Verifica se é alteração ou inserção
            bool isAlteracao = !string.IsNullOrWhiteSpace(txtIdObs.Text);
            string nomeArquivo = null;

            if (FileUpload.HasFile)
            {
                try
                {
                    string extensao = Path.GetExtension(FileUpload.FileName).ToLower();
                    nomeArquivo = $"{txtID.Text}_OBS_{DateTime.Now.ToString("yyyyMMdd_HHmmss")}{extensao}";

                    string caminho = $"D://SITES//PORTAL//ARQUIVOS//CONTATO//{txtID.Text}//{nomeArquivo}";
                    FileUpload.SaveAs(caminho);
                }
                catch (UnauthorizedAccessException)
                {
                    ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                        "Swal.fire('Erro!', 'Não foi possível salvar o arquivo.', 'error')", true);
                    return; // para não continuar após erro
                }
            }

            ContatoDAL ContatoDal = new ContatoDAL();

            if (isAlteracao)
                ContatoDal.AlterarObservacao(txtIdObs.Text, txtObservacao.Text, nomeArquivo);
            else
                ContatoDal.InserirObservacao(txtID.Text, txtObservacao.Text, nomeArquivo);

            // Atualiza observações
            PesquisarObservacoes(txtID.Text);
            txtObservacao.Text = string.Empty;

            // Pós-processamento
            txtObservacao.Focus();
            PesquisarObservacoes(txtID.Text);
            btnIncluir.Text = "Incluir";
            FileUpload.Enabled = true;
            txtIdObs.Text = string.Empty;


            if (isAlteracao)
                ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                    "Swal.fire('Sucesso!', 'A observação foi atualizada.', 'success')", true);
            else
                ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                    "Swal.fire('Sucesso!', 'A observação foi inserida.', 'success')", true);

        }
        protected void btnTabelaDados4_Click(object sender, EventArgs e)
        {
            string acao = hfAcao4.Value; // vai receber "editar" ou "baixar"
            string id = hfIdRegistro4.Value;
            string nomeArquivo = String.Empty;
            DataTable dt = new ContatoDAL().SelecionarObservacao(id);

            switch (acao)
            {
                case "editar":
                    btnIncluir.Text = "Alterar";
                    FileUpload.Enabled = false;

                    txtIdObs.Text = dt.Rows[0]["ID"].ToString();
                    txtObservacao.Text = dt.Rows[0]["DSC_OBSERVACAO"].ToString();
                    txtObservacao.Focus();
                    descerpag(5000);
                    break;

                case "excluir":
                    nomeArquivo = dt.Rows[0]["DSC_LINK_ARQUIVO"].ToString();

                    string pasta = Path.Combine(@"D:\SITES\PORTAL\ARQUIVOS\CONTATO", txtID.Text);
                    string fullPath = Path.Combine(pasta, nomeArquivo);

                    // Deleta observação no banco
                    new ContatoDAL().DeletarObservacao(id);

                    // Tenta deletar o arquivo (sem quebrar fluxo)
                    if (!string.IsNullOrEmpty(nomeArquivo) && File.Exists(fullPath))
                    {
                        File.Delete(fullPath);
                    }

                    // SEMPRE sucesso
                    ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                        "swalPadrao('Sucesso!', 'Observação excluída com sucesso.', 'success')", true);

                    PesquisarObservacoes(txtID.Text);
                    descerpag(5000);
                    ScriptManager.RegisterStartupScript(this, GetType(), "esconderLoading", "esconderLoading();", true);
                    break;

                case "ver":
                    nomeArquivo = dt.Rows[0]["DSC_LINK_ARQUIVO"].ToString();
                    string fileUrl = $"https://siga.santoandre.sp.gov.br/arquivos/contato/{txtID.Text}/" + nomeArquivo;

                    using (var webClient = new System.Net.WebClient())
                    {
                        byte[] fileData = webClient.DownloadData(fileUrl);

                        Response.Clear();
                        Response.ContentType = "application/octet-stream";
                        Response.AddHeader("Content-Disposition", $"attachment; filename={nomeArquivo}");
                        Response.BinaryWrite(fileData);
                        Response.End();
                    }
                    descerpag(5000);
                    break;
            }
        }
        #endregion

        #region Anexo
        //// Manipular Anexos ////
        private DataTable PesquisarAnexos(string IdRemetente, int tpoConsulta)
        {
            DataTable dt = new ContatoDAL().ListarAnexos(IdRemetente);
            if (dt != null)
            {
                if (tpoConsulta == 1)
                {
                    DataView dv = dt.DefaultView;

                    // Aplica o filtro 
                    dv.RowFilter = "IND_ANEXO = 1";

                    rptTabelaDados3.DataSource = dv;
                    rptTabelaDados3.DataBind();

                    DataTable dtConvertido = dv.ToTable();
                    return dtConvertido;
                }
                else
                {
                    rptTabelaDados3.DataSource = dt;
                    rptTabelaDados3.DataBind();
                    return dt;
                }
            }
            else
            {
                rptTabelaDados3.DataSource = null;
                rptTabelaDados3.DataBind();
                return null;
            }

        }
        protected void btnTabelaDados3_Click(object sender, EventArgs e)
        {
            string acao = hfAcao3.Value;
            string id = hfIdRegistro3.Value;
            string nomeArquivo = String.Empty;

            DataTable dt = new ContatoDAL().ListarAnexos(txtID.Text);
            nomeArquivo = dt.Rows[0]["DSC_LINK_ARQUIVO"].ToString();

            switch (acao)
            {
                case "excluir":
                    string savePath = $"D://SITES//PORTAL//ARQUIVOS//CONTATO//{txtID.Text}//";
                    string fullPath = Path.Combine(savePath, nomeArquivo);

                    new ContatoDAL().DeletarAnexo(id);

                    if (File.Exists(fullPath))
                    {
                        File.Delete(fullPath);
                        ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                            "swalPadrao('Sucesso!', 'Anexo deletado.', 'success')", true);
                    }
                    else
                    {
                        ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                            "swalPadrao('Erro!', 'Arquivo não encontrado.', 'error')", true);
                    }
                    PesquisarAnexos(txtID.Text, 0);
                    descerpag(3000);
                    ScriptManager.RegisterStartupScript(this, GetType(), "esconderLoading", "esconderLoading();", true);
                    break;

                case "ver":
                    string fileUrl = $"https://siga.santoandre.sp.gov.br/arquivos/contato/{txtID.Text}/" + nomeArquivo;

                    using (var webClient = new System.Net.WebClient())
                    {
                        byte[] fileData = webClient.DownloadData(fileUrl);

                        Response.Clear();
                        Response.ContentType = "application/octet-stream";
                        Response.AddHeader("Content-Disposition", $"attachment; filename={nomeArquivo}");
                        Response.BinaryWrite(fileData);
                        Response.End();
                    }
                    descerpag(3000);
                    ScriptManager.RegisterStartupScript(this, GetType(), "esconderLoading", "esconderLoading();", true);
                    break;
            }
        }
        protected void CriarCaminhoPasta()
        {
            string savePath = Path.Combine(@"D:\SITES\PORTAL\ARQUIVOS\CONTATO", txtID.Text);

            if (!Directory.Exists(savePath))
            {
                Directory.CreateDirectory(savePath);
            }
        }
        protected void btnIncluirAnexo_Click(object sender, EventArgs e)
        {
            if (AnexoUpload.HasFile)
            {
                try
                {
                    CriarCaminhoPasta();

                    string fileExtension = Path.GetExtension(AnexoUpload.FileName).ToLower();
                    string fileName = txtID.Text + "_ANEXO_" + DateTime.Now.ToString("yyyyMMdd_HHmmss") + fileExtension;

                    string pasta = Path.Combine(@"D:\SITES\PORTAL\ARQUIVOS\CONTATO", txtID.Text);
                    string savePath = Path.Combine(pasta, fileName);

                    if (hdnIdResposta.Value == "")
                    {
                        ScriptManager.RegisterStartupScript(this, GetType(), "esconderLoading", "esconderLoading();", true);
                        ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                            "Swal.fire('Aviso!', 'Para salvar um anexo é necessário ter uma resposta salva.', 'warning');", true);
                        return;
                    }
                    else
                    {
                        new ContatoDAL().InserirAnexo(txtID.Text, fileName);
                        AnexoUpload.SaveAs(savePath);

                        PesquisarAnexos(txtID.Text, 0);
                        descerpag(3000);
                        ScriptManager.RegisterStartupScript(this, GetType(), "esconderLoading", "esconderLoading();", true);
                        ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                            "swalPadrao('Sucesso!', 'Anexo inserido.', 'success')", true);
                        return;
                    }
                }
                catch (Exception ex)
                {
                    descerpag(3000);
                    string msg = ex.Message.Replace("\\", "\\\\").Replace("'", "").Replace("\r", " ").Replace("\n", " ");
                    ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                        $"swalPadrao('Erro!', 'Não foi possível salvar o arquivo. Erro: {msg}', 'error')", true);
                }
            }
            else
            {
                descerpag(3000);
                ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                    "swalPadrao('Aviso!', 'Nenhum arquivo foi selecionado.', 'warning')", true);
            }
        }
        protected void chkAnexar_CheckedChanged(object sender, EventArgs e)
        {
            CheckBox chk = (CheckBox)sender;

            string id = chk.Attributes["data-id"];

            int isChecked = Convert.ToInt32(chk.Checked);
            string tpoOperacao = isChecked == 1 ? "adicionado ao" : "retirado do";

            new ContatoDAL().AlterarAnexo(id, isChecked);

            PesquisarAnexos(txtID.Text, 0);
            descerpag(3000);
            ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                $"swalPadrao('Sucesso!', 'Arquivo {tpoOperacao} anexo do email.', 'success')", true);
        }
        public string GerarLinksAnexos(object anexosObj)
        {
            // Verifica se o objeto é nulo ou não existe no banco
            if (anexosObj == null || anexosObj == DBNull.Value)
            {
                return string.Empty;
            }

            string anexosCsv = anexosObj.ToString();
            if (string.IsNullOrEmpty(anexosCsv))
            {
                return string.Empty;
            }

            string[] anexos = anexosCsv.Split(new[] { ", " }, StringSplitOptions.RemoveEmptyEntries);

            StringBuilder html = new StringBuilder();

            foreach (string anexo in anexos)
            {
                html.AppendFormat(
                    "<div style='width: 256px; display: block; padding: 6px; border: 1px solid black; margin: 6px' >" +
                    "<a style='color:black; font-size:12px; text-decoration: none;' href='javascript:void(0);' onclick=\"baixarArquivo(" + txtID.Text + ",'{0}')\">" +
                    "<img src='../../../Includes/Icones/ico_Anexo_16x16.png' style='width:14px; height:14px; vertical-align: middle;'> " +
                    "{0}</a>" +
                    "</div>",
                    anexo.Trim()
                );
            }

            return html.ToString();
        }
        #endregion

        #region PreResposta
        //// Manipular Resposta modelo ////
        protected void PesquisarPreRespostas()
        {
            DataTable dtPreResposta = new PreRespostasDAL().ListarPreRespostas("FALE_CONOSCO");

            if (dtPreResposta.Rows.Count > 0)
            {
                rptTabelaDados2.DataSource = dtPreResposta;
                rptTabelaDados2.DataBind();
            }
        }
        protected void btnPreResposta_Click(object sender, EventArgs e)
        {
            PesquisarPreRespostas();
            ScriptManager.RegisterStartupScript(this, GetType(), "openModalPreResposta", "openModalPreResposta();", true);
        }
        protected void btnTabelaDados2_Click(object sender, EventArgs e)
        {
            string acao = hfAcao2.Value;
            string id = hfIdRegistro2.Value;
            txtTituloPreResposta.Enabled = true;
            txtPreResposta.Enabled = true;
            btnAdicionarResp.Visible = true;
            btnConfirmar.Visible = false;
            DataTable dt = new PreRespostasDAL().SelecionarPreRespostas(id);

            switch (acao)
            {
                case "editar":
                    if (dt.Rows.Count > 0)
                    {
                        txtTituloPreResposta.Text = dt.Rows[0]["DSC_TITULO"].ToString();
                        txtPreResposta.Text = dt.Rows[0]["DSC_PRE_RESPOSTA"].ToString();

                        txtTituloPreResposta.ReadOnly = false;
                        txtPreResposta.ReadOnly = false;

                        btnAdicionarResp.Visible = true;
                        btnAdicionarResp.Text = "Salvar";

                        ScriptManager.RegisterStartupScript(this, GetType(), "abrirResposta", "abrirResposta();", true);
                    }
                    break;

                case "select":
                    if (dt != null && dt.Rows.Count > 0)
                    {
                        string pre = dt.Rows[0]["DSC_PRE_RESPOSTA"].ToString();
                        txtResposta.Text += pre;

                        ScriptManager.RegisterStartupScript(this, GetType(), "closeModal", "closeModalPreResposta();", true);
                    }
                    break;

                case "excluir":
                    ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                       "swalPadrao('Atenção!', 'Verifique os Dados Antes de Prosseguir', 'warning')", true);
                    txtTituloPreResposta.Text = dt.Rows[0]["DSC_TITULO"].ToString();
                    txtPreResposta.Text = dt.Rows[0]["DSC_PRE_RESPOSTA"].ToString();
                    txtTituloPreResposta.Enabled = false;
                    txtPreResposta.Enabled = false;
                    btnAdicionarResp.Visible = false;
                    btnConfirmar.Visible = true;

                    ScriptManager.RegisterStartupScript(this, GetType(), "abrirResposta", "abrirResposta();", true);
                    break;
            }
        }
        protected void btnAddPreResposta_Click(object sender, EventArgs e)
        {
            txtTituloPreResposta.Text = "";
            txtPreResposta.Text = "";
            txtTituloPreResposta.ReadOnly = false;
            txtPreResposta.ReadOnly = false;
            btnAdicionarResp.Visible = true;
            ScriptManager.RegisterStartupScript(this, GetType(), "abrirResposta()", "abrirResposta();", true);
        }
        protected void btnAdicionarResp_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtTituloPreResposta.Text))
            {
                ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                            "Swal.fire('Erro!', 'O título da resposta deve ser informado.', 'error')", true);
                return;
            }

            if (string.IsNullOrWhiteSpace(txtPreResposta.Text))
            {
                ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                            "Swal.fire('Erro!', 'O conteúdo da resposta deve ser informado.', 'error')", true);
                return;
            }

            if (hfAcao2.Value == "editar")
            {
                new PreRespostasDAL().AlterarPreRespostas(hfIdRegistro2.Value, txtTituloPreResposta.Text, txtPreResposta.Text);
                hfAcao2.Value = "";
            }
            else
            {
                new PreRespostasDAL().InserirPreRespostas("FALE_CONOSCO", txtTituloPreResposta.Text, txtPreResposta.Text);
            }

            ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                           "Swal.fire('Sucesso!', 'Resposta salva.', 'success')", true);

            PesquisarPreRespostas();

            ScriptManager.RegisterStartupScript(this, GetType(), "openModalPreResposta", "openModalPreResposta();", true);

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
            string id = hfIdRegistro2.Value;
            ClientScript.RegisterClientScriptBlock(GetType(), "alert",
            "swalPadrao('Sucesso!', 'Exclusão Efetuada com sucesso', 'success')", true);
            new PreRespostasDAL().DeletarPreRespostas(id);
            PesquisarPreRespostas();
            ScriptManager.RegisterStartupScript(this, GetType(), "openModalPreResposta", "openModalPreResposta();", true);
        }
        private void NaoDeletou()
        {
            ClientScript.RegisterClientScriptBlock(GetType(), "alert",
            "swalPadrao('Cancelado', 'O seu item está seguro :)', 'info');", true);
            PesquisarPreRespostas();
            ScriptManager.RegisterStartupScript(this, GetType(), "openModalPreResposta", "openModalPreResposta();", true);
        }
        #endregion

    }
}