namespace PortalSiga.Model.AreaRestrita.Esporte
{
    public class AtvEquipeRendimentoInfo
    {
        public AtvEquipeRendimentoInfo()
        {
        }
        public AtvEquipeRendimentoInfo(string pID
                                , string pIDModalidade
                                , string pDscLocal
                                , string pNomLog
                                , string pCodLog
                                , string pNumLogradouro
                                , string pBairro
                                , string pDscLatitude
                                , string pDscLongitude
                                , string pTpoGeometria)

        {
            ID = pID;
            IDModalidade = pIDModalidade;
            DscLocal = pDscLocal;
            NomLog = pNomLog;
            CodLog = pCodLog;
            NumLogradouro = pNumLogradouro;
            CodBairro = pBairro;
            DscLatitude = pDscLatitude;
            DscLongitude = pDscLongitude;
            TpoGeometria = pTpoGeometria;

        }
        public string ID { get; set; }
        public string IDModalidade { get; set; }
        public string DscLocal { get; set; }
        public string NomLog { get; set; }
        public string CodLog { get; set; }
        public string NumLogradouro { get; set; }
        public string CodBairro { get; set; }
        public string DscLatitude { get; set; }
        public string DscLongitude { get; set; }
        public string TpoGeometria { get; set; }
    }
}