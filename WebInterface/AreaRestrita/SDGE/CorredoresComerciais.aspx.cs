using Oracle.ManagedDataAccess.Client;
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
    public partial class CorredoresComerciais : PageBase
    {
        protected string latitude;
        protected string longitude;

        protected void Page_Load(object sender, EventArgs e)
        {
            // Define qual permissão é necessária para acessar essa página
            PermissaoNecessaria = "SDGECorredoresComerciais";
            //Botão Voltar
            BotaoVoltar.Click += BotaoVoltar_Click;

            if (!IsPostBack)
            {
                CarregarGrid();
                divListar.Visible = true;
                divEditar.Visible = false;
                divMapa.Visible = false;
                divBotoesMapa.Visible = false;
                lblTitulo.Text = "Gerenciar Corredores Comerciais";
                ScriptManager.RegisterStartupScript(this, GetType(), "esconderLoading", "esconderLoading();", true);
            }
        }
        protected void BotaoVoltar_Click(object sender, EventArgs e)
        {
            if (divListar.Visible)
            {
                Response.Redirect("~/AreaRestrita/MenuDesenvGerEmprego.aspx");
                LimparCampos();
            }

            else if (divEditar.Visible)
            {
                if (divMapa.Visible)
                {
                    if (txtTipo.Text == "Deletar")
                    {
                        divListar.Visible = true;
                        lblTitulo.Text = "Gerenciar Corredores Comerciais";
                        divEditar.Visible = false;
                        divMapa.Visible = false;
                        divBotoesMapa.Visible = false;

                        txtNomComercio.Enabled = false;
                        ddlCorComercial.Enabled = false;
                        txtEdificacao.Enabled = false;
                        ddlAtividade.Enabled = false;
                        txtSegmento.Enabled = false;
                        ddlSegGeral.Enabled = false;
                        txtResponsavel.Enabled = false;
                        txtTelefone.Enabled = false;
                        txtEmail.Enabled = false;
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

                        txtNomComercio.Enabled = true;
                        ddlCorComercial.Enabled = true;
                        txtEdificacao.Enabled = true;
                        ddlAtividade.Enabled = true;
                        txtSegmento.Enabled = true;
                        ddlSegGeral.Enabled = true;
                        txtResponsavel.Enabled = true;
                        txtTelefone.Enabled = true;
                        txtEmail.Enabled = true;
                        txtNomLog.Enabled = true;
                        txtNumLog.Enabled = true;
                        txtLatitude.Enabled = true;
                        txtLongitude.Enabled = true;
                        
                        btnAlertRadio.Visible = true;
                    };


                }
                else
                {
                    LimparCampos();
                    divListar.Visible = true;
                    lblTitulo.Text = "Gerenciar Corredores Comerciais";
                    divEditar.Visible = false;

                }
            }
        }
        protected void btnAdicionar_Click(object sender, EventArgs e)
        {
            CarregarCombo();
            txtTipo.Text = "Adicionar";
            divListar.Visible = false;
            divEditar.Visible = true;
            divMapa.Visible = false;
            divBotoesMapa.Visible = false;
            btnAcaoMapa.Text = "Adicionar";
            lblTitulo.Text = "Adicionar Corredores Comerciais";
            btnAlertRadio.Visible = true;
            txtLatitude.Text = "-23,";
            txtLongitude.Text = "-46,";
        }
        protected void btnTabelaDados1_Click(object sender, EventArgs e)
        {
            LimparCampos();
            CarregarCombo();
            divListar.Visible = false;
            divEditar.Visible = true;
            divMapa.Visible = false;
            divBotoesMapa.Visible = false;
            txtID.Text = hfIdRegistro1.Value;
            CorredoresComerciaisInfo Info = new CorredoresComerciaisDAL().Selecionar(txtID.Text);
            txtNomComercio.Text = Info.NomComercio;
            txtNomLog.Text = Info.NomLogradouro;
            txtEdificacao.Text = Info.DscEdificacao;
            ddlAtividade.SelectedValue = Info.DscAtividade;
            txtSegmento.Text = Info.DscSegmento;
            ddlSegGeral.SelectedValue = Info.DscSegmentoGeral;
            txtResponsavel.Text = Info.NomResponsavel;
            txtTelefone.Text = Info.DscTelefone;
            txtEmail.Text = Info.DscEmail;
            ddlCorComercial.SelectedIndex = ddlCorComercial.Items.IndexOf(ddlCorComercial.Items.FindByText(Info.IdCorredor));
            txtCodLog.Text = Info.CodLogradouro;
            txtNumLog.Text = Info.NumLogradouro;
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

            btnAlertRadio.Visible = true;

            switch (hfAcao1.Value)
            {
                case "editar":
                    txtTipo.Text = "Atualizar";
                    btnAcaoMapa.Text = "Atualizar";
                    lblTitulo.Text = "Atualizar Corredores Comerciais";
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
                    lblTitulo.Text = "Excluir Corredores Comerciais";

                    txtNomComercio.Enabled = false;
                    ddlCorComercial.Enabled = false;
                    txtEdificacao.Enabled = false;
                    ddlAtividade.Enabled = false;
                    txtSegmento.Enabled = false;
                    ddlSegGeral.Enabled = false;
                    txtResponsavel.Enabled = false;
                    txtTelefone.Enabled = false;
                    txtEmail.Enabled = false;
                    txtNomLog.Enabled = false;
                    txtNumLog.Enabled = false;
                    txtLatitude.Enabled = false;
                    txtLongitude.Enabled = false;
                    break;
            }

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
        protected void txtNomLog_TextChanged(object sender, EventArgs e)
        {
            txtCodLog.Text = string.Empty;
            txtNumLog.Text = string.Empty;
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
            descerpag(1000);
            ScriptManager.RegisterStartupScript(this, GetType(), "esconderLoading", "esconderLoading();", true);
        }
        protected void btnAcao_Click(object sender, EventArgs e)
        {
            if (!Valida()) return;
            Formatacao formatacao = new Formatacao();
            CorredoresComerciaisInfo Info = new CorredoresComerciaisInfo();
            Info.Id = txtID.Text;
            Info.NomComercio = txtNomComercio.Text;
            Info.DscEndereco = txtNomLog.Text + ", " + txtNumLog.Text;
            Info.DscEdificacao = txtEdificacao.Text;
            Info.DscAtividade = ddlAtividade.SelectedValue;
            Info.DscSegmento = txtSegmento.Text;
            Info.DscSegmentoGeral = ddlSegGeral.SelectedItem.Value;
            Info.NomResponsavel = txtResponsavel.Text;
            Info.DscTelefone = txtTelefone.Text;
            Info.DscEmail = txtEmail.Text;
            Info.IdCorredor = ddlCorComercial.SelectedItem.Value;
            Info.CodLogradouro = txtCodLog.Text;
            Info.NumLogradouro = txtNumLog.Text;
            Info.Latitude = formatacao.FormataCoordenadas(txtLatitude.Text);
            Info.Longitude = formatacao.FormataCoordenadas(txtLongitude.Text);
            Info.TipoGeometria = hdfSelecao.Value;

            switch (txtTipo.Text)
            {
                case "Adicionar":
                        btnAcaoMapa.Text = "Adicionar";
                        new CorredoresComerciaisDAL().Incluir(Info);
                        ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                        "swalPadrao('Sucesso!', 'Inclusão efetuada com sucesso', 'success')", true);
                    break;
                case "Atualizar":
                        btnAcaoMapa.Text = "Atualizar";
                        new CorredoresComerciaisDAL().Alterar(Info);
                        ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                        "swalPadrao('Sucesso!', 'Alteração efetuada com sucesso', 'success')", true);
                    break;
            }

            LimparCampos();
            lblTitulo.Text = "Gerenciar Corredores Comerciais";
            divListar.Visible = true;
            divEditar.Visible = false;
            divMapa.Visible = false;
            divBotoesMapa.Visible = false;
            txtNomLog.Enabled = true;
            btnAlertRadio.Visible = true;
            CarregarGrid();
            ScriptManager.RegisterStartupScript(this, GetType(), "esconderLoading", "esconderLoading();", true);
            
        }
        protected void btnMapa_Click(object sender, EventArgs e)
        {
            ScriptManager.RegisterStartupScript(this, GetType(), "esconderLoading", "esconderLoading();", true);
            txtNomLog.Enabled = true;
            if (divMapa.Visible && divEditar.Visible)
            {
                divMapa.Visible = false;
                divBotoesMapa.Visible = false;
                txtNomComercio.Enabled = true;
                ddlCorComercial.Enabled = true;
                txtEdificacao.Enabled = true;
                ddlAtividade.Enabled = true;
                txtSegmento.Enabled = true;
                ddlSegGeral.Enabled = true;
                txtResponsavel.Enabled = true;
                txtTelefone.Enabled = true;
                txtEmail.Enabled = true;
                txtNomLog.Enabled = true;
                txtNumLog.Enabled = true;
                txtLatitude.Enabled = true;
                txtLongitude.Enabled = true;
                btnAcaoMapa.Visible = true;
                btnAlertRadio.Visible = true;
                hdfSelecao.Value = "";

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

                    txtNomComercio.Enabled = false;
                    ddlCorComercial.Enabled = false;
                    txtEdificacao.Enabled = false;
                    ddlAtividade.Enabled = false;
                    txtSegmento.Enabled = false;
                    ddlSegGeral.Enabled = false;
                    txtResponsavel.Enabled = false;
                    txtTelefone.Enabled = false;
                    txtEmail.Enabled = false;
                    txtNomLog.Enabled = false;
                    txtNumLog.Enabled = false;
                    txtLatitude.Enabled = false;
                    txtLongitude.Enabled = false;
                    
                    btnAlertRadio.Visible = false;
                    btnConfirmar.Visible = true;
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
                    divBotoesMapa.Visible = true;
                    btnAcaoMapa.Visible = true;
                    LatLong();
                    txtLatitude.Text = latitude;
                    txtLongitude.Text = longitude;
                    txtNomComercio.Enabled = false;
                    ddlCorComercial.Enabled = false;
                    txtEdificacao.Enabled = false;
                    ddlAtividade.Enabled = false;
                    txtSegmento.Enabled = false;
                    ddlSegGeral.Enabled = false;
                    txtResponsavel.Enabled = false;
                    txtTelefone.Enabled = false;
                    txtEmail.Enabled = false;
                    txtNomLog.Enabled = false;
                    txtNumLog.Enabled = false;
                    txtLatitude.Enabled = false;
                    txtLongitude.Enabled = false;
                    
                    btnAlertRadio.Visible = false;
                    btnConfirmar.Visible = false;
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
        private void CarregarGrid()
        {
            DataTable dt = new CorredoresComerciaisDAL().Listar();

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
            if (txtTipo.Text == "Atualizar")
            {
                if (!validador.ValidaTXT(this, txtID, "A identificação do registro (ID) deve ser informada.")) return false;
            }

            if (!validador.ValidaTXT(this, txtNomComercio, "O nome do Comércio deve ser informado.")) return false;
            if (!validador.ValidaDDL(this, ddlCorComercial, "O nome do Corredor deve ser informado.")) return false;
            if (!validador.ValidaDDL(this, ddlAtividade, "A atividade deve ser informada.")) return false;
            if (!validador.ValidaTXT(this, txtSegmento, "O segmento deve ser informada.")) return false;
            if (!validador.ValidaDDL(this, ddlSegGeral, "O segmento deve ser informada.")) return false;
            if (!validador.ValidaTXT(this, txtEdificacao, "A edificação deve ser informada.")) return false;

            if (!validador.ValidaTXT(this, txtResponsavel, "O responsável pelo comércio deve ser informado.")) return false;
            if (!validador.ValidaTXT(this, txtTelefone, "O número de telefone deve ser informado.")) return false;
            if (!validador.ValidaEMAIL(this, txtEmail, "O email deve ser informado corretamente.")) return false;

            if (hdfSelecao.Value == "LogNum")
            {
                if (!validador.ValidaTXT(this, txtNomLog, "O nome do Logradouro deve ser informado.")) return false;
                if (!validador.ValidaTXT(this, txtNumLog, "O número do Logradouro deve ser informado.")) return false;
                if (!validador.ValidaTXT(this, txtCodLog, "O nome do Logradouro deve ser selecionado pela lista.")) return false;
            }
            else if (hdfSelecao.Value == "LatLong")
            {
                if (!validador.ValidaTXT(this, txtLatitude, "A Latitude deve ser informada.")) return false;
                if (!validador.ValidaTXT(this, txtLongitude, "A Longitude deve ser informado.")) return false;

            }

            string[] logradouroItems = GetCompletionLogradouro(txtNomLog.Text, 10, "contextKey");
            if (!logradouroItems.Any(item => item.Contains(txtNomLog.Text.ToUpper())))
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
            new CorredoresComerciaisDAL().Deletar(txtID.Text);
            btnAcaoMapa.Text = "Excluir";
            lblTitulo.Text = "Gerenciar Corredores Comerciais";
            divListar.Visible = true;
            divEditar.Visible = false;
            divMapa.Visible = false;
            divBotoesMapa.Visible = false;
            txtNomLog.Enabled = true;
            CarregarGrid();
            ScriptManager.RegisterStartupScript(this, GetType(), "esconderLoading", "esconderLoading();", true);
        }
        private void LimparCampos()
        {
            txtNomComercio.Text = string.Empty;
            ddlCorComercial.SelectedIndex = -1;
            txtEdificacao.Text = string.Empty;
            ddlAtividade.SelectedIndex = -1;
            txtSegmento.Text = string.Empty;
            ddlSegGeral.SelectedIndex = -1;
            txtResponsavel.Text = string.Empty;
            txtTelefone.Text = string.Empty;
            txtEmail.Text = string.Empty;
            txtNomLog.Text = string.Empty;
            txtNumLog.Text = string.Empty;
            txtLatitude.Text = string.Empty;
            txtLongitude.Text = string.Empty;

            txtNomComercio.Enabled = true;
            ddlCorComercial.Enabled = true;
            txtEdificacao.Enabled = true;
            ddlAtividade.Enabled = true;
            txtSegmento.Enabled = true;
            ddlSegGeral.Enabled = true;
            txtResponsavel.Enabled = true;
            txtTelefone.Enabled = true;
            txtEmail.Enabled = true;
            txtNomLog.Enabled = true;
            txtNumLog.Enabled = true;
            txtLatitude.Enabled = true;
            txtLongitude.Enabled = true;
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
            lblTitulo.Text = "Gerenciar Corredores Comerciais";
            divListar.Visible = true;
            divEditar.Visible = false;
            divMapa.Visible = false;
            divBotoesMapa.Visible = false;
            txtNomLog.Enabled = true;
            CarregarGrid();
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
        

        protected void btnAddTipo_Click(object sender, EventArgs e)
        {

            if (btnAddTipo.Text == "Incluir")
            {

                if (string.IsNullOrWhiteSpace(txtDscTipoCorredor.Text))
                {
                    ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                    "swalPadrao('Aviso!', 'Digite um tipo de câmera', 'warning')", true);
                }
                else
                {
                    DataTable dt = new CorredoresComerciaisDAL().ListarTipo();
                    bool existeRegistro = false;

                    foreach (DataRow row in dt.Rows)
                    {
                        if (txtDscTipoCorredor.Text == row["NOM_CORREDOR"].ToString())
                        {
                            existeRegistro = true;
                            break;
                        }
                    }
                    if (!existeRegistro)
                    {
                        new CorredoresComerciaisDAL().IncluirTipo(txtDscTipoCorredor.Text);
                        ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                        "swalPadrao('Sucesso!', 'Inclusão efetuada com sucesso', 'success')", true);
                    }
                    else
                    {
                        ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                                "swalPadrao('Aviso!', 'Não é possível adicionar um tipo de corredor com esse nome, pois já existe um tipo com esse nome.', 'warning')", true);
                    }
                }
            }
            else if (btnAddTipo.Text == "Alterar")
            {
                if (string.IsNullOrWhiteSpace(txtDscTipoCorredor.Text))
                {
                    ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                    "swalPadrao('Aviso!', 'Digite um tipo de câmera', 'warning')", true);
                }
                else
                {
                    new CorredoresComerciaisDAL().AlterarTipo(txtIDTipo.Text, txtDscTipoCorredor.Text);
                    ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                    "swalPadrao('Sucesso!', 'Alteração efetuada com sucesso', 'success')", true);
                }
            }
            else if (btnAddTipo.Text == "Excluir")
            {
                try
                {
                    new CorredoresComerciaisDAL().DeletarTipo(txtIDTipo.Text);
                    ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                    "swalPadrao('Sucesso!', 'Exclusão efetuada com sucesso', 'success')", true);
                }
                catch (OracleException ex)
                {
                    if (ex.Number == 20001)
                        ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                        "swalPadrao('Erro!', 'Não foi possível excluir o registro, pois tem referência em outra tabela.', 'error')", true);
                    else
                        ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                        "swalPadrao('Erro!', 'Não foi possível excluir o registro, pois tem referência em outra tabela.', 'error')", true);
                }
            }

            divListar.Visible = true;
            divEditar.Visible = false;
            CarregarGridTipo();
            CarregarCombo();
            txtDscTipoCorredor.Text = string.Empty;
            btnAddTipo.Text = "Incluir";
            lblTituloModalTipo.Text = "Gerenciar Tipos de Corredor";
            modal.Style.Add("display", "flex");
            CarregarGridTipo();
            divGridTipo.Visible = true;
            divAdicionarTipo.Visible = false;
            btnVoltarGerenciar.Visible = false;
            ScriptManager.RegisterStartupScript(this, GetType(), "esconderLoading", "esconderLoading();", true);
        }
        protected void btnTabelaDados2_Click(object sender, EventArgs e)
        {
            modal.Style.Add("display", "flex");
            divGridTipo.Visible = false;
            divAdicionarTipo.Visible = true;
            btnVoltarGerenciar.Visible = true;

            string id = hfIdRegistro2.Value;
            int posicaoCaractere = hfIdRegistro2.Value.IndexOf(",");
            string conteudoAntes = hfIdRegistro2.Value.Substring(0, posicaoCaractere).Trim();
            id = id.Substring(posicaoCaractere + 1);
            txtDscTipoCorredor.Text = id.Trim();
            txtIDTipo.Text = conteudoAntes;

            switch (hfAcao2.Value)
            {
                case "editar":
                    lblTituloModalTipo.Text = "Editar Tipo de Corredor";
                    txtDscTipoCorredor.Enabled = true;
                    btnAddTipo.Text = "Alterar";
                    break;
                case "excluir":
                    lblTituloModalTipo.Text = "Excluir Tipo de Corredor";
                    txtDscTipoCorredor.Enabled = false;
                    btnAddTipo.Text = "Excluir";
                    break;
            }
            ScriptManager.RegisterStartupScript(this, GetType(), "esconderLoading", "esconderLoading();", true);
        }
        protected void btnOpenModal_Click(object sender, EventArgs e)
        {
            lblTituloModalTipo.Text = "Gerenciar Tipos de Corredor";
            modal.Style.Add("display", "flex");
            CarregarGridTipo();
            divGridTipo.Visible = true;
            divAdicionarTipo.Visible = false;
            btnVoltarGerenciar.Visible = false;
            txtDscTipoCorredor.Text = string.Empty;
            ScriptManager.RegisterStartupScript(this, GetType(), "esconderLoading", "esconderLoading();", true);
        }
        protected void btnVoltarGerenciar_Command(object sender, CommandEventArgs e)
        {
            lblTituloModalTipo.Text = "Gerenciar Tipos de Corredor";
            modal.Style.Add("display", "flex");
            divGridTipo.Visible = true;
            divAdicionarTipo.Visible = false;
            btnVoltarGerenciar.Visible = false;
            txtDscTipoCorredor.Text = string.Empty;
            ScriptManager.RegisterStartupScript(this, GetType(), "esconderLoading", "esconderLoading();", true);
        }
        protected void btnAdicionarTipo_Click(object sender, EventArgs e)
        {
            lblTituloModalTipo.Text = "Adicionar Tipo de Corredor";
            modal.Style.Add("display", "flex");
            divGridTipo.Visible = false;
            divAdicionarTipo.Visible = true;
            btnVoltarGerenciar.Visible = true;
            txtDscTipoCorredor.Text = string.Empty;
            ScriptManager.RegisterStartupScript(this, GetType(), "esconderLoading", "esconderLoading();", true);
        }
        protected void btnFecharModalTipo_Click(object sender, EventArgs e)
        {
            modal.Style.Add("display", "none");
            ScriptManager.RegisterStartupScript(this, GetType(), "esconderLoading", "esconderLoading();", true);
        }
        private void CarregarGridTipo()
        {
            DataTable dt = new CorredoresComerciaisDAL().ListarTipo();

            if (dt.Rows.Count > 0)
            {
                rptTabelaDados2.DataSource = dt;
                rptTabelaDados2.DataBind();
            }
            else
            {
                ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                "swalPadrao('Atenção!', 'Nenhuma câmera encontrado.', 'warning')", true);
            }
        }
        private void CarregarCombo()
        {
            DataTable dt = new CorredoresComerciaisDAL().ComboTipo();
            ddlCorComercial.DataSource = dt;
            ddlCorComercial.DataBind();
            ddlCorComercial.Items.Insert(0, new ListItem("Selecione", ""));
        }
    }
}