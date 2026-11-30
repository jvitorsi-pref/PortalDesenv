using System.Collections.Generic;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using PortalSiga.WebControls;

namespace WebInterface.AreaRestrita.AdmSiga.Cursos
{
    // Mantém os rótulos como alternativa quando os scripts não estão disponíveis.
    internal static class AvisoCurso
    {
        public static void Exibir(Page pagina, string mensagem, bool erro, params Control[] alternativas)
        {
            Exibir(pagina, mensagem, erro ? "Erro!" : "Sucesso!", erro ? "error" : "success", alternativas);
        }

        // As labels servem de alternativa acessível se o SweetAlert não carregar.
        public static void Validar(Page pagina, List<string> mensagens, List<string> campos, params Label[] alternativas)
        {
            string script = "";
            foreach (Label label in alternativas)
            {
                label.Text = HttpUtility.HtmlEncode(string.Join(" • ", mensagens));
                if (!label.CssClass.Contains("erro")) label.CssClass += " erro";
                label.Attributes["role"] = "alert";
                label.Visible = true;
                script += "var e=document.getElementById('" + HttpUtility.JavaScriptStringEncode(label.ClientID) + "');if(e)e.style.display='none';";
            }
            new Validacao().DisparaMensagemErro(pagina, mensagens, campos);
            pagina.ClientScript.RegisterStartupScript(pagina.GetType(), "validacaoCursoFallback",
                "if(typeof Swal!=='undefined' && Swal.fire){" + script + "}", true);
        }

        public static void Atencao(Page pagina, string mensagem, params Control[] alternativas)
        {
            Exibir(pagina, mensagem, "Atenção!", "warning", alternativas);
        }

        private static void Exibir(Page pagina, string mensagem, string titulo, string tipo, Control[] alternativas)
        {
            string ids = "";
            foreach (Control label in alternativas)
            {
                if (label != null)
                    ids += "var e=document.getElementById('" + HttpUtility.JavaScriptStringEncode(label.ClientID) + "');if(e)e.style.display='none';";
            }
            string texto = HttpUtility.JavaScriptStringEncode(mensagem ?? "");
            string script = "if(typeof swalPadrao==='function' && typeof Swal!=='undefined'){" + ids +
                "swalPadrao('" + titulo + "','" + texto + "','" + tipo + "');}";
            pagina.ClientScript.RegisterStartupScript(pagina.GetType(), "avisoCurso", script, true);
        }
    }
}
