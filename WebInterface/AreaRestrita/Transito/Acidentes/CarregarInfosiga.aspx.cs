using GemBox.Spreadsheet;
using PortalSiga.Model.AreaRestrita.Transito;
using PortalSiga.OracleDAL.AreaRestrita.Transito;
using PortalSiga.WebControls;
using System;
using System.Data;
using System.IO;
using System.Linq;
using System.Text;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace WebInterface.AreaRestrita.Transito.Acidentes
{
    public partial class CarregarInfosiga : PageBase
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            // Define qual permissão é necessária para acessar essa página
            PermissaoNecessaria = "TransitoAcidentes";
            //Botão Voltar
            BotaoVoltar.Click += BotaoVoltar_Click;

            if (!IsPostBack)
            {
                CarregaInformacao();
            }
        }
        protected void BotaoVoltar_Click(object sender, EventArgs e)
        {
            Response.Redirect("~/AreaRestrita/Transito/MenuAcidentes.aspx");
        }
        protected void btnCarregar_Click(object sender, EventArgs e)
        {
            int TotalNaoMapeado = 0;

            if (FileUpload.PostedFile != null)
            {
                if (FileUpload.HasFile)
                {
                    FileInfo finfo = new FileInfo(FileUpload.FileName);
                    string fileExtension = finfo.Extension.ToLower();
                    if (fileExtension != ".xlsx")
                    {
                        ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                        "swalPadrao('Atenção!', 'Selecione um arquivo no formato .xlsx', 'warning')", true);
                        return;
                    }
                    Stream fileStream = FileUpload.FileContent;
                    var RetornoDados = ConverteExcelExcelFile(fileStream);
                    var Msg = new StringBuilder();
                    foreach (var sheet in RetornoDados.Worksheets)
                    {
                        foreach (var row in sheet.Rows.Where(R => R.Index > 0))
                        {
                            try
                            {
                                InfoSigaInfo info = new InfoSigaInfo();
                                info.NUM_DELEGACIA = (Convert.ToString(row.AllocatedCells[0].Value)).Trim();
                                info.NUM_BO_RDO = (Convert.ToString(row.AllocatedCells[1].Value)).Trim();
                                info.ANO_BO_RDO = (Convert.ToString(row.AllocatedCells[2].Value)).Trim();
                                info.DTA_OBITO = (Convert.ToString(row.AllocatedCells[3].Value)).Trim();
                                info.DTA_ACIDENTE = (Convert.ToString(row.AllocatedCells[4].Value)).Trim();
                                info.DIA_SEMANA = (Convert.ToString(row.AllocatedCells[5].Value)).Trim();
                                info.HORA_ACIDENTE = (Convert.ToString(row.AllocatedCells[6].Value)).Trim();
                                info.DSC_LOGRADOURO = (Convert.ToString(row.AllocatedCells[7].Value)).Trim();
                                info.NUM_KM = (Convert.ToString(row.AllocatedCells[8].Value)).Trim();
                                info.LATITUDE = (Convert.ToString(row.AllocatedCells[9].Value)).Trim();
                                info.LONGITUDE = (Convert.ToString(row.AllocatedCells[10].Value)).Trim();
                                info.TPO_VEICULO_VITIMA = (Convert.ToString(row.AllocatedCells[11].Value)).Trim();
                                info.TPO_VITIMA = (Convert.ToString(row.AllocatedCells[12].Value)).Trim();
                                info.DSC_LOCAL_OBITO = (Convert.ToString(row.AllocatedCells[13].Value)).Trim();
                                info.TPO_ACIDENTE = (Convert.ToString(row.AllocatedCells[14].Value)).Trim();
                                info.SUBTPO_ACIDENTE = (Convert.ToString(row.AllocatedCells[15].Value)).Trim();
                                info.DSC_SEXO = (Convert.ToString(row.AllocatedCells[16].Value)).Trim();
                                info.DSC_FAIXA_ETARIA = (Convert.ToString(row.AllocatedCells[17].Value)).Trim();
                                info.NUM_IDADE = (Convert.ToString(row.AllocatedCells[18].Value)).Trim();
                                info.OUTRO_VEICULO_ENVOLVIDO = (Convert.ToString(row.AllocatedCells[19].Value)).Trim();
                                info.TEMPO_ACIDENTE_OBITO = (Convert.ToString(row.AllocatedCells[20].Value)).Trim();

                                //if (info.NUM_DELEGACIA == "")
                                //{
                                //    TotalNaoMapeado = TotalNaoMapeado + 1;
                                //    break;
                                //}
                                //if (info.NUM_BO_RDO == "")
                                //{
                                //    TotalNaoMapeado = TotalNaoMapeado + 1;
                                //    break;
                                //}
                                //if (info.ANO_BO_RDO == "")
                                //{
                                //    TotalNaoMapeado = TotalNaoMapeado + 1;
                                //    break;
                                //}
                                //if (info.DTA_OBITO == "")
                                //{
                                //    TotalNaoMapeado = TotalNaoMapeado + 1;
                                //    break;
                                //}
                                //if (info.DTA_ACIDENTE == "")
                                //{
                                //    TotalNaoMapeado = TotalNaoMapeado + 1;
                                //    break;
                                //}

                                new InfoSigaDAL().Incluir(info);

                                CarregaInformacao();
                                // Ao final do processamento, registre um script para esconder o loading
                                ScriptManager.RegisterStartupScript(this, GetType(), "esconderLoading", "esconderLoading();", true);
                            }
                            catch (Exception ex)
                            {
                                throw new Exception("Erro ao inserir os dados. Error: " + ex);
                            }
                        }
                        break;     // Só o 1o sheet !
                    }
                    if(TotalNaoMapeado == 0)
                    {
                        ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                        "swalPadrao('Sucesso!', 'Dados inseridos com sucesso!', 'success')", true);
                    }
                    else
                    {
                        ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                        "swalPadrao('Sucesso!', 'Maioria dos dados inseridos com sucesso!', 'success')", true);
                    }
                    return;
                }
            }
        }
        public GemBox.Spreadsheet.ExcelFile ConverteExcelExcelFile(Stream fileStream)
        {
            SpreadsheetInfo.SetLicense("FREE-LIMITED-KEY");
            return GemBox.Spreadsheet.ExcelFile.Load(fileStream, LoadOptions.XlsxDefault);
        }
        public void CarregaInformacao()
        {
            DataTable dt = new InfoSigaDAL().Quantitativo();
            lblQtdGeoref.Text = dt.Rows[0]["QTD_GEOREF"].ToString();
            lblQtdNaoGeoref.Text = dt.Rows[0]["QTD_NAO_GEOREF"].ToString();
        }

    }
}