namespace PortalSiga.Model.AreaRestrita.Metadados
{
    public class IdiomaMetadadoInfo
    {
        public IdiomaMetadadoInfo()
        {
        }
        public IdiomaMetadadoInfo(string pCodigo
                          , string pIdioma)

        {
            Codigo = pCodigo;
            Idioma = pIdioma;
        }
        public string Codigo { get; set; }
        public string Idioma { get; set; }
    }
}