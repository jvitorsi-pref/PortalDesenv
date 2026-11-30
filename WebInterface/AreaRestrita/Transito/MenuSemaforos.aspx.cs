using PortalSiga.OracleDAL.AreaRestrita.ControleAcesso;
using PortalSiga.WebControls;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace WebInterface.AreaRestrita.Transito
{
    public partial class MenuSemaforos : PageBase
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            // Define qual permissão é necessária para acessar essa página
            PermissaoNecessaria = "TransitoSemaforos;TransitoSemaforosOperacional";

            if (!IsPostBack)
            {
                Desabilita();
                ValidaPermissoesHabilita();
            }
        }
        private void Desabilita()
        {
            linkTabAux.Attributes["style"] = "pointer-events: none; opacity: 0.5;";
            linkGerSemaf.Attributes["style"] = "pointer-events: none; opacity: 0.5;";
        }
        private void ValidaPermissoesHabilita()
        {
            string strObjeto = new ObjetosDAL().PaginasPorUsuario(SessaoUsuario.LoginUsuario);
            List<string> list2 = strObjeto.Split(';').ToList();

            foreach (var role in list2)
            {
                switch (role)
                {
                    case "TransitoSemaforos":
                        linkTabAux.Attributes["style"] = "pointer-events: auto; opacity: 1.0;";
                        linkGerSemaf.Attributes["style"] = "pointer-events: auto; opacity: 1.0;";
                        break;
                }
            }
        }
    }
}