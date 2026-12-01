using PortalSiga.WebControls;
using System;
using System.Web;
using System.Web.Security;
using System.Data;
using PortalSiga.Model.AreaRestrita.ControleAcesso;
using PortalSiga.OracleDAL.AreaRestrita.ControleAcesso;
using System.Net;
using System.Collections.Specialized;

namespace WebInterface.AreaRestrita
{
    public partial class Login : PageBase
    {
        public class HCaptchaResponse
        {
            public bool Success { get; set; }
            public string Challenge_ts { get; set; }
            public string Hostname { get; set; }
            public string[] ErrorCodes { get; set; }
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            //*TESTE
            if (HttpContext.Current.Request.Url.ToString().Contains("localhost"))
            {
                txtUsuario.Text = "JVOSilva@santoandre.sp.gov.br";
                txtSenha.Text = "Prefeitura@123";

                ValidaLogin();
                FormsAuthentication.SetAuthCookie(txtUsuario.Text, false);
                Response.Redirect("Principal.aspx");
            }
        }

        protected void btnLogin_Click(object sender, EventArgs e)
        {
            txtUsuario.Text = Request.Params["email_login"].ToString().ToLower();
            txtSenha.Text = Request.Params["senha_login"].ToString();

            string strConexao = System.Configuration.ConfigurationManager.AppSettings["OraConnectString"];
            SessaoUsuario.TipoConexao = strConexao;
            if (!SessaoUsuario.TipoConexao.Contains("GEOORAT"))
            {
                // Capturar o token do hCaptcha
                string hCaptchaResponse = Request.Params["h-captcha-response"];
                if (!ValidarHCaptcha(hCaptchaResponse))
                {
                    ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                    "swalPadrao('Erro!', 'Por favor, complete o CAPTCHA.', 'error')", true);
                    return;
                }
            }

            FuncoesGenericas gen = new FuncoesGenericas();
            if (ValidaLogin())
            {
                FormsAuthentication.SetAuthCookie(txtUsuario.Text, false);
                Response.Redirect("Principal.aspx");
            }
            else
            {
                HttpContext.Current.Session.RemoveAll();
            }
        }

        protected void btnEsqueci_Click(object sender, EventArgs e)
        {
            txtUsuario.Text = Request.Params["email_login"].ToString().ToLower();
            string strUsuarioBanco = string.Empty;

            if (txtUsuario.Text == "")
            {
                ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                "swalPadrao('Atenção!', 'Preencha com o seu e-mail o primeiro campo.', 'warning')", true);
                return;
            }
            else
            {
                UsuariosInfo usuario = new UsuariosDAL().ConsultaAcesso(txtUsuario.Text);
                if (usuario == null)
                {
                    ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                    "swalPadrao('Atenção!', 'E-mail não cadastrado', 'warning')", true);
                    return;
                }
                else
                {
                    SessaoUsuario.NomeUsuario = usuario.Nome;
                    SessaoUsuario.EmailUsuario = usuario.Email;
                    strUsuarioBanco = usuario.UsrBanco;
                }
            }

            DataTable dt = new UsuariosDAL().GerarSenha();
            string pNovaSenha = dt.Rows[0]["NOVA_SENHA"].ToString();

            Security sec = new Security();
            string pSenhaNovaCryp = sec.EncryptString(pNovaSenha);

            new UsuariosDAL().AlterarSenhaEsqueci(txtUsuario.Text, pSenhaNovaCryp);

            string strAssunto = "Portal Siga - Redefinir Senha";

            string strHTML = "<br /><br />Você informou que esqueceu sua senha do Portal Siga.";
            strHTML += "<br />Uma nova senha foi gerada para você.";
            strHTML += "<br />Entre com a senha = <b>" + pNovaSenha + "</b>";
            strHTML += "<br />Efetue o login e faça a alteração em seguida.</td></tr>";
            strHTML += "<tr><td><br /><b>Não foi você que solicitou?</b>";
            strHTML += "<br /><b>Faça login e altere a sua senha.</b>";

            new EnvioEmail().EnviarEmail_RecuperaSenha(SessaoUsuario.EmailUsuario, strAssunto, SessaoUsuario.NomeUsuario, strHTML);

            ClientScript.RegisterClientScriptBlock(GetType(), "alert",
            "swalPadrao('Informação!', 'E-mail com recuperação de senha enviado com sucesso.', 'info')", true);
        }

        private bool ValidaLogin()
        {
            Validacao validador = new Validacao();
            if (!validador.ValidaTXT(this, txtUsuario, "Informe o e-mail como usuário")) return false;
            if (!validador.ValidaTXT(this, txtSenha, "Informe a senha")) return false;

            SessaoUsuario.LoginUsuario = txtUsuario.Text;
            SessaoUsuario.SenhaUsuario = txtSenha.Text;
            UsuariosInfo usuario = new UsuariosDAL().ConsultaAcesso(txtUsuario.Text);

            Security sec = new Security();
            string pSenhaCryp = sec.EncryptString(txtSenha.Text);

            if (usuario == null)
            {
                ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                "swalPadrao('Atenção!', 'E-mail não cadastrado.', 'warning')", true);
                return false;
            }
            else if (usuario.Senha == pSenhaCryp)
            {
                SessaoUsuario.NomeUsuario = usuario.Nome;
                SessaoUsuario.TrocarSenha = usuario.Troca.ToUpper();
                SessaoUsuario.PermissoesTelas = new ObjetosDAL().PaginasPorUsuario(txtUsuario.Text);

                if (usuario.Ativo.ToUpper() != "S")
                {
                    ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                    "swalPadrao('Atenção!', 'E-mail desativado.', 'warning')", true);
                    return false;
                }
                return true;
            }
            else
            {
                ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                "swalPadrao('Atenção!', 'Senha inválida', 'warning')", true);
                return false;
            }
        }

        private bool ValidarHCaptcha(string token)
        {
            string secretKey = Environment.GetEnvironmentVariable("HCAPTCHA_SECRET");
            string hcaptchaVerifyUrl = "https://hcaptcha.com/siteverify";

            try
            {
                using (WebClient client = new WebClient())
                {
                    var values = new NameValueCollection
                    {
                        { "secret", secretKey },
                        { "response", token }
                    };

                    byte[] responseBytes = client.UploadValues(hcaptchaVerifyUrl, "POST", values);
                    string responseString = System.Text.Encoding.UTF8.GetString(responseBytes);

                    var hCaptchaResponse = Newtonsoft.Json.JsonConvert.DeserializeObject<HCaptchaResponse>(responseString);
                    return hCaptchaResponse.Success;
                }
            }
            catch (Exception ex)
            {
                // Logar o erro para depuração
                Console.WriteLine("Erro na validação do hCaptcha: " + ex.Message);
                return false;
            }
        }
    }
}