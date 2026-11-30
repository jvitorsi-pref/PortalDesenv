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

namespace WebInterface.AreaRestrita.Tecnologia
{
    public partial class Fluviometro : PageBase
    {
        protected string latitude;
        protected string longitude;
        protected void Page_Load(object sender, EventArgs e)
        {
            // Define qual permissão é necessária para acessar essa página
            PermissaoNecessaria = "TecnologiaFluviometro";
            //Botão Voltar
            BotaoVoltar.Click += BotaoVoltar_Click;

            if (!IsPostBack)
            {
                CarregarGrid();
                divVia.Visible = false;
                divCruzamento.Visible = false;
                divListar.Visible = true;
                divEditar.Visible = false;
                divMapa.Visible = false;
                divBotoesMapa.Visible = false;
                lblTitulo.Text = "Gerenciar Fluviômetro";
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
                    if (hdnTipo.Value == "Deletar")
                    {
                        divListar.Visible = true;
                        lblTitulo.Text = "Gerenciar Agrupamento";
                        divEditar.Visible = false;
                        divMapa.Visible = false;
                        divBotoesMapa.Visible = false;
                        txtCodFluviometro.Enabled = false;
                        dllGeometria.Enabled = false;
                        txtNomLog1.Enabled = false;
                        txtNumLog1.Enabled = false;
                        txtNomLog2.Enabled = false;
                        txtLatitude.Enabled = false;
                        txtLongitude.Enabled = false;
                        btnAlertRadio.Visible = true;
                    }
                    else
                    {
                        divEditar.Visible = true;
                        divMapa.Visible = false;
                        divBotoesMapa.Visible = false;

                        txtCodFluviometro.Enabled = true;
                        dllGeometria.Enabled = true;
                        txtNomLog1.Enabled = true;
                        txtNumLog1.Enabled = true;
                        txtNomLog2.Enabled = true;
                        txtLatitude.Enabled = true;
                        txtLongitude.Enabled = true;

                        btnAcao.Visible = true;
                        btnAlertRadio.Visible = true;
                    }
                }
                else
                {
                    LimparCampos();
                    divListar.Visible = true;
                    lblTitulo.Text = "Gerenciar Fluviômetro";
                    divEditar.Visible = false;

                }
            }
        }
        protected void btnAdicionar_Click(object sender, EventArgs e)
        {
            LimparCampos();
            hdnTipo.Value = "Adicionar";
            divListar.Visible = false;
            divEditar.Visible = true;
            btnAcao.Text = "Adicionar";
            lblTitulo.Text = "Adicionar Fluviômetro";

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
                ScriptManager.RegisterStartupScript(this, GetType(), @"abrirModal", "openModal();", true);
            }
        }
        protected void btnTabelaDados1_Click(object sender, EventArgs e)
        {
            if(hfAcao1.Value == "excluir")
            {
                ScriptManager.RegisterStartupScript(this, GetType(), "swalConfirm", "swalConfirm();", true);
            }
            else if(hfAcao1.Value == "editar")
            {
                LimparCampos();
                divListar.Visible = false;
                divEditar.Visible = true;
                txtID.Text = hfIdRegistro1.Value;
                FluviometroInfo Info = new FluviometroDAL().Selecionar(txtID.Text);

                txtID.Text = Info.ID;
                txtCodFluviometro.Text = Info.CodFluviometro;
                txtNomLog1.Text = Info.NomLog1;
                txtCodLog1.Text = Info.CodLog1;
                txtNumLog1.Text = Info.NumLog1;
                txtNomLog2.Text = Info.NomLog2;
                txtCodLog2.Text = Info.CodLog2;
                if (Info.CodLog2 == "0" && (Info.NumLog1 != "0"))
                {
                    dllGeometria.SelectedValue = "Via";
                    divVia.Visible = true;
                }
                else if (Info.CodLog2 != "0" && (Info.NumLog1 == "0"))
                {
                    dllGeometria.SelectedValue = "Cruzamento";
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

                hdnTipo.Value = "Atualizar";
                btnAcao.Text = "Atualizar";
                lblTitulo.Text = "Atualizar Fluviômetro";
                btnAlertRadio.Visible = true;
                ScriptManager.RegisterStartupScript(this, GetType(), "esconderLoading", "esconderLoading();", true);
            }
            
        }
        protected void btnAcao_Click(object sender, EventArgs e)
        {
            FluviometroInfo Info = new FluviometroInfo();
            Formatacao formatacao = new Formatacao();

            Info.ID = txtID.Text;
            Info.CodFluviometro = txtCodFluviometro.Text;
            Info.CodLog1 = txtCodLog1.Text;
            Info.NumLog1 = txtNumLog1.Text;
            Info.CodLog2 = txtCodLog2.Text;
            Info.NomLog1 = txtNomLog1.Text;
            Info.NomLog2 = txtNomLog2.Text;
            if (divVia.Visible == true && divCruzamento.Visible == false)
            {
                Info.DscEndereco = txtNomLog1.Text + ", " + txtNumLog1.Text;
            }
            else if (divVia.Visible == false && divCruzamento.Visible == true)
            {
                Info.DscEndereco = txtNomLog1.Text + " X " + txtNomLog2.Text;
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

            switch (hdnTipo.Value)
            {
                case "Adicionar":
                    if (Valida())
                    {
                        new FluviometroDAL().Incluir(Info);
                    }
                    break;
                case "Atualizar":
                    if (Valida())
                    {
                        new FluviometroDAL().Alterar(Info);                        
                    }
                    break;
            }

            lblTitulo.Text = "Gerenciar Fluviômetro";
            divListar.Visible = true;
            divEditar.Visible = false;
            divMapa.Visible = false;
            divBotoesMapa.Visible = false;
            txtNomLog1.Enabled = true;
            txtNomLog2.Enabled = true;
            btnAcao.Visible = true;
            btnAlertRadio.Visible = true;
            CarregarGrid();
            ScriptManager.RegisterStartupScript(this, GetType(), "esconderLoading", "esconderLoading();", true);
            RecarregarSemPostBack(btnAcaoMapa.Text == "Adicionar" ? "adicionado" : "atualizado");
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
        protected void btnMapa_Click(object sender, EventArgs e)
        {
            txtNomLog1.Enabled = true;
            txtNomLog2.Enabled = true;

            if (divMapa.Visible && divEditar.Visible)
            {
                divEditar.Visible = true;
                divMapa.Visible = false;
                divBotoesMapa.Visible = false;

                txtCodFluviometro.Enabled = true;
                dllGeometria.Enabled = true;
                txtNomLog1.Enabled = true;
                txtNumLog1.Enabled = true;
                txtNomLog2.Enabled = true;
                txtLatitude.Enabled = true;
                txtLongitude.Enabled = true;

                btnAcaoMapa.Visible = true;
                btnAlertRadio.Visible = true;
                hdfSelecao.Value = "";
                ScriptManager.RegisterStartupScript(this, GetType(), "esconderLoading", "esconderLoading();", true);
            }
            else if (divEditar.Visible)
            {
                if(Valida() && hdfSelecao.Value != "undefined")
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
                    txtCodFluviometro.Enabled = false;
                    dllGeometria.Enabled = false;
                    txtNomLog1.Enabled = false;
                    txtNumLog1.Enabled = false;
                    txtNomLog2.Enabled = false;
                    txtLatitude.Enabled = false;
                    txtLongitude.Enabled = false;

                    btnAcao.Visible = true;
                    btnAlertRadio.Visible = false;
                    btnAcaoMapa.Text = hdnTipo.Value;
                    ScriptManager.RegisterStartupScript(this, GetType(), "esconderLoading", "esconderLoading();", true);
                }

            }
        }
        private void CarregarGrid()
        {
            DataTable dt = new FluviometroDAL().Listar();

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
        private void LimparCampos()
        {
            txtID.Text = string.Empty;
            txtCodFluviometro.Text = string.Empty;
            dllGeometria.SelectedIndex = -1;
            txtNomLog1.Text = string.Empty;
            txtCodLog1.Text = string.Empty;
            txtNumLog1.Text = string.Empty;
            txtNomLog2.Text = string.Empty;
            txtLatitude.Text = "-23,";
            txtLongitude.Text = "-46,";
            
            txtCodFluviometro.Enabled = true;
            dllGeometria.Enabled = true;
            txtNomLog1.Enabled = true;
            txtCodLog1.Enabled = true;
            txtNumLog1.Enabled = true;
            txtNomLog2.Enabled = true;
            txtCodLog2.Enabled = true;
            txtLatitude.Enabled = true;
            txtLongitude.Enabled = true;

            divVia.Visible = false;
            divCruzamento.Visible = false;
        }
        private bool Valida()
        {
            Validacao validador = new Validacao();
            List<string> mensagensErro = new List<string>();
            List<string> camposErro = new List<string>();

            if (hdnTipo.Value == "Atualizar")
            {
                if (!validador.ValidaTXT(this, txtID))
                {
                    mensagensErro.Add("- ID deve ser informado.");
                    camposErro.Add("txtID");
                }
            }

            if (!validador.ValidaTXT(this, txtCodFluviometro))
            {
                mensagensErro.Add("- Código do fluviômetro deve ser informado.");
                camposErro.Add("txtCodFluviometro");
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
                        mensagensErro.Add("- Nome do Logradouro deve ser informado.");
                        camposErro.Add("txtNomLog1");
                    }

                    if (!validador.ValidaTXT(this, txtNumLog1) || txtNumLog1.Text == "0")
                    {
                        mensagensErro.Add("- Número do Logradouro deve ser informado.");
                        camposErro.Add("txtNumLog1");
                    }

                    if (!validador.ValidaTXT(this, txtCodLog1))
                    {
                        mensagensErro.Add("- O nome do Logradouro deve ser selecionado pela lista.");
                        camposErro.Add("txtNomLog1");
                    }

                    if (validador.ValidaTXT(this, txtNomLog1))
                    {
                        string textoPesquisa = "";
                        if (txtNomLog1.Text.Contains("-"))
                        {
                            textoPesquisa = txtNomLog1.Text.Substring(0, txtNomLog1.Text.LastIndexOf("-")).Trim();
                        }
                        string[] logradouroItems1 = GetCompletionLogradouro(textoPesquisa ?? txtNomLog1.Text, 10, "contextKey");

                        if (!logradouroItems1.Any(item => item.Contains(txtNomLog1.Text.ToUpper())))
                        {
                            mensagensErro.Add("- Nome de Logradouro não existe.");
                            camposErro.Add("txtNomLog1");
                            divMapa.Visible = false;
                            divBotoesMapa.Visible = false;
                        }
                    }
                }
                else if (dllGeometria.SelectedValue == "Cruzamento")
                {
                    if (!validador.ValidaTXT(this, txtNomLog1))
                    {
                        mensagensErro.Add("- Nome do Logradouro deve ser informado.");
                        camposErro.Add("txtNomLog1");
                    }

                    if (!validador.ValidaTXT(this, txtCodLog1))
                    {
                        mensagensErro.Add("- O primeiro logradouro deve ser selecionado pela lista.");
                        camposErro.Add("txtNomLog1");
                    }

                    if (!validador.ValidaTXT(this, txtNomLog2))
                    {
                        mensagensErro.Add("- Nome do Logradouro 2 deve ser informado.");
                        camposErro.Add("txtNomLog2");
                    }

                    if (!validador.ValidaTXT(this, txtCodLog2))
                    {
                        mensagensErro.Add("- O segundo logradouro deve ser selecionado pela lista.");
                        camposErro.Add("txtNomLog2");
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

                    if (validador.ValidaTXT(this, txtNomLog2))
                    {
                        string[] logradouroItems2 = GetCompletionLogradouro(txtNomLog2.Text, 10, "contextKey");

                        if (!logradouroItems2.Any(item => item.Contains(txtNomLog2.Text.ToUpper())))
                        {
                            mensagensErro.Add("- Segundo Logradouro não existe.");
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

        protected void btnExcluir_Click(object sender, EventArgs e)
        {
            new FluviometroDAL().Excluir(hfIdRegistro1.Value);
            btnAcaoMapa.Text = "Excluir";
            lblTitulo.Text = "Gerenciar Fluviômetros";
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
                    if (itens.Length > 0)
                    {
                        var enderecoNomLog1 = itens[0];
                        txtNomLog1.Text = enderecoNomLog1;
                        var codLog1 = enderecoNomLog1.Substring(enderecoNomLog1.LastIndexOf("-") + 1, enderecoNomLog1.Length - enderecoNomLog1.LastIndexOf("-") - 1);
                        txtCodLog1.Text = codLog1;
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