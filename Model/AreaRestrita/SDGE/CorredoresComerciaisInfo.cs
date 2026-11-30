namespace PortalSiga.Model.AreaRestrita.SDGE
{
    public class CorredoresComerciaisInfo
    {
        public CorredoresComerciaisInfo()
        {
        }
        public CorredoresComerciaisInfo(string pId
                                      , string pNomComercio
                                      , string pDscEndereco
                                      , string pDscEdificacao
                                      , string pDscAtividade
                                      , string pDscSegmento
                                      , string pDscSegmentoGeral
                                      , string pNomResponsavel
                                      , string pDscTelefone
                                      , string pDscEmail
                                      , string pIdCorredor
                                      , string pCodLogradouro
                                      , string pNomLogradouro
                                      , string pNumLogradouro
                                      , string pLatitude
                                      , string pLongitude
                                      , string pTipoGeometria)

        {
            Id = pId;
            NomComercio = pNomComercio;
            DscEndereco = pDscEndereco;
            DscEdificacao = pDscEdificacao;
            DscAtividade = pDscAtividade;
            DscSegmento = pDscSegmento;
            DscSegmentoGeral = pDscSegmentoGeral;
            NomResponsavel = pNomResponsavel;
            DscTelefone = pDscTelefone;
            DscEmail = pDscEmail;
            IdCorredor = pIdCorredor;
            CodLogradouro = pCodLogradouro;
            NomLogradouro = pNomLogradouro;
            NumLogradouro = pNumLogradouro;
            Latitude = pLatitude;
            Longitude = pLongitude;
            TipoGeometria = pTipoGeometria;
        }
        public string Id { get; set; }
        public string NomComercio { get; set; }
        public string DscEndereco { get; set; }
        public string DscEdificacao { get; set; }
        public string DscAtividade { get; set; }
        public string DscSegmento { get; set; }
        public string DscSegmentoGeral { get; set; }
        public string NomResponsavel { get; set; }
        public string DscTelefone { get; set; }
        public string DscEmail { get; set; }
        public string IdCorredor { get; set; }
        public string CodLogradouro { get; set; }
        public string NomLogradouro { get; set; }
        public string NumLogradouro { get; set; }
        public string Latitude { get; set; }
        public string Longitude { get; set; }
        public string TipoGeometria { get; set; }
    }
}