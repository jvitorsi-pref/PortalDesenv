using System;
using System.Web;
using System.Web.Routing;

namespace WebInterface
{
    public class Global : System.Web.HttpApplication
    {

        protected void Application_Start(object sender, EventArgs e)
        {
            RegisterRoutes(RouteTable.Routes);
        }

        protected void Session_Start(object sender, EventArgs e)
        {

        }

        protected void Application_BeginRequest(object sender, EventArgs e)
        {
            string host = HttpContext.Current.Request.Url.Host;

            if (host == "e-geo.santoandre.sp.gov.br") // Substitua pelo domínio do site que deve abrir uma página específica
            {
                Response.Redirect("~/Direcionamento.aspx");
            }
        }

        protected void Application_AuthenticateRequest(object sender, EventArgs e)
        {

        }

        protected void Application_Error(object sender, EventArgs e)
        {

        }

        protected void Session_End(object sender, EventArgs e)
        {

        }

        protected void Application_End(object sender, EventArgs e)
        {

        }

        public static void RegisterRoutes(RouteCollection routes)
        {
            routes.MapPageRoute("AvaliacaoPortal", "AvaliacaoPortal", "~/AvaliacaoPortal.aspx");
            routes.MapPageRoute("AvaliacaoQGIS", "AvaliacaoQGIS", "~/AvaliacaoQGIS.aspx");
            routes.MapPageRoute("BairrosOficiais", "BairrosOficiais", "~/BairrosOficiais.aspx");
            routes.MapPageRoute("Biblioteca", "Biblioteca", "~/Biblioteca.aspx");
            routes.MapPageRoute("Catalogo", "Catalogo", "~/Catalogo.aspx");
            routes.MapPageRoute("ConfirmacaoMatricula", "ConfirmacaoMatricula", "~/ConfirmacaoMatricula.aspx");
            routes.MapPageRoute("DadosLotePublico", "DadosLotePublico", "~/DadosLotePublico.aspx");

            routes.MapPageRoute("Default", "Default", "~/Default.aspx");
            routes.MapPageRoute("Direcionamento", "Direcionamento", "~/Direcionamento.aspx");

            routes.MapPageRoute("EnderecoDigital", "EnderecoDigital", "~/EnderecoDigital.aspx");
            routes.MapPageRoute("Equipe", "Equipe", "~/Equipe.aspx");
            routes.MapPageRoute("Estagio", "Estagio", "~/Estagio.aspx");
            routes.MapPageRoute("FaleConosco", "FaleConosco", "~/FaleConosco.aspx");
            routes.MapPageRoute("Glossario", "Glossario", "~/Glossario.aspx");
            routes.MapPageRoute("Indicadores", "Indicadores", "~/Indicadores.aspx");
            routes.MapPageRoute("Inscricao", "Inscricao", "~/Inscricao.aspx");
            routes.MapPageRoute("Noticia", "Noticia", "~/Noticia.aspx");
            routes.MapPageRoute("PaginaMetadados", "PaginaMetadados", "~/PaginaMetadados.aspx");
            routes.MapPageRoute("PainelIndicadores", "PainelIndicadores", "~/PainelIndicadores.aspx");
            routes.MapPageRoute("Perguntas", "Perguntas", "~/Perguntas.aspx");
            routes.MapPageRoute("PoliticaCookies", "PoliticaCookies", "~/PoliticaCookies.aspx");
            routes.MapPageRoute("Projetos", "Projetos", "~/Projetos.aspx");
            routes.MapPageRoute("Sobre", "Sobre", "~/Sobre.aspx");
            routes.MapPageRoute("SobreProjetos", "SobreProjetos", "~/SobreProjetos.aspx");
            routes.MapPageRoute("TermosUso", "TermosUso", "~/TermosUso.aspx");
            routes.MapPageRoute("Tutorial", "Tutorial", "~/Tutorial.aspx");
            routes.MapPageRoute("TutorialVideo", "TutorialVideo", "~/TutorialVideo.aspx");

            // Adicione mais rotas conforme necessário
            routes.MapPageRoute("ResolucoesCMPU", "ResolucoesCMPU", "~/ResolucoesCMPU.aspx");
        }

    }
}