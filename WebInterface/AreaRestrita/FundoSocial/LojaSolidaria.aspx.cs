using PortalSiga.Model.AreaRestrita.FundoSocial;
using PortalSiga.OracleDAL.AreaRestrita;
using PortalSiga.OracleDAL.AreaRestrita.FundoSocial;
using PortalSiga.OracleDAL.AreaRestrita.Consultas;
using PortalSiga.WebControls;
using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using PortalSiga.Model.AreaRestrita.Funcionalidades;

namespace WebInterface.AreaRestrita.FundoSocial
{
    public partial class LojaSolidaria : PageBase
    {
        #region Propriedades e Variáveis

        // AJUSTE: coordenadas persistidas em ViewState, para que o iframe do mapa
        // continue exibindo a localização escolhida mesmo após postbacks com o
        // mapa aberto (ex.: validação de gravação reprovada).
        protected string latitude
        {
            get { return ViewState["LATITUDE"] as string ?? "-23,"; }
            set { ViewState["LATITUDE"] = value; }
        }

        protected string longitude
        {
            get { return ViewState["LONGITUDE"] as string ?? "-46,"; }
            set { ViewState["LONGITUDE"] = value; }
        }

        #endregion

        #region Eventos de Página

        protected void Page_Load(object sender, EventArgs e)
        {
            // Define qual permissão é necessária para acessar essa página
            PermissaoNecessaria = "FundoSocial";
            //Botão Voltar
            BotaoVoltar.Click += BotaoVoltar_Click;
            btnTabelaDados1.Attributes["data-clientid"] = btnTabelaDados1.ClientID;

            // AJUSTE: monta o endereço do iframe do mapa no momento da renderização
            PreRender += LojaSolidaria_PreRender;

            if (!IsPostBack)
            {
                CarregarGrid();
                divListar.Visible = true;
                divEditar.Visible = false;
                divMapa.Visible = false;
                divBotoes.Visible = false;
                lblTitulo.Text = "Gerenciar Loja Solidária";
                ScriptManager.RegisterStartupScript(this, GetType(), "esconderLoading", "esconderLoading();", true);
            }
        }

        protected void BotaoVoltar_Click(object sender, EventArgs e)
        {
            if (divListar.Visible)
            {
                Response.Redirect("~/AreaRestrita/MenuFundoSocial.aspx");
                return;
            }

            if (divEditar.Visible)
            {
                if (divMapa.Visible)
                {
                    divEditar.Visible = true;
                    divMapa.Visible = false;
                    divBotoes.Visible = false;

                    LiberarCampos();
                    btnAlertRadio.Visible = true;
                }
                else
                {
                    CarregarGrid();
                    lblTitulo.Text = "Gerenciar Loja Solidária";
                    divEditar.Visible = false;
                    divListar.Visible = true;
                    divMapa.Visible = false;
                    divBotoes.Visible = false;
                    btnAlertRadio.Visible = false;
                }
            }
        }

        #endregion

        #region Eventos de Grid/Repeater

