using PortalSiga.OracleDAL.AreaRestrita.AdmSiga.Equipe;
using PortalSiga.WebControls;
using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Web.Services;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace WebInterface.AreaRestrita.AdmSiga.Equipe
{
    public partial class Atividades : PageBase
    {
        protected string equipeUserLogado;
        protected string idUserLogado;
        protected int contagemFiltroUsuario = 0;

        protected void Page_Load(object sender, EventArgs e)
        {
            // Define qual permissão é necessária para acessar essa página
            PermissaoNecessaria = "AdminSiga";
            //Botão Voltar
            BotaoVoltar.Click += BotaoVoltar_Click;

            if (!IsPostBack)
            {
                CarregarDados();
                CarregaCombos();
            }
        }
        protected void BotaoVoltar_Click(object sender, EventArgs e)
        {
            Response.Redirect("~/AreaRestrita/AdmSiga/MenuEquipe.aspx");
        }
        private bool Valida()
        {
            Validacao validador = new Validacao();
            switch (hdnTipo.Value)
            {
                case "adicionar_atividade":
                case "atualizar_atividade":
                    if (!validador.ValidaTXT(this, txtTituloAtiv, "O título da atividade deve ser informado.")) return false;
                    if (!validador.ValidaTXT(this, txtDescricaoAtv, "A descrição da atividade deve ser informado.")) return false;
                    if (!validador.ValidaDDL(this, ddlStatus, "O status da atividade deve ser informado.")) return false;
                    if (!validador.ValidaDDL(this, ddlUsuariosAtv, "O Usuário da atividade deve ser informado.")) return false;
                    break;
                case "adicionar_usuario":
                case "editar_usuario":
                    if (!validador.ValidaTXT(this, txtNomeUsuario, "O nome do usuário deve ser informado.")) return false;
                    if (!validador.ValidaDDL(this, ddlEquipe, "A equipe do usuário deve ser informada.")) return false;
                    if (!validador.ValidaTXT(this, txtCorUsuario, "A cor do usuário deve ser informada.")) return false;
                    if (!validador.ValidaDDL(this, ddlStatusUsuario, "O status do usuário deve ser informado.")) return false;
                    if (!validador.ValidaTXT(this, txtEmail, "O email do usuário deve ser informado.")) return false;
                    break;
            }
            return true;
        }
        private void EmailAtividade()
        {
            string priority = "";
            switch (Convert.ToInt32(radioPrioridade.SelectedValue))
            {
                case 0: priority = "Sem Prioridade"; break;
                case 1: priority = "Baixa"; break;
                case 2: priority = "Moderada"; break;
                case 3: priority = "Alta"; break;
                case 4: priority = "Muito Alta"; break;
            }
            DataTable dtUsers = new AtividadesDAL().ListarUsuarios();
            if (dtUsers.Rows.Count > 0)
            {
                DataView dvUsers = new DataView(dtUsers);

                // Corrigindo a formatação do filtro
                dvUsers.RowFilter = $"ID = {Convert.ToInt32(ddlUsuariosAtv.SelectedValue)}";

                // Verifica se encontrou resultados e obtém o nome do usuário
                if (dvUsers.Count > 0)
                {
                    txtNomeUsuario.Text = dvUsers[0]["DSC_NOME"].ToString();
                    txtEmail.Text = dvUsers[0]["DSC_EMAIL"].ToString();
                }
            }
            else
            {
                ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                "swalPadrao('Atenção!', 'Nenhum usuário encontrado.', 'warning')", true);
            }
            // Enviar email
            string strHTML = "<br /><br />Uma atividade foi direcionada para você: " + txtTituloAtiv.Text + ", de prioridade: " + priority + ".";
            strHTML += "<br /><br />Descrição:";
            strHTML += "<br />";
            strHTML += txtDescricaoAtv.Text;
            strHTML += "<br />";
            if (hdnTipo.Value == "atualizar_atividade")
            {
                strHTML += "<br /><br />Última Observação:";
                strHTML += "<br />";
                strHTML += new AtividadesDAL().SelecionarUltimaObservacao(Convert.ToInt32(hdnIdAtiv.Value));
            }
            strHTML += "<br />";
            new EnvioEmail().Enviarmail(txtEmail.Text, "Uma atividade foi direcionada para você!  ", txtNomeUsuario.Text, strHTML);
        }

        #region Carregar Dados 
        private void CarregaCombos()
        {
            // 1. Garante que equipeUserLogado esteja sempre carregado e normalizado
            if (string.IsNullOrEmpty(equipeUserLogado))
            {
                string EmailLogado = SessaoUsuario.LoginUsuario;
                if (!string.IsNullOrEmpty(EmailLogado))
                {
                    EmailLogado = EmailLogado.Split(' ')[0].ToString();
                    DataTable dtUser = new AtividadesDAL().SelecionarEquipe(EmailLogado);
                    if (dtUser.Rows.Count > 0)
                    {
                        idUserLogado = dtUser.Rows[0]["ID"].ToString();
                        equipeUserLogado = dtUser.Rows[0]["DSC_EQUIPE"].ToString().Trim().ToUpper();
                        txtCorUsuario.Text = dtUser.Rows[0]["DSC_COR"].ToString();
                    }
                }
            }
            else
            {
                equipeUserLogado = equipeUserLogado.Trim().ToUpper();
            }

            // 2. Busca os dados da DAL
            DataTable dt = new AtividadesDAL().ComboUsuario();
            DataTable dtFinal = dt.Clone();

            // 3. Adiciona o item padrão "Sem direcionamento"
            DataRow drSem = dtFinal.NewRow();
            drSem["COD"] = 0;
            drSem["DSC"] = "Sem direcionamento";
            dtFinal.Rows.Add(drSem);

            // 4. Se for GERENCIAL, importa todos sem filtrar
            if (equipeUserLogado == "GERENCIAL")
            {
                foreach (DataRow row in dt.Rows)
                {
                    dtFinal.ImportRow(row);
                }
            }
            else
            {
                // Se NÃO for GERENCIAL, remove "Area Externa" (e variações com acento)
                DataRow[] rowsFiltradas = dt.Select("DSC NOT LIKE '%Area Externa%' AND DSC NOT LIKE '%Área Externa%'");
                foreach (DataRow row in rowsFiltradas)
                {
                    dtFinal.ImportRow(row);
                }
            }

            // 5. Vincula aos DropDownLists
            ddlUsuarios.DataSource = dtFinal;
            ddlUsuariosAtv.DataSource = dtFinal;

            ddlUsuarios.DataBind();
            ddlUsuariosAtv.DataBind();

            // 6. Atualiza o grid de usuários
            DataTable dt2 = new AtividadesDAL().ListarUsuarios();
            rptTabelaDados2.DataSource = dt2;
            rptTabelaDados2.DataBind();
        }
        private void CarregarDados()
        {
            string EmailLogado = SessaoUsuario.LoginUsuario;
            EmailLogado = EmailLogado.Split(' ')[0].ToString();
            DataTable dtUser = new AtividadesDAL().SelecionarEquipe(EmailLogado);
            if (dtUser.Rows.Count > 0)
            {
                idUserLogado = dtUser.Rows[0]["ID"].ToString();
                equipeUserLogado = dtUser.Rows[0]["DSC_EQUIPE"].ToString();
                txtCorUsuario.Text = dtUser.Rows[0]["DSC_COR"].ToString();
            }
            hdnIdUserLogado.Value = idUserLogado;
            // Passando os dados para o frontend (JavaScript)
            Page.ClientScript.RegisterStartupScript(this.GetType(), "setEquipe", $"var equipeUserLogado = '{equipeUserLogado}'; var idUserLogado = '{idUserLogado}';", true);
            if (equipeUserLogado == "GERENCIAL")
            {
                btnGerenciar.Visible = true;
                btnNovaAtv.Visible = true;
                ddlStatus.Items.FindByValue("1").Enabled = true;
                ddlStatus.Items.FindByValue("7").Enabled = true;

                DataTable dt = new AtividadesDAL().Listar();
                if (dt.Rows.Count > 0)
                {
                    // Define a regra de ordenação: Maior prioridade no topo, depois ordem alfabética
                    string regraOrdenacao = "IND_PRIORIDADE DESC, DSC_TITULO ASC";

                    DataView dvIdealizacao = new DataView(dt);
                    dvIdealizacao.RowFilter = "SITUACAO = 'IDEALIZAÇÃO'";
                    dvIdealizacao.Sort = regraOrdenacao;
                    rpIdealizacao.DataSource = dvIdealizacao;
                    rpIdealizacao.DataBind();

                    DataView dvNovo = new DataView(dt);
                    dvNovo.RowFilter = "SITUACAO = 'A INICIAR'";
                    dvNovo.Sort = regraOrdenacao;
                    rpNovo.DataSource = dvNovo;
                    rpNovo.DataBind();

                    DataView dvProgresso = new DataView(dt);
                    dvProgresso.RowFilter = "SITUACAO = 'EM ANDAMENTO'";
                    dvProgresso.Sort = regraOrdenacao;
                    rpProgresso.DataSource = dvProgresso;
                    rpProgresso.DataBind();

                    DataView dvPendencia = new DataView(dt);
                    dvPendencia.RowFilter = "SITUACAO = 'COM PENDÊNCIA'";
                    dvPendencia.Sort = regraOrdenacao;
                    rpPendencia.DataSource = dvPendencia;
                    rpPendencia.DataBind();

                    DataView dvTeste = new DataView(dt);
                    dvTeste.RowFilter = "SITUACAO = 'EM VALIDAÇÃO'";
                    dvTeste.Sort = regraOrdenacao;
                    rpTest.DataSource = dvTeste;
                    rpTest.DataBind();

                    DataView dvFinalizado = new DataView(dt);
                    dvFinalizado.RowFilter = "SITUACAO = 'AGUARDANDO APROVAÇÃO'";
                    dvFinalizado.Sort = regraOrdenacao;
                    rpFinalizado.DataSource = dvFinalizado;
                    rpFinalizado.DataBind();

                    DataView dvAprovado = new DataView(dt);
                    dvAprovado.RowFilter = "SITUACAO = 'HISTÓRICO'";
                    dvAprovado.Sort = regraOrdenacao;
                    rpAprovado.DataSource = dvAprovado;
                    rpAprovado.DataBind();
                }
                else
                {
                    ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                    "swalPadrao('Atenção!', 'Nenhuma atividade foi encontrada.', 'warning')", true);
                }
            }
            else
            {
                contagemFiltroUsuario = 1;
                hdnFiltrosUsuarios.Value += $"{idUserLogado};";
                FiltrarAtividades(hdnFiltrosUsuarios.Value);
                btnGerenciar.Visible = false;
                btnNovaAtv.Visible = false;
                ddlStatus.Items.FindByValue("1").Enabled = false;
                ddlStatus.Items.FindByValue("7").Enabled = false;

            }

            DataTable dtUsers = new AtividadesDAL().ListarUsuarios();
            if (dtUsers.Rows.Count > 0)
            {
                DataView dvUsers = new DataView(dtUsers);
                // Remove inativos e remove o usuário geo/Área Externa do repeater
                dvUsers.RowFilter = "IND_STATUS = '1' AND DSC_EMAIL NOT LIKE '%geo%' AND DSC_NOME NOT LIKE '%Externa%'";
                rpUsersColors.DataSource = dvUsers;
                rpUsersColors.DataBind();
            }
            else
            {
                ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                "swalPadrao('Atenção!', 'Nenhum usuário encontrado.', 'warning')", true);
            }
            AtualizarEstiloBtnAreaExterna();
        }
        protected void btnAreaExterna_Click(object sender, EventArgs e)
        {
            string idParaBuscar = "7";
            string padrao = $"(^|;){idParaBuscar};";

            if (Regex.IsMatch(hdnFiltrosUsuarios.Value, padrao))
            {
                string idParaRemover = "7";
                string padraoInicio = $"^{idParaRemover};";
                string padraoMeio = $";{idParaRemover};";

                string tempValue = Regex.Replace(hdnFiltrosUsuarios.Value, padraoInicio, "");
                hdnFiltrosUsuarios.Value = Regex.Replace(tempValue, padraoMeio, ";");
            }
            else
            {
                hdnFiltrosUsuarios.Value += "7;";
            }

            FiltrarAtividades(hdnFiltrosUsuarios.Value);
            AtualizarEstiloBtnAreaExterna();
        }
        private void AtualizarEstiloBtnAreaExterna()
        {
            // Cor verde usada nos cartões (mesma cor cadastrada para o geo)
            string corVerde = "#008000";
            string estiloBase = "width: auto; padding: 0 10px; cursor: pointer; color: white; border: none; font-weight: bold; border-radius: 12px; height: 30px;";

            if (contagemFiltroUsuario > 0)
            {
                // Se há filtros ativos, verifica se o 7 está selecionado
                string padrao = "(^|;)7;";
                if (Regex.IsMatch(hdnFiltrosUsuarios.Value, padrao))
                {
                    btnAreaExterna.Attributes["style"] = estiloBase + $" background-color: {corVerde};";
                }
                else
                {
                    // Se outro usuário foi clicado e a Área Externa NÃO está no filtro, fica cinza
                    btnAreaExterna.Attributes["style"] = estiloBase + " background-color: #808080;";
                }
            }
            else
            {
                // Quando entra na tela pela primeira vez (sem filtro), fica VERDE LIGADO como todos os outros!
                btnAreaExterna.Attributes["style"] = estiloBase + $" background-color: {corVerde};";
            }
        }
        #endregion

        #region Atividades 
        protected void rpAtividades_ItemDataBound(object sender, RepeaterItemEventArgs e)
        {
            // 1. Verifica se o item é um item de dados
            if (e.Item.ItemType == ListItemType.Item || e.Item.ItemType == ListItemType.AlternatingItem)
            {
                // 2. Encontra o controle Button pelo ID padronizado "btnAtividade"
                Button btn = (Button)e.Item.FindControl("btnAtividade");

                // 3. Garante que o botão foi encontrado antes de tentar usá-lo
                if (btn != null)
                {
                    // A coluna "COR_USUARIO" precisa existir na fonte de dados de TODOS os repeaters
                    string cor = DataBinder.Eval(e.Item.DataItem, "COR_USUARIO")?.ToString();

                    // Pega o ID da atividade e do usuário
                    string idUsuario = DataBinder.Eval(e.Item.DataItem, "ID_USUARIO")?.ToString();
                    string atividadeId = DataBinder.Eval(e.Item.DataItem, "ID")?.ToString();

                    // Captura a prioridade e o título para montar as bolinhas visuais (emoji) no Kanban
                    string prioridade = DataBinder.Eval(e.Item.DataItem, "IND_PRIORIDADE")?.ToString();
                    string titulo = DataBinder.Eval(e.Item.DataItem, "DSC_TITULO")?.ToString();

                    string prefixoPrioridade = "";
                    switch (prioridade)
                    {
                        case "4": prefixoPrioridade = "🔴 "; break; // Muito Alta
                        case "3": prefixoPrioridade = "🟠 "; break; // Alta
                        case "2": prefixoPrioridade = "🟡 "; break; // Moderada
                        case "1": prefixoPrioridade = "🟢 "; break; // Baixa
                    }

                    // Define o novo texto do botão no Kanban (Ex: "🔴 Camada Outdoors")
                    btn.Text = prefixoPrioridade + titulo;


                    // 5. Aplica o estilo dinamicamente
                    if (!string.IsNullOrEmpty(cor))
                    {
                        string estilo = $"--user-color: {cor};";
                        btn.Attributes["style"] = estilo;
                    }

                    //Recarrega as variáveis idUserLogado e equipeUserLogado
                    string EmailLogado = SessaoUsuario.LoginUsuario;
                    EmailLogado = EmailLogado.Split(' ')[0].ToString();
                    DataTable dtUser = new AtividadesDAL().SelecionarEquipe(EmailLogado);
                    if (dtUser.Rows.Count > 0)
                    {
                        idUserLogado = dtUser.Rows[0]["ID"].ToString();
                        equipeUserLogado = dtUser.Rows[0]["DSC_EQUIPE"].ToString();
                    }

                    btn.Attributes["draggable"] = "true";
                    btn.Attributes["ondragstart"] = "drag(event)";
                    btn.Attributes["data-activity-id"] = atividadeId;
                    btn.Attributes["user-activity-id"] = idUsuario;
                    btn.Attributes["equipe-User-Logado"] = equipeUserLogado;
                    btn.Attributes["id-User-Logado"] = idUserLogado;
                }
            }
        }
        protected void EditarAtividade_ItemCommand(object source, RepeaterCommandEventArgs e)
        {
            if (e.CommandName == "Editar")
            {
                string idDaAtividade = e.CommandArgument.ToString();

                EditarAtividade(idDaAtividade);
            }
        }
        public void EditarAtividade(object EvalID)
        {
            string id = EvalID.ToString();
            hdnIdAtiv.Value = id;
            lblTituloModalAtv.Text = "Editar Atividade";
            btnSalvarAtv.Text = "Salvar";
            hdnTipo.Value = "editar";
            DataTable dt = new AtividadesDAL().SelecionarAtividade(id);

            CarregarDados();
            CarregaCombos();
            txtObservacao.Enabled = true;
            txtTituloAtiv.Text = string.Empty;
            txtDescricaoAtv.Text = string.Empty;
            txtObservacao.Text = string.Empty;
            ddlUsuariosAtv.SelectedIndex = -1;

            if (equipeUserLogado == "GERENCIAL")
            {
                txtTituloAtiv.Enabled = true;
                txtDescricaoAtv.Enabled = true;
            }
            else
            {
                txtTituloAtiv.Enabled = false;
                txtDescricaoAtv.Enabled = false;
            }
            txtTituloAtiv.Text = dt.Rows[0]["DSC_TITULO"].ToString();
            txtDescricaoAtv.Text = dt.Rows[0]["DSC_ATIVIDADE"].ToString();
            hdnIdUserAtiv.Value = dt.Rows[0]["ID_USUARIO"].ToString();
            radioPrioridade.SelectedValue = dt.Rows[0]["IND_PRIORIDADE"].ToString();

            // 1. Regra para Status e Usuário (Quem é dono, se estiver sem dono, ou se for GERENCIAL pode alterar)
            if (Convert.ToInt32(idUserLogado) == Convert.ToInt32(hdnIdUserAtiv.Value) || Convert.ToInt32(hdnIdUserAtiv.Value) == 0 || equipeUserLogado == "GERENCIAL")
            {
                ddlStatus.Enabled = true;
                ddlUsuariosAtv.Enabled = true;

                if (equipeUserLogado == "GERENCIAL")
                {
                    ddlStatus.Items.FindByValue("1").Enabled = true;
                    ddlStatus.Items.FindByValue("7").Enabled = true;
                }
                else
                {
                    ddlStatus.Items.FindByValue("1").Enabled = false;
                    ddlStatus.Items.FindByValue("7").Enabled = false;
                }
            }
            else
            {
                ddlStatus.Enabled = false;
                ddlUsuariosAtv.Enabled = false;
            }

            // 2. Regra EXCLUSIVA para Prioridade (Apenas GERENCIAL pode alterar)
            if (equipeUserLogado == "GERENCIAL")
            {
                radioPrioridade.Enabled = true;
            }
            else
            {
                radioPrioridade.Enabled = false;
            }

            if (dt.Rows[0]["NOME_USUARIO"].ToString() != "")
            {
                //ddlUsuariosAtv.SelectedValue = dt.Rows[0]["ID_USUARIO"].ToString();
                string idUsuarioBanco = dt.Rows[0]["ID_USUARIO"].ToString();

                // Limpa a seleção atual para evitar conflitos
                ddlUsuariosAtv.ClearSelection();

                // Tenta encontrar o item na lista antes de selecionar
                ListItem itemUsuario = ddlUsuariosAtv.Items.FindByValue(idUsuarioBanco);

                if (itemUsuario != null)
                {
                    itemUsuario.Selected = true;
                }
                else
                {
                    // Caso o usuário não exista na lista (ex: inativo), define para o primeiro item (Sem direcionamento)
                    ddlUsuariosAtv.SelectedIndex = 0;
                }
            }
            else
            {
                ddlUsuariosAtv.SelectedIndex = 0;
            }
            ddlStatus.SelectedValue = dt.Rows[0]["ID_SITUACAO"].ToString();

            ScriptManager.RegisterStartupScript(this, GetType(), "esconderLoading", "esconderLoading();", true);
            ScriptManager.RegisterStartupScript(this, GetType(), "abrirModalAtv", "openModal('atividade');", true);

        }
        protected void btnSalvarAtv_Click(object sender, EventArgs e)
        {
            switch (hdnTipo.Value)
            {
                case "adicionar":
                    if (Valida())
                    {
                        hdnIdAtiv.Value = new AtividadesDAL().AdicionarAtividade(txtTituloAtiv.Text, txtDescricaoAtv.Text, Convert.ToInt32(radioPrioridade.SelectedValue), Convert.ToInt32(ddlStatus.SelectedValue), Convert.ToInt32(ddlUsuariosAtv.SelectedValue));
                        if (ddlUsuariosAtv.SelectedItem.Text != "Sem direcionamento")
                        {
                            EmailAtividade();
                        }
                        EditarAtividade(hdnIdAtiv.Value);
                    }
                    break;
                case "editar":
                    if (Valida())
                    {
                        string strUsrGravado = new AtividadesDAL().SelecionarAtividade(hdnIdAtiv.Value).Rows[0]["NOME_USUARIO"].ToString();

                        if (string.IsNullOrEmpty(equipeUserLogado))
                        {
                            string EmailLogado = SessaoUsuario.LoginUsuario;
                            if (!string.IsNullOrEmpty(EmailLogado))
                            {
                                EmailLogado = EmailLogado.Split(' ')[0].ToString();
                                DataTable dtUser = new AtividadesDAL().SelecionarEquipe(EmailLogado);
                                if (dtUser.Rows.Count > 0)
                                {
                                    idUserLogado = dtUser.Rows[0]["ID"].ToString();
                                    equipeUserLogado = dtUser.Rows[0]["DSC_EQUIPE"].ToString().Trim().ToUpper();
                                }
                            }
                        }

                        if (equipeUserLogado != "GERENCIAL" && (ddlStatus.SelectedValue == "1" || ddlStatus.SelectedValue == "7"))
                        {
                            ClientScript.RegisterClientScriptBlock(GetType(), "alert", "swalPadrao('Atenção!', 'Você não tem permissão para alterar para este Status.', 'error');", true);
                            return;
                        }

                        new AtividadesDAL().AlterarAtividade(Convert.ToInt32(hdnIdAtiv.Value), txtTituloAtiv.Text, txtDescricaoAtv.Text, Convert.ToInt32(radioPrioridade.SelectedValue), Convert.ToInt32(ddlStatus.SelectedValue), Convert.ToInt32(ddlUsuariosAtv.SelectedValue));
                        if (ddlUsuariosAtv.SelectedItem.Text != "Sem direcionamento")
                        {
                            if (ddlUsuariosAtv.SelectedItem.Text != strUsrGravado)
                                EmailAtividade();
                        }
                    }
                    break;
            }
            ClientScript.RegisterClientScriptBlock(GetType(), "alert", "swalPadrao('Sucesso!', 'Atividade Salva.');", true);
            CarregaCombos();
            CarregarDados();
        }
        #endregion

        #region Observações 
        public void AbrirObservacoes()
        {
            DataTable dt = new AtividadesDAL().ListarObs(Convert.ToInt32(hdnIdAtiv.Value));

            rptTabelaDados1.DataSource = dt;
            rptTabelaDados1.DataBind();

            ScriptManager.RegisterStartupScript(this, GetType(), "esconderLoading", "esconderLoading();", true);
            ScriptManager.RegisterStartupScript(this, GetType(), "abrirModalObs", "openModal('observacoes');", true);
        }
        protected void btnVerObs_Click(object sender, EventArgs e)
        {
            if (hdnTipo.Value == "editar")
            {
                AbrirObservacoes();
            }
            else if (hdnTipo.Value == "adicionar")
            {
                ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                        "swalPadrao('Atenção!', 'Adicione a atividade antes de incluir observações.', 'warning');", true);

                ScriptManager.RegisterStartupScript(this, GetType(), "abrirModalAtv", "openModal('atividade');", true);
            }
        }
        protected void btnTabelaDados1_Click(object sender, EventArgs e)
        {
            hdnIdObs.Value = hfIdRegistro1.Value;

            DataTable dt = new AtividadesDAL().SelecionarObs(Convert.ToInt32(hdnIdObs.Value));
            txtObservacao.Text = dt.Rows[0]["DSC_OBSERVACAO"].ToString();
            hdnIdUserObs.Value = dt.Rows[0]["ID_USUARIO"].ToString();

            switch (hfAcao1.Value)
            {
                case "editar":
                    txtObservacao.Enabled = true;
                    btnObservacao.Text = "Salvar";
                    break;
                case "ver":
                    txtObservacao.Enabled = false;
                    btnObservacao.Text = "Fechar";
                    break;
            }
            ScriptManager.RegisterStartupScript(this, GetType(), "abrirModalObs", "openModal('observacoes');", true);
        }
        protected void btnObservacao_Click(object sender, EventArgs e)
        {
            if (btnObservacao.Text == "Incluir")
            {
                int idAtividade;
                int idUsuarioLogado;

                if (string.IsNullOrWhiteSpace(txtObservacao.Text))
                {
                    ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                        "swalPadrao('Atenção!', 'Preencha a observação corretamente.', 'error');", true);
                    AbrirObservacoes();
                    return;
                }

                if (!int.TryParse(hdnIdAtiv.Value, out idAtividade))
                {
                    ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                        "swalPadrao('Atenção!', 'ID da atividade inválido.', 'error');", true);
                    return;
                }

                if (!int.TryParse(hdnIdUserLogado.Value, out idUsuarioLogado))
                {
                    CarregarDados();
                }

                if (!int.TryParse(hdnIdUserLogado.Value, out idUsuarioLogado))
                {
                    ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                        "swalPadrao('Atenção!', 'ID do usuário logado inválido.', 'error');", true);
                    return;
                }

                new AtividadesDAL().InserirObs(idAtividade, txtObservacao.Text, idUsuarioLogado);

                btnObservacao.Text = "Incluir";
                txtObservacao.Text = string.Empty;
                txtObservacao.Enabled = true;
            }
            else
            {

                switch (hfAcao1.Value)
                {
                    case "editar":
                        if (!string.IsNullOrWhiteSpace(hdnIdObs.Value) && !string.IsNullOrWhiteSpace(txtObservacao.Text))
                        {
                            if (hdnIdUserObs.Value == hdnIdUserLogado.Value)
                            {
                                new AtividadesDAL().AlterarObs(Convert.ToInt32(hdnIdObs.Value), txtObservacao.Text);
                            }
                            else
                            {
                                ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                                "swalPadrao('Atenção!', 'Não é possível alterar uma observação de outro usuário.', 'error');", true);
                            }

                            btnObservacao.Text = "Incluir";
                            txtObservacao.Text = string.Empty;
                            txtObservacao.Enabled = true;
                        }
                        else
                        {
                            ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                                "swalPadrao('Atenção!', 'Preencha a observação corretamente.', 'error')", true);
                        }

                        break;
                    case "ver":
                        btnObservacao.Text = "Incluir";
                        txtObservacao.Text = string.Empty;
                        txtObservacao.Enabled = true;
                        break;
                }
            }
            AbrirObservacoes();
        }
        protected void btnVoltarObs_Command(object sender, CommandEventArgs e)
        {
            ScriptManager.RegisterStartupScript(this, GetType(), "esconderLoading", "closeModal();", true);

            EditarAtividade(hdnIdAtiv.Value);

            ScriptManager.RegisterStartupScript(this, GetType(), "esconderLoading", "openModal('atividade');", true);
        }
        #endregion

        #region Gerencial 
        protected void btnNovaAtv_Click(object sender, EventArgs e)
        {
            AbrirNovaAtv();
        }
        public void AbrirNovaAtv()
        {
            lblTituloModalAtv.Text = "Nova Atividade";
            btnSalvarAtv.Text = "Incluir";
            hdnTipo.Value = "adicionar";
            ddlStatus.SelectedIndex = -1;
            ddlUsuariosAtv.SelectedIndex = -1;
            txtTituloAtiv.Text = string.Empty;
            txtDescricaoAtv.Text = string.Empty;
            txtObservacao.Text = string.Empty;
            radioPrioridade.SelectedValue = "0";

            // Garante que para nova atividade (que só o gerencial acessa) o campo esteja habilitado
            radioPrioridade.Enabled = true;

            ScriptManager.RegisterStartupScript(this, GetType(), "esconderLoading", "esconderLoading();", true);
            ScriptManager.RegisterStartupScript(this, GetType(), "abrirModalAtv", "openModal('atividade');", true);
        }
        protected void btnTabelaDados2_Click(object sender, EventArgs e)
        {
            hdnIdUserGrid.Value = hfIdRegistro2.Value;
            DataTable dt = new AtividadesDAL().SelecionarUsuario(hdnIdUserGrid.Value);
            hdnTipo.Value = "editar_usuario";
            btnSalvarUsuario.Text = "Salvar";

            switch (hfAcao2.Value)
            {
                case "editar":
                    txtNomeUsuario.Text = dt.Rows[0]["DSC_NOME"].ToString();
                    ddlEquipe.SelectedIndex = ddlEquipe.Items.IndexOf(ddlEquipe.Items.FindByText(dt.Rows[0]["DSC_EQUIPE"].ToString())); // Define o valor do DropDown
                    txtCorUsuario.Text = dt.Rows[0]["DSC_COR"].ToString();
                    ddlStatusUsuario.SelectedValue = dt.Rows[0]["IND_STATUS"].ToString();
                    txtEmail.Text = dt.Rows[0]["DSC_EMAIL"].ToString();
                    break;
            }
            btnVoltarGerenciar.Visible = true;
            divTabelaUsuarios.Visible = false;
            divCamposUsuario.Visible = true;
            ScriptManager.RegisterStartupScript(this, GetType(), "esconderLoading", "esconderLoading();", true);
            ScriptManager.RegisterStartupScript(this, GetType(), "abrirModalAtv", "openModal('gerencial');", true);
        }
        protected void btnGerenciar_Click(object sender, EventArgs e)
        {
            btnVoltarGerenciar.Visible = false;
            divTabelaUsuarios.Visible = true;
            divCamposUsuario.Visible = false;
            ScriptManager.RegisterStartupScript(this, GetType(), "esconderLoading", "esconderLoading();", true);
            ScriptManager.RegisterStartupScript(this, GetType(), "abrirModalAtv", "openModal('gerencial');", true);
        }
        protected void btnSalvarUsuario_Click(object sender, EventArgs e)
        {
            string cor_usuario = "";
            if (!txtCorUsuario.Text.Contains("#"))
            {
                cor_usuario = "#" + txtCorUsuario.Text;
            }
            else
            {
                cor_usuario = txtCorUsuario.Text;
            }
            switch (hdnTipo.Value)
            {
                case "adicionar_usuario":
                    if (Valida())
                    {
                        new AtividadesDAL().InserirUsuario(txtNomeUsuario.Text, ddlEquipe.SelectedItem.Text, cor_usuario, Convert.ToInt32(ddlStatusUsuario.SelectedItem.Value), txtEmail.Text);
                        CarregaCombos();
                    }
                    break;
                case "editar_usuario":
                    if (Valida())
                    {
                        new AtividadesDAL().AlterarUsuario(Convert.ToInt32(hdnIdUserGrid.Value), txtNomeUsuario.Text, ddlEquipe.SelectedItem.Text, cor_usuario, Convert.ToInt32(ddlStatusUsuario.SelectedItem.Value), txtEmail.Text);
                        if (Convert.ToInt32(ddlStatusUsuario.SelectedItem.Value) == 0)
                        {
                            // Recupera os dados do banco de dados
                            DataTable dtUsuarioInativo = new AtividadesDAL().SelecionarAtividades(Convert.ToInt32(hdnIdUserGrid.Value));

                            if (dtUsuarioInativo.Rows.Count > 0)
                            {
                                DataView dvUsuarioInativo = new DataView(dtUsuarioInativo);
                                dvUsuarioInativo.RowFilter = "ID_USUARIO <> '0'";  // Filtro corrigido

                                // Criar uma lista para armazenar as atividades
                                List<string> atividades = new List<string>();
                                List<string> detalhes = new List<string>();
                                // Percorrer as linhas do DataView (que já está filtrado)
                                foreach (DataRowView rowView in dvUsuarioInativo)
                                {
                                    // Adiciona a descrição da atividade à lista
                                    string atividade = rowView["DSC_TITULO"].ToString();
                                    string detalhe = rowView["DSC_ATIVIDADE"].ToString();
                                    // Verifica se a descrição da atividade não está vazia ou nula
                                    if (!string.IsNullOrEmpty(atividade))
                                    {
                                        atividades.Add(atividade);
                                    }
                                    if (!string.IsNullOrEmpty(detalhe))
                                    {
                                        detalhes.Add(detalhe); // CORREÇÃO AQUI
                                    }
                                }

                                // Convertendo as listas para arrays
                                string[] arrayAtividades = atividades.ToArray();
                                string[] arrayAtivDetalhes = detalhes.ToArray();

                                // Enviar email
                                string strHTML = "<br /><br />O usuário " + txtNomeUsuario.Text + " teve seu cadastro desativado.";
                                strHTML += "<br /><br />Segue a lista de atividades relacionadas a ele:";
                                strHTML += "<br />";
                                strHTML += "<br />";
                                // Supondo que arrayAtividadesJson seja um array de strings ou uma lista
                                for (int i = 0; i < arrayAtividades.Length; i++)
                                {
                                    if (i < arrayAtivDetalhes.Length)
                                    {
                                        strHTML += "<b>Titulo: </b>" + arrayAtividades[i] + "<br />";
                                        strHTML += "<b>Detalhes: </b>" + arrayAtivDetalhes[i] + "<br />";
                                        strHTML += "<br />";
                                    }
                                }
                                strHTML += "<br />";
                                new EnvioEmail().Enviarmail("fptoller@santoandre.sp.gov.br", "Um usuário foi desativado, suas atividades precisam ser redirecionadas!  ", "Fernanda Paganelli Toller", strHTML);
                            }
                        }
                        CarregaCombos();
                    }

                    break;
            }
            ClientScript.RegisterClientScriptBlock(GetType(), "alert", "swalPadrao('Sucesso!', 'Usuário Atualizado!');", true);
            CarregarDados();
            CarregaCombos();
            hdnTipo.Value = string.Empty;
        }
        protected void btnVoltarGerenciar_Command(object sender, CommandEventArgs e)
        {
            txtNomeUsuario.Text = string.Empty;
            ddlEquipe.SelectedIndex = -1;
            txtCorUsuario.Text = string.Empty;
            ddlStatusUsuario.SelectedIndex = -1;
            txtEmail.Text = string.Empty;
            btnVoltarGerenciar.Visible = false;
            divTabelaUsuarios.Visible = true;
            divCamposUsuario.Visible = false;
            ScriptManager.RegisterStartupScript(this, GetType(), "esconderLoading", "esconderLoading();", true);
            ScriptManager.RegisterStartupScript(this, GetType(), "abrirModalAtv", "openModal('gerencial');", true);
        }
        protected void btnNovoUsuario_Click(object sender, EventArgs e)
        {
            btnSalvarUsuario.Text = "Incluir";
            hdnTipo.Value = "adicionar_usuario";
            txtNomeUsuario.Text = string.Empty;
            ddlEquipe.SelectedIndex = -1;
            txtCorUsuario.Text = string.Empty;
            ddlStatusUsuario.SelectedIndex = -1;
            txtEmail.Text = string.Empty;
            btnVoltarGerenciar.Visible = true;
            divTabelaUsuarios.Visible = false;
            divCamposUsuario.Visible = true;
            ScriptManager.RegisterStartupScript(this, GetType(), "esconderLoading", "esconderLoading();", true);
            ScriptManager.RegisterStartupScript(this, GetType(), "abrirModalAtv", "openModal('gerencial');", true);
        }
        #endregion

        #region filtros
        public string RetirarAcentos(string pTexto)
        {
            if (string.IsNullOrEmpty(pTexto))
            {
                return pTexto;
            }

            string textoNormalizado = pTexto.Normalize(NormalizationForm.FormD);

            var caracteresFiltrados = textoNormalizado
                .Where(c => CharUnicodeInfo.GetUnicodeCategory(c) != UnicodeCategory.NonSpacingMark);

            return new string(caracteresFiltrados.ToArray()).Normalize(NormalizationForm.FormC);
        }
        protected void rpUsersColors_ItemCommand(object source, RepeaterCommandEventArgs e)
        {
            if (e.CommandName == "filtrar")
            {
                string idParaBuscar = e.CommandArgument.ToString();
                string padrao = $"(^|;){idParaBuscar};";

                if (Regex.IsMatch(hdnFiltrosUsuarios.Value, padrao))
                {
                    string idParaRemover = e.CommandArgument.ToString();

                    // Padrão para encontrar o ID no início da string, seguido por ";"
                    string padraoInicio = $"^{idParaRemover};";
                    // Padrão para encontrar o ID precedido e seguido por ";"
                    string padraoMeio = $";{idParaRemover};";

                    // Executa a substituição em duas etapas para tratar os casos
                    string tempValue = Regex.Replace(hdnFiltrosUsuarios.Value, padraoInicio, "");
                    hdnFiltrosUsuarios.Value = Regex.Replace(tempValue, padraoMeio, ";");
                }
                else
                {
                    hdnFiltrosUsuarios.Value += e.CommandArgument.ToString() + ";";
                }

                FiltrarAtividades(hdnFiltrosUsuarios.Value);
            }
        }
        public void FiltrarAtividades(string pId = null, string pFiltro = null)
        {
            contagemFiltroUsuario++;
            pFiltro = RetirarAcentos(pFiltro);
            DataTable dt = new AtividadesDAL().Listar();
            dt.CaseSensitive = false;
            DataView dvFiltrada = new DataView(dt);

            if (!string.IsNullOrWhiteSpace(pId))
            {

                string[] ids = pId.Split(new char[] { ';' }, StringSplitOptions.RemoveEmptyEntries);

                if (ids.Length > 0)
                {
                    string filtro = $"ID_USUARIO IN ({string.Join(", ", ids)}) OR ID_USUARIO = 0";

                    dvFiltrada.RowFilter = filtro;
                }

            }
            else
            {
                contagemFiltroUsuario = 0;
                hdnFiltrosUsuarios.Value = "0;";
                dvFiltrada.RowFilter = $"DSC_TITULO LIKE '%{pFiltro}%' OR DSC_ATIVIDADE LIKE '%{pFiltro}%'";

            }

            DataTable dtFiltrado = dvFiltrada.ToTable();
            if (dt.Rows.Count > 0)
            {
                // Define a regra de ordenação: Maior prioridade no topo, depois ordem alfabética
                string regraOrdenacao = "IND_PRIORIDADE DESC, DSC_TITULO ASC";

                DataView dvIdealizacao = new DataView(dtFiltrado);
                dvIdealizacao.RowFilter = "SITUACAO = 'IDEALIZAÇÃO'";
                dvIdealizacao.Sort = regraOrdenacao;
                rpIdealizacao.DataSource = dvIdealizacao;
                rpIdealizacao.DataBind();

                DataView dvNovo = new DataView(dtFiltrado);
                dvNovo.RowFilter = "SITUACAO = 'A INICIAR'";
                dvNovo.Sort = regraOrdenacao;
                rpNovo.DataSource = dvNovo;
                rpNovo.DataBind();

                DataView dvProgresso = new DataView(dtFiltrado);
                dvProgresso.RowFilter = "SITUACAO = 'EM ANDAMENTO'";
                dvProgresso.Sort = regraOrdenacao;
                rpProgresso.DataSource = dvProgresso;
                rpProgresso.DataBind();

                DataView dvPendencia = new DataView(dtFiltrado);
                dvPendencia.RowFilter = "SITUACAO = 'COM PENDÊNCIA'";
                dvPendencia.Sort = regraOrdenacao;
                rpPendencia.DataSource = dvPendencia;
                rpPendencia.DataBind();

                DataView dvTeste = new DataView(dtFiltrado);
                dvTeste.RowFilter = "SITUACAO = 'EM VALIDAÇÃO'";
                dvTeste.Sort = regraOrdenacao;
                rpTest.DataSource = dvTeste;
                rpTest.DataBind();

                DataView dvFinalizado = new DataView(dtFiltrado);
                dvFinalizado.RowFilter = "SITUACAO = 'AGUARDANDO APROVAÇÃO'";
                dvFinalizado.Sort = regraOrdenacao;
                rpFinalizado.DataSource = dvFinalizado;
                rpFinalizado.DataBind();

                DataView dvAprovado = new DataView(dtFiltrado);
                dvAprovado.RowFilter = "SITUACAO = 'HISTÓRICO'";
                dvAprovado.Sort = regraOrdenacao;
                rpAprovado.DataSource = dvAprovado;
                rpAprovado.DataBind();
            }
            // Recarrega o repeater dos usuários para aplicar a cor nos ícones
            DataTable dtUsers = new AtividadesDAL().ListarUsuarios();
            if (dtUsers.Rows.Count > 0)
            {
                DataView dvUsers = new DataView(dtUsers);
                // Remove inativos e remove o usuário geo/Área Externa do repeater
                dvUsers.RowFilter = "IND_STATUS = '1' AND DSC_EMAIL NOT LIKE '%geo%' AND DSC_NOME NOT LIKE '%Externa%'";
                rpUsersColors.DataSource = dvUsers;
                rpUsersColors.DataBind();
            }
            AtualizarEstiloBtnAreaExterna();
            ScriptManager.RegisterStartupScript(this, GetType(), "esconderLoading", "esconderLoading();", true);
        }
        protected void rpUsersColors_ItemDataBound(object sender, RepeaterItemEventArgs e)
        {
            // 1. Verifica se o item é um item de dados
            if (e.Item.ItemType == ListItemType.Item || e.Item.ItemType == ListItemType.AlternatingItem)
            {
                // 2. Encontra o controle Button pelo ID padronizado "btnAtividade"
                Button btn = (Button)e.Item.FindControl("btnUsuarios");

                // 3. Garante que o botão foi encontrado antes de tentar usá-lo
                if (btn != null)
                {
                    // A coluna "COR_USUARIO" precisa existir na fonte de dados de TODOS os repeaters
                    string cor = DataBinder.Eval(e.Item.DataItem, "DSC_COR")?.ToString();
                    string id = DataBinder.Eval(e.Item.DataItem, "ID")?.ToString();

                    // 5. Aplica o estilo dinamicamente
                    if (!string.IsNullOrEmpty(cor))
                    {
                        string estilo = "";
                        if (contagemFiltroUsuario > 0)
                        {
                            string padrao = $"(^|;){id};";

                            if (Regex.IsMatch(hdnFiltrosUsuarios.Value, padrao))
                            {
                                estilo = $"background-color: {cor};";
                            }
                            else
                            {
                                estilo = $"background-color: #808080;";
                            }
                        }
                        else
                        {
                            estilo = $"background-color: {cor};";
                        }
                        btn.Attributes["style"] = estilo;
                    }
                }

            }
        }
        protected void btnPesquisarAtv_Click(object sender, EventArgs e)
        {
            FiltrarAtividades(null, txtPesquisarAtv.Text);
        }
        #endregion

        [WebMethod]
        public static bool AtualizarStatusAtividade(string atividadeId, string novoStatusId, string userActivityId, string equipeUserLogado, string idUserLogado)
        {
            try
            {
                // Converte os IDs recebidos como string para inteiros
                int idAtividade = Convert.ToInt32(atividadeId);
                int idNovoStatus = Convert.ToInt32(novoStatusId);


                // Instancia sua classe de acesso a dados e chama um novo método para atualizar o status
                if (equipeUserLogado != "GERENCIAL")
                {
                    if (idNovoStatus == 1 || idNovoStatus == 7) // Restrição arrastar para Idealização ou Histórico
                    {
                        return false;
                    }

                    if (idUserLogado == userActivityId)
                    {
                        AtividadesDAL dal = new AtividadesDAL();
                        dal.AtualizarStatusAtividade(idAtividade, idNovoStatus);
                    }
                    else
                    {
                        return false;
                    }
                }
                else
                {
                    AtividadesDAL dal = new AtividadesDAL();
                    dal.AtualizarStatusAtividade(idAtividade, idNovoStatus);
                }
                return true; // Retorna sucesso
            }
            catch (Exception)
            {
                return false; // Retorna falha
            }
        }
    }
}