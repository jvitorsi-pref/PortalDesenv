using System;
using System.Data;
using System.Globalization;
using System.Linq;
using System.Collections.Generic;
using System.Web;
using System.Web.UI.WebControls;
using PortalSiga.OracleDAL.AreaRestrita.Cursos;
using PortalSiga.WebControls;
using PortalSiga.WebControls.Cursos;

namespace WebInterface.AreaRestrita.AdmSiga.Cursos
{
    public partial class GerenciarCursos : PageBase
    {
        #region Propriedades e Variáveis
        private readonly AdministracaoCursoDAL _dal = new AdministracaoCursoDAL();
        protected bool SomenteLeitura { get; private set; }

        protected string ConfirmacaoLixeira(object vinculos)
        {
            return Convert.ToString(vinculos) == "S"
                ? "return confirmarAcaoCurso(this, 'Cancelar turma vinculada? Aulas e histórico serão preservados; matrículas confirmadas serão canceladas.');"
                : "return confirmarAcaoCurso(this, 'Excluir definitivamente esta turma sem aulas nem matrículas?');";
        }

        private bool TurmaCancelada(int id)
        {
            return Convert.ToString(Uma(_dal.Turma(id))["IND_CANCELADA"]) == "S";
        }

        private void ExigirTurmaEditavel()
        {
            if (!Turma.HasValue || TurmaCancelada(Turma.Value))
                throw new InvalidOperationException("Turma indisponível para edição.");
        }

        protected void Page_PreRender(object sender, EventArgs e)
        {
            if (!pnlTurmaForm.Visible) return;
            try
            {
                bool anterior = SomenteLeitura;
                DataRow dadosTurma = Turma.HasValue ? Uma(_dal.Turma(Turma.Value)) : null;
                SomenteLeitura = dadosTurma != null && Convert.ToString(dadosTurma["IND_CANCELADA"]) == "S";
                lblSituacaoTurma.Visible = dadosTurma != null;
                if (dadosTurma != null)
                    lblSituacaoTurma.Text = HttpUtility.HtmlEncode("Situação: " +
                        Convert.ToString(dadosTurma["DSC_SITUACAO"]) +
                        (dadosTurma["ULTIMA_AULA"] == DBNull.Value ? " · Cadastre a primeira aula para ofertar esta turma."
                         : " · Última aula: " + Convert.ToDateTime(dadosTurma["ULTIMA_AULA"]).ToString("dd/MM/yyyy HH:mm")));
                if (anterior != SomenteLeitura && Turma.HasValue)
                    CarregarTurmaListas();
            }
            catch (Exception ex)
            {
                pnlTurmaForm.Visible = false;
                Falha(ex, "Não foi possível consultar esta turma agora.");
                return;
            }
            txtCap.Enabled = ddlFormato.Enabled = !SomenteLeitura;
            btnSalvarTurma.Visible = btnNovaAula.Visible = !SomenteLeitura;
            if (SomenteLeitura) pnlAulaForm.Visible = false;
            lblConsultaTurma.Visible = SomenteLeitura;
        }
        private const string ChaveCurso = "AdminCursos.Curso";
        private const string ChaveTurma = "AdminCursos.Turma";
        private const string ChaveAula = "AdminCursos.Aula";
        private const string ChaveTokenEmail = "AdminCursos.TokenEmail";
        private const string ChaveCursoAviso = "AdminCursos.CursoAvisoEmPrevia";
        private int? Curso
        {
            get {
                return Session[ChaveCurso] as Nullable<int>;
            }
            set {
                Session[ChaveCurso] = value;
            }
        }

        private int? Turma
        {
            get {
                return Session[ChaveTurma] as Nullable<int>;
            }
            set {
                Session[ChaveTurma] = value;
            }
        }

        private int? Aula
        {
            get {
                return Session[ChaveAula] as Nullable<int>;
            }
            set {
                Session[ChaveAula] = value;
            }
        }

        #endregion

