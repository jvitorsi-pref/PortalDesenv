using PortalSiga.WebControls;
using System;
using System.Data;
using System.IO;
using System.Web.UI;
using System.Web.UI.WebControls;
using PortalSiga.OracleDAL.AreaRestrita.ControleAcesso;
using PortalSiga.Model.AreaRestrita.Website;
using PortalSiga.OracleDAL.AreaRestrita.Website;

namespace WebInterface
{
    public partial class FaleConosco : PageBase
    {
        string savePath;
        protected void Page_Load(object sender, EventArgs e)
        {
            divNovaMSG.Visible = true;
            btnNovaMSG.Visible = false;
            btnHistoricoMSG.Visible = true;
            btnNovaMSG.Style["background-color"] = "#055127";
            btnNovaMSG.Style["border-color"] = "#055127";
        }
        protected void btnNovaMSG_Click(object sender, EventArgs e)
        {
            divGridMensagens.Visible = false;
            btnConsultar.Enabled = true;
            btnConsultar.Style["background-color"] = "#48A638";
            btnConsultar.Style["border-color"] = "#48A638";
            NovaMensagem();
        }
        private void NovaMensagem()
        {
            btnNovaMSG.Enabled = false;
            btnNovaMSG.Style["background-color"] = "#055127";
            btnNovaMSG.Style["border-color"] = "#055127";
            btnHistoricoMSG.Style["background-color"] = "#48A638";
            btnHistoricoMSG.Style["border-color"] = "#48A638";
            btnListar.Style["background-color"] = "#48A638";
            btnListar.Style["border-color"] = "#48A638";
            btnListar.Enabled = true;
            btnHistoricoMSG.Enabled = true;
            divNovaMSG.Visible = true;
            btnNovaMSG.Visible = false;
            btnHistoricoMSG.Visible = true;
            divHistoricoMSG.Visible = false;
            divEntradaToken.Visible = false;
            LimparCampos();
            ScriptManager.RegisterStartupScript(this, GetType(), "esconderLoading", "esconderLoading();", true);
        }
        protected void btnHistoricoMSG_Click(object sender, EventArgs e)
        {
            btnHistoricoMSG.Enabled = false;
            btnNovaMSG.Enabled = true;
            btnHistoricoMSG.Style["background-color"] = "#055127";
            btnHistoricoMSG.Style["border-color"] = "#055127";
            btnNovaMSG.Style["background-color"] = "#48A638";
            btnNovaMSG.Style["border-color"] = "#48A638";
            divHistoricoMSG.Visible = true;
            divNovaMSG.Visible = false;
            btnNovaMSG.Visible = true;
            btnHistoricoMSG.Visible = false;
            LimparCampos();
            ScriptManager.RegisterStartupScript(this, GetType(), "esconderLoading", "esconderLoading();", true);
        }
        protected void btnEnviarMSG_Click(object sender, EventArgs e)
        {
            string secretKey = "6LciIEMrAAAAAJyNW3LpLv9qn9U6YMIu7DLRJ2o9";
            string response = Request.Form["g-recaptcha-response"];



            if (VerifyCaptcha(response, secretKey))
            {
                // CAPTCHA OK — continue com o processamento
                ContatoMsgInfo Info = new ContatoMsgInfo();
                //string savePath;
                string strNomeArq = string.Empty;
                if (FileUpload.HasFile)
                {
                    if (Valida())
                    {
                        Info.DscNome = txtDscNome.Text;
                        Info.DscEmail = txtDscEmail.Text;
                        Info.NumTelefone = txtNumTelefone.Text;
                        Info.DllSobreMsg = ddlSobreMsg.SelectedItem.Text;
                        Info.DscMensagem = txtDscMensagem.Text;
                        Info.TpoRemetente = ddlTpoRemetente.SelectedItem.Text;
                        DataTable dt = new ContatoDAL().IncluirNovaMensagem(Info);
                        string idContato = dt.Rows[0]["ID_USUARIO"].ToString();
                        try
                        {
                            string fileExtension = Path.GetExtension(FileUpload.FileName).ToLower();
                            strNomeArq = dt.Rows[0]["ID_USUARIO"].ToString() + "_CONTATO_" + dt.Rows[0]["DATA"].ToString() + fileExtension;
                            // Define o caminho completo para salvar o arquivo, incluindo o nome e a extensão
                            savePath = $"D://SITES//PORTAL//ARQUIVOS//CONTATO//";

                            if (!Directory.Exists(savePath))
                            {
                                ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                                    "Swal.fire('Atenção!', 'Erro interno: Não foi possível salvar a mensagem.', 'warning')", true);
                            }
                            else
                            {
                                savePath += idContato + "//";
                                if (!Directory.Exists(savePath))
                                {
                                    Directory.CreateDirectory(savePath);
                                    FileUpload.SaveAs(savePath + strNomeArq);
                                }
                                else
                                {
                                    ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                                    "Swal.fire('Atenção!', 'Erro interno: Não foi possível salvar a mensagem.', 'warning')", true);
                                }
                            }
                            new ContatoDAL().InserirArquivoRemetente(dt.Rows[0]["ID_USUARIO"].ToString(), strNomeArq);
                        }
                        catch (UnauthorizedAccessException ex)
                        {
                            WebUtil.Alert("Erro:" + ex.Message, Page);
                            new ContatoDAL().DeletarMensagem(idContato);
                        }
                        new EnvioEmail().EnviarmailContatoSiga(txtDscEmail.Text, ddlTpoRemetente.SelectedItem.Text, txtNumTelefone.Text, ddlSobreMsg.SelectedItem.Text, txtDscNome.Text, txtDscMensagem.Text, "Sim");
                        ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                        "Swal.fire('Sucesso!', 'Mensagem enviada! O prazo para resposta da solicitação é de até 30 dias.', 'success')", true);
                        ScriptManager.RegisterStartupScript(this, GetType(), "esconderLoading", "esconderLoading();", true);
                        LimparCampos();
                    }
                }
                else
                {
                    if (Valida())
                    {
                        Info.DscNome = txtDscNome.Text;
                        Info.DscEmail = txtDscEmail.Text;
                        Info.NumTelefone = txtNumTelefone.Text;
                        Info.DllSobreMsg = ddlSobreMsg.SelectedItem.Text;
                        Info.DscMensagem = txtDscMensagem.Text;
                        Info.TpoRemetente = ddlTpoRemetente.SelectedItem.Text;
                        new EnvioEmail().EnviarmailContatoSiga(txtDscEmail.Text, ddlTpoRemetente.SelectedItem.Text, txtNumTelefone.Text, ddlSobreMsg.SelectedItem.Text, txtDscNome.Text, txtDscMensagem.Text, "Não");
                        DataTable dt = new ContatoDAL().IncluirNovaMensagem(Info);
                        string idContato = dt.Rows[0]["ID_USUARIO"].ToString();
                        new ContatoDAL().InserirArquivoRemetente(idContato, "Nenhum arquivo foi enviado");
                        savePath = $"D://SITES//PORTAL//ARQUIVOS//CONTATO//";

                        if (!Directory.Exists(savePath))
                        {
                            ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                                "Swal.fire('Atenção!', 'Erro interno: Não foi possível salvar a mensagem.', 'warning')", true);
                        }
                        else
                        {
                            savePath += idContato + "//";
                            if (!Directory.Exists(savePath))
                            {
                                Directory.CreateDirectory(savePath);
                            }
                            else
                            {
                                ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                                "Swal.fire('Atenção!', 'Erro interno: Não foi possível salvar a mensagem.', 'warning')", true);
                            }
                        }
                        new EnvioEmail().EnviarmailContatoSiga(txtDscEmail.Text, ddlTpoRemetente.SelectedItem.Text, txtNumTelefone.Text, ddlSobreMsg.SelectedItem.Text, txtDscNome.Text, txtDscMensagem.Text, "Sim");
                        ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                        "Swal.fire('Sucesso!', 'Mensagem enviada! O prazo para resposta da solicitação é de até 30 dias.', 'success')", true);
                        ScriptManager.RegisterStartupScript(this, GetType(), "esconderLoading", "esconderLoading();", true);
                        LimparCampos();
                    }
                }
                ScriptManager.RegisterStartupScript(this, GetType(), "esconderLoading", "esconderLoading();", true);
            }
            else
            {
                //CAPTCHA inválido
                ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                    "Swal.fire('Atenção!', 'CAPTCHA inválido. Tente novamente.', 'warning')", true);
            }
        }
        protected void btnConsultar_Click(object sender, EventArgs e)
        {
            ContatoTokenInfo Info = new ContatoTokenInfo();
            string strNomeUsuario = string.Empty;
            string strEmailUsuario = string.Empty;
            if (txtDscEmailConsulta.Text == "")
            {
                ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                "Swal.fire('Atenção!', 'E-mail inválido.', 'warning')", true);
                return;
            }
            else
            {
                ContatoEmailInfo ConsultaEmail = new ContatoDAL().ConsultaAcesso(txtDscEmailConsulta.Text);
                if (ConsultaEmail == null)
                {
                    NovaMensagem();
                    ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                    "Swal.fire('Atenção!', 'Nenhuma mensagem foi localizada com este e-mail. Faça sua primeira solicitação.', 'warning')", true);
                    return;
                }
                else
                {
                    strNomeUsuario = ConsultaEmail.DscNome;
                    strEmailUsuario = ConsultaEmail.DscEmail;

                    DataTable dt = new UsuariosDAL().GerarSenha();
                    DataTable ExisteToken = new ContatoDAL().ExisteToken(txtDscEmailConsulta.Text);
                    string pNovoToken = dt.Rows[0]["NOVA_SENHA"].ToString();

                    btnHistoricoMSG.Enabled = true;
                    btnHistoricoMSG.Style["background-color"] = "#48A638";
                    btnHistoricoMSG.Style["border-color"] = "#48A638";
                    ScriptManager.RegisterStartupScript(this, GetType(), "esconderLoading", "esconderLoading();", true);

                    string strHTML = "<br /><br />Você tentou acessar o histórico de mensagem com o Portal Siga.";
                    strHTML += "<br />Um novo token foi gerado para você.";
                    strHTML += "<br />Entre com o token = <b>" + pNovoToken + "</b>";

                    Info.DscEmail = strEmailUsuario;
                    Info.CodToken = pNovoToken;
                    if (ExisteToken != null)
                    {
                        new ContatoDAL().DeletarToken(txtDscEmailConsulta.Text);
                        new ContatoDAL().IncluirToken(Info);
                    }
                    else
                    {
                        new ContatoDAL().IncluirToken(Info);
                    }
                    new EnvioEmail().EnviarTokenContatoSiga(strNomeUsuario, txtDscEmailConsulta.Text, strHTML);

                    //new EnvioEmail().Enviarmail(txtDscEmailConsulta.Text, "teste assunto", strNomeUsuario, strHTML);
                    ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                    "Swal.fire('Atenção!', 'Você recebeu um token de acesso em seu e-mail. Verifique sua caixa de entrada (ou spam) para prosseguir com o acesso.', 'warning')", true);
                    txtDscEmailConsulta.Enabled = false;
                    btnConsultar.Enabled = false;
                    btnConsultar.Style["background-color"] = "#055127";
                    btnConsultar.Style["border-color"] = "#055127";
                    btnHistoricoMSG.Enabled = false;
                    btnHistoricoMSG.Style["background-color"] = "#055127";
                    btnHistoricoMSG.Style["border-color"] = "#055127";
                    btnNovaMSG.Enabled = true;
                    btnNovaMSG.Style["background-color"] = "#48A638";
                    btnNovaMSG.Style["border-color"] = "#48A638";
                    divHistoricoMSG.Visible = true;
                    divNovaMSG.Visible = false;
                    btnNovaMSG.Visible = true;
                    btnHistoricoMSG.Visible = false;
                    divEntradaToken.Visible = true;
                }
            }
        }
        protected void btnListar_Click(object sender, EventArgs e)
        {
            ContatoTokenInfo Info = new ContatoTokenInfo();
            string strNomeUsuario = string.Empty;
            string strEmailUsuario = string.Empty;
            if (txtEntradaToken.Text == "")
            {
                ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                "Swal.fire('Atenção!', 'Preencha o campo com o token recebido por e-mail.', 'warning')", true);
                btnHistoricoMSG.Enabled = false;
                btnNovaMSG.Enabled = true;
                btnHistoricoMSG.Style["background-color"] = "#055127";
                btnHistoricoMSG.Style["border-color"] = "#055127";
                btnNovaMSG.Style["background-color"] = "#48A638";
                btnNovaMSG.Style["border-color"] = "#48A638";
                divHistoricoMSG.Visible = true;
                divNovaMSG.Visible = false;
                btnNovaMSG.Visible = true;
                btnHistoricoMSG.Visible = false;
                LimparCampos();
                return;
            }
            else
            {
                ContatoTokenInfo ConsultaToken = new ContatoDAL().ConsultaToken(txtDscEmailConsulta.Text, txtEntradaToken.Text);
                if (ConsultaToken == null)
                {

                    NovaMensagem();
                    new ContatoDAL().DeletarToken(txtDscEmailConsulta.Text);
                    ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                    "Swal.fire('Atenção!', 'Token inválido', 'warning')", true);
                    return;
                }
                else
                {
                    btnListar.Enabled = false;
                    divGridMensagens.Visible = true;
                    new ContatoDAL().DeletarToken(txtDscEmailConsulta.Text);

                    DataTable dt1 = new ContatoDAL().ListarMensagens(txtDscEmailConsulta.Text);

                    if (dt1.Rows.Count > 0)
                    {
                        rptTabelaDados1.DataSource = dt1;
                        rptTabelaDados1.DataBind();
                        btnHistoricoMSG.Enabled = false;
                        btnNovaMSG.Enabled = true;
                        btnHistoricoMSG.Style["background-color"] = "#055127";
                        btnHistoricoMSG.Style["border-color"] = "#055127";
                        btnNovaMSG.Style["background-color"] = "#48A638";
                        btnNovaMSG.Style["border-color"] = "#48A638";
                        divHistoricoMSG.Visible = true;
                        divNovaMSG.Visible = false;
                        btnNovaMSG.Visible = true;
                        btnHistoricoMSG.Visible = false;
                        btnListar.Enabled = false;
                        btnListar.Style["background-color"] = "#055127";
                        btnListar.Style["border-color"] = "#055127";
                        txtEntradaToken.Enabled = false;
                    }
                    else
                    {
                        ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                        "Swal.fire('Atenção!', 'Nenhum registro encontrado. Verifique os dados de entra', 'warning')", true);
                        NovaMensagem();
                        LimparCampos();
                    }
                }
            }
        }
        protected void btnTabelaDados1_Click(object sender, EventArgs e)
        {
            rpArquivos.DataSource = null;
            rpArquivos.DataBind();
            hdfIdContato.Value = hfIdRegistro1.Value;
            DataTable dt = new ContatoDAL().SelecionarMensagem(hdfIdContato.Value);
            DataTable dtResp = new ContatoDAL().SelecionarResposta(hdfIdContato.Value);
            if(dt != null && dt.Rows.Count > 0)
            {
                switch (hfAcao1.Value)
                {
                    case "ver":
                        lblNumChamado.Text = dt.Rows[0]["ID"].ToString();
                        lblAssunto.Text = dt.Rows[0]["DSC_ASSUNTO_CONTATO"].ToString();
                        lblDtaEnvioEmail.Text = dt.Rows[0]["DTA_RECEBIMENTO"].ToString();
                        lblDe.Text = dt.Rows[0]["NOM_REMETENTE"].ToString();
                        lblEmailDe.Text = dt.Rows[0]["DSC_EMAIL_REMETENTE"].ToString();
                        lblMsgDe.Text = dt.Rows[0]["DSC_MENSAGEM"].ToString();

                        if (dtResp != null)
                        {
                            lblResposta.Text = dtResp.Rows[0]["DSC_RESPOSTA"].ToString();
                        }

                        ScriptManager.RegisterStartupScript(this, GetType(), "ShowPopup", "showPopup();", true);
                        break;
                }
                btnHistoricoMSG.Enabled = false;
                btnNovaMSG.Enabled = true;
                btnHistoricoMSG.Style["background-color"] = "#055127";
                btnHistoricoMSG.Style["border-color"] = "#055127";
                btnNovaMSG.Style["background-color"] = "#48A638";
                btnNovaMSG.Style["border-color"] = "#48A638";
                divHistoricoMSG.Visible = true;
                divNovaMSG.Visible = false;
                btnNovaMSG.Visible = true;
                btnHistoricoMSG.Visible = false;
                CarregarDados();
            }
        }
        private void LimparCampos()
        {
            // Nova Mensagem
            hdfIdContato.Value = string.Empty;
            txtDscNome.Text = string.Empty;
            txtDscEmail.Text = string.Empty;
            txtNumTelefone.Text = string.Empty;
            ddlSobreMsg.SelectedIndex = -1;
            txtDscMensagem.Text = string.Empty;

            // Consulta de Histórico
            txtDscEmailConsulta.Text = string.Empty;
            txtEntradaToken.Text = string.Empty;
            txtEntradaToken.Enabled = true;
            txtDscEmailConsulta.Enabled = true;
            btnListar.Enabled = true;
            btnListar.Style["background-color"] = "#48A638";
            btnListar.Style["border-color"] = "#48A638";
        }
        private bool Valida()
        {
            if (divNovaMSG.Visible == true)
            {
                if (txtDscNome.Text == "")
                {
                    ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                    "Swal.fire('Atenção!', 'O seu nome deve ser informado.', 'warning')", true);
                    return false;
                }

                if (string.IsNullOrEmpty(txtDscEmail.Text) || !txtDscEmail.Text.Contains("@"))
                {
                    ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                    "Swal.fire('Atenção!', 'O Email deve ser informado.', 'warning')", true);
                    return false;
                }
                if (txtNumTelefone.Text == "")
                {
                    ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                    "Swal.fire('Atenção!', 'O seu telefone deve ser informado.', 'warning')", true);
                    return false;
                }

                if (ddlSobreMsg.SelectedItem.Value == "-1")
                {
                    ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                    "Swal.fire('Atenção!', 'É necessário escolher o assunto do contato.', 'warning')", true);
                    return false;
                }
                if (txtDscMensagem.Text == "")
                {
                    ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                    "Swal.fire('Atenção!', 'É necessário preencher a mensagem.', 'warning')", true);
                    return false;
                }
            }
            else
            {
                if (string.IsNullOrEmpty(txtDscEmailConsulta.Text) || !txtDscEmailConsulta.Text.Contains("@"))
                {
                    ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                    "Swal.fire('Atenção!', 'O Email deve ser informado.', 'warning')", true);
                    return false;
                }
            }
            return true;
        }
        private void CarregarDados()
        {
            if (lblResposta.Text != "Sem Resposta")
            {
                DataTable dt = new ContatoDAL().ListarAnexos(hdfIdContato.Value);
                if (dt != null && dt.Rows.Count > 0)
                {
                    DataView dvAulas = new DataView(dt);
                    rpArquivos.DataSource = dvAulas;
                    rpArquivos.DataBind();
                }
                else
                {
                    rpArquivos.DataSource = null;
                    rpArquivos.DataBind();
                }
            }
        }
        
        //A partir daqui é a parte do Google Captcha
        private bool VerifyCaptcha(string response, string secretKey)
        {
            try
            {
                using (var client = new System.Net.WebClient())
                {
                    var result = client.DownloadString(
                        $"https://www.google.com/recaptcha/api/siteverify?secret={secretKey}&response={response}"
                    );

                    var captchaResult = Newtonsoft.Json.JsonConvert.DeserializeObject<GoogleCaptchaResponse>(result);
                    return captchaResult.success;
                }
            }
            catch
            {
                return false;
            }
        }
        public class GoogleCaptchaResponse
        {
            public bool success { get; set; }
            public string challenge_ts { get; set; }
            public string hostname { get; set; }
        }
        //Finaliza aqui o Google Captcha
    }
}