using PortalSiga.OracleDAL.AreaRestrita.Transito;
using PortalSiga.WebControls;
using System;
using System.Data;
using System.Web.UI.WebControls;

namespace WebInterface.AreaRestrita.Transito.Acidentes.Relatorios
{
    public partial class BoletinsNovosNaoMapeados : PageBase
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            // Define qual permissão é necessária para acessar essa página
            PermissaoNecessaria = "TransitoAcidentes";

            if (!IsPostBack)
            {
                Pesquisar();
            }
        }

        protected void gdvParaMapear_PageIndexChanged(object source, DataGridPageChangedEventArgs e)
        {
            gdvParaMapear.CurrentPageIndex = e.NewPageIndex;
            Pesquisar();
        }
        private void Pesquisar()
        {
            DataTable dtParaMapear = new AcidentesDAL().ListarParaMapear();
            int intTotal = dtParaMapear.Rows.Count;
            if (dtParaMapear.Rows.Count > 0)
            {
                gdvParaMapear.DataSource = dtParaMapear;
                gdvParaMapear.DataBind();
                lblTotal.Text = "Total de registros: " + intTotal;
            }
            else
            {
                lblTotal.Text = "Nenhum resultado encontrado";
            }
        }
    }
}