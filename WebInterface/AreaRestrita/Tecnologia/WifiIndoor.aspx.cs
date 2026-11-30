using PortalSiga.Model.AreaRestrita.Tecnologia;
using PortalSiga.OracleDAL.AreaRestrita;
using PortalSiga.OracleDAL.AreaRestrita.Consultas;
using PortalSiga.OracleDAL.AreaRestrita.Tecnologia;
using PortalSiga.WebControls;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace WebInterface.AreaRestrita.Tecnologia
{
    public partial class WifiIndoor : PageBase
    {
        protected string latitude;
        protected string longitude;
        protected void Page_Load(object sender, EventArgs e)
        {
            // Define qual permissão é necessária para acessar essa página
            PermissaoNecessaria = "TecnologiaWifiIndoor";
            //Botão Voltar
            BotaoVoltar.Click += BotaoVoltar_Click;

            if (!IsPostBack)
            {
                CarregarGrid();
                divListar.Visible = true;
                divEditar.Visible = false;
                divMapa.Visible = false;
                divBotoesMapa.Visible = false;
                lblTitulo.Text = "Gerenciar Wifi Indoors";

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

                    txtTpoLocal.Enabled = true;
                    txtNomLocal.Enabled = true;
                    txtTpoEquipamento.Enabled = true;


                    txtTotalAparelhosOn.Enabled = true;
                    txtTotalAparelhosOff.Enabled = true;
                    txtTotalAparelhos.Enabled = true;

                    txtDscEndereco.Enabled = true;
                    txtNumLogradouro.Enabled = true;

                    ddlBairro.Enabled = true;

                    txtDscLatitude.Enabled = true;
                    txtDscLongitude.Enabled = true;

                    btnAlertRadio.Enabled = true;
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

        private void CarregarGrid()
        {
            DataTable dt = new WifiIndoorDAL().Listar();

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
            else if (hfAcao1.Value == "editar")
            {
                LimparCampos();
                divListar.Visible = false;
                divEditar.Visible = true;
                txtID.Text = hfIdRegistro1.Value;
                WifiIndoorInfo Info = new WifiIndoorInfo();
                txtTipo.Text = "Atualizar";
                lblTitulo.Text = "Atualizar Wifi Indoor";
                Info = new WifiIndoorDAL().Selecionar(txtID.Text);
                if (!string.IsNullOrEmpty(Info.CodLogradouro))
                {
                    CarregarBairros(Info.CodLogradouro);
                    DataTable dt = new ConsultaLogradourosDAL().NomLogradouroCompleto(Info.CodLogradouro);
                    if (dt.Rows.Count > 0)
                    {
                        txtDscEndereco.Text = dt.Rows[0]["NOME_COMPLETO"].ToString();
                    }
                    txtCodLog.Text = Info.CodLogradouro;
                }
                txtTpoLocal.Text = Info.TpoLocal;
                txtNomLocal.Text = Info.NomLocal;
                txtTpoEquipamento.Text = Info.TpoEquipamento;
                txtTotalAparelhosOn.Text = Info.TotalAparelhoOn;
                txtTotalAparelhosOff.Text = Info.TotalAparelhoOff;
                txtTotalAparelhos.Text = Info.TotalAparelho;
                txtNumLogradouro.Text = Info.NumLogradouro;
                ddlBairro.SelectedIndex = ddlBairro.Items.IndexOf(ddlBairro.Items.FindByValue(Info.CodBairro.ToString()));

                if (Info.DscLatitude.ToString() == "")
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

                ScriptManager.RegisterStartupScript(this, GetType(), "esconderLoading", "esconderLoading();", true);
            }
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
            lblTitulo.Text = "Adicionar Wifi Indoor";
        }

        protected void btnAcao_Click(object sender, EventArgs e)
        {
            Formatacao formatacao = new Formatacao();
            WifiIndoorInfo Info = new WifiIndoorInfo();

            if (Valida())
            {
                Info.Id = txtID.Text;
                Info.NomLocal = txtNomLocal.Text;
                Info.TpoLocal = txtTpoLocal.Text;
                Info.TpoEquipamento = txtTpoEquipamento.Text;
                Info.TotalAparelhoOn = txtTotalAparelhosOn.Text;
                Info.TotalAparelhoOff = txtTotalAparelhosOff.Text;
                Info.TotalAparelho = txtTotalAparelhos.Text;
                Info.CodLogradouro = txtCodLog.Text;
                Info.NumLogradouro = txtNumLogradouro.Text;
                if (!(ddlBairro.SelectedItem == null))
                {
                    Info.CodBairro = ddlBairro.SelectedItem.Value;
                }
                else
                {
                    Info.CodBairro = "";
                }
                Info.DscLatitude = formatacao.FormataCoordenadas(txtDscLatitude.Text);
                Info.DscLongitude = formatacao.FormataCoordenadas(txtDscLongitude.Text);
                Info.TpoGeometria = hdfSelecao.Value;

                switch (txtTipo.Text)
                {
                    case "Adicionar":
                        new WifiIndoorDAL().Incluir(Info);
                        ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                        "swalPadrao('Sucesso!', 'Inclusão efetuada com sucesso', 'success')", true);

                        break;
                    case "Atualizar":
                        new WifiIndoorDAL().Alterar(Info);
                        ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                        "swalPadrao('Sucesso!', 'Alteração efetuada com sucesso', 'success')", true);
                        lblTitulo.Text = "Atualizar Wifi Indoor";
                        break;
                }

                lblTitulo.Text = "Gerenciar Wifi Indoor";
                CarregarGrid();
                LimparCampos();
                divListar.Visible = true;
                divEditar.Visible = false;
                divMapa.Visible = false;
                divBotoesMapa.Visible = false;
                btnAlertRadio.Visible = true;
                ddlBairro.ClearSelection();
                ddlBairro.Items.Clear();

                ScriptManager.RegisterStartupScript(this, GetType(), "esconderLoading", "esconderLoading();", true);
                RecarregarSemPostBack(btnAcaoMapa.Text == "Adicionar" ? "adicionado" : "atualizado");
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

            ddlBairro.Items.Clear();
            ddlBairro.Items.Add(new ListItem("Selecione", ""));

            if (dt1 != null && dt1.Rows.Count > 0)
            {
                foreach (DataRow row in dt1.Rows)
                {
                    ddlBairro.Items.Add(new ListItem(row["DSC"].ToString(), row["COD"].ToString()));
                }
            }
        }

        protected void btnMapa_Click(object sender, EventArgs e)
        {
            txtNomLocal.Enabled = true;

            if (divMapa.Visible && divEditar.Visible)
            {
                divEditar.Visible = true;
                divMapa.Visible = false;
                divBotoesMapa.Visible = false;

                txtTpoLocal.Enabled = true;
                txtNomLocal.Enabled = true;
                txtTpoEquipamento.Enabled = true;
                txtTotalAparelhosOn.Enabled = true;
                txtTotalAparelhosOff.Enabled = true;
                txtTotalAparelhos.Enabled = true;
                txtDscEndereco.Enabled = true;
                txtNumLogradouro.Enabled = true;
                ddlBairro.Enabled = true;
                txtDscLatitude.Enabled = true;
                txtDscLongitude.Enabled = true;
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
                    LatLong();
                    txtDscLatitude.Text = latitude;
                    txtDscLongitude.Text = longitude;
                    txtTpoLocal.Enabled = false;
                    txtNomLocal.Enabled = false;
                    txtTpoEquipamento.Enabled = false;
                    txtTotalAparelhosOn.Enabled = false;
                    txtTotalAparelhosOff.Enabled = false;
                    txtTotalAparelhos.Enabled = false;
                    txtDscEndereco.Enabled = false;
                    txtNumLogradouro.Enabled = false;
                    ddlBairro.Enabled = false;
                    txtDscLatitude.Enabled = false;
                    txtDscLongitude.Enabled = false;

                    ddlBairro.Enabled = false;
                    txtDscLatitude.Enabled = false;
                    txtDscLongitude.Enabled = false;

                    descerpag(1000);
                    btnAlertRadio.Visible = false;
                    btnAcaoMapa.Text = txtTipo.Text;
                    ScriptManager.RegisterStartupScript(this, GetType(), "esconderLoading", "esconderLoading();", true);
                }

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
            if (Valida())
            {
                ScriptManager.RegisterStartupScript(this, GetType(), @"AbrirModal", "openModal();", true);
            }
        }

        private void LimparCampos()
        {
            txtTpoLocal.Text = string.Empty;
            txtNomLocal.Text = string.Empty;
            txtTpoEquipamento.Text = string.Empty;
            txtTotalAparelhosOn.Text = string.Empty;
            txtTotalAparelhosOff.Text = string.Empty;
            txtTotalAparelhos.Text = string.Empty;
            txtNumLogradouro.Text = string.Empty;
            ddlBairro.Text = string.Empty;
            txtID.Text = string.Empty;
            ddlBairro.ClearSelection();
            ddlBairro.Items.Clear();
            txtDscEndereco.Text = string.Empty;
            txtCodLog.Text = string.Empty;
            txtCodBairro.Text = string.Empty;
            txtDscLatitude.Text = "-23,";
            txtDscLongitude.Text = "-46,";

            txtID.Enabled = true;
            txtTpoLocal.Enabled = true;
            txtNomLocal.Enabled = true;
            txtTpoEquipamento.Enabled = true;
            txtTotalAparelhosOn.Enabled = true;
            txtTotalAparelhosOff.Enabled = true;
            txtTotalAparelhos.Enabled = true;
            txtDscEndereco.Enabled = true;
            txtNumLogradouro.Enabled = true;
            ddlBairro.Enabled = true;
            txtDscLatitude.Enabled = true;
            txtDscLongitude.Enabled = true;
            btnAlertRadio.Enabled = true;
            ddlBairro.Items.Clear();
        }

        private bool Valida()
        {
            Validacao validador = new Validacao();
            List<string> mensagensErro = new List<string>();
            List<string> camposErro = new List<string>();

            if (txtTipo.Text == "Atualizar")
            {
                if (!validador.ValidaTXT(this, txtID))
                {
                    mensagensErro.Add("- ID deve ser informado");
                }
            }

            if (!validador.ValidaTXT(this, txtNomLocal))
            {
                mensagensErro.Add("- O nome do local deve ser informado!");
                camposErro.Add("txtNomLocal");
            }

            if (!validador.ValidaTXT(this, txtTotalAparelhosOn) && !validador.ValidaTXT(this, txtTotalAparelhosOff))
            {
                mensagensErro.Add("- A quantidade de itens ativos ou inativos deve ser informada!");
                camposErro.Add("txtTotalAparelhosOn");
                camposErro.Add("txtTotalAparelhosOff");
            }

            if (hdfSelecao.Value == "LogNum")
            {
                if (!validador.ValidaTXT(this, txtDscEndereco))
                {
                    mensagensErro.Add("- O nome do logradouro deve ser informado!");
                    camposErro.Add("txtDscEndereco");

                    if (!validador.ValidaTXT(this, txtCodLog))
                    {
                        mensagensErro.Add("- O nome do logradouro deve ser selecinado pela lista!");
                    }
                }

                if (string.IsNullOrEmpty(txtNumLogradouro.Text) || txtNumLogradouro.Text == "0")
                {
                    mensagensErro.Add("- O número do local deve ser informado!");
                    camposErro.Add("txtNumLogradouro");
                }

                if (!validador.ValidaDDL(this, ddlBairro))
                {
                    mensagensErro.Add("- O bairro deve ser selecionado!");
                    camposErro.Add("ddlBairro");
                }
            }
            else
            {
                if (!validador.ValidaTXT(this, txtDscLatitude))
                {
                    mensagensErro.Add("- A latitude deve ser informada!");
                    camposErro.Add("txtDscLatitude");
                }

                if (!validador.ValidaTXT(this, txtDscLongitude))
                {
                    mensagensErro.Add("- A longitude deve ser informada!");
                    camposErro.Add("txtDscLongitude");
                }
            }

            if (mensagensErro.Count > 0)
            {
                validador.DisparaMensagemErro(this, mensagensErro, camposErro);
                return false;
            }

            return true;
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


        protected void RecarregarSemPostBack(string operacao)
        {
            Response.Redirect(Request.Url.AbsolutePath + "?msg=" + operacao);
        }

        protected void btnExcluir_Click(object sender, EventArgs e)
        {
            new WifiIndoorDAL().Deletar(hfIdRegistro1.Value);
            btnAcaoMapa.Text = "Excluir";
            lblTitulo.Text = "Gerenciar Wifi Indoor";
            divListar.Visible = true;
            divEditar.Visible = false;
            divMapa.Visible = false;
            divBotoesMapa.Visible = false;
            CarregarGrid();
            ScriptManager.RegisterStartupScript(this, GetType(), "esconderLoading", "esconderLoading();", true);
            RecarregarSemPostBack("excluído");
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