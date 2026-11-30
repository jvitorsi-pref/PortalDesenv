using PortalSiga.Model.AreaRestrita.PlanejUrbano;
using PortalSiga.OracleDAL.AreaRestrita.PlanejUrbano;
using PortalSiga.WebControls;
using System;
using System.Data;
using System.Web.UI;

namespace WebInterface.AreaRestrita.PlanejUrbano.DicionarioRuas
{
    public partial class DadosBairros : PageBase
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            // Define qual permissão é necessária para acessar essa página
            PermissaoNecessaria = "PlanejamentoUrbanoDicionario";
            //Botão Voltar
            BotaoVoltar.Click += BotaoVoltar_Click;
            btnTabelaDados1.Attributes["data-clientid"] = btnTabelaDados1.ClientID;

            if (!IsPostBack)
            {
                CarregarGrid();
                divEditar.Visible = false;
                lblTitulo.Text = "Gerenciar";
            }
        }
        protected void BotaoVoltar_Click(object sender, EventArgs e)
        {
            if (divListar.Visible)
            {
                Response.Redirect("~/AreaRestrita/PlanejUrbano/MenuDicionario.aspx");
            }
            else if (divEditar.Visible)
            {
                LimparCampos();
                divEditar.Visible = false;
                lblTitulo.Text = "Gerenciar";
                divListar.Visible = true;
            }
        }
        private void CarregarGrid()
        {
            DataTable dt = new DicionarioBairrosDAL().Listar();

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
        protected void btnTabelaDados1_Click(object sender, EventArgs e)
        {
            LimparCampos();
            string acao = hfAcao1.Value;
            txtTipo.Text = (acao == "") ? txtTipo.Text : acao;
            string id = hfIdRegistro1.Value;
            txtCodBairro.Text = id;

            divListar.Visible = false;
            divEditar.Visible = true;
            DicionarioBairrosInfo Info = new DicionarioBairrosInfo();
            Info = new DicionarioBairrosDAL().Selecionar(txtCodBairro.Text);
            txtNomBairro.Text = Info.NomBairro;
            txtHistoria.Text = Info.DscHistoria;
            txtLegislacao.Text = Info.DscLegislacao;
            txtLoteamentos.Text = Info.DscLoteamentos;
            txtFonte.Text = Info.DscFonte;

            if (txtTipo.Text == "editar")
            {
                btnAcao.Text = "Atualizar";
                btnAcao.Width = 150;
                lblTitulo.Text = "Atualizar";
            }
        }
        protected void btnAcao_Click(object sender, EventArgs e)
        {
            DicionarioBairrosInfo Info = new DicionarioBairrosInfo();
            switch (txtTipo.Text)
            {
                case "editar":
                    Info.CodBairro = txtCodBairro.Text;
                    Info.NomBairro = txtNomBairro.Text;
                    Info.DscHistoria = txtHistoria.Text;
                    Info.DscLegislacao = txtLegislacao.Text;
                    Info.DscLoteamentos = txtLoteamentos.Text;
                    Info.DscFonte = txtFonte.Text;
                    new DicionarioBairrosDAL().Alterar(Info);
                    ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                    "swalPadrao('Sucesso!', 'Alteração efetuada com sucesso', 'success')", true);
                    lblTitulo.Text = "Atualizar";
                    btnAcao.Visible = true;
                    CarregarGrid();
                    break;
            }
        }
        private void LimparCampos()
        {
            txtCodBairro.Text = string.Empty;
            txtNomBairro.Text = string.Empty;
            txtHistoria.Text = string.Empty;
            txtLegislacao.Text = string.Empty;
            txtLoteamentos.Text = string.Empty;
            txtFonte.Text = string.Empty;
            txtCodBairro.Enabled = false;
            txtNomBairro.Enabled = false;
            txtHistoria.Enabled = true;
            txtLegislacao.Enabled = true;
            txtLoteamentos.Enabled = true;
            btnAcao.Enabled = true;
        }
        public void descerpag(int n)
        {
            ScriptManager.RegisterStartupScript(this, GetType(), "scrollDown", $"window.scrollBy(0,{n});", true);
        }
        
    }
}