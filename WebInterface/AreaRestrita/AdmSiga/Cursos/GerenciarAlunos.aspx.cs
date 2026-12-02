using System;
using System.Data;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Net.Mail;
using System.Web;
using System.Web.UI.WebControls;
using PortalSiga.Model.AreaRestrita.Cursos;
using PortalSiga.OracleDAL.AreaRestrita.Cursos;
using PortalSiga.WebControls;
using PortalSiga.WebControls.Cursos;

namespace WebInterface.AreaRestrita.AdmSiga.Cursos
{
    public partial class GerenciarAlunos : PageBase
    {
        #region Propriedades e Variáveis

        private readonly CursoAlunoDAL _aluno = new CursoAlunoDAL();
        private readonly AdministracaoCursoDAL _admin = new AdministracaoCursoDAL();
        private const string ChaveAluno = "AdminCursos.AlunoId";
        private int? Aluno
        {
            get {
                return Session[ChaveAluno] as Nullable<int>;
            }
            set {
                Session[ChaveAluno] = value;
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
                    rptAlunos.DataSource = _admin.Alunos();
                    rptAlunos.DataBind();
                    if (Aluno.HasValue)
                    {
                        rptHistorico.DataSource = _admin.HistoricoAluno(Aluno.Value);
                        rptHistorico.DataBind();
                    }
                }
                catch (Exception ex)
                {
                    Falha(ex, "Não foi possível carregar os alunos.");
                }
        }

        protected void Page_Load(object s, EventArgs e)
        {
            Response.Cache.SetCacheability(HttpCacheability.NoCache);
            Response.Cache.SetNoStore();
            if (!IsPostBack)
            {
                Aluno = null;
                try { Lista(); }
                catch (Exception ex) { Falha(ex, "Não foi possível carregar os alunos."); }
            }
        }

        private void Aviso(string txt, bool err)
        {
            lblAviso.Text = HttpUtility.HtmlEncode(txt);
            lblAviso.CssClass = err ? "aviso erro" : "aviso";
            lblAviso.Visible = true;
            AvisoCurso.Exibir(this, txt, err, lblAviso);
        }

        private void Falha(Exception ex, string msg)
        {
            System.Diagnostics.Trace.TraceError("GerenciarAlunos " + ex.GetType().FullName);
            Aviso(CursoAlunoDAL.MensagemErro(ex, msg), true);
        }

        private void Lista()
        {
            pnlLista.Visible = true;
            pnlEditor.Visible = false;
            btnLista.CssClass = "btnCampos-ativo";
            btnNovo.CssClass = "btnCampos";
            rptAlunos.DataSource = _admin.Alunos();
            rptAlunos.DataBind();
        }

        private void Editor()
        {
            pnlLista.Visible = false;
            pnlEditor.Visible = true;
            btnLista.CssClass = "btnCampos";
            btnNovo.CssClass = "btnCampos-ativo";
        }

        protected void btnLista_Click(object s, EventArgs e)
        {
            try
            {
                Lista();
            }
            catch (Exception ex)
            {
                Falha(ex, "Não foi possível consultar alunos.");
            }
        }

        private static void Bind(DropDownList ddl, DataTable t)
        {
            ddl.DataSource = t;
            ddl.DataValueField = "COD";
            ddl.DataTextField = "DSC";
            ddl.DataBind();
            ddl.Items.Insert(0, new ListItem("Selecione", ""));
        }

        private void Combos()
        {
            Bind(ddlSecretaria, _aluno.ComboSecretaria());
            Bind(ddlGeo, _aluno.ComboNivelGeo());
            Bind(ddlQgis, _aluno.ComboNivelQgis());
        }

        protected void btnNovo_Click(object s, EventArgs e)
        {
            try
            {
                Aluno = null;
                Combos();
                txtNome.Text = txtCpf.Text = txtEmail.Text = txtTelefone.Text = txtArea.Text = txtObs.Text =
                    "";
                pnlHistorico.Visible = false;
                Editor();
            }
            catch (Exception ex)
            {
                Falha(ex, "Não foi possível abrir cadastro.");
            }
        }

        protected void rptAlunos_ItemCommand(object s, RepeaterCommandEventArgs e)
        {
            int id;
            if (e.CommandName != "editar" || !int.TryParse(Convert.ToString(e.CommandArgument), out id))
                return;
            try
            {
                Abrir(id);
            }
            catch (Exception ex)
            {
                Falha(ex, "Aluno não encontrado.");
            }
        }

        private bool Abrir(int id)
        {
            string resultado;
            CursoAlunoInfo a = _aluno.Selecionar(id.ToString(), out resultado);
            if (resultado != "")
            {
                Aviso(resultado, true);
                return false;
            }
            if (a == null) throw new InvalidOperationException("Cadastro indisponível.");
            Aluno = id;
            Combos();
            txtNome.Text = a.Nome;
            txtCpf.Text = a.Cpf;
            txtEmail.Text = a.Email;
            txtTelefone.Text = a.Telefone;
            txtArea.Text = a.Area;
            txtObs.Text = a.Observacoes;
            if (ddlSecretaria.Items.FindByValue(a.IdSecretaria) != null)
                ddlSecretaria.SelectedValue = a.IdSecretaria;
            if (ddlGeo.Items.FindByValue(a.NivelGeo) != null)
                ddlGeo.SelectedValue = a.NivelGeo;
            if (ddlQgis.Items.FindByValue(a.NivelQgis) != null)
                ddlQgis.SelectedValue = a.NivelQgis;
            rptHistorico.DataSource = _admin.HistoricoAluno(id);
            rptHistorico.DataBind();
            pnlHistorico.Visible = true;
            Editor();
            return true;
        }

