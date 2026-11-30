using PortalSiga.OracleDAL.AreaRestrita.PlanejUrbano;
using PortalSiga.WebControls;
using System;
using System.Net.Mail;
using System.Web.UI;
using Newtonsoft.Json;
using System.IO;
using PortalSiga.Model.AreaRestrita.PlanejUrbano;
using System.Data;
using System.Web;
using System.Web.UI.WebControls;
using System.Collections.Generic;
using PortalSiga.OracleDAL.AreaRestrita.Consultas;

namespace WebInterface
{
    public partial class EnderecoDigitalNovo : System.Web.UI.Page
    {
        // =-Padrão-= //
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                lblEnderecoDigital.Text = "code=8FV9+3P";
                txtEnderecoDigital.Visible = false;
                txtRuasProx.Visible = false;
                ddlBairro.Visible = false;
                btnEncontrarEnderecoDigital.Visible = false;
                txtCodLog.Text = string.Empty;

                btnEnd.CssClass = "tipoBuscaBtn";
                btnRua.CssClass = "tipoBuscaBtn";
                btnBairro.CssClass = "tipoBuscaBtn";
            }
        }
        public void descerpag(int n)
        {
            ScriptManager.RegisterStartupScript(this, GetType(), "scrollDown", $"window.scrollBy(0,{n});", true);
        }
        public void LimparCampos()
        {
            txtNome.Text = string.Empty;
            txtEmail.Text = string.Empty;
            txtTelefone.Text = string.Empty;
            //txtAssunto.Text = string.Empty;
            ddlAssunto.SelectedIndex = ddlAssunto.Items.IndexOf(ddlAssunto.Items.FindByValue(""));
            ddlComunidade.SelectedIndex = ddlComunidade.Items.IndexOf(ddlComunidade.Items.FindByValue(""));
            txtMensagem.Text = string.Empty;

            txtNome.Enabled = true;
            txtEmail.Enabled = true;
            txtTelefone.Enabled = true;
            ddlAssunto.Enabled = true;
            ddlComunidade.Enabled = true;
            txtMensagem.Enabled = true;
        }


        // =-Procura Endereço Digital-= //
        // Auto-complete Logradouro
        //[System.Web.Services.WebMethodAttribute(), System.Web.Script.Services.ScriptMethodAttribute()]
        //public static string[] GetCompletionLogradouro(string prefixText, int count, string contextKey)
        //{
        //    List<string> txtItems = new List<string>();
        //    string dbValues;
        //    if (prefixText.Length >= 3)
        //    {
        //        DataTable Result = new DataTable();
        //        DataTable dt = new ConsultaLogradourosDAL().AutoCompleteLogradouros(prefixText.ToUpper());

        //        foreach (DataRow row in dt.Rows)
        //        {
        //            dbValues = row["NOM_LOG"].ToString().ToUpper() + " - " + row["COD_LOG"].ToString().ToUpper();
        //            txtItems.Add(dbValues);
        //        }
        //    }
        //    return txtItems.ToArray();
        //}
        protected void txtRuasProx_TextChanged(object sender, EventArgs e)
        {
            if (txtRuasProx.Text.Contains(" - "))
            {
                string nome_log = txtRuasProx.Text;
                int posicaoCaractere = nome_log.IndexOf("- ");
                string conteudoAntes = nome_log.Substring(0, posicaoCaractere).Trim();
                nome_log = nome_log.Substring(posicaoCaractere + 1);
                txtCodLog.Text = nome_log.Trim();
                txtRuasProx.Text = conteudoAntes;
            }
            lblEnderecoDigital.Text = "rua=" + txtCodLog.Text;
            descerpag(2350);
        }
        private void CarregarBairros()
        {
            DataTable dt1 = new ConsultaBairrosDAL().ComboBairros();
            ddlBairro.DataSource = dt1;
            ddlBairro.DataBind();
            ddlBairro.Items.Insert(0, new ListItem("Selecione", ""));
        }
        protected void btnEncontrar_Click(object sender, EventArgs e)
        {
            if (txtEnderecoDigital.Visible)
            {
                lblEnderecoDigital.Text = "code=" + txtEnderecoDigital.Text;
            }
            descerpag(2350);
        }
        public void selecionarTipo(object sender, EventArgs e)
        {
            Button btn = (Button)sender;
            string nomeBotao = btn.Text;

            btnEncontrarEnderecoDigital.Visible = false;
            txtEnderecoDigital.Visible = false;
            txtRuasProx.Visible = false;
            ddlBairro.Visible = false;

            txtEnderecoDigital.Text = string.Empty;
            txtRuasProx.Text = string.Empty;
            ddlBairro.Items.Clear();

            btnEnd.CssClass = "tipoBuscaBtn";
            btnRua.CssClass = "tipoBuscaBtn";
            btnBairro.CssClass = "tipoBuscaBtn";



            switch (nomeBotao)
            {
                case "Endereço Digital":
                    btnEnd.CssClass += " ativo";
                    txtEnderecoDigital.Visible = true;
                    btnEncontrarEnderecoDigital.Visible = true;
                    break;

                case "Rua":
                    ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                        "swalPadrao('Atenção!', 'Preencha o campo de rua e selecione uma das opções exibidas abaixo.ㅤㅤ*Atenção*: pressionar a tecla Enter não adicionará a rua.', 'info')", true);
                    btnRua.CssClass += " ativo";
                    txtRuasProx.Visible = true;
                    break;

                case "Bairro":
                    CarregarBairros();
                    btnBairro.CssClass += " ativo";
                    ddlBairro.Visible = true;
                    break;
            }

            descerpag(2250);

        }
        protected void ddlBairro_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (ddlBairro.SelectedItem.Text != "Selecione")
            {
                lblEnderecoDigital.Text = "bairro=" + ddlBairro.SelectedValue;
            }
            else
            {
                lblEnderecoDigital.Text = "code=8FV9+3P";
            }
            descerpag(2350);
        }


        // =-Email-= //
        protected void btnEnviar_Click(object sender, EventArgs e)
        {
            //string secretKey = "6LciIEMrAAAAAJyNW3LpLv9qn9U6YMIu7DLRJ2o9";
            //string response = Request.Form["g-recaptcha-response"];

            //if (VerifyCaptcha(response, secretKey))
            //{
                // CAPTCHA OK — continue com o processamento
                EnderecoDigInfo Info = new EnderecoDigInfo();
                if (Valida())
                {
                    Info.NomSolicitante = txtNome.Text;
                    Info.Email = txtEmail.Text;
                    Info.Telefone = txtTelefone.Text;
                    Info.Assunto = ddlAssunto.SelectedItem.Text;
                    Info.Solicitacao = txtMensagem.Text;
                    Info.Comunidade = ddlComunidade.SelectedItem.Text;

                    hdfIdSolicitacao.Value = new EnderecoDigitalDAL().Incluir(Info);
                    DataTable dt = new EnderecoDigitalDAL().Selecionar(hdfIdSolicitacao.Value);

                    string anexo = string.Empty;

                    if (FileUpload.HasFile)
                    {
                        anexo = ValidaArquivo(dt);
                    }

                    string corpoEmail = MontarEmail(dt);
                    EnviaMsg(txtEmail.Text, "Contato via WebSite Endereço Digital de Santo André", corpoEmail, anexo);

                    LimparCampos();
                    descerpag(3750);
                    ScriptManager.RegisterStartupScript(this, GetType(), "esconderLoading", "esconderLoading();", true);
                    ScriptManager.RegisterStartupScript(this, GetType(), "voltarScroll", "document.body.classList.remove('no-scroll'); ; ", true);

                    ScriptManager.RegisterStartupScript(this, GetType(), "alertaSucesso",
                        "swalPadrao('Sucesso!', 'Mensagem enviada com sucesso.', 'success');", true);

                }
                else
                {
                    ScriptManager.RegisterStartupScript(this, GetType(), "esconderLoading", "esconderLoading();", true);
                    ScriptManager.RegisterStartupScript(this, GetType(), "voltarScroll", "document.body.classList.remove('no-scroll'); ; ", true);
                }
            //}
            //else
            //{
            //    // CAPTCHA inválido
            //    ClientScript.RegisterClientScriptBlock(GetType(), "alert",
            //        "swalPadrao('Atenção!', 'CAPTCHA inválido. Tente novamente.', 'warning')", true);
            //}
        }
        public string ValidaArquivo(DataTable dt)
        {
            string anexo = string.Empty;
            try
            {
                CriarCaminhoPasta(dt);
                string fileExtension = Path.GetExtension(FileUpload.FileName).ToLower();
                string fileName = hdfIdSolicitacao.Value + "_ANEXO_SOLICITANTE_" + DateTime.Now.ToString("yyyyMMdd_HHmmss") + fileExtension;

                // Caminho de produção
                string savePath = $"D://SITES//PORTAL//ARQUIVOS//CONTATO//END_DIGITAL//{hdfIdSolicitacao.Value}";
                string fullFilePath = Path.Combine(savePath, fileName);

                new EnderecoDigitalDAL().AlterarSolicitacaoAnexo(hdfIdSolicitacao.Value, fileName);

                FileUpload.SaveAs(fullFilePath);
            }
            catch (UnauthorizedAccessException ex)
            {
                descerpag(3000);
                ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                    "swalPadrao('Erro!', 'Não foi possível salvar o arquivo e enviar a mensagem. Erro: " + ex + "', 'erro')", true);
                new EnderecoDigitalDAL().Deletar(hdfIdSolicitacao.Value);
            }

            DataTable dt2 = new EnderecoDigitalDAL().Selecionar(hdfIdSolicitacao.Value);
            string nomeArquivo = dt2.Rows[0]["DSC_LINK_ARQUIVO"].ToString();

            if (!string.IsNullOrWhiteSpace(nomeArquivo))
            {
                string caminhoArquivo = $@"D:\SITES\PORTAL\ARQUIVOS\CONTATO\END_DIGITAL\{hdfIdSolicitacao.Value}\{HttpUtility.HtmlDecode(nomeArquivo)}";

                if (File.Exists(caminhoArquivo))
                {
                    anexo = caminhoArquivo;
                }
                else
                {
                    ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                        "Swal.fire('Atenção!', 'Algum arquivo não foi encontrado.', 'warning')", true);
                }
            }
            return anexo;

        }
        public string MontarEmail(DataTable dt)
        {
            string strHTML = string.Empty;
            string strMes = string.Empty;
            string strData = string.Empty;

            strMes = WebUtil.MontaMesExtenso(Convert.ToInt16(DateTime.Today.ToString("MM"))).ToUpper();
            strData = DateTime.Today.ToString("dd") + " de " + strMes + " de " + DateTime.Today.ToString("yyyy");

            strHTML = "<table class='tabela' id='Table1' cellspacing='1' cellpadding='1' align='center' border='0' width='70%'>";
            strHTML += "<tr><td><img src='https://siga.santoandre.sp.gov.br/Includes/Imagens/imgPSA.png' width='100%' /></td></tr>";
            strHTML += "<tr><td>Endereço Digital</td></tr>";
            strHTML += "<tr><td align='right'><br /><br /><b style='font-size:small;'>Santo André, " + strData + "</b></td></tr><br /><br /><br /><br />";

            strHTML += "<tr><td align='left'>";
            strHTML += "<b>Assunto da mensagem:&nbsp;</b>" + ddlAssunto.SelectedItem.Text;//txtAssunto.Text;
            strHTML += "<br /><br /><b>Recebida a mensagem:&nbsp;</b>" + txtMensagem.Text;
            strHTML += "<br /><br /><b>Comunidade:&nbsp;</b>" + ddlComunidade.SelectedItem.Text;
            strHTML += "<br /><br /><b>De:&nbsp;</b> " + txtNome.Text;
            strHTML += "<br /><b>E-mail:&nbsp;</b> " + txtEmail.Text;
            strHTML += "<br /><b>Telefone:&nbsp;</b> " + txtTelefone.Text;

            strHTML += "</td></tr><tr><td align='center'>";
            strHTML += "<br /><br /><b style='font-size:small; color: Red;'>*** Favor não responder esse e-mail. ***</b></td></tr></table>";

            return strHTML;
        }
        public void EnviaMsg(string sEmailMunicipe, string strAssunto, string strHTML, string anexo)
        {
            string strResults = "";
            MailMessage mailMsg = new MailMessage();
            try
            {
                /* alterar as duas linhas seguintes quando tiver o e-mail */
                //mailMsg.From = new MailAddress("enderecodigital@santoandre.sp.gov.br", "Endereço Digital");
                mailMsg.From = new MailAddress("gcclaro@santoandre.sp.gov.br", "Endereço Digital");
                //mailMsg.To.Add("siga@santoandre.sp.gov.br");
                //mailMsg.To.Add(sEmailMunicipe);
                mailMsg.To.Add("gcclaro@santoandre.sp.gov.br");
                //mailMsg.Bcc.Add("enderecodigital@santoandre.sp.gov.br");
                mailMsg.Bcc.Add("gcclaro@santoandre.sp.gov.br");
                if (!string.IsNullOrEmpty(anexo) && File.Exists(anexo))
                {
                    mailMsg.Attachments.Add(new Attachment(anexo));
                }
                mailMsg.Subject = strAssunto;
                mailMsg.SubjectEncoding = System.Text.Encoding.UTF8;
                mailMsg.BodyEncoding = System.Text.Encoding.UTF8;
                mailMsg.Body = strHTML.ToString();
                mailMsg.IsBodyHtml = true;
                SmtpClient smtp = new SmtpClient("PSAEXCH01.santoandre.sp.gov.br");
                smtp.Send(mailMsg);
            }
            catch (Exception erro)
            {
                strResults = " 1ª - HelpLink ==> " + erro.HelpLink;
                strResults += "\n\n 2ª - InnerException = " + erro.InnerException;
                strResults += "\n\n 3ª - Message = " + erro.Message;
                strResults += "\n\n 4ª - Source = " + erro.Source;
                strResults += "\n\n 5ª - StackTrace = " + erro.StackTrace;
                strResults += "\n\n 6ª - TargetSite = " + erro.TargetSite;
            }
            finally
            {
                mailMsg = null;
            }
        }
        protected void CriarCaminhoPasta(DataTable dt)
        {
            string id = dt.Rows[0]["ID"].ToString();
            string basePath = $"D://SITES//PORTAL//ARQUIVOS//CONTATO//END_DIGITAL//";
            string pastaID = Path.Combine(basePath, id);
            if (!Directory.Exists(pastaID))
            {
                Directory.CreateDirectory(pastaID);
            }
        }
        public bool Valida()
        {
            Validacao validador = new Validacao();

            if (!validador.ValidaTXT(this, txtNome, "O seu nome deve ser informado.")) return false;
            if (!validador.ValidaTXT(this, txtTelefone, "O seu telefone/celular deve ser informado.")) return false;
            if (!validador.ValidaDDL(this, ddlAssunto, "Informe sobre qual assunto deseja falar conosco.")) return false;
            if (!validador.ValidaDDL(this, ddlComunidade, "Informe sobre qual é a sua comunidade.")) return false;
            if (!validador.ValidaTXT(this, txtMensagem, "Escreva sua dúvida para podermos te ajudar.")) return false;
            
            if (txtEmail.Text == string.Empty)
            {
                ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                "swalPadrao('Atenção!', 'Preencha o seu e-mail. Entraremos em contato por ele, preencha corretamente.', 'warning')", true);
                descerpag(2850);
                return false;
            }
            else
            {
                try
                {
                    MailAddress m = new MailAddress(txtEmail.Text);
                }
                catch (FormatException)
                {
                    ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                    "swalPadrao('Atenção!', 'Informe um e-mail correto. Entraremos em contato por ele.', 'warning')", true);
                    descerpag(2850);
                    return false;
                }
            }
            return true;
        }


        //// =-Captcha-= //
        //private bool VerifyCaptcha(string response, string secretKey)
        //{
        //    try
        //    {
        //        using (var client = new System.Net.WebClient())
        //        {
        //            var result = client.DownloadString(
        //                $"https://www.google.com/recaptcha/api/siteverify?secret={secretKey}&response={response}"
        //            );

        //            var captchaResult = Newtonsoft.Json.JsonConvert.DeserializeObject<GoogleCaptchaResponse>(result);
        //            return captchaResult.success;
        //        }
        //    }
        //    catch
        //    {
        //        return false;
        //    }
        //}
        //public class GoogleCaptchaResponse
        //{
        //    public bool success { get; set; }
        //    public string challenge_ts { get; set; }
        //    public string hostname { get; set; }
        //}


        // =-Forms-= //
        protected void ddlAssunto_SelectedIndexChanged(object sender, EventArgs e)
        {
            descerpag(4000);

            switch (ddlAssunto.SelectedItem.Text)
            {
                case "Selecione":
                    txtMensagem.Text = "";
                    break;

                case "Dúvidas":
                    txtMensagem.Text = "Olá, tudo bem? Eu gostaria de tirar uma dúvida referente ";
                    break;

                case "Elogio":
                    txtMensagem.Text = "Olá, tudo bem? Eu gostaria de elogiar o trabalho e a atenção de vocês referente à ";
                    break;

                case "Informação":
                    txtMensagem.Text = "Olá, tudo bem? Eu gostaria de pedir uma informação sobre ";
                    break;

                case "Reclamação":
                    txtMensagem.Text = "Olá, tudo bem? eu gostaria de realizar uma reclamação sobre";
                    break;

                case "Solicitação":
                    txtMensagem.Text = "Olá, tudo bem? Eu gostaria de fazer uma solicitação de ";
                    break;

                case "Sugestão":
                    txtMensagem.Text = "Olá, tudo bem? Eu gostaria de sugerir ";
                    break;

                case "Outros":
                    txtMensagem.Text = "";
                    break;
            }
        }
        protected void ddlComunidade_SelectedIndexChanged(object sender, EventArgs e)
        {
            descerpag(4000);

            switch (ddlComunidade.SelectedItem.Text)
            {
                case "Outros":
                    ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                        "swalPadrao('Informação!', 'Inclua o nome da sua região na mensagem para que possamos responder a sua solicitação de forma mais precisa e personalizada.', 'info')", true);
                    break;
            }
        }
    }
}