using PortalSiga.Model.AreaRestrita.AssistenciaSocial;
using PortalSiga.OracleDAL.AreaRestrita;
using PortalSiga.OracleDAL.AreaRestrita.AssistenciaSocial;
using PortalSiga.OracleDAL.AreaRestrita.Consultas;
using PortalSiga.WebControls;
using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace WebInterface.AreaRestrita.AssistenciaSocial
{
    public partial class Equipamentos : PageBase
    {
        protected string latitude;
        protected string longitude;
        protected string ClassFiscal;
        protected void Page_Load(object sender, EventArgs e)
        {
            PermissaoNecessaria = "AssistenciaSocial";
            BotaoVoltar.Click += BotaoVoltar_Click;
            btnTabelaDados1.Attributes["data-clientid"] = btnTabelaDados1.ClientID;
            btnTabelaDados2.Attributes["data-clientid"] = btnTabelaDados2.ClientID;

            if (!IsPostBack)
            {
                CarregarGrid();
                CarregarCombos();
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
                Response.Redirect("~/AreaRestrita/MenuAssistenciaSocial.aspx");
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
                        ddlBairroAbrange.Enabled = false;
                        ddlBairro.Enabled = false;
                        txtNomEquipamento.Enabled = false;
                        txtTelefone.Enabled = false;
                        txtEmail.Enabled = false;
                        txtFuncionamento.Enabled = false;
                        btnIncluirBairro.Enabled = false;
                        txtBairrosAbrange.Enabled = false;
                        btnIncluirTipo.Enabled = false;
                        btnCarregar.Enabled = false;
                        Msg1.Enabled = false;
                        Msg2.Enabled = false;
                        btnTabelaDados2.Enabled = false;
                        FileUploadImg.Enabled = false;
                        ddlTipo.Enabled = false;
                        txtNomLog.Enabled = false;
                        txtNumLog.Enabled = false;
                        txtLatitude.Enabled = false;
                        txtLongitude.Enabled = false;
                        ddlDispPortal.Enabled = false;
                    }
                    else
                    {
                        ddlBairroAbrange.Enabled = true;
                        ddlBairro.Enabled = true;
                        txtNomEquipamento.Enabled = true;
                        txtTelefone.Enabled = true;
                        txtEmail.Enabled = true;
                        btnIncluirBairro.Enabled = true;
                        txtBairrosAbrange.Enabled = true;
                        btnIncluirTipo.Enabled = true;
                        btnCarregar.Enabled = true;
                        Msg1.Enabled = true;
                        Msg2.Enabled = true;
                        btnTabelaDados2.Enabled = true;
                        FileUploadImg.Enabled = true;
                        btnAlertRadio.Visible = true;
                        txtFuncionamento.Enabled = true;
                        ddlTipo.Enabled = true;
                        txtNomLog.Enabled = true;
                        txtNumLog.Enabled = true;
                        txtLatitude.Enabled = true;
                        txtLongitude.Enabled = true;
                        ddlDispPortal.Enabled = true;
                    }
                }
                else
                {
                    CarregarGrid();
                    lblTitulo.Text = "Gerenciar Equipamentos";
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
            CarregarTipo();
            txtLatitude.Text = "-23,";
            txtLongitude.Text = "-46,";
            LimparCampos();
        }

        [System.Web.Services.WebMethodAttribute(), System.Web.Script.Services.ScriptMethodAttribute()]
        public static string[] GetCompletionLogradouro(string prefixText, int count, string contextKey)
        {
            List<string> txtItems = new List<string>();
            if (prefixText.Length >= 3)
            {
                DataTable dt = new ConsultaLogradourosDAL().AutoCompleteLogradouros(prefixText.ToUpper());
                foreach (DataRow row in dt.Rows)
                {
                    txtItems.Add(row["NOM_LOG"].ToString().ToUpper() + " - " + row["COD_LOG"].ToString().ToUpper());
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
                ViewState["NomLogSel"] = conteudoAntes;
            }
            else if (!string.Equals(txtNomLog.Text.Trim(), Convert.ToString(ViewState["NomLogSel"]).Trim(), StringComparison.OrdinalIgnoreCase))
            {
                txtCodLog.Text = string.Empty;
                ddlBairro.Items.Clear();
                LimparClassificacaoFiscal();
            }
            if (txtCodLog.Text != "") CarregarBairros(txtCodLog.Text);
            if (txtNumLog.Text != "") SQL();
            descerpag(1200);
            ScriptManager.RegisterStartupScript(this, GetType(), "esconderLoading", "esconderLoading();", true);
        }

        protected void txtNumLog_TextChanged(object sender, EventArgs e)
        {
            if (txtCodLog.Text != "") SQL();
            descerpag(1200);
            ScriptManager.RegisterStartupScript(this, GetType(), "esconderLoading", "esconderLoading();", true);
        }

        private void LimparClassificacaoFiscal()
        {
            txtSetor.Text = string.Empty;
            txtQuadra.Text = string.Empty;
            txtLote.Text = string.Empty;
        }

        protected void btnAcao_Click(object sender, EventArgs e)
        {
            if (!Valida()) return;
            Formatacao formatacao = new Formatacao();
            string cepDigital = CepDigital.CodificarCurto(txtLatitude.Text, txtLongitude.Text);

            EquipamentosInfo Info = new EquipamentosInfo();
            Info.Id = txtID.Text;
            Info.NomEquipamento = txtNomEquipamento.Text;
            Info.NumTelefone = txtTelefone.Text;
            Info.DscEmail = txtEmail.Text;
            Info.DscFuncionamento = txtFuncionamento.Text;
            Info.DscBairrosAbrange = txtBairrosAbrange.Text;
            Info.DscLinkImagem = hdnUrlImg.Value;
            Info.CodSetor = txtSetor.Text;
            Info.CodQuadra = txtQuadra.Text;
            Info.CodLote = txtLote.Text;
            Info.IndAtivo = ddlDispPortal.SelectedValue;
            Info.CodBairro = ddlBairro.SelectedValue;
            Info.CodLogradouro = txtCodLog.Text;
            Info.NomLogradouro = txtNomLog.Text;
            Info.NumLogradouro = txtNumLog.Text;
            Info.Latitude = formatacao.FormataCoordenadas(txtLatitude.Text);
            Info.Longitude = formatacao.FormataCoordenadas(txtLongitude.Text);
            // [SIGA-CORRECAO-20261019] salvar direto (sem Ver Mapa) deixa o hdfSelecao vazio: define o tipo pelo que esta preenchido,
            // para nao enviar tipo vazio ao package (ORA-06592 se o CASE do package nao tiver ELSE).
            Info.TipoGeometria = TipoGeometriaParaGravar(Info);

            switch (txtTipo.Text)
            {
                case "adicionar":
                    btnAcaoMapa.Text = "Adicionar";
                    EquipamentosDAL EquipamentoDAL = new EquipamentosDAL();
                    int seqId = EquipamentoDAL.Incluir(Info, cepDigital);
                    Info.Id = seqId.ToString();
                    txtID.Text = Info.Id;
                    DataTable dt = (DataTable)ViewState["TabelaDados2"];
                    if (dt != null)
                    {
                        foreach (DataRow row in dt.Rows)
                            new EquipamentosDAL().IncluirTipo(txtID.Text, row["ID"].ToString());
                    }
                    ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                    "swalPadrao('Sucesso!', 'Inclusão efetuada com sucesso', 'success')", true);
                    break;
                case "editar":
                    btnAcaoMapa.Text = "Atualizar";
                    new EquipamentosDAL().Alterar(Info, cepDigital);
                    ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                    "swalPadrao('Sucesso!', 'Alteração efetuada com sucesso', 'success')", true);
                    break;
            }
            LimparCampos();
            lblTitulo.Text = "Gerenciar Equipamentos";
            divListar.Visible = true;
            divEditar.Visible = false;
            divMapa.Visible = false;
            divBotoes.Visible = false;
            txtNomLog.Enabled = true;
            btnTabelaDados2.Enabled = true;
            btnAlertRadio.Visible = true;
            CarregarGrid();
            CarregarCombos();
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
                txtNomEquipamento.Enabled = true;
                txtTelefone.Enabled = true;
                txtEmail.Enabled = true;
                ddlBairroAbrange.Enabled = true;
                btnIncluirBairro.Enabled = true;
                txtBairrosAbrange.Enabled = true;
                btnIncluirTipo.Enabled = true;
                btnCarregar.Enabled = true;
                Msg1.Enabled = true;
                Msg2.Enabled = true;
                btnTabelaDados2.Enabled = true;
                ddlDispPortal.Enabled = true;
                txtFuncionamento.Enabled = true;
                FileUploadImg.Enabled = true;
                ddlTipo.Enabled = true;
                txtNomLog.Enabled = true;
                txtNumLog.Enabled = true;
                txtLatitude.Enabled = true;
                txtLongitude.Enabled = true;
                btnAcaoDireta.Visible = true;
                btnAcaoMapa.Visible = true;
                btnAlertRadio.Visible = true;
                hdfSelecao.Value = "";
                lblEnderecoAproximado.Visible = false;
            }
            else if (divEditar.Visible)
            {
                if (Valida() && hdfSelecao.Value != "undefined")
                {
                    divEditar.Visible = true;
                    divMapa.Visible = true;
                    divBotoes.Visible = true;
                    btnAcaoMapa.Visible = true;
                    btnAcaoDireta.Visible = false;
                    LatLong();
                    MostrarEnderecoAproximado();
                    MostrarAvisoEndereco();
                    txtLatitude.Text = latitude;
                    txtLongitude.Text = longitude;
                    ddlBairro.Enabled = false;
                    txtNomEquipamento.Enabled = false;
                    txtTelefone.Enabled = false;
                    txtEmail.Enabled = false;
                    ddlBairroAbrange.Enabled = false;
                    btnIncluirBairro.Enabled = false;
                    txtBairrosAbrange.Enabled = false;
                    btnCarregar.Enabled = false;
                    btnIncluirTipo.Enabled = false;
                    Msg1.Enabled = false;
                    Msg2.Enabled = false;
                    btnTabelaDados2.Enabled = false;
                    txtFuncionamento.Enabled = false;
                    FileUploadImg.Enabled = false;
                    ddlTipo.Enabled = false;
                    txtNomLog.Enabled = false;
                    txtNumLog.Enabled = false;
                    txtLatitude.Enabled = false;
                    txtLongitude.Enabled = false;
                    ddlDispPortal.Enabled = false;
                    btnAlertRadio.Visible = false;
                    btnConfirmar.Visible = false;
                }
            }
            descerpag(1200);
            ScriptManager.RegisterStartupScript(this, GetType(), "esconderLoading", "esconderLoading();", true);
        }

        protected void btnDesativar_Click(object sender, EventArgs e)
        {
            string hdhConfirmacao = txtConfirmacao.Value;
            if (hdhConfirmacao == "Sim") Desativar();
            else NaoDesativou();
        }

        protected void btnReativar_Click(object sender, EventArgs e)
        {
            string hdhConfirmacao = txtConfirmacao.Value;
            if (hdhConfirmacao == "Sim") Reativar();
            else NaoDesativou();
        }

        private void Desativar()
        {
            ClientScript.RegisterClientScriptBlock(GetType(), "alert",
            "swalPadrao('Sucesso!', 'Desativação Efetuada com sucesso', 'success')", true);
            new EquipamentosDAL().Desabilitar(txtID.Text);
            lblTitulo.Text = "Gerenciar Equipamentos";
            divListar.Visible = true;
            divEditar.Visible = false;
            divMapa.Visible = false;
            divBotoes.Visible = false;
            CarregarGrid();
            CarregarCombos();
            ScriptManager.RegisterStartupScript(this, GetType(), "esconderLoading", "esconderLoading();", true);
        }

        private void Reativar()
        {
            ClientScript.RegisterClientScriptBlock(GetType(), "alert",
            "swalPadrao('Sucesso!', 'Equipamento ativado com sucesso', 'success')", true);
            
            EquipamentosInfo Info = new EquipamentosDAL().Selecionar(txtID.Text);
            if (Info == null)
            {
                ClientScript.RegisterClientScriptBlock(GetType(), "alert", "swalPadrao(\'Atenção!\', \'Registro não encontrado. Ele pode ter sido excluído por outro usuário.\', \'warning\')", true);
                CarregarGrid();
                divListar.Visible = true;
                divEditar.Visible = false;
                divMapa.Visible = false;
                divBotoes.Visible = false;
                ScriptManager.RegisterStartupScript(this, GetType(), "esconderLoading", "esconderLoading();", true);
                return;
            }
if (Info != null)
            {
                Info.IndAtivo = "1";
                string cepSalvo = (string.IsNullOrEmpty(Info.Id) ? string.Empty : new EquipamentosDAL().ObterCepDigital(Info.Id));
                new EquipamentosDAL().Alterar(Info, cepSalvo);
            }

            lblTitulo.Text = "Gerenciar Equipamentos";
            divListar.Visible = true;
            divEditar.Visible = false;
            divMapa.Visible = false;
            divBotoes.Visible = false;
            CarregarGrid();
            CarregarCombos();
            ScriptManager.RegisterStartupScript(this, GetType(), "esconderLoading", "esconderLoading();", true);
        }

        private void NaoDesativou()
        {
            ClientScript.RegisterClientScriptBlock(GetType(), "alert",
            "swalPadrao('Cancelado', 'Seu item está seguro :)', 'info');", true);
            lblTitulo.Text = "Gerenciar Equipamentos";
            divListar.Visible = true;
            divEditar.Visible = false;
            divMapa.Visible = false;
            divBotoes.Visible = false;
            CarregarGrid();
            CarregarCombos();
            ScriptManager.RegisterStartupScript(this, GetType(), "esconderLoading", "esconderLoading();", true);
        }

        private void LimparCampos()
        {
            txtID.Text = string.Empty;
            txtNomEquipamento.Text = string.Empty;
            ddlTipo.SelectedIndex = -1;
            txtFuncionamento.Text = string.Empty;
            ddlDispPortal.SelectedIndex = -1;
            ddlBairroAbrange.SelectedIndex = -1;
            txtBairrosAbrange.Text = string.Empty;
            txtEmail.Text = string.Empty;
            txtTelefone.Text = string.Empty;
            lblUrlImg.Text = "Nenhum arquivo carregado.";
            txtNomLog.Text = string.Empty;
            txtCodLog.Text = string.Empty;
            txtNumLog.Text = string.Empty;
            ddlBairro.SelectedIndex = -1;
            txtSetor.Text = string.Empty;
            txtQuadra.Text = string.Empty;
            txtLote.Text = string.Empty;
            txtLatitude.Text = "-23,";
            txtLongitude.Text = "-46,";
            lblEnderecoAproximado.Visible = false;

            txtNomEquipamento.Enabled = true;
            ddlTipo.Enabled = true;
            btnIncluirTipo.Visible = true;
            txtFuncionamento.Enabled = true;
            ddlDispPortal.Enabled = true;
            ddlBairroAbrange.Enabled = true;
            btnIncluirBairro.Visible = true;
            txtBairrosAbrange.Enabled = true;
            txtEmail.Enabled = true;
            ddlBairroAbrange.Enabled = true;
            btnIncluirBairro.Enabled = true;
            txtBairrosAbrange.Enabled = true;
            btnIncluirTipo.Enabled = true;
            btnCarregar.Enabled = true;
            Msg1.Enabled = true;
            Msg2.Enabled = true;
            btnTabelaDados2.Enabled = true;
            txtTelefone.Enabled = true;
            FileUploadImg.Enabled = true;
            btnCarregar.Visible = true;
            ddlBairro.Enabled = true;
            txtNomLog.Enabled = true;
            txtNumLog.Enabled = true;
            txtLatitude.Enabled = true;
            txtLongitude.Enabled = true;
            ddlBairro.Items.Clear();

            if (txtTipo.Text == "adicionar")
            {
                DataTable dt = (DataTable)ViewState["TabelaDados2"];
                if (dt != null) dt.Clear();
                ViewState["TabelaDados2"] = dt;
                BindGrid();
            }
            else
            {
                rptTabelaDados1.DataSource = null;
                rptTabelaDados1.DataBind();
            }
        }

        protected void btnCarregar_Click(object sender, EventArgs e)
        {
            string strNomeArq = string.Empty;
            try
            {
                if (FileUploadImg.PostedFile != null)
                {
                    strNomeArq = FileUploadImg.FileName;
                    string savePath = string.Empty;
                    string tipoConexao = SessaoUsuario.TipoConexao ?? string.Empty;
                    if (!tipoConexao.Contains("GEOORAT"))
                        savePath = "D://Sites//SIGA//producao//files-siga//assistencia_social//abrangencia//" + strNomeArq;
                    else
                        savePath = "S://teste_Fernanda3//files-siga//assistencia_social//abrangencia//" + strNomeArq;

                    if (!File.Exists(savePath))
                    {
                        FileUploadImg.SaveAs(savePath);
                        lblUrlImg.Text = "O arquivo " + strNomeArq + " ja está Carregado.";
                        hdnUrlImg.Value = strNomeArq;
                    }
                    else
                    {
                        ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                        "swalPadrao('Atenção!', 'Já existe um arquivo com este nome. Renomeie na sua máquina antes de carregar novamente.', 'warning')", true);
                        return;
                    }
                }
            }
            catch (UnauthorizedAccessException ex)
            {
                WebUtil.Alert("Erro:" + ex.Message, Page);
            }
            descerpag(1200);
        }

        protected void Msg1_Click(object sender, ImageClickEventArgs e)
        {
            string Mensagem = txtTipo.Text == "adicionar" ? "Ao incluir ou excluir um tipo de equipamento, é preciso salvar no final da página." : "Ao incluir ou excluir um tipo de equipamento, não é preciso salvar no final da página.";
            ClientScript.RegisterClientScriptBlock(GetType(), "alert", "swalPadrao('Informação!', '" + Mensagem + "', 'info')", true);
        }

        protected void Msg2_Click(object sender, ImageClickEventArgs e)
        {
            ClientScript.RegisterClientScriptBlock(GetType(), "alert", "swalPadrao('Informação!', 'Selecione um bairro na lista ao lado e clique em Incluir.', 'info')", true);
        }

        protected void btnIncluirTipo_Click(object sender, EventArgs e)
        {
            if (ddlTipo.SelectedItem.Value != "" && ValidaTipo())
            {
                if (txtTipo.Text == "adicionar")
                {
                    DataTable dt = ViewState["TabelaDados2"] as DataTable ?? new DataTable();
                    if (!dt.Columns.Contains("ID")) { dt.Columns.Add("ID", typeof(string)); dt.Columns.Add("DSC_TIPO", typeof(string)); }
                    DataRow NewRow = dt.NewRow();
                    NewRow["ID"] = ddlTipo.SelectedItem.Value;
                    NewRow["DSC_TIPO"] = ddlTipo.SelectedItem.Text;
                    dt.Rows.Add(NewRow);
                    ViewState["TabelaDados2"] = dt;
                    BindGrid();
                    ClientScript.RegisterClientScriptBlock(GetType(), "alert", "swalPadrao('Sucesso!', 'Incluído com sucesso', 'success')", true);
                }
                else
                {
                    try
                    {
                        new EquipamentosDAL().IncluirTipo(txtID.Text, ddlTipo.SelectedItem.Value);
                        CarregarTipo();
                        ddlTipo.SelectedIndex = ddlTipo.Items.IndexOf(ddlTipo.Items.FindByValue(""));
                        ClientScript.RegisterClientScriptBlock(GetType(), "alert", "swalPadrao('Sucesso!', 'Incluídos com sucesso', 'success')", true);
                    }
                    catch (Exception ex)
                    {
                        ClientScript.RegisterClientScriptBlock(GetType(), "alert", "swalPadrao('Erro!', 'Erro:" + ex.Message + "', 'error')", true);
                    }
                }
            }
        }

        private void BindGrid()
        {
            if (ViewState["TabelaDados2"] != null)
            {
                DataTable dt = (DataTable)ViewState["TabelaDados2"];
                rptTabelaDados2.DataSource = dt;
                rptTabelaDados2.DataBind();
            }
        }

        protected void btnOkMapa_Click(object sender, EventArgs e)
        {
            latitude = txtLatitude.Text;
            longitude = txtLongitude.Text;
            PreencherEnderecoPeloPonto();
            ScriptManager.RegisterStartupScript(this, GetType(), @"mostrarMapa", "document.getElementById('" + btnAcao.ClientID + @"').click();", true);
        }

        protected void btnIncluirBairro_Click(object sender, EventArgs e)
        {
            if (!string.IsNullOrEmpty(ddlBairroAbrange.SelectedValue))
            {
                string bairroSelecionado = ddlBairroAbrange.SelectedItem.Text;
                string[] bairrosAdicionados = txtBairrosAbrange.Text.Split(new[] { "; " }, StringSplitOptions.RemoveEmptyEntries);
                if (!bairrosAdicionados.Contains(bairroSelecionado))
                {
                    if (!string.IsNullOrEmpty(txtBairrosAbrange.Text)) txtBairrosAbrange.Text += "; ";
                    txtBairrosAbrange.Text += bairroSelecionado;
                }
                else
                {
                    ClientScript.RegisterClientScriptBlock(GetType(), "alert", "swalPadrao('Atenção!', 'Este bairro já foi adicionado.', 'warning')", true);
                }
            }
            ScriptManager.RegisterStartupScript(this, GetType(), "esconderLoading", "esconderLoading();", true);
            descerpag(200);
        }

        private void CarregarGrid()
        {
            DataTable dt = new EquipamentosDAL().Listar();
            if (dt != null && dt.Rows.Count > 0)
            {
                rptTabelaDados1.DataSource = dt;
                rptTabelaDados1.DataBind();
            }
            else
            {
                ClientScript.RegisterClientScriptBlock(GetType(), "alert", "swalPadrao('Atenção!', 'Nenhum registro encontrado.', 'warning')", true);
            }
        }

        private bool Valida()
        {
            Validacao validador = new Validacao();
            
            bool semEnd = SemEnderecoOficial();
            
            if (hdfSelecao.Value == "LogNum")
            {
                if (!validador.ValidaTXT(this, txtNomLog, "O nome do logradouro deve ser informado.")) return false;
                if (!validador.ValidaTXT(this, txtNumLog, "O número do logradouro deve ser informado.")) return false;
                if (!validador.ValidaTXT(this, txtCodLog, "O nome do logradouro deve ser informado.")) return false;
            }
            else if (hdfSelecao.Value == "LatLong")
            {
                if (!validador.ValidaTXT(this, txtLatitude, "A latitude deve ser informada.")) return false;
                if (!validador.ValidaTXT(this, txtLongitude, "A longitude deve ser informada.")) return false;
            }
            
            if (txtTipo.Text == "editar")
            {
                if (!validador.ValidaTXT(this, txtID, "A identificação do registro (ID) deve ser informada.")) return false;
            }
            
            bool isLatLong = (hdfSelecao.Value == "LatLong") || (txtTipo.Text == "editar" && txtLatitude.Text.Length > 5 && txtLatitude.Text != "-23,");
            
            if (!validador.ValidaTXT(this, txtNomEquipamento, "O nome do equipamento deve ser informado.")) return false;
            if (!semEnd && !isLatLong && !validador.ValidaDDL(this, ddlBairro, "O bairro deve ser informado.")) return false;
            if (!validador.ValidaTXT(this, txtFuncionamento, "O funcionamento deve ser informado.")) return false;
            if (!validador.ValidaTXT(this, txtEmail, "O e-mail deve ser informado.")) return false;
            if (!validador.ValidaTXT(this, txtTelefone, "O telefone deve ser informado.")) return false;
            // Telefone(s), separados por "/", com ramal opcional ("R123"): cada um precisa ter DDD + 8 dígitos (fixo)
            // ou DDD + 9 dígitos (celular, começando com 9). O ramal, quando há "R", precisa ter ao menos 1 dígito.
            foreach (string telefone in txtTelefone.Text.Split('/'))
            {
                string[] partes = telefone.Split(new[] { 'R', 'r' }, 2);
                string digitosTel = new string(partes[0].Where(char.IsDigit).ToArray());
                if (digitosTel.Length == 0 && partes.Length == 1) continue;
                bool telefoneOk = digitosTel.Length == 10 || (digitosTel.Length == 11 && digitosTel[2] == '9');
                if (telefoneOk && partes.Length > 1 && !partes[1].Any(char.IsDigit)) telefoneOk = false;
                if (!telefoneOk)
                {
                    ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                    "swalPadrao('Atenção!', 'Telefone inválido. Informe o DDD + 8 dígitos (fixo) ou 9 dígitos (celular); o ramal (R) precisa ter número.', 'warning')", true);
                    return false;
                }
            }
            if (!validador.ValidaDDL(this, ddlDispPortal, "Selecione se o ponto está ativo.")) return false;
            if (!semEnd && !isLatLong && !validador.ValidaTXT(this, txtNomLog, "O nome do logradouro deve ser informado.")) return false;
            if (!semEnd && !isLatLong && !validador.ValidaTXT(this, txtNumLog, "O número do logradouro deve ser informado.")) return false;
            if (!semEnd && !isLatLong && !validador.ValidaTXT(this, txtCodLog, "O nome do logradouro deve ser selecionado da lista.")) return false;
            
            return true;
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
                if (int.TryParse(txtCodLog.Text, out int codLog) && int.TryParse(txtNumLog.Text, out int numLog))
                {
                    DataTable dt = new WebServiceDAL().RetornaLatLongEndereco(codLog, numLog);
                    if (dt != null && dt.Rows.Count > 0)
                    {
                        latitude = dt.Rows[0]["Latitude"].ToString();
                        longitude = dt.Rows[0]["Longitude"].ToString();
                    }
                }
            }
            else if (txtLatLong == "LatLong")
            {
                latitude = formatacao.FormataCoordenadas(txtLatitude.Text);
                longitude = formatacao.FormataCoordenadas(txtLongitude.Text);
            }
        }

        private void CarregarBairros(string codLog)
        {
            DataTable dt1 = new ConsultaBairrosDAL().ComboBairrosRua(codLog);
            ddlBairro.DataSource = dt1;
            ddlBairro.DataBind();
            ddlBairro.Items.Insert(0, new ListItem("Selecione", ""));
        }

        private void SQL()
        {
            if (int.TryParse(txtCodLog.Text, out int codLog) && int.TryParse(txtNumLog.Text, out int numLog))
            {
                DataTable dt = new WebServiceDAL().RetornaSQL(codLog, numLog);
                try
                {
                    if (dt != null && dt.Rows.Count > 0)
                    {
                        ClassFiscal = dt.Rows[0]["CLASS_FISCAL"].ToString();
                        if (ClassFiscal.Length == 10 && ClassFiscal[2] == '.' && ClassFiscal[6] == '.')
                        {
                            txtSetor.Text = ClassFiscal.Substring(0, 2).Trim();
                            txtQuadra.Text = ClassFiscal.Substring(3, 3).Trim();
                            txtLote.Text = ClassFiscal.Substring(7, 3).Trim();
                        }
                    }
                }
                catch { }
            }
        }

        private void CarregarCombos()
        {
            DataTable dt1 = new ConsultaBairrosDAL().ComboBairros();
            ddlBairroAbrange.DataSource = dt1;
            ddlBairroAbrange.DataBind();
            ddlBairroAbrange.Items.Insert(0, new ListItem("Selecione", ""));

            DataTable dt2 = new EquipamentosDAL().ComboTipos();
            ddlTipo.DataSource = dt2;
            ddlTipo.DataBind();
            ddlTipo.Items.Insert(0, new ListItem("Selecione", ""));
        }

        private void CarregarTipo()
        {
            if (txtID.Text != string.Empty)
            {
                DataTable dt1 = new EquipamentosDAL().ListarTipo(txtID.Text);
                if (dt1 != null && dt1.Rows.Count > 0)
                {
                    rptTabelaDados2.DataSource = dt1;
                    rptTabelaDados2.DataBind();
                    rptTabelaDados2.Visible = true;
                    ViewState["TabelaDados2"] = dt1;
                }
                else
                {
                    rptTabelaDados2.DataSource = null;
                    rptTabelaDados2.DataBind();
                    rptTabelaDados2.Visible = false;
                }
            }
            else
            {
                DataTable dt = new DataTable();
                dt.Columns.Add("ID", typeof(string));
                dt.Columns.Add("DSC_TIPO", typeof(string));
                ViewState["TabelaDados2"] = dt;
                BindGrid();
            }
        }

        private bool ValidaTipo()
        {
            DataTable dt = ViewState["TabelaDados2"] as DataTable;
            if (dt == null && txtTipo.Text != "adicionar" && !string.IsNullOrEmpty(txtID.Text))
                dt = new EquipamentosDAL().ListarTipo(txtID.Text);
            if (dt == null) return true;

            string tipoSelecionado = ddlTipo.SelectedItem.Text.Trim();
            foreach (DataRow row in dt.Rows)
            {
                if (tipoSelecionado == row["DSC_TIPO"].ToString().Trim())
                {
                    ClientScript.RegisterClientScriptBlock(GetType(), "alert", "swalPadrao('Alerta!', 'Não é Possível Adicionar um tipo já existente', 'warning')", true);
                    return false;
                }
            }
            return true;
        }

        protected void btnCliqueMapa_Click(object sender, EventArgs e)
        {
            if (Valida()) ScriptManager.RegisterStartupScript(this, GetType(), @"AbrirModal", "openModal();", true);
            ScriptManager.RegisterStartupScript(this, GetType(), "esconderLoading", "esconderLoading();", true);
        }

        protected void btnTabelaDados1_Click(object sender, EventArgs e)
        {
            LimparCampos();
            txtTipo.Text = hfAcao1.Value;
            txtID.Text = hfIdRegistro1.Value;

            if (hfAcao1.Value == "excluir")
            {
                divListar.Visible = true;
                divEditar.Visible = false;

                EquipamentosInfo InfoCurrent = new EquipamentosDAL().Selecionar(txtID.Text);
                if (InfoCurrent == null)
                {
                    CarregarGrid();
                    return;
                }

                string statusAtivo = (InfoCurrent.IndAtivo ?? string.Empty).Trim().ToUpper();
                if (statusAtivo == "1" || statusAtivo == "S")
                {
                    string scriptSwal = @"
                        swalDesativacao().then(function(result) { 
                            if (result.isConfirmed) { 
                                document.getElementById('" + txtConfirmacao.ClientID + @"').value = 'Sim'; 
                                document.getElementById('" + btnDesativar.ClientID + @"').click(); 
                            } else { 
                                document.getElementById('" + txtConfirmacao.ClientID + @"').value = 'Nao'; 
                                document.getElementById('" + btnDesativar.ClientID + @"').click(); 
                            } 
                        });";
                    ScriptManager.RegisterStartupScript(this, GetType(), "swal_excluir", scriptSwal, true);
                }
                else
                {
                    string scriptSwal = @"
                        swalReativacao().then(function(result) { 
                            if (result.isConfirmed) { 
                                document.getElementById('" + txtConfirmacao.ClientID + @"').value = 'Sim'; 
                                document.getElementById('" + btnReativar.ClientID + @"').click(); 
                            } else { 
                                document.getElementById('" + txtConfirmacao.ClientID + @"').value = 'Nao'; 
                                document.getElementById('" + btnReativar.ClientID + @"').click(); 
                            } 
                        });";
                    ScriptManager.RegisterStartupScript(this, GetType(), "swal_ativar", scriptSwal, true);
                }
                ScriptManager.RegisterStartupScript(this, GetType(), "esconderLoading", "esconderLoading();", true);
                return;
            }

            divListar.Visible = false;
            divEditar.Visible = true;
            divMapa.Visible = false;
            divBotoes.Visible = false;
            EquipamentosInfo Info = new EquipamentosDAL().Selecionar(txtID.Text);
            if (Info == null)
            {
                ClientScript.RegisterClientScriptBlock(GetType(), "alert", "swalPadrao(\'Atenção!\', \'Registro não encontrado. Ele pode ter sido excluído por outro usuário.\', \'warning\')", true);
                CarregarGrid();
                divListar.Visible = true;
                divEditar.Visible = false;
                divMapa.Visible = false;
                divBotoes.Visible = false;
                ScriptManager.RegisterStartupScript(this, GetType(), "esconderLoading", "esconderLoading();", true);
                return;
            }
if (!string.IsNullOrWhiteSpace(Info.CodLogradouro))
                CarregarBairros(Info.CodLogradouro);
                
            txtNomEquipamento.Text = Info.NomEquipamento;
            ddlTipo.SelectedIndex = ddlTipo.Items.IndexOf(ddlTipo.Items.FindByValue(""));
            txtFuncionamento.Text = Info.DscFuncionamento;
            ddlDispPortal.SelectedIndex = ddlDispPortal.Items.IndexOf(ddlDispPortal.Items.FindByValue((Info.IndAtivo ?? string.Empty).Trim()));
            txtBairrosAbrange.Text = Info.DscBairrosAbrange;
            txtEmail.Text = Info.DscEmail;
            txtTelefone.Text = Info.NumTelefone;
            
            if (!string.IsNullOrWhiteSpace(Info.DscLinkImagem))
                lblUrlImg.Text = "O arquivo " + Info.DscLinkImagem + " ja está Carregado.";
            else
                lblUrlImg.Text = "Nenhum arquivo carregado.";
                
            txtCodLog.Text = Info.CodLogradouro;
            txtNomLog.Text = Info.NomLogradouro;
            ViewState["NomLogSel"] = Info.NomLogradouro;
            txtNumLog.Text = Info.NumLogradouro;

            ListItem itemBairro = string.IsNullOrEmpty(Info.CodBairro) ? null : ddlBairro.Items.FindByValue((Info.CodBairro ?? string.Empty).Trim());
            if (itemBairro != null) if(!string.IsNullOrEmpty(Info.CodBairro)) ddlBairro.SelectedValue = Info.CodBairro.Trim();
            else ddlBairro.SelectedIndex = ddlBairro.Items.IndexOf(ddlBairro.Items.FindByValue(""));

            txtSetor.Text = Info.CodSetor;
            txtQuadra.Text = Info.CodQuadra;
            txtLote.Text = Info.CodLote;
            txtLatitude.Text = string.IsNullOrWhiteSpace(Info.Latitude) ? "-23," : Info.Latitude;
            txtLongitude.Text = string.IsNullOrWhiteSpace(Info.Longitude) ? "-46," : Info.Longitude;

            string cepSalvo = (string.IsNullOrEmpty(Info.Id) ? string.Empty : new EquipamentosDAL().ObterCepDigital(Info.Id));
            if (string.IsNullOrEmpty(cepSalvo)) cepSalvo = CepDigital.CodificarCurto(Info.Latitude, Info.Longitude);
            MostrarCepDigitalNoCampo(cepSalvo);

            if (hfAcao1.Value == "editar")
            {
                btnAcaoDireta.Visible = true;
                btnAcaoDireta.Text = "Alterar";
                btnAcao.Text = "Ver Mapa";
                btnAcaoMapa.Text = "Atualizar";
                lblTitulo.Text = "Atualizar";
                btnAlertRadio.Visible = true;
                // [SIGA-CORRECAO-20261019] btnMapa foi removido do .aspx (botao "Alterar" direto = btnAcaoDireta); a linha
                // "btnMapa.Visible = false;" causava NullReferenceException ao abrir o formulario para editar.
                btnAcaoMapa.Visible = true;
                CarregarTipo();
            }
            ScriptManager.RegisterStartupScript(this, GetType(), "esconderLoading", "esconderLoading();", true);
        }

        protected void rptTabelaDados1_ItemDataBound(object sender, RepeaterItemEventArgs e)
        {
            if (e.Item.ItemType == ListItemType.Item || e.Item.ItemType == ListItemType.AlternatingItem)
            {
                string status = DataBinder.Eval(e.Item.DataItem, "IND_ATIVO").ToString();
                Image imgStatus = (Image)e.Item.FindControl("imgStatus");
                if (status == "1" || status == "S")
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

        protected void btnTabelaDados2_Click(object sender, EventArgs e)
        {
            txtTipoEquip.Text = hfAcao2.Value;
            string id = hfIdRegistro2.Value;
            if (txtTipo.Text == "adicionar")
            {
                if (txtTipoEquip.Text == "excluir")
                {
                    DataTable dt = (DataTable)ViewState["TabelaDados2"];
                    DataRow rowToDelete = dt.AsEnumerable().FirstOrDefault(r => r["ID"].ToString() == id);
                    if (rowToDelete != null)
                    {
                        dt.Rows.Remove(rowToDelete);
                        ViewState["TabelaDados2"] = dt;
                        BindGrid();
                    }
                }
            }
            else
            {
                if (txtTipoEquip.Text == "excluir")
                {
                    try
                    {
                        new EquipamentosDAL().RemoverTipo(id);
                        CarregarTipo();
                        ddlTipo.SelectedIndex = ddlTipo.Items.IndexOf(ddlTipo.Items.FindByValue(""));
                        ClientScript.RegisterClientScriptBlock(GetType(), "alert", "swalPadrao('Sucesso!', 'Excluído com sucesso', 'success')", true);
                    }
                    catch (Exception ex)
                    {
                        ClientScript.RegisterClientScriptBlock(GetType(), "alert", "swalPadrao('Erro!', 'Erro:" + ex.Message + "', 'error')", true);
                    }
                }
            }
        }

        private void MostrarCepDigitalNoCampo(string codigoCurtoOuCompleto)
        {
            string completo = CepDigital.Completar(codigoCurtoOuCompleto);
            if (string.IsNullOrEmpty(completo)) return;
            ScriptManager.RegisterStartupScript(this, GetType(), "cepDigitalCampo",
                "(function(){var c=document.getElementById('txtPlusCode'); if (c) { c.value = '" + HttpUtility.JavaScriptStringEncode(completo) + "'; }})();", true);
        }
        
        private static string NormalizaBairro(string s)
        {
            if (string.IsNullOrEmpty(s)) return string.Empty;
            string n = s.Normalize(NormalizationForm.FormD);
            StringBuilder sb = new StringBuilder();
            foreach (char c in n)
                if (CharUnicodeInfo.GetUnicodeCategory(c) != UnicodeCategory.NonSpacingMark) sb.Append(c);
            
            string x = sb.ToString().Trim().ToUpperInvariant().Replace('.', ' ').Replace('-', ' ');
            string[] partes = x.Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
            for (int i = 0; i < partes.Length; i++)
            {
                switch (partes[i])
                {
                    case "VL": partes[i] = "VILA"; break;
                    case "JD": partes[i] = "JARDIM"; break;
                    case "PQ": partes[i] = "PARQUE"; break;
                    case "CJ": case "CONJ": partes[i] = "CONJUNTO"; break;
                    case "RES": partes[i] = "RESIDENCIAL"; break;
                    case "STA": partes[i] = "SANTA"; break;
                    case "STO": partes[i] = "SANTO"; break;
                }
            }
            return string.Join(" ", partes);
        }

        private void PreencherEnderecoPeloPonto()
        {
            ViewState["AvisoEndereco"] = null;
            Formatacao f = new Formatacao();
            DataTable dt = new EquipamentosDAL().ObterEnderecoPorPonto(f.FormataCoordenadas(txtLatitude.Text), f.FormataCoordenadas(txtLongitude.Text));
            if (dt == null || dt.Rows.Count == 0)
            {
                LimparEnderecoOficial();
                return;
            }

            DataRow dr = dt.Rows[0];
            string codLog = dr["COD_LOGRADOURO"].ToString().Trim();
            string nomLog = dr["NOM_LOGRADOURO"].ToString().Trim().ToUpperInvariant();

            txtCodLog.Text = codLog;
            txtNomLog.Text = nomLog;
            ViewState["NomLogSel"] = nomLog;

            decimal numAprox;
            txtNumLog.Text = (decimal.TryParse(dr["NUM_APROXIMADO"].ToString(), out numAprox) && numAprox > 0)
                ? Convert.ToInt64(numAprox).ToString() : string.Empty;

            CarregarBairros(codLog);
            string nomBairro = dr["NOM_BAIRRO"].ToString().Trim();
            ListItem achado = null;
            foreach (ListItem it in ddlBairro.Items)
                if (it.Value != "" && NormalizaBairro(it.Text) == NormalizaBairro(nomBairro)) { achado = it; break; }
            ddlBairro.ClearSelection();
            if (achado != null) achado.Selected = true;

            ViewState["AvisoEndereco"] = null;
        }

        // [SIGA-CORRECAO-20261019] Tipo de geometria a enviar ao package: hdfSelecao (LatLong/LogNum) quando o usuario passou pelo
        // Ver Mapa / Cep Digital; no salvar direto, coordenada valida preenchida => LatLong; senao logradouro + numero => LogNum.
        private string TipoGeometriaParaGravar(EquipamentosInfo info)
        {
            string tpo = hdfSelecao.Value;
            if (tpo == "LatLong" || tpo == "LogNum") return tpo;

            bool temCoordenada = txtLatitude.Text.Length > 5 && txtLatitude.Text != "-23,"
                              && txtLongitude.Text.Length > 5 && txtLongitude.Text != "-46,";
            if (temCoordenada) return "LatLong";
            if (!string.IsNullOrWhiteSpace(info.CodLogradouro) && !string.IsNullOrWhiteSpace(info.NumLogradouro)) return "LogNum";
            return tpo;
        }

        private bool SemEnderecoOficial()
        {
            bool viaCepDigital = hdfSelecao.Value == "LatLong";
            bool gravadoAnteriormenteSemRua = txtTipo.Text == "editar" && txtLatitude.Text.Length > 5 && txtLatitude.Text != "-23,";
            
            return (viaCepDigital || gravadoAnteriormenteSemRua)
                && string.IsNullOrWhiteSpace(txtCodLog.Text)
                && string.IsNullOrWhiteSpace(txtNomLog.Text);
        }

        private void LimparEnderecoOficial()
        {
            txtCodLog.Text = string.Empty;
            txtNomLog.Text = string.Empty;
            ViewState["NomLogSel"] = null;
            txtNumLog.Text = string.Empty;
            ddlBairro.Items.Clear();
        }

        private void MostrarEnderecoAproximado()
        {
            string enderecoAproximado = new EquipamentosDAL().ObterEnderecoProximo(latitude, longitude);
            string cepDigital = CepDigital.Completar(CepDigital.CodificarCurto(latitude, longitude));
            string texto = string.Empty;
            if (!string.IsNullOrEmpty(enderecoAproximado))
            {
                texto = "\U0001F4CD Próximo à " + Server.HtmlEncode(enderecoAproximado);
                if (cepDigital != "") texto += " &middot; Cep Digital: " + cepDigital;
                lblEnderecoAproximado.ToolTip = "Referência aproximada (lote mais próximo do ponto). Não substitui o endereço informado.";
            }
            else if (cepDigital != "")
            {
                texto = "\U0001F4CD Sem endereço oficial a até 200 m &middot; Cep Digital: " + cepDigital;
                lblEnderecoAproximado.ToolTip = "Local sem endereço oficial: será gravado com a coordenada e o Cep Digital.";
            }
            if (texto != "")
            {
                lblEnderecoAproximado.Text = texto;
                lblEnderecoAproximado.Visible = true;
                MostrarCepDigitalNoCampo(cepDigital);
            }
            else
            {
                lblEnderecoAproximado.Visible = false;
            }
        }

        private void MostrarAvisoEndereco()
        {
            string aviso = Convert.ToString(ViewState["AvisoEndereco"]);
            if (string.IsNullOrEmpty(aviso)) return;
            ViewState["AvisoEndereco"] = null;
            ClientScript.RegisterClientScriptBlock(GetType(), "alertEndereco",
                "swalPadrao('Atenção!', '" + HttpUtility.JavaScriptStringEncode(aviso) + "', 'warning')", true);
        }
    }
}