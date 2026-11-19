using System;
using PortalSiga.WebControls;
namespace WebInterface.AreaRestrita.AdmSiga.Cursos
{
    // Compatibilidade com favoritos da v9: o envio só existe dentro de Gerenciar Presença.
    public partial class LembreteCurso : PageBase
    {
        protected void Page_Init(object sender, EventArgs e)
        {
            PermissaoNecessaria = "AdminSiga";
        }
        protected void Page_Load(object sender, EventArgs e)
        {
            Response.Redirect("~/AreaRestrita/AdmSiga/Cursos/GerenciarPresencas.aspx", false);
            Context.ApplicationInstance.CompleteRequest();
        }
    }
}
