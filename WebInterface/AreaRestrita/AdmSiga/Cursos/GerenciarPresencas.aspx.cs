using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Net.Configuration;
using System.Net.Mail;
using System.Configuration;
using System.Text;
using System.Globalization;
using System.Linq;
using System.Web;
using System.Web.UI.WebControls;
using PortalSiga.OracleDAL.AreaRestrita.Cursos;
using PortalSiga.WebControls;
using PortalSiga.WebControls.Cursos;

namespace WebInterface.AreaRestrita.AdmSiga.Cursos
{
    public partial class GerenciarPresencas : PageBase
    {
        private const string ChaveAula = "AdminCursos.Presenca.Aula";
        private const string ChaveModo = "AdminCursos.Presenca.ModoAoSelecionar";
        private const string ChavePrevia = "AdminCursos.Lembrete.AulaPrevia";
        private const string ChaveDestinatarios = "AdminCursos.Lembrete.Destinatarios";
        private const string ChaveToken = "AdminCursos.Lembrete.Token";
        private const string ChaveCertAula = "AdminCursos.Certificados.Aula";
        private const string ChaveCertIds = "AdminCursos.Certificados.Ids";
        private const string ChaveCertToken = "AdminCursos.Certificados.Token";
        private const string ChaveCertDownload = "AdminCursos.Certificados.Download";
        private bool _modoCertificado;
        private bool _modoFuturo;
        protected bool MostrarCertificado { get { return _modoCertificado; } }
        protected bool MostrarEmail { get { return _modoFuturo; } }
        private const string Local = "4º andar, laboratório de informática do EGEA";
        private readonly AdministracaoCursoDAL _dal = new AdministracaoCursoDAL();

        protected void Page_Init(object sender, EventArgs e)
        {
            PermissaoNecessaria = "AdminSiga";
            ViewStateUserKey = Session.SessionID;
            // Recria as linhas antes do processamento dos checkboxes e dos comandos do Repeater.
            if (IsPostBack && Session[ChaveAula] is int)
            {
                try
                {
                    int aula = (int)Session[ChaveAula];
                    CarregarGrid(aula);
                }
                catch (Exception ex)
                {
                    System.Diagnostics.Trace.TraceError("Presenca init: " + ex.GetType().FullName);
                    Aviso(CursoAlunoDAL.MensagemErro(ex, "Não foi possível carregar os alunos da aula."), true);
                }
            }
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            Response.Cache.SetCacheability(HttpCacheability.NoCache);
            Response.Cache.SetNoStore();
            // O painel é apenas alternativa ao SweetAlert e não deve reaparecer no próximo postback.
            if (IsPostBack) pnlErroAcao.Visible = false;
            if (!IsPostBack)
            {
                Session.Remove(ChaveAula);
                Session.Remove(ChaveModo);
                LimparPrevia();
                LimparCertificados();
                try
                {
                    Preencher(ddlCurso, _dal.Cursos(), "NOM_CURSO");
                    Limpar(ddlTurma);
                    Limpar(ddlAula);
                }
                catch (Exception ex)
                {
                    System.Diagnostics.Trace.TraceError("Presenca cursos: " + ex.GetType().FullName);
                    Aviso(CursoAlunoDAL.MensagemErro(ex, "Não foi possível carregar os cursos."), true);
                }
            }
        }

        protected void Page_PreRender(object sender, EventArgs e)
        {
            if (!pnlPresenca.Visible || !(Session[ChaveAula] is int)) return;
            try { AjustarModo((int)Session[ChaveAula]); }
            catch (Exception ex)
            {
                System.Diagnostics.Trace.TraceError("Presenca modo: " + ex.GetType().FullName);
                Aviso(CursoAlunoDAL.MensagemErro(ex, "Não foi possível atualizar a situação desta aula."), true);
                btnSalvarPresenca.Visible = btnPrevia.Visible = btnCertificados.Visible = false;
            }
        }

        private bool PodeCertificar(int aula, int turma)
        {
            DataTable aulas = _dal.Aulas(turma);
            if (aulas.Rows.Count == 0 || aulas.Rows.Cast<DataRow>().Any(r =>
                Convert.ToString(r["IND_ENCERRADA"]) != "S")) return false;
            DataRow ultima = aulas.Rows.Cast<DataRow>().OrderByDescending(r =>
                Convert.ToDateTime(r["HORA_FIM"])).First();
            if (Convert.ToInt32(ultima["ID"]) != aula) return false;
            DataTable inscritos = _dal.Inscritos(turma);
            return inscritos.Rows.Cast<DataRow>().Any(r => Convert.ToString(r["DSC_STATUS"]) == "FINALIZADO");
        }

        private void AjustarModo(int aula)
        {
            DataTable resultado = _dal.Aula(aula);
            if (resultado.Rows.Count != 1) throw new InvalidOperationException("Aula indisponível.");
            DataRow dados = resultado.Rows[0];
            _modoFuturo = Convert.ToString(dados["IND_FUTURA"]) == "S";
            bool encerrada = Convert.ToString(dados["IND_ENCERRADA"]) == "S";
            bool disponivel = encerrada && PodeCertificar(aula, Convert.ToInt32(dados["ID_TURMA"]));
            _modoCertificado = disponivel && Convert.ToString(Session[ChaveModo]) != "P_EDIT";
            if (_modoCertificado) Session[ChaveModo] = "C";
            lblModoCheckbox.Text = _modoCertificado ? "Certificado" : _modoFuturo ? "Lembrete" : "Presença";
            btnSalvarPresenca.Visible = encerrada && !_modoCertificado;
            btnPrevia.Visible = _modoFuturo;
            btnCertificados.Visible = _modoCertificado;
            btnEditarPresenca.Visible = _modoCertificado;
            btnBaixarCertificados.Visible = _modoCertificado && Session[ChaveCertDownload] is int[];
        }

