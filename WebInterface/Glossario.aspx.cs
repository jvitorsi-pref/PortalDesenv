using System;
using System.Data;
using PortalSiga.OracleDAL.AreaRestrita.Website;
using PortalSiga.WebControls;

namespace WebInterface
{
    public partial class Glossario : PageBase
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            int numLinhaColunas = 0;
            int numTotalLinhas = 0;

            int numLinha = 0;
            int i = 1;
            string strGlossario = string.Empty;
            DataTable dt = new GlossarioDAL().Listar();

            foreach (DataRow dr in dt.Rows)
            {
                if (dr["IND_DESTAQUE"].ToString() == "SIM")
                {
                    numTotalLinhas++;
                }
            }
            numLinhaColunas = numTotalLinhas / 4;

            foreach (DataRow dr in dt.Rows)
            {
                if (dr["IND_DESTAQUE"].ToString() == "SIM")
                {
                    if(numLinha == 0)
                    {
                        strGlossario += "<div class='col-25'><div class='buttons'>";
                    }

                    if (numLinha >= 0 && numLinha <= (numLinhaColunas + 1))
                    {
                        strGlossario += "<p><a class='showSingle' style='color:#48a638;cursor:pointer;' target='" + i + "'><b>" + dr["DSC_TITULO"].ToString();
                        strGlossario += "</b></a><div id = 'div" + i + "' class='targetDiv' style='color:darkslategrey'>";
                        strGlossario += dr["DSC_DESCRICAO"].ToString() + "</div></p><hr>";
                        
                    }

                    if (numLinha == (numLinhaColunas + 2))
                    {
                        strGlossario += "</div></div>";
                        strGlossario += "<div class='col-25'><div class='buttons'>";
                    }

                    if (numLinha >= (numLinhaColunas + 2) && numLinha <= ((numLinhaColunas * 2) + 1))
                    {
                        strGlossario += "<p><a class='showSingle' style='color:#48a638;cursor:pointer;' target='" + i + "'><b>" + dr["DSC_TITULO"].ToString();
                        strGlossario += "</b></a><div id = 'div" + i + "' class='targetDiv' style='color:darkslategrey'>";
                        strGlossario += dr["DSC_DESCRICAO"].ToString() + "</div></p><hr>";
                    }

                    if (numLinha == ((numLinhaColunas * 2) + 2))
                    {
                        strGlossario += "</div></div>";
                        strGlossario += "<div class='col-25'><div class='buttons'>";
                    }

                    if (numLinha >= ((numLinhaColunas * 2) + 2) && numLinha <= ((numLinhaColunas * 3) + 1))
                    {
                        strGlossario += "<p><a class='showSingle' style='color:#48a638;cursor:pointer;' target='" + i + "'><b>" + dr["DSC_TITULO"].ToString();
                        strGlossario += "</b></a><div id = 'div" + i + "' class='targetDiv' style='color:darkslategrey'>";
                        strGlossario += dr["DSC_DESCRICAO"].ToString() + "</div></p><hr>";
                    }

                    if (numLinha == ((numLinhaColunas * 3) + 2))
                    {
                        strGlossario += "</div></div>";
                        strGlossario += "<div class='col-25'><div class='buttons'>";
                    }

                    if (numLinha >= ((numLinhaColunas * 3) + 2))
                    {
                        strGlossario += "<p><a class='showSingle' style='color:#48a638;cursor:pointer;' target='" + i + "'><b>" + dr["DSC_TITULO"].ToString();
                        strGlossario += "</b></a><div id = 'div" + i + "' class='targetDiv' style='color:darkslategrey'>";
                        strGlossario += dr["DSC_DESCRICAO"].ToString() + "</div></p><hr>";
                    }
                    numLinha++;
                    i++;
                }
            }

            strGlossario += "</div></div>";
            lblGlossario.Text = strGlossario;
        }
    }
}