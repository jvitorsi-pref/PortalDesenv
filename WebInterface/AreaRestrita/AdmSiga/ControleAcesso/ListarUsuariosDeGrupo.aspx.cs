using PortalSiga.OracleDAL.AreaRestrita.ControleAcesso;
using PortalSiga.WebControls;
using System;
using System.Data;
using System.Web.UI.WebControls;

namespace WebInterface.AreaRestrita.AdmSiga.ControleAcesso
{
    public partial class ListarUsuariosDeGrupo : PageBase
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            // Define qual permissão é necessária para acessar essa página
            PermissaoNecessaria = "AdminSiga";
            btnTabelaDados1.Attributes["data-clientid"] = btnTabelaDados1.ClientID;

            if (!IsPostBack)
            {
                CarregarCombo();
            }
        }
        private void CarregarCombo()
        {
            DataTable dt = new GrupoDAL().ComboGrupo();

            if (dt != null)
            {
                ddlGrupo.DataSource = dt;
                ddlGrupo.DataBind();
                ddlGrupo.Items.Insert(0, new ListItem("Selecione", ""));
            }
        }
        protected void ddlGrupo_SelectedIndexChanged(object sender, EventArgs e)
        {
            Pesquisar();
        }
        private void Pesquisar()
        {
            DataTable dt = new GrupoDAL().ListaUsrGrupo(ddlGrupo.SelectedItem.Value);

            if (dt != null && dt.Rows.Count > 0)
            {
                rptTabelaDados1.DataSource = dt;
                rptTabelaDados1.DataBind();
            }
            else
            {
                rptTabelaDados1.DataSource = null;
                rptTabelaDados1.DataBind();
            }
        }
    }
}