using PortalSiga.WebControls;
using System;
using PortalSiga.OracleDAL.AreaRestrita.Metadados;
using System.Data;
using System.Web.UI.WebControls;

namespace WebInterface.AreaRestrita.AdmSiga.Metadados
{
    public partial class TemaCamadaCategoriaListar : PageBase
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
                Pesquisar();
            }
        }
        protected void btnAdicionar_Click(object sender, EventArgs e)
        {
            Response.Redirect("TemaEditar.aspx?pTipo=Adicionar&pIDTema=");
        }
        private void Pesquisar()
        {
            DataTable dt = new TemaDAL().Listar();

            if (dt.Rows.Count > 0)
            {
                gdvGrid.DataSource = dt;
                gdvGrid.DataBind();

                foreach (DataGridItem row in gdvGrid.Items)
                {
                    if (row.Cells[4].Text == "true")
                    {
                        row.Cells[4].Text = "<img src='../../../Includes/Icones/ico_Aprovado.png' border='O' alt='Ativo'>";
                    }
                    else if (row.Cells[4].Text == "false")
                    {
                        row.Cells[4].Text = "<img src='../../../Includes/Icones/ico_Reprovado.png' border='O' alt='Inativo'>";
                    }
                    else
                    {
                        row.Cells[4].Text = "";
                    }
                }
            }
            else
            {
                ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                "swalPadrao('Atenção!', 'Nenhum registro encontrado.', 'warning')", true);
            }
        }
        private void gdvGrid_ItemCommand(object source, System.Web.UI.WebControls.DataGridCommandEventArgs e)
        {
            if (e.CommandName == "ver")
            {
                Response.Redirect("TemaCamadaCategoriaVer.aspx?pIDTema=" + e.Item.Cells[0].Text);
            }
            else if (e.CommandName == "editar")
            {
                Response.Redirect("TemaEditar.aspx?pTipo=Editar&pIDTema=" + e.Item.Cells[0].Text);
            }
            else if (e.CommandName == "camadas")
            {
                Response.Redirect("CamadasListar.aspx?pIDTema=" + e.Item.Cells[0].Text + "&pIDTemaDescricao=" + e.Item.Cells[3].Text);
            }
            else if (e.CommandName == "categorias")
            {
                Response.Redirect("CategoriasListar.aspx?pIDTema=" + e.Item.Cells[0].Text + "&pIDTemaDescricao=" + e.Item.Cells[3].Text);
            }
        }
        protected void btnAlterar_Click(object sender, EventArgs e)
        {
            Response.Redirect("CamadasAlterar.aspx");
        }
    }
}