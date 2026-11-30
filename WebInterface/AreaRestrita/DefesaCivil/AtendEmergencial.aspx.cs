using PortalSiga.Model.AreaRestrita.DefesaCivil;
using PortalSiga.OracleDAL.AreaRestrita;
using PortalSiga.OracleDAL.AreaRestrita.Consultas;
using PortalSiga.OracleDAL.AreaRestrita.DefesaCivil;
using System;
using System.Collections.Generic;
using System.Data;
using System.Web.UI;
using PortalSiga.WebControls;
using System.Linq;

namespace WebInterface.AreaRestrita.DefesaCivil
{
    public partial class AtendEmergencial : PageBase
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
                lblTitulo.Text = "Gerenciar Atendimentos";
                CarregarGrid();
                divListar.Visible = true;
                divEditar.Visible = false;
                divMapa.Visible = false;
                divBotoes.Visible = false;
                ScriptManager.RegisterStartupScript(this, GetType(), "esconderLoading", "esconderLoading();", true);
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

            EmergencialInfo Info = new EmergencialDAL().Selecionar(txtID.Text);
            txtNomAtendimento.Text = Info.NomAtendimento;
            txtNumAtendimento.Text = Info.NumTelefone;
            txtSetor.Text = Info.CodSetor;
            txtQuadra.Text = Info.CodQuadra;
            txtLote.Text = Info.CodLote;
            txtCodLog.Text = Info.CodLogradouro;
            txtNumLog.Text = Info.NumLogradouro;
            txtNomLog.Text = Info.NomLogradouro;
            txtDscFuncionamento.Text = Info.DscFuncionamento;
            txtSite.Text = Info.DscSite;
            txtLatitude.Text = string.IsNullOrWhiteSpace(Info.DscLatitude) ? "-23," : Info.DscLatitude;
            txtLongitude.Text = string.IsNullOrWhiteSpace(Info.DscLongitude) ? "-46," : Info.DscLongitude;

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
                    btnAcao.Text = "Ver Mapa";
                    btnAcaoMapa.Text = "Excluir";
                    lblTitulo.Text = "Excluir";
                    btnAcaoMapa.Visible = false;
                    btnMapa.Visible = false;
                    btnAlertRadio.Visible = true;
                    txtNomAtendimento.Enabled = false;
                    txtNumAtendimento.Enabled = false;
                    txtDscFuncionamento.Enabled = false;
                    txtSite.Enabled = false;
                    txtCodLog.Enabled = false;
                    txtNumLog.Enabled = false;
                    txtNomLog.Enabled = false;
                    txtLatitude.Enabled = false;
                    txtLongitude.Enabled = false;
                    ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                           "swalPadrao('Atenção!', 'Verifique os Dados Antes de Prosseguir', 'warning')", true);
                    break;
            }
            ScriptManager.RegisterStartupScript(this, GetType(), "esconderLoading", "esconderLoading();", true);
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
                        txtNomAtendimento.Enabled = false;
                        txtNumAtendimento.Enabled = false;
                        txtNumLog.Enabled = false;
                        txtCodLog.Enabled = false;
                        txtDscFuncionamento.Enabled = false;
                        txtSite.Enabled = false;
                        txtLatitude.Enabled = false;
                        txtLongitude.Enabled = false;
                    }
                    else
                    {
                        txtNomAtendimento.Enabled = true;
                        txtNumAtendimento.Enabled = true;
                        txtNumLog.Enabled = true;
                        txtCodLog.Enabled = true;
                        txtDscFuncionamento.Enabled = true;
                        txtSite.Enabled = true;
                        txtLatitude.Enabled = true;
                        txtLongitude.Enabled = true;
                    }
                }
                else
                {
                    lblTitulo.Text = "Gerenciar Atendimentos";
                    divEditar.Visible = false;
                    divListar.Visible = true;
                    divMapa.Visible = false;
                    divBotoes.Visible = false;
                    btnAlertRadio.Visible = false;
                }
            }
        }
        protected void btnMapa_Click(object sender, EventArgs e)
        {
            ScriptManager.RegisterStartupScript(this, GetType(), "esconderLoading", "esconderLoading();", true);
            txtNomLog.Enabled = true;
            if (divMapa.Visible && divEditar.Visible)
            {
                divEditar.Visible = true;
                divMapa.Visible = false;
                divBotoes.Visible = false;
                txtNomAtendimento.Enabled = true;
                txtNumAtendimento.Enabled = true;
                txtNomLog.Enabled = true;
                txtNumLog.Enabled = true;
                txtDscFuncionamento.Enabled = true;
                txtSite.Enabled = true;
                txtLatitude.Enabled = true;
                txtLongitude.Enabled = true;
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
                    txtLatitude.Text = latitude;
                    txtLongitude.Text = longitude;
                    txtNomAtendimento.Enabled = false;
                    txtNumAtendimento.Enabled = false;
                    txtNomLog.Enabled = false;
                    txtNumLog.Enabled = false;
                    txtDscFuncionamento.Enabled = false;
                    txtSite.Enabled = false;
                    txtLatitude.Enabled = false;
                    txtLongitude.Enabled = false;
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
                    LatLong();
                    txtLatitude.Text = latitude;
                    txtLongitude.Text = longitude;
                    txtNomAtendimento.Enabled = false;
                    txtNumAtendimento.Enabled = false;
                    txtNomLog.Enabled = false;
                    txtNumLog.Enabled = false;
                    txtDscFuncionamento.Enabled = false;
                    txtSite.Enabled = false;
                    txtLatitude.Enabled = false;
                    txtLongitude.Enabled = false;
                    btnAlertRadio.Visible = false;
                    btnConfirmar.Visible = false;
                    btnExcluir.Visible = false;
                    descerpag(1000);
                }
            }
            ScriptManager.RegisterStartupScript(this, GetType(), "esconderLoading", "esconderLoading();", true);
        }
        protected void btnAcao_Click(object sender, EventArgs e)
        {
            Formatacao formatacao = new Formatacao();
            ScriptManager.RegisterStartupScript(this, GetType(), "esconderLoading", "esconderLoading();", true);
            EmergencialInfo Info = new EmergencialInfo();
            Info.NomAtendimento = txtNomAtendimento.Text;
            Info.NumTelefone = txtNumAtendimento.Text;
            Info.Id = txtID.Text;
            Info.CodLogradouro = txtCodLog.Text;
            Info.NumLogradouro = txtNumLog.Text;
            Info.DscFuncionamento = txtDscFuncionamento.Text;
            Info.DscSite = txtSite.Text;
            Info.CodSetor = txtSetor.Text;
            Info.CodQuadra = txtQuadra.Text;
            Info.CodLote = txtLote.Text;
            Info.NomLogradouro = txtNomLog.Text;
            Info.DscLatitude = formatacao.FormataCoordenadas(txtLatitude.Text);
            Info.DscLongitude = formatacao.FormataCoordenadas(txtLongitude.Text);
            Info.TpoGeometria = hdfSelecao.Value;

            switch (txtTipo.Text)
            {
                case "adicionar":
                    if (Valida())
                    {
                        new EmergencialDAL().Incluir(Info);
                        ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                        "swalPadrao('Sucesso!', 'Inclusão efetuada com sucesso', 'success')", true);
                    }
                    break;
                case "editar":
                    if (Valida())
                    {
                        new EmergencialDAL().Alterar(Info);
                        ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                        "swalPadrao('Sucesso!', 'Alteração efetuada com sucesso', 'success')", true);
                        btnAcaoMapa.Text = "Atualizar";
                    }
                    break;
            }
            LimparCampos();
            CarregarGrid();
            lblTitulo.Text = "Gerenciar Atendimentos";
            divListar.Visible = true;
            divEditar.Visible = false;
            divMapa.Visible = false;
            divBotoes.Visible = false;
            txtNomLog.Enabled = true;
            btnAlertRadio.Visible = true;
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
            txtLatitude.Text = "-23,";
            txtLongitude.Text = "-46,";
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
            if (txtNumLog.Text != "")
            {
                SQL();
            }
            descerpag(1000);
        }
        protected void txtNumLog_TextChanged(object sender, EventArgs e)
        {
            if (txtCodLog.Text != "")
            {
                SQL();
            }
            descerpag(1000);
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
        private void Deletar()
        {
            ClientScript.RegisterClientScriptBlock(GetType(), "alert",
            "swalPadrao('Sucesso!', 'Exclusão Efetuada com sucesso', 'success')", true);
            new EmergencialDAL().Deletar(txtID.Text);
            btnAcaoMapa.Text = "Excluir";
            lblTitulo.Text = "Gerenciar Atendimentos";
            divListar.Visible = true;
            divEditar.Visible = false;
            divMapa.Visible = false;
            divBotoes.Visible = false;
            btnAcao.Visible = true;
            //btnAlertRadio.Visible = true;
            CarregarGrid();
            LimparCampos();
            ScriptManager.RegisterStartupScript(this, GetType(), "esconderLoading", "esconderLoading();", true);
        }
        private void NaoDeletou()
        {
            ClientScript.RegisterClientScriptBlock(GetType(), "alert",
            "swalPadrao('Cancelado', 'Seu item está seguro :)', 'info');", true);
            lblTitulo.Text = "Gerenciar Atendimentos";
            divListar.Visible = true;
            divEditar.Visible = false;
            divMapa.Visible = false;
            divBotoes.Visible = false;
            txtNomLog.Enabled = true;
            CarregarGrid();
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
        private void LimparCampos()
        {
            txtID.Text = string.Empty;
            txtNomAtendimento.Text = string.Empty;
            txtNumAtendimento.Text = string.Empty;
            txtNomLog.Text = string.Empty;
            txtNumLog.Text = string.Empty;
            txtCodLog.Text = string.Empty;
            txtSetor.Text = string.Empty;
            txtQuadra.Text = string.Empty;
            txtLote.Text = string.Empty;
            txtDscFuncionamento.Text = string.Empty;
            txtSite.Text = string.Empty;
            txtLatitude.Text = "-23,";
            txtLongitude.Text = "-46,";
            txtNomAtendimento.Enabled = true;
            txtNumAtendimento.Enabled = true;
            txtNumLog.Enabled = true;
            txtCodLog.Enabled = true;
            txtNomLog.Enabled = true;
            txtDscFuncionamento.Enabled = true;
            txtSite.Enabled = true;
            btnAcao.Enabled = true;
            txtLatitude.Enabled = true;
            txtLongitude.Enabled = true;
        }
        private bool Valida()
        {
            Validacao validador = new Validacao();
            if (txtTipo.Text == "editar")
                if (!validador.ValidaTXT(this, txtID, "A identificação do registro (ID) deve ser informada.")) return false;

            if (!validador.ValidaTXT(this, txtNomAtendimento, "O nome do local de atendimento deve ser informado.")) return false;
            if (!validador.ValidaTXT(this, txtNumAtendimento, "O telefone do local de atendimento deve ser informado.")) return false;
            if (!validador.ValidaTXT(this, txtDscFuncionamento, "As informações de funcionamento devem ser informadas.")) return false;
            if (!validador.ValidaTXT(this, txtSite, "O site do local de atendimento deve ser informado.")) return false;

            if (hdfSelecao.Value == "LogNum")
            {
                if (!validador.ValidaTXT(this, txtNomLog, "O nome do logradouro deve ser informado.")) return false;
                if (!validador.ValidaTXT(this, txtNumLog, "O número do logradouro deve ser informado.")) return false;
                if (!validador.ValidaTXT(this, txtCodLog, "O nome do logradouro deve ser selecionado pela lista.")) return false;
            }
            if (!validador.ValidaTXT(this, txtSetor, "O setor deve ser informado.")) return false;
            if (!validador.ValidaTXT(this, txtQuadra, "A quadra deve ser informada.")) return false;
            if (!validador.ValidaTXT(this, txtLote, "O lote deve ser informado.")) return false;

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
            DataTable dt = new EmergencialDAL().Listar();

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
    }
}