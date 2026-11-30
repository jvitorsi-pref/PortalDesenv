using PortalSiga.WebControls;
using System;

namespace WebInterface.AreaRestrita.Educacao.Relatorios
{
    public partial class RelatorioCrecheSubvencionada : PageBase
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            // Define qual permissão é necessária para acessar essa página
            PermissaoNecessaria = "Educacao";
            //Botão Voltar
            BotaoVoltar.Click += BotaoVoltar_Click;

            if (!IsPostBack)
            {
            }
        }
        protected void BotaoVoltar_Click(object sender, EventArgs e)
        {
            if (divListar.Visible)
            {
                Response.Redirect("~/AreaRestrita/Educacao/Relatorios/MenuRelatoriosEducacao.aspx");
            }
        }
    }
}