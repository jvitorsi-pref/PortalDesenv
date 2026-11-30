using iTextSharp.text;
using iTextSharp.text.pdf;
using PortalSiga.OracleDAL.AreaRestrita.Educacao;
using PortalSiga.WebControls;
using System;
using System.Data;
using System.IO;
using System.Text;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace WebInterface.AreaRestrita.Educacao.Relatorios
{
    public partial class RelatoriosEducacao : PageBase
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            PermissaoNecessaria = "Educacao";
            BotaoVoltar.Click += BotaoVoltar_Click;

            if (!IsPostBack)
            {
                CarregarComboTiposEquipamento();
                divListar.Visible = true;
                divVisualizar.Visible = false;
                divBotoes.Visible = false;
            }
        }
        protected void BotaoVoltar_Click(object sender, EventArgs e)
        {
            if (divListar.Visible)
            {
                Response.Redirect("~/AreaRestrita/Educacao/Relatorios/MenuRelatoriosEducacao.aspx");
            }
            else if (divVisualizar.Visible)
            {
                divListar.Visible = true;
                divVisualizar.Visible = false;
            }
        }
        private void CarregarComboTiposEquipamento()
        {
            EduEquipamentoDAL dal = new EduEquipamentoDAL();
            ddlTipo.DataSource = dal.ListarTipos();
            ddlTipo.DataBind();
            ddlTipo.Items.Insert(0, new System.Web.UI.WebControls.ListItem("", ""));
        }
        private void PesquisarEAtualizarGrid()
        {
            DataTable dt;
            
            if (string.IsNullOrEmpty(txtPalavraChave.Text) && string.IsNullOrEmpty(ddlTipo.SelectedValue))
            {
                dt = new EduRelatoriosDAL().Listar();
            }
            else
            {
                dt = new EduRelatoriosDAL().Relatorio(txtPalavraChave.Text, ddlTipo.SelectedValue);
            }
            
            if (dt.Rows.Count > 0)
            {
                rptTabelaDados.DataSource = dt;
                rptTabelaDados.DataBind();

                divVisualizar.Visible = true;
                divBotoes.Visible = true;
            }
            else
            {
                ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                    "swalPadrao('Atenção!', 'Nenhum registro encontrado.', 'warning')", true);
                divVisualizar.Visible = false;
                divBotoes.Visible = false;
            }
        }

        protected void ddlTipo_SelectedIndexChanged(object sender, EventArgs e)
        {
            PesquisarEAtualizarGrid();
        }
        protected void btnPesquisar_Click(object sender, EventArgs e)
        {
            LimparPesquisa();
            PesquisarEAtualizarGrid();
        }
        private void LimparPesquisa()
        {
            rptTabelaDados.DataSource = null;
            rptTabelaDados.DataBind();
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
            if(ddlTipo.SelectedItem.Text != "")
            {
                Paragraph title = new Paragraph("Relatório de Equipamentos - " + ddlTipo.SelectedItem.Text, font);
                title.Alignment = Element.ALIGN_CENTER; // Alinhamento do título
                title.SpacingBefore = 10f; // Espaçamento antes do título
                title.SpacingAfter = 10f; // Espaçamento após o título
                Doc.Add(title);
            }
            else
            {
                Paragraph title = new Paragraph("Relatório de Equipamentos", font);
                title.Alignment = Element.ALIGN_CENTER; // Alinhamento do título
                title.SpacingBefore = 10f; // Espaçamento antes do título
                title.SpacingAfter = 10f; // Espaçamento após o título
                Doc.Add(title);
            }


            DataTable dt;

            // Verifica se algum filtro foi preenchido
            if (!string.IsNullOrEmpty(txtPalavraChave.Text) || !string.IsNullOrEmpty(ddlTipo.SelectedValue))
            {
                // Se pelo menos um filtro foi usado, chama o método Relatorio
                dt = new EduRelatoriosDAL().Relatorio(txtPalavraChave.Text, ddlTipo.SelectedValue);
            }
            else
            {
                // Se nenhum filtro foi usado, chama o método para listar tudo
                dt = new EduRelatoriosDAL().Listar();
            }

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
            string nomeArquivo = "RelatorioEquipamentos" + ddlTipo.SelectedItem.Text + "_" + dataHoraFormatada + ".pdf";
            // Configuração da resposta para o download do PDF
            Response.ContentType = "application/pdf";
            Response.AddHeader("content-disposition", "attachment;filename=" + nomeArquivo);
            Response.Cache.SetCacheability(HttpCacheability.NoCache);

            // Escrevendo o PDF na resposta
            Response.BinaryWrite(memoryStream.ToArray());
            Response.Flush();
            HttpContext.Current.ApplicationInstance.CompleteRequest();
        }
        protected void btnExcel_Click(object sender, ImageClickEventArgs e)
        {
            ArquivoExcel();
        }
        private void ArquivoExcel()
        {
            try
            {
                string tipoEquipamentoTexto = ddlTipo.SelectedItem.Text.Replace(" ", "");
                string pNomeArquivo = $"RelatorioEquipamentos_{tipoEquipamentoTexto}_{DateTime.Now:ddMMyyyy_HHmmss}.csv";
                
                DataTable dtDadosRelatorio = new EduRelatoriosDAL().Relatorio(txtPalavraChave.Text, ddlTipo.SelectedValue);
                
                if (dtDadosRelatorio == null || dtDadosRelatorio.Rows.Count == 0)
                {
                    ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                    "swalPadrao('Atenção!', 'Não há dados para gerar o arquivo.', 'warning')", true);
                    return; 
                }
                
                Response.Clear();
                Response.ContentType = "text/csv";
                Response.ContentEncoding = Encoding.GetEncoding("iso-8859-1");
                Response.AddHeader("Content-Disposition", $"attachment; filename={pNomeArquivo}");

                StringBuilder sb = new StringBuilder();
                
                for (int i = 0; i < dtDadosRelatorio.Columns.Count; i++)
                {
                    sb.Append(dtDadosRelatorio.Columns[i].ColumnName);
                    sb.Append(i == dtDadosRelatorio.Columns.Count - 1 ? "" : ";"); 
                }
                sb.AppendLine();
                
                foreach (DataRow drLinha in dtDadosRelatorio.Rows)
                {
                    for (int i = 0; i < dtDadosRelatorio.Columns.Count; i++)
                    {
                        string valorCelula = drLinha[i].ToString().Trim().Replace(";", ","); 
                        sb.Append(valorCelula);
                        sb.Append(i == dtDadosRelatorio.Columns.Count - 1 ? "" : ";");
                    }
                    sb.AppendLine();
                }
                
                Response.Write(sb.ToString());
                Response.Flush();
                Response.End();
            }
            catch (Exception )
            {
                ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                "swalPadrao('Erro!', 'Ocorreu um problema ao gerar o arquivo. Tente novamente.', 'error')", true);
            }
        }
       
    }
}