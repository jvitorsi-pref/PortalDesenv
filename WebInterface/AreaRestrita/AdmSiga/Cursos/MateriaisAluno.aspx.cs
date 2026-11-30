using System;
using System.Configuration;
using System.Data;
using System.IO;
using System.Text.RegularExpressions;
using System.Web;
using System.Web.UI.WebControls;
using PortalSiga.OracleDAL.AreaRestrita.Cursos;
using PortalSiga.WebControls;

namespace WebInterface.AreaRestrita.AdmSiga.Cursos
{
    public partial class MateriaisAluno : PageBase
    {
        private readonly CursoAlunoDAL _dal = new CursoAlunoDAL();

        protected void Page_Init(object sender, EventArgs e)
        {
            ViewStateUserKey = Session.SessionID;
            if (IsPostBack)
            {
                try
                {
                    rptMateriais.DataSource = _dal.ListarMateriaisPublicos();
                    rptMateriais.DataBind();
                }
                catch (Exception ex)
                {
                    System.Diagnostics.Trace.TraceError("MateriaisAluno init: " + ex.GetType().FullName);
                    Aviso(CursoAlunoDAL.MensagemErro(ex, "Não foi possível carregar os materiais agora."), true);
                }
            }
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            Response.Cache.SetCacheability(HttpCacheability.NoCache);
            Response.Cache.SetNoStore();
            if (!IsPostBack) CarregarMateriais();
        }

        private void CarregarMateriais()
        {
            try
            {
                DataTable materiais = _dal.ListarMateriaisPublicos();
                rptMateriais.DataSource = materiais;
                rptMateriais.DataBind();
                pnlSemMateriais.Visible = materiais.Rows.Count == 0;
            }
            catch (Exception ex)
            {
                System.Diagnostics.Trace.TraceError("MateriaisAluno listagem: " + ex.GetType().FullName);
                Aviso(CursoAlunoDAL.MensagemErro(ex, "Não foi possível carregar os materiais."), true);
            }
        }

        private void Aviso(string texto, bool erro)
        {
            lblAviso.Text = HttpUtility.HtmlEncode(texto);
            lblAviso.CssClass = erro ? "mensagem erro" : "mensagem";
            lblAviso.Visible = true;
            AvisoCurso.Exibir(this, texto, erro, lblAviso);
        }

        protected void rptMateriais_ItemCommand(object source, RepeaterCommandEventArgs e)
        {
            if (e.CommandName != "download")
                return;
            int materialId;
            if (!int.TryParse(Convert.ToString(e.CommandArgument), out materialId))
            {
                CarregarMateriais();
                Aviso("Material inválido.", true);
                return;
            }
            string arquivo;
            try
            {
                DataTable material = _dal.SelecionarMaterialPublico(materialId);
                if (material.Rows.Count != 1)
                {
                    CarregarMateriais();
                    Aviso("Material indisponível.", true);
                    return;
                }
                arquivo = Convert.ToString(material.Rows[0]["LINK_MATERIAL"]);
            }
            catch (Exception ex)
            {
                System.Diagnostics.Trace.TraceError("MateriaisAluno download: " + ex.GetType().FullName);
                CarregarMateriais();
                Aviso(CursoAlunoDAL.MensagemErro(ex, "Não foi possível autorizar o download."), true);
                return;
            }
            // O banco nunca pode apontar para uma pasta fora da raiz configurada.
            if (string.IsNullOrEmpty(arquivo) ||
                !Regex.IsMatch(arquivo, @"^[A-Za-z0-9][A-Za-z0-9._ -]{0,180}\.(pdf|docx|pptx|xlsx|zip)$",
                               RegexOptions.IgnoreCase))
            {
                CarregarMateriais();
                Aviso("Nome de arquivo inválido. Contate o suporte.", true);
                return;
            }
            string raiz = "C:/Sites/PORTAL/ARQUIVOS/CURSOS";
            if (string.IsNullOrWhiteSpace(raiz) || !Path.IsPathRooted(raiz))
            {
                CarregarMateriais();
                Aviso("Diretório de materiais não configurado.", true);
                return;
            }
            string caminho = Path.Combine(raiz, arquivo);
            if (!File.Exists(caminho))
            {
                CarregarMateriais();
                Aviso("Arquivo não encontrado.", true);
                return;
            }
            Response.Clear();
            Response.ContentType = "application/octet-stream";
            Response.AddHeader("Content-Disposition", "attachment; filename=\"material" +
                                                          Path.GetExtension(arquivo).ToLowerInvariant() +
                                                          "\"; filename*=UTF-8''" +
                                                          Uri.EscapeDataString(arquivo));
            Response.TransmitFile(caminho);
            Response.End();
        }

    }
}
