using PortalSiga.Model.AreaRestrita.Cursos;
using PortalSiga.OracleDAL.AreaRestrita.Cursos;
using PortalSiga.WebControls;
using System;
using System.Data;
using System.IO;
using System.Text;
using System.Web;
using System.Web.UI;

namespace WebInterface.AreaRestrita.AdmSiga.Cursos
{
    public partial class ListarAvaliacoesCursos : PageBase
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            // Define qual permissão é necessária para acessar essa página
            PermissaoNecessaria = "AdminSiga";

            if (!IsPostBack)
            {
                rptTabelaDados1.Visible = false;
                DivLista.Visible = false;
                DivLimpar.Visible = false;
                ddlAno.Enabled = true;
                CarregaCombo();
            }
        }
        protected void ddlAno_SelectedIndexChanged(object sender, EventArgs e)
        {
            ddlAno.Enabled = false;
            DataTable dt = new CursoAvaliacaoDAL().ListaPorAno(ddlAno.SelectedItem.Value);
            if (dt.Rows.Count > 0)
            {
                rptTabelaDados1.DataSource = dt;
                rptTabelaDados1.DataBind();
                rptTabelaDados1.Visible = true;
                DivLista.Visible = true;
                DivLimpar.Visible = true;
            }
            else
            {
                rptTabelaDados1.DataSource = null;
                rptTabelaDados1.DataBind();
                rptTabelaDados1.Visible = false;
                DivLista.Visible = false;
                DivLimpar.Visible = false;
                ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                "swalPadrao('Atenção!', 'Não existem avaliações para este ano.', 'warning')", true);
            }
        }
        private void CarregaCombo()
        {
            DataTable dt = new CursoAvaliacaoDAL().ComboAno();
            ddlAno.DataSource = dt;
            ddlAno.DataBind();
            ddlAno.Items.Insert(0, new System.Web.UI.WebControls.ListItem("Selecione", ""));
        }
        protected void btnLimpar_Click(object sender, EventArgs e)
        {
            rptTabelaDados1.Visible = false;
            DivLista.Visible = false;
            DivLimpar.Visible = false;
            ddlAno.Enabled = true;
            CarregaCombo();
            ddlAno.SelectedItem.Value = "";
        }
        protected void btnTabelaDados1_Click(object sender, EventArgs e)
        {
            if (hfAcao1.Value == "ver")
            {
                CursoAvaliacaoInfo Info = new CursoAvaliacaoInfo();
                Info = new CursoAvaliacaoDAL().Selecionar(hfIdRegistro1.Value);
                if (Info != null)
                {
                    lblNome.Text = Info.Nome;
                    lblEmail.Text = Info.DscEmail;
                    lblHieraquia.Text = Info.DscHierarquia;
                    lblComentario.Text = Info.DscComenteResp;
                    lblAspectos.Text = Info.DscAspecVali;
                    lblMelhorar.Text = Info.DscMelhorar;
                    lblSugestao.Text = Info.DscSugestao;
                }
                ScriptManager.RegisterStartupScript(this, GetType(), "ShowPopup", "showPopup();", true);
            }
        }
        protected void btnDownload_Click(object sender, ImageClickEventArgs e)
        {
            string nomeArquivo = Server.MapPath(".") + "\\ListarAvaliacoesCursos.CSV";
            DataTable dt = new CursoAvaliacaoDAL().Relatorio(ddlAno.SelectedItem.Value);
            CarregarDados(dt, nomeArquivo);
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
        protected void CarregarDados(DataTable dtDados, string pNomeArq)
        {
            FuncoesGenericas gen = new FuncoesGenericas();
            FileStream fs = new FileStream(pNomeArq, FileMode.Create);
            StreamWriter sw = new StreamWriter(fs);
            StringBuilder titulo = new StringBuilder();

            titulo.Append("Listar Avaliacoes de Cursos;");
            sw.WriteLine(titulo.ToString());

            //Header
            StringBuilder header = new StringBuilder();
            header.Append("CURSO;");
            header.Append("NOME;");
            header.Append("EMAIL;");
            header.Append("HIERARQUIA;");
            header.Append("MES CURSO;");
            header.Append("ANO CURSO;");
            header.Append("INSTRUTOR;");
            header.Append("NIVEL CONHEC INICIAL;");
            header.Append("NIVEL CONHEC FINAL;");
            header.Append("OBJETIVOS CLAROS;");
            header.Append("CONTEUDO ORGANIZADO;");
            header.Append("CARGA APROPRIADA;");
            header.Append("EXPECTATIVA ATENDIDA;");
            header.Append("COMENTARIOS;");
            header.Append("ASPECTOS UTEIS;");
            header.Append("MELHORAR;");
            header.Append("SUGESTAO;");
            sw.WriteLine(header.ToString());

            // Body
            foreach (DataRow dr in dtDados.Rows)
            {
                StringBuilder body = new StringBuilder();
                body.Append(dr["NOM_CURSO"].ToString().Trim() + ";");
                body.Append(dr["NOM_NOME"].ToString().Trim() + ";");
                body.Append(dr["DSC_EMAIL"].ToString().Trim() + ";");
                body.Append(dr["DSC_HIERARQUIA"].ToString().Trim() + ";");
                body.Append(dr["NUM_MES"].ToString().Trim() + ";");
                body.Append(dr["NUM_ANO"].ToString().Trim() + ";");
                body.Append(dr["NOM_INSTRUTOR"].ToString().Trim() + ";");
                body.Append(dr["IND_CONHEC_INI"].ToString().Trim() + ";");
                body.Append(dr["IND_CONHEC_FIM"].ToString().Trim() + ";");
                body.Append(dr["IND_OBJ_CLAROS"].ToString().Trim() + ";");
                body.Append(dr["IND_CONTEUDO_ORG"].ToString().Trim() + ";");
                body.Append(dr["IND_CARGA_CURSO"].ToString().Trim() + ";");
                body.Append(dr["IND_EXPEC_ATEND"].ToString().Trim() + ";");
                body.Append(dr["DSC_COMENTE_RESP"].ToString().Trim() + ";");
                body.Append(dr["DSC_ASPEC_VALI"].ToString().Trim() + ";");
                body.Append(dr["DSC_MELHORAR"].ToString().Trim() + ";");
                body.Append(dr["DSC_SUGESTAO"].ToString().Trim() + ";");
                sw.WriteLine(body.ToString());
            }
            sw.Close();
        }
        
    }
}