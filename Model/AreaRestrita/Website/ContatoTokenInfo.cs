namespace PortalSiga.Model.AreaRestrita.Website
{
    public class ContatoTokenInfo
    {
        public ContatoTokenInfo()
        {
        }
        public ContatoTokenInfo(string pDscEmail
                              , string pCodToken)

        {
            DscEmail = pDscEmail;
            CodToken = pCodToken;

        }
        public string DscEmail { get; set; }
        public string CodToken { get; set; }
    }
}