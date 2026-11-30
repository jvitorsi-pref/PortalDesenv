using PortalSiga.Model.AreaRestrita.Metadados;
using PortalSiga.OracleDAL.AreaRestrita.Metadados;
using PortalSiga.WebControls;
using System;
using System.Data;

namespace WebInterface.AreaRestrita.AdmSiga.Metadados
{
    public partial class TemaCamadaCategoriaVer : PageBase
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            // Define qual permissão é necessária para acessar essa página
            PermissaoNecessaria = "AdminSiga";

            if (!IsPostBack)
            {
                txtIDTema.Text = Request.QueryString.Get("pIDTema");
                Carregar();
            }
        }
        private void Carregar()
        {
            string strCamadas = string.Empty;
            string strCategorias = string.Empty;

            TemaInfo Info = new TemaInfo();
            Info = new TemaDAL().Selecionar(txtIDTema.Text);
            txtNomTema.Text = Info.Nome;
            txtAtivo.Text = Info.Ativo == "true" ? "SIM":"NÃO";

            DataTable dtCamadas = new CamadasDAL().ListarCamadas(txtIDTema.Text);
            if(dtCamadas.Rows.Count > 0)
            {
                strCamadas = "<div class='col-83' style='text-align:left;'><b>Nome</b></div>";
                strCamadas += "<div class='col-16' style='text-align:left;'><b>Ativo</b></div>";
                strCamadas += "<hr>";

                foreach (DataRow dr in dtCamadas.Rows)
                {
                    strCamadas += "<div class='col-83' style='text-align:left;'>" + dr["NOME"].ToString() + "</div>";
                    strCamadas += "<div class='col-16' style='text-align:left;'>";
                    strCamadas += dr["ATIVA"].ToString() == "true" ? "<img src='../../../Includes/Icones/ico_Aprovado.png' border='O' alt='Ativo'>" : "<img src='../../includes/Icones/ico_Reprovado.png' border='O' alt='Inativo'>";
                    strCamadas += "</div><hr>";
                }
            }
            lblCamadas.Text = strCamadas;

            DataTable dtCategorias = new CategoriasTematicasDAL().ListaCategorias(txtIDTema.Text);
            if (dtCategorias.Rows.Count > 0)
            {
                foreach (DataRow dr in dtCategorias.Rows)
                {
                    strCategorias += "<div class='col-100' style='text-align:left;'>" + dr["CATEGORIA"].ToString() + "</div><hr>";
                }
            }
            lblCategorias.Text = strCategorias;

        }
    }
}