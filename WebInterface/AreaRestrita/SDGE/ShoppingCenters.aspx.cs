using PortalSiga.Model.AreaRestrita.SDGE;
using PortalSiga.OracleDAL.AreaRestrita;
using PortalSiga.OracleDAL.AreaRestrita.Consultas;
using PortalSiga.OracleDAL.AreaRestrita.SDGE;
using PortalSiga.WebControls;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace WebInterface.AreaRestrita.SDGE
{
    public partial class ShoppingCenters : PageBase
    {
        protected string latitude;
        protected string longitude;
        protected void Page_Load(object sender, EventArgs e)
        {
            // Define qual permissão é necessária para acessar essa página
            PermissaoNecessaria = "SDGEShoppingCenters";
            //Botão Voltar
            BotaoVoltar.Click += BotaoVoltar_Click;

            if (!IsPostBack)
            {
                CarregarGrid();
                divListar.Visible = true;
                divEditar.Visible = false;
                divMapa.Visible = false;
                divBotoesMapa.Visible = false;
                lblTitulo.Text = "Gerenciar Shopping Centers";
                ScriptManager.RegisterStartupScript(this, GetType(), "esconderLoading", "esconderLoading();", true);
            }
        }
        protected void BotaoVoltar_Click(object sender, EventArgs e)
        {
            LimparCampos();
            if (divListar.Visible)
            {
                Response.Redirect("~/AreaRestrita/MenuDesenvGerEmprego.aspx");
            }
            else if (divEditar.Visible)
            {
                if (divMapa.Visible)
                {
                    if (txtTipo.Text == "Deletar")
                    {
                        divListar.Visible = true;
                        lblTitulo.Text = "Gerenciar Shopping Centers";
                        divEditar.Visible = false;
                        divMapa.Visible = false;
                        divBotoesMapa.Visible = false;

                        txtNomShopping.Enabled = false;
                        txtDscEndereco.Enabled = false;
                        txtNumLogradouro.Enabled = false;
                        ddlBairro.Enabled = false;
                        txtNomAdministradora.Enabled = false;
                        txtDscFuncionamento.Enabled = false;
                        txtAnoInauguracao.Enabled = false;
                        txtNumVagasVeic.Enabled = false;
                        ddlAcessibilidade.Enabled = false;
                        ddlBicicletario.Enabled = false;
                        ddlPtoRecargaVeic.Enabled = false;
                        txtNumTelefones.Enabled = false;
                        txtUrlSiteOfc.Enabled = false;
                        txtDscEmailContato.Enabled = false;
                        txtDscLatitude.Enabled = false;
                        txtDscLongitude.Enabled = false;
                        
                        btnAlertRadio.Visible = true;
                    }
                    else
                    {
                        divEditar.Visible = true;
                        lblTitulo.Text = "Atualizar Shopping Centers";
                        divMapa.Visible = false;
                        divBotoesMapa.Visible = false;

                        txtNomShopping.Enabled = true;
                        txtDscEndereco.Enabled = true;
                        txtNumLogradouro.Enabled = true;
                        ddlBairro.Enabled = true;
                        txtNomAdministradora.Enabled = true;
                        txtDscFuncionamento.Enabled = true;
                        txtAnoInauguracao.Enabled = true;
                        txtNumVagasVeic.Enabled = true;
                        ddlAcessibilidade.Enabled = true;
                        ddlBicicletario.Enabled = true;
                        ddlPtoRecargaVeic.Enabled = true;
                        txtNumTelefones.Enabled = true;
                        txtUrlSiteOfc.Enabled = true;
                        txtDscEmailContato.Enabled = true;
                        txtDscLatitude.Enabled = true;
                        txtDscLongitude.Enabled = true;
                        
                        btnAlertRadio.Visible = true;
                    };
                }
                else
                {
                    divListar.Visible = true;
                    divEditar.Visible = false;
                    LimparCampos();
                    lblTitulo.Text = "Gerenciar Shopping Centers";
                }
                ScriptManager.RegisterStartupScript(this, GetType(), "esconderLoading", "esconderLoading();", true);
            }
        }
        private void CarregarGrid()
        {
            DataTable dt = new ShoppingCentersDAL().Listar();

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
            divListar.Visible = false;
            divEditar.Visible = true;
            divMapa.Visible = false;
            divBotoesMapa.Visible = false;
            txtID.Text = hfIdRegistro1.Value;
            ShoppingCentersInfo Info = new ShoppingCentersDAL().Selecionar(txtID.Text);
            if (Info.CodLog != "")
            {
                CarregarBairros(Info.CodLog);
            }
            txtID.Text = Info.ID;
            txtNomShopping.Text = Info.NomShopping;
            txtCodLog.Text = Info.CodLog;
            txtNumLogradouro.Text = Info.NumLog;
            txtCodBairro.Text = Info.CodBairro;
            txtNomAdministradora.Text = Info.NomAdministradora;
            txtDscFuncionamento.Text = Info.DscFuncionamento;
            txtAnoInauguracao.Text = Info.NumAnoInauguracao;
            txtNumVagasVeic.Text = Info.NumVagasVeic;
            ddlAcessibilidade.SelectedIndex = ddlAcessibilidade.Items.IndexOf(ddlAcessibilidade.Items.FindByText(Info.DscAcessibilidade));
            ddlBicicletario.SelectedIndex = ddlBicicletario.Items.IndexOf(ddlBicicletario.Items.FindByText(Info.DscBicicletario));
            ddlPtoRecargaVeic.SelectedIndex = ddlPtoRecargaVeic.Items.IndexOf(ddlPtoRecargaVeic.Items.FindByText(Info.DscPtoRecargaVeic));
            txtNumTelefones.Text = Info.NumTelefones;
            txtUrlSiteOfc.Text = Info.UrlSiteOfc;
            txtDscEmailContato.Text = Info.DscEmailContato;
            txtDscEndereco.Text = Info.NomLog;
            ddlBairro.SelectedValue = txtCodBairro.Text;

            if (Info.DscLatitude == "")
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

            switch (hfAcao1.Value)
            {
                case "editar":
                    lblTitulo.Text = "Atualizar Shopping Centers";
                    txtTipo.Text = "Atualizar";
                    btnAcaoMapa.Text = "Atualizar";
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
                    lblTitulo.Text = "Excluir Shopping Centers";

                    txtNomShopping.Enabled = false;
                    txtDscEndereco.Enabled = false;
                    txtNumLogradouro.Enabled = false;
                    ddlBairro.Enabled = false;
                    txtNomAdministradora.Enabled = false;
                    txtDscFuncionamento.Enabled = false;
                    txtAnoInauguracao.Enabled = false;
                    txtNumVagasVeic.Enabled = false;
                    ddlAcessibilidade.Enabled = false;
                    ddlBicicletario.Enabled = false;
                    ddlPtoRecargaVeic.Enabled = false;
                    txtNumTelefones.Enabled = false;
                    txtUrlSiteOfc.Enabled = false;
                    txtDscEmailContato.Enabled = false;
                    txtDscLatitude.Enabled = false;
                    txtDscLongitude.Enabled = false;
                    break;
            }

            btnAlertRadio.Visible = true;
            ScriptManager.RegisterStartupScript(this, GetType(), "esconderLoading", "esconderLoading();", true);

        }
        protected void btnAdicionar_Click(object sender, EventArgs e)
        {
            txtTipo.Text = "Adicionar";
            divListar.Visible = false;
            divEditar.Visible = true;
            btnAlertRadio.Visible = true;
            btnAcaoMapa.Text = "Adicionar";
            lblTitulo.Text = "Adicionar Shopping Centers";
            LimparCampos();
        }
        protected void btnAcao_Click(object sender, EventArgs e)
        {
            Formatacao formatacao = new Formatacao();
            ShoppingCentersInfo Info = new ShoppingCentersInfo();

            if (Valida())
            {
                Info.ID = txtID.Text;
                Info.NomShopping = txtNomShopping.Text;
                Info.CodLog = txtCodLog.Text;
                Info.NumLog = txtNumLogradouro.Text;
                Info.NomAdministradora = txtNomAdministradora.Text;
                Info.DscFuncionamento = txtDscFuncionamento.Text;
                Info.NumAnoInauguracao = txtAnoInauguracao.Text;
                Info.NumVagasVeic = txtNumVagasVeic.Text;
                Info.DscAcessibilidade = ddlAcessibilidade.SelectedItem.Text;
                Info.DscBicicletario = ddlBicicletario.SelectedItem.Text;
                Info.DscPtoRecargaVeic = ddlPtoRecargaVeic.SelectedItem.Text;
                Info.NumTelefones = txtNumTelefones.Text;
                Info.UrlSiteOfc = txtUrlSiteOfc.Text;
                Info.DscEmailContato = txtDscEmailContato.Text;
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
                            new ShoppingCentersDAL().Incluir(Info);
                            ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                            "swalPadrao('Sucesso!', 'Inclusão efetuada com sucesso', 'success')", true);
                        break;
                    case "Atualizar":
                            new ShoppingCentersDAL().Alterar(Info);
                            ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                            "swalPadrao('Sucesso!', 'Alteração efetuada com sucesso', 'success')", true);
                        break;
                }

                LimparCampos();
                CarregarGrid();
                lblTitulo.Text = "Gerenciar Shopping Centers";

                divListar.Visible = true;
                divEditar.Visible = false;
                divMapa.Visible = false;
                divBotoesMapa.Visible = false;
                btnAlertRadio.Visible = true;

                ScriptManager.RegisterStartupScript(this, GetType(), "esconderLoading", "esconderLoading();", true);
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
            //Valida os campos antes de abrir o modal do clique no mapa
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
        protected void txtDscEndereco_TextChanged(object sender, EventArgs e)
        {
            txtCodLog.Text = string.Empty;
            txtNumLogradouro.Text = string.Empty;
            txtDscLatitude.Text = "-23,";
            txtDscLongitude.Text = "-46,";
            ddlBairro.Items.Clear();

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
                    "swalPadrao('Atenção!', 'O nome de logradouro não existe.', 'warning');", true);
                    txtDscEndereco.Text = string.Empty;
                    txtCodLog.Text = string.Empty;
                }
            }
            else
            {
                ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                    "swalPadrao('Atenção!', 'O nome de logradouro não existe.', 'warning');", true);
                txtDscEndereco.Text = string.Empty;
                txtCodLog.Text = string.Empty;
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
                divBotoesMapa.Visible = false;

                txtNomShopping.Enabled = true;
                txtDscEndereco.Enabled = true;
                txtNumLogradouro.Enabled = true;
                ddlBairro.Enabled = true;
                txtNomAdministradora.Enabled = true;
                txtDscFuncionamento.Enabled = true;
                txtAnoInauguracao.Enabled = true;
                txtNumVagasVeic.Enabled = true;
                ddlAcessibilidade.Enabled = true;
                ddlBicicletario.Enabled = true;
                ddlPtoRecargaVeic.Enabled = true;
                txtNumTelefones.Enabled = true;
                txtUrlSiteOfc.Enabled = true;
                txtDscEmailContato.Enabled = true;
                txtDscLatitude.Enabled = true;
                txtDscLongitude.Enabled = true;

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


                    txtNomShopping.Enabled = false;
                    txtDscEndereco.Enabled = false;
                    txtNumLogradouro.Enabled = false;
                    ddlBairro.Enabled = false;
                    txtNomAdministradora.Enabled = false;
                    txtDscFuncionamento.Enabled = false;
                    txtAnoInauguracao.Enabled = false;
                    txtNumVagasVeic.Enabled = false;
                    ddlAcessibilidade.Enabled = false;
                    ddlBicicletario.Enabled = false;
                    ddlPtoRecargaVeic.Enabled = false;
                    txtNumTelefones.Enabled = false;
                    txtUrlSiteOfc.Enabled = false;
                    txtDscEmailContato.Enabled = false;
                    txtDscLatitude.Enabled = false;
                    txtDscLongitude.Enabled = false;
                    
                    btnAlertRadio.Visible = false;
                    btnConfirmar.Visible = true;
                    LatLong();
                    ScriptManager.RegisterStartupScript(this, GetType(), "esconderLoading", "esconderLoading();", true);
                }
                else if (Valida() && hdfSelecao.Value != "undefined")
                {
                    if (hdfSelecao.Value == "LatLong")
                    {
                        if (txtDscLatitude.Text.Length < 6 && txtDscLongitude.Text.Length < 6)
                        {
                            ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                            "swalPadrao('Atenção!', 'Latitude e longitude inválidas. Preencha os campos corretamente.', 'warning')", true);
                            descerpag(1000);
                            return;
                        }
                    }
                    divEditar.Visible = true;
                    divMapa.Visible = true;
                    divBotoesMapa.Visible = true;
                    btnAcaoMapa.Visible = true;


                    txtNomShopping.Enabled = false;
                    txtDscEndereco.Enabled = false;
                    txtNumLogradouro.Enabled = false;
                    ddlBairro.Enabled = false;
                    txtNomAdministradora.Enabled = false;
                    txtDscFuncionamento.Enabled = false;
                    txtAnoInauguracao.Enabled = false;
                    txtNumVagasVeic.Enabled = false;
                    ddlAcessibilidade.Enabled = false;
                    ddlBicicletario.Enabled = false;
                    ddlPtoRecargaVeic.Enabled = false;
                    txtNumTelefones.Enabled = false;
                    txtUrlSiteOfc.Enabled = false;
                    txtDscEmailContato.Enabled = false;
                    txtDscLatitude.Enabled = false;
                    txtDscLongitude.Enabled = false;


                    ScriptManager.RegisterStartupScript(this, GetType(), "esconderLoading", "esconderLoading();", true);
                    btnAlertRadio.Visible = false;
                    btnConfirmar.Visible = false;
                    LatLong();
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
            txtNomShopping.Text = string.Empty;
            txtDscEndereco.Text = string.Empty;
            txtNumLogradouro.Text = string.Empty;
            ddlBairro.SelectedIndex = -1;
            txtNomAdministradora.Text = string.Empty;
            txtDscFuncionamento.Text = string.Empty;
            txtAnoInauguracao.Text = string.Empty;
            txtNumVagasVeic.Text = string.Empty;
            ddlAcessibilidade.SelectedIndex = -1;
            ddlBicicletario.SelectedIndex = -1;
            ddlPtoRecargaVeic.SelectedIndex = -1;
            txtNumTelefones.Text = string.Empty;
            txtUrlSiteOfc.Text = string.Empty;
            txtDscEmailContato.Text = string.Empty;
            txtDscLatitude.Text = "-23,";
            txtDscLongitude.Text = "-46,";


            txtNomShopping.Enabled = true;
            txtDscEndereco.Enabled = true;
            txtNumLogradouro.Enabled = true;
            ddlBairro.Enabled = true;
            txtNomAdministradora.Enabled = true;
            txtDscFuncionamento.Enabled = true;
            txtAnoInauguracao.Enabled = true;
            txtNumVagasVeic.Enabled = true;
            ddlAcessibilidade.Enabled = true;
            ddlBicicletario.Enabled = true;
            ddlPtoRecargaVeic.Enabled = true;
            txtNumTelefones.Enabled = true;
            txtUrlSiteOfc.Enabled = true;
            txtDscEmailContato.Enabled = true;
            txtDscLatitude.Enabled = true;
            txtDscLongitude.Enabled = true;
            ddlBairro.Items.Clear();
        }
        private bool Valida()
        {
            Validacao validador = new Validacao();
            if (txtTipo.Text == "Atualizar")
            {
                if (!validador.ValidaTXT(this, txtID, "A identificação do registro (ID) deve ser informada")) return false;
            }
            
            if (!validador.ValidaTXT(this, txtNomShopping, "O nome do shopping deve ser informado.")) return false;
            if (!validador.ValidaTXT(this, txtNomAdministradora, "O nome da administradora deve ser informado.")) return false;
            if (!validador.ValidaTXT(this, txtDscFuncionamento, "A descrição do funcionamento deve ser informada.")) return false;
            if (!validador.ValidaTXT(this, txtAnoInauguracao, "o ano de inauguração deve ser informado.")) return false;
            if (!validador.ValidaTXT(this, txtNumVagasVeic, "O número de vagas de veículos deve ser informado.")) return false;
            if (!validador.ValidaDDL(this, ddlAcessibilidade, "A descrição da acessibilidade deve ser informada.")) return false;
            if (!validador.ValidaDDL(this, ddlBicicletario, "A descrição do bicicletário deve ser informada.")) return false;
            if (!validador.ValidaDDL(this, ddlPtoRecargaVeic, "A descrição do ponto de recarga de veículos deve ser informada.")) return false;
            if (!validador.ValidaTXT(this, txtNumTelefones, "Os números de telefones devem ser informados.")) return false;
            if (!validador.ValidaTXT(this, txtUrlSiteOfc, "A URL do site oficial deve ser informada.")) return false;
            if (!validador.ValidaEMAIL(this, txtDscEmailContato, "O e-mail de contato deve ser informado.")) return false;

            if (hdfSelecao.Value == "LogNum")
            {
                if (!validador.ValidaTXT(this, txtDscEndereco, "O nome do logradouro deve ser informado.")) return false;
                if (!validador.ValidaTXT(this, txtNumLogradouro, "O número do logradouro deve ser informado.")) return false;
                if (!validador.ValidaDDL(this, ddlBairro, "O bairro deve ser selecionado.")) return false;
                if (!validador.ValidaTXT(this, txtCodLog, "O nome do logradouro deve ser selecionado pela lista.")) return false;
            }

            if (hdfSelecao.Value == "LatLong")
            {
                if (!validador.ValidaTXT(this, txtDscLatitude, "A latitude deve ser informada.")) return false;
                if (!validador.ValidaTXT(this, txtDscLongitude, "A longitude deve ser informada.")) return false;
            }

            string[] logradouroItems1 = GetCompletionLogradouro(txtDscEndereco.Text, 10, "contextKey");
            if (!logradouroItems1.Any(item => item.Contains(txtDscEndereco.Text.ToUpper())))
            {
                ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                "swalPadrao('Atenção!', 'Nome de Logradouro não existe', 'warning')", true);
                divMapa.Visible = false;
                divBotoesMapa.Visible = false;
                return false;
            }
            return true;
        }
        private void Deletar()
        {
            ClientScript.RegisterClientScriptBlock(GetType(), "alert",
            "swalPadrao('Sucesso!', 'Exclusão Efetuada com sucesso', 'success')", true);
            new ShoppingCentersDAL().Deletar(txtID.Text);
            btnAcaoMapa.Text = "Excluir";
            lblTitulo.Text = "Gerenciar Shopping Centers";
            divListar.Visible = true;
            divEditar.Visible = false;
            divMapa.Visible = false;
            divBotoesMapa.Visible = false;
            CarregarGrid();

            LimparCampos();
            ScriptManager.RegisterStartupScript(this, GetType(), "esconderLoading", "esconderLoading();", true);
        }
        private void NaoDeletou()
        {
            ClientScript.RegisterClientScriptBlock(GetType(), "alert",
            "swalPadrao('Cancelado', 'Seu item está seguro :)', 'info');", true);
            lblTitulo.Text = "Deletar Shopping Centers";
            divListar.Visible = true;
            divEditar.Visible = false;
            divMapa.Visible = false;
            divBotoesMapa.Visible = false;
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
            Formatacao formatacao = new Formatacao();
            Valida();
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
                    divEditar.Visible = true;
                    divMapa.Visible = false;
                    divBotoesMapa.Visible = false;

                    txtNomShopping.Enabled = true;
                    txtDscEndereco.Enabled = true;
                    txtNumLogradouro.Enabled = true;
                    ddlBairro.Enabled = true;
                    txtNomAdministradora.Enabled = true;
                    txtDscFuncionamento.Enabled = true;
                    txtAnoInauguracao.Enabled = true;
                    txtNumVagasVeic.Enabled = true;
                    ddlAcessibilidade.Enabled = true;
                    ddlBicicletario.Enabled = true;
                    ddlPtoRecargaVeic.Enabled = true;
                    txtNumTelefones.Enabled = true;
                    txtUrlSiteOfc.Enabled = true;
                    txtDscEmailContato.Enabled = true;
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

            descerpag(2000);

        }
    }
}