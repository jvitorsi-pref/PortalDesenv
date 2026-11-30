using PortalSiga.OracleDAL.AreaRestrita.AdmSiga.Equipe;
using PortalSiga.WebControls;
using System;
using System.Data;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace WebInterface.AreaRestrita.AdmSiga.Equipe
{
    public partial class Visualizador : PageBase
    {
        protected Array arrayAtividadesModelagem;
        protected Array arrayAtividadesDesenv;
        protected int contagemFiltroUsuario = 0;
        public bool ModelagemHidden { get; set; } = false; // Padrão é não estar escondido
        public bool DesenvolvimentoHidden { get; set; } = false;

        protected void Page_Load(object sender, EventArgs e)
        {
            // Define qual permissão é necessária para acessar essa página
            PermissaoNecessaria = "AdminSiga";
            //Botão Voltar
            BotaoVoltar.Click += BotaoVoltar_Click;

            if (!IsPostBack)
            {
                CarregarDados();
            }
        }

        protected void BotaoVoltar_Click(object sender, EventArgs e)
        {
            Response.Redirect("~/AreaRestrita/AdmSiga/MenuEquipe.aspx");
        }
        private void CarregarDados()
        {
            // Chama o método para obter os dados do banco
            DataTable dt = new AtividadesDAL().Listar();

            if (dt.Rows.Count > 0)
            {
                // Filtra os dados para cada situação e contabiliza por divisão
                PreencherSituacao(dt, "IDEALIZAÇÃO", rpIdealizacao,
                    lblIdeaModelagem, numAtvModelagemIdea,
                    lblIdeaGerencial, numAtvGerencialIdea,
                    lblIdeaDesenvolvimento, numAtvDesenvolvimentoIdea,
                    lblIdeaSemDir, numAtvSemDirIdea);

                PreencherSituacao(dt, "A INICIAR", rpNovo,
                    lblNovoModelagem, numAtvModelagemNovo,
                    lblNovoGerencial, numAtvGerencialNovo,
                    lblNovoDesenvolvimento, numAtvDesenvolvimentoNovo,
                    lblNovoSemDir, numAtvSemDirNovo);

                PreencherSituacao(dt, "EM ANDAMENTO", rpProgresso,
                    lblProgModelagem, numAtvModelagemProg,
                    lblProgGerencial, numAtvGerencialProg,
                    lblProgDesenvolvimento, numAtvDesenvolvimentoProg,
                    lblProgSemDir, numAtvSemDirProg);

                PreencherSituacao(dt, "COM PENDÊNCIA", rpPendencia,
                    lblPendModelagem, numAtvModelagemPend,
                    lblPendGerencial, numAtvGerencialPend,
                    lblPendDesenvolvimento, numAtvDesenvolvimentoPend,
                    lblPendSemDir, numAtvSemDirPend);

                PreencherSituacao(dt, "EM VALIDAÇÃO", rpTeste,
                    lblTestModelagem, numAtvModelagemTest,
                    lblTestGerencial, numAtvGerencialTest,
                    lblTestDesenvolvimento, numAtvDesenvolvimentoTest,
                    lblTestSemDir, numAtvSemDirTest);

                PreencherSituacao(dt, "AGUARDANDO APROVAÇÃO", rpFinalizado,
                    lblFinalModelagem, numAtvModelagemFinal,
                    lblFinalGerencial, numAtvGerencialFinal,
                    lblFinalDesenvolvimento, numAtvDesenvolvimentoFinal,
                    lblFinalSemDir, numAtvSemDirFinal);

                PreencherSituacao(dt, "HISTÓRICO", rpAprovado,
                    lblAprovModelagem, numAtvModelagemAprov,
                    lblAprovGerencial, numAtvGerencialAprov,
                    lblAprovDesenvolvimento, numAtvDesenvolvimentoAprov,
                    lblAprovSemDir, numAtvSemDirAprov);

                DataTable dtUsers = new AtividadesDAL().ListarUsuarios();
                if (dtUsers.Rows.Count > 0)
                {
                    DataView dvUsers = new DataView(dtUsers);
                    dvUsers.RowFilter = "IND_STATUS = '1'";
                    rpUsersColors.DataSource = dvUsers;
                    rpUsersColors.DataBind(); // DataBind no Repeater

                    string[] situacoes = new string[]
                    {
                        "IDEALIZAÇÃO",
                        "A INICIAR",
                        "EM ANDAMENTO",
                        "COM PENDÊNCIA",
                        "EM VALIDAÇÃO",
                        "AGUARDANDO APROVAÇÃO",
                        "HISTÓRICO"
                    };

                    StringBuilder sbDatasets = new StringBuilder("[");
                    DataView dvCountUser = new DataView(dt);
                    bool primeiro = true;

                    foreach (DataRowView userRow in dvUsers)
                    {
                        string idUser = userRow["ID"].ToString();
                        string nomeUser = userRow["DSC_NOME"].ToString().Replace("\\", "\\\\").Replace("\"", "\\\"");
                        string corUser = userRow["DSC_COR"].ToString().Trim();
                        if (string.IsNullOrEmpty(corUser)) corUser = "#555555";
                        string bgUser = (corUser.StartsWith("#") && corUser.Length == 7) ? corUser + "33" : corUser;

                        int[] contagens = new int[situacoes.Length];
                        for (int i = 0; i < situacoes.Length; i++)
                        {
                            dvCountUser.RowFilter = $"SITUACAO = '{situacoes[i]}' AND ID_USUARIO = {idUser}";
                            contagens[i] = dvCountUser.Count;
                        }

                        if (!primeiro) sbDatasets.Append(",");
                        primeiro = false;

                        sbDatasets.Append("{");
                        sbDatasets.Append($"\"label\":\"{nomeUser}\",");
                        sbDatasets.Append($"\"data\":[{string.Join(",", contagens)}],");
                        sbDatasets.Append($"\"borderColor\":\"{corUser}\",");
                        sbDatasets.Append($"\"backgroundColor\":\"{bgUser}\",");
                        sbDatasets.Append("\"tension\":0.4,\"borderWidth\":2,\"pointRadius\":5,");
                        sbDatasets.Append($"\"pointBackgroundColor\":\"{corUser}\",\"pointBorderWidth\":2,\"hidden\":false");
                        sbDatasets.Append("}");
                    }

                    sbDatasets.Append("]");
                    hdnDatasetsUsuarios.Value = sbDatasets.ToString();
                }
                else
                {
                    ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                    "swalPadrao('Atenção!', 'Nenhum usuário encontrado.', 'warning')", true);
                }
            }
            else
            {
                ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                "swalPadrao('Atenção!', 'Nenhum registro encontrado.', 'warning')", true);
            }

        }
        private void PreencherSituacao(DataTable dt, string situacao, Repeater rp,
            Label lblMod, HiddenField hdnMod,
            Label lblGer, HiddenField hdnGer,
            Label lblDes, HiddenField hdnDes,
            Label lblSemDir, HiddenField hdnSemDir)
        {
            DataView dv = new DataView(dt);
            dv.RowFilter = $"SITUACAO = '{situacao}'";
            rp.DataSource = dv;
            rp.DataBind();

            dv.RowFilter = $"SITUACAO = '{situacao}' AND EQUIPE = 'MODELAGEM'";
            lblMod.Text = dv.Count.ToString();
            hdnMod.Value = dv.Count.ToString();

            dv.RowFilter = $"SITUACAO = '{situacao}' AND EQUIPE = 'GERENCIAL'";
            lblGer.Text = dv.Count.ToString();
            hdnGer.Value = dv.Count.ToString();

            dv.RowFilter = $"SITUACAO = '{situacao}' AND EQUIPE = 'DESENVOLVIMENTO'";
            lblDes.Text = dv.Count.ToString();
            hdnDes.Value = dv.Count.ToString();

            dv.RowFilter = $"SITUACAO = '{situacao}' AND (EQUIPE IS NULL OR ID_USUARIO = 0)";
            lblSemDir.Text = dv.Count.ToString();
            hdnSemDir.Value = dv.Count.ToString();
        }
        public void descerpag(int n)
        {
            ScriptManager.RegisterStartupScript(this, GetType(), "scrollDown", $"window.scrollBy(0,{n});", true);
        }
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
                    object objCor = DataBinder.Eval(e.Item.DataItem, "COR_USUARIO");
                    string cor = objCor == null ? "" : objCor.ToString();

                    // 5. Aplica o estilo dinamicamente
                    if (!string.IsNullOrEmpty(cor))
                    {
                        string estilo = $"--user-color: {cor};";
                        btn.Attributes["style"] = estilo;
                    }
                }
            }
        }
        protected void VerAtividade_ItemCommand(object source, RepeaterCommandEventArgs e)
        {
            if (e.CommandName == "Editar")
            {
                string idDaAtividade = e.CommandArgument.ToString();

                VerAtividade(idDaAtividade);
            }
        }
        public void VerAtividade(string id)
        {
            hdnIdAtiv.Value = id;
            DataTable dt = new AtividadesDAL().SelecionarAtividade(id);

            lblTituloAtividade.Text = dt.Rows[0]["DSC_TITULO"].ToString();
            lblDescAtividade.Text = dt.Rows[0]["DSC_ATIVIDADE"].ToString();
            lblUsuarioAtividade.Text = dt.Rows[0]["NOME_USUARIO"].ToString();
            lblPrioridadeAtividade.Text = dt.Rows[0]["PRIORIDADE"].ToString();
            lblStatusAtividade.Text = dt.Rows[0]["SITUACAO"].ToString();

            DataTable dtLogs = new AtividadesDAL().SelecionarLogs(Convert.ToInt32(id));
            if (dtLogs.Rows.Count > 0)
            {
                rptTabelaDados.DataSource = dtLogs;
                rptTabelaDados.DataBind();
            }
            else
            {
                rptTabelaDados.DataSource = null;
                rptTabelaDados.DataBind();
            }

            ScriptManager.RegisterStartupScript(this, GetType(), "esconderLoading", "esconderLoading();", true);
            ScriptManager.RegisterStartupScript(this, GetType(), "abrirModalAtv", "openModal('atividade');", true);
        }

        #region vermais
        protected void btnVerMais_Command(object sender, CommandEventArgs e)
        {
            string situacao = e.CommandArgument.ToString();
            hdnSituacaoModalVerMais.Value = situacao;
            ddlOrdenacaoData.SelectedValue = "DESC";

            CarregarModalVerMais(situacao, ddlOrdenacaoData.SelectedValue);

            lblTituloModalVerMais.Text = "Atividades - " + situacao;
            ScriptManager.RegisterStartupScript(this, GetType(), "abrirModalVerMais", "openModal('vermais');", true);
        }

        protected void btnFiltrarModalVerMais_Click(object sender, EventArgs e)
        {
            string situacao = hdnSituacaoModalVerMais.Value;

            if (!string.IsNullOrWhiteSpace(situacao))
            {
                CarregarModalVerMais(situacao, ddlOrdenacaoData.SelectedValue);
                lblTituloModalVerMais.Text = "Atividades - " + situacao;
                ScriptManager.RegisterStartupScript(this, GetType(), "abrirModalVerMaisFiltro", "openModal('vermais');", true);
            }
        }

        private void CarregarModalVerMais(string situacao, string ordenacao)
        {
            DataTable dt = new AtividadesDAL().Listar();
            DataView dv = new DataView(dt);

            string filtro = "SITUACAO = '" + situacao + "'";
            dv.RowFilter = filtro;

            if (dt.Columns.Contains("DTA_CRIACAO"))
                dv.Sort = "DTA_CRIACAO " + ordenacao;
            else
                dv.Sort = "ID DESC";

            rptModalVerMais.DataSource = dv;
            rptModalVerMais.DataBind();
        }

        protected void rptModalVerMais_ItemCommand(object source, RepeaterCommandEventArgs e)
        {
            if (e.CommandName == "abrir")
            {
                string id = e.CommandArgument.ToString();
                VerAtividade(id);
            }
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
        public void FiltrarAtividades(string pId = null, string pFiltro = null, string pEquipe = null)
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
            else if (!string.IsNullOrWhiteSpace(pEquipe) && pEquipe != "Geral")
            {
                contagemFiltroUsuario = 0;
                hdnFiltrosUsuarios.Value = "0;";
                if (pEquipe == "Sem direcionamento")
                {
                    dvFiltrada.RowFilter = "EQUIPE IS NULL OR ID_USUARIO = 0";
                }
                else
                {
                    dvFiltrada.RowFilter = $"EQUIPE = '{pEquipe}'";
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
                // Filtra os dados para cada situação
                DataView dvIdealizacao = new DataView(dtFiltrado);
                dvIdealizacao.RowFilter = "SITUACAO = 'IDEALIZAÇÃO'";
                rpIdealizacao.DataSource = dvIdealizacao;
                rpIdealizacao.DataBind(); // DataBind no Repeater

                DataView dvNovo = new DataView(dtFiltrado);
                dvNovo.RowFilter = "SITUACAO = 'A INICIAR'";
                rpNovo.DataSource = dvNovo;
                rpNovo.DataBind(); // DataBind no Repeater

                DataView dvProgresso = new DataView(dtFiltrado);
                dvProgresso.RowFilter = "SITUACAO = 'EM ANDAMENTO'";
                rpProgresso.DataSource = dvProgresso;
                rpProgresso.DataBind(); // DataBind no Repeater

                DataView dvPendencia = new DataView(dtFiltrado);
                dvPendencia.RowFilter = "SITUACAO = 'COM PENDÊNCIA'";
                rpPendencia.DataSource = dvPendencia;
                rpPendencia.DataBind(); // DataBind no Repeater

                DataView dvTeste = new DataView(dtFiltrado);
                dvTeste.RowFilter = "SITUACAO = 'EM VALIDAÇÃO'";
                rpTeste.DataSource = dvTeste;
                rpTeste.DataBind(); // DataBind no Repeater

                DataView dvFinalizado = new DataView(dtFiltrado);
                dvFinalizado.RowFilter = "SITUACAO = 'AGUARDANDO APROVAÇÃO'";
                rpFinalizado.DataSource = dvFinalizado;
                rpFinalizado.DataBind(); // DataBind no Repeater

                DataView dvAprovado = new DataView(dtFiltrado);
                dvAprovado.RowFilter = "SITUACAO = 'HISTÓRICO'";
                rpAprovado.DataSource = dvAprovado;
                rpAprovado.DataBind(); // DataBind no Repeater
            }
            // Recarrega o repeater dos usuários para aplicar a cor nos ícones
            DataTable dtUsers = new AtividadesDAL().ListarUsuarios();
            if (dtUsers.Rows.Count > 0)
            {
                DataView dvUsers = new DataView(dtUsers);
                dvUsers.RowFilter = "IND_STATUS = '1'";
                rpUsersColors.DataSource = dvUsers;
                rpUsersColors.DataBind(); // DataBind no Repeater
            }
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
                    object objCor = DataBinder.Eval(e.Item.DataItem, "DSC_COR");
                    string cor = objCor == null ? "" : objCor.ToString();

                    object objId = DataBinder.Eval(e.Item.DataItem, "ID");
                    string id = objId == null ? "" : objId.ToString();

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
        protected void btnEquipeAtvs_Click(object sender, EventArgs e)
        {
            FiltrarAtividades(null, null, hdnEquipeAtvs.Value);
        }
        #endregion
    }
}