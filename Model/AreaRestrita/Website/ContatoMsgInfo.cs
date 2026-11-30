namespace PortalSiga.Model.AreaRestrita.Website
{
    public class ContatoMsgInfo
    {
        public ContatoMsgInfo()
        {
        }
        public ContatoMsgInfo(string pID
                            , string pDscNome
                            , string pDscEmail
                            , string pNumTelefone
                            , string pDllSobreMsg
                            , string pDscMensagem
                            , string pTpoRemetente)

        {
            ID = pID;
            DscNome = pDscNome;
            DscEmail = pDscEmail;
            NumTelefone = pNumTelefone;
            DllSobreMsg = pDllSobreMsg;
            DscMensagem = pDscMensagem;
            TpoRemetente = pTpoRemetente;

        }
        public string ID { get; set; }
        public string DscNome { get; set; }
        public string DscEmail { get; set; }
        public string NumTelefone { get; set; }
        public string DllSobreMsg { get; set; }
        public string DscMensagem { get; set; }
        public string TpoRemetente { get; set; }
    }
}