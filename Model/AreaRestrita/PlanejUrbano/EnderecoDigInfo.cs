namespace PortalSiga.Model.AreaRestrita.PlanejUrbano
{
    public class EnderecoDigInfo
    {
        public EnderecoDigInfo()
        {
        }

        public EnderecoDigInfo(string pId
                              ,string pNomSolicitante
                              ,string pEmail
                              ,string pTelefone
                              ,string pAssunto
                              ,string pSolicitacao
                              ,string pComunidade)
        {
            Id = pId;
            NomSolicitante = pNomSolicitante;
            Email = pEmail;
            Telefone = pTelefone;
            Assunto = pAssunto;
            Solicitacao = pSolicitacao;
            Comunidade = pComunidade;
        }

        public string Id { get; set; }
        public string NomSolicitante { get; set; }
        public string Email { get; set; }
        public string Telefone { get; set; }
        public string Assunto { get; set; }
        public string  Solicitacao { get; set; }
        public string Comunidade { get; set; }
    }
}