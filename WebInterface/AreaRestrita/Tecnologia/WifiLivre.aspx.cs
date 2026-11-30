using PortalSiga.Model.AreaRestrita.Tecnologia;
using PortalSiga.OracleDAL.AreaRestrita;
using PortalSiga.OracleDAL.AreaRestrita.Consultas;
using PortalSiga.OracleDAL.AreaRestrita.Tecnologia;
using PortalSiga.WebControls;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace WebInterface.AreaRestrita.Tecnologia
{
    public partial class WifiLivre : PageBase
    {
        protected string latitude;
        protected string longitude;
        protected void Page_Load(object sender, EventArgs e)
        {
            // Define qual permissão é necessária para acessar essa página
            PermissaoNecessaria = "TecnologiaWifiLivre";
            //Botão Voltar
            BotaoVoltar.Click += BotaoVoltar_Click;

            if (!IsPostBack)
            {
                CarregarGrid();
                divListar.Visible = true;
                divEditar.Visible = false;
                divMapa.Visible = false;
                divBotoesMapa.Visible = false;
                lblTitulo.Text = "Gerenciar Wifi Livre";
                if (!string.IsNullOrEmpty(Request.QueryString["msg"]))
                {
                    var operacao = Request.QueryString["msg"];
                    ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                        "swalPadrao('Sucesso!', 'Item " + operacao + " com sucesso', 'success').then(() => { " +
                        "window.location.replace(window.location.pathname); " +
                        "});", true);
                }
                ScriptManager.RegisterStartupScript(this, GetType(), "esconderLoading", "esconderLoading();", true);
            }
        }
        protected void BotaoVoltar_Click(object sender, EventArgs e)
        {
            LimparCampos();
            if (divListar.Visible)
            {
                Response.Redirect("~/AreaRestrita/MenuTecnologia.aspx");
            }
            else if (divEditar.Visible)
            {
                if (divMapa.Visible)
                {
                    if (txtTipo.Text == "Deletar")
                    {
                        divListar.Visible = true;
                        lblTitulo.Text = "Gerenciar Wifi Livre";
                        divEditar.Visible = false;
                        divMapa.Visible = false;
                        divBotoesMapa.Visible = false;

                        //txtID.Enabled = false;
                        txtNomLocal.Enabled = false;
                        txtTpoLocal.Enabled = false;
                        txtNroQuantidade.Enabled = false;
                        txtDscApelidoNocWcs.Enabled = false;
                        txtDscStatus.Enabled = false;
                        txtDtaOperacao.Enabled = false;
                        txtDscQuadroEletrico.Enabled = false;
                        txtDscWifiCh.Enabled = false;
                        txtDscPoste.Enabled = false;
                        txtNumPontos.Enabled = false;
                        txtNumTotensAtual.Enabled = false;
                        txtNumTotensNovo.Enabled = false;
                        txtDscTotensInstalado.Enabled = false;
                        txtDscInfoComplem.Enabled = false;
                        txtDscEndereco.Enabled = false;
                        txtNumLogradouro.Enabled = false;
                        ddlBairro.Enabled = false;
                        txtDscLatitude.Enabled = false;
                        txtDscLongitude.Enabled = false;
                        ddlIndOnline.Enabled = false;
                        txtNumRaio.Enabled = false;
                        txtNumSubdistrito.Enabled = false;
                        txtNumMbps.Enabled = false;
                        
                        btnAlertRadio.Visible = true;
                        ScriptManager.RegisterStartupScript(this, GetType(), "esconderLoading", "esconderLoading();", true);
                    }
                    else
                    {
                        divEditar.Visible = true;
                        lblTitulo.Text = "Atualizar Wifi Livre";
                        divMapa.Visible = false;
                        divBotoesMapa.Visible = false;

                        txtNomLocal.Enabled = true;
                        txtTpoLocal.Enabled = true;
                        txtNroQuantidade.Enabled = true;
                        txtDscApelidoNocWcs.Enabled = true;
                        txtDscStatus.Enabled = true;
                        txtDtaOperacao.Enabled = true;
                        txtDscQuadroEletrico.Enabled = true;
                        txtDscWifiCh.Enabled = true;
                        txtDscPoste.Enabled = true;
                        txtNumPontos.Enabled = true;
                        txtNumTotensAtual.Enabled = true;
                        txtNumTotensNovo.Enabled = true;
                        txtDscTotensInstalado.Enabled = true;
                        txtDscInfoComplem.Enabled = true;
                        txtDscEndereco.Enabled = true;
                        txtNumLogradouro.Enabled = true;
                        ddlBairro.Enabled = true;
                        txtDscLatitude.Enabled = true;
                        txtDscLongitude.Enabled = true;
                        ddlIndOnline.Enabled = true;
                        txtNumRaio.Enabled = true;
                        txtNumSubdistrito.Enabled = true;
                        txtNumMbps.Enabled = true;

                        btnAlertRadio.Visible = true;
                        ScriptManager.RegisterStartupScript(this, GetType(), "esconderLoading", "esconderLoading();", true);
                    };
                }
                else
                {
                    divListar.Visible = true;
                    divEditar.Visible = false;
                    LimparCampos();
                    ScriptManager.RegisterStartupScript(this, GetType(), "esconderLoading", "esconderLoading();", true);
                }
            }
        }
        private void CarregarGrid()
        {
            DataTable dt = new WifiLivreDAL().Listar();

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
        protected void btnTabelaDados1_Click(object sender, EventArgs e)
        {
            if (hfAcao1.Value == "excluir")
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
                WifiLivreInfo Info = new WifiLivreDAL().Selecionar(txtID.Text);

                if (Info.CodLog != "")
                {
                    CarregarBairros(Info.CodLog);
                }
                txtID.Text = Info.ID;
                txtNomLocal.Text = Info.NomLocal;
                txtTpoLocal.Text = Info.TpoLocal;
                txtNroQuantidade.Text = Info.NroQuantidade;
                txtDscApelidoNocWcs.Text = Info.DscApelidoNocWcs;
                txtDscStatus.Text = Info.DscStatus;
                txtDtaOperacao.Text = Info.DtaOperacao;
                txtDscQuadroEletrico.Text = Info.DscQuadroEletrico;
                txtDscWifiCh.Text = Info.DscWifiCh;
                txtDscPoste.Text = Info.DscPoste;
                txtNumPontos.Text = Info.NumPontos;
                txtNumTotensAtual.Text = Info.NumTotensAtual;
                txtNumTotensNovo.Text = Info.NumTotensNovo;
                txtDscTotensInstalado.Text = Info.DscTotensInstalado;
                txtDscInfoComplem.Text = Info.DscInfoComplem;
                txtCodLog.Text = Info.CodLog;
                txtDscEndereco.Text = Info.NomLogradouro;
                txtNumLogradouro.Text = Info.NumLogradouro;
                txtCodBairro.Text = Info.CodBairro;
                ddlIndOnline.SelectedValue = Info.IndOnline;
                txtNumRaio.Text = Info.NumRaio;
                ddlBairro.SelectedValue = txtCodBairro.Text;
                txtNumMbps.Text = Info.Mbps;
                txtNumSubdistrito.Text = Info.NumSubdistrito;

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

                btnAlertRadio.Visible = true;
                lblTitulo.Text = "Atualizar Wifi Livre";
                txtTipo.Text = "Atualizar";
                btnAcaoMapa.Text = "Atualizar";
                btnMapa.Visible = true;
                btnAcaoMapa.Visible = true;
            }
            
            
            ScriptManager.RegisterStartupScript(this, GetType(), "esconderLoading", "esconderLoading();", true);
        }
        protected void btnAdicionar_Click(object sender, EventArgs e)
        {
            txtTipo.Text = "Adicionar";
            divListar.Visible = false;
            divEditar.Visible = true;
            btnAlertRadio.Visible = true;
            btnAcaoMapa.Text = "Adicionar";
            txtDscLatitude.Text = "-23,";
            txtDscLongitude.Text = "-46,";
            lblTitulo.Text = "Adicionar Wifi Livre";
        }
        protected void btnAcao_Click(object sender, EventArgs e)
        {
            Formatacao formatacao = new Formatacao();
            WifiLivreInfo Info = new WifiLivreInfo();

            if (Valida())
            {
                Info.ID = txtID.Text;
                Info.NomLocal = txtNomLocal.Text;
                Info.TpoLocal = txtTpoLocal.Text;
                Info.NroQuantidade = txtNroQuantidade.Text;
                Info.DscApelidoNocWcs = txtDscApelidoNocWcs.Text;
                Info.DscStatus = txtDscStatus.Text;
                Info.DtaOperacao = txtDtaOperacao.Text;
                Info.DscQuadroEletrico = txtDscQuadroEletrico.Text;
                Info.DscWifiCh = txtDscWifiCh.Text;
                Info.DscPoste = txtDscPoste.Text;
                Info.NumPontos = txtNumPontos.Text;
                Info.NumTotensAtual = txtNumTotensAtual.Text;
                Info.NumTotensNovo = txtNumTotensNovo.Text;
                Info.DscTotensInstalado = txtDscTotensInstalado.Text;
                Info.DscInfoComplem = txtDscInfoComplem.Text;
                Info.CodLog = txtCodLog.Text;
                Info.NumLogradouro = txtNumLogradouro.Text;
                if (!(ddlBairro.SelectedItem == null))
                {
                    Info.CodBairro = ddlBairro.SelectedItem.Value;
                }
                else
                {
                    Info.CodBairro = "";
                }
                Info.IndOnline = ddlIndOnline.Text;
                Info.NumRaio = txtNumRaio.Text;
                Info.DscLatitude = formatacao.FormataCoordenadas(txtDscLatitude.Text);
                Info.DscLongitude = formatacao.FormataCoordenadas(txtDscLongitude.Text);
                Info.Mbps = txtNumMbps.Text;
                Info.NumSubdistrito = txtNumSubdistrito.Text;
                Info.TpoGeometria = hdfSelecao.Value;

                switch (txtTipo.Text)
                {
                    case "Adicionar":
                        new WifiLivreDAL().Incluir(Info);
                        break;
                    case "Atualizar":
                        new WifiLivreDAL().Alterar(Info);
                        lblTitulo.Text = "Atualizar Wifi Livre";
                        break;
                }

                lblTitulo.Text = "Gerenciar Wifi Livre";
                CarregarGrid();
                LimparCampos();
                ScriptManager.RegisterStartupScript(this, GetType(), "esconderLoading", "esconderLoading();", true);

                divListar.Visible = true;
                divEditar.Visible = false;
                divMapa.Visible = false;
                divBotoesMapa.Visible = false;
                btnAlertRadio.Visible = true;
                RecarregarSemPostBack(btnAcaoMapa.Text == "Adicionar" ? "adicionado" : "atualizado");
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
        protected void txtDscEndereco_TextChanged(object sender, EventArgs e)
        {
            txtCodLog.Text = string.Empty;
            txtNumLogradouro.Text = string.Empty;
            ddlBairro.Items.Clear();
            txtDscLatitude.Text = "-23,";
            txtDscLongitude.Text = "-46,";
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
                    ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                    "swalPadrao('Atenção!', 'O nome de Logradouro não existe', 'warning');", true);

                    txtDscEndereco.Text = string.Empty;
                    txtCodLog.Text = string.Empty;
                }
            }
            else
            {
                string[] logradouroItems = GetCompletionLogradouro(txtDscEndereco.Text, 10, "contextKey");
                if (!logradouroItems.Any(item => item.Contains(txtDscEndereco.Text.ToUpper())))
                {
                    ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                    "swalPadrao('Atenção!', 'O nome de Logradouro não existe', 'warning');", true);

                    txtDscEndereco.Text = string.Empty;
                    txtCodLog.Text = string.Empty;
                }
            }
            if (txtCodLog.Text != "")
            {
                CarregarBairros(txtCodLog.Text);
            }
            descerpag(1000);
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
                divBotoesMapa.Visible = false;

                txtNomLocal.Enabled = true;
                txtTpoLocal.Enabled = true;
                txtNroQuantidade.Enabled = true;
                txtDscApelidoNocWcs.Enabled = true;
                txtDscStatus.Enabled = true;
                txtDtaOperacao.Enabled = true;
                txtDscQuadroEletrico.Enabled = true;
                txtDscWifiCh.Enabled = true;
                txtDscPoste.Enabled = true;
                txtNumPontos.Enabled = true;
                txtNumTotensAtual.Enabled = true;
                txtNumTotensNovo.Enabled = true;
                txtDscTotensInstalado.Enabled = true;
                txtDscInfoComplem.Enabled = true;
                txtDscEndereco.Enabled = true;
                txtNumLogradouro.Enabled = true;
                ddlBairro.Enabled = true;
                txtDscLatitude.Enabled = true;
                txtDscLongitude.Enabled = true;
                ddlIndOnline.Enabled = true;
                txtNumRaio.Enabled = true;

                txtNumSubdistrito.Enabled = false;
                txtNumMbps.Enabled = false;

                btnAcaoMapa.Visible = true;
                btnAlertRadio.Visible = true;
                hdfSelecao.Value = "";
                ScriptManager.RegisterStartupScript(this, GetType(), "esconderLoading", "esconderLoading();", true);
            }
            else if (divEditar.Visible && hdfSelecao.Value != "undefined")
            {
                if (txtTipo.Text == "Deletar")
                {
                    ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                       "swalPadrao('Atenção!', 'Apos clicar em Excluir não é possivel recuperar os dados', 'warning')", true);
                    divEditar.Visible = true;
                    divMapa.Visible = true;
                    divBotoesMapa.Visible = true;
                    btnAcaoMapa.Visible = false;


                    txtNomLocal.Enabled = false;
                    txtTpoLocal.Enabled = false;
                    txtNroQuantidade.Enabled = false;
                    txtDscApelidoNocWcs.Enabled = false;
                    txtDscStatus.Enabled = false;
                    txtDtaOperacao.Enabled = false;
                    txtDscQuadroEletrico.Enabled = false;
                    txtDscWifiCh.Enabled = false;
                    txtDscPoste.Enabled = false;
                    txtNumPontos.Enabled = false;
                    txtNumTotensAtual.Enabled = false;
                    txtNumTotensNovo.Enabled = false;
                    txtDscTotensInstalado.Enabled = false;
                    txtDscInfoComplem.Enabled = false;
                    txtDscEndereco.Enabled = false;
                    txtNumLogradouro.Enabled = false;
                    ddlBairro.Enabled = false;
                    txtDscLatitude.Enabled = false;
                    txtDscLongitude.Enabled = false;
                    ddlIndOnline.Enabled = false;
                    txtNumRaio.Enabled = false;
                    txtNumSubdistrito.Enabled = false;
                    txtNumMbps.Enabled = false;

                    btnAlertRadio.Visible = false;
                    LatLong();
                    ScriptManager.RegisterStartupScript(this, GetType(), "esconderLoading", "esconderLoading();", true);
                }
                else if (Valida())
                {
                    if (hdfSelecao.Value == "LatLong")
                    {
                        if (txtDscLatitude.Text.Length < 6 || txtDscLongitude.Text.Length < 6)
                        {
                            ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                            "swalPadrao('Atenção!', 'Latitude e longitude incompletas, digite valores válidos.', 'warning');", true);
                            return;
                        }

                        CarregaEnderecoPorLatLong(txtDscLatitude.Text, txtDscLongitude.Text);
                    }
                    divEditar.Visible = true;
                    divMapa.Visible = true;
                    divBotoesMapa.Visible = true;
                    btnAcaoMapa.Visible = true;

                    txtNomLocal.Enabled = false;
                    txtTpoLocal.Enabled = false;
                    txtNroQuantidade.Enabled = false;
                    txtDscApelidoNocWcs.Enabled = false;
                    txtDscStatus.Enabled = false;
                    txtDtaOperacao.Enabled = false;
                    txtDscQuadroEletrico.Enabled = false;
                    txtDscWifiCh.Enabled = false;
                    txtDscPoste.Enabled = false;
                    txtNumPontos.Enabled = false;
                    txtNumTotensAtual.Enabled = false;
                    txtNumTotensNovo.Enabled = false;
                    txtDscTotensInstalado.Enabled = false;
                    txtDscInfoComplem.Enabled = false;
                    txtDscEndereco.Enabled = false;
                    txtNumLogradouro.Enabled = false;
                    ddlBairro.Enabled = false;
                    txtDscLatitude.Enabled = false;
                    txtDscLongitude.Enabled = false;
                    ddlIndOnline.Enabled = false;
                    txtNumRaio.Enabled = false;
                    txtNumSubdistrito.Enabled = false;
                    txtNumMbps.Enabled = false;

                    ScriptManager.RegisterStartupScript(this, GetType(), "esconderLoading", "esconderLoading();", true);
                    btnAlertRadio.Visible = false;
                    LatLong();
                }
            }
        }
        private void LimparCampos()
        {
            txtNomLocal.Text = string.Empty;
            txtTpoLocal.Text = string.Empty;
            txtNroQuantidade.Text = string.Empty;
            txtDscApelidoNocWcs.Text = string.Empty;
            txtDscStatus.Text = string.Empty;
            txtDtaOperacao.Text = string.Empty;
            txtDscQuadroEletrico.Text = string.Empty;
            txtDscWifiCh.Text = string.Empty;
            txtDscPoste.Text = string.Empty;
            txtNumPontos.Text = string.Empty;
            txtNumTotensAtual.Text = string.Empty;
            txtNumTotensNovo.Text = string.Empty;
            txtDscTotensInstalado.Text = string.Empty;
            txtDscInfoComplem.Text = string.Empty;
            txtDscEndereco.Text = string.Empty;
            txtNumLogradouro.Text = string.Empty;
            ddlBairro.SelectedIndex = -1;
            txtDscLatitude.Text = string.Empty;
            txtDscLongitude.Text = string.Empty;
            ddlIndOnline.Text = string.Empty;
            txtNumRaio.Text = string.Empty;
            txtNumSubdistrito.Text = string.Empty;
            txtNumMbps.Text = string.Empty;


            txtNomLocal.Enabled = true;
            txtTpoLocal.Enabled = true;
            txtNroQuantidade.Enabled = true;
            txtDscApelidoNocWcs.Enabled = true;
            txtDscStatus.Enabled = true;
            txtDtaOperacao.Enabled = true;
            txtDscQuadroEletrico.Enabled = true;
            txtDscWifiCh.Enabled = true;
            txtDscPoste.Enabled = true;
            txtNumPontos.Enabled = true;
            txtNumTotensAtual.Enabled = true;
            txtNumTotensNovo.Enabled = true;
            txtDscTotensInstalado.Enabled = true;
            txtDscInfoComplem.Enabled = true;
            txtDscEndereco.Enabled = true;
            txtNumLogradouro.Enabled = true;
            ddlBairro.Enabled = true;
            txtDscLatitude.Enabled = true;
            txtDscLongitude.Enabled = true;
            ddlIndOnline.Enabled = true;
            txtNumRaio.Enabled = true;
            txtNumSubdistrito.Enabled = true;
            txtNumMbps.Enabled = true;
            ddlBairro.Items.Clear();
        }
        private bool Valida()
        {
            Validacao validador = new Validacao();
            List<string> mensagensErro = new List<string>();
            List<string> camposErro = new List<string>();

            // ID (somente ao atualizar)
            if (txtTipo.Text == "Atualizar")
            {
                if (!validador.ValidaTXT(this, txtID, string.Empty))
                {
                    mensagensErro.Add("- ID deve ser Informado.");
                    camposErro.Add("txtID");
                }
            }

            if (!validador.ValidaTXT(this, txtTpoLocal, string.Empty))
            {
                mensagensErro.Add("- O tipo do local deve ser informado.");
                camposErro.Add("txtTpoLocal");
            }

            if (!validador.ValidaTXT(this, txtNomLocal, string.Empty))
            {
                mensagensErro.Add("- O nome do local deve ser informado.");
                camposErro.Add("txtNomLocal");
            }

            if (!validador.ValidaTXT(this, txtDscStatus, string.Empty))
            {
                mensagensErro.Add("- O status deve ser informado.");
                camposErro.Add("txtDscStatus");
            }

            if (!validador.ValidaDataTXT(this, txtDtaOperacao, string.Empty))
            {
                mensagensErro.Add("- A data de operação deve ser informada.");
                camposErro.Add("txtDtaOperacao");
            }

            if (!validador.ValidaDDL(this, ddlIndOnline, string.Empty))
            {
                mensagensErro.Add("- O indicador Online deve ser informado.");
                camposErro.Add("ddlIndOnline");
            }            

            if (!validador.ValidaTXT(this, txtNumRaio, string.Empty))
            {
                mensagensErro.Add("- O raio deve ser informado.");
                camposErro.Add("txtNumRaio");
            }
            
            if(hdfSelecao.Value == "LogNum")
            {
                if (!validador.ValidaTXT(this, txtDscEndereco, string.Empty))
                {
                    mensagensErro.Add("- O nome do logradouro deve ser informado.");
                    camposErro.Add("txtDscEndereco");
                }

                if (!validador.ValidaTXT(this, txtCodLog, string.Empty))
                {
                    mensagensErro.Add("- O nome do logradouro deve ser selecionado pela lista.");
                    camposErro.Add("txtCodLog");
                }

                string[] logradouroItems1 = GetCompletionLogradouro(txtDscEndereco.Text, 10, "contextKey");
                if (!logradouroItems1.Any(item => item.Contains(txtDscEndereco.Text.ToUpper())))
                {
                    divMapa.Visible = false;
                    divBotoesMapa.Visible = false;
                    divBotoesMapa.Visible = false;
                    mensagensErro.Add("Nome de Logradouro não existe!");
                    camposErro.Add("txtDscEndereco");
                }

                if (!validador.ValidaTXT(this, txtNumLogradouro, string.Empty))
                {
                    mensagensErro.Add("- O número do local deve ser informado.");
                    camposErro.Add("txtNumLogradouro");
                }

                if (!validador.ValidaTXT(this, txtCodBairro, string.Empty))
                {
                    mensagensErro.Add("- O bairro deve ser informado.");
                    camposErro.Add("ddlBairro");
                }                
            }           

            if (!validador.ValidaTXT(this, txtDscLatitude, string.Empty))
            {
                mensagensErro.Add("- A latitude deve ser informada.");
                camposErro.Add("txtDscLatitude");
            }

            if (!validador.ValidaTXT(this, txtDscLongitude, string.Empty))
            {
                mensagensErro.Add("- A longitude deve ser informada.");
                camposErro.Add("txtDscLongitude");
            }

            // Exibir erros acumulados
            if (mensagensErro.Count > 0)
            {
                validador.DisparaMensagemErro(this, mensagensErro, camposErro);
                return false;
            }

            return true;
        }

        protected void btnExcluir_Click(object sender, EventArgs e)
        {
            new WifiLivreDAL().Deletar(hfIdRegistro1.Value);
            btnAcaoMapa.Text = "Excluir";
            lblTitulo.Text = "Deletar Wifi Livre";
            divListar.Visible = true;
            divEditar.Visible = false;
            divMapa.Visible = false;
            divBotoesMapa.Visible = false;
            //btnAlertRadio.Visible = true;
            txtDscEndereco.Enabled = true;
            CarregarGrid();

            LimparCampos();
            ScriptManager.RegisterStartupScript(this, GetType(), "esconderLoading", "esconderLoading();", true);
            RecarregarSemPostBack("excluído");
        }
        public void descerpag(int n)
        {
            ScriptManager.RegisterStartupScript(this, GetType(), "scrollDown", $"window.scrollBy(0,{n});", true);
        }
        private void LatLong()
        {
            Formatacao formatacao = new Formatacao();
            //Valida();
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

                        txtDscLatitude.Text = latitude;
                        txtDscLongitude.Text = longitude;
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
                
            }
            else if (txtLatLong == "LatLong")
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

                    txtNomLocal.Enabled = true;
                    txtTpoLocal.Enabled = true;
                    txtNroQuantidade.Enabled = true;
                    txtDscApelidoNocWcs.Enabled = true;
                    txtDscStatus.Enabled = true;
                    txtDtaOperacao.Enabled = true;
                    txtDscQuadroEletrico.Enabled = true;
                    txtDscWifiCh.Enabled = true;
                    txtDscPoste.Enabled = true;
                    txtNumPontos.Enabled = true;
                    txtNumTotensAtual.Enabled = true;
                    txtNumTotensNovo.Enabled = true;
                    txtDscTotensInstalado.Enabled = true;
                    txtDscInfoComplem.Enabled = true;
                    txtDscEndereco.Enabled = true;
                    txtNumLogradouro.Enabled = true;
                    ddlBairro.Enabled = true;
                    txtDscLatitude.Enabled = true;
                    txtDscLongitude.Enabled = true;
                    ddlIndOnline.Enabled = true;
                    txtNumRaio.Enabled = true;
                    txtNumSubdistrito.Enabled = true;
                    txtNumMbps.Enabled = true;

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

            descerpag(2000);

        }
        protected void btnOkMapa_Click(object sender, EventArgs e)
        {
            latitude = txtDscLatitude.Text;
            longitude = txtDscLongitude.Text;

            ScriptManager.RegisterStartupScript(this, GetType(), @"mostrarMapa", "document.getElementById('" + btnAcao.ClientID + @"').click();", true);
        }
        protected void btnCliqueMapa_Click(object sender, EventArgs e)
        {
            if (Valida())
            {
                ScriptManager.RegisterStartupScript(this, GetType(), @"AbrirModal", "openModal();", true);
            }
        }

        protected void RecarregarSemPostBack(string operacao)
        {
            Response.Redirect(Request.Url.AbsolutePath + "?msg=" + operacao);
        }

        protected void CarregaEnderecoPorLatLong(string lat, string lon)
        {
            if (!string.IsNullOrEmpty(lat) && !string.IsNullOrEmpty(lon))
            {
                MapaServices mapaService = new MapaServices();
                lat = lat.Any(c => c == ',') ? lat.Replace(',', '.') : lat;
                lon = lon.Any(c => c == ',') ? lon.Replace(',', '.') : lon;

                Endereco endereco = mapaService.ObterEndereco(lat, lon).GetAwaiter().GetResult();
                if (!string.IsNullOrEmpty(endereco.Logradouro) && !string.IsNullOrEmpty(endereco.Bairro))
                {
                    var itens = GetCompletionLogradouro(endereco.Logradouro, 10, "contextkey");
                    if (itens.Length > 0)
                    {
                        var enderecoNomLog1 = itens[0];
                        txtDscEndereco.Text = enderecoNomLog1;
                        var codLog1 = enderecoNomLog1.Substring(enderecoNomLog1.LastIndexOf("-") + 1, enderecoNomLog1.Length - enderecoNomLog1.LastIndexOf("-") - 1);
                        txtCodLog.Text = codLog1;
                        CarregarBairros(codLog1);
                        ddlBairro.Items.FindByText(endereco.Bairro).Selected = true;
                    }
                    else
                    {
                        txtDscEndereco.Text = "";
                        txtCodLog.Text = "";
                    }
                }
            }
        }
    }
}