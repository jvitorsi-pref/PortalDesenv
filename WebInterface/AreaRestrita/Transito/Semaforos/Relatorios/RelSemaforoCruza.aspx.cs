using iTextSharp.text;
using iTextSharp.text.pdf;
using iTextSharp.tool.xml;
using PortalSiga.OracleDAL.AreaRestrita.Transito;
using PortalSiga.WebControls;
using System;
using System.Data;
using System.IO;
using System.Text;
using System.Web.UI;
using System.Drawing;
using Image = iTextSharp.text.Image;
using Font = iTextSharp.text.Font;
using System.Web;
using Rectangle = iTextSharp.text.Rectangle;

namespace WebInterface.AreaRestrita.Transito.Semaforos.Relatorios
{
    public partial class RelSemaforoCruza : PageBase
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            // Define qual permissão é necessária para acessar essa página
            PermissaoNecessaria = "TransitoSemaforos;TransitoSemaforosOperacional";
            //Botão Voltar
            BotaoVoltar.Click += BotaoVoltar_Click;

            if (!IsPostBack)
            {
                ScriptManager.RegisterStartupScript(this, GetType(), "mostrarLoading", "mostrarLoading();", true);
                divVisualizar.Visible = true;
                Pesquisar();
            }
        }
        protected void BotaoVoltar_Click(object sender, EventArgs e)
        {
            Response.Redirect("~/AreaRestrita/Transito/Semaforos/MenuRelatorios.aspx");
        }
        protected void btnGerarPDF_Click(object sender, ImageClickEventArgs e)
        {
            GerarPDF();
        }
        private void Pesquisar()
        {
            DataTable dt = new RelatorioDAL().RelatorioCruzamento();

            if (dt.Rows.Count > 0)
            {
                lblSema_Cadas.Text = dt.Rows[0]["QTD_SEMAFOROS"].ToString();
                lblSema_CadasCruza.Text = dt.Rows[0]["QTD_SEMAF_CRUZ"].ToString();
                lblSema_CadasVias.Text = dt.Rows[0]["QTD_SEMAF_VIAS"].ToString();
                lblCont_FlexconI.Text = dt.Rows[0]["TPO_CONTR_FLEXCON_I"].ToString();
                lblCont_FlexconIII.Text = dt.Rows[0]["TPO_CONTR_FLEXCON_III"].ToString();
                lblCont_IPISIS.Text = dt.Rows[0]["TPO_CONTR_IPISIS"].ToString();
                lblCont_FlexconIV.Text = dt.Rows[0]["TPO_CONTR_FLEXCON_IV"].ToString();
                lblCont_GW1.Text = dt.Rows[0]["TPO_CONTR_GW_1"].ToString();
                lblCont_GW3.Text = dt.Rows[0]["TPO_CONTR_GW_3"].ToString();
                lblCont_GWSIEMENS.Text = dt.Rows[0]["TPO_CONTR_GW_SIEMENS"].ToString();
                lblLamp_Incandescente.Text = dt.Rows[0]["TPO_LAMP_INCANDESCENTE"].ToString();
                lblLamp_Halogena.Text = dt.Rows[0]["TPO_LAMP_HALOGENA"].ToString();
                lblLamp_LED.Text = dt.Rows[0]["TPO_LAMP_LED"].ToString();
                lblLamp_Misto.Text = dt.Rows[0]["TPO_LAMP_MISTO"].ToString();
                lblRota_1.Text = dt.Rows[0]["ROTA_1"].ToString();
                lblRota_2.Text = dt.Rows[0]["ROTA_2"].ToString();
                lblRota_3.Text = dt.Rows[0]["ROTA_3"].ToString();
                lblRota_4.Text = dt.Rows[0]["ROTA_4"].ToString();
                lblVolt_110.Text = dt.Rows[0]["VOLT_110"].ToString();
                lblVolt_127.Text = dt.Rows[0]["VOLT_127"].ToString();
                lblVolt_220.Text = dt.Rows[0]["VOLT_220"].ToString();
                lblRede_1.Text = dt.Rows[0]["REDE_1"].ToString();
                lblRede_2.Text = dt.Rows[0]["REDE_2"].ToString();
                lblRede_4.Text = dt.Rows[0]["REDE_4"].ToString();
                lblRede_6.Text = dt.Rows[0]["REDE_6"].ToString();
                lblRede_7.Text = dt.Rows[0]["REDE_7"].ToString();
                lblRede_8.Text = dt.Rows[0]["REDE_8"].ToString();
                lblRede_9.Text = dt.Rows[0]["REDE_9"].ToString();
                lblRede_11.Text = dt.Rows[0]["REDE_11"].ToString();
                lblRede_12.Text = dt.Rows[0]["REDE_12"].ToString();
                lblRede_13.Text = dt.Rows[0]["REDE_13"].ToString();
                lblRede_14.Text = dt.Rows[0]["REDE_14"].ToString();
                lblRede_15.Text = dt.Rows[0]["REDE_15"].ToString();
                lblRede_Cabo.Text = dt.Rows[0]["REDE_CABO"].ToString();
                lblRede_IP01.Text = dt.Rows[0]["REDE_IP01"].ToString();
                lblRede_IP02.Text = dt.Rows[0]["REDE_IP02"].ToString();
                lblRede_ISOL.Text = dt.Rows[0]["REDE_ISOL"].ToString();
                lblRede_SIEMENS.Text = dt.Rows[0]["REDE_SIEMENS"].ToString();
                lblRede_SINC.Text = dt.Rows[0]["REDE_SINC"].ToString();
                lblSinc_Cabo.Text = dt.Rows[0]["SINCR_CABO"].ToString();
                lblSinc_GPS.Text = dt.Rows[0]["SINCR_GPS"].ToString();
                lblSinc_ISOL.Text = dt.Rows[0]["SINCR_ISOL"].ToString();
                lblSinc_SBC.Text = dt.Rows[0]["SINCR_SBC"].ToString();

                lblSema_Cadas.ControlStyle.BackColor = (dt.Rows[0]["QTD_SEMAFOROS"].ToString() != "0" ? ColorTranslator.FromHtml("#ade0a4") : Color.White);
                lblSema_CadasCruza.ControlStyle.BackColor = (dt.Rows[0]["QTD_SEMAF_CRUZ"].ToString() != "0" ? ColorTranslator.FromHtml("#ade0a4") : Color.White);
                lblSema_CadasVias.ControlStyle.BackColor = (dt.Rows[0]["QTD_SEMAF_VIAS"].ToString() != "0" ? ColorTranslator.FromHtml("#ade0a4") : Color.White);
                lblCont_FlexconI.ControlStyle.BackColor = (dt.Rows[0]["TPO_CONTR_FLEXCON_I"].ToString() != "0" ? ColorTranslator.FromHtml("#ade0a4") : Color.White);
                lblCont_FlexconIII.ControlStyle.BackColor = (dt.Rows[0]["TPO_CONTR_FLEXCON_III"].ToString() != "0" ? ColorTranslator.FromHtml("#ade0a4") : Color.White);
                lblCont_IPISIS.ControlStyle.BackColor = (dt.Rows[0]["TPO_CONTR_IPISIS"].ToString() != "0" ? ColorTranslator.FromHtml("#ade0a4") : Color.White);
                lblCont_FlexconIV.ControlStyle.BackColor = (dt.Rows[0]["TPO_CONTR_FLEXCON_IV"].ToString() != "0" ? ColorTranslator.FromHtml("#ade0a4") : Color.White);
                lblCont_GW1.ControlStyle.BackColor = (dt.Rows[0]["TPO_CONTR_GW_1"].ToString() != "0" ? ColorTranslator.FromHtml("#ade0a4") : Color.White);
                lblCont_GW3.ControlStyle.BackColor = (dt.Rows[0]["TPO_CONTR_GW_3"].ToString() != "0" ? ColorTranslator.FromHtml("#ade0a4") : Color.White);
                lblCont_GWSIEMENS.ControlStyle.BackColor = (dt.Rows[0]["TPO_CONTR_GW_SIEMENS"].ToString() != "0" ? ColorTranslator.FromHtml("#ade0a4") : Color.White);
                lblLamp_Incandescente.ControlStyle.BackColor = (dt.Rows[0]["TPO_LAMP_INCANDESCENTE"].ToString() != "0" ? ColorTranslator.FromHtml("#ade0a4") : Color.White);
                lblLamp_Halogena.ControlStyle.BackColor = (dt.Rows[0]["TPO_LAMP_HALOGENA"].ToString() != "0" ? ColorTranslator.FromHtml("#ade0a4") : Color.White);
                lblLamp_LED.ControlStyle.BackColor = (dt.Rows[0]["TPO_LAMP_LED"].ToString() != "0" ? ColorTranslator.FromHtml("#ade0a4") : Color.White);
                lblLamp_Misto.ControlStyle.BackColor = (dt.Rows[0]["TPO_LAMP_MISTO"].ToString() != "0" ? ColorTranslator.FromHtml("#ade0a4") : Color.White);

                lblRota_1.ControlStyle.BackColor = (dt.Rows[0]["ROTA_1"].ToString() != "0" ? ColorTranslator.FromHtml("#ade0a4") : Color.White);
                lblRota_2.ControlStyle.BackColor = (dt.Rows[0]["ROTA_2"].ToString() != "0" ? ColorTranslator.FromHtml("#ade0a4") : Color.White);
                lblRota_3.ControlStyle.BackColor = (dt.Rows[0]["ROTA_3"].ToString() != "0" ? ColorTranslator.FromHtml("#ade0a4") : Color.White);
                lblRota_4.ControlStyle.BackColor = (dt.Rows[0]["ROTA_4"].ToString() != "0" ? ColorTranslator.FromHtml("#ade0a4") : Color.White);
                lblVolt_110.ControlStyle.BackColor = (dt.Rows[0]["VOLT_110"].ToString() != "0" ? ColorTranslator.FromHtml("#ade0a4") : Color.White);
                lblVolt_127.ControlStyle.BackColor = (dt.Rows[0]["VOLT_127"].ToString() != "0" ? ColorTranslator.FromHtml("#ade0a4") : Color.White);
                lblVolt_220.ControlStyle.BackColor = (dt.Rows[0]["VOLT_220"].ToString() != "0" ? ColorTranslator.FromHtml("#ade0a4") : Color.White);
                lblRede_1.ControlStyle.BackColor = (dt.Rows[0]["REDE_1"].ToString() != "0" ? ColorTranslator.FromHtml("#ade0a4") : Color.White);
                lblRede_2.ControlStyle.BackColor = (dt.Rows[0]["REDE_2"].ToString() != "0" ? ColorTranslator.FromHtml("#ade0a4") : Color.White);
                lblRede_4.ControlStyle.BackColor = (dt.Rows[0]["REDE_4"].ToString() != "0" ? ColorTranslator.FromHtml("#ade0a4") : Color.White);
                lblRede_6.ControlStyle.BackColor = (dt.Rows[0]["REDE_6"].ToString() != "0" ? ColorTranslator.FromHtml("#ade0a4") : Color.White);
                lblRede_7.ControlStyle.BackColor = (dt.Rows[0]["REDE_7"].ToString() != "0" ? ColorTranslator.FromHtml("#ade0a4") : Color.White);
                lblRede_8.ControlStyle.BackColor = (dt.Rows[0]["REDE_8"].ToString() != "0" ? ColorTranslator.FromHtml("#ade0a4") : Color.White);
                lblRede_9.ControlStyle.BackColor = (dt.Rows[0]["REDE_9"].ToString() != "0" ? ColorTranslator.FromHtml("#ade0a4") : Color.White);
                lblRede_11.ControlStyle.BackColor = (dt.Rows[0]["REDE_11"].ToString() != "0" ? ColorTranslator.FromHtml("#ade0a4") : Color.White);
                lblRede_12.ControlStyle.BackColor = (dt.Rows[0]["REDE_12"].ToString() != "0" ? ColorTranslator.FromHtml("#ade0a4") : Color.White);
                lblRede_13.ControlStyle.BackColor = (dt.Rows[0]["REDE_13"].ToString() != "0" ? ColorTranslator.FromHtml("#ade0a4") : Color.White);
                lblRede_14.ControlStyle.BackColor = (dt.Rows[0]["REDE_14"].ToString() != "0" ? ColorTranslator.FromHtml("#ade0a4") : Color.White);
                lblRede_15.ControlStyle.BackColor = (dt.Rows[0]["REDE_15"].ToString() != "0" ? ColorTranslator.FromHtml("#ade0a4") : Color.White);
                lblRede_Cabo.ControlStyle.BackColor = (dt.Rows[0]["REDE_CABO"].ToString() != "0" ? ColorTranslator.FromHtml("#ade0a4") : Color.White);
                lblRede_IP01.ControlStyle.BackColor = (dt.Rows[0]["REDE_IP01"].ToString() != "0" ? ColorTranslator.FromHtml("#ade0a4") : Color.White);
                lblRede_IP02.ControlStyle.BackColor = (dt.Rows[0]["REDE_IP02"].ToString() != "0" ? ColorTranslator.FromHtml("#ade0a4") : Color.White);
                lblRede_ISOL.ControlStyle.BackColor = (dt.Rows[0]["REDE_ISOL"].ToString() != "0" ? ColorTranslator.FromHtml("#ade0a4") : Color.White);
                lblRede_SIEMENS.ControlStyle.BackColor = (dt.Rows[0]["REDE_SIEMENS"].ToString() != "0" ? ColorTranslator.FromHtml("#ade0a4") : Color.White);
                lblRede_SINC.ControlStyle.BackColor = (dt.Rows[0]["REDE_SINC"].ToString() != "0" ? ColorTranslator.FromHtml("#ade0a4") : Color.White);
                lblSinc_Cabo.ControlStyle.BackColor = (dt.Rows[0]["SINCR_CABO"].ToString() != "0" ? ColorTranslator.FromHtml("#ade0a4") : Color.White);
                lblSinc_GPS.ControlStyle.BackColor = (dt.Rows[0]["SINCR_GPS"].ToString() != "0" ? ColorTranslator.FromHtml("#ade0a4") : Color.White);
                lblSinc_ISOL.ControlStyle.BackColor = (dt.Rows[0]["SINCR_ISOL"].ToString() != "0" ? ColorTranslator.FromHtml("#ade0a4") : Color.White);
                lblSinc_SBC.ControlStyle.BackColor = (dt.Rows[0]["SINCR_SBC"].ToString() != "0" ? ColorTranslator.FromHtml("#ade0a4") : Color.White);

                int intTotal = Convert.ToInt32(dt.Rows[0]["QTD_SEMAFOROS"]);

                lblCadasIncom_Cruza.Text = (intTotal - (Convert.ToInt32(dt.Rows[0]["QTD_SEMAF_CRUZ"])) - (Convert.ToInt32(dt.Rows[0]["QTD_SEMAF_VIAS"]))).ToString();

                lblCadasIncom_Contro.Text = (intTotal - (Convert.ToInt32(dt.Rows[0]["TPO_CONTR_FLEXCON_I"])) - (Convert.ToInt32(dt.Rows[0]["TPO_CONTR_FLEXCON_III"]))
                    - (Convert.ToInt32(dt.Rows[0]["TPO_CONTR_IPISIS"])) - (Convert.ToInt32(dt.Rows[0]["TPO_CONTR_FLEXCON_IV"])) - (Convert.ToInt32(dt.Rows[0]["TPO_CONTR_GW_1"]))
                    - (Convert.ToInt32(dt.Rows[0]["TPO_CONTR_GW_3"])) - (Convert.ToInt32(dt.Rows[0]["TPO_CONTR_GW_SIEMENS"]))).ToString();

                lblCadasIncom_Lamp.Text = (intTotal - (Convert.ToInt32(dt.Rows[0]["TPO_LAMP_INCANDESCENTE"])) - (Convert.ToInt32(dt.Rows[0]["TPO_LAMP_HALOGENA"]))
                    - (Convert.ToInt32(dt.Rows[0]["TPO_LAMP_LED"])) - (Convert.ToInt32(dt.Rows[0]["TPO_LAMP_MISTO"]))).ToString();

                lblCadasIncom_Rede.Text = (intTotal - (Convert.ToInt32(dt.Rows[0]["REDE_1"])) - (Convert.ToInt32(dt.Rows[0]["REDE_2"])) - (Convert.ToInt32(dt.Rows[0]["REDE_4"]))
                    - (Convert.ToInt32(dt.Rows[0]["REDE_6"])) - (Convert.ToInt32(dt.Rows[0]["REDE_7"])) - (Convert.ToInt32(dt.Rows[0]["REDE_8"])) - (Convert.ToInt32(dt.Rows[0]["REDE_9"]))
                    - (Convert.ToInt32(dt.Rows[0]["REDE_11"])) - (Convert.ToInt32(dt.Rows[0]["REDE_12"])) - (Convert.ToInt32(dt.Rows[0]["REDE_13"])) - (Convert.ToInt32(dt.Rows[0]["REDE_14"]))
                    - (Convert.ToInt32(dt.Rows[0]["REDE_15"])) - (Convert.ToInt32(dt.Rows[0]["REDE_CABO"])) - (Convert.ToInt32(dt.Rows[0]["REDE_IP01"])) - (Convert.ToInt32(dt.Rows[0]["REDE_IP02"]))
                    - (Convert.ToInt32(dt.Rows[0]["REDE_ISOL"])) - (Convert.ToInt32(dt.Rows[0]["REDE_SIEMENS"])) - (Convert.ToInt32(dt.Rows[0]["REDE_SINC"]))).ToString();

                lblCadasIncom_Rotas.Text = (intTotal - (Convert.ToInt32(dt.Rows[0]["ROTA_1"])) - (Convert.ToInt32(dt.Rows[0]["ROTA_2"])) - (Convert.ToInt32(dt.Rows[0]["ROTA_3"]))
                    - (Convert.ToInt32(dt.Rows[0]["ROTA_4"]))).ToString();

                lblCadasIncom_Sinc.Text = (intTotal - (Convert.ToInt32(dt.Rows[0]["SINCR_CABO"])) - (Convert.ToInt32(dt.Rows[0]["SINCR_GPS"])) - (Convert.ToInt32(dt.Rows[0]["SINCR_ISOL"]))
                    - (Convert.ToInt32(dt.Rows[0]["SINCR_SBC"]))).ToString();

                lblCadasIncom_Volt.Text = (intTotal - (Convert.ToInt32(dt.Rows[0]["VOLT_110"])) - (Convert.ToInt32(dt.Rows[0]["VOLT_127"])) - (Convert.ToInt32(dt.Rows[0]["VOLT_220"]))).ToString();

                lblCadasIncom_Cruza.ControlStyle.BackColor = (lblCadasIncom_Cruza.Text != "0" ? ColorTranslator.FromHtml("#ade0a4") : Color.White);
                lblCadasIncom_Contro.ControlStyle.BackColor = (lblCadasIncom_Contro.Text != "0" ? ColorTranslator.FromHtml("#ade0a4") : Color.White);
                lblCadasIncom_Lamp.ControlStyle.BackColor = (lblCadasIncom_Lamp.Text != "0" ? ColorTranslator.FromHtml("#ade0a4") : Color.White);
                lblCadasIncom_Rede.ControlStyle.BackColor = (lblCadasIncom_Rede.Text != "0" ? ColorTranslator.FromHtml("#ade0a4") : Color.White);
                lblCadasIncom_Rotas.ControlStyle.BackColor = (lblCadasIncom_Rotas.Text != "0" ? ColorTranslator.FromHtml("#ade0a4") : Color.White);
                lblCadasIncom_Sinc.ControlStyle.BackColor = (lblCadasIncom_Sinc.Text != "0" ? ColorTranslator.FromHtml("#ade0a4") : Color.White);
                lblCadasIncom_Volt.ControlStyle.BackColor = (lblCadasIncom_Volt.Text != "0" ? ColorTranslator.FromHtml("#ade0a4") : Color.White);

                btnGerarPDF.Visible = true;
            }
            else
            {
                btnGerarPDF.Visible = false;
                ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                "swalPadrao('Atenção!', 'Nenhum registro encontrado.', 'warning')", true);
            }
            // Ao final do processamento, registre um script para esconder o loading
            ScriptManager.RegisterStartupScript(this, GetType(), "esconderLoading", "esconderLoading();", true);
        }
        private void GerarPDF()
        {
            DataTable dt = new RelatorioDAL().RelatorioCruzamento();

            // 1. Validação robusta dos dados (melhoria do código funcional)
            if (dt == null || dt.Rows.Count == 0)
            {
                // Use o alerta que preferir
                // ClientScript.RegisterClientScriptBlock(GetType(), "alert", "swalPadrao('Atenção!', 'Nenhum registro encontrado para gerar o PDF.', 'warning')", true);
                return; // Interrompe a execução
            }

            try
            {
                int intTotal = Convert.ToInt32(dt.Rows[0]["QTD_SEMAFOROS"]);

                // 2. Construção do documento com objetos nativos iTextSharp
                using (MemoryStream memoryStream = new MemoryStream())
                {
                    Document doc = new Document(PageSize.A4, 30f, 30f, 50f, 30f);
                    PdfWriter writer = PdfWriter.GetInstance(doc, memoryStream);

                    doc.Open();

                    // Adicionando a imagem (método robusto)
                    string imageUrl = "https://siga.santoandre.sp.gov.br/Includes/Imagens/SIGA--logo-brasao-para-PDF.png";
                    Image img = Image.GetInstance(imageUrl);
                    img.ScaleToFit(400f, 100f);
                    img.Alignment = Element.ALIGN_CENTER;
                    doc.Add(img);

                    // Adicionando o título
                    BaseColor color = new BaseColor(4, 81, 39);
                    Font titleFont = FontFactory.GetFont(FontFactory.HELVETICA_BOLD, 18, color);
                    Paragraph title = new Paragraph("RELATÓRIO QUANTITATIVO DE CRUZAMENTOS SEMAFÓRIZADOS", titleFont);
                    title.Alignment = Element.ALIGN_CENTER;
                    title.SpacingBefore = 15f;
                    title.SpacingAfter = 20f;
                    doc.Add(title);

                    // 3. Usando uma PdfPTable para organizar o conteúdo (em vez de divs)
                    // Isso nos dá controle total sobre o layout.
                    PdfPTable layoutTable = new PdfPTable(2); // 2 colunas: Label e Valor
                    layoutTable.WidthPercentage = 100;
                    layoutTable.SetWidths(new float[] { 50f, 50f });

                    Font headerFont = FontFactory.GetFont(FontFactory.HELVETICA_BOLD, 16, color);
                    Font labelFont = FontFactory.GetFont(FontFactory.HELVETICA_BOLD, 10);
                    Font valueFont = FontFactory.GetFont(FontFactory.HELVETICA, 10);

                    // --- Seção: Quantidade de Semáforos ---
                    AddHeaderRow(layoutTable, "Quantidade de Semáforos", headerFont);
                    AddDataRow(layoutTable, "Cadastrada:", dt.Rows[0]["QTD_SEMAFOROS"].ToString(), labelFont, valueFont);
                    AddDataRow(layoutTable, "Cadastradas em cruzamentos:", dt.Rows[0]["QTD_SEMAF_CRUZ"].ToString(), labelFont, valueFont);
                    AddDataRow(layoutTable, "Cadastradas em vias:", dt.Rows[0]["QTD_SEMAF_VIAS"].ToString(), labelFont, valueFont);

                    // --- Seção: Voltagem ---
                    AddHeaderRow(layoutTable, "Quantidade por Tipo de Voltagem", headerFont);
                    AddDataRow(layoutTable, "110 V:", dt.Rows[0]["VOLT_110"].ToString(), labelFont, valueFont);
                    AddDataRow(layoutTable, "127 V:", dt.Rows[0]["VOLT_127"].ToString(), labelFont, valueFont);
                    AddDataRow(layoutTable, "220 V:", dt.Rows[0]["VOLT_220"].ToString(), labelFont, valueFont);

                    // --- Seção: Tipos de Controladores ---
                    AddHeaderRow(layoutTable, "Quantidade por Tipos de Controladores", headerFont);
                    AddDataRow(layoutTable, "FLEXCON I:", dt.Rows[0]["TPO_CONTR_FLEXCON_I"].ToString(), labelFont, valueFont);
                    AddDataRow(layoutTable, "FLEXCON III:", dt.Rows[0]["TPO_CONTR_FLEXCON_III"].ToString(), labelFont, valueFont);
                    // ... adicione as outras linhas de controladores aqui ...

                    // --- Seção: Cadastros Incompletos (Cálculos feitos em C#) ---
                    AddHeaderRow(layoutTable, "Quantidade de Cadastros Incompletos", headerFont);
                    string ausenciaCruzVia = (intTotal - Convert.ToInt32(dt.Rows[0]["QTD_SEMAF_CRUZ"]) - Convert.ToInt32(dt.Rows[0]["QTD_SEMAF_VIAS"])).ToString();
                    AddDataRow(layoutTable, "Ausência de Cruzamento ou Via:", ausenciaCruzVia, labelFont, valueFont);

                    // Adicione os outros cálculos de cadastros incompletos aqui, da mesma forma...

                    doc.Add(layoutTable);
                    doc.Close();

                    // 4. Configuração da resposta para download (melhoria do código funcional)
                    Response.Clear();
                    Response.ContentType = "application/pdf";
                    Response.AddHeader("content-disposition", "attachment;filename=Relatorio_Cruzamentos.pdf");
                    Response.Cache.SetCacheability(HttpCacheability.NoCache);
                    Response.BinaryWrite(memoryStream.ToArray());
                    Response.End();
                }
            }
            catch (Exception)
            {
                // É uma boa prática logar o erro para facilitar a depuração futura
                // Logger.LogError(ex); 
                // E/ou notificar o usuário
                ClientScript.RegisterClientScriptBlock(GetType(), "alert", "swalPadrao('Erro!', 'Ocorreu um erro ao gerar o PDF.', 'error')", true);
            }

        }
        protected void btnExcel_Click(object sender, ImageClickEventArgs e)
        {
            ArquivoExcel();
        }
        private void ArquivoExcel()
        {
            string pNomeArquivo = "RelatorioCruzamento" + DateTime.Now.ToString("ddMMyyyy_HHmmss") + ".csv";

            DataTable dtAuxiliar = null;
            DataTable dtNomeColunas = NomeColunasControle();
            DataTable dtDadosRelatorio = new RelatorioDAL().RelatorioCruzamento();

            int icolMax = 39;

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
                            body.Append(drLinha["" + strColuna + ""].ToString().Trim() + ";");
                        }
                        sw.WriteLine(body.ToString());
                    }
                }
                sw.Close();
            }

            string nomeArquivo = "D:/Sites/PORTAL/ARQUIVOS/Temp" + pNomeArquivo;

            Response.Clear();
            Response.ContentType = "application/octet-stream";
            Response.AddHeader("content-disposition", "attachment;filename=RelatorioCruzamento" + DateTime.Now.ToString("ddMMyyyy_HHmmss") + ".csv");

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
            for (int j = 0; j < 40; j++)
            {
                column = new DataColumn();
                column.DataType = Type.GetType("System.String");
                column.ColumnName = "" + j + "";
                table.Columns.Add(column);
            }
            row = table.NewRow();
            row["0"] = "QTD_SEMAFOROS";
            row["1"] = "QTD_SEMAF_CRUZ";
            row["2"] = "QTD_SEMAF_VIAS";
            row["3"] = "TPO_CONTR_FLEXCON_I";
            row["4"] = "TPO_CONTR_FLEXCON_III";
            row["5"] = "TPO_CONTR_IPISIS";
            row["6"] = "TPO_CONTR_FLEXCON_IV";
            row["7"] = "TPO_CONTR_GW_1";
            row["8"] = "TPO_CONTR_GW_3";
            row["9"] = "TPO_CONTR_GW_SIEMENS";
            row["10"] = "TPO_LAMP_INCANDESCENTE";
            row["11"] = "TPO_LAMP_HALOGENA";
            row["12"] = "TPO_LAMP_LED";
            row["13"] = "TPO_LAMP_MISTO";
            row["14"] = "ROTA_1";
            row["15"] = "ROTA_2";
            row["16"] = "ROTA_3";
            row["17"] = "ROTA_4";
            row["18"] = "VOLT_110";
            row["19"] = "VOLT_127";
            row["20"] = "VOLT_220";
            row["21"] = "REDE_11";
            row["22"] = "REDE_12";
            row["23"] = "REDE_13";
            row["24"] = "REDE_14";
            row["25"] = "REDE_15";
            row["26"] = "REDE_CABO";
            row["27"] = "REDE_IP01";
            row["28"] = "REDE_IP02";
            row["29"] = "REDE_ISOL";
            row["30"] = "REDE_SIEMENS";
            row["31"] = "REDE_SINC";
            row["32"] = "VOLT_110";
            row["33"] = "VOLT_127";
            row["34"] = "VOLT_220";
            row["35"] = "SINCR_CABO";
            row["36"] = "SINCR_GPS";
            row["37"] = "SINCR_ISOL";
            row["38"] = "SINCR_SBC";

            table.Rows.Add(row);
            return table;
        }
        private void AddHeaderRow(PdfPTable table, string text, Font font)
        {
            PdfPCell headerCell = new PdfPCell(new Phrase(text, font));
            headerCell.Colspan = 2;
            headerCell.HorizontalAlignment = Element.ALIGN_LEFT;
            headerCell.Border = Rectangle.NO_BORDER;
            headerCell.PaddingTop = 15f;
            headerCell.PaddingBottom = 8f;
            table.AddCell(headerCell);
        }
        private void AddDataRow(PdfPTable table, string label, string value, Font labelFont, Font valueFont)
        {
            // Célula do Rótulo (Label)
            PdfPCell labelCell = new PdfPCell(new Phrase(label, labelFont));
            labelCell.Border = Rectangle.NO_BORDER;
            labelCell.Padding = 4f;
            labelCell.HorizontalAlignment = Element.ALIGN_LEFT;
            table.AddCell(labelCell);

            // Célula do Valor
            PdfPCell valueCell = new PdfPCell(new Phrase(value, valueFont));
            valueCell.Border = Rectangle.NO_BORDER;
            valueCell.Padding = 4f;
            valueCell.HorizontalAlignment = Element.ALIGN_LEFT;
            table.AddCell(valueCell);
        }
    }
}
