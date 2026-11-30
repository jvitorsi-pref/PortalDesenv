using System;
using System.Collections.Generic;
using System.Net;
using System.Net.Mail;
using System.Web;

namespace PortalSiga.WebControls
{
    public class EnvioEmail
    {
        /// ///E-MAIL RECUPERAR SENHA/// ///
        public void EnviarEmail_RecuperaSenha(string sEmailTo, string sAssunto, string sNomeUsuario, string strMsg)
        {
            string strHTML = string.Empty;
            string strMes = string.Empty;
            string strData = string.Empty;
            strMes = WebUtil.MontaMesExtenso(Convert.ToInt16(DateTime.Today.ToString("MM")));
            strData = DateTime.Today.ToString("dd") + " de " + strMes + " de " + DateTime.Today.ToString("yyyy");

            strHTML = "<table class='tabela' id='Table1' cellspacing='1' cellpadding='1' align='center' border='0' width='70%'>";

            strHTML += "<tr><td align='right'><b style='font-size:small;'>Santo André, " + strData + "</b></td></tr><br />";
            strHTML += "<tr><td><br />Sr(a). " + new FuncoesGenericas().PrimeiraMaiuscula(sNomeUsuario);

            strHTML += strMsg;

            strHTML += "<br /><br />Atenciosamente,</td></tr>";
            strHTML += "<br /><tr><td align=center><b><br />SIGA<br />Sistema de Informações Geográficas Andreense</b>";
            strHTML += "<br /><br /><b style='font-size:small; color: Red;'>*** Favor não responder esse e-mail. ***</b></td></tr></table>";

            string strResults = "";
            MailMessage mailMsg = new MailMessage();
            try
            {
                // Configuração do cliente SMTP
                SmtpClient clienteSmtp = new SmtpClient("webmail.santoandre.sp.gov.br", 587); // Utilize o SMTP e porta do seu provedor
                clienteSmtp.Credentials = new NetworkCredential("siga@santoandre.sp.gov.br", new Security().DecryptString(System.Configuration.ConfigurationManager.AppSettings["PWDSiga"].ToString()));
                clienteSmtp.EnableSsl = true; // Habilitar SSL dependendo do provedor

                // Configuração da mensagem de e-mail
                MailMessage mensagemEmail = new MailMessage();
                mensagemEmail.From = new MailAddress("siga@santoandre.sp.gov.br");
                mensagemEmail.To.Add(sEmailTo);
                mensagemEmail.Subject = sAssunto;
                mensagemEmail.Body = strHTML;
                mensagemEmail.IsBodyHtml = true; // Defina como true se o corpo do e-mail for HTML

                // Envio do e-mail
                clienteSmtp.Send(mensagemEmail);
            }
            catch (Exception erro)
            {
                strResults = erro.ToString();
            }
            finally
            {
                mailMsg = null;
            }
        }
        
