using PortalSiga.OracleDAL.AreaRestrita.Metadados;
using PortalSiga.WebControls;
using System;
using System.Data;
using System.Web.UI.WebControls;

namespace WebInterface.AreaRestrita.AdmSiga.Metadados
{
    public partial class CategoriasListar : PageBase
    {
        override protected void OnInit(EventArgs e)
        {
            InitializeComponent();
            base.OnInit(e);
        }
        private void InitializeComponent()
        {
            gdvGrid.ItemCommand += new System.Web.UI.WebControls.DataGridCommandEventHandler(gdvGrid_ItemCommand);
        }
        protected void Page_Load(object sender, EventArgs e)
        {
            // Define qual permissão é necessária para acessar essa página
            PermissaoNecessaria = "AdminSiga";

            if (!IsPostBack)
            {
                CarregarCombo();
                lblTitulo.Text = "Tema: " + Request.QueryString.Get("pIDTemaDescricao");
                txtIDTema.Text = Request.QueryString.Get("pIDTema");
                Pesquisar();
            }
        }
        private void gdvGrid_ItemCommand(object source, System.Web.UI.WebControls.DataGridCommandEventArgs e)
        {
            if (e.CommandName == "del")
            {
                new CategoriasTematicasDAL().ExcluirCategoria(txtIDTema.Text, e.Item.Cells[0].Text);
                ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                "swalPadrao('Sucesso!', 'Categoria exlcuída com sucesso', 'success')", true);
                Pesquisar();
            }
        }
        protected void btnAddCategoria_Click(object sender, EventArgs e)
        {
            if(ddlCategoria.SelectedItem.Value != "-1")
            {
                new CategoriasTematicasDAL().IncluirCategoria(txtIDTema.Text, ddlCategoria.SelectedItem.Value);
                ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                "swalPadrao('Sucesso!', 'Categoria incluída com sucesso', 'success')", true);
                Pesquisar();
            }
            else
            {
                ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                "swalPadrao('Atenção!', 'Selecione uma categoria para adicionar.', 'warning')", true);
            }
        }
        private void CarregarCombo()
        {
            DataTable dt1 = new CategoriasTematicasDAL().ComboCategoria();
            ddlCategoria.DataSource = dt1;
            ddlCategoria.DataBind();
            ddlCategoria.Items.Insert(0, new ListItem("Selecione", "-1"));
        }
        private void Pesquisar()
        {
            DataTable dt = new CategoriasTematicasDAL().ListaCategorias(txtIDTema.Text);

            if (dt.Rows.Count > 0)
            {
                gdvGrid.DataSource = dt;
                gdvGrid.DataBind();
            }
            else
            {
                ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                "swalPadrao('Atenção!', 'Nenhuma categoria para este Tema.', 'warning')", true);
            }
        }

    }
}