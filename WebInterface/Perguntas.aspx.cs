using System;
using System.Data;
using System.Net;
using PortalSiga.OracleDAL.AreaRestrita.Website;
using PortalSiga.WebControls;

namespace WebInterface
{
    public partial class Perguntas : PageBase
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            int i = 1;
            string strPerguntas = string.Empty;
            DataTable dt = new PerguntasDAL().Listar();

            foreach (DataRow dr in dt.Rows)
            {
                if (dr["IND_DESTAQUE"].ToString() == "SIM")
                {
                    strPerguntas += "<p><a class='showSingle' style='color:#48a638;cursor:pointer;' target='" + i + "'><b>" + dr["DSC_TITULO"].ToString();
                    strPerguntas += "</b></a><div id = 'div" + i + "' class='targetDiv'>";

                    string pHTML = "D://SITES//PORTAL//ARQUIVOS//PERGUNTAS//" + dr["DSC_URL"].ToString();
                    strPerguntas += Converter(pHTML);
                    //strPerguntas += "<iframe class='iframeNoticia' src='Arquivos/Perguntas/" + dr["DSC_URL"].ToString() + "'></iframe>";

                    strPerguntas += "</div></p><hr>";

                    i++;
                }
            }
            lblPerguntas.Text = strPerguntas;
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