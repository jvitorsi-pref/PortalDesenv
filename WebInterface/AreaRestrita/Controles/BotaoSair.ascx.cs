using PortalSiga.WebControls;
using System;
using System.Web;

namespace WebInterface.AreaRestrita.Controles
{
    public partial class BotaoSair : System.Web.UI.UserControl
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (SessaoUsuario.NomeUsuario != null)
            {
                string nome = SessaoUsuario.NomeUsuario;
                if (!string.IsNullOrEmpty(nome))
                {
                    nome = nome.Split(' ')[0];
                    nome = char.ToUpper(nome[0]) + nome.Substring(1).ToLower();
                    lblUsuario.Text = "Olá " + nome;
                }
            }
        }

        protected void btnSair_Click(object sender, EventArgs e)
        {
            Session.Clear();
            Session.Abandon();
            Response.Redirect("~/AreaRestrita/Login.aspx", false);
            Context.ApplicationInstance.CompleteRequest();
        }
    }
}