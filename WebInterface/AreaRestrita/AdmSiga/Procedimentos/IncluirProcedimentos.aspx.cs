using PortalSiga.Model.AreaRestrita.Procedimentos;
using PortalSiga.OracleDAL.AreaRestrita.Procedimentos;
using PortalSiga.WebControls;
using System;
using System.Data;
using System.IO;
using System.Text;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace WebInterface.AreaRestrita.AdmSiga.Procedimentos
{
    public partial class IncluirProcedimentos : PageBase
    {
        override protected void OnInit(EventArgs e)
        {
            InitializeComponent();
            base.OnInit(e);
        }
        private void InitializeComponent()
        {
            gvdArquivos.ItemCommand += new System.Web.UI.WebControls.DataGridCommandEventHandler(gvdArquivos_ItemCommand);
        }
        protected void Page_Load(object sender, EventArgs e)
        {
            // Define qual permissão é necessária para acessar essa página
            PermissaoNecessaria = "AdminSiga";
            CKEditor1.BasePath = "/ckeditor/";
            CKEditor1.CustomConfig = ResolveUrl("~/ckeditor/config.js?v=1");

            if (!IsPostBack)
            {
                LimparCampos();
                if (gvdArquivos.DataSource == null)
                    gvdArquivos.Visible = false;
            }
        }
        protected void btnGravar_Click(object sender, EventArgs e)
        {
            if (ValidaCampos())
            {
                ProcedimentosInfo ProcInfo = new ProcedimentosInfo();
                ProcInfo.TpoProc = rbtTpoProc.SelectedValue;
                ProcInfo.NomTitulo = new FuncoesGenericas().RemoveAcentuacao(txtTitulo.Text.ToUpper());
                ProcInfo.NomArq = new FuncoesGenericas().RemoveAcentuacao(txtTitulo.Text.ToUpper().Replace(' ', '-').ToString() + ".html");
                ProcInfo.DscTermos = new FuncoesGenericas().RemoveAcentuacao(txtTermos.Text.ToUpper());
                ProcInfo.TpoEmail = (TpoEmail.Checked == true ? "S" : (TpoErro.Checked == true ? "E" : "N"));

                string strNomeArq = new FuncoesGenericas().RemoveAcentuacao(txtTitulo.Text.ToUpper().Replace(' ', '-').ToString() + ".html");
                string caminho = "D://Sites//PORTAL//ARQUIVOS//PROCEDIMENTOS//" + new FuncoesGenericas().RemoveAcentuacao(strNomeArq);

                string codProc = new ProcedimentosDAL().RetornaCodProc(strNomeArq);
                lblCodProc.Text = codProc;

                if (codProc != null)
                {
                    ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                    "swalPadrao('Atenção!', 'Já existe um procedimento com este nome.', 'warning')", true);
                    return;
                }
                else
                {
                    if (File.Exists(caminho))
                    {
                        if (codProc != null)
                        {
                            ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                            "swalPadrao('Atenção!', 'O arquivo já existe.<br />Renomeie o arquivo antes de prosseguir.', 'warning')", true);
                            return;
                        }
                        else
                        {
                            string pHTML = CKEditor1.Text.ToString();
                            pHTML = "<html><body>" + pHTML + "</body></html>";
                            using (FileStream fs = File.Create(caminho, (int)pHTML.Length))
                            {
                                Byte[] info = new UTF8Encoding(true).GetBytes(pHTML.ToString());
                                fs.Write(info, 0, info.Length);
                            }
                            LimparCampos();
                        }
                    }
                    else
                    {
                        string pHTML = CKEditor1.Text.ToString();
                        pHTML = "<html><body>" + pHTML + "</body></html>";
                        using (FileStream fs = File.Create(caminho, (int)pHTML.Length))
                        {
                            Byte[] info = new UTF8Encoding(true).GetBytes(pHTML.ToString());
                            fs.Write(info, 0, info.Length);
                        }
                        new ProcedimentosDAL().Incluir(ProcInfo);
                        codProc = new ProcedimentosDAL().RetornaCodProc(strNomeArq);
                        JuntarProcArq(codProc);
                        LimparCampos();
                        ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                        "swalPadrao('Sucesso!', 'Inclusão efetuada com sucesso', 'success')", true);
                    }
                }
            }
        }
        protected void btnLimpar_Click(object sender, EventArgs e)
        {
            LimparCampos();
        }
        protected void btnCarregar_Click(object sender, EventArgs e)
        {
            string strNomeArq = string.Empty;
            try
            {
                if (FileUpload.PostedFile != null)
                {
                    strNomeArq = FileUpload.FileName;

                    //Enviar Arquivo
                    string savePath = "D://Sites//PORTAL//ARQUIVOS//PROCEDIMENTOS//Arquivos//" + strNomeArq;

                    if (!File.Exists(savePath))
                    {
                        FileUpload.SaveAs(savePath);
                    }
                    else
                    {
                        ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                        "swalPadrao('Atenção!', 'Já existe um arquivo com este nome.<br />Renomeie na sua máquina antes de carregar novamente.', 'warning')", true);
                        return;
                    }
                    DataTable dt = new DataTable();
                    DataRow drRow;
                    dt.Columns.Add("NOME");
                    if (gvdArquivos.Items.Count > 0)
                    {
                        foreach (DataGridItem r in gvdArquivos.Items)
                        {
                            drRow = dt.NewRow();
                            drRow["NOME"] = new FuncoesGenericas().RemoveAcentuacao(r.Cells[2].Text);
                            dt.Rows.Add(drRow);
                        }
                    }
                    drRow = dt.NewRow();
                    drRow["NOME"] = new FuncoesGenericas().RemoveAcentuacao(strNomeArq);
                    dt.Rows.Add(drRow);
                    gvdArquivos.DataSource = dt;
                    gvdArquivos.DataBind();
                    gvdArquivos.Visible = true;
                }
            }
            catch (UnauthorizedAccessException ex)
            {
                WebUtil.Alert("Erro:" + ex.Message, Page);
            }
        }
        private void gvdArquivos_ItemCommand(object source, System.Web.UI.WebControls.DataGridCommandEventArgs e)
        {
            if (e.CommandName == "excluir")
            {
                try
                {
                    int intIndex = e.Item.ItemIndex;
                    int intArq = gvdArquivos.Items.Count;
                    string strNome = string.Empty;
                    DataTable dt = new DataTable();
                    DataRow drRow;
                    dt.Columns.Add("NOME");
                    foreach (DataGridItem r in gvdArquivos.Items)
                    {
                        if (r.ItemIndex != intIndex)
                        {
                            drRow = dt.NewRow();
                            drRow["NOME"] = r.Cells[1].Text;
                            dt.Rows.Add(drRow);
                        }
                        else
                        {
                            strNome = new FuncoesGenericas().RemoveAcentuacao(r.Cells[1].Text);
                            File.Delete("D://Sites//PORTAL//ARQUIVOS//PROCEDIMENTOS//Arquivos//" + strNome);
                            new ProcedimentosDAL().DeleteProcArq(lblCodProc.Text, strNome);
                        }
                    }
                    gvdArquivos.DataSource = dt;
                    gvdArquivos.DataBind();
                    gvdArquivos.Visible = (gvdArquivos.Items.Count > 0 ? true : false);
                }
                catch (UnauthorizedAccessException ex)
                {
                    WebUtil.Alert("Erro:" + ex.Message, Page);
                }
            }
                
        }

        private void LimparCampos()
        {
            rbtTpoProc.Enabled = true;
            txtTitulo.Enabled = true;
            txtTermos.Enabled = true;
            CKEditor1.Enabled = true;

            btnGravar.Enabled = true;
            btnLimpar.Enabled = true;

            txtCodigo.Text = string.Empty;
            txtTitulo.Text = string.Empty;
            txtTermos.Text = string.Empty;

            TpoEmail.Checked = false;
            TpoErro.Checked = false;

            gvdArquivos.DataSource = null;
            gvdArquivos.DataBind();
            gvdArquivos.Visible = false;

            string strData = string.Empty;
            strData = DateTime.Today.ToString("dd/MM/yyyy");

            CKEditor1.Text = "<table border='0' cellpadding='1' cellspacing='1'  style='background-color:'#f5f5f5;height:114px;'><tr><td style='width:300px'>";
            CKEditor1.Text += "<img src='..\\..\\includes\\Logo_Procedimento.png' /></td>";
            CKEditor1.Text += "<td style='width:500px'><span style='font-size:14px'><span style='font-family:Arial,Helvetica,sans-serif'><strong><span style='color:#333333'>PROCEDIMENTO:</span></strong><span style='color:#333333'> </span> <br />";
            CKEditor1.Text += "<strong><span style='color:#333333'>DATA DE CRIA&Ccedil;&Atilde;O:</span></strong><span style='color:#333333'> " + strData.ToString() + "</span></span></span></td>";
            CKEditor1.Text += "</tr></table><p style='margin-left:0cm; margin-right:0cm'>&nbsp;</p>";
        }
        private bool ValidaCampos()
        {
            if (txtTitulo.Text == "")
            {
                ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                "swalPadrao('Atenção!', 'Título é obrigatório.', 'warning')", true);
                return false;
            }

            if (txtTermos.Text == "")
            {
                ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                "swalPadrao('Atenção!', 'Termos são obrigatórios.', 'warning')", true);
                return false;
            }

            if (CKEditor1.Text == "")
            {
                ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                "swalPadrao('Atenção!', 'Não há procedimento descrito.', 'warning')", true);
                return false;
            }
            return true;
        }
        private void JuntarProcArq(string codProc)
        {
            if (gvdArquivos.Items.Count > 0)
            {
                foreach (DataGridItem r in gvdArquivos.Items)
                {
                    new ProcedimentosDAL().JuntarProcArq(lblCodProc.Text, r.Cells[2].Text);
                }
            }
        }
    }
}