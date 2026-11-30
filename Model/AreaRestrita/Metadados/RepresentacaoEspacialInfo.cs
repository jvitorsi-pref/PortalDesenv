namespace PortalSiga.Model.AreaRestrita.Metadados
{
    public class RepresentacaoEspacialInfo
    {
        public RepresentacaoEspacialInfo()
        {
        }
        public RepresentacaoEspacialInfo(string pCodigo
                          , string pTipo)

        {
            Codigo = pCodigo;
            Tipo = pTipo;
        }
        public string Codigo { get; set; }
        public string Tipo { get; set; }
    }
}