        private static string Digitos(string v)
        {
            return new string((v ?? "").Where(c => c >= '0' && c <= '9').ToArray());
        }

        private static bool CpfValido(string c)
        {
            if (c.Length != 11 || c.All(x => x == c[0]))
                return false;
            int soma = 0;
            for (int i = 0; i < 9; i++)
                soma += (c[i] - '0') * (10 - i);
            int d = soma * 10 % 11;
            if ((d == 10 ? 0 : d) != c[9] - '0')
                return false;
            soma = 0;
            for (int i = 0; i < 10; i++)
                soma += (c[i] - '0') * (11 - i);
            d = soma * 10 % 11;
            return (d == 10 ? 0 : d) == c[10] - '0';
        }

        protected void btnSalvar_Click(object s, EventArgs e)
        {
            string cpf = Digitos(txtCpf.Text), nome = (txtNome.Text ?? "").Trim(),
                   email = (txtEmail.Text ?? "").Trim();
            var mensagens = new List<string>();
            var campos = new List<string>();
            var validador = new Validacao();
            if (!CpfValido(cpf)) { mensagens.Add("Informe um CPF válido."); campos.Add(txtCpf.ID); }
            if (!validador.ValidaTXT(this, txtNome) || nome.Length < 3 || !nome.Contains(" ") || nome.Length > 150)
            { mensagens.Add("Informe o nome completo (até 150 caracteres)."); campos.Add(txtNome.ID); }
            bool emailValido = false;
            try
            {
                MailAddress endereco = new MailAddress(email);
                emailValido = email.Length <= 150 && string.Equals(endereco.Address, email, StringComparison.OrdinalIgnoreCase);
            }
            catch (FormatException) { }
            catch (ArgumentException) { }
            if (!emailValido) { mensagens.Add("Informe um e-mail válido."); campos.Add(txtEmail.ID); }
            if (!validador.ValidaTXT(this, txtArea)) { mensagens.Add("Informe a área."); campos.Add(txtArea.ID); }
            if (Digitos(txtTelefone.Text).Length < 10) { mensagens.Add("Informe o telefone com DDD."); campos.Add(txtTelefone.ID); }
            if (ddlSecretaria.SelectedValue == "") { mensagens.Add("Selecione a secretaria."); campos.Add(ddlSecretaria.ID); }
            if (ddlGeo.SelectedValue == "") { mensagens.Add("Selecione o nível de geoprocessamento."); campos.Add(ddlGeo.ID); }
            if (ddlQgis.SelectedValue == "") { mensagens.Add("Selecione o nível de QGIS."); campos.Add(ddlQgis.ID); }
            if ((txtObs.Text ?? "").Length > 1000) { mensagens.Add("As observações devem ter no máximo 1000 caracteres."); campos.Add(txtObs.ID); }
            if (mensagens.Count > 0)
            {
                AvisoCurso.Validar(this, mensagens, campos, lblAviso);
                return;
            }
            CursoAlunoInfo info = new CursoAlunoInfo();
            info.Id = Aluno.HasValue ? Aluno.Value.ToString() : null;
            info.Cpf = cpf;
            info.Nome = nome;
            info.Email = email;
            info.Area = txtArea.Text.Trim();
            info.Telefone = txtTelefone.Text.Trim();
            info.IdSecretaria = ddlSecretaria.SelectedValue;
            info.NivelGeo = ddlGeo.SelectedValue;
            info.NivelQgis = ddlQgis.SelectedValue;
            info.Observacoes = txtObs.Text.Trim();
            try
            {
                if (Aluno.HasValue)
                {
                    string erro = _aluno.Alterar(info);
                    if (!string.IsNullOrEmpty(erro))
                        throw new InvalidOperationException(erro);
                    if (!Abrir(Aluno.Value)) return;
                }
                else
                {
                    string id = _aluno.Incluir(info);
                    int novo;
                    if (!int.TryParse(id, out novo))
                        throw new InvalidOperationException();
                    if (!Abrir(novo)) return;
                }
                Aviso("Aluno salvo. O cadastro manual fica disponível para suas inscrições.", false);
            }
            catch (Exception ex)
            {
                Falha(ex, "Não foi possível salvar o aluno. Confira CPF e e-mail duplicados.");
            }
        }

        protected void rptHistorico_ItemCommand(object s, RepeaterCommandEventArgs e)
        {
            int id;
            if (e.CommandName != "certificado" || !Aluno.HasValue ||
                !int.TryParse(Convert.ToString(e.CommandArgument), out id))
                return;
            byte[] pdf;
            try
            {
                pdf = CertificadoCursoPdf.Gerar(_admin.CertificadoDados(id, Aluno.Value),
                                                _admin.CertificadoAulas(id, Aluno.Value));
                if (pdf == null)
                {
                    Aviso("Certificado disponível somente para curso finalizado.", true);
                    return;
                }
            }
            catch (Exception ex)
            {
                Falha(ex, "Não foi possível emitir o certificado.");
                return;
            }
            Response.Clear();
            Response.ContentType = "application/pdf";
            Response.AddHeader("Content-Disposition", "attachment; filename=certificado-" + id + ".pdf");
            Response.BinaryWrite(pdf);
            Response.End();
        }

        protected string E(object x)
        {
            return HttpUtility.HtmlEncode(Convert.ToString(x));
        }

        protected string Data(object x)
        {
            return x == null || x == DBNull.Value
                       ? "-"
                       : Convert.ToDateTime(x).ToString("dd/MM/yyyy", CultureInfo.GetCultureInfo("pt-BR"));
        }

        protected string Status(object x)
        {
            string v = Convert.ToString(x);
            return v == "NAO_FINALIZADO" ? "Não Finalizado" : HttpUtility.HtmlEncode(v);
        }
        #endregion
    }
}
