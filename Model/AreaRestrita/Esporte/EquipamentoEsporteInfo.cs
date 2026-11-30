namespace PortalSiga.Model.AreaRestrita.Esporte
{
    public class EquipamentoEsporteInfo
    {
        public EquipamentoEsporteInfo()
        {
        }
        public EquipamentoEsporteInfo(string pID
                                , string pDscNomEquipamento
                                , string pDominio
                                , string pNomLog
                                , string pCodLog
                                , string pNumLogradouro
                                , string pBairro
                                , string pNumTelefone
                                , string pDscEmail
                                , string pCodSetor
                                , string pCodQuadra
                                , string pCodLote
                                , string pDscLatitude
                                , string pDscLongitude
                                , string pTpoGeometria)

        {
            ID = pID;
            DscNomEquipamento = pDscNomEquipamento;
            IDDominio = pDominio;
            NomLog = pNomLog;
            CodLog = pCodLog;
            NumLogradouro = pNumLogradouro;
            CodBairro = pBairro;
            NumTelefone = pNumTelefone;
            DscEmail = pDscEmail;
            CodSetor = pCodSetor;
            CodQuadra = pCodQuadra;
            CodLote = pCodLote;
            DscLatitude = pDscLatitude;
            DscLongitude = pDscLongitude;
            TpoGeometria = pTpoGeometria;

        }
        public string ID { get; set; }
        public string DscNomEquipamento { get; set; }
        public string IDDominio { get; set; }
        public string NomLog { get; set; }
        public string CodLog { get; set; }
        public string NumLogradouro { get; set; }
        public string CodBairro { get; set; }
        public string NumTelefone { get; set; }
        public string DscEmail { get; set; }
        public string CodSetor { get; set; }
        public string CodQuadra { get; set; }
        public string CodLote { get; set; }
        public string DscLatitude { get; set; }
        public string DscLongitude { get; set; }
        public string TpoGeometria { get; set; }
    }
}