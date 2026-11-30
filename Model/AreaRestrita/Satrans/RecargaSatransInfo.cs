namespace PortalSiga.Model.AreaRestrita.Satrans
{
    public class RecargaSatransInfo
    {
        public RecargaSatransInfo()
        {
        }
        public RecargaSatransInfo(string pId
                          , string pNomPonto
                          , string pDscEndereco
                          , string pNumLogradouro
                          , string pDscFuncionamento
                          , string pCodLogradouro
                          , string pCodBairro
                          , string pLatitude
                          , string pLongitude
                          , string pNomLogradouro
                          , string pNomBairro
                          , string pDscComplLograd
                          , string pTipoGeometria)

        {
            Id = pId;
            NomPonto = pNomPonto;
            DscEndereco = pDscEndereco;
            NumLogradouro = pNumLogradouro;
            DscFuncionamento = pDscFuncionamento;
            CodLogradouro = pCodLogradouro;
            CodBairro = pCodBairro;
            Latitude = pLatitude;
            Longitude = pLongitude;
            NomLogradouro = pNomLogradouro;
            NomBairro = pNomBairro;
            DscComplLograd = pDscComplLograd;
            TipoGeometria = pTipoGeometria;
        }
        public string Id { get; set; }
        public string NomPonto { get; set; }
        public string DscEndereco { get; set; }
        public string NumLogradouro { get; set; }
        public string DscFuncionamento { get; set; }
        public string CodLogradouro { get; set; }
        public string CodBairro { get; set; }
        public string Latitude { get; set; }
        public string Longitude { get; set; }
        public string NomLogradouro { get; set; }
        public string NomBairro { get; set; }
        public string DscComplLograd { get; set; }
        public string TipoGeometria { get; set; }
    }
}
