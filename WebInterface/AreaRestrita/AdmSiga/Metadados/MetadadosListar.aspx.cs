using Newtonsoft.Json;
using PortalSiga.Model.AreaRestrita.Metadados;
using PortalSiga.OracleDAL.AreaRestrita.Metadados;
using PortalSiga.WebControls;
using System;
using System.Data;
using System.IO;
using System.Net;
using System.Web.UI.WebControls;

namespace WebInterface.AreaRestrita.AdmSiga.Metadados
{
    public partial class MetadadosListar : PageBase
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            // Define qual permissão é necessária para acessar essa página
            PermissaoNecessaria = "AdminSiga";
            //Botão Voltar
            BotaoVoltar.Click += BotaoVoltar_Click;

            if (!IsPostBack)
            {
                CarregarCombos();
                if (Request.QueryString.Get("pPagTema") != "")
                    ddlTema.SelectedIndex = ddlTema.Items.IndexOf(ddlTema.Items.FindByValue(Request.QueryString.Get("pPagTema")));
                if (Request.QueryString.Get("pPagCamada") != "")
                    ddlCamada.SelectedIndex = ddlCamada.Items.IndexOf(ddlCamada.Items.FindByValue(Request.QueryString.Get("pPagCamada")));
                if (Request.QueryString.Get("pPagResponsavel") != "")
                    ddlResponsavel.SelectedIndex = ddlResponsavel.Items.IndexOf(ddlResponsavel.Items.FindByValue(Request.QueryString.Get("pPagResponsavel")));
                if (Request.QueryString.Get("pPagPalavraChave") != "")
                    txtPalavraChave.Text = Request.QueryString.Get("pPagPalavraChave");
                if (Request.QueryString.Get("pPagSituacao") != "")
                    ddlSituacao.SelectedIndex = ddlSituacao.Items.IndexOf(ddlSituacao.Items.FindByValue(Request.QueryString.Get("pPagSituacao")));
                if (Request.QueryString.Get("pPagInde") != "")
                    ddlInde.SelectedIndex = ddlInde.Items.IndexOf(ddlInde.Items.FindByValue(Request.QueryString.Get("pPagInde")));

                divListar.Visible = true;
                divMapa.Visible = false;

                Pesquisar();
            }
        }
        protected void BotaoVoltar_Click(object sender, EventArgs e)
        {
            if (divMapa.Visible)
            {
                divListar.Visible = true;
                divMapa.Visible = false;
            }
            else
            {
                Response.Redirect("~/AreaRestrita/AdmSiga/MenuAdminMetadados.aspx");
            }
        }
        protected void btnPesquisar_Click(object sender, EventArgs e)
        {
            Pesquisar();
        }
        protected void btnNovoMetadado_Click(object sender, EventArgs e)
        {
            Response.Redirect("MetadadosEditar.aspx?pTipo=Adicionar&pID=&pPagTema=" + ddlTema.SelectedItem.Value
                    + "&pPagCamada=" + ddlCamada.SelectedItem.Value
                    + "&pPagResponsavel=" + ddlResponsavel.SelectedItem.Value
                    + "&pPagPalavraChave=" + txtPalavraChave.Text
                    + "&pPagSituacao=" + ddlSituacao.SelectedItem.Value
                    + "&pPagInde=" + ddlInde.SelectedItem.Value);
        }
        private void CarregarCombos()
        {
            DataTable dt = new TemaDAL().ComboTema();
            ddlTema.DataSource = dt;
            ddlTema.DataBind();
            ddlTema.Items.Insert(0, new ListItem("Selecione", "-1"));

            dt = new CamadasDAL().ComboCamada();
            ddlCamada.DataSource = dt;
            ddlCamada.DataBind();
            ddlCamada.Items.Insert(0, new ListItem("Selecione", "-1"));

            dt = new MetadadoDAL().ComboResponsavel();
            ddlResponsavel.DataSource = dt;
            ddlResponsavel.DataBind();
            ddlResponsavel.Items.Insert(0, new ListItem("Selecione", "-1"));

            dt = new StatusVisualDAL().ComboStatusVisual();
            ddlSituacao.DataSource = dt;
            ddlSituacao.DataBind();
            ddlSituacao.Items.Insert(0, new ListItem("Selecione", "-1"));
        }
        private void Limpar()
        {
            ddlTema.SelectedIndex = ddlTema.Items.IndexOf(ddlTema.Items.FindByText("Selecione"));
            ddlCamada.SelectedIndex = ddlCamada.Items.IndexOf(ddlCamada.Items.FindByText("Selecione"));
            ddlResponsavel.SelectedIndex = ddlResponsavel.Items.IndexOf(ddlResponsavel.Items.FindByText("Selecione"));
            txtPalavraChave.Text = string.Empty;
            ddlSituacao.SelectedIndex = ddlSituacao.Items.IndexOf(ddlSituacao.Items.FindByText("Selecione"));
            ddlInde.SelectedIndex = ddlInde.Items.IndexOf(ddlInde.Items.FindByText("Selecione"));
            Pesquisar();
        }
        private void Pesquisar()
        {
            string pTema = (ddlTema.SelectedItem.Text == "Selecione" ? "" : ddlTema.SelectedItem.Value);
            string pCamada = (ddlCamada.SelectedItem.Text == "Selecione" ? "" : ddlCamada.SelectedItem.Value);
            string pResponsavel = (ddlResponsavel.SelectedItem.Text == "Selecione" ? "" : ddlResponsavel.SelectedItem.Text);
            string pSituacao = (ddlSituacao.SelectedItem.Text == "Selecione" ? "" : ddlSituacao.SelectedItem.Value);
            string pInde = (ddlInde.SelectedItem.Text == "Selecione" ? "" : ddlInde.SelectedItem.Value);

            DataTable dt1 = new MetadadoDAL().ListaMetadado(pTema, pCamada, pResponsavel, txtPalavraChave.Text, pSituacao, pInde);
            if (dt1.Rows.Count > 0)
            {
                rptTabelaDados1.DataSource = dt1;
                rptTabelaDados1.DataBind();
            }
            else
            {
                rptTabelaDados1.DataSource = null;
                rptTabelaDados1.DataBind();
                ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                "swalPadrao('Atenção!', 'Nenhum registro encontrado.', 'warning')", true);
            }
        }
        protected void btnTabelaDados1_Click(object sender, EventArgs e)
        {
            MetadadoInfo info = new MetadadoDAL().SelecionaMetadadoCompleto(hfIdRegistro1.Value);
            string pUrl = string.Empty;

            switch (hfAcao1.Value)
            {
                case "ver":
                    Response.Redirect("MetadadosEditar.aspx?pTipo=Ver&pID=" + hfIdRegistro1.Value
                         + "&pPagTema=" + ddlTema.SelectedItem.Value
                         + "&pPagCamada=" + ddlCamada.SelectedItem.Value
                         + "&pPagResponsavel=" + ddlResponsavel.SelectedItem.Value
                         + "&pPagPalavraChave=" + txtPalavraChave.Text
                         + "&pPagSituacao=" + ddlSituacao.SelectedItem.Value
                         + "&pPagInde=" + ddlInde.SelectedItem.Value);
                    break;
                case "editar":
                    Response.Redirect("MetadadosEditar.aspx?pTipo=Editar&pID=" + hfIdRegistro1.Value
                          + "&pPagTema=" + ddlTema.SelectedItem.Value
                          + "&pPagCamada=" + ddlCamada.SelectedItem.Value
                          + "&pPagResponsavel=" + ddlResponsavel.SelectedItem.Value
                          + "&pPagPalavraChave=" + txtPalavraChave.Text
                          + "&pPagSituacao=" + ddlSituacao.SelectedItem.Value
                          + "&pPagInde=" + ddlInde.SelectedItem.Value);
                    break;
                case "excluir":
                    Response.Redirect("MetadadosEditar.aspx?pTipo=Excluir&pID=" + hfIdRegistro1.Value
                         + "&pPagTema=" + ddlTema.SelectedItem.Value
                         + "&pPagCamada=" + ddlCamada.SelectedItem.Value
                         + "&pPagResponsavel=" + ddlResponsavel.SelectedItem.Value
                         + "&pPagPalavraChave=" + txtPalavraChave.Text
                         + "&pPagSituacao=" + ddlSituacao.SelectedItem.Value
                         + "&pPagInde=" + ddlInde.SelectedItem.Value);
                    break;
                case "pdf":
                    Response.Redirect("~/AreaRestrita/Metadados/MetadadosVer.aspx?pID=" + hfIdRegistro1.Value
                         + "&pPagina=Privado"
                         + "&pPagTema=" + ddlTema.SelectedItem.Value
                         + "&pPagCamada=" + ddlCamada.SelectedItem.Value
                         + "&pPagResponsavel=" + ddlResponsavel.SelectedItem.Value
                         + "&pPagPalavraChave=" + txtPalavraChave.Text
                         + "&pPagSituacao=" + ddlSituacao.SelectedItem.Value
                         + "&pPagInde=" + ddlInde.SelectedItem.Value);
                    break;
                case "pagvalida":
                    DataTable dt = new MetadadoPagValidaDAL().SelecionaNomePagina(hfIdRegistro1.Value);
                    if (dt.Rows.Count <= 0)
                    {
                        ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                        "swalPadrao('Atenção!', 'Não existe página de validação cadastrada.', 'warning')", true);
                    }
                    else
                    {
                        string pNomPagina = dt.Rows[0]["NOM_PAGINA_VALIDA"].ToString();
                        txtNomPagina.Text = pNomPagina;
                        divListar.Visible = false;
                        divMapa.Visible = true;
                    }
                    break;
                case "DownloadShp":
                    if (info.MetaView == "")
                    {
                        ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                            "swalPadrao('Atenção!', 'Não existe view vinculada.', 'warning')", true);
                    }
                    else
                    {
                        pUrl = "https://sigamapa.santoandre.sp.gov.br/geoserver/siga/ows?service=WFS&version=1.0.0&request=GetFeature&typeName=siga%3A" + info.MetaView + "&outputFormat=SHAPE-ZIP";
                        Response.Redirect(pUrl);
                    }
                    break;
                case "DownloadCsv":
                    if (info.MetaView == "")
                    {
                        ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                            "swalPadrao('Atenção!', 'Não existe view vinculada.', 'warning')", true);
                    }
                    else
                    {
                        pUrl = "https://sigamapa.santoandre.sp.gov.br/geoserver/siga/ows?service=WFS&version=1.0.0&request=GetFeature&typeName=siga%3A" + info.MetaView + "&outputFormat=csv";
                        Response.Redirect(pUrl);
                    }
                    break;
                case "DownloadKml":
                    if (info.MetaView == "")
                    {
                        ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                            "swalPadrao('Atenção!', 'Não existe view vinculada.', 'warning')", true);
                    }
                    else
                    {
                        pUrl = "https://sigamapa.santoandre.sp.gov.br/geoserver/siga/ows?service=WFS&version=1.0.0&request=GetFeature&typeName=siga%3A" + info.MetaView + "&outputFormat=KML";
                        Response.Redirect(pUrl);
                    }
                    break;
                case "DownloadJson":
                    if (info.MetaView == "")
                    {
                        ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                            "swalPadrao('Atenção!', 'Não existe view vinculada.', 'warning')", true);
                    }
                    else
                    {
                        pUrl = "https://sigamapa.santoandre.sp.gov.br/geoserver/siga/ows?service=WFS&version=1.0.0&request=GetFeature&typeName=siga%3A" + info.MetaView + "&outputFormat=application%2Fjson";
                        using (WebClient wc = new WebClient())
                        {
                            var json = JsonConvert.SerializeObject(wc.DownloadString(pUrl));
                            File.WriteAllText(@"D:\Sites\PORTAL\DownloadTemp\" + info.MetaView + ".json", json);
                        }
                        Response.ContentType = "application/json";
                        Response.AppendHeader("Content-Disposition", "attachment;filename=" + info.MetaView + ".json");
                        string filePath = Server.MapPath(Path.Combine("~/DownloadTemp", info.MetaView + ".json"));
                        Response.TransmitFile(filePath);
                        Response.End();
                        File.Delete(@"D:\Sites\PORTAL\DownloadTemp\" + info.MetaView + ".json");
                    }
                    break;
                case "DownloadTiff":
                    switch (hfIdRegistro1.Value)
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
                        // Caso não entre em nenhum dos IDs acima
                        default:
                            ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                            "swalPadrao('Atenção!', 'Tipo de download não permitido.', 'warning')", true);
                            return;
                    }
                    Response.Redirect(pUrl);
                    break;
            }
        }
        protected void Combos_TextChanged(object sender, EventArgs e)
        {
            Pesquisar();
        }
        protected void btnLimpar_Click(object sender, EventArgs e)
        {
            Limpar();
        }
        
    }
}