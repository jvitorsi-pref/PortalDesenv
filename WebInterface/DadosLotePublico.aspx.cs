using PortalSiga.OracleDAL.AreaRestrita;
using System;
using System.Data;

namespace WebInterface
{
    public partial class DadosLotePublico : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {

                txtSetor.Text = Request.QueryString.Get("pCOD_SETOR");
                txtQuadra.Text = Request.QueryString.Get("pCOD_QUADRA");
                txtLote.Text = Request.QueryString.Get("pCOD_LOTE");
                CarregarCampos();
            }

        }
        private void CarregarCampos()
        {
            int.TryParse(txtSetor.Text, out int codSetor);
            int.TryParse(txtQuadra.Text, out int codQuadra);
            int.TryParse(txtLote.Text, out int codLote);

            lblSQL.Text = codSetor.ToString("D2") + "." + codQuadra.ToString("D3") + "." + codLote.ToString("D3");

            DataTable dt = new WebServiceDAL().RetornaDadosLotePublico(codSetor, codQuadra, codLote);

            if (dt.Rows.Count > 0)
            {
                // Pega a primeira (e única) linha
                DataRow linhaUnica = dt.Rows[0];

                // Criamos um novo DataTable para armazenar os pares "TITULO" e "VALOR"
                DataTable dtTransformado1 = new DataTable();
                dtTransformado1.Columns.Add("TITULO");
                dtTransformado1.Columns.Add("VALOR");
                DataTable dtTransformado2 = new DataTable();
                dtTransformado2.Columns.Add("TITULO");
                dtTransformado2.Columns.Add("VALOR");

                // Itera sobre as colunas da linha única e transforma em "TITULO" e "VALOR"
                foreach (DataColumn coluna in dt.Columns)
                {
                    if (!coluna.ColumnName.StartsWith("Interf "))
                    {
                        DataRow novaLinha1 = dtTransformado1.NewRow();
                        novaLinha1["TITULO"] = coluna.ColumnName;  // Nome da coluna será o TÍTULO
                        novaLinha1["VALOR"] = linhaUnica[coluna].ToString();  // Valor da célula será o VALOR
                        dtTransformado1.Rows.Add(novaLinha1);
                    }
                    else
                    {
                        DataRow novaLinha2 = dtTransformado2.NewRow();
                        novaLinha2["TITULO"] = coluna.ColumnName.Replace("Interf ", "");  // Nome da coluna será o TÍTULO
                        novaLinha2["VALOR"] = linhaUnica[coluna].ToString();  // Valor da célula será o VALOR
                        dtTransformado2.Rows.Add(novaLinha2);
                    }
                }

                // Vincula o DataTable transformado ao Repeater
                Repeater1.DataSource = dtTransformado1;
                Repeater1.DataBind();
                Repeater2.DataSource = dtTransformado2;
                Repeater2.DataBind();
            }
        }

    }
}