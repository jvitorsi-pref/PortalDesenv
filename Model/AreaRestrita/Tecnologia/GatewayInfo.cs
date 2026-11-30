
namespace PortalSiga.Model.AreaRestrita.Tecnologia
{
    public class GatewayInfo
    {
        public GatewayInfo()
        {
        }
        public GatewayInfo(string pID
                         , string pCodGateway
                         , string pLatitude
                         , string pLongitude
                         , string pCodLog1
                         , string pCodLog2
                         , string pNomLog1
                         , string pNomLog2
                         , string pNumLog1
                         , string pCodBairro
                         , string pTpoGeometria)
        {
            ID = pID;
            CodGateway = pCodGateway;
            Latitude = pLatitude;
            Longitude = pLongitude;
            CodLog1 = pCodLog1;
            CodLog2 = pCodLog2;
            NomLog1 = pNomLog1;
            NomLog2 = pNomLog2;
            NumLog1 = pNumLog1;
            CodBairro = pCodBairro;
            TpoGeometria = pTpoGeometria;
        }
        public string ID { get; set; }
        public string CodGateway { get; set; }
        public string Latitude { get; set; }
        public string Longitude { get; set; }
        public string CodLog1 { get; set; }
        public string CodLog2 { get; set; }
        public string NomLog1 { get; set; }
        public string NomLog2 { get; set; }
        public string NumLog1 { get; set; }
        public string CodBairro { get; set; }
        public string TpoGeometria { get; set; }
    }
}