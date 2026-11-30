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
    public partial class BoletinsNaoMapeados : PageBase
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            // Define qual permissão é necessária para acessar essa página
            PermissaoNecessaria = "TransitoAcidentes";

            if (!IsPostBack)
            {
                ScriptManager.RegisterStartupScript(this, GetType(), "mostrarLoading", "mostrarLoading();", true);
                PesquisarPos2010Via();
                PesquisarPos2010Cruza();
                PesquisarAte2009Via();
                PesquisarAte2009Cruza();
                ScriptManager.RegisterStartupScript(this, GetType(), "esconderLoading", "esconderLoading();", true);
            }
        }

        private void PesquisarPos2010Via()
        {
            DataTable dtNaoMapeadoVia = new AcidentesDAL().ListarNaoMapeadoPos2010Via();
            int intTotal = dtNaoMapeadoVia.Rows.Count;
            if (dtNaoMapeadoVia.Rows.Count > 0)
            {
                rptTabelaDados1.DataSource = dtNaoMapeadoVia;
                rptTabelaDados1.DataBind();
                btnDownload1.Visible = true;
            }
            else
            {
                btnDownload1.Visible = false;
            }
        }
        private void PesquisarPos2010Cruza()
        {
            DataTable dtNaoMapeadoCruza = new AcidentesDAL().ListarNaoMapeadoPos2010Cruza();
            int intTotal = dtNaoMapeadoCruza.Rows.Count;
            if (dtNaoMapeadoCruza.Rows.Count > 0)
            {
                rptTabelaDados2.DataSource = dtNaoMapeadoCruza;
                rptTabelaDados2.DataBind();
                btnDownload2.Visible = true;
            }
            else
            {
                btnDownload2.Visible = false;
            }
        }
        private void PesquisarAte2009Via()
        {
            DataTable dtNaoMapeadoViaFixa = new AcidentesDAL().ListarNaoMapeadoAte2009Via();
            int intTotal = dtNaoMapeadoViaFixa.Rows.Count;
            if (dtNaoMapeadoViaFixa.Rows.Count > 0)
            {
                rptTabelaDados3.DataSource = dtNaoMapeadoViaFixa;
                rptTabelaDados3.DataBind();
                btnDownload3.Visible = true;
            }
            else
            {
                btnDownload3.Visible = false;
            }
        }
        private void PesquisarAte2009Cruza()
        {
            DataTable dtNaoMapeadoCruzaFixa = new AcidentesDAL().ListarNaoMapeadoAte2009Cruza();
            int intTotal = dtNaoMapeadoCruzaFixa.Rows.Count;
            if (dtNaoMapeadoCruzaFixa.Rows.Count > 0)
            {
                rptTabelaDados4.DataSource = dtNaoMapeadoCruzaFixa;
                rptTabelaDados4.DataBind();
                btnDownload4.Visible = true;
            }
            else
            {
                btnDownload4.Visible = false;
            }
        }

        protected void btnDownload1_Click(object sender, ImageClickEventArgs e)
        {
            string nomeArquivo = Server.MapPath(".") + "\\Nao_mapeado_via_Pos_2010.CSV";
            DataTable dtNaoMapeadoVia = new AcidentesDAL().ListarNaoMapeadoPos2010Via();
            CarregarDados(dtNaoMapeadoVia, nomeArquivo, "1");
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
            string nomeArquivo = Server.MapPath(".") + "\\Nao_mapeado_cruza_Pos_2010.CSV";
            DataTable dtNaoMapeadoCruza = new AcidentesDAL().ListarNaoMapeadoPos2010Cruza();
            CarregarDados(dtNaoMapeadoCruza, nomeArquivo, "2");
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
        protected void btnDownload3_Click(object sender, ImageClickEventArgs e)
        {
            string nomeArquivo = Server.MapPath(".") + "\\Nao_mapeado_via_Ate_2009.CSV";
            DataTable dtNaoMapeadoViaFixa = new AcidentesDAL().ListarNaoMapeadoAte2009Via();
            CarregarDados(dtNaoMapeadoViaFixa, nomeArquivo, "3");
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
        protected void btnDownload4_Click(object sender, ImageClickEventArgs e)
        {
            string nomeArquivo = Server.MapPath(".") + "\\Nao_mapeado_cruza_Ate_2009.CSV";
            DataTable dtNaoMapeadoCruzaFixa = new AcidentesDAL().ListarNaoMapeadoAte2009Cruza();
            CarregarDados(dtNaoMapeadoCruzaFixa, nomeArquivo, "4");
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
                case "1": strTipo = "NAO MAPEADO NA VIA - A PARTIR DE JANEIRO/2010"; break;
                case "2": strTipo = "NAO MAPEADO NO CRUZAMENTO - A PARTIR DE JANEIRO/2010"; break;
                case "3": strTipo = "NAO MAPEADO NA VIA - ATE DEZEMBRO/2009"; break;
                case "4": strTipo = "NAO MAPEADO NO CRUZAMENTO - ATE DEZEMBRO/2009"; break;
            }
            titulo.Append(strTipo.ToString().Trim() + ";");
            sw.WriteLine(titulo.ToString());

            //Header
            StringBuilder header = new StringBuilder();
            header.Append("ID BOLETIM;");
            header.Append("COD LOGRADOURO1;");
            header.Append("NOME LOGRADOURO1;");
            header.Append("NRO1;");
            header.Append("COD LOGRADOURO2;");
            header.Append("NOME LOGRADOURO2;");
            header.Append("NRO2;");
            header.Append("DATA FATO;");
            header.Append("ANO;");
            sw.WriteLine(header.ToString());

            // Body
            foreach (DataRow dr in dtDados.Rows)
            {
                StringBuilder body = new StringBuilder();
                body.Append(dr["ID_BOLETIM"].ToString().Trim() + ";");
                body.Append(dr["COD_LOGRADOURO1"].ToString().Trim() + ";");
                body.Append(gen.RemoveAcentuacao(dr["NOME_LOGRADOURO1"].ToString().Trim()) + ";");
                body.Append(dr["NRO1"].ToString().Trim() + ";");
                body.Append(dr["COD_LOGRADOURO2"].ToString().Trim() + ";");
                body.Append(gen.RemoveAcentuacao(dr["NOME_LOGRADOURO2"].ToString().Trim()) + ";");
                body.Append(dr["NRO2"].ToString().Trim() + ";");
                body.Append(dr["DATA_FATO"].ToString().Trim() + ";");
                body.Append(dr["ANO"].ToString().Trim() + ";");
                sw.WriteLine(body.ToString());
            }
            sw.Close();
        }

        protected void btnTabelaDados1_Click(object sender, EventArgs e)
        {

        }
        protected void btnTabelaDados2_Click(object sender, EventArgs e)
        {

        }
        protected void btnTabelaDados3_Click(object sender, EventArgs e)
        {

        }
        protected void btnTabelaDados4_Click(object sender, EventArgs e)
        {

        }
    }
}