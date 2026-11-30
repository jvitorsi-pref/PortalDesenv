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

namespace WebInterface.AreaRestrita.Seguranca.PolCientifica
{
    public partial class Superintendencia : PageBase
    {
        protected string latitude;
        protected string longitude;
        protected string ClassFiscal;
        protected void Page_Load(object sender, EventArgs e)
        {
            // Define qual permissão é necessária para acessar essa página
            PermissaoNecessaria = "Seguranca";
            //Botão Voltar
            BotaoVoltar.Click += BotaoVoltar_Click;

            if (!IsPostBack)
            {
                CarregarGrid();
                divListar.Visible = true;
                divEditar.Visible = false;
                divMapa.Visible = false;
                divBotoesMapa.Visible = false;
                lblTitulo.Text = "Gerenciar Superintendência";
                ScriptManager.RegisterStartupScript(this, GetType(), "esconderLoading", "esconderLoading();", true);
            }
        }
        protected void BotaoVoltar_Click(object sender, EventArgs e)
        {
            if (divListar.Visible)
            {
                Response.Redirect("~/AreaRestrita/Seguranca/MenuPolCientifica.aspx");
                LimparCampos();
            }

            else if (divEditar.Visible)
            {
                if (divMapa.Visible)
                {
                    if (txtTipo.Text == "Deletar")
                    {
                        divListar.Visible = true;
                        lblTitulo.Text = "Gerenciar Superintendência";
                        divEditar.Visible = false;
                        divMapa.Visible = false;
                        divBotoesMapa.Visible = false;
                        ddlBairro.Enabled = false;
                        txtSuperin.Enabled = false;
                        txtFuncionamento.Enabled = false;
                        txtSite.Enabled = false;
                        txtNumTel.Enabled = false;
                        txtNomLog.Enabled = false;
                        txtNumLog.Enabled = false;
                        txtLatitude.Enabled = false;
                        txtLongitude.Enabled = false;
                        btnAlertRadio.Visible = true;
                    }
                    else
                    {
                        divEditar.Visible = true;
                        divMapa.Visible = false;
                        divBotoesMapa.Visible = false;
                        ddlBairro.Enabled = true;
                        txtSuperin.Enabled = true;
                        txtFuncionamento.Enabled = true;
                        txtSite.Enabled = true;
                        txtNumTel.Enabled = true;
                        txtNomLog.Enabled = true;
                        txtNumLog.Enabled = true;
                        txtLatitude.Enabled = true;
                        txtLongitude.Enabled = true;
                        btnAlertRadio.Visible = true;
                    };
                }
                else
                {
                    LimparCampos();
                    divListar.Visible = true;
                    lblTitulo.Text = "Gerenciar Superintendência";
                    divEditar.Visible = false;

                }
            }
        }
        protected void btnAdicionar_Click(object sender, EventArgs e)
        {
            txtTipo.Text = "Adicionar";
            divListar.Visible = false;
            divEditar.Visible = true;
            divMapa.Visible = false;
            divBotoesMapa.Visible = false;
            btnAcaoMapa.Text = "Adicionar";
            lblTitulo.Text = "Adicionar Nova Superintendência";
            btnAlertRadio.Visible = true;
            LimparCampos();
        }
        protected void btnTabelaDados1_Click(object sender, EventArgs e)
        {
            LimparCampos();
            divListar.Visible = false;
            divEditar.Visible = true;
            divMapa.Visible = false;
            divBotoesMapa.Visible = false;
            txtID.Text = hfIdRegistro1.Value;
            SuperintendenciaInfo Info = new SuperintendenciaDAL().Selecionar(txtID.Text);
            if (Info.CodLogradouro != "")
            {
                CarregarBairros(Info.CodLogradouro);
            }
            txtSuperin.Text = Info.NomSuperin;
            txtFuncionamento.Text = Info.DscFuncionamento;
            txtSite.Text = Info.DscLink;
            txtNumTel.Text = Info.NumTelefone;
            ddlBairro.SelectedValue = Info.CodBairro;
            txtCodLog.Text = Info.CodLogradouro;
            txtNomLog.Text = Info.NomLogradouro;
            txtNumLog.Text = Info.NumLogradouro;
            txtSetor.Text = Info.CodSetor;
            txtQuadra.Text = Info.CodQuadra;
            txtLote.Text = Info.CodLote;
            if (Info.DscLatitude == "")
            {
                txtLatitude.Text = "-23,";
            }
            else
            {
                txtLatitude.Text = Info.DscLatitude;
            }
            if (Info.DscLongitude == "")
            {
                txtLongitude.Text = "-46,";
            }
            else
            {
                txtLongitude.Text = Info.DscLongitude;
            }

            switch (hfAcao1.Value)
            {
                case "editar":
                    txtTipo.Text = "Atualizar";
                    btnAcaoMapa.Text = "Atualizar";
                    lblTitulo.Text = "Atualizar Superintendência";
                    btnMapa.Visible = true;
                    btnAcaoMapa.Visible = true;
                    break;
                case "excluir":
                    ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                       "swalPadrao('Atenção!', 'Verifique os Dados Antes de Prosseguir', 'warning')", true);
                    txtTipo.Text = "Deletar";
                    btnAcaoMapa.Visible = false;
                    btnMapa.Visible = false;
                    btnAcaoMapa.Text = "Excluir";
                    lblTitulo.Text = "Excluir Superintendência";

                    ddlBairro.Enabled = false;
                    txtSuperin.Enabled = false;
                    txtFuncionamento.Enabled = false;
                    txtSite.Enabled = false;
                    txtNumTel.Enabled = false;
                    txtCodLog.Enabled = false;
                    txtNomLog.Enabled = false;
                    txtNumLog.Enabled = false;
                    txtLatitude.Enabled = false;
                    txtLongitude.Enabled = false;
                    break;
            }

