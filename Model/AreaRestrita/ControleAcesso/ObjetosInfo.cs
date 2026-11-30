namespace PortalSiga.Model.AreaRestrita.ControleAcesso
{
    public class ObjetosInfo
    {
        public ObjetosInfo()
        {
        }
        public ObjetosInfo(string pCodigo)
        {
            Codigo = pCodigo;
        }
        public ObjetosInfo(string pCodigo
                         , string pNome
                         , string pTipo
                         , bool pCrav
                         , string pCanal)
        {
            Codigo = pCodigo;
            Nome = pNome;
            Tipo = pTipo;
            Crav = pCrav;
            Canal = pCanal;
        }
        public string Codigo { get; set; }
        public string Nome { get; set; }
        public string Tipo { get; set; }
        public bool Crav { get; set; }
        public string Canal { get; set; }
    }
}