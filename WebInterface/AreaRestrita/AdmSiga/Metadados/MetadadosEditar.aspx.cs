using PortalSiga.Model.AreaRestrita.Metadados;
using PortalSiga.OracleDAL.AreaRestrita.Metadados;
using PortalSiga.WebControls;
using System;
using System.Data;
using System.Drawing;
using System.Web.UI.WebControls;

namespace WebInterface.AreaRestrita.AdmSiga.Metadados
{
    public partial class MetadadosEditar : PageBase
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            // Define qual permissão é necessária para acessar essa página
            PermissaoNecessaria = "AdminSiga";
            //Botão Voltar
            BotaoVoltar.Click += BotaoVoltar_Click;

            if (!IsPostBack)
            {
                CarregaCombos();
                txtID.Text = Request.QueryString.Get("pID");
                txtTipo.Text = Request.QueryString.Get("pTipo");
                txtPagTema.Text = Request.QueryString.Get("pPagTema");
                txtPagCamada.Text = Request.QueryString.Get("pPagCamada");
                txtpPagResponsavel.Text = Request.QueryString.Get("pPagResponsavel");
                txtpPagPalavraChave.Text = Request.QueryString.Get("pPagPalavraChave");
                txtpPagSituacao.Text = Request.QueryString.Get("pPagSituacao");
                txtPagInde.Text = Request.QueryString.Get("pPagInde");

                switch (txtTipo.Text)
                {
                    case "Adicionar":
                        btnAcao.Text = "Adicionar";
                        lblTitulo.Text = "Adicionar Metadados";
                        ddlTema.Enabled = true;
                        ddlCamada.Enabled = false;
                        divNovoAdicionar.Visible = true;
                        btnCopiaCola.Enabled = false;
                        #region Valores iniciais
                        CalendarExtender1.SelectedDate = Convert.ToDateTime(DateTime.Today);
                        ddlStatusMetadado.SelectedIndex = ddlStatusMetadado.Items.IndexOf(ddlStatusMetadado.Items.FindByText("Novo"));
                        ddlRespFuncao.SelectedIndex = ddlRespFuncao.Items.IndexOf(ddlRespFuncao.Items.FindByText("Autor"));
                        ddlPalavraChaveTipo.SelectedIndex = ddlPalavraChaveTipo.Items.IndexOf(ddlPalavraChaveTipo.Items.FindByText("Temática"));
                        ddlCDGTipoRepresEspacial.SelectedIndex = ddlCDGTipoRepresEspacial.Items.IndexOf(ddlCDGTipoRepresEspacial.Items.FindByText("Vetorial"));
                        ddlCDGIdioma.SelectedIndex = ddlCDGIdioma.Items.IndexOf(ddlCDGIdioma.Items.FindByText("pt"));
                        ddlCDGNormaCodifCaract.SelectedIndex = ddlCDGNormaCodifCaract.Items.IndexOf(ddlCDGNormaCodifCaract.Items.FindByText("utf8"));
                        ddlDistribNomeFormato.SelectedIndex = ddlDistribNomeFormato.Items.IndexOf(ddlDistribNomeFormato.Items.FindByText("Shapefile SHP"));
                        ddlMetametaFuncao.SelectedIndex = ddlMetametaFuncao.Items.IndexOf(ddlMetametaFuncao.Items.FindByText("Contato"));
                        txtRespOrganiz.Text = "PREFEITURA DE SANTO ANDRÉ";
                        txtRespTelefone.Text = "(11) 4433-0111";
                        txtRespEndereco.Text = "Praça IV Centenário, s/n";
                        txtRespCidade.Text = "Santo André";
                        txtRespUf.Text = "SP";
                        txtRespCep.Text = "09015-080";
                        txtRespPais.Text = "Brasil";
                        txtCDGEscala.Text = "1:40.000";
                        txtExtLatLimNorte.Text = "7.388.571";
                        txtExtLongLimLeste.Text = "369.724";
                        txtExtLatLimSul.Text = "7.365.451";
                        txtExtLongLimOeste.Text = "340.152";
                        txtDistribVersaoFormato.Text = "NÃO SE APLICA";
                        txtDistribUrl.Text = "https://siga.santoandre.sp.gov.br/";
                        txtSistCoordProjecao.Text = "UTM 23S";
                        txtSistCoordElipsoide.Text = "GRS80";
                        txtSistCoordDatum.Text = "SIRGAS2000";
                        txtSistCoordCodIdent.Text = "EPSG 31983";
                        txtMetametaSetorOrganiz.Text = "PREFEITURA DE SANTO ANDRÉ";
                        txtMetametaTelefone.Text = "(11) 4433-0111";
                        txtMetametaEndereco.Text = "Praça IV Centenário, s/n";
                        txtMetametaCidade.Text = "Santo André";
                        txtMetametaAreaAdmin.Text = "SP";
                        txtMetametaCep.Text = "09015-080";
                        txtMetametaPais.Text = "Brasil";
                        txtMetametaDesigNorma.Text = "ISO 19115:2003/19139 - Perfil MGB";
                        txtMetametaVersaoNorma.Text = "2003 (norma); 2009 (perfil)";
                        #endregion
                        break;
                    case "Ver":
                        btnAcao.Visible = false;
                        btnAcao.Text = "Ver";
                        lblTitulo.Text = "Ver Metadados";
                        CarregarCampos();
                        DesabilitaCampos();
                        btnAcao.Visible = false;
                        divNovoAdicionar.Visible = false;
                        break;
                    case "Editar":
                        btnAcao.Text = "Atualizar";
                        lblTitulo.Text = "Atualizar Metadados";
                        CarregarCampos();
                        ddlTema.Enabled = true;
                        ddlCamada.Enabled = false;
                        divNovoAdicionar.Visible = false;
                        break;
                    case "Excluir":
                        btnAcao.Text = "Excluir";
                        lblTitulo.Text = "Excluir Metadados";
                        CarregarCampos();
                        DesabilitaCampos();
                        divNovoAdicionar.Visible = false;
                        break;
                }
            }
        }
        protected void BotaoVoltar_Click(object sender, EventArgs e)
        {
            Response.Redirect("~/AreaRestrita/AdmSiga/Metadados/MetadadosListar.aspx?pPagTema=" + txtPagTema.Text
                + "&pPagCamada=" + txtPagCamada.Text
                + "&pPagResponsavel=" + txtpPagResponsavel.Text
                + "&pPagPalavraChave=" + txtpPagPalavraChave.Text
                + "&pPagSituacao=" + txtpPagSituacao.Text
                + "&pPagInde=" + txtPagInde.Text);
        }
        private void DesabilitaCampos()
        {
            ddlTema.Enabled = false;
            ddlTema.BackColor = ColorTranslator.FromHtml("#F0F0F0");
            ddlCamada.Enabled = false;
            ddlCamada.BackColor = ColorTranslator.FromHtml("#F0F0F0");
            ddlStatusMetadado.Enabled = false;
            ddlStatusMetadado.BackColor = ColorTranslator.FromHtml("#F0F0F0");
            txtCitacaoTitulo.Enabled = false;
            txtCitacaoTitulo.ForeColor = ColorTranslator.FromHtml("#959595");
            txtCitacaoData.Enabled = false;
            txtCitacaoData.ForeColor = ColorTranslator.FromHtml("#959595");
            ddlCitacaoTipoData.Enabled = false;
            ddlCitacaoTipoData.BackColor = ColorTranslator.FromHtml("#F0F0F0");
            txtCitacaoResumo.Enabled = false;
            txtCitacaoResumo.ForeColor = ColorTranslator.FromHtml("#959595");
            ddlCitacaoStatus.Enabled = false;
            ddlCitacaoStatus.BackColor = ColorTranslator.FromHtml("#F0F0F0");
            txtRespNome.Enabled = false;
            txtRespNome.ForeColor = ColorTranslator.FromHtml("#959595");
            txtRespEmail.Enabled = false;
            txtRespEmail.ForeColor = ColorTranslator.FromHtml("#959595");
            ddlRespFuncao.Enabled = false;
            ddlRespFuncao.BackColor = ColorTranslator.FromHtml("#F0F0F0");
            txtRespOrganiz.Enabled = false;
            txtRespOrganiz.ForeColor = ColorTranslator.FromHtml("#959595");
            txtRespTelefone.Enabled = false;
            txtRespTelefone.ForeColor = ColorTranslator.FromHtml("#959595");
            txtRespEndereco.Enabled = false;
            txtRespEndereco.ForeColor = ColorTranslator.FromHtml("#959595");
            txtRespCidade.Enabled = false;
            txtRespCidade.ForeColor = ColorTranslator.FromHtml("#959595");
            txtRespUf.Enabled = false;
            txtRespUf.ForeColor = ColorTranslator.FromHtml("#959595");
            txtRespCep.Enabled = false;
            txtRespCep.ForeColor = ColorTranslator.FromHtml("#959595");
            txtRespPais.Enabled = false;
            txtRespPais.ForeColor = ColorTranslator.FromHtml("#959595");
            ddlPalavraChaveTipo.Enabled = false;
            ddlPalavraChaveTipo.BackColor = ColorTranslator.FromHtml("#F0F0F0");
            txtPalavraChaveDesc.Enabled = false;
            txtPalavraChaveDesc.ForeColor = ColorTranslator.FromHtml("#959595");
            ddlCDGTipoRepresEspacial.Enabled = false;
            ddlCDGTipoRepresEspacial.BackColor = ColorTranslator.FromHtml("#F0F0F0");
            txtCDGEscala.Enabled = false;
            txtCDGEscala.ForeColor = ColorTranslator.FromHtml("#959595");
            ddlCDGIdioma.Enabled = false;
            ddlCDGIdioma.BackColor = ColorTranslator.FromHtml("#F0F0F0");
            ddlCDGNormaCodifCaract.Enabled = false;
            ddlCDGNormaCodifCaract.BackColor = ColorTranslator.FromHtml("#F0F0F0");
            ddlCDGCategTematica.Enabled = false;
            ddlCDGCategTematica.BackColor = ColorTranslator.FromHtml("#F0F0F0");
            txtExtLatLimNorte.Enabled = false;
            txtExtLatLimNorte.ForeColor = ColorTranslator.FromHtml("#959595");
            txtExtLatLimSul.Enabled = false;
            txtExtLatLimSul.ForeColor = ColorTranslator.FromHtml("#959595");
            txtExtLongLimLeste.Enabled = false;
            txtExtLongLimLeste.ForeColor = ColorTranslator.FromHtml("#959595");
            txtExtLongLimOeste.Enabled = false;
            txtExtLongLimOeste.ForeColor = ColorTranslator.FromHtml("#959595");
            txtQualidadeDeclaracao.Enabled = false;
            txtQualidadeDeclaracao.ForeColor = ColorTranslator.FromHtml("#959595");
            ddlManutFrequencia.Enabled = false;
            ddlManutFrequencia.BackColor = ColorTranslator.FromHtml("#F0F0F0");
            ddlDistribNomeFormato.Enabled = false;
            ddlDistribNomeFormato.BackColor = ColorTranslator.FromHtml("#F0F0F0");
            txtDistribVersaoFormato.Enabled = false;
            txtDistribVersaoFormato.ForeColor = ColorTranslator.FromHtml("#959595");
            txtDistribUrl.Enabled = false;
            txtDistribUrl.ForeColor = ColorTranslator.FromHtml("#959595");
            txtSistCoordProjecao.Enabled = false;
            txtSistCoordProjecao.ForeColor = ColorTranslator.FromHtml("#959595");
            txtSistCoordElipsoide.Enabled = false;
            txtSistCoordElipsoide.ForeColor = ColorTranslator.FromHtml("#959595");
            txtSistCoordDatum.Enabled = false;
            txtSistCoordDatum.ForeColor = ColorTranslator.FromHtml("#959595");
            txtSistCoordCodIdent.Enabled = false;
            txtSistCoordCodIdent.ForeColor = ColorTranslator.FromHtml("#959595");
            txtMetametaNome.Enabled = false;
            txtMetametaNome.ForeColor = ColorTranslator.FromHtml("#959595");
            txtMetametaEmail.Enabled = false;
            txtMetametaEmail.ForeColor = ColorTranslator.FromHtml("#959595");
            ddlMetametaFuncao.Enabled = false;
            ddlMetametaFuncao.BackColor = ColorTranslator.FromHtml("#F0F0F0");
            txtMetametaSetorOrganiz.Enabled = false;
            txtMetametaSetorOrganiz.ForeColor = ColorTranslator.FromHtml("#959595");
            txtMetametaTelefone.Enabled = false;
            txtMetametaTelefone.ForeColor = ColorTranslator.FromHtml("#959595");
            txtMetametaEndereco.Enabled = false;
            txtMetametaEndereco.ForeColor = ColorTranslator.FromHtml("#959595");
            txtMetametaCidade.Enabled = false;
            txtMetametaCidade.ForeColor = ColorTranslator.FromHtml("#959595");
            txtMetametaAreaAdmin.Enabled = false;
            txtMetametaAreaAdmin.ForeColor = ColorTranslator.FromHtml("#959595");
            txtMetametaCep.Enabled = false;
            txtMetametaCep.ForeColor = ColorTranslator.FromHtml("#959595");
            txtMetametaPais.Enabled = false;
            txtMetametaPais.ForeColor = ColorTranslator.FromHtml("#959595");
            txtMetametaDesigNorma.Enabled = false;
            txtMetametaDesigNorma.ForeColor = ColorTranslator.FromHtml("#959595");
            txtMetametaVersaoNorma.Enabled = false;
            txtMetametaVersaoNorma.ForeColor = ColorTranslator.FromHtml("#959595");
            txtMetametaData.Enabled = false;
            txtMetametaData.ForeColor = ColorTranslator.FromHtml("#959595");
            txtMetametaIdentificador.Enabled = false;
            txtMetametaIdentificador.ForeColor = ColorTranslator.FromHtml("#959595");
            ddlView.Enabled = false;
            ddlView.BackColor = ColorTranslator.FromHtml("#F0F0F0");
            ddlTabela.Enabled = false;
            ddlTabela.BackColor = ColorTranslator.FromHtml("#F0F0F0");
            txtNomePagValida.Enabled = false;
            txtNomePagValida.ForeColor = ColorTranslator.FromHtml("#959595");
            ddlDisponivel.Enabled = false;
            ddlDisponivel.BackColor = ColorTranslator.FromHtml("#F0F0F0");
            ddlInde.Enabled = false;
            ddlInde.BackColor = ColorTranslator.FromHtml("#F0F0F0");
        }
        private void CarregarCampos()
        {
            MetadadoInfo info = new MetadadoDAL().SelecionaMetadadoCompleto(txtID.Text);

            ddlTema.SelectedIndex = ddlTema.Items.IndexOf(ddlTema.Items.FindByValue(info.IdTema));

            DataTable dt = new CamadasDAL().ListarCamadasTema(ddlTema.SelectedItem.Value);
            ddlCamada.DataSource = dt;
            ddlCamada.DataBind();
            ddlCamada.Items.Insert(0, new ListItem("Selecione", ""));

            ddlCamada.SelectedIndex = ddlCamada.Items.IndexOf(ddlCamada.Items.FindByValue(info.IdCamada));
            ddlCamada.Enabled = true;

            ddlStatusMetadado.SelectedIndex = ddlStatusMetadado.Items.IndexOf(ddlStatusMetadado.Items.FindByValue(info.IdStatusVisual));
            txtCitacaoTitulo.Text = info.CitTitulo;
            txtCitacaoData.Text = info.CitData;
            ddlCitacaoTipoData.SelectedIndex = ddlCitacaoTipoData.Items.IndexOf(ddlCitacaoTipoData.Items.FindByValue(info.CitIdTpoData));
            txtCitacaoResumo.Text = info.CitResumo;
            ddlCitacaoStatus.SelectedIndex = ddlCitacaoStatus.Items.IndexOf(ddlCitacaoStatus.Items.FindByValue(info.CidIdStatus));
            txtRespNome.Text = info.RespNome;
            txtRespEmail.Text = info.RespEmail;
            ddlRespFuncao.SelectedIndex = ddlRespFuncao.Items.IndexOf(ddlRespFuncao.Items.FindByValue(info.RespIdFuncao));
            txtRespOrganiz.Text = info.RespOrganiz;
            txtRespTelefone.Text = info.RespTelefone;
            txtRespEndereco.Text = info.RespEndereco;
            txtRespCidade.Text = info.RespCidade;
            txtRespUf.Text = info.RespAreaAdm;
            txtRespCep.Text = info.RespCep;
            txtRespPais.Text = info.RespPais;
            ddlPalavraChaveTipo.SelectedIndex = ddlPalavraChaveTipo.Items.IndexOf(ddlPalavraChaveTipo.Items.FindByValue(info.PalIdTpo));
            txtPalavraChaveDesc.Text = info.PalPalChave;
            ddlCDGTipoRepresEspacial.SelectedIndex = ddlCDGTipoRepresEspacial.Items.IndexOf(ddlCDGTipoRepresEspacial.Items.FindByValue(info.CdgIdRepEspacial));
            txtCDGEscala.Text = info.CdgEscalaEquiv;
            ddlCDGIdioma.SelectedIndex = ddlCDGIdioma.Items.IndexOf(ddlCDGIdioma.Items.FindByValue(info.CdgIdIdioma));
            ddlCDGNormaCodifCaract.SelectedIndex = ddlCDGNormaCodifCaract.Items.IndexOf(ddlCDGNormaCodifCaract.Items.FindByValue(info.CdgIdCodif));
            ddlCDGCategTematica.SelectedIndex = ddlCDGCategTematica.Items.IndexOf(ddlCDGCategTematica.Items.FindByValue(info.CdgIdCatTema));
            txtExtLatLimNorte.Text = info.ExLatNorte;
            txtExtLatLimSul.Text = info.ExLatSul;
            txtExtLongLimLeste.Text = info.ExLonLeste;
            txtExtLongLimOeste.Text = info.ExLonOeste;
            txtQualidadeDeclaracao.Text = info.QualDeclar;
            ddlManutFrequencia.SelectedIndex = ddlManutFrequencia.Items.IndexOf(ddlManutFrequencia.Items.FindByValue(info.ManutFreq));
            ddlDistribNomeFormato.SelectedIndex = ddlDistribNomeFormato.Items.IndexOf(ddlDistribNomeFormato.Items.FindByValue(info.IdDisNomFormato));
            txtDistribVersaoFormato.Text = info.DisVerFormato;
            txtDistribUrl.Text = info.DisUrl;
            txtSistCoordProjecao.Text = info.SisRefProj;
            txtSistCoordElipsoide.Text = info.SisRefElip;
            txtSistCoordDatum.Text = info.SisRefDatum;
            txtSistCoordCodIdent.Text = info.SisRefIdent;
            txtMetametaNome.Text = info.MMetaNome;
            txtMetametaEmail.Text = info.MMetaEmail;
            ddlMetametaFuncao.SelectedIndex = ddlMetametaFuncao.Items.IndexOf(ddlMetametaFuncao.Items.FindByValue(info.MMetaIdFuncao));
            txtMetametaSetorOrganiz.Text = info.MMetaOraniz;
            txtMetametaTelefone.Text = info.MMetaTelefone;
            txtMetametaEndereco.Text = info.MMetaEndereco;
            txtMetametaCidade.Text = info.MMetaCidade;
            txtMetametaAreaAdmin.Text = info.MMetaAreaAdm;
            txtMetametaCep.Text = info.MMetaCep;
            txtMetametaPais.Text = info.MMetaPais;
            txtMetametaDesigNorma.Text = info.MMetaNormaPerfil;
            txtMetametaVersaoNorma.Text = info.MMetaVersaoNorma;
            txtMetametaData.Text = info.MMetaDataMeta;
            txtMetametaIdentificador.Text = info.MMetaIdentificador;
            ddlView.SelectedIndex = ddlView.Items.IndexOf(ddlView.Items.FindByText(info.MetaView));
            ddlTabela.SelectedIndex = ddlTabela.Items.IndexOf(ddlTabela.Items.FindByText(info.MetaTabela));
            txtNomePagValida.Text = info.MMetaNomePagValida;
            ddlDisponivel.SelectedIndex = ddlDisponivel.Items.IndexOf(ddlDisponivel.Items.FindByValue(info.DispDownload));
            ddlInde.SelectedIndex = ddlInde.Items.IndexOf(ddlInde.Items.FindByValue(info.DispInde));
        }
        private void CarregaCombos()
        {
            DataTable dt = new TemaDAL().ComboTema();
            ddlTemaCopia.DataSource = dt;
            ddlTemaCopia.DataBind();
            ddlTemaCopia.Items.Insert(0, new ListItem("Selecione", ""));

            dt = new TemaDAL().ComboTema();
            ddlTemaCopia.DataSource = dt;
            ddlTemaCopia.DataBind();
            ddlTemaCopia.Items.Insert(0, new ListItem("Selecione", ""));

            dt = new TemaDAL().ComboTema();
            ddlTema.DataSource = dt;
            ddlTema.DataBind();
            ddlTema.Items.Insert(0, new ListItem("Selecione", ""));

            dt = new StatusVisualDAL().ComboStatusVisual();
            ddlStatusMetadado.DataSource = dt;
            ddlStatusMetadado.DataBind();
            ddlStatusMetadado.Items.Insert(0, new ListItem("Selecione", ""));

            dt = new TipoDataDAL().ComboTipoData();
            ddlCitacaoTipoData.DataSource = dt;
            ddlCitacaoTipoData.DataBind();
            ddlCitacaoTipoData.Items.Insert(0, new ListItem("Selecione", ""));

            dt = new StatusMetadadoDAL().ComboStatusMetadado();
            ddlCitacaoStatus.DataSource = dt;
            ddlCitacaoStatus.DataBind();
            ddlCitacaoStatus.Items.Insert(0, new ListItem("Selecione", ""));

            dt = new FuncaoResponsavelDAL().ComboFuncaoResp();
            ddlRespFuncao.DataSource = dt;
            ddlRespFuncao.DataBind();
            ddlRespFuncao.Items.Insert(0, new ListItem("Selecione", ""));

            dt = new PalavraChaveDAL().ComboTipoPalavra();
            ddlPalavraChaveTipo.DataSource = dt;
            ddlPalavraChaveTipo.DataBind();
            ddlPalavraChaveTipo.Items.Insert(0, new ListItem("Selecione", ""));

            dt = new RepresentacaoEspacialDAL().ComboTipoRepresEspac();
            ddlCDGTipoRepresEspacial.DataSource = dt;
            ddlCDGTipoRepresEspacial.DataBind();
            ddlCDGTipoRepresEspacial.Items.Insert(0, new ListItem("Selecione", ""));

            dt = new IdiomaMetadadoDAL().ComboIdioma();
            ddlCDGIdioma.DataSource = dt;
            ddlCDGIdioma.DataBind();
            ddlCDGIdioma.Items.Insert(0, new ListItem("Selecione", ""));

            dt = new CodificacaoCaracteresDAL().ComboCodificacaoCaract();
            ddlCDGNormaCodifCaract.DataSource = dt;
            ddlCDGNormaCodifCaract.DataBind();
            ddlCDGNormaCodifCaract.Items.Insert(0, new ListItem("Selecione", ""));

            dt = new CategoriasTematicasDAL().ComboCategoria();
            ddlCDGCategTematica.DataSource = dt;
            ddlCDGCategTematica.DataBind();
            ddlCDGCategTematica.Items.Insert(0, new ListItem("Selecione", ""));

            dt = new FrequenciaManutencaoDAL().ComboFreqManut();
            ddlManutFrequencia.DataSource = dt;
            ddlManutFrequencia.DataBind();
            ddlManutFrequencia.Items.Insert(0, new ListItem("Selecione", ""));

            dt = new DistribuicaoDAL().ComboNomeFormato();
            ddlDistribNomeFormato.DataSource = dt;
            ddlDistribNomeFormato.DataBind();
            ddlDistribNomeFormato.Items.Insert(0, new ListItem("Selecione", ""));

            dt = new FuncaoResponsavelDAL().ComboFuncaoResp();
            ddlMetametaFuncao.DataSource = dt;
            ddlMetametaFuncao.DataBind();
            ddlMetametaFuncao.Items.Insert(0, new ListItem("Selecione", ""));

            dt = new MetadadoViewDAL().ComboMetaViews();
            ddlView.DataSource = dt;
            ddlView.DataBind();
            ddlView.Items.Insert(0, new ListItem("Selecione", ""));

            dt = new MetadadoViewDAL().ComboMetaTabelas();
            ddlTabela.DataSource = dt;
            ddlTabela.DataBind();
            ddlTabela.Items.Insert(0, new ListItem("Selecione", ""));
        }
        protected void btnAcao_Click(object sender, EventArgs e)
        {
            MetadadoInfo info = new MetadadoInfo();
            #region Dados
            info.IdMetadado = txtID.Text;
            info.IdTema = ddlTema.SelectedItem.Value;
            info.IdCamada =ddlCamada.SelectedItem.Value;
            info.IdStatusVisual =ddlStatusMetadado.SelectedItem.Value;
            info.CitTitulo = txtCitacaoTitulo.Text;
            info.CitData = txtCitacaoData.Text;
            info.CitIdTpoData =ddlCitacaoTipoData.SelectedItem.Value;
            info.CitResumo = txtCitacaoResumo.Text;
            info.CidIdStatus =ddlCitacaoStatus.SelectedItem.Value;
            info.RespNome = txtRespNome.Text;
            info.RespEmail = txtRespEmail.Text;
            info.RespIdFuncao =ddlRespFuncao.SelectedItem.Value;
            info.RespOrganiz = txtRespOrganiz.Text;
            info.RespTelefone = txtRespTelefone.Text;
            info.RespEndereco = txtRespEndereco.Text;
            info.RespCidade = txtRespCidade.Text;
            info.RespAreaAdm = txtRespUf.Text;
            info.RespCep = txtRespCep.Text;
            info.RespPais = txtRespPais.Text;
            info.PalIdTpo =ddlPalavraChaveTipo.SelectedItem.Value;
            info.PalPalChave = txtPalavraChaveDesc.Text;
            info.CdgIdRepEspacial =ddlCDGTipoRepresEspacial.SelectedItem.Value;
            info.CdgEscalaEquiv = txtCDGEscala.Text;
            info.CdgIdIdioma =ddlCDGIdioma.SelectedItem.Value;
            info.CdgIdCodif =ddlCDGNormaCodifCaract.SelectedItem.Value;
            info.CdgIdCatTema =ddlCDGCategTematica.SelectedItem.Value;
            info.ExLatNorte = txtExtLatLimNorte.Text;
            info.ExLatSul = txtExtLatLimSul.Text;
            info.ExLonLeste = txtExtLongLimLeste.Text;
            info.ExLonOeste = txtExtLongLimOeste.Text;
            info.QualDeclar = txtQualidadeDeclaracao.Text;
            info.ManutFreq =ddlManutFrequencia.SelectedItem.Value;
            info.IdDisNomFormato = ddlDistribNomeFormato.SelectedItem.Value;
            info.DisVerFormato = txtDistribVersaoFormato.Text;
            info.DisUrl = txtDistribUrl.Text;
            info.SisRefProj = txtSistCoordProjecao.Text;
            info.SisRefElip = txtSistCoordElipsoide.Text;
            info.SisRefDatum = txtSistCoordDatum.Text;
            info.SisRefIdent = txtSistCoordCodIdent.Text;
            info.MMetaNome = txtMetametaNome.Text;
            info.MMetaEmail = txtMetametaEmail.Text;
            info.MMetaIdFuncao =ddlMetametaFuncao.SelectedItem.Value;
            info.MMetaOraniz = txtMetametaSetorOrganiz.Text;
            info.MMetaTelefone = txtMetametaTelefone.Text;
            info.MMetaEndereco = txtMetametaEndereco.Text;
            info.MMetaCidade = txtMetametaCidade.Text;
            info.MMetaAreaAdm = txtMetametaAreaAdmin.Text;
            info.MMetaCep = txtMetametaCep.Text;
            info.MMetaPais = txtMetametaPais.Text;
            info.MMetaNormaPerfil = txtMetametaDesigNorma.Text;
            info.MMetaVersaoNorma = txtMetametaVersaoNorma.Text;
            info.MMetaDataMeta = txtMetametaData.Text;
            info.MMetaIdentificador = txtMetametaIdentificador.Text;
            info.MetaView = ddlView.SelectedItem.Text;
            info.MetaTabela = ddlTabela.SelectedItem.Text;
            info.MMetaNomePagValida = txtNomePagValida.Text;
            info.DispDownload = ddlDisponivel.SelectedItem.Value;
            info.DispInde = ddlInde.SelectedItem.Value;
            #endregion

            switch (txtTipo.Text)
            {
                case "Adicionar":
                    try
                    {
                        if(Validar())
                        {
                            new MetadadoDAL().IncluirMetadadoCompleto(info);
                            divNovoAdicionar.Visible = false;
                            ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                            "swalPadrao('Sucesso!', 'Inclusão efetuada com sucesso', 'success')", true);
                        }
                    }
                    catch (Exception ex)
                    {
                        ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                        "swalPadrao('Erro!', 'Erro:" + ex.Message + "', 'error')", true);
                        return;
                    }
                    break;
                case "Editar":
                    try
                    {
                        if (Validar())
                        {
                            new MetadadoDAL().AlterarMetadadoCompleto(info);

                            ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                            "swalPadrao('Sucesso!', 'Alteração efetuada com sucesso', 'success')", true);
                        }
                    }
                    catch (Exception ex)
                    {
                        ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                        "swalPadrao('Erro!', 'Erro:" + ex.Message + "', 'error')", true);
                        return;
                    }
                    break;
                case "Excluir":
                    try
                    {
                        new MetadadoDAL().ExcluirMetadadoCompleto(info);
                        ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                        "swalPadrao('Sucesso!', 'Exclusão efetuada com sucesso', 'success')", true);
                    }
                    catch (Exception ex)
                    {
                        ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                        "swalPadrao('Erro!', 'Erro:" + ex.Message + "', 'error')", true);
                        return;
                    }
                    break;
            }
        }
        private bool Validar()
        {
            if(ddlTema.SelectedItem.Value == "")
            {
                ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                "swalPadrao('Atenção!', 'Selecione um tema.', 'warning')", true);
                return false;
            }
            if (ddlCamada.SelectedItem.Value == "")
            {
                ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                "swalPadrao('Atenção!', 'Selecione uma camada.', 'warning')", true);
                return false;
            }
            if (txtCitacaoTitulo.Text.Trim() == "")
            {
                ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                "swalPadrao('Atenção!', 'Informe um Título na Citação.', 'warning')", true);
                return false;
            }
            if (ddlCitacaoTipoData.SelectedItem.Value == "")
            {
                ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                "swalPadrao('Atenção!', 'Informe um tipo de data.', 'warning')", true);
                return false;
            }
            if (ddlCitacaoStatus.SelectedItem.Value == "")
            {
                ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                "swalPadrao('Atenção!', 'Informe o Status da citação.', 'warning')", true);
                return false;
            }
            //if (txtRespNome.Text == "")
            //{
            //    ClientScript.RegisterClientScriptBlock(GetType(), "alert",
            //    "swalPadrao('Atenção!', 'Informe o nome do responsável pela camada.', 'warning')", true);
            //    return false;
            //}
            if (ddlCDGCategTematica.SelectedItem.Value == "")
            {
                ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                "swalPadrao('Atenção!', 'Informe a categoria temática.', 'warning')", true);
                return false;
            }
            if (ddlManutFrequencia.SelectedItem.Value == "")
            {
                ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                "swalPadrao('Atenção!', 'Informe a frequência de manutenção.', 'warning')", true);
                return false;
            }
            return true;
        }
        protected void btnCopiaCola_Click(object sender, EventArgs e)
        {
            txtMetametaNome.Text = txtRespNome.Text;
            txtMetametaEmail.Text = txtRespEmail.Text;
            txtMetametaSetorOrganiz.Text = txtRespOrganiz.Text;
            txtMetametaTelefone.Text = txtRespTelefone.Text;
            txtMetametaEndereco.Text = txtRespEndereco.Text;
            txtMetametaCidade.Text = txtRespCidade.Text;
            txtMetametaAreaAdmin.Text = txtRespUf.Text;
            txtMetametaCep.Text = txtRespCep.Text;
            txtMetametaPais.Text = txtRespPais.Text;
            txtMetametaNome.Focus();
        }
        protected void ddlTema_SelectedIndexChanged(object sender, EventArgs e)
        {
            DataTable dt = new CamadasDAL().ListarCamadasTema(ddlTema.SelectedItem.Value);
            ddlCamada.DataSource = dt;
            ddlCamada.DataBind();
            ddlCamada.Items.Insert(0, new ListItem("Selecione", ""));
            ddlCamada.Enabled = true;
        }
        protected void ddlCamada_SelectedIndexChanged(object sender, EventArgs e)
        {
            DataTable dt = new CamadasDAL().ExisteTemaCamada(ddlTema.SelectedItem.Value, ddlCamada.SelectedItem.Value);
            if (Convert.ToInt32(dt.Rows[0]["TOTAL"]) > 0)
            {
                ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                "swalPadrao('Atenção!', 'Já existe metadados para este tema e camada.', 'warning')", true);
            }
        }
        protected void ddlTemaCopia_SelectedIndexChanged(object sender, EventArgs e)
        {
            DataTable dt = new CamadasDAL().ListarCamadasTema(ddlTemaCopia.SelectedItem.Value);
            ddlCamadaCopia.DataSource = dt;
            ddlCamadaCopia.DataBind();
            ddlCamadaCopia.Items.Insert(0, new ListItem("Selecione", ""));
            ddlCamadaCopia.Enabled = true;
        }
        protected void ddlCamadaCopia_SelectedIndexChanged(object sender, EventArgs e)
        {
            btnCopiarTemaCamada.Enabled = true;
        }
        protected void btnCopiarTemaCamada_Click(object sender, EventArgs e)
        {
            DataTable dt = new MetadadoDAL().ListaMetadado(ddlTemaCopia.SelectedItem.Value, ddlCamadaCopia.SelectedItem.Value, "", "", "", "");
            if(dt.Rows.Count > 0)
            {
                txtID.Text = dt.Rows[0]["ID"].ToString();

                MetadadoInfo info = new MetadadoDAL().SelecionaMetadadoCompleto(txtID.Text);

                txtCitacaoTitulo.Text = info.CitTitulo;
                txtCitacaoData.Text = info.CitData;
                ddlCitacaoTipoData.SelectedIndex = ddlCitacaoTipoData.Items.IndexOf(ddlCitacaoTipoData.Items.FindByValue(info.CitIdTpoData));
                txtCitacaoResumo.Text = info.CitResumo;
                ddlCitacaoStatus.SelectedIndex = ddlCitacaoStatus.Items.IndexOf(ddlCitacaoStatus.Items.FindByValue(info.CidIdStatus));
                txtRespNome.Text = info.RespNome;
                txtRespEmail.Text = info.RespEmail;
                ddlRespFuncao.SelectedIndex = ddlRespFuncao.Items.IndexOf(ddlRespFuncao.Items.FindByValue(info.RespIdFuncao));
                txtRespOrganiz.Text = info.RespOrganiz;
                txtRespTelefone.Text = info.RespTelefone;
                txtRespEndereco.Text = info.RespEndereco;
                txtRespCidade.Text = info.RespCidade;
                txtRespUf.Text = info.RespAreaAdm;
                txtRespCep.Text = info.RespCep;
                txtRespPais.Text = info.RespPais;
                ddlPalavraChaveTipo.SelectedIndex = ddlPalavraChaveTipo.Items.IndexOf(ddlPalavraChaveTipo.Items.FindByValue(info.PalIdTpo));
                txtPalavraChaveDesc.Text = info.PalPalChave;
                ddlCDGTipoRepresEspacial.SelectedIndex = ddlCDGTipoRepresEspacial.Items.IndexOf(ddlCDGTipoRepresEspacial.Items.FindByValue(info.CdgIdRepEspacial));
                txtCDGEscala.Text = info.CdgEscalaEquiv;
                ddlCDGIdioma.SelectedIndex = ddlCDGIdioma.Items.IndexOf(ddlCDGIdioma.Items.FindByValue(info.CdgIdIdioma));
                ddlCDGNormaCodifCaract.SelectedIndex = ddlCDGNormaCodifCaract.Items.IndexOf(ddlCDGNormaCodifCaract.Items.FindByValue(info.CdgIdCodif));
                ddlCDGCategTematica.SelectedIndex = ddlCDGCategTematica.Items.IndexOf(ddlCDGCategTematica.Items.FindByValue(info.CdgIdCatTema));
                txtExtLatLimNorte.Text = info.ExLatNorte;
                txtExtLatLimSul.Text = info.ExLatSul;
                txtExtLongLimLeste.Text = info.ExLonLeste;
                txtExtLongLimOeste.Text = info.ExLonOeste;
                txtQualidadeDeclaracao.Text = info.QualDeclar;
                ddlManutFrequencia.SelectedIndex = ddlManutFrequencia.Items.IndexOf(ddlManutFrequencia.Items.FindByValue(info.ManutFreq));
                ddlDistribNomeFormato.SelectedIndex = ddlDistribNomeFormato.Items.IndexOf(ddlDistribNomeFormato.Items.FindByValue(info.IdDisNomFormato));
                txtDistribVersaoFormato.Text = info.DisVerFormato;
                txtDistribUrl.Text = info.DisUrl;
                txtSistCoordProjecao.Text = info.SisRefProj;
                txtSistCoordElipsoide.Text = info.SisRefElip;
                txtSistCoordDatum.Text = info.SisRefDatum;
                txtSistCoordCodIdent.Text = info.SisRefIdent;
                txtMetametaNome.Text = info.MMetaNome;
                txtMetametaEmail.Text = info.MMetaEmail;
                ddlMetametaFuncao.SelectedIndex = ddlMetametaFuncao.Items.IndexOf(ddlMetametaFuncao.Items.FindByValue(info.MMetaIdFuncao));
                txtMetametaSetorOrganiz.Text = info.MMetaOraniz;
                txtMetametaTelefone.Text = info.MMetaTelefone;
                txtMetametaEndereco.Text = info.MMetaEndereco;
                txtMetametaCidade.Text = info.MMetaCidade;
                txtMetametaAreaAdmin.Text = info.MMetaAreaAdm;
                txtMetametaCep.Text = info.MMetaCep;
                txtMetametaPais.Text = info.MMetaPais;
                divNovoAdicionar.Visible = false;
            }
            else
            {
                ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                "swalPadrao('Atenção!', 'Não encontrou Metadado para essa seleção ou encontrou mais de um.', 'warning')", true);
                return;
            }
        }
        protected void btnRetanguloEnvolvente_Click(object sender, EventArgs e)
        {
            DataTable dt = new ExtensaoGeograficaDAL().ExtensaoRetanguloEnvolvente(txtID.Text);
            txtExtLatLimNorte.Text  = dt.Rows[0]["norte_ymax"].ToString();
            txtExtLatLimSul.Text    = dt.Rows[0]["sul_ymin"].ToString();
            txtExtLongLimLeste.Text = dt.Rows[0]["leste_xmax"].ToString();
            txtExtLongLimOeste.Text = dt.Rows[0]["oeste_xmin"].ToString();
            btnRetanguloEnvolvente.Focus();
        }
    }
}