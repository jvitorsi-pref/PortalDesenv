using System;
using System.Data;
using PortalSiga.OracleDAL.AreaRestrita.Website;
using PortalSiga.WebControls;

namespace WebInterface
{
    public partial class Biblioteca : PageBase
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            int i = 1;
            string strBiblioteca = string.Empty;
            string strTema = string.Empty;
            DataTable dt = new BibliotecaDAL().Listar();

            strTema = dt.Rows[0]["NOM_TEMA"].ToString();

            strBiblioteca += "<p><a class='showSingle' style='color:#48a638;cursor:pointer;' target='" + i + "'><b>" + strTema;
            strBiblioteca += "</b></a><div id = 'div" + i + "' class='targetDiv'>";

            foreach (DataRow dr in dt.Rows)
            {
                if (strTema == dr["NOM_TEMA"].ToString())
                {
                    strBiblioteca += "<p style='margin-left:50px'><a class='linkhref' target='_blank' href = '" + dr["DSC_URL"].ToString();
                    strBiblioteca += "' title='" + dr["DSC_TITULO"].ToString() + "'>&#9679; " + dr["DSC_TITULO"].ToString() + "</a></p>";
                }
                else
                {
                    strTema = dr["NOM_TEMA"].ToString();
                    strBiblioteca += "</div></p><hr>";
                    i++;
                    strBiblioteca += "<p><a class='showSingle' style='color:#48a638;cursor:pointer;' target='" + i + "'><b>" + strTema;
                    strBiblioteca += "</b></a><div id = 'div" + i + "' class='targetDiv'>";
                    strBiblioteca += "<p style='margin-left:50px'><a class='linkhref' target='_blank' href = '" + dr["DSC_URL"].ToString();
                    strBiblioteca += "' title='" + dr["DSC_TITULO"].ToString() + "'>&#9679; " + dr["DSC_TITULO"].ToString() + "</a></p>";
                }
            }
            strBiblioteca += "</div></p><hr>";
            lblBiblioteca.Text = strBiblioteca;
        }
    }
}