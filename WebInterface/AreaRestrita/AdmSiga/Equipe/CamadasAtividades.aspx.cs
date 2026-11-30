using System;
using System.Data;
using System.Web.UI.WebControls;
using PortalSiga.WebControls;
using PortalSiga.OracleDAL.AreaRestrita.AdmSiga.Equipe;

namespace WebInterface.AreaRestrita.AdmSiga.Equipe
{
    public partial class CamadasAtividades : PageBase
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            PermissaoNecessaria = "AdminSiga";
            BotaoVoltar.Click += BotaoVoltar_Click;

            if (!IsPostBack)
            {
                CarregarGrids();
            }
        }

        protected void BotaoVoltar_Click(object sender, EventArgs e)
        {
            Response.Redirect("~/AreaRestrita/AdmSiga/MenuEquipe.aspx");
        }

        private void CarregarGrids()
        {
            DataTable dtTodasCamadas = new AtividadesDAL().ListarAtividadesCamadasPorSituacao();

            if (dtTodasCamadas != null && dtTodasCamadas.Rows.Count > 0)
            {
                if (dtTodasCamadas.Columns.Contains("DSC_SITUACAO") && dtTodasCamadas.Columns.Contains("ID_SITUACAO"))
                {
                    dtTodasCamadas.Columns["DSC_SITUACAO"].ReadOnly = false;
                    dtTodasCamadas.Columns["DSC_SITUACAO"].MaxLength = 50;
                    foreach (DataRow row in dtTodasCamadas.Rows)
                    {
                        switch (Convert.ToInt32(row["ID_SITUACAO"]))
                        {
                            case 1: row["DSC_SITUACAO"] = "Idealização"; break;
                            case 2: row["DSC_SITUACAO"] = "A Iniciar"; break;
                            case 3: row["DSC_SITUACAO"] = "Em Andamento"; break;
                            case 4: row["DSC_SITUACAO"] = "Com Pendência"; break;
                            case 5: row["DSC_SITUACAO"] = "Em Validação"; break;
                            case 6: row["DSC_SITUACAO"] = "Aguardando Aprovação"; break;
                            case 7: row["DSC_SITUACAO"] = "Histórico"; break;
                        }
                    }
                }
                VincularGrid(gvIdealizacao, dtTodasCamadas, 1);
                VincularGrid(gvNovo, dtTodasCamadas, 2);
                VincularGrid(gvProgresso, dtTodasCamadas, 3);
                VincularGrid(gvPendencia, dtTodasCamadas, 4);
                VincularGrid(gvTeste, dtTodasCamadas, 5);
                VincularGrid(gvFinalizado, dtTodasCamadas, 6);
                VincularGrid(gvAprovado, dtTodasCamadas, 7);
            }
            else
            {
                VincularGrid(gvIdealizacao, null, 1);
                VincularGrid(gvNovo, null, 2);
                VincularGrid(gvProgresso, null, 3);
                VincularGrid(gvPendencia, null, 4);
                VincularGrid(gvTeste, null, 5);
                VincularGrid(gvFinalizado, null, 6);
                VincularGrid(gvAprovado, null, 7);
            }
        }

        private void VincularGrid(GridView gv, DataTable dtOrigem, int idSituacao)
        {
            if (dtOrigem != null)
            {
                DataView dv = new DataView(dtOrigem);
                dv.RowFilter = $"ID_SITUACAO = {idSituacao}";
                gv.DataSource = dv;
            }
            else
            {
                gv.DataSource = null;
            }

            gv.DataBind();

            // Ativa o cabeçalho <thead> para a estilização da classe DtaGrid
            if (gv.Rows.Count > 0)
            {
                gv.UseAccessibleHeader = true;
                gv.HeaderRow.TableSection = TableRowSection.TableHeader;
            }
        }
    }
}