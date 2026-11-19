using System;
using System.Globalization;
using System.Text;
using System.Web;

namespace WebInterface.AreaRestrita.AdmSiga.Cursos
{
    // Somente HTML: não cria cliente SMTP nem altera PortalSiga.WebControls.EnvioEmail.
    // O Corpo é usado por lembrete e espera (o helper acrescenta cabeçalho/rodapé).
    // O Completo reproduz o mesmo envelope quando o certificado exige PDF anexo.
    internal static class ModeloEmailCurso
    {
        public const string LogoSiga = "https://siga.santoandre.sp.gov.br/Includes/Imagens/Logo_Siga_Nome_540x86.png";
        public const string LogoPrefeitura = "https://siga.santoandre.sp.gov.br/Includes/Imagens/imgPSA.png";

        private static string Escapar(string valor)
        {
            return HttpUtility.HtmlEncode(valor ?? "");
        }

        public static string Corpo(string nome, string mensagem)
        {
            string n = Escapar(nome);
            string texto = Escapar(mensagem).Replace("\r\n", "<br />").Replace("\n", "<br />").Replace("\r", "<br />");
            return "<br /><br />Prezado(a) " + n + ",<br /><br />" + texto +
                "<br /><br /><span style='color:blue'><b>Equipe Siga</b></span>" +
                "<br />Gerência de Geoinformação<br />Secretaria de Inovação e Tecnologia" +
                "<br />Prefeitura Municipal de Santo André" +
                "<br /><br /><img src='" + LogoPrefeitura + "' alt='Prefeitura Municipal de Santo André'" +
                " style='max-width:217px;height:auto;border:0' />";
        }

        public static string Completo(string nome, string mensagem)
        {
            string data = DateTime.Today.ToString("dd 'de' MMMM 'de' yyyy", CultureInfo.GetCultureInfo("pt-BR"));
            StringBuilder html = new StringBuilder();
            html.Append("<table class='tabela' id='Table1' cellspacing='1' cellpadding='1' align='center' border='0' width='70%'>");
            html.Append("<tr><td><img src='").Append(LogoSiga).Append("' alt='SIGA' /></td></tr>");
            html.Append("<tr><td align='right'><br /><br /><b style='font-size:small;'>Santo André, ")
                .Append(Escapar(data)).Append("</b></td></tr>");
            html.Append("<tr><td align='left'><br />Sr(a). ").Append(Escapar(nome))
                .Append(Corpo(nome, mensagem)).Append("<br /><br />Atenciosamente,</td></tr>");
            html.Append("<tr><td align='center'><b><br />SIGA<br />Sistema de Informações Geográficas Andreense</b>");
            html.Append("<br /><br /><b style='font-size:small;color:Red;'>*** Favor não responder esse e-mail. ***</b></td></tr></table>");
            return html.ToString();
        }
    }
}
