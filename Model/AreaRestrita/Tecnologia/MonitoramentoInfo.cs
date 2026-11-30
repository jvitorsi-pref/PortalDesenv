namespace PortalSiga.Model.AreaRestrita.Tecnologia
{
    public class MonitoramentoInfo
    {
        public MonitoramentoInfo()
        {
        }
        public MonitoramentoInfo(string pID
                              , string pCodCamera
                              , string pDscLocal
                              , string pIndTipoCamera
                              , string pDscEndereco
                              , string pLatitude
                              , string pLongitude
                              , string pCodLog1
                              , string pNomLog1
                              , string pCodLog2
                              , string pNomLog2
                              , string pNumLog1
                              , string pCodBairro
                              , string pDscUrlCamera
                              , string pIndAtivo
                              , string pTipoGeometria)
        {
            ID = pID;
            CodCamera = pCodCamera;
            DscLocal = pDscLocal;
            IndTipoCamera = pIndTipoCamera;
            DscEndereco = pDscEndereco;
            Latitude = pLatitude;
            Longitude = pLongitude;
            CodLog1 = pCodLog1;
            NomLog1 = pNomLog1;
            CodLog2 = pCodLog2;
            NomLog2 = pNomLog2;
            NumLog1 = pNumLog1;
            CodBairro = pCodBairro;
            DscUrlCamera = pDscUrlCamera;
            IndAtivo = pIndAtivo;
            TipoGeometria = pTipoGeometria;
        }
        public string ID { get; set; }
        public string CodCamera { get; set; }
        public string DscLocal { get; set; }
        public string IndTipoCamera { get; set; }
        public string DscEndereco { get; set; }
        public string Latitude { get; set; }
        public string Longitude { get; set; }
        public string CodLog1 { get; set; }
        public string NomLog1 { get; set; }
        public string CodLog2 { get; set; }
        public string NomLog2 { get; set; }
        public string NumLog1 { get; set; }
        public string CodBairro { get; set; }
        public string DscUrlCamera { get; set; }
        public string IndAtivo { get; set; }
        public string TipoGeometria { get; set; }


    }
}