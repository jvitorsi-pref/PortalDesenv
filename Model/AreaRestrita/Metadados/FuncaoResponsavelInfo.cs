namespace PortalSiga.Model.AreaRestrita.Metadados
{
    public class FuncaoResponsavelInfo
    {
        public FuncaoResponsavelInfo()
        {
        }
        public FuncaoResponsavelInfo(string pCodigo
                          , string pFuncao
                          , string pDescricao)

        {
            Codigo = pCodigo;
            Funcao = pFuncao;
            Descricao = pDescricao;
        }
        public string Codigo { get; set; }
        public string Funcao { get; set; }
        public string Descricao { get; set; }
    }
}