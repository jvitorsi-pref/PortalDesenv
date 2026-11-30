using PortalSiga.Model.AreaRestrita.PlanejUrbano;
using PortalSiga.WebControls;
using System;
using System.IO;
using System.Net;
using System.Text;
using System.Web.UI;

namespace WebInterface.AreaRestrita.PlanejUrbano.DicionarioRuas
{
    public partial class Projeto : PageBase
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            // Define qual permissão é necessária para acessar essa página
            PermissaoNecessaria = "PlanejamentoUrbanoDicionario";
            //Botão Voltar
            BotaoVoltar.Click += BotaoVoltar_Click;
            CKEditor1.BasePath = "/ckeditor/";
            CKEditor1.CustomConfig = ResolveUrl("~/ckeditor/config.js?v=1");

            if (!IsPostBack)
            {
                Carregar();
                ScriptManager.RegisterStartupScript(this, GetType(), "esconderLoading", "esconderLoading();", true);
            }
        }
        protected void BotaoVoltar_Click(object sender, EventArgs e)
        {
            Response.Redirect("~/AreaRestrita/PlanejUrbano/MenuDicionario.aspx");
        }
        private void Carregar()
        {
            string pHTML1 = "https://siga.santoandre.sp.gov.br/DICIONARIO/SITE/Projeto.html";
            Converter1(pHTML1);
        }
        private void Converter1(string pHTML1)
        {
            using (WebClient client = new WebClient())
            {
                string strhtml1 = client.DownloadString(pHTML1);
                CKEditor1.Text = strhtml1;

            }
        }
        protected void btnAtualizar_Click1(object sender, EventArgs e)
        {
            DicSiteInfo Info = new DicSiteInfo();
            string pHTML1 = CKEditor1.Text.ToString();
            //TESTE
            //string caminho1 = "S://PORTAL//DICIONARIO//SITE//Projeto.html";
            //string caminho2 = "Z://SITE//Projeto.html";
            //PRODUÇÃO
            string caminho1 = "D://Sites//PORTAL//DICIONARIO//SITE//Projeto.html";
            using (FileStream fs = File.Create(caminho1, (int)pHTML1.Length))
            {
                Byte[] infos = new UTF8Encoding(true).GetBytes(pHTML1.ToString());
                fs.Write(infos, 0, infos.Length);
            }
            ClientScript.RegisterClientScriptBlock(GetType(), "alert",
            "swalPadrao('Sucesso!', 'Alteração efetuada com sucesso', 'success')", true);
            ScriptManager.RegisterStartupScript(this, GetType(), "esconderLoading", "esconderLoading();", true);
        }
    }
}