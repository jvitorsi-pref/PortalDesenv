namespace PortalSiga.Model.AreaRestrita.Metadados
{
    public class CamadasInfo
    {
        public CamadasInfo()
        {
        }
        public CamadasInfo(string pCodigo
                          , string pNome
                          , string pTema
                          , string pAtivo)

        {
            Codigo = pCodigo;
            Nome = pNome;
            Tema = pTema;
            Ativo = pAtivo;
        }
        public string Codigo { get; set; }
        public string Nome { get; set; }
        public string Tema { get; set; }
        public string Ativo { get; set; }
    }
}