using PortalSiga.WebControls;
using System;
using System.Data;
using System.Collections.Generic;
using PortalSiga.OracleDAL.AreaRestrita.Consultas;
using PortalSiga.OracleDAL.AreaRestrita.PlanejUrbano;
using System.Web.UI;

namespace WebInterface.AreaRestrita.Consultas
{
    public partial class ConsultaLogradouro : PageBase
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
               divResultado.Visible = false;
                btnLimpar.Visible = false;
                ScriptManager.RegisterStartupScript(this, GetType(), "esconderLoading", "esconderLoading();", true);
            }
        }
        // Auto-complete Logradouro
        [System.Web.Services.WebMethodAttribute(), System.Web.Script.Services.ScriptMethodAttribute()]
        public static string[] GetCompletionLogradouro(string prefixText, int count, string contextKey)
        {
            List<string> txtItems = new List<string>();
            string dbValues;
            if (prefixText.Length >= 3)
            {
                DataTable Result = new DataTable();
                DataTable dt = new ConsultaLogradourosDAL().AutoCompleteLogradouros(prefixText.ToUpper());

                foreach (DataRow row in dt.Rows)
                {
                    dbValues = row["NOM_LOG"].ToString().ToUpper() + " - " + row["COD_LOG"].ToString().ToUpper();
                    txtItems.Add(dbValues);
                }
            }
            return txtItems.ToArray();
        }
        protected void ListaEndereco_TextChanged(object sender, EventArgs e)
        {
            ListaEndereco.Enabled = false;
            btnLimpar.Visible = true;

            if (ListaEndereco.Text.Contains(" - "))
            {
                string nome_log = ListaEndereco.Text;
                int posicaoCaractere = nome_log.LastIndexOf(" - ");
                if (posicaoCaractere != -1)
                {
                    nome_log = nome_log.Substring(posicaoCaractere + 3);
                    txtCodLog.Text = nome_log.Trim();
                }
            }
            if (txtCodLog.Text == "2")
                ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                    "swalPadrao('Atenção!', 'A passagem não nomeável não é exibida no mapa.', 'warning')", true);
            CarregarDados();
        }
        private void CarregarDados()
        {
            divResultado.Visible = true;
            DataTable dt = new DicionarioDAL().Detalhes(txtCodLog.Text);
            lblNomeAnterior.Text = dt.Rows[0]["NOME_ANTERIOR"].ToString().Replace(";", "<br />");
            lblBairros.Text = dt.Rows[0]["BAIRROS"].ToString().Replace(",", "<br />");
            lblOficializacao.Text = dt.Rows[0]["OFICIALIZACAO"].ToString().Replace(",", "<br />");
            lblCeps.Text = dt.Rows[0]["CEPS"].ToString().Replace(",", "<br />");
            lblInicio.Text = dt.Rows[0]["INICIO"].ToString();
            lblFim.Text = dt.Rows[0]["FIM"].ToString();
            lblCodLog.Text = dt.Rows[0]["COD_LOGRADOURO"].ToString();
        }
        protected void btnLimpar_Click(object sender, EventArgs e)
        {
            ListaEndereco.Text = string.Empty;
            ListaEndereco.Enabled = true;
            btnLimpar.Visible = false;
            divResultado.Visible = false;
            lblNomeAnterior.Text = string.Empty;
            lblBairros.Text = string.Empty;
            lblOficializacao.Text = string.Empty;
            lblCeps.Text = string.Empty;
            lblInicio.Text = string.Empty;
            lblFim.Text = string.Empty;
            lblCodLog.Text = string.Empty;
        }
    }
}