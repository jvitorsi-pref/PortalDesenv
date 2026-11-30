namespace PortalSiga.Model.AreaRestrita.Cursos
{
    public class CursoAlunoInfo
    {
        public CursoAlunoInfo()
        {
        }
        public CursoAlunoInfo(string pId
            ,string pNome
            ,string pSecretaria
            ,string pArea
            ,string pEmail
            ,string pTelefone)
        {
            Id = pId;
            Nome = pNome;
            Secretaria = pSecretaria;
            Area = pArea;
            Email = pEmail;
            Telefone = pTelefone;
        }
        public string Id { get; set; }
        public string Nome { get; set; }
        public string Secretaria { get; set; }
        public string Area { get; set; }
        public string Email { get; set; }
        public string Telefone { get; set; }
    }
}