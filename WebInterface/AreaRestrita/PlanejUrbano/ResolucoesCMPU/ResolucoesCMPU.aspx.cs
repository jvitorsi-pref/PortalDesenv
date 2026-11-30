using PortalSiga.OracleDAL.AreaRestrita.PlanejUrbano;
using PortalSiga.OracleDAL.AreaRestrita;
using PortalSiga.OracleDAL.AreaRestrita.Consultas;
using PortalSiga.WebControls;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.IO;
using System.Linq;
using System.Web.UI;
using System.Web.UI.WebControls;
using PortalSiga.Model.AreaRestrita.PlanejUrbano;

namespace WebInterface.AreaRestrita.PlanejUrbano.ResolucoesCMPU
{
    public partial class ResolucoesCMPU : PageBase
    {
        protected string latitude;
        protected string longitude;
        
        private static string BaseUrlImagens
        {
            get
            {
                const string urlProducao = "https://siga.santoandre.sp.gov.br/CMPU/";
                const string urlTeste = "http://localhost:8080/CMPU/";
                try
                {
                    string connStr = ConfigurationManager.AppSettings["OraConnectString"];
                    if (string.IsNullOrEmpty(connStr))
                    {
                        var connSetting = ConfigurationManager.ConnectionStrings["OraConnectString"];
                        connStr = connSetting != null ? connSetting.ConnectionString : null;
                    }
                    bool ambienteTeste = !string.IsNullOrEmpty(connStr) && connStr.Contains("GEOORAT");
                    return ambienteTeste ? urlTeste : urlProducao;
                }
                catch
                {
                    return urlProducao;
                }
            }
        }
        private const string SavePathImagens = "D://SITES//PORTAL//CMPU//";

        protected void Page_Load(object sender, EventArgs e)
        {
            PermissaoNecessaria = "PlanejamentoResolucaoCMPU";
            BotaoVoltar.Click += BotaoVoltar_Click;
            btnTabelaDados1.Attributes["data-clientid"] = btnTabelaDados1.ClientID;

            if (!IsPostBack)
            {
                CarregarGrid();
                divListar.Visible = true;
                divEditar.Visible = false;
                divMapa.Visible = false;
                lblTitulo.Text = "Gerenciar Resoluções CMPU";
                ScriptManager.RegisterStartupScript(this, GetType(), "esconderLoading", "esconderLoading();", true);

                var dataSource = Enumerable.Range(1, 5);
                rptImagensAntes.DataSource = dataSource;
                rptImagensAntes.DataBind();
                rptImagensDurante.DataSource = dataSource;
                rptImagensDurante.DataBind();
                rptImagensDepois.DataSource = dataSource;
                rptImagensDepois.DataBind();
                rptImagensComp.DataSource = dataSource;
                rptImagensComp.DataBind();
            }
            if (!string.IsNullOrEmpty(ddlStatus.SelectedValue))
            {
                ScriptManager.RegisterStartupScript(this, GetType(), "atualizarBolinhaStatusPageLoad",
                        "atualizarBolinhaStatus('" + ddlStatus.SelectedValue + "');", true);
            }

            AjustarBotoesDoFormulario();
        }

        protected void BotaoVoltar_Click(object sender, EventArgs e)
        {
            if (divListar.Visible)
            {
                Response.Redirect("~/AreaRestrita/MenuPlanejamentoUrbano.aspx");
            }
            else if (divEditar.Visible)
            {
                if (divMapa.Visible)
                {
                    divEditar.Visible = true;
                    lblTitulo.Text = (txtTipo.Text == "Adicionar") ? "Adicionar Resoluções CMPU" : "Atualizar Resoluções CMPU";
                    divMapa.Visible = false;

                    txtID.Enabled = true;
                    txtDtaCMPU.Enabled = true;
                    txtNumResolucao.Enabled = true;
                    txtDtaPublicacao.Enabled = true;
                    txtDscAreaPleiteante.Enabled = true;
                    txtDscNomEquipamento.Enabled = true;
                    txtDscEquipamento.Enabled = true;
                    txtDscEndereco.Enabled = true;
                    txtCodLog.Enabled = true;
                    txtNumLogradouro.Enabled = true;
                    ddlBairro.Enabled = true;

                    AlternarEstadoControlesNosRepeaters(botoesUploadVisiveis: true, uploadsHabilitados: true, displayDoLabel: "block", imageButtonsVisiveis: true);

                    ddlStatus.Enabled = true;
                    txtNumAno.Enabled = true;
                    txtDscBienio.Enabled = true;
                    txtVlrDeliberacaoTotal.Enabled = true;
                    txtVlrAcaoEspecifica.Enabled = true;
                    txtDscBaseLegal.Enabled = true;
                    txtDscBaseLegalUrl.Enabled = true;
                    txtLatitude.Enabled = true;
                    txtLongitude.Enabled = true;

                    ScriptManager.RegisterStartupScript(this, GetType(), "esconderLoading", "esconderLoading();", true);
                }
                else
                {
                    divListar.Visible = true;
                    divEditar.Visible = false;
                    lblTitulo.Text = "Gerenciar Resoluções CMPU";
                    CarregarGrid();
                    LimparCampos();
                    ScriptManager.RegisterStartupScript(this, GetType(), "esconderLoading", "esconderLoading();", true);
                }
            }

            AjustarBotoesDoFormulario();
        }

        private void CarregarGrid()
        {
            DataTable dt = new ResolucoesCMPU_DAL().Listar();

            if (dt.Rows.Count > 0)
            {
                rptTabelaDados1.DataSource = dt;
                rptTabelaDados1.DataBind();
            }
            else
            {
                ScriptManager.RegisterStartupScript(this, GetType(), "alert_empty",
                "swalPadrao('Atenção!', 'Nenhum registro encontrado.', 'warning')", true);
            }
        }

        protected void btnTabelaDados1_Click(object sender, EventArgs e)
        {
            LimparCampos();
            string acao = hfAcao1.Value;
            txtID.Text = hfIdRegistro1.Value;

            // [SIGA-CMPU-EXCLUSAO-DIRETA-20261015] EXCLUSAO DIRETA PELA LISTA (igual ao Viva Leite): o icone de excluir
            // NAO abre o formulario e NAO apaga sozinho: pede a confirmacao (swalExclusao) e, confirmada, aciona o
            // btnExcluir (oculto, na listagem) -> btnExcluir_Click -> Deletar(). Cancelada -> NaoDeletou().
            if (acao == "excluir")
            {
                divListar.Visible = true;
                divEditar.Visible = false;
                divMapa.Visible = false;

                // A confirmacao NAO depende mais de swalExclusao() (funcao externa, fora deste formulario): usa o SweetAlert2
                // (Swal) direto; sem Swal cai no confirm() nativo; qualquer erro de script equivale a "Nao" (nada e excluido).
                string scriptSwal = @"
                    (function () {
                        var responder = function (confirmado) {
                            document.getElementById('" + txtConfirmacao.ClientID + @"').value = confirmado ? 'Sim' : 'Nao';
                            document.getElementById('" + btnExcluir.ClientID + @"').click();
                        };
                        try {
                            if (typeof Swal !== 'undefined' && Swal.fire) {
                                Swal.fire({
                                    title: 'Excluir esta resolução?',
                                    text: 'A resolução, seus pontos, ordens de pagamento e arquivos serão excluídos. Esta ação não pode ser desfeita.',
                                    icon: 'warning',
                                    showCancelButton: true,
                                    confirmButtonText: 'Sim, excluir',
                                    cancelButtonText: 'Cancelar',
                                    confirmButtonColor: '#d33',
                                    reverseButtons: true
                                }).then(function (result) { responder(!!result.isConfirmed); });
                            } else {
                                responder(window.confirm('Excluir esta resolução? Esta ação não pode ser desfeita.'));
                            }
                        } catch (erro) {
                            if (window.console) console.error('Confirmação de exclusão falhou:', erro);
                            responder(false);
                        }
                    })();";
                ScriptManager.RegisterStartupScript(this, GetType(), "swal_excluir_direta", scriptSwal, true);
                ScriptManager.RegisterStartupScript(this, GetType(), "esconderLoading", "esconderLoading();", true);
                return;
            }

            divListar.Visible = false;
            divEditar.Visible = true;
            divMapa.Visible = false;
            
            ResolucoesCMPU_Info Info = new ResolucoesCMPU_DAL().Selecionar(txtID.Text);
            
            if (Info != null)
            {
                txtDtaCMPU.Text = Info.DtaCMPU;
                txtNumResolucao.Text = Info.NumResolucao;
                txtDtaPublicacao.Text = Info.DtaPublicacao;
                txtDscAreaPleiteante.Text = Info.DscAreaPleiteante;
                txtDscNomEquipamento.Text = Info.DscNomEquipamento;
                txtDscEquipamento.Text = Info.DscEquipamento;
                hdnProgresso.Value = Info.Progresso;
                txtNumAno.Text = Info.NumAno;
                txtDscBienio.Text = Info.DscBienio;
                txtVlrDeliberacaoTotal.Text = Info.VlrDeliberacaoTotal;
                txtVlrAcaoEspecifica.Text = Info.VlrAcaoEspecifica;
                txtDscBaseLegal.Text = Info.DscBaseLegal;
                txtDscBaseLegalUrl.Text = Info.DscBaseLegalUrl;
                if (!string.IsNullOrEmpty(Info.DscStatus))
                {
                    ddlStatus.Items.FindByValue(Info.DscStatus).Selected = true;
                    ScriptManager.RegisterStartupScript(this, GetType(), "atualizarBolinhaStatusEdit",
                        "atualizarBolinhaStatus('" + Info.DscStatus + "');", true);
                }
            }

            txtLatitude.Text = "-23,";
            txtLongitude.Text = "-46,";
            CarregarImagens();
            CarregarArquivosUnicos();
            CarregarOrdensPagamento();
            CarregarPontos();

            if (acao == "editar")
            {
                lblTitulo.Text = "Atualizar Resoluções CMPU";
                txtTipo.Text = "Atualizar";

                btnEnviarResolucaoPdf.Enabled = true;
                fileUploadResolucao.Enabled = true;
                lblMsgArquivoUnico1.Visible = false;
                btnEnviarApresentacao.Enabled = true;
                fileUploadApresentacao.Enabled = true;
                lblMsgArquivoUnico2.Visible = false;
                btnAdicionarOP.Enabled = true;
                txtNovoNumOP.Enabled = true;
                fileUploadOP.Enabled = true;
                lblMsgOP.Visible = false;
            }

            ScriptManager.RegisterStartupScript(this, GetType(), "esconderLoading", "esconderLoading();", true);
            AjustarBotoesDoFormulario();
        }

