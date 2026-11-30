using PortalSiga.OracleDAL.AreaRestrita;
using System;
using System.Data;
using System.IO;
using System.Web.UI;

namespace WebInterface.AreaRestrita.Webservice
{
    public partial class DadosLoteRestrito : System.Web.UI.Page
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

            DataTable dt = new WebServiceDAL().RetornaDadosLoteRestrito(codSetor, codQuadra, codLote);

            // Verifica se há dados para mostrar
            if (dt.Rows.Count > 0)
            {
                lblSQL.Text = codSetor.ToString("D2") + "." + codQuadra.ToString("D3") + "." + codLote.ToString("D3");
                // Cria dois DataTables para armazenar os dados processados
                DataTable tableInterferencia = new DataTable();
                tableInterferencia.Columns.Add("Título", typeof(string));
                tableInterferencia.Columns.Add("Valor", typeof(object)); // Usando 'object' para suportar diferentes tipos de valor
                DataTable tableOutros = new DataTable();
                tableOutros.Columns.Add("Título", typeof(string));
                tableOutros.Columns.Add("Valor", typeof(object)); // Usando 'object' para suportar diferentes tipos de valor

                // Copiar os dados do DataTable original para os novos DataTables
                foreach (DataRow row in dt.Rows)
                {
                    foreach (DataColumn column in dt.Columns)
                    {
                        DataRow newRow;

                        // Verifica se o nome da coluna começa com "interferência"
                        if (column.ColumnName.StartsWith("Interf ", StringComparison.OrdinalIgnoreCase))
                        {
                            newRow = tableInterferencia.NewRow();
                            newRow["Título"] = column.ColumnName.Replace("Interf ", "");
                            newRow["Valor"] = row[column];
                            tableInterferencia.Rows.Add(newRow);
                        }
                        else
                        {
                            newRow = tableOutros.NewRow();
                            newRow["Título"] = column.ColumnName;
                            newRow["Valor"] = row[column];
                            tableOutros.Rows.Add(newRow);
                        }
                    }
                }
                // Configura os dois Repeater com os DataTables separados
                rpDadosInterferencia.DataSource = tableInterferencia; // Repeater para interferências
                rpDadosInterferencia.DataBind();
                rpDadosLotePrivado.DataSource = tableOutros; // Repeater para outras colunas
                rpDadosLotePrivado.DataBind();
                VerificarArquivo();
            }
        }
        public void VerificarArquivo()
        {
            string strArquivo = txtSetor.Text.PadLeft(2, '0') + "/" +         // Garante 2 dígitos
              txtSetor.Text.PadLeft(2, '0') +         // Garante 2 dígitos
              txtQuadra.Text.PadLeft(3, '0') +       // Garante 3 dígitos
              txtLote.Text.PadLeft(3, '0') + ".svg";  // Garante 3 dígitos
            try
            {
                string caminho = "D://SITES//PORTAL//CROQUI//Setor" + strArquivo;
                if (File.Exists(caminho))
                {
                    btnVisualizar.Visible = true;
                }
                else
                {
                    btnVisualizar.Visible = false;
                }

                //// Cria uma solicitação HEAD para verificar a existência do arquivo
                //HttpWebRequest request = (HttpWebRequest)WebRequest.Create(url);
                //request.Method = "HEAD";

                //using (HttpWebResponse response = (HttpWebResponse)request.GetResponse())
                //{
                //    // Verifica se o código de status indica sucesso
                //    if (response.StatusCode == HttpStatusCode.OK)
                //    {
                //        btnVisualizar.Visible = true;
                //    }
                //    else
                //    {
                //        btnVisualizar.Visible = false;
                //    }
                //}
            }
            catch
            {
                // Caso ocorra um erro (como 404 ou URL inválida), o botão ficará invisível
                btnVisualizar.Visible = false;
            }
        }
        protected void btnVisualizar_Click(object sender, EventArgs e)
        {
            VerificarArquivo();
            btnVisualizar.Visible = false;
            divCroqui.Visible = true;
            descerpag(1700);
        }
        protected void btnReturn_Click(object sender, EventArgs e)
        {
            btnVisualizar.Visible = true;
            divCroqui.Visible = false;
            descerpag(2000);
        }
        protected void btnDownload_Click(object sender, EventArgs e)
        {
            // Defina o caminho do arquivo e o nome desejado para o download
            string filePath = "https://siga.santoandre.sp.gov.br/CROQUI/Setor" + txtSetor.Text + "/" + txtSetor.Text + txtQuadra.Text + txtLote.Text + ".svg"; // Substitua pelo caminho correto do arquivo
            string fileName = "Croqui_" + txtSetor.Text + txtQuadra.Text + txtLote.Text + ".svg"; // Substitua pelo nome desejado do arquivo

            // Gera o script JavaScript para o download
            string script = $@"
                <script type='text/javascript'>
                    const a = document.createElement('a');
                    a.href = '{filePath}'; // Caminho do arquivo para download
                    a.download = '{fileName}'; 
                    a.click();
                </script>";

            // Registra o script para ser executado no cliente
            ClientScript.RegisterStartupScript(this.GetType(), "DownloadFile", script, false);
        }
        public void descerpag(int n)
        {
            ScriptManager.RegisterStartupScript(this, GetType(), "scrollDown", $"window.scrollBy(0,{n});", true);
        }
    }
}