using iTextSharp.text;
using iTextSharp.text.pdf;
using iTextSharp.tool.xml;
using PortalSiga.Model.AreaRestrita.Transito;
using PortalSiga.OracleDAL.AreaRestrita.Consultas;
using PortalSiga.OracleDAL.AreaRestrita.Transito;
using PortalSiga.WebControls;
using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace WebInterface.AreaRestrita.Transito.Sinalizacao.Horizontal
{
    public partial class RelatorioHorizontal : PageBase
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            // Define qual permissão é necessária para acessar essa página
            PermissaoNecessaria = "TransitoSinalizacao";
            //Botão Voltar
            BotaoVoltar.Click += BotaoVoltar_Click;


            if (!IsPostBack)
            {
                lblTitulo.Text = "Relatório da sinalização horizontal";
                divSeletorTpoRelat.Visible = true;
                divTabela.Visible = false;
                divPesquisar.Visible = false;
                ScriptManager.RegisterStartupScript(this, GetType(), "esconderLoading", "esconderLoading();", true);
            }
        }
        protected void BotaoVoltar_Click(object sender, EventArgs e)
        {
            if (divSeletorTpoRelat.Visible == true)
            {
                Response.Redirect("~/AreaRestrita/Transito/Sinalizacao/Horizontal/MenuHorizontal.aspx");
            }
            else
            {
                lblTitulo.Text = "Relatórios de sinalização horizontal";
                divSeletorTpoRelat.Visible = true;
                ddlTpoRelatorio.SelectedValue = "-1";

                divTabela.Visible = false;

                divRelatorioVia.Visible = false;
                divRelatorioData.Visible = false;
                divRelatorioProced.Visible = false;
                divRelatorioTpoSinaliz.Visible = false;

                divPesquisar.Visible = false;

                divBtnPdf.Visible = false;
            }
        }
        protected void Redirecionar_Click(object sender, EventArgs e)
        {
            Button btn = (Button)sender;

            switch (btn.ID)
            {
                case "btnTabelasAuxiliares":
                    Response.Redirect("~/AreaRestrita/Transito/Sinalizacao/Horizontal/GerenciarTabelasAuxiliares.aspx");
                    break;
                case "btnOS":
                    Response.Redirect("~/AreaRestrita/Transito/Sinalizacao/Horizontal/Horizontal.aspx");
                    break;
            }
        }
        public void descerpag(int n)
        {
            ScriptManager.RegisterStartupScript(this, GetType(), "scrollDown", $"window.scrollBy(0,{n});", true);
        }

        // Relatórios
        protected void ddlTpoRelatorio_SelectedIndexChanged(object sender, EventArgs e)
        {
            string tipo = ddlTpoRelatorio.SelectedValue;

            if (tipo != "Selecione")
            {
                switch (tipo)
                {
                    case "0":
                        lblTitulo.Text = "Relatório geral";
                        divPesquisar.Visible = true;
                        break;
                    case "1":
                        lblTitulo.Text = "Relatório por via";
                        divRelatorioVia.Visible = true;
                        divPesquisar.Visible = true;
                        break;
                    case "2":
                        lblTitulo.Text = "Relatório por data";
                        divRelatorioData.Visible = true;
                        divPesquisar.Visible = true;
                        break;
                    case "3":
                        //lblTitulo.Text = "Relatório por procedência";
                        //divRelatorioProced.Visible = true;
                        ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                            "swalPadrao('Atenção!', 'Funcionalidade ainda em desenvolvimento.', 'warning');", true);
                        break;
                    case "4":
                        lblTitulo.Text = "Relatório por tipo de sinalização";
                        CarregarGridTpoSinaliz();
                        divRelatorioTpoSinaliz.Visible = true;
                        break;
                }

            }
            divSeletorTpoRelat.Visible = false;
        }
        protected void btnGerarPDF_Click(object sender, ImageClickEventArgs e)
        {
            string tpoPdf = null;

            if (ddlTpoPdf.SelectedValue == "-1")
            {
                ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                    "swalPadrao('Atenção!', 'Selecione o tipo do conteúdo do PDF.', 'warning')", true);
            }
            else if (ddlTpoPdf.SelectedValue == "0")
            {
                tpoPdf = null;
            }
            else if (ddlTpoPdf.SelectedValue == "1")
            {
                tpoPdf = "COMPLETO";
            }

            /////////////////////////////////////////////////////////

            DataTable dtDados = null;
            string tipo = ddlTpoRelatorio.SelectedValue;
            string filtro = "";

            if (tipo != "Selecione")
            {
                switch (tipo)
                {
                    case "0":
                        dtDados = new HorizontalRelatorioDAL().Relatorio_Geral("GERAL", null, null, tpoPdf);
                        filtro = $"Sem filtro";
                        break;
                    case "1":
                        dtDados = new HorizontalRelatorioDAL().Relatorio_Geral("VIA", txtCodLog.Text, null, tpoPdf);
                        filtro = $"Filtrado por código de logradouro: {txtCodLog.Text}.";
                        break;
                    case "2":
                        dtDados = new HorizontalRelatorioDAL().Relatorio_Geral("DATA", txtDataInicial.Text, txtDataFinal.Text, tpoPdf);
                        filtro = $"Filtrado por datas entre: {txtDataInicial.Text} e {txtDataFinal.Text}.";
                        break;
                    case "3":
                        break;
                    case "4":
                        break;
                }
            }

            // Verifica se há dados para gerar o relatório
            if (dtDados == null || dtDados.Rows.Count == 0)
            {
                ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                    "swalPadrao('Atenção!', 'Nenhum registro encontrado para gerar o PDF.', 'warning')", true);
                return; // Interrompe a execução se não houver dados
            }

            // --- O restante do código é para montar o PDF ---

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
            img.ScaleToFit(575f, 200f);
            img.Alignment = Element.ALIGN_CENTER;
            Doc.Add(img);

            // Adicionando o título abaixo da imagem
            BaseColor color = new BaseColor(4, 81, 39);
            Font font = FontFactory.GetFont(FontFactory.HELVETICA, 20, color);
            Paragraph title = new Paragraph($"Relatório de Sinalização Horizontal", font);
            Font fontMenor = FontFactory.GetFont(FontFactory.HELVETICA, 15, color);
            Paragraph subTitle = new Paragraph(filtro, fontMenor);
            title.Alignment = Element.ALIGN_CENTER;
            title.SpacingBefore = 10f;
            title.SpacingAfter = 10f;
            subTitle.Alignment = Element.ALIGN_CENTER;
            subTitle.SpacingBefore = 10f;
            subTitle.SpacingAfter = 10f;
            Doc.Add(title);
            Doc.Add(subTitle);

            // Configurando a tabela do PDF
            PdfPTable table = new PdfPTable(5); // 5 colunas de dados
            table.WidthPercentage = 90;

            float[] columnWidths = new float[] { 2f, 2f, 2f, 2f, 2f };
            table.SetWidths(columnWidths);

            // Adicionando cabeçalhos manualmente
            string[] headers = {
                "Ordem de Serviço", "Tipo de Serviço", "Endereço", "Procedência", "Ano da O.S."
            };
            Font fontCabecalho = FontFactory.GetFont(FontFactory.HELVETICA_BOLD, 10, BaseColor.WHITE);
            foreach (string header in headers)
            {
                PdfPCell pdfCell = new PdfPCell(new Phrase(header, fontCabecalho));
                pdfCell.HorizontalAlignment = Element.ALIGN_CENTER;
                pdfCell.VerticalAlignment = Element.ALIGN_MIDDLE;
                pdfCell.BackgroundColor = new BaseColor(System.Drawing.ColorTranslator.FromHtml("#48a638"));
                pdfCell.FixedHeight = 40f;
                table.AddCell(pdfCell);
            }

            bool altRow = false;

            // 2. Itera sobre as linhas do DataTable, e não sobre os itens do Repeater.
            foreach (DataRow row in dtDados.Rows)
            {
                altRow = !altRow;

                // 3. Extrai os dados diretamente da DataRow.
                string numOs = row["NUM_OS"]?.ToString() ?? "";
                string dscTpoServico = row["DSC_TPO_SERVICO"]?.ToString() ?? "";
                string endereco = row["ENDERECO"]?.ToString() ?? "";
                string procedencia = row["IND_PROCEDENCIA"]?.ToString() ?? "";
                string dscAno = row["DSC_ANO"]?.ToString() ?? "";

                // Adiciona as células ao PDF
                string[] rowData = { numOs, dscTpoServico, endereco, procedencia, dscAno };
                foreach (string data in rowData)
                {
                    PdfPCell pdfCell = new PdfPCell(new Phrase(data, FontFactory.GetFont(FontFactory.HELVETICA, 10)));
                    pdfCell.BackgroundColor = altRow
                        ? new BaseColor(System.Drawing.Color.White)
                        : new BaseColor(System.Drawing.ColorTranslator.FromHtml("#E0E0E0"));
                    pdfCell.MinimumHeight = 20f;
                    pdfCell.Padding = 5;
                    table.AddCell(pdfCell);
                }
            }

            // Adicionando a tabela ao documento PDF
            Doc.Add(table);

            // Fechando o documento
            Doc.Close();

            // Configuração da resposta para o download do PDF
            DateTime dataHoraAtual = DateTime.Now;
            string dataHoraFormatada = dataHoraAtual.ToString("yyyyMMdd_HHmmss");
            string nomeArquivo = $"RelatorioHorizontal_{ddlTpoRelatorio.SelectedItem.Text}.pdf";

            Response.ContentType = "application/pdf";
            Response.AddHeader("content-disposition", "attachment;filename=" + nomeArquivo);
            Response.Cache.SetCacheability(HttpCacheability.NoCache);
            Response.BinaryWrite(memoryStream.ToArray());
            Response.End();
        }
        protected void btnTabelaDados1_Click(object sender, EventArgs e)
        {
            hdnID.Value = hfIdRegistro1.Value;
            int idOS = Convert.ToInt32(hdnID.Value);
            string txtTipo = hfAcao1.Value;
            string tipo = ddlTpoRelatorio.SelectedValue;

            switch (txtTipo)
            {
                case "ver":
                    
                    DataTable dtDadosOS  = new HorizontalRelatorioDAL().SelectGeral(idOS);
                    
                    DataTable dtMateriais = new HorizontalDAL().Listar_Material(idOS, null);

                    // Verifica se há dados para gerar o relatório
                    if (dtMateriais == null || dtMateriais.Rows.Count == 0)
                    {
                        ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                            "swalPadrao('Atenção!', 'Nenhum registro encontrado para gerar o PDF.', 'warning');", true);
                        return; // Interrompe a execução se não houver dados
                    }

                    // --- O restante do código é para montar o PDF ---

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
                    img.ScaleToFit(575f, 200f);
                    img.Alignment = Element.ALIGN_CENTER;
                    Doc.Add(img);

                    // Adicionando o título abaixo da imagem
                    BaseColor color = new BaseColor(4, 81, 39);
                    Font font = FontFactory.GetFont(FontFactory.HELVETICA, 20, color);
                    Paragraph title = new Paragraph($"Relatório de Sinalização Horizontal", font);
                    title.Alignment = Element.ALIGN_CENTER;
                    title.SpacingBefore = 10f;
                    title.SpacingAfter = 10f;
                    Doc.Add(title);
                    
                    // ===================================================================================
                    // ============ INÍCIO DO CÓDIGO DO PAINEL DE DADOS GERAIS (VERSÃO ATUALIZADA) ============
                    // ===================================================================================

                    // Adiciona um espaçamento antes do painel
                    Doc.Add(new Paragraph(" "));

                    // Fontes que serão usadas
                    Font fonteRotulo = FontFactory.GetFont(FontFactory.HELVETICA_BOLD, 10);
                    Font fonteValor = FontFactory.GetFont(FontFactory.HELVETICA, 10);
                    Font fonteTituloSecao = FontFactory.GetFont(FontFactory.HELVETICA_BOLD, 10, BaseColor.WHITE);
                    BaseColor corCabecalho = new BaseColor(System.Drawing.ColorTranslator.FromHtml("#48a638"));

                    // Tabela principal que conterá todas as seções de dados
                    PdfPTable painelDadosGerais = new PdfPTable(2);
                    painelDadosGerais.WidthPercentage = 90;
                    painelDadosGerais.SetWidths(new float[] { 1f, 3f });

                    // --- Função auxiliar para adicionar títulos de seção ---
                    Action<string> adicionarTituloSecao = (textoTitulo) =>
                    {
                        PdfPCell cellTitulo = new PdfPCell(new Phrase(textoTitulo, fonteTituloSecao));
                        cellTitulo.Colspan = 2;
                        cellTitulo.HorizontalAlignment = Element.ALIGN_CENTER;
                        cellTitulo.BackgroundColor = corCabecalho;
                        cellTitulo.Padding = 5;
                        painelDadosGerais.AddCell(cellTitulo);
                    };

                    // --- Função auxiliar para adicionar linhas de dados (Rótulo + Valor) ---
                    Action<string, string> adicionarLinha = (rotulo, valor) =>
                    {
                        painelDadosGerais.AddCell(new PdfPCell(new Phrase(rotulo, fonteRotulo)) { Border = PdfPCell.NO_BORDER, Padding = 4 });
                        painelDadosGerais.AddCell(new PdfPCell(new Phrase(valor, fonteValor)) { Border = PdfPCell.NO_BORDER, Padding = 4 });
                    };

                    // Se houver dados em dtDadosOS, preenche o painel
                    if (dtDadosOS != null && dtDadosOS.Rows.Count > 0)
                    {
                        DataRow osRow = dtDadosOS.Rows[0];

                        // <<< NOVIDADE: Criação da "Faixa" de Dados Principais >>>
                        // Criamos uma tabela interna com 5 colunas para os 5 campos principais
                        PdfPTable faixaPrincipais = new PdfPTable(4);
                        faixaPrincipais.WidthPercentage = 100;

                        // Função para criar uma célula da faixa (Rótulo em negrito + valor normal)
                        Func<string, string, PdfPCell> criarCelulaFaixa = (rotulo, valor) =>
                        {
                            Phrase p = new Phrase();
                            p.Add(new Chunk(rotulo, fonteRotulo));
                            p.Add(new Chunk(valor, fonteValor));
                            PdfPCell cell = new PdfPCell(p);
                            cell.Padding = 5;
                            cell.HorizontalAlignment = Element.ALIGN_CENTER;
                            cell.VerticalAlignment = Element.ALIGN_MIDDLE;
                            return cell;
                        };

                        // Adiciona as 5 células à tabela da faixa
                        faixaPrincipais.AddCell(criarCelulaFaixa("Nº O.S.: ", osRow["NUM_OS"].ToString()));
                        faixaPrincipais.AddCell(criarCelulaFaixa("Data: ", Convert.ToDateTime(osRow["DTA_CRIACAO"]).ToString("dd/MM/yyyy")));
                        faixaPrincipais.AddCell(criarCelulaFaixa("Ano: ", osRow["DSC_ANO"].ToString()));
                        faixaPrincipais.AddCell(criarCelulaFaixa("Período: ", osRow["DSC_PERIODO"].ToString()));

                        // Colocamos essa tabela-faixa dentro de uma célula que ocupa a largura total da tabela principal
                        PdfPCell celulaFaixaContainer = new PdfPCell(faixaPrincipais);
                        celulaFaixaContainer.Colspan = 2;
                        painelDadosGerais.AddCell(celulaFaixaContainer);


                        // Seção: Localização (continua como antes)
                        adicionarTituloSecao("LOCALIZAÇÃO");
                        adicionarLinha("Endereço:", osRow["ENDERECO"].ToString());
                        adicionarLinha("Setor:", osRow["COD_SETOR"].ToString());
                        adicionarLinha("Latitude:", osRow["DSC_LATITUDE"].ToString());
                        adicionarLinha("Longitude:", osRow["DSC_LONGITUDE"].ToString());
                        adicionarLinha("Logradouros Comp.:", osRow["NOM_LOGS_COMP"].ToString());
                        adicionarLinha("Bairros Comp.:", osRow["NOM_BAIRROS_COMP"].ToString());

                        // Seção: Dados Gerais (continua como antes)
                        string dataTerminoStr = osRow["DTA_TERMINO_SERV"]?.ToString();
                        adicionarTituloSecao("DADOS GERAIS");
                        adicionarLinha("Responsável O.S.:", osRow["IND_RESP_OS"].ToString());
                        adicionarLinha("Responsável Geral:", osRow["IND_RESP_GERAL"].ToString());
                        adicionarLinha("Tipo de Serviço:", osRow["DSC_TPO_SERVICO"].ToString());
                        adicionarLinha("Data Início:", Convert.ToDateTime(osRow["DTA_INICIO_SERV"]).ToString("dd/MM/yyyy"));
                        adicionarLinha("Data Término:", string.IsNullOrEmpty(dataTerminoStr) ? "" : Convert.ToDateTime(dataTerminoStr).ToString("dd/MM/yyyy"));
                        adicionarLinha("Hora Início:", osRow["DSC_HR_INICIO_SERV"].ToString());
                        adicionarLinha("Hora Término:", osRow["DSC_HR_TERMINO_SERV"].ToString());
                    }

                    // Adiciona o painel completo da primeira página ao documento
                    Doc.Add(painelDadosGerais);

                    // Força a criação de uma nova página para a tabela de materiais
                    Doc.NewPage();

                    // =================================================================================
                    // ============ FIM DO CÓDIGO DO PAINEL DE DADOS GERAIS ============================
                    // =================================================================================


                    // <<< NOVIDADE: Adicionando título para a tabela de materiais >>>
                    Font fonteTituloMateriais = FontFactory.GetFont(FontFactory.HELVETICA_BOLD, 14);
                    Paragraph tituloMateriais = new Paragraph("Lista de Materiais", fonteTituloMateriais);
                    tituloMateriais.Alignment = Element.ALIGN_CENTER;
                    tituloMateriais.SpacingAfter = 15f; // Espaço entre o título e a tabela
                    Doc.Add(tituloMateriais);

                    // Configurando a tabela do PDF
                    PdfPTable table = new PdfPTable(7); // 7 colunas de dados
                    table.WidthPercentage = 90;

                    float[] columnWidths = new float[] { 2f, 2f, 2f, 2f, 2f, 2f, 2f };
                    table.SetWidths(columnWidths);

                    // Adicionando cabeçalhos manualmente
                    string[] headers = 
                    {
                        "Tipo de sinalização", "Tipo do material", "Cor do material", "Quantidade de serviços", "ML", "Largura", "M²"
                    };
                    Font fontCabecalho = FontFactory.GetFont(FontFactory.HELVETICA_BOLD, 10, BaseColor.WHITE);
                    foreach (string header in headers)
                    {
                        PdfPCell pdfCell = new PdfPCell(new Phrase(header, fontCabecalho));
                        pdfCell.HorizontalAlignment = Element.ALIGN_CENTER;
                        pdfCell.VerticalAlignment = Element.ALIGN_MIDDLE;
                        pdfCell.BackgroundColor = new BaseColor(System.Drawing.ColorTranslator.FromHtml("#48a638"));
                        pdfCell.FixedHeight = 40f;
                        table.AddCell(pdfCell);
                    }

                    bool altRow = false;

                    // 2. Itera sobre as linhas do DataTable, e não sobre os itens do Repeater.
                    foreach (DataRow row in dtMateriais.Rows)
                    {
                        altRow = !altRow;

                        // 3. Extrai os dados diretamente da DataRow.
                        string tpoSinalizacao = row["TPO_SINALIZACAO"]?.ToString() ?? "";
                        string tpoMaterial = row["TPO_MATERIAL"]?.ToString() ?? "";
                        string nomCor = row["NOM_COR"]?.ToString() ?? "";
                        string numQtdServico = row["NUM_QTD_SERVICO"]?.ToString() ?? "";
                        string numMl = row["NUM_ML_SERVICO"]?.ToString() ?? "";
                        string numLargura = row["NUM_LARGURA_SERVICO"]?.ToString() ?? "";
                        string numM2 = row["NUM_M2_MATERIAL"]?.ToString() ?? "";

                        // Adiciona as células ao PDF
                        string[] rowData = { tpoSinalizacao, tpoMaterial, nomCor, numQtdServico, numMl, numLargura, numM2 };
                        foreach (string data in rowData)
                        {
                            PdfPCell pdfCell = new PdfPCell(new Phrase(data, FontFactory.GetFont(FontFactory.HELVETICA, 10)));
                            pdfCell.BackgroundColor = altRow
                                ? new BaseColor(System.Drawing.Color.White)
                                : new BaseColor(System.Drawing.ColorTranslator.FromHtml("#E0E0E0"));
                            pdfCell.MinimumHeight = 20f;
                            pdfCell.Padding = 5;
                            table.AddCell(pdfCell);
                        }
                    }

                    // Adicionando a tabela ao documento PDF
                    Doc.Add(table);

                    // Fechando o documento
                    Doc.Close();

                    // Configuração da resposta para o download do PDF
                    DateTime dataHoraAtual = DateTime.Now;
                    string dataHoraFormatada = dataHoraAtual.ToString("yyyyMMdd_HHmmss");
                    string nomeArquivo = $"RelatorioHorizontal_{ddlTpoRelatorio.SelectedItem.Text}.pdf";

                    Response.ContentType = "application/pdf";
                    Response.AddHeader("content-disposition", "attachment;filename=" + nomeArquivo);
                    Response.Cache.SetCacheability(HttpCacheability.NoCache);
                    Response.BinaryWrite(memoryStream.ToArray());
                    Response.End();

                    break;
            }
            descerpag(600);
        }
        protected void btnPesquisar_Click(object sender, EventArgs e)
        {
            string tipo = ddlTpoRelatorio.SelectedValue;

            if (tipo != "Selecione")
            {
                switch (tipo)
                {
                    case "0":
                        CarregarGridRelatorio("GERAL", null, null);
                        break;
                    case "1":
                        CarregarGridRelatorio("VIA", txtCodLog.Text, null);
                        break;
                    case "2":
                        CarregarGridRelatorio("DATA", txtDataInicial.Text, txtDataFinal.Text);
                        break;
                    case "3":
                        //CarregarGridRelatorio("PROCED", ddlProcedencia.SelectedValue, null);  
                        break;
                    case "4":
                        // O relatório é carregado a partir do botão do grid de tipos de sinalizações
                        //CarregarGridRelatorio("TPO_SINALIZ", tposSelecionados, null);
                        break;
                }
            }
            divBtnPdf.Visible = true;
        }


        // Relatório por OS
        private void CarregarGridRelatorio(string ptpoFiltro, string pfiltro1, string pfiltro2)
        {
            string tpoPdf = null;

            if (ddlTpoPdf.SelectedValue == "-1")
            {
                ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                    "swalPadrao('Atenção!', 'Selecione o tipo do conteúdo do PDF.', 'warning');", true);
            }
            else if (ddlTpoPdf.SelectedValue == "0")
            {
                tpoPdf = null;
            }
            else if (ddlTpoPdf.SelectedValue == "1")
            {
                tpoPdf = "COMPLETO";
            }

            DataTable dt = new HorizontalRelatorioDAL().Relatorio_Geral(ptpoFiltro, pfiltro1, pfiltro2, tpoPdf);

            if (dt.Rows.Count > 0)
            {
                rptTabelaDados1.DataSource = dt;
                rptTabelaDados1.DataBind();

                divTabela.Visible = true;
                divRelatorioTpoSinaliz.Visible = false;
            }
            else
            {
                ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                "swalPadrao('Atenção!', 'Nenhuma ordem de serviço encontrada.', 'warning');", true);

                divTabela.Visible = false;
            }
        }
        private void CarregarRelatorioGeral(string id)
        {
            HorizontalInfo Info = new HorizontalInfo();
            //Info = new HorizontalRelatorioDAL().Relatorio_Geral(id);
            //if (Info != null)
            //{
            //    // Primeira Linha
            //    lblPeriodo.Text = Info.Periodo;
            //    lblDocumento.Text = Info.DscProcedencia;
            //    lblGerRespo.Text = Info.ResponsavelGER;

            //    // Segunda Linha
            //    lblOS.Text = Info.NumOS;
            //    lblDataEmissao.Text = Info.DtaCriacao;
            //    lblExecMopCTDA.Text = Info.IndMOPCTDA;

            //    // Terceira Linha
            //    lblExecutor.Text = Info.TpoExecServico;
            //    lblLocal.Text = Info.Endereco;
            //    lblZIT_Setores.Text = Info.CodSetor;
            //}
        }


        // Relatório por via
        protected void txtNomLog_TextChanged(object sender, EventArgs e)
        {
            if (txtNomLog.Text.Contains(" - "))
            {
                string nome_log = txtNomLog.Text;
                int posicaoCaractere = nome_log.LastIndexOf("- ");
                string conteudoAntes = nome_log.Substring(0, posicaoCaractere).Trim();
                nome_log = nome_log.Substring(posicaoCaractere + 1);
                txtCodLog.Text = nome_log.Trim();
                txtNomLog.Text = conteudoAntes;
            }
            else
            {
                ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                "swalPadrao('Atenção!', 'Logradouro não encontrado.', 'warning');", true);
            }

            ScriptManager.RegisterStartupScript(this, GetType(), "esconderLoading", "esconderLoading();", true);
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


        // Relatório por procedência
        private void CarregarComboProced()
        {
            DataTable dt = new HorizontalTabAuxDAL().Listar("3");

            if (dt != null && dt.Rows.Count > 0)
            {
                ddlProcedencia.Items.Clear(); // Limpa antes de adicionar novos itens
                ddlProcedencia.DataSource = dt;
                ddlProcedencia.DataBind();
                ddlProcedencia.Items.Insert(0, new System.Web.UI.WebControls.ListItem("Selecione", ""));
            }
        }
        protected void ddlProcedencia_SelectedIndexChanged(object sender, EventArgs e)
        {
            CarregarRelatorioProced(ddlProcedencia.SelectedValue);
            divTabelaProced.Visible = true;
            ddlProcedencia.Enabled = false;
        }
        private void CarregarRelatorioProced(string id)
        {
            HorizontalInfo Info = new HorizontalInfo();
            //Info = new HorizontalRelatorioDAL().Relatorio_Geral(id);

            //// Primeira Linha
            //lblPeriodo.Text = Info.Periodo;
            //lblDocumento.Text = Info.DscProcedencia;
            //lblGerRespo.Text = Info.ResponsavelGER;

            //// Segunda Linha
            //lblOS.Text = Info.NumOS;
            //lblDataEmissao.Text = Info.DtaCriacao;
            ////lblExecMopCTDA.Text = Info.ExecMOPCTDA;

            //// Terceira Linha
            //lblExecutor.Text = Info.ReferenciaOSCTDA;
            //lblLocal.Text = Info.Endereco;
            //lblZIT_Setores.Text = Info.CodSetor;
        }


        // Relatório por tipo de sinalização
        private void CarregarGridTpoSinaliz()
        {
            DataTable dt = new HorizontalTabAuxDAL().Listar("0");
            if (dt.Rows.Count > 0)
            {
                rptTabelaDados2.DataSource = dt;
                rptTabelaDados2.DataBind();
            }
            else
            {
                rptTabelaDados2.DataSource = null;
                rptTabelaDados2.DataBind();
                ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                    "swalPadrao('Informação!', 'Nenhum tipo de sinalização encontrado.', 'info')", true);
            }
        }
        protected void btnTabelaDados2_Click(object sender, EventArgs e)
        {
            string tpoSinalizacao = hfIdRegistro2.Value;

            if (tpoSinalizacao != "")
            {
                CarregarGridRelatorio("TPO_SINALIZ", tpoSinalizacao, null);
            }
        }



        // Relatório Materiais

        private DataTable GerarRelatorioPorOS(string pId)
        {
            string numOS = "";
            DataTable dtOriginal = new HorizontalDAL().Listar(1); // Lista todos os dados
            DataView dvFiltrado = new DataView(dtOriginal);
            dvFiltrado.RowFilter = $"ID = '{ID}'";

            DataTable dtNovo = new DataTable();
            dtNovo.Columns.Add("NUM_OS");
            dtNovo.Columns.Add("DTA_CRIACAO");
            dtNovo.Columns.Add("DSC_TPO_SERVICO");
            dtNovo.Columns.Add("DSC_SERVICO_OS");

            if (dvFiltrado.Count > 0)
            {
                DataRowView row = dvFiltrado[0];
                numOS = row["NUM_OS"].ToString();
                string servicosConcatenados = row["DSC_SERVICO_OS"].ToString();

                if (!string.IsNullOrEmpty(servicosConcatenados))
                {
                    string[] servicos = servicosConcatenados.Split(',');

                    foreach (string servico in servicos)
                    {
                        DataTable dtMateriais = new HorizontalDAL().Listar_Material(Convert.ToInt32(pId), null); // Lista todos os dados
                        DataRow newRow = dtNovo.NewRow();
                        newRow["NUM_OS"] = row["NUM_OS"];
                        newRow["DTA_CRIACAO"] = row["DTA_CRIACAO"];
                        newRow["DSC_SERVICO_OS"] = servico.Trim();
                        newRow["DSC_TPO_SERVICO"] = row["DSC_TPO_SERVICO"];

                        dtNovo.Rows.Add(newRow);
                    }
                }
            }

            if (dtNovo.Rows.Count > 0)
            {
                return dtNovo;
            }
            else
            {
                ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                    "Swal.fire('Atenção!', 'Nenhum registro encontrado.', 'warning');", true);
                return null;
            }
        }

    }
}