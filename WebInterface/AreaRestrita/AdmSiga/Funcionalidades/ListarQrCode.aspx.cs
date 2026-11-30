using PortalSiga.OracleDAL.AreaRestrita.Funcionalidades;
using PortalSiga.WebControls;
using System;
using System.Data;
using System.Web;
using System.Web.UI;

namespace WebInterface.AreaRestrita.AdmSiga.Funcionalidades
{
    public partial class ListarQrCode : PageBase
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            // Define qual permissão é necessária para acessar essa página
            PermissaoNecessaria = "AdminSiga";

            if (!IsPostBack)
            {
                Pesquisar();
            }
        }
        private void Pesquisar()
        {
            DataTable dt = new FunQRCode().Listar();
            if (dt.Rows.Count > 0)
            {
                rptTabelaDados1.DataSource = dt;
                rptTabelaDados1.DataBind();
            }
            else
            {
                rptTabelaDados1.DataSource = null;
                rptTabelaDados1.DataBind();
                ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                "swalPadrao('Atenção!', 'Nenhum registro encontrado.', 'warning')", true);
            }
        }
        protected void btnTabelaDados1_Click(object sender, EventArgs e)
        {
            if (hfAcao1.Value == "ver")
            {
                string savePath = "https://siga.santoandre.sp.gov.br/QRCODE/" + hfIdRegistro1.Value; // + ".png";
                string _open = "window.open('" + savePath + "');";
                ScriptManager.RegisterStartupScript(this, GetType(), Guid.NewGuid().ToString(), _open, true);
            }

        }
    }
}