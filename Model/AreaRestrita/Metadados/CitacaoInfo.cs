namespace PortalSiga.Model.AreaRestrita.Metadados
{
    public class CitacaoInfo
    {
        public CitacaoInfo()
        {
        }
        public CitacaoInfo(string pCodigo
                          , string pData
                          , string pResumo
                          , string pTitulo
                          , string pCodTipoDAta)

        {
            Codigo = pCodigo;
            Data = pData;
            Resumo = pResumo;
            Titulo = pTitulo;
            CodTipoDAta = pCodTipoDAta;
        }
        public string Codigo { get; set; }
        public string Data { get; set; }
        public string Resumo { get; set; }
        public string Titulo { get; set; }
        public string CodTipoDAta { get; set; }
    }
}