using System;

namespace PortalSiga.Model.AreaRestrita.PlanejUrbano
{
    public class DicSiteImgInfo
    {
        public DicSiteImgInfo()
        {
        }
        public DicSiteImgInfo(string pID
                            , string pDscURL
                            , string pIndDisponivel
                            , string pNomImg)

        {
            Id = Convert.ToInt32(pID);
            DscURL = pDscURL;
            IndDisponivel = pIndDisponivel;
            NomImg = pNomImg;
        }
        public int Id { get; set; }
        public string DscURL { get; set; }
        public string IndDisponivel { get; set; }
        public string NomImg { get; set; }
    }
}