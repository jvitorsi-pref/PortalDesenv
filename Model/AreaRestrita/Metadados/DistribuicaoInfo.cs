namespace PortalSiga.Model.AreaRestrita.Metadados
{
    public class DistribuicaoInfo
    {
        public DistribuicaoInfo()
        {
        }
        public DistribuicaoInfo(string pCodigo
                          , string pNomeFormato
                          , string pVersaoFormato
                          , string pUrl)

        {
            Codigo = pCodigo;
            NomeFormato = pNomeFormato;
            VersaoFormato = pVersaoFormato;
            Url = pUrl;
        }
        public string Codigo { get; set; }
        public string NomeFormato { get; set; }
        public string VersaoFormato { get; set; }
        public string Url { get; set; }
    }
}