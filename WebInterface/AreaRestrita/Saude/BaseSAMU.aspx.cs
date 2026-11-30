using PortalSiga.Model.AreaRestrita.Saude;
using PortalSiga.OracleDAL.AreaRestrita;
using PortalSiga.OracleDAL.AreaRestrita.Consultas;
using PortalSiga.OracleDAL.AreaRestrita.Saude;
using PortalSiga.WebControls;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace WebInterface.AreaRestrita.Saude
{
    public partial class BaseSAMU : PageBase
    {
        protected string latitude;
        protected string longitude;
        protected string ClassFiscal;
        protected void Page_Load(object sender, EventArgs e)
        {
            // Define qual permissão é necessária para acessar essa página
            PermissaoNecessaria = "Saude";
            //Botão Voltar
            BotaoVoltar.Click += BotaoVoltar_Click;

            if (!IsPostBack)
            {
                CarregarGrid();
                CarregarCombos();
                divListar.Visible = true;
                divEditar.Visible = false;
                divMapa.Visible = false;
                divBotoesMapa.Visible = false;
                lblTitulo.Text = "Gerenciar Equipamentos";
                ScriptManager.RegisterStartupScript(this, GetType(), "esconderLoading", "esconderLoading();", true);
            }
        }
        protected void BotaoVoltar_Click(object sender, EventArgs e)
        {
            LimparCampos();
            if (divListar.Visible)
            {
                Response.Redirect("~/AreaRestrita/MenuSaude.aspx");
            }
            else if (divEditar.Visible)
            {
                if (divMapa.Visible)
                {
                    if (txtTipo.Text == "Deletar")
                    {
                        divListar.Visible = true;
                        divEditar.Visible = false;
                        divMapa.Visible = false;
                        divBotoesMapa.Visible = false;

                        txtNomEquipamento.Enabled = false;
                        txtNomDiretorClin.Enabled = false;
                        txtNumTelefone.Enabled = false;
                        txtTpoAmbulancia1.Enabled = false;
                        txtTpoAmbulancia2.Enabled = false;
                        ddlFluxoClientela.Enabled = false;
                        ddlHorarioFunc.Enabled = false;
                        ddlGestao.Enabled = false;
                        txtNomLog.Enabled = false;
                        txtNumLog.Enabled = false;
                        ddlBairro.Enabled = false;
                        txtDscLatitude.Enabled = false;
                        txtDscLongitude.Enabled = false;
                        ddlAtivo.Enabled = false;
                        
                        btnAlertRadio.Visible = true;
                        ScriptManager.RegisterStartupScript(this, GetType(), "esconderLoading", "esconderLoading();", true);
                    }
                    else
                    {
                        divEditar.Visible = true;
                        divMapa.Visible = false;
                        divBotoesMapa.Visible = false;

                        txtNomEquipamento.Enabled = false;
                        txtNomDiretorClin.Enabled = false;
                        txtNumTelefone.Enabled = false;
                        txtTpoAmbulancia1.Enabled = false;
                        txtTpoAmbulancia2.Enabled = false;
                        ddlFluxoClientela.Enabled = false;
                        ddlHorarioFunc.Enabled = false;
                        ddlGestao.Enabled = false;
                        txtNomLog.Enabled = false;
                        txtNumLog.Enabled = false;
                        ddlBairro.Enabled = false;
                        txtDscLatitude.Enabled = false;
                        txtDscLongitude.Enabled = false;
                        ddlAtivo.Enabled = false;
                        
                        btnAlertRadio.Visible = true;
                        ScriptManager.RegisterStartupScript(this, GetType(), "esconderLoading", "esconderLoading();", true);
                    };
                }
                else
                {
                    divListar.Visible = true;
                    divEditar.Visible = false;
                    LimparCampos();
                    ScriptManager.RegisterStartupScript(this, GetType(), "esconderLoading", "esconderLoading();", true);
                }
                lblTitulo.Text = "Gerenciar Equipamentos";
            }
        }
        private void CarregarGrid()
        {
            DataTable dt = new BaseSamuDAL().Listar();

            if (dt.Rows.Count > 0)
            {
                rptTabelaDados1.DataSource = dt;
                rptTabelaDados1.DataBind();
            }
            else
            {
                ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                "Swal.fire('Atenção!', 'Nenhum registro encontrado.', 'warning')", true);
            }
        }
        private void CarregarCombos()
        {
            DataTable dt1 = new BaseSamuDAL().ListarGestao();
            ddlGestao.DataSource = dt1;
            ddlGestao.DataBind();
            ddlGestao.Items.Insert(0, new ListItem("Selecione", ""));

            DataTable dt2 = new BaseSamuDAL().ListarHoraroFunc();
            ddlHorarioFunc.DataSource = dt2;
            ddlHorarioFunc.DataBind();
            ddlHorarioFunc.Items.Insert(0, new ListItem("Selecione", ""));

            DataTable dt3 = new BaseSamuDAL().ListarFluxoClient();
            ddlFluxoClientela.DataSource = dt3;
            ddlFluxoClientela.DataBind();
            ddlFluxoClientela.Items.Insert(0, new ListItem("Selecione", ""));
        }
        protected void btnTabelaDados1_Click(object sender, EventArgs e)
        {
            LimparCampos();
            divListar.Visible = false;
            divEditar.Visible = true;
            divMapa.Visible = false;
            divBotoesMapa.Visible = false;
            divAtivo.Visible = true;
            btnAlertRadio.Visible = true;
            txtID.Text = hfIdRegistro1.Value;
            BaseSAMUInfo Info = new BaseSamuDAL().Selecionar(txtID.Text);

            txtCodLog.Text = Info.CodLog;
            if (!string.IsNullOrWhiteSpace(txtCodLog.Text))
            {
                CarregarBairros(txtCodLog.Text);
            }

            txtNomEquipamento.Text = Info.NomEquipamento;
            txtNomDiretorClin.Text = Info.NomDiretorClinico;
            txtNumTelefone.Text = Info.NumTelefone;
            txtTpoAmbulancia1.Text = Info.TpoAmbulancia1;
            txtTpoAmbulancia2.Text = Info.TpoAmbulancia2;
            ddlFluxoClientela.SelectedValue = Info.IdFluxoClientela;
            ddlHorarioFunc.SelectedValue = Info.IdHorarioFuncionamento;
            ddlGestao.SelectedValue = Info.IdGestao;
            txtNomLog.Text = Info.NomLog;
            txtNumLog.Text = Info.NumLog;
            ddlBairro.SelectedValue = Info.CodBairro;
            txtSetor.Text = Info.CodSetor;
            txtQuadra.Text = Info.CodQuadra;
            txtLote.Text = Info.CodLote;
            txtDscLatitude.Text = Info.DscLatitute;
            txtDscLongitude.Text = Info.DscLongitude;
            ddlAtivo.SelectedValue = Info.IndAtivo;

            switch (hfAcao1.Value)
            {
                case "editar":
                    lblTitulo.Text = "Atualizar Bases SAMU";
                    txtTipo.Text = "Atualizar";
                    btnAcaoMapa.Text = "Atualizar";
                    btnMapa.Visible = true;
                    btnAcaoMapa.Visible = true;
                    break;
                case "excluir":
                    ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                       "Swal.fire('Atenção!', 'Verifique os Dados Antes de Prosseguir', 'warning');", true);
                    txtTipo.Text = "Deletar";
                    btnAcaoMapa.Visible = false;
                    btnMapa.Visible = false;
                    btnAcaoMapa.Text = "Desativar";
                    lblTitulo.Text = "Desativar Equipamento";

                    txtNomEquipamento.Enabled = false;
                    txtNomDiretorClin.Enabled = false;
                    txtNumTelefone.Enabled = false;
                    txtTpoAmbulancia1.Enabled = false;
                    txtTpoAmbulancia2.Enabled = false;
                    ddlFluxoClientela.Enabled = false;
                    ddlHorarioFunc.Enabled = false;
                    ddlGestao.Enabled = false;
                    txtNomLog.Enabled = false;
                    txtNumLog.Enabled = false;
                    ddlBairro.Enabled = false;
                    txtDscLatitude.Enabled = false;
                    txtDscLongitude.Enabled = false;
                    ddlAtivo.Enabled = false;
                    break;
            }
        }
        protected void rptTabelaDados1_ItemDataBound(object sender, RepeaterItemEventArgs e)
        {
            if (e.Item.ItemType == ListItemType.Item || e.Item.ItemType == ListItemType.AlternatingItem)
            {
                string status = DataBinder.Eval(e.Item.DataItem, "IND_ATIVO").ToString();
                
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
        protected void btnAdicionar_Click(object sender, EventArgs e)
        {
            txtTipo.Text = "Adicionar";
            divListar.Visible = false;
            divEditar.Visible = true;
            btnAlertRadio.Visible = true;
            divAtivo.Visible = false;
            btnAcaoMapa.Text = "Adicionar";
            lblTitulo.Text = "Adicionar Equipamento";
            LimparCampos();
        }
        protected void btnOkMapa_Click(object sender, EventArgs e)
        {
            latitude = txtDscLatitude.Text;
            longitude = txtDscLongitude.Text;

            ScriptManager.RegisterStartupScript(this, GetType(), @"mostrarMapa", "document.getElementById('" + btnAcao.ClientID + @"').click();", true);
        }
        protected void btnAcao_Click(object sender, EventArgs e)
        {
            BaseSAMUInfo Info = new BaseSAMUInfo();
            Formatacao formatacao = new Formatacao();
            if (Valida())
            {
                Info.ID = txtID.Text;
                Info.CodLog = txtCodLog.Text;
                Info.NomEquipamento = txtNomEquipamento.Text;
                Info.NomDiretorClinico = txtNomDiretorClin.Text;
                Info.NumTelefone = txtNumTelefone.Text.Replace("(", "").Replace(")", "").Replace("-", "");
                Info.TpoAmbulancia1 = txtTpoAmbulancia1.Text;
                Info.TpoAmbulancia2 = txtTpoAmbulancia2.Text;
                Info.IdFluxoClientela = ddlFluxoClientela.SelectedValue;
                Info.IdHorarioFuncionamento = ddlHorarioFunc.SelectedValue;
                Info.IdGestao = ddlGestao.SelectedValue;
                Info.NomLog = txtNomLog.Text;
                Info.NumLog = txtNumLog.Text;
                Info.CodBairro = ddlBairro.SelectedValue;
                Info.CodSetor = txtSetor.Text;
                Info.CodQuadra = txtQuadra.Text;
                Info.CodLote = txtLote.Text;
                Info.DscLatitute = formatacao.FormataCoordenadas(txtDscLatitude.Text);
                Info.DscLongitude = formatacao.FormataCoordenadas(txtDscLongitude.Text);
                Info.IndAtivo = ddlAtivo.SelectedValue;
                Info.TpoGeometria = hdfSelecao.Value;

                switch (txtTipo.Text)
                {
                    case "Adicionar":
                        new BaseSamuDAL().Incluir(Info);
                        ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                        "Swal.fire('Sucesso!', 'Inclusão efetuada com sucesso', 'success');", true);
                        break;
                    case "Atualizar":
                        new BaseSamuDAL().Alterar(Info);
                        ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                        "Swal.fire('Sucesso!', 'Alteração efetuada com sucesso', 'success');", true);
                        break;
                }

                lblTitulo.Text = "Gerenciar Equipamentos";
                CarregarGrid();
                CarregarCombos();
                ScriptManager.RegisterStartupScript(this, GetType(), "esconderLoading", "esconderLoading();", true);
                LimparCampos();
                divListar.Visible = true;
                divEditar.Visible = false;
                divMapa.Visible = false;
                divBotoesMapa.Visible = false;
                btnAlertRadio.Visible = true;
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
            txtDscLatitude.Text = "-23,";
            txtDscLongitude.Text = "-46,";
            ddlBairro.Items.Clear();
            txtSetor.Text = string.Empty;
            txtQuadra.Text = string.Empty;
            txtLote.Text = string.Empty;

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
            if (txtNumLog.Text != "")
            {
                SQL();
            }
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

                txtNomEquipamento.Enabled = true;
                txtNomDiretorClin.Enabled = true;
                txtNumTelefone.Enabled = true;
                txtTpoAmbulancia1.Enabled = true;
                txtTpoAmbulancia2.Enabled = true;
                ddlFluxoClientela.Enabled = true;
                ddlHorarioFunc.Enabled = true;
                ddlGestao.Enabled = true;
                txtNomLog.Enabled = true;
                txtNumLog.Enabled = true;
                ddlBairro.Enabled = true;
                txtDscLatitude.Enabled = true;
                txtDscLongitude.Enabled = true;
                ddlAtivo.Enabled = true;

                btnAcaoMapa.Visible = true;
                btnAlertRadio.Visible = true;
                hdfSelecao.Value = "";
                ScriptManager.RegisterStartupScript(this, GetType(), "esconderLoading", "esconderLoading();", true);
            }
            else if (divEditar.Visible)
            {
                if (txtTipo.Text == "Deletar")
                {
                    divEditar.Visible = true;
                    divMapa.Visible = true;
                    divBotoesMapa.Visible = true;
                    btnAcaoMapa.Visible = false;

                    txtNomEquipamento.Enabled = false;
                    txtNomDiretorClin.Enabled = false;
                    txtNumTelefone.Enabled = false;
                    txtTpoAmbulancia1.Enabled = false;
                    txtTpoAmbulancia2.Enabled = false;
                    ddlFluxoClientela.Enabled = false;
                    ddlHorarioFunc.Enabled = false;
                    ddlGestao.Enabled = false;
                    txtNomLog.Enabled = false;
                    txtNumLog.Enabled = false;
                    ddlBairro.Enabled = false;
                    txtDscLatitude.Enabled = false;
                    txtDscLongitude.Enabled = false;
                    ddlAtivo.Enabled = false;
                    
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

                    txtNomEquipamento.Enabled = false;
                    txtNomDiretorClin.Enabled = false;
                    txtNumTelefone.Enabled = false;
                    txtTpoAmbulancia1.Enabled = false;
                    txtTpoAmbulancia2.Enabled = false;
                    ddlFluxoClientela.Enabled = false;
                    ddlHorarioFunc.Enabled = false;
                    ddlGestao.Enabled = false;
                    txtNomLog.Enabled = false;
                    txtNumLog.Enabled = false;
                    ddlBairro.Enabled = false;
                    txtDscLatitude.Enabled = false;
                    txtDscLongitude.Enabled = false;
                    ddlAtivo.Enabled = false;

                    ScriptManager.RegisterStartupScript(this, GetType(), "esconderLoading", "esconderLoading();", true);
                    btnAlertRadio.Visible = false;
                    btnConfirmar.Visible = false;
                    LatLong();
                }
            }
        }
        protected void btnDesativar_Click(object sender, EventArgs e)
        {
            string hdhConfirmacao = txtConfirmacao.Value;
            if (hdhConfirmacao == "Sim")
            {
                Desativar();
            }
            else if (hdhConfirmacao == "Nao")
            {

                NaoDesativou();
            }
        }
        private void LimparCampos()
        {
            txtID.Text = string.Empty;
            txtNomEquipamento.Text = string.Empty;
            txtNomDiretorClin.Text = string.Empty;
            txtNumTelefone.Text = string.Empty;
            txtTpoAmbulancia1.Text = string.Empty;
            txtTpoAmbulancia2.Text = string.Empty;
            ddlFluxoClientela.SelectedIndex = -1;
            ddlHorarioFunc.SelectedIndex = -1;
            ddlGestao.SelectedIndex = -1;
            ddlBairro.SelectedIndex = -1;
            ddlBairro.Items.Clear();
            txtNomLog.Text = string.Empty;
            txtNumLog.Text = string.Empty;
            txtSetor.Text = string.Empty;
            txtQuadra.Text = string.Empty;
            txtLote.Text = string.Empty;
            txtDscLatitude.Text = "-23,";
            txtDscLongitude.Text = "-46,";
            ddlAtivo.SelectedIndex = -1;

            txtNomEquipamento.Enabled = true;
            txtNomDiretorClin.Enabled = true;
            txtNumTelefone.Enabled = true;
            txtTpoAmbulancia1.Enabled = true;
            txtTpoAmbulancia2.Enabled = true;
            ddlFluxoClientela.Enabled = true;
            ddlHorarioFunc.Enabled = true;
            ddlGestao.Enabled = true;
            txtNomLog.Enabled = true;
            txtNumLog.Enabled = true;
            ddlBairro.Enabled = true;
            txtDscLatitude.Enabled = true;
            txtDscLongitude.Enabled = true;
            ddlAtivo.Enabled = true;

        }
        private bool Valida()
        {
            Validacao validador = new Validacao();

            if (txtTipo.Text == "Atualizar")
            {
                if (!validador.ValidaTXT(this, txtID, "O ID deve ser informado.")) return false;
            }

            if (!validador.ValidaTXT(this, txtNomEquipamento, "O nome do equipamento deve ser informado.")) return false;
            if (!validador.ValidaTXT(this, txtNomDiretorClin, "O nome do diretor clínico deve ser informado.")) return false;
            if (!validador.ValidaTXT(this, txtNumTelefone, "O número de telefone deve ser informado.")) return false;
            if (!validador.ValidaTXT(this, txtTpoAmbulancia1, "O tipo de ambulância 1 deve ser informado.")) return false;
            if (!validador.ValidaDDL(this, ddlFluxoClientela, "O fluxo de clientela deve ser informado.")) return false;
            if (!validador.ValidaDDL(this, ddlHorarioFunc, "O horário de funcionamento deve ser informado.")) return false;
            if (!validador.ValidaDDL(this, ddlGestao, "A campo gestão deve ser informado.")) return false;

            if (txtTipo.Text != "Adicionar")
            {
                if (!validador.ValidaDDL(this, ddlAtivo, "Deve ser informado se o registro está ou não ativo.")) return false;
            }
            
            if (hdfSelecao.Value == "LogNum")
            {
                if (!validador.ValidaTXT(this, txtNomLog, "O nome do logradouro deve ser informado.")) return false;
                if (!validador.ValidaTXT(this, txtNumLog, "O número do logradouro deve ser informado.")) return false;
                if (!validador.ValidaDDL(this, ddlBairro, "O bairro deve ser selecionado.")) return false;
                if (!validador.ValidaTXT(this, txtCodLog, "O nome do logradouro deve ser selecionado pela lista.")) return false;
            }
            if (!validador.ValidaTXT(this, txtSetor, "O setor deve ser informado.")) return false;
            if (!validador.ValidaTXT(this, txtQuadra, "A quadra deve ser informada.")) return false;
            if (!validador.ValidaTXT(this, txtLote, "O lote deve ser informado.")) return false;
            
            if (hdfSelecao.Value == "LatLong")
            {
                if (!validador.ValidaTXT(this, txtDscLatitude, "A latitude deve ser informada.")) return false;
                if (!validador.ValidaTXT(this, txtDscLongitude, "A longitude deve ser informada.")) return false;
            }


            string[] logradouroItems1 = GetCompletionLogradouro(txtNomLog.Text, 10, "contextKey");
            if (!logradouroItems1.Any(item => item.Contains(txtNomLog.Text.ToUpper())))
            {
                ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                "Swal.fire('Atenção!', 'Nome de Logradouro não existe', 'warning');", true);
                divMapa.Visible = false;
                divBotoesMapa.Visible = false;
                return false;
            }

            return true;
        }
        private void Desativar()
        {
            ClientScript.RegisterClientScriptBlock(GetType(), "alert",
            "Swal.fire('Sucesso!', 'Desativação Efetuada com sucesso', 'success');", true);
            new BaseSamuDAL().Desativar(txtID.Text);
            btnAcaoMapa.Text = "Desativar";
            lblTitulo.Text = "Gerenciar Equipamentos";
            divListar.Visible = true;
            divEditar.Visible = false;
            divMapa.Visible = false;
            divBotoesMapa.Visible = false;
            CarregarGrid();
            CarregarCombos();

            LimparCampos();
            ScriptManager.RegisterStartupScript(this, GetType(), "esconderLoading", "esconderLoading();", true);
        }
        private void NaoDesativou()
        {
            ClientScript.RegisterClientScriptBlock(GetType(), "alert",
            "Swal.fire('Cancelado', 'Seu item está seguro :)', 'info');", true);
            lblTitulo.Text = "Gerenciar Equipamentos";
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
                    "Swal.fire('Atenção!', 'Nenhum registro encontrado.', 'warning');", true);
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

                        txtDscLatitude.Text = latitude;
                        txtDscLongitude.Text = longitude;
                    }
                    else
                    {
                        ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                        "Swal.fire('Atenção!', 'Nenhum registro encontrado.', 'warning');", true);
                    }
                }

                else
                {
                    ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                    "Swal.fire('Atenção!', 'O endereço não foi encontrado.', 'warning');", true);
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
                    divBotoesMapa.Visible = false;

                    txtNomEquipamento.Enabled = true;
                    txtNomDiretorClin.Enabled = true;
                    txtNumTelefone.Enabled = true;
                    txtTpoAmbulancia1.Enabled = true;
                    txtTpoAmbulancia2.Enabled = true;
                    ddlFluxoClientela.Enabled = true;
                    ddlHorarioFunc.Enabled = true;
                    ddlGestao.Enabled = true;
                    txtNomLog.Enabled = true;
                    txtNumLog.Enabled = true;
                    ddlBairro.Enabled = true;
                    txtDscLatitude.Enabled = true;
                    txtDscLongitude.Enabled = true;
                    ddlAtivo.Enabled = true;


                    btnAcaoMapa.Visible = true;
                    btnAlertRadio.Visible = true;
                    hdfSelecao.Value = "";

                    if (txtDscLatitude.Text == "")
                    {
                        ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                        "Swal.fire('Atenção!', 'Latitude deve ser informada.', 'warning');", true);
                    }

                    if (txtDscLongitude.Text == "")
                    {
                        ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                        "Swal.fire('Atenção!', 'Longitude deve ser informada.', 'warning');", true);
                    }

                }
            }

            descerpag(2000);

        }
        protected void btnCliqueMapa_Click(object sender, EventArgs e)
        {
            if (Valida())
            {
                ScriptManager.RegisterStartupScript(this, GetType(), @"AbrirModal", "openModal();", true);
            }
        }
        protected void ddlAtivo_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (ddlAtivo.SelectedItem.Value == "S")
            {
                ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                "Swal.fire('Atenção!', 'Ao ativar este registro, ele voltará a aparecer no mapa.', 'warning');", true);
            }
            descerpag(500);
        }
    }
}