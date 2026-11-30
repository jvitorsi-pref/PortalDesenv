using PortalSiga.OracleDAL.AreaRestrita.Cursos;
using PortalSiga.WebControls;
using System;
using System.Data;
using System.Web;
using System.Web.UI;
using PortalSiga.Model.AreaRestrita.Cursos;

namespace WebInterface.AreaRestrita.AdmSiga.Cursos
{
    public partial class ListarCursos : PageBase
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            // Define qual permissão é necessária para acessar essa página
            PermissaoNecessaria = "AdminSiga";

            if (!IsPostBack)
            {
                Pesquisar();
            }
        }
        private void Pesquisar()
        {
            DataTable dt = new CursoCadastroDAL().Listar();
            if (dt.Rows.Count > 0)
            {
                rptTabelaDados1.DataSource = dt;
                rptTabelaDados1.DataBind();
            }
            else
            {
                rptTabelaDados1.DataSource = null;
                rptTabelaDados1.DataBind();
                ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                "swalPadrao('Atenção!', 'Nenhum registro encontrado.', 'warning')", true);
            }
        }
        protected void btnTabelaDados1_Click(object sender, EventArgs e)
        {
            switch (hfAcao1.Value)
            {
                case "editar":
                    CursoCadastroInfo info = new CursoCadastroDAL().Selecionar(hfIdRegistro1.Value);

                    if (info == null)
                    {
                        ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                        "swalPadrao('Atenção!', 'Este curso não possui módulos cadastrados.', 'warning')", true);
                        return;
                    }

                    Response.Redirect("CursoCadastrar.aspx?pTipo=Editar&pID=" + hfIdRegistro1.Value);
                    break;

                case "ver":
                    Response.Redirect("CursoModulo.aspx?pID=" + hfIdRegistro1.Value);
                    break;

                case "excluir":
                    new CursoCadastroDAL().Excluir(hfIdRegistro1.Value);
                    ClientScript.RegisterClientScriptBlock(GetType(), "alert", "swalPadrao('Sucesso!', 'Curso excluido com sucesso.', 'sucess')", true);

                    Pesquisar();
                    break;
            }
        }
        protected void btnNovo_Click(object sender, EventArgs e)
        {
            Response.Redirect("CursoCadastrar.aspx?pTipo=Adicionar&pID=");
        }
    }
}