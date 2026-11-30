namespace PortalSiga.Model.AreaRestrita.ControleAcesso
{
    public class GrupoCanalInfo
    {
        public GrupoCanalInfo()
        {
        }
        public GrupoCanalInfo(string pGrupo
                             , string pCanal)
        {
            Grupo = pGrupo;
            Canal = pCanal;
        }
        public string Grupo { get; set; }
        public string Canal { get; set; }
        public ObjetosInfo[] Objetos { get; set; }
        public AcoesInfo[] Acoes { get; set; }
    }
}