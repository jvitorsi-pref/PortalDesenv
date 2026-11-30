using PortalSiga.WebControls;
using System;
using System.Net;

namespace WebInterface
{
    public partial class Projetos : PageBase
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            txtProjeto.Text = Request.QueryString.Get("proj");
            ExibeProjeto();
        }
        private void ExibeProjeto()
        {
            string pHTML = "D://SITES//PORTAL//ARQUIVOS//PROJETOS//";

            if (txtProjeto.Text == "Academicos")
            {
                pHTML = pHTML + "Academicos.html";
                lblProjeto.Text = Converter(pHTML);
            }
            else if (txtProjeto.Text == "DicionarioRuas")
            {
                pHTML = pHTML + "DicionarioRuas.html";
                lblProjeto.Text = Converter(pHTML);
            }
            else if (txtProjeto.Text == "EstudoFotov")
            {
                pHTML = pHTML + "EstudoFotov.html";
                lblProjeto.Text = Converter(pHTML);
            }
            else if (txtProjeto.Text == "GeoBim")
            {
                pHTML = pHTML + "GeoBim.html";
                lblProjeto.Text = Converter(pHTML);
            }
            else if (txtProjeto.Text == "INDE")
            {
                pHTML = pHTML + "INDE.html";
                lblProjeto.Text = Converter(pHTML);
            }
            else if (txtProjeto.Text == "ParquePedroso")
            {
                pHTML = pHTML + "UC_ParquePedroso.html";
                lblProjeto.Text = Converter(pHTML);
            }
            else if (txtProjeto.Text == "MonitDemogr")
            {
                pHTML = pHTML + "MonitDemogr.html";
                lblProjeto.Text = Converter(pHTML);
            }
            else if (txtProjeto.Text == "Observatorio")
            {
                pHTML = pHTML + "Observatorio.html";
                lblProjeto.Text = Converter(pHTML);
            }
        }
        private string Converter(string pHTML)
        {
            using (WebClient client = new WebClient())
            {
                string strhtml = client.DownloadString(pHTML);
                return strhtml;
            }
        }
    }
}