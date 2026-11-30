using PortalSiga.Model.AreaRestrita.Esporte;
using PortalSiga.OracleDAL.AreaRestrita;
using PortalSiga.OracleDAL.AreaRestrita.Consultas;
using PortalSiga.OracleDAL.AreaRestrita.Esporte;
using PortalSiga.WebControls;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace WebInterface.AreaRestrita.Esporte
{
    public partial class CamposDistritais : PageBase
    {
        protected string latitude;
        protected string longitude;
        protected string ClassFiscal;
        protected void Page_Load(object sender, EventArgs e)
        {
            // Define qual permissão é necessária para acessar essa página
            PermissaoNecessaria = "Esporte";
            //Botão Voltar
            BotaoVoltar.Click += BotaoVoltar_Click;
            btnTabelaDados1.Attributes["data-clientid"] = btnTabelaDados1.ClientID;

            if (!IsPostBack)
            {
                CarregarGrid();
                divListar.Visible = true;
                divEditar.Visible = false;
                divMapa.Visible = false;
                divBotoes.Visible = false;
                txtCodSetor.Enabled = false;
                txtCodQuadra.Enabled = false;
                txtCodLote.Enabled = false;
                lblTitulo.Text = "Gerenciar Campos Distritais";
                ScriptManager.RegisterStartupScript(this, GetType(), "esconderLoading", "esconderLoading();", true);
            }
        }
        protected void BotaoVoltar_Click(object sender, EventArgs e)
        {
            if (divListar.Visible)
            {
                Response.Redirect("~/AreaRestrita/MenuEsporte.aspx");
                return;
            }
            if (divEditar.Visible)
            {
                if (divMapa.Visible)
                {
                    divEditar.Visible = true;
                    divMapa.Visible = false;
                    divBotoes.Visible = false;
                    btnAlertRadio.Visible = false;

                    if (txtTipo.Text == "excluir")
                    {
                        txtDscObservacao.Enabled = false;
                        txtNomEquipamento.Enabled = false;
                        txtDscLogradouro.Enabled = false;
                        txtCodLog.Enabled = false;
                        txtNumLogradouro.Enabled = false;
                        ddlBairro.Enabled = false;
                        ddlDominio.Enabled = false;
                        txtDscLatitude.Enabled = false;
                        txtDscLongitude.Enabled = false;
                        btnAcao.Visible = false;
                        btnAlertRadio.Visible = true;
                    }
                    else
                    {
                        txtDscObservacao.Enabled = true;
                        txtNomEquipamento.Enabled = true;
                        txtDscLogradouro.Enabled = true;
                        txtCodLog.Enabled = true;
                        txtNumLogradouro.Enabled = true;
                        ddlBairro.Enabled = true;
                        ddlDominio.Enabled = true;
                        txtDscLatitude.Enabled = true;
                        txtDscLongitude.Enabled = true;
                        btnAcao.Visible = true;
                        btnAlertRadio.Visible = true;
                    };
                }
                else
                {
                    lblTitulo.Text = "Gerenciar Campos Distritais";
                    divEditar.Visible = false;
                    divListar.Visible = true;
                    divMapa.Visible = false;
                    divBotoes.Visible = false;
                    btnAlertRadio.Visible = false;
                }
            }
            ScriptManager.RegisterStartupScript(this, GetType(), "esconderLoading", "esconderLoading();", true);
        }
        private void CarregarGrid()
        {
            DataTable dt = new CamposDistritaisDAL().Listar();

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
            LimparCampos();
            string acao = hfAcao1.Value;
            txtTipo.Text = (acao == "") ? txtTipo.Text : acao;
            string id = hfIdRegistro1.Value;
            txtID.Text = id;

            divListar.Visible = false;
            divEditar.Visible = true;
            divMapa.Visible = false;
            divBotoes.Visible = false;

            CamposDistritaisInfo Info = new CamposDistritaisDAL().Selecionar(txtID.Text);
            txtID.Text = Info.Id;
            txtDscObservacao.Text = Info.Observacao;
            txtNomEquipamento.Text = Info.NomEquipamento;
            txtDscLogradouro.Text = Info.NomLogradouro;
            txtCodLog.Text = Info.CodLogradouro;
            txtNumLogradouro.Text = Info.NumLogradouro;
            txtCodSetor.Text = Info.CodSetor;
            txtCodQuadra.Text = Info.CodQuadra;
            txtCodLote.Text = Info.CodLote;
            if (Info.CodLogradouro != "")
            {
                CarregarBairros(Info.CodLogradouro);
                ddlBairro.SelectedValue = Info.CodBairro;
            }
            if (Info.IdDominio != "")
                ddlDominio.SelectedValue = Info.IdDominio;
            CarregarDominios();
            txtDscLatitude.Text = string.IsNullOrWhiteSpace(Info.DscLatitude) ? "-23," : Info.DscLatitude;
            txtDscLongitude.Text = string.IsNullOrWhiteSpace(Info.DscLongitude) ? "-46," : Info.DscLongitude;

            switch (txtTipo.Text)
            {
                case "editar":
                    lblTitulo.Text = "Atualizar";
                    btnAcao.Text = "Ver Mapa";
                    btnAcaoMapa.Text = "Atualizar";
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
                    txtDscObservacao.Enabled = false;
                    txtNomEquipamento.Enabled = false;
                    txtDscLogradouro.Enabled = false;
                    txtCodLog.Enabled = false;
                    txtNumLogradouro.Enabled = false;
                    ddlBairro.Enabled = false;
                    ddlDominio.Enabled = false;
                    txtDscLatitude.Enabled = false;
                    txtDscLongitude.Enabled = false;
                    break;
            }
            ScriptManager.RegisterStartupScript(this, GetType(), "esconderLoading", "esconderLoading();", true);
        }
        protected void btnAdicionar_Click(object sender, EventArgs e)
        {
            LimparCampos();
            txtTipo.Text = "adicionar";
            divListar.Visible = false;
            divEditar.Visible = true;
            divMapa.Visible = false;
            divBotoes.Visible = false;
            btnAcao.Text = "Adicionar";
            btnAcaoMapa.Text = "Adicionar";
            txtDscLatitude.Text = "-23,";
            txtDscLongitude.Text = "-46,";
            lblTitulo.Text = "Adicionar";
            btnAlertRadio.Visible = true;
            CarregarDominios();
        }
        protected void btnAcao_Click(object sender, EventArgs e)
        {
            if (!Valida()) return;
            Formatacao formatacao = new Formatacao();
            CamposDistritaisInfo Info = new CamposDistritaisInfo();
            Info.Id = txtID.Text;
            Info.Observacao = txtDscObservacao.Text;
            Info.NomEquipamento = txtNomEquipamento.Text;
            Info.NomLogradouro = txtDscLogradouro.Text;
            Info.CodLogradouro = txtCodLog.Text;
            Info.NumLogradouro = txtNumLogradouro.Text;
            Info.CodSetor = txtCodSetor.Text;
            Info.CodQuadra = txtCodQuadra.Text;
            Info.CodLote = txtCodLote.Text;
            Info.CodBairro = ddlBairro.SelectedValue;
            Info.IdDominio = ddlDominio.SelectedValue;
            Info.DscLatitude = formatacao.FormataCoordenadas(txtDscLatitude.Text);
            Info.DscLongitude = formatacao.FormataCoordenadas(txtDscLongitude.Text);
            Info.TpoGeometria = hdfSelecao.Value;

            switch (txtTipo.Text)
            {
                case "adicionar":
                    new CamposDistritaisDAL().Incluir(Info);
                    ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                    "swalPadrao('Sucesso!', 'Inclusão efetuada com sucesso', 'success')", true);
                    lblTitulo.Text = "Gerenciar Campos Distritais";
                    break;

                case "editar":
                    new CamposDistritaisDAL().Alterar(Info);
                    ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                    "swalPadrao('Sucesso!', 'Alteração efetuada com sucesso', 'success')", true);
                    lblTitulo.Text = "Gerenciar Campos Distritais";
                    break;
            }

            CarregarGrid();
            LimparCampos();
            divListar.Visible = true;
            divEditar.Visible = false;
            divMapa.Visible = false;
            divBotoes.Visible = false;
            btnAlertRadio.Visible = true;
            ScriptManager.RegisterStartupScript(this, GetType(), "esconderLoading", "esconderLoading();", true);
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
                ScriptManager.RegisterStartupScript(this, GetType(), @"abrirModal", "openModal();", true);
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
        protected void txtDsLogradouro_TextChanged(object sender, EventArgs e)
        {
            if (txtDscLogradouro.Text.Contains(" - "))
            {
                string nome_log = txtDscLogradouro.Text;
                int posicaoCaractere = nome_log.LastIndexOf("- ");
                string conteudoAntes = nome_log.Substring(0, posicaoCaractere).Trim();
                nome_log = nome_log.Substring(posicaoCaractere + 1);
                txtCodLog.Text = nome_log.Trim();
                txtDscLogradouro.Text = conteudoAntes;
            }
            if (txtCodLog.Text != "")
            {
                CarregarBairros(txtCodLog.Text);
            }
            descerpag(1000);
            ScriptManager.RegisterStartupScript(this, GetType(), "esconderLoading", "esconderLoading();", true);

        }
        protected void txtNumLogradouro_TextChanged(object sender, EventArgs e)
        {
            if (txtCodLog.Text != "")
            {
                SQL();
            }
            descerpag(1000);
            ScriptManager.RegisterStartupScript(this, GetType(), "esconderLoading", "esconderLoading();", true);
        }
        private void CarregarDominios()
        {
            DataTable dt1 = new CamposDistritaisDAL().ListarDominios();
            if (dt1.Rows.Count > 0)
            {
                ddlDominio.DataSource = dt1;
                ddlDominio.DataBind();
                ddlDominio.Items.Insert(0, new ListItem("Selecione", ""));
            }
            else
            {
                ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                        "swalPadrao('Atenção!', 'Nenhuma modalidade encontrada.', 'warning')", true);
            }
        }
        private void SQL()
        {
            if (int.TryParse(txtCodLog.Text, out int codLog) && int.TryParse(txtNumLogradouro.Text, out int numLog))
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
                divBotoes.Visible = false;
                txtDscObservacao.Enabled = true;
                txtNomEquipamento.Enabled = true;
                txtDscLogradouro.Enabled = true;
                txtCodLog.Enabled = true;
                txtNumLogradouro.Enabled = true;
                ddlBairro.Enabled = true;
                ddlDominio.Enabled = true;
                txtDscLatitude.Enabled = true;
                txtDscLongitude.Enabled = true;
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
                    txtDscObservacao.Enabled = false;
                    txtNomEquipamento.Enabled = false;
                    txtDscLogradouro.Enabled = false;
                    txtCodLog.Enabled = false;
                    txtNumLogradouro.Enabled = false;
                    ddlBairro.Enabled = false;
                    ddlDominio.Enabled = false;
                    txtDscLatitude.Enabled = false;
                    txtDscLongitude.Enabled = false;
                    btnAcao.Visible = true;
                    btnAlertRadio.Visible = false;
                    btnConfirmar.Visible = true;
                    LatLong();
                    descerpag(1000);
                }
                else if (Valida() && hdfSelecao.Value != "undefined")
                {
                    divEditar.Visible = true;
                    divMapa.Visible = true;
                    divBotoes.Visible = true;
                    btnAcaoMapa.Visible = true;

                    txtDscObservacao.Enabled = false;
                    txtNomEquipamento.Enabled = false;
                    txtDscLogradouro.Enabled = false;
                    txtCodLog.Enabled = false;
                    txtNumLogradouro.Enabled = false;
                    ddlBairro.Enabled = false;
                    ddlDominio.Enabled = false;
                    txtDscLatitude.Enabled = false;
                    txtDscLongitude.Enabled = false;
                    btnAcao.Visible = true;
                    btnAlertRadio.Visible = false;
                    btnConfirmar.Visible = false;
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
            txtDscObservacao.Text = string.Empty;
            txtNomEquipamento.Text = string.Empty;
            txtDscLogradouro.Text = string.Empty;
            txtCodLog.Text = string.Empty;
            txtNumLogradouro.Text = string.Empty;
            ddlBairro.SelectedIndex = -1;
            ddlDominio.SelectedIndex = -1;
            txtDscLatitude.Text = string.Empty;
            txtDscLongitude.Text = string.Empty;
            txtCodSetor.Text = string.Empty;
            txtCodQuadra.Text = string.Empty;
            txtCodLote.Text = string.Empty;
            txtCodLog.Text = string.Empty;

            txtDscObservacao.Enabled = true;
            txtNomEquipamento.Enabled = true;
            txtDscLogradouro.Enabled = true;
            txtCodLog.Enabled = true;
            txtNumLogradouro.Enabled = true;
            ddlBairro.Enabled = true;
            ddlDominio.Enabled = true;
            txtDscLatitude.Enabled = true;
            txtDscLongitude.Enabled = true;
            ddlBairro.Items.Clear();
        }
        private void LimparPesquisa()
        {
            rptTabelaDados1.DataSource = null;
            rptTabelaDados1.DataBind();
        }
        private bool Valida()
        {
            Validacao validador = new Validacao();
            if (txtTipo.Text == "editar")
                if (!validador.ValidaTXT(this, txtID, "A identificação do registro (ID) deve ser informada.")) return false;

            if (!validador.ValidaTXT(this, txtNomEquipamento, "O nome do equipamento deve ser informado.")) return false;
            if (!validador.ValidaTXT(this, txtDscObservacao, "A observação deve ser informada.")) return false;
            if (!validador.ValidaTXT(this, txtDscLogradouro, "O nome do logradouro deve ser informado.")) return false;
            if (!validador.ValidaTXT(this, txtNumLogradouro, "O número do logradouro deve ser informado.")) return false;
            if (!validador.ValidaDDL(this, ddlBairro, "O bairro deve ser selecionado.")) return false;
            if (!validador.ValidaTXT(this, txtCodSetor, "O código do setor deve ser informado.")) return false;
            if (!validador.ValidaTXT(this, txtCodQuadra, "O código da quadra deve ser informado.")) return false;
            if (!validador.ValidaTXT(this, txtCodLote, "O código do lote deve ser informado.")) return false;
            if (!validador.ValidaDDL(this, ddlDominio, "O domínido deve ser selecionado.")) return false;

            string[] logradouroItems1 = GetCompletionLogradouro(txtDscLogradouro.Text, 10, "contextKey");
            if (!logradouroItems1.Any(item => item.Contains(txtDscLogradouro.Text.ToUpper())))
            {
                ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                "swalPadrao('Atenção!', 'O nome de logradouro não existe.', 'warning')", true);
                divMapa.Visible = false;
                divBotoes.Visible = false;
                return false;
            }
            return true;
        }
        private void Deletar()
        {
            ClientScript.RegisterClientScriptBlock(GetType(), "alert",
            "swalPadrao('Sucesso!', 'Exclusão Efetuada com sucesso', 'success')", true);
            new CamposDistritaisDAL().Deletar(txtID.Text);
            btnAcaoMapa.Text = "Excluir";
            lblTitulo.Text = "Gerenciar Campos Distritais";
            divListar.Visible = true;
            divEditar.Visible = false;
            divMapa.Visible = false;
            divBotoes.Visible = false;
            btnAcao.Visible = true;
            btnAlertRadio.Visible = true;
            txtDscLogradouro.Enabled = true;
            CarregarGrid();
            LimparCampos();
            ScriptManager.RegisterStartupScript(this, GetType(), "esconderLoading", "esconderLoading();", true);
        }
        private void NaoDeletou()
        {
            ClientScript.RegisterClientScriptBlock(GetType(), "alert",
            "swalPadrao('Cancelado', 'Seu item está seguro :)', 'info');", true);
            lblTitulo.Text = "Gerenciar Campos Distritais";
            divListar.Visible = true;
            divEditar.Visible = false;
            divMapa.Visible = false;
            divBotoes.Visible = false;
            btnAcao.Visible = true;
            txtDscLogradouro.Enabled = true;
            CarregarGrid();
            LimparCampos();
            ScriptManager.RegisterStartupScript(this, GetType(), "esconderLoading", "esconderLoading();", true);
        }
        public void descerpag(int n)
        {
            ScriptManager.RegisterStartupScript(this, GetType(), "scrollDown", $"window.scrollBy(0,{n});", true);
        }
        private void LatLong()
        {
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
                    Formatacao formatacao = new Formatacao();
                    latitude = formatacao.FormataCoordenadas(txtDscLatitude.Text);
                    longitude = formatacao.FormataCoordenadas(txtDscLongitude.Text);
                }
                else
                {
                    divEditar.Visible = true;
                    divMapa.Visible = false;
                    divBotoes.Visible = false;
                    txtDscObservacao.Enabled = true;
                    txtDscLogradouro.Enabled = true;
                    txtNumLogradouro.Enabled = true;
                    ddlBairro.Enabled = true;
                    txtCodSetor.Enabled = true;
                    txtCodQuadra.Enabled = true;
                    txtCodLote.Enabled = true;
                    txtDscLatitude.Enabled = true;
                    txtDscLongitude.Enabled = true;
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
    }
}