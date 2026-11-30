using PortalSiga.WebControls;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace WebInterface.AreaRestrita
{
    public partial class MenuTransito : PageBase
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            // Define qual permissão é necessária para acessar essa página
            PermissaoNecessaria = "TransitoAcidentes;TransitoSemaforos;TransitoSinalizacao;TransitoRadares;TransitoHierarquizacao;TransitoSemaforosOperacional;TransitoContagemVeicular";

            if (!IsPostBack)
            {
                Desabilita();
                ValidaPermissoesHabilita();
            }
        }
        private void Desabilita()
        {
            linkTransitoAcidentes.Attributes["style"] = "pointer-events: none; opacity: 0.5;";
            linkTransitoSemaforos.Attributes["style"] = "pointer-events: none; opacity: 0.5;";
            linkTransitoSinalizacao.Attributes["style"] = "pointer-events: none; opacity: 0.5;";
            linkTransitoRadares.Attributes["style"] = "pointer-events: none; opacity: 0.5;";
            linkHierarquizacao.Attributes["style"] = "pointer-events: none; opacity: 0.5;";
            linkContagemVeicular.Attributes["style"] = "pointer-events: none; opacity: 0.5;";
        }
        private void ValidaPermissoesHabilita()
        {
            List<string> list2 = SessaoUsuario.PermissoesTelas.Split(';').ToList();

            foreach (var role in list2)
            {
                switch (role)
                {
                    case "TransitoAcidentes":
                        linkTransitoAcidentes.Attributes["style"] = "pointer-events: auto; opacity: 1.0;";
                        break;
                    case "TransitoSemaforos":
                    case "TransitoSemaforosOperacional":
                        linkTransitoSemaforos.Attributes["style"] = "pointer-events: auto; opacity: 1.0;";
                        break;
                    case "TransitoSinalizacao":
                        linkTransitoSinalizacao.Attributes["style"] = "pointer-events: auto; opacity: 1.0;";
                        break;
                    case "TransitoRadares":
                        linkTransitoRadares.Attributes["style"] = "pointer-events: auto; opacity: 1.0;";
                        break;
                    case "TransitoHierarquizacao":
                        linkHierarquizacao.Attributes["style"] = "pointer-events: auto; opacity: 1.0;";
                        break;
                    case "TransitoContagemVeicular":
                        linkContagemVeicular.Attributes["style"] = "pointer-events: auto; opacity: 1.0;";
                        break;
                }
            }
        }
    }
}