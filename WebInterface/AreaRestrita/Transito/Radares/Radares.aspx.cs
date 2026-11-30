using PortalSiga.Model.AreaRestrita.Transito;
using PortalSiga.OracleDAL.AreaRestrita;
using PortalSiga.OracleDAL.AreaRestrita.Consultas;
using PortalSiga.OracleDAL.AreaRestrita.Transito;
using PortalSiga.WebControls;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web.UI;

namespace WebInterface.AreaRestrita.Transito.Radares
{
    public partial class Radares : PageBase
    {
        protected string latitude;
        protected string longitude;
        protected void Page_Load(object sender, EventArgs e)
        {
            // Define qual permissão é necessária para acessar essa página
            PermissaoNecessaria = "TransitoRadares";
            //Botão Voltar
            BotaoVoltar.Click += BotaoVoltar_Click;

            if (!IsPostBack)
            {
                CarregarGrid();
                divListar.Visible = true;
                divEditar.Visible = false;
                divVia.Visible = false;
                divCruzamento.Visible = false;
                divMapa.Visible = false;
                divBotoesMapa.Visible = false;
                lblTitulo.Text = "Gerenciar Radares";

                if (!string.IsNullOrEmpty(Request.QueryString["msg"]))
                {
                    var operacao = Request.QueryString["msg"];
                    ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                        "swalPadrao('Sucesso!', 'Item " + operacao + " com sucesso', 'success').then(() => { window.history.replaceState({}, '', window.location.pathname); });", true);
                }
            }
        }
        protected void BotaoVoltar_Click(object sender, EventArgs e)
        {
            if (divListar.Visible)
            {
                Response.Redirect("~/AreaRestrita/Transito/MenuRadares.aspx");
                LimparCampos();
            }

            else if (divEditar.Visible)
            {
                if (divMapa.Visible)
                {
                    if (txtTipo.Text == "Deletar")
                    {
                        divListar.Visible = true;
                        lblTitulo.Text = "Gerenciar Radares";
                        divEditar.Visible = false;
                        divVia.Visible = false;
                        divCruzamento.Visible = false;
                        divMapa.Visible = false;
                        divBotoesMapa.Visible = false;


                        txtTipoRadar.Enabled = false;
                        ddlEspecie.Enabled = false;
                        txtMaxKMh.Enabled = false;
                        txtRegInmetro.Enabled = false;
                        txtNumSerieFab.Enabled = false;
                        txtLocalRadar.Enabled = false;
                        ddlSituacao.Enabled = false;
                        txtNomLog.Enabled = false;
                        txtNumLog.Enabled = false;
                        txtNomLog2.Enabled = false;
                        ddlSituacao.Enabled = false;
                        txtDtaInstalacao.Enabled = false;
                        txtSentido.Enabled = false;
                        txtSite.Enabled = false;
                        txtLinkPLa.Enabled = false;
                        txtNumInterno.Enabled = false;
                        txtFaixas.Enabled = false;
                        dllGeometria.Enabled = false;
                        txtDscTpoCamera.Enabled = false;
                        txtDscMarca.Enabled = false;
                        txtDscModelo.Enabled = false;
                        txtDscTpoFiscalizacao.Enabled = false;
                        txtDscAbrangencia.Enabled = false;
                        txtDscLatitude.Enabled = false;
                        txtDscLongitude.Enabled = false;

                        btnAlertRadio.Visible = true;
                    }
                    else
                    {
                        divEditar.Visible = true;
                        divVia.Visible = false;
                        divCruzamento.Visible = false;
                        divMapa.Visible = false;
                        divBotoesMapa.Visible = false;
                        
                        txtTipoRadar.Enabled = true;
                        ddlEspecie.Enabled = true;
                        txtMaxKMh.Enabled = true;
                        txtRegInmetro.Enabled = true;
                        txtNumSerieFab.Enabled = true;
                        txtLocalRadar.Enabled = true;
                        ddlSituacao.Enabled = true;
                        txtNomLog.Enabled = true;
                        txtNumLog.Enabled = true;
                        txtNomLog2.Enabled = true;
                        ddlSituacao.Enabled = true;
                        txtDtaInstalacao.Enabled = true;
                        txtSentido.Enabled = true;
                        txtSite.Enabled = true;
                        txtLinkPLa.Enabled = true;
                        txtNumInterno.Enabled = true;
                        txtFaixas.Enabled = true;
                        dllGeometria.Enabled = true;
                        txtDscTpoCamera.Enabled = true;
                        txtDscMarca.Enabled = true;
                        txtDscModelo.Enabled = true;
                        txtDscTpoFiscalizacao.Enabled = true;
                        txtDscAbrangencia.Enabled = true;
                        txtDscLatitude.Enabled = true;
                        txtDscLongitude.Enabled = true;

                        btnAlertRadio.Visible = true;
                    };


                }
                else
                {
                    LimparCampos();
                    divListar.Visible = true;
                    lblTitulo.Text = "Gerenciar Radares";
                    divEditar.Visible = false;

                }
            }
        }
        protected void btnAdicionar_Click(object sender, EventArgs e)
        {
            txtTipo.Text = "Adicionar";
            btnAcao.Text = "Ver Mapa";
            btnAcaoMapa.Text = "Adicionar";
            lblTitulo.Text = "Adicionar Nova Radares";
            divListar.Visible = false;
            divVia.Visible = false;
            divCruzamento.Visible = false;
            divEditar.Visible = true;
            divMapa.Visible = false;
            divBotoesMapa.Visible = false;
            btnAlertRadio.Visible = true;
            LimparCampos();
            txtSite.Text = "https://www3.santoandre.sp.gov.br/portaldotransito/fiscalizacao-eletronica-de-transito/";
            txtLinkPLa.Text = "mobilidade_urbana/transito/Equipamentos_RADARES_Santo_André.xls";
        }
        protected void btnTabelaDados1_Click(object sender, EventArgs e)
        {
            if(hfAcao1.Value == "excluir")
            {
                ScriptManager.RegisterStartupScript(this, GetType(), "swalConfirm", "swalConfirm();", true);
            }
            else
            {
                LimparCampos();
                divListar.Visible = false;
                divEditar.Visible = true;
                divMapa.Visible = false;
                divBotoesMapa.Visible = false;
                txtID.Text = hfIdRegistro1.Value;
                RadaresInfo Info = new RadaresDAL().Selecionar(txtID.Text);

                txtTipoRadar.Text = Info.DscTipo;

                #region DIV's de espécie
                ddlEspecie.SelectedIndex = ddlEspecie.Items.IndexOf(ddlEspecie.Items.FindByValue(Info.DscEspecie.ToUpper()));

                if (ddlEspecie.SelectedValue == "FISCALIZAÇÃO POR CÂMERAS DE VÍDEO MONITORAMENTO")
                {
                    divEspecieCamera.Visible = true;
                }
                else
                {
                    divEspecieCamera.Visible = false;
                }

                if (ddlEspecie.SelectedValue.Contains("VELOCIDADE"))
                {
                    divEspecieVelocidade.Visible = true;
                }
                else
                {
                    divEspecieVelocidade.Visible = false;
                }


                #endregion

                txtMaxKMh.Text = Info.MaxKMHora;
                txtRegInmetro.Text = Info.NumRegInmetro;
                txtNumSerieFab.Text = Info.NumSerieFabr;
                txtLocalRadar.Text = Info.DscLocal;
                txtCodLog.Text = Info.CodLog1;
                txtNomLog.Text = Info.NomLog1;
                txtNumLog.Text = Info.NumLog1;
                txtCodLog2.Text = Info.CodLog2;
                txtNomLog2.Text = Info.NomLog2;
                ddlSituacao.Text = Info.IndSituacao;
                txtDtaInstalacao.Text = Info.DtaInstalacao;
                txtSentido.Text = Info.DscSentido;
                txtSite.Text = Info.DscSite;
                txtLinkPLa.Text = Info.Planilha;
                txtNumInterno.Text = Info.NumInterno;
                txtDscTpoCamera.Text = Info.DscTpoCamera;
                txtDscMarca.Text = Info.DscMarca;
                txtDscModelo.Text = Info.DscModelo;
                txtDscTpoFiscalizacao.Text = Info.DscTpoFiscalizacao;
                txtDscAbrangencia.Text = Info.DscAbrangencia;
                txtFaixas.Text = Info.NumFaixas;

                if (Info.CodLog2 == "" || Info.CodLog2 == "0")
                {
                    dllGeometria.SelectedIndex = dllGeometria.Items.IndexOf(dllGeometria.Items.FindByText("Via"));
                    divVia.Visible = true;
                    if (string.IsNullOrEmpty(Info.NumLog1))
                    {
                        txtNumLog.Text = "0";
                    }
                }
                else
                {
                    dllGeometria.SelectedIndex = dllGeometria.Items.IndexOf(dllGeometria.Items.FindByText("Cruzamento"));
                    divCruzamento.Visible = true;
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

                txtTipo.Text = "Atualizar";
                btnAcaoMapa.Text = "Atualizar";
                lblTitulo.Text = "Atualizar Radares";
                btnMapa.Visible = true;
                btnAcaoMapa.Visible = true;
                btnAlertRadio.Visible = true;
                ScriptManager.RegisterStartupScript(this, GetType(), "esconderLoading", "esconderLoading();", true);
            }          

        }
        protected void btnOkMapa_Click(object sender, EventArgs e)
        {
            latitude = txtDscLatitude.Text;
            longitude = txtDscLongitude.Text;

            ScriptManager.RegisterStartupScript(this, GetType(), @"mostrarMapa", "document.getElementById('" + btnAcao.ClientID + @"').click();", true);

        }
        protected void btnCliqueMapa_Click(object sender, EventArgs e)
        {
            //Valida os campos antes de abrir o modal do clique no mapa
            if (Valida())
            {
                ScriptManager.RegisterStartupScript(this, GetType(), @"abrirModal", "openModal();", true);
            }
        }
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
            txtCodLog.Text = string.Empty;
            txtNumLog.Text = string.Empty;
            txtDscLatitude.Text = "-23,";
            txtDscLongitude.Text = "-46,";
            if (txtNomLog.Text.Contains(" - "))
            {
                string nome_log = txtNomLog.Text;
                int posicaoCaractere = nome_log.LastIndexOf("- ");
                string conteudoAntes = nome_log.Substring(0, posicaoCaractere).Trim();
                nome_log = nome_log.Substring(posicaoCaractere + 1);
                txtCodLog.Text = nome_log.Trim();
                txtNomLog.Text = conteudoAntes;

                string[] logradouroItems = GetCompletionLogradouro(txtNomLog.Text, 10, "contextKey");
                if (!logradouroItems.Any(item => item.Contains(txtNomLog.Text.ToUpper())))
                {
                    ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                    "swalPadrao('Atenção!', 'O nome de Logradouro não existe', 'warning');", true);

                    txtNomLog.Text = string.Empty;
                    txtCodLog.Text = string.Empty;
                }
            }
            else
            {
                string[] logradouroItems = GetCompletionLogradouro(txtNomLog.Text, 10, "contextKey");
                if (!logradouroItems.Any(item => item.Contains(txtNomLog.Text.ToUpper())))
                {
                    ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                    "swalPadrao('Atenção!', 'O nome de Logradouro não existe', 'warning');", true);

                    txtNomLog.Text = string.Empty;
                    txtCodLog.Text = string.Empty;
                }
            }
            descerpag(1000);
            ScriptManager.RegisterStartupScript(this, GetType(), "esconderLoading", "esconderLoading();", true);
        }
        protected void txtNomLog2_TextChanged(object sender, EventArgs e)
        {
            if (txtNomLog2.Text.Contains(" - "))
            {
                string nome_log = txtNomLog2.Text;
                int posicaoCaractere = nome_log.LastIndexOf("- ");
                string conteudoAntes = nome_log.Substring(0, posicaoCaractere).Trim();
                nome_log = nome_log.Substring(posicaoCaractere + 1);
                txtCodLog2.Text = nome_log.Trim();
                txtNomLog2.Text = conteudoAntes;
            }
            descerpag(1000);
            ScriptManager.RegisterStartupScript(this, GetType(), "esconderLoading", "esconderLoading();", true);
        }
        protected void btnAcao_Click(object sender, EventArgs e)
        {
            RadaresInfo Info = new RadaresInfo();

            if (Valida())
            {
                btnAcaoMapa.Text = "Adicionar";
                Info.Id = txtID.Text;
                Info.DscTipo = txtTipoRadar.Text;
                Info.DscEspecie = ddlEspecie.SelectedItem.Text;
                Info.MaxKMHora = txtMaxKMh.Text;
                Info.NumRegInmetro = txtRegInmetro.Text;
                Info.NumSerieFabr = txtNumSerieFab.Text;
                Info.DscLocal = txtLocalRadar.Text;
                Info.CodLog1 = txtCodLog.Text;
                Info.NomLog1 = txtNomLog.Text;
                Info.NumLog1 = txtNumLog.Text;
                Info.CodLog2 = txtCodLog2.Text;
                Info.NomLog2 = txtNomLog2.Text;
                Info.IndSituacao = ddlSituacao.SelectedItem.Text;
                Info.DtaInstalacao = txtDtaInstalacao.Text;
                Info.DscSentido = txtSentido.Text;
                Info.DscSite = txtSite.Text;
                Info.Planilha = txtLinkPLa.Text;
                Info.NumInterno = txtNumInterno.Text;
                Info.NumFaixas = txtFaixas.Text;
                Info.DscTpoCamera = txtDscTpoCamera.Text;
                Info.DscMarca = txtDscMarca.Text;
                Info.DscModelo = txtDscModelo.Text;
                Info.DscTpoFiscalizacao = txtDscTpoFiscalizacao.Text;
                Info.DscAbrangencia = txtDscAbrangencia.Text;
                Info.DscLatitude = txtDscLatitude.Text;
                Info.DscLongitude = txtDscLongitude.Text;
                if(hdfSelecao.Value == "LatLong")
                {
                    Info.TipoGeometria = hdfSelecao.Value;
                }
                else
                {
                    Info.TipoGeometria = dllGeometria.SelectedItem.Text;
                }

                switch (txtTipo.Text)
                {
                    case "Adicionar":
                        new RadaresDAL().Incluir(Info);
                        break;
                    case "Atualizar":
                        btnAcaoMapa.Text = "Atualizar";
                        new RadaresDAL().Alterar(Info);
                        break;
                }

                LimparCampos();
                lblTitulo.Text = "Gerenciar Radares";
                divListar.Visible = true;
                divEditar.Visible = false;
                divMapa.Visible = false;
                divBotoesMapa.Visible = false;
                divVia.Visible = false;
                divCruzamento.Visible = false;
                txtNomLog.Enabled = true;
                btnAlertRadio.Visible = true;
                CarregarGrid();
                RecarregarSemPostBack(btnAcaoMapa.Text == "Adicionar" ? "adicionado" : "atualizado");
            }
        }
        protected void btnMapa_Click(object sender, EventArgs e)
        {
            txtNomLog.Enabled = true;
            if (divMapa.Visible && divEditar.Visible)
            {
                divEditar.Visible = true;
                divMapa.Visible = false;
                divBotoesMapa.Visible = false;

                txtTipoRadar.Enabled = true;
                ddlEspecie.Enabled = true;
                txtMaxKMh.Enabled = true;
                txtRegInmetro.Enabled = true;
                txtNumSerieFab.Enabled = true;
                txtLocalRadar.Enabled = true;
                ddlSituacao.Enabled = true;
                txtNomLog.Enabled = true;
                txtNumLog.Enabled = true;
                txtNomLog2.Enabled = true;
                ddlSituacao.Enabled = true;
                txtDtaInstalacao.Enabled = true;
                txtSentido.Enabled = true;
                txtSite.Enabled = true;
                txtLinkPLa.Enabled = true;
                txtNumInterno.Enabled = true;
                txtFaixas.Enabled = true;
                dllGeometria.Enabled = true;
                txtDscTpoCamera.Enabled = true;
                txtDscMarca.Enabled = true;
                txtDscModelo.Enabled = true;
                txtDscTpoFiscalizacao.Enabled = true;
                txtDscAbrangencia.Enabled = true;
                txtDscLatitude.Enabled = true;
                txtDscLongitude.Enabled = true;

                btnAlertRadio.Visible = true;
                btnAcaoMapa.Visible = true;
                hdfSelecao.Value = "";

            }
            else if (divEditar.Visible)
            {
                if (Valida() && hdfSelecao.Value != "undefined")
                {
                    if (hdfSelecao.Value == "LatLong")
                    {
                        if (txtDscLatitude.Text.Length < 6 || txtDscLongitude.Text.Length < 6)
                        {
                            ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                            "swal.Fire('Atenção!', 'Latitude e longitude incompletas, digite valores válidos.', 'warning');", true);
                            return;
                        }
                    }

                    divEditar.Visible = true;
                    divBotoesMapa.Visible = true;
                    btnAcaoMapa.Visible = true;
                    LatLong();
                    divMapa.Visible = true;
                    txtTipoRadar.Enabled = false;
                    ddlEspecie.Enabled = false;
                    txtMaxKMh.Enabled = false;
                    txtRegInmetro.Enabled = false;
                    txtNumSerieFab.Enabled = false;
                    txtLocalRadar.Enabled = false;
                    ddlSituacao.Enabled = false;
                    txtNomLog.Enabled = false;
                    txtNumLog.Enabled = false;
                    txtNomLog2.Enabled = false;
                    ddlSituacao.Enabled = false;
                    txtDtaInstalacao.Enabled = false;
                    txtSentido.Enabled = false;
                    txtSite.Enabled = false;
                    txtLinkPLa.Enabled = false;
                    txtNumInterno.Enabled = false;
                    txtFaixas.Enabled = false;
                    dllGeometria.Enabled = false;
                    txtDscTpoCamera.Enabled = false;
                    txtDscMarca.Enabled = false;
                    txtDscModelo.Enabled = false;
                    txtDscTpoFiscalizacao.Enabled = false;
                    txtDscAbrangencia.Enabled = false;
                    txtDscLatitude.Enabled = false;
                    txtDscLongitude.Enabled = false;

                    btnAlertRadio.Visible = false;
                    descerpag(1000);
                }
            }

            ScriptManager.RegisterStartupScript(this, GetType(), "atualizarMapa", $"atualizarMapa('" + latitude + "', '" + longitude + "');", true);
        }        
        protected void btnExcluir_Click(object sender, EventArgs e)
        {
            new RadaresDAL().Deletar(hfIdRegistro1.Value);
            btnAcaoMapa.Text = "Excluir";
            lblTitulo.Text = "Gerenciar Radares";
            divListar.Visible = true;
            divEditar.Visible = false;
            divVia.Visible = false;
            divCruzamento.Visible = false;
            divMapa.Visible = false;
            divBotoesMapa.Visible = false;
            btnAcao.Visible = true;
            txtNomLog.Enabled = true;
            CarregarGrid();
            RecarregarSemPostBack("excluído");
        }
        private void CarregarGrid()
        {
            DataTable dt = new RadaresDAL().Listar();

            if (dt.Rows.Count > 0)
            {
                rptTabelaDados1.DataSource = dt;
                rptTabelaDados1.DataBind();
            }
            else
            {
                ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                "swalPadrao('Atenção!', 'Nenhum registro encontrado.', 'warning');", true);
            }
        }
        public void descerpag(int n)

        {
            ScriptManager.RegisterStartupScript(this, GetType(), "scrollDown", $"window.scrollBy(0,{n});", true);
        }
        private void LimparCampos()
        {
            txtID.Text = string.Empty;
            txtTipoRadar.Text = string.Empty;
            ddlEspecie.SelectedIndex = -1;
            txtMaxKMh.Text = string.Empty;
            txtRegInmetro.Text = string.Empty;
            txtNumSerieFab.Text = string.Empty;
            txtLocalRadar.Text = string.Empty;
            txtNomLog.Text = string.Empty;
            txtNumLog.Text = string.Empty;
            txtNomLog2.Text = string.Empty;
            ddlSituacao.SelectedIndex = -1;
            txtDtaInstalacao.Text = string.Empty;
            txtSentido.Text = string.Empty;
            txtSite.Text = string.Empty;
            txtLinkPLa.Text = string.Empty;
            txtNumInterno.Text = string.Empty;
            txtFaixas.Text = string.Empty;
            txtDscTpoCamera.Text = string.Empty;
            txtDscMarca.Text = string.Empty;
            txtDscModelo.Text = string.Empty;
            txtDscTpoFiscalizacao.Text = string.Empty;
            txtDscAbrangencia.Text = string.Empty;
            dllGeometria.SelectedIndex = -1;

            txtDscLatitude.Text = "-23,";
            txtDscLongitude.Text = "-46,";

            txtTipoRadar.Enabled = true;
            ddlEspecie.Enabled = true;
            txtMaxKMh.Enabled = true;
            txtRegInmetro.Enabled = true;
            txtNumSerieFab.Enabled = true;
            txtLocalRadar.Enabled = true;
            txtNomLog.Enabled = true;
            txtNumLog.Enabled = true;
            txtNomLog2.Enabled = true;
            ddlSituacao.Enabled = true;
            txtDtaInstalacao.Enabled = true;
            txtSentido.Enabled = true;
            txtSite.Enabled = true;
            txtLinkPLa.Enabled = true;
            txtNumInterno.Enabled = true;
            txtFaixas.Enabled = true;
            dllGeometria.Enabled = true;
            txtDscTpoCamera.Enabled = true;
            txtDscMarca.Enabled = true;
            txtDscModelo.Enabled = true;
            txtDscTpoFiscalizacao.Enabled = true;
            txtDscAbrangencia.Enabled = true;
            txtDscLatitude.Enabled = true;
            txtDscLongitude.Enabled = true;
            btnAcao.Enabled = true;
            divVia.Visible = false;
            divCruzamento.Visible = false;
        }
        private void LatLong()
        {
            Formatacao formatacao = new Formatacao();
            Valida();
            string txtLatLong = dllGeometria.SelectedItem.Value;
            if (txtLatLong == "Via")
            {
                if (int.TryParse(txtCodLog.Text, out int codLog) && int.TryParse(txtNumLog.Text, out int numLog))
                {

                    DataTable dt = new WebServiceDAL().RetornaLatLongEndereco(codLog, numLog);

                    if (dt.Rows.Count > 0)
                    {
                        latitude = dt.Rows[0]["Latitude"].ToString();
                        longitude = dt.Rows[0]["Longitude"].ToString();

                        txtDscLatitude.Text = latitude;
                        txtDscLongitude.Text = longitude;
                    }
                    else
                    {
                        ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                        "swalPadrao('Atenção!', 'Nenhum registro encontrado.', 'warning');", true);
                    }
                }

                else
                {
                    ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                    "swalPadrao('Atenção!', 'O endereço não foi encontrado.', 'warning');", true);
                }
            }
            if (txtLatLong == "Cruzamento")
            {
                if (int.TryParse(txtCodLog.Text, out int codLog) && int.TryParse(txtCodLog2.Text, out int codlog2))
                {

                    DataTable dt = new WebServiceDAL().RetornaLatLongCruza(codLog, codlog2);

                    if (dt.Rows.Count > 0)
                    {
                        latitude = dt.Rows[0]["Latitude"].ToString();
                        longitude = dt.Rows[0]["Longitude"].ToString();
                    }
                    else
                    {
                        ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                        "swalPadrao('Atenção!', 'Nenhum registro encontrado.', 'warning');", true);
                    }
                }

                else
                {
                    ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                    "swalPadrao('Atenção!', 'O endereço não foi encontrado.', 'warning');", true);
                }
            }

            if (txtLatLong == "LatLong")
            {
                if (txtDscLongitude.Text != "" || txtDscLongitude.Text != "")
                {
                    latitude = formatacao.FormataCoordenadas(txtDscLatitude.Text);
                    longitude = formatacao.FormataCoordenadas(txtDscLongitude.Text);
                }
                else
                {
                    divEditar.Visible = true;
                    divMapa.Visible = false;
                    divBotoesMapa.Visible = false;

                    txtTipoRadar.Enabled = true;
                    ddlEspecie.Enabled = true;
                    txtMaxKMh.Enabled = true;
                    txtRegInmetro.Enabled = true;
                    txtNumSerieFab.Enabled = true;
                    txtLocalRadar.Enabled = true;
                    ddlSituacao.Enabled = true;
                    txtNomLog.Enabled = true;
                    txtNumLog.Enabled = true;
                    txtNomLog2.Enabled = true;
                    ddlSituacao.Enabled = true;
                    txtDtaInstalacao.Enabled = true;
                    txtSentido.Enabled = true;
                    txtSite.Enabled = true;
                    txtLinkPLa.Enabled = true;
                    txtNumInterno.Enabled = true;
                    txtFaixas.Enabled = true;
                    dllGeometria.Enabled = true;
                    txtDscTpoCamera.Enabled = true;
                    txtDscMarca.Enabled = true;
                    txtDscModelo.Enabled = true;
                    txtDscTpoFiscalizacao.Enabled = true;
                    txtDscAbrangencia.Enabled = true;
                    txtDscLatitude.Enabled = true;
                    txtDscLongitude.Enabled = true;

                    btnAcaoMapa.Visible = true;
                    btnAlertRadio.Visible = true;
                    hdfSelecao.Value = "";

                    if (txtDscLatitude.Text == "")
                    {
                        ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                        "swalPadrao('Atenção!', 'Latitude deve ser informada.', 'warning')", true);
                    }

                    if (txtDscLongitude.Text == "")
                    {
                        ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                        "swalPadrao('Atenção!', 'Longitude deve ser informada.', 'warning')", true);
                    }


                }
            }
        }
        private bool Valida()
        {
            Validacao validador = new Validacao();
            List<string> mensagensErro = new List<string>();
            List<string> camposErro = new List<string>();

            if (txtTipo.Text == "Atualizar")
            {
                if (!validador.ValidaTXT(this, txtID, "A identificação do registro (ID) deve ser informada"))
                {
                    mensagensErro.Add("- A identificação do registro (ID) deve ser informada <br>");
                    camposErro.Add("txtId");
                }
            }

            if (!validador.ValidaDDL(this, ddlEspecie))
            {
                mensagensErro.Add("- A espécie do radar deve ser informada.");
                camposErro.Add("ddlEspecie");
            }

            if (ddlEspecie.SelectedItem.Text.ToUpper().Contains("VELOCIDADE"))
            {
                if (!validador.ValidaTXT(this, txtMaxKMh))
                {
                    mensagensErro.Add("- A quilometragem máxima deve ser informada.");
                    camposErro.Add("txtMaxKMh");
                }
            }
            else
           if (ddlEspecie.SelectedValue == "FISCALIZAÇÃO POR CÂMERAS DE VÍDEO MONITORAMENTO")
            {
                if (!validador.ValidaTXT(this, txtDscTpoCamera))
                {
                    mensagensErro.Add("- O tipo de câmera deve ser informado.");
                    camposErro.Add("txtDscTpoCamera");
                }

                if (!validador.ValidaTXT(this, txtDscMarca))
                {
                    mensagensErro.Add("- A marca da câmera deve ser informada.");
                    camposErro.Add("txtDscMarca");
                }

                if (!validador.ValidaTXT(this, txtDscModelo))
                {
                    mensagensErro.Add("O modelo da câmera deve ser informado.");
                    camposErro.Add("txtDscModelo");
                }

                if (!validador.ValidaTXT(this, txtDscTpoFiscalizacao))
                {
                    mensagensErro.Add("- O tipo de fiscalização deve ser informado.");
                    camposErro.Add("txtDscTpoFiscalizacao");
                }

                if (!validador.ValidaTXT(this, txtDscAbrangencia))
                {
                    mensagensErro.Add("- A abrângencia de fiscalização deve ser informada.");
                    camposErro.Add("txtDscAbrangencia");
                }
            }

            if (!validador.ValidaTXT(this, txtTipoRadar))
            {
                mensagensErro.Add("- Tipo do radar deve ser informada.");
                camposErro.Add("txtTipoRadar");
            }

            if (!validador.ValidaDDL(this, ddlSituacao))
            {
                mensagensErro.Add("- Selecione a situação.");
                camposErro.Add("ddlSituacao");
            }

            if (!validador.ValidaDDL(this, dllGeometria))
            {
                mensagensErro.Add("- Selecione via ou cruzamento.");
                camposErro.Add("dllGeometria");
            }
            

            if (dllGeometria.SelectedItem.Text == "Via")
            {
                if (!validador.ValidaTXT(this, txtNomLog))
                {
                    mensagensErro.Add("- O nome do Logradouro deve ser informado.");
                    camposErro.Add("txtNomLog");
                }

                if (!validador.ValidaTXT(this, txtNomLog))
                {
                    mensagensErro.Add("- O número do Logradouro deve ser informado.");
                    camposErro.Add("txtNumLog");
                }

                if (!validador.ValidaTXT(this, txtCodLog))
                {
                    mensagensErro.Add("- O nome do Logradouro deve ser selecionado pela lista.");
                    camposErro.Add("txtCodLog");
                    txtNomLog.Text = string.Empty;
                }
            }
            else if (dllGeometria.SelectedItem.Text == "Cruzamento")
            {
                if (!validador.ValidaTXT(this, txtNomLog))
                {
                    mensagensErro.Add("- O nome do Logradouro deve ser informado.");
                    camposErro.Add("txtNomLog");
                }

                if (!validador.ValidaTXT(this, txtCodLog))
                {
                    mensagensErro.Add("- O nome do Logradouro deve ser selecionado pela lista.");
                    camposErro.Add("txtCodLog");
                    txtNomLog.Text = string.Empty;
                }

                if (!validador.ValidaTXT(this, txtNomLog2))
                {
                    mensagensErro.Add("- O nome do Logradouro 2 deve ser informado.");
                    camposErro.Add("txtNomLog2");
                }

                if (!validador.ValidaTXT(this, txtCodLog2))
                {
                    mensagensErro.Add("- O nome do Logradouro 2 deve ser selecionado pela lista.");
                    camposErro.Add("txtCodLog2");
                    txtNomLog2.Text = string.Empty;
                }
            }

            string[] logradouroItems = GetCompletionLogradouro(txtNomLog.Text, 10, "contextKey");
            if (!string.IsNullOrEmpty(txtNomLog.Text) && !logradouroItems.Any(item => item.Contains(txtNomLog.Text.ToUpper())))
            {
                mensagensErro.Add("- Nome do logradouro não existe!");
                camposErro.Add("txtNomLog");
                validador.DisparaMensagemErro(this, mensagensErro);
                divMapa.Visible = false;
                divBotoesMapa.Visible = false;
                return false;
            }

            if (mensagensErro.Count > 0)
            {
                validador.DisparaMensagemErro(this, mensagensErro, camposErro);
                return false;
            }
            else
            {
                return true;
            }
            
        }
        protected void ddlEspecie_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (ddlEspecie.SelectedValue == "FISCALIZAÇÃO POR CÂMERAS DE VÍDEO MONITORAMENTO")
            {
                divEspecieCamera.Visible = true;
            }
            else
            {
                divEspecieCamera.Visible = false;
            }

            if (ddlEspecie.SelectedValue.Contains("VELOCIDADE"))
            {
                divEspecieVelocidade.Visible = true;
            }
            else
            {
                divEspecieVelocidade.Visible = false;
            }
            ScriptManager.RegisterStartupScript(this, GetType(), "esconderLoading", "esconderLoading();", true);
        }
        protected void dllGeometria_SelectedIndexChanged(object sender, EventArgs e)
        {
            descerpag(800);
            hdfSelecao.Value = dllGeometria.SelectedValue;
            if (hdfSelecao.Value == "Via")
            {
                divVia.Visible = true;
                divCruzamento.Visible = false;
            }
            else if (hdfSelecao.Value == "Cruzamento")
            {
                divCruzamento.Visible = true;
                divVia.Visible = false;
            }
            else
            {
                divVia.Visible = false;
                divCruzamento.Visible = false;
            }
        }

        protected void RecarregarSemPostBack(string operacao)
        {
            Response.Redirect(Request.Url.AbsolutePath + "?msg=" + operacao);
        }
    }
}