        protected void btnTabelaDados1_Click(object sender, EventArgs e)
        {
            LimparCampos();
            txtTipo.Text = hfAcao1.Value;
            txtID.Text = hfIdRegistro1.Value;

            // [FLUXO ATIVO] O icone de status da grid (sempre com data-action="excluir" para o JS
            // global do SIGA) NAO exclui: ele Desativa/Reativa o registro. Qual das duas acoes vale
            // e decidido pelo valor atual de IND_ATIVO gravado no banco.
            if (hfAcao1.Value == "excluir")
            {
                divListar.Visible = true;
                divEditar.Visible = false;
                divMapa.Visible = false;
                divBotoes.Visible = false;

                LojaSolidariaInfo InfoStatus = new LojaSolidariaDAL().Selecionar(txtID.Text);
                if (InfoStatus == null)
                {
                    CarregarGrid();
                    ScriptManager.RegisterStartupScript(this, GetType(), "esconderLoading", "esconderLoading();", true);
                    return;
                }

                string statusAtivo = (InfoStatus.IndAtivo ?? string.Empty).Trim().ToUpper();
                if (statusAtivo == "S" || statusAtivo == "1")
                {
                    // Registro ATIVO -> pergunta se deseja DESATIVAR
                    string scriptSwal = @"
                        swalDesativacao().then(function(result) {
                            if (result.isConfirmed) {
                                document.getElementById('" + txtConfirmacao.ClientID + @"').value = 'Sim';
                                document.getElementById('" + btnDesativar.ClientID + @"').click();
                            } else {
                                document.getElementById('" + txtConfirmacao.ClientID + @"').value = 'Nao';
                                document.getElementById('" + btnDesativar.ClientID + @"').click();
                            }
                        });";
                    ScriptManager.RegisterStartupScript(this, GetType(), "swal_excluir", scriptSwal, true);
                }
                else
                {
                    // Registro INATIVO -> pergunta se deseja REATIVAR
                    string scriptSwal = @"
                        swalReativacao().then(function(result) {
                            if (result.isConfirmed) {
                                document.getElementById('" + txtConfirmacao.ClientID + @"').value = 'Sim';
                                document.getElementById('" + btnReativar.ClientID + @"').click();
                            } else {
                                document.getElementById('" + txtConfirmacao.ClientID + @"').value = 'Nao';
                                document.getElementById('" + btnReativar.ClientID + @"').click();
                            }
                        });";
                    ScriptManager.RegisterStartupScript(this, GetType(), "swal_ativar", scriptSwal, true);
                }

                // LimparCampos() acima zera o Repeater: recarrega a grid antes de voltar para a listagem
                CarregarGrid();
                ScriptManager.RegisterStartupScript(this, GetType(), "esconderLoading", "esconderLoading();", true);
                return;
            }

            divListar.Visible = false;
            divEditar.Visible = true;
            divMapa.Visible = false;
            divBotoes.Visible = false;
            LojaSolidariaInfo Info = new LojaSolidariaDAL().Selecionar(txtID.Text);
            hdfSelecao.Value = Info.TipoGeometria;

            if (Info.CodLogradouro != "")
                CarregarBairros(Info.CodLogradouro);
            txtNomLoja.Text = Info.NomLoja;
            txtDscLoja.Text = Info.DscLoja;
            txtDscEmail.Text = Info.DscEmail;
            txtDscTelefone.Text = Info.NumTelefone;
            txtDscFuncionamento.Text = Info.DscFuncionamento;
            txtCodLog.Text = Info.CodLogradouro;
            txtNomLog.Text = Info.NomLogradouro;
            txtNumLog.Text = Info.NumLogradouro;
            ddlBairro.SelectedValue = Info.CodBairro;
            AtualizarCepDigitalCampo(Info.CepDigital);

            // [FLUXO ATIVO] reflete o IND_ATIVO gravado no combo da edicao
            ddlAtivo.ClearSelection();
            string statusAt = (Info.IndAtivo ?? string.Empty).Trim().ToUpper();
            if (statusAt == "1") statusAt = "S";
            else if (statusAt == "0") statusAt = "N";

            ListItem itAtivo = ddlAtivo.Items.FindByValue(statusAt);
            if (itAtivo != null)
                itAtivo.Selected = true;
            else
                ddlAtivo.SelectedIndex = 0; // "Selecione"
            divAtivo.Visible = true;

            txtLatitude.Text = string.IsNullOrWhiteSpace(Info.Latitude) ? "-23," : Info.Latitude;
            txtLongitude.Text = string.IsNullOrWhiteSpace(Info.Longitude) ? "-46," : Info.Longitude;

            // AJUSTE: sincroniza as propriedades usadas pelo iframe do mapa
            latitude = txtLatitude.Text;
            longitude = txtLongitude.Text;

            switch (txtTipo.Text)
            {
                case "editar":
                    btnAcaoMapa.Text = "Atualizar";
                    lblTitulo.Text = "Atualizar";
                    btnAlertRadio.Visible = true;
                    btnMapa.Visible = true;
                    btnAcaoMapa.Visible = true;
                    break;

                    // "excluir" (Desativar/Reativar) ja foi tratado no inicio do evento,
                    // antes de a tela de edicao ser exibida.
            }
            ScriptManager.RegisterStartupScript(this, GetType(), "esconderLoading", "esconderLoading();", true);
        }

        // [FLUXO ATIVO] pinta a coluna "Ativo?" da grid (ico_Aprovado = ativo / ico_Reprovado = inativo)
        protected void rptTabelaDados1_ItemDataBound(object sender, RepeaterItemEventArgs e)
        {
            if (e.Item.ItemType != ListItemType.Item && e.Item.ItemType != ListItemType.AlternatingItem) return;

            string status = Convert.ToString(DataBinder.Eval(e.Item.DataItem, "IND_ATIVO")).Trim().ToUpper();
            Image imgStatus = (Image)e.Item.FindControl("imgStatus");
            if (imgStatus == null) return;

            if (status == "S" || status == "1")
            {
                imgStatus.ImageUrl = "~/Includes/Icones/ico_Aprovado.png";
                imgStatus.ToolTip = "Ativo";
            }
            else
            {
                imgStatus.ImageUrl = "~/Includes/Icones/ico_Reprovado.png";
                imgStatus.ToolTip = "Inativo";
            }
        }

        #endregion

        #region Eventos de Botões - CRUD

        protected void btnAdicionar_Click(object sender, EventArgs e)
        {
            txtTipo.Text = "adicionar";
            divListar.Visible = false;
            divEditar.Visible = true;
            divMapa.Visible = false;
            divBotoes.Visible = false;
            btnAcaoMapa.Text = "Adicionar";
            lblTitulo.Text = "Adicionar";
            btnAlertRadio.Visible = true;
            divAtivo.Visible = false; // no "Novo registro" nao se pergunta "Ativo?" (grava "S")
            LimparCampos();
            ddlAtivo.SelectedIndex = -1;
        }

