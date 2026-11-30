namespace PortalSiga.Model.AreaRestrita.ControleAcesso
{
    public class UrlPagInfo
    {
        public UrlPagInfo()
        {
        }
        public UrlPagInfo(string pCodigo
                       , string pDescricao)

        {
            Codigo = pCodigo;
            Descricao = pDescricao;
        }
        public string Codigo { get; set; }
        public string Descricao { get; set; }
    }
}