        #region Eventos de Página e Navegação
        protected void Page_Init(object sender, EventArgs e)
        {
            PermissaoNecessaria = "AdminSiga";
            ViewStateUserKey = Session.SessionID;
            if (IsPostBack)
                try
                {
                    SomenteLeitura = Turma.HasValue && TurmaCancelada(Turma.Value);
                    rptCursos.DataSource = _dal.Cursos();
                    rptCursos.DataBind();
                    if (Curso.HasValue)
                    {
                        rptTurmas.DataSource = _dal.Turmas(Curso.Value);
                        rptTurmas.DataBind();
                    }
                    if (Turma.HasValue)
                    {
                        rptAulas.DataSource = _dal.Aulas(Turma.Value);
                        rptAulas.DataBind();
                        rptInscritos.DataSource = _dal.Inscritos(Turma.Value);
                        rptInscritos.DataBind();
                    }

                }
                catch (Exception ex)
                {
                    Falha(ex, "Falha ao carregar os dados do curso.");
                }
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            Response.Cache.SetCacheability(HttpCacheability.NoCache);
            Response.Cache.SetNoStore();
            if (!IsPostBack)
            {
                Curso = Turma = Aula = null;
                Mostrar("lista");
                try
                {
                    SomenteLeitura = Turma.HasValue && TurmaCancelada(Turma.Value);
                    rptCursos.DataSource = _dal.Cursos();
                    rptCursos.DataBind();
                }
                catch (Exception ex)
                {
                    Falha(ex, "Falha ao carregar cursos.");
                }
            }
        }

        private void Mostrar(string qual)
        {
            pnlLista.Visible = true;
            pnlCurso.Visible = qual != "lista";
            pnlDadosCurso.Visible = qual == "curso";
            pnlTurmas.Visible = qual == "turmas";
            pnlEspera.Visible = qual == "espera";
            if (qual != "espera")
            {
                Session.Remove(ChaveTokenEmail);
                Session.Remove(ChaveCursoAviso);
                pnlPreviaAviso.Visible = false;
            }
            if (qual != "turmas")
                pnlTurmaForm.Visible = false;
            btnAbaCurso.CssClass = pnlDadosCurso.Visible ? "btnCampos-ativo" : "btnCampos";
            btnAbaTurmas.CssClass = pnlTurmas.Visible ? "btnCampos-ativo" : "btnCampos";
            btnAbaEspera.CssClass = pnlEspera.Visible ? "btnCampos-ativo" : "btnCampos";
            lblAviso.Visible = lblAvisoDialog.Visible = lblAvisoTurma.Visible = false;
        }

        private void Aviso(string texto, bool erro)
        {
            string mensagem = HttpUtility.HtmlEncode(texto);
            string css = erro ? "gc-aviso erro" : "gc-aviso";
            lblAviso.Text = lblAvisoDialog.Text = lblAvisoTurma.Text = mensagem;
            lblAviso.CssClass = lblAvisoDialog.CssClass = lblAvisoTurma.CssClass = css;
            lblAviso.Visible = true;
            lblAvisoDialog.Visible = pnlCurso.Visible;
            lblAvisoTurma.Visible = pnlCurso.Visible && pnlTurmaForm.Visible;
            AvisoCurso.Exibir(this, texto, erro, lblAviso, lblAvisoDialog, lblAvisoTurma);
        }

        private void Falha(Exception ex, string msg)
        {
            System.Diagnostics.Trace.TraceError("GerenciarCursos " + ex.GetType().FullName);
            Aviso(CursoAlunoDAL.MensagemErro(ex, msg), true);
        }

        private static DataRow Uma(DataTable d)
        {
            if (d.Rows.Count != 1)
                throw new InvalidOperationException("Registro indisponível.");
            return d.Rows[0];
        }

        #endregion

        #region Cadastro de Cursos
        protected void btnFecharCurso_Click(object s, EventArgs e)
        {
            Curso = Turma = Aula = null;
            Mostrar("lista");
            try
            {
                rptCursos.DataSource = _dal.Cursos();
                rptCursos.DataBind();
            }
            catch (Exception ex) { Falha(ex, "Não foi possível carregar os cursos."); }
        }

        protected void btnFecharTurma_Click(object s, EventArgs e)
        {
            Turma = Aula = null;
            pnlTurmaForm.Visible = false;
            if (!Curso.HasValue)
            {
                Mostrar("lista");
                return;
            }
            Mostrar("turmas");
            try
            {
                rptTurmas.DataSource = _dal.Turmas(Curso.Value);
                rptTurmas.DataBind();
            }
            catch (Exception ex) { Falha(ex, "Não foi possível carregar as turmas."); }
        }