        /// ///E-MAIL COPIA/// ///
        public void EnviarEmail_CopiaGeo(string sEmailTo, string sAssunto, string sNomeUsuario, string strMsg)
        {
            string strHTML = string.Empty;
            string strMes = string.Empty;
            string strData = string.Empty;
            strMes = WebUtil.MontaMesExtenso(Convert.ToInt16(DateTime.Today.ToString("MM")));
            strData = DateTime.Today.ToString("dd") + " de " + strMes + " de " + DateTime.Today.ToString("yyyy");

            strHTML = "<table class='tabela' id='Table1' cellspacing='1' cellpadding='1' align='center' border='0' width='70%'>";
            strHTML += "<tr><td><img src='https://siga.santoandre.sp.gov.br/Includes/Imagens/Logo_Siga_Nome_540x86.png' alt='' /></td></tr>";

            strHTML += "<tr><td align='right'><br /><br /><b style='font-size:small;'>Santo André, " + strData + "</b></td></tr><br />";
            strHTML += "<tr><td align='left'><br />Sr(a). " + new FuncoesGenericas().PrimeiraMaiuscula(sNomeUsuario);

            strHTML += strMsg;

            strHTML += "<br /><br />Atenciosamente,</td></tr>";
            strHTML += "<br /><tr><td align='center'><b><br />SIGA<br />Sistema de Informações Geográficas Andreense</b>";
            strHTML += "<br /><br /><b style='font-size:small; color: Red;'>*** Favor não responder esse e-mail. ***</b></td></tr></table>";

            string strResults = "";
            MailMessage mailMsg = new MailMessage();
            try
            {
                // Configuração do cliente SMTP
                SmtpClient clienteSmtp = new SmtpClient("webmail.santoandre.sp.gov.br", 587); // Utilize o SMTP e porta do seu provedor
                clienteSmtp.Credentials = new NetworkCredential("siga@santoandre.sp.gov.br", new Security().DecryptString(System.Configuration.ConfigurationManager.AppSettings["PWDSiga"].ToString()));
                clienteSmtp.EnableSsl = true; // Habilitar SSL dependendo do provedor

                // Configuração da mensagem de e-mail
                MailMessage mensagemEmail = new MailMessage();
                mensagemEmail.From = new MailAddress("siga@santoandre.sp.gov.br");
                mensagemEmail.To.Add(sEmailTo);
                mensagemEmail.CC.Add("geo@santoandre.sp.gov.br");
                mensagemEmail.Subject = sAssunto;
                mensagemEmail.Body = strHTML;
                mensagemEmail.IsBodyHtml = true; // Defina como true se o corpo do e-mail for HTML

                // Envio do e-mail
                clienteSmtp.Send(mensagemEmail);
            }
            catch (Exception erro)
            {
                strResults = erro.ToString();
            }
            finally
            {
                mailMsg = null;
            }
        }
        public void EnviarEmail_CopiaSiga(string sEmailTo, string sAssunto, string sNomeUsuario, string strMsg)
        {
            string strHTML = string.Empty;
            string strMes = string.Empty;
            string strData = string.Empty;
            strMes = WebUtil.MontaMesExtenso(Convert.ToInt16(DateTime.Today.ToString("MM")));
            strData = DateTime.Today.ToString("dd") + " de " + strMes + " de " + DateTime.Today.ToString("yyyy");

            strHTML = "<table class='tabela' id='Table1' cellspacing='1' cellpadding='1' align='center' border='0' width='70%'>";
            strHTML += "<tr><td><img src='https://siga.santoandre.sp.gov.br/Includes/Imagens/Logo_Siga_Nome_540x86.png' alt='' /></td></tr>";
            strHTML += "<tr><td align='right'><br /><br /><b style='font-size:small;'>Santo André, " + strData + "</b></td></tr><br />";
            strHTML += "<tr><td align='left'><br />Sr(a). " + new FuncoesGenericas().PrimeiraMaiuscula(sNomeUsuario);

            strHTML += strMsg;

            strHTML += "<br /><br />Atenciosamente,</td></tr>";
            strHTML += "<br /><tr><td align='center'><b><br />SIGA<br />Sistema de Informações Geográficas Andreense</b>";
            strHTML += "<br /><br /><b style='font-size:small; color: Red;'>*** Favor não responder esse e-mail. ***</b></td></tr></table>";

            string strResults = "";
            MailMessage mailMsg = new MailMessage();
            try
            {
                // Configuração do cliente SMTP
                SmtpClient clienteSmtp = new SmtpClient("webmail.santoandre.sp.gov.br", 587); // Utilize o SMTP e porta do seu provedor
                clienteSmtp.Credentials = new NetworkCredential("siga@santoandre.sp.gov.br", new Security().DecryptString(System.Configuration.ConfigurationManager.AppSettings["PWDSiga"].ToString()));
                clienteSmtp.EnableSsl = true; // Habilitar SSL dependendo do provedor

                // Configuração da mensagem de e-mail
                MailMessage mensagemEmail = new MailMessage();
                mensagemEmail.From = new MailAddress("siga@santoandre.sp.gov.br");
                mensagemEmail.To.Add(sEmailTo);
                mensagemEmail.CC.Add("geo@santoandre.sp.gov.br");
                mensagemEmail.Subject = sAssunto;
                mensagemEmail.Body = strHTML;
                mensagemEmail.IsBodyHtml = true; // Defina como true se o corpo do e-mail for HTML

                // Envio do e-mail
                clienteSmtp.Send(mensagemEmail);
            }
            catch (Exception erro)
            {
                strResults = erro.ToString();
            }
            finally
            {
                mailMsg = null;
            }
        }
        public void EnviarEmail_CopiaGgi(string sEmailTo, string sAssunto, string sNomeUsuario, string strMsg)
        {
            string strHTML = string.Empty;
            string strMes = string.Empty;
            string strData = string.Empty;
            strMes = WebUtil.MontaMesExtenso(Convert.ToInt16(DateTime.Today.ToString("MM")));
            strData = DateTime.Today.ToString("dd") + " de " + strMes + " de " + DateTime.Today.ToString("yyyy");

            strHTML = "<table class='tabela' id='Table1' cellspacing='1' cellpadding='1' align='center' border='0' width='70%'>";
            strHTML += "<tr><td><img src='https://siga.santoandre.sp.gov.br/Includes/Imagens/Logo_Siga_Nome_540x86.png' alt='' /></td></tr>";
            strHTML += "<tr><td align='right'><br /><br /><b style='font-size:small;'>Santo André, " + strData + "</b></td></tr><br />";
            strHTML += "<tr><td align='left'><br />Sr(a). " + sNomeUsuario;
            //strHTML += "<tr><td align='left'><br />Sr(a). " + new FuncoesGenericas().PrimeiraMaiuscula(sNomeUsuario);

            strHTML += strMsg;

            strHTML += "<br /><br />Atenciosamente,</td></tr>";
            strHTML += "<br /><tr><td align='center'><b><br />SIGA<br />Sistema de Informações Geográficas Andreense</b>";
            strHTML += "<br /><br /><b style='font-size:small; color: Red;'>*** Favor não responder esse e-mail. ***</b></td></tr></table>";

            string strResults = "";
            MailMessage mailMsg = new MailMessage();
            try
            {
                // Configuração do cliente SMTP
                SmtpClient clienteSmtp = new SmtpClient("webmail.santoandre.sp.gov.br", 587); // Utilize o SMTP e porta do seu provedor
                clienteSmtp.Credentials = new NetworkCredential("siga@santoandre.sp.gov.br", new Security().DecryptString(System.Configuration.ConfigurationManager.AppSettings["PWDSiga"].ToString()));
                clienteSmtp.EnableSsl = true; // Habilitar SSL dependendo do provedor

                // Configuração da mensagem de e-mail
                MailMessage mensagemEmail = new MailMessage();
                mensagemEmail.From = new MailAddress("siga@santoandre.sp.gov.br");
                mensagemEmail.To.Add(sEmailTo);
                mensagemEmail.CC.Add("ggi@santoandre.sp.gov.br");
                mensagemEmail.Subject = sAssunto;
                mensagemEmail.Body = strHTML;
                mensagemEmail.IsBodyHtml = true; // Defina como true se o corpo do e-mail for HTML

                // Envio do e-mail
                clienteSmtp.Send(mensagemEmail);
            }
            catch (Exception erro)
            {
                strResults = erro.ToString();
            }
            finally
            {
                mailMsg = null;
            }
        }

