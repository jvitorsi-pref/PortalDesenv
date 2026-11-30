using PortalSiga.OracleDAL.AreaRestrita.Procedimentos;
using PortalSiga.WebControls;
using System;
using System.Data;
using System.Web;
using System.Web.UI;

namespace WebInterface.AreaRestrita.AdmSiga.Procedimentos
{
    public partial class ConsultarProcedimentos : PageBase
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

            if (!IsPostBack)
            {
                lstTipo.SelectedItem.Value = "";
                lblTermo.Text = "";
                CarregarLista("");
                if (gvdArquivos.DataSource == null)
                    gvdArquivos.Visible = false;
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
        protected void btnPesquisar_Click(object sender, EventArgs e)
        {
            string valor = gdvListar.CurrentPageIndex.ToString();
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
            txtTermo.Text = string.Empty;
            sUrl = string.Empty;
            lblUrl.Text = string.Empty;
            lblNomArq.Text = string.Empty;
            CarregarLista("");
            gvdArquivos.Visible = false;
        }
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
        private void gdvListar_ItemCommand(object source, System.Web.UI.WebControls.DataGridCommandEventArgs e)
        {
            if (e.CommandName == "ver")
            {
                gvdArquivos.DataSource = null;
                gvdArquivos.DataBind();
                gvdArquivos.Visible = false;
                CarregarArquivos(e.Item.Cells[2].Text);
                sUrl = "https://siga.santoandre.sp.gov.br/ARQUIVOS/PROCEDIMENTOS/" + e.Item.Cells[2].Text;
                lblUrl.Text = "https://siga.santoandre.sp.gov.br/ARQUIVOS/PROCEDIMENTOS/" + e.Item.Cells[2].Text;
                lblNomArq.Text = e.Item.Cells[2].Text;
            }
        }
        private void gvdArquivos_ItemCommand(object source, System.Web.UI.WebControls.DataGridCommandEventArgs e)
        {
            if (e.CommandName == "anexo")
            {
                string strNomeArq = e.Item.Cells[1].Text;
                string savePath = "https://siga.santoandre.sp.gov.br/ARQUIVOS/PROCEDIMENTOS/Arquivos/" + strNomeArq;
                string _open = "window.open('" + savePath + "');";
                ScriptManager.RegisterStartupScript(this, GetType(), Guid.NewGuid().ToString(), _open, true);
            }
        }
        private void CarregarArquivos(string pNome)
        {
            string codProc = new ProcedimentosDAL().RetornaCodProc(pNome);
            DataTable dt = new ProcedimentosDAL().ListarProcArq(codProc);
            if (dt.Rows.Count > 0)
            {
                gvdArquivos.DataSource = dt;
                gvdArquivos.DataBind();
                gvdArquivos.Visible = true;
            }
        }
        protected void gdvListar_PageIndexChanged(object source, System.Web.UI.WebControls.DataGridPageChangedEventArgs e)
        {
            gdvListar.CurrentPageIndex = e.NewPageIndex;
            gvdArquivos.DataBind();
            gvdArquivos.Visible = false;
            CarregarLista(lblTermo.Text);
        }

    }
}