        private void MostrarTurma(string aba)
        {
            pnlTurmaDados.Visible = aba == "turma";
            pnlAulas.Visible = aba == "aulas";
            btnAbaTurmaDados.CssClass = pnlTurmaDados.Visible ? "btnCampos-ativo" : "btnCampos";
            btnAbaAulas.CssClass = pnlAulas.Visible ? "btnCampos-ativo" : "btnCampos";
        }

        protected void btnAbaTurmaDados_Click(object s, EventArgs e)
        {
            MostrarTurma("turma");
        }

        protected void btnAbaAulas_Click(object s, EventArgs e)
        {
            if (!Turma.HasValue)
            {
                Aviso("Salve a turma antes de cadastrar aulas.", true);
                return;
            }
            try
            {
                CarregarTurmaListas();
                MostrarTurma("aulas");
            }
            catch (Exception ex) { Falha(ex, "Não foi possível carregar as aulas."); }
        }

        protected void btnNovo_Click(object s, EventArgs e)
        {
            Curso = Turma = Aula = null;
            pnlTurmaForm.Visible = false;
            Mostrar("curso");
            txtNome.Text = txtDescricao.Text = "";
            try { Pre(null); }
            catch (Exception ex) { Falha(ex, "Não foi possível preparar o curso."); }
        }

        protected void btnAbaCurso_Click(object s, EventArgs e)
        {
            if (!Curso.HasValue) { btnNovo_Click(s, e); return; }
            try { CarregarCurso(Curso.Value); }
            catch (Exception ex) { Falha(ex, "Não foi possível carregar o curso."); }
        }

        protected void btnAbaTurmas_Click(object s, EventArgs e)
        {
            if (!Curso.HasValue)
            {
                Aviso("Salve o curso antes de cadastrar turmas.", true);
                return;
            }
            Mostrar("turmas");
            try
            {
                rptTurmas.DataSource = _dal.Turmas(Curso.Value);
                rptTurmas.DataBind();
            }
            catch (Exception ex) { Falha(ex, "Não foi possível carregar as turmas."); }
        }

        private void Pre(int? id)
        {
            ddlPre.DataSource = _dal.Cursos();
            ddlPre.DataValueField = "ID";
            ddlPre.DataTextField = "NOM_CURSO";
            ddlPre.DataBind();
            ddlPre.Items.Insert(0, new ListItem("Nenhum", ""));
            if (id.HasValue && ddlPre.Items.FindByValue(id.ToString()) != null)
                ddlPre.SelectedValue = id.ToString();
        }

        protected void rptCursos_ItemCommand(object s, RepeaterCommandEventArgs e)
        {
            int id;
            if (!int.TryParse(Convert.ToString(e.CommandArgument), out id))
                return;
            try
            {
                if (!_dal.Cursos().Rows.Cast<DataRow>().Any(r => Convert.ToInt32(r["ID"]) == id))
                    throw new InvalidOperationException("Curso fora do catálogo.");
                if (e.CommandName == "editar")
                {
                    Turma = Aula = null;
                    CarregarCurso(id);
                }
                else if (e.CommandName == "excluir")
                {
                    _dal.ExcluirCurso(id);
                    rptCursos.DataSource = _dal.Cursos();
                    rptCursos.DataBind();
                    Aviso("Curso sem vínculos excluído.", false);
                }
            }
            catch (Exception ex)
            {
                Falha(ex, "Não foi possível editar ou excluir o curso. Cursos com vínculos devem preservar o histórico.");
            }
        }

        private void CarregarCurso(int id)
        {
            DataRow r = Uma(_dal.Curso(id));
            Curso = id;
            Mostrar("curso");
            txtNome.Text = Convert.ToString(r["NOM_CURSO"]);
            txtDescricao.Text = Convert.ToString(r["DSC_CURSO"]);
            int pre;
            Pre(int.TryParse(Convert.ToString(r["ID_CURSO_PREREQUISITO"]), out pre) ? (int?)pre : null);
            pnlTurmaForm.Visible = false;
            rptTurmas.DataSource = _dal.Turmas(id);
            rptTurmas.DataBind();
        }

