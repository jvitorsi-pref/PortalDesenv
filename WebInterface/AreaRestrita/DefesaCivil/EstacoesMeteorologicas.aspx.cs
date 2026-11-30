using PortalSiga.Model.AreaRestrita.DefesaCivil;
using PortalSiga.OracleDAL.AreaRestrita;
using PortalSiga.OracleDAL.AreaRestrita.Consultas;
using PortalSiga.OracleDAL.AreaRestrita.DefesaCivil;
using PortalSiga.WebControls;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace WebInterface.AreaRestrita.DefesaCivil
{
    public partial class EstacoesMeteorologicas : PageBase
    {
        protected string latitude;
        protected string longitude;
        protected string ClassFiscal;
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
                divBotoes.Visible = false;
                lblTitulo.Text = "Gerenciar Estações";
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
                    divBotoes.Visible = false;
                    btnAlertRadio.Visible = false;

                    if (txtTipo.Text == "excluir")
                    {
                        txtNomEstacao.Enabled = false;
                        txtNomLocalizacao.Enabled = false;
                        txtLinkAcesso.Enabled = false;
                        ddlTipo.Enabled = false;
                        txtNomLog.Enabled = false;
                        txtNumLog.Enabled = false;
                        ddlBairro.Enabled = false;
                        ddlTipo.Enabled = false;
                        txtLatitude.Enabled = false;
                        txtLongitude.Enabled = false;
                        txtMedida.Enabled = false;
                    }
                    else
                    {
                        txtNomEstacao.Enabled = true;
                        txtNomLocalizacao.Enabled = true;
                        txtLinkAcesso.Enabled = true;
                        ddlTipo.Enabled = true;
                        txtNomLog.Enabled = true;
                        txtNumLog.Enabled = true;
                        ddlBairro.Enabled = true;
                        ddlTipo.Enabled = true;
                        txtLatitude.Enabled = true;
                        txtLongitude.Enabled = true;
                        txtMedida.Enabled = true;
                    }
                }
                else
                {
                    lblTitulo.Text = "Gerenciar Estações";
                    divEditar.Visible = false;
                    divListar.Visible = true;
                    divMapa.Visible = false;
                    divBotoes.Visible = false;
                    btnAlertRadio.Visible = false;
                }
            }
        }
        protected void btnAdicionar_Click(object sender, EventArgs e)
        {
            txtTipo.Text = "adicionar";
            divListar.Visible = false;
            divEditar.Visible = true;
            divMapa.Visible = false;
            divBotoes.Visible = false;
            btnAcao.Text = "Ver Mapa";
            btnAcaoMapa.Text = "Adicionar";
            lblTitulo.Text = "Adicionar";
            btnAlertRadio.Visible = true;
            LimparCampos();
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
            txtCodSetor.Text = string.Empty;
            txtCodQuadra.Text = string.Empty;
            txtCodLote.Text = string.Empty;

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
                CarregarBairros(txtCodLog.Text);
            if (txtNumLog.Text != "")
                SQL();
            descerpag(1000);
            ScriptManager.RegisterStartupScript(this, GetType(), "esconderLoading", "esconderLoading();", true);
        }
        protected void txtNumLog_TextChanged(object sender, EventArgs e)
        {
            if (txtCodLog.Text != "" && txtNumLog.Text != "")
                SQL();
            descerpag(1000);
            ScriptManager.RegisterStartupScript(this, GetType(), "esconderLoading", "esconderLoading();", true);
        }
        protected void btnAcao_Click(object sender, EventArgs e)
        {
            if (!Valida()) return;
            Formatacao formatacao = new Formatacao();
            EstacoesMeteorologicasInfo Info = new EstacoesMeteorologicasInfo();
            Info.Id = txtID.Text;
            Info.NomEquipamento = txtNomEstacao.Text;
            Info.NomLocalizacao = txtNomLocalizacao.Text;
            Info.LinkAcesso = txtLinkAcesso.Text;
            Info.CodSetor = txtCodSetor.Text;
            Info.CodQuadra = txtCodQuadra.Text;
            Info.CodLote = txtCodLote.Text;
            Info.CodLogradouro = txtCodLog.Text;
            Info.NomLogradouro = txtNomLog.Text;
            Info.NumLogradouro = txtNumLog.Text;
            Info.CodBairro = ddlBairro.SelectedValue;
            Info.IdTipo = ddlTipo.SelectedValue;
            Info.DscLatitude = formatacao.FormataCoordenadas(txtLatitude.Text);
            Info.DscLongitude = formatacao.FormataCoordenadas(txtLongitude.Text);
            Info.DscMedida = txtMedida.Text.Replace(',', '.');
            Info.TpoGeometria = hdfSelecao.Value;

            switch (txtTipo.Text)
            {
                case "adicionar":
                    btnAcaoMapa.Text = "Adicionar";
                    new EstacoesMeteorologicasDAL().Incluir(Info);
                    ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                    "swalPadrao('Sucesso!', 'Inclusão efetuada com sucesso', 'success')", true);
                    break;
                case "editar":
                    btnAcaoMapa.Text = "Atualizar";
                    new EstacoesMeteorologicasDAL().Alterar(Info);
                    ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                    "swalPadrao('Sucesso!', 'Alteração efetuada com sucesso', 'success')", true);
                    break;
            }
            LimparCampos();
            lblTitulo.Text = "Gerenciar Estações";
            divListar.Visible = true;
            divEditar.Visible = false;
            divMapa.Visible = false;
            divBotoes.Visible = false;
            ddlBairro.Visible = true;
            txtNomLog.Visible = true;
            btnAlertRadio.Visible = true;
            CarregarGrid();
            ScriptManager.RegisterStartupScript(this, GetType(), "esconderLoading", "esconderLoading();", true);
        }
        protected void btnMapa_Click(object sender, EventArgs e)
        {
            txtNomLog.Enabled = true;
            if (divMapa.Visible && divEditar.Visible)
            {
                divEditar.Visible = true;
                divMapa.Visible = false;
                divBotoes.Visible = false;
                ddlBairro.Enabled = true;
                txtNomEstacao.Enabled = true;
                txtNomLocalizacao.Enabled = true;
                txtLinkAcesso.Enabled = true;
                ddlTipo.Enabled = true;
                txtNomLog.Enabled = true;
                txtNumLog.Enabled = true;
                ddlBairro.Enabled = true;
                ddlTipo.Enabled = true;
                txtLatitude.Enabled = true;
                txtLongitude.Enabled = true;
                txtMedida.Enabled = true;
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
                    divBotoes.Visible = true;
                    btnAcaoMapa.Visible = false;
                    LatLong();
                    txtNomEstacao.Enabled = false;
                    txtNomLocalizacao.Enabled = false;
                    txtLinkAcesso.Enabled = false;
                    ddlTipo.Enabled = false;
                    txtNomLog.Enabled = false;
                    txtNumLog.Enabled = false;
                    ddlBairro.Enabled = false;
                    ddlTipo.Enabled = false;
                    txtLatitude.Enabled = false;
                    txtLongitude.Enabled = false;
                    txtMedida.Enabled = false;

                    btnAlertRadio.Visible = false;
                    btnConfirmar.Visible = true;
                    btnExcluir.Visible = true;
                    descerpag(1000);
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
                    divBotoes.Visible = true;
                    btnAcaoMapa.Visible = true;
                    txtNomEstacao.Enabled = false;
                    txtNomLocalizacao.Enabled = false;
                    txtLinkAcesso.Enabled = false;
                    ddlTipo.Enabled = false;
                    txtNomLog.Enabled = false;
                    txtNumLog.Enabled = false;
                    ddlBairro.Enabled = false;
                    ddlTipo.Enabled = false;
                    txtLatitude.Enabled = false;
                    txtLongitude.Enabled = false;
                    txtMedida.Enabled = false;
                    btnAlertRadio.Visible = false;
                    btnConfirmar.Visible = false;
                    btnExcluir.Visible = false;
                    LatLong();
                    descerpag(1000);
                }
            }
            ScriptManager.RegisterStartupScript(this, GetType(), "esconderLoading", "esconderLoading();", true);
        }
        protected void btnExcluir_Click(object sender, EventArgs e)
        {
            string hdhConfirmacao = txtConfirmacao.Value;
            if (hdhConfirmacao == "Sim")
            {
                ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                "swalPadrao('Sucesso!', 'Exclusão Efetuada com sucesso', 'success')", true);
                new EstacoesMeteorologicasDAL().Deletar(txtID.Text);
                btnAcaoMapa.Text = "Excluir";
                lblTitulo.Text = "Gerenciar Estações";
                divListar.Visible = true;
                divEditar.Visible = false;
                divMapa.Visible = false;
                divBotoes.Visible = false;
                txtNomLog.Enabled = true;
                CarregarGrid();
            }
            else if (hdhConfirmacao == "Nao")
            {
                ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                "swalPadrao('Cancelado', 'Seu item está seguro :)', 'info');", true);
                lblTitulo.Text = "Gerenciar Estações";
                divListar.Visible = true;
                divEditar.Visible = false;
                divMapa.Visible = false;
                divBotoes.Visible = false;
                txtNomLog.Enabled = true;
                CarregarGrid();
            }
        }
        protected void btnOkCliqueMapa_Click(object sender, EventArgs e)
        {
            latitude = txtLatitude.Text;
            longitude = txtLongitude.Text;
            ScriptManager.RegisterStartupScript(this, GetType(), @"mostrarMapa", "document.getElementById('" + btnAcao.ClientID + @"').click();", true);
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
            divBotoes.Visible = false;

            EstacoesMeteorologicasInfo Info = new EstacoesMeteorologicasDAL().Selecionar(txtID.Text);
            txtCodLog.Text = Info.CodLogradouro;
            if (txtCodLog.Text != "") {
                CarregarBairros(txtCodLog.Text);
            }
            txtNomEstacao.Text = Info.NomEquipamento;
            txtNomLocalizacao.Text = Info.NomLocalizacao;
            txtLinkAcesso.Text = Info.LinkAcesso;
            txtCodSetor.Text = Info.CodSetor;
            txtCodQuadra.Text = Info.CodQuadra;
            txtCodLote.Text = Info.CodLote;
            txtNomLog.Text = Info.NomLogradouro;
            txtNumLog.Text = Info.NumLogradouro;
            ddlBairro.SelectedValue = Info.CodBairro;
            ddlTipo.SelectedIndex = ddlTipo.Items.IndexOf(ddlTipo.Items.FindByValue(Info.IdTipo));
            txtMedida.Text = Info.DscMedida;
            txtLatitude.Text = Info.DscLatitude;
            txtLongitude.Text = Info.DscLongitude;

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
                    btnAcaoMapa.Text = "Excluir";
                    lblTitulo.Text = "Excluir";
                    btnAlertRadio.Visible = true;
                    txtNomEstacao.Enabled = false;
                    txtNomLocalizacao.Enabled = false;
                    txtLinkAcesso.Enabled = false;
                    ddlTipo.Enabled = false;
                    txtNomLog.Enabled = false;
                    txtNumLog.Enabled = false;
                    ddlBairro.Enabled = false;
                    ddlTipo.Enabled = false;
                    txtLatitude.Enabled = false;
                    txtLongitude.Enabled = false;
                    txtMedida.Enabled = false;
                    break;
            }
            ScriptManager.RegisterStartupScript(this, GetType(), "esconderLoading", "esconderLoading();", true);
        }
        private void LimparCampos()
        {
            txtID.Text = string.Empty;
            txtNomEstacao.Text = string.Empty;
            txtNomLocalizacao.Text = string.Empty;
            txtLinkAcesso.Text = string.Empty;
            txtCodSetor.Text = string.Empty;
            txtCodQuadra.Text = string.Empty;
            txtCodLote.Text = string.Empty;
            txtCodLog.Text = string.Empty;
            txtNomLog.Text = string.Empty;
            txtNumLog.Text = string.Empty;
            ddlBairro.SelectedIndex = -1;
            ddlBairro.Items.Clear();
            ddlTipo.SelectedIndex = -1;
            txtMedida.Text = string.Empty;
            txtLatitude.Text = "-23,";
            txtLongitude.Text = "-46,";
            txtNomEstacao.Enabled = true;
            txtNomLocalizacao.Enabled = true;
            txtLinkAcesso.Enabled = true;
            ddlTipo.Enabled = true;
            txtNomLog.Enabled = true;
            txtNumLog.Enabled = true;
            ddlBairro.Enabled = true;
            ddlTipo.Enabled = true;
            txtLatitude.Enabled = true;
            txtLongitude.Enabled = true;
            txtMedida.Enabled = true;
        }
        private bool Valida()
        {
            Validacao validador = new Validacao();
            if (txtTipo.Text == "editar")
                if (!validador.ValidaTXT(this, txtID, "A identificação do registro (ID) deve ser informada.")) return false;

            if (!validador.ValidaTXT(this, txtNomEstacao, "O nome da estação deve ser informado.")) return false;
            if (!validador.ValidaTXT(this, txtNomLocalizacao, "A localização deve ser informada.")) return false;
            if (!validador.ValidaTXT(this, txtLinkAcesso, "O link de acesso deve ser informado.")) return false;
            if (!validador.ValidaTXT(this, txtMedida, "A medida deve ser informada.")) return false;
            if (!validador.ValidaDDL(this, ddlTipo, "O tipo deve ser selecionado.")) return false;

            if (hdfSelecao.Value == "LogNum")
            {
                if (!validador.ValidaTXT(this, txtNomLog, "O nome do logradouro deve ser informado.")) return false;
                if (!validador.ValidaTXT(this, txtNumLog, "O número do logradouro deve ser informado.")) return false;
                if (!validador.ValidaDDL(this, ddlBairro, "O bairro deve ser selecionado.")) return false;
                if (!validador.ValidaTXT(this, txtCodLog, "O nome do logradouro deve ser selecionado pela lista.")) return false;
            }
            if (!validador.ValidaTXT(this, txtCodSetor, "O setor deve ser informado.")) return false;
            if (!validador.ValidaTXT(this, txtCodQuadra, "A quadra deve ser informada.")) return false;
            if (!validador.ValidaTXT(this, txtCodLote, "O lote deve ser informado.")) return false;

            if (hdfSelecao.Value == "LatLong")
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
                divBotoes.Visible = false;
                return false;
            }
            return true;
        }
        private void CarregarGrid()
        {
            DataTable dt = new EstacoesMeteorologicasDAL().Listar();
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
        private void CarregarBairros(string codLog)
        {
            DataTable dt1 = new ConsultaBairrosDAL().ComboBairrosRua(codLog);
            ddlBairro.DataSource = dt1;
            ddlBairro.DataBind();
            ddlBairro.Items.Insert(0, new ListItem("Selecione", ""));
        }
        private void CarregarCombo()
        {
            DataTable dt1 = new EstacoesMeteorologicasDAL().ComboTipo();
            ddlTipo.DataSource = dt1;
            ddlTipo.DataBind();
            ddlTipo.Items.Insert(0, new ListItem("Selecione", ""));
        }
        private void LimparPesquisa()
        {
            rptTabelaDados1.DataSource = null;
            rptTabelaDados1.DataBind();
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
                        txtLatitude.Text = latitude;
                        txtLongitude.Text = longitude;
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
        public void descerpag(int n)
        {
            ScriptManager.RegisterStartupScript(this, GetType(), "scrollDown", $"window.scrollBy(0,{n});", true);
        }
        private void SQL()
        {
            if (int.TryParse(txtCodLog.Text, out int codLog) && int.TryParse(txtNumLog.Text, out int numLog))
            {
                DataTable dt = new WebServiceDAL().RetornaSQL(codLog, numLog);

                if (dt.Rows.Count > 0)
                {
                    ClassFiscal = dt.Rows[0]["CLASS_FISCAL"].ToString();
                }
                else
                {
                    ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                    "swalPadrao('Atenção!', 'Nenhum registro encontrado.', 'warning')", true);
                }
            }
            if (ClassFiscal.Length == 10 && ClassFiscal[2] == '.' && ClassFiscal[6] == '.')
            {
                // Divide a classe fiscal em partes (setor, quadra e lote) e atribui aos campos de texto correspondentes
                txtCodSetor.Text = ClassFiscal.Substring(0, 2).Trim();
                txtCodQuadra.Text = ClassFiscal.Substring(3, 3).Trim();
                txtCodLote.Text = ClassFiscal.Substring(7, 3).Trim();
            }
        }
        protected void btnCliqueMapa_Click(object sender, EventArgs e)
        {
            if (Valida())
                ScriptManager.RegisterStartupScript(this, GetType(), @"AbrirModal", "openModal();", true);
        }
    }
}