
namespace PortalSiga.Model.AreaRestrita.Tecnologia
{
    public class FluviometroInfo
    {
        public FluviometroInfo()
        {
        }
        public FluviometroInfo(string pID
                              , string pCodFluviometro
                              , string pDscEndereco
                              , string pLatitude
                              , string pLongitude
                              , string pCodLog1
                              , string pNomLog1
                              , string pNumLog1
                              , string pCodLog2
                              , string pNomLog2
                              , string pTipoGeometria)
        {
            ID = pID;
            CodFluviometro = pCodFluviometro;
            DscEndereco = pDscEndereco;
            CodLog1 = pCodLog1;
            NomLog1 = pNomLog1;
            NumLog1 = pNumLog1;
            CodLog2 = pCodLog2;
            NomLog2 = pNomLog2;
            Latitude = pLatitude;
            Longitude = pLongitude;
            TipoGeometria = pTipoGeometria;
        }
        public string ID { get; set; }
        public string CodFluviometro { get; set; }
        public string DscEndereco { get; set; }
        public string CodLog1 { get; set; }
        public string NomLog1 { get; set; }
        public string NumLog1 { get; set; }
        public string CodLog2 { get; set; }
        public string NomLog2 { get; set; }
        public string Latitude { get; set; }
        public string Longitude { get; set; }
        public string TipoGeometria { get; set; }
    }
}