        protected void btnSalvarCurso_Click(object s, EventArgs e)
        {
            string nome = (txtNome.Text ?? "").Trim(), desc = (txtDescricao.Text ?? "").Trim();
            int pre;
            var mensagens = new List<string>();
            var campos = new List<string>();
            if (!new Validacao().ValidaTXT(this, txtNome) || nome.Length > 150)
            { mensagens.Add("Informe o nome do curso (até 150 caracteres)."); campos.Add(txtNome.ID); }
            if (desc.Length > 500)
            { mensagens.Add("A descrição deve ter no máximo 500 caracteres."); campos.Add(txtDescricao.ID); }
            int? requisito = int.TryParse(ddlPre.SelectedValue, out pre) ? (int?)pre : null;
            if (Curso.HasValue && requisito == Curso)
            { mensagens.Add("Curso não pode exigir a si mesmo."); campos.Add(ddlPre.ID); }
            if (mensagens.Count > 0)
            { AvisoCurso.Validar(this, mensagens, campos, lblAvisoDialog); return; }
            try
            {
                int id = _dal.SalvarCurso(Curso, nome, desc, requisito);
                Turma = Aula = null;
                CarregarCurso(id);
                rptCursos.DataSource = _dal.Cursos();
                rptCursos.DataBind();
                Aviso("Curso salvo. Lista de espera vinculada automaticamente.", false);
            }
            catch (Exception ex)
            {
                Falha(ex, "Não foi possível salvar o curso.");
            }
        }

        #endregion

        #region Turmas
        protected void btnNovaTurma_Click(object s, EventArgs e)
        {
            if (!Curso.HasValue)
                return;
            Turma = Aula = null;
            SomenteLeitura = false;
            Mostrar("turmas");
            pnlTurmaForm.Visible = true;
            MostrarTurma("turma");
            pnlInscritos.Visible = false;
            pnlAulaForm.Visible = false;
            txtCap.Text = "";
            ddlFormato.SelectedValue = "PRESENCIAL";
        }

        protected void rptTurmas_ItemCommand(object s, RepeaterCommandEventArgs e)
        {
            int id;
            if (!Curso.HasValue || !int.TryParse(Convert.ToString(e.CommandArgument), out id))
                return;
            try
            {
                DataRow r = Uma(_dal.Turma(id));
                if (Convert.ToInt32(r["ID_CURSO"]) != Curso.Value)
                    throw new InvalidOperationException("Turma fora do curso selecionado.");
                if (e.CommandName == "excluir")
                {
                    string acao = _dal.ExcluirOuCancelarTurma(id);
                    if (acao != "EXCLUIDA" && acao != "CANCELADA")
                        throw new InvalidOperationException("Resultado de exclusão indisponível.");
                    Turma = Aula = null;
                    pnlTurmaForm.Visible = false;
                    rptTurmas.DataSource = _dal.Turmas(Curso.Value);
                    rptTurmas.DataBind();
                    Aviso(acao == "EXCLUIDA" ? "Turma sem vínculos excluída definitivamente."
                        : "Turma cancelada; aulas e histórico preservados. Matrículas confirmadas foram canceladas.", false);
                }
                else if (e.CommandName == "editar" || e.CommandName == "visualizar")
                {
                    Turma = id;
                    SomenteLeitura = Convert.ToString(r["IND_CANCELADA"]) == "S";
                    Aula = null;
                    Mostrar("turmas");
                    pnlTurmaForm.Visible = true;
                    MostrarTurma("turma");
                    pnlInscritos.Visible = true;
                    txtCap.Text = Convert.ToString(r["NUM_CAPACIDADE"]);
                    ddlFormato.SelectedValue = Convert.ToString(r["DSC_FORMATO"]);
                    CarregarTurmaListas();
                    pnlAulaForm.Visible = false;
                }
            }
            catch (Exception ex)
            {
                Falha(ex, "Não foi possível excluir, cancelar ou consultar a turma.");
            }
        }

        private void CarregarTurmaListas()
        {
            rptTurmas.DataSource = _dal.Turmas(Curso.Value);
            rptTurmas.DataBind();
            rptAulas.DataSource = _dal.Aulas(Turma.Value);
            rptAulas.DataBind();
            rptInscritos.DataSource = _dal.Inscritos(Turma.Value);
            rptInscritos.DataBind();
        }

