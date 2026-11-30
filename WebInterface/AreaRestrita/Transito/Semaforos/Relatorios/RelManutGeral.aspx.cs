using iTextSharp.text;
using iTextSharp.text.pdf;
using PortalSiga.OracleDAL.AreaRestrita.Transito;
using PortalSiga.WebControls;
using System;
using System.Data;
using System.Globalization;
using System.IO;
using System.Text;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace WebInterface.AreaRestrita.Transito.Semaforos.Relatorios
{
    public partial class RelManutGeral : PageBase
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            // Define qual permissão é necessária para acessar essa página
            PermissaoNecessaria = "TransitoSemaforos;TransitoSemaforosOperacional";
            //Botão Voltar
            BotaoVoltar.Click += BotaoVoltar_Click;

            if (!IsPostBack)
            {
                divPesquisar.Visible = true;
                divVisualizar.Visible = false;
                divBotoes.Visible = false;
                btnPesquisar.Visible = true;
            }
        }
        protected void btnPesquisar_Click(object sender, EventArgs e)
        {
            if (!Validar())
                return;

            Pesquisar();

            divPesquisar.Disabled = true;
            txtDataInicial.Enabled = false;
            txtDataFinal.Enabled = false;
            divVisualizar.Visible = true;
            btnPesquisar.Visible = false;
            divBotoes.Visible = true;
        }
        protected void BotaoVoltar_Click(object sender, EventArgs e)
        {
            if (divVisualizar.Visible)
            {
                LimparCampos();
            }
            else
            {
                Response.Redirect("~/AreaRestrita/Transito/Semaforos/MenuRelatorios.aspx");
            }
        }
        protected void btnLimpar_Click(object sender, EventArgs e)
        {
            LimparCampos();
        }
        private bool Validar()
        {
            if (txtDataInicial.Text == "")
            {
                ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                "swalPadrao('Atenção!', 'A Data Inicial Precisa Ser Informada.', 'warning')", true);
                return false;
            }
            if (txtDataFinal.Text == "")
            {
                ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                "swalPadrao('Atenção!', 'A Data Final Precisa Ser Informada.', 'warning')", true);
                return false;
            }
            string[] formats = { "dd/MM/yyyy" };
            var dateTimeI = DateTime.ParseExact(txtDataInicial.Text, formats, new CultureInfo("en-US"), DateTimeStyles.None);
            var dateTimeF = DateTime.ParseExact(txtDataFinal.Text, formats, new CultureInfo("en-US"), DateTimeStyles.None);
            if (dateTimeI > dateTimeF)
            {
                ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                "swalPadrao('Atenção!', 'A data inicial não pode ser posterior a data final.', 'warning')", true);
                return false;
            }
            if (txtDataInicial.Text.Length != 10)
            {
                ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                "swalPadrao('Atenção!', 'O campo data deve ter o formato DD/MM/AAAA. Exemplo: 01/01/2017.', 'warning')", true);
                return false;
            }
            if (txtDataFinal.Text.Length != 10)
            {
                ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                "swalPadrao('Atenção!', 'O campo data deve ter o formato DD/MM/AAAA. Exemplo: 01/01/2017.', 'warning')", true);
                return false;
            }
            if (!ValidaData(txtDataInicial.Text))
            {
                ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                "swalPadrao('Atenção!', 'Data inválida.', 'warning')", true);
                return false;
            }
            return true;
        }
        protected bool ValidaData(string sData)
        {
            int sDia = Convert.ToInt32(sData.Substring(0, 2));
            int sMes = Convert.ToInt32(sData.Substring(3, 2));
            int sAno = Convert.ToInt32(sData.Substring(6, 4));
            if ((sDia == 0) || (sMes == 0) || (sAno == 0))
                return false;
            if ((DateTime.IsLeapYear(sAno)) && (sMes == 2) && (sDia > 29))
                return false;
            if ((sMes == 1) || (sMes == 3) || (sMes == 5) || (sMes == 7) || (sMes == 8) || (sMes == 10) || (sMes == 12))
                if (sDia > 31)
                    return false;
            if ((sMes == 2) || (sMes == 4) || (sMes == 6) || (sMes == 9) || (sMes == 11))
                if (sDia > 30)
                    return false;
            return true;
        }
        private void LimparCampos()
        {

            txtDataInicial.Text = string.Empty;
            txtDataFinal.Text = string.Empty;

            rptTabelaDados1.DataSource = null;
            rptTabelaDados1.DataBind();

            divPesquisar.Disabled = false;
            txtDataInicial.Enabled = true;
            txtDataFinal.Enabled = true;
            divVisualizar.Visible = false;
            divBotoes.Visible = false;
            btnPesquisar.Visible = true;
        }
        private void Pesquisar()
        {
            DataTable dtTabela = new RelatorioDAL().RelatorioManutencaoGeral(txtDataInicial.Text.ToString(), txtDataFinal.Text.ToString());
            if (dtTabela.Rows.Count > 0)
            {
                rptTabelaDados1.DataSource = dtTabela;
                rptTabelaDados1.DataBind();
                lblTotal.Text = dtTabela.Rows.Count.ToString();
            }
            else
            {
                ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                "swalPadrao('Atenção!', 'Nenhum registro encontrado.', 'warning')", true);
            }
            // Ao final do processamento, registre um script para esconder o loading
            ScriptManager.RegisterStartupScript(this, GetType(), "esconderLoading", "esconderLoading();", true);
        }
        private void LimparPesquisa()
        {
            rptTabelaDados1.DataSource = null;
            rptTabelaDados1.DataBind();
        }
        private void PesquisarEAtualizarGrid()
        {
            DataTable dt = new RelatorioDAL().RelatorioManutencaoGeral(txtDataInicial.Text.ToString(), txtDataFinal.Text.ToString());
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
        /*EXCEL*/
        protected void btnExcel_Click(object sender, ImageClickEventArgs e)
        {
            ArquivoExcel();
        }
        private void ArquivoExcel()
        {
            FuncoesGenericas gen = new FuncoesGenericas();
            string pNomeArquivo = "RelatorioGeralManutencao_" + DateTime.Now.ToString("ddMMyyyy_HHmmss") + ".csv";


            //string pfolder = Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments); //Path.GetTempPath();
            //string pfileName = Path.Combine(pfolder, pNomeArquivo);

            DataTable dtAuxiliar = null;
            DataTable dtNomeColunas = NomeColunasControle();
            DataTable dtDadosRelatorio = new RelatorioDAL().RelatorioManutencaoGeral(txtDataInicial.Text.ToString(), txtDataFinal.Text.ToString());

            int icolMax = 11;

            using (var sw = new StreamWriter("D:/Sites/PORTAL/ARQUIVOS/Temp" + pNomeArquivo, true, Encoding.Default))
            {
                if (dtAuxiliar != null)
                {
                    StringBuilder sAux = new StringBuilder();
                    foreach (DataRow drAux in dtAuxiliar.Rows)
                    {
                        sAux.Append(drAux[0].ToString() + ";");
                    }
                    sw.WriteLine(sAux.ToString());
                }
                if (dtDadosRelatorio != null)
                {
                    StringBuilder header = new StringBuilder();
                    DataRow drColuna = dtNomeColunas.Rows[0];
                    string strColuna = string.Empty;
                    for (int j = 0; j < icolMax; j++)
                    {
                        strColuna = drColuna.ItemArray[j].ToString();
                        header.Append("" + strColuna + ";");
                    }
                    sw.WriteLine(header.ToString());
                    foreach (DataRow drLinha in dtDadosRelatorio.Rows)
                    {
                        StringBuilder body = new StringBuilder();
                        strColuna = string.Empty;

                        for (int j = 0; j < icolMax; j++)
                        {
                            strColuna = drColuna.ItemArray[j].ToString();
                            body.Append(gen.RemoveAcentuacao(drLinha["" + strColuna + ""].ToString().Trim()) + ";");
                        }
                        sw.WriteLine(body.ToString());
                    }
                }
                sw.Close();
            }

            //gen.GerarArquivoExcel(pfileName, dtAuxiliar, dtNomeColunas, dtDadosRelatorio, 12);

            //WebUtil.Alert("Arquivo " + pNomeArquivo + " foi salvo com Sucesso", Page);

            string nomeArquivo = "D:/Sites/PORTAL/ARQUIVOS/Temp" + pNomeArquivo;

            Response.Clear();
            Response.ContentType = "application/octet-stream";
            Response.AddHeader("content-disposition", "attachment;filename=Resultado_Laudos.CSV");

            System.IO.FileStream sourceFile = new System.IO.FileStream(nomeArquivo, System.IO.FileMode.Open);
            long fileSize = sourceFile.Length;

            Response.AddHeader("Content-Length", fileSize.ToString());
            byte[] getContent = new byte[(int)fileSize];
            sourceFile.Read(getContent, 0, Convert.ToInt32(fileSize));
            sourceFile.Close();

            Response.BinaryWrite(getContent);
            Response.Flush();
            Response.Clear();
            Response.Close();

            // Exclui o arquivo gerado
            if (File.Exists(nomeArquivo))
            {
                File.Delete(nomeArquivo);
            }
        }
        private DataTable NomeColunasControle()
        {
            DataTable table = new DataTable();
            DataRow row;
            DataColumn column;
            for (int j = 0; j < 12; j++)
            {
                column = new DataColumn();
                column.DataType = Type.GetType("System.String");
                column.ColumnName = "" + j + "";
                table.Columns.Add(column);
            }
            row = table.NewRow();
            row["0"] = "MANUTENCAO";
            row["1"] = "SEQ_MANUTENCAO";
            row["2"] = "NOM_LOGRAD1";
            row["3"] = "NOM_LOGRAD2";
            row["4"] = "DATA_CADASTRO";
            row["5"] = "HRA_CADASTRO";
            row["6"] = "DATA_CADASTROFINAL";
            row["7"] = "HRA_CADASTROFINAL";
            row["8"] = "COD_EQUIPE";
            row["9"] = "CONDICAO_SEMAFORO";
            row["10"] = "SERV_SERVICO";
            table.Rows.Add(row);
            return table;
        }
        public void GerarArquivoExcel(string pNomeArquivo, DataTable dtAuxiliar, DataTable dtNomeColunas, DataTable dtDadosRelatorio, int icolMax)
        {
            FuncoesGenericas gen = new FuncoesGenericas();

            FileStream fs = new FileStream(pNomeArquivo, FileMode.Create);
            StreamWriter sw = new StreamWriter(fs);

            //Dados Extras
            if (dtAuxiliar != null)
            {
                StringBuilder sAux = new StringBuilder();
                foreach (DataRow drAux in dtAuxiliar.Rows)
                {
                    sAux.Append(drAux[0].ToString() + ";");
                }
                sw.WriteLine(sAux.ToString());
            }

            if (dtDadosRelatorio != null)
            {
                //Header
                StringBuilder header = new StringBuilder();
                DataRow drColuna = dtNomeColunas.Rows[0];
                string strColuna = string.Empty;
                for (int j = 0; j < icolMax; j++)
                {
                    strColuna = drColuna.ItemArray[j].ToString();
                    header.Append("" + strColuna + ";");
                }
                sw.WriteLine(header.ToString());

                // Body
                foreach (DataRow drLinha in dtDadosRelatorio.Rows)
                {
                    StringBuilder body = new StringBuilder();
                    strColuna = string.Empty;

                    for (int j = 0; j < icolMax; j++)
                    {
                        strColuna = drColuna.ItemArray[j].ToString();
                        body.Append(gen.RemoveAcentuacao(drLinha["" + strColuna + ""].ToString().Trim()) + ";");
                    }
                    sw.WriteLine(body.ToString());
                }
            }
            sw.Close();
        }
        /*PDF*/
        protected void btnGerarPDF_Click(object sender, ImageClickEventArgs e)
        {
            // 1. BUSCAR OS DADOS UMA ÚNICA VEZ
            // Pega todos os dados do relatório e guarda em um DataTable.
            DataTable dt = new RelatorioDAL().RelatorioManutencaoGeral(txtDataInicial.Text, txtDataFinal.Text);

            // Usa 'using' para garantir que os recursos sejam liberados corretamente
            using (MemoryStream memoryStream = new MemoryStream())
            {
                // Criando o documento PDF
                Document doc = new Document(PageSize.A4.Rotate(), 10f, 10f, 50f, 10f);
                PdfWriter writer = PdfWriter.GetInstance(doc, memoryStream);

                // Assumindo que PageNumber é uma classe sua para eventos de página
                // Se não for, você pode remover estas duas linhas.
                PageNumber pageNumb = new PageNumber();
                writer.PageEvent = pageNumb;

                // Abrindo o documento
                doc.Open();

                // Adicionando a imagem no início do documento
                string imageUrl = "https://siga.santoandre.sp.gov.br/Includes/Imagens/SIGA--logo-brasao-para-PDF.png";
                iTextSharp.text.Image img = iTextSharp.text.Image.GetInstance(imageUrl);
                img.ScaleToFit(575f, 200f);
                img.Alignment = Element.ALIGN_CENTER;
                doc.Add(img);

                // Adicionando o título abaixo da imagem
                BaseColor color = new BaseColor(4, 81, 39);
                Font font = FontFactory.GetFont(FontFactory.HELVETICA, 20, color);
                Paragraph title = new Paragraph("Relatório Manutenção Geral", font);
                title.Alignment = Element.ALIGN_CENTER;
                title.SpacingBefore = 10f;
                title.SpacingAfter = 10f;
                doc.Add(title);

                // 2. CONSTRUIR A TABELA DIRETAMENTE DOS DADOS (E NÃO DO GRID)
                if (dt.Rows.Count > 0)
                {
                    // Cria a tabela com o número de colunas do DataTable
                    PdfPTable table = new PdfPTable(dt.Columns.Count);
                    table.WidthPercentage = 100; // Faz a tabela ocupar toda a largura

                    // Adicionando cabeçalhos da tabela a partir dos nomes das colunas do DataTable
                    foreach (DataColumn column in dt.Columns)
                    {
                        PdfPCell headerCell = new PdfPCell(new Phrase(column.ColumnName)); // Usa o nome da coluna do banco
                        headerCell.HorizontalAlignment = Element.ALIGN_CENTER;
                        headerCell.VerticalAlignment = Element.ALIGN_MIDDLE;
                        headerCell.BackgroundColor = new BaseColor(System.Drawing.ColorTranslator.FromHtml("#48a638"));
                        headerCell.FixedHeight = 40f;
                        table.AddCell(headerCell);
                    }

                    // Adicionando as linhas de dados
                    bool altRow = false;
                    foreach (DataRow row in dt.Rows)
                    {
                        altRow = !altRow;
                        for (int i = 0; i < dt.Columns.Count; i++)
                        {
                            PdfPCell dataCell = new PdfPCell(new Phrase(row[i].ToString(), FontFactory.GetFont(FontFactory.HELVETICA, 10)));
                            dataCell.BackgroundColor = new BaseColor(altRow ? System.Drawing.ColorTranslator.FromHtml("#FFFFFF") : System.Drawing.ColorTranslator.FromHtml("#E0E0E0"));
                            dataCell.MinimumHeight = 10f;
                            dataCell.HorizontalAlignment = Element.ALIGN_CENTER;
                            dataCell.VerticalAlignment = Element.ALIGN_MIDDLE;
                            table.AddCell(dataCell);
                        }
                    }

                    doc.Add(table);
                }
                else
                {
                    // Opcional: Adicionar uma mensagem se não houver dados
                    doc.Add(new Paragraph("Nenhum dado encontrado para o período selecionado."));
                }

                // Fechando o documento
                doc.Close();

                // Configuração da resposta para o download do PDF
                string dataHoraFormatada = DateTime.Now.ToString("yyyyMMdd_HHmmss");
                string nomeArquivo = "RelatorioManutGeral_" + dataHoraFormatada + ".pdf";

                Response.ContentType = "application/pdf";
                Response.AddHeader("content-disposition", "attachment;filename=" + nomeArquivo);
                Response.Cache.SetCacheability(HttpCacheability.NoCache);
                Response.BinaryWrite(memoryStream.ToArray());
                Response.End();
            }
        }

    }
}