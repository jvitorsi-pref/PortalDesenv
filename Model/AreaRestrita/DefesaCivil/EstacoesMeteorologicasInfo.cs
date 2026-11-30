namespace PortalSiga.Model.AreaRestrita.DefesaCivil
{
    public class EstacoesMeteorologicasInfo
    {

        public EstacoesMeteorologicasInfo()
        {

        }
        public EstacoesMeteorologicasInfo(string pId
                                       , string pNomEquipamento
                                       , string pNomLocalizacao
                                       , string pLinkAcesso
                                       , string pCodSetor
                                       , string pCodQuadra
                                       , string pCodLote
                                       , string pCodLogradouro
                                       , string pNomLogradouro
                                       , string pNumLogradouro
                                       , string pCodBairro
                                       , string pIdTipo
                                       , string pDscLatitude
                                       , string pDscLongitude
                                       , string pDscMedida
                                       , string pTpoGeometria)
        {
            Id = pId;
            NomEquipamento = pNomEquipamento;
            NomLocalizacao = pNomLocalizacao;
            LinkAcesso = pLinkAcesso;
            CodSetor = pCodSetor;
            CodQuadra = pCodQuadra;
            CodLote = pCodLote;
            CodLogradouro = pCodLogradouro;
            NomLogradouro = pNomLogradouro;
            NumLogradouro = pNumLogradouro;
            CodBairro = pCodBairro;
            IdTipo = pIdTipo;
            DscLatitude = pDscLatitude;
            DscLongitude = pDscLongitude;
            DscMedida = pDscMedida;
            TpoGeometria = pTpoGeometria;
        }

        public string Id { get; set; }
        public string NomEquipamento { get; set; }
        public string NomLocalizacao { get; set; }
        public string LinkAcesso { get; set; }
        public string CodSetor { get; set; }
        public string CodQuadra { get; set; }
        public string CodLote { get; set; }
        public string CodLogradouro { get; set; }
        public string NomLogradouro { get; set; }
        public string NumLogradouro { get; set; }
        public string CodBairro { get; set; }
        public string IdTipo { get; set; }
        public string DscLatitude { get; set; }
        public string DscLongitude { get; set; }
        public string DscMedida { get; set; }
        public string TpoGeometria { get; set; }
    }
}
