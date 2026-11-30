using PortalSiga.OracleDAL.AreaRestrita.AdmSiga.EAD;
using PortalSiga.WebControls;
using System;
using System.Data;

namespace WebInterface.AreaRestrita.Videoaulas
{
    public partial class AulasPORTAL : PageBase
    {

        protected void Page_Load(object sender, EventArgs e)
        {
            //Botão Voltar
            BotaoVoltar.Click += BotaoVoltar_Click;

            if (!IsPostBack)
            {
                CarregarDados();
            }
        }
        protected void BotaoVoltar_Click(object sender, EventArgs e)
        {
            Response.Redirect("~/AreaRestrita/MenuVideoAulas.aspx");
        }
        private void CarregarDados()
        {
            DataTable dt = new VideoAulasDAL().ListarPorTipo("PORTAL");
            if (dt.Rows.Count > 0)
            {
                DataView dvAulas = new DataView(dt);
                rpAulas.DataSource = dvAulas;
                rpAulas.DataBind();
            }
            else
            {
                ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                "swalPadrao('Atenção!', 'Nenhum registro encontrado.', 'warning')", true);
            }
        }
        private void PesquisarEAtualizar()
        {
            DataTable dt = new VideoAulasDAL().Pesquisar(txtPesquisar.Text);
            if (dt.Rows.Count > 0)
            {
                DataView dvAulas = new DataView(dt);
                rpAulas.DataSource = dvAulas;
                rpAulas.DataBind();
            }
            else
            {
                ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                "swalPadrao('Atenção!', 'Nenhum registro encontrado.', 'warning')", true);
            }
        }
        protected void btnPesquisar_Click(object sender, EventArgs e)
        {
            PesquisarEAtualizar();
        }

    }
}
