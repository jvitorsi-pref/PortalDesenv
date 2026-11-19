using System;
using PortalSiga.WebControls;
namespace WebInterface.AreaRestrita.AdmSiga.Cursos
{
    public partial class MaterialCurso : PageBase
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            Response.Redirect(ResolveUrl("~/AreaRestrita/AdmSiga/Cursos/MateriaisAluno.aspx"), false);
            Context.ApplicationInstance.CompleteRequest();
        }
    }
}
