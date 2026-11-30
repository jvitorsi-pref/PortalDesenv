namespace PortalSiga.Model.AreaRestrita.Website
{
    public class ContatoEmailInfo
    {
        public ContatoEmailInfo()
        {
        }
        public ContatoEmailInfo(string pDscNome
                              , string pDscEmail)

        {
            DscNome = pDscNome;
            DscEmail = pDscEmail;

        }
        public string DscNome { get; set; }
        public string DscEmail { get; set; }
    }
}