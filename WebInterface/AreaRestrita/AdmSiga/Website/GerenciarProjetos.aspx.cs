using PortalSiga.WebControls;
using System;
using System.IO;
using System.Net;
using System.Text;
using System.Web;
using System.Web.UI;

namespace WebInterface.AreaRestrita.AdmSiga.Website
{
    public partial class GerenciarProjetos : PageBase
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            // Define qual permissão é necessária para acessar essa página
            PermissaoNecessaria = "AdminSiga";
            //Botão Voltar
            BotaoVoltar.Click += BotaoVoltar_Click;

            CKEditor1.BasePath = "/ckeditor/";
            CKEditor1.CustomConfig = ResolveUrl("~/ckeditor/config.js?v=1");

            if (!IsPostBack)
            {
                divListar.Visible = true;
                divEditar.Visible = false;
                ScriptManager.RegisterStartupScript(this, GetType(), "esconderLoading", "esconderLoading();", true);
            }
        }
        protected void BotaoVoltar_Click(object sender, EventArgs e)
        {
            if (divListar.Visible)
            {
                Response.Redirect("~/AreaRestrita/AdmSiga/MenuWebsiteGerenciar.aspx");
            }
            else if (divEditar.Visible)
            {
                divListar.Visible = true;
                divEditar.Visible = false;
                ddlProjetos.SelectedIndex = ddlProjetos.Items.IndexOf(ddlProjetos.Items.FindByText("Selecione"));
            }
        }
        protected void ddlProjetos_TextChanged(object sender, EventArgs e)
        {
            divListar.Visible = false;
            divEditar.Visible = true;
            string pHTML = "https://siga.santoandre.sp.gov.br/ARQUIVOS/PROJETOS/" + ddlProjetos.SelectedItem.Value;
            Converter(pHTML);
        }
        private void Converter(string pHTML)
        {
            using (WebClient client = new WebClient())
            {
                string strhtml = client.DownloadString(pHTML);
                CKEditor1.Text = strhtml;
            }
        }
        protected void btnGravar_Click(object sender, EventArgs e)
        {
            string pHTML = CKEditor1.Text.ToString();
            string caminho = "D://Sites//PORTAL//ARQUIVOS//PROJETOS//" + ddlProjetos.SelectedItem.Value;
            using (FileStream fs = File.Create(caminho, (int)pHTML.Length))
            {
                Byte[] info = new UTF8Encoding(true).GetBytes(pHTML.ToString());
                fs.Write(info, 0, info.Length);
            }
            CKEditor1.Text = "";
            ddlProjetos.SelectedIndex = ddlProjetos.Items.IndexOf(ddlProjetos.Items.FindByText("Selecione"));
            divListar.Visible = true;
            divEditar.Visible = false;
            ScriptManager.RegisterStartupScript(this, GetType(), "esconderLoading", "esconderLoading();", true);
            //ClientScript.RegisterClientScriptBlock(GetType(), "alert",
            //"swalPadrao('Sucesso!', 'Alteração efetuada com sucesso', 'success')", true);
        }
        protected void btnSalvar_Click(object sender, EventArgs e)
        {
            string pHTML = CKEditor1.Text.ToString();
            string caminho = "D://Sites//PORTAL//ARQUIVOS//PROJETOS//" + ddlProjetos.SelectedItem.Value;
            using (FileStream fs = File.Create(caminho, (int)pHTML.Length))
            {
                Byte[] info = new UTF8Encoding(true).GetBytes(pHTML.ToString());
                fs.Write(info, 0, info.Length);
            }
            ScriptManager.RegisterStartupScript(this, GetType(), "esconderLoading", "esconderLoading();", true);
            //ClientScript.RegisterClientScriptBlock(GetType(), "alert",
            //"swalPadrao('Sucesso!', 'Salvo com sucesso', 'success')", true);
        }
        protected void btnVisualizar_Click(object sender, EventArgs e)
        {
            string pHTML = "https://siga.santoandre.sp.gov.br/Projetos.aspx?proj=" + ddlProjetos.SelectedItem.Value.Replace(".html/","");
            Response.Write("<script>window.open('" + pHTML +"','_blank'); </script>");
        }

    }
}