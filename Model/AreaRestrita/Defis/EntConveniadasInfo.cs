namespace PortalSiga.Model.AreaRestrita.Defis
{
    public class EntConveniadasInfo
    {
        public EntConveniadasInfo()
        {

        }

        public EntConveniadasInfo(string pId
                                  , string pNomEntidade
                                  , string pNumTelefone
                                  , string pDscEmail
                                  , string pDscSite
                                  , string pDscEndereco
                                  , string pCodSetor
                                  , string pCodQuadra
                                  , string pCodLote
                                  , string pCodBairro
                                  , string pCodLogradouro
                                  , string pNomLogradouro
                                  , string pNumLogradouro
                                  , string pDscLatitude
                                  , string pDscLongitude
                                  , string pTpoGeometria)
        {
            Id = pId;
            NomEntidade = pNomEntidade;
            NumTelefone = pNumTelefone;
            DscEmail = pDscEmail;
            DscSite = pDscSite;
            DscEndereco = pDscEndereco;
            CodSetor = pCodSetor;
            CodQuadra = pCodQuadra;
            CodLote = pCodLote;
            CodBairro = pCodBairro;
            CodLogradouro = pCodLogradouro;
            NomLogradouro = pNomLogradouro;
            NumLogradouro = pNumLogradouro;
            DscLatitude = pDscLatitude;
            DscLongitude = pDscLongitude;
            TpoGeometria = pTpoGeometria;

        }

        public string Id { get; set; }
        public string NomEntidade { get; set; }
        public string NumTelefone { get; set; }
        public string DscEmail { get; set; }
        public string DscSite { get; set; }
        public string DscEndereco { get; set; }
        public string CodSetor { get; set; }
        public string CodQuadra { get; set; }
        public string CodLote { get; set; }
        public string CodBairro { get; set; }
        public string CodLogradouro { get; set; }
        public string NomLogradouro { get; set; }
        public string NumLogradouro { get; set; }
        public string DscLatitude { get; set; }
        public string DscLongitude { get; set; }
        public string TpoGeometria { get; set; }
    }
}