        protected void btnAcao_Click(object sender, EventArgs e)
        {
            // AJUSTE: a validação completa só é executada ao clicar em
            // Adicionar/Atualizar com o mapa aberto. Se reprovar, volta para a
            // edição com os campos liberados, mantendo o mapa aberto e a
            // localização escolhida visível.
            if (!Valida())
            {
                VoltarParaEdicao(divMapa.Visible);
                return;
            }

            Formatacao formatacao = new Formatacao();
            LojaSolidariaInfo Info = new LojaSolidariaInfo();
            Info.Id = txtID.Text;
            Info.NomLoja = txtNomLoja.Text;
            Info.DscLoja = txtDscLoja.Text;
            Info.DscEmail = txtDscEmail.Text;
            Info.NumTelefone = txtDscTelefone.Text;
            Info.DscFuncionamento = txtDscFuncionamento.Text;
            Info.CodLogradouro = txtCodLog.Text;
            Info.NomLogradouro = txtNomLog.Text;
            Info.NumLogradouro = txtNumLog.Text;
            Info.CodBairro = ddlBairro.SelectedValue;
            // [FLUXO ATIVO] combo so aparece na edicao; em "Adicionar" grava "S"
            Info.IndAtivo = (divAtivo.Visible && ddlAtivo.SelectedValue != "-1" && ddlAtivo.SelectedValue != "")
                          ? ddlAtivo.SelectedValue
                          : "S";
            Info.Latitude = formatacao.FormataCoordenadas(txtLatitude.Text);
            Info.Longitude = formatacao.FormataCoordenadas(txtLongitude.Text);
            Info.TipoGeometria = UsaCoordenadas() ? "LatLong" : hdfSelecao.Value;
            Info.CepDigital = CepDigital.CodificarCurto(txtLatitude.Text, txtLongitude.Text);

            switch (txtTipo.Text)
            {
                case "adicionar":
                    btnAcaoMapa.Text = "Adicionar";
                    new LojaSolidariaDAL().Incluir(Info);
                    ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                    "swalPadrao('Sucesso!', 'Inclusão efetuada com sucesso', 'success')", true);
                    break;
                case "editar":
                    btnAcaoMapa.Text = "Atualizar";
                    new LojaSolidariaDAL().Alterar(Info);
                    ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                    "swalPadrao('Sucesso!', 'Alteração efetuada com sucesso', 'success')", true);
                    break;
            }
            lblTitulo.Text = "Gerenciar Loja Solidária";
            divListar.Visible = true;
            divEditar.Visible = false;
            divMapa.Visible = false;
            divBotoes.Visible = false;
            txtNomLog.Enabled = true;
            btnAlertRadio.Visible = true;
            CarregarGrid();
            ScriptManager.RegisterStartupScript(this, GetType(), "esconderLoading", "esconderLoading();", true);
        }

        // [FLUXO ATIVO] Desativar (acionado pelo swalDesativacao da grid)
        protected void btnDesativar_Click(object sender, EventArgs e)
        {
            if (txtConfirmacao.Value == "Sim") Deletar();
            else if (txtConfirmacao.Value == "Nao") NaoDeletou();
        }

        // [FLUXO ATIVO] Reativar (acionado pelo swalReativacao da grid)
        protected void btnReativar_Click(object sender, EventArgs e)
        {
            if (txtConfirmacao.Value == "Sim") Reativar();
            else if (txtConfirmacao.Value == "Nao") NaoDeletou();
        }

        // Desativar = Deletar da DAL (exclusao logica: IND_ATIVO = 'N', igual ao Banco de Alimentos)
        private void Deletar()
        {
            new LojaSolidariaDAL().Deletar(txtID.Text);
            ClientScript.RegisterClientScriptBlock(GetType(), "alert",
            "swalPadrao('Sucesso!', 'Registro desativado com sucesso!', 'success')", true);

            lblTitulo.Text = "Gerenciar Loja Solidária";
            divListar.Visible = true;
            divEditar.Visible = false;
            divMapa.Visible = false;
            divBotoes.Visible = false;
            btnAlertRadio.Visible = true;
            LimparCampos();
            CarregarGrid();
            ScriptManager.RegisterStartupScript(this, GetType(), "esconderLoading", "esconderLoading();", true);
        }

        // Reativar = Alterar com IND_ATIVO = 'S'
        private void Reativar()
        {
            LojaSolidariaInfo Info = new LojaSolidariaDAL().Selecionar(txtID.Text);
            if (Info == null)
            {
                ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                "swalPadrao('Atenção!', 'Registro não encontrado. Ele pode ter sido excluído por outro usuário.', 'warning')", true);
                CarregarGrid();
                divListar.Visible = true;
                divEditar.Visible = false;
                divMapa.Visible = false;
                divBotoes.Visible = false;
                ScriptManager.RegisterStartupScript(this, GetType(), "esconderLoading", "esconderLoading();", true);
                return;
            }

            Info.IndAtivo = "S";

            // Mantem o tipo de geometria ja gravado: o pacote do banco nao aceita o parametro vazio
            if (string.IsNullOrWhiteSpace(Info.TipoGeometria))
            {
                if (CoordenadaValida(Info.Latitude, true) && CoordenadaValida(Info.Longitude, false))
                    Info.TipoGeometria = "LatLong";
                else if (!string.IsNullOrWhiteSpace(Info.CodLogradouro) && !string.IsNullOrWhiteSpace(Info.NumLogradouro))
                    Info.TipoGeometria = "LogNum";
            }

            new LojaSolidariaDAL().Alterar(Info);
            ClientScript.RegisterClientScriptBlock(GetType(), "alert",
            "swalPadrao('Sucesso!', 'Registro ativado com sucesso!', 'success')", true);

            lblTitulo.Text = "Gerenciar Loja Solidária";
            divListar.Visible = true;
            divEditar.Visible = false;
            divMapa.Visible = false;
            divBotoes.Visible = false;
            btnAlertRadio.Visible = true;
            LimparCampos();
            CarregarGrid();
            ScriptManager.RegisterStartupScript(this, GetType(), "esconderLoading", "esconderLoading();", true);
        }

        // Usuario cancelou a confirmacao: nada muda, apenas volta para a grid
        private void NaoDeletou()
        {
            ClientScript.RegisterClientScriptBlock(GetType(), "alert",
            "Swal.fire('Cancelado', 'Seu item está seguro :)', 'info');", true);

            lblTitulo.Text = "Gerenciar Loja Solidária";
            divListar.Visible = true;
            divEditar.Visible = false;
            divMapa.Visible = false;
            divBotoes.Visible = false;
            btnAlertRadio.Visible = true;
            LimparCampos();
            CarregarGrid();
            ScriptManager.RegisterStartupScript(this, GetType(), "esconderLoading", "esconderLoading();", true);
        }

        // [FLUXO ATIVO] aviso ao marcar "Sim" no combo Ativo? da edicao
        protected void ddlAtivo_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (ddlAtivo.SelectedValue == "S")
            {
                ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                "Swal.fire('Atenção!', 'Ao ativar este registro, ele voltará a aparecer no mapa.', 'warning')", true);
            }
            descerpag(400);
        }

        #endregion

        #region Eventos de Botões - Mapa

        protected void btnMapa_Click(object sender, EventArgs e)
        {
            if (divMapa.Visible && divEditar.Visible)
            {
                // "Alterar": volta para a tela de edição completa (campos
                // editáveis e mapa fechado)
                VoltarParaEdicao();
            }
            else if (divEditar.Visible)
            {
                if (!Valida("Mapa"))
                {
                    // A própria validação dispara a mensagem e destaca os campos
                    ScriptManager.RegisterStartupScript(this, GetType(), "esconderLoading", "esconderLoading();", true);
                }
                else
                {
                    btnAcaoMapa.Visible = true;

                    if (hdfSelecao.Value == "LogNum")
                    {
                        // Endereço Completo: busca as coordenadas no webservice
                        // a partir do logradouro + número
                        if (!LatLong())
                        {
                            ScriptManager.RegisterStartupScript(this, GetType(), "esconderLoading", "esconderLoading();", true);
                            return;
                        }
                    }
                    else
                    {
                        latitude = txtLatitude.Text.Trim();
                        longitude = txtLongitude.Text.Trim();
                        EnderecoProximoResult enderecoAproximado = new CalculoGeometriaDAL().ObterEnderecoProximo(latitude, longitude);
                        if (enderecoAproximado != null && !string.IsNullOrWhiteSpace(enderecoAproximado.EnderecoFormatado))
                        {
                            string cepDigital = CepDigital.CodificarCompleto(latitude, longitude);
                            lblEnderecoAproximado.Text = "📍 Próximo à " + Server.HtmlEncode(enderecoAproximado.EnderecoFormatado);
                            if (!string.IsNullOrWhiteSpace(cepDigital))
                                lblEnderecoAproximado.Text += " &middot; Cep Digital: " + Server.HtmlEncode(cepDigital);
                            lblEnderecoAproximado.Visible = true;
                            AtualizarCepDigitalCampo(cepDigital);
                            txtCodLog.Text = enderecoAproximado.CodLogradouro.ToString();
                            txtNomLog.Text = enderecoAproximado.NomeLogradouro;
                            ddlBairro.Items.Add(new ListItem(
                                enderecoAproximado.NomeBairro,
                                enderecoAproximado.CodBairroOficial.ToString()
                            ));

                            ddlBairro.SelectedValue = enderecoAproximado.CodBairroOficial.ToString();
                            txtNumLog.Text = enderecoAproximado.NumeroAproximado.ToString();
                        }
                        else
                        {
                            // Sem endereço oficial próximo: limpa qualquer endereço anterior
                            // para que o ponto seja identificado apenas pelas coordenadas/Cep Digital.
                            txtCodLog.Text = string.Empty;
                            txtNomLog.Text = string.Empty;
                            txtNumLog.Text = string.Empty;
                            ddlBairro.Items.Clear();
                            string cepDigital = CepDigital.CodificarCurto(latitude, longitude);
                            if (!string.IsNullOrWhiteSpace(cepDigital))
                            {
                                lblEnderecoAproximado.Text = "📍 Sem endereço oficial próximo &middot; Cep Digital: " + Server.HtmlEncode(cepDigital);
                                lblEnderecoAproximado.ToolTip = "O ponto será identificado pelas coordenadas e pelo Cep Digital.";
                                lblEnderecoAproximado.Visible = true;
                                AtualizarCepDigitalCampo(cepDigital);
                            }
                            else lblEnderecoAproximado.Visible = false;
                        }
                    }

                    MostrarMapa();
                }
            }
        }

        protected void btnCliqueMapa_Click(object sender, EventArgs e)
        {
            // "Clique no Mapa": abre o modal para o usuário clicar no local desejado.
            // A flag só volta a ser marcada quando o iframe devolver lat/long.
            hdfCliqueMapa.Value = string.Empty;
            ScriptManager.RegisterStartupScript(this, GetType(), "abrirModalMapa", "abrirModalMapaClique();", true);
            ScriptManager.RegisterStartupScript(this, GetType(), "esconderLoading", "esconderLoading();", true);
        }

        protected void btnOkMapa_Click(object sender, EventArgs e)
        {
            // AJUSTE: só confirma se o usuário realmente clicou no mapa
            // (o postMessage do iframe preencheu lat/long e marcou a flag)
            if (hdfCliqueMapa.Value != "1" ||
                string.IsNullOrWhiteSpace(txtLatitude.Text) ||
                string.IsNullOrWhiteSpace(txtLongitude.Text))
            {
                ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                    "swalPadrao('Atenção!', 'Clique no local desejado no mapa.', 'warning')", true);
                ScriptManager.RegisterStartupScript(this, GetType(), "abrirModalMapa", "abrirModalMapaClique();", true);
                ScriptManager.RegisterStartupScript(this, GetType(), "esconderLoading", "esconderLoading();", true);
                return;
            }

            // Coordenadas vieram do clique no mapa: segue o fluxo "Latitude e Longitude"
            hdfSelecao.Value = "LatLong";
            ScriptManager.RegisterStartupScript(this, GetType(), @"mostrarMapa", "document.getElementById('" + btnAcao.ClientID + @"').click();", true);
        }

        #endregion

        #region Eventos de Campos - Logradouro

        // Auto-complete Logradouro
        [System.Web.Services.WebMethodAttribute(), System.Web.Script.Services.ScriptMethodAttribute()]
        public static string[] GetCompletionLogradouro(string prefixText, int count, string contextKey)
        {
            List<string> txtItems = new List<string>();
            string dbValues;
            if (prefixText.Length >= 3)
            {
                DataTable Result = new DataTable();
                DataTable dt = new ConsultaLogradourosDAL().AutoCompleteLogradouros(prefixText.ToUpper());

                foreach (DataRow row in dt.Rows)
                {
                    dbValues = row["NOM_LOG"].ToString().ToUpper() + " - " + row["COD_LOG"].ToString().ToUpper();
                    txtItems.Add(dbValues);
                }
            }
            return txtItems.ToArray();
        }

        protected void txtNomLog_TextChanged(object sender, EventArgs e)
        {
            if (txtNomLog.Text.Contains(" - "))
            {
                string nome_log = txtNomLog.Text;
                int posicaoCaractere = nome_log.LastIndexOf("- ");
                string conteudoAntes = nome_log.Substring(0, posicaoCaractere).Trim();
                nome_log = nome_log.Substring(posicaoCaractere + 1);
                txtCodLog.Text = nome_log.Trim();
                txtNomLog.Text = conteudoAntes;
            }
            if (txtCodLog.Text != "")
            {
                CarregarBairros(txtCodLog.Text);
            }
            descerpag(1200);
            ScriptManager.RegisterStartupScript(this, GetType(), "esconderLoading", "esconderLoading();", true);
        }

        #endregion

        #region Métodos de Carregamento de Dados

        private void CarregarGrid()
        {
            DataTable dt = new LojaSolidariaDAL().Listar();
            if (dt.Rows.Count > 0)
            {
                rptTabelaDados1.DataSource = dt;
                rptTabelaDados1.DataBind();
            }
            else
            {
                ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                "swalPadrao('Atenção!', 'Nenhum registro encontrado.', 'warning')", true);
            }
        }

        private void CarregarBairros(string codLog)
        {
            DataTable dt1 = new ConsultaBairrosDAL().ComboBairrosRua(codLog);
            ddlBairro.DataSource = dt1;
            ddlBairro.DataBind();
            ddlBairro.Items.Insert(0, new ListItem("Selecione", ""));
        }

        #endregion

        #region Métodos de Validação

        private bool Valida(string tipo = "")
        {
            Validacao validador = new Validacao();
            List<string> mensagensErro = new List<string>();
            List<string> camposErro = new List<string>();

            if (tipo == "Mapa")
            {
                // AJUSTE: cobra apenas os campos da modalidade escolhida no "Ver Mapa"
                if (hdfSelecao.Value == "LogNum")
                {
                    // Endereço Completo: logradouro selecionado no autocomplete, número e bairro
                    ValidarEndereco(validador, mensagensErro, camposErro);
                }
                else
                {
                    // Latitude e Longitude (digitados ou escolhidos pelo clique no mapa)
                    ValidarCoordenadas(validador, mensagensErro, camposErro);
                    if (mensagensErro.Count == 0 && string.IsNullOrWhiteSpace(CepDigital.CodificarCurto(txtLatitude.Text, txtLongitude.Text)))
                    {
                        mensagensErro.Add("A latitude/longitude está incompleta ou fora da área atendida. Confira o ponto ou o Cep Digital.");
                        camposErro.Add("txtLatitude");
                        camposErro.Add("txtLongitude");
                    }
                }
            }
            else
            {
                // Validação completa: executada apenas ao clicar em Adicionar/Atualizar,
                // depois que a localização já foi confirmada no mapa
                if (txtTipo.Text == "editar")
                {
                    if (!validador.ValidaTXT(this, txtID, "A identificação do registro (ID) deve ser informada.")) return false;

                }
                if (!validador.ValidaTXT(this, txtNomLoja, "O nome da loja deve ser informado."))
                {
                    mensagensErro.Add("O nome da loja deve ser informado.");
                    camposErro.Add("txtNomLoja");
                }

                if (!validador.ValidaTXT(this, txtDscLoja, "A observação da loja deve ser informado."))
                {
                    mensagensErro.Add("A observação da loja deve ser informado.");
                    camposErro.Add("txtDscLoja");
                }

                if (!validador.ValidaTXT(this, txtDscEmail, "O email deve ser informado."))
                {
                    mensagensErro.Add("O email deve ser informado.");
                    camposErro.Add("txtDscEmail");
                }

                if (!validador.ValidaTXT(this, txtDscFuncionamento, "O funcionamento deve ser informado."))
                {
                    mensagensErro.Add("O funcionamento deve ser informado.");
                    camposErro.Add("txtDscFuncionamento");
                }

                if (!validador.ValidaTXT(this, txtDscTelefone, "O telefone deve ser informado."))
                {
                    mensagensErro.Add("O telefone deve ser informado.");
                    camposErro.Add("txtDscTelefone");
                }

                // [FLUXO ATIVO] obriga a escolher Sim/Não ao editar
                if (!validador.ValidaDDL(this, ddlAtivo, "Informe se o registro está ativo ou não."))
                {
                    mensagensErro.Add("Informe se o registro está ativo ou não.");
                    camposErro.Add("ddlAtivo");
                }

                bool usaCoordenadas = UsaCoordenadas();
                if (!usaCoordenadas)
                    ValidarEndereco(validador, mensagensErro, camposErro);
                else if (SemEnderecoOficial() && string.IsNullOrWhiteSpace(CepDigital.CodificarCurto(txtLatitude.Text, txtLongitude.Text)))
                {
                    mensagensErro.Add("A latitude/longitude está incompleta ou fora da área atendida. Confira o ponto ou o Cep Digital.");
                    camposErro.Add("txtLatitude");
                    camposErro.Add("txtLongitude");
                }

                // A localização escolhida no mapa também deve permanecer válida
                ValidarCoordenadas(validador, mensagensErro, camposErro);
            }

            if (mensagensErro.Count > 0)
            {
                validador.DisparaMensagemErro(this, mensagensErro, camposErro);
                return false;
            }

            return true;
        }

        // Logradouro (selecionado no autocomplete), número e bairro
        private void ValidarEndereco(Validacao validador, List<string> mensagensErro, List<string> camposErro)
        {
            if (!validador.ValidaTXT(this, txtNomLog, "O nome do logradouro deve ser informado."))
            {
                mensagensErro.Add("O nome do logradouro deve ser informado.");
                camposErro.Add("txtNomLog");
            }

            if (!validador.ValidaTXT(this, txtCodLog, "O nome do logradouro deve ser selecionado da lista."))
            {
                mensagensErro.Add("O nome do logradouro deve ser selecionado da lista.");
                camposErro.Add("txtCodLog");
            }

            if (!validador.ValidaTXT(this, txtNumLog, "O número do logradouro deve ser informado."))
            {
                mensagensErro.Add("O número do logradouro deve ser informado.");
                camposErro.Add("txtNumLog");
            }

            if (!validador.ValidaDDL(this, ddlBairro, "O bairro deve ser informado."))
            {
                mensagensErro.Add("O bairro deve ser informado.");
                camposErro.Add("ddlBairro");
            }

            // O logradouro digitado precisa existir na base de sugestões
            if (!string.IsNullOrWhiteSpace(txtNomLog.Text))
            {
                string[] logradouroItems = GetCompletionLogradouro(txtNomLog.Text, 10, "contextKey");
                if (!logradouroItems.Any(item => item.Contains(txtNomLog.Text.ToUpper())))
                {
                    mensagensErro.Add("Nome de Logradouro não existe.");
                    camposErro.Add("txtNomLog");
                }
            }
        }

        // AJUSTE: valida os campos de latitude e longitude (obrigatórios e em formato válido)
        private void ValidarCoordenadas(Validacao validador, List<string> mensagensErro, List<string> camposErro)
        {
            if (!validador.ValidaTXT(this, txtLatitude, "A latitude deve ser informada."))
            {
                mensagensErro.Add("A latitude deve ser informada.");
                camposErro.Add("txtLatitude");
            }
            else if (!CoordenadaValida(txtLatitude.Text, true))
            {
                mensagensErro.Add("Informe uma latitude válida (exemplo: -23,6610).");
                camposErro.Add("txtLatitude");
            }

            if (!validador.ValidaTXT(this, txtLongitude, "A longitude deve ser informada."))
            {
                mensagensErro.Add("A longitude deve ser informada.");
                camposErro.Add("txtLongitude");
            }
            else if (!CoordenadaValida(txtLongitude.Text, false))
            {
                mensagensErro.Add("Informe uma longitude válida (exemplo: -46,5510).");
                camposErro.Add("txtLongitude");
            }
        }

        // AJUSTE: aceita vírgula ou ponto como separador decimal e confere o intervalo da coordenada
        private static bool CoordenadaValida(string valor, bool ehLatitude)
        {
            valor = (valor ?? string.Empty).Trim().Replace('.', ',');

            if (!System.Text.RegularExpressions.Regex.IsMatch(valor, @"^-?\d{1,3}(,\d+)?$"))
            {
                return false;
            }

            if (!decimal.TryParse(valor, NumberStyles.AllowLeadingSign | NumberStyles.AllowDecimalPoint,
                new CultureInfo("pt-BR"), out decimal numero))
            {
                return false;
            }

            double limite = ehLatitude ? 90d : 180d;
            return Math.Abs((double)numero) <= limite;
        }

        #endregion

        #region Métodos de Mapa e Coordenadas

        // AJUSTE: o endereço do iframe do mapa é montado no code-behind, antes da
        // renderização, em todo postback em que o mapa estiver aberto (expressões
        // inline "<%= %>" não são avaliadas em atributos de controles runat="server").
        private void LojaSolidaria_PreRender(object sender, EventArgs e)
        {
            if (divMapa.Visible)
            {
                ifrmMapa.Attributes["src"] = MontarUrlMapa();
            }
            AtualizarCepDigitalCampo();
        }


        private bool UsaCoordenadas()
        {
            if (hdfSelecao.Value == "LatLong") return true;
            if (hdfSelecao.Value == "LogNum") return false;

            bool registroComCoordenadas =
                (string.Equals(txtTipo.Text, "editar", StringComparison.OrdinalIgnoreCase)
                 || string.Equals(txtTipo.Text, "Atualizar", StringComparison.OrdinalIgnoreCase))
                && CoordenadaValida(txtLatitude.Text, true)
                && CoordenadaValida(txtLongitude.Text, false);

            return registroComCoordenadas;
        }

        private bool SemEnderecoOficial()
        {
            return UsaCoordenadas()
                && string.IsNullOrWhiteSpace(txtCodLog.Text)
                && string.IsNullOrWhiteSpace(txtNomLog.Text);
        }

        private void AtualizarCepDigitalCampo(string codigoCompleto = null)
        {
            string codigo = codigoCompleto;
            if (string.IsNullOrWhiteSpace(codigo))
                codigo = CepDigital.CodificarCurto(txtLatitude.Text, txtLongitude.Text);
            if (string.IsNullOrWhiteSpace(codigo)) return;

            ScriptManager.RegisterStartupScript(this, GetType(), "cepDigitalCampo",
                "(function(){var c=document.getElementById('txtPlusCode'); if(c) c.value='" + HttpUtility.JavaScriptStringEncode(codigo) + "';})();", true);
        }

        private string MontarUrlMapa()
        {
            return "https://sigamapa.santoandre.sp.gov.br/Restrito/indexRestrito_Localiza_Lat_Long.php"
                + "?lat=" + HttpUtility.UrlEncode(CoordenadaParaUrl(latitude))
                + "&long=" + HttpUtility.UrlEncode(CoordenadaParaUrl(longitude));
        }

        // O sigamapa espera o decimal com ponto; os campos da tela (e o banco)
        // podem usar vírgula, então converte antes de montar a URL
        private static string CoordenadaParaUrl(string coordenada)
        {
            return (coordenada ?? string.Empty).Trim().Replace(',', '.');
        }

        private void MostrarMapa()
        {
            divEditar.Visible = true;
            divMapa.Visible = true;
            divBotoes.Visible = true;
            btnAlertRadio.Visible = false;
            BloquearCampos();
            descerpag(1200);
            ScriptManager.RegisterStartupScript(this, GetType(), "esconderLoading", "esconderLoading();", true);
        }

        private void VoltarParaEdicao(bool manterMapa = false)
        {
            divEditar.Visible = true;
            LiberarCampos();

            if (manterMapa)
            {
                // AJUSTE: validação da gravação reprovada — volta para a edição
                // com os campos liberados, mas mantém o mapa aberto exibindo a
                // localização já escolhida, junto com os botões Alterar/Adicionar.
                divMapa.Visible = true;
                divBotoes.Visible = true;
                btnAlertRadio.Visible = false;
                btnMapa.Visible = true;
                btnAcaoMapa.Visible = true;

                // Mantém o mapa em sincronia com os campos, se as coordenadas ainda forem válidas
                if (CoordenadaValida(txtLatitude.Text, true) && CoordenadaValida(txtLongitude.Text, false))
                {
                    latitude = txtLatitude.Text.Trim();
                    longitude = txtLongitude.Text.Trim();
                }
            }
            else
            {
                divMapa.Visible = false;
                divBotoes.Visible = false;
                btnAlertRadio.Visible = true;
                btnAcaoMapa.Visible = true;
                hdfSelecao.Value = "";
            }

            ScriptManager.RegisterStartupScript(this, GetType(), "esconderLoading", "esconderLoading();", true);
        }

        // AJUSTE: retorna true quando localizou o endereço no webservice.
        private bool LatLong()
        {
            bool sucesso = false;

            if (int.TryParse(txtCodLog.Text, out int codLog) && int.TryParse(txtNumLog.Text, out int numLog))
            {
                DataTable dt = new WebServiceDAL().RetornaLatLongEndereco(codLog, numLog);

                if (dt.Rows.Count > 0)
                {
                    latitude = dt.Rows[0]["Latitude"].ToString();
                    longitude = dt.Rows[0]["Longitude"].ToString();
                    txtLatitude.Text = latitude;
                    txtLongitude.Text = longitude;
                    sucesso = true;
                }
                else
                {
                    ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                    "swalPadrao('Atenção!', 'Nenhuma localização foi encontrada para o endereço informado.', 'warning')", true);
                }
            }
            else
            {
                ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                "swalPadrao('Atenção!', 'O endereço não foi encontrado.', 'warning')", true);
            }

            descerpag(2000);
            return sucesso;
        }

        #endregion

        #region Métodos Auxiliares de Interface

        private void LimparCampos()
        {
            txtID.Text = string.Empty;
            txtNomLoja.Text = string.Empty;
            txtDscLoja.Text = string.Empty;
            txtDscFuncionamento.Text = string.Empty;
            txtDscEmail.Text = string.Empty;
            txtDscTelefone.Text = string.Empty;
            txtNomLog.Text = string.Empty;
            txtCodLog.Text = string.Empty;
            txtNumLog.Text = string.Empty;
            ddlBairro.SelectedIndex = -1;
            ddlAtivo.SelectedIndex = -1;
            txtLatitude.Text = "-23,";
            txtLongitude.Text = "-46,";
            hdfSelecao.Value = string.Empty;
            hdfCliqueMapa.Value = string.Empty;

            LiberarCampos();
            ddlBairro.Items.Clear();

            // Limpar a grid
            rptTabelaDados1.DataSource = null;
            rptTabelaDados1.DataBind();

        }

        private void BloquearCampos()
        {
            txtNomLoja.Enabled = false;
            txtDscLoja.Enabled = false;
            txtDscEmail.Enabled = false;
            txtDscTelefone.Enabled = false;
            txtDscFuncionamento.Enabled = false;
            ddlBairro.Enabled = false;
            ddlAtivo.Enabled = false;
            txtNomLog.Enabled = false;
            txtNumLog.Enabled = false;
            txtLatitude.Enabled = false;
            txtLongitude.Enabled = false;
        }

        private void LiberarCampos()
        {
            txtNomLoja.Enabled = true;
            txtDscLoja.Enabled = true;
            txtDscEmail.Enabled = true;
            txtDscTelefone.Enabled = true;
            txtDscFuncionamento.Enabled = true;
            ddlBairro.Enabled = true;
            ddlAtivo.Enabled = true;
            txtNomLog.Enabled = true;
            txtNumLog.Enabled = true;
            txtLatitude.Enabled = true;
            txtLongitude.Enabled = true;
        }

        public void descerpag(int n)
        {
            ScriptManager.RegisterStartupScript(this, GetType(), "scrollDown", $"window.scrollBy(0,{n});", true);
        }

        #endregion
    }
}
