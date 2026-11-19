using System;
using System.Configuration;
using System.Data;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.UI.WebControls;
using PortalSiga.OracleDAL.AreaRestrita.Cursos;
using PortalSiga.WebControls;

namespace WebInterface.AreaRestrita.AdmSiga.Cursos
{
    public partial class GerenciarMateriais : PageBase
    {
        #region Propriedades e Variáveis

        private readonly AdministracaoCursoDAL _dal = new AdministracaoCursoDAL();
        private const string ChaveMaterial = "AdminCursos.MaterialId";
        private int? Material
        {
            get {
                return Session[ChaveMaterial] as Nullable<int>;
            }
            set {
                Session[ChaveMaterial] = value;
            }
        }

        #endregion

        #region Eventos e Fluxos da Página

        protected void Page_Init(object s, EventArgs e)
        {
            PermissaoNecessaria = "AdminSiga";
            ViewStateUserKey = Session.SessionID;
            if (IsPostBack)
                try
                {
                    rptMateriais.DataSource = _dal.Materiais();
                    rptMateriais.DataBind();
                }
                catch (Exception ex)
                {
                    Falha(ex, "Não foi possível carregar materiais.");
                }
        }

        protected void Page_Load(object s, EventArgs e)
        {
            Response.Cache.SetCacheability(HttpCacheability.NoCache);
            Response.Cache.SetNoStore();
            if (!IsPostBack)
            {
                Material = null;
                try { Lista(); }
                catch (Exception ex) { Falha(ex, "Não foi possível carregar os materiais."); }
            }
        }

        private void Aviso(string texto, bool erro)
        {
            lblAviso.Text = HttpUtility.HtmlEncode(texto);
            lblAviso.CssClass = erro ? "aviso erro" : "aviso";
            lblAviso.Visible = true;
        }

        private void Lista()
        {
            pnlLista.Visible = true;
            pnlEditar.Visible = false;
            btnLista.CssClass = "btnCampos-ativo";
            btnNovo.CssClass = "btnCampos";
            rptMateriais.DataSource = _dal.Materiais();
            rptMateriais.DataBind();
        }

        private void Editor()
        {
            pnlLista.Visible = false;
            pnlEditar.Visible = true;
            btnLista.CssClass = "btnCampos";
            btnNovo.CssClass = "btnCampos-ativo";
        }

        private void Cursos()
        {
            ddlCurso.DataSource = _dal.Cursos();
            ddlCurso.DataTextField = "NOM_CURSO";
            ddlCurso.DataValueField = "ID";
            ddlCurso.DataBind();
            ddlCurso.Items.Insert(0, new ListItem("Selecione", ""));
        }

        protected void btnLista_Click(object s, EventArgs e)
        {
            try
            {
                Lista();
            }
            catch (Exception ex)
            {
                Falha(ex, "Não foi possível listar materiais.");
            }
        }

        protected void btnNovo_Click(object s, EventArgs e)
        {
            try
            {
                Material = null;
                Cursos();
                txtTitulo.Text = txtDescricao.Text = "";
                chkDisponivel.Checked = true;
                Editor();
            }
            catch (Exception ex)
            {
                Falha(ex, "Não foi possível abrir o cadastro.");
            }
        }

        protected void rptMateriais_ItemCommand(object s, RepeaterCommandEventArgs e)
        {
            int id;
            if (!int.TryParse(Convert.ToString(e.CommandArgument), out id))
                return;
            try
            {
                DataTable t = _dal.Material(id);
                if (t.Rows.Count != 1)
                    throw new InvalidOperationException();
                if (e.CommandName == "inativar")
                {
                    _dal.InativarMaterial(id);
                    Lista();
                    Aviso("Material inativado.", false);
                    return;
                }
                if (e.CommandName != "editar")
                    return;
                Material = id;
                Cursos();
                DataRow r = t.Rows[0];
                ddlCurso.SelectedValue = Convert.ToString(r["ID_CURSO"]);
                txtTitulo.Text = Convert.ToString(r["DSC_TITULO"]);
                txtDescricao.Text = Convert.ToString(r["DSC_DESCRICAO"]);
                chkDisponivel.Checked = Convert.ToString(r["IND_DISPONIVEL"]) == "S";
                Editor();
            }
            catch (Exception ex)
            {
                Falha(ex, "Material não encontrado.");
            }
        }

        protected void btnSalvar_Click(object s, EventArgs e)
        {
            int curso;
            string titulo = (txtTitulo.Text ?? "").Trim(), descricao = (txtDescricao.Text ?? "").Trim();
            if (!int.TryParse(ddlCurso.SelectedValue, out curso) || titulo.Length == 0 ||
                titulo.Length > 200 || descricao.Length > 500)
            {
                Aviso("Confira o curso, título e descrição.", true);
                return;
            }
            string antigo = null;
            try
            {
                if (Material.HasValue)
                {
                    DataTable t = _dal.Material(Material.Value);
                    if (t.Rows.Count != 1)
                        throw new InvalidOperationException();
                    antigo = Convert.ToString(t.Rows[0]["DSC_LINK_MATERIAL"]);
                }
            }
            catch (Exception ex)
            {
                Falha(ex, "Material indisponível.");
                return;
            }
            if (!Material.HasValue && !uplArquivo.HasFile)
            {
                Aviso("Selecione um arquivo.", true);
                return;
            }
            string novo = null, caminho = null;
            try
            {
                if (uplArquivo.HasFile)
                {
                    string ext = Path.GetExtension(uplArquivo.FileName).ToLowerInvariant();
                    if (!new[] { ".pdf", ".docx", ".pptx", ".xlsx", ".zip" }.Contains(ext) ||
                        uplArquivo.PostedFile.ContentLength < 1 ||
                        uplArquivo.PostedFile.ContentLength > 10 * 1024 * 1024)
                    {
                        Aviso("Arquivo inválido ou maior que 10 MB.", true);
                        return;
                    }
                    string raiz = "C:/Sites/PORTAL/ARQUIVOS/CURSOS";
                    if (string.IsNullOrWhiteSpace(raiz) || !Path.IsPathRooted(raiz) ||
                        !Directory.Exists(raiz))
                    {
                        Aviso("Diretório de arquivos não configurado.", true);
                        return;
                    }
                    novo = Guid.NewGuid().ToString("N") + ext;
                    caminho = Path.Combine(raiz, novo);
                    uplArquivo.SaveAs(caminho);
                }
                _dal.SalvarMaterial(Material, curso, titulo, descricao, novo ?? antigo,
                                    chkDisponivel.Checked);
                Lista();
                Aviso("Material salvo.", false);
            }
            catch (Exception ex)
            {
                if (caminho != null && File.Exists(caminho))
                    try
                    {
                        File.Delete(caminho);
                    }
                    catch (IOException)
                    {
                    }
                Falha(ex, "Não foi possível salvar o material.");
            }
        }

        private void Falha(Exception ex, string msg)
        {
            System.Diagnostics.Trace.TraceError("GerenciarMateriais " + ex.GetType().FullName);
            Aviso(CursoAlunoDAL.MensagemErro(ex, msg), true);
        }

        protected string E(object x)
        {
            return HttpUtility.HtmlEncode(Convert.ToString(x));
        }
        #endregion
    }
}