        private static void Preencher(DropDownList lista, DataTable dados, string campo)
        {
            lista.DataSource = dados;
            lista.DataValueField = "ID";
            lista.DataTextField = campo;
            lista.DataBind();
            lista.Items.Insert(0, new ListItem("Selecione", ""));
        }

        private static void Limpar(DropDownList lista)
        {
            lista.Items.Clear();
            lista.Items.Add(new ListItem("Selecione", ""));
        }

        private void LimparPrevia()
        {
            Session.Remove(ChavePrevia);
            Session.Remove(ChaveDestinatarios);
            Session.Remove(ChaveToken);
            pnlPrevia.Visible = false;
        }

        private void LimparCertificados()
        {
            Session.Remove(ChaveCertAula);
            Session.Remove(ChaveCertIds);
            Session.Remove(ChaveCertToken);
            Session.Remove(ChaveCertDownload);
            pnlCertificados.Visible = false;
        }

        private void Aviso(string texto, bool erro)
        {
            lblAviso.Text = HttpUtility.HtmlEncode(texto);
            lblAviso.CssClass = erro ? "aviso erro" : "aviso";
            lblAviso.Visible = true;
            AvisoCurso.Exibir(this, texto, erro, lblAviso);
        }

        private void ErroAcao(string texto)
        {
            lblErroAcao.Text = HttpUtility.HtmlEncode(texto);
            pnlErroAcao.Visible = true;
            pnlPresenca.Visible = Session[ChaveAula] is int;
            AvisoCurso.Exibir(this, texto, true, pnlErroAcao);
        }

        protected void btnFecharErro_Click(object sender, EventArgs e)
        {
            pnlErroAcao.Visible = false;
            pnlPresenca.Visible = Session[ChaveAula] is int;
        }

        private void CarregarGrid(int aula)
        {
            AjustarModo(aula); // O modo deve estar definido ANTES do DataBind dos checkboxes.
            DataTable alunos = _dal.Presencas(aula);
            hfMarcados.Value = "," + string.Join(",", alunos.Rows.Cast<DataRow>()
                .Where(r => !_modoFuturo && !_modoCertificado &&
                            Convert.ToString(r["IND_PRESENTE"]) == "S")
                .Select(r => Convert.ToString(r["ID"])));
            rptPresenca.DataSource = alunos;
            rptPresenca.DataBind();
        }

        private HashSet<int> MarcadosNoGrid()
        {
            // O campo acompanha seleções mesmo quando DataTables destaca linhas de outras páginas.
            string valor = hfMarcados.Value ?? "";
            if (!valor.StartsWith(",", StringComparison.Ordinal) || valor.Length > 3000)
                throw new InvalidOperationException("Seleção de alunos inválida.");
            HashSet<int> ids = new HashSet<int>();
            foreach (string item in valor.Substring(1).Split(new[] { ',' }, StringSplitOptions.RemoveEmptyEntries))
            {
                int id;
                if (!int.TryParse(item, out id) || id <= 0 || !ids.Add(id) || ids.Count > 200)
                    throw new InvalidOperationException("Seleção de alunos inválida.");
            }
            return ids;
        }

        private DataRow AulaAtual(int curso, int turma, int aula)
        {
            DataTable turmas = _dal.Turma(turma);
            DataTable aulas = _dal.Aula(aula);
            if (turmas.Rows.Count != 1 || aulas.Rows.Count != 1 ||
                Convert.ToInt32(turmas.Rows[0]["ID_CURSO"]) != curso ||
                Convert.ToString(turmas.Rows[0]["IND_CANCELADA"]) == "S" ||
                Convert.ToInt32(aulas.Rows[0]["ID_TURMA"]) != turma)
                throw new InvalidOperationException("Seleção de curso, turma e aula inválida.");
            return aulas.Rows[0];
        }

        private bool Selecionada(out int curso, out int turma, out int aula)
        {
            curso = turma = aula = 0; // Inicializa todos os out mesmo no curto-circuito do &&.
            return int.TryParse(ddlCurso.SelectedValue, out curso) &&
                   int.TryParse(ddlTurma.SelectedValue, out turma) &&
                   int.TryParse(ddlAula.SelectedValue, out aula) &&
                   Session[ChaveAula] is int && (int)Session[ChaveAula] == aula;
        }

        private void PreencherTurmas(int curso)
        {
            DataTable dados = _dal.Turmas(curso);
            dados.Columns.Add("ROTULO", typeof(string));
            foreach (DataRow r in dados.Rows)
                r["ROTULO"] = "Turma " + r["ID"] + " · " + r["DSC_FORMATO"] +
                               " · " + r["NUM_CAPACIDADE"] + " vagas" +
                               " · " + Convert.ToString(r["DSC_SITUACAO"]).ToUpperInvariant();
            Preencher(ddlTurma, dados, "ROTULO");
        }

