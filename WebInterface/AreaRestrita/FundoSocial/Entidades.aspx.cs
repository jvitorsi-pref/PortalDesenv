using PortalSiga.Model.AreaRestrita.FundoSocial;
using PortalSiga.OracleDAL.AreaRestrita;
using PortalSiga.OracleDAL.AreaRestrita.Consultas;
using PortalSiga.OracleDAL.AreaRestrita.FundoSocial;
using PortalSiga.WebControls;
using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using PortalSiga.Model.AreaRestrita.Funcionalidades;

namespace WebInterface.AreaRestrita.FundoSocial
{
    public partial class Entidades : PageBase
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
            //Botão Voltar
            BotaoVoltar.Click += BotaoVoltar_Click;

            // AJUSTE: monta o endereço do iframe do mapa no momento da renderização
            PreRender += Entidades_PreRender;

            // Define qual permissão é necessária para acessar essa página
            PermissaoNecessaria = "FundoSocial";

            if (!IsPostBack)
            {
                CarregarGrid();
                divListar.Visible = true;
                divEditar.Visible = false;
                divMapa.Visible = false;
                divBotoesMapa.Visible = false;
                lblTitulo.Text = "Gerenciar Entidades";
                ScriptManager.RegisterStartupScript(this, GetType(), "esconderLoading", "esconderLoading();", true);
            }
        }

        protected void BotaoVoltar_Click(object sender, EventArgs e)
        {
            LimparCampos();
            if (divListar.Visible)
            {
                Response.Redirect("~/AreaRestrita/MenuFundoSocial.aspx");
            }
            else if (divEditar.Visible)
            {
                if (divMapa.Visible)
                {
                    divEditar.Visible = true;
                    lblTitulo.Text = "Atualizar Entidade";
                    divMapa.Visible = false;
                    divBotoesMapa.Visible = false;

                    LiberarCampos();

                    btnAlertRadio.Visible = true;
                    ScriptManager.RegisterStartupScript(this, GetType(), "esconderLoading", "esconderLoading();", true);
                }
                else
                {
                    divListar.Visible = true;
                    divEditar.Visible = false;
                    LimparCampos();
                    lblTitulo.Text = "Gerenciar Entidades";
                    ScriptManager.RegisterStartupScript(this, GetType(), "esconderLoading", "esconderLoading();", true);
                }
            }
        }

        #endregion

        #region Eventos de Grid/Repeater

        protected void rptTabelaDados1_ItemDataBound(object sender, RepeaterItemEventArgs e)
        {
            if (e.Item.ItemType == ListItemType.Item || e.Item.ItemType == ListItemType.AlternatingItem)
            {
                string status = (DataBinder.Eval(e.Item.DataItem, "IND_PUBLICO") ?? "").ToString();

                Image imgStatus = (Image)e.Item.FindControl("imgStatus");
                if (imgStatus == null) return;

                bool ehPublico = status == "1";

                if (ehPublico)
                {
                    imgStatus.ImageUrl = "~/Includes/Icones/ico_Visivel.png";
                    imgStatus.ToolTip = "Visível ao público";
                }
                else
                {
                    imgStatus.ImageUrl = "~/Includes/Icones/ico_Oculto.png";
                    imgStatus.ToolTip = "Oculto ao público";
                }
            }
        }

        protected void btnTabelaDados1_Click(object sender, EventArgs e)
        {
            LimparCampos();
            divListar.Visible = false;
            divEditar.Visible = true;
            divMapa.Visible = false;
            divBotoesMapa.Visible = false;
            txtID.Text = hfIdRegistro1.Value;
            divPublico.Visible = true;

            EntidadeInfo Info = new EntidadesDAL().Selecionar(txtID.Text);

            if (Info == null)
            {
                ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                    "Swal.fire('Atenção!', 'Registro não encontrado.', 'warning')", true);
                divListar.Visible = true;
                divEditar.Visible = false;
                CarregarGrid();
                ScriptManager.RegisterStartupScript(this, GetType(), "esconderLoading", "esconderLoading();", true);
                return;
            }

            if (ddlCategoria.Items.Count == 0) CarregarCategorias();

            txtNomEntidade.Text = Info.NomEntidade;
            txtNomLog.Text = Info.NomLog;
            txtCodLog.Text = Info.CodLog;
            txtNumLogradouro.Text = Info.NumLog;
            if (Info.CodLog != "")
            {
                CarregarBairros(Info.CodLog);
            }
            ddlBairro.SelectedValue = Info.CodBairro;
            ddlCategoria.SelectedValue = Info.CodCategoria;
            ddlPublico.SelectedValue = NormalizarIndPublico(Info.IndPublico);

            txtDscLatitude.Text = string.IsNullOrEmpty(Info.Latitude) ? latitude : Info.Latitude;
            txtDscLongitude.Text = string.IsNullOrEmpty(Info.Longitude) ? longitude : Info.Longitude;
            latitude = string.IsNullOrEmpty(Info.Latitude) ? latitude : Info.Latitude;
            longitude = string.IsNullOrEmpty(Info.Longitude) ? longitude : Info.Longitude;
            AtualizarCepDigitalCampo(Info.CepDigital);

            switch (hfAcao1.Value)
            {
                case "editar":
                    lblTitulo.Text = "Atualizar Entidade";
                    txtTipo.Text = "Atualizar";
                    btnAcaoMapa.Text = "Atualizar";
                    btnMapa.Visible = true;
                    btnAcaoMapa.Visible = true;
                    break;
                case "excluir":
                    // AJUSTE (novo fluxo de exclusão): não entra mais na tela de
                    // edição com o mapa. O popup de confirmação abre sobre a própria
                    // tabela e, se confirmado, aciona btnConfirmarExclusao no servidor.
                    txtTipo.Text = string.Empty;
                    divListar.Visible = true;
                    divEditar.Visible = false;
                    MostrarConfirmacaoExclusao();
                    break;
            }

            btnAlertRadio.Visible = true;
            ScriptManager.RegisterStartupScript(this, GetType(), "esconderLoading", "esconderLoading();", true);
        }

        #endregion

        #region Eventos de Botões - CRUD

        protected void btnAdicionar_Click(object sender, EventArgs e)
        {
            txtTipo.Text = "Adicionar";
            divListar.Visible = false;
            divEditar.Visible = true;
            divMapa.Visible = false;
            divBotoesMapa.Visible = false;
            btnAlertRadio.Visible = true;
            btnAcaoMapa.Text = "Adicionar";
            lblTitulo.Text = "Adicionar Entidade";
            LimparCampos();
            CarregarCategorias();
            ddlPublico.Visible = true;
            ScriptManager.RegisterStartupScript(this, GetType(), "esconderLoading", "esconderLoading();", true);
        }

        protected void btnAcao_Click(object sender, EventArgs e)
        {
            Gravar();
        }

        protected void btnConfirmarExclusao_Click(object sender, EventArgs e)
        {
            // AJUSTE (novo fluxo de exclusão): só chega aqui se o usuário confirmou
            // o popup exibido sobre a tabela.
            string id = hfIdRegistro1.Value;

            if (string.IsNullOrWhiteSpace(id))
            {
                ScriptManager.RegisterStartupScript(this, GetType(), "esconderLoading", "esconderLoading();", true);
                return;
            }

            new EntidadesDAL().Deletar(id);
            ClientScript.RegisterClientScriptBlock(GetType(), "alert",
            "Swal.fire('Sucesso!', 'Entidade excluída com sucesso!', 'success')", true);

            lblTitulo.Text = "Gerenciar Entidades";
            divListar.Visible = true;
            divEditar.Visible = false;
            divMapa.Visible = false;
            divBotoesMapa.Visible = false;
            btnAlertRadio.Visible = true;
            LimparCampos();
            CarregarGrid();
            ScriptManager.RegisterStartupScript(this, GetType(), "esconderLoading", "esconderLoading();", true);
        }

        // AJUSTE: exibe o popup de confirmação de exclusão sobre a própria tabela.
        // Se confirmar, aciona o btnConfirmarExclusao oculto; se não, permanece na tabela.
        private void MostrarConfirmacaoExclusao()
        {
            ScriptManager.RegisterStartupScript(this, GetType(), "confirmarExclusao",
                "Swal.fire({ title: 'Atenção!', text: 'Deseja realmente excluir este registro?', icon: 'warning', showCancelButton: true, confirmButtonColor: '#d33', cancelButtonColor: '#6c757d', confirmButtonText: 'Sim, excluir', cancelButtonText: 'Cancelar' }).then(function (result) { if (result.isConfirmed) { document.getElementById('" + btnConfirmarExclusao.ClientID + "').click(); } });", true);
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
                        if (!LatLong())
                        {
                            ScriptManager.RegisterStartupScript(this, GetType(), "esconderLoading", "esconderLoading();", true);
                            return;
                        }
                    }
                    else
                    {
                        latitude = txtDscLatitude.Text.Trim();
                        longitude = txtDscLongitude.Text.Trim();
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
                            txtNumLogradouro.Text = enderecoAproximado.NumeroAproximado.ToString();
                        }
                        else
                        {
                            // Sem endereço oficial próximo: limpa qualquer endereço anterior
                            // para que o ponto seja identificado apenas pelas coordenadas/Cep Digital.
                            txtCodLog.Text = string.Empty;
                            txtNomLog.Text = string.Empty;
                            txtNumLogradouro.Text = string.Empty;
                            ddlBairro.Items.Clear();
                            string cepDigital = CepDigital.CodificarCurto(latitude, longitude);
                            if (!string.IsNullOrWhiteSpace(cepDigital))
                            {
                                lblEnderecoAproximado.Text = "📍 Sem endereço oficial próximo &middot; Cep Digital: " + Server.HtmlEncode(cepDigital);
                                lblEnderecoAproximado.ToolTip = "O ponto será identificado pelas coordenadas e pelo Cep Digital.";
                                lblEnderecoAproximado.Visible = true;
                                AtualizarCepDigitalCampo(cepDigital);
                            }
                            else
                            {
                                lblEnderecoAproximado.Visible = false;
                            }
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
                string.IsNullOrWhiteSpace(txtDscLatitude.Text) ||
                string.IsNullOrWhiteSpace(txtDscLongitude.Text))
            {
                ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                    "Swal.fire('Atenção!', 'Clique no local desejado no mapa.', 'warning')", true);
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

        protected void txtNomLog_TextChanged(object sender, EventArgs e)
        {
            txtCodLog.Text = string.Empty;
            txtNumLogradouro.Text = string.Empty;
            ddlBairro.Items.Clear();

            if (txtNomLog.Text.Contains(" - "))
            {
                string nome_log = txtNomLog.Text;
                int posicaoCaractere = nome_log.LastIndexOf("- ");
                string conteudoAntes = nome_log.Substring(0, posicaoCaractere).Trim();
                nome_log = nome_log.Substring(posicaoCaractere + 1);
                txtCodLog.Text = nome_log.Trim();
                txtNomLog.Text = conteudoAntes;
            }
            else
            {
                ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                    "swalPadrao('Atenção!', 'Selecione o logradouro na lista de sugestões.', 'warning');", true);
                txtNomLog.Text = string.Empty;
                txtCodLog.Text = string.Empty;
            }
            if (txtCodLog.Text != "")
            {
                CarregarBairros(txtCodLog.Text);
            }
            descerpag(1000);
            ScriptManager.RegisterStartupScript(this, GetType(), "esconderLoading", "esconderLoading();", true);
        }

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

        #endregion

        #region Métodos de Carregamento de Dados

        private void CarregarGrid()
        {
            DataTable dt = new EntidadesDAL().Listar();

            if (dt.Rows.Count > 0)
            {
                rptTabelaDados1.DataSource = dt;
                rptTabelaDados1.DataBind();
            }
            else
            {
                ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                "Swal.fire('Atenção!', 'Nenhum registro encontrado.', 'warning')", true);
            }
        }

        private void CarregarCategorias()
        {
            DataTable dt = new EntidadesDAL().ListarCategorias();
            ddlCategoria.DataSource = dt;
            ddlCategoria.DataBind();
            ddlCategoria.Items.Insert(0, new ListItem("Selecione", ""));
        }

        private void CarregarBairros(string codLog)
        {
            DataTable dt1 = new ConsultaBairrosDAL().ComboBairrosRua(codLog);
            ddlBairro.DataSource = dt1;
            ddlBairro.DataBind();
            ddlBairro.Items.Insert(0, new ListItem("Selecione", ""));
        }

        #endregion

        #region Métodos de Gravação e Exclusão

        private void Gravar()
        {
            if (!Valida())
            {
                // AJUSTE: só chega aqui ao clicar em Adicionar/Atualizar com o
                // mapa aberto. Se a validação cobrar algum campo, volta para a
                // edição com os campos liberados, mas mantendo o mapa aberto e
                // a localização escolhida visível.
                VoltarParaEdicao(divMapa.Visible);
                return;
            }

            EntidadeInfo Info = new EntidadeInfo();
            Info.ID = txtID.Text;
            Info.NomEntidade = txtNomEntidade.Text;
            Info.NomLog = txtNomLog.Text;
            Info.CodLog = txtCodLog.Text;
            Info.NumLog = txtNumLogradouro.Text;
            Info.CodBairro = ddlBairro.SelectedValue;
            Info.CodCategoria = ddlCategoria.SelectedValue;
            Info.IndPublico = (divPublico.Visible && ddlPublico.SelectedValue != "-1" && ddlPublico.SelectedValue != "")
                            ? ddlPublico.SelectedValue
                            : "1";
            Info.Latitude = txtDscLatitude.Text.Trim();
            Info.Longitude = txtDscLongitude.Text.Trim();
            Info.CepDigital = CepDigital.CodificarCurto(txtDscLatitude.Text, txtDscLongitude.Text);

            switch (txtTipo.Text)
            {
                case "Adicionar":
                    new EntidadesDAL().Incluir(Info);
                    ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                    "Swal.fire('Sucesso!', 'Inclusão efetuada com sucesso', 'success')", true);
                    break;
                case "Atualizar":
                    new EntidadesDAL().Alterar(Info);
                    ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                    "Swal.fire('Sucesso!', 'Alteração efetuada com sucesso', 'success')", true);
                    break;
            }

            lblTitulo.Text = "Gerenciar Entidades";
            LimparCampos();
            CarregarGrid();
            divListar.Visible = true;
            divEditar.Visible = false;
            divMapa.Visible = false;
            divBotoesMapa.Visible = false;
            btnAlertRadio.Visible = true;
            ScriptManager.RegisterStartupScript(this, GetType(), "esconderLoading", "esconderLoading();", true);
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
                    if (!validador.ValidaTXT(this, txtNomLog, "O logradouro deve ser informado."))
                    {
                        mensagensErro.Add("O logradouro deve ser informado.");
                        camposErro.Add("txtNomLog");
                    }

                    if (!validador.ValidaTXT(this, txtCodLog, "O logradouro deve ser selecionado na lista de sugestões."))
                    {
                        mensagensErro.Add("O logradouro deve ser selecionado na lista de sugestões.");
                        camposErro.Add("txtCodLog");
                    }

                    if (!validador.ValidaTXT(this, txtNumLogradouro, "O número do logradouro deve ser informado."))
                    {
                        mensagensErro.Add("O número do logradouro deve ser informado.");
                        camposErro.Add("txtNumLogradouro");
                    }

                    if (!validador.ValidaDDL(this, ddlBairro, "O bairro deve ser informado."))
                    {
                        mensagensErro.Add("O bairro deve ser informado.");
                        camposErro.Add("ddlBairro");
                    }
                }
                else
                {
                    // Latitude e Longitude (digitados ou escolhidos pelo clique no mapa)
                    ValidarCoordenadas(validador, mensagensErro, camposErro);
                    if (mensagensErro.Count == 0 && string.IsNullOrWhiteSpace(CepDigital.CodificarCurto(txtDscLatitude.Text, txtDscLongitude.Text)))
                    {
                        mensagensErro.Add("A latitude/longitude está incompleta ou fora da área atendida. Confira o ponto ou o Cep Digital.");
                        camposErro.Add("txtDscLatitude");
                        camposErro.Add("txtDscLongitude");
                    }
                }
            }
            else
            {
                // Validação completa: executada apenas ao clicar em Adicionar/Atualizar,
                // depois que a localização já foi confirmada no mapa
                if (txtTipo.Text == "Atualizar")
                {
                    if (!validador.ValidaTXT(this, txtID, "ID deve ser Informado.")) return false;
                }
                if (!validador.ValidaTXT(this, txtNomEntidade))
                {
                    mensagensErro.Add("O nome da entidade deve ser informado.");
                    camposErro.Add("txtNomEntidade");
                }

                if (!validador.ValidaDDL(this, ddlCategoria, "A categoria deve ser informada."))
                {
                    mensagensErro.Add("A categoria deve ser informada.");
                    camposErro.Add("ddlCategoria");
                }

                if (!validador.ValidaDDL(this, ddlPublico, "A visibilidade ao público deve ser informada"))
                {
                    mensagensErro.Add("A visibilidade ao público deve ser informada");
                    camposErro.Add("ddlPublico");
                }

                if (SemEnderecoOficial() && string.IsNullOrWhiteSpace(CepDigital.CodificarCurto(txtDscLatitude.Text, txtDscLongitude.Text)))
                {
                    mensagensErro.Add("A latitude/longitude está incompleta ou fora da área atendida. Confira o ponto ou o Cep Digital.");
                    camposErro.Add("txtDscLatitude");
                    camposErro.Add("txtDscLongitude");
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

        // AJUSTE: valida os campos de latitude e longitude (obrigatórios e em formato válido)
        private void ValidarCoordenadas(Validacao validador, List<string> mensagensErro, List<string> camposErro)
        {
            if (!validador.ValidaTXT(this, txtDscLatitude, "A latitude deve ser informada."))
            {
                mensagensErro.Add("A latitude deve ser informada.");
                camposErro.Add("txtDscLatitude");
            }
            else if (!CoordenadaValida(txtDscLatitude.Text, true))
            {
                mensagensErro.Add("Informe uma latitude válida (exemplo: -23,6610).");
                camposErro.Add("txtDscLatitude");
            }

            if (!validador.ValidaTXT(this, txtDscLongitude, "A longitude deve ser informada."))
            {
                mensagensErro.Add("A longitude deve ser informada.");
                camposErro.Add("txtDscLongitude");
            }
            else if (!CoordenadaValida(txtDscLongitude.Text, false))
            {
                mensagensErro.Add("Informe uma longitude válida (exemplo: -46,5510).");
                camposErro.Add("txtDscLongitude");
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

        private string NormalizarIndPublico(string indPublico)
        {
            string valor = (indPublico ?? "").Trim().ToUpper();
            if (valor != "1" && valor != "0")
            {
                return "-1";
            }
            else
            {
                return valor;
            }
        }

        #endregion

        #region Métodos de Mapa e Coordenadas

        // AJUSTE: o iframe do mapa possui runat="server" e o ASP.NET não avalia
        // expressões inline dentro de atributos de controles de servidor — o src
        // com "<%= latitude %>" era enviado literalmente ao sigamapa, que abria o
        // mapa sempre na posição padrão. Por isso o endereço é montado aqui, antes
        // da renderização, em todo postback em que o mapa estiver aberto.
        private void Entidades_PreRender(object sender, EventArgs e)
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
                && CoordenadaValida(txtDscLatitude.Text, true)
                && CoordenadaValida(txtDscLongitude.Text, false);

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
                codigo = CepDigital.CodificarCurto(txtDscLatitude.Text, txtDscLongitude.Text);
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
            divBotoesMapa.Visible = true;
            btnAlertRadio.Visible = false;
            BloquearCampos();
            descerpag(1000);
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
                divBotoesMapa.Visible = true;
                btnAlertRadio.Visible = false;
                btnMapa.Visible = true;
                btnAcaoMapa.Visible = true;

                // Mantém o mapa em sincronia com os campos, se as coordenadas ainda forem válidas
                if (CoordenadaValida(txtDscLatitude.Text, true) && CoordenadaValida(txtDscLongitude.Text, false))
                {
                    latitude = txtDscLatitude.Text.Trim();
                    longitude = txtDscLongitude.Text.Trim();
                }
            }
            else
            {
                divMapa.Visible = false;
                divBotoesMapa.Visible = false;
                btnAlertRadio.Visible = true;
                btnAcaoMapa.Visible = true;
            }

            ScriptManager.RegisterStartupScript(this, GetType(), "esconderLoading", "esconderLoading();", true);
        }

        // AJUSTE: retorna true quando localizou o endereço no webservice.
        private bool LatLong()
        {
            bool sucesso = false;

            if (int.TryParse(txtCodLog.Text, out int codLog) && int.TryParse(txtNumLogradouro.Text, out int numLog))
            {
                DataTable dt = new WebServiceDAL().RetornaLatLongEndereco(codLog, numLog);

                if (dt.Rows.Count > 0)
                {
                    latitude = dt.Rows[0]["Latitude"].ToString();
                    longitude = dt.Rows[0]["Longitude"].ToString();
                    txtDscLatitude.Text = latitude;
                    txtDscLongitude.Text = longitude;
                    sucesso = true;
                }
                else
                {
                    ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                    "Swal.fire('Atenção!', 'Nenhuma localização foi encontrada para o endereço informado.', 'warning')", true);
                }
            }
            else
            {
                ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                "Swal.fire('Atenção!', 'O endereço não foi encontrado.', 'warning')", true);
            }

            descerpag(2000);
            return sucesso;
        }

        #endregion

        #region Métodos Auxiliares de Interface

        private void LimparCampos()
        {
            txtNomEntidade.Text = string.Empty;
            txtNomLog.Text = string.Empty;
            txtCodLog.Text = string.Empty;
            txtNumLogradouro.Text = string.Empty;
            ddlBairro.SelectedIndex = -1;
            ddlCategoria.SelectedIndex = -1;
            ddlPublico.SelectedIndex = -1;
            txtDscLatitude.Text = latitude;
            txtDscLongitude.Text = longitude;
            hdfSelecao.Value = string.Empty;
            hdfCliqueMapa.Value = string.Empty;

            LiberarCampos();
            ddlBairro.Items.Clear();

            btnAlertRadio.Visible = true;
            btnMapa.Visible = true;
            btnAcaoMapa.Visible = true;
        }

        private void BloquearCampos()
        {
            txtNomEntidade.Enabled = false;
            ddlCategoria.Enabled = false;
            txtNomLog.Enabled = false;
            txtNumLogradouro.Enabled = false;
            ddlBairro.Enabled = false;
            txtDscLatitude.Enabled = false;
            txtDscLongitude.Enabled = false;
            ddlPublico.Enabled = false;
        }

        private void LiberarCampos()
        {
            txtNomEntidade.Enabled = true;
            ddlCategoria.Enabled = true;
            txtNomLog.Enabled = true;
            txtNumLogradouro.Enabled = true;
            ddlBairro.Enabled = true;
            txtDscLatitude.Enabled = true;
            txtDscLongitude.Enabled = true;
            ddlPublico.Enabled = true;
        }

        public void descerpag(int n)
        {
            ScriptManager.RegisterStartupScript(this, GetType(), "scrollDown", $"window.scrollBy(0,{n});", true);
        }

        #endregion
    }
}