        protected void btnSalvarTurma_Click(object s, EventArgs e)
        {
            if (Turma.HasValue)
            {
                try
                {
                    if (TurmaCancelada(Turma.Value))
                    {
                        Aviso("Turma cancelada: edição não permitida.", true);
                        return;
                    }
                }
                catch (Exception ex)
                {
                    Falha(ex, "Turma indisponível para edição.");
                    return;
                }
            }
            if (!Curso.HasValue)
            {
                Aviso("Salve o curso antes de cadastrar turmas.", true);
                return;
            }
            int cap;
            if (!int.TryParse(txtCap.Text, out cap) || cap < 1 || cap > 9999)
            {
                AvisoCurso.Validar(this,
                    new List<string> { "Capacidade deve ser de 1 a 9999." },
                    new List<string> { txtCap.ID }, lblAvisoTurma);
                return;
            }
            try
            {
                if (Turma.HasValue &&
                    Convert.ToInt32(Uma(_dal.Turma(Turma.Value))["ID_CURSO"]) != Curso.Value)
                    throw new InvalidOperationException();
                Turma = _dal.SalvarTurma(Turma, Curso.Value, cap, ddlFormato.SelectedValue);
                rptTurmas.DataSource = _dal.Turmas(Curso.Value);
                rptTurmas.DataBind();
                CarregarTurmaListas();
                Mostrar("turmas");
                pnlTurmaForm.Visible = true;
                MostrarTurma("turma");
                pnlInscritos.Visible = true;
                pnlAulaForm.Visible = false;
                txtCap.Text = cap.ToString();
                Aviso("Turma salva como rascunho. Cadastre ao menos uma aula; até lá ela não será ofertada para inscrição.", false);
            }
            catch (Exception ex)
            {
                Falha(ex, "Não foi possível salvar a turma.");
            }
        }

        #endregion

        #region Aulas
        protected void btnNovaAula_Click(object s, EventArgs e)
        {
            if (Turma.HasValue)
            {
                try
                {
                    if (TurmaCancelada(Turma.Value))
                    {
                        Aviso("Turma cancelada: edição não permitida.", true);
                        return;
                    }
                }
                catch (Exception ex)
                {
                    Falha(ex, "Turma indisponível para edição.");
                    return;
                }
            }
            if (!Turma.HasValue)
                return;
            Aula = null;
            Mostrar("turmas");
            pnlTurmaForm.Visible = true;
            MostrarTurma("aulas");
            pnlAulaForm.Visible = true;
            txtInicio.Text = txtFim.Text = "";
        }

        protected void rptAulas_ItemCommand(object s, RepeaterCommandEventArgs e)
        {
            int id;
            if (!Turma.HasValue || !int.TryParse(Convert.ToString(e.CommandArgument), out id))
                return;
            try
            {
                ExigirTurmaEditavel();
                DataRow r = Uma(_dal.Aula(id));
                if (Convert.ToInt32(r["ID_TURMA"]) != Turma.Value)
                    throw new InvalidOperationException("Aula fora da turma selecionada.");
                if (e.CommandName == "excluir")
                {
                    _dal.ExcluirAula(id);
                    Aula = null;
                    CarregarTurmaListas();
                    pnlAulaForm.Visible = false;
                    Aviso("Aula sem presença excluída.", false);
                }
                else if (e.CommandName == "editar")
                {
                    Aula = id;
                    Mostrar("turmas");
                    pnlTurmaForm.Visible = true;
                    MostrarTurma("aulas");
                    pnlAulaForm.Visible = true;
                    txtInicio.Text = Data(r["HORA_INICIO"]);
                    txtFim.Text = Data(r["HORA_FIM"]);
                }
            }
            catch (Exception ex)
            {
                Falha(ex, "Não foi possível editar ou excluir a aula. Aulas com presença devem preservar o histórico.");
            }
        }