        protected void ddlCurso_SelectedIndexChanged(object sender, EventArgs e)
        {
            Session.Remove(ChaveAula);
            Session.Remove(ChaveModo);
            LimparPrevia();
            LimparCertificados();
            pnlErroAcao.Visible = pnlPresenca.Visible = false;
            Limpar(ddlTurma);
            Limpar(ddlAula);
            int curso;
            if (!int.TryParse(ddlCurso.SelectedValue, out curso)) return;
            try { PreencherTurmas(curso); }
            catch (Exception ex)
            {
                System.Diagnostics.Trace.TraceError("Presenca turmas: " + ex.GetType().FullName);
                Aviso(CursoAlunoDAL.MensagemErro(ex, "Não foi possível carregar as turmas."), true);
            }
        }

        protected void ddlTurma_SelectedIndexChanged(object sender, EventArgs e)
        {
            Session.Remove(ChaveAula);
            Session.Remove(ChaveModo);
            LimparPrevia();
            LimparCertificados();
            pnlErroAcao.Visible = pnlPresenca.Visible = false;
            Limpar(ddlAula);
            int curso, turma;
            if (!int.TryParse(ddlCurso.SelectedValue, out curso) ||
                !int.TryParse(ddlTurma.SelectedValue, out turma)) return;
            DataTable dadosTurma;
            try { dadosTurma = _dal.Turma(turma); }
            catch (Exception ex)
            {
                System.Diagnostics.Trace.TraceError("Presenca turma: " + ex.GetType().FullName);
                Aviso(CursoAlunoDAL.MensagemErro(ex, "Não foi possível carregar as aulas."), true);
                return;
            }

            try
            {
                if (dadosTurma.Rows.Count != 1 ||
                    Convert.ToInt32(dadosTurma.Rows[0]["ID_CURSO"]) != curso ||
                    Convert.ToString(dadosTurma.Rows[0]["IND_CANCELADA"]) == "S")
                    throw new InvalidOperationException("Turma indisponível.");
            }
            catch (Exception ex)
            {
                System.Diagnostics.Trace.TraceError("Presenca validação turma: " + ex.GetType().FullName);
                Aviso("Não foi possível carregar as aulas.", true);
                return;
            }

            DataTable aulas;
            try { aulas = _dal.Aulas(turma); }
            catch (Exception ex)
            {
                System.Diagnostics.Trace.TraceError("Presenca consulta aulas: " + ex.GetType().FullName);
                Aviso(CursoAlunoDAL.MensagemErro(ex, "Não foi possível carregar as aulas."), true);
                return;
            }

            try
            {
                aulas.Columns.Add("ROTULO", typeof(string));
                foreach (DataRow r in aulas.Rows)
                    r["ROTULO"] = Convert.ToDateTime(r["HORA_INICIO"]).ToString("dd/MM/yyyy HH:mm") +
                                   " – " + Convert.ToDateTime(r["HORA_FIM"]).ToString("HH:mm");
                Preencher(ddlAula, aulas, "ROTULO");
            }
            catch (Exception ex)
            {
                System.Diagnostics.Trace.TraceError("Presenca aulas: " + ex.GetType().FullName);
                Aviso("Não foi possível carregar as aulas.", true);
            }
        }

        protected void ddlAula_SelectedIndexChanged(object sender, EventArgs e)
        {
            Session.Remove(ChaveAula);
            Session.Remove(ChaveModo);
            LimparPrevia();
            LimparCertificados();
            pnlErroAcao.Visible = pnlPresenca.Visible = false;
            int curso, turma, aula;
            if (!int.TryParse(ddlCurso.SelectedValue, out curso) ||
                !int.TryParse(ddlTurma.SelectedValue, out turma) ||
                !int.TryParse(ddlAula.SelectedValue, out aula)) return;
            try
            {
                AulaAtual(curso, turma, aula);
                Session[ChaveAula] = aula;
                Session[ChaveModo] = Convert.ToString(_dal.Aula(aula).Rows[0]["IND_FUTURA"]) == "S" ? "L" : "P";
                CarregarGrid(aula);
                lnkImprimir.NavigateUrl = ResolveUrl("~/AreaRestrita/AdmSiga/Cursos/ListaPresenca.aspx?idAula=" + aula);
                pnlPresenca.Visible = true;
            }
            catch (Exception ex)
            {
                System.Diagnostics.Trace.TraceError("Presenca seleção: " + ex.GetType().FullName);
                Aviso(CursoAlunoDAL.MensagemErro(ex, "Aula indisponível."), true);
            }
        }

