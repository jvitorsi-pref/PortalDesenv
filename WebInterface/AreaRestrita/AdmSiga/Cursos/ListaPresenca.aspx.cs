using System;
using System.Web;
using PortalSiga.OracleDAL.AreaRestrita.Cursos;
using PortalSiga.WebControls;

namespace WebInterface.AreaRestrita.AdmSiga.Cursos
{
    public partial class ListaPresenca : PageBase
    {
        protected void Page_Init(object sender, EventArgs e)
        {
            PermissaoNecessaria = "AdminSiga";
            ViewStateUserKey = Session.SessionID;
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            Response.Cache.SetCacheability(HttpCacheability.NoCache);
            Response.Cache.SetNoStore();
            int id;
            if (!int.TryParse(Request.QueryString["idAula"], out id) || id <= 0)
                throw new HttpException(404, "Aula não encontrada.");
            var dal = new AdministracaoCursoDAL();
            var aula = dal.Aula(id);
            if (aula.Rows.Count != 1)
                throw new HttpException(404, "Aula não encontrada.");
            int turmaId = Convert.ToInt32(aula.Rows[0]["ID_TURMA"]);
            var turma = dal.Turma(turmaId);
            if (turma.Rows.Count != 1)
                throw new HttpException(404, "Turma não encontrada.");
            var curso = dal.Curso(Convert.ToInt32(turma.Rows[0]["ID_CURSO"]));
            if (curso.Rows.Count != 1)
                throw new HttpException(404, "Curso não encontrado.");
            lblCurso.Text = HttpUtility.HtmlEncode(Convert.ToString(curso.Rows[0]["NOM_CURSO"]));
            lblTurma.Text = HttpUtility.HtmlEncode(Convert.ToString(turmaId) + " · " +
                Convert.ToString(turma.Rows[0]["DSC_SITUACAO"]));
            lblAula.Text = HttpUtility.HtmlEncode(
                Convert.ToDateTime(aula.Rows[0]["HORA_INICIO"]).ToString("dd/MM/yyyy HH:mm"));
            rptAlunos.DataSource = dal.Presencas(id);
            rptAlunos.DataBind();
        }

        protected string E(object x)
        {
            return HttpUtility.HtmlEncode(Convert.ToString(x));
        }
    }
}
