using System;
using System.Configuration;
using System.Data;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net.Mail;
using System.Text.RegularExpressions;
using System.Text;
using System.Web;
using System.Web.UI.WebControls;
using PortalSiga.Model.AreaRestrita.Cursos;
using PortalSiga.OracleDAL.AreaRestrita.Cursos;
using PortalSiga.WebControls;

namespace WebInterface.AreaRestrita.AdmSiga.Cursos
{
    public partial class MinhaArea : PageBase
    {
        #region Propriedades e Variáveis

        private const string ChaveId = "Cursos.MinhaArea.UsuarioId";
        private const string ChaveCpfNovo = "Cursos.MinhaArea.CpfNovo";
        private const string ChaveEdicao = "Cursos.MinhaArea.EditandoDados";
        private const string ChavePreInscricao = "Cursos.MinhaArea.TurmaEmConfirmacao";
        private const string ChaveAvaliacao = "Cursos.MinhaArea.AvaliacaoEmConfirmacao";
        private readonly CursoAlunoDAL _dal = new CursoAlunoDAL();
        private static readonly string[] DominiosEmail = { "@santoandre.sp.gov.br", "@semasa.sp.gov.br",
                                                           "@craisa.com.br", "@sfmsa.sp.gov.br",
                                                           "@emhap.com.br" };

        #endregion

        #region Eventos e Fluxos da Página

        protected void Page_Init(object sender, EventArgs e)
        {
            // Vincula o ViewState à sessão; requer EventValidation/ViewState MAC ativos.
            ViewStateUserKey = Session.SessionID;
            // Dropdowns precisam existir antes de LoadPostData/EventValidation no postback.
            if (IsPostBack && Session[ChaveEdicao] is bool && (bool)Session[ChaveEdicao] &&
                Session[ChaveId] is int)
            {
                try
                {
                    CarregarCombosPerfil();
                    ConfigurarEdicao(true);
                }
                catch (Exception ex)
                {
                    Session.Remove(ChaveEdicao);
                    System.Diagnostics.Trace.TraceError("MinhaArea edição init: " + ex.GetType().FullName);
                    Aviso(CursoAlunoDAL.MensagemErro(ex, "Não foi possível carregar os dados para edição."), true);
                }
            }
            // Recria controles de Repeater a tempo de receber ItemCommand no postback.
            if (IsPostBack && Session[ChaveId] is int)
            {
                try
                {
                    int id = (int)Session[ChaveId];
                    rptCursos.DataSource = _dal.ListarCatalogoPortal(id);
                    rptCursos.DataBind();
                }
                catch (Exception ex)
                {
                    System.Diagnostics.Trace.TraceError("MinhaÁrea init: " + ex.GetType().FullName);
                    Aviso(CursoAlunoDAL.MensagemErro(ex, "Não foi possível carregar seus dados agora."), true);
                }
            }
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            Page.Title = "Minha Área";
            Response.Cache.SetCacheability(HttpCacheability.NoCache);
            Response.Cache.SetNoStore();
            if (!IsPostBack)
            {
                Session.Remove(ChaveEdicao);
                int? usuarioId = Session[ChaveId] as Nullable<int>;
                if (usuarioId.HasValue)
                {
                    try
                    {
                        string resultado;
                        CursoAlunoInfo usuario = _dal.Selecionar(usuarioId.Value.ToString(), out resultado);
                        if (usuario != null && string.IsNullOrEmpty(resultado))
                        {
                            AbrirArea(usuario, "cursos");
                            return;
                        }
                        if (!string.IsNullOrEmpty(resultado))
                        {
                            MostrarIdentificacao();
                            ErroIdentificacao(resultado);
                            return;
                        }
                    }
                    catch (Exception ex)
                    {
                        System.Diagnostics.Trace.TraceError("MinhaArea retorno: " + ex.GetType().FullName);
                        Aviso(CursoAlunoDAL.MensagemErro(ex, "Não foi possível carregar seus dados agora."), true);
                    }
                }
                Session.Remove(ChaveId);
                Session.Remove(ChaveCpfNovo);
                MostrarIdentificacao();
            }
            else if (Session[ChaveEdicao] is bool && (bool)Session[ChaveEdicao])
                ConfigurarEdicao(true);
        }

        protected void btnBuscar_Click(object sender, EventArgs e)
        {
            Session.Remove(ChaveId);
            Session.Remove(ChaveCpfNovo);
            Session.Remove(ChaveEdicao);
            MostrarIdentificacao();
            string cpf = Digitos(txtCpf.Text);
            if (!CpfValido(cpf))
            {
                AvisoCurso.Validar(this, new List<string> { "Informe um CPF válido para continuar." },
                    new List<string> { txtCpf.ID }, lblErro);
                return;
            }
            try
            {
                string resultado;
                CursoAlunoInfo usuario = _dal.SelecionarPorCpf(cpf, out resultado);
                if (!string.IsNullOrEmpty(resultado))
                {
                    ErroIdentificacao(resultado);
                    return;
                }
                if (usuario == null)
                {
                    Session[ChaveCpfNovo] = cpf;
                    CarregarCombosCadastro();
                    MostrarCadastro(cpf);
                    return;
                }
                int id = Convert.ToInt32(usuario.Id);
                Session[ChaveId] = id;
                AbrirArea(usuario, "dados");
            }
            catch (Exception ex)
            {
                System.Diagnostics.Trace.TraceError("MinhaArea consulta: " + ex.GetType().FullName);
                ErroIdentificacao(CursoAlunoDAL.MensagemErro(ex, "Não foi possível consultar o cadastro agora."));
            }
        }

