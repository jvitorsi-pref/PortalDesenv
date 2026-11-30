using PortalSiga.OracleDAL.AreaRestrita.CadastroFiscal;
using PortalSiga.WebControls;
using System;
using System.Data;
using System.Web.UI;

namespace WebInterface.AreaRestrita.CadastroFiscal
{
    public partial class LoteCondominio : PageBase
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            // Define qual permissão é necessária para acessar essa página
            PermissaoNecessaria = "CadastroFiscal";
            //Botão Voltar
            BotaoVoltar.Click += BotaoVoltar_Click;

            if (!IsPostBack)
            {
                divBotoes.Visible = false;
                divGeometria.Visible = false;
            }
        }
        protected void BotaoVoltar_Click(object sender, EventArgs e)
        {
            Response.Redirect("~/AreaRestrita/MenuCadastroFiscal.aspx");
        }
        protected void btnGerar_Click(object sender, EventArgs e)
        {
            try
            {
                string selecionadosStr = hfSelecionados.Value;
                int totalSelecionados = int.TryParse(hfTotalSelecionados.Value, out int t) ? t : 0;

                if (totalSelecionados == 0)
                {
                    ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                    "swalPadrao('Atenção!', 'Não existe nenhuma classificação selecionada.', 'warning')", true);
                    return;
                }

                DataTable dtExisteOrigem = new LoteDAL().ExisteLoteOrig(txtSetor.Text, txtQuadra.Text, txtLote.Text);
                if (dtExisteOrigem.Rows.Count <= 0)
                {
                    ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                    "swalPadrao('Atenção!', 'A classificação de origem não foi desenhada. Verifique no GeoMedia a classificação de ORIGEM.', 'warning')", true);
                    return;
                }

                DataTable dtExisteDestino = new LoteDAL().ExisteLoteHist(txtSetor.Text, txtQuadra.Text, txtLote.Text);
                if (dtExisteDestino.Rows.Count <= 0)
                {
                    new LoteDAL().GerarLoteHistorico(Convert.ToInt32(txtSetor.Text), Convert.ToInt32(txtQuadra.Text), Convert.ToInt32(txtLote.Text));
                }
                // Processa os IDs selecionados
                string[] idsSelecionados = selecionadosStr.Split(new[] { ',' }, StringSplitOptions.RemoveEmptyEntries);

                foreach (string idStr in idsSelecionados)
                {
                    string[] partes = idStr.Split('.');
                    if (partes.Length == 3 &&
                        int.TryParse(partes[0], out int setor) &&
                        int.TryParse(partes[1], out int quadra) &&
                        int.TryParse(partes[2], out int lote))
                    {
                        new LoteDAL().GerarLoteDestino(setor, quadra, lote,
                                             Convert.ToInt32(txtSetor.Text), Convert.ToInt32(txtQuadra.Text), Convert.ToInt32(txtLote.Text));
                    }
                }

                DataTable dt = new LoteDAL().ListarLoteDestino(txtSetor.Text, txtQuadra.Text, txtLote.Text);
                if (dt.Rows.Count > 0)
                {
                    rptTabelaDados1.DataSource = dt;
                    rptTabelaDados1.DataBind();
                    btnMarcar.Text = (btnMarcar.Text == "Marcar Todos" ? "Desmarcar Todos" : "Marcar Todos");

                    ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                    "swalPadrao('Sucesso!', 'Classificações geradas com sucesso.', 'success')", true);
                }
                else
                {
                    Limpar();
                    ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                    "swalPadrao('Atenção!', 'Não há mais classificações para gerar desta origem.', 'warning')", true);
                }
                ScriptManager.RegisterStartupScript(this, GetType(), "esconderLoading", "esconderLoading();", true);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        protected void btnLimpar_Click(object sender, EventArgs e)
        {
            Limpar();
        }
        private void Limpar()
        {
            rptTabelaDados1.DataSource = null;
            rptTabelaDados1.DataBind();
            divGeometria.Visible = false;
            divBotoes.Visible = false;
            divPesquisar.Visible = true;
            txtSetor.Enabled = true;
            txtQuadra.Enabled = true;
            txtLote.Enabled = true;
            btnClassificacao.Visible = true;
            txtSetor.Text = string.Empty;
            txtQuadra.Text = string.Empty;
            txtLote.Text = string.Empty;
            btnMarcar.Text = "Marcar Todos";
        }
        protected void btnClassificacao_Click(object sender, EventArgs e)
        {
            Listar();
        }
        private void Listar()
        {
            if ((txtSetor.Text == "") || (txtQuadra.Text == "") || (txtLote.Text == ""))
            {
                ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                "swalPadrao('Atenção!', 'Complete a classificação fiscal de origem.', 'warning')", true);
                return;
            }

            DataTable dt = new LoteDAL().ListarLoteDestino(txtSetor.Text, txtQuadra.Text, txtLote.Text);

            if (dt.Rows.Count > 0)
            {
                rptTabelaDados1.DataSource = dt;
                rptTabelaDados1.DataBind();
                divGeometria.Visible = true;
                divBotoes.Visible = true;
                divPesquisar.Visible = false;
            }
            else
            {
                ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                "swalPadrao('Atenção!', 'Os lotes de destino da classificação " + txtSetor.Text + "." + txtQuadra.Text
                + "." + txtLote.Text + " já estão desenhados', 'warning')", true);
            }
        }
        protected void btnTabelaDados1_Click(object sender, EventArgs e)
        {
            //não colocar nada aqui
        }
    }
}