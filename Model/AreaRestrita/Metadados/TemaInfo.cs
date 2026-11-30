namespace PortalSiga.Model.AreaRestrita.Metadados
{
    public class TemaInfo
    {
        public TemaInfo()
        {
        }
        public TemaInfo(string pCodigo
                          , string pNome
                          , string pAtivo)

        {
            Codigo = pCodigo;
            Nome = pNome;
            Ativo = pAtivo;
        }
        public string Codigo { get; set; }
        public string Nome { get; set; }
        public string Ativo { get; set; }
    }
}