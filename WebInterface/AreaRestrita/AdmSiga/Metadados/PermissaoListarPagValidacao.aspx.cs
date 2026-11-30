using System;
using System.Data;
using System.Web.UI.WebControls;
using PortalSiga.OracleDAL.AreaRestrita.Metadados;
using PortalSiga.WebControls;

namespace WebInterface.AreaRestrita.AdmSiga.Metadados
{
    public partial class PermissaoListarPagValidacao : PageBase
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            // Define qual permissão é necessária para acessar essa página
            PermissaoNecessaria = "AdminSiga";
            btnTabelaDados1.Attributes["data-clientid"] = btnTabelaDados1.ClientID;

            if (!IsPostBack)
            {
                CarregarTema();
                ddlTema.Enabled = true;
                trTema.Visible = true;
                ddlCamada.Enabled = false;
                trCamada.Visible = false;
                trGrid.Visible = false;
            }
        }
        protected void ddlTema_SelectedIndexChanged(object sender, EventArgs e)
        {
            ddlCamada.DataSource = new CamadasDAL().ListarCamadasTema(ddlTema.SelectedItem.Value);
            ddlCamada.DataBind();
            ddlCamada.Items.Insert(0, new ListItem("Selecione", ""));
            ddlCamada.Enabled = true;
            trCamada.Visible = true;
            ddlTema.Enabled = false;
            btnLimpar.Enabled = true;
        }
        protected void ddlCamada_SelectedIndexChanged(object sender, EventArgs e)
        {
            btnLimpar.Enabled = true;
            CarregarGrid();
        }
        private void CarregarTema()
        {
            ddlTema.DataSource = new TemaDAL().ComboTema();
            ddlTema.DataBind();
            ddlTema.Items.Insert(0, new ListItem("Selecione", ""));
            ddlTema.Enabled = true;
            trTema.Visible = true;
        }
        private void CarregarGrid()
        {
            DataTable dt1 = new PagValidacaoDAL().ListarUsuarioCamada(ddlCamada.SelectedItem.Value, ddlTema.SelectedItem.Value);
            if (dt1.Rows.Count > 0)
            {
                rptTabelaDados1.DataSource = dt1;
                rptTabelaDados1.DataBind();
                trGrid.Visible = true;
                ddlCamada.Enabled = false;
                btnLimpar.Enabled = true;
            }
            else
            {
                rptTabelaDados1.DataSource = null;
                rptTabelaDados1.DataBind();
                trGrid.Visible = false;
                ddlCamada.Enabled = true;
                btnLimpar.Enabled = true;
                ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                "swalPadrao('Atenção!', 'Não existem usuários com permissão nesta camada.', 'warning')", true);
            }
        }
        protected void btnLimpar_Click(object sender, EventArgs e)
        {
            ddlTema.Enabled = true;
            trTema.Visible = true;
            ddlCamada.Enabled = false;
            trCamada.Visible = false;
            trGrid.Visible = false;
            ddlTema.SelectedIndex = 0;
            ddlCamada.Items.Clear();
            ddlCamada.Items.Insert(0, new ListItem("Selecione", ""));
            ddlCamada.SelectedIndex = 0;
            rptTabelaDados1.DataSource = null;
            rptTabelaDados1.DataBind();
            btnLimpar.Enabled = false;
        }
        protected void btnTabelaDados1_Click(object sender, EventArgs e)
        {
            string acao = hfAcao1.Value;
            string id = hfIdRegistro1.Value;

            if (acao == "excluir")
            {
                new PagValidacaoDAL().Remover(id, ddlCamada.SelectedItem.Value);
                CarregarGrid();

                ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                "swalPadrao('Sucesso!', 'Exclusão efetuada com sucesso.', 'success')", true);
            }
        }


    }
}