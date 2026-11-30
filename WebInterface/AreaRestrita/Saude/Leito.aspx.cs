using PortalSiga.Model.AreaRestrita.Saude;
using System;
using System.Data;
using System.Web.UI;
using System.Web.UI.WebControls;
using PortalSiga.WebControls;
using PortalSiga.OracleDAL.AreaRestrita.Saude;

namespace WebInterface.AreaRestrita.Saude
{
    public partial class Leito : PageBase
    {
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
                lblTitulo.Text = "Gerenciar Leitos";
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
                LimparCampos();
                divListar.Visible = true;
                lblTitulo.Text = "Gerenciar Leitos";
                divEditar.Visible = false;
            }

        }
        protected void btnAdicionar_Click(object sender, EventArgs e)
        {
            LimparCampos();
            txtTipo.Text = "adicionar";
            btnAcao.Text = "Adicionar";
            divListar.Visible = false;
            divEditar.Visible = true;
            lblTitulo.Text = "Adicionar";
            btnAcao.Visible = true;
            btnConfirmar.Visible = false;
        }
        protected void btnTabelaDados1_Click(object sender, EventArgs e)
        {
            LimparCampos();
            string acao = hfAcao1.Value;
            txtTipo.Text = (acao == "") ? txtTipo.Text : acao;
            string id = hfIdRegistro1.Value;
            txtID.Text = id;
            CarregarCombos();
            divListar.Visible = false;
            divEditar.Visible = true;

            LeitoInfo Info = new LeitoDAL().Selecionar(txtID.Text);

            ddlIDEquipamento.SelectedValue = Info.IDEquipamento;
            txtNumTotLeitoIntern.Text = Info.NumTotLeitoIntern;
            txtNumTotLeitoUTI.Text = Info.NumTotLeitoUTI;
            ddlObsLeito.SelectedIndex = ddlObsLeito.Items.IndexOf(ddlObsLeito.Items.FindByText(Info.DscObsLeitoUTI));
            ddlEquipamentoDsc.SelectedIndex = ddlEquipamentoDsc.Items.IndexOf(ddlEquipamentoDsc.Items.FindByText(Info.DscTpoEquipamento));
            

            switch (txtTipo.Text)
            {
                case "editar":
                    lblTitulo.Text = "Atualizar";
                    txtTipo.Text = "editar";
                    btnAcao.Text = "Atualizar";
                    btnConfirmar.Visible = false;
                    break;

                case "excluir":
                    ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                       "swalPadrao('Atenção!', 'Verifique os Dados Antes de Prosseguir', 'warning')", true);
                    txtTipo.Text = "excluir";
                    lblTitulo.Text = "Excluir";
                    btnAcao.Visible = false;
                    btnConfirmar.Visible = true;
                    txtNumTotLeitoIntern.Enabled = false;
                    txtNumTotLeitoUTI.Enabled = false;
                    ddlObsLeito.Enabled = false;
                    ddlEquipamentoDsc.Enabled = false;
                    ddlIDEquipamento.Enabled = false;
                    break;
            }
            ScriptManager.RegisterStartupScript(this, GetType(), "esconderLoading", "esconderLoading();", true);
        }
        protected void ddlIDEquipamento_SelectedIndexChanged(object sender, EventArgs e)
        {
            string selectedEquipamento = ddlIDEquipamento.SelectedValue;

        }
        protected void ddlEquipamentoDsc_SelectedIndexChanged(object sender, EventArgs e)
        {
            string selectedDscEquipamento = ddlEquipamentoDsc.SelectedValue;
        }
        private void CarregarGrid()
        {
            DataTable dt = new LeitoDAL().Listar();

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
            LeitoInfo Info = new LeitoInfo();
            Info.ID = txtID.Text;
            Info.IDEquipamento = ddlIDEquipamento.SelectedValue;
            Info.NumTotLeitoIntern = txtNumTotLeitoIntern.Text;
            Info.NumTotLeitoUTI = txtNumTotLeitoUTI.Text;
            Info.DscObsLeitoUTI = ddlObsLeito.SelectedItem.Text;
            Info.DscTpoEquipamento = ddlEquipamentoDsc.SelectedItem.Text;
            Info.IDTpoEquipamento = ddlEquipamentoDsc.SelectedValue;

            switch (txtTipo.Text)
            {
                case "adicionar":
                    new LeitoDAL().Incluir(Info);
                    ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                    "swalPadrao('Sucesso!', 'Inclusão efetuada com sucesso', 'success')", true);
                    break;
                case "editar":
                    new LeitoDAL().Alterar(Info);
                    ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                    "swalPadrao('Sucesso!', 'Alteração efetuada com sucesso', 'success')", true);
                    break;
            }
            LimparCampos();
            divListar.Visible = true;
            divEditar.Visible = false;
            lblTitulo.Text = "Gerenciar Leitos";
            btnConfirmar.Visible = false;
            CarregarGrid();
            CarregarCombos();
            ScriptManager.RegisterStartupScript(this, GetType(), "esconderLoading", "esconderLoanding();", true);
        }
        private void LimparCampos()
        {
            txtID.Text = string.Empty;
            ddlIDEquipamento.SelectedIndex = -1;
            txtNumTotLeitoIntern.Text = string.Empty;
            txtNumTotLeitoUTI.Text = string.Empty;
            ddlObsLeito.SelectedIndex = -1;
            ddlEquipamentoDsc.SelectedIndex = -1;
           


            ddlIDEquipamento.Enabled = true;
            txtTipo.Enabled =true;
            txtNumTotLeitoIntern.Enabled = true;
            txtNumTotLeitoUTI.Enabled = true;
            ddlObsLeito.Enabled = true;
            ddlEquipamentoDsc.Enabled = true;
            btnConfirmar.Enabled = true;
            
        }
        private bool Valida()
        {
            Validacao validador = new Validacao();
            if (txtTipo.Text == "editar")
            {
                if (!validador.ValidaTXT(this, txtID, "A identificação do registro (ID) deve ser informada.")) return false;
            }
            if (!validador.ValidaTXT(this, txtNumTotLeitoIntern, "O TOT deve ser informado.")) return false;
            if (!validador.ValidaTXT(this, txtNumTotLeitoUTI, "O número do leito de UTI deve ser informado.")) return false;
            if (!validador.ValidaDDL(this, ddlIDEquipamento, "O nome do equipamento deve ser informado.")) return false;
            if (!validador.ValidaDDL(this, ddlObsLeito, "A obs do leito deve ser informada.")) return false;
            if (!validador.ValidaDDL(this, ddlEquipamentoDsc, "A descrição do equipamento deve ser informada.")) return false;
            return true;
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
            lblTitulo.Text = "Gerenciar Leitos";
            divListar.Visible = true;
            divEditar.Visible = false;
            btnAcao.Visible = true;
            CarregarGrid();
            CarregarCombos();
            LimparCampos();
            ScriptManager.RegisterStartupScript(this, GetType(), "esconderLoading", "esconderLoading();", true);
        }
        private void Deletar()
        {
            ClientScript.RegisterClientScriptBlock(GetType(), "alert",
            "swalPadrao('Sucesso!', 'Exclusão Efetuada com sucesso', 'success')", true);
            new LeitoDAL().Deletar(txtID.Text);
            lblTitulo.Text = "Gerenciar Leitos";
            divListar.Visible = true;
            divEditar.Visible = false;
            CarregarGrid();
            CarregarCombos();
            LimparCampos();
            ScriptManager.RegisterStartupScript(this, GetType(), "esconderLoading", "esconderLoading();", true);
        }
        private void CarregarCombos()
        {
            DataTable dt1 = new LeitoDAL().ComboDscEquipamento();
            if (dt1.Rows.Count > 0)
            {
                ddlEquipamentoDsc.DataSource = dt1;
                ddlEquipamentoDsc.DataBind();
                ddlEquipamentoDsc.Items.Insert(0, new ListItem("Selecione", ""));
            }
            else
            {
                ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                       "swalPadrao('Atenção!', 'Nenhum tipo de descrição de equipamento encontrado.', 'warning')", true);
            }

            DataTable dt2 = new LeitoDAL().ComboEquipamento_ID();
            if (dt2.Rows.Count > 0)
            {
                ddlIDEquipamento.DataSource = dt2;
                ddlIDEquipamento.DataBind();
                ddlIDEquipamento.Items.Insert(0, new ListItem("Selecione", ""));
            }
            else
            {
                ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                       "swalPadrao('Atenção!', 'Nenhum equipamento encontrado.', 'warning')", true);
            }
        }
    }
}