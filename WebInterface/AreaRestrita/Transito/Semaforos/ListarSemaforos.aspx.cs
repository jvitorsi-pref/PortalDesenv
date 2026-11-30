using PortalSiga.OracleDAL.AreaRestrita.Transito;
using PortalSiga.WebControls;
using System;
using System.Data;
using System.IO;
using System.Text;

namespace WebInterface.AreaRestrita.Transito.Semaforos
{
    public partial class ListarSemaforos : PageBase
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            // Define qual permissão é necessária para acessar essa página
            PermissaoNecessaria = "TransitoSemaforos;TransitoSemaforosOperacional";
            //Botão Voltar
            BotaoVoltar.Click += BotaoVoltar_Click;

            if (!IsPostBack)
            {
                divResultado.Visible = false;
            }
        }
        protected void BotaoVoltar_Click(object sender, EventArgs e)
        {
            Response.Redirect("~/AreaRestrita/Transito/MenuSemaforos.aspx");
        }
        private void CarregaGrids()
        {
            //rptTabelaDados1.DataSource = null;
            //rptTabelaDados1.DataBind();

            DataTable dtLista = new SemaforoDAL().ListagemTipo(ddlTipoSemaforo.SelectedItem.Value);
            if(dtLista.Rows.Count > 0)
            {
                lblTotal.Text = "Total de " + dtLista.Rows.Count.ToString() + " semafóros neste tipo.";
                rptTabelaDados1.DataSource = dtLista;
                rptTabelaDados1.DataBind();
                divResultado.Visible = true;
            }
            else
            {
                divResultado.Visible = false;
            }
        }
        protected void ddlTipoSemaforo_SelectedIndexChanged(object sender, EventArgs e)
        {
            if(ddlTipoSemaforo.SelectedItem.Value != "-1")
                CarregaGrids();
        }
        protected void btnDownload_Click(object sender, System.Web.UI.ImageClickEventArgs e)
        {
            string nomeArquivo = Server.MapPath(".") + "\\Semaforos.CSV";
            DataTable dtTabela = new SemaforoDAL().ListagemTipo(ddlTipoSemaforo.SelectedItem.Value);
            CarregarDados(dtTabela, nomeArquivo, ddlTipoSemaforo.SelectedItem.Value.ToString());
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
            FuncoesGenericas funGen = new FuncoesGenericas();
            FileStream fs = new FileStream(pNomeArq, FileMode.Create);
            StreamWriter sw = new StreamWriter(fs);
            StringBuilder titulo = new StringBuilder();
            switch (strTipo)
            {
                case "1": strTipo = "Semaforos Tipo 000-0"; break;
                case "2": strTipo = "Semaforos Tipo GW.000-0"; break;
                case "3": strTipo = "Semaforos Tipo GWS.000-0"; break;
                case "4": strTipo = "Semaforos Tipo IP.000-0"; break;
                case "5": strTipo = "Semaforos Tipo MBU.000"; break;
                case "6": strTipo = "Semaforos Tipo DIG"; break;
                case "7": strTipo = "Semaforos Tipo EMTU-00"; break;
            }
            titulo.Append(strTipo.ToString().Trim() + ";");
            sw.WriteLine(titulo.ToString());

            //Header
            StringBuilder header = new StringBuilder();
            header.Append("NUM_SEMAFORO;");
            header.Append("CONTROLADOR;");
            header.Append("PROGRAMACAO;");
            header.Append("TPO_CONTROLADOR;");
            header.Append("EMPRESA_RESP;");
            header.Append("NOMLOG1;");
            header.Append("NOMLOG2;");
            header.Append("TPO_LAMPADA;");
            header.Append("FOCO_VEICULAR;");
            header.Append("FOCO_PEDESTRE;");
            sw.WriteLine(header.ToString());

            // Body
            foreach (DataRow dr in dtDados.Rows)
            {
                StringBuilder body = new StringBuilder();
                body.Append(dr["NUM_SEMAFORO"].ToString().Trim() + ";");
                body.Append(dr["CONTROLADOR"].ToString().Trim() + ";");
                body.Append(funGen.RemoveAcentuacao(dr["PROGRAMACAO"].ToString().Trim()) + ";");
                body.Append(funGen.RemoveAcentuacao(dr["TPO_CONTROLADOR"].ToString().Trim()) + ";");
                body.Append(funGen.RemoveAcentuacao(dr["EMPRESA_RESP"].ToString().Trim()) + ";");
                body.Append(funGen.RemoveAcentuacao(dr["NOMLOG1"].ToString().Trim()) + ";");
                body.Append(funGen.RemoveAcentuacao(dr["NOMLOG2"].ToString().Trim()) + ";");
                body.Append(funGen.RemoveAcentuacao(dr["TPO_LAMPADA"].ToString().Trim()) + ";");
                body.Append(dr["FOCO_VEICULAR"].ToString().Trim() + ";");
                body.Append(dr["FOCO_PEDESTRE"].ToString().Trim() + ";");
                sw.WriteLine(body.ToString());
            }
            sw.Close();
        }
    }
}