        protected void btnSalvarPresenca_Click(object sender, EventArgs e)
        {
            int curso, turma, aula;
            if (!Selecionada(out curso, out turma, out aula))
            {
                ErroAcao("Selecione uma aula antes de confirmar a presença.");
                return;
            }
            try
            {
                DataRow dados = AulaAtual(curso, turma, aula);
                if (Convert.ToString(dados["IND_ENCERRADA"]) != "S")
                {
                    ErroAcao("Esta aula ainda não terminou. Os checkboxes representam lembretes antes do início e a presença só pode ser confirmada depois do encerramento da aula.");
                    return;
                }
                if (Convert.ToString(Session[ChaveModo]) != "P" &&
                    Convert.ToString(Session[ChaveModo]) != "P_EDIT")
                {
                    // Checkboxes marcados enquanto era aula futura eram seleção de lembretes.
                    // Nunca converta esses valores em presença sem nova seleção explícita.
                    Session[ChaveModo] = "P";
                    CarregarGrid(aula);
                    ErroAcao("A aula passou para o modo Presença. As marcações anteriores eram para lembretes e foram descartadas. Confira os alunos e marque a presença agora.");
                    return;
                }
                DataTable validos = _dal.Presencas(aula);
                HashSet<int> ids = new HashSet<int>(validos.Rows.Cast<DataRow>().Select(r => Convert.ToInt32(r["ID"])));
                if (ids.Count == 0)
                {
                    ErroAcao("Não há alunos nesta aula para registrar presença.");
                    return;
                }
                if (ids.Count != rptPresenca.Items.Count) throw new InvalidOperationException("Lista alterada.");
                HashSet<int> marcadosPresenca = MarcadosNoGrid();
                if (marcadosPresenca.Any(id => !ids.Contains(id)))
                    throw new InvalidOperationException("Seleção de presença inválida.");
                IDictionary<int, bool> mapa = new Dictionary<int, bool>();
                foreach (RepeaterItem item in rptPresenca.Items)
                {
                    int id = int.Parse(((Label)item.FindControl("lblInscricao")).Text);
                    if (!ids.Contains(id) || mapa.ContainsKey(id)) throw new InvalidOperationException("Aluno inválido.");
                    mapa[id] = marcadosPresenca.Contains(id);
                }
                _dal.SalvarPresencas(aula, turma, mapa);
                Session[ChaveModo] = "P"; // Reavalia certificado depois do recálculo transacional.
                CarregarGrid(aula);
                pnlPresenca.Visible = true;
                Aviso(_modoCertificado
                    ? "Presença confirmada. Selecione os alunos FINALIZADO no checkbox Certificado para conferir o modelo e emitir."
                    : "Presença confirmada. A frequência será avaliada após a baixa de todas as aulas.", false);
            }
            catch (Exception ex)
            {
                System.Diagnostics.Trace.TraceError("Presenca baixa: " + ex.GetType().FullName);
                ErroAcao(CursoAlunoDAL.MensagemErro(ex, "Não foi possível confirmar a presença. Confira se a aula terminou e se a lista não mudou."));
            }
        }

        private HashSet<int> ConfirmadosNaAula(int aula, int turma)
        {
            HashSet<int> naAula = new HashSet<int>(_dal.Presencas(aula).Rows.Cast<DataRow>()
                                                     .Select(r => Convert.ToInt32(r["ID"])));
            return new HashSet<int>(_dal.Inscritos(turma).Rows.Cast<DataRow>()
                .Where(r => Convert.ToString(r["DSC_STATUS"]) == "CONFIRMADO")
                .Select(r => Convert.ToInt32(r["ID"]))
                .Where(id => naAula.Contains(id)));
        }

        private void AbrirPrevia(int aula, int[] ids, DataRow dados)
        {
            DateTime inicio = Convert.ToDateTime(dados["HORA_INICIO"]);
            txtAssunto.Text = "Lembrete: aula do curso " + ddlCurso.SelectedItem.Text;
            if (txtAssunto.Text.Length > 200) txtAssunto.Text = txtAssunto.Text.Substring(0, 200);
            txtMensagem.Text = "Lembramos que a aula do curso " + ddlCurso.SelectedItem.Text +
                " será em " + inicio.ToString("dd/MM/yyyy 'às' HH:mm", CultureInfo.GetCultureInfo("pt-BR")) +
                ". Local: " + Local + ".\nAguardamos sua presença!";
            if (ids.Length == 1)
            {
                int turma = int.Parse(ddlTurma.SelectedValue);
                DataRow alvo = _dal.Inscritos(turma).Rows.Cast<DataRow>()
                    .FirstOrDefault(r => Convert.ToInt32(r["ID"]) == ids[0] &&
                                         Convert.ToString(r["DSC_STATUS"]) == "CONFIRMADO");
                if (alvo == null) throw new InvalidOperationException("Destinatário indisponível.");
                lblDestinatarios.Text = HttpUtility.HtmlEncode("Envio individual para " +
                    Convert.ToString(alvo["DSC_NOME"]) + " (" + Convert.ToString(alvo["DSC_EMAIL"]) + ").");
                lblNomeDestinatario.Text = HttpUtility.HtmlEncode(Convert.ToString(alvo["DSC_NOME"]));
            }
            else
            {
                lblDestinatarios.Text = HttpUtility.HtmlEncode("Envio em massa para " + ids.Length +
                    " matrículas confirmadas selecionadas.");
                lblNomeDestinatario.Text = "[nome de cada aluno]";
            }
            lblDataEmail.Text = HttpUtility.HtmlEncode("Santo André, " + DateTime.Today.ToString(
                "dd 'de' MMMM 'de' yyyy", CultureInfo.GetCultureInfo("pt-BR")));
            lblErroPrevia.Visible = false;
            Session[ChavePrevia] = aula;
            Session[ChaveDestinatarios] = ids;
            Session[ChaveToken] = Guid.NewGuid().ToString("N");
            pnlErroAcao.Visible = false;
            pnlPresenca.Visible = true;
            pnlPrevia.Visible = true;
        }

