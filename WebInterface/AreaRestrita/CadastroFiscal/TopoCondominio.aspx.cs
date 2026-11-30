using PortalSiga.WebControls;
using System;

namespace WebInterface.AreaRestrita.CadastroFiscal
{
    public partial class TopoCondominio : PageBase
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            // Define qual permissão é necessária para acessar essa página
            PermissaoNecessaria = "CadastroFiscal";
            //Botão Voltar
            BotaoVoltar.Click += BotaoVoltar_Click;

            if (!IsPostBack)
            {
            }
        }
        protected void BotaoVoltar_Click(object sender, EventArgs e)
        {
            Response.Redirect("~/AreaRestrita/MenuCadastroFiscal.aspx");
        }
        protected void btnGravar_Click(object sender, EventArgs e)
        {

        }
    }
}