        /// ///E-MAIL/// ///
        public void Enviarmail(string sEmailTo, string sAssunto, string sNomeUsuario, string strMsg)
        {
            string strHTML = string.Empty;
            string strMes = string.Empty;
            string strData = string.Empty;
            strMes = WebUtil.MontaMesExtenso(Convert.ToInt16(DateTime.Today.ToString("MM")));
            strData = DateTime.Today.ToString("dd") + " de " + strMes + " de " + DateTime.Today.ToString("yyyy");

            strHTML = "<table class='tabela' id='Table1' cellspacing='1' cellpadding='1' align='center' border='0' width='70%'>";
            strHTML += "<tr><td><img src='https://siga.santoandre.sp.gov.br/Includes/Imagens/Logo_Siga_Nome_540x86.png' alt='' /></td></tr>";
            strHTML += "<tr><td align='right'><br /><br /><b style='font-size:small;'>Santo André, " + strData + "</b></td></tr><br />";
            strHTML += "<tr><td align='left'><br />Sr(a). " + sNomeUsuario;
            //strHTML += "<tr><td align='left'><br />Sr(a). " + new FuncoesGenericas().PrimeiraMaiuscula(sNomeUsuario);

            strHTML += strMsg;

            strHTML += "<br /><br />Atenciosamente,</td></tr>";
            strHTML += "<br /><tr><td align='center'><b><br />SIGA<br />Sistema de Informações Geográficas Andreense</b>";
            strHTML += "<br /><br /><b style='font-size:small; color: Red;'>*** Favor não responder esse e-mail. ***</b></td></tr></table>";

            string strResults = "";
            MailMessage mailMsg = new MailMessage();
            try
            {
                // Configuração do cliente SMTP
                SmtpClient clienteSmtp = new SmtpClient("webmail.santoandre.sp.gov.br", 587); // Utilize o SMTP e porta do seu provedor
                clienteSmtp.Credentials = new NetworkCredential("siga@santoandre.sp.gov.br", new Security().DecryptString(System.Configuration.ConfigurationManager.AppSettings["PWDSiga"].ToString()));
                clienteSmtp.EnableSsl = true; // Habilitar SSL dependendo do provedor

                // Configuração da mensagem de e-mail
                MailMessage mensagemEmail = new MailMessage();
                mensagemEmail.From = new MailAddress("siga@santoandre.sp.gov.br");
                mensagemEmail.To.Add(sEmailTo);
                mensagemEmail.Subject = sAssunto;
                mensagemEmail.Body = strHTML;
                mensagemEmail.IsBodyHtml = true; // Defina como true se o corpo do e-mail for HTML

                // Envio do e-mail
                clienteSmtp.Send(mensagemEmail);
            }
            catch (Exception erro)
            {
                strResults = erro.ToString();
            }
            finally
            {
                mailMsg = null;
            }
        }

