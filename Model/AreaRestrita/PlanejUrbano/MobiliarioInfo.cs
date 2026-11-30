namespace PortalSiga.Model.AreaRestrita.PlanejUrbano
{
    public class MobiliarioInfo
    {
        public MobiliarioInfo()
        {

        }

        public MobiliarioInfo(string pId
                              , string pNomPonto
                              , string pNumCMC
                              , string pDscLogradouro
                              , string pCodBairro
                              , string pCodLogradouro
                              , string pNumLogradouro
                              , string pDscLatitude
                              , string pDscLongitude
                              , string pTpoGeometria)
        {
            Id = pId;
            NomPonto = pNomPonto;
            NumCMC = pNumCMC;
            CodBairro = pCodBairro;
            CodLogradouro = pCodLogradouro;
            NomLogradouro = pDscLogradouro;
            NumLogradouro = pNumLogradouro;
            DscLatitude = pDscLatitude;
            DscLongitude = pDscLongitude;
            TpoGeometria = pTpoGeometria;

        }

        public string Id { get; set; }
        public string NomPonto { get; set; }
        public string NumCMC { get; set; }
        public string CodBairro { get; set; }
        public string CodLogradouro { get; set; }
        public string NomLogradouro { get; set; }
        public string NumLogradouro { get; set; }
        public string DscLatitude { get; set; }
        public string DscLongitude { get; set; }
        public string TpoGeometria { get; set; }
    }
}