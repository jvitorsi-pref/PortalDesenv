namespace PortalSiga.Model.AreaRestrita.Metadados
{
    public class TipoPalavraChaveInfo
    {
        public TipoPalavraChaveInfo()
        {
        }
        public TipoPalavraChaveInfo(string pCodigo
                          , string pTipo)

        {
            Codigo = pCodigo;
            Tipo = pTipo;
        }
        public string Codigo { get; set; }
        public string Tipo { get; set; }
    }
}