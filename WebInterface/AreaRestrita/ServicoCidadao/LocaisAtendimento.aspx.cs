using PortalSiga.Model.AreaRestrita.ServicoCidadao;
using PortalSiga.OracleDAL.AreaRestrita;
using PortalSiga.OracleDAL.AreaRestrita.Consultas;
using System;
using System.Collections.Generic;
using System.Data;
using System.Web.UI;
using System.Web.UI.WebControls;
using PortalSiga.WebControls;
using PortalSiga.OracleDAL.AreaRestrita.ServicoCidadao;
using System.Linq;
using System.Web;

namespace WebInterface.AreaRestrita.ServicoCidadao
{
    public partial class LocaisAtendimento : PageBase
    {
        protected string latitude;
        protected string longitude;
        protected string ClassFiscal;
        protected void Page_Load(object sender, EventArgs e)
        {
            // Define qual permissão é necessária para acessar essa página
            PermissaoNecessaria = "ServicoCidadao";
            //Botão Voltar
            BotaoVoltar.Click += BotaoVoltar_Click;

            if (!IsPostBack)
            {
                CarregarGrid();
                divListar.Visible = true;
                divEditar.Visible = false;
                divMapa.Visible = false;
                divBotoesMapa.Visible = false;
                lblTitulo.Text = "Gerenciar Locais de Atendimento";
            }
        }
        protected void BotaoVoltar_Click(object sender, EventArgs e)
        {
            if (divListar.Visible)
            {
                Response.Redirect("~/AreaRestrita/MenuServicoCidadao.aspx");
                LimparCampos();
            }
            else if (divEditar.Visible)
            {
                if (divMapa.Visible)
                {
                    if (txtTipo.Text == "Deletar")
                    {
                        divListar.Visible = true;
                        lblTitulo.Text = "Gerenciar Locais de Atendimento";
                        divEditar.Visible = false;
                        divMapa.Visible = false;
                        divBotoesMapa.Visible = false;
                        txtNomEquipamento.Enabled = false;
                        txtComplemento.Enabled = false;
                        ddlBairro.Enabled = false;
                        txt0800.Enabled = false;
                        txtAtendimento.Enabled = false;
                        txtInfoCompl.Enabled = false;
                        txtLinkPortal.Enabled = false;
                        txtGuia.Enabled = false;
                        txtFoneFacil.Enabled = false;
                        txtNumCep.Enabled = false;
                        ddlSituacao.Enabled = false;
                        txtCodLog.Enabled = false;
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
                        txtNomEquipamento.Enabled = true;
                        txtComplemento.Enabled = true;
                        ddlBairro.Enabled = true;
                        txt0800.Enabled = true;
                        txtAtendimento.Enabled = true;
                        txtInfoCompl.Enabled = true;
                        txtLinkPortal.Enabled = true;
                        txtGuia.Enabled = true;
                        txtFoneFacil.Enabled = true;
                        ddlSituacao.Enabled = true;
                        txtNumCep.Enabled = true;
                        txtCodLog.Enabled = true;
                        txtNumLog.Enabled = true;
                        txtLatitude.Enabled = true;
                        txtLongitude.Enabled = true;
                        btnAlertRadio.Visible = true;
                    }
                }
                else
                {
                    LimparCampos();
                    divListar.Visible = true;
                    lblTitulo.Text = "Gerenciar Locais de Atendimento";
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
            lblTitulo.Text = "Adicionar Local de Atendimento";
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
            LocaisAtendimentoInfo Info = new LocaisAtendimentoDAL().Selecionar(txtID.Text);
            if (Info.CodLogradouro != "")
            {
                CarregarBairros(Info.CodLogradouro);
            }
            txtID.Text = Info.ID;
            txtNomEquipamento.Text = Info.NomEquipamento;
            txtComplemento.Text = Info.DscComplemento;
            ddlBairro.SelectedIndex = ddlBairro.Items.IndexOf(ddlBairro.Items.FindByValue(Info.CodBairro));
            txt0800.Text = Info.NumTelefone0800;
            txtAtendimento.Text = Info.DscHorarioAtendim;
            txtInfoCompl.Text = Info.DscInformacaoCompl;
            txtLinkPortal.Text = Info.DscLinkPortalServCid;
            txtGuia.Text = Info.DscLinkGuiaServ;
            txtFoneFacil.Text = Info.NumFoneFacil;
            txtSetor.Text = Info.CodSetor;
            txtQuadra.Text = Info.CodQuadra;
            txtLote.Text = Info.CodLote;
            txtNumCep.Text = Info.NumCep;
            ddlSituacao.SelectedIndex = ddlSituacao.Items.IndexOf(ddlSituacao.Items.FindByValue(Info.IndAtivo));
            txtNomLog.Text = Info.DscEndereco;
            txtCodLog.Text = Info.CodLogradouro;
            txtNumLog.Text = Info.NumLogradouro;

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
                    lblTitulo.Text = "Atualizar Local de Atendimento";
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
                    lblTitulo.Text = "Excluir Local de Atendimento";

                    txtNomEquipamento.Enabled = false;
                    txtComplemento.Enabled = false;
                    ddlBairro.Enabled = false;
                    txt0800.Enabled = false;
                    txtAtendimento.Enabled = false;
                    txtInfoCompl.Enabled = false;
                    txtLinkPortal.Enabled = false;
                    txtGuia.Enabled = false;
                    txtFoneFacil.Enabled = false;
                    txtNumCep.Enabled = false;
                    ddlSituacao.Enabled = false;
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
            txtNumCep.Text = string.Empty;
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
                txtNumCep.Text = CarregaCEP(txtCodLog.Text);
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
            Formatacao formatacao = new Formatacao();
            LocaisAtendimentoInfo Info = new LocaisAtendimentoInfo();
            if (Valida())
            {
                Info.ID = txtID.Text;
                Info.NomEquipamento = txtNomEquipamento.Text;
                Info.DscEndereco = txtNomLog.Text;
                Info.DscComplemento = txtComplemento.Text;
                Info.NomBairro = ddlBairro.SelectedItem.Text == "Selecione" ? "" : ddlBairro.SelectedItem.Text;
                Info.NumTelefone0800 = txt0800.Text;
                Info.DscHorarioAtendim = txtAtendimento.Text;
                Info.DscInformacaoCompl = txtInfoCompl.Text;
                Info.DscLinkPortalServCid = txtLinkPortal.Text;
                Info.DscLinkGuiaServ = txtGuia.Text;
                Info.NumFoneFacil = txtFoneFacil.Text;
                Info.NumNumero = txtNumLog.Text;
                Info.NumCep = txtNumCep.Text;
                Info.CodSetor = txtSetor.Text;
                Info.CodQuadra = txtQuadra.Text;
                Info.CodLote = txtLote.Text;
                Info.CodBairro = ddlBairro.SelectedValue;
                Info.IndAtivo = ddlSituacao.SelectedItem.Value;
                Info.CodLogradouro = txtCodLog.Text;
                Info.NumLogradouro = txtNumLog.Text;
                Info.DscLatitude = formatacao.FormataCoordenadas(txtLatitude.Text);
                Info.DscLongitude = formatacao.FormataCoordenadas(txtLongitude.Text);
                Info.TpoGeometria = hdfSelecao.Value;

                switch (txtTipo.Text)
                {
                    case "Adicionar":
                        new LocaisAtendimentoDAL().Incluir(Info);
                        ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                        "swalPadrao('Sucesso!', 'Inclusão efetuada com sucesso', 'success')", true);
                        break;
                    case "Atualizar":
                        new LocaisAtendimentoDAL().Alterar(Info);
                        ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                        "swalPadrao('Sucesso!', 'Alteração efetuada com sucesso', 'success')", true);
                        break;
                }

                LimparCampos();
                lblTitulo.Text = "Gerenciar Locais de Atendimento";
                divListar.Visible = true;
                divEditar.Visible = false;
                divMapa.Visible = false;
                divBotoesMapa.Visible = false;
                txtCodLog.Enabled = true;
                btnAlertRadio.Visible = true;
                CarregarGrid();
                ScriptManager.RegisterStartupScript(this, GetType(), "esconderLoading", "esconderLoading();", true);
            }

        }
        protected void btnMapa_Click(object sender, EventArgs e)
        {
            txtCodLog.Enabled = true;
            if (divMapa.Visible && divEditar.Visible)
            {
                divEditar.Visible = true;
                divMapa.Visible = false;
                divBotoesMapa.Visible = false;
                txtNomEquipamento.Enabled = true;
                txtComplemento.Enabled = true;
                ddlBairro.Enabled = true;
                txt0800.Enabled = true;
                txtAtendimento.Enabled = true;
                txtInfoCompl.Enabled = true;
                txtLinkPortal.Enabled = true;
                txtGuia.Enabled = true;
                txtFoneFacil.Enabled = true;
                txtNumCep.Enabled = true;
                ddlSituacao.Enabled = true;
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
                    txtNomEquipamento.Enabled = false;
                    txtComplemento.Enabled = false;
                    ddlBairro.Enabled = false;
                    txt0800.Enabled = false;
                    txtAtendimento.Enabled = false;
                    txtInfoCompl.Enabled = false;
                    txtLinkPortal.Enabled = false;
                    txtGuia.Enabled = false;
                    txtFoneFacil.Enabled = false;
                    txtNumCep.Enabled = false;
                    ddlSituacao.Enabled = false;
                    txtCodLog.Enabled = false;
                    txtNumLog.Enabled = false;
                    txtNomLog.Enabled = false;
                    txtLatitude.Enabled = false;
                    txtLongitude.Enabled = false;
                    btnAlertRadio.Visible = false;
                    btnConfirmar.Visible = true;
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
                    txtNomEquipamento.Enabled = false;
                    txtComplemento.Enabled = false;
                    ddlBairro.Enabled = false;
                    txt0800.Enabled = false;
                    txtAtendimento.Enabled = false;
                    txtInfoCompl.Enabled = false;
                    txtLinkPortal.Enabled = false;
                    txtGuia.Enabled = false;
                    txtFoneFacil.Enabled = false;
                    txtNumCep.Enabled = false;
                    ddlSituacao.Enabled = false;
                    txtCodLog.Enabled = false;
                    txtNumLog.Enabled = false;
                    txtNomLog.Enabled = false;
                    txtLatitude.Enabled = false;
                    txtLongitude.Enabled = false;
                    btnAlertRadio.Visible = false;
                    btnConfirmar.Visible = false;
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
            DataTable dt = new LocaisAtendimentoDAL().Listar();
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
        private string CarregaCEP(string pCodLog)
        {
            DataTable dtLograd = new WebServiceDAL().RetornaCEPLograd(Convert.ToInt32(pCodLog));
            if (dtLograd.Rows.Count > 0)
            {
                string numCEP = dtLograd.Rows[0]["NUM_CEP"].ToString();
                return numCEP;
            }
            else
            {
                ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                "swalPadrao('Erro', 'Não foi possível encontrar o CEP deste logradouro.', 'error')", true);
            }
            return null;
        }
        private bool Valida()
        {
            Validacao validador = new Validacao();
            if (txtTipo.Text == "Atualizar")
            {
                if (!validador.ValidaTXT(this, txtID, "A identificação do registro (ID) deve ser informada")) return false;
            }

            if (!validador.ValidaTXT(this, txtNomEquipamento, "O nome do Ponto deve ser informado.")) return false;
            if (!validador.ValidaTXT(this, txtAtendimento, "O funcionamento deve ser informado.")) return false;
            if (!validador.ValidaTXT(this, txtNumCep, "O CEP deve ser informado.")) return false;

            if (hdfSelecao.Value == "LogNum")
            {
                if (!validador.ValidaTXT(this, txtNomLog, "O nome do Logradouro deve ser informado.")) return false;
                if (!validador.ValidaTXT(this, txtNumLog, "O número do Logradouro deve ser informado.")) return false;
                if (!validador.ValidaDDL(this, ddlBairro, "O nome do Bairro deve ser informado.")) return false;
                if (!validador.ValidaTXT(this, txtCodLog, "O nome do Logradouro deve ser selecionado pela lista.")) { txtNomLog.Text = string.Empty; return false; }
                string[] logradouroItems = GetCompletionLogradouro(txtNomLog.Text, 10, "contextKey");
                if (!logradouroItems.Any(item => item.Contains(txtNomLog.Text.ToUpper())))
                {
                    ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                    "swalPadrao('Atenção!', 'Nome de Logradouro não existe', 'warning')", true);
                    divMapa.Visible = false;
                    divBotoesMapa.Visible = false;
                    return false;
                }
            }
            else if (hdfSelecao.Value == "LatLong")
            {
                if (!validador.ValidaTXT(this, txtLatitude, "A Latitude deve ser informada.")) return false;
                if (!validador.ValidaTXT(this, txtLongitude, "A Longitude deve ser informado.")) return false;
            }
            return true;
        }
        private void Deletar()
        {
            ClientScript.RegisterClientScriptBlock(GetType(), "alert",
            "swalPadrao('Sucesso!', 'Exclusão Efetuada com sucesso', 'success')", true);
            new LocaisAtendimentoDAL().Deletar(txtID.Text);
            btnAcaoMapa.Text = "Excluir";
            lblTitulo.Text = "Gerenciar Locais de Atendimento";
            divListar.Visible = true;
            divEditar.Visible = false;
            divMapa.Visible = false;
            divBotoesMapa.Visible = false;
            CarregarGrid();
            ScriptManager.RegisterStartupScript(this, GetType(), "esconderLoading", "esconderLoading();", true);
        }
        private void LimparCampos()
        {
            txtNomEquipamento.Text = string.Empty;
            txtComplemento.Text = string.Empty;
            ddlBairro.SelectedIndex = -1;
            txt0800.Text = string.Empty;
            txtAtendimento.Text = string.Empty;
            txtInfoCompl.Text = string.Empty;
            txtLinkPortal.Text = string.Empty;
            txtGuia.Text = string.Empty;
            txtFoneFacil.Text = string.Empty;
            ddlSituacao.SelectedIndex = -1;
            txtCodLog.Text = string.Empty;
            txtNumLog.Text = string.Empty;
            txtNomLog.Text = string.Empty;
            txtLatitude.Text = "-23,";
            txtLongitude.Text = "-46,";
            txtSetor.Text = string.Empty;
            txtQuadra.Text = string.Empty;
            txtLote.Text = string.Empty;
            txtNumCep.Text = string.Empty;
            txtNomEquipamento.Enabled = true;
            txtComplemento.Enabled = true;
            ddlBairro.Enabled = true;
            txt0800.Enabled = true;
            txtAtendimento.Enabled = true;
            txtInfoCompl.Enabled = true;
            txtLinkPortal.Enabled = true;
            txtGuia.Enabled = true;
            txtFoneFacil.Enabled = true;
            ddlSituacao.Enabled = true;
            txtCodLog.Enabled = true;
            txtNumCep.Enabled = true;
            txtNumLog.Enabled = true;
            txtNomLog.Enabled = true;
            txtLatitude.Enabled = true;
            txtLongitude.Enabled = true;
            ddlBairro.Items.Clear();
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
                latitude = formatacao.FormataCoordenadas(txtLatitude.Text);
                longitude = formatacao.FormataCoordenadas(txtLongitude.Text);
            }

        }
        private void NaoDeletou()
        {
            ClientScript.RegisterClientScriptBlock(GetType(), "alert",
            "swalPadrao('Cancelado', 'Seu item está seguro :)', 'info');", true);
            lblTitulo.Text = "Gerenciar Locais de Atendimento";
            divListar.Visible = true;
            divEditar.Visible = false;
            divMapa.Visible = false;
            divBotoesMapa.Visible = false;
            CarregarGrid();
            ScriptManager.RegisterStartupScript(this, GetType(), "esconderLoading", "esconderLoading();", true);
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
    }
}