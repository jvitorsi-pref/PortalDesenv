using System;
using System.Drawing;
using System.IO;
using System.Web.UI;
using PortalSiga.OracleDAL.AreaRestrita.Funcionalidades;
using PortalSiga.WebControls;
using QRCoder;

namespace WebInterface.AreaRestrita.AdmSiga.Funcionalidades
{
    public partial class GerarQrCode : PageBase
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            // Define qual permissão é necessária para acessar essa página
            PermissaoNecessaria = "AdminSiga";

            if (!IsPostBack)
            {
                btnGerar.Enabled = true;
                btnGerar.Style.Add("opacity", "1");
                txtUrl.Text = string.Empty;
                txtUrl.Enabled = true;
                txtNomeArquivo.Text = string.Empty;
                txtNomeArquivo.Enabled = true;
                imgQrCode.Visible = false;
            }
        }
        protected void btnLimpar_Click(object sender, EventArgs e)
        {
            btnGerar.Enabled = true;
            btnGerar.Style.Add("opacity", "1");
            txtUrl.Text = string.Empty;
            txtUrl.Enabled = true;
            txtNomeArquivo.Text = string.Empty;
            txtNomeArquivo.Enabled = true;
            imgQrCode.Visible = false;
        }
        protected void btnGerar_Click(object sender, EventArgs e)
        {
            string caminho = "D://Sites//PORTAL//QRCODE//" + new FuncoesGenericas().RemoveAcentuacao(txtNomeArquivo.Text) + ".png";
            txtCaminho.Text = "https://siga.santoandre.sp.gov.br/QRCODE/" + new FuncoesGenericas().RemoveAcentuacao(txtNomeArquivo.Text) + ".png";

            if (File.Exists(caminho))
            {
                ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                "swalPadrao('Atenção!', 'Já existe um QrCode com este nome.<br />Coloque outro nome antes de prosseguir.', 'warning')", true);
                return;
            }
            else
            {
                // Gerar QRCode
                string sArquivoQRCode = caminho;// Server.MapPath(@"~\temp\NomeDoArquivo.png");
                QRCodeGenerator qrGenerator = new QRCodeGenerator();
                QRCodeData qrCodeData = qrGenerator.CreateQrCode(txtUrl.Text, QRCodeGenerator.ECCLevel.Q);
                QRCode qrCode = new QRCode(qrCodeData);
                Bitmap qrCodeImage = qrCode.GetGraphic(20);
                qrCodeImage.Save(sArquivoQRCode);
                
                //Salvar no banco
                new FunQRCode().Incluir(txtNomeArquivo.Text, txtCaminho.Text);

                ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                    "swalPadrao('Sucesso!', 'QrCode gerado com sucesso', 'success')", true);

                btnGerar.Enabled = false;
                btnGerar.Style.Add("opacity", "0.5");
                txtUrl.Enabled = false;
                txtNomeArquivo.Enabled = false;
                imgQrCode.Visible = true;
            }
        }
        protected void btnDownload_Click(object sender, System.Web.UI.ImageClickEventArgs e)
        {
            string savePath = "https://siga.santoandre.sp.gov.br/QRCODE/" + new FuncoesGenericas().RemoveAcentuacao(txtNomeArquivo.Text) + ".png";
            string _open = "window.open('" + savePath + "');";
            ScriptManager.RegisterStartupScript(this, GetType(), Guid.NewGuid().ToString(), _open, true);
        }
    }
}