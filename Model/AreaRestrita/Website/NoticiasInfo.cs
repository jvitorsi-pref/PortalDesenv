namespace PortalSiga.Model.AreaRestrita.Website
{
    public class NoticiasInfo
    {
        public NoticiasInfo()
        {
        }
        public NoticiasInfo(string pCodigo
                          , string pTitulo
                          , string pUsuario
                          , string pDtaCriacao
                          , string pNomTema
                          , string pTags
                          , string pUrl
                          , string pDisponivel
                          , string pNumAcesso
                          , string pDtaNoticia
                          , string pUrlImagem)

        {
            Codigo = pCodigo;
            Titulo = pTitulo;
            Usuario = pUsuario;
            DtaCriacao = pDtaCriacao;
            NomTema = pNomTema;
            Tags = pTags;
            Url = pUrl;
            Disponivel = pDisponivel;
            NumAcesso = pNumAcesso;
            DtaNoticia = pDtaNoticia;
            UrlImagem = pUrlImagem;
        }
        public string Codigo { get; set; }
        public string Titulo { get; set; }
        public string Usuario { get; set; }
        public string DtaCriacao { get; set; }
        public string NomTema { get; set; }
        public string Tags { get; set; }
        public string Url { get; set; }
        public string Disponivel { get; set; }
        public string NumAcesso { get; set; }
        public string DtaNoticia { get; set; }
        public string UrlImagem { get; set; }
    }
}