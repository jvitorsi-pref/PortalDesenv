namespace PortalSiga.Model.AreaRestrita.Transito
{
    public class SemaforoTabAuxInfo
    {
        public SemaforoTabAuxInfo()
        {
        }
        public SemaforoTabAuxInfo(string pCodigo
                                , string pNome)

        {
            Codigo = pCodigo;
            Nome = pNome;
        }
        public string Codigo { get; set; }
        public string Nome { get; set; }
    }
}