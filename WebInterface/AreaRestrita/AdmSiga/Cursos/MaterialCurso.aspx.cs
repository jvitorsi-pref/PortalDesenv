using PortalSiga.WebControls;
using PortalSiga.OracleDAL.AreaRestrita.Cursos;
using System;
using System.Data;
using System.IO;
using PortalSiga.Model.AreaRestrita.Cursos;

namespace WebInterface.AreaRestrita.AdmSiga.Cursos
{
    public partial class MaterialCurso : PageBase
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                lblTitulo.Text = "Material de Curso";
                divListar.Visible = true;
                Pesquisar();
            }
        }
        protected void btnTabelaDados1_Click(object sender, EventArgs e)
        {
            string acao = hfAcao1.Value;
            txtTipo.Text = (acao == "") ? txtTipo.Text : acao;
            string id = hfIdRegistro1.Value;
            txtID.Text = id;
            string caminho = string.Empty;


            switch (txtTipo.Text)
            {
                case "download":
                    MaterialCursoInfo info = new MaterialCursoDAL().Selecionar(txtID.Text);
                    string nomeArquivo = info.LinkMaterial;
                    caminho = @"D://Sites/PORTAL/ARQUIVOS/CURSOS/" + nomeArquivo; // esse caminho precisa ser o caminho físico do servidor 
                    if (File.Exists(caminho))
                    {
                        byte[] fileData = File.ReadAllBytes(caminho);

                        Response.Clear();
                        Response.ContentType = "application/octet-stream";
                        Response.AddHeader("Content-Disposition", "attachment; filename=" + nomeArquivo);
                        Response.BinaryWrite(fileData);
                        Response.End();
                        // Força o download do arquivo para o navegador do usuário.
                    }
                    else
                    {
                        ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                            "swalPadrao('Erro!', 'Arquivo não encontrado.', 'error')", true);
                    }
                    break;
            }
        }
        private void Pesquisar()
        {
            DataTable dt = new MaterialCursoDAL().Listar();

            if (dt.Rows.Count > 0)
            {
                rptTabelaDados1.DataSource = dt;
                rptTabelaDados1.DataBind();
            }
            else
            {
                rptTabelaDados1.DataSource = null;
                rptTabelaDados1.DataBind();

                ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                    "swalPadrao('Atenção!', 'Nenhum material encontrado.', 'warning')", true);
            }
        }
    }
}