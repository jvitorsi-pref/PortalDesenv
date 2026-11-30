namespace PortalSiga.Model.AreaRestrita.Metadados
{
    public class PalavraChaveInfo
    {
        public PalavraChaveInfo()
        {
        }
        public PalavraChaveInfo(string pCodigo
                          , string pPalavraChave
                          , string pIdentificacao
                          , string pTipoPalavra)

        {
            Codigo = pCodigo;
            PalavraChave = pPalavraChave;
            Identificacao = pIdentificacao;
            TipoPalavra = pTipoPalavra;
        }
        public string Codigo { get; set; }
        public string PalavraChave { get; set; }
        public string Identificacao { get; set; }
        public string TipoPalavra { get; set; }
    }
}