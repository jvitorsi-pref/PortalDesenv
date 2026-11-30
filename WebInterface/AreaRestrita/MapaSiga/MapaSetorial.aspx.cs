using PortalSiga.Model.AreaRestrita.ControleAcesso;
using PortalSiga.OracleDAL.AreaRestrita.ControleAcesso;
using PortalSiga.WebControls;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web.Script.Serialization;

namespace WebInterface.AreaRestrita.MapaSiga
{
    public partial class MapaSetorial : PageBase
    {
        public string PermissoesComunsString { get; private set; }
        protected string LinkMapa;
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                //Pegar o usuario logado
                string pUser = SessaoUsuario.LoginUsuario;
                txtUser.Text = pUser.Split('@')[0].ToString();
                iframeMapa.Src = "https://sigamapa.santoandre.sp.gov.br/Restrito/indexRestrito.aspx?user=" + txtUser.Text;

                // Define qual permissão é necessária para acessar essa página.
                DataTable dtLista = new CanalDAL().ComboPaginaMapa();
                string permissoesConcatenadas = string.Join(";", dtLista.AsEnumerable().Select(row => row.Field<string>("DSC")));
                permissoesConcatenadas += ";";
                PermissaoNecessaria = permissoesConcatenadas;

                int quantidade = ContarPermissoesEmComum(PermissaoNecessaria);
                if (quantidade > 1)
                {
                    // Pega o array de permissões comuns que já temos
                    var permissoesComunsArray = this.PermissoesComunsString.Split(new[] { ';' }, StringSplitOptions.RemoveEmptyEntries);

                    // Busca no banco o dicionário de Permissão -> Link
                    Dictionary<string, string> linksDasPermissoes = ObterLinksDasPermissoes(permissoesComunsArray);

                    // Serializa o dicionário para uma string JSON
                    string linksJson = new JavaScriptSerializer().Serialize(linksDasPermissoes);

                    // Monta o script para chamar a função JS
                    string idDoIframeNoCliente = iframeMapa.ClientID;
                    string script = $"window.onload = function() {{ swalSetorial('{linksJson}', '{idDoIframeNoCliente}'); }};";
                    ClientScript.RegisterStartupScript(this.GetType(), "ChamaFuncaoPermissao", script, true);
                }
                else
                {
                    UrlPagInfo Info = new UrlPagDAL().Selecionar(PermissoesComunsString);// PermissaoNecessaria);
                    LinkMapa = Info.Descricao;
                    if (LinkMapa.EndsWith("="))
                    {
                        LinkMapa += txtUser.Text;
                    }
                    iframeMapa.Src = LinkMapa;
                }
            }
        }
        public int ContarPermissoesEmComum(string permissoesNecessarias)
        {
            // Pega a string de permissões da sessão do usuário
            var permissoesUsuarioStr = SessaoUsuario.PermissoesTelas;

            // Se o usuário não tiver nenhuma permissão, retorna 0
            if (string.IsNullOrEmpty(permissoesUsuarioStr))
            {
                return 0;
            }

            // Transforma as strings em arrays, removendo entradas vazias (importante caso a string termine com ';')
            string[] permissoesDoUsuario = permissoesUsuarioStr.Split(new[] { ';' }, StringSplitOptions.RemoveEmptyEntries);
            string[] permissoesNecessariasArray = permissoesNecessarias.Split(new[] { ';' }, StringSplitOptions.RemoveEmptyEntries);

            // Conta quantos itens da lista 'necessárias' existem na lista do 'usuário'
            // A comparação ignora maiúsculas/minúsculas, assim como no seu método original.
            int quantidade = permissoesNecessariasArray.Count(permNecessaria =>
                permissoesDoUsuario.Contains(permNecessaria, StringComparer.OrdinalIgnoreCase));

            // Acha a intersecção (os itens em comum). O resultado é uma coleção temporária.
            var colecaoDePermissoesComuns = permissoesNecessariasArray.Intersect(permissoesDoUsuario, StringComparer.OrdinalIgnoreCase);

            // Junta essa coleção DIRETAMENTE em uma única string, separada por ';'.
            this.PermissoesComunsString = string.Join(";", colecaoDePermissoesComuns);

            return quantidade;
        }
        private Dictionary<string, string> ObterLinksDasPermissoes(string[] permissoes)
        {
            var dal = new UrlPagDAL();
            var links = new Dictionary<string, string>();

            foreach (var permissao in permissoes)
            {
                UrlPagInfo info = dal.Selecionar(permissao);
                if (info != null && !string.IsNullOrEmpty(info.Descricao))
                {
                    if (info.Descricao.EndsWith("="))
                    {
                        info.Descricao += txtUser.Text;
                    }
                    // Adiciona a permissão e seu link correspondente ao dicionário
                    links[permissao] = info.Descricao;
                }
            }
            return links;
        }
    }
}