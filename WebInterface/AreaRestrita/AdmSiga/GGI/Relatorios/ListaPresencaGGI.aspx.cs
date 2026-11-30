using PortalSiga.OracleDAL.AreaRestrita.AdmSiga.GGI;
using PortalSiga.WebControls;
using System;
using System.Data;
using System.Web.UI;

namespace WebInterface.AreaRestrita.AdmSiga.GGI.Relatorios
{
    public partial class ListaPresencaGGI : PageBase
    {
        // ─────────────────────────────────────────────
        //  Page_Load
        // ─────────────────────────────────────────────
        protected void Page_Load(object sender, EventArgs e)
        {
            PermissaoNecessaria = "AdminSiga";

            if (!IsPostBack)
            {
                divImpressao.Visible = false;
                btnLimpar.Visible    = false;
            }
        }

        // ─────────────────────────────────────────────
        //  Botão "Gerar Lista"
        // ─────────────────────────────────────────────
        protected void btnGerar_Click(object sender, EventArgs e)
        {
            // Busca nomeados ativos ou todos, conforme checkbox
            DataTable dtNomeados = chkSomenteAtivos.Checked
                ? new GGINomeacaoDAL().ListarAtivos()
                : new GGINomeacaoDAL().Listar();

            if (dtNomeados == null || dtNomeados.Rows.Count == 0)
            {
                ScriptManager.RegisterStartupScript(this, GetType(), "esconderLoading", "esconderLoading();", true);
                ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                    "swalPadrao('Atenção!', 'Não há representantes nomeados para listar.', 'warning')", true);
                return;
            }

            // ── Cabeçalho do documento impresso ──
            string filtro = chkSomenteAtivos.Checked ? "Nomeações ativas" : "Todas as nomeações";

            lblInfoImpressao.Text =
                "<b>Filtro:</b> " + filtro + "&nbsp;&nbsp;&nbsp;" +
                "<b>Total de registros:</b> " + dtNomeados.Rows.Count;

            lblRodape.Text = "Gerado em: " + DateTime.Now.ToString("dd/MM/yyyy HH:mm") +
                             " &nbsp;|&nbsp; Santo André — SP";

            // ── Bind do Repeater de impressão ──
            // Ordena alfabeticamente pelo nome do representante
            dtNomeados.DefaultView.Sort = "NOM_NOMEADO ASC";
            rptListaImpressao.DataSource = dtNomeados.DefaultView;
            rptListaImpressao.DataBind();

            divImpressao.Visible = true;
            btnLimpar.Visible    = true;

            ScriptManager.RegisterStartupScript(this, GetType(), "esconderLoading", "esconderLoading();", true);

            // Rola até a lista gerada
            ScriptManager.RegisterStartupScript(this, GetType(), "scrollToList",
                "setTimeout(function(){ document.getElementById('divImpressao').scrollIntoView({behavior:'smooth'}); }, 300);", true);
        }

        // ─────────────────────────────────────────────
        //  Botão "Limpar" — reinicia a tela
        // ─────────────────────────────────────────────
        protected void btnLimpar_Click(object sender, EventArgs e)
        {
            divImpressao.Visible = false;
            btnLimpar.Visible    = false;

            rptListaImpressao.DataSource = null;
            rptListaImpressao.DataBind();

            lblInfoImpressao.Text = string.Empty;
            lblRodape.Text        = string.Empty;

            chkSomenteAtivos.Checked = true;
        }
    }
}
