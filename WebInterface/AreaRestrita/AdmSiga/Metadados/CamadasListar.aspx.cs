using PortalSiga.WebControls;
using System;
using System.Data;
using System.Web;
using System.Web.UI;
using PortalSiga.OracleDAL.AreaRestrita.Metadados;
using System.Web.UI.WebControls;

namespace WebInterface.AreaRestrita.AdmSiga.Metadados
{
    public partial class CamadasListar : PageBase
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
                lblTitulo.Text = "Tema: " + Request.QueryString.Get("pIDTemaDescricao");
                txtIDTemaDescricao.Text = Request.QueryString.Get("pIDTemaDescricao");
                txtIDTema.Text = Request.QueryString.Get("pIDTema");
                Pesquisar();
            }
        }
        protected void btnAdicionar_Click(object sender, EventArgs e)
        {
            Response.Redirect("CamadasEditar.aspx?pTipo=Adicionar&pID=&pIDTema=" + txtIDTema.Text + "&pIDTemaDescricao=" + txtIDTemaDescricao.Text);
        }
        private void gdvGrid_ItemCommand(object source, System.Web.UI.WebControls.DataGridCommandEventArgs e)
        {
            if (e.CommandName == "ver")
            {
                Response.Redirect("CamadasEditar.aspx?pTipo=Ver&pID=" + e.Item.Cells[0].Text);
            }
            else if (e.CommandName == "edit")
            {
                Response.Redirect("CamadasEditar.aspx?pTipo=Editar&pID=" + e.Item.Cells[0].Text);
            }
        }
        private void Pesquisar()
        {
            DataTable dt = new CamadasDAL().ListarTema(txtIDTema.Text);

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
                "swalPadrao('Atenção!', 'Nenhuma camada para este Tema.', 'warning')", true);
            }
        }
    }
}