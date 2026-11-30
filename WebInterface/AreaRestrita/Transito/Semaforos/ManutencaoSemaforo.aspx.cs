using PortalSiga.OracleDAL.AreaRestrita.Transito;
using PortalSiga.Model.AreaRestrita.Transito;
using System;
using System.Data;
using System.Web.UI.WebControls;
using PortalSiga.WebControls;

namespace WebInterface.AreaRestrita.Transito.Semaforos
{
    public partial class ManutencaoSemaforo : PageBase
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            // Define qual permissão é necessária para acessar essa página
            PermissaoNecessaria = "TransitoSemaforos;TransitoSemaforosOperacional";
            //Botão Voltar
            BotaoVoltar.Click += BotaoVoltar_Click;

            if (!IsPostBack)
            {
                txtTitulo.Text = "Manutenção Semafórica";
                divSelecionar.Visible = false;
                Carrega_Combos();
                LimparCampos();
            }
        }
        protected void BotaoVoltar_Click(object sender, EventArgs e)
        {
            if (divVisualizar.Visible)
            {
                LimparCampos();
            }
            else
            {
                Response.Redirect("~/AreaRestrita/Transito/MenuSemaforos.aspx");
            }
        }
        protected void btnAdicionar_Click(object sender, EventArgs e)
        {
            LimparCampos();
            txtTipo.Text = "Adicionar";
            txtTitulo.Text = "Cadastrar Manutenção Semafórica";
            lblNumCadManut.Enabled = false;
            divPesquisar.Visible = false;
            divVisualizar.Visible = true;
            divBotoes.Visible = true;
            btnExcluir.Visible = false;
        }
        protected void btnPesquisar_Click(object sender, EventArgs e)
        {
            Pesquisar();
        }
        protected void btnLimpar_Click(object sender, EventArgs e)
        {
            LimparCampos();
        }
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
        protected void btnGravar_Click(object sender, EventArgs e)
        {
            if (!ValidaCampos())
                return;

            SemaforoManutencaoInfo Info = new SemaforoManutencaoInfo();
            SemaforoManutencaoDAL ManutSemaf = new SemaforoManutencaoDAL();

            #region Campos
            //TROCA MATERIAIS DIVERSOS
            Info.ABRACADEIRA = txtAbracadeira.Text == "" ? "0" : txtAbracadeira.Text;
            Info.ANTEPARO = txtAnteparo.Text == "" ? "0" : txtAnteparo.Text;
            Info.BOTOEIRAS = txtBotoeiras.Text == "" ? "0" : txtBotoeiras.Text;
            Info.BRACOPROJETADO = txtBracoProjetado.Text == "" ? "0" : txtBracoProjetado.Text;
            Info.BRAQUETES = txtBraquetes.Text == "" ? "0" : txtBraquetes.Text;
            Info.CAIXAPASSAGEM = txtCaixaPassagem.Text == "" ? "0" : txtCaixaPassagem.Text;
            Info.COBREFOCOVEIC = txtCobreFocoVeicular.Text == "" ? "0" : txtCobreFocoVeicular.Text;
            Info.COBREFOCOPED = txtCobreFocoPedestre.Text == "" ? "0" : txtCobreFocoPedestre.Text;
            Info.COL_101MM = txtColuna101.Text == "" ? "0" : txtColuna101.Text;
            Info.COL_114MM = txtColuna114.Text == "" ? "0" : txtColuna114.Text;
            Info.DUTOS100 = txtDutos100.Text == "" ? "0" : txtDutos100.Text;
            Info.FUZIVEL = txtFuzivel.Text == "" ? "0" : txtFuzivel.Text;
            Info.RECEPTACULO = "0";// txtReceptaculo.Text == "" ? "0" : txtReceptaculo.Text; //Campo desativado
            Info.RELE = "0";//txtRele.Text == "" ? "0" : txtRele.Text; //Campo desativado
            Info.ROLDANA = txtRoldana.Text == "" ? "0" : txtRoldana.Text;
            Info.SUPORTE_101 = txtSuporte101.Text == "" ? "0" : txtSuporte101.Text;
            Info.SUPORTE_114 = txtSuporte114.Text == "" ? "0" : txtSuporte114.Text;
            Info.SUPORTEBASCUL = txtSuporteBasculante.Text == "" ? "0" : txtSuporteBasculante.Text;
            Info.TRIAC = "0";//txtTriac.Text == "" ? "0" : txtTriac.Text; //Campo desativado
            //TROCA CABOS
            Info.CABO_2X10MM = txtTroca2x1mm.Text == "" ? "0" : txtTroca2x1mm.Text;
            Info.CABO_2X40MM = txtTroca2x4mm.Text == "" ? "0" : txtTroca2x4mm.Text;
            Info.CABO_4X15MM = txtTroca4x15mm.Text == "" ? "0" : txtTroca4x15mm.Text;
            Info.CABO_2X25MM = txtTroca2x25mm.Text == "" ? "0" : txtTroca2x25mm.Text;
            Info.CABO_FLAT = txtTrocaFlat.Text == "" ? "0" : txtTrocaFlat.Text;
            Info.REPARO_FIACAO = txtTrocaRepFio.Text == "" ? "0" : txtTrocaRepFio.Text;
            //SERVICOS
            Info.LIGACAO_SEMAFORO = txtLigacSemafNovo.Text == "" ? "0" : txtLigacSemafNovo.Text;
            Info.REPAROBRACO = txtRepBraco.Text == "" ? "0" : txtRepBraco.Text;
            Info.REPAROCAIXAPASSAGEM = txtRepCaixaPass.Text == "" ? "0" : txtRepCaixaPass.Text;
            Info.REPARO101 = txtRepColuna101.Text == "" ? "0" : txtRepColuna101.Text;
            Info.REPARO114 = txtRepColuna114.Text == "" ? "0" : txtRepColuna114.Text;
            Info.REPAROGRUPOFOCPED = txtRepFocPed.Text == "" ? "0" : txtRepFocPed.Text;
            Info.REPAROGRUPOFOCPROJ = txtRepFocProj.Text == "" ? "0" : txtRepFocProj.Text;
            Info.REPAROGRUPOFOCREP = txtRepFocRepet.Text == "" ? "0" : txtRepFocRepet.Text;
            Info.REPROGRAMACAO = txtRepRepro.Text == "" ? "0" : txtRepRepro.Text;
            Info.REPARO_CONTROLAD = txtRepCont.Text == "" ? "0" : txtRepCont.Text;
            Info.RESETAR = txtRepReset.Text == "" ? "0" : txtRepReset.Text;
            Info.SINCRONISMO = txtRepSinc.Text == "" ? "0" : txtRepSinc.Text;
            //TROCA GRUPO FOCAL
            Info.TROCAGRUPOFOCPED = txtFocoPed.Text == "" ? "0" : txtFocoPed.Text;
            Info.TROCAGRUPOFOCPROJ = txtFocoProj.Text == "" ? "0" : txtFocoProj.Text;
            Info.TROCAGRUPOFOCREP = txtFocoRepet.Text == "" ? "0" : txtFocoRepet.Text;
            //TROCA ILUMINACAO
            Info.ILUM_100X127 = "0";//txt100W127V.Text == "" ? "0" : txt100W127V.Text; //Campo desativado
            Info.ILUM_100X220 = "0";//txt100W220V.Text == "" ? "0" : txt100W220V.Text; //Campo desativado
            Info.ILUM_50X12 = "0";//txt50W12V.Text == "" ? "0" : txt50W12V.Text; //Campo desativado
            Info.ILUM_60X127 = "0";//txt60W127V.Text == "" ? "0" : txt60W127V.Text; //Campo desativado
            Info.ILUM_60X220 = "0";//txt60W220V.Text == "" ? "0" : txt60W220V.Text; //Campo desativado
            Info.ILUM_LEDAM = txtLedAM.Text == "" ? "0" : txtLedAM.Text;
            Info.ILUM_LEDVD = txtLedVD.Text == "" ? "0" : txtLedVD.Text;
            Info.ILUM_LEDVM = txtLedVM.Text == "" ? "0" : txtLedVM.Text;
            Info.ILUM_PEDVD = txtPedVD.Text == "" ? "0" : txtPedVD.Text;
            Info.ILUM_PEDVM = txtPedVM.Text == "" ? "0" : txtPedVM.Text;
            //TROCA CONTROLADORES
            Info.CONTROL_FLEXIII12F = txtFlex12.Text == "" ? "0" : txtFlex12.Text;
            Info.CONTROL_FLEXIII4F = txtFlex4.Text == "" ? "0" : txtFlex4.Text;
            Info.CONTROL_FLEXIII8F = txtFlex8.Text == "" ? "0" : txtFlex8.Text;
            //TROCA MODULOS PLACAS
            Info.MODULO_MFT = txtMFT.Text == "" ? "0" : txtMFT.Text;
            Info.MODULO_MPT = txtMPT.Text == "" ? "0" : txtMPT.Text;
            Info.MODULO_MCXFT = txtMCXFT.Text == "" ? "0" : txtMCXFT.Text;
            Info.MODULO_MCX = txtMCX.Text == "" ? "0" : txtMCX.Text;
            Info.MODULO_MCP = txtMCP.Text == "" ? "0" : txtMCP.Text;
            Info.MODULO_GPS = txtGPS.Text == "" ? "0" : txtGPS.Text;
            Info.MODULO_MCP3NT = txtMCP3NT.Text == "" ? "0" : txtMCP3NT.Text;
            //USO DE GERADORES
            Info.GERADOR01 = txtGerador01.Text == "" ? "0" : txtGerador01.Text;
            Info.GERADOR02 = txtGerador02.Text == "" ? "0" : txtGerador02.Text;
            Info.GERADOR03 = txtGerador03.Text == "" ? "0" : txtGerador03.Text;
            Info.GERADOR04 = txtGerador04.Text == "" ? "0" : txtGerador04.Text;
            Info.GERADOR05 = txtGerador05.Text == "" ? "0" : txtGerador05.Text;
            Info.GERADOR06 = txtGerador06.Text == "" ? "0" : txtGerador06.Text;
            Info.GERADOR07 = txtGerador07.Text == "" ? "0" : txtGerador07.Text;
            Info.GERADOR08 = txtGerador08.Text == "" ? "0" : txtGerador08.Text;
            Info.GERADOR09 = txtGerador09.Text == "" ? "0" : txtGerador09.Text;
            #endregion

            Info.DTA_CADASTRO = txtDataInicial.Text;
            Info.DTA_CADASTROFINAL = txtDataFinal.Text;
            Info.HRA_CADASTRO = txtHoraInicial.Text;
            Info.HRA_CADASTROFINAL = txtHoraFinal.Text;
            Info.OBSERVACAO = txtOBSERVACAO.Text;

            Info.ID_COD_SEMAFORO = ddlCruzamentos.SelectedItem.Value;
            Info.ID = lblNumCadManut.Text;
            Info.COD_EQUIPE = ddlEquipe.SelectedItem.Text != "SELECIONE" ? ddlEquipe.SelectedItem.Text.ToUpper() : "";
            Info.CONDICAO_SEMAFORO = ddlCONDICAO_SEMAFORO.SelectedItem.Text != "SELECIONE" ? ddlCONDICAO_SEMAFORO.SelectedItem.Text.ToUpper() : "";
            Info.SERV_SERVICO = ddlServico.SelectedItem.Text != "SELECIONE" ? ddlServico.SelectedItem.Text.ToUpper() : "";

            if (txtTipo.Text == "Adicionar")
            {
                ManutSemaf.Incluir(Info);
                btnExcluir.Visible = true;
                HabilitaDesabilitaCampos(false);
                ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                        "swalPadrao('Sucesso!', 'Inclusão efetuada com sucesso', 'success')", true);
            }
            else
            {
                ManutSemaf.Alterar(Info);
                ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                        "swalPadrao('Sucesso!', 'Alteração efetuada com sucesso', 'success')", true);
            }
        }
        protected void btnTabelaDados1_Click(object sender, EventArgs e)
        {
            if (hfAcao1.Value == "ver")
            {
                LimparCampos();
                divPesquisar.Visible = false;
                divSelecionar.Visible = false;
                divVisualizar.Visible = true;
                divBotoes.Visible = true;
                btnPesquisar.Visible = false;
                txtTitulo.Text = "Alterar/Excluir Manutenção Semafórica";
                txtTipo.Text = "Editar";
                SemaforoManutencaoInfo Info = new SemaforoManutencaoDAL().Selecionar(hfIdRegistro1.Value);

                if (Info != null)
                {
                    #region Campos
                    //TROCA MATERIAIS DIVERSOS
                    txtAbracadeira.Text = Info.ABRACADEIRA;
                    txtAnteparo.Text = Info.ANTEPARO;
                    txtBotoeiras.Text = Info.BOTOEIRAS;
                    txtBracoProjetado.Text = Info.BRACOPROJETADO;
                    txtBraquetes.Text = Info.BRAQUETES;
                    txtCaixaPassagem.Text = Info.CAIXAPASSAGEM;
                    txtCobreFocoVeicular.Text = Info.COBREFOCOVEIC;
                    txtCobreFocoPedestre.Text = Info.COBREFOCOPED;
                    txtColuna101.Text = Info.COL_101MM;
                    txtColuna114.Text = Info.COL_114MM;
                    txtDutos100.Text = Info.DUTOS100;
                    txtFuzivel.Text = Info.FUZIVEL;
                    //txtReceptaculo.Text = Info.RECEPTACULO; //Campo desativado
                    //txtRele.Text = Info.RELE; //Campo desativado
                    txtRoldana.Text = Info.ROLDANA;
                    txtSuporte101.Text = Info.SUPORTE_101;
                    txtSuporte114.Text = Info.SUPORTE_114;
                    txtSuporteBasculante.Text = Info.SUPORTEBASCUL;
                    //txtTriac.Text = Info.TRIAC; //Campo desativado
                    //TROCA CABOS
                    txtTroca2x1mm.Text = Info.CABO_2X10MM;
                    txtTroca2x4mm.Text = Info.CABO_2X40MM;
                    txtTroca4x15mm.Text = Info.CABO_4X15MM;
                    txtTroca2x25mm.Text = Info.CABO_2X25MM;
                    txtTrocaFlat.Text = Info.CABO_FLAT;
                    txtTrocaRepFio.Text = Info.REPARO_FIACAO;
                    //SERVICOS
                    txtLigacSemafNovo.Text = Info.LIGACAO_SEMAFORO;
                    txtRepBraco.Text = Info.REPAROBRACO;
                    txtRepCaixaPass.Text = Info.REPAROCAIXAPASSAGEM;
                    txtRepColuna101.Text = Info.REPARO101;
                    txtRepColuna114.Text = Info.REPARO114;
                    txtRepFocPed.Text = Info.REPAROGRUPOFOCPED;
                    txtRepFocProj.Text = Info.REPAROGRUPOFOCPROJ;
                    txtRepFocRepet.Text = Info.REPAROGRUPOFOCREP;
                    txtRepRepro.Text = Info.REPROGRAMACAO;
                    txtRepCont.Text = Info.REPARO_CONTROLAD;
                    txtRepReset.Text = Info.RESETAR;
                    txtRepSinc.Text = Info.SINCRONISMO;
                    //TROCA GRUPO FOCAL
                    txtFocoPed.Text = Info.TROCAGRUPOFOCPED;
                    txtFocoProj.Text = Info.TROCAGRUPOFOCPROJ;
                    txtFocoRepet.Text = Info.TROCAGRUPOFOCREP;
                    //TROCA ILUMINACAO
                    //txt100W127V.Text = Info.ILUM_100X127; //Campo desativado
                    //txt100W220V.Text = Info.ILUM_100X220; //Campo desativado
                    //txt50W12V.Text = Info.ILUM_50X12; //Campo desativado
                    //txt60W127V.Text = Info.ILUM_60X127; //Campo desativado
                    //txt60W220V.Text = Info.ILUM_60X220; //Campo desativado
                    txtLedAM.Text = Info.ILUM_LEDAM;
                    txtLedVD.Text = Info.ILUM_LEDVD;
                    txtLedVM.Text = Info.ILUM_LEDVM;
                    txtPedVD.Text = Info.ILUM_PEDVD;
                    txtPedVM.Text = Info.ILUM_PEDVM;
                    //TROCA CONTROLADORES
                    txtFlex12.Text = Info.CONTROL_FLEXIII12F;
                    txtFlex4.Text = Info.CONTROL_FLEXIII4F;
                    txtFlex8.Text = Info.CONTROL_FLEXIII8F;
                    //TROCA MODULOS PLACAS
                    txtMFT.Text = Info.MODULO_MFT;
                    txtMPT.Text = Info.MODULO_MPT;
                    txtMCXFT.Text = Info.MODULO_MCXFT;
                    txtMCX.Text = Info.MODULO_MCX;
                    txtMCP.Text = Info.MODULO_MCP;
                    txtGPS.Text = Info.MODULO_GPS;
                    txtMCP3NT.Text = Info.MODULO_MCP3NT;
                    //USO DE GERADORES
                    txtGerador01.Text = Info.GERADOR01;
                    txtGerador02.Text = Info.GERADOR02;
                    txtGerador03.Text = Info.GERADOR03;
                    txtGerador04.Text = Info.GERADOR04;
                    txtGerador05.Text = Info.GERADOR05;
                    txtGerador06.Text = Info.GERADOR06;
                    txtGerador07.Text = Info.GERADOR07;
                    txtGerador08.Text = Info.GERADOR08;
                    txtGerador09.Text = Info.GERADOR09;
                    #endregion

                    //INFORMAÇÕES
                    txtDataInicial.Text = Info.DTA_CADASTRO;
                    txtDataFinal.Text = Info.DTA_CADASTROFINAL;
                    txtHoraInicial.Text = Info.HRA_CADASTRO;
                    txtHoraFinal.Text = Info.HRA_CADASTROFINAL;
                    txtOBSERVACAO.Text = Info.OBSERVACAO;
                    lblNumCadManut.Text = hfIdRegistro1.Value;
                    ddlEquipe.SelectedItem.Text = (Info.COD_EQUIPE.ToString() == "" ? "SELECIONE" : Info.COD_EQUIPE.ToString());
                    ddlCONDICAO_SEMAFORO.SelectedItem.Text = (Info.CONDICAO_SEMAFORO.ToString() == "" ? "SELECIONE" : Info.CONDICAO_SEMAFORO.ToString());
                    ddlServico.SelectedItem.Text = (Info.SERV_SERVICO.ToString() == "" ? "SELECIONE" : Info.SERV_SERVICO.ToString());
                    ddlCruzamentos.SelectedItem.Value = Info.ID_COD_SEMAFORO.ToString();

                    if (Info.ID_COD_SEMAFORO.ToString() != "")
                    {
                        DataTable dt = new SemaforoManutencaoDAL().Text_ComboCruzam(Info.ID_COD_SEMAFORO.ToString());
                        ddlCruzamentos.SelectedItem.Text = dt.Rows[0]["DESCRICAO"].ToString();
                    }
                    lblNumCadManut.Enabled = false;
                }
            }
        }
        protected void btnLimparPesquisa_Click(object sender, EventArgs e)
        {
            LimparPesquisa();
        }

        private void Pesquisar()
        {
            DataTable dtSemaforica = new SemaforoManutencaoDAL().Pesquisar(txtCadNumManut.Text, txtCadNumCruza.Text, txtDataManut.Text);
            if (dtSemaforica.Rows.Count > 0)
            {
                rptTabelaDados1.DataSource = dtSemaforica;
                rptTabelaDados1.DataBind();

                divSelecionar.Visible = true;
                divVisualizar.Visible = false;
                divBotoes.Visible = false;

                btnPesquisar.Enabled = false;
                btnLimparPesquisa.Visible = true;
                btnAdicionar.Visible = false;
            }
            else
            {
                ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                "swalPadrao('Atenção!', 'Nenhum registro encontrado.', 'warning')", true);
            }
        }
        private void Carrega_Combos()
        {
            ddlCruzamentos.DataSource = null;
            ddlCruzamentos.DataBind();
            ddlCONDICAO_SEMAFORO.DataSource = null;
            ddlCONDICAO_SEMAFORO.DataBind();
            ddlServico.DataSource = null;
            ddlServico.DataBind();
            ddlEquipe.DataSource = null;
            ddlEquipe.DataBind();

            DataTable dtLista1 = new SemaforoManutencaoDAL().Combo_Cruzam();
            ddlCruzamentos.DataSource = dtLista1;
            ddlCruzamentos.DataBind();
            ddlCruzamentos.Items.Insert(0, new ListItem("SELECIONE", "-1"));

            DataTable dtLista2 = new TabelasSemaforoDAL().Pesquisar("2");
            ddlCONDICAO_SEMAFORO.DataSource = dtLista2;
            ddlCONDICAO_SEMAFORO.DataBind();
            ddlCONDICAO_SEMAFORO.Items.Insert(0, new ListItem("SELECIONE", "-1"));

            DataTable dtLista3 = new TabelasSemaforoDAL().Pesquisar("9");
            ddlServico.DataSource = dtLista3;
            ddlServico.DataBind();
            ddlServico.Items.Insert(0, new ListItem("SELECIONE", "-1"));

            DataTable dtLista4 = new TabelasSemaforoDAL().Pesquisar("19");
            ddlEquipe.DataSource = dtLista4;
            ddlEquipe.DataBind();
            ddlEquipe.Items.Insert(0, new ListItem("SELECIONE", "-1"));
        }
        private void LimparCampos()
        {
            Carrega_Combos();
            lblNumCadManut.Text = string.Empty;
            txtDataInicial.Text = string.Empty;
            txtDataFinal.Text = string.Empty;
            txtHoraInicial.Text = string.Empty;
            txtHoraFinal.Text = string.Empty;

            ddlCruzamentos.SelectedItem.Value = "-1";
            ddlEquipe.SelectedItem.Value = "-1";
            ddlCONDICAO_SEMAFORO.SelectedItem.Value = "-1";
            ddlServico.SelectedItem.Value = "-1";

            lblNumCadManut.Enabled = true;

            #region Campos
            //TROCA MATERIAIS DIVERSOS
            txtAbracadeira.Text = string.Empty;
            txtAnteparo.Text = string.Empty;
            txtBotoeiras.Text = string.Empty;
            txtBracoProjetado.Text = string.Empty;
            txtBraquetes.Text = string.Empty;
            txtCaixaPassagem.Text = string.Empty;
            txtCobreFocoVeicular.Text = string.Empty;
            txtCobreFocoPedestre.Text = string.Empty;
            txtColuna101.Text = string.Empty;
            txtColuna114.Text = string.Empty;
            txtDutos100.Text = string.Empty;
            txtFuzivel.Text = string.Empty;
            //txtReceptaculo.Text = string.Empty; //Campo desativado
            //txtRele.Text = string.Empty; //Campo desativado
            txtRoldana.Text = string.Empty;
            txtSuporte101.Text = string.Empty;
            txtSuporte114.Text = string.Empty;
            txtSuporteBasculante.Text = string.Empty;
            //txtTriac.Text = string.Empty; //Campo desativado
            //TROCA CABOS
            txtTroca2x1mm.Text = string.Empty;
            txtTroca2x25mm.Text = string.Empty;
            txtTroca2x4mm.Text = string.Empty;
            txtTroca4x15mm.Text = string.Empty;
            txtTrocaFlat.Text = string.Empty;
            txtTrocaRepFio.Text = string.Empty;
            //SERVICOS
            txtLigacSemafNovo.Text = string.Empty;
            txtRepBraco.Text = string.Empty;
            txtRepCaixaPass.Text = string.Empty;
            txtRepColuna101.Text = string.Empty;
            txtRepColuna114.Text = string.Empty;
            txtRepFocPed.Text = string.Empty;
            txtRepFocProj.Text = string.Empty;
            txtRepFocRepet.Text = string.Empty;
            txtRepRepro.Text = string.Empty;
            txtRepCont.Text = string.Empty;
            txtRepReset.Text = string.Empty;
            txtRepSinc.Text = string.Empty;
            //TROCA GRUPO FOCAL
            txtFocoPed.Text = string.Empty;
            txtFocoProj.Text = string.Empty;
            txtFocoRepet.Text = string.Empty;
            //TROCA ILUMINACAO
            //txt100W127V.Text = string.Empty; //Campo desativado
            //txt100W220V.Text = string.Empty; //Campo desativado
            //txt50W12V.Text = string.Empty; //Campo desativado
            //txt60W127V.Text = string.Empty; //Campo desativado
            //txt60W220V.Text = string.Empty; //Campo desativado
            txtLedAM.Text = string.Empty;
            txtLedVD.Text = string.Empty;
            txtLedVM.Text = string.Empty;
            txtPedVD.Text = string.Empty;
            txtPedVM.Text = string.Empty;
            //TROCA CONTROLADORES
            txtFlex12.Text = string.Empty;
            txtFlex4.Text = string.Empty;
            txtFlex8.Text = string.Empty;
            //TROCA MODULOS PLACAS
            txtMCP.Text = string.Empty;
            txtMCX.Text = string.Empty;
            txtMCXFT.Text = string.Empty;
            txtMFT.Text = string.Empty;
            txtMPT.Text = string.Empty;
            txtGPS.Text = string.Empty;
            txtMCP3NT.Text = string.Empty;
            //USO DE GERADORES
            txtGerador01.Text = string.Empty;
            txtGerador02.Text = string.Empty;
            txtGerador03.Text = string.Empty;
            txtGerador04.Text = string.Empty;
            txtGerador05.Text = string.Empty;
            txtGerador06.Text = string.Empty;
            txtGerador07.Text = string.Empty;
            txtGerador08.Text = string.Empty;
            txtGerador09.Text = string.Empty;
            #endregion

            txtOBSERVACAO.Text = string.Empty;

            //foreach (ListItem li in ddlServico.Items)
            //    li.Selected = false;

            btnLimparPesquisa.Visible = false;
            divBotoes.Visible = false;
            divVisualizar.Visible = false;
            divPesquisar.Visible = true;
            btnPesquisar.Visible = true;
            btnAdicionar.Visible = true;
            txtTitulo.Text = "Manutenção Semafórica";
            LimparPesquisa();
            HabilitaDesabilitaCampos(true);
        }
        public bool ValidaCampos()
        {
            //Valida campos
            if(ddlCruzamentos.SelectedItem.Value == "")
            {
                ClientScript.RegisterClientScriptBlock(GetType(), "Alert",
                "swalPadrao('Atenção!', 'O cruzamento deve ser informado.', 'warning')", true);
                return false;
            }
            //Valida Datas
            if (txtDataInicial.Text == "")
            {
                ClientScript.RegisterClientScriptBlock(GetType(), "Alert",
                "swalPadrao('Atenção!', 'A data inicial deve ser informada.', 'warning')", true);
                return false;
            }
            if (txtDataInicial.Text.Length != 10)
            {
                ClientScript.RegisterClientScriptBlock(GetType(), "alert",
               "swalPadrao('Atenção!', 'O campo data deve ter o formato DD/MM/AAAA. Exemplo: 01/01/2017', 'warning')", true);
                return false;
            }
            if (!DateTime.TryParse(txtDataInicial.Text, out DateTime time1))
            {
                ClientScript.RegisterClientScriptBlock(GetType(), "alert",
               "swalPadrao('Atenção!', 'Data inválida.', 'warning')", true);
                return false;
            }
            if (txtDataFinal.Text == "")
            {
                ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                "swalPadrao('Atenção!', 'A data final deve ser informada.', 'warning')", true);
                return false;
            }
            if (txtDataFinal.Text.Length != 10)
            {
                ClientScript.RegisterClientScriptBlock(GetType(), "alert",
               "swalPadrao('Atenção!', 'O campo data deve ter o formato DD/MM/AAAA. Exemplo: 01/01/2017', 'warning')", true);
                return false;
            }
            if (!DateTime.TryParse(txtDataFinal.Text, out DateTime time2))
            {
                ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                "swalPadrao('Atenção!', 'Data inválida.', 'warning')", true);
                return false;
            }
            if (DateTime.Compare(Convert.ToDateTime(txtDataInicial.Text), Convert.ToDateTime(txtDataFinal.Text)) > 0)
            {
                ClientScript.RegisterClientScriptBlock(GetType(), "alert",
               "swalPadrao('Atenção!', 'A data inicial não pode ser posterior a data final.', 'warning')", true);
                return false;
            }
            return true;
        }
        private void Deletar()
        {
            new SemaforoManutencaoDAL().Excluir(lblNumCadManut.Text);
            ClientScript.RegisterClientScriptBlock(GetType(), "alert",
            "swalPadrao('Sucesso!', 'Exclusão efetuada com sucesso', 'success')", true);
            LimparCampos();
        }
        private void NaoDeletou()
        {
            ClientScript.RegisterClientScriptBlock(GetType(), "alert",
            "swalPadrao('Cancelado', 'Seu item está seguro :)', 'info');", true);
            txtTitulo.Text = "Manutenção Semafórica";
            LimparCampos();
        }       
        private void LimparPesquisa()
        {
            txtCadNumManut.Text = string.Empty;
            txtCadNumCruza.Text = string.Empty;
            txtDataManut.Text = string.Empty;

            rptTabelaDados1.DataSource = null;
            rptTabelaDados1.DataBind();

            divSelecionar.Visible = false;
            btnPesquisar.Enabled = true;
            btnAdicionar.Visible = true;
            btnLimparPesquisa.Visible = false;
        }
        private void HabilitaDesabilitaCampos(bool bln)
        {
            ddlCruzamentos.Enabled = bln;
            txtDataInicial.Enabled = bln;
            txtDataFinal.Enabled = bln;
            txtHoraInicial.Enabled = bln;
            txtHoraFinal.Enabled = bln;
            ddlEquipe.Enabled = bln;
            ddlCONDICAO_SEMAFORO.Enabled = bln;
            ddlServico.Enabled = bln;

            #region Campos
            //TROCA MATERIAIS DIVERSOS
            txtAbracadeira.Enabled = bln;
            txtAnteparo.Enabled = bln;
            txtBotoeiras.Enabled = bln;
            txtBracoProjetado.Enabled = bln;
            txtBraquetes.Enabled = bln;
            txtCaixaPassagem.Enabled = bln;
            txtCobreFocoVeicular.Enabled = bln;
            txtCobreFocoPedestre.Enabled = bln;
            txtColuna101.Enabled = bln;
            txtColuna114.Enabled = bln;
            txtDutos100.Enabled = bln;
            txtFuzivel.Enabled = bln;
            //txtReceptaculo.Enabled = bln; //Campo desativado
            //txtRele.Enabled = bln; //Campo desativado
            txtRoldana.Enabled = bln;
            txtSuporte101.Enabled = bln;
            txtSuporte114.Enabled = bln;
            txtSuporteBasculante.Enabled = bln;
            //txtTriac.Enabled = bln; //Campo desativado
            //TROCA CABOS
            txtTroca2x1mm.Enabled = bln;
            txtTroca2x25mm.Enabled = bln;
            txtTroca2x4mm.Enabled = bln;
            txtTroca4x15mm.Enabled = bln;
            txtTrocaFlat.Enabled = bln;
            txtTrocaRepFio.Enabled = bln;
            //SERVICOS
            txtLigacSemafNovo.Enabled = bln;
            txtRepBraco.Enabled = bln;
            txtRepCaixaPass.Enabled = bln;
            txtRepColuna101.Enabled = bln;
            txtRepColuna114.Enabled = bln;
            txtRepFocPed.Enabled = bln;
            txtRepFocProj.Enabled = bln;
            txtRepFocRepet.Enabled = bln;
            txtRepRepro.Enabled = bln;
            txtRepCont.Enabled = bln;
            txtRepReset.Enabled = bln;
            txtRepSinc.Enabled = bln;
            //TROCA GRUPO FOCAL
            txtFocoPed.Enabled = bln;
            txtFocoProj.Enabled = bln;
            txtFocoRepet.Enabled = bln;
            //TROCA ILUMINACAO
            //txt100W127V.Enabled = bln; //Campo desativado
            //txt100W220V.Enabled = bln; //Campo desativado
            //txt50W12V.Enabled = bln; //Campo desativado
            //txt60W127V.Enabled = bln; //Campo desativado
            //txt60W220V.Enabled = bln; //Campo desativado
            txtLedAM.Enabled = bln;
            txtLedVD.Enabled = bln;
            txtLedVM.Enabled = bln;
            txtPedVD.Enabled = bln;
            txtPedVM.Enabled = bln;
            //TROCA CONTROLADORES
            txtFlex12.Enabled = bln;
            txtFlex4.Enabled = bln;
            txtFlex8.Enabled = bln;
            //TROCA MODULOS PLACAS
            txtMCP.Enabled = bln;
            txtMCX.Enabled = bln;
            txtMCXFT.Enabled = bln;
            txtMFT.Enabled = bln;
            txtMPT.Enabled = bln;
            txtGPS.Enabled = bln;
            txtMCP3NT.Enabled = bln;
            //USO DE GERADORES
            txtGerador01.Enabled = bln;
            txtGerador02.Enabled = bln;
            txtGerador03.Enabled = bln;
            txtGerador04.Enabled = bln;
            txtGerador05.Enabled = bln;
            txtGerador06.Enabled = bln;
            txtGerador07.Enabled = bln;
            txtGerador08.Enabled = bln;
            txtGerador09.Enabled = bln;
            #endregion

            txtOBSERVACAO.Enabled = bln;
        }
    }
}