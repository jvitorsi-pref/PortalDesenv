using PortalSiga.Model.AreaRestrita.Metadados;
using PortalSiga.OracleDAL.AreaRestrita.Metadados;
using PortalSiga.WebControls;
using System;
using System.Data;
using System.Web.UI;
using iTextSharp.text;
using iTextSharp.text.pdf;
using System.IO;
using System.Web;
using System.Net;
using Newtonsoft.Json;
using Ionic.Zip;

namespace WebInterface
{
    ////// Se alterar aqui, alterar em: WebInterface.PaginaMetadados
    //////                              WebInterface.AreaRestrita.Metadados.MetadadosVer

    public partial class Catalogo : PageBase
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                CarregarCombos();
                divPesquisa.Visible = true;
                divResultado.Visible = false;
                divSeletores.Visible = false;
                divSetor.Visible = false;
                divOcorrencias.Visible = false;
                divSetorQuadraLote.Visible = false;
                divSinistros.Visible = false;

                lblDataGerado.Visible = false;
                trLogo.Visible = false;
                CarregarGrid();
            }
        }
        protected void btnVoltar_Click(object sender, EventArgs e)
        {
            divPesquisa.Visible = true;
            divResultado.Visible = false;
            divSeletores.Visible = false;
            divSetor.Visible = false;
            divOcorrencias.Visible = false;
            divSinistros.Visible = false;
        }
        protected void btnTabelaDados1_Click(object sender, EventArgs e)
        {
            divPesquisa.Visible = false;
            divResultado.Visible = true;
            txtID.Text = hfIdRegistro1.Value;

            switch (hfAcao1.Value)
            {
                case "ver":
                    trLogo.Visible = false;

                    CarregarCampos();

                    if ((txtNomView.Text == "SIGA_CAD_SETOR_FISCAL") || (txtNomView.Text == "SIGA_CAD_QUADRA_FISCAL") || (txtNomView.Text == "SIGA_CAD_LOTE"))
                    {
                        divSetorQuadraLote.Visible = true;
                    }
                    else
                    {
                        divSetorQuadraLote.Visible = false;
                    }
                    break;
            }
            ScriptManager.RegisterStartupScript(this, GetType(), "esconderLoading", "esconderLoading();", true);
        }
        private void CarregarGrid()
        {
            DataTable dt = new MetadadoDAL().ListaMetadadoPublicadoEsse(ddlTema.SelectedItem.Value, ddlCamada.SelectedItem.Value
                , (ddlResponsavel.SelectedItem.Text == "Selecione" ? "" : ddlResponsavel.SelectedItem.Text), "");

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
        private void CarregarCampos()
        {
            MetadadoInfo info = new MetadadoDAL().SelecionaMetadadoCompleto(txtID.Text);

            #region campos
            lblTema.Text = info.NomTema;
            lblCamada.Text = info.NomCamada;
            lblCitacaoTitulo.Text = info.CitTitulo;
            lblCitacaoData.Text = info.CitData;
            lblCitacaoTipoData.Text = info.CitDscTpoData;
            lblCitacaoResumo.Text = info.CitResumo;
            lblRespNome.Text = info.RespNome;
            lblCitacaoStatus.Text = info.CidDsStatus;
            lblPalavraChaveTipo.Text = info.PalDscTpo;
            lblPalavraChaveDesc.Text = info.PalPalChave;
            lblCDGTipoRepresEspacial.Text = info.CdgDscRepEspacial;
            lblCDGEscala.Text = info.CdgEscalaEquiv;
            lblCDGIdioma.Text = info.CdgDscIdioma;
            lblCDGNormaCodifCaract.Text = info.CdgDscCodif;
            lblCDGCategTematica.Text = info.CdgDscCatTema;
            lblExtLatLimNorte.Text = info.ExLatNorte;
            lblExtLatLimSul.Text = info.ExLatSul;
            lblExtLongLimLeste.Text = info.ExLonLeste;
            lblExtLongLimOeste.Text = info.ExLonOeste;
            lblQualidadeDeclaracao.Text = info.QualDeclar;
            lblManutFrequencia.Text = info.DscManutFreq;
            lblDistribNomeFormato.Text = info.DisNomFormato;
            lblDistribVersaoFormato.Text = info.DisVerFormato;
            lblDistribUrl.Text = info.DisUrl;
            lblSistCoordProjecao.Text = info.SisRefProj;
            lblSistCoordElipsoide.Text = info.SisRefElip;
            lblSistCoordDatum.Text = info.SisRefDatum;
            lblSistCoordCodIdent.Text = info.SisRefIdent;
            lblMetametaDesigNorma.Text = info.MMetaNormaPerfil;
            lblMetametaVersaoNorma.Text = info.MMetaVersaoNorma;
            lblMetametaData.Text = info.MMetaDataMeta;
            lblMetametaIdentificador.Text = info.MMetaIdentificador;
            txtNomView.Text = info.MetaView;
            #endregion

            if (info.DispDownload == "S")
            {
                if (lblDistribNomeFormato.Text == "Imagem (GeoTIFF, TIFF)")
                {
                    btnShapefile.Visible = false;
                    btnCsv.Visible = false;
                    btnKml.Visible = false;
                    btnGeoJson.Visible = false;
                    btnDXF.Visible = false;
                    btnTIFF.Visible = true;
                }
                else
                {
                    btnShapefile.Visible = true;
                    btnCsv.Visible = true;
                    btnKml.Visible = true;
                    btnGeoJson.Visible = true;
                    btnDXF.Visible = true;
                    btnTIFF.Visible = false;
                }
            }
            else
            {
                btnShapefile.Visible = false;
                btnCsv.Visible = false;
                btnKml.Visible = false;
                btnGeoJson.Visible = false;
                btnDXF.Visible = false;
                btnTIFF.Visible = false;
            }
        }
        private void CarregarCombos()
        {
            DataTable dt1 = new TemaDAL().ComboTemaAtivo();
            ddlTema.DataSource = dt1;
            ddlTema.DataBind();
            ddlTema.Items.Insert(0, new System.Web.UI.WebControls.ListItem("Selecione", "0"));

            DataTable dt2 = new CamadasDAL().ComboCamada();
            ddlCamada.DataSource = dt2;
            ddlCamada.DataBind();
            ddlCamada.Items.Insert(0, new System.Web.UI.WebControls.ListItem("Selecione", "0"));

            DataTable dt3 = new MetadadoDAL().ComboResponsavel();
            ddlResponsavel.DataSource = dt3;
            ddlResponsavel.DataBind();
            ddlResponsavel.Items.Insert(0, new System.Web.UI.WebControls.ListItem("Selecione", ""));
        }
        protected void Combos_TextChanged(object sender, EventArgs e)
        {
            CarregarGrid();
        }
        protected void btnGerarPDF_Click(object sender, ImageClickEventArgs e)
        {
            GerarPDF();
        }
        private void GerarPDF()
        {
            try
            {
                string strData = DateTime.Today.ToString("dd-MM-yyyy");
                lblDataGerado.Text = "(PDF gerado em " + strData + ")";
                lblDataGerado.Visible = true;
                trLogo.Visible = true;
                Response.ContentType = "application/pdf";
                Response.AddHeader("content-disposition", "attachment;filename=" + lblCamada.Text + ".pdf");
                Response.Cache.SetCacheability(HttpCacheability.NoCache);

                // Captura o HTML
                StringWriter stringWriter = new StringWriter();
                HtmlTextWriter htmlTextWriter = new HtmlTextWriter(stringWriter);
                trImprimir.RenderControl(htmlTextWriter);
                string htmlContent = stringWriter.ToString();

                // Gera o PDF
                Document Doc = new Document(PageSize.A4, 20f, 20f, 20f, 40f);
                PdfWriter writer = PdfWriter.GetInstance(Doc, Response.OutputStream);
                Doc.Open();

                // Usa o XMLWorkerHelper
                using (var stringReader = new StringReader(htmlContent))
                {
                    iTextSharp.tool.xml.XMLWorkerHelper.GetInstance().ParseXHtml(writer, Doc, stringReader);
                }

                Doc.Close();
                Response.End();
                lblDataGerado.Visible = false;
                trLogo.Visible = false;
                //trLogo.Visible = true;
                //Response.ContentType = "application/pdf";
                //Response.AddHeader("content-disposition", "attachment;filename=" + lblCamada.Text + "-" + strData + ".pdf");
                //Response.Cache.SetCacheability(HttpCacheability.NoCache);

                //StringWriter stringWriter = new StringWriter();
                //HtmlTextWriter htmlTextWriter = new HtmlTextWriter(stringWriter);
                //trImprimir.RenderControl(htmlTextWriter);

                //StringReader stringReader = new StringReader(stringWriter.ToString());
                //Document Doc = new Document(PageSize.A4, 20f, 20f, 20f, 20f);
                //HTMLWorker htmlparser = new HTMLWorker(Doc);
                //PdfWriter.GetInstance(Doc, Response.OutputStream);
                //Doc.Open();
                //htmlparser.Parse(stringReader);
                //Doc.Close();
                //Response.Write(Doc);
                //Response.End();
                //lblDataGerado.Visible = false;
                //trLogo.Visible = false;
            }
            catch (Exception ex)
            {
                string strErro = ex.ToString();
                ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                "swalPadrao('Erro!', 'Ocorreu um erro, tente novamente.', 'error')", true);
            }
        }
        protected void btnShapefile_Click(object sender, ImageClickEventArgs e)
        {
            try
            {
                if (txtNomView.Text == "SIGA_CAD_LOTE")
                {
                    divSeletores.Visible = true;
                    divSetor.Visible = true;
                    ddlSetor.Enabled = true;
                    ddlSetor.SelectedIndex = ddlSetor.Items.IndexOf(ddlSetor.Items.FindByValue(""));
                    lblTipoArq.Text = "SHP";
                    btnDownload.Text = "DOWNLOAD SHP";
                    ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                    "swalPadrao('Atenção!', 'Selecione o setor para fazer o download.', 'warning')", true);
                }
                else if (txtNomView.Text == "SIGA_DCI_OCORRENCIAS")
                {
                    divSeletores.Visible = true;
                    divOcorrencias.Visible = true;
                    ddlOcorrencias.Enabled = true;
                    ddlOcorrencias.SelectedIndex = ddlOcorrencias.Items.IndexOf(ddlOcorrencias.Items.FindByValue(""));
                    lblTipoArq.Text = "SHP";
                    btnDownload.Text = "DOWNLOAD SHP";
                    ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                    "swalPadrao('Atenção!', 'Selecione o ano para fazer o download.', 'warning')", true);
                }
                else if (txtNomView.Text == "SIGA_MUR_SINISTROS_TRANSITO")
                {
                    divSeletores.Visible = true;
                    divSinistros.Visible = true;
                    ddlSinistros.Enabled = true;
                    ddlSinistros.SelectedIndex = ddlSinistros.Items.IndexOf(ddlSinistros.Items.FindByValue(""));
                    lblTipoArq.Text = "SHP";
                    btnDownload.Text = "DOWNLOAD SHP";
                    ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                    "swalPadrao('Atenção!', 'Selecione o ano para fazer o download.', 'warning')", true);
                }
                else
                {
                    string pUrl = "https://sigamapa.santoandre.sp.gov.br/geoserver/siga/ows?service=WFS&version=1.0.0&request=GetFeature&typeName=siga%3A" + txtNomView.Text + "&outputFormat=SHAPE-ZIP";
                    Response.Redirect(pUrl);
                }
            }
            catch (Exception ex)
            {
                string strErro = ex.ToString();
                ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                "swalPadrao('Erro!', 'Ocorreu um erro, tente novamente.', 'error')", true);
            }
        }
        protected void btnCsv_Click(object sender, ImageClickEventArgs e)
        {
            try
            {
                if (txtNomView.Text == "SIGA_CAD_LOTE")
                {
                    divSetor.Visible = true;
                    ddlSetor.Enabled = true;
                    divSeletores.Visible = true;
                    ddlSetor.SelectedIndex = ddlSetor.Items.IndexOf(ddlSetor.Items.FindByValue(""));
                    lblTipoArq.Text = "CSV";
                    btnDownload.Text = "DOWNLOAD CSV";
                    ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                    "swalPadrao('Atenção!', 'Selecione o setor para fazer o download.', 'warning')", true);
                }
                else if (txtNomView.Text == "SIGA_DCI_OCORRENCIAS")
                {
                    divOcorrencias.Visible = true;
                    ddlOcorrencias.Enabled = true;
                    divSeletores.Visible = true;
                    ddlSetor.SelectedIndex = ddlSetor.Items.IndexOf(ddlSetor.Items.FindByValue(""));
                    lblTipoArq.Text = "CSV";
                    btnDownload.Text = "DOWNLOAD CSV";
                    ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                    "swalPadrao('Atenção!', 'Selecione o ano para fazer o download.', 'warning')", true);
                }
                else if (txtNomView.Text == "SIGA_MUR_SINISTROS_TRANSITO")
                {
                    divSeletores.Visible = true;
                    divSinistros.Visible = true;
                    ddlSinistros.Enabled = true;
                    ddlSinistros.SelectedIndex = ddlSinistros.Items.IndexOf(ddlSinistros.Items.FindByValue(""));
                    lblTipoArq.Text = "CSV";
                    btnDownload.Text = "DOWNLOAD CSV";
                    ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                    "swalPadrao('Atenção!', 'Selecione o ano para fazer o download.', 'warning')", true);
                }
                else
                {
                    string pUrl = "https://sigamapa.santoandre.sp.gov.br/geoserver/siga/ows?service=WFS&version=1.0.0&request=GetFeature&typeName=siga%3A" + txtNomView.Text + "&outputFormat=csv";
                    Response.Redirect(pUrl);
                }
            }
            catch (Exception ex)
            {
                string strErro = ex.ToString();
                ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                "swalPadrao('Erro!', 'Ocorreu um erro, tente novamente.', 'error')", true);
            }
        }
        protected void btnKml_Click(object sender, ImageClickEventArgs e)
        {
            try
            {
                if (txtNomView.Text == "SIGA_CAD_LOTE")
                {
                    divSetor.Visible = true;
                    ddlSetor.Enabled = true;
                    divSeletores.Visible = true;
                    ddlSetor.SelectedIndex = ddlSetor.Items.IndexOf(ddlSetor.Items.FindByValue(""));
                    lblTipoArq.Text = "KML";
                    btnDownload.Text = "DOWNLOAD KML";
                    ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                    "swalPadrao('Atenção!', 'Selecione o setor para fazer o download.', 'warning')", true);
                }
                else if (txtNomView.Text == "SIGA_DCI_OCORRENCIAS")
                {
                    divOcorrencias.Visible = true;
                    ddlOcorrencias.Enabled = true;
                    divSeletores.Visible = true;
                    ddlSetor.SelectedIndex = ddlSetor.Items.IndexOf(ddlSetor.Items.FindByValue(""));
                    lblTipoArq.Text = "KML";
                    btnDownload.Text = "DOWNLOAD KML";
                    ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                    "swalPadrao('Atenção!', 'Selecione o ano para fazer o download.', 'warning')", true);
                }
                else if (txtNomView.Text == "SIGA_MUR_SINISTROS_TRANSITO")
                {
                    divSeletores.Visible = true;
                    divSinistros.Visible = true;
                    ddlSinistros.Enabled = true;
                    ddlSinistros.SelectedIndex = ddlSinistros.Items.IndexOf(ddlSinistros.Items.FindByValue(""));
                    lblTipoArq.Text = "KML";
                    btnDownload.Text = "DOWNLOAD KML";
                    ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                    "swalPadrao('Atenção!', 'Selecione o ano para fazer o download.', 'warning')", true);
                }
                else
                {
                    string pUrl = "https://sigamapa.santoandre.sp.gov.br/geoserver/siga/ows?service=WFS&version=1.0.0&request=GetFeature&typeName=siga%3A" + txtNomView.Text + "&outputFormat=KML";
                    Response.Redirect(pUrl);
                }
            }
            catch (Exception ex)
            {
                string strErro = ex.ToString();
                ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                "swalPadrao('Erro!', 'Ocorreu um erro, tente novamente.', 'error')", true);
            }
        }
        protected void btnGeoJson_Click(object sender, ImageClickEventArgs e)
        {
            try
            {
                if (txtNomView.Text == "SIGA_CAD_LOTE")
                {
                    divSetor.Visible = true;
                    ddlSetor.Enabled = true;
                    divSeletores.Visible = true;
                    ddlSetor.SelectedIndex = ddlSetor.Items.IndexOf(ddlSetor.Items.FindByValue(""));
                    lblTipoArq.Text = "JSON";
                    btnDownload.Text = "DOWNLOAD JSON";
                    ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                    "swalPadrao('Atenção!', 'Selecione o setor para fazer o download.', 'warning')", true);
                }
                else if (txtNomView.Text == "SIGA_DCI_OCORRENCIAS")
                {
                    divOcorrencias.Visible = true;
                    ddlOcorrencias.Enabled = true;
                    divSeletores.Visible = true;
                    ddlSetor.SelectedIndex = ddlSetor.Items.IndexOf(ddlSetor.Items.FindByValue(""));
                    lblTipoArq.Text = "JSON";
                    btnDownload.Text = "DOWNLOAD JSON";
                    ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                    "swalPadrao('Atenção!', 'Selecione o ano para fazer o download.', 'warning')", true);
                }
                else if (txtNomView.Text == "SIGA_MUR_SINISTROS_TRANSITO")
                {
                    divSeletores.Visible = true;
                    divSinistros.Visible = true;
                    ddlSinistros.Enabled = true;
                    ddlSinistros.SelectedIndex = ddlSinistros.Items.IndexOf(ddlSinistros.Items.FindByValue(""));
                    lblTipoArq.Text = "JSON";
                    btnDownload.Text = "DOWNLOAD JSON";
                    ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                    "swalPadrao('Atenção!', 'Selecione o ano para fazer o download.', 'warning')", true);
                }
                else
                {
                    string pUrl = "https://sigamapa.santoandre.sp.gov.br/geoserver/siga/ows?service=WFS&version=1.0.0&request=GetFeature&typeName=siga%3A" + txtNomView.Text + "&outputFormat=application%2Fjson";

                    using (WebClient wc = new WebClient())
                    {
                        var json = JsonConvert.SerializeObject(wc.DownloadString(pUrl));
                        File.WriteAllText(@"D:\Sites\PORTAL\DownloadTemp\" + txtNomView.Text + ".json", json);
                    }

                    Response.ContentType = "application/json";
                    Response.AppendHeader("Content-Disposition", "attachment;filename=" + txtNomView.Text + ".json");
                    string filePath = Server.MapPath(Path.Combine("~/DownloadTemp", txtNomView.Text + ".json"));
                    Response.TransmitFile(filePath);
                    Response.End();

                    File.Delete(@"D:\Sites\PORTAL\DownloadTemp\" + txtNomView.Text + ".json");
                }
            }
            catch (Exception ex)
            {
                string strErro = ex.ToString();
                ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                "swalPadrao('Erro!', 'Ocorreu um erro, tente novamente.', 'error')", true);
            }
        }
        protected void btnDXF_Click(object sender, ImageClickEventArgs e)
        {
            try
            {
                if (txtNomView.Text == "SIGA_CAD_LOTE")
                {
                    divSetor.Visible = true;
                    ddlSetor.Enabled = true;
                    divSeletores.Visible = true;
                    ddlSetor.SelectedIndex = ddlSetor.Items.IndexOf(ddlSetor.Items.FindByValue(""));
                    lblTipoArq.Text = "DXF";
                    btnDownload.Text = "DOWNLOAD DXF";
                    ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                    "swalPadrao('Atenção!', 'Selecione o setor para fazer o download.', 'warning')", true);
                }
                else if (txtNomView.Text == "SIGA_DCI_OCORRENCIAS")
                {
                    divOcorrencias.Visible = true;
                    ddlOcorrencias.Enabled = true;
                    divSeletores.Visible = true;
                    ddlSetor.SelectedIndex = ddlSetor.Items.IndexOf(ddlSetor.Items.FindByValue(""));
                    lblTipoArq.Text = "DXF";
                    btnDownload.Text = "DOWNLOAD DXF";
                    ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                    "swalPadrao('Atenção!', 'Selecione o ano para fazer o download.', 'warning')", true);
                }
                else if (txtNomView.Text == "SIGA_MUR_SINISTROS_TRANSITO")
                {
                    divSeletores.Visible = true;
                    divSinistros.Visible = true;
                    ddlSinistros.Enabled = true;
                    ddlSinistros.SelectedIndex = ddlSinistros.Items.IndexOf(ddlSinistros.Items.FindByValue(""));
                    lblTipoArq.Text = "DXF";
                    btnDownload.Text = "DOWNLOAD DXF";
                    ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                    "swalPadrao('Atenção!', 'Selecione o ano para fazer o download.', 'warning')", true);
                }
                else
                {
                    string pUrl = "https://sigamapa.santoandre.sp.gov.br/geoserver/siga/ows?service=WFS&version=1.0.0&request=GetFeature&typeName=siga%3A" + txtNomView.Text + "&outputFormat=DXF";
                    Response.Redirect(pUrl);
                }
            }
            catch (Exception ex)
            {
                string strErro = ex.ToString();
                ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                "swalPadrao('Erro!', 'Ocorreu um erro, tente novamente.', 'error')", true);
            }
        }
        protected void btnTIFF_Click(object sender, ImageClickEventArgs e)
        {
            try
            {
                string pUrl = string.Empty;

                switch (txtID.Text)
                {
                    //Geopixel
                    case "1671":
                        //string pUrl = "https://sigamapa.santoandre.sp.gov.br/geoserver/siga/wms?service=WMS&version=1.1.0&request=GetMap&layers=siga%3AORTOFOTO_GEOPIXEL_2024&bbox=340152.216034722%2C7365451.34635865%2C369724.902279944%2C7388571.9920574&width=4000&height=3000&srs=EPSG%3A31983&styles=&format=image/geotiff";
                        pUrl = "https://siga.santoandre.sp.gov.br/ORTOIMG/Ortofoto2024/Ortofoto2024.rar";
                        break;
                    //CGGESP (1906) - 1:100.000
                    case "1932":
                        pUrl = "https://siga.santoandre.sp.gov.br/GEOTIFF/DEFESA_CIVIL/1906_CGGESP.rar";
                        break;
                    //ESE (1954) - 1:2.000
                    case "1933":
                        pUrl = "https://siga.santoandre.sp.gov.br/GEOTIFF/DEFESA_CIVIL/1954_Cartas_ESE_1-2000.rar";
                        break;
                    //Planta Década de 1920
                    case "1951":
                        pUrl = "https://siga.santoandre.sp.gov.br/GEOTIFF/DEFESA_CIVIL/1920_Planta.rar";
                        break;
                    //Planta Década de 19300
                    case "1952":
                        pUrl = "https://siga.santoandre.sp.gov.br/GEOTIFF/DEFESA_CIVIL/1930_Planta.rar";
                        break;
                    //VASP (1968) - 1:1.0000
                    case "2091":
                        pUrl = "https://siga.santoandre.sp.gov.br/GEOTIFF/DEFESA_CIVIL/1930_Planta.rar";
                        break;
                }

                Response.Redirect(pUrl);
            }
            catch (Exception ex)
            {
                string strErro = ex.ToString();
                ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                "swalPadrao('Erro!', 'Ocorreu um erro, tente novamente.', 'error')", true);
            }
        }
        protected void btnDownload_Click(object sender, EventArgs e)
        {
            if (txtNomView.Text == "SIGA_CAD_LOTE")
            {
                string strView = txtNomView.Text + "_" + ddlSetor.SelectedItem.Value;
                divSetor.Visible = false;
                ddlSetor.Enabled = false;
                ddlSetor.SelectedIndex = ddlSetor.Items.IndexOf(ddlSetor.Items.FindByValue(""));
                DownloadArq(strView, "");
            }
            else if (txtNomView.Text == "SIGA_DCI_OCORRENCIAS")
            {
                divOcorrencias.Visible = false;
                ddlOcorrencias.Enabled = false;
                divSeletores.Visible = false;
                DownloadArq(txtNomView.Text, ddlOcorrencias.SelectedItem.Value);
            }
            else if (txtNomView.Text == "SIGA_MUR_SINISTROS_TRANSITO")
            {
                divSinistros.Visible = false;
                ddlSinistros.Enabled = false;
                divSeletores.Visible = false;
                DownloadArq(txtNomView.Text, ddlSinistros.SelectedItem.Value);
            }
        }
        private void DownloadArq(string strView, string cqlFilter)
        {
            if (txtNomView.Text == "SIGA_CAD_LOTE")
            {
                string pUrl = string.Empty;
                switch (lblTipoArq.Text)
                {
                    case "SHP":
                        pUrl = "https://sigamapa.santoandre.sp.gov.br/geoserver/siga/ows?service=WFS&version=1.0.0&request=GetFeature&typeName=siga%3A" + strView + "&outputFormat=SHAPE-ZIP";
                        Response.Redirect(pUrl);
                        break;
                    case "CSV":
                        pUrl = "https://sigamapa.santoandre.sp.gov.br/geoserver/siga/ows?service=WFS&version=1.0.0&request=GetFeature&typeName=siga%3A" + strView + "&outputFormat=csv";
                        Response.Redirect(pUrl);
                        break;
                    case "KML":
                        pUrl = "https://sigamapa.santoandre.sp.gov.br/geoserver/siga/ows?service=WFS&version=1.0.0&request=GetFeature&typeName=siga%3A" + strView + "&outputFormat=KML";
                        Response.Redirect(pUrl);
                        break;
                    case "JSON":
                        pUrl = "https://sigamapa.santoandre.sp.gov.br/geoserver/siga/ows?service=WFS&version=1.0.0&request=GetFeature&typeName=siga%3A" + strView + "&outputFormat=application%2Fjson";
                        using (WebClient wc = new WebClient())
                        {
                            var json = JsonConvert.SerializeObject(wc.DownloadString(pUrl));
                            File.WriteAllText(@"D:\Sites\PORTAL\DownloadTemp\" + strView + ".json", json);
                        }
                        Response.ContentType = "application/json";
                        Response.AppendHeader("Content-Disposition", "attachment;filename=" + strView + ".json");
                        string filePath = Server.MapPath(Path.Combine("~/DownloadTemp", strView + ".json"));
                        Response.TransmitFile(filePath);
                        Response.End();
                        File.Delete(@"D:\Sites\PORTAL\DownloadTemp\" + strView + ".json");
                        break;
                    case "DXF":
                        pUrl = "https://sigamapa.santoandre.sp.gov.br/geoserver/siga/ows?service=WFS&version=1.0.0&request=GetFeature&typeName=siga%3A" + strView + "&outputFormat=DXF";
                        Response.Redirect(pUrl);
                        break;
                }
            }
            else if (txtNomView.Text == "SIGA_DCI_OCORRENCIAS")
            {

                string baseUrl = "https://sigamapa.santoandre.sp.gov.br/geoserver/siga/ows?";
                string baseParams = $"service=WFS&version=1.0.0&request=GetFeature&CQL_FILTER=ANO_OCORRENCIA={cqlFilter}";
                string downloadsDir = Server.MapPath("~/Downloads/");
                string tempDir = @"D:\Sites\PORTAL\DownloadTemp\" + Guid.NewGuid().ToString("N");
                string[] layers = {
                    "SIGA_DCI_OCORRENCIAS_ARVORE", "SIGA_DCI_OCORRENCIAS_HUMAN",
                    "SIGA_DCI_OCORRENCIAS_DESLIZ", "SIGA_DCI_OCORRENCIAS_INCENDIO",
                    "SIGA_DCI_OCORRENCIAS_ELETRICA", "SIGA_DCI_OCORRENCIAS_INUND",
                    "SIGA_DCI_OCORRENCIAS_OBRA", "SIGA_DCI_OCORRENCIAS_PERIGOSO",
                    "SIGA_DCI_OCORRENCIAS_TRANSP", "SIGA_DCI_OCORRENCIAS_VIA"
                };

                switch (lblTipoArq.Text)
                {
                    case "SHP":

                        Directory.CreateDirectory(tempDir);

                        using (WebClient client = new WebClient())
                        {
                            foreach (string layer in layers)
                            {
                                string zurl = $"{baseUrl}{baseParams}&typeName=siga:{layer}&outputFormat=SHAPE-ZIP";
                                string zipPath = Path.Combine(tempDir, $"{layer}.zip");

                                client.DownloadFile(zurl, zipPath);

                                string extractDir = Path.Combine(tempDir, layer);
                                Directory.CreateDirectory(extractDir);

                                using (ZipFile zip = ZipFile.Read(zipPath))
                                    zip.ExtractAll(extractDir, ExtractExistingFileAction.OverwriteSilently);

                                File.Delete(zipPath);
                            }
                        }

                        Directory.CreateDirectory(downloadsDir);
                        string finalZipPath = Path.Combine(downloadsDir, $"ocorrencias_{cqlFilter}.zip");
                        if (File.Exists(finalZipPath)) File.Delete(finalZipPath);

                        using (ZipFile finalZip = new ZipFile())
                        {
                            foreach (string dir in Directory.GetDirectories(tempDir))
                                finalZip.AddDirectory(dir, "ocorrencias/" + Path.GetFileName(dir));

                            finalZip.Save(finalZipPath);
                        }

                        Directory.Delete(tempDir, true);

                        Response.ContentType = "application/zip";
                        Response.AppendHeader("Content-Disposition", $"attachment; filename=ocorrencias_{cqlFilter}.zip");
                        Response.TransmitFile(finalZipPath);
                        Response.End();
                        break;

                    case "CSV":
                    case "KML":
                        string outputFormat = lblTipoArq.Text;
                        string url = $"{baseUrl}{baseParams}&typeName=siga:{strView}&outputFormat={outputFormat}";
                        Response.Redirect(url);
                        break;

                    case "JSON":
                        string jsonUrl = $"{baseUrl}{baseParams}&typeName=siga:{strView}&outputFormat=application/json";
                        string jsonPath = Server.MapPath($"~/DownloadTemp/{strView}.json");

                        using (WebClient wc = new WebClient())
                        {
                            var json = wc.DownloadString(jsonUrl);
                            File.WriteAllText(jsonPath, json);
                        }

                        Response.ContentType = "application/json";
                        Response.AppendHeader("Content-Disposition", $"attachment;filename={strView}.json");
                        Response.TransmitFile(jsonPath);
                        Response.End();

                        File.Delete(jsonPath);
                        break;

                    case "DXF":

                        Directory.CreateDirectory(tempDir);

                        using (WebClient client = new WebClient())
                        {
                            foreach (string layer in layers)
                            {
                                string dxfUrl = $"{baseUrl}{baseParams}&typeName=siga:{layer}&outputFormat=DXF";
                                string dxfPath = Path.Combine(tempDir, $"{layer}.dxf");

                                client.DownloadFile(dxfUrl, dxfPath);
                            }
                        }

                        Directory.CreateDirectory(downloadsDir);
                        string finalDxfZipPath = Path.Combine(downloadsDir, $"ocorrencias_{cqlFilter}.zip");
                        if (File.Exists(finalDxfZipPath)) File.Delete(finalDxfZipPath);

                        using (ZipFile finalZip = new ZipFile())
                        {
                            foreach (string file in Directory.GetFiles(tempDir, "*.dxf"))
                                finalZip.AddFile(file, "ocorrencias");

                            finalZip.Save(finalDxfZipPath);
                        }

                        Directory.Delete(tempDir, true);

                        Response.ContentType = "application/zip";
                        Response.AppendHeader("Content-Disposition", $"attachment; filename=ocorrencias_{cqlFilter}.zip");
                        Response.TransmitFile(finalDxfZipPath);
                        Response.End();
                        break;

                }

            }
            else if (txtNomView.Text == "SIGA_MUR_SINISTROS_TRANSITO")
            {
                string pUrl = string.Empty;
                string baseUrl = "https://sigamapa.santoandre.sp.gov.br/geoserver/siga/ows?";
                string[] layers = new[]
                {
                    $"SIGA_MUR_SINISTROS_TRANSITO_{cqlFilter}_SV",
                    $"SIGA_MUR_SINISTROS_TRANSITO_{cqlFilter}_CV",
                    $"SIGA_MUR_SINISTROS_TRANSITO_{cqlFilter}_AT",
                    $"SIGA_MUR_SINISTROS_TRANSITO_{cqlFilter}_AT_AN"
                };

                switch (lblTipoArq.Text)
                {
                    case "SHP":
                        // Usa a função que já baixa tudo e junta em 1 arquivo só
                        GerarZipComDownloadDeCamadas("SHAPE-ZIP", "zip");
                        break;
                    case "CSV":
                        // Usa a função que já baixa tudo e junta em 1 arquivo só
                        GerarZipComDownloadDeCamadas("CSV", "csv");
                        break;
                    case "KML":
                        // Usa a função que já baixa tudo e junta em 1 arquivo só
                        GerarZipComDownloadDeCamadas("KML", "kml");
                        break;
                    case "JSON":
                        pUrl = $"{baseUrl}service=WFS&version=1.0.0&request=GetFeature&typeName=siga%3A{strView}&outputFormat=application%2Fjson";
                        string jsonPath = $@"D:\Sites\PORTAL\DownloadTemp\{strView}.json";
                        using (WebClient wc = new WebClient())
                        {
                            string json = wc.DownloadString(pUrl);
                            File.WriteAllText(jsonPath, json);
                        }
                        Response.ContentType = "application/json";
                        Response.AppendHeader("Content-Disposition", $"attachment;filename={strView}.json");
                        Response.TransmitFile(Server.MapPath($"~/DownloadTemp/{strView}.json"));
                        Response.End();
                        File.Delete(jsonPath);
                        break;

                    case "DXF":
                        // Usa a função que já baixa tudo e junta em 1 arquivo só
                        GerarZipComDownloadDeCamadas("DXF", "dxf");
                        break;
                }


                // Essa função recebe o formato e a extensão do arquivo e baixa o zip final
                void GerarZipComDownloadDeCamadas(string outputFormat, string ext)
                {
                    string tempDir = Path.Combine(@"D:\Sites\PORTAL\DownloadTemp", Guid.NewGuid().ToString("N"));
                    Directory.CreateDirectory(tempDir);

                    using (WebClient client = new WebClient())
                    {
                        foreach (string layer in layers)
                        {
                            string url = $"{baseUrl}service=WFS&version=1.0.0&request=GetFeature&typeName=siga:{layer}&outputFormat={outputFormat}";
                            string outFile = Path.Combine(tempDir, layer + $".{ext}");
                            client.DownloadFile(url, outFile);

                            if (outputFormat == "SHAPE-ZIP")
                            {
                                string extractFolder = Path.Combine(tempDir, layer);
                                Directory.CreateDirectory(extractFolder);
                                using (ZipFile zip = ZipFile.Read(outFile))
                                {
                                    zip.ExtractAll(extractFolder, ExtractExistingFileAction.OverwriteSilently);
                                }
                                File.Delete(outFile);
                            }
                        }
                    }

                    string finalZipPath = Path.Combine(Server.MapPath("~/Downloads/"), $"Sinistros_Transito_{cqlFilter}.zip");
                    if (!Directory.Exists(Path.GetDirectoryName(finalZipPath)))
                        Directory.CreateDirectory(Path.GetDirectoryName(finalZipPath));

                    if (File.Exists(finalZipPath)) File.Delete(finalZipPath);

                    using (ZipFile finalZip = new ZipFile())
                    {
                        if (outputFormat == "SHAPE-ZIP")
                        {
                            foreach (string dir in Directory.GetDirectories(tempDir))
                                finalZip.AddDirectory(dir, $"Sinistros_Transito/{Path.GetFileName(dir)}");
                        }
                        else
                        {
                            foreach (string file in Directory.GetFiles(tempDir, $"*.{ext}"))
                                finalZip.AddFile(file, "Sinistros_Transito" + "/");
                        }

                        finalZip.Save(finalZipPath);
                    }

                    Response.ContentType = "application/zip";
                    Response.AppendHeader("Content-Disposition", $"attachment; filename=Sinistros_Transito_{cqlFilter}.zip");
                    Response.TransmitFile(finalZipPath);
                    Response.End();

                    Directory.Delete(tempDir, true);
                }

            }

        }
        
    }
}