        private void CarregarCombosCadastro()
        {
            Combo(ddlSecretaria, _dal.ComboSecretaria());
            Combo(ddlNivelGeo, _dal.ComboNivelGeo());
            Combo(ddlNivelQgis, _dal.ComboNivelQgis());
        }

        private static void Combo(DropDownList combo, DataTable dados)
        {
            combo.DataSource = dados;
            combo.DataBind();
            combo.Items.Insert(0, new ListItem("Selecione", ""));
        }

        private void CarregarCombosPerfil()
        {
            Combo(ddlSecretariaPerfil, _dal.ComboSecretaria());
            Combo(ddlNivelGeoPerfil, _dal.ComboNivelGeo());
            Combo(ddlNivelQgisPerfil, _dal.ComboNivelQgis());
        }

        private static void SelecionarCombo(DropDownList combo, string valor)
        {
            ListItem item = combo.Items.FindByValue(valor ?? "");
            if (item != null) combo.SelectedValue = item.Value;
        }

        private void ConfigurarEdicao(bool editando)
        {
            txtNome.ReadOnly = txtEmail.ReadOnly = txtTelefone.ReadOnly =
                txtArea.ReadOnly = txtObservacoes.ReadOnly = !editando;
            txtCpfCadastro.ReadOnly = true; // O CPF nao vem do formulario ao salvar.
            txtSecretaria.Visible = txtNivelGeo.Visible = txtNivelQgis.Visible = !editando;
            ddlSecretariaPerfil.Visible = ddlNivelGeoPerfil.Visible = ddlNivelQgisPerfil.Visible = editando;
            btnEditarDados.Visible = !editando;
            btnSalvarDados.Visible = btnCancelarDados.Visible = editando;
            lblRiscoEdicao.Visible = editando;
        }

        protected void btnEditarDados_Click(object sender, EventArgs e)
        {
            int? id = Session[ChaveId] as Nullable<int>;
            if (!id.HasValue)
            {
                MostrarIdentificacao();
                ErroIdentificacao("Sua consulta expirou. Informe o CPF novamente.");
                return;
            }
            try
            {
                string resultado;
                CursoAlunoInfo atual = _dal.Selecionar(id.Value.ToString(), out resultado);
                if (!string.IsNullOrEmpty(resultado) || atual == null)
                {
                    Aviso(!string.IsNullOrEmpty(resultado) ? resultado : "Cadastro indisponível.", true);
                    return;
                }
                AbrirArea(atual, "dados");
                CarregarCombosPerfil();
                SelecionarCombo(ddlSecretariaPerfil, atual.IdSecretaria);
                SelecionarCombo(ddlNivelGeoPerfil, atual.NivelGeo);
                SelecionarCombo(ddlNivelQgisPerfil, atual.NivelQgis);
                Session[ChaveEdicao] = true;
                ConfigurarEdicao(true);
            }
            catch (Exception ex)
            {
                System.Diagnostics.Trace.TraceError("MinhaArea abrir edição: " + ex.GetType().FullName);
                Aviso(CursoAlunoDAL.MensagemErro(ex, "Não foi possível abrir a edição agora."), true);
            }
        }

        protected void btnCancelarDados_Click(object sender, EventArgs e)
        {
            Session.Remove(ChaveEdicao);
            AbrirAba("dados"); // Descarta texto postado e restaura os dados do banco.
        }

        protected void btnSalvarDados_Click(object sender, EventArgs e)
        {
            int? id = Session[ChaveId] as Nullable<int>;
            if (!id.HasValue || !(Session[ChaveEdicao] is bool && (bool)Session[ChaveEdicao]))
            {
                Session.Remove(ChaveEdicao);
                MostrarIdentificacao();
                ErroIdentificacao("Sua edição expirou. Consulte seu CPF novamente.");
                return;
            }
            if (!ValidarFormularioAluno(false)) return;
            string nome = (txtNome.Text ?? "").Trim();
            string email = (txtEmail.Text ?? "").Trim();
            string telefone = Regex.Replace((txtTelefone.Text ?? "").Trim(), @"\D", "");
            string area = (txtArea.Text ?? "").Trim();
            string obs = (txtObservacoes.Text ?? "").Trim();
            try
            {
                string resultado;
                CursoAlunoInfo atual = _dal.Selecionar(id.Value.ToString(), out resultado);
                if (!string.IsNullOrEmpty(resultado) || atual == null)
                {
                    Aviso(!string.IsNullOrEmpty(resultado) ? resultado : "Cadastro indisponível.", true);
                    return;
                }
                CursoAlunoInfo info = new CursoAlunoInfo();
                info.Id = id.Value.ToString();
                info.Cpf = atual.Cpf; // Imutavel, obtido do banco; nao confiar no postback.
                info.Nome = nome;
                info.Email = email;
                info.Telefone = telefone;
                info.Area = area;
                info.IdSecretaria = ddlSecretariaPerfil.SelectedValue;
                info.NivelGeo = ddlNivelGeoPerfil.SelectedValue;
                info.NivelQgis = ddlNivelQgisPerfil.SelectedValue;
                info.Observacoes = obs;
                string erro = _dal.Alterar(info);
                if (!string.IsNullOrEmpty(erro))
                {
                    Aviso(erro, true); // A DAL fornece somente erros previamente higienizados.
                    return;
                }
                Session.Remove(ChaveEdicao);
                AbrirAba("dados");
                if (pnlArea.Visible) Aviso("Dados salvos com sucesso.", false);
            }
            catch (Exception ex)
            {
                System.Diagnostics.Trace.TraceError("MinhaArea salvar dados: " + ex.GetType().FullName);
                Aviso(CursoAlunoDAL.MensagemErro(ex, "Não foi possível salvar seus dados agora."), true);
            }
        }

