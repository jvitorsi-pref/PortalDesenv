using System;
using System.Data;
using System.Web.UI.WebControls;
using PortalSiga.OracleDAL.AreaRestrita.Metadados;
using PortalSiga.WebControls;

namespace WebInterface.AreaRestrita.AdmSiga.Metadados
{
    public partial class PermissaoListarMetadados : PageBase
    {
        override protected void OnInit(EventArgs e)
        {

            InitializeComponent();
            base.OnInit(e);
        }
        private void InitializeComponent()
        {
            gdvDados.ItemCommand += new System.Web.UI.WebControls.DataGridCommandEventHandler(gdvDados_ItemCommand);
        }
        protected void Page_Load(object sender, EventArgs e)
        {
            // Define qual permissão é necessária para acessar essa página
            PermissaoNecessaria = "AdminSiga";

            if (!IsPostBack)
            {
                CarregarTema();
                ddlTema.Enabled = true;
                trTema.Visible = true;
                ddlCamada.Enabled = false;
                trCamada.Visible = false;
                trGrid.Visible = false;
                btnLimpar.Enabled = true;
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
            DataTable dt1 = new MetaUsuarioDAL().ListarUsuarioCamada(ddlCamada.SelectedItem.Value,ddlTema.SelectedItem.Value);
            if (dt1.Rows.Count > 0)
            {
                gdvDados.DataSource = dt1;
                gdvDados.DataBind();
                trGrid.Visible = true;
                ddlCamada.Enabled = false;
            }
            else
            {
                gdvDados.DataSource = null;
                gdvDados.DataBind();
                trGrid.Visible = false;
                ddlCamada.Enabled = true;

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
            gdvDados.DataSource = null;
            gdvDados.DataBind();
            btnLimpar.Enabled = false;
        }
        private void gdvDados_ItemCommand(object source, System.Web.UI.WebControls.DataGridCommandEventArgs e)
        {
            if (e.CommandName == "delete")
            {
                new MetaUsuarioDAL().Remover(e.Item.Cells[3].Text, ddlCamada.SelectedItem.Value);
                CarregarGrid();
                ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                "swalPadrao('Sucesso!', 'Exclusão efetuada com sucesso.', 'success')", true);
            }
        }
    }
}