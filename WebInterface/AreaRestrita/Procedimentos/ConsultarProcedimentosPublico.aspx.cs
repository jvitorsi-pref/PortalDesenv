using PortalSiga.OracleDAL.AreaRestrita.Procedimentos;
using PortalSiga.WebControls;
using System;
using System.Data;
using System.Web.UI;

namespace WebInterface.AreaRestrita.Procedimentos
{
    public partial class ConsultarProcedimentosPublico : PageBase
    {
        public string sUrl = "";
        protected void Page_Load(object sender, EventArgs e)
        {
            btnTabelaDados1.Attributes["data-clientid"] = btnTabelaDados1.ClientID;
            btnTabelaDados2.Attributes["data-clientid"] = btnTabelaDados2.ClientID;
            if (!IsPostBack)
            {
                CarregarLista();
            }
        }
        private void CarregarLista()
        {
            DataTable dtListar = new ProcedimentosDAL().ListarProcedimentos("G");
            if (dtListar.Rows.Count > 0)
            {
                rptTabelaDados1.DataSource = dtListar;
                rptTabelaDados1.DataBind();
            }
            else
            {
                rptTabelaDados1.DataSource = null;
                rptTabelaDados1.DataBind();
                ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                "swalPadrao('Atenção!', 'Nenhum registro encontrado.', 'warning')", true);
            }
        }
        protected void btnLimpar_Click(object sender, EventArgs e)
        {
            sUrl = string.Empty;
            lblUrl.Text = string.Empty;
            lblNomArq.Text = string.Empty;
        }
        protected void btnTabelaDados1_Click(object sender, EventArgs e)
        {
            string acao = hfAcao1.Value;
            string id = hfIdRegistro1.Value;

            if (acao == "ver")
            {
                DataTable dt = new ProcedimentosDAL().Selecionar(id);
                lblNomArq.Text = dt.Rows[0]["NOM_ARQUIVO"].ToString();
                CarregarArquivos(lblNomArq.Text);
                sUrl = "https://siga.santoandre.sp.gov.br/ARQUIVOS/PROCEDIMENTOS/" + lblNomArq.Text;
                lblUrl.Text = "https://siga.santoandre.sp.gov.br/ARQUIVOS/PROCEDIMENTOS/" + lblNomArq.Text;
            }
        }
        protected void btnTabelaDados2_Click(object sender, EventArgs e)
        {
            string acao = hfAcao2.Value;
            string id = hfIdRegistro2.Value;
            if (acao == "anexo")
            {
                string strNomeArq = id;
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
                rptTabelaDados2.DataSource = dt;
                rptTabelaDados2.DataBind();
            }
            else
            {
                rptTabelaDados2.DataSource = null;
                rptTabelaDados2.DataBind();
            }
        }


    }
}