        /// ///E-MAIL ENDERECO DIGITAL/// ///
        public void EnviarEmail_EndDigital(string sEmailTo, string sAssunto, string strHTML, List<Attachment> anexos)
        {
            string strResults = "";
            MailMessage mailMsg = new MailMessage();
            try
            {
                // Configuração do cliente SMTP
                SmtpClient clienteSmtp = new SmtpClient("webmail.santoandre.sp.gov.br", 587); // Utilize o SMTP e porta do seu provedor
                clienteSmtp.Credentials = new NetworkCredential("enderecodigital@santoandre.sp.gov.br", new Security().DecryptString(System.Configuration.ConfigurationManager.AppSettings["PWDEnderecoDigital"].ToString()));
                clienteSmtp.EnableSsl = true; // Habilitar SSL dependendo do provedor

                // Configuração da mensagem de e-mail
                MailMessage mensagemEmail = new MailMessage();
                mensagemEmail.From = new MailAddress("enderecodigital@santoandre.sp.gov.br");
                mensagemEmail.To.Add(sEmailTo);
                if (anexos != null && anexos.Count > 0)
                {
                    // Percorre a lista e adiciona cada anexo ao e-mail
                    foreach (Attachment anexo in anexos)
                    {
                        mensagemEmail.Attachments.Add(anexo);
                    }
                }
                mensagemEmail.Subject = sAssunto;
                mensagemEmail.Body = strHTML;
                mensagemEmail.IsBodyHtml = true; // Defina como true se o corpo do e-mail for HTML

                // Envio do e-mail
                clienteSmtp.Send(mensagemEmail);
            }
            catch (Exception erro)
            {
                strResults = erro.ToString();
            }
            finally
            {
                mailMsg = null;
            }
        }
        public void EnviarEmail_EndDigital_Copia(string sEmailTo, string sAssunto, string strHTML, List<Attachment> anexos)
        {
            string strResults = "";
            MailMessage mailMsg = new MailMessage();
            try
            {
                // Configuração do cliente SMTP
                SmtpClient clienteSmtp = new SmtpClient("webmail.santoandre.sp.gov.br", 587); // Utilize o SMTP e porta do seu provedor
                clienteSmtp.Credentials = new NetworkCredential("enderecodigital@santoandre.sp.gov.br", new Security().DecryptString(System.Configuration.ConfigurationManager.AppSettings["PWDEnderecoDigital"].ToString()));
                clienteSmtp.EnableSsl = true; // Habilitar SSL dependendo do provedor

                // Configuração da mensagem de e-mail
                MailMessage mensagemEmail = new MailMessage();
                mensagemEmail.From = new MailAddress("enderecodigital@santoandre.sp.gov.br");
                mensagemEmail.To.Add(sEmailTo);
                if (anexos != null && anexos.Count > 0)
                {
                    // Percorre a lista e adiciona cada anexo ao e-mail
                    foreach (Attachment anexo in anexos)
                    {
                        mensagemEmail.Attachments.Add(anexo);
                    }
                }
                mensagemEmail.CC.Add("geo@santoandre.sp.gov.br");
                mensagemEmail.Subject = sAssunto;
                mensagemEmail.Body = strHTML;
                mensagemEmail.IsBodyHtml = true; // Defina como true se o corpo do e-mail for HTML

                // Envio do e-mail
                clienteSmtp.Send(mensagemEmail);
            }
            catch (Exception erro)
            {
                strResults = erro.ToString();
            }
            finally
            {
                mailMsg = null;
            }
            
        }

