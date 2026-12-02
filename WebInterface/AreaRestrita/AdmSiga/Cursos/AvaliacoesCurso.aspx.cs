using System;
using System.Web;
using PortalSiga.OracleDAL.AreaRestrita.Cursos;
using PortalSiga.WebControls;
using PortalSiga.WebControls.Cursos;

namespace WebInterface.AreaRestrita.AdmSiga.Cursos
{
    public partial class AvaliacoesCurso : PageBase
    {
        private readonly AdministracaoCursoDAL _dal = new AdministracaoCursoDAL();

        protected void Page_Init(object sender, EventArgs e)
        {
            PermissaoNecessaria = "AdminSiga";
            ViewStateUserKey = Session.SessionID;
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            Response.Cache.SetCacheability(HttpCacheability.NoCache);
            Response.Cache.SetNoStore();
            if (IsPostBack) return;
            try
            {
                rptAvaliacoes.DataSource = _dal.Avaliacoes();
                rptAvaliacoes.DataBind();
            }
            catch (Exception ex)
            {
                System.Diagnostics.Trace.TraceError("Avaliações cursos: " + ex.GetType().FullName);
                string mensagem = CursoAlunoDAL.MensagemErro(ex,
                    "Não foi possível carregar as avaliações dos cursos.");
                lblErro.Text = HttpUtility.HtmlEncode(mensagem);
                lblErro.Visible = true;
                AvisoCurso.Exibir(this, mensagem, true, lblErro);
            }
        }
    }
}