        protected void btnCadastrar_Click(object sender, EventArgs e)
        {
            string cpf = Session[ChaveCpfNovo] as string;
            if (string.IsNullOrEmpty(cpf) || !CpfValido(cpf))
            {
                MostrarIdentificacao();
                ErroIdentificacao("Sua consulta expirou. Informe o CPF novamente.");
                return;
            }
            MostrarCadastro(cpf);
            if (!ValidarFormularioAluno(true)) return;
            string nome = (txtNomeNovo.Text ?? "").Trim();
            string email = (txtEmailNovo.Text ?? "").Trim();
            CursoAlunoInfo info = new CursoAlunoInfo();
            info.Cpf = cpf;
            info.Nome = nome;
            info.Email = email;
            info.IdSecretaria = ddlSecretaria.SelectedValue;
            info.Area = (txtAreaNovo.Text ?? "").Trim();
            info.Telefone = (txtTelefoneNovo.Text ?? "").Trim();
            info.NivelGeo = ddlNivelGeo.SelectedValue;
            info.NivelQgis = ddlNivelQgis.SelectedValue;
            info.Observacoes = "";
            try
            {
                string novoId = _dal.Incluir(info);
                int id;
                if (!int.TryParse(novoId, out id))
                {
                    ErroCadastro("Não foi possível criar o cadastro. Confira os dados ou contate o suporte.");
                    return;
                }
                string resultado;
                CursoAlunoInfo cadastrado = _dal.Selecionar(id.ToString(), out resultado);
                if (cadastrado == null || !string.IsNullOrEmpty(resultado))
                {
                    ErroCadastro(!string.IsNullOrEmpty(resultado) ? resultado :
                        "Cadastro criado, mas não foi possível carregá-lo agora. Consulte pelo CPF novamente.");
                    return;
                }
                Session.Remove(ChaveCpfNovo);
                Session[ChaveId] = id;
                AbrirArea(cadastrado, "cursos");
                Aviso("Cadastro criado. Agora você pode escolher uma turma.", false);
            }
            catch (Exception ex)
            {
                System.Diagnostics.Trace.TraceError("MinhaArea cadastro: " + ex.GetType().FullName);
                ErroCadastro(CursoAlunoDAL.MensagemErro(ex, "Não foi possível criar o cadastro. Confira os dados ou contate o suporte."));
            }
        }

