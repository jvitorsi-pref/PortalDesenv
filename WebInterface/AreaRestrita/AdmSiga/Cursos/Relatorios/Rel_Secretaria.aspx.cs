using OracleDAL.AreaRestrita.Cursos;
using PortalSiga.OracleDAL.AreaRestrita.Cursos;
using PortalSiga.WebControls;
using System;
using System.Data;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace WebInterface.AreaRestrita.AdmSiga.Cursos.Relatorios
{
    public partial class Rel_Secretaria : PageBase
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            // Define qual permissão é necessária para acessar essa página
            PermissaoNecessaria = "AdminSiga";

            if (!IsPostBack)
            {
                CarregarCombos();
                divPesquisa.Visible = false;
                rptTabelaDados1.Visible = false;
            }
        }
        protected void ddlSecretarias_SelectedIndexChanged(object sender, EventArgs e)
        {
            ScriptManager.RegisterStartupScript(this, GetType(), "mostrarLoading", "mostrarLoading();", true);
            Pesquisar();
        }
        private void CarregarCombos()
        {
            ddlSecretarias.DataSource = new CursoAlunoDAL().ComboSecretaria();
            ddlSecretarias.DataBind();
            ddlSecretarias.Items.Insert(0, new ListItem("Selecione", "-1"));
        }
        private void Pesquisar()
        {
            string pSecretaria = (ddlSecretarias.SelectedItem.Text == "Selecione" ? "" : ddlSecretarias.SelectedItem.Text);
            divPesquisa.Visible = true;
            
            //Inscrito
            DataTable dt1 = new CursosRelatoriosDAL().ListarCursoSecretariaInscrito(pSecretaria);
            if (dt1.Rows.Count > 0)
            {
                rptTabelaDados1.DataSource = dt1;
                rptTabelaDados1.DataBind();
                lblTotal1.Text = "Total de registros: " + dt1.Rows.Count.ToString();
                rptTabelaDados1.Visible = true;
            }
            else
            {
                rptTabelaDados1.DataSource = null;
                rptTabelaDados1.DataBind();
                lblTotal1.Text = "Total de registros: " + dt1.Rows.Count.ToString();
                rptTabelaDados1.Visible = false;
            }
            
            //Realizado
            DataTable dt2 = new CursosRelatoriosDAL().ListarCursoSecretariaRealizado(pSecretaria);
            if (dt2.Rows.Count > 0)
            {
                rptTabelaDados2.DataSource = dt2;
                rptTabelaDados2.DataBind();
                lblTotal2.Text = "Total de registros: " + dt2.Rows.Count.ToString();
                rptTabelaDados2.Visible = true;
            }
            else
            {
                rptTabelaDados2.DataSource = null;
                rptTabelaDados2.DataBind();
                lblTotal2.Text = "Total de registros: " + dt2.Rows.Count.ToString();
                rptTabelaDados2.Visible = false;
            }

            //Ausente
            DataTable dt3 = new CursosRelatoriosDAL().ListarCursoSecretariaAusente(pSecretaria);
            if (dt3.Rows.Count > 0)
            {
                rptTabelaDados3.DataSource = dt3;
                rptTabelaDados3.DataBind();
                lblTotal3.Text = "Total de registros: " + dt3.Rows.Count.ToString();
                rptTabelaDados3.Visible = true;
            }
            else
            {
                rptTabelaDados3.DataSource = null;
                rptTabelaDados3.DataBind();
                lblTotal3.Text = "Total de registros: " + dt3.Rows.Count.ToString();
                rptTabelaDados3.Visible = false;
            }

            ScriptManager.RegisterStartupScript(this, GetType(), "esconderLoading", "esconderLoading();", true);
        }
        

    }
}