        // [SIGA-CMPU-EXCLUSAO-DIRETA-20261015] resposta da confirmacao feita na listagem (swalExclusao)
        protected void btnExcluir_Click(object sender, EventArgs e)
        {
            string hdhConfirmacao = txtConfirmacao.Value;
            if (hdhConfirmacao == "Sim")
            {
                Deletar();
            }
            else if (hdhConfirmacao == "Nao")
            {
                NaoDeletou();
            }
        }

        private void NaoDeletou()
        {
            ScriptManager.RegisterStartupScript(this, GetType(), "alert_cancelado",
                "swalPadrao('Cancelado', 'Seu item está seguro :)', 'info');", true);
            lblTitulo.Text = "Gerenciar Resoluções CMPU";
            divListar.Visible = true;
            divEditar.Visible = false;
            divMapa.Visible = false;
            CarregarGrid();
            LimparCampos();
            ScriptManager.RegisterStartupScript(this, GetType(), "esconderLoading", "esconderLoading();", true);
            AjustarBotoesDoFormulario();
        }

        protected void lnkExcluirResolucao_Click(object sender, EventArgs e)
        {
            LinkButton btn = (LinkButton)sender;
            txtID.Text = btn.CommandArgument;
            Deletar();
        }

        protected void btnAdicionar_Click(object sender, EventArgs e)
        {
            txtTipo.Text = "Adicionar";
            divListar.Visible = false;
            divEditar.Visible = true;
            txtLatitude.Text = "-23,";
            txtLongitude.Text = "-46,";
            lblTitulo.Text = "Adicionar Resoluções CMPU";
            LimparCampos();
            AlternarEstadoControlesNosRepeaters(false, false);

            btnEnviarResolucaoPdf.Enabled = false;
            fileUploadResolucao.Enabled = false;
            lblMsgArquivoUnico1.Visible = true;
            btnEnviarApresentacao.Enabled = false;
            fileUploadApresentacao.Enabled = false;
            lblMsgArquivoUnico2.Visible = true;
            btnAdicionarOP.Enabled = false;
            txtNovoNumOP.Enabled = false;
            fileUploadOP.Enabled = false;
            lblMsgOP.Visible = true;
            rptOrdensPagamento.DataSource = null;
            rptOrdensPagamento.DataBind();
            rptPontos.DataSource = null;
            rptPontos.DataBind();

            AjustarBotoesDoFormulario();
        }

        // Monta os dados da RESOLUCAO a partir da tela (usado por "Atualizar Resolucao" e por "Adicionar/Salvar Ponto").
        private ResolucoesCMPU_Info MontarInfoResolucao()
        {
            ResolucoesCMPU_Info Info = new ResolucoesCMPU_Info();

            Info.Id = txtID.Text;
            Info.DtaCMPU = txtDtaCMPU.Text;
            Info.NumResolucao = txtNumResolucao.Text;
            Info.DtaPublicacao = txtDtaPublicacao.Text;
            Info.DscAreaPleiteante = txtDscAreaPleiteante.Text;
            Info.DscNomEquipamento = txtDscNomEquipamento.Text;
            Info.DscEquipamento = txtDscEquipamento.Text;
            Info.Progresso = string.IsNullOrEmpty(hdnProgresso.Value) ? "0" : hdnProgresso.Value;
            // Endereco/coordenada digitados pertencem ao PONTO (gravado por SalvarPonto), nao a linha da resolucao.
            // Os campos legados de endereco da resolucao nao sao mais enviados (vazio = SP_UPDATE preserva o valor atual via NVL).
            Info.DscEndereco = string.Empty;
            Info.CodLog = string.Empty;
            Info.NumLogradouro = string.Empty;
            Info.NomBairro = string.Empty;
            Info.DscLatitude = string.Empty;
            Info.DscLongitude = string.Empty;
            Info.TipoGeometria = DetectarTpoGeometriaPonto();
            Info.NumAno = txtNumAno.Text;
            Info.DscBienio = txtDscBienio.Text;
            Info.VlrDeliberacaoTotal = txtVlrDeliberacaoTotal.Text;
            Info.VlrAcaoEspecifica = txtVlrAcaoEspecifica.Text;
            Info.DscStatus = ddlStatus.SelectedValue;
            Info.DscBaseLegal = txtDscBaseLegal.Text;
            Info.DscBaseLegalUrl = txtDscBaseLegalUrl.Text;
            return Info;
        }

        protected void btnAcao_Click(object sender, EventArgs e)
        {
            ResolucoesCMPU_Info Info = MontarInfoResolucao();

            switch (txtTipo.Text)
            {
                case "Adicionar":
                    if (Valida())
                    {
                        int novoId = new ResolucoesCMPU_DAL().Inserir(Info);

                        int resultadoPonto = SalvarPonto(novoId, true);
                        TratarResultadoPonto(resultadoPonto, false);

                        txtID.Text = novoId.ToString();
                        txtTipo.Text = "Atualizar";
                        lblTitulo.Text = "Atualizar Resoluções CMPU";
                        AlternarEstadoControlesNosRepeaters(botoesUploadVisiveis: true, uploadsHabilitados: true, displayDoLabel: "block", imageButtonsVisiveis: false);
                        btnEnviarResolucaoPdf.Enabled = true;
                        fileUploadResolucao.Enabled = true;
                        lblMsgArquivoUnico1.Visible = false;
                        btnEnviarApresentacao.Enabled = true;
                        fileUploadApresentacao.Enabled = true;
                        lblMsgArquivoUnico2.Visible = false;
                        btnAdicionarOP.Enabled = true;
                        txtNovoNumOP.Enabled = true;
                        fileUploadOP.Enabled = true;
                        lblMsgOP.Visible = false;

                        string mensagem = "Inclusão efetuada com sucesso! Pode continuar adicionando pontos, fotos e anexos.";
                        if (resultadoPonto == PONTO_GRAVADO)
                            mensagem += " O ponto também foi gravado.";
                        else if (resultadoPonto == PONTO_GRAVADO_GEOMETRIA_MANTIDA)
                            mensagem += " O ponto foi gravado mantendo a posição anterior no mapa.";
                        else if (resultadoPonto == PONTO_GRAVADO_SEM_GEOMETRIA)
                            mensagem += " O ponto foi gravado, mas o endereço não foi localizado no mapa.";
                        else if (resultadoPonto == PONTO_INVALIDO || resultadoPonto == PONTO_ERRO)
                            mensagem += " ATENÇÃO: o endereço digitado NÃO foi gravado como ponto - confira os campos e use o botão Adicionar Ponto."
                                + (resultadoPonto == PONTO_ERRO ? " Detalhe: " + MensagemSegura(erroUltimoPonto) : string.Empty);
                        ScriptManager.RegisterStartupScript(this, GetType(), "alert_sucesso_add",
                        "swalPadrao('Sucesso!', '" + mensagem + "', 'success')", true);
                    }
                    break;
                case "Atualizar":
                    if (Valida())
                    {
                        new ResolucoesCMPU_DAL().Alterar(Info);

                        // Uma unica mensagem (dois swal na mesma resposta: o ultimo esconde o primeiro).
                        string tituloAlt = "Sucesso!";
                        string mensagemAlt = "Alteração efetuada com sucesso!";
                        string iconeAlt = "success";

                        if (DetectarTpoGeometriaPonto() != string.Empty)
                        {
                            int idResolucao = Convert.ToInt32(txtID.Text);
                            bool semPontos = new ResolucoesCMPU_DAL().ListarPontos(idResolucao).Rows.Count == 0;

                            if (semPontos)
                            {
                                // Sem nenhum ponto: o endereco/Cep Digital preenchido vira o ponto PRINCIPAL.
                                int resultadoPonto = SalvarPonto(idResolucao, true);
                                TratarResultadoPonto(resultadoPonto, false);

                                if (resultadoPonto == PONTO_GRAVADO)
                                    mensagemAlt += " O ponto principal também foi gravado.";
                                else if (resultadoPonto == PONTO_GRAVADO_GEOMETRIA_MANTIDA)
                                    mensagemAlt += " O ponto foi gravado mantendo a posição anterior no mapa.";
                                else if (resultadoPonto == PONTO_GRAVADO_SEM_GEOMETRIA)
                                {
                                    iconeAlt = "warning";
                                    mensagemAlt += " O ponto foi gravado, mas o endereço não foi localizado no mapa.";
                                }
                                else if (resultadoPonto == PONTO_INVALIDO)
                                {
                                    tituloAlt = "Atenção!";
                                    iconeAlt = "warning";
                                    mensagemAlt = "Os dados da resolução foram salvos, mas o ponto NÃO foi gravado: confira o endereço ou as coordenadas (Cep Digital) preenchidos.";
                                }
                                else if (resultadoPonto == PONTO_ERRO)
                                {
                                    tituloAlt = "Atenção!";
                                    iconeAlt = "error";
                                    mensagemAlt = "Os dados da resolução foram salvos, mas o ponto NÃO foi gravado. Detalhe: " + MensagemSegura(erroUltimoPonto);
                                }
                            }
                            else
                            {
                                tituloAlt = "Atenção!";
                                iconeAlt = "warning";
                                mensagemAlt = "Os dados da resolução foram salvos, mas o endereço preenchido abaixo ainda não foi gravado como ponto. Clique em Adicionar Ponto para gravá-lo (ou limpe os campos para descartar).";
                            }
                        }

                        ScriptManager.RegisterStartupScript(this, GetType(), "alert_sucesso_alt",
                        "swalPadrao('" + tituloAlt + "', '" + mensagemAlt + "', '" + iconeAlt + "')", true);
                    }
                    break;
            }

            divMapa.Visible = false;
            ReabrirCamposDoFormulario();
            CarregarPontos();
            AjustarBotoesDoFormulario();

            ScriptManager.RegisterStartupScript(this, GetType(), "esconderLoading", "esconderLoading();", true);
        }

