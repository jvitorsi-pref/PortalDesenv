using PortalSiga.OracleDAL.AreaRestrita.Metadados;
using PortalSiga.WebControls;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;

namespace WebInterface.AreaRestrita.AdmSiga
{
    public partial class MenuMetadados : PageBase
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                Desabilita();
                ValidaPermissoesHabilita();
            }
        }
        private void Desabilita()
        {
            linkEditarMetadados.Attributes["style"] = "pointer-events: none; opacity: 0.5;";
            linkPagValidacao.Attributes["style"] = "pointer-events: none; opacity: 0.5;";
        }
        private void ValidaPermissoesHabilita()
        {
            List<string> list2 = SessaoUsuario.PermissoesTelas.Split(';').ToList();
            foreach (var role in list2)
            {
                switch (role)
                {
                    case "MetadadosEdicao":
                        linkEditarMetadados.Attributes["style"] = "pointer-events: auto; opacity: 1.0;";
                        break;
                }
            }

            DataTable dt1 = new PagValidacaoDAL().ListaPagValidaUsuario(SessaoUsuario.LoginUsuario);
            if (dt1.Rows.Count > 0)
            {
                linkPagValidacao.Attributes["style"] = "pointer-events: auto; opacity: 1.0;";
            }
        }
    }
}