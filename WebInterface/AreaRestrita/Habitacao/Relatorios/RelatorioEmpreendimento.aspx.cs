using iTextSharp.text;
using iTextSharp.text.pdf;
using PortalSiga.OracleDAL.AreaRestrita.Consultas;
using PortalSiga.OracleDAL.AreaRestrita.Habitacao;
using PortalSiga.WebControls;
using System;
using System.Data;
using System.IO;
using System.Text;
using System.Web;
using System.Web.UI;

namespace WebInterface.AreaRestrita.Habitacao.Relatorios
{
    public partial class RelatorioEmpreendimento : PageBase
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            // Define qual permissão é necessária para acessar essa página
            PermissaoNecessaria = "Habitacao";
            //Botão Voltar
            BotaoVoltar.Click += BotaoVoltar_Click;

            if (!IsPostBack)
            {
                divListar.Visible = true;
                divVisualizar.Visible = false;
                divBotoes.Visible = false;
                CarregarCombo();
            }
        }
        protected void BotaoVoltar_Click(object sender, EventArgs e)
        {
            if (divListar.Visible)
            {
                Response.Redirect("~/AreaRestrita/Habitacao/MenuRelatorios.aspx");
            }
            else if (divVisualizar.Visible)
            {
                divListar.Visible = true;
                divVisualizar.Visible = false;
            }
        }
        protected void ddlBairro_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (ddlBairro.SelectedValue != "")
            {
                DataTable dt = new EmpreendimentoHabitacionalDAL().Relatorio(txtPalavraChave.Text, ddlBairro.SelectedItem.Text);
                if (dt.Rows.Count > 0)
                {
                    rptTabelaDados1.DataSource = dt;
                    rptTabelaDados1.DataBind();
                    divVisualizar.Visible = true;
                    divBotoes.Visible = true;
                }
                else
                {
                    ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                    "swalPadrao('Atenção!', 'Nenhum registro encontrado.', 'warning')", true);
                    divVisualizar.Visible = false;
                }
            }
            else if (ddlBairro.SelectedValue == "")
            {
                DataTable dt = new EmpreendimentoHabitacionalDAL().Listar();
                if (dt.Rows.Count > 0)
                {
                    rptTabelaDados1.DataSource = dt;
                    rptTabelaDados1.DataBind();
                    divVisualizar.Visible = true;
                    divBotoes.Visible = true;
                }
                else
                {
                    ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                    "swalPadrao('Atenção!', 'Nenhum registro encontrado.', 'warning')", true);
                    divVisualizar.Visible = false;
                }
            }
        }
        protected void btnPesquisar_Click(object sender, EventArgs e)
        {
            LimparPesquisa();
            PesquisarEAtualizarGrid();
            descerpag(200);
        }
        protected void btnExcel_Click(object sender, ImageClickEventArgs e)
        {
            ArquivoExcel();
        }
        protected void btnGerarPDF_Click(object sender, ImageClickEventArgs e)
        {
            // Criando o documento PDF
            Document Doc = new Document(PageSize.A4.Rotate(), 10f, 10f, 50f, 38f);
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
            if (ddlBairro.SelectedItem.Text != "")
            {
                Paragraph title = new Paragraph("Relatório de Empreendimentos Hab. - " + ddlBairro.SelectedItem.Text, font);
                title.Alignment = Element.ALIGN_CENTER; // Alinhamento do título
                title.SpacingBefore = 10f; // Espaçamento antes do título
                title.SpacingAfter = 10f; // Espaçamento após o título
                Doc.Add(title);
            }
            else
            {
                Paragraph title = new Paragraph("Relatório de Empreendimentos Hab.", font);
                title.Alignment = Element.ALIGN_CENTER; // Alinhamento do título
                title.SpacingBefore = 10f; // Espaçamento antes do título
                title.SpacingAfter = 10f; // Espaçamento após o título
                Doc.Add(title);
            }

            DataTable dt = (txtPalavraChave.Text != null) ? new EmpreendimentoHabitacionalDAL().Relatorio(txtPalavraChave.Text, ddlBairro.SelectedItem.Text) : new EmpreendimentoHabitacionalDAL().Listar();
           
            // Adicionando a tabela dos dados da GridView
            PdfPTable table = new PdfPTable(dt.Columns.Count);

            bool altRow = false;
            Font fontCabecalho = FontFactory.GetFont(FontFactory.HELVETICA_BOLD, 10, BaseColor.WHITE);
            // Adicionando cabeçalhos
            foreach (DataColumn column in dt.Columns)
            {
                PdfPCell pdfCell = new PdfPCell(new Phrase(column.ColumnName, fontCabecalho));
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
                    table.WidthPercentage = 90;
                    PdfPCell pdfCell;

                    if (!string.IsNullOrEmpty(cellText) && cellText != "&nbsp;")
                    {
                        pdfCell = new PdfPCell(new Phrase(cellText, FontFactory.GetFont(FontFactory.HELVETICA, 10)));
                    }
                    else
                    {
                        // Se a célula estiver vazia ou com &nbsp;
                        pdfCell = new PdfPCell(new Phrase("", FontFactory.GetFont(FontFactory.HELVETICA, 10)));
                    }

                    pdfCell.BackgroundColor = new BaseColor(altRow
                        ? System.Drawing.ColorTranslator.FromHtml("#FFFFFF")
                        : System.Drawing.ColorTranslator.FromHtml("#E0E0E0"));
                    pdfCell.MinimumHeight = 10f;
                    table.AddCell(pdfCell);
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
            string nomeArquivo = "RelatorioEmpreendimentosHab." + ddlBairro.SelectedItem.Text + "_" + dataHoraFormatada + ".pdf";
            // Configuração da resposta para o download do PDF
            Response.ContentType = "application/pdf";
            Response.AddHeader("content-disposition", "attachment;filename=" + nomeArquivo);
            Response.Cache.SetCacheability(HttpCacheability.NoCache);

            // Escrevendo o PDF na resposta
            Response.BinaryWrite(memoryStream.ToArray());
            Response.Flush();
            HttpContext.Current.ApplicationInstance.CompleteRequest();
        }
        private void LimparPesquisa()
        {
            rptTabelaDados1.DataSource = null;
            rptTabelaDados1.DataBind();
        }
        private void PesquisarEAtualizarGrid()
        {
            if (txtPalavraChave.Text != null)
            {
                if (txtPalavraChave.Text != "")
                {
                    DataTable dt = new EmpreendimentoHabitacionalDAL().Relatorio(txtPalavraChave.Text, ddlBairro.SelectedItem.Text);
                    if (dt.Rows.Count > 0)
                    {
                        rptTabelaDados1.DataSource = dt;
                        rptTabelaDados1.DataBind();

                        divVisualizar.Visible = true;
                        divBotoes.Visible = true;
                    }
                    else
                    {
                        ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                        "swalPadrao('Atenção!', 'Nenhum registro encontrado.', 'warning')", true);
                        divVisualizar.Visible = false;
                    }
                }
                else if (txtPalavraChave.Text == "")
                {
                    DataTable dt = new EmpreendimentoHabitacionalDAL().Listar();
                    if (dt.Rows.Count > 0)
                    {
                        rptTabelaDados1.DataSource = dt;
                        rptTabelaDados1.DataBind();

                        divVisualizar.Visible = true;
                        divBotoes.Visible = true;
                    }
                    else
                    {
                        ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                        "swalPadrao('Atenção!', 'Nenhum registro encontrado.', 'warning')", true);
                        divVisualizar.Visible = false;
                    }

                }
            }
            else if (txtPalavraChave.Text == null)
            {
                DataTable dt = new EmpreendimentoHabitacionalDAL().Listar();
                if (dt.Rows.Count > 0)
                {
                    rptTabelaDados1.DataSource = dt;
                    rptTabelaDados1.DataBind();

                    divVisualizar.Visible = true;
                    divBotoes.Visible = true;
                }
                else
                {
                    ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                    "swalPadrao('Atenção!', 'Nenhum registro encontrado.', 'warning')", true);
                    divVisualizar.Visible = false;
                }

            }
        }
        public void descerpag(int n)
        {
            ScriptManager.RegisterStartupScript(this, GetType(), "scrollDown", $"window.scrollBy(0,{n});", true);
        }
        private void ArquivoExcel()
        {
            FuncoesGenericas gen = new FuncoesGenericas();
            string pNomeArquivo = "RelatorioEmpreendimentoHabitacional_" + DateTime.Now.ToString("ddMMyyyy_HHmmss") + ".csv";
            DataTable dtAuxiliar = null;
            DataTable dtNomeColunas = NomeColunasControle();
            DataTable dtDadosRelatorio = new EmpreendimentoHabitacionalDAL().Relatorio(txtPalavraChave.Text, ddlBairro.SelectedItem.Text);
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
            string nomeArquivo = "C:/Relatorios/" + pNomeArquivo;

            Response.Clear();
            Response.ContentType = "application/octet-stream";
            Response.AddHeader("content-disposition", "attachment;filename=RelatorioEmpreendimentoHabitacional.CSV");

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
            for (int j = 0; j < 15; j++)
            {
                column = new DataColumn();
                column.DataType = Type.GetType("System.String");
                column.ColumnName = "" + j + "";
                table.Columns.Add(column);
            }
            row = table.NewRow();
            row["0"] = "NOM_EMPREEND";
            row["1"] = "DSC_SITUACAO";
            row["2"] = "NUM_TOTAL_UNID";
            row["3"] = "ENDERECO";
            table.Rows.Add(row);
            return table;
        }
        private void CarregarCombo()
        {

            DataTable dt1 = new ConsultaBairrosDAL().ComboBairros();
            ddlBairro.DataSource = dt1;
            ddlBairro.DataBind();
            ddlBairro.Items.Insert(0, new System.Web.UI.WebControls.ListItem("", ""));

        }
        protected void Msg1_Click(object sender, ImageClickEventArgs e)
        {
            string Mensagem;
            if (txtPalavraChave.Text == "adicionar")
            {
                Mensagem = "A aplicação do filtro é realizada pelo Nome do Equipamento.";
            }
            else
            {
                Mensagem = "A aplicação do filtro é realizada pelo Nome do Equipamento.";
            }
            ClientScript.RegisterClientScriptBlock(GetType(), "alert",
            "swalPadrao('Informação!', '" + Mensagem + "', 'info')", true);
        }
        protected void btnTabelaDados1_Click(object sender, EventArgs e)
        {

        }
    }
}