        /// ///E-MAIL CONTATO SIGA/// ///
        public void EnviarmailContatoSiga(string sEmailUsuario, string sTpoRemetente, string sTelefoneUsuario, string sMensagemSobre, string sNomeUsuario, string strMsg, string sArquivoAnexo)
        {
            string strHTML = string.Empty;
            string strMes = string.Empty;
            string strData = string.Empty;
            strMes = WebUtil.MontaMesExtenso(Convert.ToInt16(DateTime.Today.ToString("MM")));
            strData = DateTime.Today.ToString("dd") + " de " + strMes + " de " + DateTime.Today.ToString("yyyy");

            strHTML = "<table class='tabela' id='Table1' cellspacing='1' cellpadding='1' align='center' border='0' width='70%'>";
            strHTML += "<tr><td><img src='https://siga.santoandre.sp.gov.br/Includes/Imagens/Logo_Siga_Nome_540x86.png' alt='' /></td></tr>";
            strHTML += "<tr><td align='right'><br /><br /><b style='font-size:small;'>Santo André, " + strData + "</b></td></tr><br />";
            strHTML += "<tr><td align='left'><br /><b>Nova mensagem para o Portal Siga de: </b>" + sNomeUsuario;
            strHTML += "<tr><td align='left'><br /><b>Enviado de: </b>" + sEmailUsuario;
            strHTML += "<tr><td align='left'><br /><b>Grupo: </b>" + sTpoRemetente;
            strHTML += "<tr><td align='left'><br /><b>Telefone: </b>" + sTelefoneUsuario;
            strHTML += "<tr><td align='left'><br /><b>Tema: </b>" + sMensagemSobre;
            strHTML += "<tr><td align='left'><br /><b>Mensagem: </b>";

            strHTML += strMsg;

            strHTML += "<tr><br />";
            strHTML += "<tr><td align='left'><br /><b>Fim da mensagem.</b>";
            strHTML += "<tr><td align='left'><br /><b>Arquivo Anexo? </b>" + sArquivoAnexo;

            strHTML += "<br /><br />Atenciosamente,</td></tr>";
            strHTML += "<br /><tr><td align=center><b><br />SIGA<br />Sistema de Informações Geográficas Andreense</b>";
            strHTML += "<br /><br /><b style='font-size:small; color: Red;'>*** Favor não responder esse e-mail. ***</b></td></tr></table>";

            string strResults = "";
            MailMessage mensagemEmail = new MailMessage();
            try
            {
                // Configuração do cliente SMTP
                SmtpClient clienteSmtp = new SmtpClient("webmail.santoandre.sp.gov.br", 587); // Utilize o SMTP e porta do seu provedor
                clienteSmtp.Credentials = new NetworkCredential("siga@santoandre.sp.gov.br", new Security().DecryptString(System.Configuration.ConfigurationManager.AppSettings["PWDSiga"].ToString()));
                clienteSmtp.EnableSsl = true; // Habilitar SSL dependendo do provedor

                // Configuração da mensagem de e-mail
                mensagemEmail.From = new MailAddress("siga@santoandre.sp.gov.br", "SIGA");
                mensagemEmail.To.Add(sEmailUsuario);
                mensagemEmail.CC.Add("geo@santoandre.sp.gov.br");
                mensagemEmail.Subject = "Nova Solicitação - SIGA - " + sMensagemSobre;
                mensagemEmail.Body = strHTML.ToString();
                mensagemEmail.IsBodyHtml = true; // Defina como true se o corpo do e-mail for HTML

                // Envio do e-mail
                clienteSmtp.Send(mensagemEmail);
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
                mensagemEmail = null;
            }
        }

