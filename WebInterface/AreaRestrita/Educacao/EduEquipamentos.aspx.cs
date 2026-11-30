using PortalSiga.Model.AreaRestrita.Educacao;
using PortalSiga.Model.AreaRestrita.Funcionalidades;
using PortalSiga.OracleDAL.AreaRestrita;
using PortalSiga.OracleDAL.AreaRestrita.Consultas;
using PortalSiga.OracleDAL.AreaRestrita.Educacao;
using PortalSiga.WebControls;
using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using static PortalSiga.OracleDAL.AreaRestrita.CalculoGeometriaDAL;

namespace WebInterface.AreaRestrita.Educacao
{
    public partial class EduEquipamentos : PageBase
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
            PermissaoNecessaria = "Educacao";
            //Botão Voltar
            BotaoVoltar.Click += BotaoVoltar_Click;
            btnTabelaDados1.Attributes["data-clientid"] = btnTabelaDados1.ClientID;
            btnTabelaDados2.Attributes["data-clientid"] = btnTabelaDados2.ClientID;

            // AJUSTE: monta o endereço do iframe do mapa no momento da renderização           

            if (!IsPostBack)
            {
                LimparCampos();
                CarregarGrid();
                divListar.Visible = true;
                divEditar.Visible = false;
                divMapa.Visible = false;
                divBotoes.Visible = false;
                lblTitulo.Text = "Gerenciar Equipamentos";
                ScriptManager.RegisterStartupScript(this, GetType(), "esconderLoading", "esconderLoading();", true);
            }
        }

        protected void BotaoVoltar_Click(object sender, EventArgs e)
        {
            if (divListar.Visible)
            {
                Response.Redirect("~/AreaRestrita/MenuEducacao.aspx");
                return;
            }
            else if (divEditar.Visible)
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
                    lblTitulo.Text = "Gerenciar Equipamentos";
                    divEditar.Visible = false;
                    divListar.Visible = true;
                    divMapa.Visible = false;
                    divBotoes.Visible = false;
                    btnAlertRadio.Visible = false;
                }
            }
            ScriptManager.RegisterStartupScript(this, GetType(), "esconderLoading", "esconderLoading();", true);
        }

        #endregion

        #region Eventos de Grid/Repeater

        protected void btnTabelaDados1_Click(object sender, EventArgs e)
        {
            // Ativar/Desativar direto pela grid (mesmo fluxo do BancoAlimentos):
            // o ícone da coluna de ação manda sempre data-action="excluir"; o que decide
            // entre desativar e reativar é o IND_ATIVO atual do registro.
            if (hfAcao1.Value == "excluir")
            {
                AlternarAtivo();
                return;
            }

            LimparCampos();
            string acao = hfAcao1.Value;
            txtTipo.Text = (acao == "") ? txtTipo.Text : acao;
            string id = hfIdRegistro1.Value;
            txtID.Text = id;
            CarregarCombos();
            divListar.Visible = false;
            divEditar.Visible = true;
            divMapa.Visible = false;
            divBotoes.Visible = false;

            EduEquipamentoInfo Info = new EduEquipamentoDAL().Selecionar(txtID.Text);

            txtNomEquipamento.Text = Info.NomEquipamento;
            ddlTpoEquipamento.SelectedValue = Info.IndTpoEquipamento;
            txtTelefone.Text = Info.NumTelefone;
            txtEmail.Text = Info.DscEmail;
            ddlTpoEnsino.SelectedValue = Info.IndTpoEnsino;

            if (ddlTpoEquipamento.SelectedItem.Text == "CESA")
            {
                divFuncionamento.Visible = false;
                divEnsEduCesa.Visible = true;
                FormatarHorario(Info.DscFuncSeg, txtSegundaInicio, txtSegundaFim);
                FormatarHorario(Info.DscFuncTer, txtTercaInicio, txtTercaFim);
                FormatarHorario(Info.DscFuncQua, txtQuartaInicio, txtQuartaFim);
                FormatarHorario(Info.DscFuncQui, txtQuintaInicio, txtQuintaFim);
                FormatarHorario(Info.DscFuncSex, txtSextaInicio, txtSextaFim);
                FormatarHorario(Info.DscFuncSab, txtSabadoInicio, txtSabadoFim);
                FormatarHorario(Info.DscFuncDom, txtDomingoInicio, txtDomingoFim);
            }
            else
            {
                FormatarHorario(Info.DscFunc, txtFuncionamentoInicio, txtFuncionamentoFim);
            }

            if (ddlTpoEquipamento.SelectedItem.Text == "PARTICULAR")
            {
                divEnsPart_Estadual_EJA.Visible = true;
                btnTabelaDados2.Enabled = true;
                CarregarTipo();
            }

            if (ddlTpoEquipamento.SelectedItem.Text == "SUPERIOR")
            {
                divEnsSuperior.Visible = true;
                txtCodIE.Text = Info.CodIe;
                txtNomSigla.Text = Info.NomSigla;
                txtCategoria.Text = Info.DscCategoria;
                txtEmec.Text = Info.DscEmec;
                txtCompl.Text = Info.DscCompl;
            }

            if (ddlTpoEquipamento.SelectedItem.Text == "ESTADUAL")
            {
                divEnsEstadual.Visible = true;
                txtCodCIE.Text = Info.NumCie;
                divEnsPart_Estadual_EJA.Visible = true;
                btnTabelaDados2.Enabled = true;
                CarregarTipo();
            }

            ddlAtivo.SelectedValue = Info.IndAtivo;

            if (ddlTpoEquipamento.SelectedItem.Text == "EJA - MUNICIPAL" || ddlTpoEquipamento.SelectedItem.Text == "EMEI" || ddlTpoEquipamento.SelectedItem.Text == "CRECHE")
            {
                divEnsEja_Emei_Creches.Visible = true;
                txtCapacidadeTotal.Text = Info.NumCapacidTotal;
            }

            if (ddlTpoEquipamento.SelectedItem.Text == "EJA - MUNICIPAL")
            {
                divEnsPart_Estadual_EJA.Visible = true;
                btnTabelaDados2.Enabled = true;
                divEnsEja.Visible = true;
                txtNumeroClasses.Text = Info.NumClasses;
                txtCapacidClasse.Text = Info.NumCapacidClasse;
                CarregarTipo();
            }

            if (ddlTpoEquipamento.SelectedItem.Text == "EMEIEF")
            {
                divEnsEmeief.Visible = true;
                txtPreCapacTotal.Text = Info.NumPreCapacidTotal;
                txtPreVagasDisp.Text = Info.NumPreVagasDisp;
                txtFundCapacTotal.Text = Info.NumFundCapacTotal;
                txtFundVagasDisp.Text = Info.NumFundVagasDisp;
            }

            if (ddlTpoEquipamento.SelectedItem.Text == "CRECHE")
            {
                divEnsCreches.Visible = true;
                txtVagasDisp.Text = Info.NumVagasDisp;
                txtListaEspera.Text = Info.NumListaEspera;
                txtNumeroClasses.Text = Info.NumClasses;
                txtCapacidClasse.Text = Info.NumCapacidClasse;
            }

            txtNomLog.Text = Info.NomLog;
            txtCodLog.Text = Info.CodLog;
            txtNumLog.Text = Info.NumLog;

            if (!string.IsNullOrEmpty(Info.CodBairro))
            {
                DataTable dt = new ConsultaBairrosDAL().DadosBairro(Info.CodBairro);
                if (dt.Rows.Count > 0)
                {
                    ddlBairro.Items.Insert(0, new ListItem(dt.Rows[0]["NOM_BAIRRO"].ToString(), Info.CodBairro));
                }
            }

            if (Info.DscLatitude == "")
            {
                txtDscLatitude.Text = "-23,";
            }
            else
            {
                txtDscLatitude.Text = Info.DscLatitude;
            }
            if (Info.DscLongitude == "")
            {
                txtDscLongitude.Text = "-46,";
            }
            else
            {
                txtDscLongitude.Text = Info.DscLongitude;
            }

            switch (txtTipo.Text)
            {
                case "editar":
                    lblTitulo.Text = "Atualizar";
                    txtTipo.Text = "Atualizar";
                    btnAcaoMapa.Text = "Atualizar";
                    btnAlertRadio.Visible = true;
                    btnMapa.Visible = true;
                    btnAcaoMapa.Visible = true;
                    break;
            }
            ScriptManager.RegisterStartupScript(this, GetType(), "esconderLoading", "esconderLoading();", true);
        }

        protected void btnTabelaDados2_Click(object sender, EventArgs e)
        {
            string acao = hfAcao2.Value;
            string id = hfIdRegistro2.Value;

            if (txtTipo.Text == "adicionar")
            {
                if (acao == "excluir")
                {
                    // Recuperar o DataTable do ViewState
                    DataTable dt = (DataTable)ViewState["TabelaDados2"];

                    // Localiza a linha pelo valor do campo "ID"
                    DataRow rowToDelete = dt.AsEnumerable()
                        .FirstOrDefault(r => r["ID"].ToString() == id);

                    if (rowToDelete != null)
                    {
                        dt.Rows.Remove(rowToDelete);
                        ViewState["TabelaDados2"] = dt;
                        BindGrid();
                    }
                    descerpag(200);
                }
            }
            else
            {
                if (acao == "excluir")
                {
                    try
                    {
                        new EduEquipamentoDAL().RemoverCateg(id);
                        CarregarTipo();
                        ddlTipo.SelectedIndex = ddlTipo.Items.IndexOf(ddlTipo.Items.FindByValue(""));
                        ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                         "swalPadrao('Sucesso!', 'Excluído com sucesso', 'success')", true);
                    }
                    catch (Exception ex)
                    {
                        ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                        "swalPadrao('Erro!', 'Erro:" + ex.Message + "', 'error')", true);
                        return;
                    }
                }
            }
        }

        #endregion

        #region Eventos de Botões - CRUD

        protected void btnAdicionar_Click(object sender, EventArgs e)
        {
            txtTipo.Text = "adicionar";
            divListar.Visible = false;
            divEditar.Visible = true;
            btnAlertRadio.Visible = true;
            btnAcaoMapa.Text = "Adicionar";
            txtDscLatitude.Text = "-23,";
            txtDscLongitude.Text = "-46,";
            lblTitulo.Text = "Adicionar";
            LimparCampos();
            CarregarCombos();
            OcultarDivs();
            ScriptManager.RegisterStartupScript(this, GetType(), "esconderLoading", "esconderLoading();", true);
        }

        protected void btnAcao_Click(object sender, EventArgs e)
        {
            // btnAcaoMapa = "Adicionar" / "Atualizar": executa o salvamento após o usuário confirmar no mapa.
            // AJUSTE: a validação completa só é executada aqui. Se reprovar, volta
            // para a edição com os campos liberados, mantendo o mapa aberto e a
            // localização escolhida visível.
            if (!Valida())
            {
                VoltarParaEdicao(divMapa.Visible);
                return;
            }

            Formatacao formatacao = new Formatacao();
            EduEquipamentoInfo Info = new EduEquipamentoInfo();
            Info.Id = txtID.Text;
            Info.NomEquipamento = txtNomEquipamento.Text;
            Info.IndTpoEquipamento = ddlTpoEquipamento.SelectedValue;
            Info.NumTelefone = txtTelefone.Text;
            Info.DscEmail = txtEmail.Text;
            Info.IndTpoEnsino = ddlTpoEnsino.SelectedValue;
            Info.CodIe = txtCodIE.Text;
            Info.NomSigla = txtNomSigla.Text;
            Info.DscCategoria = txtCategoria.Text;
            Info.DscEmec = txtEmec.Text;
            Info.DscCompl = txtCompl.Text;
            Info.NumCie = txtCodCIE.Text;
            Info.IndAtivo = ddlAtivo.SelectedValue;
            Info.DscFunc = SalvarHorario(txtFuncionamentoInicio.Text, txtFuncionamentoFim.Text);
            Info.DscFuncSeg = SalvarHorario(txtSegundaInicio.Text, txtSegundaFim.Text);
            Info.DscFuncTer = SalvarHorario(txtTercaInicio.Text, txtTercaFim.Text);
            Info.DscFuncQua = SalvarHorario(txtQuartaInicio.Text, txtQuartaFim.Text);
            Info.DscFuncQui = SalvarHorario(txtQuintaInicio.Text, txtQuintaFim.Text);
            Info.DscFuncSex = SalvarHorario(txtSextaInicio.Text, txtSextaFim.Text);
            Info.DscFuncSab = SalvarHorario(txtSabadoInicio.Text, txtSabadoFim.Text);
            Info.DscFuncDom = SalvarHorario(txtDomingoInicio.Text, txtDomingoFim.Text);

            Info.NumCapacidTotal = txtCapacidadeTotal.Text;
            Info.NumPreCapacidTotal = txtPreCapacTotal.Text;
            Info.NumPreVagasDisp = txtPreVagasDisp.Text;
            Info.NumFundCapacTotal = txtFundCapacTotal.Text;
            Info.NumFundVagasDisp = txtFundVagasDisp.Text;
            Info.NumVagasDisp = txtVagasDisp.Text;
            Info.NumListaEspera = txtListaEspera.Text;
            Info.NumClasses = txtNumeroClasses.Text;
            Info.NumCapacidClasse = txtCapacidClasse.Text;
            Info.NomLog = txtNomLog.Text;
            Info.CodLog = txtCodLog.Text;
            Info.NumLog = txtNumLog.Text;
            Info.CodBairro = ddlBairro.SelectedValue;
            Info.DscLatitude = formatacao.FormataCoordenadas(txtDscLatitude.Text);
            Info.DscLongitude = formatacao.FormataCoordenadas(txtDscLongitude.Text);
            Info.TpoGeometria = UsaCoordenadas() ? "LatLong" : hdfSelecao.Value;
            Info.CepDigital = CepDigital.CodificarCurto(txtDscLatitude.Text, txtDscLongitude.Text);

            switch (txtTipo.Text)
            {
                case "adicionar":
                    EduEquipamentoDAL EduEquipamentoDAL = new EduEquipamentoDAL();
                    int seqId = EduEquipamentoDAL.Incluir(Info);
                    Info.Id = seqId.ToString();
                    txtID.Text = Info.Id;
                    if (ViewState["TabelaDados2"] != null)
                    {
                        DataTable dt = (DataTable)ViewState["TabelaDados2"];
                        foreach (DataRow row in dt.Rows)
                        {
                            string idTpo = row["ID"].ToString();

                            EduEquipamentoDAL.IncluirCateg(txtID.Text, idTpo);
                        }
                    }

                    ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                    "swalPadrao('Sucesso!', 'Inclusão efetuada com sucesso', 'success')", true);
                    lblTitulo.Text = "Gerenciar Equipamentos";
                    break;
                case "Atualizar":
                    new EduEquipamentoDAL().Alterar(Info);
                    ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                    "swalPadrao('Sucesso!', 'Alteração efetuada com sucesso', 'success')", true);
                    break;
            }
            LimparCampos();
            CarregarGrid();
            divListar.Visible = true;
            divEditar.Visible = false;
            divMapa.Visible = false;
            divBotoes.Visible = false;
            btnAlertRadio.Visible = true;
            lblTitulo.Text = "Gerenciar Equipamentos";
            ScriptManager.RegisterStartupScript(this, GetType(), "esconderLoading", "esconderLoading();", true);
        }

        // ---------------------------------------------------------------------
        // Ativar / Desativar direto pela grid (mesmo fluxo do BancoAlimentos)
        // ---------------------------------------------------------------------

        // Chamado pelo clique no ícone da coluna de ação (hfAcao1 = "excluir").
        // Decide, pelo IND_ATIVO atual, se pergunta por desativação ou reativação.
        private void AlternarAtivo()
        {
            txtID.Text = hfIdRegistro1.Value;

            if (string.IsNullOrWhiteSpace(txtID.Text))
            {
                CarregarGrid();
                ScriptManager.RegisterStartupScript(this, GetType(), "esconderLoading", "esconderLoading();", true);
                return;
            }

            EduEquipamentoInfo InfoCurrent = new EduEquipamentoDAL().Selecionar(txtID.Text);
            if (InfoCurrent == null)
            {
                CarregarGrid();
                ScriptManager.RegisterStartupScript(this, GetType(), "esconderLoading", "esconderLoading();", true);
                return;
            }

            string statusAtivo = (InfoCurrent.IndAtivo ?? string.Empty).Trim().ToUpper();
            if (statusAtivo == "S" || statusAtivo == "1")
            {
                // Item ESTÁ ATIVO: pergunta se quer DESATIVAR.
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
                ScriptManager.RegisterStartupScript(this, GetType(), "swal_desativar", scriptSwal, true);
            }
            else
            {
                // Item ESTÁ INATIVO: pergunta se quer REATIVAR.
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
                ScriptManager.RegisterStartupScript(this, GetType(), "swal_reativar", scriptSwal, true);
            }

            ScriptManager.RegisterStartupScript(this, GetType(), "esconderLoading", "esconderLoading();", true);
        }

        protected void btnDesativar_Click(object sender, EventArgs e)
        {
            if (txtConfirmacao.Value == "Sim")
                Desativar();
            else if (txtConfirmacao.Value == "Nao")
                NaoAlterou();
        }

        protected void btnReativar_Click(object sender, EventArgs e)
        {
            if (txtConfirmacao.Value == "Sim")
                Reativar();
            else if (txtConfirmacao.Value == "Nao")
                NaoAlterou();
        }

        // Grava IND_ATIVO = "0" (Não) usando o proprio Alterar do DAL, para nao
        // perder os demais campos do registro.
        private void Desativar()
        {
            EduEquipamentoInfo Info = new EduEquipamentoDAL().Selecionar(txtID.Text);
            if (!RegistroEncontrado(Info)) return;

            Info.IndAtivo = "0";
            new EduEquipamentoDAL().Alterar(Info);

            ClientScript.RegisterClientScriptBlock(GetType(), "alert",
            "swalPadrao('Sucesso!', 'Equipamento desativado com sucesso!', 'success')", true);
            VoltarParaListagem();
        }

        // Grava IND_ATIVO = "1" (Sim) usando o proprio Alterar do DAL.
        private void Reativar()
        {
            EduEquipamentoInfo Info = new EduEquipamentoDAL().Selecionar(txtID.Text);
            if (!RegistroEncontrado(Info)) return;

            Info.IndAtivo = "1";
            new EduEquipamentoDAL().Alterar(Info);

            ClientScript.RegisterClientScriptBlock(GetType(), "alert",
            "swalPadrao('Sucesso!', 'Equipamento ativado com sucesso!', 'success')", true);
            VoltarParaListagem();
        }

        private bool RegistroEncontrado(EduEquipamentoInfo Info)
        {
            if (Info != null) return true;

            ClientScript.RegisterClientScriptBlock(GetType(), "alert",
            "swalPadrao('Atenção!', 'Registro não encontrado. Ele pode ter sido excluído por outro usuário.', 'warning')", true);
            VoltarParaListagem();
            return false;
        }

        private void NaoAlterou()
        {
            ClientScript.RegisterClientScriptBlock(GetType(), "alert",
            "Swal.fire('Cancelado', 'Seu item está seguro :)', 'info');", true);
            VoltarParaListagem();
        }

        // Reposiciona a tela na listagem e recarrega a grid com o status atualizado.
        private void VoltarParaListagem()
        {
            lblTitulo.Text = "Gerenciar Equipamentos";
            divListar.Visible = true;
            divEditar.Visible = false;
            divMapa.Visible = false;
            divBotoes.Visible = false;
            LimparCampos();
            CarregarGrid();
            ScriptManager.RegisterStartupScript(this, GetType(), "esconderLoading", "esconderLoading();", true);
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
                        // Latitude e Longitude: usa as coordenadas informadas
                        // nos campos (digitadas ou recebidas do clique no mapa)
                        latitude = txtDscLatitude.Text.Trim();
                        longitude = txtDscLongitude.Text.Trim();

                        // Geocodificação reversa: exibe o endereço próximo e o Cep Digital;
                        // quando há referência oficial, também preenche os campos de endereço.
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
                            // Sem endereço oficial próximo, mantém o ponto por coordenadas e CEP Digital.
                            txtCodLog.Text = string.Empty;
                            txtNomLog.Text = string.Empty;
                            txtNumLog.Text = string.Empty;
                            ddlBairro.Items.Clear();
                            string cepDigital = CepDigital.CodificarCompleto(latitude, longitude);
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
                string.IsNullOrWhiteSpace(txtDscLatitude.Text) ||
                string.IsNullOrWhiteSpace(txtDscLongitude.Text))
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

        #region Eventos de Campos - Logradouro e Combos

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

        protected void txtDscEndereco_TextChanged(object sender, EventArgs e)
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
            descerpag(1500);
            ScriptManager.RegisterStartupScript(this, GetType(), "esconderLoading", "esconderLoading();", true);
        }

        protected void ddlTpoEquipamento_SelectedIndexChanged(object sender, EventArgs e)
        {
            string tipoEquipamento = ddlTpoEquipamento.SelectedItem.Text;
            OcultarDivs();

            switch (tipoEquipamento)
            {
                case "CPFP":
                    divEnsEja.Visible = false;
                    divEnsino.Visible = false;
                    break;

                case "DIRETORIA":
                    divEnsino.Visible = false;
                    break;

                case "SECRETARIA":
                    divEnsino.Visible = false;
                    break;

                case "PROJETO ESPECIAL":
                    divEnsino.Visible = false;
                    break;

                case "PARTICULAR":
                    divEnsPart_Estadual_EJA.Visible = true;
                    btnIncluir.Visible = true;
                    Msg1.Visible = true;
                    btnTabelaDados2.Enabled = true;
                    CarregarTipo();
                    break;

                case "SUPERIOR":
                    divEnsSuperior.Visible = true;
                    divEnsino.Visible = false;
                    break;

                case "ESTADUAL":
                    divEnsEstadual.Visible = true;
                    divEnsPart_Estadual_EJA.Visible = true;
                    btnIncluir.Visible = true;
                    Msg1.Visible = true;
                    btnTabelaDados2.Enabled = true;
                    CarregarTipo();
                    break;

                case "EMEI":
                    divEnsEja_Emei_Creches.Visible = true;
                    break;

                case "CRECHE":
                    divEnsCreches.Visible = true;
                    divEnsEja_Emei_Creches.Visible = true;
                    break;

                case "EMEIEF":
                    divEnsEmeief.Visible = true;
                    divEnsEja.Visible = false;
                    break;

                case "CESA":
                    divEnsino.Visible = false;
                    divFuncionamento.Visible = false;
                    divEnsEduCesa.Visible = true;
                    break;

                case "EJA - MUNICIPAL":
                    divEnsEja_Emei_Creches.Visible = true;
                    divEnsPart_Estadual_EJA.Visible = true;
                    btnIncluir.Visible = true;
                    Msg1.Visible = true;
                    btnTabelaDados2.Enabled = true;
                    divEnsEja.Visible = true;
                    break;
            }
            ScriptManager.RegisterStartupScript(this, GetType(), "esconderLoading", "esconderLoading();", true);
        }

        protected void Msg1_Click(object sender, ImageClickEventArgs e)
        {
            string Mensagem = "Ao incluir ou excluir um tipo de equipamento, não é preciso salvar no final da página.";
            ClientScript.RegisterClientScriptBlock(GetType(), "alert",
            "swalPadrao('Informação!', '" + Mensagem + "', 'info')", true);
        }

        protected void btnIncluir_Click(object sender, EventArgs e)
        {
            if (ddlTipo.SelectedItem.Value != "" && ValidaTipo())
            {

                if (txtTipo.Text == "adicionar")
                {
                    DataTable dt;
                    if (ViewState["TabelaDados2"] == null)
                    {
                        dt = new DataTable();
                        dt.Columns.Add("ID", typeof(string));
                        dt.Columns.Add("DSC_TIPO", typeof(string));
                    }
                    else
                    {
                        dt = (DataTable)ViewState["TabelaDados2"];
                    }

                    DataRow NewRow = dt.NewRow();
                    NewRow["ID"] = ddlTipo.SelectedItem.Value;
                    NewRow["ID"] = ddlTipo.SelectedItem.Value;
                    NewRow["DSC_TIPO"] = ddlTipo.SelectedItem.Text;
                    dt.Rows.Add(NewRow);

                    // Atualizar o ViewState com o novo DataTable
                    ViewState["TabelaDados2"] = dt;
                    BindGrid();
                    descerpag(200);
                    ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                    "swalPadrao('Sucesso!', 'Incluído com sucesso', 'success')", true);
                }
                else
                {
                    try
                    {
                        new EduEquipamentoDAL().IncluirCateg(txtID.Text, ddlTipo.SelectedItem.Value);
                        CarregarTipo();
                        ddlTipo.SelectedIndex = ddlTipo.Items.IndexOf(ddlTipo.Items.FindByValue(""));
                        ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                            "swalPadrao('Sucesso!', 'Incluídos com sucesso', 'success')", true);
                    }
                    catch (Exception ex)
                    {
                        ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                        "swalPadrao('Erro!', 'Erro:" + ex.Message + "', 'error')", true);
                        return;
                    }
                }

            }

        }

        #endregion

        #region Métodos de Carregamento de Dados

        private void CarregarGrid()
        {
            DataTable dt = new EduEquipamentoDAL().Listar();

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

        // Status (Ativo/Inativo) da coluna "Ativo?" da grid
        protected void rptTabelaDados1_ItemDataBound(object sender, RepeaterItemEventArgs e)
        {
            if (e.Item.ItemType != ListItemType.Item && e.Item.ItemType != ListItemType.AlternatingItem)
                return;

            Image imgStatus = (Image)e.Item.FindControl("imgStatus");
            if (imgStatus == null) return;

            if (EstaAtivo(e.Item.DataItem))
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

        // Icone da coluna de acao da grid: Desativar (registro ativo) / Reativar (registro inativo).
        // Mantem o data-action="excluir" do BancoAlimentos, que e o valor reconhecido pelo JS
        // global do SIGA para preencher hfAcao1/hfIdRegistro1 e acionar btnTabelaDados1.
        protected string IconeAcaoAtivo(object dataItem)
        {
            return EstaAtivo(dataItem)
                ? "<img src='../../Includes/Icones/ico_Desativar.png' class='action-icon' data-action='excluir' title='Desativar' style='cursor: pointer;' />"
                : "<img src='../../Includes/Icones/ico_Aprovado.png' class='action-icon' data-action='excluir' title='Reativar' style='cursor: pointer;' />";
        }

        private static bool EstaAtivo(object dataItem)
        {
            string status = LerIndAtivo(dataItem);
            return status == "S" || status == "1";
        }

        // Le o IND_ATIVO do item da grid sem lancar excecao caso a consulta de
        // listagem nao traga essa coluna (DataBinder.Eval lancaria HttpException).
        private static string LerIndAtivo(object dataItem)
        {
            try
            {
                DataRowView drv = dataItem as DataRowView;
                if (drv != null)
                {
                    if (!drv.Row.Table.Columns.Contains("IND_ATIVO")) return string.Empty;
                    return Convert.ToString(drv["IND_ATIVO"]).Trim().ToUpper();
                }

                DataRow dr = dataItem as DataRow;
                if (dr != null)
                {
                    if (!dr.Table.Columns.Contains("IND_ATIVO")) return string.Empty;
                    return Convert.ToString(dr["IND_ATIVO"]).Trim().ToUpper();
                }

                return Convert.ToString(DataBinder.Eval(dataItem, "IND_ATIVO")).Trim().ToUpper();
            }
            catch
            {
                return string.Empty;
            }
        }

        private void CarregarBairros(string codLog)
        {
            DataTable dt1 = new ConsultaBairrosDAL().ComboBairrosRua(codLog);
            ddlBairro.DataSource = dt1;
            ddlBairro.DataBind();
            ddlBairro.Items.Insert(0, new ListItem("Selecione", ""));
        }

        private void CarregarCombos()
        {
            DataTable dt1 = new EduEquipamentoDAL().ListarTipos();
            if (dt1.Rows.Count > 0)
            {
                ddlTpoEquipamento.DataSource = dt1;
                ddlTpoEquipamento.DataBind();
                ddlTpoEquipamento.Items.Insert(0, new ListItem("Selecione", ""));
            }
            else
            {
                ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                        "swalPadrao('Atenção!', 'Nenhum tipo de equipamento encontrado.', 'warning')", true);
            }


            DataTable dt2 = new EduEquipamentoDAL().ListarEnsinos();
            if (dt1.Rows.Count > 0)
            {
                ddlTpoEnsino.DataSource = dt2;
                ddlTpoEnsino.DataBind();
                ddlTpoEnsino.Items.Insert(0, new ListItem("Selecione", ""));
            }
            else
            {
                ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                        "swalPadrao('Atenção!', 'Nenhuma modalidade encontrada.', 'warning')", true);
            }


            DataTable dt4 = new EduEquipamentoDAL().ListarCategorias();
            if (dt4.Rows.Count > 0)
            {
                ddlTipo.DataSource = dt4;
                ddlTipo.DataBind();
                ddlTipo.Items.Insert(0, new ListItem("Selecione", ""));
            }
            else
            {
                ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                        "swalPadrao('Atenção!', 'Nenhuma modalidade encontrada.', 'warning')", true);
            }

        }

        private void CarregarTipo()
        {

            if (txtID.Text != string.Empty)
            {
                DataTable dt1 = new EduEquipamentoDAL().ListarCateg(txtID.Text);
                if (dt1.Rows.Count > 0)
                {
                    rptTabelaDados2.DataSource = dt1;
                    rptTabelaDados2.DataBind();
                    rptTabelaDados2.Visible = true;
                    ViewState["TabelaDados2"] = dt1;
                }
                else
                {
                    rptTabelaDados2.DataSource = null;
                    rptTabelaDados2.DataBind();
                    rptTabelaDados2.Visible = false;
                }
            }
            else
            {
                DataTable dt = new DataTable();
                dt.Columns.Add("ID", typeof(string));
                dt.Columns.Add("DSC_TIPO", typeof(string));
                // Armazene o DataTable na ViewState
                ViewState["TabelaDados2"] = dt;
                BindGrid();
            }

        }

        private void BindGrid()
        {
            if (ViewState["TabelaDados2"] != null)
            {
                DataTable dt = (DataTable)ViewState["TabelaDados2"];
                rptTabelaDados2.DataSource = dt;
                rptTabelaDados2.DataBind();
                ViewState["TabelaDados2"] = dt;
            }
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
                if (hdfSelecao.Value == "LogNum")
                {
                    if (!validador.ValidaTXT(this, txtNomLog))
                    {
                        mensagensErro.Add("O nome do logradouro deve ser informado.");
                        camposErro.Add("txtNomLog");
                    }

                    if (!validador.ValidaTXT(this, txtNumLog))
                    {
                        mensagensErro.Add("O número do logradouro deve ser informado.");
                        camposErro.Add("txtNumLog");
                    }

                    if (!validador.ValidaTXT(this, txtCodLog))
                    {
                        mensagensErro.Add("O nome do logradouro deve ser informado.");
                        camposErro.Add("txtCodLog");
                    }
                }
                else
                {
                    ValidarCoordenadas(validador, mensagensErro, camposErro);
                    if (mensagensErro.Count == 0 && string.IsNullOrWhiteSpace(CepDigital.CodificarCompleto(txtDscLatitude.Text, txtDscLongitude.Text)))
                    {
                        mensagensErro.Add("A latitude/longitude está incompleta ou fora da área atendida. Confira o ponto ou o Cep Digital.");
                        camposErro.Add("txtDscLatitude");
                        camposErro.Add("txtDscLongitude");
                    }
                }
            }
            else
            {
                if (txtTipo.Text == "Atualizar")
                {
                    if (!validador.ValidaTXT(this, txtID))
                    {
                        mensagensErro.Add("A identificação do registro (ID) deve ser informada.");
                        camposErro.Add("txtID");
                    }
                }

                if (!validador.ValidaTXT(this, txtNomEquipamento))
                {
                    mensagensErro.Add("O nome do equipamento deve ser informado.");
                    camposErro.Add("txtNomEquipamento");
                }

                bool usaCoordenadas = UsaCoordenadas();

                if (!validador.ValidaTXT(this, txtTelefone))
                {
                    mensagensErro.Add("O telefone deve ser informado.");
                    camposErro.Add("txtTelefone");
                }

                if (!validador.ValidaTXT(this, txtEmail))
                {
                    mensagensErro.Add("O e-mail deve ser informado.");
                    camposErro.Add("txtEmail");
                }

                if (!validador.ValidaDDL(this, ddlTpoEquipamento))
                {
                    mensagensErro.Add("O tipo de equipamento deve ser informado.");
                    camposErro.Add("ddlTpoEquipamento");
                }

                if (!validador.ValidaDDL(this, ddlAtivo))
                {
                    mensagensErro.Add("Selecione se o ponto está ativo.");
                    camposErro.Add("ddlAtivo");
                }

                if (!usaCoordenadas)
                {
                    if (!validador.ValidaDDL(this, ddlBairro))
                    {
                        mensagensErro.Add("O bairro deve ser informado.");
                        camposErro.Add("ddlBairro");
                    }

                    if (!validador.ValidaTXT(this, txtNomLog))
                    {
                        mensagensErro.Add("O nome do logradouro deve ser informado.");
                        camposErro.Add("txtNomLog");
                    }

                    if (!validador.ValidaTXT(this, txtNumLog))
                    {
                        mensagensErro.Add("O número do logradouro deve ser informado.");
                        camposErro.Add("txtNumLog");
                    }

                    if (!validador.ValidaTXT(this, txtCodLog))
                    {
                        mensagensErro.Add("O nome do logradouro deve ser selecionado da lista.");
                        camposErro.Add("txtCodLog");
                    }
                }
                else if (SemEnderecoOficial() && string.IsNullOrWhiteSpace(CepDigital.CodificarCompleto(txtDscLatitude.Text, txtDscLongitude.Text)))
                {
                    mensagensErro.Add("A latitude/longitude está incompleta ou fora da área atendida. Confira o ponto ou o Cep Digital.");
                    camposErro.Add("txtDscLatitude");
                    camposErro.Add("txtDscLongitude");
                }

                string tipoEquipamento = ddlTpoEquipamento.SelectedItem.Text;

                if (tipoEquipamento != "CESA" &&
                    tipoEquipamento != "CPFP" &&
                    tipoEquipamento != "DIRETORIA" &&
                    tipoEquipamento != "SECRETARIA" &&
                    tipoEquipamento != "PROJETO ESPECIAL" &&
                    tipoEquipamento != "SUPERIOR")
                {
                    if (!validador.ValidaDDL(this, ddlTpoEnsino))
                    {
                        mensagensErro.Add("O tipo de ensino deve ser informado.");
                        camposErro.Add("ddlTpoEnsino");
                    }
                }

                if (!validador.ValidaDDL(this, ddlAtivo))
                {
                    mensagensErro.Add("Informe se o equipamento está ativo.");
                    camposErro.Add("ddlAtivo");
                }

                // Funcionamento geral
                if (tipoEquipamento != "CESA")
                {
                    if (!validador.ValidaTXT(this, txtFuncionamentoInicio) ||
                        !validador.ValidaTXT(this, txtFuncionamentoFim))
                    {
                        mensagensErro.Add("O funcionamento deve ser informado corretamente.");
                        camposErro.Add("txtFuncionamentoInicio");
                        camposErro.Add("txtFuncionamentoFim");
                    }
                }

                switch (tipoEquipamento)
                {
                    case "SUPERIOR":

                        if (!validador.ValidaTXT(this, txtCodIE))
                        {
                            mensagensErro.Add("O código IE deve ser informado.");
                            camposErro.Add("txtCodIE");
                        }

                        if (!validador.ValidaTXT(this, txtNomSigla))
                        {
                            mensagensErro.Add("A sigla deve ser informada.");
                            camposErro.Add("txtNomSigla");
                        }

                        if (!validador.ValidaTXT(this, txtCategoria))
                        {
                            mensagensErro.Add("A categoria deve ser informada.");
                            camposErro.Add("txtCategoria");
                        }

                        if (!validador.ValidaTXT(this, txtEmec))
                        {
                            mensagensErro.Add("O código e-MEC deve ser informado.");
                            camposErro.Add("txtEmec");
                        }

                        if (!validador.ValidaTXT(this, txtCompl))
                        {
                            mensagensErro.Add("O complemento deve ser informado.");
                            camposErro.Add("txtCompl");
                        }

                        break;

                    case "ESTADUAL":

                        if (!validador.ValidaTXT(this, txtCodCIE))
                        {
                            mensagensErro.Add("O código CIE deve ser informado.");
                            camposErro.Add("txtCodCIE");
                        }

                        break;

                    case "EJA":

                        if (!validador.ValidaTXT(this, txtCapacidadeTotal))
                        {
                            mensagensErro.Add("A capacidade total deve ser informada.");
                            camposErro.Add("txtCapacidadeTotal");
                        }

                        if (!validador.ValidaTXT(this, txtNumeroClasses))
                        {
                            mensagensErro.Add("O número de classes deve ser informado.");
                            camposErro.Add("txtNumeroClasses");
                        }

                        if (!validador.ValidaTXT(this, txtCapacidClasse))
                        {
                            mensagensErro.Add("A capacidade por classe deve ser informada.");
                            camposErro.Add("txtCapacidClasse");
                        }

                        break;

                    case "EMEI":

                        if (!validador.ValidaTXT(this, txtCapacidadeTotal))
                        {
                            mensagensErro.Add("A capacidade total deve ser informada.");
                            camposErro.Add("txtCapacidadeTotal");
                        }

                        break;

                    case "CRECHE":

                        if (!validador.ValidaTXT(this, txtVagasDisp))
                        {
                            mensagensErro.Add("O total de vagas disponíveis deve ser informado.");
                            camposErro.Add("txtVagasDisp");
                        }

                        if (!validador.ValidaTXT(this, txtListaEspera))
                        {
                            mensagensErro.Add("A lista de espera deve ser informada.");
                            camposErro.Add("txtListaEspera");
                        }

                        if (!validador.ValidaTXT(this, txtCapacidadeTotal))
                        {
                            mensagensErro.Add("A capacidade total deve ser informada.");
                            camposErro.Add("txtCapacidadeTotal");
                        }

                        break;

                    case "EMEIEF":

                        if (!validador.ValidaTXT(this, txtPreCapacTotal))
                        {
                            mensagensErro.Add("A capacidade total da pré-escola deve ser informada.");
                            camposErro.Add("txtPreCapacTotal");
                        }

                        if (!validador.ValidaTXT(this, txtPreVagasDisp))
                        {
                            mensagensErro.Add("As vagas disponíveis na pré-escola devem ser informadas.");
                            camposErro.Add("txtPreVagasDisp");
                        }

                        if (!validador.ValidaTXT(this, txtFundCapacTotal))
                        {
                            mensagensErro.Add("A capacidade total do fundamental deve ser informada.");
                            camposErro.Add("txtFundCapacTotal");
                        }

                        if (!validador.ValidaTXT(this, txtFundVagasDisp))
                        {
                            mensagensErro.Add("As vagas disponíveis no fundamental devem ser informadas.");
                            camposErro.Add("txtFundVagasDisp");
                        }

                        break;

                    case "CESA":

                        if (!ValidaHorario(validador, txtSegundaInicio, txtSegundaFim))
                        {
                            mensagensErro.Add("Informar corretamente o atendimento na Segunda-feira.");
                            camposErro.Add("txtSegundaInicio");
                            camposErro.Add("txtSegundaFim");
                        }

                        if (!ValidaHorario(validador, txtTercaInicio, txtTercaFim))
                        {
                            mensagensErro.Add("Informar corretamente o atendimento na Terça-feira.");
                            camposErro.Add("txtTercaInicio");
                            camposErro.Add("txtTercaFim");
                        }

                        if (!ValidaHorario(validador, txtQuartaInicio, txtQuartaFim))
                        {
                            mensagensErro.Add("Informar corretamente o atendimento na Quarta-feira.");
                            camposErro.Add("txtQuartaInicio");
                            camposErro.Add("txtQuartaFim");
                        }

                        if (!ValidaHorario(validador, txtQuintaInicio, txtQuintaFim))
                        {
                            mensagensErro.Add("Informar corretamente o atendimento na Quinta-feira.");
                            camposErro.Add("txtQuintaInicio");
                            camposErro.Add("txtQuintaFim");
                        }

                        if (!ValidaHorario(validador, txtSextaInicio, txtSextaFim))
                        {
                            mensagensErro.Add("Informar corretamente o atendimento na Sexta-feira.");
                            camposErro.Add("txtSextaInicio");
                            camposErro.Add("txtSextaFim");
                        }

                        if (!ValidaHorario(validador, txtSabadoInicio, txtSabadoFim))
                        {
                            mensagensErro.Add("Informar corretamente o atendimento no Sábado.");
                            camposErro.Add("txtSabadoInicio");
                            camposErro.Add("txtSabadoFim");
                        }

                        if (!ValidaHorario(validador, txtDomingoInicio, txtDomingoFim))
                        {
                            mensagensErro.Add("Informar corretamente o atendimento no Domingo.");
                            camposErro.Add("txtDomingoInicio");
                            camposErro.Add("txtDomingoFim");
                        }

                        break;
                }

                if (!usaCoordenadas)
                {
                    string[] logradouroItems = GetCompletionLogradouro(
                        txtNomLog.Text,
                        10,
                        "contextKey"
                    );

                    if (!logradouroItems.Any(item =>
                        item.Contains(txtNomLog.Text.ToUpper())))
                    {
                        mensagensErro.Add("O nome do logradouro não existe.");
                        camposErro.Add("txtNomLog");
                    }

                }

                ValidarCoordenadas(validador, mensagensErro, camposErro);
            }

            if (mensagensErro.Count > 0)
            {
                validador.DisparaMensagemErro(this, mensagensErro, camposErro);
                return false;
            }

            return true;
        }

        private bool ValidaHorario(
                Validacao validador,
                TextBox txtInicio,
                TextBox txtFim)
        {
            return validador.ValidaTXT(this, txtInicio) &&
                   validador.ValidaTXT(this, txtFim);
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

        private bool ValidaTipo()
        {
            // Recupera o DataTable da ViewState, Session, ou fonte original
            DataTable dt = (DataTable)ViewState["TabelaDados2"]; // ou onde você estiver armazenando os dados

            if (dt == null)
            {
                return true;
            }

            foreach (DataRow row in dt.Rows)
            {
                string textoTipo = row["DSC_TIPO"].ToString().Trim();

                if (ddlTipo.SelectedItem.Text.Trim() == textoTipo)
                {
                    ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                        "swalPadrao('Alerta!', 'Não é Possível Adicionar um tipo já existente', 'warning')", true);
                    return false;
                }
            }
            return true;
        }

        #endregion

        #region Métodos de Mapa e Coordenadas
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
                codigo = CepDigital.CodificarCompleto(txtDscLatitude.Text, txtDscLongitude.Text);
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
            descerpag(1800);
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
                if (CoordenadaValida(txtDscLatitude.Text, true) && CoordenadaValida(txtDscLongitude.Text, false))
                {
                    latitude = txtDscLatitude.Text.Trim();
                    longitude = txtDscLongitude.Text.Trim();
                }
            }
            else
            {
                divMapa.Visible = false;
                divBotoes.Visible = false;
                btnAlertRadio.Visible = true;
                btnAcaoMapa.Visible = true;
                hdfSelecao.Value = "";
                lblEnderecoAproximado.Visible = false;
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
                    txtDscLatitude.Text = latitude;
                    txtDscLongitude.Text = longitude;
                    sucesso = true;
                }
                else
                {
                    ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                    "swalPadrao('Atenção!', 'Nenhum registro encontrado.', 'warning')", true);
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
            txtNomEquipamento.Text = string.Empty;
            ddlTpoEquipamento.SelectedIndex = -1;
            txtTelefone.Text = string.Empty;
            txtEmail.Text = string.Empty;
            ddlTpoEnsino.SelectedIndex = -1;
            ddlTipo.SelectedIndex = -1;
            txtCodIE.Text = string.Empty;
            txtNomSigla.Text = string.Empty;
            txtCategoria.Text = string.Empty;
            txtEmec.Text = string.Empty;
            txtCompl.Text = string.Empty;
            txtCodCIE.Text = string.Empty;
            ddlAtivo.SelectedIndex = -1;
            txtFuncionamentoInicio.Text = string.Empty;
            txtFuncionamentoFim.Text = string.Empty;
            txtSegundaInicio.Text = string.Empty;
            txtSegundaFim.Text = string.Empty;
            txtTercaInicio.Text = string.Empty;
            txtTercaFim.Text = string.Empty;
            txtQuartaInicio.Text = string.Empty;
            txtQuartaFim.Text = string.Empty;
            txtQuintaInicio.Text = string.Empty;
            txtQuintaFim.Text = string.Empty;
            txtSextaInicio.Text = string.Empty;
            txtSextaFim.Text = string.Empty;
            txtSabadoInicio.Text = string.Empty;
            txtSabadoFim.Text = string.Empty;
            txtDomingoInicio.Text = string.Empty;
            txtDomingoFim.Text = string.Empty;
            txtCapacidadeTotal.Text = string.Empty;
            txtPreCapacTotal.Text = string.Empty;
            txtPreVagasDisp.Text = string.Empty;
            txtFundCapacTotal.Text = string.Empty;
            txtFundVagasDisp.Text = string.Empty;
            txtVagasDisp.Text = string.Empty;
            txtListaEspera.Text = string.Empty;
            txtNumeroClasses.Text = string.Empty;
            txtCapacidClasse.Text = string.Empty;
            txtNomLog.Text = string.Empty;
            txtCodLog.Text = string.Empty;
            txtNumLog.Text = string.Empty;
            ddlBairro.SelectedIndex = -1;
            txtDscLatitude.Text = "-23,";
            txtDscLongitude.Text = "-46,";
            latitude = txtDscLatitude.Text;
            longitude = txtDscLongitude.Text;
            hdfSelecao.Value = string.Empty;
            hdfCliqueMapa.Value = string.Empty;

            LiberarCampos();
            ddlBairro.Items.Clear();

            if (txtTipo.Text == "adicionar")
            {
                DataTable dt = (DataTable)ViewState["TabelaDados2"];
                if (dt != null)
                {
                    dt.Clear(); // Método mais eficiente para limpar todas as linhas de uma DataTable
                }
                ViewState["TabelaDados2"] = dt;
                BindGrid();
            }
            else
            {
                // Limpar a grid
                rptTabelaDados2.DataSource = null;
                rptTabelaDados2.DataBind();
            }
            OcultarDivs();
        }

        private void LimparPesquisa()
        {
            rptTabelaDados1.DataSource = null;
            rptTabelaDados1.DataBind();
        }

        public void OcultarDivs()
        {
            divFuncionamento.Visible = true;
            divEnsino.Visible = true;
            divEnsPart_Estadual_EJA.Visible = false;
            divEnsSuperior.Visible = false;
            divEnsEstadual.Visible = false;
            divEnsEja_Emei_Creches.Visible = false;
            divEnsEja.Visible = false;
            divEnsEmeief.Visible = false;
            divEnsEduCesa.Visible = false;
            divEnsCreches.Visible = false;
        }

        private void BloquearCampos()
        {
            txtNomEquipamento.Enabled = false;
            ddlTpoEquipamento.Enabled = false;
            txtTelefone.Enabled = false;
            txtEmail.Enabled = false;
            ddlTpoEnsino.Enabled = false;
            ddlTipo.Enabled = false;
            btnIncluir.Enabled = false;
            txtCodIE.Enabled = false;
            txtNomSigla.Enabled = false;
            txtCategoria.Enabled = false;
            txtEmec.Enabled = false;
            txtCompl.Enabled = false;
            txtCodCIE.Enabled = false;
            ddlAtivo.Enabled = false;
            txtFuncionamentoInicio.Enabled = false;
            txtFuncionamentoFim.Enabled = false;
            txtSegundaInicio.Enabled = false;
            txtSegundaFim.Enabled = false;
            txtTercaInicio.Enabled = false;
            txtTercaFim.Enabled = false;
            txtQuartaInicio.Enabled = false;
            txtQuartaFim.Enabled = false;
            txtQuintaInicio.Enabled = false;
            txtQuintaFim.Enabled = false;
            txtSextaInicio.Enabled = false;
            txtSextaFim.Enabled = false;
            txtSabadoInicio.Enabled = false;
            txtSabadoFim.Enabled = false;
            txtDomingoInicio.Enabled = false;
            txtDomingoFim.Enabled = false;
            txtCapacidadeTotal.Enabled = false;
            txtPreCapacTotal.Enabled = false;
            txtPreVagasDisp.Enabled = false;
            txtFundCapacTotal.Enabled = false;
            txtFundVagasDisp.Enabled = false;
            txtVagasDisp.Enabled = false;
            txtListaEspera.Enabled = false;
            txtNumeroClasses.Enabled = false;
            txtCapacidClasse.Enabled = false;
            txtNomLog.Enabled = false;
            txtCodLog.Enabled = false;
            txtNumLog.Enabled = false;
            ddlBairro.Enabled = false;
            txtDscLatitude.Enabled = false;
            txtDscLongitude.Enabled = false;
        }

        private void LiberarCampos()
        {
            txtNomEquipamento.Enabled = true;
            ddlTpoEquipamento.Enabled = true;
            txtTelefone.Enabled = true;
            txtEmail.Enabled = true;
            ddlTpoEnsino.Enabled = true;
            ddlTipo.Enabled = true;
            btnIncluir.Enabled = true;
            txtCodIE.Enabled = true;
            txtNomSigla.Enabled = true;
            txtCategoria.Enabled = true;
            txtEmec.Enabled = true;
            txtCompl.Enabled = true;
            txtCodCIE.Enabled = true;
            ddlAtivo.Enabled = true;
            txtFuncionamentoInicio.Enabled = true;
            txtFuncionamentoFim.Enabled = true;
            txtSegundaInicio.Enabled = true;
            txtSegundaFim.Enabled = true;
            txtTercaInicio.Enabled = true;
            txtTercaFim.Enabled = true;
            txtQuartaInicio.Enabled = true;
            txtQuartaFim.Enabled = true;
            txtQuintaInicio.Enabled = true;
            txtQuintaFim.Enabled = true;
            txtSextaInicio.Enabled = true;
            txtSextaFim.Enabled = true;
            txtSabadoInicio.Enabled = true;
            txtSabadoFim.Enabled = true;
            txtDomingoInicio.Enabled = true;
            txtDomingoFim.Enabled = true;
            txtCapacidadeTotal.Enabled = true;
            txtPreCapacTotal.Enabled = true;
            txtPreVagasDisp.Enabled = true;
            txtFundCapacTotal.Enabled = true;
            txtFundVagasDisp.Enabled = true;
            txtVagasDisp.Enabled = true;
            txtListaEspera.Enabled = true;
            txtNumeroClasses.Enabled = true;
            txtCapacidClasse.Enabled = true;
            txtNomLog.Enabled = true;
            txtCodLog.Enabled = true;
            txtNumLog.Enabled = true;
            ddlBairro.Enabled = true;
            txtDscLatitude.Enabled = true;
            txtDscLongitude.Enabled = true;
        }

        public void descerpag(int n)
        {
            ScriptManager.RegisterStartupScript(this, GetType(), "scrollDown", $"window.scrollBy(0,{n});", true);
        }

        //Função para formatar o horário para mostrar no DateTime 
        public string[] FormatarHorario(string horario, TextBox textBoxInicio = null, TextBox textBoxFim = null)
        {
            if (!string.IsNullOrEmpty(horario))
            {
                // Registros antigos podem ter sido gravados com dois períodos
                // ("8h às 12h;13h às 17h"): exibe apenas o primeiro.
                if (horario.Contains(';'))
                {
                    horario = horario.Substring(0, horario.IndexOf(';'));
                }

                string[] horarioDividido = horario.Replace('s', ' ').Trim().Split('à');

                //Verifica se existe minutos no horario informado, se não tiver, completa com 00
                for (int i = 0; i < horarioDividido.Length; i++)
                {
                    horarioDividido[i] = horarioDividido[i].Trim().Replace('h', ':');
                    if (horarioDividido[i].Length <= horarioDividido[i].IndexOf(':') + 1)
                    {
                        horarioDividido[i] = horarioDividido[i] + "00";
                    }
                }

                if (textBoxInicio != null && textBoxFim != null)
                {
                    textBoxInicio.Text = horarioDividido[0];
                    textBoxFim.Text = horarioDividido[1];

                    return new string[0];
                }
                else
                {
                    return horarioDividido;
                }
            }
            return new string[0];
        }

        public string SalvarHorario(string horarioInicio, string horarioFim)
        {
            if (!string.IsNullOrEmpty(horarioInicio) && !string.IsNullOrEmpty(horarioFim))
            {
                string[] horarioFormatadoInicio = horarioInicio.Split(':');
                if (horarioFormatadoInicio[1] == "00")
                {
                    horarioInicio = horarioFormatadoInicio[0] + "h";
                }

                string[] horarioFormatadoFim = horarioFim.Split(':');
                if (horarioFormatadoFim[1] == "00")
                {
                    horarioFim = horarioFormatadoFim[0] + "h";
                }

                return horarioInicio.Replace(':', 'h') + " às " + horarioFim.Replace(':', 'h');
            }

            return "";
        }


        #endregion
    }
}
