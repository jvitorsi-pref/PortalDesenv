using PortalSiga.Model.AreaRestrita.Saude;
using PortalSiga.OracleDAL.AreaRestrita;
using PortalSiga.OracleDAL.AreaRestrita.Consultas;
using System;
using System.Collections.Generic;
using System.Data;
using System.Web.UI;
using System.Web.UI.WebControls;
using PortalSiga.WebControls;
using PortalSiga.OracleDAL.AreaRestrita.Saude;
using System.Linq;

namespace WebInterface.AreaRestrita.Saude
{
    public partial class HospEstadualPartic : PageBase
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
            btnTabelaDados1.Attributes["data-clientid"] = btnTabelaDados1.ClientID;

            if (!IsPostBack)
            {
                CarregarGrid();
                CarregarCombos();
                divListar.Visible = true;
                divEditar.Visible = false;
                divMapa.Visible = false;
                divBotoes.Visible = false;
                lblTitulo.Text = "Gerenciar Hospitais";
                ScriptManager.RegisterStartupScript(this, GetType(), "escoderLoading", "esconderLoading();", true);
            }
        }
        protected void BotaoVoltar_Click(object sender, EventArgs e)
        {
            if (divListar.Visible)
            {
                Response.Redirect("~/AreaRestrita/MenuSaude.aspx");
                return;
            }

            if (divEditar.Visible)
            {
                if (divMapa.Visible)
                {
                    divEditar.Visible = true;
                    divMapa.Visible = false;
                    divBotoes.Visible = false;
                    btnAcao.Visible = true;

                    if (txtTipo.Text == "excluir")
                    {
                        txtNomeHosp.Enabled = false;
                        txtComplemento.Enabled = false;
                        txtTelefone.Enabled = false;
                        ddlCategoria.Enabled = false;
                        ddlBairro.Enabled = false;
                        txtSite.Enabled = false;
                        btnAcao.Visible = true;
                        ddlAtendimento.Enabled = false;
                    }
                    else
                    {
                        txtNomeHosp.Enabled = true;
                        txtComplemento.Enabled = true;
                        txtTelefone.Enabled = true;
                        ddlCategoria.Enabled = true;
                        ddlBairro.Enabled = true;
                        txtSite.Enabled = true;
                        ddlAtendimento.Enabled = true;
                    }
                }
                else
                {
                    LimparCampos();
                    divListar.Visible = true;
                    lblTitulo.Text = "Gerenciar Hospitais";
                    divEditar.Visible = false;
                    divMapa.Visible = false;
                    divBotoes.Visible = false;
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
            btnAcaoMapa.Text = "Adicionar";
            lblTitulo.Text = "Adicionar";
            btnAcao.Visible = true;
            LimparCampos();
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
            ddlBairro.Items.Clear();
            txtSetor.Text = string.Empty;
            txtQuadra.Text = string.Empty;
            txtLote.Text = string.Empty;
            txtComplemento.Text = string.Empty;

            if (txtNomLog.Text.Contains(" - "))
            {
                string nome_log = txtNomLog.Text;
                int posicaoCaractere = nome_log.IndexOf("- ");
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
            descerpag(1200);
            ScriptManager.RegisterStartupScript(this, GetType(), "esconderLoading", "esconderLoading();", true);
        }
        protected void txtNumLog_TextChanged(object sender, EventArgs e)
        {
            if (txtCodLog.Text != "")
            {
                SQL();
            }
            descerpag(1200);
            ScriptManager.RegisterStartupScript(this, GetType(), "esconderLoading", "esconderLoading();", true);
        }
        protected void btnTabelaDados1_Click(object sender, EventArgs e)
        {
            LimparCampos();
            txtTipo.Text = hfAcao1.Value;
            txtID.Text = hfIdRegistro1.Value;

            CarregarCombos();
            divListar.Visible = false;
            divEditar.Visible = true;
            divMapa.Visible = false;
            divBotoes.Visible = false;

            HospEstadualParticInfo Info = new HospEstadualParticDAL().Selecionar(txtID.Text);
            if (Info.CodLogradouro != "")
                CarregarBairros(Info.CodLogradouro);
            txtNomeHosp.Text = Info.NomHospital;
            // retira o número e o bairro do endereço
            string enderecoCompleto = Info.DscEndereco.ToString();
            string endereco = enderecoCompleto.Split(',')[0].Trim();
            txtNomLog.Text = endereco;
            txtTelefone.Text = Info.NumTelefone;
            ddlCategoria.SelectedValue = Info.IDCategoria;
            ddlAtendimento.SelectedValue = Info.IDTipoAtendimento;
            txtComplemento.Text = Info.DscComplemento;
            txtSite.Text = Info.DscSite;
            txtCodLog.Text = Info.CodLogradouro;
            txtNumLog.Text = Info.NumLogradouro;
            ddlBairro.SelectedValue = Info.CodBairro;
            txtSetor.Text = Info.CodSetor;
            txtQuadra.Text = Info.CodQuadra;
            txtLote.Text = Info.CodLote;

            switch (txtTipo.Text)
            {
                case "editar":
                    lblTitulo.Text = "Atualizar";
                    txtTipo.Text = "atualizar";
                    btnAcao.Visible = true;
                    btnAcaoMapa.Text = "Atualizar";
                    btnAcaoMapa.Visible = true;
                    btnConfirmar.Visible = false;
                    break;

                case "excluir":
                    ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                       "swalPadrao('Atenção!', 'Verifique os Dados Antes de Prosseguir', 'warning')", true);
                    txtTipo.Text = "excluir";
                    btnAcaoMapa.Visible = false;
                    btnAcao.Visible = true;
                    lblTitulo.Text = "Excluir";
                    txtNomeHosp.Enabled = false;
                    ddlCategoria.Enabled = false;
                    ddlAtendimento.Enabled = false;
                    txtTelefone.Enabled = false;
                    txtComplemento.Enabled = false;
                    ddlBairro.Enabled = false;
                    txtSite.Enabled = false;
                    txtNomLog.Enabled = false;
                    txtNumLog.Enabled = false;
                    txtSetor.Enabled = false;
                    txtQuadra.Enabled = false;
                    txtLote.Enabled = false;
                    break;
            }
            ScriptManager.RegisterStartupScript(this, GetType(), "esconderLoading", "esconderLoading();", true);
        }
        private void CarregarGrid()
        {
            DataTable dt = new HospEstadualParticDAL().Listar();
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
        protected void btnAcao_Click(object sender, EventArgs e)
        {
            if (!Valida()) return;
            HospEstadualParticInfo Info = new HospEstadualParticInfo(); 
            Info.ID = txtID.Text;
            Info.NomHospital = txtNomeHosp.Text;
            Info.DscEndereco = txtNomLog.Text + ", " + txtNumLog.Text + " - " + ddlBairro.SelectedItem.Text;
            Info.NumTelefone = txtTelefone.Text;
            Info.DscComplemento = txtComplemento.Text;
            Info.IDCategoria = ddlCategoria.SelectedValue;
            Info.DscSite = txtSite.Text;
            Info.IDTipoAtendimento = ddlAtendimento.SelectedValue;
            Info.CodBairro = ddlBairro.SelectedValue;
            Info.CodLogradouro = txtCodLog.Text;
            Info.NumLogradouro = txtNumLog.Text;
            Info.CodSetor = txtSetor.Text;
            Info.CodQuadra = txtQuadra.Text;
            Info.CodLote = txtLote.Text;

            switch (txtTipo.Text)
            {
                case "adicionar":
                    btnAcaoMapa.Text = "Adicionar";
                    new HospEstadualParticDAL().Incluir(Info);
                    ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                    "swalPadrao('Sucesso!', 'Inclusão efetuada com sucesso', 'success')", true);
                    
                    break;
                case "atualizar":
                    btnAcaoMapa.Text = "Atualizar";
                    new HospEstadualParticDAL().Alterar(Info);
                    ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                    "swalPadrao('Sucesso!', 'Alteração efetuada com sucesso', 'success')", true);
                    break;
            }
            divListar.Visible = true;
            divEditar.Visible = false;
            divMapa.Visible = false;
            divBotoes.Visible = false;
            lblTitulo.Text = "Gerenciar Hospitais";
            btnAcao.Visible = true;
            btnConfirmar.Visible = false;
            CarregarGrid();
            CarregarCombos();
            ScriptManager.RegisterStartupScript(this, GetType(), "esconderLoading", "esconderLoanding();", true);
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
                txtNomeHosp.Enabled = true;
                ddlCategoria.Enabled = true;
                ddlAtendimento.Enabled = true;
                txtTelefone.Enabled = true;
                txtComplemento.Enabled = true;
                ddlBairro.Enabled = true;
                txtSite.Enabled = true;
                txtNomLog.Enabled = true;
                txtNumLog.Enabled = true;
                txtSetor.Enabled = false;
                txtQuadra.Enabled = false;
                txtLote.Enabled = false;
                btnAcaoMapa.Visible = true;
                btnAcao.Visible = true;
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
                    LatLong();
                    btnAcaoMapa.Visible = false;
                    btnAcao.Visible = false;
                    btnMapa.Visible = false;
                    ddlBairro.Enabled = false;
                    txtNomeHosp.Enabled = false;
                    ddlCategoria.Enabled = false;
                    ddlAtendimento.Enabled = false;
                    txtTelefone.Enabled = false;
                    txtComplemento.Enabled = false;
                    ddlBairro.Enabled = false;
                    txtSite.Enabled = false;
                    txtNomLog.Enabled = false;
                    txtNumLog.Enabled = false;
                    txtSetor.Enabled = false;
                    txtQuadra.Enabled = false;
                    txtLote.Enabled = false;
                    btnConfirmar.Visible = true;
                }
                else if (Valida() && hdfSelecao.Value != "undefined")
                {
                    divEditar.Visible = true;
                    divMapa.Visible = true;
                    LatLong();
                    divBotoes.Visible = true;
                    btnAcaoMapa.Visible = true;
                    btnMapa.Visible = true;
                    ddlBairro.Enabled = false;
                    txtNomeHosp.Enabled = false;
                    ddlCategoria.Enabled = false;
                    ddlAtendimento.Enabled = false;
                    txtTelefone.Enabled = false;
                    txtComplemento.Enabled = false;
                    ddlBairro.Enabled = false;
                    txtSite.Enabled = false;
                    txtNomLog.Enabled = false;
                    txtNumLog.Enabled = false;
                    txtSetor.Enabled = false;
                    txtQuadra.Enabled = false;
                    txtLote.Enabled = false;
                    btnAcao.Visible = false;
                    btnConfirmar.Visible = false;
                }
            }
            descerpag(1200);
            ScriptManager.RegisterStartupScript(this, GetType(), "esconderLoading", "esconderLoading();", true);
        }
        private void LatLong()
        {
            Formatacao formatacao = new Formatacao();
            string txtLatLong = hdfSelecao.Value;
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
        private void LimparCampos()
        {
            txtNomeHosp.Text = string.Empty;
            txtTelefone.Text = string.Empty;
            txtComplemento.Text = string.Empty;
            ddlCategoria.SelectedIndex = -1;
            txtComplemento.Text = string.Empty;
            ddlCategoria.SelectedIndex = -1;
            txtSite.Text = string.Empty;
            ddlAtendimento.SelectedIndex = -1;
            ddlBairro.SelectedIndex = -1;
            txtNomLog.Text = string.Empty;
            txtCodLog.Text = string.Empty;
            txtNumLog.Text = string.Empty;
            ddlBairro.SelectedIndex = -1;
            txtSetor.Text = string.Empty;
            txtQuadra.Text = string.Empty;
            txtLote.Text = string.Empty;

            txtNomeHosp.Enabled = true;
            txtTelefone.Enabled = true;
            txtComplemento.Enabled = true;
            ddlCategoria.Enabled = true;
            txtComplemento.Enabled = true;
            ddlCategoria.Enabled = true;
            txtSite.Enabled = true;
            ddlAtendimento.Enabled = true;
            ddlBairro.Enabled = true;
            txtNomLog.Enabled = true;
            txtNumLog.Enabled = true;
            ddlBairro.Items.Clear();


        }   
        private bool Valida()
        {
            Validacao validador = new Validacao();
            if (txtTipo.Text == "atualizar")
            {
                if (!validador.ValidaTXT(this, txtID, "A identificação do registro (ID) deve ser informada.")) return false;
            }
            if (!validador.ValidaTXT(this, txtNomeHosp, "O nome do hospital deve ser informado.")) return false;
            if (!validador.ValidaTXT(this, txtTelefone, "O telefone deve ser informado.")) return false;
            if (!validador.ValidaDDL(this, ddlCategoria, "A categoria deve ser informada.")) return false;
            if (!validador.ValidaTXT(this, txtSite, "O site deve ser informado.")) return false;
            if (!validador.ValidaDDL(this, ddlAtendimento, "O tipo de atendimento deve ser informado.")) return false;
            
            if (!validador.ValidaTXT(this, txtNomLog, "O nome do logradouro deve ser informado.")) return false;
            if (!validador.ValidaTXT(this, txtCodLog, "O nome do logradouro deve ser informado.")) return false;
            if (!validador.ValidaTXT(this, txtNumLog, "O número do logradouro deve ser informado.")) return false;
            if (!validador.ValidaTXT(this, txtComplemento, "O complemento deve ser informado.")) return false;
            if (!validador.ValidaDDL(this, ddlBairro, "O bairro deve ser informado.")) return false;
            if (!validador.ValidaTXT(this, txtSetor, "O setor deve ser informado.")) return false;
            if (!validador.ValidaTXT(this, txtQuadra, "A quadra deve ser informada.")) return false;
            if (!validador.ValidaTXT(this, txtLote, "O lote deve ser informado.")) return false;

            string[] logradouroItems = GetCompletionLogradouro(txtNomLog.Text, 10, "contextKey");
            if (!logradouroItems.Any(item => item.Contains(txtNomLog.Text.ToUpper())))
            {
                ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                "swalPadrao('Atenção!', 'O nome do logradouro não existe.', 'warning')", true);
                divMapa.Visible = false;
                divBotoes.Visible = false;
                return false;
            }
            return true;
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
                            // Divide a classe fiscal em partes (setor, quadra e lote) e atribui aos campos de texto correspondentes
                            txtSetor.Text = ClassFiscal.Substring(0, 2).Trim();
                            txtQuadra.Text = ClassFiscal.Substring(3, 3).Trim();
                            txtLote.Text = ClassFiscal.Substring(7, 3).Trim();
                        }
                    }
                    else
                    {
                        ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                        "swalPadrao('Atenção!', 'Nenhum registro encontrado.', 'warning')", true);
                    }
                }
                catch (ArgumentException ex) when (ex.Message.Contains("não pertence à tabela"))
                {
                    ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                    "swalPadrao('Atenção!', 'Nenhum registro encontrado.', 'warning')", true);
                }

                //if (dt!= null && dt.Rows.Count > 0)
                //{
                //    if (dt.Rows[0][""].ToString() != null)
                //    {
                //        ClassFiscal = dt.Rows[0]["CLASS_FISCAL"].ToString();
                //    }
                //}

            }
        }
        public void descerpag(int n)
        {
            ScriptManager.RegisterStartupScript(this, GetType(), "scrollDown", $"window.scrollBy(0,{n});", true);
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
            lblTitulo.Text = "Gerenciar Hospitais";
            divListar.Visible = true;
            divEditar.Visible = false;
            divMapa.Visible = false;
            divBotoes.Visible = false;
            btnAcaoMapa.Visible = true;
            CarregarGrid();
            CarregarCombos();
            LimparCampos();
            ScriptManager.RegisterStartupScript(this, GetType(), "esconderLoading", "esconderLoading();", true);
        }
        private void Deletar()
        {
            ClientScript.RegisterClientScriptBlock(GetType(), "alert",
            "swalPadrao('Sucesso!', 'Exclusão Efetuada com sucesso', 'success')", true);
            new HospEstadualParticDAL().Deletar(txtID.Text);
            lblTitulo.Text = "Gerenciar Hospitais";
            divListar.Visible = true;
            divEditar.Visible = false;
            divMapa.Visible = false;
            divBotoes.Visible = false;
            btnAcaoMapa.Visible = true;
            CarregarGrid();
            CarregarCombos();
            LimparCampos();
            ScriptManager.RegisterStartupScript(this, GetType(), "esconderLoading", "esconderLoading();", true);
        }
        private void CarregarCombos()
        {
            DataTable dt1 = new HospEstadualParticDAL().ComboHospCategoria();
            if (dt1.Rows.Count > 0)
            {
                ddlCategoria.DataSource = dt1;
                ddlCategoria.DataBind();
                ddlCategoria.Items.Insert(0, new ListItem("Selecione", ""));

            }

            DataTable dt2 = new HospEstadualParticDAL().ComboHospAtendimento();
            if (dt2.Rows.Count > 0)
            {
                ddlAtendimento.DataSource = dt2;
                ddlAtendimento.DataBind();
                ddlAtendimento.Items.Insert(0, new ListItem("Selecione", ""));
            }
        }
        private void CarregarBairros(string codLog)
        {
            DataTable dt1 = new ConsultaBairrosDAL().ComboBairrosRua(codLog);
            ddlBairro.DataSource = dt1;
            ddlBairro.DataBind();
            ddlBairro.Items.Insert(0, new ListItem("Selecione", ""));
        }
    }
}