        // Mesmo fluxo de EduEquipamentos.aspx.cs: acumula erros de todos os campos,
        // anota os IDs correspondentes e chama DisparaMensagemErro uma única vez.
        // Não confia no CPF postado: na edição ele continua vindo do banco.
        private bool ValidarFormularioAluno(bool cadastro)
        {
            Validacao validador = new Validacao();
            List<string> mensagensErro = new List<string>();
            List<string> camposErro = new List<string>();

            TextBox campoNome = cadastro ? txtNomeNovo : txtNome;
            TextBox campoEmail = cadastro ? txtEmailNovo : txtEmail;
            TextBox campoTelefone = cadastro ? txtTelefoneNovo : txtTelefone;
            TextBox campoArea = cadastro ? txtAreaNovo : txtArea;
            DropDownList campoSecretaria = cadastro ? ddlSecretaria : ddlSecretariaPerfil;
            DropDownList campoNivelGeo = cadastro ? ddlNivelGeo : ddlNivelGeoPerfil;
            DropDownList campoNivelQgis = cadastro ? ddlNivelQgis : ddlNivelQgisPerfil;
            string nome = (campoNome.Text ?? "").Trim();
            string email = (campoEmail.Text ?? "").Trim();
            string telefone = (campoTelefone.Text ?? "").Trim();
            string area = (campoArea.Text ?? "").Trim();

            if (!validador.ValidaTXT(this, campoNome) || nome.Length < 3 ||
                nome.Length > 150 || !nome.Contains(" "))
            {
                mensagensErro.Add("Informe seu nome completo (até 150 caracteres).");
                camposErro.Add(campoNome.ID);
            }

            if (!validador.ValidaTXT(this, campoEmail) || email.Length > 150)
            {
                mensagensErro.Add("Informe um e-mail institucional válido (até 150 caracteres).");
                camposErro.Add(campoEmail.ID);
            }
            else
            {
                bool formatoValido = false;
                try
                {
                    MailAddress endereco = new MailAddress(email);
                    formatoValido = string.Equals(endereco.Address, email, StringComparison.OrdinalIgnoreCase);
                }
                catch (FormatException) { }
                catch (ArgumentException) { }
                if (!formatoValido || !DominiosEmail.Any(d =>
                    email.EndsWith(d, StringComparison.OrdinalIgnoreCase)))
                {
                    mensagensErro.Add("Informe um e-mail institucional válido.");
                    camposErro.Add(campoEmail.ID);
                }
            }

            int digitosTelefone = Digitos(telefone).Length;
            if (!validador.ValidaTXT(this, campoTelefone) || telefone.Length > 20 ||
                digitosTelefone < 10 || digitosTelefone > 11)
            {
                mensagensErro.Add("Informe um telefone válido com DDD (10 ou 11 dígitos).");
                camposErro.Add(campoTelefone.ID);
            }

            if (!validador.ValidaTXT(this, campoArea) || area.Length > 100)
            {
                mensagensErro.Add("Informe a área (até 100 caracteres).");
                camposErro.Add(campoArea.ID);
            }

            if (campoSecretaria.SelectedIndex <= 0 ||
                string.IsNullOrWhiteSpace(campoSecretaria.SelectedValue) ||
                campoSecretaria.Items.FindByValue(campoSecretaria.SelectedValue) == null)
            {
                mensagensErro.Add("Selecione uma secretaria válida.");
                camposErro.Add(campoSecretaria.ID);
            }
            if (campoNivelGeo.SelectedIndex <= 0 ||
                string.IsNullOrWhiteSpace(campoNivelGeo.SelectedValue) ||
                campoNivelGeo.Items.FindByValue(campoNivelGeo.SelectedValue) == null)
            {
                mensagensErro.Add("Selecione seu nível de geoprocessamento.");
                camposErro.Add(campoNivelGeo.ID);
            }
            if (campoNivelQgis.SelectedIndex <= 0 ||
                string.IsNullOrWhiteSpace(campoNivelQgis.SelectedValue) ||
                campoNivelQgis.Items.FindByValue(campoNivelQgis.SelectedValue) == null)
            {
                mensagensErro.Add("Selecione seu nível de QGIS.");
                camposErro.Add(campoNivelQgis.ID);
            }

            if (!cadastro && (txtObservacoes.Text ?? "").Trim().Length > 4000)
            {
                mensagensErro.Add("As observações devem ter no máximo 4000 caracteres.");
                camposErro.Add(txtObservacoes.ID);
            }

            if (mensagensErro.Count == 0) return true;
            // O helper do portal destaca os campos e apresenta todos os avisos juntos.
            AvisoCurso.Validar(this, mensagensErro, camposErro, cadastro ? lblCadastroErro : lblAviso);
            return false;
        }

        protected void btnTrocar_Click(object sender, EventArgs e)
        {
            Session.Remove(ChaveId);
            Session.Remove(ChaveCpfNovo);
            Session.Remove(ChaveEdicao);
            txtCpf.Text = "";
            MostrarIdentificacao();
        }

        protected void btnDados_Click(object sender, EventArgs e)
        {
            AbrirAba("dados");
        }

        protected void btnCursos_Click(object sender, EventArgs e)
        {
            AbrirAba("cursos");
        }

        private void AbrirAba(string aba)
        {
            Session.Remove(ChaveEdicao); // Trocar de aba descarta alterações ainda não salvas.
            Session.Remove(ChavePreInscricao);
            Session.Remove(ChaveAvaliacao);
            pnlAcompanhar.Visible = pnlAvaliacao.Visible = false;
            int? id = Session[ChaveId] as Nullable<int>;
            if (!id.HasValue)
            {
                MostrarIdentificacao();
                ErroIdentificacao("Sua consulta expirou. Informe o CPF novamente.");
                return;
            }
            try
            {
                string resultado;
                CursoAlunoInfo usuario = _dal.Selecionar(id.Value.ToString(), out resultado);
                if (!string.IsNullOrEmpty(resultado))
                {
                    Session.Remove(ChaveId);
                    MostrarIdentificacao();
                    ErroIdentificacao(resultado);
                    return;
                }
                if (usuario == null)
                    throw new InvalidOperationException("Cadastro indisponível.");
                AbrirArea(usuario, aba);
            }
            catch (Exception ex)
            {
                System.Diagnostics.Trace.TraceError("MinhaArea abas: " + ex.GetType().FullName);
                Session.Remove(ChaveId);
                MostrarIdentificacao();
                ErroIdentificacao(CursoAlunoDAL.MensagemErro(ex, "Não foi possível carregar seus dados agora."));
            }
        }

