using PortalSiga.OracleDAL.AreaRestrita.Transito;
using PortalSiga.WebControls;
using System;
using System.Data;
using System.IO;
using System.Text;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace WebInterface.AreaRestrita.Transito.Acidentes.Relatorios
{
    public partial class Infosiga : PageBase
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            // Define qual permissão é necessária para acessar essa página
            PermissaoNecessaria = "TransitoAcidentes";

            if (!IsPostBack)
            {
                ScriptManager.RegisterStartupScript(this, GetType(), "mostrarLoading", "mostrarLoading();", true);
                PesquisarMapeado();
                PesquisarNaoMapeado();
                ScriptManager.RegisterStartupScript(this, GetType(), "esconderLoading", "esconderLoading();", true);
            }
        }
        private void PesquisarMapeado()
        {
            DataTable dtMapeado = new InfoSigaDAL().ListaMapeado();
            int intTotal = dtMapeado.Rows.Count;
            if (dtMapeado.Rows.Count > 0)
            {
                gdvMapeado.DataSource = dtMapeado;
                gdvMapeado.DataBind();
                lblTotalMap.Text = intTotal + " registros: ";
                btnDownload1.Visible = true;
            }
            else
            {
                lblTotalMap.Text = "Nenhum registro encontrado";
                btnDownload1.Visible = false;
            }
        }
        private void PesquisarNaoMapeado()
        {
            DataTable dtNaoMapeado = new InfoSigaDAL().ListaNaoMapeado();
            int intTotal = dtNaoMapeado.Rows.Count;
            if (dtNaoMapeado.Rows.Count > 0)
            {
                gdvNaoMapeado.DataSource = dtNaoMapeado;
                gdvNaoMapeado.DataBind();
                lblTotalNaoMap.Text = intTotal + " registros: ";
                btnDownload1.Visible = true;
            }
            else
            {
                lblTotalNaoMap.Text = "Nenhum registro encontrado";
                btnDownload1.Visible = false;
            }
        }
        protected void gdvMapeado_PageIndexChanged(object source, DataGridPageChangedEventArgs e)
        {
            gdvMapeado.CurrentPageIndex = e.NewPageIndex;
            PesquisarMapeado();
        }
        protected void gdvNaoMapeado_PageIndexChanged(object source, DataGridPageChangedEventArgs e)
        {
            gdvNaoMapeado.CurrentPageIndex = e.NewPageIndex;
            PesquisarNaoMapeado();
        }
        protected void btnDownload1_Click(object sender, ImageClickEventArgs e)
        {
            string nomeArquivo = Server.MapPath(".") + "\\Mapeado.CSV";
            DataTable dtMapeado = new InfoSigaDAL().ListaMapeado();
            CarregarDados(dtMapeado, nomeArquivo, "1");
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
        protected void btnDownload2_Click(object sender, ImageClickEventArgs e)
        {
            string nomeArquivo = Server.MapPath(".") + "\\Mapeado.CSV";
            DataTable dtNaoMapeado = new InfoSigaDAL().ListaNaoMapeado();
            CarregarDados(dtNaoMapeado, nomeArquivo, "2");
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
        protected void CarregarDados(DataTable dtDados, string pNomeArq, string strTipo)
        {
            FuncoesGenericas gen = new FuncoesGenericas();
            FileStream fs = new FileStream(pNomeArq, FileMode.Create);
            StreamWriter sw = new StreamWriter(fs);
            StringBuilder titulo = new StringBuilder();
            switch (strTipo)
            {
                case "1": strTipo = "MAPEADO"; break;
                case "2": strTipo = "NAO MAPEADO"; break;
            }
            titulo.Append(strTipo.ToString().Trim() + ";");
            sw.WriteLine(titulo.ToString());

            //Header
            StringBuilder header = new StringBuilder();
            header.Append("NUM_DELEGACIA;");
            header.Append("NUM_BO_RDO;");
            header.Append("ANO_BO_RDO;");
            header.Append("DTA_OBITO;");
            header.Append("DSC_LOGRADOURO;");
            header.Append("TPO_VEICULO_VITIMA;");
            header.Append("TPO_VITIMA;");
            header.Append("TPO_ACIDENTE;");
            header.Append("DSC_SEXO;");
            header.Append("DSC_FAIXA_ETARIA;");
            sw.WriteLine(header.ToString());

            // Body
            foreach (DataRow dr in dtDados.Rows)
            {
                StringBuilder body = new StringBuilder();
                body.Append(dr["NUM_DELEGACIA"].ToString().Trim() + ";");
                body.Append(dr["NUM_BO_RDO"].ToString().Trim() + ";");
                body.Append(dr["ANO_BO_RDO"].ToString().Trim() + ";");
                body.Append(dr["DTA_OBITO"].ToString().Trim() + ";");
                body.Append(dr["DSC_LOGRADOURO"].ToString().Trim() + ";");
                body.Append(dr["TPO_VEICULO_VITIMA"].ToString().Trim() + ";");
                body.Append(dr["TPO_VITIMA"].ToString().Trim() + ";");
                body.Append(dr["TPO_ACIDENTE"].ToString().Trim() + ";");
                body.Append(dr["DSC_SEXO"].ToString().Trim() + ";");
                body.Append(dr["DSC_FAIXA_ETARIA"].ToString().Trim() + ";");
                sw.WriteLine(body.ToString());
            }
            sw.Close();
        }
    }
}