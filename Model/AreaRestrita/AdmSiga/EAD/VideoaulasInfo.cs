namespace PortalSiga.Model.AreaRestrita.AdmSiga.EAD
{
    public class VideoaulasInfo
    {
        public VideoaulasInfo()
        {
        }

        public VideoaulasInfo(string pId
                            , string pDscNome
                            , string pDscDescricao
                            , string pDscArqVideo
                            , string pIndTipo)

        {
            Id = pId;
            DscNome = pDscNome;
            DscDescricao = pDscDescricao;
            DscArqVideo = pDscArqVideo;
            IndTipo = pIndTipo;
        }
        public string Id { get; set; }
        public string DscNome { get; set; }
        public string DscDescricao { get; set; }
        public string DscArqVideo { get; set; }
        public string IndTipo { get; set; }
    }
}