        private void AbrirArea(CursoAlunoInfo usuario, string aba)
        {
            pnlIdentificacao.Visible = false;
            pnlCadastro.Visible = false;
            pnlArea.Visible = true;
            lblAviso.Visible = false;
            lblBoasVindas.Text =
                HttpUtility.HtmlEncode((usuario.Nome ?? "")
                                           .Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries)
                                           .FirstOrDefault() ??
                                       "você");
            txtNome.Text = usuario.Nome;
            txtCpfCadastro.Text = FormatarCpf(usuario.Cpf);
            txtEmail.Text = usuario.Email;
            txtTelefone.Text = usuario.Telefone;
            txtArea.Text = usuario.Area;
            txtObservacoes.Text = usuario.Observacoes;
            txtSecretaria.Text = NomeCombo(_dal.ComboSecretaria(), usuario.IdSecretaria);
            txtNivelGeo.Text = NomeCombo(_dal.ComboNivelGeo(), usuario.NivelGeo);
            txtNivelQgis.Text = NomeCombo(_dal.ComboNivelQgis(), usuario.NivelQgis);
            ConfigurarEdicao(false);
            pnlDados.Visible = aba == "dados";
            pnlCursos.Visible = aba == "cursos";
            btnDados.CssClass = pnlDados.Visible ? "btnCampos-ativo" : "btnCampos";
            btnCursos.CssClass = pnlCursos.Visible ? "btnCampos-ativo" : "btnCampos";
            if (pnlCursos.Visible)
                CarregarCursos(Convert.ToInt32(usuario.Id));
        }

        private static string NomeCombo(DataTable dados, string id)
        {
            foreach (DataRow linha in dados.Rows)
                if (Convert.ToString(linha["COD"]) == id)
                    return Convert.ToString(linha["DSC"]);
            return "Não informado";
        }

        private void CarregarCursos(int id)
        {
            try
            {
                rptCursos.DataSource = _dal.ListarCatalogoPortal(id);
                rptCursos.DataBind();
            }
            catch (Exception ex)
            {
                System.Diagnostics.Trace.TraceError("MinhaArea cursos: " + ex.GetType().FullName);
                rptCursos.DataSource = null;
                rptCursos.DataBind();
                Aviso(CursoAlunoDAL.MensagemErro(ex, "Não foi possível carregar os cursos agora."), true);
            }
        }

