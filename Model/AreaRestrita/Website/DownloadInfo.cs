namespace PortalSiga.Model.AreaRestrita.Website
{
    public class DownloadInfo
    {
        public DownloadInfo()
        {
        }
        public DownloadInfo(string pCodigo
                          , string pCodTema
                          , string pNomTema
                          , string pTitulo
                          , string pUrl
                          , string pDisponivel
                          , string pNomView)

        {
            Codigo = pCodigo;
            CodTema = pCodTema;
            NomTema = pNomTema;
            Titulo = pTitulo;
            Url = pUrl;
            Disponivel = pDisponivel;
            NomView = pNomView;
        }
        public string Codigo { get; set; }
        public string CodTema { get; set; }
        public string NomTema { get; set; }
        public string Titulo { get; set; }
        public string Url { get; set; }
        public string Disponivel { get; set; }
        public string NomView { get; set; }
    }
}