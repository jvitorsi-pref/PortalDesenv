using iTextSharp.text;
using iTextSharp.text.pdf;
using PortalSiga.OracleDAL.AreaRestrita.CadastroFiscal;
using PortalSiga.WebControls;
using System;
using System.Data;
using System.IO;
using System.Text;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace WebInterface.AreaRestrita.CadastroFiscal
{
    public partial class ListaNaoDesenhado : PageBase
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            // Define qual permissão é necessária para acessar essa página
            PermissaoNecessaria = "CadastroFiscal";
            //Botão Voltar
            BotaoVoltar.Click += BotaoVoltar_Click;

            if (!IsPostBack)
            {
                Pesquisar();
            }
        }
        protected void BotaoVoltar_Click(object sender, EventArgs e)
        {
            Response.Redirect("~/AreaRestrita/MenuCadastroFiscal.aspx");
        }
        private void Pesquisar()
        {
            DataTable dt = new LoteDAL().ListarNaoDesenhado();
            int intTotal = dt.Rows.Count;

            if (dt.Rows.Count > 0)
            {
                rptTabelaDados1.DataSource = dt;
                rptTabelaDados1.DataBind();
            }
            ScriptManager.RegisterStartupScript(this, GetType(), "esconderLoading", "esconderLoading();", true);
        }
        protected void btnDownload_Click(object sender, ImageClickEventArgs e)
        {
            ArquivoExcel();
        }
        protected void btnGerarPDF_Click(object sender, ImageClickEventArgs e)
        {
            // Criando o documento PDF
            Document Doc = new Document(PageSize.A4.Rotate(), 10f, 10f, 50f, 10f);
            MemoryStream memoryStream = new MemoryStream();
            PdfWriter writer = PdfWriter.GetInstance(Doc, memoryStream);
            PageNumber pageNumb = new PageNumber();
            writer.PageEvent = pageNumb;

            // Abrindo o documento
            Doc.Open();

            // Adicionando a imagem no início do documento
            string imageUrl = "https://siga.santoandre.sp.gov.br/Includes/Imagens/SIGA--logo-brasao-para-PDF.png";
            iTextSharp.text.Image img = iTextSharp.text.Image.GetInstance(imageUrl);
            img.ScaleToFit(575f, 200f); // Defina o tamanho da imagem conforme desejado
            img.Alignment = Element.ALIGN_CENTER; // Alinhamento da imagem
            Doc.Add(img);

            // Adicionando o título abaixo da imagem
            BaseColor color = new BaseColor(4, 81, 39); // RGB: 4, 81, 39
            Font font = FontFactory.GetFont(FontFactory.HELVETICA, 20, color);
            Paragraph title = new Paragraph("LISTA CLASSIFICAÇÕES FISCAIS NÃO DESENHADAS ", font);
            title.Alignment = Element.ALIGN_CENTER; // Alinhamento do título
            title.SpacingBefore = 10f; // Espaçamento antes do título
            title.SpacingAfter = 10f; // Espaçamento após o título

            Doc.Add(title);
            DataTable dt = new LoteDAL().ListarNaoDesenhado();

            // Adicionando a tabela dos dados da GridView
            PdfPTable table = new PdfPTable(dt.Columns.Count);
            float[] columnWidths = new float[] { 22f, 22f, 22f, 22f, 22f, 22f };

            // Defina as larguras das colunas da tabela
            table.SetWidths(columnWidths);
            bool altRow = false;

            // Adicionando cabeçalhos
            foreach (DataColumn column in dt.Columns)
            {
                PdfPCell pdfCell = new PdfPCell(new Phrase(column.ColumnName));
                pdfCell.HorizontalAlignment = Element.ALIGN_CENTER;
                pdfCell.BackgroundColor = new BaseColor(System.Drawing.ColorTranslator.FromHtml("#48a638"));
                pdfCell.FixedHeight = 40f;
                table.AddCell(pdfCell);
            }
            // Adicionando dados
            foreach (DataRow row in dt.Rows)
            {
                altRow = !altRow;
                foreach (DataColumn column in dt.Columns)
                {
                    string cellText = row[column].ToString().Trim();
                    if (!string.IsNullOrEmpty(cellText) && cellText != "&nbsp;")
                    {
                        PdfPCell pdfCell = new PdfPCell(new Phrase(cellText, FontFactory.GetFont(FontFactory.HELVETICA, 10)));
                        pdfCell.BackgroundColor = new BaseColor(altRow ? System.Drawing.ColorTranslator.FromHtml("#FFFFFF") : System.Drawing.ColorTranslator.FromHtml("#E0E0E0"));
                        pdfCell.MinimumHeight = 10f;
                        table.AddCell(pdfCell);
                    }
                    else
                    {
                        // Se a célula estiver vazia, adicione uma célula vazia ao PDF
                        PdfPCell pdfEmptyCell = new PdfPCell(new Phrase("", FontFactory.GetFont(FontFactory.HELVETICA, 10)));
                        pdfEmptyCell.BackgroundColor = new BaseColor(altRow ? System.Drawing.ColorTranslator.FromHtml("#FFFFFF") : System.Drawing.ColorTranslator.FromHtml("#E0E0E0"));
                        pdfEmptyCell.MinimumHeight = 10f;
                        table.AddCell(pdfEmptyCell);
                    }
                }
            }

            // Adicionando as tabelas ao documento PDF
            Doc.Add(table);

            // Fechando o documento
            Doc.Close();
            // Obtém a data e hora atual
            DateTime dataHoraAtual = DateTime.Now;

            // Formata a data e hora para incluir no nome do arquivo (pode ajustar o formato conforme necessário)
            string dataHoraFormatada = dataHoraAtual.ToString("yyyyMMdd_HHmmss");

            // Nome do arquivo com a data e hora
            string nomeArquivo = "ListaNaoDesenhados" + dataHoraFormatada + ".pdf";
            // Configuração da resposta para o download do PDF
            Response.ContentType = "application/pdf";
            Response.AddHeader("content-disposition", "attachment;filename=" + nomeArquivo);
            Response.Cache.SetCacheability(HttpCacheability.NoCache);

            // Escrevendo o PDF na resposta
            Response.BinaryWrite(memoryStream.ToArray());
            Response.End();

        }
        private void ArquivoExcel()
        {
            FuncoesGenericas gen = new FuncoesGenericas();
            string pNomeArquivo = "ListaNaoDesenhados" + DateTime.Now.ToString("ddMMyyyy_HHmmss") + ".csv";


            //string pfolder = Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments); //Path.GetTempPath();
            //string pfileName = Path.Combine(pfolder, pNomeArquivo);

            DataTable dtAuxiliar = null;
            DataTable dtNomeColunas = NomeColunasControle();
            DataTable dtDadosRelatorio = new LoteDAL().ListarNaoDesenhado();

            int icolMax = 6;

            using (var sw = new StreamWriter("C:/Relatorios/" + pNomeArquivo, true, Encoding.Default))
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

            string nomeArquivo = "C:/Relatorios/" + pNomeArquivo;

            Response.Clear();
            Response.ContentType = "application/octet-stream";
            Response.AddHeader("content-disposition", "attachment;filename=ListaNãoDesenhados.CSV");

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
            row["0"] = "DATA_CADASTRO";
            row["1"] = "COD_SETOR";
            row["2"] = "COD_QUADRA";
            row["3"] = "COD_LOTE";
            row["4"] = "ORIGEM_LOTE";
            row["5"] = "CLASS_FISCAL_ORIGEM";
            table.Rows.Add(row);
            return table;
        }
    }
}