namespace Model.AreaRestrita.Website
{
    public class GlossarioInfo
    {
        public GlossarioInfo()
        {
        }
        public GlossarioInfo(string pCodigo
                          , string pTitulo
                          , string pDescricao
                          , string pDisponivel)

        {
            Codigo = pCodigo;
            Titulo = pTitulo;
            Descricao = pDescricao;
            Disponivel = pDisponivel;
        }
        public string Codigo { get; set; }
        public string Titulo { get; set; }
        public string Descricao { get; set; }
        public string Disponivel { get; set; }
    }
}