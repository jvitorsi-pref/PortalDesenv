using PortalSiga.Model.AreaRestrita.SDGE;
using PortalSiga.OracleDAL.AreaRestrita;
using PortalSiga.OracleDAL.AreaRestrita.Consultas;
using PortalSiga.OracleDAL.AreaRestrita.SDGE;
using PortalSiga.WebControls;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace WebInterface.AreaRestrita.SDGE
{
    public partial class MarcasAssociadas : PageBase
    {
        protected string latitude;
        protected string longitude;
        protected void Page_Load(object sender, EventArgs e)
        {
            // Define qual permissão é necessária para acessar essa página
            PermissaoNecessaria = "SDGEMarcasAssociadas";
            //Botão Voltar
            BotaoVoltar.Click += BotaoVoltar_Click;

            if (!IsPostBack)
            {
                CarregarGrid();
                divListar.Visible = true;
                divEditar.Visible = false;
                divMapa.Visible = false;
                divBotoesMapa.Visible = false;
                lblTitulo.Text = "Gerenciar Marcas";
                ScriptManager.RegisterStartupScript(this, GetType(), "esconderLoading", "esconderLoading();", true);
            }
        }
        protected void BotaoVoltar_Click(object sender, EventArgs e)
        {

            if (divListar.Visible)
            {
                LimparCampos();
                Response.Redirect("~/AreaRestrita/MenuDesenvGerEmprego.aspx");
            }
            else if (divEditar.Visible)
            {
                if (divMapa.Visible)
                {
                    if (txtTipo.Text == "Deletar")
                    {
                        divListar.Visible = true;
                        lblTitulo.Text = "Gerenciar Marcas";
                        divEditar.Visible = false;
                        divMapa.Visible = false;
                        divBotoesMapa.Visible = false;

                        txtNomMarca.Enabled = false;
                        ddlTipo.Enabled = false;
                        ddlSituacao.Enabled = false;
                        txtCEP.Enabled = false;
                        lnkNaoSeiCEP.Enabled = false;
                        txtCPFCNPJ.Enabled = false;
                        txtNomLog.Enabled = false;
                        txtNumLogradouro.Enabled = false;
                        ddlBairro.Enabled = false;
                        txtNumCEP.Enabled = false;
                        divCEP.Style.Add(HtmlTextWriterStyle.Display, "none");
                        divLogradouro.Style.Add(HtmlTextWriterStyle.Display, "block");
                        btnAlertRadio.Visible = true;
                        ScriptManager.RegisterStartupScript(this, GetType(), "esconderLoading", "esconderLoading();", true);
                    }
                    else
                    {
                        divEditar.Visible = true;
                        lblTitulo.Text = "Atualizar Marca";
                        divMapa.Visible = false;
                        divBotoesMapa.Visible = false;

                        txtID.Enabled = true;
                        txtNomMarca.Enabled = true;
                        ddlTipo.Enabled = true;
                        ddlSituacao.Enabled = true;
                        txtCEP.Enabled = true;
                        txtCPFCNPJ.Enabled = true;
                        lnkNaoSeiCEP.Enabled = true;
                        txtNomLog.Enabled = true;
                        txtNumLogradouro.Enabled = true;
                        ddlBairro.Enabled = true;
                        txtNumCEP.Enabled = true;
                        divCEP.Style.Add(HtmlTextWriterStyle.Display, "none");
                        divLogradouro.Style.Add(HtmlTextWriterStyle.Display, "block");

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
            }
        }
        protected void btnAdicionar_Click(object sender, EventArgs e)
        {
            txtTipo.Text = "Adicionar";
            divListar.Visible = false;
            divEditar.Visible = true;
            btnAlertRadio.Visible = true;
            divCEP.Style.Add(HtmlTextWriterStyle.Display, "block");
            divLogradouro.Style.Add(HtmlTextWriterStyle.Display, "none");
            btnAcaoMapa.Text = "Adicionar";
            lblTitulo.Text = "Adicionar Marca";
        }
        protected void btnTabelaDados1_Click(object sender, EventArgs e)
        {
            LimparCampos();
            divListar.Visible = false;
            divEditar.Visible = true;
            divMapa.Visible = false;
            divBotoesMapa.Visible = false;
            txtID.Text = hfIdRegistro1.Value;
            MarcasAssociadasInfo Info = new MarcasAssociadasDAL().Selecionar(txtID.Text);
            if (Info.CodLogradouro != null)
            {
                CarregarBairros(Info.CodLogradouro);
            }
            txtID.Text = Info.Id;
            txtNomMarca.Text = Info.NomMarca;
            ddlTipo.SelectedIndex = ddlTipo.Items.IndexOf(ddlTipo.Items.FindByText(Info.TpoUnidade));
            ddlSituacao.SelectedIndex = ddlSituacao.Items.IndexOf(ddlSituacao.Items.FindByText(Info.IndSituacao));
            if (Info.NumCEP == null && Info.CodLogradouro == null)
            {
                divCEP.Style.Add(HtmlTextWriterStyle.Display, "block");
                divLogradouro.Style.Add(HtmlTextWriterStyle.Display, "none");
            }
            else if (Info.NumCEP != null && Info.CodLogradouro == null)
            {
                int numCep;
                if (int.TryParse(Info.NumCEP, out numCep))
                {
                    DataTable dtCEP = new WebServiceDAL().RetornaLogradCEP(numCep);
                    if (dtCEP.Rows.Count > 0)
                    {
                        string tipoLogradouro = dtCEP.Rows[0]["TIP_LOGRADOURO"].ToString();
                        string nomLogradouro = dtCEP.Rows[0]["NOM_LOGRADOURO"].ToString();
                        string codLogradouro = dtCEP.Rows[0]["COD_LOGRADOURO"].ToString();
                        string codBairro = dtCEP.Rows[0]["COD_BAIRRO"].ToString();
                        // Use nomLogradouro e codLogradouro como você precisar
                        txtNomLog.Text = tipoLogradouro + " " + nomLogradouro;
                        txtCodLog.Text = codLogradouro;
                        CarregarBairros(codLogradouro);
                        txtNumCEP.Text = Info.NumCEP.Insert(5, "-");
                        ddlBairro.SelectedIndex = ddlBairro.Items.IndexOf(ddlBairro.Items.FindByValue(codBairro));
                        divCEP.Style.Add(HtmlTextWriterStyle.Display, "none");
                        divLogradouro.Style.Add(HtmlTextWriterStyle.Display, "block");
                    }
                    else
                    {
                        divCEP.Style.Add(HtmlTextWriterStyle.Display, "block");
                        divLogradouro.Style.Add(HtmlTextWriterStyle.Display, "none");
                    }
                }
            }
            else if (Info.NumCEP == null && Info.CodLogradouro != null)
            {
                divCEP.Style.Add(HtmlTextWriterStyle.Display, "none");
                divLogradouro.Style.Add(HtmlTextWriterStyle.Display, "block");
                int codLogradouro;
                if (int.TryParse(Info.CodLogradouro, out codLogradouro))
                {
                    DataTable dtLograd = new WebServiceDAL().RetornaCEPLograd(codLogradouro);
                    if (dtLograd.Rows.Count > 0)
                    {
                        string numCEP = dtLograd.Rows[0]["NUM_CEP"].ToString();

                        // Use nomLogradouro e codLogradouro como você precisar
                        txtNumCEP.Text = numCEP.Insert(5, "-");
                        divCEP.Style.Add(HtmlTextWriterStyle.Display, "none");
                        divLogradouro.Style.Add(HtmlTextWriterStyle.Display, "block");
                    }
                    else
                    {
                        divCEP.Style.Add(HtmlTextWriterStyle.Display, "block");
                        divLogradouro.Style.Add(HtmlTextWriterStyle.Display, "none");
                    }
                }
            }
            else
            {
                divCEP.Style.Add(HtmlTextWriterStyle.Display, "none");
                divLogradouro.Style.Add(HtmlTextWriterStyle.Display, "block");
                txtNomLog.Text = Info.NomLogradouro;
                txtCodLog.Text = Info.CodLogradouro;
                txtNumCEP.Text = Info.NumCEP.Insert(5, "-");
            }
            txtCPFCNPJ.Text = Info.NumCNPJCPF;
            txtNumLogradouro.Text = Info.NumLogradouro;
            ddlBairro.SelectedIndex = ddlBairro.Items.IndexOf(ddlBairro.Items.FindByValue(Info.CodBairro));

            switch (hfAcao1.Value)
            {
                case "editar":
                    lblTitulo.Text = "Atualizar Equipamento";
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
                    lblTitulo.Text = "Excluir Marca";

                    txtNomMarca.Enabled = false;
                    ddlTipo.Enabled = false;
                    ddlSituacao.Enabled = false;
                    txtCEP.Enabled = false;
                    txtCPFCNPJ.Enabled = false;
                    lnkNaoSeiCEP.Enabled = false;
                    txtNomLog.Enabled = false;
                    txtNumLogradouro.Enabled = false;
                    ddlBairro.Enabled = false;
                    txtNumCEP.Enabled = false;
                    break;
            }

            btnAlertRadio.Visible = true;
            ScriptManager.RegisterStartupScript(this, GetType(), "esconderLoading", "esconderLoading();", true);
        }
        protected void btnAcao_Click(object sender, EventArgs e)
        {
            Formatacao formatacao = new Formatacao();
            MarcasAssociadasInfo Info = new MarcasAssociadasInfo();
            if (Valida())
            {
                Info.Id = txtID.Text;
                Info.NomMarca = txtNomMarca.Text;
                Info.TpoUnidade = ddlTipo.SelectedItem.Text;
                Info.IndSituacao = ddlSituacao.SelectedItem.Text;
                Info.NumCEP = txtCEP.Text.Replace("-", "") == "" ? txtNumCEP.Text.Replace("-", "") : txtCEP.Text.Replace("-", "");
                Info.NumCNPJCPF = txtCPFCNPJ.Text;
                Info.CodLogradouro = txtCodLog.Text;
                Info.NomLogradouro = txtNomLog.Text;
                Info.NumLogradouro = txtNumLogradouro.Text;
                Info.CodBairro = ddlBairro.Text;
                Info.Latitude = formatacao.FormataCoordenadas(txtLatitude.Text);
                Info.Longitude = formatacao.FormataCoordenadas(txtLongitude.Text);
                Info.TpoGeometria = hdfSelecao.Value;

                switch (txtTipo.Text)
                {
                    case "Adicionar":
                        new MarcasAssociadasDAL().Incluir(Info);
                        ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                        "swalPadrao('Sucesso!', 'Inclusão efetuada com sucesso', 'success')", true);
                        break;
                    case "Atualizar":
                        new MarcasAssociadasDAL().Alterar(Info);
                        ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                        "swalPadrao('Sucesso!', 'Alteração efetuada com sucesso', 'success')", true);
                        break;
                }

                lblTitulo.Text = "Gerenciar Marcas";
                CarregarGrid();

                LimparCampos();
                divListar.Visible = true;
                divEditar.Visible = false;
                divMapa.Visible = false;
                divBotoesMapa.Visible = false;
                btnAlertRadio.Visible = true;
                ScriptManager.RegisterStartupScript(this, GetType(), "esconderLoading", "esconderLoading();", true);
            }
        }
        protected void btnMapa_Click(object sender, EventArgs e)
        {
            if (divMapa.Visible && divEditar.Visible)
            {
                divEditar.Visible = true;
                divMapa.Visible = false;
                divBotoesMapa.Visible = false;

                txtNomMarca.Enabled = true;
                ddlTipo.Enabled = true;
                ddlSituacao.Enabled = true;
                txtCEP.Enabled = true;
                txtCPFCNPJ.Enabled = true;
                lnkNaoSeiCEP.Enabled = true;
                txtNomLog.Enabled = true;
                txtNumLogradouro.Enabled = true;
                ddlBairro.Enabled = true;
                txtNumCEP.Enabled = true;

                btnAcaoMapa.Visible = true;
                btnAlertRadio.Visible = true;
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

                    txtNomMarca.Enabled = false;
                    ddlTipo.Enabled = false;
                    ddlSituacao.Enabled = false;
                    txtCEP.Enabled = false;
                    txtCPFCNPJ.Enabled = false;
                    lnkNaoSeiCEP.Enabled = false;
                    txtNomLog.Enabled = false;
                    txtNumLogradouro.Enabled = false;
                    ddlBairro.Enabled = false;
                    txtNumCEP.Enabled = false;

                    btnAlertRadio.Visible = false;
                    btnConfirmar.Visible = true;
                    descerpag(1000);
                    ScriptManager.RegisterStartupScript(this, GetType(), "esconderLoading", "esconderLoading();", true);
                }
                else if (Valida())
                {
                    divEditar.Visible = true;
                    divMapa.Visible = true;
                    divBotoesMapa.Visible = true;
                    btnAcaoMapa.Visible = true;
                    LatLong();

                    txtNomMarca.Enabled = false;
                    ddlTipo.Enabled = false;
                    ddlSituacao.Enabled = false;
                    txtCEP.Enabled = false;
                    txtCPFCNPJ.Enabled = false;
                    lnkNaoSeiCEP.Enabled = false;
                    txtNomLog.Enabled = false;
                    txtNumLogradouro.Enabled = false;
                    ddlBairro.Enabled = false;
                    txtNumCEP.Enabled = false;

                    descerpag(1000);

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
                ClientScript.RegisterClientScriptBlock(GetType(), "alert",
               "swalPadrao('Sucesso!', 'Exclusão Efetuada com sucesso', 'success')", true);
                new MarcasAssociadasDAL().Deletar(txtID.Text);
            }
            else if (hdhConfirmacao == "Nao")
            {
                ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                "swalPadrao('Cancelado', 'Seu item está seguro :)', 'info');", true);
            }
            lblTitulo.Text = "Gerenciar Marcas";
            divListar.Visible = true;
            divEditar.Visible = false;
            divMapa.Visible = false;
            divBotoesMapa.Visible = false;
            CarregarGrid();
            LimparCampos();
            ScriptManager.RegisterStartupScript(this, GetType(), "esconderLoading", "esconderLoading();", true);
        }
        protected void btnOkMapa_Click(object sender, EventArgs e)
        {
            latitude = txtLatitude.Text;
            longitude = txtLongitude.Text;

            ScriptManager.RegisterStartupScript(this, GetType(), "mostrarMapa", "mostrarMapa();", true);
        }
        protected void btnCliqueMapa_Click(object sender, EventArgs e)
        {
            if (Valida())
            {
                Page.ClientScript.RegisterStartupScript(this.GetType(), "ModalClique", "const modalMapaClique = document.getElementById('modalMapa'); ", true);
                Page.ClientScript.RegisterStartupScript(this.GetType(), "abriModalClique", "modalMapaClique.style.display = 'flex'; ", true);
            }
        }
        protected void txtCEP_TextChanged(object sender, EventArgs e)
        {
            int numCep;
            // Remove o traço antes de tentar converter
            string cepLimpo = txtCEP.Text.Replace("-", "");

            if (int.TryParse(cepLimpo, out numCep))
            {
                DataTable dtCEP = new WebServiceDAL().RetornaLogradCEP(numCep);
                if (dtCEP.Rows.Count > 0)
                {
                    string tipoLogradouro = dtCEP.Rows[0]["TIP_LOGRADOURO"].ToString();
                    string nomLogradouro = dtCEP.Rows[0]["NOM_LOGRADOURO"].ToString();
                    string codLogradouro = dtCEP.Rows[0]["COD_LOGRADOURO"].ToString();
                    string codBairro = dtCEP.Rows[0]["COD_BAIRRO"].ToString();
                    // Use nomLogradouro e codLogradouro como você precisar
                    txtNomLog.Text = tipoLogradouro + " " + nomLogradouro;
                    txtCodLog.Text = codLogradouro;
                    CarregarBairros(codLogradouro);
                    txtNumCEP.Text = txtCEP.Text;
                    txtNumCEP.Enabled = false;
                    ddlBairro.SelectedIndex = ddlBairro.Items.IndexOf(ddlBairro.Items.FindByValue(codBairro));
                    divCEP.Style.Add(HtmlTextWriterStyle.Display, "none");
                    divLogradouro.Style.Add(HtmlTextWriterStyle.Display, "block");
                }
                else
                {
                    txtCEP.Text = null;
                    ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                    "swalPadrao('Erro', 'CEP não encontrado, verifique e tente novamente.', 'error')", true);
                    divCEP.Style.Add(HtmlTextWriterStyle.Display, "block");
                    divLogradouro.Style.Add(HtmlTextWriterStyle.Display, "none");
                }
            }
        }
        protected void lnkNaoSeiCEP_Click(object sender, EventArgs e)
        {
            divCEP.Style.Add(HtmlTextWriterStyle.Display, "none");
            divLogradouro.Style.Add(HtmlTextWriterStyle.Display, "block");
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
            txtNumLogradouro.Text = string.Empty;
            txtNumCEP.Text = string.Empty;
            ddlBairro.Items.Clear();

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
                DataTable dtLograd = new WebServiceDAL().RetornaCEPLograd(Convert.ToInt32(txtCodLog.Text));
                if (dtLograd.Rows.Count > 0)
                {
                    string numCEP = dtLograd.Rows[0]["NUM_CEP"].ToString();
                    txtNumCEP.Text = numCEP;
                    txtNumCEP.Enabled = false;
                }
                else
                {
                    ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                    "swalPadrao('Erro', 'ERRADO.', 'error')", true);
                }
            }
            descerpag(1000);
        }
        private void CarregarGrid()
        {
            DataTable dt = new MarcasAssociadasDAL().Listar();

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
        private void CarregarBairros(string codLog)
        {
            DataTable dt1 = new ConsultaBairrosDAL().ComboBairrosRua(codLog);
            ddlBairro.DataSource = dt1;
            ddlBairro.DataBind();
            ddlBairro.Items.Insert(0, new ListItem("Selecione", ""));
        }
        private bool Valida()
        {
            Validacao validador = new Validacao();
            if (txtTipo.Text == "Atualizar")
            {
                if (!validador.ValidaTXT(this, txtID, "A identificação do registro (ID) deve ser informada.")) return false;
            }

            if (!validador.ValidaTXT(this, txtNomMarca, "O nome da marca deve ser informado.")) return false;
            if (!validador.ValidaDDL(this, ddlTipo, "O tipo deve ser informado.")) return false;
            if (!validador.ValidaDDL(this, ddlSituacao, "A situação deve ser informada.")) return false;
            if (!validador.ValidaTXT(this, txtCPFCNPJ, "O CPF/CNPJ deve ser informado.")) return false;
            if (!validador.ValidaTXT(this, txtNomLog, "O nome do logradouro deve ser informado.")) return false;
            if (!validador.ValidaTXT(this, txtCodLog, "O nome do logradouro deve ser selecionado pela lista.")) return false;
            if (!validador.ValidaTXT(this, txtNumLogradouro, "O número do logradouro deve ser informado.")) return false;
            if (!validador.ValidaDDL(this, ddlBairro, "O bairro deve ser informado.")) return false;
            if (!validador.ValidaTXT(this, txtNumCEP, "O CEP deve ser informado.")) return false;

            return true;
        }
        public void descerpag(int n)
        {
            ScriptManager.RegisterStartupScript(this, GetType(), "scrollDown", $"window.scrollBy(0,{n});", true);
        }
        private void LatLong()
        {
            Formatacao formatacao = new Formatacao();
            Valida();
            if (int.TryParse(txtCodLog.Text, out int codLog) && int.TryParse(txtNumLogradouro.Text, out int numLog))
            {

                DataTable dt = new WebServiceDAL().RetornaLatLongEndereco(codLog, numLog);

                if (dt.Rows.Count > 0)
                {
                    latitude = dt.Rows[0]["Latitude"].ToString();
                    longitude = dt.Rows[0]["Longitude"].ToString();

                    txtLatitude.Text = formatacao.FormataCoordenadas(latitude);
                    txtLongitude.Text = formatacao.FormataCoordenadas(longitude);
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
        private void LimparCampos()
        {
            txtID.Text = string.Empty;
            txtNomMarca.Text = string.Empty;
            ddlTipo.SelectedIndex = -1;
            ddlSituacao.SelectedIndex = -1;
            txtCodLog.Text = string.Empty;
            txtNomLog.Text = string.Empty;
            txtNumLogradouro.Text = string.Empty;
            ddlBairro.SelectedIndex = -1;
            txtCPFCNPJ.Text = string.Empty;
            txtNumCEP.Text = string.Empty;
            txtCEP.Text = string.Empty;



            txtNomMarca.Enabled = true;
            ddlTipo.Enabled = true;
            ddlSituacao.Enabled = true;
            txtCPFCNPJ.Enabled = true;
            txtNumCEP.Enabled = true;
            txtCEP.Enabled = true;
            lnkNaoSeiCEP.Enabled = true;
            txtNomLog.Enabled = true;
            txtNumLogradouro.Enabled = true;
            txtNumCEP.Enabled = true;
            ddlBairro.Enabled = true;
            ddlBairro.Items.Clear();
        }
    }
}