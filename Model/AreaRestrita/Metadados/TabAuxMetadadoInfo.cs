namespace PortalSiga.Model.AreaRestrita.Metadados
{
    public class TabAuxMetadadoInfo
    {
        public TabAuxMetadadoInfo()
        {
        }

        public TabAuxMetadadoInfo( string pId
                                  ,string pCampo
                                  ,string pSegundoCampo)
        {
            Id = pId;
            Campo = pCampo;
            SegundoCampo = pSegundoCampo;
        }

        public string Id { get; set; }
        public string Campo { get; set; }
        public string SegundoCampo { get; set; }
    }
}