        protected void rptCursos_ItemCommand(object source, RepeaterCommandEventArgs e)
        {
            int? usuario = Session[ChaveId] as Nullable<int>;
            int argumento;
            if (!usuario.HasValue)
            {
                MostrarIdentificacao();
                ErroIdentificacao("Sua consulta expirou. Informe o CPF novamente.");
                return;
            }
            if (!int.TryParse(Convert.ToString(e.CommandArgument), out argumento))
            {
                AbrirAba("cursos");
                Aviso("Ação inválida.", true);
                return;
            }
            byte[] certificadoPdf = null;
            try
            {
                // Revalida a ação no catálogo corrente: postback não é autoridade.
                DataTable catalogo = _dal.ListarCatalogoPortal(usuario.Value);
                DataRow linha = catalogo.Rows.Cast<DataRow>().FirstOrDefault(r =>
                {
                    string status = Convert.ToString(r["DSC_STATUS_PORTAL"]);
                    if (e.CommandName == "inscrever")
                        return status == "Disponível" && Convert.ToString(r["ID_ESPERA"]) == "" &&
                               Convert.ToString(r["ID_TURMA"]) == argumento.ToString();
                    if (e.CommandName == "certificado" || e.CommandName == "avaliar")
                        return status == "Finalizado" && Convert.ToString(r["IND_CERTIFICADO_DISPONIVEL"]) == "S" &&
                               Convert.ToString(r["ID_CERTIFICADO"]) == argumento.ToString();
                    if (e.CommandName == "acompanhar" || e.CommandName == "cancelarInscricao")
                        return (status == "Inscrito" || status == "Em andamento") &&
                               Convert.ToString(r["ID_INSCRICAO_ATIVA"]) == argumento.ToString();
                    if (e.CommandName == "entrar")
                        return (status == "Lista de Espera" || status == "Curso Iniciado" ||
                                status == "Cancelado" || status == "Turma Cancelada" ||
                                status == "Disponível") &&
                               Convert.ToString(r["IND_MATRICULADO"]) == "N" &&
                               Convert.ToString(r["ID_ESPERA"]) == "" && Convert.ToString(r["ID_CURSO"]) == argumento.ToString();
                    if (e.CommandName == "sair")
                        return status != "Finalizado" &&
                               Convert.ToString(r["IND_MATRICULADO"]) == "N" &&
                               Convert.ToString(r["ID_ESPERA"]) == argumento.ToString();
                    return false;
                });
                if (linha == null) throw new InvalidOperationException("Ação não disponível.");
                if (e.CommandName == "inscrever")
                {
                    int idTurma = Convert.ToInt32(linha["ID_TURMA"]);
                    DataTable aulas = _dal.AulasMinhaTurma(idTurma);
                    AbrirAba("cursos");
                    lblAcompanharTitulo.Text = HttpUtility.HtmlEncode(Convert.ToString(linha["NOM_CURSO"]));
                    lblAcompanharStatus.Text = "Disponível para inscrição";
                    string descricao = Convert.ToString(linha["DSC_CURSO"]);
                    lblAcompanharDescricao.Text = HttpUtility.HtmlEncode(
                        string.IsNullOrWhiteSpace(descricao) ? "Não informada" : descricao);
                    lblAcompanharTurma.Text = HttpUtility.HtmlEncode(idTurma + " / " + Convert.ToString(linha["DSC_FORMATO"]) +
                        " · " + Convert.ToString(linha["DSC_SITUACAO_TURMA"]));
                    lblAcompanharData.Text = "Ainda não confirmada";
                    lblRotuloTurma.Text = "Turma disponível";
                    lblRotuloData.Text = "Data da inscrição";
                    rptAulasMinhaTurma.DataSource = aulas;
                    rptAulasMinhaTurma.DataBind();
                    btnConfirmarInscricao.Visible = btnCancelarPreInscricao.Visible = lblAvisoPreInscricao.Visible = true;
                    btnFecharAcompanhar.Visible = false;
                    Session[ChavePreInscricao] = idTurma;
                    pnlAcompanhar.Visible = true;
                }
                else if (e.CommandName == "cancelarInscricao")
                {
                    _dal.CancelarMinhaInscricao(usuario.Value, argumento);
                    AbrirAba("cursos");
                    Aviso("Inscrição cancelada. Se esta turma ainda não tiver começado e houver vaga, você poderá se inscrever novamente. Não entrou automaticamente na lista de espera.", false);
                }
                else if (e.CommandName == "acompanhar")
                {
                    Session.Remove(ChavePreInscricao);
                    int idTurma = Convert.ToInt32(linha["ID_TURMA_EXIBICAO"]);
                    DataTable aulas = _dal.AulasMinhaTurma(idTurma);
                    AbrirAba("cursos");
                    lblAcompanharTitulo.Text = HttpUtility.HtmlEncode(Convert.ToString(linha["NOM_CURSO"]));
                    lblAcompanharStatus.Text = HttpUtility.HtmlEncode(Convert.ToString(linha["DSC_STATUS_PORTAL"]));
                    string descricao = Convert.ToString(linha["DSC_CURSO"]);
                    lblAcompanharDescricao.Text = HttpUtility.HtmlEncode(
                        string.IsNullOrWhiteSpace(descricao) ? "Não informada" : descricao);
                    lblAcompanharTurma.Text = HttpUtility.HtmlEncode(
                        idTurma + " / " + Convert.ToString(linha["DSC_FORMATO"]) +
                        " · " + Convert.ToString(linha["DSC_SITUACAO_TURMA"]));
                    lblAcompanharData.Text = linha["DTA_INSCRICAO"] == DBNull.Value
                        ? "Não disponível"
                        : Convert.ToDateTime(linha["DTA_INSCRICAO"]).ToString("dd/MM/yyyy HH:mm",
                            System.Globalization.CultureInfo.GetCultureInfo("pt-BR"));
                    rptAulasMinhaTurma.DataSource = aulas;
                    rptAulasMinhaTurma.DataBind();
                    lblRotuloTurma.Text = "Sua turma";
                    lblRotuloData.Text = "Data da sua inscrição";
                    btnConfirmarInscricao.Visible = btnCancelarPreInscricao.Visible = lblAvisoPreInscricao.Visible = false;
                    btnFecharAcompanhar.Visible = true;
                    pnlAcompanhar.Visible = true;
                }
                else if (e.CommandName == "entrar")
                {
                    _dal.EntrarEspera(usuario.Value, argumento);
                    AbrirAba("cursos");
                    Aviso("Você entrou na lista de espera. O aviso por e-mail não reserva a vaga.", false);
                }
                else if (e.CommandName == "sair")
                {
                    _dal.SairEspera(usuario.Value, argumento);
                    AbrirAba("cursos");
                    Aviso("Saída da lista registrada; histórico preservado.", false);
                }
                else if (e.CommandName == "avaliar")
                {
                    DataTable anterior = _dal.AvaliacaoMinha(argumento, usuario.Value);
                    AbrirAba("cursos");
                    lblAvaliacaoCurso.Text = HttpUtility.HtmlEncode(Convert.ToString(linha["NOM_CURSO"]));
                    lblErroAvaliacao.Visible = false;
                    lblDataAvaliacao.Visible = anterior.Rows.Count == 1;
                    if (anterior.Rows.Count == 1)
                    {
                        DataRow notaAnterior = anterior.Rows[0];
                        ddlNotaAvaliacao.SelectedValue = Convert.ToString(notaAnterior["NUM_NOTA"]);
                        ddlNotaAvaliacao.Enabled = false;
                        txtAvaliacao.Text = Convert.ToString(notaAnterior["DSC_AVALIACAO"]);
                        txtAvaliacao.ReadOnly = true;
                        lblDataAvaliacao.Text = HttpUtility.HtmlEncode("Avaliação enviada em " +
                            Convert.ToDateTime(notaAnterior["DTA_AVALIACAO"]).ToString("dd/MM/yyyy HH:mm") +
                            ". O envio é único e não pode ser editado.");
                        btnEnviarAvaliacao.Visible = false;
                    }
                    else if (anterior.Rows.Count == 0)
                    {
                        ddlNotaAvaliacao.SelectedValue = "";
                        ddlNotaAvaliacao.Enabled = true;
                        txtAvaliacao.ReadOnly = false;
                        txtAvaliacao.Text = "";
                        btnEnviarAvaliacao.Visible = true;
                        Session[ChaveAvaliacao] = argumento;
                    }
                    else throw new InvalidOperationException("Avaliação indisponível.");
                    pnlAvaliacao.Visible = true;
                }
                else if (e.CommandName == "certificado")
                {
                    certificadoPdf = CertificadoCursoPdf.Gerar(_dal.CertificadoDados(argumento, usuario.Value),
                                                                 _dal.CertificadoAulas(argumento, usuario.Value));
                    if (certificadoPdf == null) throw new InvalidOperationException("Certificado indisponível.");
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Trace.TraceError("MinhaArea ação no grid: " + ex.GetType().FullName);
                AbrirAba("cursos");
                Aviso(CursoAlunoDAL.MensagemErro(ex, "Não foi possível concluir esta ação. Recarregue os cursos e confira o status."), true);
                return;
            }
            if (certificadoPdf != null)
            {
                Response.Clear();
                Response.ContentType = "application/pdf";
                Response.AddHeader("Content-Disposition", "attachment; filename=certificado-" + argumento + ".pdf");
                Response.BinaryWrite(certificadoPdf);
                Response.End();
            }
        }

        private void ErroAvaliacao(string mensagem)
        {
            lblErroAvaliacao.Text = HttpUtility.HtmlEncode(mensagem);
            lblErroAvaliacao.Visible = true;
            pnlAvaliacao.Visible = true;
            AvisoCurso.Exibir(this, mensagem, true, lblErroAvaliacao);
        }

        protected void btnEnviarAvaliacao_Click(object sender, EventArgs e)
        {
            int? usuario = Session[ChaveId] as Nullable<int>;
            int? inscricao = Session[ChaveAvaliacao] as Nullable<int>;
            if (!usuario.HasValue || !inscricao.HasValue)
            {
                Session.Remove(ChaveAvaliacao);
                pnlAvaliacao.Visible = false;
                AbrirAba("cursos");
                Aviso("A prévia da avaliação expirou. Abra o curso novamente.", true);
                return;
            }
            int nota;
            string texto = (txtAvaliacao.Text ?? "").Trim();
            if (!int.TryParse(ddlNotaAvaliacao.SelectedValue, out nota) || nota < 1 || nota > 5 ||
                texto.Length < 1 || texto.Length > 2000 || Encoding.UTF8.GetByteCount(texto) > 4000)
            {
                var mensagens = new List<string>();
                var campos = new List<string>();
                if (!int.TryParse(ddlNotaAvaliacao.SelectedValue, out nota) || nota < 1 || nota > 5)
                { mensagens.Add("Escolha uma nota de 1 a 5."); campos.Add(ddlNotaAvaliacao.ID); }
                if (texto.Length < 1 || texto.Length > 2000 || Encoding.UTF8.GetByteCount(texto) > 4000)
                { mensagens.Add("Escreva até 2000 caracteres (máximo de 4000 bytes em UTF-8)."); campos.Add(txtAvaliacao.ID); }
                pnlAvaliacao.Visible = true;
                AvisoCurso.Validar(this, mensagens, campos, lblErroAvaliacao);
                return;
            }
            try
            {
                bool elegivel = _dal.ListarCatalogoPortal(usuario.Value).Rows.Cast<DataRow>().Any(r =>
                    Convert.ToString(r["DSC_STATUS_PORTAL"]) == "Finalizado" &&
                    Convert.ToString(r["IND_CERTIFICADO_DISPONIVEL"]) == "S" &&
                    Convert.ToString(r["IND_AVALIADO"]) == "N" &&
                    Convert.ToString(r["ID_CERTIFICADO"]) == inscricao.Value.ToString());
                if (!elegivel)
                {
                    Session.Remove(ChaveAvaliacao);
                    AbrirAba("cursos");
                    Aviso("Esta avaliação não está mais disponível. Reabra o curso para conferir a situação.", true);
                    return;
                }
                _dal.EnviarAvaliacao(inscricao.Value, usuario.Value, nota, texto);
                Session.Remove(ChaveAvaliacao);
                AbrirAba("cursos");
                Aviso("Avaliação enviada. Você pode consultá-la pelo botão Ver avaliação; não é possível editá-la.", false);
            }
            catch (Exception ex)
            {
                System.Diagnostics.Trace.TraceError("MinhaArea avaliação: " + ex.GetType().FullName);
                ErroAvaliacao(CursoAlunoDAL.MensagemErro(ex, "Não foi possível enviar a avaliação. Tente novamente."));
            }
        }

        protected void btnFecharAvaliacao_Click(object sender, EventArgs e)
        {
            Session.Remove(ChaveAvaliacao);
            pnlAvaliacao.Visible = false;
        }

        protected void btnConfirmarInscricao_Click(object sender, EventArgs e)
        {
            int? usuario = Session[ChaveId] as Nullable<int>;
            int? turma = Session[ChavePreInscricao] as Nullable<int>;
            Session.Remove(ChavePreInscricao); // Uma confirmação por prévia; impede reenvio acidental.
            if (!usuario.HasValue || !turma.HasValue)
            {
                AbrirAba("cursos");
                Aviso("A prévia expirou. Abra novamente a turma antes de confirmar.", true);
                return;
            }
            try
            {
                bool elegivel = _dal.ListarCatalogoPortal(usuario.Value).Rows.Cast<DataRow>().Any(r =>
                    Convert.ToString(r["DSC_STATUS_PORTAL"]) == "Disponível" &&
                    Convert.ToString(r["ID_ESPERA"]) == "" &&
                    Convert.ToString(r["ID_TURMA"]) == turma.Value.ToString());
                if (!elegivel)
                {
                    AbrirAba("cursos");
                    Aviso("Esta turma deixou de estar disponível. Confira as ofertas atualizadas.", true);
                    return;
                }
                _dal.InscreverEmTurma(usuario.Value, turma.Value); // A package revalida vagas e elegibilidade.
                AbrirAba("cursos");
                Aviso("Matrícula confirmada. A saída da lista de espera foi registrada automaticamente.", false);
            }
            catch (Exception ex)
            {
                System.Diagnostics.Trace.TraceError("MinhaArea confirmar inscrição: " + ex.GetType().FullName);
                AbrirAba("cursos");
                Aviso(CursoAlunoDAL.MensagemErro(ex, "Não foi possível confirmar a inscrição. Confira as ofertas atualizadas."), true);
            }
        }

        protected void btnCancelarPreInscricao_Click(object sender, EventArgs e)
        {
            Session.Remove(ChavePreInscricao);
            AbrirAba("cursos");
        }

        protected void btnFecharAcompanhar_Click(object sender, EventArgs e)
        {
            Session.Remove(ChavePreInscricao);
            pnlAcompanhar.Visible = false;
        }

        private void MostrarIdentificacao()
        {
            Session.Remove(ChaveEdicao);
            Session.Remove(ChavePreInscricao);
            Session.Remove(ChaveAvaliacao);
            pnlAvaliacao.Visible = false;
            ConfigurarEdicao(false);
            pnlIdentificacao.Visible = true;
            pnlCadastro.Visible = false;
            pnlArea.Visible = false;
            lblErro.Visible = false;
            lblAviso.Visible = false;
        }

        private void MostrarCadastro(string cpf)
        {
            pnlIdentificacao.Visible = false;
            pnlCadastro.Visible = true;
            pnlArea.Visible = false;
            txtCpfNovo.Text = FormatarCpf(cpf);
            lblCadastroErro.Visible = false;
        }

        private void ErroIdentificacao(string texto)
        {
            lblErro.Text = HttpUtility.HtmlEncode(texto);
            lblErro.Visible = true;
            AvisoCurso.Exibir(this, texto, true, lblErro);
        }

        private void ErroCadastro(string texto)
        {
            lblCadastroErro.Text = HttpUtility.HtmlEncode(texto);
            lblCadastroErro.Visible = true;
            AvisoCurso.Exibir(this, texto, true, lblCadastroErro);
        }

        private void Aviso(string texto, bool erro)
        {
            lblAviso.Text = HttpUtility.HtmlEncode(texto);
            lblAviso.CssClass = erro ? "mensagem erro" : "mensagem";
            lblAviso.Visible = true;
            AvisoCurso.Exibir(this, texto, erro, lblAviso);
        }

        protected string E(object valor)
        {
            return HttpUtility.HtmlEncode(Convert.ToString(valor));
        }

        protected string Data(object valor)
        {
            return valor == null || valor == DBNull.Value
                       ? "Não agendada"
                       : Convert.ToDateTime(valor).ToString(
                             "dd/MM/yyyy 'às' HH:mm",
                             System.Globalization.CultureInfo.GetCultureInfo("pt-BR"));
        }

        protected string Vagas(object valor)
        {
            int vagas = Math.Max(0, Convert.ToInt32(valor));
            return vagas == 0 ? "Turma lotada (inscrição na lista de espera)"
                   : vagas == 1 ? "1 vaga"
                                : vagas + " vagas";
        }

        private static string Digitos(string s)
        {
            return new string((s ?? "").Where(c => c >= '0' && c <= '9').ToArray());
        }

        private static string FormatarCpf(string cpf)
        {
            return cpf != null && cpf.Length == 11 ? cpf.Substring(0, 3) + "." + cpf.Substring(3, 3) + "." +
                                                         cpf.Substring(6, 3) + "-" + cpf.Substring(9)
                                                   : cpf;
        }

        private static bool CpfValido(string cpf)
        {
            if (cpf == null || cpf.Length != 11 || cpf.All(c => c == cpf[0]))
                return false;
            int soma = 0;
            for (int i = 0; i < 9; i++)
                soma += (cpf[i] - '0') * (10 - i);
            int d = (soma * 10) % 11;
            if ((d == 10 ? 0 : d) != cpf[9] - '0')
                return false;
            soma = 0;
            for (int i = 0; i < 10; i++)
                soma += (cpf[i] - '0') * (11 - i);
            d = (soma * 10) % 11;
            return (d == 10 ? 0 : d) == cpf[10] - '0';
        }

        protected string Status(object x)
        {
            string v = Convert.ToString(x);
            return v == "NAO_FINALIZADO" ? "Não Finalizado" : HttpUtility.HtmlEncode(v);
        }
        #endregion
    }
}
