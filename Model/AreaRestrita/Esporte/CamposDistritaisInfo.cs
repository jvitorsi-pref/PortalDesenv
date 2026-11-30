namespace PortalSiga.Model.AreaRestrita.Esporte
{
    public class CamposDistritaisInfo
    {
        public CamposDistritaisInfo()
        {

        }

        public CamposDistritaisInfo(string pId
                         , string pObservacao
                         , string pNomEquipamento
                         , string pNomLogradouro
                         , string pCodLogradouro
                         , string pNumLogradouro
                         , string pCodBairro
                         , string pCodSetor
                         , string pCodQuadra
                         , string pCodLote
                         , string pDscLatitude
                         , string pDscLongitude
                         , string pTpoGeometria
                         , string pIdDominio)
        {
            Id = pId;
            Observacao = pObservacao;
            NomEquipamento = pNomEquipamento;
            NomLogradouro = pNomLogradouro;
            CodLogradouro = pCodLogradouro;
            NumLogradouro = pNumLogradouro;
            CodBairro = pCodBairro;
            CodSetor = pCodSetor;
            CodQuadra = pCodQuadra;
            CodLote = pCodLote;
            DscLatitude = pDscLatitude;
            DscLongitude = pDscLongitude;
            TpoGeometria = pTpoGeometria;
            IdDominio = pIdDominio;
        }

        public string Id { get; set; }
        public string Observacao { get; set; }
        public string NomEquipamento { get; set; }
        public string NomLogradouro { get; set; }
        public string CodLogradouro { get; set; }
        public string NumLogradouro { get; set; }
        public string CodBairro { get; set; }
        public string CodSetor { get; set; }
        public string CodQuadra { get; set; }
        public string CodLote { get; set; }
        public string DscLatitude { get; set; }
        public string DscLongitude { get; set; }
        public string TpoGeometria { get; set; }
        public string IdDominio { get; set; }
    }
}