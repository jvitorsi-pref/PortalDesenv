using PortalSiga.Model.AreaRestrita.Seguranca;
using PortalSiga.OracleDAL.AreaRestrita;
using PortalSiga.OracleDAL.AreaRestrita.Consultas;
using PortalSiga.OracleDAL.AreaRestrita.Seguranca;
using PortalSiga.WebControls;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace WebInterface.AreaRestrita.Seguranca
{
    public partial class CameraMonit : PageBase
    {
        protected string latitude;
        protected string longitude;
        protected void Page_Load(object sender, EventArgs e)
        {
            // Define qual permissão é necessária para acessar essa página
            PermissaoNecessaria = "Seguranca";
            //Botão Voltar
            BotaoVoltar.Click += BotaoVoltar_Click;
            if (!IsPostBack)
            {
                lblTitulo.Text = "Gerenciar Câmera de Monitoração";
                CarregarGrid();
                divVia.Visible = false;
                divCruzamento.Visible = false;
                divListar.Visible = true;
                divEditar.Visible = false;
                divMapa.Visible = false;
                divBotoesMapa.Visible = false;
                ScriptManager.RegisterStartupScript(this, GetType(), "esconderLoading", "esconderLoading();", true);
            }
        }
        protected void BotaoVoltar_Click(object sender, EventArgs e)
        {

            if (divListar.Visible)
            {
                Response.Redirect("~/AreaRestrita/MenuSeguranca.aspx");
                LimparCampos();
            }
            else if (divEditar.Visible)
            {
                if (divMapa.Visible)
                {
                    if (txtTipo.Text == "Deletar")
                    {
                        divListar.Visible = true;
                        lblTitulo.Text = "Gerenciar Posto Rodoviário";
                        divEditar.Visible = false;
                        divMapa.Visible = false;
                        divBotoesMapa.Visible = false;

                        txtNomCamera.Enabled = false;
                        txtDscResponsavel.Enabled = false;
                        txtDscCamera.Enabled = false;
                        txtUrlCamera.Enabled = false;
                        dllGeometria.Enabled = false;
                        txtNomLog1.Enabled = false;
                        txtNumLog1.Enabled = false;
                        txtNomLog2.Enabled = false;
                        ddlBairro.Enabled = false;
                        txtLatitude.Enabled = false;
                        txtLongitude.Enabled = false;
                        ddlInternet.Enabled = false;
                        ddlStatus.Enabled = false;

                        btnAlertRadio.Visible = true;
                    }
                    else
                    {
                        divEditar.Visible = true;
                        divMapa.Visible = false;
                        divBotoesMapa.Visible = false;

                        txtNomCamera.Enabled = true;
                        txtDscResponsavel.Enabled = true;
                        txtDscCamera.Enabled = true;
                        txtUrlCamera.Enabled = true;
                        dllGeometria.Enabled = true;
                        txtNomLog1.Enabled = true;
                        txtNumLog1.Enabled = true;
                        txtNomLog2.Enabled = true;
                        ddlBairro.Enabled = true;
                        txtLatitude.Enabled = true;
                        txtLongitude.Enabled = true;
                        ddlInternet.Enabled = true;
                        ddlStatus.Enabled = true;

                        btnAlertRadio.Visible = true;
                    }
                }
                else
                {
                    LimparCampos();
                    divListar.Visible = true;
                    lblTitulo.Text = "Gerenciar Câmera de Monitoração";
                    divEditar.Visible = false;

                }
            }
        }
        protected void btnTabelaDados1_Click(object sender, EventArgs e)
        {
            LimparCampos();
            divListar.Visible = false;
            divEditar.Visible = true;
            btnAlertRadio.Visible = true;
            txtID.Text = hfIdRegistro1.Value;
            CamerasMonitInfo Info = new CamerasMonitDAL().Selecionar(txtID.Text);
            if (Info.CodLog1 != "")
            {
                CarregarBairros(Info.CodLog1);
            }
            txtID.Text = Info.ID;
            txtNomCamera.Text = Info.NomCamera;
            txtDscResponsavel.Text = Info.DscResponsavel;
            txtUrlCamera.Text = Info.DscUrlCamera;
            ddlStatus.SelectedValue = Info.IndOnline;
            txtNomLog1.Text = Info.NomLog1;
            txtCodLog1.Text = Info.CodLog1;
            txtNumLog1.Text = Info.NumLog1;
            txtNomLog2.Text = Info.NomLog2;
            txtCodLog2.Text = Info.CodLog2;
            ddlBairro.SelectedIndex = ddlBairro.Items.IndexOf(ddlBairro.Items.FindByValue(Info.CodBairro));
            txtDscCamera.Text = Info.DscLocal;
            if (Info.CodLog2 == "" && (Info.NumLog1 != ""))
            {
                dllGeometria.SelectedIndex = dllGeometria.Items.IndexOf(dllGeometria.Items.FindByText("Via"));
                divVia.Visible = true;
            }
            else if (Info.CodLog2 != "" && (Info.NumLog1 == ""))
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
            ddlInternet.SelectedValue = Info.IndInternet;

            switch (hfAcao1.Value)
            {
                case "editar":
                    txtTipo.Text = "Atualizar";
                    lblTitulo.Text = "Atualizar Câmera de Monitoração";
                    break;
                case "excluir":
                    ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                       "swalPadrao('Atenção!', 'Verifique os Dados Antes de Prosseguir', 'warning')", true);
                    txtTipo.Text = "Deletar";
                    btnAcaoMapa.Text = "Excluir";
                    lblTitulo.Text = "Excluir Câmera de Monitoração";
                    btnAcaoMapa.Visible = false;
                    btnMapa.Visible = false;

                    txtNomCamera.Enabled = false;
                    txtDscResponsavel.Enabled = false;
                    txtDscCamera.Enabled = false;
                    txtUrlCamera.Enabled = false;
                    dllGeometria.Enabled = false;
                    txtNomLog1.Enabled = false;
                    txtNumLog1.Enabled = false;
                    txtNomLog2.Enabled = false;
                    ddlBairro.Enabled = false;
                    txtLatitude.Enabled = false;
                    txtLongitude.Enabled = false;
                    ddlInternet.Enabled = false;
                    ddlStatus.Enabled = false;
                    break;
            }

            ScriptManager.RegisterStartupScript(this, GetType(), "esconderLoading", "esconderLoading();", true);
        }
        protected void btnAdicionar_Click(object sender, EventArgs e)
        {
            LimparCampos();
            txtTipo.Text = "Adicionar";
            divListar.Visible = false;
            divEditar.Visible = true;
            btnAlertRadio.Visible = true;
            lblTitulo.Text = "Adicionar Câmera de Monitoração";

        }
        protected void btnAcao_Click(object sender, EventArgs e)
        {
            Formatacao formatacao = new Formatacao();
            CamerasMonitInfo Info = new CamerasMonitInfo();

            if (Valida())
            {
                Info.ID = txtID.Text;
                Info.NomCamera = txtNomCamera.Text;
                Info.DscResponsavel = txtDscResponsavel.Text;
                Info.DscUrlCamera = txtUrlCamera.Text;
                Info.IndOnline = ddlStatus.SelectedItem.Value;
                Info.CodLog1 = txtCodLog1.Text;
                Info.NumLog1 = txtNumLog1.Text;
                Info.CodLog2 = txtCodLog2.Text;
                Info.NomLog1 = txtNomLog1.Text;
                Info.NomLog2 = txtNomLog2.Text;
                Info.NomBairro = ddlBairro.SelectedItem.Text;
                Info.CodBairro = ddlBairro.SelectedItem.Value;
                Info.DscLocal = txtDscCamera.Text;
                if (divVia.Visible == true && divCruzamento.Visible == false)
                {
                    Info.DscEndereco = txtNomLog1.Text + ", " + txtNumLog1.Text + " - " + ddlBairro.SelectedItem.Text;
                }
                else if (divVia.Visible == false && divCruzamento.Visible == true)
                {
                    Info.DscEndereco = txtNomLog1.Text + " x " + txtNomLog2.Text + " - " + ddlBairro.SelectedItem.Text;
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
                Info.IndInternet = ddlInternet.SelectedValue;

                switch (txtTipo.Text)
                {
                    case "Adicionar":
                        new CamerasMonitDAL().Incluir(Info);
                        ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                        "swalPadrao('Sucesso!', 'Inclusão efetuada com sucesso', 'success')", true);
                        
                        break;
                    case "Atualizar":
                        new CamerasMonitDAL().Alterar(Info);
                        ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                        "swalPadrao('Sucesso!', 'Inclusão efetuada com sucesso', 'success')", true);
                        break;
                }

                divListar.Visible = true;
                divEditar.Visible = false;
                divMapa.Visible = false;
                divBotoesMapa.Visible = false;
                txtNomLog1.Enabled = true;
                txtNomLog2.Enabled = true;
                CarregarGrid();
            }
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
            descerpag(800);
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
            descerpag(800);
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

                txtNomCamera.Enabled = true;
                txtDscResponsavel.Enabled = true;
                txtDscCamera.Enabled = true;
                txtUrlCamera.Enabled = true;
                dllGeometria.Enabled = true;
                txtNomLog1.Enabled = true;
                txtNumLog1.Enabled = true;
                txtNomLog2.Enabled = true;
                ddlBairro.Enabled = true;
                txtLatitude.Enabled = true;
                txtLongitude.Enabled = true;
                ddlInternet.Enabled = true;
                ddlStatus.Enabled = true;

                btnAcaoMapa.Visible = true;
                btnAlertRadio.Visible = true;
                hdfSelecao.Value = "";
                ScriptManager.RegisterStartupScript(this, GetType(), "esconderLoading", "esconderLoading();", true);
            }
            else if (divEditar.Visible)
            {
                if (txtTipo.Text == "Deletar")
                {
                    ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                       "swalPadrao('Atenção!', 'Apos clicar em Excluir não é possivel recuperar os dados', 'warning')", true);
                    divEditar.Visible = true;
                    divMapa.Visible = true;
                    divBotoesMapa.Visible = true;
                    btnAcaoMapa.Visible = false;
                    LatLong();
                    txtLatitude.Text = latitude;
                    txtLongitude.Text = longitude;
                    txtNomCamera.Enabled = false;
                    txtDscResponsavel.Enabled = false;
                    txtDscCamera.Enabled = false;
                    txtUrlCamera.Enabled = false;
                    dllGeometria.Enabled = false;
                    txtNomLog1.Enabled = false;
                    txtNumLog1.Enabled = false;
                    txtNomLog2.Enabled = false;
                    ddlBairro.Enabled = false;
                    txtLatitude.Enabled = false;
                    txtLongitude.Enabled = false;
                    ddlInternet.Enabled = false;
                    ddlStatus.Enabled = false;

                    btnAlertRadio.Visible = false;
                    btnConfirmar.Visible = true;
                    descerpag(1000);
                    ScriptManager.RegisterStartupScript(this, GetType(), "esconderLoading", "esconderLoading();", true);
                }
                else if (Valida() && hdfSelecao.Value != "undefined")
                {
                    if (hdfSelecao.Value == "LatLong")
                    {
                        if (txtLatitude.Text.Length < 6 || txtLongitude.Text.Length < 6)
                        {
                            ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                            "swalPadrao('Atenção!', 'Latitude e longitude incompletas, digite valores válidos.', 'warning');", true);
                            return;
                        }
                    }

                    divEditar.Visible = true;
                    divMapa.Visible = true;
                    divBotoesMapa.Visible = true;
                    btnAcaoMapa.Visible = true;
                    LatLong();
                    txtLatitude.Text = latitude;
                    txtLongitude.Text = longitude;
                    txtNomCamera.Enabled = false;
                    txtDscResponsavel.Enabled = false;
                    txtDscCamera.Enabled = false;
                    txtUrlCamera.Enabled = false;
                    dllGeometria.Enabled = false;
                    txtNomLog1.Enabled = false;
                    txtNumLog1.Enabled = false;
                    txtNomLog2.Enabled = false;
                    ddlBairro.Enabled = false;
                    txtLatitude.Enabled = false;
                    txtLongitude.Enabled = false;
                    ddlInternet.Enabled = false;
                    ddlStatus.Enabled = false;
                    
                    btnAlertRadio.Visible = false;
                    btnConfirmar.Visible = false;
                    btnAcaoMapa.Text = "Atualizar";
                    descerpag(1000);
                    ScriptManager.RegisterStartupScript(this, GetType(), "esconderLoading", "esconderLoading();", true);
                }

            }
        }
        private void LimparCampos()
        {
            txtNomCamera.Text = string.Empty;
            txtDscResponsavel.Text = string.Empty;
            txtDscCamera.Text = string.Empty;
            txtUrlCamera.Text = string.Empty;
            dllGeometria.SelectedIndex = -1;
            txtNomLog1.Text = string.Empty;
            txtNumLog1.Text = string.Empty;
            txtNomLog2.Text = string.Empty;
            ddlBairro.SelectedIndex = -1;
            ddlStatus.SelectedIndex = -1;
            ddlInternet.SelectedIndex = -1;
            txtLatitude.Text = "-23,";
            txtLongitude.Text = "-46,";

            txtID.Enabled = true;
            txtNomCamera.Enabled = true;
            txtDscResponsavel.Enabled = true;
            txtDscCamera.Enabled = true;
            txtUrlCamera.Enabled = true;
            dllGeometria.Enabled = true;
            txtNomLog1.Enabled = true;
            txtNumLog1.Enabled = true;
            txtNomLog2.Enabled = true;
            ddlBairro.Enabled = true;
            txtLatitude.Enabled = true;
            txtLongitude.Enabled = true;
            ddlInternet.Enabled = true;
            ddlStatus.Enabled = true;

            divVia.Visible = false;
            divCruzamento.Visible = false;
        }
        private void CarregarGrid()
        {
            DataTable dt = new CamerasMonitDAL().Listar();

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
        private bool Valida()
        {
            Validacao validador = new Validacao();
            if (txtTipo.Text == "Atualizar")
            {
                if (!validador.ValidaTXT(this, txtID, "A identificação do registro (ID) deve ser informada")) return false;
            }
            if (!validador.ValidaTXT(this, txtNomCamera, "O nome da Câmera deve ser informado.")) return false;
            if (!validador.ValidaTXT(this, txtDscResponsavel, "O nome da Câmera deve ser informado.")) return false;
            if (!validador.ValidaTXT(this, txtUrlCamera, "A url da Câmera deve ser informada.")) return false;
            if (!validador.ValidaDDL(this, ddlStatus, "O status deve ser informado.")) return false;
            if (!validador.ValidaTXT(this, txtDscCamera, "A descrição da Câmera deve ser informado.")) return false;
            if (!validador.ValidaDDL(this, ddlInternet, "A disponibilidade na internet deve ser informada.")) return false;
            if (hdfSelecao.Value == "LogNum")
            {
                if (!validador.ValidaTXT(this, txtNomLog1, "Nome do Logradouro deve ser informado.")) return false;
                if (!validador.ValidaTXT(this, txtCodLog1, "O nome do Logradouro deve ser selecionado pela lista.")) return false;
                if (!validador.ValidaDDL(this, ddlBairro, "O bairro deve ser informado.")) return false;
                if (dllGeometria.SelectedValue == "Via")
                {
                    if (!validador.ValidaTXT(this, txtNumLog1, "Número do Logradouro deve ser informado.")) return false;
                    string[] logradouroItems1 = GetCompletionLogradouro(txtNomLog1.Text, 10, "contextKey");
                    if (!logradouroItems1.Any(item => item.Contains(txtNomLog1.Text.ToUpper())))
                    {
                        ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                        "swalPadrao('Atenção!', 'Nome de Logradouro não existe', 'warning')", true);
                        divMapa.Visible = false;
                        divBotoesMapa.Visible = false;
                        return false;
                    }
                }
                else if (dllGeometria.SelectedValue == "Cruzamento")
                {
                    if (!validador.ValidaTXT(this, txtNomLog2, "Nome do Segundo Logradouro deve ser informado.")) return false;
                    if (!validador.ValidaTXT(this, txtCodLog2, "O nome do Segundo Logradouro deve ser selecionado pela lista.")) return false;

                    string[] logradouroItems1 = GetCompletionLogradouro(txtNomLog1.Text, 10, "contextKey");
                    if (!logradouroItems1.Any(item => item.Contains(txtNomLog1.Text.ToUpper())))
                    {
                        ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                        "swalPadrao('Atenção!', 'Nome de Logradouro não existe', 'warning')", true);
                        divMapa.Visible = false;
                        divBotoesMapa.Visible = false;
                        return false;
                    }
                    string[] logradouroItems2 = GetCompletionLogradouro(txtNomLog2.Text, 10, "contextKey");
                    if (!logradouroItems2.Any(item => item.Contains(txtNomLog2.Text.ToUpper())))
                    {
                        ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                        "swalPadrao('Atenção!', 'Segundo Logradouro não existe', 'warning')", true);
                        divMapa.Visible = false;
                        divBotoesMapa.Visible = false;
                        return false;
                    }
                }
            }
            else if (hdfSelecao.Value == "LatLong")
            {
                if (!validador.ValidaTXT(this, txtLatitude, "A Latitude deve ser informada.")) return false;
                if (!validador.ValidaTXT(this, txtLongitude, "A Longitude deve ser informado.")) return false;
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
            }
            else if (dllGeometria.SelectedValue == "Cruzamento")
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
            ClientScript.RegisterClientScriptBlock(GetType(), "alert",
            "swalPadrao('Cancelado', 'Seu item está seguro :)', 'info');", true);
            lblTitulo.Text = "Gerenciar Câmera de Monitoração";
            divListar.Visible = true;
            divEditar.Visible = false;
            divMapa.Visible = false;
            divBotoesMapa.Visible = false;
            CarregarGrid();
            ScriptManager.RegisterStartupScript(this, GetType(), "esconderLoading", "esconderLoading();", true);
        }
        private void Deletar()
        {
            ClientScript.RegisterClientScriptBlock(GetType(), "alert",
            "swalPadrao('Sucesso!', 'Exclusão Efetuada com sucesso', 'success')", true);
            new CamerasMonitDAL().Excluir(txtID.Text);
            btnAcaoMapa.Text = "Excluir";
            lblTitulo.Text = "Gerenciar Câmera de Monitoração";
            divListar.Visible = true;
            divEditar.Visible = false;
            divMapa.Visible = false;
            divBotoesMapa.Visible = false;
            CarregarGrid();
            ScriptManager.RegisterStartupScript(this, GetType(), "esconderLoading", "esconderLoading();", true);
        }
    }
}