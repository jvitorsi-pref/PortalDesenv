using PortalSiga.Model.AreaRestrita.Seguranca;
using PortalSiga.OracleDAL.AreaRestrita;
using PortalSiga.OracleDAL.AreaRestrita.Consultas;
using PortalSiga.OracleDAL.AreaRestrita.Seguranca;
using PortalSiga.WebControls;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace WebInterface.AreaRestrita.Seguranca.PolMilitar
{
    public partial class Batalhao : PageBase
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
                CarregarCombo();
                divListar.Visible = true;
                divEditar.Visible = false;
                divMapa.Visible = false;
                divBotoesMapa.Visible = false;
                lblTitulo.Text = "Gerenciar Batalhão";
                ScriptManager.RegisterStartupScript(this, GetType(), "esconderLoading", "esconderLoading();", true);
            }
        }
        protected void BotaoVoltar_Click(object sender, EventArgs e)
        {
            if (divListar.Visible)
            {
                Response.Redirect("~/AreaRestrita/Seguranca/MenuPoliciaMilitar.aspx");
                LimparCampos();
            }

            else if (divEditar.Visible)
            {
                if (divMapa.Visible)
                {
                    if (txtTipo.Text == "Deletar")
                    {
                        divListar.Visible = true;
                        lblTitulo.Text = "Gerenciar Batalhão";
                        divEditar.Visible = false;
                        divMapa.Visible = false;
                        divBotoesMapa.Visible = false;

                        txtNomEquipamento.Enabled = false;
                        txtTelefone.Enabled = false;
                        txtFuncionamento.Enabled = false;
                        txtSite.Enabled = false;
                        ddlBairro.Enabled = false;
                        ddlComando.Enabled = false;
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

                        txtNomEquipamento.Enabled = true;
                        txtTelefone.Enabled = true;
                        txtFuncionamento.Enabled = true;
                        txtSite.Enabled = true;
                        ddlBairro.Enabled = true;
                        ddlComando.Enabled = true;
                        txtNomLog.Enabled = true;
                        txtNumLog.Enabled = true;
                        txtLatitude.Enabled = true;
                        txtLongitude.Enabled = false;
                        
                        btnAlertRadio.Visible = true;
                    };


                }
                else
                {
                    LimparCampos();
                    divListar.Visible = true;
                    lblTitulo.Text = "Gerenciar  Batalhão";
                    divEditar.Visible = false;

                }
            }
        }
        protected void btnAdicionar_Click(object sender, EventArgs e)
        {
            txtTipo.Text = "Adicionar";
            btnAcaoMapa.Text = "Adicionar";
            lblTitulo.Text = "Adicionar Novo Batalhão";
            divListar.Visible = false;
            divEditar.Visible = true;
            divMapa.Visible = false;
            divBotoesMapa.Visible = false;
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
            BatalhaoInfo Info = new BatalhaoDAL().Selecionar(txtID.Text);
            if (Info.CodLogradouro != "")
            {
                CarregarBairros(Info.CodLogradouro);
            }
            txtNomEquipamento.Text = Info.NomPosto;
            txtComandante.Text = Info.NomComandante;
            txtNomLog.Text = Info.NomLogradouro;
            ddlComando.SelectedIndex = ddlComando.Items.IndexOf(ddlComando.Items.FindByValue(Info.IdComando));
            ddlBairro.SelectedValue = Info.CodBairro;
            txtTelefone.Text = Info.NumTelefone;
            txtFuncionamento.Text = Info.DscFuncionamento;
            txtSite.Text = Info.DscSite;
            txtNumLog.Text = Info.NumLogradouro;
            txtSetor.Text = Info.CodSetor;
            txtQuadra.Text = Info.CodQuadra;
            txtLote.Text = Info.CodLote;
            txtCodLog.Text = Info.CodLogradouro;
            if (Info.Latitude == "")
            {
                txtLatitude.Text = "-23,";
            }
            else
            {
                txtLatitude.Text = Info.Latitude;
            }
            if (Info.Longitude == "")
            {
                txtLongitude.Text = "-46,";
            }
            else
            {
                txtLongitude.Text = Info.Longitude;
            }

            switch (hfAcao1.Value)
            {
                case "editar":
                    txtTipo.Text = "Atualizar";
                    btnAcaoMapa.Text = "Atualizar";
                    lblTitulo.Text = "Atualizar Batalhão";
                    btnMapa.Visible = true;
                    btnAcaoMapa.Visible = true;
                    break;
                case "excluir":
                    ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                       "swalPadrao('Atenção!', 'Verifique os Dados Antes de Prosseguir', 'warning')", true);
                    txtTipo.Text = "Deletar";
                    btnAcaoMapa.Text = "Excluir";
                    lblTitulo.Text = "Excluir Batalhão";
                    btnAcaoMapa.Visible = false;
                    btnMapa.Visible = false;

                    txtNomEquipamento.Enabled = false;
                    txtComandante.Enabled = false;
                    txtNomLog.Enabled = false;
                    ddlComando.Enabled = false;
                    ddlBairro.Enabled = false;
                    txtTelefone.Enabled = false;
                    txtSite.Enabled = false;
                    txtFuncionamento.Enabled = false;
                    txtNumLog.Enabled = false;
                    txtCodLog.Enabled = false;
                    txtLatitude.Enabled = false;
                    txtLongitude.Enabled = false;
                    break;
            }

            btnAlertRadio.Visible = true;
            ScriptManager.RegisterStartupScript(this, GetType(), "esconderLoading", "esconderLoading();", true);
        }
        protected void btnAcao_Click(object sender, EventArgs e)
        {
            Formatacao formatacao = new Formatacao();
            BatalhaoInfo Info = new BatalhaoInfo();

            if (Valida())
            {
                Info.ID = txtID.Text;
                Info.NomPosto = txtNomEquipamento.Text;
                Info.NomComandante = txtComandante.Text;
                Info.IdComando = ddlComando.SelectedValue;
                Info.NumTelefone = txtTelefone.Text;
                Info.DscFuncionamento = txtFuncionamento.Text;
                Info.DscSite = txtSite.Text;
                Info.NumLogradouro = txtNumLog.Text;
                Info.CodBairro = ddlBairro.SelectedValue;
                Info.CodSetor = txtSetor.Text;
                Info.CodQuadra = txtQuadra.Text;
                Info.CodLote = txtLote.Text;
                Info.CodLogradouro = txtCodLog.Text;
                Info.Latitude = formatacao.FormataCoordenadas(txtLatitude.Text);
                Info.Longitude = formatacao.FormataCoordenadas(txtLongitude.Text);
                Info.TipoGeometria = hdfSelecao.Value;

                switch (txtTipo.Text)
                {
                    case "Adicionar":
                        btnAcaoMapa.Text = "Adicionar";
                        new BatalhaoDAL().Incluir(Info);
                        ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                        "swalPadrao('Sucesso!', 'Inclusão efetuada com sucesso', 'success')", true);
                        break;
                    case "Atualizar":
                        btnAcaoMapa.Text = "Atualizar";
                        Info.TipoGeometria = hdfSelecao.Value;
                        new BatalhaoDAL().Alterar(Info);
                        ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                        "swalPadrao('Sucesso!', 'Alteração efetuada com sucesso', 'success')", true);
                        break;
                }

                LimparCampos();
                lblTitulo.Text = "Gerenciar  Batalhão";
                divListar.Visible = true;
                divEditar.Visible = false;
                divMapa.Visible = false;
                divBotoesMapa.Visible = false;
                txtNomLog.Enabled = true;
                btnAlertRadio.Visible = true;
                CarregarGrid();
                ScriptManager.RegisterStartupScript(this, GetType(), "esconderLoading", "esconderLoading();", true);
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
        protected void btnMapa_Click(object sender, EventArgs e)
        {
            txtNomLog.Enabled = true;
            if (divMapa.Visible && divEditar.Visible)
            {
                divEditar.Visible = true;
                divMapa.Visible = false;
                divBotoesMapa.Visible = false;

                txtNomEquipamento.Enabled = true;
                txtComandante.Enabled = true;
                txtNomLog.Enabled = true;
                ddlBairro.Enabled = true;
                ddlComando.Enabled = true;
                txtTelefone.Enabled = true;
                txtSite.Enabled = true;
                txtFuncionamento.Enabled = true;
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
                    //Valida();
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
                    txtComandante.Enabled = false;
                    txtNomLog.Enabled = false;
                    ddlBairro.Enabled = false;
                    ddlComando.Enabled = false;
                    txtTelefone.Enabled = false;
                    txtSite.Enabled = false;
                    txtFuncionamento.Enabled = false;
                    txtNumLog.Enabled = false;
                    txtLatitude.Enabled = false;
                    txtLongitude.Enabled = false;
                    
                    btnAlertRadio.Visible = false;
                    btnConfirmar.Visible = true;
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
                    txtNomEquipamento.Enabled = false;
                    txtComandante.Enabled = false;
                    txtNomLog.Enabled = false;
                    ddlBairro.Enabled = false;
                    ddlComando.Enabled = false;
                    txtTelefone.Enabled = false;
                    txtSite.Enabled = false;
                    txtFuncionamento.Enabled = false;
                    txtNumLog.Enabled = false;
                    txtLatitude.Enabled = false;
                    txtLongitude.Enabled = false;
                    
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
        private void NaoDeletou()
        {
            ClientScript.RegisterClientScriptBlock(GetType(), "alert",
            "swalPadrao('Cancelado', 'Seu item está seguro :)', 'info');", true);
            lblTitulo.Text = "Gerenciar  Batalhão";
            divListar.Visible = true;
            divEditar.Visible = false;
            divMapa.Visible = false;
            divBotoesMapa.Visible = false;
            txtNomLog.Enabled = true;
            CarregarGrid();
            CarregarCombo();
            ScriptManager.RegisterStartupScript(this, GetType(), "esconderLoading", "esconderLoading();", true);

        }
        private void Deletar()
        {
            ClientScript.RegisterClientScriptBlock(GetType(), "alert",
            "swalPadrao('Sucesso!', 'Exclusão Efetuada com sucesso', 'success')", true);
            new BatalhaoDAL().Deletar(txtID.Text);
            btnAcaoMapa.Text = "Excluir";
            lblTitulo.Text = "Gerenciar Batalhão";
            divListar.Visible = true;
            divEditar.Visible = false;
            divMapa.Visible = false;
            divBotoesMapa.Visible = false;
            txtNomLog.Enabled = true;
            CarregarGrid();
            CarregarCombo();
            ScriptManager.RegisterStartupScript(this, GetType(), "esconderLoading", "esconderLoading();", true);

        }
        private void CarregarGrid()
        {
            DataTable dt = new BatalhaoDAL().Listar();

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
        private void CarregarCombo()
        {
            DataTable dt1 = new BatalhaoDAL().ComboComando();
            ddlComando.DataSource = dt1;
            ddlComando.DataBind();
            ddlComando.Items.Insert(0, new ListItem("Selecione", ""));

        }
        public void descerpag(int n)
        {
            ScriptManager.RegisterStartupScript(this, GetType(), "scrollDown", $"window.scrollBy(0,{n});", true);
        }
        private void LimparCampos()
        {
            txtID.Text = string.Empty;
            txtNomEquipamento.Text = string.Empty;
            txtComandante.Text = string.Empty;
            txtNomLog.Text = string.Empty;
            ddlBairro.SelectedIndex = -1;
            txtTelefone.Text = string.Empty;
            txtSite.Text = string.Empty;
            txtFuncionamento.Text = string.Empty;
            txtNumLog.Text = string.Empty;
            txtLatitude.Text = "-23,";
            txtLongitude.Text = "-46,";
            ddlComando.SelectedIndex = -1;
            txtSetor.Text = string.Empty;
            txtQuadra.Text = string.Empty;
            txtLote.Text = string.Empty;

            txtNomEquipamento.Enabled = true;
            txtComandante.Enabled = true;
            txtNomLog.Enabled = true;
            ddlBairro.Enabled = true;
            ddlComando.Enabled = true;
            txtTelefone.Enabled = true;
            txtSite.Enabled = true;
            txtFuncionamento.Enabled = true;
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

            if (!validador.ValidaTXT(this, txtNomEquipamento, "O nome do batalhão deve ser informado.")) return false;
            if (!validador.ValidaTXT(this, txtComandante, "O nome do comandante deve ser informado.")) return false;
            if (!validador.ValidaDDL(this, ddlComando, "O nome do comando deve ser informado.")) return false;
            if (!validador.ValidaTXT(this, txtFuncionamento, "O funcionamento deve ser informado.")) return false;
            if (!validador.ValidaTXT(this, txtTelefone, "O número de telefone.")) return false;
            if (!validador.ValidaTXT(this, txtSite, "O site deve ser informado.")) return false;

            if (hdfSelecao.Value == "LogNum")
            {
                if (!validador.ValidaTXT(this, txtNomLog, "O nome do Logradouro deve ser informado.")) return false;
                if (!validador.ValidaTXT(this, txtCodLog, "O nome do Logradouro deve ser selecionado pela lista.")) return false;
                if (!validador.ValidaTXT(this, txtNumLog, "O número do Logradouro deve ser informado.")) return false;
                if (!validador.ValidaDDL(this, ddlBairro, "O bairro deve ser informado.")) return false;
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
                if (!validador.ValidaTXT(this, txtLatitude, "A latitude deve ser informada.")) return false;
                if (!validador.ValidaTXT(this, txtLongitude, "A longitude deve ser informado.")) return false;
            }
            return true;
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