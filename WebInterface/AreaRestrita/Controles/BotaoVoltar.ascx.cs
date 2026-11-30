using System;
using System.Web.UI.WebControls;

namespace WebInterface.AreaRestrita.Controles
{
    public partial class BotaoVoltar : System.Web.UI.UserControl
    {
        public string Destino { get; set; }
        public string Modo { get; set; } = "redirect"; // redirect ou visibilidade

        // 🔹 Declaração do evento que poderá ser tratado na página que usa o controle
        public event EventHandler Click;

        protected void Page_Load(object sender, EventArgs e)
        {
            btnVoltar.CommandArgument = Destino;
            btnVoltar.CommandName = Modo;
        }

        protected void btnVoltar_Command(object sender, CommandEventArgs e)
        {
            // Este método pode ser usado como fallback genérico
            if (e.CommandName == "redirect" && !string.IsNullOrEmpty(e.CommandArgument.ToString()))
            {
                Response.Redirect(e.CommandArgument.ToString(), false);
                Context.ApplicationInstance.CompleteRequest();
            }
            // "visibilidade" deve ser tratado na página que usa este controle
            else if (e.CommandName == "visibilidade")
            {
                // Aciona o evento para a página responder
                Click?.Invoke(this, EventArgs.Empty);
            }
        }
    }
}