            btnAlertRadio.Visible = true;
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
        protected void txtNomLog_TextChanged(object sender, EventArgs e)
        {
            txtCodLog.Text = string.Empty;
            txtNumLog.Text = string.Empty;
            txtSetor.Text = string.Empty;
            txtQuadra.Text = string.Empty;
            txtLote.Text = string.Empty;
            ddlBairro.Items.Clear();
            txtLatitude.Text = "-23,";
            txtLongitude.Text = "-46,";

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
            if (txtCodLog.Text != "")
            {
                CarregarBairros(txtCodLog.Text);
            }
            if (txtNumLog.Text != "")
            {
                SQL();
            }
            descerpag(1000);
            ScriptManager.RegisterStartupScript(this, GetType(), "esconderLoading", "esconderLoading();", true);
        }
        protected void txtNumLog_TextChanged(object sender, EventArgs e)
        {
            if (txtCodLog.Text != "" && txtNumLog.Text != "")
            {
                SQL();
            }
            descerpag(1000);
            ScriptManager.RegisterStartupScript(this, GetType(), "esconderLoading", "esconderLoading();", true);
        }
        protected void btnAcao_Click(object sender, EventArgs e)
        {
            SuperintendenciaInfo Info = new SuperintendenciaInfo();
            Formatacao formatacao = new Formatacao();

            if (Valida())
            {
                Info.Id = txtID.Text;
                Info.NomSuperin = txtSuperin.Text;
                Info.DscFuncionamento = txtFuncionamento.Text;
                Info.DscLink = txtSite.Text;
                Info.NumTelefone = txtNumTel.Text;
                Info.CodSetor = txtSetor.Text;
                Info.CodQuadra = txtQuadra.Text;
                Info.CodLote = txtLote.Text;
                Info.CodBairro = ddlBairro.SelectedValue;
                Info.CodLogradouro = txtCodLog.Text;
                Info.NomLogradouro = txtNomLog.Text;
                Info.NumLogradouro = txtNumLog.Text;
                Info.DscLatitude = formatacao.FormataCoordenadas(txtLatitude.Text);
                Info.DscLongitude = formatacao.FormataCoordenadas(txtLongitude.Text);
                Info.TpoGeometria = hdfSelecao.Value;

                switch (txtTipo.Text)
                {
                    case "Adicionar":
                        btnAcaoMapa.Text = "Adicionar";
                        new SuperintendenciaDAL().Incluir(Info);
                        ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                        "swalPadrao('Sucesso!', 'Inclusão efetuada com sucesso', 'success')", true);
                        break;
                    case "Atualizar":
                        btnAcaoMapa.Text = "Atualizar";
                        new SuperintendenciaDAL().Alterar(Info);
                        ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                        "swalPadrao('Sucesso!', 'Alteração efetuada com sucesso', 'success')", true);
                        break;
                }

