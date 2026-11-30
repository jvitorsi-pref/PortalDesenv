using PortalSiga.WebControls;
using System;
using System.Data;
using System.Web;
using System.Web.UI;
using PortalSiga.OracleDAL.AreaRestrita.Metadados;

namespace WebInterface.AreaRestrita.AdmSiga.Metadados
{
    public partial class PalavraChaveListar : PageBase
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
            Response.Redirect("PalavraChaveEditar.aspx?pTipo=Adicionar&pID=");
        }
        private void gdvGrid_ItemCommand(object source, System.Web.UI.WebControls.DataGridCommandEventArgs e)
        {
            if (e.CommandName == "update")
            {
                Response.Redirect("PalavraChaveEditar.aspx?pTipo=Atualizar&pID=" + e.Item.Cells[0].Text);
            }
            else if (e.CommandName == "delete")
            {
                Response.Redirect("PalavraChaveEditar.aspx?pTipo=Excluir&pID=" + e.Item.Cells[0].Text);
            }
        }
        private void Pesquisar()
        {
            DataTable dt = new PalavraChaveDAL().Listar();

            if (dt.Rows.Count > 0)
            {
                gdvGrid.DataSource = dt;
                gdvGrid.DataBind();
            }
            else
            {
                ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                "swalPadrao('Atenção!', 'Nenhum registro encontrado.', 'warning')", true);
            }
        }
    }
}