        protected void btnPrevia_Click(object sender, EventArgs e)
        {
            LimparPrevia();
            int curso, turma, aula;
            if (!Selecionada(out curso, out turma, out aula))
            {
                ErroAcao("Selecione uma aula antes de preparar o lembrete em massa.");
                return;
            }
            try
            {
                DataRow dados = AulaAtual(curso, turma, aula);
                if (Convert.ToString(dados["IND_FUTURA"]) != "S")
                {
                    ErroAcao("A aula já começou. Lembretes só podem ser enviados antes do início da aula selecionada; use Confirmar presença após seu encerramento.");
                    return;
                }
                HashSet<int> confirmados = ConfirmadosNaAula(aula, turma);
                if (confirmados.Count < 2)
                {
                    ErroAcao(confirmados.Count == 0
                        ? "Não há matrículas confirmadas nesta aula para receber lembrete."
                        : "Há apenas um aluno confirmado. Use o ícone de e-mail da linha para enviar um lembrete individual.");
                    return;
                }
                List<int> marcados = MarcadosNoGrid().ToList();
                if (marcados.Any(id => !confirmados.Contains(id)))
                    throw new InvalidOperationException("Seleção de alunos inválida.");
                if (marcados.Count < 2)
                {
                    ErroAcao(marcados.Count == 0
                        ? "Marque ao menos dois alunos no checkbox Lembrete para enviar em massa."
                        : "Apenas um aluno está marcado. Use o ícone de e-mail da linha para o envio individual.");
                    return;
                }
                AbrirPrevia(aula, marcados.ToArray(), dados);
            }
            catch (Exception ex)
            {
                System.Diagnostics.Trace.TraceError("Lembrete prévia em massa: " + ex.GetType().FullName);
                ErroAcao(CursoAlunoDAL.MensagemErro(ex, "Não foi possível preparar o lembrete. Confira a aula e os alunos selecionados."));
            }
        }

        protected void rptPresenca_ItemCommand(object source, RepeaterCommandEventArgs e)
        {
            if (e.CommandName != "email") return;
            int curso, turma, aula, id;
            if (!Selecionada(out curso, out turma, out aula) ||
                !int.TryParse(Convert.ToString(e.CommandArgument), out id))
            {
                ErroAcao("Selecione uma aula e um aluno para o lembrete individual.");
                return;
            }
            LimparPrevia();
            try
            {
                DataRow dados = AulaAtual(curso, turma, aula);
                if (Convert.ToString(dados["IND_FUTURA"]) != "S")
                {
                    ErroAcao("A aula já começou. Não é possível enviar o lembrete individual após seu início.");
                    return;
                }
                if (!ConfirmadosNaAula(aula, turma).Contains(id))
                {
                    ErroAcao("Este aluno não possui matrícula confirmada nesta aula.");
                    return;
                }
                AbrirPrevia(aula, new[] { id }, dados);
            }
            catch (Exception ex)
            {
                System.Diagnostics.Trace.TraceError("Lembrete individual: " + ex.GetType().FullName);
                ErroAcao(CursoAlunoDAL.MensagemErro(ex, "Não foi possível preparar o lembrete individual."));
            }
        }

        protected void btnCancelarPrevia_Click(object sender, EventArgs e)
        {
            LimparPrevia();
            pnlPresenca.Visible = Session[ChaveAula] is int;
        }