        protected void btnSalvarAula_Click(object s, EventArgs e)
        {
            if (Turma.HasValue)
            {
                try
                {
                    if (TurmaCancelada(Turma.Value))
                    {
                        Aviso("Turma cancelada: edição não permitida.", true);
                        return;
                    }
                }
                catch (Exception ex)
                {
                    Falha(ex, "Turma indisponível para edição.");
                    return;
                }
            }
            if (!Turma.HasValue)
            {
                Aviso("Salve a turma antes de cadastrar aulas.", true);
                return;
            }
            DateTime ini, fim;
            var ci = CultureInfo.GetCultureInfo("pt-BR");
            bool inicioValido = DateTime.TryParseExact(txtInicio.Text, "dd/MM/yyyy HH:mm", ci, DateTimeStyles.None, out ini);
            bool fimValido = DateTime.TryParseExact(txtFim.Text, "dd/MM/yyyy HH:mm", ci, DateTimeStyles.None, out fim);
            var mensagens = new List<string>();
            var campos = new List<string>();
            if (!inicioValido)
            { mensagens.Add("Informe o início no formato dd/MM/aaaa HH:mm."); campos.Add(txtInicio.ID); }
            if (!fimValido)
            { mensagens.Add("Informe o fim no formato dd/MM/aaaa HH:mm."); campos.Add(txtFim.ID); }
            if (inicioValido && fimValido && fim <= ini)
            { mensagens.Add("O fim deve ser posterior ao início."); campos.Add(txtInicio.ID); campos.Add(txtFim.ID); }
            if (mensagens.Count > 0)
            {
                AvisoCurso.Validar(this, mensagens, campos, lblAvisoTurma);
                return;
            }
            try
            {
                if (Aula.HasValue && Convert.ToInt32(Uma(_dal.Aula(Aula.Value))["ID_TURMA"]) != Turma.Value)
                    throw new InvalidOperationException();
                _dal.SalvarAula(Aula, Turma.Value, ini, fim);
                Aula = null;
                CarregarTurmaListas();
                Mostrar("turmas");
                pnlTurmaForm.Visible = true;
                MostrarTurma("aulas");
                pnlAulaForm.Visible = false;
                Aviso("Aula salva.", false);
            }
            catch (Exception ex)
            {
                Falha(ex, "Erro ao salvar aula: verifique horários conflitantes ou presenças já lançadas.");
            }
        }

        protected void rptInscritos_ItemCommand(object s, RepeaterCommandEventArgs e)
        {
            int id;
            if (e.CommandName != "cancelar" || !Turma.HasValue ||
                !int.TryParse(Convert.ToString(e.CommandArgument), out id))
                return;
            try
            {
                ExigirTurmaEditavel();
                if (!_dal.Inscritos(Turma.Value)
                         .Rows.Cast<DataRow>()
                         .Any(r => Convert.ToInt32(r["ID"]) == id &&
                                   Convert.ToString(r["DSC_STATUS"]) != "CANCELADO"))
                    throw new InvalidOperationException();
                _dal.Cancelar(id);
                CarregarTurmaListas();
                pnlTurmaForm.Visible = true;
                MostrarTurma("turma");
                Aviso("Matrícula cancelada; histórico preservado.", false);
            }
            catch (Exception ex)
            {
                Falha(ex, "Não foi possível cancelar a matrícula.");
            }
        }

        #endregion

        #region Lista de Espera e Avisos
        protected void btnAbaEspera_Click(object s, EventArgs e)
        {
            if (!Curso.HasValue)
            {
                Aviso("Salve o curso antes de abrir a lista de espera.", true);
                return;
            }
            try
            {
                Mostrar("espera");
                DataRow r = Uma(_dal.Curso(Curso.Value));
                string nome = Convert.ToString(r["NOM_CURSO"]);
                lblCursoEspera.Text = HttpUtility.HtmlEncode(nome);
                rptEspera.DataSource = _dal.Espera(Curso.Value);
                rptEspera.DataBind();
                txtAssunto.Text = "Nova turma disponível: " + nome;
                lblDataAviso.Text = HttpUtility.HtmlEncode("Santo André, " + DateTime.Today.ToString(
                    "dd 'de' MMMM 'de' yyyy", CultureInfo.GetCultureInfo("pt-BR")));
                txtMensagem.Text =
                    "Há uma nova turma para o curso " + nome +
                    ". Acesse Minha Área e consulte as datas. Se forem convenientes, saia da lista de espera e inscreva-se na turma. " +
                    "Se não forem, permaneça na lista. Este aviso não reserva vaga.";
                Session.Remove(ChaveTokenEmail);
                Session.Remove(ChaveCursoAviso);
                pnlPreviaAviso.Visible = false;
            }
            catch (Exception ex)
            {
                Falha(ex, "Não foi possível carregar a lista de espera.");
            }
        }

        protected void btnPrepararAviso_Click(object s, EventArgs e)
        {
            if (!Curso.HasValue) { Aviso("Selecione um curso para preparar o aviso.", true); return; }
            try
            {
                if (_dal.TurmasAbertas(Curso.Value).Rows.Count == 0)
                { Aviso("Cadastre uma turma futura com vagas antes de avisar.", true); return; }
                DataTable lista = _dal.Espera(Curso.Value);
                if (lista.Rows.Count == 0)
                { Aviso("Não há alunos ativos nesta lista de espera.", true); return; }
                Session[ChaveTokenEmail] = Guid.NewGuid().ToString("N");
                Session[ChaveCursoAviso] = Curso.Value;
                lblDestinatariosAviso.Text = HttpUtility.HtmlEncode("Prévia para " + lista.Rows.Count +
                    " aluno(s) da lista de espera; nome e mensagem personalizados por envio.");
                lblErroAviso.Visible = false;
                pnlPreviaAviso.Visible = true;
            }
            catch (Exception ex) { Falha(ex, "Não foi possível preparar o aviso da lista de espera."); }
        }

