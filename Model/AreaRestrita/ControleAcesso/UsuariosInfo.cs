namespace PortalSiga.Model.AreaRestrita.ControleAcesso
{
    public class UsuariosInfo
    {
        public UsuariosInfo()
        {
        }
        public UsuariosInfo(string pEmail
                          , string pNome
                          , string pSenha
                          , string pDtaCriacao
                          , string pTroca
                          , string pAtivo
                          , string pUsrBanco)

        {
            Email = pEmail;
            Nome = pNome;
            Senha = pSenha;
            DtaCriacao = pDtaCriacao;
            Troca = pTroca;
            Ativo = pAtivo;
            UsrBanco = pUsrBanco;
        }
        public string Email { get; set; }
        public string Nome { get; set; }
        public string Senha { get; set; }
        public string DtaCriacao { get; set; }
        public string Troca { get; set; }
        public string Ativo { get; set; }
        public string UsrBanco { get; set; }
        public GrupoInfo[] Grupo { get; set; }
    }
}