        protected void btnEnviar_Click(object sender, EventArgs e)
        {
            int curso, turma, aula;
            int[] ids = Session[ChaveDestinatarios] as int[];
            if (!Selecionada(out curso, out turma, out aula) || Session[ChaveToken] == null ||
                !(Session[ChavePrevia] is int) || (int)Session[ChavePrevia] != aula ||
                ids == null || ids.Length == 0 || ids.Distinct().Count() != ids.Length)
            {
                LimparPrevia();
                ErroAcao("A prévia expirou. Selecione novamente os destinatários e confira o lembrete antes de enviar.");
                return;
            }
            string assunto = (txtAssunto.Text ?? "").Trim();
            string mensagem = (txtMensagem.Text ?? "").Trim();
            if (assunto.Length == 0 || assunto.Length > 200 || mensagem.Length == 0 ||
                mensagem.Length > 2000 || !mensagem.Contains(Local))
            {
                var mensagens = new List<string>();
                var campos = new List<string>();
                if (assunto.Length == 0 || assunto.Length > 200)
                { mensagens.Add("Informe o assunto (até 200 caracteres)."); campos.Add(txtAssunto.ID); }
                if (mensagem.Length == 0 || mensagem.Length > 2000 || !mensagem.Contains(Local))
                { mensagens.Add("Informe a mensagem (até 2000 caracteres) e mantenha o local informado."); campos.Add(txtMensagem.ID); }
                pnlPrevia.Visible = true;
                AvisoCurso.Validar(this, mensagens, campos, lblErroPrevia);
                return;
            }
            try
            {
                DataRow dados = AulaAtual(curso, turma, aula);
                if (Convert.ToString(dados["IND_FUTURA"]) != "S")
                {
                    LimparPrevia();
                    ErroAcao("A aula já começou. O lembrete não foi enviado; ele só é permitido antes do início da aula selecionada.");
                    return;
                }
                DataTable lista = _dal.Inscritos(turma);
                Dictionary<int, DataRow> validos = lista.Rows.Cast<DataRow>()
                    .Where(r => Convert.ToString(r["DSC_STATUS"]) == "CONFIRMADO")
                    .ToDictionary(r => Convert.ToInt32(r["ID"]));
                HashSet<int> naAula = new HashSet<int>(_dal.Presencas(aula).Rows.Cast<DataRow>()
                    .Select(r => Convert.ToInt32(r["ID"])));
                if (ids.Any(id => !validos.ContainsKey(id) || !naAula.Contains(id)))
                {
                    LimparPrevia();
                    ErroAcao("A lista de alunos mudou. Nenhum lembrete foi enviado; prepare outra prévia.");
                    return;
                }
                LimparPrevia(); // Consumo único, mesmo em caso de falha parcial no SMTP.
                int enviados = 0, falhas = 0, naoEnviados = 0;
                string interrupcao = "";
                foreach (int id in ids)
                {
                    // Reconsulta o relógio do banco antes de cada destinatário: a aula pode
                    // começar durante um envio em massa, mesmo após a confirmação da prévia.
                    try
                    {
                        DataTable instante = _dal.Aula(aula);
                        if (instante.Rows.Count != 1 || Convert.ToString(instante.Rows[0]["IND_FUTURA"]) != "S")
                        {
                            naoEnviados = ids.Length - enviados - falhas;
                            interrupcao = " Aula iniciada: envio restante interrompido.";
                            break;
                        }
                    }
                    catch (Exception ex)
                    {
                        System.Diagnostics.Trace.TraceError("Lembrete horário: " + ex.GetType().FullName);
                        naoEnviados = ids.Length - enviados - falhas;
                        interrupcao = " Falha ao verificar horário: envio restante interrompido.";
                        break;
                    }
                    DataRow r = validos[id];
                    try
                    {
                        string nome = Convert.ToString(r["DSC_NOME"]);
                        new EnvioEmail().Enviarmail(Convert.ToString(r["DSC_EMAIL"]), assunto,
                            HttpUtility.HtmlEncode(nome), ModeloEmailCurso.Corpo(nome, mensagem));
                        enviados++;
                    }
                    catch (Exception ex)
                    {
                        System.Diagnostics.Trace.TraceError("Lembrete envio: " + ex.GetType().FullName);
                        falhas++;
                    }
                }
                CarregarGrid(aula); // Limpa marcações de destinatários; novo envio exige nova escolha.
                pnlPresenca.Visible = true;
                Aviso("Solicitações aceitas pela classe de e-mail: " + enviados +
                    "; falhas informadas: " + falhas + "; não enviados: " + naoEnviados + "." +
                    interrupcao + " A classe atual pode ocultar erros SMTP; confira o recebimento antes de reenviar.",
                    falhas > 0 || naoEnviados > 0);
            }
            catch (Exception ex)
            {
                System.Diagnostics.Trace.TraceError("Lembrete confirmação: " + ex.GetType().FullName);
                ErroAcao(CursoAlunoDAL.MensagemErro(ex, "Não foi possível confirmar o envio. Confira a turma e tente novamente."));
            }
        }
        protected void btnEditarPresenca_Click(object sender, EventArgs e)
        {
            int curso, turma, aula;
            if (!Selecionada(out curso, out turma, out aula)) { ErroAcao("Selecione uma aula."); return; } 
            try
            {
                DataRow dados = AulaAtual(curso, turma, aula);
                if (Convert.ToString(dados["IND_ENCERRADA"]) != "S") throw new InvalidOperationException("Aula não encerrada.");
                LimparCertificados();
                Session[ChaveModo] = "P_EDIT";
                CarregarGrid(aula);
                pnlPresenca.Visible = true;
                string orientacao = "Revise as presenças; clique em Confirmar presença para recalcular a conclusão.";
                lblAviso.Text = HttpUtility.HtmlEncode(orientacao);
                lblAviso.CssClass = "aviso";
                lblAviso.Visible = true;
                AvisoCurso.Atencao(this, orientacao); // A orientação deve continuar visível após o aviso.
            }
            catch (Exception ex) { ErroAcao(CursoAlunoDAL.MensagemErro(ex, "Não foi possível editar as presenças.")); }
        }

        // Revalida seleção, conclusão, turma e o último horário da agenda em cada operação.
        private Dictionary<int, DataRow> Concluintes(int curso, int turma, int aula, int[] ids)
        {
            DataRow dados = AulaAtual(curso, turma, aula);
            if (Convert.ToString(dados["IND_ENCERRADA"]) != "S" || !PodeCertificar(aula, turma))
                throw new InvalidOperationException("Os certificados só ficam disponíveis depois da última aula e da confirmação de todas as presenças.");
            if (ids == null || ids.Length == 0 || ids.Length != ids.Distinct().Count() || ids.Length > 200)
                throw new InvalidOperationException("Selecione entre 1 e 200 alunos concluídos.");
            Dictionary<int, DataRow> validos = _dal.Inscritos(turma).Rows.Cast<DataRow>()
                .Where(r => Convert.ToString(r["DSC_STATUS"]) == "FINALIZADO")
                .ToDictionary(r => Convert.ToInt32(r["ID"]));
            if (ids.Any(id => !validos.ContainsKey(id)))
                throw new InvalidOperationException("A lista de concluintes mudou. Revise a seleção antes de emitir.");
            return validos;
        }