        /// ///E-MAIL CONTATO SIGA TOKEN/// ///
        public void EnviarTokenContatoSiga(string sNomeUsuario, string sEmailUsuario, string strMsg)
        {
            string strHTML = string.Empty;
            string strMes = string.Empty;
            string strData = string.Empty;
            strMes = WebUtil.MontaMesExtenso(Convert.ToInt16(DateTime.Today.ToString("MM")));
            strData = DateTime.Today.ToString("dd") + " de " + strMes + " de " + DateTime.Today.ToString("yyyy");

            strHTML = "<table class='tabela' id='Table1' cellspacing='1' cellpadding='1' align='center' border='0' width='70%'>";

            strHTML += "<tr><td align='right'><b style='font-size:small;'>Santo André, " + strData + "</b></td></tr><br />";
            strHTML += "<tr><td><br />Sr(a). " + new FuncoesGenericas().PrimeiraMaiuscula(sNomeUsuario);

            strHTML += strMsg;

            strHTML += "<br /><br />Atenciosamente,</td></tr>";
            strHTML += "<br /><tr><td align=center><b><br />SIGA<br />Sistema de Informações Geográficas Andreense</b>";
            strHTML += "<br /><br /><b style='font-size:small; color: Red;'>*** Favor não responder esse e-mail. ***</b></td></tr></table>";

            string strResults = "";
            MailMessage mensagemEmail = new MailMessage();
            try
            {
                // Configuração do cliente SMTP
                SmtpClient clienteSmtp = new SmtpClient("webmail.santoandre.sp.gov.br", 587); // Utilize o SMTP e porta do seu provedor
                clienteSmtp.Credentials = new NetworkCredential("siga@santoandre.sp.gov.br", new Security().DecryptString(System.Configuration.ConfigurationManager.AppSettings["PWDSiga"].ToString()));
                clienteSmtp.EnableSsl = true; // Habilitar SSL dependendo do provedor

                // Configuração da mensagem de e-mail
                mensagemEmail.From = new MailAddress("siga@santoandre.sp.gov.br", "SIGA");
                mensagemEmail.To.Add(sEmailUsuario);
                mensagemEmail.Subject = "Portal Siga - Token";
                mensagemEmail.Body = strHTML.ToString();
                mensagemEmail.IsBodyHtml = true;

                // Envio do e-mail
                clienteSmtp.Send(mensagemEmail);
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
                mensagemEmail = null;
            }
        }






        /// ///E-MAIL COMUNICANDO ERRO PARA O GEO@SANTOANDRE.SP.GOV.BR/// ///
        public void EnviarmailErro_ParaGeo(string sEmailUsuario, string sNomeUsuario, string strMsgErro)
        {
            string strHTML = string.Empty;
            string strMes = string.Empty;
            string strData = string.Empty;
            strMes = WebUtil.MontaMesExtenso(Convert.ToInt16(DateTime.Today.ToString("MM")));
            strData = DateTime.Today.ToString("dd") + " de " + strMes + " de " + DateTime.Today.ToString("yyyy") + " às " + DateTime.Today.Hour;

            strHTML = "<table class='tabela' id='Table1' cellspacing='1' cellpadding='1' align='center' border='0' width='70%'>";
            strHTML += "<tr><td><img src='https://siga.santoandre.sp.gov.br/Includes/Imagens/Logo_Siga_Nome_540x86.png' /></td></tr>";
            strHTML += "<tr><td align='left'><br />";
            strHTML += "<br />Usuário que recebeu erro: " + sNomeUsuario;
            strHTML += "<br /><br />E-mail de contato do usuário: " + sEmailUsuario;
            strHTML += "<br /><br />Data e hora do erro: " + strData;
            strHTML += "<br /><br /><br />";

            strHTML += strMsgErro;

            strHTML += "<br /></td></tr></table>";

            string strResults = "";
            MailMessage mailMsg = new MailMessage();
            try
            {
                // Configuração do cliente SMTP
                SmtpClient clienteSmtp = new SmtpClient("webmail.santoandre.sp.gov.br", 587); // Utilize o SMTP e porta do seu provedor
                clienteSmtp.Credentials = new NetworkCredential("geo@santoandre.sp.gov.br", new Security().DecryptString(System.Configuration.ConfigurationManager.AppSettings["PWDGeo"].ToString()));
                clienteSmtp.EnableSsl = true; // Habilitar SSL dependendo do provedor

                // Configuração da mensagem de e-mail
                MailMessage mensagemEmail = new MailMessage();
                mensagemEmail.From = new MailAddress("geo@santoandre.sp.gov.br");
                mensagemEmail.To.Add("geo@santoandre.sp.gov.br");
                mensagemEmail.Subject = "Erro na página em execução";
                mensagemEmail.Body = strHTML;
                mensagemEmail.IsBodyHtml = true; // Defina como true se o corpo do e-mail for HTML

                // Envio do e-mail
                clienteSmtp.Send(mensagemEmail);
            }
            catch (Exception erro)
            {
                strResults = erro.ToString();
            }
            finally
            {
                mailMsg = null;
            }
        }

