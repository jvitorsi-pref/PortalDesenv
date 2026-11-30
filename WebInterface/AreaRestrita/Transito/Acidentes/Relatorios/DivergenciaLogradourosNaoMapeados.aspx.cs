using PortalSiga.OracleDAL.AreaRestrita.Transito;
using PortalSiga.WebControls;
using System;
using System.Data;
using System.Web.UI.WebControls;

namespace WebInterface.AreaRestrita.Transito.Acidentes.Relatorios
{
    public partial class DivergenciaLogradourosNaoMapeados : PageBase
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

        protected void gdvNaoMapeado_PageIndexChanged(object source, DataGridPageChangedEventArgs e)
        {
            gdvNaoMapeado.CurrentPageIndex = e.NewPageIndex;
            Pesquisar();
        }
        private void Pesquisar()
        {
            DataTable dtNaoMapeado = new AcidentesDAL().DivergeNaoMapeado();
            int intTotal = dtNaoMapeado.Rows.Count;
            if (dtNaoMapeado.Rows.Count > 0)
            {
                gdvNaoMapeado.DataSource = dtNaoMapeado;
                gdvNaoMapeado.DataBind();
                lblTotal.Text = "Total de registros: " + intTotal;
            }
            else
            {
                lblTotal.Text = "Nenhum registro encontrado";
            }
        }
    }
}