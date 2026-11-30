using PortalSiga.OracleDAL.AreaRestrita;
using PortalSiga.OracleDAL.AreaRestrita.Consultas;
using PortalSiga.OracleDAL.AreaRestrita.DefesaCivil;
using System;
using System.Collections.Generic;
using System.Data;
using System.Web.UI;
using System.Web.UI.WebControls;
using PortalSiga.WebControls;
using System.Linq;

namespace WebInterface.AreaRestrita.DefesaCivil
{
    public partial class Pluviometro : PageBase
    {
        protected string latitude;
        protected string longitude;
        protected void Page_Load(object sender, EventArgs e)
        {
            // Define qual permissão é necessária para acessar essa página
            PermissaoNecessaria = "DefesaCivil";
            //Botão Voltar
            BotaoVoltar.Click += BotaoVoltar_Click;
            btnTabelaDados1.Attributes["data-clientid"] = btnTabelaDados1.ClientID;

            if (!IsPostBack)
            {
                CarregarGrid();
                CarregarCombo();
                divListar.Visible = true;
                divEditar.Visible = false;
                divMapa.Visible = false;
                divBotao.Visible = false;
                lblTitulo.Text = "Gerenciar Pluviômetros";
                ScriptManager.RegisterStartupScript(this, GetType(), "esconderLoading", "esconderLoading();", true);
            }
        }
        protected void BotaoVoltar_Click(object sender, EventArgs e)
        {
            if (divListar.Visible)
            {
                Response.Redirect("~/AreaRestrita/MenuDefesaCivil.aspx");
                return;
            }

            else if (divEditar.Visible)
            {
                if (divMapa.Visible)
                {
                    divEditar.Visible = true;
                    divMapa.Visible = false;
                    divBotao.Visible = false;
                    btnAlertRadio.Visible = false;

                    if (txtTipo.Text == "excluir")
                    {
                        ddlTipo.Enabled = false;
                        ddlBairro.Enabled = false;
                        divEditar.Visible = false;
                        divMapa.Visible = false;
                        divBotao.Visible = false;
                        txtLocal.Enabled = false;
                        txtNomLog.Enabled = false;
                        txtNumLog.Enabled = false;
                        txtLatitude.Enabled = false;
                        txtLongitude.Enabled = false;
                        btnAlertRadio.Visible = true;
                    }
                    else
                    {
                        ddlTipo.Enabled = true;
                        ddlBairro.Enabled = true;
                        txtLocal.Enabled = true;
                        txtNomLog.Enabled = true;
                        txtNumLog.Enabled = true;
                        txtLatitude.Enabled = true;
                        txtLongitude.Enabled = true;
                        btnAlertRadio.Visible = true;
                    }
                }
                else
                {
                    lblTitulo.Text = "Gerenciar Pluviômetros";
                    divEditar.Visible = false;
                    divListar.Visible = true;
                    divMapa.Visible = false;
                    divBotao.Visible = false;
                    btnAlertRadio.Visible = false;
                }
            }
        }
        protected void btnAdicionar_Click(object sender, EventArgs e)
        {
            txtTipo.Text = "adicionar";
            CarregarCombo();
            divListar.Visible = false;
            divEditar.Visible = true;
            divMapa.Visible = false;
            divBotao.Visible = false;
            btnAcao.Text = "Ver Mapa";
            btnAcaoMapa.Text = "Adicionar";
            lblTitulo.Text = "Adicionar";
            btnAlertRadio.Visible = true;
            LimparCampos();
        }
        protected void btnTabelaDados1_Click(object sender, EventArgs e)
        {
            LimparCampos();
            string acao = hfAcao1.Value;
            txtTipo.Text = (acao == "") ? txtTipo.Text : acao;
            string id = hfIdRegistro1.Value;
            txtID.Text = id;

            divListar.Visible = false;
            divEditar.Visible = true;
            divMapa.Visible = false;
            divBotao.Visible = false;

            PluviometroInfo Info = new PluviometroDAL().Selecionar(txtID.Text);
            if (Info.CodLogradouro != "")
                CarregarBairros(Info.CodLogradouro);
            txtLocal.Text = Info.NomLocalizacao;
            txtCodLog.Text = Info.CodLogradouro;
            txtNomLog.Text = Info.NomLogradouro;
            txtNumLog.Text = Info.NumLogradouro;
            ddlTipo.SelectedIndex = ddlTipo.Items.IndexOf(ddlTipo.Items.FindByText(Info.IdTipo));
            ddlBairro.SelectedIndex = ddlBairro.Items.IndexOf(ddlBairro.Items.FindByValue(Info.CodBairro));
            txtLatitude.Text = string.IsNullOrWhiteSpace(Info.DscLatitude) ? "-23," : Info.DscLatitude;
            txtLongitude.Text = string.IsNullOrWhiteSpace(Info.DscLongitude) ? "-46," : Info.DscLongitude;

            switch (txtTipo.Text)
            {
                case "editar":
                    btnAcao.Text = "Ver Mapa";
                    btnAcaoMapa.Text = "Atualizar";
                    lblTitulo.Text = "Atualizar";
                    btnAlertRadio.Visible = true;
                    btnMapa.Visible = true;
                    btnAcaoMapa.Visible = true;
                    break;

                case "excluir":
                    ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                       "swalPadrao('Atenção!', 'Verifique os Dados Antes de Prosseguir', 'warning')", true);
                    btnAcao.Text = "Ver Mapa";
                    btnAcaoMapa.Visible = false;
                    btnMapa.Visible = false;
                    CarregarCombo();
                    btnAcaoMapa.Text = "Excluir";
                    lblTitulo.Text = "Excluir";
                    btnAlertRadio.Visible = true;
                    ddlTipo.Enabled = false;
                    ddlBairro.Enabled = false;
                    txtCodLog.Enabled = false;
                    txtLocal.Enabled = false;
                    txtNomLog.Enabled = false;
                    txtNumLog.Enabled = false;
                    txtLatitude.Enabled = false;
                    txtLongitude.Enabled = false;
                    break;
            }
            ScriptManager.RegisterStartupScript(this, GetType(), "esconderLoading", "esconderLoading();", true);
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
        protected void txtNomLog_TextChanged(object sender, EventArgs e)
        {
            txtCodLog.Text = string.Empty;
            txtNumLog.Text = string.Empty;
            txtLatitude.Text = "-23,";
            txtLongitude.Text = "-46,";
            ddlBairro.Items.Clear();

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
                    "swalPadrao('Atenção!', 'O nome de logradouro não existe.', 'warning');", true);
                    txtNomLog.Text = string.Empty;
                    txtCodLog.Text = string.Empty;
                }
            }
            else
            {
                ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                    "swalPadrao('Atenção!', 'O nome de logradouro não existe.', 'warning');", true);
                txtNomLog.Text = string.Empty;
                txtCodLog.Text = string.Empty;
            }
            if (txtCodLog.Text != "")
            {
                CarregarBairros(txtCodLog.Text);
            }
            descerpag(1000);
            ScriptManager.RegisterStartupScript(this, GetType(), "esconderLoading", "esconderLoading();", true);
        }
        protected void btnMapa_Click(object sender, EventArgs e)
        {
            ScriptManager.RegisterStartupScript(this, GetType(), "esconderLoading", "esconderLoading();", true);
            txtNomLog.Enabled = true;
            if (divMapa.Visible && divEditar.Visible)
            {
                divEditar.Visible = true;
                divMapa.Visible = false;
                divBotao.Visible = false;
                ddlTipo.Enabled = true;
                ddlBairro.Enabled = true;
                txtLocal.Enabled = true;
                txtNomLog.Enabled = true;
                txtNumLog.Enabled = true;
                txtLatitude.Enabled = true;
                txtLongitude.Enabled = true;
                btnAcaoMapa.Visible = true;
                btnAlertRadio.Visible = true;
                hdfSelecao.Value = "";
            }
            else if (divEditar.Visible)
            {
                if (txtTipo.Text == "excluir")
                {
                    ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                       "swalPadrao('Atenção!', 'Apos clicar em Excluir não é possivel recuperar os dados', 'warning')", true);
                    divEditar.Visible = true;
                    divMapa.Visible = true;
                    divBotao.Visible = true;
                    btnAcaoMapa.Visible = false;
                    LatLong();
                    txtLatitude.Text = latitude;
                    txtLongitude.Text = longitude;
                    ddlTipo.Enabled = false;
                    ddlBairro.Enabled = false;
                    txtLocal.Enabled = false;
                    txtNomLog.Enabled = false;
                    txtNumLog.Enabled = false;
                    txtLatitude.Enabled = false;
                    txtLongitude.Enabled = false;
                    btnAlertRadio.Visible = false;
                    btnConfirmar.Visible = true;
                    btnExcluir.Visible = true;
                    ScriptManager.RegisterStartupScript(this, GetType(), "esconderLoading", "esconderLoading();", true);
                }
                else if (Valida() && hdfSelecao.Value != "undefined")
                {
                    if (hdfSelecao.Value == "LatLong")
                    {
                        if (txtLatitude.Text.Length < 6 && txtLongitude.Text.Length < 6)
                        {
                            ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                            "swalPadrao('Atenção!', 'Latitude e longitude inválidas. Preencha os campos corretamente.', 'warning')", true);
                            descerpag(1000);
                            return;
                        }
                    }
                    divEditar.Visible = true;
                    divMapa.Visible = true;
                    divBotao.Visible = true;
                    btnAcaoMapa.Visible = true;
                    LatLong();
                    txtLatitude.Text = latitude;
                    txtLongitude.Text = longitude;
                    ddlTipo.Enabled = false;
                    ddlBairro.Enabled = false;
                    txtLocal.Enabled = false;
                    txtNomLog.Enabled = false;
                    txtNumLog.Enabled = false;
                    txtLatitude.Enabled = false;
                    txtLongitude.Enabled = false;
                    btnAlertRadio.Visible = false;
                    btnConfirmar.Visible = false;
                    btnExcluir.Visible = false;
                    ScriptManager.RegisterStartupScript(this, GetType(), "esconderLoading", "esconderLoading();", true);
                }
            }
        }
        protected void btnAcao_Click(object sender, EventArgs e)
        {
            if (!Valida()) return;
            Formatacao formatacao = new Formatacao();
            PluviometroInfo Info = new PluviometroInfo();
            Info.Id = txtID.Text;
            Info.IdTipo = ddlTipo.SelectedValue;
            Info.DscEndereco = txtNomLog.Text + ", " + txtNumLog.Text + " - " + ddlBairro.SelectedItem.Text;
            Info.CodBairro = ddlBairro.SelectedValue;
            Info.CodLogradouro = txtCodLog.Text;
            Info.NomLocalizacao = txtLocal.Text;
            Info.NomLogradouro = txtNomLog.Text;
            Info.NumLogradouro = txtNumLog.Text;
            Info.DscLatitude = formatacao.FormataCoordenadas(txtLatitude.Text);
            Info.DscLongitude = formatacao.FormataCoordenadas(txtLongitude.Text);
            Info.TpoGeometria = hdfSelecao.Value;

            switch (txtTipo.Text)
            {
                case "adicionar":
                    btnAcaoMapa.Text = "Adicionar";
                    new PluviometroDAL().Incluir(Info);
                    ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                    "swalPadrao('Sucesso!', 'Inclusão efetuada com sucesso', 'success')", true);
                    break;
                case "editar":
                    btnAcaoMapa.Text = "Atualizar";
                    new PluviometroDAL().Alterar(Info);
                    ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                    "swalPadrao('Sucesso!', 'Alteração efetuada com sucesso', 'success')", true);
                    break;
            }
            LimparCampos();
            lblTitulo.Text = "Gerenciar Pluviômetros";
            divListar.Visible = true;
            divEditar.Visible = false;
            divMapa.Visible = false;
            divBotao.Visible = false;
            txtNomLog.Visible = true;
            ddlTipo.Visible = true;
            ddlBairro.Visible = true;
            btnAlertRadio.Visible = true;
            CarregarGrid();
            ScriptManager.RegisterStartupScript(this, GetType(), "esconderLoading", "esconderLoading();", true);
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
        public void CarregarCombo()
        {
            DataTable dt = new PluviometroDAL().ComboTipos();
            ddlTipo.DataSource = dt;
            ddlTipo.DataTextField = "DSC";
            ddlTipo.DataValueField = "COD";
            ddlTipo.DataBind();
            ddlTipo.Items.Insert(0, new System.Web.UI.WebControls.ListItem("Selecione", ""));
        }
        private void CarregarBairros(string codLog)
        {
            DataTable dt1 = new ConsultaBairrosDAL().ComboBairrosRua(codLog);
            ddlBairro.DataSource = dt1;
            ddlBairro.DataBind();
            ddlBairro.Items.Insert(0, new ListItem("Selecione", ""));
        }
        private void LatLong()
        {
            string txtLatLong = hdfSelecao.Value;
            if (txtLatLong == "LogNum")
            {
                if (int.TryParse(txtCodLog.Text, out int codLog) && int.TryParse(txtNumLog.Text, out int numLog))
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
            else if (txtLatLong == "LatLong")
            {
                Formatacao formatacao = new Formatacao();
                latitude = formatacao.FormataCoordenadas(txtLatitude.Text);
                longitude = formatacao.FormataCoordenadas(txtLongitude.Text);
            }
        }
        private void Deletar()
        {
            ClientScript.RegisterClientScriptBlock(GetType(), "alert",
            "swalPadrao('Sucesso!', 'Exclusão Efetuada com sucesso', 'success')", true);
            new PluviometroDAL().Deletar(txtID.Text);
            btnAcaoMapa.Text = "Excluir";
            lblTitulo.Text = "Gerenciar Pluviômetros";
            divListar.Visible = true;
            divEditar.Visible = false;
            divMapa.Visible = false;
            divBotao.Visible = false;
            txtNomLog.Enabled = true;
            CarregarGrid();
            ScriptManager.RegisterStartupScript(this, GetType(), "esconderLoading", "esconderLoading();", true);
        }
        private void NaoDeletou()
        {
            ClientScript.RegisterClientScriptBlock(GetType(), "alert",
            "swalPadrao('Cancelado', 'Seu item está seguro :)', 'info');", true);
            lblTitulo.Text = "Gerenciar Pluviômetros";
            divListar.Visible = true;
            divEditar.Visible = false;
            divMapa.Visible = false;
            divBotao.Visible = false;
            divBotao.Visible = false;
            txtNomLog.Enabled = true;
            CarregarGrid();
            ScriptManager.RegisterStartupScript(this, GetType(), "esconderLoading", "esconderLoading();", true);
        }
        public void descerpag(int n)
        {
            ScriptManager.RegisterStartupScript(this, GetType(), "scrollDown", $"window.scrollBy(0,{n});", true);
        }
        private bool Valida()
        {
            Validacao validador = new Validacao();
            if (txtTipo.Text == "editar")
                if (!validador.ValidaTXT(this, txtID, "A identificação do registro (ID) deve ser informada.")) return false;

            if (!validador.ValidaTXT(this, txtLocal, "A localização deve ser informada.")) return false;
            if (!validador.ValidaDDL(this, ddlTipo, "O tipo deve ser selecionado.")) return false;

            if (hdfSelecao.Value == "LogNum")
            {
                if (!validador.ValidaTXT(this, txtNomLog, "O nome do logradouro deve ser informado.")) return false;
                if (!validador.ValidaTXT(this, txtNumLog, "O número do logradouro deve ser informado.")) return false;
                if (!validador.ValidaDDL(this, ddlBairro, "O bairro deve ser selecionado.")) return false;
                if (!validador.ValidaTXT(this, txtCodLog, "O nome do logradouro deve ser selecionado pela lista.")) return false;
            }
            else if (hdfSelecao.Value == "LatLong")
            {
                if (!validador.ValidaTXT(this, txtLatitude, "A latitude deve ser informada.")) return false;
                if (!validador.ValidaTXT(this, txtLongitude, "A longitude deve ser informada.")) return false;
            }

            string[] logradouroItems = GetCompletionLogradouro(txtNomLog.Text, 10, "contextKey");
            if (!logradouroItems.Any(item => item.Contains(txtNomLog.Text.ToUpper())))
            {
                ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                "swalPadrao('Atenção!', 'Nome de Logradouro não existe', 'warning')", true);
                divMapa.Visible = false;
                divBotao.Visible = false;
                return false;
            }
            return true;
        }
        private void LimparCampos()
        {
            txtID.Text = string.Empty;
            ddlTipo.SelectedIndex = -1;
            ddlBairro.SelectedIndex = -1;
            txtLocal.Text = string.Empty;
            txtNomLog.Text = string.Empty;
            txtNumLog.Text = string.Empty;
            txtLatitude.Text = "-23,";
            txtLongitude.Text = "-46,";
            txtLocal.Enabled = true;
            ddlTipo.Enabled = true;
            ddlBairro.Enabled = true;
            txtNomLog.Enabled = true;
            txtNumLog.Enabled = true;
            txtLatitude.Enabled = true;
            txtLongitude.Enabled = true;
            ddlBairro.Items.Clear();
        }
        private void CarregarGrid()
        {
            DataTable dt = new PluviometroDAL().Listar();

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
        private void LimparPesquisa()
        {
            rptTabelaDados1.DataSource = null;
            rptTabelaDados1.DataBind();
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
                ScriptManager.RegisterStartupScript(this, GetType(), @"AbrirModal", "openModal();", true);
        }
    }
}