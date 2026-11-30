using PortalSiga.WebControls;
using System;
using System.Data;
using PortalSiga.OracleDAL.AreaRestrita.Metadados;

namespace WebInterface.AreaRestrita.AdmSiga.Metadados
{
    public partial class DirecionamentoMetadadoListar : PageBase
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            // Define qual permissão é necessária para acessar essa página
            PermissaoNecessaria = "AdminSiga";
            btnTabelaDados1.Attributes["data-clientid"] = btnTabelaDados1.ClientID;

            if (!IsPostBack)
            {
                Pesquisar();
            }
        }
        protected void btnAdicionar_Click(object sender, EventArgs e)
        {
            Response.Redirect("DirecionamentoMetadadoEditar.aspx?pTipo=Adicionar&pID=");
        }
        protected void btnTabelaDados1_Click(object sender, EventArgs e)
        {
            string acao = hfAcao1.Value;
            string id = hfIdRegistro1.Value;

            if (acao == "editar")
            {
                Response.Redirect("DirecionamentoMetadadoEditar.aspx?pTipo=Atualizar&pID=" + id);
            }
            else if (acao == "excluir")
            {
                Response.Redirect("DirecionamentoMetadadoEditar.aspx?pTipo=Excluir&pID=" + id);
            }
        }
        private void Pesquisar()
        {
            DataTable dt = new DirecionamentoMetadadoDAL().Listar();

            if (dt.Rows.Count > 0)
            {
                rptTabelaDados1.DataSource = dt;
                rptTabelaDados1.DataBind();
            }
            else
            {
                ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                "swalPadrao('Atenção!', 'Nenhum registro encontrado.', 'warning')", true);
            }
        }
    }
}