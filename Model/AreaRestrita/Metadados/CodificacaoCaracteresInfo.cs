namespace PortalSiga.Model.AreaRestrita.Metadados
{
    public class CodificacaoCaracteresInfo
    {
        public CodificacaoCaracteresInfo()
        {
        }
        public CodificacaoCaracteresInfo(string pCodigo
                          , string pCodificacao)

        {
            Codigo = pCodigo;
            Codificacao = pCodificacao;
        }
        public string Codigo { get; set; }
        public string Codificacao { get; set; }
    }
}