namespace PortalSiga.Model.AreaRestrita.SDGE
{
    public class MarcasAssociadasInfo
    {
        public MarcasAssociadasInfo()
        {

        }
        public MarcasAssociadasInfo(string pId
                                   , string pTpoUnidade
                                   , string pIndSituacao
                                   , string pNumCEP
                                   , string pNumCNPJCPF
                                   , string pCodLogradouro
                                   , string pNomLogradouro
                                   , string pNumLogradouro
                                   , string pCodBairro
                                   , string pNomMarca
                                   , string pLatitude
                                   , string pLongitude
                                   , string pTpoGeometria)
        {
            Id = pId;
            TpoUnidade = pTpoUnidade;
            IndSituacao = pIndSituacao;
            NumCEP = pNumCEP;
            NumCNPJCPF = pNumCNPJCPF;
            CodLogradouro = pCodLogradouro;
            NomLogradouro = pNomLogradouro;
            NumLogradouro = pNumLogradouro;
            CodBairro = pCodBairro;
            NomMarca = pNomMarca;
            Latitude = pLatitude;
            Longitude = pLongitude;
            TpoGeometria = pTpoGeometria;

        }
        public string Id { get; set; }
        public string TpoUnidade { get; set; }
        public string IndSituacao { get; set; }
        public string NumCEP { get; set; }
        public string NumCNPJCPF { get; set; }
        public string CodLogradouro { get; set; }
        public string NomLogradouro { get; set; }
        public string NumLogradouro { get; set; }
        public string CodBairro { get; set; }
        public string NomMarca { get; set; }
        public string Latitude { get; set; }
        public string Longitude { get; set; }
        public string TpoGeometria { get; set; }
    }
}