        /// ///E-MAIL TESTE/// ///
        public void EnviarEmail_Teste(string sEmailUsuario, string sAssunto, string sNomeUsuario, string strMsg)
        {
            string strHTML = string.Empty;
            string strMes = string.Empty;
            string strData = string.Empty;
            strMes = WebUtil.MontaMesExtenso(Convert.ToInt16(DateTime.Today.ToString("MM")));
            strData = DateTime.Today.ToString("dd") + " de " + strMes + " de " + DateTime.Today.ToString("yyyy");

            strHTML = "<table class='tabela' id='Table1' cellspacing='1' cellpadding='1' align='center' border='0' width='70%'>";
            strHTML += "<tr><td><img src='https://siga.santoandre.sp.gov.br/Includes/Imagens/Logo_Siga_Nome_540x86.png' alt='' /></td></tr>";
            strHTML += "<tr><td align='right'><br /><br /><b style='font-size:small;'>Santo André, " + strData + "</b></td></tr><br />";
            strHTML += "<tr><td align='left'><br />Sr(a). " + sNomeUsuario;
            //strHTML += "<tr><td align='left'><br />Sr(a). " + new FuncoesGenericas().PrimeiraMaiuscula(sNomeUsuario);

            strHTML += strMsg;

            strHTML += "<br /><br />Atenciosamente,</td></tr>";
            strHTML += "<br /><tr><td align='center'><b><br />SIGA<br />Sistema de Informações Geográficas Andreense</b>";
            strHTML += "<br /><br /><b style='font-size:small; color: Red;'>*** Favor não responder esse e-mail. ***</b></td></tr></table>";

            string strResults = "";
            MailMessage mailMsg = new MailMessage();
            try
            {
                // Configuração do cliente SMTP
                SmtpClient clienteSmtp = new SmtpClient("webmail.santoandre.sp.gov.br", 587); // Utilize o SMTP e porta do seu provedor
                clienteSmtp.Credentials = new NetworkCredential("geo@santoandre.sp.gov.br", new Security().DecryptString(System.Configuration.ConfigurationManager.AppSettings["PWDGeo"].ToString()));
                clienteSmtp.EnableSsl = true; // Habilitar SSL dependendo do provedor

                // Configuração da mensagem de e-mail
                MailMessage mensagemEmail = new MailMessage();
                mensagemEmail.From = new MailAddress("geo@santoandre.sp.gov.br");
                mensagemEmail.To.Add(SessaoUsuario.LoginUsuario);
                mensagemEmail.Subject = "Teste envio email";
                mensagemEmail.Body = strHTML;
                mensagemEmail.IsBodyHtml = true; // Defina como true se o corpo do e-mail for HTML

                // Envio do e-mail
                clienteSmtp.Send(mensagemEmail);
            }
            catch (Exception erro)
            {
                strResults = erro.ToString();
            }
            finally
            {
                mailMsg = null;
            }
        }

    }
}