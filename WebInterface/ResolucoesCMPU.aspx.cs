using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace WebInterface
{
    public partial class ResolucoesCMPU : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            lblFrame.Text = "<iframe src='https://sigamapa.santoandre.sp.gov.br/Restrito/index_Pagina_Validacao.aspx?id="
                        + "siga_pla_resolucoes_cmpu" + "' style='border:none;width:100%;min-height:900px;'></iframe>";
        }
    }
}