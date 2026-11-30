namespace PortalSiga.Model.AreaRestrita.AssistenciaSocial
{
    public class EquipamentosInfo
    {
        public EquipamentosInfo()
        {
        }
        public EquipamentosInfo(string pId
                          , string pNomEquipamento
                          , string pNumTelefone
                          , string pDscEmail
                          , string pDscFuncionamento
                          , string pDscBairrosAbrange
                          , string pDscLinkImagem
                          , string pCodSetor
                          , string pCodQuadra
                          , string pCodLote
                          , string pIndAtivo
                          , string pCodBairro
                          , string pCodLogradouro
                          , string pNomLogradouro
                          , string pNumLogradouro
                          , string pLatitude
                          , string pLongitude
                          , string pTipoGeometria)

        {
            Id = pId;
            NomEquipamento = pNomEquipamento;
            NumTelefone = pNumTelefone;
            DscEmail = pDscEmail;
            DscFuncionamento = pDscFuncionamento;
            DscBairrosAbrange = pDscBairrosAbrange;
            DscLinkImagem = pDscLinkImagem;
            CodSetor = pCodSetor;
            CodQuadra = pCodQuadra;
            CodLote = pCodLote;
            IndAtivo = pIndAtivo;
            CodBairro = pCodBairro;
            CodLogradouro = pCodLogradouro;
            NomLogradouro = pNomLogradouro;
            NumLogradouro = pNumLogradouro;
            Latitude = pLatitude;
            Longitude = pLongitude;
            TipoGeometria = pTipoGeometria;
        }
        public string Id { get; set; }
        public string NomEquipamento { get; set; }
        public string NumTelefone { get; set; }
        public string DscEmail { get; set; }
        public string DscFuncionamento { get; set; }
        public string DscBairrosAbrange { get; set; }
        public string DscLinkImagem { get; set; }
        public string CodSetor { get; set; }
        public string CodQuadra { get; set; }
        public string CodLote { get; set; }
        public string IndAtivo { get; set; }
        public string CodBairro { get; set; }
        public string CodLogradouro { get; set; }
        public string NomLogradouro { get; set; }
        public string NumLogradouro { get; set; }
        public string Latitude { get; set; }
        public string Longitude { get; set; }
        public string TipoGeometria { get; set; }
    }
}