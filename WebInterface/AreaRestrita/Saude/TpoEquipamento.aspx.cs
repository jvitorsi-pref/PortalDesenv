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
    public partial class TpoEquipamento : PageBase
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
                lblTitulo.Text = "Gerenciar Tipos de Equipamento";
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
                lblTitulo.Text = "Gerenciar Tipos de Equipamento";
                divEditar.Visible = false;
            }

        }
        protected void btnAdicionar_Click(object sender, EventArgs e)
        {
            LimparCampos();
            txtTipo.Text = "adicionar";
            divListar.Visible = false;
            divEditar.Visible = true;
            btnAcao.Text = "Adicionar";
            lblTitulo.Text = "Adicionar Tipo de Equipamento";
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

            TpoEquipamentoInfo Info = new TpoEquipamentoDAL().Selecionar(txtID.Text);

            ddlIDEquipamento.SelectedValue = Info.IdEquipamento;
            ddlEquipamentoDsc.SelectedValue = Info.IdTpoEquipamento;
            ddlEquipamentoDsc.SelectedItem.Text = Info.DscTpoEquipamento;


            switch (txtTipo.Text)
            {
                case "editar":
                    lblTitulo.Text = "Atualizar Tipo de Equipamento";
                    txtTipo.Text = "editar";
                    btnAcao.Text = "Atualizar";
                    btnConfirmar.Visible = false;
                    btnAcao.Visible = true;
                    break;

                case "excluir":
                    ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                       "swalPadrao('Atenção!', 'Verifique os Dados Antes de Prosseguir', 'warning')", true);
                    txtTipo.Text = "excluir";
                    lblTitulo.Text = "Excluir Tipo de Equipamento";
                    btnAcao.Visible = false;
                    btnConfirmar.Visible = true;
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
            lblTitulo.Text = "Gerenciar Tipos de Equipamento";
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
            new TpoEquipamentoDAL().Deletar(txtID.Text);
            lblTitulo.Text = "Gerenciar Tipos de Equipamento";
            divListar.Visible = true;
            divEditar.Visible = false;
            btnAcao.Visible = true;
            CarregarGrid();
            CarregarCombos();
            LimparCampos();
            ScriptManager.RegisterStartupScript(this, GetType(), "esconderLoading", "esconderLoading();", true);
        }
        private void CarregarGrid()
        {
            DataTable dt = new TpoEquipamentoDAL().Listar();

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
            TpoEquipamentoInfo Info = new TpoEquipamentoInfo();
            Info.ID = txtID.Text;
            Info.IdEquipamento = ddlIDEquipamento.SelectedValue;
            Info.IdTpoEquipamento = ddlEquipamentoDsc.SelectedValue;
            Info.DscTpoEquipamento = ddlEquipamentoDsc.SelectedItem.Text;

            switch (txtTipo.Text)
            {
                case "adicionar":
                    new TpoEquipamentoDAL().Incluir(Info);
                    ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                    "swalPadrao('Sucesso!', 'Inclusão efetuada com sucesso', 'success')", true);
                    break;
                case "editar":
                    new TpoEquipamentoDAL().Alterar(Info);
                    ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                    "swalPadrao('Sucesso!', 'Alteração efetuada com sucesso', 'success')", true);
                    break;
            }
            LimparCampos();
            divListar.Visible = true;
            divEditar.Visible = false;
            lblTitulo.Text = "Gerenciar Tipos de Equipamento";
            btnAcao.Visible = false;
            btnConfirmar.Visible = false;
            CarregarGrid();
            CarregarCombos();
            ScriptManager.RegisterStartupScript(this, GetType(), "esconderLoading", "esconderLoanding();", true);

        }
        private void LimparCampos()
        {
            txtID.Text = string.Empty;
            ddlIDEquipamento.SelectedIndex = -1;
            ddlEquipamentoDsc.SelectedIndex = -1;



            ddlIDEquipamento.Enabled = true;
            txtTipo.Enabled = true;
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
            if (!validador.ValidaDDL(this, ddlIDEquipamento, "O nome do equipamento deve ser informado.")) return false;
            if (!validador.ValidaDDL(this, ddlEquipamentoDsc, "O tipo de equipamento deve ser informado.")) return false;
            return true;
        }
        private void CarregarCombos()
        {
            DataTable dt1 = new TpoEquipamentoDAL().ComboDscEquipamento();
            if (dt1.Rows.Count > 0)
            {
                ddlEquipamentoDsc.DataSource = dt1;
                ddlEquipamentoDsc.DataBind();
                ddlEquipamentoDsc.Items.Insert(0, new ListItem("Selecione", ""));
            }
            else
            {
                ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                       "swalPadrao('Atenção!', 'Nenhum tipo de equipamento encontrado.', 'warning')", true);
            }

            DataTable dt2 = new TpoEquipamentoDAL().ComboEquipamento_ID();
            if(dt2.Rows.Count > 0)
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