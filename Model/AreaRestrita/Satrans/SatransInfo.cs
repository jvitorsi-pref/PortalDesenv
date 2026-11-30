namespace PortalSiga.Model.AreaRestrita.Satrans
{
    public class SatransInfo
    {
        public SatransInfo()
        {
        }
        public SatransInfo(string pNomPonto
                          , string pNumLinhas
                          , string pId
                          , string pCodLogradouro
                          , string pNumLogradouro
                          , string pNomLogradouro
                          , string pNumPonto
                          , string pTpoModelo
                          , string pNumLinhasIntermunic
                          , string pLatitude
                          , string pLongitude
                          , string pTipoGeometria)

        {
            NomPonto = pNomPonto;
            NumLinhas = pNumLinhas;
            Id = pId;
            CodLogradouro = pCodLogradouro;
            NumLogradouro = pNumLogradouro;
            NomLogradouro = pNomLogradouro;
            NumPonto = pNumPonto;
            TpoModelo = pTpoModelo;
            NumLinhasIntermunic = pNumLinhasIntermunic;
            Latitude = pLatitude;
            Longitude = pLongitude;
            TipoGeometria = pTipoGeometria;
        }
        public string NomPonto { get; set; }
        public string NumLinhas { get; set; }
        public string Id { get; set; }
        public string CodLogradouro { get; set; }
        public string NumLogradouro { get; set; }
        public string NomLogradouro { get; set; }
        public string NumPonto { get; set; }
        public string TpoModelo { get; set; }
        public string NumLinhasIntermunic { get; set; }
        public string Latitude { get; set; }
        public string Longitude { get; set; }
        public string TipoGeometria { get; set; }
    }
}