using System;
using PortalSiga.WebControls;
namespace WebInterface.AreaRestrita.AdmSiga.Cursos
{
    public partial class InscricaoCurso : PageBase
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            Response.Redirect(ResolveUrl("~/AreaRestrita/AdmSiga/Cursos/MinhaArea.aspx"), false);
            Context.ApplicationInstance.CompleteRequest();
        }
    }
}
