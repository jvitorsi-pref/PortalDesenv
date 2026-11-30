using PortalSiga.Model.AreaRestrita.Cultura;
using PortalSiga.OracleDAL.AreaRestrita.Cultura;
using PortalSiga.OracleDAL.AreaRestrita;
using PortalSiga.OracleDAL.AreaRestrita.Consultas;
using PortalSiga.WebControls;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace WebInterface.AreaRestrita.Cultura
{
    public partial class BustoEstatuaOutros : PageBase
    {
        protected string latitude;
        protected string longitude;
        protected string ClassFiscal;
        protected void Page_Load(object sender, EventArgs e)
        {
            // Define qual permissão é necessária para acessar essa página
            PermissaoNecessaria = "Cultura";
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
                lblTitulo.Text = "Gerenciar Equipamentos";
                ScriptManager.RegisterStartupScript(this, GetType(), "esconderLoading", "esconderLoading();", true);
            }
        }
        protected void BotaoVoltar_Click(object sender, EventArgs e)
        {
            if (divListar.Visible)
            {
                LimparCampos();
                Response.Redirect("~/AreaRestrita/MenuCultura.aspx");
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
                        ddlBairro.Enabled = false;
                        ddlAcesso.Enabled = false;
                        txtCodSetor.Enabled = false;
                        txtCodQuadra.Enabled = false;
                        txtCodLote.Enabled = false;
                        txtCodLog.Enabled = false;
                        txtNumLogradouro.Enabled = false;
                        txtDscLatitude.Enabled = false;
                        txtDscLongitude.Enabled = false;
                        txtDscLatitude.Enabled = false;
                        txtDscLongitude.Enabled = false;
                        btnAlertRadio.Visible = true;
                    }
                    else
                    {
                        ddlBairro.Enabled = true;
                        ddlAcesso.Enabled = true;
                        txtCodLog.Enabled = true;
                        txtNumLogradouro.Enabled = true;
                        txtDscLatitude.Enabled = true;
                        txtDscLongitude.Enabled = true;
                        txtDscLatitude.Enabled = true;
                        txtDscLongitude.Enabled = true;
                        btnAlertRadio.Visible = true;
                    }
                }
                else
                {
                    lblTitulo.Text = "Gerenciar Equipamentos";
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
            DataTable dt = new BustoEstatuaOutrosDAL().Listar();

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

            BustoEstatuaOutrosInfo Info = new BustoEstatuaOutrosDAL().Selecionar(txtID.Text);
            txtCodSetor.Text = Info.CodSetor;
            txtCodQuadra.Text = Info.CodQuadra;
            txtCodLote.Text = Info.CodLote;
            CarregarBairros();
            txtID.Text = Info.ID;
            txtDscDenominacao.Text = Info.DscDenominacao;
            txtDscLogradouro.Text = Info.DscLogradouro;
            txtNumLogradouro.Text = Info.NumLogradouro;
            if (ddlBairro.Items.FindByValue(Info.CodBairro) != null)
            {
                ddlBairro.SelectedValue = Info.CodBairro;
            }
            txtDscInformacao.Text = Info.DscInformacao;
            txtDscTipo.Text = Info.DscTipo;
            txtDscAutor.Text = Info.DscAutor;
            ddlAcesso.SelectedIndex = ddlAcesso.Items.IndexOf(ddlAcesso.Items.FindByText(Info.DscAcesso));
            txtDscLink.Text = Info.DscLink;
            txtDscLatitude.Text = (Info.DscLatitude == "") ? "-23," : Info.DscLatitude;
            txtDscLongitude.Text = (Info.DscLongitude == "") ? "-46," : Info.DscLongitude;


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
                    btnAcao.Text = "Ver Mapa";
                    btnAcaoMapa.Visible = false;
                    btnMapa.Visible = false;
                    btnAcaoMapa.Text = "Excluir";
                    lblTitulo.Text = "Excluir";
                    // Desabilita os campos
                    btnAlertRadio.Visible = true;
                    txtDscDenominacao.Enabled = false;
                    txtDscLogradouro.Enabled = false;
                    txtNumLogradouro.Enabled = false;
                    ddlBairro.Enabled = false;
                    txtDscInformacao.Enabled = false;
                    txtDscTipo.Enabled = false;
                    txtDscAutor.Enabled = false;
                    ddlAcesso.Enabled = false;
                    txtCodSetor.Enabled = false;
                    txtCodQuadra.Enabled = false;
                    txtCodLote.Enabled = false;
                    txtDscLink.Enabled = false;
                    txtDscLatitude.Enabled = false;
                    txtDscLongitude.Enabled = false;
                    ClientScript.RegisterClientScriptBlock(GetType(), "alert", "swalPadrao('Atenção!', 'Verifique os Dados Antes de Prosseguir', 'warning')", true);
                    break;
            }
        }
        protected void btnAdicionar_Click(object sender, EventArgs e)
        {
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
            LimparCampos();
        }
        protected void btnAcao_Click(object sender, EventArgs e)
        {
            if (!Valida()) return;
            Formatacao formatacao = new Formatacao();
            BustoEstatuaOutrosInfo Info = new BustoEstatuaOutrosInfo();
            Info.ID = txtID.Text;
            Info.DscDenominacao = txtDscDenominacao.Text;
            Info.DscLogradouro = txtDscLogradouro.Text;
            Info.NumLogradouro = txtNumLogradouro.Text;
            Info.CodBairro = ddlBairro.SelectedItem.Value;
            Info.DscInformacao = txtDscInformacao.Text;
            Info.DscTipo = txtDscTipo.Text;
            Info.DscAutor = txtDscAutor.Text;
            Info.DscAcesso = ddlAcesso.SelectedItem.Text;
            Info.CodSetor = txtCodSetor.Text;
            Info.CodQuadra = txtCodQuadra.Text;
            Info.CodLote = txtCodLote.Text;
            Info.DscLink = txtDscLink.Text;
            Info.DscLatitude = formatacao.FormataCoordenadas(txtDscLatitude.Text);
            Info.DscLongitude = formatacao.FormataCoordenadas(txtDscLongitude.Text);
            Info.TpoGeometria = hdfSelecao.Value;

            switch (txtTipo.Text)
            {
                case "adicionar":
                    new BustoEstatuaOutrosDAL().Incluir(Info);
                    ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                    "swalPadrao('Sucesso!', 'Inclusão efetuada com sucesso', 'success')", true);
                    lblTitulo.Text = "Gerenciar Equipamentos";
                    break;
                case "editar":
                    new BustoEstatuaOutrosDAL().Alterar(Info);
                    ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                    "swalPadrao('Sucesso!', 'Alteração efetuada com sucesso', 'success')", true);
                    lblTitulo.Text = "Gerenciar Equipamentos";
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
            if (txtNumLogradouro.Text != "")
            {
                SQL();
            }
            descerpag(1000);
        }
        protected void txtNumLogradouro_TextChanged(object sender, EventArgs e)
        {
            if (txtCodLog.Text != "")
                SQL();
            descerpag(1000);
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
            CarregarBairros();
        }
        private void CarregarBairros()
        {
            DataTable dt = new ConsultaBairrosDAL().ComboBairros();
            ddlBairro.DataSource = dt;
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
                txtDscDenominacao.Enabled = true;
                txtDscLogradouro.Enabled = true;
                txtNumLogradouro.Enabled = true;
                ddlBairro.Enabled = true;
                txtDscInformacao.Enabled = true;
                txtDscTipo.Enabled = true;
                txtDscAutor.Enabled = true;
                txtCodSetor.Enabled = false;
                txtCodQuadra.Enabled = false;
                txtCodLote.Enabled = false;
                ddlAcesso.Enabled = true;
                txtDscLink.Enabled = true;
                txtDscLatitude.Enabled = true;
                txtDscLongitude.Enabled = true;
                txtDscLatitude.Enabled = true;
                txtDscLongitude.Enabled = true;
                btnAcaoMapa.Visible = true;
                btnAlertRadio.Visible = true;
                hdfSelecao.Value = "";
                ScriptManager.RegisterStartupScript(this, GetType(), "esconderLoading", "esconderLoading();", true);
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
                    txtDscDenominacao.Enabled = false;
                    txtDscLogradouro.Enabled = false;
                    txtNumLogradouro.Enabled = false;
                    ddlBairro.Enabled = false;
                    txtDscInformacao.Enabled = false;
                    txtDscTipo.Enabled = false;
                    txtDscAutor.Enabled = false;
                    txtCodSetor.Enabled = false;
                    txtCodQuadra.Enabled = false;
                    txtCodLote.Enabled = false;
                    ddlAcesso.Enabled = false;
                    txtDscLink.Enabled = false;
                    txtDscLatitude.Enabled = false;
                    txtDscLongitude.Enabled = false;
                    txtDscLatitude.Enabled = false;
                    txtDscLongitude.Enabled = false;
                    btnAlertRadio.Visible = false;
                    btnConfirmar.Visible = true;
                    LatLong();
                    descerpag(1000);
                    ScriptManager.RegisterStartupScript(this, GetType(), "esconderLoading", "esconderLoading();", true);
                }
                else if (Valida() && hdfSelecao.Value != "undefined")
                {
                    divEditar.Visible = true;
                    divMapa.Visible = true;
                    divBotoes.Visible = true;
                    btnAcaoMapa.Visible = true;

                    txtDscDenominacao.Enabled = false;
                    txtDscLogradouro.Enabled = false;
                    txtNumLogradouro.Enabled = false;
                    ddlBairro.Enabled = false;
                    txtDscInformacao.Enabled = false;
                    txtDscTipo.Enabled = false;
                    txtDscAutor.Enabled = false;
                    txtCodSetor.Enabled = false;
                    txtCodQuadra.Enabled = false;
                    txtCodLote.Enabled = false;
                    ddlAcesso.Enabled = false;
                    txtDscLink.Enabled = false;
                    txtDscLatitude.Enabled = false;
                    txtDscLongitude.Enabled = false;
                    txtDscLatitude.Enabled = false;
                    txtDscLongitude.Enabled = false;
                    ScriptManager.RegisterStartupScript(this, GetType(), "esconderLoading", "esconderLoading();", true);
                    btnAlertRadio.Visible = false;
                    btnConfirmar.Visible = false;
                    LatLong();
                    descerpag(1000);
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
            txtDscDenominacao.Text = string.Empty;
            txtDscLogradouro.Text = string.Empty;
            txtNumLogradouro.Text = string.Empty;
            ddlBairro.SelectedIndex = -1;
            txtDscInformacao.Text = string.Empty;
            txtDscTipo.Text = string.Empty;
            txtDscAutor.Text = string.Empty;
            ddlAcesso.SelectedIndex = -1;
            txtCodSetor.Text = string.Empty;
            txtCodQuadra.Text = string.Empty;
            txtCodLote.Text = string.Empty;
            txtDscLink.Text = string.Empty;
            txtDscLatitude.Text = "-23,";
            txtDscLongitude.Text = "-46,";
            txtCodLog.Text = string.Empty;

            txtDscDenominacao.Enabled = true;
            txtDscLogradouro.Enabled = true;
            txtNumLogradouro.Enabled = true;
            ddlBairro.Enabled = true;
            txtDscInformacao.Enabled = true;
            txtDscTipo.Enabled = true;
            txtDscAutor.Enabled = true;
            ddlAcesso.Enabled = true;
            txtCodSetor.Enabled = false;
            txtCodQuadra.Enabled = false;
            txtCodLote.Enabled = false;
            txtDscLink.Enabled = true;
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
                if (!validador.ValidaTXT(this, txtID, "A identificação do registro (ID) deve ser informada")) return false;
            
            if (!validador.ValidaTXT(this, txtDscDenominacao, "A denominação deve ser informada")) return false;
            if (!validador.ValidaTXT(this, txtDscLogradouro, "O nome do logradouro deve ser informado")) return false;
            if (!validador.ValidaTXT(this, txtNumLogradouro, "O número do logradouro deve ser informado")) return false;
            if (!validador.ValidaDDL(this, ddlBairro, "Tipo de bairro deve ser selecionado")) return false;
            if (!validador.ValidaTXT(this, txtDscInformacao, "A informação adicional deve ser informada")) return false;
            if (!validador.ValidaTXT(this, txtDscTipo, "O tipo deve ser informado")) return false;
            if (!validador.ValidaTXT(this, txtDscAutor, "O autor deve ser informado")) return false;
            if (!validador.ValidaDDL(this, ddlAcesso, "Tipo de disponibilidade deve ser selecionado")) return false;
            if (!validador.ValidaTXT(this, txtCodSetor, "O código do setor deve ser informado")) return false;
            if (!validador.ValidaTXT(this, txtCodQuadra, "O código da quadra deve ser informado")) return false;
            if (!validador.ValidaTXT(this, txtCodLote, "O código do lote deve ser informado")) return false;
            if (!validador.ValidaTXT(this, txtDscLink, "O link deve ser informado")) return false;

            string[] logradouroItems1 = GetCompletionLogradouro(txtDscLogradouro.Text, 10, "contextKey");
            if (!logradouroItems1.Any(item => item.Contains(txtDscLogradouro.Text.ToUpper())))
            {
                ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                "swalPadrao('Atenção!', 'Nome de Logradouro não existe', 'warning')", true);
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
            new BustoEstatuaOutrosDAL().Deletar(txtID.Text);
            btnAcaoMapa.Text = "Excluir";
            LimparCampos();
            CarregarGrid();
            lblTitulo.Text = "Gerenciar Equipamentos";
            divListar.Visible = true;
            divEditar.Visible = false;
            divMapa.Visible = false;
            divBotoes.Visible = false;
            btnAlertRadio.Visible = true;
            txtDscLogradouro.Enabled = true;
            ScriptManager.RegisterStartupScript(this, GetType(), "esconderLoading", "esconderLoading();", true);
        }
        private void NaoDeletou()
        {
            ClientScript.RegisterClientScriptBlock(GetType(), "alert",
            "swalPadrao('Cancelado', 'Seu item está seguro :)', 'info');", true);
            LimparCampos();
            CarregarGrid();
            lblTitulo.Text = "Gerenciar Equipamentos";
            divListar.Visible = true;
            divEditar.Visible = false;
            divMapa.Visible = false;
            divBotoes.Visible = false;
            txtDscLogradouro.Enabled = true;
            ScriptManager.RegisterStartupScript(this, GetType(), "esconderLoading", "esconderLoading();", true);
        }
        public void descerpag(int n)
        {
            ScriptManager.RegisterStartupScript(this, GetType(), "scrollDown", $"window.scrollBy(0,{n});", true);
        }
        private void LatLong()
        {
            Valida();
            string txtLatLong = hdfSelecao.Value;
            if (txtLatLong == "LogNum")
            {
                if (int.TryParse(txtCodSetor.Text, out int setor) && int.TryParse(txtCodQuadra.Text, out int quadra) && int.TryParse(txtCodLote.Text, out int lote))
                {
                    DataTable dt = new WebServiceDAL().RetornaLatLongClassFiscal(setor, quadra, lote);

                    if (dt.Rows.Count > 0)
                    {
                        latitude = dt.Rows[0]["LATITUDE"].ToString();
                        longitude = dt.Rows[0]["LONGITUDE"].ToString();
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
                    txtDscDenominacao.Enabled = true;
                    txtDscLogradouro.Enabled = true;
                    txtNumLogradouro.Enabled = true;
                    ddlBairro.Enabled = true;
                    txtDscInformacao.Enabled = true;
                    txtDscTipo.Enabled = true;
                    txtDscAutor.Enabled = true;
                    ddlAcesso.Enabled = true;
                    txtCodSetor.Enabled = false;
                    txtCodQuadra.Enabled = false;
                    txtCodLote.Enabled = false;
                    txtDscLink.Enabled = true;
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
    }
}