namespace PortalSiga.Model.AreaRestrita.Metadados
{
    public class CategoriasTematicasInfo
    {
        public CategoriasTematicasInfo()
        {
        }
        public CategoriasTematicasInfo(string pCodigo
                          , string pCategoria
                          , string pSigla)

        {
            Codigo = pCodigo;
            Categoria = pCategoria;
            Sigla = pSigla;
        }
        public string Codigo { get; set; }
        public string Categoria { get; set; }
        public string Sigla { get; set; }
    }
}