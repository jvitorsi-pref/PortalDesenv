using PortalSiga.Model.AreaRestrita.Cultura;
using PortalSiga.OracleDAL.AreaRestrita;
using PortalSiga.OracleDAL.AreaRestrita.Consultas;
using PortalSiga.OracleDAL.AreaRestrita.Cultura;
using System;
using System.Collections.Generic;
using System.Data;
using System.Web.UI;
using System.Web.UI.WebControls;
using PortalSiga.WebControls;

namespace WebInterface.AreaRestrita.Cultura
{
    public partial class Equipamentos : PageBase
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
                CarregarCombos();
                divListar.Visible = true;
                divEditar.Visible = false;
                divMapa.Visible = false;
                divBotao.Visible = false;
                lblTitulo.Text = "Gerenciar Equipamentos";
                ScriptManager.RegisterStartupScript(this, GetType(), "esconderLoading", "esconderLoading();", true);
            }
        }
        protected void BotaoVoltar_Click(object sender, EventArgs e)
        {
            if (divListar.Visible)
            {
                Response.Redirect("~/AreaRestrita/MenuCultura.aspx");
                return;
            }

            else if (divEditar.Visible)
            {
                if (divMapa.Visible)
                {
                    divEditar.Visible = true;
                    divMapa.Visible = false;
                    btnAlertRadio.Visible = false;
                    divBotao.Visible = false;

                    if (txtTipo.Text == "excluir")
                    {
                        txtNomEquipamento.Enabled = false;
                        txtComplemento.Enabled = false;
                        ddlTipoEquipamento.Enabled = false;
                        txtTelefone.Enabled = false;
                        txtFuncionamento.Enabled = false;
                        txtEmail.Enabled = false;
                        txtObservacao.Enabled = false;
                        txtDescricao.Enabled = false;
                        txtSite1.Enabled = false;
                        txtSite2.Enabled = false;
                        ddlBairro.Enabled = false;
                        txtNomLog.Enabled = false;
                        txtNumLog.Enabled = false;
                        txtLatitude.Enabled = false;
                        txtLongitude.Enabled = false;
                        ddlAtiva.Enabled = false;
                    }
                    else
                    {
                        txtNomEquipamento.Enabled = true;
                        txtComplemento.Enabled = true;
                        ddlTipoEquipamento.Enabled = true;
                        txtTelefone.Enabled = true;
                        txtFuncionamento.Enabled = true;
                        txtEmail.Enabled = true;
                        txtObservacao.Enabled = true;
                        txtDescricao.Enabled = true;
                        txtSite1.Enabled = true;
                        txtSite2.Enabled = true;
                        ddlBairro.Enabled = true;
                        txtNomLog.Enabled = true;
                        txtNumLog.Enabled = true;
                        txtLatitude.Enabled = true;
                        txtLongitude.Enabled = true;
                        ddlAtiva.Enabled = true;
                    }
                }
                else
                {
                    lblTitulo.Text = "Gerenciar Equipamentos";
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
            LimparCampos();
            txtTipo.Text = "adicionar";
            divListar.Visible = false;
            divEditar.Visible = true;
            divMapa.Visible = false;
            divBotao.Visible = false;
            btnAcao.Text = "Ver Mapa";
            btnAcaoMapa.Text = "Adicionar";
            lblTitulo.Text = "Adicionar";
            btnAlertRadio.Visible = true;
            divAtiva.Visible = false;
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
            if (txtNomLog.Text.Contains(" - "))
            {
                string nome_log = txtNomLog.Text;
                int posicaoCaractere = nome_log.LastIndexOf("- ");
                string conteudoAntes = nome_log.Substring(0, posicaoCaractere).Trim();
                nome_log = nome_log.Substring(posicaoCaractere + 1);
                txtCodLog.Text = nome_log.Trim();
                txtNomLog.Text = conteudoAntes;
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
            if (txtCodLog.Text != "")
            {
                SQL();
            }
            descerpag(1000);
            ScriptManager.RegisterStartupScript(this, GetType(), "esconderLoading", "esconderLoading();", true);
        }
        protected void btnAcao_Click(object sender, EventArgs e)
        {
            if (!Valida()) return;
            Formatacao formatacao = new Formatacao();
            var info = new EquipamentosInfo
            {
                Id = txtID.Text,
                Tipo = ddlTipoEquipamento.SelectedValue,
                NomEquipamento = txtNomEquipamento.Text,
                NomComplemento = txtComplemento.Text,
                NumTelefone = txtTelefone.Text,
                DscFuncionamento = txtFuncionamento.Text,
                DscEmail = txtEmail.Text,
                DscObs = txtObservacao.Text,
                DscEquip = txtDescricao.Text,
                DscSite1 = txtSite1.Text,
                DscSite2 = txtSite2.Text,
                CodSetor = txtSetor.Text,
                CodQuadra = txtQuadra.Text,
                CodLote = txtLote.Text,
                CodBairro = ddlBairro.SelectedValue,
                CodLogradouro = txtCodLog.Text,
                NumLogradouro = txtNumLog.Text,
                NomLogradouro = txtNomLog.Text,
                Latitude = formatacao.FormataCoordenadas(txtLatitude.Text),
                Longitude = formatacao.FormataCoordenadas(txtLongitude.Text),
                IndAtiva = ddlAtiva.SelectedValue,
                TipoGeometria = hdfSelecao.Value,
            };
           
            switch (txtTipo.Text)
            {
                case "adicionar":
                    btnAcaoMapa.Text = "Adicionar";
                    new EquipamentosDAL().Incluir(info);
                    ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                    "swalPadrao('Sucesso!', 'Inclusão efetuada com sucesso', 'success')", true);
                    break;
                case "editar":
                    btnAcaoMapa.Text = "Atualizar";
                    new EquipamentosDAL().Alterar(info);
                    ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                    "swalPadrao('Sucesso!', 'Alteração efetuada com sucesso', 'success')", true);
                    break;
            }
            LimparCampos();
            CarregarGrid();
            CarregarCombos();
            lblTitulo.Text = "Gerenciar Equipamentos";
            divListar.Visible = true;
            divEditar.Visible = false;
            divMapa.Visible = false;
            divBotao.Visible = false;
            txtNomLog.Enabled = true;
            btnAcao.Visible = true;
            btnAlertRadio.Visible = true;
            ScriptManager.RegisterStartupScript(this, GetType(), "esconderLoading", "esconderLoading();", true);
        }
        protected void btnMapa_Click(object sender, EventArgs e)
        {
            txtNomLog.Enabled = true;
            if (divMapa.Visible && divEditar.Visible)
            {
                divEditar.Visible = true;
                divMapa.Visible = false;
                divBotao.Visible = false;

                txtNomEquipamento.Enabled = true;
                txtComplemento.Enabled = true;
                ddlTipoEquipamento.Enabled = true;
                txtTelefone.Enabled = true;
                txtFuncionamento.Enabled = true;
                txtEmail.Enabled = true;
                txtObservacao.Enabled = true;
                txtDescricao.Enabled = true;
                txtSite1.Enabled = true;
                txtSite2.Enabled = true;
                ddlBairro.Enabled = true;
                txtNomLog.Enabled = true;
                txtNumLog.Enabled = true;
                txtLatitude.Enabled = true;
                txtLongitude.Enabled = true;
                ddlAtiva.Enabled = true;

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
                       "swalPadrao('Atenção!', 'Ao desativar, seus dados continuarão salvos, mas não serão exibidos no mapa.', 'warning')", true);
                    divEditar.Visible = true;
                    divMapa.Visible = true;
                    divBotao.Visible = true;
                    btnMapa.Visible = false;
                    btnAcaoMapa.Visible = false;
                    LatLong();
                    txtLatitude.Text = latitude;
                    txtLongitude.Text = longitude;
                    txtNomEquipamento.Enabled = false;
                    txtComplemento.Enabled = false;
                    ddlTipoEquipamento.Enabled = false;
                    txtTelefone.Enabled = false;
                    txtFuncionamento.Enabled = false;
                    txtEmail.Enabled = false;
                    txtObservacao.Enabled = false;
                    txtDescricao.Enabled = false;
                    txtSite1.Enabled = false;
                    txtSite2.Enabled = false;
                    ddlBairro.Enabled = false;
                    txtNomLog.Enabled = false;
                    txtNumLog.Enabled = false;
                    txtLatitude.Enabled = false;
                    txtLongitude.Enabled = false;
                    ddlAtiva.Enabled = false;
                    btnAcao.Visible = false;
                    btnAlertRadio.Visible = false;
                    btnConfirmar.Visible = true;
                    descerpag(1000);
                }
                else if (Valida() && hdfSelecao.Value != "undefined")
                {
                    divEditar.Visible = true;
                    divMapa.Visible = true;
                    divBotao.Visible = true;
                    btnMapa.Visible = true;
                    btnAcaoMapa.Visible = true;
                    LatLong();
                    txtLatitude.Text = latitude;
                    txtLongitude.Text = longitude;
                    txtNomEquipamento.Enabled = false;
                    txtComplemento.Enabled = false;
                    ddlTipoEquipamento.Enabled = false;
                    txtTelefone.Enabled = false;
                    txtFuncionamento.Enabled = false;
                    txtEmail.Enabled = false;
                    txtObservacao.Enabled = false;
                    txtDescricao.Enabled = false;
                    txtSite1.Enabled = false;
                    txtSite2.Enabled = false;
                    ddlBairro.Enabled = false;
                    txtNomLog.Enabled = false;
                    txtNumLog.Enabled = false;
                    txtLatitude.Enabled = false;
                    txtLongitude.Enabled = false;
                    ddlAtiva.Enabled = false;
                    btnAcao.Visible = true;
                    btnAlertRadio.Visible = false;
                    btnConfirmar.Visible = false;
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
        private void CarregarGrid()
        {
            DataTable dt = new EquipamentosDAL().Listar();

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
        private bool Valida()
        {
            Validacao validador = new Validacao();

            if (hdfSelecao.Value == "LogNum")
            {
                if (!validador.ValidaTXT(this, txtNomLog, "O nome do logradouro deve ser informado")) return false;
                if (!validador.ValidaTXT(this, txtNumLog, "O número do logradouro deve ser informado")) return false;
                if (!validador.ValidaTXT(this, txtCodLog, "O nome do logradouro deve ser informado")) return false;
            }
            else if (hdfSelecao.Value == "LatLong")
            {
                if (!validador.ValidaTXT(this, txtLatitude, "A latitude deve ser informada")) return false;
                if (!validador.ValidaTXT(this, txtLongitude, "A longitude deve ser informada")) return false;
            }
            if (txtTipo.Text == "editar")
            {
                if (!validador.ValidaTXT(this, txtID, "A identificação do registro (ID) deve ser informada")) return false;
            }

            if (!validador.ValidaTXT(this, txtNomEquipamento, "O nome do equipamento deve ser informado")) return false;
            if (!validador.ValidaDDL(this, ddlBairro, "O bairro deve ser selecionado")) return false;
            if (!validador.ValidaTXT(this, txtFuncionamento, "O funcionamento deve ser informado")) return false;
            if (!validador.ValidaTXT(this, txtEmail, "O e-mail deve ser informado")) return false;
            if (!validador.ValidaTXT(this, txtTelefone, "O telefone deve ser informado")) return false;
            if (!validador.ValidaTXT(this, txtSite1, "O site1 deve ser informado")) return false;
            if (!validador.ValidaDDL(this, ddlTipoEquipamento, "Tipo de representação deve ser selecionado")) return false;

            return true;
        }
        private void Deletar()
        {
            ClientScript.RegisterClientScriptBlock(GetType(), "alert",
            "swalPadrao('Sucesso!', 'Equipamento desativado com sucesso!', 'success')", true);
            new EquipamentosDAL().Disativar(txtID.Text);
            btnAcaoMapa.Text = "Desativar";
            divListar.Visible = true;
            divEditar.Visible = false;
            divMapa.Visible = false;
            divBotao.Visible = false;
            btnAcao.Visible = true;
            txtNomLog.Enabled = true;
            lblTitulo.Text = "Gerenciar Equipamentos";
            CarregarGrid();
            CarregarCombos();
            ScriptManager.RegisterStartupScript(this, GetType(), "esconderLoading", "esconderLoading();", true);
        }
        private void LimparCampos()
        {
            txtID.Text = string.Empty;
            txtNomEquipamento.Text = string.Empty;
            txtComplemento.Text = string.Empty;
            ddlTipoEquipamento.SelectedIndex = -1;
            txtTelefone.Text = string.Empty;
            txtFuncionamento.Text = string.Empty;
            txtEmail.Text = string.Empty;
            txtObservacao.Text = string.Empty;
            txtDescricao.Text = string.Empty;
            txtSite1.Text = string.Empty;
            txtSite2.Text = string.Empty;
            ddlBairro.SelectedIndex = -1;
            txtSetor.Text = string.Empty;
            txtQuadra.Text = string.Empty;
            txtLote.Text = string.Empty;
            txtNomLog.Text = string.Empty;
            txtNumLog.Text = string.Empty;
            txtLatitude.Text = "-23,";
            txtLongitude.Text = "-46,";
            ddlBairro.Items.Clear();
            ddlAtiva.SelectedIndex = -1;
            txtNomEquipamento.Enabled = true;
            txtComplemento.Enabled = true;
            ddlTipoEquipamento.Enabled = true;
            txtTelefone.Enabled = true;
            txtFuncionamento.Enabled = true;
            txtEmail.Enabled = true;
            txtObservacao.Enabled = true;
            txtDescricao.Enabled = true;
            txtSite1.Enabled = true;
            txtSite2.Enabled = true;
            ddlBairro.Enabled = true;
            txtNomLog.Enabled = true;
            txtNumLog.Enabled = true;
            txtLatitude.Enabled = true;
            txtLongitude.Enabled = true;
            ddlAtiva.Enabled = true;
        }
        private void LimparPesquisa()
        {
            rptTabelaDados1.DataSource = null;
            rptTabelaDados1.DataBind();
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
        private void CarregarCombos()
        {
            DataTable dt = new EquipamentosDAL().ComboTipos();
            ddlTipoEquipamento.DataSource = dt;
            ddlTipoEquipamento.DataBind();
            ddlTipoEquipamento.Items.Insert(0, new ListItem("Selecione", ""));
        }
        private void NaoDeletou()
        {
            ClientScript.RegisterClientScriptBlock(GetType(), "alert",
            "swalPadrao('Cancelado', 'Seu item está seguro :)', 'info');", true);
            divListar.Visible = true;
            divEditar.Visible = false;
            divMapa.Visible = false;
            divBotao.Visible = false;
            btnAcao.Visible = true;
            txtNomLog.Enabled = true;
            lblTitulo.Text = "Gerenciar Equipamentos";
            CarregarGrid();
            CarregarCombos();
            ScriptManager.RegisterStartupScript(this, GetType(), "esconderLoading", "esconderLoading();", true);
        }
        private void CarregarBairros(string codLog)
        {
            DataTable dt = new ConsultaBairrosDAL().ComboBairrosRua(codLog);
            ddlBairro.DataSource = dt;
            ddlBairro.DataBind();
            ddlBairro.Items.Insert(0, new ListItem("Selecione", ""));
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

            EquipamentosInfo Info = new EquipamentosInfo();
            Info = new EquipamentosDAL().Selecionar(txtID.Text);
            if (Info.CodLogradouro != "")
                CarregarBairros(Info.CodLogradouro);
            ddlTipoEquipamento.SelectedIndex = ddlTipoEquipamento.Items.IndexOf(ddlTipoEquipamento.Items.FindByText(Info.Tipo));
            txtNomEquipamento.Text = Info.NomEquipamento;
            txtComplemento.Text = Info.NomComplemento;
            txtTelefone.Text = Info.NumTelefone;
            txtFuncionamento.Text = Info.DscFuncionamento;
            txtEmail.Text = Info.DscEmail;
            txtObservacao.Text = Info.DscObs;
            txtDescricao.Text = Info.DscEquip;
            txtSite1.Text = Info.DscSite1;
            txtSite2.Text = Info.DscSite2;
            ddlBairro.SelectedIndex = ddlBairro.Items.IndexOf(ddlBairro.Items.FindByValue(Info.CodBairro));
            txtSetor.Text = Info.CodSetor;
            txtQuadra.Text = Info.CodQuadra;
            txtLote.Text = Info.CodLote;
            txtCodLog.Text = Info.CodLogradouro;
            txtNomLog.Text = Info.NomLogradouro;
            txtNumLog.Text = Info.NumLogradouro;
            txtLatitude.Text = (Info.Latitude == "") ? "-23," : Info.Latitude;
            txtLongitude.Text = (Info.Longitude == "") ? "-46," : Info.Longitude;
            ddlAtiva.SelectedIndex = ddlAtiva.Items.IndexOf(ddlAtiva.Items.FindByValue(Info.IndAtiva));

            switch (txtTipo.Text)
            {
                case "editar":
                    btnAcao.Text = "Ver Mapa";
                    btnAcaoMapa.Text = "Atualizar";
                    lblTitulo.Text = "Atualizar";
                    divAtiva.Visible = true;
                    btnAlertRadio.Visible = true;
                    btnMapa.Visible = true;
                    btnAcaoMapa.Visible = true;
                    break;

                case "excluir":
                    ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                       "swalPadrao('Atenção!', 'Verifique os Dados Antes de Prosseguir', 'warning')", true);
                    btnAcao.Text = "Ver Mapa";
                    divAtiva.Visible = false;
                    btnAcaoMapa.Visible = false;
                    btnMapa.Visible = false;
                    btnAcaoMapa.Text = "Desativar";
                    lblTitulo.Text = "Desativar";
                    btnAlertRadio.Visible = true;
                    txtNomEquipamento.Enabled = false;
                    txtComplemento.Enabled = false;
                    ddlTipoEquipamento.Enabled = false;
                    txtTelefone.Enabled = false;
                    txtFuncionamento.Enabled = false;
                    txtEmail.Enabled = false;
                    txtObservacao.Enabled = false;
                    txtDescricao.Enabled = false;
                    txtSite1.Enabled = false;
                    txtSite2.Enabled = false;
                    ddlBairro.Enabled = false;
                    txtNomLog.Enabled = false;
                    txtNumLog.Enabled = false;
                    txtLatitude.Enabled = false;
                    txtLongitude.Enabled = false;
                    ddlAtiva.Enabled = false;
                    break;
            }
            ScriptManager.RegisterStartupScript(this, GetType(), "esconderLoading", "esconderLoading();", true);
        }
        protected void rptTabelaDados1_ItemDataBound(object sender, RepeaterItemEventArgs e)
        {
            if (e.Item.ItemType == ListItemType.Item || e.Item.ItemType == ListItemType.AlternatingItem)
            {
                string status = DataBinder.Eval(e.Item.DataItem, "IND_ATIVA").ToString();

                Image imgStatus = (Image)e.Item.FindControl("imgStatus");

                // Define a imagem e a dica de texto com base no valor de "status"
                if (status == "S")
                {
                    imgStatus.ImageUrl = "~/Includes/Icones/ico_Aprovado.png";
                    imgStatus.ToolTip = "Ativo";
                }
                else
                {
                    imgStatus.ImageUrl = "~/Includes/Icones/ico_Reprovado.png";
                    imgStatus.ToolTip = "Inativo";
                }
            }
        }
    }
}