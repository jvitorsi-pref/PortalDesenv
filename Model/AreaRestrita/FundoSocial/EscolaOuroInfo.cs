namespace PortalSiga.Model.AreaRestrita.FundoSocial
{
    public class EscolaOuroInfo
    {
        public EscolaOuroInfo()
        {
        }
        public EscolaOuroInfo(
             string pId
            ,string pDscLocal
            ,string pNumTelefone
            ,string pDscEmail
            ,string pDscInformacoes
            ,string pCodLogradouro
            ,string pNomLogradouro
            ,string pNumLogradouro
            ,string pCodBairro
            ,string pLatitude
            ,string pLongitude
            ,string pIndAtivo
            ,string pCepDigital
            ,string pTipoGeometria)
        {
            Id = pId;
            DscLocal = pDscLocal;
            NumTelefone = pNumTelefone;
            DscEmail = pDscEmail;
            DscInformacoes = pDscInformacoes;
            CodLogradouro = pCodLogradouro;
            NomLogradouro = pNomLogradouro;
            NumLogradouro = pNumLogradouro;
            CodBairro = pCodBairro;
            Latitude = pLatitude;
            Longitude = pLongitude;
            IndAtivo = pIndAtivo;
            CepDigital = pCepDigital;
            TipoGeometria = pTipoGeometria;
        }
        public string Id { get; set; }
        public string DscLocal { get; set; }
        public string NumTelefone { get; set; }
        public string DscEmail { get; set; }
        public string DscInformacoes { get; set; }
        public string CodLogradouro { get; set; }
        public string NomLogradouro { get; set; }
        public string NumLogradouro { get; set; }
        public string CodBairro { get; set; }
        public string Latitude { get; set; }
        public string Longitude { get; set; }
        public string TipoGeometria { get; set; }
        public string IndAtivo { get; set; }
        public string CepDigital { get; set; }
    }
}