        protected void btnCertificados_Click(object sender, EventArgs e)
        {
            LimparCertificados();
            int curso, turma, aula;
            if (!Selecionada(out curso, out turma, out aula) || Convert.ToString(Session[ChaveModo]) != "C")
            { ErroAcao("Confirme a presença da última aula antes de emitir certificados."); return; }
            try
            {
                List<int> ids = MarcadosNoGrid().ToList();
                Dictionary<int, DataRow> validos = Concluintes(curso, turma, aula, ids.ToArray());
                lblCursoCertificado.Text = HttpUtility.HtmlEncode(ddlCurso.SelectedItem.Text);
                lblCertificados.Text = HttpUtility.HtmlEncode("Selecionados (" + ids.Count + "): " +
                    string.Join(", ", ids.Select(id => Convert.ToString(validos[id]["DSC_NOME"]) +
                    " (" + Convert.ToString(validos[id]["DSC_EMAIL"]) + ")")));
                txtAssuntoCertificado.Text = "Certificado de conclusão — " + ddlCurso.SelectedItem.Text;
                if (txtAssuntoCertificado.Text.Length > 200)
                    txtAssuntoCertificado.Text = txtAssuntoCertificado.Text.Substring(0, 200);
                txtMensagemCertificado.Text = "Segue em anexo seu certificado de conclusão do curso " +
                    ddlCurso.SelectedItem.Text + ".";
                if (txtMensagemCertificado.Text.Length > 2000)
                    txtMensagemCertificado.Text = txtMensagemCertificado.Text.Substring(0, 2000);
                string nomePrevia = ids.Count == 1 ? Convert.ToString(validos[ids[0]]["DSC_NOME"])
                                                    : "[nome de cada concluinte]";
                lblNomeCertEmail.Text = HttpUtility.HtmlEncode(nomePrevia);
                lblDataCertEmail.Text = HttpUtility.HtmlEncode("Santo André, " + DateTime.Today.ToString(
                    "dd 'de' MMMM 'de' yyyy", CultureInfo.GetCultureInfo("pt-BR")));
                Session[ChaveCertAula] = aula;
                Session[ChaveCertIds] = ids.ToArray();
                Session[ChaveCertToken] = Guid.NewGuid().ToString("N");
                lblErroCertificados.Visible = false;
                pnlErroAcao.Visible = false;
                pnlCertificados.Visible = true;
            }
            catch (Exception ex) { ErroAcao(CursoAlunoDAL.MensagemErro(ex, "Selecione alunos finalizados para emitir certificados.")); }
        }

        protected void btnCancelarCertificados_Click(object sender, EventArgs e)
        {
            LimparCertificados();
            pnlPresenca.Visible = Session[ChaveAula] is int;
        }

        private byte[] PdfCertificado(int id, DataRow aluno)
        {
            int usuario = Convert.ToInt32(aluno["ID_USUARIO"]);
            byte[] pdf = CertificadoCursoPdf.Gerar(_dal.CertificadoDados(id, usuario),
                                                    _dal.CertificadoAulas(id, usuario));
            if (pdf == null || pdf.Length == 0)
                throw new InvalidOperationException("Certificado indisponível para a inscrição selecionada.");
            return pdf;
        }

        protected void btnConfirmarCertificados_Click(object sender, EventArgs e)
        {
            int curso, turma, aula;
            int[] ids = Session[ChaveCertIds] as int[];
            if (!Selecionada(out curso, out turma, out aula) || Session[ChaveCertToken] == null ||
                !(Session[ChaveCertAula] is int) || (int)Session[ChaveCertAula] != aula)
            { LimparCertificados(); ErroAcao("Prévia expirada. Selecione novamente os concluintes."); return; }
            string assunto = (txtAssuntoCertificado.Text ?? "").Trim();
            string mensagem = (txtMensagemCertificado.Text ?? "").Trim();
            if (assunto.Length == 0 || assunto.Length > 200 || mensagem.Length == 0 || mensagem.Length > 2000)
            {
                var mensagens = new List<string>();
                var campos = new List<string>();
                if (assunto.Length == 0 || assunto.Length > 200)
                { mensagens.Add("Informe o assunto (até 200 caracteres)."); campos.Add(txtAssuntoCertificado.ID); }
                if (mensagem.Length == 0 || mensagem.Length > 2000)
                { mensagens.Add("Informe a mensagem (até 2000 caracteres)."); campos.Add(txtMensagemCertificado.ID); }
                pnlCertificados.Visible = true;
                AvisoCurso.Validar(this, mensagens, campos, lblErroCertificados);
                return;
            }
            try
            {
                Dictionary<int, DataRow> validos = Concluintes(curso, turma, aula, ids);
                // PDF anexo exige o SMTP de certificados já existente, sem alterar EnvioEmail.
                SmtpSection smtpConfig = ConfigurationManager.GetSection("system.net/mailSettings/smtp") as SmtpSection;
                if (smtpConfig == null || smtpConfig.Network == null ||
                    string.IsNullOrWhiteSpace(smtpConfig.From) || string.IsNullOrWhiteSpace(smtpConfig.Network.Host))
                    throw new InvalidOperationException("SMTP para certificados não configurado. Configure system.net/mailSettings/smtp.");
                Session.Remove(ChaveCertToken); // Impede duplo envio/refresh.
                pnlCertificados.Visible = false;
                int enviados = 0, falhas = 0;
                using (SmtpClient cliente = new SmtpClient())
                {
                    foreach (int id in ids)
                    {
                        try
                        {
                            Dictionary<int, DataRow> agora = Concluintes(curso, turma, aula, new[] { id });
                            DataRow aluno = agora[id];
                            byte[] pdf = PdfCertificado(id, aluno);
                            using (MemoryStream anexo = new MemoryStream(pdf))
                            using (MailMessage email = new MailMessage())
                            {
                                email.From = new MailAddress(smtpConfig.From);
                                email.To.Add(new MailAddress(Convert.ToString(aluno["DSC_EMAIL"])));
                                email.SubjectEncoding = Encoding.UTF8;
                                email.BodyEncoding = Encoding.UTF8;
                                email.Subject = assunto;
                                email.IsBodyHtml = true;
                                email.Body = ModeloEmailCurso.Completo(Convert.ToString(aluno["DSC_NOME"]), mensagem);
                                email.Attachments.Add(new Attachment(anexo, "certificado-" + id + ".pdf", "application/pdf"));
                                cliente.Send(email);
                            }
                            enviados++;
                        }
                        catch (Exception ex)
                        {
                            System.Diagnostics.Trace.TraceError("Certificado envio: " + ex.GetType().FullName);
                            falhas++;
                        }
                    }
                }
                Session[ChaveCertDownload] = ids;
                CarregarGrid(aula);
                pnlPresenca.Visible = true;
                Aviso("Certificados enviados: " + enviados + "; falhas: " + falhas +
                      ". O botão Baixar certificados selecionados gera um PDF do lote. Confira falhas antes de reenviar.", falhas > 0);
            }
            catch (Exception ex)
            {
                System.Diagnostics.Trace.TraceError("Certificado confirmação: " + ex.GetType().FullName);
                LimparCertificados();
                ErroAcao(CursoAlunoDAL.MensagemErro(ex, "Não foi possível confirmar o envio dos certificados."));
            }
        }

