using System;

namespace PortalSiga.Model.AreaRestrita.PlanejUrbano
{
    public class DicSiteInfo
    {
        public DicSiteInfo()
        {
        }
        public DicSiteInfo(string pID
                            , string pDscSobre
                            , string pDscProjeto)

        {
            Id = Convert.ToInt32(pID);
            DscSobre = pDscSobre;
            DscProjeto = pDscProjeto;
        }
        public int Id { get; set; }
        public string DscSobre { get; set; }
        public string DscProjeto { get; set; }
    }
}