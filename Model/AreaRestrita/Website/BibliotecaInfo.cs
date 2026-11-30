namespace PortalSiga.Model.AreaRestrita.Website
{
    public class BibliotecaInfo
    {
        public BibliotecaInfo()
        {
        }
        public BibliotecaInfo(string pCodigo
                          , string pCodTema
                          , string pNomTema
                          , string pTitulo
                          , string pUrl
                          , string pDisponivel)

        {
            Codigo = pCodigo;
            CodTema = pCodTema;
            NomTema = pNomTema;
            Titulo = pTitulo;
            Url = pUrl;
            Disponivel = pDisponivel;
        }
        public string Codigo { get; set; }
        public string CodTema { get; set; }
        public string NomTema { get; set; }
        public string Titulo { get; set; }
        public string Url { get; set; }
        public string Disponivel { get; set; }
    }
}