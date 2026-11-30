namespace PortalSiga.Model.AreaRestrita.Seguranca
{
    public class CamerasMonitInfo
    {
        public CamerasMonitInfo()
        {
        }
        public CamerasMonitInfo(string pID
                              , string pNomCamera
                              , string pDscResponsavel
                              , string pDscLocal
                              , string pDscEndereco
                              , string pLatitude
                              , string pLongitude
                              , string pCodLog1
                              , string pNomLog1
                              , string pCodLog2
                              , string pNomLog2
                              , string pNumLog1
                              , string pNomBairro
                              , string pCodBairro
                              , string pDscUrlCamera
                              , string pIndOnline
                              , string pIndInternet
                              , string pTipoGeometria)
        {
            ID = pID;
            NomCamera = pNomCamera;
            DscResponsavel = pDscResponsavel;
            DscLocal = pDscLocal;
            DscEndereco = pDscEndereco;
            Latitude = pLatitude;
            Longitude = pLongitude;
            CodLog1 = pCodLog1;
            NomLog1 = pNomLog1;
            CodLog2 = pCodLog2;
            NomLog2 = pNomLog2;
            NumLog1 = pNumLog1;
            NomBairro = pNomBairro;
            CodBairro = pCodBairro;
            DscUrlCamera = pDscUrlCamera;
            IndOnline = pIndOnline;
            IndInternet = pIndInternet;
            TipoGeometria = pTipoGeometria;
        }
        public string ID { get; set; }
        public string NomCamera { get; set; }
        public string DscResponsavel { get; set; }
        public string DscLocal { get; set; }
        public string DscEndereco { get; set; }
        public string Latitude { get; set; }
        public string Longitude { get; set; }
        public string CodLog1 { get; set; }
        public string NomLog1 { get; set; }
        public string CodLog2 { get; set; }
        public string NomLog2 { get; set; }
        public string NumLog1 { get; set; }
        public string NomBairro { get; set; }
        public string CodBairro { get; set; }
        public string DscUrlCamera { get; set; }
        public string IndOnline { get; set; }
        public string IndInternet { get; set; }
        public string TipoGeometria { get; set; }

    }
}