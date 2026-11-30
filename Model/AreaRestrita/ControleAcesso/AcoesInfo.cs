namespace PortalSiga.Model.AreaRestrita.ControleAcesso
{
    public class AcoesInfo
    {
        public AcoesInfo()
        {
        }
        public AcoesInfo(string pCodigo)
        {
            Codigo = pCodigo;
        }
        public AcoesInfo(string pCodigo
                       , string pNome
                       , bool pNotificacao
                       , string pAstoMail
                       , string pContMail
                       , int? pStatus
                       , int? pObjeto
                       , string pDisplay
                       , string pLink
                       , string pTipo
                       , int? pOrdemMen
                       , string pImagemMen)
        {
            Codigo = pCodigo;
            Nome = pNome;
            Notificacao = pNotificacao;
            AstoMail = pAstoMail;
            ContMail = pContMail;
            Status = pStatus;
            Objeto = pObjeto;
            Display = pDisplay;
            Link = pLink;
            Tipo = pTipo;
            OrdemMen = pOrdemMen;
            ImagemMen = pImagemMen;
        }
        public string Codigo { get; set; }
        public string Nome { get; set; }
        public bool Notificacao { get; set; }
        public string AstoMail { get; set; }
        public string ContMail { get; set; }
        public int? Status { get; set; }
        public int? Objeto { get; set; }
        public string Display { get; set; }
        public string Link { get; set; }
        public string Tipo { get; set; }
        public int? OrdemMen { get; set; }
        public string ImagemMen { get; set; }
    }
}