                LimparCampos();
                lblTitulo.Text = "Gerenciar Superintendência";
                divListar.Visible = true;
                divEditar.Visible = false;
                divMapa.Visible = false;
                divBotoesMapa.Visible = false;
                ddlBairro.Enabled = true;
                txtNomLog.Visible = true;
                btnAlertRadio.Visible = true;
                CarregarGrid();
            }
            ScriptManager.RegisterStartupScript(this, GetType(), "esconderLoading", "esconderLoading();", true);
        }
        protected void btnMapa_Click(object sender, EventArgs e)
        {
            txtNomLog.Enabled = true;
            if (divMapa.Visible && divEditar.Visible)
            {
                divEditar.Visible = true;
                divMapa.Visible = false;
                divBotoesMapa.Visible = false;
                ddlBairro.Enabled = true;
                txtSuperin.Enabled = true;
                txtFuncionamento.Enabled = true;
                txtSite.Enabled = true;
                txtNumTel.Enabled = true;
                txtCodLog.Enabled = true;
                txtNomLog.Enabled = true;
                txtNumLog.Enabled = true;
                txtLatitude.Enabled = true;
                txtLongitude.Enabled = true;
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
                    ddlBairro.Enabled = false;
                    txtSuperin.Enabled = false;
                    txtFuncionamento.Enabled = false;
                    txtSite.Enabled = false;
                    txtNumTel.Enabled = false;
                    txtCodLog.Enabled = false;
                    txtNomLog.Enabled = false;
                    txtNumLog.Enabled = false;
                    txtLatitude.Enabled = false;
                    txtLongitude.Enabled = false;
                    btnAlertRadio.Visible = false;
                    btnConfirmar.Visible = true;
                    btnExcluir.Visible = true;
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
                    ddlBairro.Enabled = false;
                    txtSuperin.Enabled = false;
                    txtFuncionamento.Enabled = false;
                    txtSite.Enabled = false;
                    txtNumTel.Enabled = false;
                    txtCodLog.Enabled = false;
                    txtNomLog.Enabled = false;
                    txtNumLog.Enabled = false;
                    txtLatitude.Enabled = false;
                    txtLongitude.Enabled = false;
                    btnAlertRadio.Visible = false;
                    btnConfirmar.Visible = false;
                    btnExcluir.Visible = false;
                    descerpag(1000);
                    ScriptManager.RegisterStartupScript(this, GetType(), "esconderLoading", "esconderLoading();", true);
                }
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
        private void LimparCampos()
        {
            txtID.Text = string.Empty;
            ddlBairro.SelectedIndex = -1;
            txtSuperin.Text = string.Empty;
            txtFuncionamento.Text = string.Empty;
            txtSite.Text = string.Empty;
            txtNumTel.Text = string.Empty;
            txtNomLog.Text = string.Empty;
            txtNumLog.Text = string.Empty;
            txtLatitude.Text = "-23,";
            txtLongitude.Text = "-46,";
            txtSetor.Text = string.Empty;
            txtQuadra.Text = string.Empty;
            txtLote.Text = string.Empty;
            ddlBairro.Enabled = true;
            txtSuperin.Enabled = true;
            txtFuncionamento.Enabled = true;
            txtSite.Enabled = true;
            txtNumTel.Enabled = true;
            txtNomLog.Enabled = true;
            txtNumLog.Enabled = true;
            txtLatitude.Enabled = true;
            txtLongitude.Enabled = true;
            ddlBairro.Items.Clear();
        }
        private bool Valida()
        {
            Validacao validador = new Validacao();

            if (txtTipo.Text == "Atualizar")
            {
                if (!validador.ValidaTXT(this, txtID, "A identificação do registro (ID) deve ser informada.")) return false;
            }
            if (!validador.ValidaTXT(this, txtSuperin, "O nome da Superintendência deve ser informado.")) return false;
            if (!validador.ValidaTXT(this, txtSite, "O link do site deve ser informado.")) return false;
            if (!validador.ValidaTXT(this, txtFuncionamento, "O horário de Funcionamento deve ser informado.")) return false;
            if (!validador.ValidaTXT(this, txtNumTel, "O número do telefone deve ser informado.")) return false;

            if (hdfSelecao.Value == "LogNum")
            {
                if (!validador.ValidaTXT(this, txtNomLog, "Nome do Logradouro deve ser informado.")) return false;
                if (!validador.ValidaTXT(this, txtCodLog, "O nome do Logradouro deve ser selecionado pela lista.")) return false;
                if (!validador.ValidaTXT(this, txtNumLog, "Número do Logradouro deve ser informado.")) return false;
                if (!validador.ValidaDDL(this, ddlBairro, "O bairro deve ser informado.")) return false;
            }
            else if (hdfSelecao.Value == "LatLong")
            {
                if (!validador.ValidaTXT(this, txtLatitude, "A Latitude deve ser informada.")) return false;
                if (!validador.ValidaTXT(this, txtLongitude, "A Longitude deve ser informado.")) return false;
            }
            string[] logradouroItems = GetCompletionLogradouro(txtNomLog.Text, 10, "contextKey");
            if (!logradouroItems.Any(item => item.Contains(txtNomLog.Text.ToUpper())))
            {
                ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                "swalPadrao('Atenção!', 'O nome de Logradouro não existe', 'warning');", true);
                divMapa.Visible = false;
                divBotoesMapa.Visible = false;
                return false;
            }
            return true;
        }
        private void CarregarGrid()
        {
            DataTable dt = new SuperintendenciaDAL().Listar();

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
        private void Deletar()
        {
            ClientScript.RegisterClientScriptBlock(GetType(), "alert",
            "swalPadrao('Sucesso!', 'Exclusão Efetuada com sucesso', 'success')", true);
            new SuperintendenciaDAL().Deletar(txtID.Text);
            btnAcaoMapa.Text = "Excluir";
            lblTitulo.Text = "Gerenciar Superintendência";
            divListar.Visible = true;
            divEditar.Visible = false;
            divMapa.Visible = false;
            divBotoesMapa.Visible = false;
            txtNomLog.Enabled = true;
            CarregarGrid();
            ScriptManager.RegisterStartupScript(this, GetType(), "esconderLoading", "esconderLoading();", true);
        }
        private void NaoDeletou()
        {
            ClientScript.RegisterClientScriptBlock(GetType(), "alert",
            "swalPadrao('Cancelado', 'Seu item está seguro :)', 'info');", true);
            lblTitulo.Text = "Gerenciar Superintendência";
            divListar.Visible = true;
            divEditar.Visible = false;
            divMapa.Visible = false;
            divBotoesMapa.Visible = false;
            txtNomLog.Enabled = true;
            CarregarGrid();
            ScriptManager.RegisterStartupScript(this, GetType(), "esconderLoading", "esconderLoading();", true);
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
                txtSetor.Text = ClassFiscal.Substring(0, 2).Trim();
                txtQuadra.Text = ClassFiscal.Substring(3, 3).Trim();
                txtLote.Text = ClassFiscal.Substring(7, 3).Trim();
            }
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
            Formatacao formatacao = new Formatacao();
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

                latitude = formatacao.FormataCoordenadas(txtLatitude.Text);
                longitude = formatacao.FormataCoordenadas(txtLongitude.Text);
            }
        }
    }
}