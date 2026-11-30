using System;
using System.Data;
using System.Web.UI.WebControls;
using PortalSiga.OracleDAL.AreaRestrita.ControleAcesso;
using System.Web;
using PortalSiga.OracleDAL.AreaRestrita.Metadados;
using PortalSiga.WebControls;

namespace WebInterface.AreaRestrita.AdmSiga.Metadados
{
    public partial class PermissaoPagValidacao : PageBase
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
            if (!IsPostBack)
            {
                // Define qual permissão é necessária para acessar essa página
                PermissaoNecessaria = "AdminSiga";
                Carrega_Usuarios();
                ddlTema.Enabled = false;
                ddlCamada.Enabled = false;
                btnIncluir.Enabled = false;
                trGrid.Visible = false;
                trTema.Visible = false;
                trCamada.Visible = false;
            }
        }
        private void Carrega_Usuarios()
        {
            DataTable dtLista = new UsuariosDAL().Listar();
            lstUsuario.DataSource = dtLista;
            lstUsuario.DataBind();
            lstUsuario.Items.Insert(0, new ListItem("Selecione", ""));
        }
        protected void lstUsuario_SelectedIndexChanged(object sender, EventArgs e)
        {
            lstUsuario.Enabled = false;
            btnLimpar.Enabled = true;
            CarregarGrid();
            DataTable dt = new TemaDAL().ComboTema();
            ddlTema.DataSource = dt;
            ddlTema.DataBind();
            ddlTema.Items.Insert(0, new ListItem("Selecione", ""));
            ddlTema.Enabled = true;
            trTema.Visible = true;
        }
        private void CarregarGrid()
        {
            DataTable dt1 = new PagValidacaoDAL().Listar(lstUsuario.SelectedItem.Value);
            if (dt1.Rows.Count > 0)
            {
                gdvDados.DataSource = dt1;
                gdvDados.DataBind();
                trGrid.Visible = true;
            }
            else
            {
                gdvDados.DataSource = null;
                gdvDados.DataBind();
                trGrid.Visible = false;
            }
        }
        protected void ddlTema_SelectedIndexChanged(object sender, EventArgs e)
        {
            DataTable dt = new CamadasDAL().ListarCamadasTema(ddlTema.SelectedItem.Value);
            ddlCamada.DataSource = dt;
            ddlCamada.DataBind();
            ddlCamada.Items.Insert(0, new ListItem("Selecione", ""));
            ddlCamada.Enabled = true;
            trCamada.Visible = true;
        }
        protected void ddlCamada_SelectedIndexChanged(object sender, EventArgs e)
        {
            btnIncluir.Enabled = true;
        }
        protected void btnIncluir_Click(object sender, EventArgs e)
        {
            if (ddlTema.SelectedItem.Value != "")
            {
                if (ddlCamada.SelectedItem.Value != "")
                {
                    DataTable dt = new PagValidacaoDAL().Existe(lstUsuario.SelectedItem.Value, ddlCamada.SelectedItem.Value);
                    if (dt.Rows.Count > 0)
                    {
                        ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                        "swalPadrao('Atenção!', 'O metadados desta camada já está vínculado a este usuário.', 'warning')", true);
                    }
                    else
                    {
                        try
                        {
                            new PagValidacaoDAL().Incluir(lstUsuario.SelectedItem.Value, ddlCamada.SelectedItem.Value);
                            CarregarGrid();
                            ddlTema.Enabled = true;
                            ddlCamada.Enabled = false;
                            btnIncluir.Enabled = false;
                            ddlTema.SelectedIndex = ddlTema.Items.IndexOf(ddlTema.Items.FindByValue(""));
                            ddlCamada.SelectedIndex = ddlCamada.Items.IndexOf(ddlCamada.Items.FindByValue(""));
                        }
                        catch (Exception ex)
                        {
                            ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                            "swalPadrao('Erro!', 'Erro:" + ex.Message + "', 'error')", true);
                            return;
                        }
                    }
                }
            }
        }
        protected void btnLimpar_Click(object sender, EventArgs e)
        {
            lstUsuario.Enabled = true;
            lstUsuario.SelectedIndex = lstUsuario.Items.IndexOf(lstUsuario.Items.FindByValue(""));
            btnLimpar.Enabled = false;
            ddlTema.Enabled = false;
            ddlCamada.Enabled = false;
            btnIncluir.Enabled = false;
            trGrid.Visible = false;
            trTema.Visible = false;
            trCamada.Visible = false;
        }
        private void gdvDados_ItemCommand(object source, System.Web.UI.WebControls.DataGridCommandEventArgs e)
        {
            if (e.CommandName == "delete")
            {
                new PagValidacaoDAL().Remover(lstUsuario.SelectedItem.Value, e.Item.Cells[0].Text);
                CarregarGrid();
                ddlTema.Enabled = true;
                ddlCamada.Enabled = false;
                btnIncluir.Enabled = false;
                ddlTema.SelectedIndex = ddlTema.Items.IndexOf(ddlTema.Items.FindByValue(""));
                ddlCamada.SelectedIndex = ddlCamada.Items.IndexOf(ddlCamada.Items.FindByValue(""));
            }
        }
    }
}