        protected void btnBaixarCertificados_Click(object sender, EventArgs e)
        {
            int curso, turma, aula;
            int[] ids = Session[ChaveCertDownload] as int[];
            bool naPrevia = ids == null && Session[ChaveCertToken] != null &&
                            Session[ChaveCertAula] is int;
            if (naPrevia) ids = Session[ChaveCertIds] as int[];
            if (!Selecionada(out curso, out turma, out aula))
            {
                ErroDownloadCertificados("A seleção da aula expirou. Escolha novamente a turma e a aula.", naPrevia);
                return;
            }
            byte[] arquivo;
            try
            {
                if (naPrevia && (int)Session[ChaveCertAula] != aula)
                    throw new InvalidOperationException("A prévia não corresponde à aula selecionada. Escolha novamente os concluintes.");
                Dictionary<int, DataRow> validos = Concluintes(curso, turma, aula, ids);
                List<byte[]> pdfs = ids.Select(id => PdfCertificado(id, validos[id])).ToList();
                arquivo = CertificadoCursoPdf.Juntar(pdfs);
                if (arquivo == null || arquivo.Length < 5 ||
                    Encoding.ASCII.GetString(arquivo, 0, 5) != "%PDF-")
                    throw new InvalidOperationException("O certificado gerado não é um PDF válido.");
            }
            catch (Exception ex)
            {
                // Detalhe técnico apenas no log do servidor; diagnóstico legível na prévia.
                System.Diagnostics.Trace.TraceError("Certificado download: " + ex);
                string mensagem = ex is InvalidOperationException &&
                    (ex.Message == "A prévia não corresponde à aula selecionada. Escolha novamente os concluintes." ||
                     ex.Message == "A lista de concluintes mudou. Revise a seleção antes de emitir." ||
                     ex.Message == "Certificado indisponível para a inscrição selecionada." ||
                     ex.Message == "Os certificados só ficam disponíveis depois da última aula e da confirmação de todas as presenças.")
                    ? ex.Message
                    : CursoAlunoDAL.MensagemErro(ex,
                        "Não foi possível gerar o PDF. Verifique os dados do concluinte e a biblioteca iTextSharp no servidor.");
                ErroDownloadCertificados(mensagem, naPrevia);
                return;
            }
            // Fora do catch de geração: não interpretar falha ao transmitir a resposta como erro do PDF.
            Response.Clear();
            Response.ContentType = "application/pdf";
            Response.AddHeader("Content-Disposition", "attachment; filename=certificados-turma-" + turma + ".pdf");
            Response.AddHeader("Content-Length", arquivo.Length.ToString(System.Globalization.CultureInfo.InvariantCulture));
            Response.BinaryWrite(arquivo);
            Response.Flush();
            Response.SuppressContent = true;
            Context.ApplicationInstance.CompleteRequest();
        }

        private void ErroDownloadCertificados(string mensagem, bool naPrevia)
        {
            if (naPrevia)
            {
                lblErroCertificados.Text = HttpUtility.HtmlEncode(mensagem);
                lblErroCertificados.Visible = true;
                pnlErroAcao.Visible = false;
                pnlCertificados.Visible = true;
                AvisoCurso.Exibir(this, mensagem, true, lblErroCertificados);
            }
            else ErroAcao(mensagem);
        }

    }
}
