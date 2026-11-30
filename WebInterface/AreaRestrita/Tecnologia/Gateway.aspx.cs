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
    public partial class Gateway : PageBase
    {
        protected string latitude;
        protected string longitude;
        protected void Page_Load(object sender, EventArgs e)
        {
            // Define qual permissão é necessária para acessar essa página
            PermissaoNecessaria = "TecnologiaGateway";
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
                lblTitulo.Text = "Gerenciar Gateway";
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
                        lblTitulo.Text = "Gerenciar Gateway";
                        divEditar.Visible = false;
                        divMapa.Visible = false;
                        divBotoesMapa.Visible = false;

                        txtNumGateway.Enabled = false;
                        dllGeometria.Enabled = false;
                        txtNomLog1.Enabled = false;
                        txtNumLog1.Enabled = false;
                        txtNomLog2.Enabled = false;
                        txtDscLatitude.Enabled = false;
                        txtDscLongitude.Enabled = false;
                        
                        btnAlertRadio.Visible = true;
                        ScriptManager.RegisterStartupScript(this, GetType(), "esconderLoading", "esconderLoading();", true);
                    }
                    else
                    {
                        divEditar.Visible = true;
                        lblTitulo.Text = "Atualizar Gateway";
                        divMapa.Visible = false;
                        divBotoesMapa.Visible = false;

                        txtNumGateway.Enabled = false;
                        dllGeometria.Enabled = false;
                        txtNomLog1.Enabled = false;
                        txtNumLog1.Enabled = false;
                        txtNomLog2.Enabled = false;
                        txtDscLatitude.Enabled = false;
                        txtDscLongitude.Enabled = false;
                        
                        btnAlertRadio.Visible = true;
                        ScriptManager.RegisterStartupScript(this, GetType(), "esconderLoading", "esconderLoading();", true);
                    };
                }
                else
                {
                    divListar.Visible = true;
                    divEditar.Visible = false;
                    LimparCampos();
                    lblTitulo.Text = "Gerenciar Gateway";
                    ScriptManager.RegisterStartupScript(this, GetType(), "esconderLoading", "esconderLoading();", true);
                }
            }
        }
        private void CarregarGrid()
        {
            DataTable dt = new GatewayDAL().Listar();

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
                divMapa.Visible = false;
                divBotoesMapa.Visible = false;
                txtID.Text = hfIdRegistro1.Value;
                GatewayInfo Info = new GatewayInfo();

                Info = new GatewayDAL().Selecionar(txtID.Text);
                if (Info.CodLog1 != "")
                {
                    CarregarBairros(Info.CodLog1);
                }

                txtID.Text = Info.ID;
                txtNumGateway.Text = Info.CodGateway;
                txtCodLog1.Text = Info.CodLog1;
                txtCodLog2.Text = Info.CodLog2;
                txtNomLog1.Text = Info.NomLog1;
                if (txtCodLog2.Text != "")
                {
                    dllGeometria.SelectedValue = "Cruzamento";
                    txtNomLog2.Text = Info.NomLog2;
                    divCruzamento.Visible = true;
                    divVia.Visible = false;
                }
                else
                {
                    dllGeometria.SelectedValue = "Via";
                    divCruzamento.Visible = false;
                    divVia.Visible = true;
                }
                txtNumLog1.Text = Info.NumLog1;
                ddlBairro.SelectedValue = Info.CodBairro;

                if (Info.Latitude == "")
                {
                    txtDscLatitude.Text = "-23,";
                }
                else
                {
                    txtDscLatitude.Text = Info.Latitude;
                }
                if (Info.Longitude == "")
                {
                    txtDscLongitude.Text = "-46,";
                }
                else
                {
                    txtDscLongitude.Text = Info.Longitude;
                }
                btnAlertRadio.Visible = true;

                lblTitulo.Text = "Atualizar Gateway";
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
            //divMapa.Visible = false;
            btnAcaoMapa.Text = "Adicionar";
            txtDscLatitude.Text = "-23,";
            txtDscLongitude.Text = "-46,";
            lblTitulo.Text = "Adicionar Gateway";
        }
        protected void btnAcao_Click(object sender, EventArgs e)
        {
            Formatacao formatacao = new Formatacao();
            GatewayInfo Info = new GatewayInfo();

            if (Valida())
            {
                Info.ID = txtID.Text;
                Info.CodGateway = txtNumGateway.Text;
                Info.CodLog1 = txtCodLog1.Text;
                Info.CodLog2 = txtCodLog2.Text;
                Info.NumLog1 = txtNumLog1.Text;
                Info.CodBairro = ddlBairro.SelectedItem.Value;
                Info.Latitude = formatacao.FormataCoordenadas(txtDscLatitude.Text);
                Info.Longitude = formatacao.FormataCoordenadas(txtDscLongitude.Text);
                if (hdfSelecao.Value == "LatLong")
                {
                    Info.TpoGeometria = hdfSelecao.Value;
                }
                else if (hdfSelecao.Value == "LogNum")
                {
                    Info.TpoGeometria = dllGeometria.SelectedValue;
                }

                switch (txtTipo.Text)
                {
                    case "Adicionar":
                        new GatewayDAL().Incluir(Info);                
                    break;
                    case "Atualizar":
                        new GatewayDAL().Alterar(Info);                
                    break;
                }

                lblTitulo.Text = "Gerenciar Gateway";
                CarregarGrid();

                LimparCampos();
                divListar.Visible = true;
                divEditar.Visible = false;
                divMapa.Visible = false;
                divBotoesMapa.Visible = false;
                btnAlertRadio.Visible = true;
                ScriptManager.RegisterStartupScript(this, GetType(), "esconderLoading", "esconderLoading();", true);
                RecarregarSemPostBack(btnAcaoMapa.Text == "Adicionar" ? "adicionado" : "atualizado");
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
        protected void txtNomLog1_TextChanged(object sender, EventArgs e)
        {
            txtCodLog1.Text = string.Empty;
            txtNumLog1.Text = string.Empty;
            txtDscLatitude.Text = "-23,";
            txtDscLongitude.Text = "-46,";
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
            ScriptManager.RegisterStartupScript(this, GetType(), "esconderLoading", "esconderLoading();", true);
        }
        protected void txtNomLog2_TextChanged(object sender, EventArgs e)
        {
            txtCodLog2.Text = string.Empty;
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
            ScriptManager.RegisterStartupScript(this, GetType(), "esconderLoading", "esconderLoading();", true);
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
                txtNomLog2.Text = string.Empty;
                txtCodLog2.Text = string.Empty;
            }
            else if (dllGeometria.SelectedValue == "Cruzamento")
            {
                divCruzamento.Visible = true;
                divVia.Visible = false;
                txtNumLog1.Text = string.Empty;
            }
            else
            {
                divVia.Visible = false;
                divCruzamento.Visible = false;
            }
        }
        protected void btnMapa_Click(object sender, EventArgs e)
        {
            if (divMapa.Visible && divEditar.Visible)
            {
                divEditar.Visible = true;
                divMapa.Visible = false;
                divBotoesMapa.Visible = false;

                txtNumGateway.Enabled = true;
                dllGeometria.Enabled = true;
                txtNomLog1.Enabled = true;
                txtNumLog1.Enabled = true;
                txtNomLog2.Enabled = true;
                txtDscLatitude.Enabled = true;
                txtDscLongitude.Enabled = true;
                ddlBairro.Enabled = true;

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


                    txtNumGateway.Enabled = false;
                    dllGeometria.Enabled = false;
                    txtNomLog1.Enabled = false;
                    txtNumLog1.Enabled = false;
                    txtNomLog2.Enabled = false;
                    txtDscLatitude.Enabled = false;
                    txtDscLongitude.Enabled = false;
                    ddlBairro.Enabled = false;

                    ScriptManager.RegisterStartupScript(this, GetType(), "esconderLoading", "esconderLoading();", true);
                    btnAlertRadio.Visible = false;
                    LatLong();
                }
            }
            descerpag(2000);
        }
        protected void btnExcluir_Click(object sender, EventArgs e)
        {
            new GatewayDAL().Deletar(hfIdRegistro1.Value);
            btnAcaoMapa.Text = "Excluir";
            lblTitulo.Text = "Gerenciar Gateway";
            divListar.Visible = true;
            divEditar.Visible = false;
            divMapa.Visible = false;
            divBotoesMapa.Visible = false;
            CarregarGrid();
            ScriptManager.RegisterStartupScript(this, GetType(), "esconderLoading", "esconderLoading();", true);
            RecarregarSemPostBack("excluído");
        }
        private void LimparCampos()
        {
            txtID.Text = string.Empty;
            txtNumGateway.Text = string.Empty;
            dllGeometria.SelectedIndex = -1;
            txtNomLog1.Text = string.Empty;
            txtCodLog1.Text = string.Empty;
            txtNumLog1.Text = string.Empty;
            txtNomLog2.Text = string.Empty;
            txtCodLog2.Text = string.Empty;
            txtDscLatitude.Text = string.Empty;
            txtDscLongitude.Text = string.Empty;

            txtNumGateway.Enabled = true;
            dllGeometria.Enabled = true;
            txtNomLog1.Enabled = true;
            txtNumLog1.Enabled = true;
            txtNomLog2.Enabled = true;
            txtDscLatitude.Enabled = true;
            txtDscLongitude.Enabled = true;
            ddlBairro.Enabled = true;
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
                    mensagensErro.Add("- ID deve ser Informado.");
                    camposErro.Add("txtID");
                }
            }

            if (!validador.ValidaTXT(this, txtNumGateway))
            {
                mensagensErro.Add("- O código do gateway deve ser informado.");
                camposErro.Add("txtNumGateway");
            }

            if (!validador.ValidaDDL(this, dllGeometria))
            {
                mensagensErro.Add("- Selecione via ou cruzamento.");
                camposErro.Add("dllGeometria");
            }

            if (hdfSelecao.Value == "LogNum")
            {
                if (dllGeometria.SelectedValue == "Via")
                {
                    if (!validador.ValidaTXT(this, txtNomLog1))
                    {
                        mensagensErro.Add("- O logradouro deve ser informado.");
                        camposErro.Add("txtNomLog1");
                    }

                    if (!validador.ValidaTXT(this, txtNumLog1))
                    {
                        mensagensErro.Add("- O número do logradouro deve ser informado.");
                        camposErro.Add("txtNumLog1");
                    }

                    if (validador.ValidaTXT(this, txtNomLog1))
                    {
                        string[] logradouroItems1 = GetCompletionLogradouro(txtNomLog1.Text, 10, "contextKey");

                        if (!logradouroItems1.Any(item => item.Contains(txtNomLog1.Text.ToUpper())))
                        {
                            mensagensErro.Add("- Nome de Logradouro não existe.");
                            camposErro.Add("txtNomLog1");
                            divMapa.Visible = false;
                            divBotoesMapa.Visible = false;
                        }
                    }
                }
                else
                {
                    if (!validador.ValidaTXT(this, txtNomLog2))
                    {
                        mensagensErro.Add("- O segundo logradouro deve ser informado.");
                        camposErro.Add("txtNomLog2");
                    }

                    if (validador.ValidaTXT(this, txtNomLog2))
                    {
                        string[] logradouroItems1 = GetCompletionLogradouro(txtNomLog2.Text, 10, "contextKey");

                        if (!logradouroItems1.Any(item => item.Contains(txtNomLog2.Text.ToUpper())))
                        {
                            mensagensErro.Add("- Nome de Logradouro não existe.");
                            camposErro.Add("txtNomLog2");
                            divMapa.Visible = false;
                            divBotoesMapa.Visible = false;
                        }
                    }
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
                else if (divVia.Visible == false && divCruzamento.Visible == true)
                {
                    if (int.TryParse(txtCodLog1.Text, out int codLog) && int.TryParse(txtCodLog2.Text, out int codlog2))
                    {
                        DataTable dt = new DataTable();

                        try
                        {
                            dt = new WebServiceDAL().RetornaLatLongCruza(codLog, codlog2);

                        }
                        catch (Exception ex) // Captura qualquer outro tipo de erro não tratado
                        {
                            ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                            "swalPadrao('Atenção!', 'Cruzamento não encontrado. Erro: " + ex + "', 'warning')", true);

                            divEditar.Visible = true;
                            divMapa.Visible = false;
                            divBotoesMapa.Visible = false;

                            txtNumGateway.Enabled = true;
                            dllGeometria.Enabled = true;
                            txtNomLog1.Enabled = true;
                            txtNumLog1.Enabled = true;
                            txtNomLog2.Enabled = true;
                            txtDscLatitude.Enabled = true;
                            txtDscLongitude.Enabled = true;
                            ddlBairro.Enabled = true;

                            btnAcaoMapa.Visible = true;
                            btnAlertRadio.Visible = true;
                            hdfSelecao.Value = "";

                        }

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
            }
            else if (txtLatLong == "LatLong")
            {

                latitude = formatacao.FormataCoordenadas(txtDscLatitude.Text);
                longitude = formatacao.FormataCoordenadas(txtDscLongitude.Text);
            }

            descerpag(2000);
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
                if (dllGeometria.SelectedItem.Text == "Cruzamento")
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