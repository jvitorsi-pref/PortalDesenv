using PortalSiga.WebControls;
using PortalSiga.WebControls.Cursos;
using PortalSiga.OracleDAL.AreaRestrita.Cursos;
using PortalSiga.Model.AreaRestrita.Cursos;
using System;
using System.Data;
using System.IO;
using System.Web.UI.WebControls;
using System.Web.UI.HtmlControls;

namespace WebInterface.AreaRestrita.AdmSiga.Cursos
{
    public partial class GerenciarMaterialCurso : PageBase
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            // Define qual permissão é necessária para acessar essa página
            PermissaoNecessaria = "AdminSiga";
            //Botão Voltar
            BotaoVoltar.Click += BotaoVoltar_Click;
            btnTabelaDados1.Attributes["data-clientid"] = btnTabelaDados1.ClientID;

            if (!IsPostBack)
            {
                lblTitulo.Text = "Material de Curso";
                divListar.Visible = true;
                divEditar.Visible = false;
                Pesquisar();
            }
        }
        protected void BotaoVoltar_Click(object sender, EventArgs e)
        {
            if (divListar.Visible)
            {
                Response.Redirect("~/AreaRestrita/AdmSiga/MenuAdminInscricoes.aspx");
                return;
            }

            else if (divEditar.Visible)
            {
                lblTitulo.Text = "Material de Curso";
                divListar.Visible = true;
                divEditar.Visible = false;
            }
        }
        protected void btnTabelaDados1_Click(object sender, EventArgs e)
        {
            string acao = hfAcao1.Value;
            txtTipo.Text = (acao == "") ? txtTipo.Text : acao;
            string id = hfIdRegistro1.Value;
            txtID.Text = id;
            string caminho = string.Empty;

            MaterialCursoInfo info = new MaterialCursoDAL().Selecionar(txtID.Text);
            txtNomeCurso.Text = info.NomeCurso;
            txtTitulo.Text = info.Titulo;
            txtDescricao.Text = info.Descricao;
            hfArquivo.Value = info.LinkMaterial;

            switch (txtTipo.Text)
            {
                case "editar":
                    if (info != null)
                    {
                        lblTitulo.Text = "Editar Material";
                        divListar.Visible = false;
                        divEditar.Visible = true;
                        btnAdicionar.Visible = false;

                        lblNomeArquivo.Text = string.IsNullOrEmpty(info.LinkMaterial) ? "" : "Arquivo atual: " + info.LinkMaterial;
                        btnSalvar.Text = "Atualizar";
                    }
                    break;
                case "excluir":
                    if (info != null && !string.IsNullOrEmpty(info.LinkMaterial))
                    {
                        caminho = @"D://Sites/PORTAL/ARQUIVOS/CURSOS/" + info.LinkMaterial;
                        // hoje está apontando para uma pasta local da máquina de desenvolvimento.
                        // Em produção, isso precisa apontar para uma pasta do servidor.


                        if (File.Exists(caminho))
                        {
                            File.Delete(caminho);
                            // Exclui o arquivo físico do disco.
                        }
                    }
                    new MaterialCursoDAL().Excluir(id);

                    ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                         "swalPadrao('Sucesso!', 'Material excluído com sucesso.', 'success')", true);
                    Pesquisar();
                    break;
                case "download":
                    string nomeArquivo = hfArquivo.Value;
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
        protected void btnAdicionar_Click(object sender, EventArgs e)
        {
            LimparFormulario();

            lblTitulo.Text = "Cadastrar Material";
            divListar.Visible = false;
            divEditar.Visible = true;
            btnAdicionar.Visible = false;

            btnSalvar.Text = "Salvar";
        }
        protected void btnIncluirAnexo_Click(object sender, EventArgs e)
        {
            if (!fuMaterial.HasFile)
            {
                ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                    "swalPadrao('Atenção!', 'Selecione um arquivo.', 'warning')", true);
                return;
            }

            try
            {
                if (!string.IsNullOrEmpty(hfArquivo.Value))
                {
                    string caminhoAntigo = @"C://Sites/PORTAL/ARQUIVOS/CURSOS/" + hfArquivo.Value;
                    // Também precisa mudar para o caminho real do servidor.
                    if (File.Exists(caminhoAntigo))
                    {
                        File.Delete(caminhoAntigo);
                    }
                }

                string nomeArquivo = Path.GetFileName(fuMaterial.PostedFile.FileName);
                // Pega apenas o nome do arquivo, sem caminho do computador do usuário.

                string caminho = @"C://Sites/PORTAL/ARQUIVOS/CURSOS/" + nomeArquivo; //Trocar para o caminho do servidor

                fuMaterial.SaveAs(caminho);
                // Salva o arquivo físico no disco.

                hfArquivo.Value = nomeArquivo;
                lblNomeArquivo.Text = "Arquivo anexado: " + nomeArquivo;
                // Guarda o nome do arquivo para depois salvar no banco.


                ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                    "swalPadrao('Sucesso!', 'Arquivo anexado com sucesso.', 'success')", true);
            }
            catch (Exception)
            {
                ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                    "swalPadrao('Erro!', 'Erro ao salvar o arquivo.', 'error')", true);
            }
        }
        protected void btnSalvar_Click(object sender, EventArgs e)
        {
            if (!Validar())
                return;

            try
            {
                MaterialCursoInfo info = new MaterialCursoInfo();
                info.Id = txtID.Text;
                info.NomeCurso = txtNomeCurso.Text;
                info.Titulo = txtTitulo.Text.Trim();
                info.Descricao = txtDescricao.Text.Trim();
                info.LinkMaterial = hfArquivo.Value;
                info.Disponivel = "SIM";

                if (lblTitulo.Text == "Cadastrar Material")
                {
                    new MaterialCursoDAL().Incluir(info);

                    ClientScript.RegisterStartupScript(GetType(), "alert",
                        "swalPadrao('Sucesso!', 'Material cadastrado com sucesso.', 'success');", true);
                }
                else
                {
                    new MaterialCursoDAL().Alterar(info);

                    ClientScript.RegisterStartupScript(GetType(), "alert",
                        "swalPadrao('Sucesso!', 'Material atualizado com sucesso.', 'success');", true);
                }

                // ao invés de Redirect:
                Pesquisar();
                divListar.Visible = true;
                divEditar.Visible = false;
                btnAdicionar.Visible = SessaoUsuario.PermissoesTelas.Contains("AdminSiga");
            }
            catch (Exception ex)
            {
                System.Diagnostics.Trace.TraceError("Material curso: " + ex.GetType().FullName);
                AvisoCurso.Exibir(this, CursoAlunoDAL.MensagemErro(ex, "Não foi possível salvar o material."), true);
            }
        }
        private void LimparFormulario()
        {
            txtNomeCurso.Text = string.Empty;
            txtTitulo.Text = string.Empty;
            txtDescricao.Text = string.Empty;
            lblNomeArquivo.Text = string.Empty;
            hfArquivo.Value = string.Empty;
        }
        protected void btnLimpar_Click(object sender, EventArgs e)
        {
            LimparFormulario();
            ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                "swalPadrao('Sucesso!', 'Campos limpos com sucesso.', 'success')", true);
        }
        private bool Validar()
        {
            Validacao validador = new Validacao();
            if (!validador.ValidaTXT(this, txtNomeCurso, "O nome do curso deve ser informado.")) return false;
            if (!validador.ValidaTXT(this, txtTitulo, "O título deve ser informado.")) return false;

            if (string.IsNullOrWhiteSpace(hfArquivo.Value))
            {
                ClientScript.RegisterStartupScript(GetType(), "alert",
                    "swalPadrao('Atenção!', 'Inclua um arquivo antes de salvar.', 'warning');", true);
                return false;
            }
            return true;
        }

    }
}