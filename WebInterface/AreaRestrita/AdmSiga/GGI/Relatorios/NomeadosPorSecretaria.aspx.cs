using PortalSiga.OracleDAL.AreaRestrita.AdmSiga.GGI;
using PortalSiga.WebControls;
using System;
using System.Data;
using System.Linq;
using System.Web.UI.WebControls;

namespace WebInterface.AreaRestrita.AdmSiga.GGI.Relatorios
{
    public partial class NomeadosPorSecretaria : PageBase
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            // Define qual permissão é necessária para acessar essa página
            PermissaoNecessaria = "AdminSiga";
            //Botão Voltar
            BotaoVoltar.Click += BotaoVoltar_Click;

            if (!IsPostBack)
            {
                CarregarDados();
            }
        }
        protected void BotaoVoltar_Click(object sender, EventArgs e)
        {
            Response.Redirect("~/AreaRestrita/AdmSiga/GGI/MenuRelatorios.aspx");
        }
        private void CarregarDados()
        {
            DataTable dtSecretarias = new GGINomeacaoDAL().ComboSecretariasAtivas(); // todas as secretarias
            DataTable dtNomeados = new GGINomeacaoDAL().ListarAtivos();        // nomeações ativas

            var listaFinal = dtSecretarias.AsEnumerable()
                .Select(sec =>
                {
                    string nomeSecretaria = sec.Field<string>("DSC");

            // Filtra os nomeados da secretaria atual
            var nomeados = dtNomeados.AsEnumerable()
                        .Where(n => n.Field<string>("NOM_SECRETARIA") == nomeSecretaria);

                    DataTable dtGrupo = nomeados.Any() ? nomeados.CopyToDataTable() : null;

                    return new
                    {
                        DSC = nomeSecretaria,
                        Dados = dtGrupo
                    };
                }).ToList();

            rpTabelas.DataSource = listaFinal;
            rpTabelas.DataBind();
        }
        protected void rpTabelas_ItemDataBound(object sender, RepeaterItemEventArgs e)
        {
            if (e.Item.ItemType == ListItemType.Item || e.Item.ItemType == ListItemType.AlternatingItem)
            {
                var dados = (dynamic)e.Item.DataItem;

                Repeater rptNomeacoes = (Repeater)e.Item.FindControl("rptNomeacoes");

                if (dados.Dados != null && dados.Dados.Rows.Count > 0)
                {
                    rptNomeacoes.DataSource = dados.Dados;
                    rptNomeacoes.DataBind();
                }
            }
        }

    }
}