        protected void btnAdicionarPonto_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtID.Text))
            {
                ScriptManager.RegisterStartupScript(this, GetType(), "alertPontoSemId",
                "swalPadrao('Atenção!', 'Salve os dados principais da resolução antes de adicionar pontos.', 'warning')", true);
                return;
            }

            // "Adicionar/Salvar Ponto" tambem grava os dados da resolucao (so numa resolucao ja existente). Valida tudo ANTES de
            // gravar qualquer coisa: se a resolucao ou o ponto estiverem invalidos, nada e salvo.
            resolucaoSalvaJunto = false;
            string tipoPonto = DetectarTpoGeometriaPonto();
            if (tipoPonto != string.Empty && txtTipo.Text == "Atualizar")
            {
                if (!Valida() || !ValidaPonto(tipoPonto))
                {
                    ScriptManager.RegisterStartupScript(this, GetType(), "esconderLoading", "esconderLoading();", true);
                    AjustarBotoesDoFormulario();
                    return;
                }
                new ResolucoesCMPU_DAL().Alterar(MontarInfoResolucao());
                resolucaoSalvaJunto = true;
            }

            int resultado = SalvarPonto(Convert.ToInt32(txtID.Text), false);
            TratarResultadoPonto(resultado, true);

            divMapa.Visible = false;
            ReabrirCamposDoFormulario();
            CarregarPontos();
            AjustarBotoesDoFormulario();

            ScriptManager.RegisterStartupScript(this, GetType(), "esconderLoading", "esconderLoading();", true);
        }

        protected void lnkEditarPonto_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtID.Text)) return;

            LinkButton btn = (LinkButton)sender;
            int idPonto;
            if (!int.TryParse(btn.CommandArgument.ToString(), out idPonto)) return;

            DataTable dt = new ResolucoesCMPU_DAL().ListarPontos(Convert.ToInt32(txtID.Text));
            DataRow[] localizados = dt.Select("ID = " + idPonto.ToString());
            if (localizados.Length == 0)
            {
                ScriptManager.RegisterStartupScript(this, GetType(), "alertPontoSumiu",
                "swalPadrao('Atenção!', 'Este ponto não existe mais (pode ter sido excluído em outra aba).', 'warning')", true);
                CarregarPontos();
                return;
            }

            DataRow dr = localizados[0];
            string codLog = dr["COD_LOGRADOURO"].ToString();
            string nomBairro = dr["NOM_BAIRRO"].ToString();

            hdnIdPontoEditando.Value = idPonto.ToString();
            hdfSelecao.Value = string.Empty;
            hdfEnderecoAproximado.Value = dr["DSC_REFERENCIA_APROXIMADA"].ToString();

            txtDscEndereco.Text = dr["DSC_LOGRADOURO"].ToString();
            txtCodLog.Text = codLog;
            txtNumLogradouro.Text = dr["NUM_LOGRADOURO"].ToString();

            ddlBairro.Items.Clear();
            if (!string.IsNullOrEmpty(codLog))
            {
                CarregarBairros(codLog);
                ListItem itemBairro = ddlBairro.Items.FindByText(nomBairro);
                if (itemBairro != null) itemBairro.Selected = true;
            }

            string lat = dr["DSC_LATITUDE"].ToString();
            string lon = dr["DSC_LONGITUDE"].ToString();
            txtLatitude.Text = string.IsNullOrEmpty(lat) ? "-23," : lat;
            txtLongitude.Text = string.IsNullOrEmpty(lon) ? "-46," : lon;

            if (string.IsNullOrEmpty(dr["DSC_LOGRADOURO"].ToString()))
            {
                string cepGravado = dt.Columns.Contains("DSC_CEP_DIGITAL") ? dr["DSC_CEP_DIGITAL"].ToString().Trim() : string.Empty;
                MostrarCepDigitalNoCampo(string.IsNullOrEmpty(cepGravado) ? CepDigital.CodificarCurto(lat, lon) : cepGravado);
            }

            divMapa.Visible = false;

            ReabrirCamposDoFormulario();
            AjustarBotoesDoFormulario();

            ScriptManager.RegisterStartupScript(this, GetType(), "alertEditandoPonto",
            "swalPadrao('Edição', 'Você está editando o ponto selecionado. Ajuste o endereço e clique em Salvar Ponto - ou em Cancelar Edição do Ponto para desistir.', 'info')", true);
            descerpag(1200);
            ScriptManager.RegisterStartupScript(this, GetType(), "esconderLoading", "esconderLoading();", true);
        }

        protected void btnCancelarEdicaoPonto_Click(object sender, EventArgs e)
        {
            hdnIdPontoEditando.Value = string.Empty;
            LimparCamposEndereco();
            divMapa.Visible = false;
            ReabrirCamposDoFormulario();
            CarregarPontos();
            AjustarBotoesDoFormulario();

            ScriptManager.RegisterStartupScript(this, GetType(), "esconderLoading", "esconderLoading();", true);
        }

        protected void btnOkMapa_Click(object sender, EventArgs e)
        {
            latitude = txtLatitude.Text;
            longitude = txtLongitude.Text;

            ScriptManager.RegisterStartupScript(this, GetType(), @"mostrarMapa", "document.getElementById('" + btnAcao.ClientID + @"').click();", true);
        }

        protected void btnCliqueMapa_Click(object sender, EventArgs e)
        {
            if (Valida())
            {
                ScriptManager.RegisterStartupScript(this, GetType(), @"AbrirModal", "openModal();", true);
            }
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

        protected void txtDscEndereco_TextChanged(object sender, EventArgs e)
        {
            txtCodLog.Text = string.Empty;
            txtNumLogradouro.Text = string.Empty;
            txtLatitude.Text = "-23,";
            txtLongitude.Text = "-46,";
            ddlBairro.Items.Clear();

            if (txtDscEndereco.Text.Contains(" - "))
            {
                string nome_log = txtDscEndereco.Text;
                int posicaoCaractere = nome_log.LastIndexOf("- ");
                string conteudoAntes = nome_log.Substring(0, posicaoCaractere).Trim();
                nome_log = nome_log.Substring(posicaoCaractere + 1);
                txtCodLog.Text = nome_log.Trim();
                txtDscEndereco.Text = conteudoAntes;

                string[] logradouroItems = GetCompletionLogradouro(txtDscEndereco.Text, 10, "contextKey");
                if (!logradouroItems.Any(item => item.Contains(txtDscEndereco.Text.ToUpper())))
                {
                    ScriptManager.RegisterStartupScript(this, GetType(), "alert_endereco_inexistente",
                    "swalPadrao('Atenção!', 'O nome de logradouro não existe.', 'warning');", true);
                    txtDscEndereco.Text = string.Empty;
                    txtCodLog.Text = string.Empty;
                }
            }
            else
            {
                ScriptManager.RegisterStartupScript(this, GetType(), "alert_endereco_inexistente2",
                    "swalPadrao('Atenção!', 'O nome de logradouro não existe.', 'warning');", true);
                txtDscEndereco.Text = string.Empty;
                txtCodLog.Text = string.Empty;
            }
            if (txtCodLog.Text != "")
            {
                CarregarBairros(txtCodLog.Text);
            }
            descerpag(1200);
            ScriptManager.RegisterStartupScript(this, GetType(), "esconderLoading", "esconderLoading();", true);
        }

        private void CarregarBairros(string codLog)
        {
            DataTable dt1 = new ConsultaBairrosDAL().ComboBairrosRua(codLog);
            ddlBairro.DataSource = dt1;
            ddlBairro.DataBind();
            ddlBairro.Items.Insert(0, new ListItem("Selecione", ""));
        }

        protected void btnMapa_Click(object sender, EventArgs e)
        {
            if (divMapa.Visible && divEditar.Visible)
            {
                divEditar.Visible = true;
                divMapa.Visible = false;

                txtDtaCMPU.Enabled = true;
                txtNumResolucao.Enabled = true;
                txtDtaPublicacao.Enabled = true;
                txtDscAreaPleiteante.Enabled = true;
                txtDscNomEquipamento.Enabled = true;
                txtDscEquipamento.Enabled = true;
                txtDscEndereco.Enabled = true;
                txtCodLog.Enabled = true;
                txtNumLogradouro.Enabled = true;
                ddlBairro.Enabled = true;

                AlternarEstadoControlesNosRepeaters(botoesUploadVisiveis: true, uploadsHabilitados: true);

                ddlStatus.Enabled = true;
                txtNumAno.Enabled = true;
                txtDscBienio.Enabled = true;
                txtVlrDeliberacaoTotal.Enabled = true;
                txtVlrAcaoEspecifica.Enabled = true;
                txtDscBaseLegal.Enabled = true;
                txtDscBaseLegalUrl.Enabled = true;
                txtLatitude.Enabled = true;
                txtLongitude.Enabled = true;

                hdfSelecao.Value = "";
                hdfEnderecoAproximado.Value = "";
                lblEnderecoAproximado.Visible = false;
                ScriptManager.RegisterStartupScript(this, GetType(), "esconderLoading", "esconderLoading();", true);
            }
            else if (divEditar.Visible)
            {
                if (Valida() && hdfSelecao.Value != "undefined")
                {
                    if (hdfSelecao.Value == "LatLong")
                    {
                        if (txtLatitude.Text.Length < 6 && txtLongitude.Text.Length < 6)
                        {
                            ScriptManager.RegisterStartupScript(this, GetType(), "alertCoordInvalida",
                            "swalPadrao('Atenção!', 'Latitude e longitude inválidas. Preencha os campos corretamente.', 'warning')", true);
                            descerpag(1000);
                            ScriptManager.RegisterStartupScript(this, GetType(), "esconderLoading", "esconderLoading();", true);
                            return;
                        }
                    }
                    divEditar.Visible = true;
                    divMapa.Visible = true;

                    txtDtaCMPU.Enabled = false;
                    txtNumResolucao.Enabled = false;
                    txtDtaPublicacao.Enabled = false;
                    txtDscAreaPleiteante.Enabled = false;
                    txtDscNomEquipamento.Enabled = false;
                    txtDscEquipamento.Enabled = false;
                    txtDscEndereco.Enabled = false;
                    txtCodLog.Enabled = false;
                    txtNumLogradouro.Enabled = false;
                    ddlBairro.Enabled = false;

                    AlternarEstadoControlesNosRepeaters(botoesUploadVisiveis: false, uploadsHabilitados: false);

                    ddlStatus.Enabled = false;
                    txtNumAno.Enabled = false;
                    txtDscBienio.Enabled = false;
                    txtVlrDeliberacaoTotal.Enabled = false;
                    txtVlrAcaoEspecifica.Enabled = false;
                    txtDscBaseLegal.Enabled = false;
                    txtDscBaseLegalUrl.Enabled = false;
                    if (!string.IsNullOrEmpty(ddlStatus.SelectedValue))
                    {
                        ScriptManager.RegisterStartupScript(this, GetType(), "atualizarBolinhaStatusVerMapa",
                        "atualizarBolinhaStatus('" + ddlStatus.SelectedValue + "');", true);
                    }
                    txtLatitude.Enabled = false;
                    txtLongitude.Enabled = false;

                    descerpag(1400);
                    LatLong();

                    string enderecoAproximado = new ResolucoesCMPU_DAL().ObterEnderecoProximo(latitude, longitude);
                    hdfEnderecoAproximado.Value = enderecoAproximado ?? string.Empty;

                    string cepDigitalPreview = CepDigital.CodificarCurto(latitude, longitude);
                    string textoCep = string.IsNullOrEmpty(cepDigitalPreview) ? string.Empty : " · Cep Digital: " + CepDigital.Completar(cepDigitalPreview);
                    if (!string.IsNullOrEmpty(enderecoAproximado))
                    {
                        lblEnderecoAproximado.Text = "📍 Próximo à " + enderecoAproximado + textoCep;
                        lblEnderecoAproximado.Visible = true;
                    }
                    else if (hdfSelecao.Value == "LatLong" && !string.IsNullOrEmpty(cepDigitalPreview))
                    {
                        lblEnderecoAproximado.Text = "📍 Sem endereço oficial a até 200 m" + textoCep;
                        lblEnderecoAproximado.Visible = true;
                    }
                    else
                    {
                        lblEnderecoAproximado.Visible = false;
                    }
                    if (hdfSelecao.Value == "LatLong") MostrarCepDigitalNoCampo(cepDigitalPreview);

                    ScriptManager.RegisterStartupScript(this, GetType(), "esconderLoading", "esconderLoading();", true);
                }
                else
                {
                    ScriptManager.RegisterStartupScript(this, GetType(), "esconderLoading", "esconderLoading();", true);
                }
            }

            AjustarBotoesDoFormulario();
        }

        private void LimparCampos()
        {
            txtID.Text = string.Empty;
            txtDtaCMPU.Text = string.Empty;
            txtNumResolucao.Text = string.Empty;
            txtDtaPublicacao.Text = string.Empty;
            txtDscAreaPleiteante.Text = string.Empty;
            txtDscNomEquipamento.Text = string.Empty;
            txtDscEquipamento.Text = string.Empty;
            txtDscEndereco.Text = string.Empty;
            txtCodLog.Text = string.Empty;
            txtNumLogradouro.Text = string.Empty;
            hdnProgresso.Value = string.Empty;
            hdnIdPontoEditando.Value = string.Empty;
            ddlStatus.ClearSelection();
            txtNumAno.Text = string.Empty;
            txtDscBienio.Text = string.Empty;
            txtVlrDeliberacaoTotal.Text = string.Empty;
            txtVlrAcaoEspecifica.Text = string.Empty;
            txtDscBaseLegal.Text = string.Empty;
            txtDscBaseLegalUrl.Text = string.Empty;
            ScriptManager.RegisterStartupScript(this, GetType(), "atualizarBolinhaStatusClean", "atualizarBolinhaStatus('');", true);
            txtLatitude.Text = string.Empty;
            txtLongitude.Text = string.Empty;
            ddlBairro.Items.Clear();

            txtDtaCMPU.Enabled = true;
            txtNumResolucao.Enabled = true;
            txtDtaPublicacao.Enabled = true;
            txtDscAreaPleiteante.Enabled = true;
            txtDscNomEquipamento.Enabled = true;
            txtDscEquipamento.Enabled = true;
            txtDscEndereco.Enabled = true;
            txtCodLog.Enabled = true;
            txtNumLogradouro.Enabled = true;
            ddlBairro.Enabled = true;

            AlternarEstadoControlesNosRepeaters(botoesUploadVisiveis: true, uploadsHabilitados: true, displayDoLabel:"block", imageButtonsVisiveis:false);

            ddlStatus.Enabled = true;
            txtNumAno.Enabled = true;
            txtDscBienio.Enabled = true;
            txtVlrDeliberacaoTotal.Enabled = true;
            txtVlrAcaoEspecifica.Enabled = true;
            txtDscBaseLegal.Enabled = true;
            txtDscBaseLegalUrl.Enabled = true;
            txtLatitude.Enabled = true;
            txtLongitude.Enabled = true;
        }

        private bool Valida()
        {
            Validacao validador = new Validacao();
            if (txtTipo.Text == "Atualizar")
            {
                if (!validador.ValidaTXT(this, txtID, "ID deve ser Informado.")) return false;
            }
            if (!validador.ValidaTXT(this, txtDtaCMPU, "Data CMPU deve ser informada.")) return false;
            if (!validador.ValidaTXT(this, txtNumResolucao, "Número da Resolução deve ser informado.")) return false;
            if (!validador.ValidaTXT(this, txtDtaPublicacao, "Data de Publicação deve ser informada.")) return false;
            if (!validador.ValidaTXT(this, txtDscAreaPleiteante, "Área Pleiteante deve ser informada.")) return false;
            if (!validador.ValidaTXT(this, txtDscNomEquipamento, "Nome do Equipamento deve ser informado.")) return false;
            if (!validador.ValidaTXT(this, txtDscEquipamento, "Descrição do Equipamento deve ser informada.")) return false;

            return true;
        }

        private void Deletar()
        {
            try
            {
                int idResolucao = Convert.ToInt32(txtID.Text);
                var dal = new ResolucoesCMPU_DAL();
                
                var info = dal.Selecionar(txtID.Text);
                var ops = dal.ListarOP(idResolucao);
                
                List<string> arquivosParaApagar = new List<string>();
                
                if (info != null)
                {
                    if (!string.IsNullOrEmpty(info.DscArquivoResolucao)) arquivosParaApagar.Add(info.DscArquivoResolucao);
                    if (!string.IsNullOrEmpty(info.DscApresentacaoProjeto)) arquivosParaApagar.Add(info.DscApresentacaoProjeto);
                    
                    Action<string> addImgs = (strList) => {
                        if (!string.IsNullOrEmpty(strList)) {
                            foreach(var img in strList.Split(';')) {
                                if (!string.IsNullOrWhiteSpace(img)) arquivosParaApagar.Add(img.Trim().Replace("%20", " "));
                            }
                        }
                    };
                    addImgs(info.DscImgAntes);
                    addImgs(info.DscImgDurante);
                    addImgs(info.DscImgDepois);
                    addImgs(info.DscImgComp);
                }
                
                if (ops != null)
                {
                    foreach(DataRow row in ops.Rows)
                    {
                        string nomArq = row["NOM_ARQUIVO_PDF"].ToString();
                        if (!string.IsNullOrWhiteSpace(nomArq)) arquivosParaApagar.Add(nomArq);
                    }
                }

                dal.Deletar(txtID.Text);

                foreach(string arquivo in arquivosParaApagar)
                {
                    try
                    {
                        string path = Path.Combine(SavePathImagens, arquivo);
                        if (File.Exists(path)) File.Delete(path);
                    }
                    catch { } 
                }

                ScriptManager.RegisterStartupScript(this, GetType(), "alert_sucesso",
                    "swalPadrao('Sucesso!', 'A resolução e todos os seus dados foram excluídos com sucesso.', 'success');", true);
            }
            catch (Exception ex)
            {
                ScriptManager.RegisterStartupScript(this, GetType(), "alert_erro",
                    "swalPadrao('Erro!', 'A resolução NÃO foi excluída: " + MensagemSegura(ex.Message) + "', 'error');", true);
            }
            
            lblTitulo.Text = "Gerenciar Resoluções CMPU";
            divListar.Visible = true;
            divEditar.Visible = false;
            divMapa.Visible = false;
            txtDscEndereco.Enabled = true;
            CarregarGrid();

            LimparCampos();
            ScriptManager.RegisterStartupScript(this, GetType(), "esconderLoading", "esconderLoading();", true);

            AjustarBotoesDoFormulario();
        }

        public void descerpag(int n)
        {
            ScriptManager.RegisterStartupScript(this, GetType(), "scrollDown", $"window.scrollBy(0,{n});", true);
        }

        private void LatLong()
        {
            Formatacao formatacao = new Formatacao();
            
            string txtLatLong = hdfSelecao.Value;
            if (txtLatLong == "LogNum")
            {
                if (int.TryParse(txtCodLog.Text, out int codLog) && int.TryParse(txtNumLogradouro.Text, out int numLog))
                {
                    DataTable dt = new WebServiceDAL().RetornaLatLongEndereco(codLog, numLog);

                    if (dt.Rows.Count > 0)
                    {
                        latitude = dt.Rows[0]["Latitude"].ToString();
                        longitude = dt.Rows[0]["Longitude"].ToString();

                        txtLatitude.Text = latitude;
                        txtLongitude.Text = longitude;
                    }
                    else
                    {
                        ScriptManager.RegisterStartupScript(this, GetType(), "alert_no_address",
                        "swalPadrao('Atenção!', 'Nenhum registro encontrado.', 'warning')", true);
                    }
                }
                else
                {
                    ScriptManager.RegisterStartupScript(this, GetType(), "alert_no_address_2",
                    "swalPadrao('Atenção!', 'O endereço não foi encontrado.', 'warning')", true);
                }
            }
            else if (txtLatLong == "LatLong")
            {
                if (txtLatitude.Text != "" && txtLongitude.Text != "")
                {
                    latitude = formatacao.FormataCoordenadas(txtLatitude.Text);
                    longitude = formatacao.FormataCoordenadas(txtLongitude.Text);
                }
                else
                {
                    divEditar.Visible = true;
                    divMapa.Visible = false;

                    txtDtaCMPU.Enabled = true;
                    txtNumResolucao.Enabled = true;
                    txtDtaPublicacao.Enabled = true;
                    txtDscAreaPleiteante.Enabled = true;
                    txtDscNomEquipamento.Enabled = true;
                    txtDscEquipamento.Enabled = true;
                    txtDscEndereco.Enabled = true;
                    txtCodLog.Enabled = true;
                    txtNumLogradouro.Enabled = true;
                    ddlBairro.Enabled = true;

                    AlternarEstadoControlesNosRepeaters(botoesUploadVisiveis: true, uploadsHabilitados: true);

                    ddlStatus.Enabled = true;
                    txtNumAno.Enabled = true;
                    txtDscBienio.Enabled = true;
                    txtVlrDeliberacaoTotal.Enabled = true;
                    txtVlrAcaoEspecifica.Enabled = true;
                    txtDscBaseLegal.Enabled = true;
                    txtDscBaseLegalUrl.Enabled = true;
                    txtLatitude.Enabled = true;
                    txtLongitude.Enabled = true;

                    hdfSelecao.Value = "";

                    if (txtLatitude.Text == "")
                    {
                        ScriptManager.RegisterStartupScript(this, GetType(), "alert_lat_empty",
                        "swalPadrao('Atenção!', 'Latitude deve ser informada.', 'warning')", true);
                    }

                    if (txtLongitude.Text == "")
                    {
                        ScriptManager.RegisterStartupScript(this, GetType(), "alert_lon_empty",
                        "swalPadrao('Atenção!', 'Longitude deve ser informada.', 'warning')", true);
                    }
                }
            }
        }

        protected void rptImagens_ItemDataBound(object sender, RepeaterItemEventArgs e)
        {
            if (e.Item.ItemType == ListItemType.Item || e.Item.ItemType == ListItemType.AlternatingItem)
            {
                var fileUpload = (FileUpload)e.Item.FindControl("fileUpload");
                var btnIncluirVisivel = (Button)e.Item.FindControl("btnIncluirVisivel");
            }
        }

        private void CarregarImagens()
        {
            ResolucoesCMPU_Info Info = new ResolucoesCMPU_DAL().Selecionar(txtID.Text);
            if (Info == null)
            {
                ScriptManager.RegisterStartupScript(this, GetType(), "alert_load_img", "swalPadrao('Atenção!', 'Erro ao carregar os dados da resolução.', 'warning')", true);
                return;
            }

            hdnImgsAntes.Value = Info.DscImgAntes;
            hdnImgsDurante.Value = Info.DscImgDurante;
            hdnImgsDepois.Value = Info.DscImgDepois;
            hdnImgsComp.Value = Info.DscImgComp;

            ProcessarGrupoDeImagens(rptImagensAntes, hdnImgsAntes.Value);
            ProcessarGrupoDeImagens(rptImagensDurante, hdnImgsDurante.Value);
            ProcessarGrupoDeImagens(rptImagensDepois, hdnImgsDepois.Value);
            ProcessarGrupoDeImagens(rptImagensComp, hdnImgsComp.Value);
        }

        private void AlternarEstadoControlesNosRepeaters(bool? botoesUploadVisiveis = null, bool? uploadsHabilitados = null, string displayDoLabel = null,  bool? imageButtonsVisiveis = null)
        {
            var repeaters = new List<Repeater>
            {
                rptImagensAntes,
                rptImagensDurante,
                rptImagensDepois,
                rptImagensComp
            };

            foreach (var repeater in repeaters)
            {
                foreach (RepeaterItem item in repeater.Items)
                {
                    if (item.ItemType == ListItemType.Item || item.ItemType == ListItemType.AlternatingItem)
                    {
                        if (botoesUploadVisiveis.HasValue)
                        {
                            var btnVisivel = (Button)item.FindControl("btnIncluirVisivel");
                            if (btnVisivel != null) btnVisivel.Visible = botoesUploadVisiveis.Value;
                        }

                        if (uploadsHabilitados.HasValue)
                        {
                            var fileUpload = (FileUpload)item.FindControl("fileUpload");
                            if (fileUpload != null) fileUpload.Enabled = uploadsHabilitados.Value;
                        }

                        if (displayDoLabel != null) 
                        {
                            var label = (Label)item.FindControl("lblImagem");
                            if (label != null) label.Style["display"] = displayDoLabel;
                        }

                        if (imageButtonsVisiveis.HasValue)
                        {
                            var imgPreview = (ImageButton)item.FindControl("btnImgPreview");
                            var imgExcluir = (ImageButton)item.FindControl("btnExcluirImg");
                            if (imgPreview != null) imgPreview.Visible = imageButtonsVisiveis.Value;
                            if (imgExcluir != null) imgExcluir.Visible = imageButtonsVisiveis.Value;
                        }
                    }
                }
            }
        }

        private void ProcessarGrupoDeImagens(Repeater repeater, string imagensValue)
        {
            string[] imagens = !string.IsNullOrEmpty(imagensValue)
                ? imagensValue.Split(';').Select(img => img.Trim().Replace(" ", "%20")).ToArray()
                : new string[0];

            foreach (RepeaterItem item in repeater.Items)
            {
                if (item.ItemType == ListItemType.Item || item.ItemType == ListItemType.AlternatingItem)
                {
                    var btnImgPreview = (ImageButton)item.FindControl("btnImgPreview");
                    var btnExcluirImg = (ImageButton)item.FindControl("btnExcluirImg");
                    var lblImagem = (Label)item.FindControl("lblImagem");

                    int index = item.ItemIndex;

                    if (index < imagens.Length && !string.IsNullOrWhiteSpace(imagens[index]))
                    {
                        string urlImagem = BaseUrlImagens + imagens[index];
                        btnImgPreview.ImageUrl = urlImagem;
                        btnImgPreview.Visible = true;
                        btnExcluirImg.Visible = true;
                        lblImagem.Style["display"] = "none";
                    }
                    else
                    {
                        btnImgPreview.Visible = false;
                        btnExcluirImg.Visible = false;
                        lblImagem.Style["display"] = "block";
                    }
                }
            }
        }

        protected void btnIncluirImagem_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtDtaCMPU.Text))
            {
                ScriptManager.RegisterStartupScript(this, GetType(), "alert_dt_cmpu", "swalPadrao('Atenção!', 'A Data CMPU deve ser informada.', 'warning')", true);
                return;
            }

            Button btn = (Button)sender;
            RepeaterItem item = (RepeaterItem)btn.NamingContainer;
            Repeater parentRepeater = (Repeater)item.Parent;
            FileUpload fileUploadControl = (FileUpload)item.FindControl("fileUpload");

            if (!fileUploadControl.HasFile)
            {
                ScriptManager.RegisterStartupScript(this, GetType(), "alert_no_file", "swalPadrao('Atenção!', 'Nenhum arquivo foi selecionado!', 'warning')", true);
                return;
            }

            if (!Valida()) return;

            string tipoBtn = parentRepeater.ID.Replace("rptImagens", "");
            if (tipoBtn == "Comp") tipoBtn = "Complementares"; 

            try
            {
                DateTime dataConvertida = DateTime.Parse(txtDtaCMPU.Text);
                string nomeImg = $"{txtNumResolucao.Text}_{dataConvertida:yyyy}_{tipoBtn}_{DateTime.Now:dd_MM_yyyy_HH_mm_ss}{Path.GetExtension(fileUploadControl.FileName).ToLower()}";
                string savePath = "D://SITES//PORTAL//CMPU//" + nomeImg;

                fileUploadControl.SaveAs(savePath);

                var dal = new ResolucoesCMPU_DAL();
                int idResolucao = Convert.ToInt32(txtID.Text);

                if (hdnAtualizarImagem.Value == "sim")
                {
                    var btnImgPreview = (ImageButton)item.FindControl("btnImgPreview");
                    string imagemExistente = btnImgPreview.ImageUrl.Replace(BaseUrlImagens, "");
                    dal.substituirIMG(idResolucao, imagemExistente, nomeImg, tipoBtn);
                }
                else
                {
                    dal.InserirIMG(idResolucao, nomeImg, tipoBtn);
                }

                hdnAtualizarImagem.Value = "nao"; 
                ScriptManager.RegisterStartupScript(this, GetType(), "alert_img_ok", "swalPadrao('Sucesso!', 'Imagem salva.', 'success')", true);
            }
            catch (Exception ex)
            {
                ScriptManager.RegisterStartupScript(this, GetType(), "alert_img_err", $"swalPadrao('Erro!', 'Ocorreu um erro: {ex.Message.Replace("'", "\\'")}', 'error')", true);
            }
            finally
            {
                CarregarImagens(); 
                descerpag(1600);
            }
        }

        protected void btnExcluirImagem_Click(object sender, EventArgs e)
        {
            ImageButton btnExcluir = (ImageButton)sender;
            RepeaterItem item = (RepeaterItem)btnExcluir.NamingContainer;
            Repeater parentRepeater = (Repeater)item.Parent;

            var btnImgPreview = (ImageButton)item.FindControl("btnImgPreview");
            string imageUrl = btnImgPreview.ImageUrl;

            if (string.IsNullOrEmpty(imageUrl))
            {
                ScriptManager.RegisterStartupScript(this, GetType(), "alert_del_img", "swalPadrao('Atenção!', 'Não foi possível encontrar a imagem para excluir.', 'warning')", true);
                return;
            }

            int numeroDoItem = item.ItemIndex + 1; 

            string tipoBtn = parentRepeater.ID.Replace("rptImagens", "");
            string fileName = imageUrl.Replace(BaseUrlImagens, "");
            string fullPath = Path.Combine("D://SITES//PORTAL//CMPU//", fileName);

            try
            {
                if (File.Exists(fullPath))
                {
                    File.Delete(fullPath);
                    new ResolucoesCMPU_DAL().DeletarIMG(Convert.ToInt32(txtID.Text), numeroDoItem, tipoBtn);
                    ScriptManager.RegisterStartupScript(this, GetType(), "alert_del_img_ok", "swalPadrao('Sucesso!', 'Exclusão efetuada com sucesso.', 'success')", true);
                }
                else
                {
                    new ResolucoesCMPU_DAL().DeletarIMG(Convert.ToInt32(txtID.Text), numeroDoItem, tipoBtn);
                    ScriptManager.RegisterStartupScript(this, GetType(), "alert_del_img_warn", "swalPadrao('Atenção!', 'Arquivo da imagem não encontrado no servidor, mas o registro foi removido.', 'warning')", true);
                }
            }
            catch (Exception ex)
            {
                ScriptManager.RegisterStartupScript(this, GetType(), "alert_del_img_err", $"swalPadrao('Erro!', 'Ocorreu um erro ao excluir: {ex.Message.Replace("'", "\\'")}', 'error')", true);
            }
            finally
            {
                CarregarImagens();
                descerpag(1600);
            }
        }

        private void CarregarArquivosUnicos()
        {
            ResolucoesCMPU_Info Info = new ResolucoesCMPU_DAL().Selecionar(txtID.Text);
            if (Info == null) return;

            if (!string.IsNullOrEmpty(Info.DscArquivoResolucao))
            {
                lblArquivoResolucaoAtual.Visible = false;
                lnkArquivoResolucaoAtual.NavigateUrl = BaseUrlImagens + Info.DscArquivoResolucao;
                lnkArquivoResolucaoAtual.Visible = true;
                btnExcluirResolucaoPdf.Visible = true;
            }
            else
            {
                lblArquivoResolucaoAtual.Visible = true;
                lnkArquivoResolucaoAtual.Visible = false;
                btnExcluirResolucaoPdf.Visible = false;
            }

            if (!string.IsNullOrEmpty(Info.DscApresentacaoProjeto))
            {
                lblApresentacaoAtual.Visible = false;
                lnkApresentacaoAtual.NavigateUrl = BaseUrlImagens + Info.DscApresentacaoProjeto;
                lnkApresentacaoAtual.Visible = true;
                btnExcluirApresentacao.Visible = true;
            }
            else
            {
                lblApresentacaoAtual.Visible = true;
                lnkApresentacaoAtual.Visible = false;
                btnExcluirApresentacao.Visible = false;
            }
        }

        private void SalvarArquivoUnico(FileUpload fileUploadControl, string tpoArquivo, string prefixoNome)
        {
            if (string.IsNullOrEmpty(txtID.Text))
            {
                ScriptManager.RegisterStartupScript(this, GetType(), "alert_arq_unico", "swalPadrao('Atenção!', 'Salve os dados principais da resolução antes de anexar arquivos.', 'warning')", true);
                return;
            }
            if (!fileUploadControl.HasFile)
            {
                ScriptManager.RegisterStartupScript(this, GetType(), "alert_arq_unico_empty", "swalPadrao('Atenção!', 'Nenhum arquivo foi selecionado!', 'warning')", true);
                return;
            }

            try
            {
                string nomeArquivo = $"{prefixoNome}_{txtNumResolucao.Text}_{DateTime.Now:dd_MM_yyyy_HH_mm_ss}{Path.GetExtension(fileUploadControl.FileName).ToLower()}";
                string savePath = SavePathImagens + nomeArquivo;
                fileUploadControl.SaveAs(savePath);

                new ResolucoesCMPU_DAL().AtualizarArquivoUnico(Convert.ToInt32(txtID.Text), nomeArquivo, tpoArquivo);

                ScriptManager.RegisterStartupScript(this, GetType(), "alert_arq_unico_ok", "swalPadrao('Sucesso!', 'Arquivo salvo.', 'success')", true);
            }
            catch (Exception ex)
            {
                ScriptManager.RegisterStartupScript(this, GetType(), "alert_arq_unico_err", $"swalPadrao('Erro!', 'Ocorreu um erro: {ex.Message.Replace("'", "\\'")}', 'error')", true);
            }
            finally
            {
                CarregarArquivosUnicos();
                descerpag(1600);
            }
        }

        protected void btnEnviarResolucaoPdf_Click(object sender, EventArgs e)
        {
            SalvarArquivoUnico(fileUploadResolucao, "RESOLUCAO", "Resolucao");
        }

        protected void btnExcluirResolucaoPdf_Click(object sender, EventArgs e)
        {
            try
            {
                new ResolucoesCMPU_DAL().AtualizarArquivoUnico(Convert.ToInt32(txtID.Text), null, "RESOLUCAO");
                ScriptManager.RegisterStartupScript(this, GetType(), "alert_del_res_ok", "swalPadrao('Sucesso!', 'Arquivo removido.', 'success')", true);
            }
            catch (Exception ex)
            {
                ScriptManager.RegisterStartupScript(this, GetType(), "alert_del_res_err", $"swalPadrao('Erro!', 'Ocorreu um erro ao excluir: {ex.Message.Replace("'", "\\'")}', 'error')", true);
            }
            finally
            {
                CarregarArquivosUnicos();
                descerpag(1600);
            }
        }

        protected void btnEnviarApresentacao_Click(object sender, EventArgs e)
        {
            SalvarArquivoUnico(fileUploadApresentacao, "APRESENTACAO", "Apresentacao");
        }

        protected void btnExcluirApresentacao_Click(object sender, EventArgs e)
        {
            try
            {
                new ResolucoesCMPU_DAL().AtualizarArquivoUnico(Convert.ToInt32(txtID.Text), null, "APRESENTACAO");
                ScriptManager.RegisterStartupScript(this, GetType(), "alert_del_apr_ok", "swalPadrao('Sucesso!', 'Arquivo removido.', 'success')", true);
            }
            catch (Exception ex)
            {
                ScriptManager.RegisterStartupScript(this, GetType(), "alert_del_apr_err", $"swalPadrao('Erro!', 'Ocorreu um erro ao excluir: {ex.Message.Replace("'", "\\'")}', 'error')", true);
            }
            finally
            {
                CarregarArquivosUnicos();
                descerpag(1600);
            }
        }

        private void CarregarOrdensPagamento()
        {
            if (string.IsNullOrEmpty(txtID.Text)) return;

            DataTable dt = new ResolucoesCMPU_DAL().ListarOP(Convert.ToInt32(txtID.Text));
            rptOrdensPagamento.DataSource = dt;
            rptOrdensPagamento.DataBind();
        }

        protected void rptOrdensPagamento_ItemDataBound(object sender, RepeaterItemEventArgs e)
        {
            if (e.Item.ItemType == ListItemType.Item || e.Item.ItemType == ListItemType.AlternatingItem)
            {
                var lnkOP = (HyperLink)e.Item.FindControl("lnkOP");
                if (lnkOP != null)
                {
                    string nomeArquivo = DataBinder.Eval(e.Item.DataItem, "NOM_ARQUIVO_PDF").ToString();
                    lnkOP.NavigateUrl = BaseUrlImagens + nomeArquivo;
                }
            }
        }

        private static string ObterCepDigitalDoPonto(DataRowView linha)
        {
            if (linha == null) return string.Empty;
            DataTable tabela = linha.Row.Table;
            if (tabela.Columns.Contains("DSC_CEP_DIGITAL"))
            {
                string gravado = Convert.ToString(linha["DSC_CEP_DIGITAL"]);
                if (!string.IsNullOrWhiteSpace(gravado)) return gravado.Trim().ToUpperInvariant();
            }
            return CepDigital.CodificarCurto(Convert.ToString(linha["DSC_LATITUDE"]), Convert.ToString(linha["DSC_LONGITUDE"]));
        }

        private void MostrarCepDigitalNoCampo(string codigoCurtoOuCompleto)
        {
            string completo = CepDigital.Completar(codigoCurtoOuCompleto);
            if (string.IsNullOrEmpty(completo)) return;
            ScriptManager.RegisterStartupScript(this, GetType(), "cepDigitalCampo",
                "(function(){var c=document.getElementById('txtPlusCode'); if (c) { c.value = '" + System.Web.HttpUtility.JavaScriptStringEncode(completo) + "'; }})();", true);
        }

        protected void rptPontos_ItemDataBound(object sender, RepeaterItemEventArgs e)
        {
            if (e.Item.ItemType == ListItemType.Item || e.Item.ItemType == ListItemType.AlternatingItem)
            {
                var lblEnderecoPonto = (Label)e.Item.FindControl("lblEnderecoPonto");
                if (lblEnderecoPonto != null)
                {
                    string logradouro = DataBinder.Eval(e.Item.DataItem, "DSC_LOGRADOURO").ToString();
                    string numero = DataBinder.Eval(e.Item.DataItem, "NUM_LOGRADOURO").ToString();
                    string latitude = DataBinder.Eval(e.Item.DataItem, "DSC_LATITUDE").ToString();
                    string longitude = DataBinder.Eval(e.Item.DataItem, "DSC_LONGITUDE").ToString();
                    string referenciaAproximada = DataBinder.Eval(e.Item.DataItem, "DSC_REFERENCIA_APROXIMADA").ToString();

                    string cepDigital = ObterCepDigitalDoPonto(e.Item.DataItem as DataRowView);
                    string textoCep = string.IsNullOrEmpty(cepDigital) ? string.Empty : " · Cep Digital: " + CepDigital.Completar(cepDigital);

                    if (!string.IsNullOrEmpty(logradouro))
                    {
                        lblEnderecoPonto.Text = logradouro + ", " + numero;
                    }
                    else if (!string.IsNullOrEmpty(referenciaAproximada) && !string.Equals(referenciaAproximada.Trim(), "null", StringComparison.OrdinalIgnoreCase))
                    {
                        lblEnderecoPonto.Text = "Lat: " + latitude + " / Long: " + longitude + " (Endereço aproximado: " + referenciaAproximada + ")" + textoCep;
                    }
                    else
                    {
                        lblEnderecoPonto.Text = "Lat: " + latitude + " / Long: " + longitude + textoCep;
                    }
                }
            }
        }

        protected void btnAdicionarOP_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtID.Text))
            {
                ScriptManager.RegisterStartupScript(this, GetType(), "alert_add_op", "swalPadrao('Atenção!', 'Salve os dados principais da resolução antes de adicionar Ordens de Pagamento.', 'warning')", true);
                return;
            }
            if (string.IsNullOrEmpty(txtNovoNumOP.Text))
            {
                ScriptManager.RegisterStartupScript(this, GetType(), "alert_add_op_num", "swalPadrao('Atenção!', 'Informe o número da Ordem de Pagamento.', 'warning')", true);
                return;
            }
            if (!fileUploadOP.HasFile)
            {
                ScriptManager.RegisterStartupScript(this, GetType(), "alert_add_op_file", "swalPadrao('Atenção!', 'Selecione o arquivo PDF da Ordem de Pagamento.', 'warning')", true);
                return;
            }

            try
            {
                string nomeArquivo = $"OP_{txtNovoNumOP.Text}_{txtNumResolucao.Text}_{DateTime.Now:dd_MM_yyyy_HH_mm_ss}{Path.GetExtension(fileUploadOP.FileName).ToLower()}";
                string savePath = SavePathImagens + nomeArquivo;
                fileUploadOP.SaveAs(savePath);

                new ResolucoesCMPU_DAL().InserirOP(Convert.ToInt32(txtID.Text), txtNovoNumOP.Text, nomeArquivo);

                txtNovoNumOP.Text = string.Empty;

                ScriptManager.RegisterStartupScript(this, GetType(), "alert_add_op_ok", "swalPadrao('Sucesso!', 'Ordem de Pagamento adicionada.', 'success')", true);
            }
            catch (Exception ex)
            {
                ScriptManager.RegisterStartupScript(this, GetType(), "alert_add_op_err", $"swalPadrao('Erro!', 'Ocorreu um erro: {ex.Message.Replace("'", "\\'")}', 'error')", true);
            }
            finally
            {
                CarregarOrdensPagamento();
                descerpag(1600);
            }
        }

        protected void btnExcluirOP_Click(object sender, EventArgs e)
        {
            try
            {
                LinkButton btn = (LinkButton)sender;
                int idOP = Convert.ToInt32(btn.CommandArgument);
                new ResolucoesCMPU_DAL().DeletarOP(idOP);
                ScriptManager.RegisterStartupScript(this, GetType(), "alert_del_op_ok", "swalPadrao('Sucesso!', 'Ordem de Pagamento excluída.', 'success')", true);
            }
            catch (Exception ex)
            {
                ScriptManager.RegisterStartupScript(this, GetType(), "alert_del_op_err", $"swalPadrao('Erro!', 'Ocorreu um erro ao excluir: {ex.Message.Replace("'", "\\'")}', 'error')", true);
            }
            finally
            {
                CarregarOrdensPagamento();
                descerpag(1600);
            }
        }

        private void LimparCamposEndereco()
        {
            txtDscEndereco.Text = string.Empty;
            txtCodLog.Text = string.Empty;
            txtNumLogradouro.Text = string.Empty;
            ddlBairro.Items.Clear();
            txtLatitude.Text = "-23,";
            txtLongitude.Text = "-46,";
            hdfSelecao.Value = string.Empty;
            hdfEnderecoAproximado.Value = string.Empty;
            hdnIdPontoEditando.Value = string.Empty;
        }

        private void ReabrirCamposDoFormulario()
        {
            txtDtaCMPU.Enabled = true;
            txtNumResolucao.Enabled = true;
            txtDtaPublicacao.Enabled = true;
            txtDscAreaPleiteante.Enabled = true;
            txtDscNomEquipamento.Enabled = true;
            txtDscEquipamento.Enabled = true;
            txtDscEndereco.Enabled = true;
            txtCodLog.Enabled = true;
            txtNumLogradouro.Enabled = true;
            ddlBairro.Enabled = true;
            ddlStatus.Enabled = true;
            txtNumAno.Enabled = true;
            txtDscBienio.Enabled = true;
            txtVlrDeliberacaoTotal.Enabled = true;
            txtVlrAcaoEspecifica.Enabled = true;
            txtDscBaseLegal.Enabled = true;
            txtDscBaseLegalUrl.Enabled = true;
            txtLatitude.Enabled = true;
            txtLongitude.Enabled = true;

            AlternarEstadoControlesNosRepeaters(botoesUploadVisiveis: true, uploadsHabilitados: true, displayDoLabel: "block", imageButtonsVisiveis: true);
        }

        private void AjustarBotoesDoFormulario()
        {
            bool formAberto = divEditar.Visible;
            bool temId = !string.IsNullOrEmpty(txtID.Text);
            bool editandoPonto = !string.IsNullOrEmpty(hdnIdPontoEditando.Value);

            divBotoesMapa.Visible = formAberto;

            bool mapaAberto = divMapa.Visible;
            bool resolucaoNova = (txtTipo.Text == "Adicionar");
            // Ponto definido so por Cep Digital/coordenadas (sem endereco digitado): precisa ser conferido no mapa antes de gravar.
            bool pontoPorCoordenada = (DetectarTpoGeometriaPonto() == "LATLONG");

            // "Atualizar Resolucao" some com o mapa aberto: ai quem grava e o "Adicionar/Salvar Ponto", que grava tambem os dados
            // da resolucao. Na resolucao NOVA ela continua (e ela quem cria a resolucao e o primeiro ponto).
            btnAcaoMapa.Visible = formAberto && !editandoPonto && (!mapaAberto || resolucaoNova);
            btnAcaoMapa.Text = (txtTipo.Text == "Adicionar") ? "Adicionar Resolução" : "Atualizar Resolução";

            // Fica oculto enquanto o ponto vem so de coordenadas/Cep Digital e o mapa ainda nao foi aberto
            // (o aspx tambem alterna isso no navegador, sem postback, depois do "Converter").
            btnAdicionarPonto.Visible = formAberto && temId;
            if (!mapaAberto && pontoPorCoordenada) btnAdicionarPonto.Style["display"] = "none";
            else btnAdicionarPonto.Style.Remove("display");
            btnAdicionarPonto.Text = editandoPonto ? "Salvar Ponto" : "Adicionar Ponto";
            btnCancelarEdicaoPonto.Visible = formAberto && editandoPonto;

            btnMapa.Visible = formAberto && divMapa.Visible;
            btnMapa.Text = "Fechar Mapa";

            btnAlertRadio.Visible = formAberto && !divMapa.Visible;

            lblMsgPontos.Visible = formAberto && !temId;

            btnAcao.Visible = true;
            btnAcao.Text = "Ver Mapa";
        }

        private void CarregarPontos()
        {
            if (string.IsNullOrEmpty(txtID.Text))
            {
                rptPontos.DataSource = null;
                rptPontos.DataBind();
                return;
            }

            DataTable dt = new ResolucoesCMPU_DAL().ListarPontos(Convert.ToInt32(txtID.Text));
            rptPontos.DataSource = dt;
            rptPontos.DataBind();
        }

        private const int PONTO_NADA_DIGITADO = 0;
        private const int PONTO_INVALIDO = 1;
        private const int PONTO_GRAVADO = 2;
        private const int PONTO_GRAVADO_SEM_GEOMETRIA = 3;
        private const int PONTO_ERRO = 4;
        private const int PONTO_GRAVADO_GEOMETRIA_MANTIDA = 5;

        // Detalhe da ultima falha de SalvarPonto (mostrado por TratarResultadoPonto / btnAcao_Click).
        private string erroUltimoPonto = string.Empty;

        private int SalvarPonto(int idResolucao, bool juntoComResolucao)
        {
            erroUltimoPonto = string.Empty;
            string tipoGeometria = DetectarTpoGeometriaPonto();
            if (tipoGeometria == string.Empty)
                return PONTO_NADA_DIGITADO;

            if (!ValidaPonto(tipoGeometria))
                return PONTO_INVALIDO;

            try
            {
                Formatacao formatacao = new Formatacao();
                bool editando = !string.IsNullOrEmpty(hdnIdPontoEditando.Value);

                ResolucoesCMPU_Ponto_Info Ponto = new ResolucoesCMPU_Ponto_Info
                {
                    Id = editando ? hdnIdPontoEditando.Value : string.Empty,
                    IdResolucao = idResolucao.ToString(),
                    DscLogradouro = (tipoGeometria == "LOGNUM") ? txtDscEndereco.Text : string.Empty,
                    CodLogradouro = (tipoGeometria == "LOGNUM") ? txtCodLog.Text : string.Empty,
                    NumLogradouro = (tipoGeometria == "LOGNUM") ? txtNumLogradouro.Text : string.Empty,
                    NomBairro = (tipoGeometria == "LOGNUM" && ddlBairro.SelectedItem != null) ? ddlBairro.SelectedItem.Text : string.Empty,
                    DscLatitude = formatacao.FormataCoordenadas(txtLatitude.Text),
                    DscLongitude = formatacao.FormataCoordenadas(txtLongitude.Text),
                    TipoGeometria = tipoGeometria,
                    DscReferenciaAproximada = (tipoGeometria == "LATLONG" && !string.IsNullOrEmpty(hdfEnderecoAproximado.Value))
                                                ? hdfEnderecoAproximado.Value : null
                };

                string cepDigital = (tipoGeometria == "LATLONG")
                    ? CepDigital.CodificarCurto(Ponto.DscLatitude, Ponto.DscLongitude)
                    : null;

                int codigo = editando
                    ? new ResolucoesCMPU_DAL().AlterarPonto(Ponto, cepDigital)
                    : new ResolucoesCMPU_DAL().InserirPonto(Ponto, cepDigital);

                hdfEnderecoAproximado.Value = string.Empty;

                if (codigo == 1) return PONTO_GRAVADO;
                if (codigo == 2) return PONTO_GRAVADO_SEM_GEOMETRIA;
                if (codigo == 3) return PONTO_GRAVADO_GEOMETRIA_MANTIDA;
                erroUltimoPonto = "o banco não confirmou a gravação (retorno " + codigo + ")";
                return PONTO_ERRO;
            }
            catch (Exception ex)
            {
                // Nao registra swal aqui: TratarResultadoPonto/btnAcao_Click mostram UMA mensagem com este detalhe.
                erroUltimoPonto = ex.Message;
                return PONTO_ERRO;
            }
        }

        // true quando o "Adicionar/Salvar Ponto" gravou tambem os dados da resolucao (btnAdicionarPonto_Click).
        private bool resolucaoSalvaJunto = false;

        private void TratarResultadoPonto(int resultado, bool mostraAlerta)
        {
            string sufixoResolucao = resolucaoSalvaJunto ? " Os dados da resolução também foram salvos." : string.Empty;
            if (mostraAlerta)
            {
                if (resultado == PONTO_GRAVADO)
                {
                    ScriptManager.RegisterStartupScript(this, GetType(), "alertPontoOk",
                    "swalPadrao('Sucesso!', 'Ponto gravado com sucesso!" + sufixoResolucao + "', 'success')", true);
                }
                else if (resultado == PONTO_GRAVADO_GEOMETRIA_MANTIDA)
                {
                    ScriptManager.RegisterStartupScript(this, GetType(), "alertPontoGeomMantida",
                    "swalPadrao('Atenção!', 'O ponto foi atualizado, mas o endereço novo não foi localizado no mapa - ele continuou marcado na posição anterior." + sufixoResolucao + "', 'warning')", true);
                }
                else if (resultado == PONTO_GRAVADO_SEM_GEOMETRIA)
                {
                    ScriptManager.RegisterStartupScript(this, GetType(), "alertPontoSemGeom",
                    "swalPadrao('Atenção!', 'O ponto foi gravado, mas o endereço não foi localizado no mapa - ele fica sem pino. Confira se o logradouro e o número foram escolhidos pela lista." + sufixoResolucao + "', 'warning')", true);
                }
                else if (resultado == PONTO_ERRO)
                {
                    ScriptManager.RegisterStartupScript(this, GetType(), "alertPontoFalhou",
                    "swalPadrao('Atenção!', 'O ponto NÃO foi gravado. Detalhe: " + MensagemSegura(erroUltimoPonto) + ". Confira o endereço (selecione o logradouro na lista) ou as coordenadas." + (resolucaoSalvaJunto ? " Os dados da resolução foram salvos." : string.Empty) + "', 'error')", true);
                }
                else if (resultado == PONTO_NADA_DIGITADO)
                {
                    ScriptManager.RegisterStartupScript(this, GetType(), "alertPontoVazio",
                    "swalPadrao('Atenção!', 'Nada para gravar: preencha o Nome do Logradouro ou as coordenadas latitude/longitude. Você também pode usar o botão Ver Mapa para marcar o ponto no mapa.', 'warning')", true);
                }
            }

            if (resultado == PONTO_GRAVADO || resultado == PONTO_GRAVADO_SEM_GEOMETRIA
                || resultado == PONTO_GRAVADO_GEOMETRIA_MANTIDA)
            {
                LimparCamposEndereco();
            }
        }

        private string DetectarTpoGeometriaPonto()
        {
            if (!string.IsNullOrEmpty(txtDscEndereco.Text.Trim())) return "LOGNUM";
            if (CoordenadaPreenchida(txtLatitude.Text) && CoordenadaPreenchida(txtLongitude.Text)) return "LATLONG";
            return string.Empty;
        }

        private static bool CoordenadaPreenchida(string valor)
        {
            if (string.IsNullOrEmpty(valor)) return false;
            string v = valor.Trim();
            if (v == "-23," || v == "-46,") return false;
            return v.Length >= 6;
        }

        private bool ValidaPonto(string tipoGeometria)
        {
            Validacao validador = new Validacao();

            if (tipoGeometria == "LOGNUM")
            {
                if (!validador.ValidaTXT(this, txtDscEndereco, "Nome do Logradouro deve ser informado.")) return false;
                if (!validador.ValidaTXT(this, txtNumLogradouro, "Número do logradouro deve ser informado.")) return false;
                if (!validador.ValidaDDL(this, ddlBairro, "O bairro deve ser informado.")) return false;

                if (!string.IsNullOrEmpty(txtCodLog.Text))
                {
                    string[] itens = GetCompletionLogradouro(txtDscEndereco.Text, 10, "contextKey");
                    string digitado = txtDscEndereco.Text.Trim().ToUpper();
                    if (!itens.Any(item => item.ToUpper().Contains(digitado)))
                    {
                        ScriptManager.RegisterStartupScript(this, GetType(), "alertPontoLogradouro",
                        "swalPadrao('Atenção!', 'O logradouro informado não existe na base. Selecione um item da lista de sugestões.', 'warning')", true);
                        return false;
                    }
                }
                return true;
            }

            if (tipoGeometria == "LATLONG")
            {
                if (!CoordenadaPreenchida(txtLatitude.Text) || !CoordenadaPreenchida(txtLongitude.Text))
                {
                    ScriptManager.RegisterStartupScript(this, GetType(), "alertPontoCoord",
                    "swalPadrao('Atenção!', 'Latitude e longitude inválidas. Complete os dois campos ou use o botão Ver Mapa para marcar o ponto no mapa.', 'warning')", true);
                    return false;
                }
                if (string.IsNullOrEmpty(CepDigital.CodificarCurto(txtLatitude.Text, txtLongitude.Text)))
                {
                    ScriptManager.RegisterStartupScript(this, GetType(), "alertPontoCoordRegiao",
                    "swalPadrao('Atenção!', 'As coordenadas estão fora de Santo André. Confira latitude e longitude (ou o Cep Digital).', 'warning')", true);
                    return false;
                }
                return true;
            }

            return false;
        }

        private static string MensagemSegura(string mensagem)
        {
            if (string.IsNullOrEmpty(mensagem)) return "erro desconhecido";
            System.Text.StringBuilder sb = new System.Text.StringBuilder(mensagem.Length);
            foreach (char c in mensagem.Replace("\r", " ").Replace("\n", " "))
            {
                if (char.IsLetterOrDigit(c) || c == ' ' || c == '.' || c == ',' || c == ':' || c == '-' || c == '/' || c == '_' || c == '(' || c == ')')
                    sb.Append(c);
            }
            string limpa = sb.ToString().Trim();
            return limpa.Length == 0 ? "erro desconhecido" : limpa;
        }

        protected void btnExcluirPonto_Click(object sender, EventArgs e)
        {
            try
            {
                LinkButton btn = (LinkButton)sender;
                int idPonto = Convert.ToInt32(btn.CommandArgument);
                new ResolucoesCMPU_DAL().DeletarPonto(idPonto);

                if (hdnIdPontoEditando.Value == idPonto.ToString())
                {
                    hdnIdPontoEditando.Value = string.Empty;
                    LimparCamposEndereco();
                    AjustarBotoesDoFormulario();
                }
                ScriptManager.RegisterStartupScript(this, GetType(), "alert_del_ponto_ok", "swalPadrao('Sucesso!', 'Ponto excluído.', 'success')", true);
            }
            catch (Exception ex)
            {
                ScriptManager.RegisterStartupScript(this, GetType(), "alert_del_ponto_err", $"swalPadrao('Erro!', 'Ocorreu um erro ao excluir: {ex.Message.Replace("'", "\\'")}', 'error')", true);
            }
            finally
            {
                CarregarPontos();
                descerpag(1600);
            }
        }
        
        protected void MsgInformativo_Click(object sender, ImageClickEventArgs e)
        {
            ScriptManager.RegisterStartupScript(this, GetType(), "alert_info",
                "Swal.fire('Atenção!', 'Só é possível adicionar imagens após registrar todos os campos principais da resolução CMPU.', 'warning');", true);
        }
    }
}