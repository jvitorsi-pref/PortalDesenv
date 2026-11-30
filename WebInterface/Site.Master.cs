using System;

namespace WebInterface
{
    public partial class Site : System.Web.UI.MasterPage
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            string strConexao = System.Configuration.ConfigurationManager.AppSettings["OraConnectString"];
            if (strConexao.Contains("GEOORAT"))
            {
                imgLogo.Src = "https://siga.santoandre.sp.gov.br/Includes/Imagens/Logo_Siga_Nome_540x86_teste.png";
            }
            else
            {
                imgLogo.Src = "https://siga.santoandre.sp.gov.br/Includes/Imagens/Logo_Siga_Nome_540x86.png";
            }
        }
    }
}