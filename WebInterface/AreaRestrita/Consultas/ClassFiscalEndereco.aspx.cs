using PortalSiga.WebControls;
using System;
using System.Data;
using System.Collections.Generic;
using PortalSiga.OracleDAL.AreaRestrita.Consultas;

namespace WebInterface.AreaRestrita.Consultas
{
    public partial class ClassFiscalEndereco : PageBase
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            btnTabelaDados1.Attributes["data-clientid"] = btnTabelaDados1.ClientID;
            if (!IsPostBack)
            {
                divResultado.Visible = false;
                btnNovaPesquisa.Visible = false;
            }
        }
        [System.Web.Services.WebMethodAttribute(), System.Web.Script.Services.ScriptMethodAttribute()]
        public static string[] GetCompletionList(string prefixText, int count, string contextKey)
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
            btnNovaPesquisa.Visible = true;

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
            CarregarDados();
        }
        private void CarregarDados()
        {
            ConsultaLogradourosDAL Lista = new ConsultaLogradourosDAL();
            DataTable dtLista = Lista.ListaNumComplem(txtCodLog.Text);

            if (dtLista.Rows.Count > 0 || dtLista == null)
            {
                rptTabelaDados1.DataSource = dtLista;
                rptTabelaDados1.DataBind();
            }
            else
            {
                rptTabelaDados1.DataSource = null;
                rptTabelaDados1.DataBind();
            }
            divResultado.Visible = true;
        }
        protected void btnNovaPesquisa_Click(object sender, EventArgs e)
        {
            ListaEndereco.Text = string.Empty;
            ListaEndereco.Enabled = true;
            btnNovaPesquisa.Visible = false;
            divResultado.Visible = false;
            rptTabelaDados1.DataSource = null;
            rptTabelaDados1.DataBind();
        }

        protected void btnTabelaDados1_Click(object sender, EventArgs e)
        {

        }
    }
}