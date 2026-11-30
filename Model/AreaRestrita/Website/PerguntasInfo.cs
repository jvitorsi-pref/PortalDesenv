namespace PortalSiga.Model.AreaRestrita.Website
{
    public class PerguntasInfo
    {
        public PerguntasInfo()
        {
        }
        public PerguntasInfo(string pCodigo
                          , string pTitulo
                          , string pUrl
                          , string pDisponivel)

        {
            Codigo = pCodigo;
            Titulo = pTitulo;
            Url = pUrl;
            Disponivel = pDisponivel;
        }
        public string Codigo { get; set; }
        public string Titulo { get; set; }
        public string Url { get; set; }
        public string Disponivel { get; set; }
    }
}