namespace PortalSiga.Model.AreaRestrita.ControleAcesso
{
    public class CanalInfo
    {
        public CanalInfo()
        {
        }
        public CanalInfo(string pCodigo
                       , string pDescricao)

        {
            Codigo = pCodigo;
            Descricao = pDescricao;
        }
        public string Codigo { get; set; }
        public string Descricao { get; set; }
    }
}