using Oracle.ManagedDataAccess.Client;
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
    public partial class Monitoramento : PageBase
    {
        protected string latitude;
        protected string longitude;
        protected void Page_Load(object sender, EventArgs e)
        {
            // Define qual permissão é necessária para acessar essa página
            PermissaoNecessaria = "TecnologiaCameraMonit";
            //Botão Voltar
            BotaoVoltar.Click += BotaoVoltar_Click;

            if (!IsPostBack)
            {
                lblTitulo.Text = "Gerenciar Câmeras de Monitoramento";
                CarregarGrid();
                divVia.Visible = false;
                divCruzamento.Visible = false;
                divListar.Visible = true;
                divEditar.Visible = false;
                divMapa.Visible = false;
                divBotoesMapa.Visible = false;
                CarregarCombo();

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

            if (divMapa.Visible && !string.IsNullOrEmpty(txtLatitude.Text) && !string.IsNullOrEmpty(txtLongitude.Text))
            {
                latitude = txtLatitude.Text;
                longitude = txtLongitude.Text;
            }
        }
        protected void BotaoVoltar_Click(object sender, EventArgs e)
        {
            if (divListar.Visible)
            {
                Response.Redirect("~/AreaRestrita/MenuTecnologia.aspx");
                LimparCampos();
            }
            else if (divEditar.Visible)
            {
                if (divMapa.Visible)
                {
                    divEditar.Visible = true;
                    divMapa.Visible = false;
                    divBotoesMapa.Visible = false;

                    txtCodCamera.Enabled = true;
                    txtDscCamera.Enabled = true;
                    txtUrlCamera.Enabled = true;
                    ddlTipoCamera.Enabled = true;
                    dllGeometria.Enabled = true;
                    txtNomLog1.Enabled = true;
                    txtNumLog1.Enabled = true;
                    txtNomLog2.Enabled = true;
                    ddlBairro.Enabled = true;
                    txtLatitude.Enabled = true;
                    txtLongitude.Enabled = true;
                    
                    btnAlertRadio.Visible = true;
                }
                else
                {
                    LimparCampos();
                    divListar.Visible = true;
                    lblTitulo.Text = "Gerenciar Câmera de Monitoramento";
                    divEditar.Visible = false;

                }
            }
        }
        protected void btnTabelaDados1_Click(object sender, EventArgs e)
        {
            if (hfAcao1.Value == "excluir")
            {
                ScriptManager.RegisterStartupScript(this, GetType(), "swalConfirm", "swalConfirm();", true);
            }
            else if (hfAcao1.Value == "editar")
            {
                LimparCampos();
                divListar.Visible = false;
                divEditar.Visible = true;
                txtID.Text = hfIdRegistro1.Value;
                MonitoramentoInfo Info = new MonitoramentoInfo();
                txtTipo.Text = "Atualizar";
                lblTitulo.Text = "Atualizar Câmera de Monitoramento";
                Info = new MonitoramentoDAL().Selecionar(txtID.Text);
                if (Info.CodLog1 != "")
                {
                    CarregarBairros(Info.CodLog1);
                }
                txtID.Text = Info.ID;
                txtCodCamera.Text = Info.CodCamera;
                txtUrlCamera.Text = Info.DscUrlCamera;
                ddlTipoCamera.SelectedIndex = ddlTipoCamera.Items.IndexOf(ddlTipoCamera.Items.FindByValue(Info.IndTipoCamera));
                ddlStatus.SelectedIndex = ddlStatus.Items.IndexOf(ddlStatus.Items.FindByValue(Info.IndAtivo));
                txtNomLog1.Text = Info.NomLog1;
                txtCodLog1.Text = Info.CodLog1;
                txtNumLog1.Text = Info.NumLog1;
                txtNomLog2.Text = Info.NomLog2;
                txtCodLog2.Text = Info.CodLog2;
                ddlBairro.SelectedIndex = ddlBairro.Items.IndexOf(ddlBairro.Items.FindByValue(Info.CodBairro));
                txtDscCamera.Text = Info.DscLocal;
                txtDscEndereco.Text = Info.DscEndereco;
                if (Info.CodLog2 == "0" && (Info.NumLog1 != ""))
                {
                    dllGeometria.SelectedIndex = dllGeometria.Items.IndexOf(dllGeometria.Items.FindByText("Via"));
                    divVia.Visible = true;
                }
                else if (Info.CodLog2 != "0" && (Info.NumLog1 == "0"))
                {
                    dllGeometria.SelectedIndex = dllGeometria.Items.IndexOf(dllGeometria.Items.FindByText("Cruzamento"));
                    divCruzamento.Visible = true;
                }
                if (Info.Latitude == "")
                {
                    txtLatitude.Text = "-23,";
                }
                else
                {
                    txtLatitude.Text = Info.Latitude;
                }
                if (Info.Longitude == "")
                {
                    txtLongitude.Text = "-46,";
                }
                else
                {
                    txtLongitude.Text = Info.Longitude;
                }
                ScriptManager.RegisterStartupScript(this, GetType(), "esconderLoading", "esconderLoading();", true);
            }
        }
        protected void btnAdicionar_Click(object sender, EventArgs e)
        {
            LimparCampos();
            txtTipo.Text = "Adicionar";
            divListar.Visible = false;
            divEditar.Visible = true;
            lblTitulo.Text = "Adicionar Câmera de Monitoramento";

        }
        protected void btnAcao_Click(object sender, EventArgs e)
        {
            Formatacao formatacao = new Formatacao();
            MonitoramentoInfo Info = new MonitoramentoInfo();

            if (Valida("posCliqueMapa"))
            {
                Info.ID = txtID.Text;
                Info.CodCamera = txtCodCamera.Text;
                Info.DscUrlCamera = txtUrlCamera.Text;
                Info.IndTipoCamera = ddlTipoCamera.SelectedItem.Value;
                Info.IndAtivo = ddlStatus.SelectedItem.Value;
                Info.CodLog1 = txtCodLog1.Text;
                Info.NumLog1 = txtNumLog1.Text;
                Info.CodLog2 = txtCodLog2.Text;
                Info.NomLog1 = txtNomLog1.Text.Contains("-") ? txtNomLog1.Text.Substring(0, txtNomLog1.Text.LastIndexOf("-")) : txtNomLog1.Text;
                Info.NomLog2 = txtNomLog2.Text.Contains("-") ? txtNomLog2.Text.Substring(0, txtNomLog2.Text.LastIndexOf("-")) : txtNomLog2.Text;
                Info.CodBairro = !string.IsNullOrEmpty(txtCodLog1.Text) ? ddlBairro.SelectedItem.Value : "0";
                Info.DscLocal = txtDscCamera.Text;
                if (divVia.Visible == true && divCruzamento.Visible == false && !string.IsNullOrEmpty(txtCodLog1.Text))
                {
                    Info.DscEndereco = Info.NomLog1 + (!string.IsNullOrEmpty(Info.NumLog1) ? $", {Info.NumLog1}" : "") + " - " + ddlBairro.SelectedItem.Text;
                }
                else if (divVia.Visible == false && divCruzamento.Visible == true && !string.IsNullOrEmpty(txtCodLog1.Text))
                {
                    Info.DscEndereco = Info.NomLog2 + " x " + Info.NomLog2 + " - " + ddlBairro.SelectedItem.Text;
                }
                Info.Latitude = formatacao.FormataCoordenadas(txtLatitude.Text);
                Info.Longitude = formatacao.FormataCoordenadas(txtLongitude.Text);
                if (hdfSelecao.Value == "LatLong")
                {
                    Info.TipoGeometria = hdfSelecao.Value;
                }
                else if (hdfSelecao.Value == "LogNum")
                {
                    Info.TipoGeometria = dllGeometria.SelectedValue;
                }
                switch (txtTipo.Text)
                {
                    case "Adicionar":
                        new MonitoramentoDAL().Incluir(Info);
                        break;
                    case "Atualizar":

                        new MonitoramentoDAL().Alterar(Info);
                        break;
                }
                divListar.Visible = true;
                divEditar.Visible = false;
                divMapa.Visible = false;
                divBotoesMapa.Visible = false;
                txtNomLog1.Enabled = true;
                txtNomLog2.Enabled = true;
                btnAlertRadio.Visible = true;
                CarregarGrid();
                CarregarCombo();
                ScriptManager.RegisterStartupScript(this, GetType(), "esconderLoading", "esconderLoading();", true);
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
        protected void txtNomLog1_TextChanged(object sender, EventArgs e)
        {
            txtCodLog1.Text = string.Empty;
            txtNumLog1.Text = string.Empty;
            ddlBairro.Items.Clear();
            txtLatitude.Text = "-23,";
            txtLongitude.Text = "-46,";
            if (txtNomLog1.Text.Contains(" - "))
            {
                string nome_log = txtNomLog1.Text;
                int posicaoCaractere = nome_log.LastIndexOf("- ");
                string conteudoAntes = nome_log.Substring(0, posicaoCaractere).Trim();
                nome_log = nome_log.Substring(posicaoCaractere + 1);
                txtCodLog1.Text = nome_log.Trim();
                txtNomLog1.Text = conteudoAntes;

                string[] logradouroItems = GetCompletionLogradouro(txtNomLog1.Text, 10, "contextKey");
                if (!logradouroItems.Any(item => item.Contains(txtNomLog1.Text.ToUpper())))
                {
                    ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                    "swalPadrao('Atenção!', 'O nome de Logradouro não existe', 'warning');", true);

                    txtNomLog1.Text = string.Empty;
                    txtCodLog1.Text = string.Empty;
                }
            }
            else
            {
                string[] logradouroItems = GetCompletionLogradouro(txtNomLog1.Text, 10, "contextKey");
                if (!logradouroItems.Any(item => item.Contains(txtNomLog1.Text.ToUpper())))
                {
                    ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                    "swalPadrao('Atenção!', 'O nome de Logradouro não existe', 'warning');", true);

                    txtNomLog1.Text = string.Empty;
                    txtCodLog1.Text = string.Empty;
                }
            }
            if (txtCodLog1.Text != "")
            {
                CarregarBairros(txtCodLog1.Text);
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

                string[] logradouroItems = GetCompletionLogradouro(txtNomLog2.Text, 10, "contextKey");
                if (!logradouroItems.Any(item => item.Contains(txtNomLog2.Text.ToUpper())))
                {
                    ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                    "swalPadrao('Atenção!', 'O nome de Logradouro não existe', 'warning');", true);

                    txtNomLog2.Text = string.Empty;
                    txtCodLog2.Text = string.Empty;
                }
            }
            else
            {
                string[] logradouroItems = GetCompletionLogradouro(txtNomLog2.Text, 10, "contextKey");
                if (!logradouroItems.Any(item => item.Contains(txtNomLog2.Text.ToUpper())))
                {
                    ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                    "swalPadrao('Atenção!', 'O nome de Logradouro não existe', 'warning');", true);

                    txtNomLog2.Text = string.Empty;
                    txtCodLog2.Text = string.Empty;
                }
            }
        }
        protected void btnMapa_Click(object sender, EventArgs e)
        {
            txtNomLog1.Enabled = true;
            txtNomLog2.Enabled = true;

            if (divMapa.Visible && divEditar.Visible)
            {
                divEditar.Visible = true;
                divMapa.Visible = false;
                divBotoesMapa.Visible = false;

                txtCodCamera.Enabled = true;
                txtDscCamera.Enabled = true;
                txtUrlCamera.Enabled = true;
                ddlTipoCamera.Enabled = true;
                ddlStatus.Enabled = true;
                dllGeometria.Enabled = true;
                txtNomLog1.Enabled = true;
                txtNumLog1.Enabled = true;
                txtNomLog2.Enabled = true;
                ddlBairro.Enabled = true;
                txtLatitude.Enabled = true;
                txtLongitude.Enabled = true;

                btnAcaoMapa.Visible = true;
                btnAlertRadio.Visible = true;
                hdfSelecao.Value = "";
                ScriptManager.RegisterStartupScript(this, GetType(), "esconderLoading", "esconderLoading();", true);
            }
            else if (divEditar.Visible)
            {                
                if (Valida() && hdfSelecao.Value != "undefined")
                {
                    if (hdfSelecao.Value == "LatLong")
                    {
                        if (txtLatitude.Text.Length < 6 || txtLongitude.Text.Length < 6)
                        {
                            ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                            "swalPadrao('Atenção!', 'Latitude e longitude incompletas, digite valores válidos.', 'warning');", true);
                            return;
                        }

                        CarregaEnderecoPorLatLong(txtLatitude.Text, txtLongitude.Text);
                    }
                    divEditar.Visible = true;
                    divMapa.Visible = true;
                    divBotoesMapa.Visible = true;
                    btnAcaoMapa.Visible = true;
                    LatLong();
                    txtLatitude.Text = latitude;
                    txtLongitude.Text = longitude;
                    txtCodCamera.Enabled = false;
                    txtDscCamera.Enabled = false;
                    txtUrlCamera.Enabled = false;
                    ddlTipoCamera.Enabled = false;
                    ddlStatus.Enabled = false;
                    dllGeometria.Enabled = false;
                    txtNomLog1.Enabled = false;
                    txtNumLog1.Enabled = false;
                    if ((dllGeometria.SelectedItem.Text == "Cruzamento" && hdfSelecao.Value == "LatLong") && 
                        (string.IsNullOrEmpty(txtNomLog2.Text) || txtNomLog2.Text == txtNomLog1.Text))
                        txtNomLog2.Enabled = true;
                    else
                        txtNomLog2.Enabled = false;
                    ddlBairro.Enabled = false;
                    txtLatitude.Enabled = false;
                    txtLongitude.Enabled = false;

                    descerpag(1000);
                    btnAlertRadio.Visible = false;
                    btnAcaoMapa.Text = txtTipo.Text;
                    ScriptManager.RegisterStartupScript(this, GetType(), "esconderLoading", "esconderLoading();", true);
                }

            }
        }
        private void LimparCampos()
        {
            txtID.Text = string.Empty;
            txtCodCamera.Text = string.Empty;
            txtUrlCamera.Text = string.Empty;
            ddlTipoCamera.SelectedIndex = -1;
            ddlStatus.SelectedIndex = -1;
            dllGeometria.SelectedIndex = -1;
            txtNomLog1.Text = string.Empty;
            txtCodLog1.Text = string.Empty;
            txtNumLog1.Text = string.Empty;
            txtNomLog2.Text = string.Empty;
            txtCodLog2.Text = string.Empty;
            ddlBairro.SelectedIndex = -1;
            txtDscEndereco.Text = string.Empty;
            txtDscCamera.Text = string.Empty;
            txtLatitude.Text = "-23,";
            txtLongitude.Text = "-46,";

            txtID.Enabled = true;
            txtCodCamera.Enabled = true;
            txtUrlCamera.Enabled = true;
            ddlTipoCamera.Enabled = true;
            dllGeometria.Enabled = true;
            ddlStatus.Enabled = true;
            txtNomLog1.Enabled = true;
            txtCodLog1.Enabled = true;
            txtNumLog1.Enabled = true;
            txtNomLog2.Enabled = true;
            txtCodLog2.Enabled = true;
            ddlBairro.Enabled = true;
            txtDscEndereco.Enabled = true;
            txtDscCamera.Enabled = true;
            txtLatitude.Enabled = true;
            txtLongitude.Enabled = true;

            divVia.Visible = false;
            divCruzamento.Visible = false;
        }
        private void CarregarGrid()
        {
            DataTable dt = new MonitoramentoDAL().Listar();

            if (dt.Rows.Count > 0)
            {
                rptTabelaDados1.DataSource = dt;
                rptTabelaDados1.DataBind();
            }
            else
            {
                ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                "swalPadrao('Atenção!', 'Nenhuma câmera encontrado.', 'warning')", true);
            }
        }
        private void CarregarGridTipo()
        {
            DataTable dt1 = new MonitoramentoDAL().Listar_Tipo();
            if (dt1.Rows.Count > 0)
            {
                rptTabelaDados2.DataSource = dt1;
                rptTabelaDados2.DataBind();
            }
            else
            {
                ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                "swalPadrao('Atenção!', 'Nenhum tipo de câmera encontrado.', 'warning')", true);
            }
        }
        private void CarregarCombo()
        {
            DataTable dt = new MonitoramentoDAL().ComboTipo();
            ddlTipoCamera.DataSource = dt;
            ddlTipoCamera.DataBind();
            ddlTipoCamera.Items.Insert(0, new ListItem("Selecione", ""));
        }
        private bool Valida(string tipoValidacao = "")
        {
            Validacao validador = new Validacao();
            List<string> mensagensErro = new List<string>();
            List<string> camposErro = new List<string>();

            // Código da Câmera
            if (!validador.ValidaTXT(this, txtCodCamera, string.Empty))
            {
                mensagensErro.Add("- O código da Câmera deve ser informado.");
                camposErro.Add("txtCodCamera");
            }
            
            // Tipo da Câmera
            if (!validador.ValidaDDL(this, ddlTipoCamera, string.Empty))
            {
                mensagensErro.Add("- O tipo da câmera deve ser informado.");
                camposErro.Add("ddlTipoCamera");
            }

            // Via ou Cruzamento
            if (!validador.ValidaDDL(this, dllGeometria, string.Empty))
            {
                mensagensErro.Add("- Selecione via ou cruzamento.");
                camposErro.Add("dllGeometria");
            }
            else
            {
                if (dllGeometria.SelectedValue == "Via" && hdfSelecao.Value == "LogNum" || tipoValidacao == "posCliqueMapa" && dllGeometria.SelectedValue == "Via")
                {
                    // Nome do Logradouro
                    if (!validador.ValidaTXT(this, txtNomLog1, string.Empty))
                    {
                        mensagensErro.Add("- Nome do Logradouro deve ser informado.");
                        camposErro.Add("txtNomLog1");
                    }
                    else if (!validador.ValidaTXT(this, txtCodLog1, string.Empty))
                    {
                        mensagensErro.Add("- O Logradouro deve ser selecionado pela lista.");
                        camposErro.Add("txtNomLog1");
                    }
                    else if (validador.ValidaTXT(this, txtNomLog1))
                    {
                        string textoPesquisa = "";
                        if (txtNomLog1.Text.Contains("-"))
                        {
                            textoPesquisa = txtNomLog1.Text.Substring(0, txtNomLog1.Text.LastIndexOf("-")).Trim();
                        }
                        string[] logradouroItems1 = GetCompletionLogradouro(textoPesquisa ?? txtNomLog1.Text, 10, "contextKey");
                        if (!logradouroItems1.Any(item => item.Contains(txtNomLog1.Text.ToUpper())))
                        {
                            mensagensErro.Add("- Nome do Logradouro não existe.");
                            camposErro.Add("txtNomLog1");
                        }
                    }

                    // Número do Logradouro
                    if (!validador.ValidaTXT(this, txtNumLog1, string.Empty) && hdfSelecao.Value == "LogNum")
                    {
                        mensagensErro.Add("- Número do Logradouro deve ser informado.");
                        camposErro.Add("txtNumLog1");
                    }
                }
                else if (dllGeometria.SelectedValue == "Cruzamento" && hdfSelecao.Value == "LogNum" || tipoValidacao == "posCliqueMapa" && dllGeometria.SelectedValue == "Cruzamento")
                {
                    // Primeiro Logradouro
                    if (!validador.ValidaTXT(this, txtNomLog1, string.Empty))
                    {
                        mensagensErro.Add("- Nome do Logradouro deve ser informado.");
                        camposErro.Add("txtNomLog1");
                    }
                    if (!validador.ValidaTXT(this, txtCodLog1, string.Empty))
                    {
                        mensagensErro.Add("- O Logradouro deve ser selecionado pela lista.");
                        txtNomLog1.Text = string.Empty;
                        camposErro.Add("txtNomLog1");
                    }
                    else if (string.IsNullOrEmpty(txtCodLog1.Text))
                    {
                        string textoPesquisa = "";
                        if (txtNomLog1.Text.Contains("-"))
                        {
                            textoPesquisa = txtNomLog1.Text.Substring(0, txtNomLog1.Text.LastIndexOf("-"));
                        }
                        string[] logradouroItems1 = GetCompletionLogradouro(textoPesquisa ?? txtNomLog1.Text, 10, "contextKey");
                        if (!logradouroItems1.Any(item => item.Contains(txtNomLog1.Text.ToUpper())))
                        {
                            mensagensErro.Add("- Nome do Logradouro não existe.");
                            camposErro.Add("txtNomLog1");
                        }
                    }

                    // Segundo Logradouro
                    if (!validador.ValidaTXT(this, txtNomLog2, string.Empty))
                    {
                        mensagensErro.Add("- Nome do Segundo Logradouro deve ser informado.");
                        camposErro.Add("txtNomLog2");
                    }
                    if (!validador.ValidaTXT(this, txtCodLog2, string.Empty))
                    {
                        mensagensErro.Add("- O Segundo Logradouro deve ser selecionado pela lista.");
                        camposErro.Add("txtNomLog2");
                    }
                    else if (string.IsNullOrEmpty(txtCodLog2.Text))
                    {
                        string textoPesquisa = "";
                        if (txtNomLog2.Text.Contains("-"))
                        {
                            textoPesquisa = txtNomLog2.Text.Substring(0, txtNomLog2.Text.LastIndexOf("-"));
                        }
                        string[] logradouroItems1 = GetCompletionLogradouro(textoPesquisa ?? txtNomLog2.Text, 10, "contextKey");
                        if (!logradouroItems1.Any(item => item.Contains(txtNomLog2.Text.ToUpper())))
                        {
                            mensagensErro.Add("- Nome do Logradouro não existe.");
                            camposErro.Add("txtNomLog2");
                        }
                    }
                }
            }
            // Ponto de Referência
            if (!validador.ValidaTXT(this, txtDscCamera, string.Empty))
            {
                mensagensErro.Add("- O ponto de referência da câmera deve ser informado.");
                camposErro.Add("txtDscCamera");
            }

            // Latitude
            if (!validador.ValidaTXT(this, txtLatitude, string.Empty))
            {
                mensagensErro.Add("- A Latitude deve ser informada.");
                camposErro.Add("txtLatitude");
            }

            // Longitude
            if (!validador.ValidaTXT(this, txtLongitude, string.Empty))
            {
                mensagensErro.Add("- A Longitude deve ser informada.");
                camposErro.Add("txtLongitude");
            }

            // ID (somente ao atualizar)
            if (txtTipo.Text == "Atualizar")
            {
                if (!validador.ValidaTXT(this, txtID, string.Empty))
                {
                    mensagensErro.Add("- ID deve ser informado.");
                }
            }

            // Exibir erros acumulados
            if (mensagensErro.Count > 0)
            {
                validador.DisparaMensagemErro(this, mensagensErro, camposErro);
                if(tipoValidacao != "posCliqueMapa")
                {
                    divMapa.Visible = false;
                    divBotoesMapa.Visible = false;
                }
                return false;
            }

            return true;
        }
        private void CarregarBairros(string codLog)
        {
            DataTable dt1 = new ConsultaBairrosDAL().ComboBairrosRua(codLog);
            ddlBairro.DataSource = dt1;
            ddlBairro.DataBind();
            ddlBairro.Items.Insert(0, new ListItem("Selecione", ""));


        }
        protected void dllGeometria_SelectedIndexChanged(object sender, EventArgs e)
        {
            descerpag(800);
            if (dllGeometria.SelectedValue == "Via")
            {
                divVia.Visible = true;
                divCruzamento.Visible = false;
                txtCodLog2.Text = null;
                txtNomLog2.Text = null;
            }
            else if (dllGeometria.SelectedValue == "Cruzamento")
            {
                divCruzamento.Visible = true;
                divVia.Visible = false;
                txtNumLog1.Text = null;
            }
            else
            {
                divVia.Visible = false;
                divCruzamento.Visible = false;
                txtCodLog2.Text = null;
                txtNumLog1.Text = null;
                txtNomLog2.Text = null;
            }
        }
        public void descerpag(int n)

        {
            ScriptManager.RegisterStartupScript(this, GetType(), "scrollDown", $"window.scrollBy(0,{n});", true);
        }
        private void LatLong()
        {
            Formatacao formatacao = new Formatacao();
            Valida();
            string txtLatLong = hdfSelecao.Value;
            if (txtLatLong == "LogNum")
            {
                if (divVia.Visible == true && divCruzamento.Visible == false)
                {
                    if (int.TryParse(txtCodLog1.Text, out int codLog) && int.TryParse(txtNumLog1.Text, out int numLog))
                    {

                        DataTable dt = new WebServiceDAL().RetornaLatLongEndereco(codLog, numLog);

                        if (dt.Rows.Count > 0)
                        {
                            latitude = dt.Rows[0]["Latitude"].ToString();
                            longitude = dt.Rows[0]["Longitude"].ToString();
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
                else if (divVia.Visible == false && divCruzamento.Visible == true)
                {
                    if (int.TryParse(txtCodLog1.Text, out int codLog) && int.TryParse(txtCodLog2.Text, out int codlog2))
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
                            "swalPadrao('Atenção!', 'Nenhum registro encontrado.', 'warning')", true);
                        }
                    }

                    else
                    {
                        ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                        "swalPadrao('Atenção!', 'O endereço não foi encontrado.', 'warning')", true);
                    }
                }
            }
            else if (txtLatLong == "LatLong")
            {

                latitude = formatacao.FormataCoordenadas(txtLatitude.Text);
                longitude = formatacao.FormataCoordenadas(txtLongitude.Text);
            }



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
                ScriptManager.RegisterStartupScript(this, GetType(), @"AbrirModalMapa", "openModalMapa();", true);
            }
        }

        #region Modal de tipo
        protected void btnAddTipo_Click(object sender, EventArgs e)
        {
            if(btnAddTipo.Text == "Incluir")
            {
                if (string.IsNullOrWhiteSpace(txtDscTipoCamera.Text))
                {
                    ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                    "swalPadrao('Aviso!', 'Digite um tipo de câmera', 'warning')", true);
                }
                else
                {
                    new MonitoramentoDAL().Incluir_Tipo(txtDscTipoCamera.Text);
                    ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                    "swalPadrao('Sucesso!', 'Inclusão efetuada com sucesso', 'success')", true);
                }
            }
            else if (btnAddTipo.Text == "Alterar")
            {
                if (string.IsNullOrWhiteSpace(txtDscTipoCamera.Text))
                {
                    ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                    "swalPadrao('Aviso!', 'Digite um tipo de câmera', 'warning')", true);
                }
                else
                {
                    new MonitoramentoDAL().Alterar_Tipo(txtID_Tipo.Text, txtDscTipoCamera.Text);
                    ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                    "swalPadrao('Sucesso!', 'Alteração efetuada com sucesso', 'success')", true);
                }
            }
            else if (btnAddTipo.Text == "Excluir")
            {
                try
                {
                    new MonitoramentoDAL().Excluir_Tipo(txtID_Tipo.Text);
                    ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                    "swalPadrao('Sucesso!', 'Exclusão efetuada com sucesso', 'success')", true);
                }
                catch (OracleException ex)
                {
                    if (ex.Number == 20001)
                        ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                        "swalPadrao('Erro!', 'Não foi possível excluir o registro, pois tem referência em outra tabela.', 'error')", true);
                    else
                        ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                        "swalPadrao('Erro!', 'Não foi possível excluir o registro, pois tem referência em outra tabela.', 'error')", true);
                }
            }

            divListar.Visible = true;
            divEditar.Visible = false;
            CarregarGridTipo();
            CarregarCombo();
            txtDscTipoCamera.Text = string.Empty;
            btnAddTipo.Text = "Incluir";
            lblTituloModalTipo.Text = "Gerenciar Tipos de Câmeras";
            modal.Style.Add("display", "flex");
            CarregarGridTipo();
            divGridTipo.Visible = true;
            divAdicionarTipo.Visible = false;
            btnVoltarGerenciar.Visible = false;
            ScriptManager.RegisterStartupScript(this, GetType(), "esconderLoading", "esconderLoading();", true);
        }
        protected void btnTabelaDados2_Click(object sender, EventArgs e)
        {
            modal.Style.Add("display", "flex");
            divGridTipo.Visible = false;
            divAdicionarTipo.Visible = true;
            btnVoltarGerenciar.Visible = true;

            string id = hfIdRegistro2.Value;
            int posicaoCaractere = hfIdRegistro2.Value.IndexOf(",");
            string conteudoAntes = hfIdRegistro2.Value.Substring(0, posicaoCaractere).Trim();
            id = id.Substring(posicaoCaractere + 1);
            txtDscTipoCamera.Text = id.Trim();
            txtID_Tipo.Text = conteudoAntes;

            switch (hfAcao2.Value)
            {
                case "editar":
                    lblTituloModalTipo.Text = "Editar Tipo de Câmera";
                    txtDscTipoCamera.Enabled = true;
                    btnAddTipo.Text = "Alterar";
                    break;
                case "excluir":
                    lblTituloModalTipo.Text = "Excluir Tipo de Câmera";
                    txtDscTipoCamera.Enabled = false;
                    btnAddTipo.Text = "Excluir";
                    break;
            }
            ScriptManager.RegisterStartupScript(this, GetType(), "esconderLoading", "esconderLoading();", true);
        }
        protected void btnOpenModal_Click(object sender, EventArgs e)
        {
            lblTituloModalTipo.Text = "Gerenciar Tipos de Câmeras";
            modal.Style.Add("display", "flex");
            CarregarGridTipo();
            divGridTipo.Visible = true;
            divAdicionarTipo.Visible = false;
            btnVoltarGerenciar.Visible = false;
            txtDscTipoCamera.Text = string.Empty;
            ScriptManager.RegisterStartupScript(this, GetType(), "esconderLoading", "esconderLoading();", true);
        }
        protected void btnVoltarGerenciar_Command(object sender, CommandEventArgs e)
        {
            lblTituloModalTipo.Text = "Gerenciar Tipos de Câmeras";
            modal.Style.Add("display", "flex");
            divGridTipo.Visible = true;
            divAdicionarTipo.Visible = false;
            btnVoltarGerenciar.Visible = false;
            txtDscTipoCamera.Text = string.Empty;
            ScriptManager.RegisterStartupScript(this, GetType(), "esconderLoading", "esconderLoading();", true);
        }
        protected void btnAdicionarTipo_Click(object sender, EventArgs e)
        {
            lblTituloModalTipo.Text = "Adicionar Tipos de Câmeras";
            modal.Style.Add("display", "flex");
            divGridTipo.Visible = false;
            divAdicionarTipo.Visible = true;
            btnVoltarGerenciar.Visible = true;
            txtDscTipoCamera.Text = string.Empty;
            ScriptManager.RegisterStartupScript(this, GetType(), "esconderLoading", "esconderLoading();", true);
        }
        protected void btnFecharModalTipo_Click(object sender, EventArgs e)
        {
            modal.Style.Add("display", "none");
            ScriptManager.RegisterStartupScript(this, GetType(), "esconderLoading", "esconderLoading();", true);
        }
        #endregion

        protected void btnExcluir_Click(object sender, EventArgs e)
        {
            new MonitoramentoDAL().Excluir(hfIdRegistro1.Value);
            btnAcaoMapa.Text = "Excluir";
            lblTitulo.Text = "Gerenciar Agrupamentos";
            divListar.Visible = true;
            divEditar.Visible = false;
            divMapa.Visible = false;
            divBotoesMapa.Visible = false;
            CarregarGrid();
            ScriptManager.RegisterStartupScript(this, GetType(), "esconderLoading", "esconderLoading();", true);
            RecarregarSemPostBack("excluído");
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
                    if(itens.Length > 0)
                    {
                        var enderecoNomLog1 = itens[0];
                        txtNomLog1.Text = enderecoNomLog1;
                        var codLog1 = enderecoNomLog1.Substring(enderecoNomLog1.LastIndexOf("-") + 1, enderecoNomLog1.Length - enderecoNomLog1.LastIndexOf("-") - 1);
                        txtCodLog1.Text = codLog1;
                        CarregarBairros(codLog1);
                        ddlBairro.Items.FindByText(endereco.Bairro).Selected = true;
                    }
                    else
                    {
                        txtNomLog1.Text = "";
                        txtCodLog1.Text = "";
                    }
                }
                if(dllGeometria.SelectedItem.Text == "Cruzamento")
                {
                    try
                    {
                        List<string> ruasCruzamento = mapaService.ObterCruzamento(lat, lon).GetAwaiter().GetResult();
                        if (ruasCruzamento.Count >= 2)
                        {
                            var segundaRua = ruasCruzamento.FirstOrDefault(r => r != txtNomLog1.Text);
                            var itens = GetCompletionLogradouro(segundaRua, 10, "contextkey");
                            if (itens.Length > 0)
                            {
                                segundaRua = itens[0];
                                txtNomLog2.Text = segundaRua;
                                var codLog2 = segundaRua.Substring(segundaRua.LastIndexOf("-") + 1, segundaRua.Length - segundaRua.LastIndexOf("-") - 1);
                                txtCodLog2.Text = codLog2 == txtCodLog1.Text ? "" : codLog2;
                            }
                        }
                        else
                        {
                            txtNomLog2.Text = "";
                            txtCodLog2.Text = "";
                        }
                    }
                    catch
                    {

                    }
                }
            }
        }

    }

    
}