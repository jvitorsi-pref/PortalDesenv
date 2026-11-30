using PortalSiga.WebControls;
using System;
using System.Web.Security;

namespace WebInterface.AreaRestrita
{
    public partial class Portal : System.Web.UI.MasterPage
    {
        protected void Page_Init(object sender, EventArgs e)
        {
            string urlAtual = Request.AppRelativeCurrentExecutionFilePath.ToLower();
            if (!urlAtual.EndsWith("/login.aspx") &&
                !urlAtual.Contains("/webservice/dadosloterestrito"))
            {
                if (string.IsNullOrEmpty(SessaoUsuario.LoginUsuario))
                {
                    FormsAuthentication.SignOut();
                    Response.Redirect("~/AreaRestrita/Login.aspx");
                    return;
                }
            }
        }
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                string strConexao = System.Configuration.ConfigurationManager.AppSettings["OraConnectString"];
                if (strConexao.Contains("GEOORAT"))
                {
                    imgLogoR.Src = "https://siga.santoandre.sp.gov.br/Includes/Imagens/Logo_Siga_Nome_540x86_teste.png";
                }
                else
                {
                    imgLogoR.Src = "https://siga.santoandre.sp.gov.br/Includes/Imagens/Logo_Siga_Nome_540x86.png";
                }
            }
        }
    }
}