        protected void btnCancelarAviso_Click(object s, EventArgs e)
        {
            Session.Remove(ChaveTokenEmail);
            Session.Remove(ChaveCursoAviso);
            pnlPreviaAviso.Visible = false;
        }

        protected void btnEnviar_Click(object s, EventArgs e)
        {
            if (!Curso.HasValue || Session[ChaveTokenEmail] == null ||
                !(Session[ChaveCursoAviso] is int) || (int)Session[ChaveCursoAviso] != Curso.Value)
            {
                btnCancelarAviso_Click(s, e);
                Aviso("A prévia expirou; prepare novamente o aviso antes de enviar.", true);
                return;
            }
            string assunto = (txtAssunto.Text ?? "").Trim(), mensagem = (txtMensagem.Text ?? "").Trim();
            if (assunto.Length == 0 || assunto.Length > 200 || mensagem.Length == 0 || mensagem.Length > 2000)
            {
                var mensagens = new List<string>();
                var campos = new List<string>();
                if (assunto.Length == 0 || assunto.Length > 200)
                { mensagens.Add("Informe o assunto (até 200 caracteres)."); campos.Add(txtAssunto.ID); }
                if (mensagem.Length == 0 || mensagem.Length > 2000)
                { mensagens.Add("Informe a mensagem (até 2000 caracteres)."); campos.Add(txtMensagem.ID); }
                pnlPreviaAviso.Visible = true;
                AvisoCurso.Validar(this, mensagens, campos, lblErroAviso);
                return;
            }
            try
            {
                if (_dal.TurmasAbertas(Curso.Value).Rows.Count == 0)
                {
                    btnCancelarAviso_Click(s, e);
                    Aviso("A turma deixou de estar disponível. Nenhum aviso foi enviado.", true);
                    return;
                }
                DataTable lista = _dal.Espera(Curso.Value);
                if (lista.Rows.Count == 0)
                {
                    btnCancelarAviso_Click(s, e);
                    Aviso("Não há alunos ativos na lista de espera. Nenhum aviso foi enviado.", true);
                    return;
                }
                btnCancelarAviso_Click(s, e); // Consumo único da prévia antes do envio.
                int ok = 0, erro = 0;
                foreach (DataRow r in lista.Rows)
                {
                    try
                    {
                        string nome = Convert.ToString(r["DSC_NOME"]);
                        new EnvioEmail().Enviarmail(Convert.ToString(r["DSC_EMAIL"]), assunto,
                            HttpUtility.HtmlEncode(nome), ModeloEmailCurso.Corpo(nome, mensagem));
                        ok++;
                    }
                    catch (Exception ex)
                    {
                        System.Diagnostics.Trace.TraceError("Aviso espera: " + ex.GetType().FullName);
                        erro++;
                    }
                }
                Aviso("Solicitações aceitas pela classe de e-mail: " + ok + "; falhas informadas: " + erro +
                      ". O EnvioEmail pode ocultar erros SMTP; confira o recebimento antes de reenviar.", erro > 0);
            }
            catch (Exception ex)
            {
                Falha(ex, "Falha ao enviar avisos.");
            }
        }

        #endregion

        #region Formatação de Valores
        protected string E(object x)
        {
            return HttpUtility.HtmlEncode(Convert.ToString(x));
        }

        protected string Data(object x)
        {
            return x == null || x == DBNull.Value
                       ? "-"
                       : Convert.ToDateTime(x).ToString("dd/MM/yyyy HH:mm",
                                                        CultureInfo.GetCultureInfo("pt-BR"));
        }

        protected bool Marcado(object x)
        {
            return Convert.ToString(x) == "S";
        }

        protected string Status(object x)
        {
            string v = Convert.ToString(x);
            return v == "NAO_FINALIZADO" ? "Não Finalizado" : HttpUtility.HtmlEncode(v);
        }
        #endregion
    }
}
