using PortalSiga.Model.AreaRestrita.Semasa;
using PortalSiga.OracleDAL.AreaRestrita;
using PortalSiga.OracleDAL.AreaRestrita.Consultas;
using PortalSiga.OracleDAL.AreaRestrita.Semasa;
using PortalSiga.WebControls;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace WebInterface.AreaRestrita.Semasa
{
    public partial class Horteloes : PageBase
    {
        protected string latitude;
        protected string longitude;
        protected void Page_Load(object sender, EventArgs e)
        {
            // Define qual permissão é necessária para acessar essa página
            //PermissaoNecessaria = "Horteloes";
            //Botão Voltar
            BotaoVoltar.Click += BotaoVoltar_Click;

            if (!IsPostBack)
            {
                CarregarGrid();
                divListar.Visible = true;
                divEditar.Visible = false;
                divMapa.Visible = false;
                divBotoesMapa.Visible = false;
                lblTitulo.Text = "Gerenciar Hortelões";
                ScriptManager.RegisterStartupScript(this, GetType(), "esconderLoading", "esconderLoading();", true);
            }
        }
        protected void BotaoVoltar_Click(object sender, EventArgs e)
        {
            LimparCampos();
            if (divListar.Visible)
            {
                Response.Redirect("~/AreaRestrita/MenuSemasa.aspx");
            }
            else if (divEditar.Visible)
            {
                if (divMapa.Visible)
                {
                    if (txtTipo.Text == "Deletar")
                    {
                        divListar.Visible = true;
                        lblTitulo.Text = "Gerenciar Hortelões";
                        divEditar.Visible = false;
                        divMapa.Visible = false;
                        divBotoesMapa.Visible = false;

                        txtNumCod.Enabled = false;
                        txtNumSBJ.Enabled = false;
                        ddlMacrozona.Enabled = false;
                        txtNomHorta.Enabled = false;
                        txtDscLogradouro.Enabled = false;
                        txtNumLogradouro.Enabled = false;
                        ddlBairro.Enabled = false;
                        txtDscComplemento.Enabled = false;
                        txtResponsavelHorta.Enabled = false;
                        txtNomResponsavel.Enabled = false;
                        txtNumTelefone.Enabled = false;
                        txtPontoRef.Enabled = false;
                        txtTempoHorta.Enabled = false;
                        ddlQtdFunc.Enabled = false;
                        txtSurgimentoHorta1.Enabled = false;
                        txtSurgimentoHorta2.Enabled = false;
                        txtSurgimentoHorta3.Enabled = false;
                        txtDesafio1.Enabled = false;
                        txtDesafio2.Enabled = false;
                        txtDesafio3.Enabled = false;
                        txtDesafio4.Enabled = false;
                        txtDesafio5.Enabled = false;
                        checkImpactoHorta.Enabled = false;
                        txtMotivoImpactoHorta.Enabled = false;
                        txtTipoProd1.Enabled = false;
                        txtTipoProd2.Enabled = false;
                        txtTipoProd3.Enabled = false;
                        txtTipoProd4.Enabled = false;
                        txtTipoProd5.Enabled = false;
                        txtTipoProd6.Enabled = false;
                        checkPANC.Enabled = false;
                        checkCultivaPanc.Enabled = false;
                        checkVivMudas.Enabled = false;
                        ddlQtdMudas.Enabled = false;
                        txtOrigemAgua.Enabled = false;
                        txtTipoIrrigacao.Enabled = false;
                        txtDiasTrabHorta.Enabled = false;
                        txtHoraTrabHorta.Enabled = false;
                        txtDscLatitude.Enabled = false;
                        txtDscLongitude.Enabled = false;
                        btnAlertRadio.Visible = true;
                        ScriptManager.RegisterStartupScript(this, GetType(), "esconderLoading", "esconderLoading();", true);
                    }
                    else
                    {
                        divEditar.Visible = true;
                        lblTitulo.Text = "Atualizar Hortelões";
                        divMapa.Visible = false;
                        divBotoesMapa.Visible = false;

                        txtNumCod.Enabled = true;
                        txtNumSBJ.Enabled = true;
                        ddlMacrozona.Enabled = true;
                        txtNomHorta.Enabled = true;
                        txtDscLogradouro.Enabled = true;
                        txtNumLogradouro.Enabled = true;
                        ddlBairro.Enabled = true;
                        txtDscComplemento.Enabled = true;
                        txtResponsavelHorta.Enabled = true;
                        txtNomResponsavel.Enabled = true;
                        txtNumTelefone.Enabled = true;
                        txtPontoRef.Enabled = true;
                        txtTempoHorta.Enabled = true;
                        ddlQtdFunc.Enabled = true;
                        txtSurgimentoHorta1.Enabled = true;
                        txtSurgimentoHorta2.Enabled = true;
                        txtSurgimentoHorta3.Enabled = true;
                        txtDesafio1.Enabled = true;
                        txtDesafio2.Enabled = true;
                        txtDesafio3.Enabled = true;
                        txtDesafio4.Enabled = true;
                        txtDesafio5.Enabled = true;
                        checkImpactoHorta.Enabled = true;
                        txtMotivoImpactoHorta.Enabled = true;
                        txtTipoProd1.Enabled = true;
                        txtTipoProd2.Enabled = true;
                        txtTipoProd3.Enabled = true;
                        txtTipoProd4.Enabled = true;
                        txtTipoProd5.Enabled = true;
                        txtTipoProd6.Enabled = true;
                        checkPANC.Enabled = true;
                        checkCultivaPanc.Enabled = true;
                        checkVivMudas.Enabled = true;
                        ddlQtdMudas.Enabled = true;
                        txtOrigemAgua.Enabled = true;
                        txtTipoIrrigacao.Enabled = true;
                        txtDiasTrabHorta.Enabled = true;
                        txtHoraTrabHorta.Enabled = true;
                        txtDscLatitude.Enabled = true;
                        txtDscLongitude.Enabled = true;

                        btnAlertRadio.Visible = true;
                        ScriptManager.RegisterStartupScript(this, GetType(), "esconderLoading", "esconderLoading();", true);
                    };
                }
                else
                {
                    lblTitulo.Text = "Gerenciar Hortelões";
                    divListar.Visible = true;
                    divEditar.Visible = false;
                    LimparCampos();
                    ScriptManager.RegisterStartupScript(this, GetType(), "esconderLoading", "esconderLoading();", true);
                }
            }
        }
        private void CarregarGrid()
        {
            DataTable dt = new HorteloesDAL().Listar();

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
        protected void btnTabelaDados1_Click(object sender, EventArgs e)
        {
            LimparCampos();
            txtCodLog.Text = "";
            divListar.Visible = false;
            divEditar.Visible = true;
            divMapa.Visible = false;
            divBotoesMapa.Visible = false;
            txtID.Text = hfIdRegistro1.Value;
            HorteloesInfo Info = new HorteloesDAL().Selecionar(txtID.Text);

            CarregarTodosBairros();

            txtNumCod.Text = Info.Cod;
            txtNumSBJ.Text = Info.NumSbj;
            ddlMacrozona.SelectedIndex = ddlMacrozona.Items.IndexOf(ddlMacrozona.Items.FindByText(Info.NomMacrozona));
            txtNomHorta.Text = Info.NomHorta;
            txtDscLogradouro.Text = Info.DscLogradouro;
            txtCodLog.Text = Info.CodLog; //Recebe codigo do Logradouro
            txtNumLogradouro.Text = Info.NumLogradouro;
            ddlBairro.SelectedIndex = ddlBairro.Items.IndexOf(ddlBairro.Items.FindByText(Info.NomBairro));
            txtDscComplemento.Text = Info.DscComplemento;
            txtResponsavelHorta.Text = Info.RespPelaHorta;
            txtNomResponsavel.Text = Info.NomResponsavel;
            txtNumTelefone.Text = Info.NumTelefone;
            txtPontoRef.Text = Info.DscPtoReferencia;
            txtTempoHorta.Text = Info.TempoHortelao;
            ddlQtdFunc.SelectedIndex = ddlQtdFunc.Items.IndexOf(ddlQtdFunc.Items.FindByText(Info.QtdeFuncionarios));
            txtSurgimentoHorta1.Text = Info.DscSurgiuHorta1;
            txtSurgimentoHorta2.Text = Info.DscSurgiuHorta2;
            txtSurgimentoHorta3.Text = Info.DscSurgiuHorta3;
            txtDesafio1.Text = Info.DscDesafios1;
            txtDesafio2.Text = Info.DscDesafios2;
            txtDesafio3.Text = Info.DscDesafios3;
            txtDesafio4.Text = Info.DscDesafios4;
            txtDesafio5.Text = Info.DscDesafios5;
            if (Info.TeveImpacto == "Sim")
            {
                divImpactoHorta.Visible = true;
                checkImpactoHorta.Checked = true;
                txtMotivoImpactoHorta.Text = Info.DscImpactos;
            }
            else
            {
                checkImpactoHorta.Checked = false;
            }
            txtTipoProd1.Text = Info.DscTpoProducao1;
            txtTipoProd2.Text = Info.DscTpoProducao2;
            txtTipoProd3.Text = Info.DscTpoProducao3;
            txtTipoProd4.Text = Info.DscTpoProducao4;
            txtTipoProd5.Text = Info.DscTpoProducao5;
            txtTipoProd6.Text = Info.DscTpoProducao6;
            if (Info.SabePanc == "Sim")
            {
                checkPANC.Checked = true;
            }
            else
            {
                checkPANC.Checked = false;
            }
            if (Info.DscCultivaPanc == "Sim")
            {
                checkCultivaPanc.Checked = true;
            }
            else
            {
                checkCultivaPanc.Checked = false;
            }
            if (Info.DscPossuiViveiro == "Sim")
            {
                checkVivMudas.Checked = true;
            }
            else
            {
                checkVivMudas.Checked = false;
            }
            ddlQtdMudas.SelectedIndex = ddlQtdMudas.Items.IndexOf(ddlQtdMudas.Items.FindByText(Info.UnPlantadasMes));
            txtOrigemAgua.Text = Info.DscOrigemAgua;
            txtTipoIrrigacao.Text = Info.DscTpoIrrigacao;
            txtDiasTrabHorta.Text = Info.DscDiasTrabalho;
            txtHoraTrabHorta.Text = Info.DscHorarioTrabalho;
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
                    lblTitulo.Text = "Atualizar Hortelão";
                    txtTipo.Text = "Atualizar";
                    btnAcaoMapa.Text = "Atualizar";
                    btnMapa.Visible = true;
                    btnAcaoMapa.Visible = true;
                    break;
                case "excluir":
                    ClientScript.RegisterClientScriptBlock(GetType(), "alert", "Swal.fire('Atenção!', 'Verifique os Dados Antes de Prosseguir', 'warning')", true);
                    txtTipo.Text = "Deletar";
                    btnAcaoMapa.Visible = false;
                    btnMapa.Visible = false;
                    btnAcaoMapa.Text = "Excluir";
                    lblTitulo.Text = "Excluir Hortelão";

                    txtNumCod.Enabled = false;
                    txtNumSBJ.Enabled = false;
                    ddlMacrozona.Enabled = false;
                    txtNomHorta.Enabled = false;
                    txtDscLogradouro.Enabled = false;
                    txtNumLogradouro.Enabled = false;
                    ddlBairro.Enabled = false;
                    txtDscComplemento.Enabled = false;
                    txtResponsavelHorta.Enabled = false;
                    txtNomResponsavel.Enabled = false;
                    txtNumTelefone.Enabled = false;
                    txtPontoRef.Enabled = false;
                    txtTempoHorta.Enabled = false;
                    ddlQtdFunc.Enabled = false;
                    txtSurgimentoHorta1.Enabled = false;
                    txtSurgimentoHorta2.Enabled = false;
                    txtSurgimentoHorta3.Enabled = false;
                    txtDesafio1.Enabled = false;
                    txtDesafio2.Enabled = false;
                    txtDesafio3.Enabled = false;
                    txtDesafio4.Enabled = false;
                    txtDesafio5.Enabled = false;
                    checkImpactoHorta.Enabled = false;
                    txtMotivoImpactoHorta.Enabled = false;
                    txtTipoProd1.Enabled = false;
                    txtTipoProd2.Enabled = false;
                    txtTipoProd3.Enabled = false;
                    txtTipoProd4.Enabled = false;
                    txtTipoProd5.Enabled = false;
                    txtTipoProd6.Enabled = false;
                    checkPANC.Enabled = false;
                    checkCultivaPanc.Enabled = false;
                    checkVivMudas.Enabled = false;
                    ddlQtdMudas.Enabled = false;
                    txtOrigemAgua.Enabled = false;
                    txtTipoIrrigacao.Enabled = false;
                    txtDiasTrabHorta.Enabled = false;
                    txtHoraTrabHorta.Enabled = false;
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
            divMapa.Visible = false;
            divBotoesMapa.Visible = false;
            btnAcaoMapa.Text = "Adicionar";
            lblTitulo.Text = "Adicionar Hortelão";
            btnAlertRadio.Visible = true;
            LimparCampos();
        }
        protected void btnAcao_Click(object sender, EventArgs e)
        {
            Formatacao formatacao = new Formatacao();
            HorteloesInfo Info = new HorteloesInfo();

            if (!Valida())
            {
                divMapa.Visible = false;
                btnAlertRadio.Visible = true;
                btnConfirmar.Visible = true;
                divBotoesMapa.Visible = false;
                btnAcaoMapa.Visible = false;
                return;
            }

            Info.ID = txtID.Text;
            Info.Cod = txtNumCod.Text;
            Info.NumSbj = txtNumSBJ.Text;
            Info.NomMacrozona = ddlMacrozona.SelectedItem.Text;
            Info.NomHorta = txtNomHorta.Text;
            Info.DscLogradouro = txtDscLogradouro.Text;
            Info.CodLog = txtCodLog.Text;
            Info.NumLogradouro = txtNumLogradouro.Text;
            Info.NomBairro = ddlBairro.SelectedItem.Text;
            Info.CodBairro = ddlBairro.SelectedItem.Value;
            Info.DscComplemento = txtDscComplemento.Text;
            Info.RespPelaHorta = txtResponsavelHorta.Text;
            Info.NomResponsavel = txtNomResponsavel.Text;
            Info.NumTelefone = txtNumTelefone.Text;
            Info.DscPtoReferencia = txtPontoRef.Text;
            Info.TempoHortelao = txtTempoHorta.Text;
            Info.QtdeFuncionarios = ddlQtdFunc.SelectedItem.Text;
            Info.DscSurgiuHorta1 = txtSurgimentoHorta1.Text;
            Info.DscSurgiuHorta2 = txtSurgimentoHorta2.Text;
            Info.DscSurgiuHorta3 = txtSurgimentoHorta3.Text;
            Info.DscDesafios1 = txtDesafio1.Text;
            Info.DscDesafios2 = txtDesafio2.Text;
            Info.DscDesafios3 = txtDesafio3.Text;
            Info.DscDesafios4 = txtDesafio4.Text;
            Info.DscDesafios5 = txtDesafio5.Text;
            Info.TeveImpacto = checkImpactoHorta.Checked == false ? "Não" : "Sim";
            Info.DscImpactos = checkImpactoHorta.Checked == false ? "Não se aplica" : txtMotivoImpactoHorta.Text;
            Info.DscTpoProducao1 = txtTipoProd1.Text;
            Info.DscTpoProducao2 = txtTipoProd2.Text;
            Info.DscTpoProducao3 = txtTipoProd3.Text;
            Info.DscTpoProducao4 = txtTipoProd4.Text;
            Info.DscTpoProducao5 = txtTipoProd5.Text;
            Info.DscTpoProducao6 = txtTipoProd6.Text;
            Info.SabePanc = checkPANC.Checked == false ? "Não" : "Sim";
            Info.DscCultivaPanc = checkCultivaPanc.Checked == false ? "Não" : "Sim";
            Info.DscPossuiViveiro = checkVivMudas.Checked == false ? "Não" : "Sim";
            Info.UnPlantadasMes = ddlQtdMudas.SelectedItem.Text;
            Info.DscOrigemAgua = txtOrigemAgua.Text;
            Info.DscTpoIrrigacao = txtTipoIrrigacao.Text;
            Info.DscDiasTrabalho = txtDiasTrabHorta.Text;
            Info.DscHorarioTrabalho = txtHoraTrabHorta.Text;
            Info.DscLatitude = formatacao.FormataCoordenadas(txtDscLatitude.Text);
            Info.DscLongitude = formatacao.FormataCoordenadas(txtDscLongitude.Text);
            //Info.TpoGeometria = hdfSelecao.Value; 
            Info.TpoGeometria = "LATLONG"; // Não tem o campo de codlog na tabela

            switch (txtTipo.Text)
            {
                case "Adicionar":
                    btnAcaoMapa.Text = "Adicionar";
                    new HorteloesDAL().Incluir(Info);

                    txtDscLatitude.Text = "-23,";
                    txtDscLongitude.Text = "-46,";

                    ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                    "Swal.fire('Sucesso!', 'Inclusão efetuada com sucesso', 'success')", true);


                    break;
                case "Atualizar":
                    btnAcaoMapa.Text = "Atualizar";
                    new HorteloesDAL().Alterar(Info);
                    ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                    "Swal.fire('Sucesso!', 'Alteração efetuada com sucesso', 'success')", true);
                    break;
            }

            lblTitulo.Text = "Atualizar Hortelões";
            CarregarGrid();
            ScriptManager.RegisterStartupScript(this, GetType(), "esconderLoading", "esconderLoading();", true);
            LimparCampos();
            divListar.Visible = true;
            divEditar.Visible = false;
            divMapa.Visible = false;
            divBotoesMapa.Visible = false;
            btnAlertRadio.Visible = true;
        }
        protected void btnOkMapa_Click(object sender, EventArgs e)
        {
            string lat = hdfLatitudeMapa.Value;
            string lon = hdfLongitudeMapa.Value;

            if (string.IsNullOrEmpty(lat) || string.IsNullOrEmpty(lon))
            {
                ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                "Swal.fire('Atenção!', 'Clique no mapa antes de confirmar.', 'warning')", true);
                return;
            }

            hdfSelecao.Value = "LatLong";
            txtDscLatitude.Text = lat.Replace('.', ',');
            txtDscLongitude.Text = lon.Replace('.', ',');

            CarregaEnderecoPorLatLong(lat, lon);

            latitude = txtDscLatitude.Text;
            longitude = txtDscLongitude.Text;

            divEditar.Visible = true;
            divMapa.Visible = true;
            divBotoesMapa.Visible = true;

            btnAlertRadio.Visible = false;
            btnConfirmar.Visible = false;

            if (txtTipo.Text == "Adicionar")
            {
                btnMapa.Visible = false;
                btnAcaoMapa.Visible = true;
                btnAcaoMapa.Text = "Adicionar";
            }

            else if (txtTipo.Text == "Atualizar")
            {
                btnMapa.Visible = true;
                btnMapa.Text = "Alterar";

                btnAcaoMapa.Visible = true;
                btnAcaoMapa.Text = "Atualizar";
            }

            txtNumLogradouro.Enabled = true;
            txtDscLogradouro.Enabled = true;
            ddlBairro.Enabled = true;
            txtDscComplemento.Enabled = true;
            txtDscLatitude.Enabled = true;
            txtDscLongitude.Enabled = true;

            ScriptManager.RegisterStartupScript(this, GetType(), "fecharModalMapa", "closeModal();", true);
            ScriptManager.RegisterStartupScript(this, GetType(), "mostrarMapa", "mostrarMapa();", true);
        }
        protected void btnCliqueMapa_Click(object sender, EventArgs e)
        {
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
        protected void txtDsLogradouro_TextChanged(object sender, EventArgs e)
        {
            txtCodLog.Text = string.Empty;
            txtNumLogradouro.Text = string.Empty;
            ddlBairro.Items.Clear();
            txtDscLatitude.Text = "-23,";
            txtDscLongitude.Text = "-46,";

            if (txtDscLogradouro.Text.Contains(" - "))
            {
                string nome_log = txtDscLogradouro.Text;
                int posicaoCaractere = nome_log.IndexOf("- ");
                string conteudoAntes = nome_log.Substring(0, posicaoCaractere).Trim();
                nome_log = nome_log.Substring(posicaoCaractere + 1);
                txtCodLog.Text = nome_log.Trim();
                txtDscLogradouro.Text = conteudoAntes;

                string[] logradouroItems = GetCompletionLogradouro(txtDscLogradouro.Text, 10, "contextKey");
                if (!logradouroItems.Any(item => item.Contains(txtDscLogradouro.Text.ToUpper())))
                {
                    ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                    "swalPadrao('Atenção!', 'O nome de Logradouro não existe', 'warning');", true);

                    txtDscLogradouro.Text = string.Empty;
                    txtCodLog.Text = string.Empty;
                }
            }
            else
            {
                string[] logradouroItems = GetCompletionLogradouro(txtDscLogradouro.Text, 10, "contextKey");
                if (!logradouroItems.Any(item => item.Contains(txtDscLogradouro.Text.ToUpper())))
                {
                    ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                    "swalPadrao('Atenção!', 'O nome de Logradouro não existe', 'warning');", true);

                    txtDscLogradouro.Text = string.Empty;
                    txtCodLog.Text = string.Empty;
                }
            }

            if (txtCodLog.Text != "")
            {
                CarregarBairros(txtCodLog.Text);
            }
            descerpag(3000);
            ScriptManager.RegisterStartupScript(this, GetType(), "esconderLoading", "esconderLoading();", true);
        }
        public void chkImpactoHorta_CheckedChanged(object sender, EventArgs e)
        {
            if (divImpactoHorta.Visible == false)
                divImpactoHorta.Visible = true;
            else
                divImpactoHorta.Visible = false;

            descerpag(1400);
            ScriptManager.RegisterStartupScript(this, GetType(), "esconderLoading", "esconderLoading();", true);
        }
        private void CarregarBairros(string codLog)
        {
            DataTable dt1 = new ConsultaBairrosDAL().ComboBairrosRua(codLog);
            ddlBairro.DataSource = dt1;
            ddlBairro.DataBind();
            ddlBairro.Items.Insert(0, new ListItem("Selecione", ""));
        }
        private void CarregarTodosBairros()
        {
            DataTable dt2 = new ConsultaBairrosDAL().ComboBairros();
            ddlBairro.DataSource = dt2;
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

                txtNumCod.Enabled = true;
                txtNumSBJ.Enabled = true;
                ddlMacrozona.Enabled = true;
                txtNomHorta.Enabled = true;
                txtDscLogradouro.Enabled = true;
                txtNumLogradouro.Enabled = true;
                ddlBairro.Enabled = true;
                txtDscComplemento.Enabled = true;
                txtResponsavelHorta.Enabled = true;
                txtNomResponsavel.Enabled = true;
                txtNumTelefone.Enabled = true;
                txtPontoRef.Enabled = true;
                txtTempoHorta.Enabled = true;
                ddlQtdFunc.Enabled = true;
                txtSurgimentoHorta1.Enabled = true;
                txtSurgimentoHorta2.Enabled = true;
                txtSurgimentoHorta3.Enabled = true;
                txtDesafio1.Enabled = true;
                txtDesafio2.Enabled = true;
                txtDesafio3.Enabled = true;
                txtDesafio4.Enabled = true;
                txtDesafio5.Enabled = true;
                checkImpactoHorta.Enabled = true;
                txtMotivoImpactoHorta.Enabled = true;
                txtTipoProd1.Enabled = true;
                txtTipoProd2.Enabled = true;
                txtTipoProd3.Enabled = true;
                txtTipoProd4.Enabled = true;
                txtTipoProd5.Enabled = true;
                txtTipoProd6.Enabled = true;
                checkPANC.Enabled = true;
                checkCultivaPanc.Enabled = true;
                checkVivMudas.Enabled = true;
                ddlQtdMudas.Enabled = true;
                txtOrigemAgua.Enabled = true;
                txtTipoIrrigacao.Enabled = true;
                txtDiasTrabHorta.Enabled = true;
                txtHoraTrabHorta.Enabled = true;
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
                       "Swal.fire('Atenção!', 'Apos clicar em Excluir não é possivel recuperar os dados', 'warning')", true);

                    divEditar.Visible = true;
                    divMapa.Visible = true;
                    divBotoesMapa.Visible = true;

                    btnAcaoMapa.Visible = false;
                    btnAlertRadio.Visible = false;
                    btnConfirmar.Visible = true;


                    latitude = txtDscLatitude.Text;
                    longitude = txtDscLongitude.Text;


                    ScriptManager.RegisterStartupScript(this, GetType(), "mostrarMapa", "mostrarMapa();", true);

                    return;
                }
                else if (hdfSelecao.Value != "undefined")
                {
                    if (hdfSelecao.Value == "LatLong")
                    {
                        if (txtDscLatitude.Text.Length < 6 || txtDscLongitude.Text.Length < 6)
                        {
                            ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                            "swalPadrao('Atenção!', 'Latitude e longitude incompletas, digite valores válidos.', 'warning');", true);
                            return;
                        }

                        CarregaEnderecoPorLatLong(txtDscLatitude.Text, txtDscLongitude.Text);
                    }
                    else
                    {
                        if (string.IsNullOrWhiteSpace(txtDscLogradouro.Text))
                        {
                            ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                            "swalPadrao('Atenção!', 'O nome do Logradouro deve ser informado', 'warning');", true);
                            return;
                        }

                        if (string.IsNullOrWhiteSpace(txtCodLog.Text))
                        {
                            ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                                "swalPadrao('Atenção!', 'o Codigo do Logradouro deve ser informado', 'warning');", true);
                            return;
                        }
                        if (string.IsNullOrWhiteSpace(txtNumLogradouro.Text))
                        {
                            ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                                "swalPadrao('Atenção!', 'o Numero do Logradouro deve ser informado', 'warning');", true);
                            return;
                        }

                        if (ddlBairro.SelectedIndex <= 0 || string.IsNullOrWhiteSpace(ddlBairro.SelectedValue))
                        {
                            ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                            "swalPadrao('Atenção!', 'O nome do Bairro deve ser informado.', 'warning');", true);
                            return;
                        }
                        hdfSelecao.Value = "LogNum";
                    }

                    divEditar.Visible = true;
                    divMapa.Visible = true;
                    divBotoesMapa.Visible = true;
                    btnAcaoMapa.Visible = true;


                    ScriptManager.RegisterStartupScript(this, GetType(), "esconderLoading", "esconderLoading();", true);
                    btnAlertRadio.Visible = false;
                    btnConfirmar.Visible = false;
                    LatLong();
                }
                descerpag(3000);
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
            txtNumCod.Enabled = true;
            txtNumCod.Text = string.Empty;
            txtNumSBJ.Text = string.Empty;
            ddlMacrozona.SelectedIndex = -1;
            txtNomHorta.Text = string.Empty;
            txtDscLogradouro.Text = string.Empty;
            txtCodLog.Text = string.Empty;
            txtNumLogradouro.Text = string.Empty;
            ddlBairro.SelectedIndex = -1;
            txtDscComplemento.Text = string.Empty;
            txtResponsavelHorta.Text = string.Empty;
            txtNomResponsavel.Text = string.Empty;
            txtNumTelefone.Text = string.Empty;
            txtPontoRef.Text = string.Empty;
            txtTempoHorta.Text = string.Empty;
            ddlQtdFunc.SelectedIndex = -1;
            txtSurgimentoHorta1.Text = string.Empty;
            txtSurgimentoHorta2.Text = string.Empty;
            txtSurgimentoHorta3.Text = string.Empty;
            txtDesafio1.Text = string.Empty;
            txtDesafio2.Text = string.Empty;
            txtDesafio3.Text = string.Empty;
            txtDesafio4.Text = string.Empty;
            txtDesafio5.Text = string.Empty;
            checkImpactoHorta.Checked = false;
            txtMotivoImpactoHorta.Text = string.Empty;
            txtTipoProd1.Text = string.Empty;
            txtTipoProd2.Text = string.Empty;
            txtTipoProd3.Text = string.Empty;
            txtTipoProd4.Text = string.Empty;
            txtTipoProd5.Text = string.Empty;
            txtTipoProd6.Text = string.Empty;
            checkPANC.Checked = false;
            checkCultivaPanc.Checked = false;
            checkVivMudas.Checked = false;
            ddlQtdMudas.SelectedIndex = -1;
            txtOrigemAgua.Text = string.Empty;
            txtTipoIrrigacao.Text = string.Empty;
            txtDiasTrabHorta.Text = string.Empty;
            txtHoraTrabHorta.Text = string.Empty;
            txtDscLatitude.Text = "-23,";
            txtDscLongitude.Text = "-46,";

            txtNumCod.Enabled = true;
            txtNumSBJ.Enabled = true;
            ddlMacrozona.Enabled = true;
            txtNomHorta.Enabled = true;
            txtDscLogradouro.Enabled = true;
            txtNumLogradouro.Enabled = true;
            ddlBairro.Enabled = true;
            txtDscComplemento.Enabled = true;
            txtResponsavelHorta.Enabled = true;
            txtNomResponsavel.Enabled = true;
            txtNumTelefone.Enabled = true;
            txtPontoRef.Enabled = true;
            txtTempoHorta.Enabled = true;
            ddlQtdFunc.Enabled = true;
            txtSurgimentoHorta1.Enabled = true;
            txtSurgimentoHorta2.Enabled = true;
            txtSurgimentoHorta3.Enabled = true;
            txtDesafio1.Enabled = true;
            txtDesafio2.Enabled = true;
            txtDesafio3.Enabled = true;
            txtDesafio4.Enabled = true;
            txtDesafio5.Enabled = true;
            checkImpactoHorta.Enabled = true;
            txtMotivoImpactoHorta.Enabled = true;
            txtTipoProd1.Enabled = true;
            txtTipoProd2.Enabled = true;
            txtTipoProd3.Enabled = true;
            txtTipoProd4.Enabled = true;
            txtTipoProd5.Enabled = true;
            txtTipoProd6.Enabled = true;
            checkPANC.Enabled = true;
            checkCultivaPanc.Enabled = true;
            checkVivMudas.Enabled = true;
            ddlQtdMudas.Enabled = true;
            txtOrigemAgua.Enabled = true;
            txtTipoIrrigacao.Enabled = true;
            txtDiasTrabHorta.Enabled = true;
            txtHoraTrabHorta.Enabled = true;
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
            if (!validador.ValidaTXT(this, txtNumCod, "O código deve ser informado.")) return false;

            if (!int.TryParse(txtNumCod.Text, out _))
            {
                ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                "swalPadrao('Atenção!', 'O código deve conter apenas números.', 'warning');", true);
                return false;
            }
            if (!validador.ValidaTXT(this, txtNumSBJ, "O número SBJ deve ser informado.")) return false;

            if (!int.TryParse(txtNumSBJ.Text, out _))
            {
                ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                "swalPadrao('Atenção!', 'O número SBJ deve conter apenas números.', 'warning');", true);
                return false;
            }
            if (!validador.ValidaTXT(this, txtNomHorta, "O nome da horta deve ser informado.")) return false;
            if (!validador.ValidaDDL(this, ddlMacrozona, "A macrozona deve ser informada.")) return false;
            if (!validador.ValidaTXT(this, txtNomResponsavel, "O nome do responsável deve ser informado.")) return false;
            string telefone = txtNumTelefone.Text.Replace("(", "")
                                     .Replace(")", "")
                                     .Replace("-", "")
                                     .Replace(" ", "");

            if (!telefone.All(char.IsDigit) || (telefone.Length < 10 || telefone.Length > 11))
            {
                ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                "swalPadrao('Atenção!', 'Telefone inválido. Informe DDD + número (10 ou 11 dígitos).', 'warning');", true);
                return false;
            }
            if (!validador.ValidaTXT(this, txtTempoHorta, "O tempo de existência da Horta deve ser informado.")) return false;
            if (!validador.ValidaDDL(this, ddlQtdFunc, "A quantidade de funcionários deve ser informada.")) return false;
            if (!validador.ValidaTXT(this, txtSurgimentoHorta1, "O Surgimento da Horta (Motivo 1) deve ser informado.")) return false;
            if (!validador.ValidaTXT(this, txtDesafio1, "O Desafio 1 deve ser informado.")) return false;
            if (!validador.ValidaTXT(this, txtTipoProd1, "O Tipo de produção (1) deve ser informado.")) return false;
            if (!validador.ValidaTXT(this, txtOrigemAgua, "A Origem da água deve ser informada.")) return false;
            if (!validador.ValidaTXT(this, txtTipoIrrigacao, "O tipo de irrigação deve ser informado.")) return false;
            if (!validador.ValidaTXT(this, txtDiasTrabHorta, "Os dias de trabalho na Horta devem ser informados.")) return false;
            if (!validador.ValidaTXT(this, txtHoraTrabHorta, "O horário de trabalho na Horta deve ser informado.")) return false;

            if (hdfSelecao.Value == "LogNum")
            {
                if (!validador.ValidaTXT(this, txtDscLogradouro, "O nome do Logradouro deve ser informado.")) return false;
                if (!validador.ValidaTXT(this, txtNumLogradouro, "O número do Logradouro deve ser informado.")) return false;
                if (!validador.ValidaDDL(this, ddlBairro, "O nome do Bairro deve ser informado.")) return false;
                if (!validador.ValidaTXT(this, txtCodLog, "O nome do Logradouro deve ser selecionado pela lista.")) return false;

                string[] logradouroItemsLogNum = GetCompletionLogradouro(txtDscLogradouro.Text, 10, "contextKey");

                if (!logradouroItemsLogNum.Any(item => item.Contains(txtDscLogradouro.Text.ToUpper())))
                {
                    ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                    "swalPadrao('Atenção!', 'Nome de Logradouro não existe', 'warning')", true);
                    return false;
                }
            }
            else if (hdfSelecao.Value == "LatLong")
            {
                if (!validador.ValidaTXT(this, txtDscLatitude, "A Latitude deve ser informada.")) return false;
                if (!validador.ValidaTXT(this, txtDscLongitude, "A Longitude deve ser informado.")) return false;
            }


            if (txtSurgimentoHorta2.Text == "") txtSurgimentoHorta2.Text = "Não se aplica";
            if (txtSurgimentoHorta3.Text == "") txtSurgimentoHorta3.Text = "Não se aplica";
            if (txtResponsavelHorta.Text == "") txtResponsavelHorta.Text = "Não soube responder";
            if (txtDscComplemento.Text == "") txtDscComplemento.Text = "Sem complemento";
            if (txtPontoRef.Text == "") txtPontoRef.Text = "Não possui";
            if (txtDesafio2.Text == "") txtDesafio2.Text = "Não se aplica";
            if (txtDesafio3.Text == "") txtDesafio3.Text = "Não se aplica";
            if (txtDesafio4.Text == "") txtDesafio4.Text = "Não se aplica";
            if (txtDesafio5.Text == "") txtDesafio5.Text = "Não se aplica";
            if (txtTipoProd2.Text == "") txtTipoProd2.Text = "Não se aplica";
            if (txtTipoProd3.Text == "") txtTipoProd3.Text = "Não se aplica";
            if (txtTipoProd4.Text == "") txtTipoProd4.Text = "Não se aplica";
            if (txtTipoProd5.Text == "") txtTipoProd5.Text = "Não se aplica";
            if (txtTipoProd6.Text == "") txtTipoProd6.Text = "Não se aplica";

            return true;
        }
        private void Deletar()
        {
            ClientScript.RegisterClientScriptBlock(GetType(), "alert",
            "Swal.fire('Sucesso!', 'Exclusão Efetuada com sucesso', 'success')", true);
            new HorteloesDAL().Deletar(txtID.Text);
            btnAcaoMapa.Text = "Excluir";
            lblTitulo.Text = "Deletar Hortelões";
            divListar.Visible = true;
            divEditar.Visible = false;
            divMapa.Visible = false;
            divBotoesMapa.Visible = false;
            btnAlertRadio.Visible = true;
            CarregarGrid();
            LimparCampos();
            ScriptManager.RegisterStartupScript(this, GetType(), "esconderLoading", "esconderLoading();", true);
        }
        private void NaoDeletou()
        {
            ClientScript.RegisterClientScriptBlock(GetType(), "alert",
            "Swal.fire('Cancelado', 'Seu item está seguro :)', 'info');", true);
            lblTitulo.Text = "Deletar Hortelões" +
                "";
            divListar.Visible = true;
            divEditar.Visible = false;
            divMapa.Visible = false;
            divBotoesMapa.Visible = false;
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
            Formatacao formatacao = new Formatacao();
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
                        "Swal.fire('Atenção!', 'Nenhum registro encontrado.', 'warning')", true);
                    }
                }

                else
                {
                    ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                    "Swal.fire('Atenção!', 'O endereço não foi encontrado.', 'warning')", true);
                }

            }
            else if (txtLatLong == "LatLong")
            {
                if (txtDscLatitude.Text != "" & txtDscLongitude.Text != "")
                {
                    latitude = formatacao.FormataCoordenadas(txtDscLatitude.Text);
                    longitude = formatacao.FormataCoordenadas(txtDscLongitude.Text);
                }
                else
                {
                    divEditar.Visible = true;
                    divMapa.Visible = false;
                    divBotoesMapa.Visible = false;

                    txtNumCod.Enabled = true;
                    txtNumSBJ.Enabled = true;
                    ddlMacrozona.Enabled = true;
                    txtNomHorta.Enabled = true;
                    txtDscLogradouro.Enabled = true;
                    txtNumLogradouro.Enabled = true;
                    ddlBairro.Enabled = true;
                    txtDscComplemento.Enabled = true;
                    txtResponsavelHorta.Enabled = true;
                    txtNomResponsavel.Enabled = true;
                    txtNumTelefone.Enabled = true;
                    txtPontoRef.Enabled = true;
                    txtTempoHorta.Enabled = true;
                    ddlQtdFunc.Enabled = true;
                    txtSurgimentoHorta1.Enabled = true;
                    txtSurgimentoHorta2.Enabled = true;
                    txtSurgimentoHorta3.Enabled = true;
                    txtDesafio1.Enabled = true;
                    txtDesafio2.Enabled = true;
                    txtDesafio3.Enabled = true;
                    txtDesafio4.Enabled = true;
                    txtDesafio5.Enabled = true;
                    checkImpactoHorta.Enabled = true;
                    txtMotivoImpactoHorta.Enabled = true;
                    txtTipoProd1.Enabled = true;
                    txtTipoProd2.Enabled = true;
                    txtTipoProd3.Enabled = true;
                    txtTipoProd4.Enabled = true;
                    txtTipoProd5.Enabled = true;
                    txtTipoProd6.Enabled = true;
                    checkPANC.Enabled = true;
                    checkCultivaPanc.Enabled = true;
                    checkVivMudas.Enabled = true;
                    ddlQtdMudas.Enabled = true;
                    txtOrigemAgua.Enabled = true;
                    txtTipoIrrigacao.Enabled = true;
                    txtDiasTrabHorta.Enabled = true;
                    txtHoraTrabHorta.Enabled = true;
                    txtDscLatitude.Enabled = true;
                    txtDscLongitude.Enabled = true;

                    btnAcaoMapa.Visible = true;
                    btnAlertRadio.Visible = true;
                    hdfSelecao.Value = "";

                    if (txtDscLatitude.Text == "")
                    {
                        ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                        "Swal.fire('Atenção!', 'Latitude deve ser informada.', 'warning')", true);
                    }

                    if (txtDscLongitude.Text == "")
                    {
                        ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                        "Swal.fire('Atenção!', 'Longitude deve ser informada.', 'warning')", true);
                    }
                }

            }
        }

        protected void CarregaEnderecoPorLatLong(string lat, string lon)
        {
            if (!string.IsNullOrEmpty(lat) && !string.IsNullOrEmpty(lon))
            {
                MapaServices mapaService = new MapaServices();

                lat = lat.Contains(",") ? lat.Replace(',', '.') : lat;
                lon = lon.Contains(",") ? lon.Replace(',', '.') : lon;

                Endereco endereco = mapaService.ObterEndereco(lat, lon).GetAwaiter().GetResult();

                if (!string.IsNullOrEmpty(endereco.Logradouro))
                {
                    var itens = GetCompletionLogradouro(endereco.Logradouro, 10, "contextkey");

                    if (itens.Length > 0)
                    {
                        var enderecoCompleto = itens[0];

                        txtDscLogradouro.Text = enderecoCompleto.Substring(0, enderecoCompleto.LastIndexOf("-")).Trim();

                        var codLog = enderecoCompleto.Substring(enderecoCompleto.LastIndexOf("-") + 1).Trim();
                        txtCodLog.Text = codLog;

                        txtNumLogradouro.Text = "";

                        CarregarBairros(codLog);

                        if (!string.IsNullOrEmpty(endereco.Bairro) && ddlBairro.Items.FindByText(endereco.Bairro) != null)
                        {
                            ddlBairro.ClearSelection();
                            ddlBairro.Items.FindByText(endereco.Bairro).Selected = true;
                        }
                    }
                    else
                    {
                        txtDscLogradouro.Text = "";
                        txtCodLog.Text = "";
                    }
                }

                txtDscLatitude.Text = lat.Replace('.', ',');
                txtDscLongitude.Text = lon.Replace('.', ',');
            }
        }
    }
}