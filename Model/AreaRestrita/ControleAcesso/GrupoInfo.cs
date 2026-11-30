namespace PortalSiga.Model.AreaRestrita.ControleAcesso
{
    public class GrupoInfo
    {
        public GrupoInfo()
        {
        }
        public GrupoInfo(string pCodigo
                       , string pDescricao)

        {
            Codigo = pCodigo;
            Descricao = pDescricao;
        }
        public string Codigo { get; set; }
        public string Descricao { get; set; }
    }
}