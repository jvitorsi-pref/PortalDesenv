using PortalSiga.OracleDAL.AreaRestrita.Procedimentos;
using PortalSiga.WebControls;
using System;
using System.Data;
using System.IO;
using System.Net;
using System.Text;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace WebInterface.AreaRestrita.AdmSiga.Procedimentos
{
    public partial class EditarProcedimentos : PageBase
    {
        public string sUrl = "";
        override protected void OnInit(EventArgs e)
        {
            InitializeComponent();
            base.OnInit(e);
        }
        private void InitializeComponent()
        {
            gdvListar.ItemCommand += new System.Web.UI.WebControls.DataGridCommandEventHandler(gdvListar_ItemCommand);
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
                lstTipo.SelectedItem.Value = "";
                lblTermo.Text = "";
                CarregarLista("");
                if (gvdArquivos.DataSource == null)
                    gvdArquivos.Visible = false;
            }
        }
        protected void btnCarregar_Click(object sender, EventArgs e)
        {
            string strNomeArq = string.Empty;
            try
            {
                if (FileUpload.PostedFile != null)
                {
                    strNomeArq = new FuncoesGenericas().RemoveAcentuacao(FileUpload.FileName);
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
                            drRow["NOME"] = r.Cells[2].Text;
                            dt.Rows.Add(drRow);
                        }
                    }
                    drRow = dt.NewRow();
                    drRow["NOME"] = strNomeArq;
                    dt.Rows.Add(drRow);
                    gvdArquivos.DataSource = dt;
                    gvdArquivos.DataBind();
                    gvdArquivos.Visible = true;
                }
            }
            catch (UnauthorizedAccessException ex)
            {
                new EnvioEmail().EnviarmailErro_ParaGeo(SessaoUsuario.LoginUsuario, SessaoUsuario.NomeUsuario
                   , "Página: WebInterface.AreaRestrita.AdmSiga.Procedimentos.EditarProcedimentos(btnCarregar_Click) - Erro: " + ex.Message);
                ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                "swalPadrao('Erro!', 'Erro:" + ex.Message + "', 'error')", true);
            }
        }
        protected void btnGravar_Click(object sender, EventArgs e)
        {
            string strNomeArq = lblNomArq.Text.Replace(".html", "");
            string caminho = "D://Sites//PORTAL//ARQUIVOS//PROCEDIMENTOS//" + lblNomArq.Text;
            string strCodProc = lblCodProc.Text;
            lblCodProc.Text = strCodProc;

            int intCount = new ProcedimentosDAL().ListarProcArq(strCodProc).Rows.Count;
            string strAnexo = (intCount > 0 ? "S" : "N");
            string strTpoEmail = (TpoEmail.Checked == true ? "S" : (TpoErro.Checked == true ? "E" : "N"));
            string strSalvou = string.Empty;

            if (File.Exists(caminho))
            {
                strSalvou =  Salvar(caminho, strNomeArq, strTpoEmail, strAnexo, strCodProc);
            }

            if(strSalvou == "S")
            {
                ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                "swalPadrao('Sucesso!', 'Alteração efetuada com sucesso', 'success')", true);
            }
            else
            {
                new EnvioEmail().EnviarmailErro_ParaGeo(SessaoUsuario.LoginUsuario, SessaoUsuario.NomeUsuario
                   , "Página: WebInterface.AreaRestrita.AdmSiga.Procedimentos.EditarProcedimentos(btnGravar_Click)");
                ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                "swalPadrao('Atenção!', 'Erro! Não ocorreu atualização.', 'warning')", true);
            }
        }
        private string Salvar(string caminho, string strNomeArq, string strTpoEmail, string strAnexo, string strCodProc)
        {
            try
            {
                string pHTML = CKEditor1.Text.ToString();

                using (FileStream fs = File.Create(caminho, (int)pHTML.Length))
                {
                    Byte[] info = new UTF8Encoding(true).GetBytes(pHTML.ToString());
                    fs.Write(info, 0, info.Length);
                }
                new ProcedimentosDAL().Alterar(new FuncoesGenericas().RemoveAcentuacao(txtTermosNovos.Text.ToUpper()), strTpoEmail, strAnexo, strCodProc);

                JuntarProcArq(strNomeArq);

                //txtTermo.Text = string.Empty;
                //txtTermosNovos.Text = string.Empty;
                //CKEditor1.Text = string.Empty;
                CarregarLista("");
                return "S";
            }
            catch(Exception ex)
            {
                new EnvioEmail().EnviarmailErro_ParaGeo(SessaoUsuario.LoginUsuario, SessaoUsuario.NomeUsuario
                   , "Página: WebInterface.AreaRestrita.AdmSiga.Procedimentos.EditarProcedimentos(Salvar) - Erro: " + ex.Message);
                return "N";
            }
        }
        protected void btnPesquisar_Click(object sender, EventArgs e)
        {
            FuncoesGenericas fg = new FuncoesGenericas();
            int intTam = txtTermo.Text.Length;
            if ((intTam > 0) && (intTam < 3))
            {
                ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                "swalPadrao('Atenção!', 'O termo, se inserido, deve ter no mínimo 3 letras!', 'warning')", true);
                return;
            }
            else
            {
                string strTermo = fg.RemoveAcentuacao(txtTermo.Text).ToUpper();

                if (strTermo.ToString() != "")
                {
                    int contagem = strTermo.Split(' ').Length;

                    if (contagem == 0)
                    {
                        strTermo = " UPPER(P.DSC_TERMO) LIKE '%" + strTermo;
                    }
                    else
                    {
                        strTermo = " UPPER(P.DSC_TERMO) LIKE '%" + strTermo.Replace(" ", "%' AND UPPER(P.DSC_TERMO) LIKE '%");
                    }
                    strTermo += "%'";
                }
                lblTermo.Text = strTermo;
                gdvListar.CurrentPageIndex = 0;
                CarregarLista(strTermo);
            }
        }
        protected void btnLimpar_Click(object sender, EventArgs e)
        {
            chkQGIS.Checked = false;
            gvdArquivos.Visible = false;
            txtTermo.Text = string.Empty;
            sUrl = string.Empty;
            lblUrl.Text = string.Empty;
            lblNomArq.Text = string.Empty;
            string pHTML = string.Empty;
            CarregarLista("");
            CKEditor1.Text = string.Empty;
        }
        //Ordenação
        protected void lstTipo_SelectedIndexChanged(object sender, EventArgs e)
        {
            FuncoesGenericas fg = new FuncoesGenericas();
            if (gdvListar.Items.Count > 0)
            {
                string strTermo = fg.RemoveAcentuacao(txtTermo.Text).ToUpper();

                if (strTermo.ToString() != "")
                {
                    int contagem = strTermo.Split(' ').Length;

                    if (contagem == 0)
                    {
                        strTermo = " UPPER(P.DSC_TERMO) LIKE '%" + strTermo;
                    }
                    else
                    {
                        strTermo = " UPPER(P.DSC_TERMO) LIKE '%" + strTermo.Replace(" ", "%' AND UPPER(P.DSC_TERMO) LIKE '%");
                    }

                    strTermo += "%'";
                }
                lblTermo.Text = strTermo;
                CarregarLista(strTermo);
            }
        }
        //Lista de procedimentos
        private void gdvListar_ItemCommand(object source, System.Web.UI.WebControls.DataGridCommandEventArgs e)
        {
            if (e.CommandName == "ver")
            {
                TpoEmail.Checked = false;
                TpoErro.Checked = false;
                gvdArquivos.DataSource = null;
                gvdArquivos.DataBind();
                gvdArquivos.Visible = false;

                CarregarArquivos(e.Item.Cells[2].Text);
                txtTermosNovos.Text = e.Item.Cells[5].Text;
                lblNomArq.Text = e.Item.Cells[2].Text;
                lblCodProc.Text = e.Item.Cells[6].Text;

                string pHTML = "https://siga.santoandre.sp.gov.br/ARQUIVOS/PROCEDIMENTOS/" + e.Item.Cells[2].Text;
                Converter(pHTML);
            }
        }
        protected void gdvListar_PageIndexChanged(object source, System.Web.UI.WebControls.DataGridPageChangedEventArgs e)
        {
            TpoEmail.Checked = false;
            TpoErro.Checked = false;
            gvdArquivos.Visible = false;
            gdvListar.CurrentPageIndex = e.NewPageIndex;
            gvdArquivos.DataBind();
            CarregarLista(txtTermo.Text);
        }
        //Lista de arquivos
        private void gvdArquivos_ItemCommand(object source, System.Web.UI.WebControls.DataGridCommandEventArgs e)
        {
            if (e.CommandName == "ver")
            {
                string strNomeArq = e.Item.Cells[2].Text;
                string savePath = "https://siga.santoandre.sp.gov.br/ARQUIVOS/PROCEDIMENTOS/Arquivos/" + strNomeArq;
                string _open = "window.open('" + savePath + "');";
                ScriptManager.RegisterStartupScript(this, GetType(), Guid.NewGuid().ToString(), _open, true);
            }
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
                        drRow["NOME"] = r.Cells[2].Text;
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
        private void JuntarProcArq(string strNomeArq)
        {
            if (gvdArquivos.Items.Count > 0)
            {
                foreach (DataGridItem r in gvdArquivos.Items)
                {
                    new ProcedimentosDAL().JuntarProcArq(lblCodProc.Text, r.Cells[2].Text);
                }
            }
        }
        private void CarregarArquivos(string pNome)
        {
            lblCodProc.Text = new ProcedimentosDAL().RetornaCodProc(pNome);
            DataTable dtEA = new ProcedimentosDAL().ListarMailAnexo(lblCodProc.Text);
            TpoEmail.Checked = (dtEA.Rows[0]["TPO_EMAIL"].ToString() == "S" ? true : false);
            TpoErro.Checked = (dtEA.Rows[0]["TPO_EMAIL"].ToString() == "E" ? true : false);

            DataTable dt = new ProcedimentosDAL().ListarProcArq(lblCodProc.Text);
            if (dt.Rows.Count > 0)
            {
                gvdArquivos.DataSource = dt;
                gvdArquivos.DataBind();
                gvdArquivos.Visible = true;
            }
        }
        private void Converter(string pHTML)
        {
            using (WebClient client = new WebClient())
            {
                string strhtml = client.DownloadString(pHTML);
                CKEditor1.Text = strhtml;
            }
        }
        private void CarregarLista(string pTermos)
        {
            gdvListar.DataSource = null;
            gdvListar.DataBind();

            string strQGIS = chkQGIS.Checked ? "QGIS" : "";

            DataTable dtListar = new ProcedimentosDAL().Listar(pTermos, "E", lstTipo.SelectedValue, strQGIS);

            if (dtListar.Rows.Count <= 0)
            {
                ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                "swalPadrao('Atenção!', 'Nenhum registro encontrado.', 'warning')", true);
            }
            else
            {
                if (dtListar.Rows.Count > 0)
                {
                    if (gdvListar.CurrentPageIndex < 0)
                        gdvListar.CurrentPageIndex = 0;
                    //if (gdvListar.CurrentPageIndex > dtListar.Rows.Count)
                    //    gdvListar.CurrentPageIndex = 0;

                    gdvListar.DataSource = dtListar;
                    gdvListar.DataBind();
                }
            }
        }
    }
}