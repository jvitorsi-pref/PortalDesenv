using System;
using System.Data;
using System.Net;
using PortalSiga.OracleDAL.AreaRestrita.Website;
using PortalSiga.WebControls;

namespace WebInterface
{
    public partial class Noticia : PageBase
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            txtID.Text = Request.QueryString.Get("pID");//Session["pID"].ToString();// 
            ExibeNoticia();
            ListaDeNoticias();
        }
        private void ListaDeNoticias()
        {
            string strUltimasNoticias = string.Empty;
            DataTable dt2 = new NoticiasDAL().ListarNoticias();
            foreach (DataRow dr in dt2.Rows)
            {
                strUltimasNoticias += "<p class='Texto12'><a class='linkhref' href = 'Noticia.aspx?pID=" + dr["ID"].ToString() + "' title='Mapa Comparativo'>" + dr["DSC_TITULO"].ToString() + "</a></p>";
            }
            lblUltimasNoticias.Text = strUltimasNoticias;
        }
        private void ExibeNoticia()
        {
            string strNoticia = string.Empty;
            string pID = txtID.Text;

            if(pID == string.Empty)
            {
                DataTable dt = new NoticiasDAL().ListarNoticias();
                pID = dt.Rows[0]["ID"].ToString();
            }
            else
            {
                new NoticiasDAL().Contador(pID);
            }

            DataTable dt1 = new NoticiasDAL().SelecionarNoticia(pID);
            foreach (DataRow dr in dt1.Rows)
            {
                strNoticia += "<h2 style='color:#045127'>" + dr["DSC_TITULO"].ToString() + "</h2>";
                //strNoticia += "<p class='Texto14Gray'><img src='Includes/Icones/ico-user-noticia-24x24.png' alt='' /> " + dr["USR_CRIACAO"].ToString();
                //strNoticia += " - <img src='Includes/Icones/ico-clock-noticia-24x24.png' alt='' /> " + dr["DTA_CRIACAO"].ToString();
                strNoticia += "<p class='Texto14Gray'><img src='Includes/Icones/ico-clock-noticia-24x24.png' alt='' /> " + dr["DTA_NOTICIA"].ToString();

                if (dr["NOM_TEMA"].ToString() == "")
                {
                    strNoticia += "&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;<img src='Includes/Icones/ico-folder-noticia-24x24.png' alt='' /> Sem categoria";//</p>";
                }
                else
                {
                    strNoticia += "&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;<img src='Includes/Icones/ico-folder-noticia-24x24.png' alt='' /> " + dr["NOM_TEMA"].ToString();// + "</p>";
                }

                strNoticia += "&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;<img src='Includes/Icones/ico-eye-noticia-24x24.png' alt='' /> " + dr["NUM_ACESSO"].ToString() + "</p>";

                string pHTML = "D://SITES//PORTAL//ARQUIVOS//NOTICIAS//" + dr["DSC_URL"].ToString();
                strNoticia += Converter(pHTML);
                //strNoticia += "<iframe class='iframeNoticia' src='ARQUIVOS/NOTICIAS/" + dr["DSC_URL"].ToString() + "'></iframe>";

                strNoticia += "<p class='Texto12'><b>TAGS:</b> " + dr["DSC_TAGS"].ToString().Replace(";", "; ") + "</p>";
            }
            lblNoticia.Text = strNoticia;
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
  