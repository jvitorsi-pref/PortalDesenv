using System;
using System.IO;
using System.Web;
using PortalSiga.WebControls;

namespace WebInterface.AreaRestrita.SigaApp
{
    public partial class MenuSigaApp : PageBase
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            // Define qual permissão é necessária para acessar essa página
            PermissaoNecessaria = "MapaSigaApp";

            // Se a requisição vier com ?baixar=apk, entrega o arquivo direto via GET
            if (!IsPostBack && Request.QueryString["baixar"] == "apk")
            {
                BaixarApkSigaRotas();
            }
        }

        private void BaixarApkSigaRotas()
        {
            string caminhoArquivo = Server.MapPath("~/APKS/SigaRotas/SIGA-APP-SantoAndre.apk");
            if (!File.Exists(caminhoArquivo))
            {
                caminhoArquivo = @"D:\Sites\PORTAL\APKS\SigaRotas\SIGA-APP-SantoAndre.apk";
            }

            if (File.Exists(caminhoArquivo))
            {
                FileInfo arquivo = new FileInfo(caminhoArquivo);

                Response.Clear();
                Response.ClearHeaders();
                Response.ClearContent();
                Response.Buffer = false; // Envia os 70 MB em fluxo direto sem estourar a memória

                Response.ContentType = "application/vnd.android.package-archive";
                Response.AddHeader("Content-Disposition", "attachment; filename=\"SIGA-APP-SantoAndre.apk\"");
                Response.AddHeader("Content-Length", arquivo.Length.ToString());

                Response.Cache.SetCacheability(HttpCacheability.NoCache);
                Response.Cache.SetNoStore();

                Response.TransmitFile(arquivo.FullName);
                Response.Flush();

                Response.SuppressContent = true;
                HttpContext.Current.ApplicationInstance.CompleteRequest();
            }
            else
            {
                ClientScript.RegisterStartupScript(this.GetType(), "apkNaoEncontrado", "alert('Arquivo do aplicativo não encontrado no servidor.');", true);
            }
        }
    }
}