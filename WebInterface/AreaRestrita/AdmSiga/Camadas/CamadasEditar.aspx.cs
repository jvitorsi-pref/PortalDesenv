using PortalSiga.Model.AreaRestrita.NovasCamadas;
using PortalSiga.OracleDAL.AreaRestrita.Metadados;
using PortalSiga.OracleDAL.AreaRestrita.NovasCamadas;
using PortalSiga.WebControls;
using System;
using System.Data;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace WebInterface.AreaRestrita.AdmSiga.Camadas
{
    public partial class CamadasEditar : PageBase
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            // Define qual permissão é necessária para acessar essa página
            PermissaoNecessaria = "AdminSiga";
            //Botão Voltar
            BotaoVoltar.Click += BotaoVoltar_Click;

            if (!IsPostBack)
            {
                txtIDNovaCamada.Text = Request.QueryString.Get("pID");
                txtTipo.Text = Request.QueryString.Get("pTipo");
                txtSituacao.Text = Request.QueryString.Get("pSituacao");
                txtTema.Text = Request.QueryString.Get("pTema");
                CarregarCombos();
                switch (txtTipo.Text)
                {
                    case "Adicionar":
                        btnAcao.Text = "Adicionar";
                        lblTitulo.Text = "Adicionar Camada";
                        trGrid.Visible = false;
                        trObs.Visible = false;
                        trObs1.Visible = false;
                        trObs2.Visible = false;
                        break;

                    case "Editar":
                        btnAcao.Text = "Atualizar";
                        lblTitulo.Text = "Atualizar Camada";
                        NovasCamadasInfo Info = new NovasCamadasDAL().Selecionar(txtIDNovaCamada.Text);

                        ddlTema.SelectedIndex = ddlTema.Items.IndexOf(ddlTema.Items.FindByValue(Info.CodTema));
                        txtTitulo.Text = Info.DscTitulo;
                        txtDescricao.Text = Info.DscDescricao;
                        txtNomCamadaSugerida.Text = Info.NomCamadaSugerida;
                        ddlCamada.SelectedIndex = ddlCamada.Items.IndexOf(ddlCamada.Items.FindByValue(Info.CodCamada));
                        ddlSituacao.SelectedIndex = ddlSituacao.Items.IndexOf(ddlSituacao.Items.FindByValue(Info.TpoSituacao));
                        txtDtaSolicitaIni.Text = Info.DtaSolicitaIni;
                        txtDtaSolicitaFim.Text = Info.DtaSolicitaFim;
                        ddlCanalSolicitacao.SelectedIndex = ddlCanalSolicitacao.Items.IndexOf(ddlCanalSolicitacao.Items.FindByValue(Info.TpoCanalSolicita));
                        txtArea.Text = Info.NomAreaSolicita;
                        txtResponsavel.Text = Info.NomRespSolicita;
                        txtDtaModIni.Text = Info.DtaModelagemIni;
                        txtDtaModFim.Text = Info.DtaModelagemFim;
                        txtDtaValidIni.Text = Info.DtaValidacaoIni;
                        txtDtaValidFim.Text = Info.DtaValidacaoFim;
                        txtDtaMetaIni.Text = Info.DtaMetadadoIni;
                        txtDtaMetaFim.Text = Info.DtaMetadadoFim;
                        txtDtaDispConexao.Text = Info.DtaDispConexao;
                        txtDtaDispPortal.Text = Info.DtaPublicaPortal;
                        txtModelaRespon.Text = Info.NomRespModela;
                        ddlRestrito.SelectedIndex = ddlRestrito.Items.IndexOf(ddlRestrito.Items.FindByValue(Info.IndPublicaRestrito));

                        PesquisarObservacoes();
                        break;
                }
            }
        }
        protected void BotaoVoltar_Click(object sender, EventArgs e)
        {
            Response.Redirect("CamadasListar.aspx?pSituacao=" + txtSituacao.Text + "&pTema=" + txtTema.Text);
        }
        private void CarregarCombos()
        {
            DataTable dt = new TemaDAL().ComboTema();
            ddlTema.DataSource = dt;
            ddlTema.DataBind();
            ddlTema.Items.Insert(0, new ListItem("Selecione", ""));

            dt = new NovasCamadasDAL().ComboSituacao();
            ddlSituacao.DataSource = dt;
            ddlSituacao.DataBind();
            ddlSituacao.Items.Insert(0, new ListItem("Selecione", ""));

            dt = new CamadasDAL().ComboCamada();
            ddlCamada.DataSource = dt;
            ddlCamada.DataBind();
            ddlCamada.Items.Insert(0, new ListItem("Selecione", ""));

            dt = new NovasCamadasDAL().ComboCanal();
            ddlCanalSolicitacao.DataSource = dt;
            ddlCanalSolicitacao.DataBind();
            ddlCanalSolicitacao.Items.Insert(0, new ListItem("Selecione", ""));
        }
        protected void btnAcao_Click(object sender, EventArgs e)
        {
            NovasCamadasInfo Info = new NovasCamadasInfo();

            #region Dados
            Info.CId = txtIDNovaCamada.Text;
            Info.CodTema = ddlTema.SelectedItem.Value;
            Info.DscTitulo = txtTitulo.Text;
            Info.DscDescricao = txtDescricao.Text;
            Info.NomCamadaSugerida = txtNomCamadaSugerida.Text;
            Info.CodCamada = ddlCamada.SelectedItem.Value;
            Info.TpoSituacao = ddlSituacao.SelectedItem.Value;
            Info.DtaSolicitaIni = txtDtaSolicitaIni.Text;
            Info.DtaSolicitaFim = txtDtaSolicitaFim.Text;
            Info.TpoCanalSolicita = ddlCanalSolicitacao.SelectedItem.Value;
            Info.NomAreaSolicita = txtArea.Text;
            Info.NomRespSolicita = txtResponsavel.Text;
            Info.DtaModelagemIni = txtDtaModIni.Text;
            Info.DtaModelagemFim = txtDtaModFim.Text;
            Info.DtaValidacaoIni = txtDtaValidIni.Text;
            Info.DtaValidacaoFim = txtDtaValidFim.Text;
            Info.DtaMetadadoIni = txtDtaMetaIni.Text;
            Info.DtaMetadadoFim = txtDtaMetaFim.Text;
            Info.DtaDispConexao = txtDtaDispConexao.Text;
            Info.DtaPublicaPortal = txtDtaDispPortal.Text;
            Info.NomRespModela = txtModelaRespon.Text;
            Info.IndPublicaRestrito = ddlRestrito.SelectedItem.Value;
            #endregion

            if (!Validar())
                return;

            switch (txtTipo.Text)
            {
                case "Adicionar":
                    try
                    {
                        new NovasCamadasDAL().Incluir(Info);
                        Response.Redirect("CamadasListar.aspx?pSituacao=" + txtSituacao.Text + "&pTema=" + txtTema.Text);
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
                        new NovasCamadasDAL().Alterar(Info);
                        Response.Redirect("CamadasListar.aspx?pSituacao=" + txtSituacao.Text + "&pTema=" + txtTema.Text);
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
            if (txtTitulo.Text == "")
            {
                ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                "swalPadrao('Atenção!', 'Informe um título.', 'warning')", true);
                return false;
            }
            if (ddlSituacao.SelectedItem.Value == "")
            {
                ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                "swalPadrao('Atenção!', 'Selecione a situação.', 'warning')", true);
                return false;
            }
            return true;
        }
        protected void btnIncluir_Click(object sender, EventArgs e)
        {
            if (txtObservacao.Text != "")
            {
                if (txtIdObs.Text != "")
                {
                    try
                    {
                        new NovasCamadasDAL().AlterarDados(txtIdObs.Text, txtObservacao.Text);
                        PesquisarObservacoes();
                        txtObservacao.Text = string.Empty;
                    }
                    catch (Exception ex)
                    {
                        ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                        "swalPadrao('Erro!', 'Erro:" + ex.Message + "', 'error')", true);
                        return;
                    }
                }
                else
                {
                    try
                    {
                        new NovasCamadasDAL().IncluirDados(txtIDNovaCamada.Text, txtObservacao.Text);
                        PesquisarObservacoes();
                        txtObservacao.Text = string.Empty;
                    }
                    catch (Exception ex)
                    {
                        ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                        "swalPadrao('Erro!', 'Erro:" + ex.Message + "', 'error')", true);
                        return;
                    }
                }
            }
            else
            {
                ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                "swalPadrao('Atenção!', 'O campo Observação deve ser preenchido.', 'warning')", true);
            }
            txtObservacao.Focus();
        }
        protected void btnTabelaDados1_Click(object sender, EventArgs e)
        {
            switch (hfAcao1.Value)
            {
                case "editar":
                    txtIdObs.Text = hfIdRegistro1.Value;

                    DataTable dt = new NovasCamadasDAL().SelecionarDescricao(txtIdObs.Text);

                    if (dt != null && dt.Rows.Count > 0)
                    {
                        txtObservacao.Text = dt.Rows[0]["DSC_OBSERVACAO"].ToString();
                        txtObservacao.Focus();
                    }

                    break;
            }
        }
        private void PesquisarObservacoes()
        {
            DataTable dt = new NovasCamadasDAL().ListarDados(txtIDNovaCamada.Text);
            if (dt.Rows.Count > 0)
            {
                rptTabelaDados1.DataSource = dt;
                rptTabelaDados1.DataBind();
                trGrid.Visible = true;
            }
            trObs.Visible = true;
            trObs1.Visible = true;
            trObs2.Visible = true;
        }

        #region Mensagens
        protected void Msg1_Click(object sender, ImageClickEventArgs e)
        {
            string Mensagem = "<b>SIM</b> Essa camada deve ficar internamente.";
            Mensagem += "<br /><br /><b>NÃO</b> Essa camada deve ir para a internet.";

            ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                "swalPadrao('Informação!', '" + Mensagem + "', 'info')", true);
        }
        #endregion
    }
}