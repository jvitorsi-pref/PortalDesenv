using System;
using System.Data;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using PortalSiga.Model.AreaRestrita.Metadados;
using PortalSiga.OracleDAL.AreaRestrita.Metadados;
using PortalSiga.WebControls;

namespace WebInterface.AreaRestrita.AdmSiga.Metadados
{
    public partial class CamadasAlterar : PageBase
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            // Define qual permissão é necessária para acessar essa página
            PermissaoNecessaria = "AdminSiga";

            if (!IsPostBack)
            {
                DataTable dt = new CamadasDAL().ComboCamada();
                ddlCamada.DataSource = dt;
                ddlCamada.DataBind();
                ddlCamada.Items.Insert(0, new ListItem("Selecione", ""));
                dt = new TemaDAL().ComboTema();
                ddlTema.DataSource = dt;
                ddlTema.DataBind();
                ddlTema.Items.Insert(0, new ListItem("Selecione", ""));
            }
        }
        protected void ddlCamada_SelectedIndexChanged(object sender, EventArgs e)
        {
            CamadasInfo Info = new CamadasInfo();
            Info = new CamadasDAL().Selecionar(ddlCamada.SelectedItem.Value);
            ddlTema.SelectedIndex = ddlTema.Items.IndexOf(ddlTema.Items.FindByValue(Info.Tema));
        }
        protected void ddlTema_SelectedIndexChanged(object sender, EventArgs e)
        {
            if(ddlTema.SelectedItem.Value == "")
                btnAtualizar.Enabled = false;
            else
                btnAtualizar.Enabled = true;
        }
        protected void btnAtualizar_Click(object sender, EventArgs e)
        {
            try
            {
                new CamadasDAL().AlterarTema(ddlCamada.SelectedItem.Value, ddlTema.SelectedItem.Value);
                ddlCamada.Enabled = false;
                ddlTema.Enabled = false;
                ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                        "swalPadrao('Sucesso!', 'Alteração efetuada com sucesso', 'success')", true);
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