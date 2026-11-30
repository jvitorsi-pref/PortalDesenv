namespace PortalSiga.Model.AreaRestrita.Esporte
{
    public class AtvFormacaoEsportivaInfo
    {
        public AtvFormacaoEsportivaInfo()
        {
        }
        public AtvFormacaoEsportivaInfo(string pID
                                        , string pIDModalidade
                                        , string pDscLocal
                                        , string pDominio
                                        , string pNomLog
                                        , string pCodLog
                                        , string pNumLogradouro
                                        , string pBairro
                                        , string pNumTelefone
                                        , string pDscEmail
                                        , string pDscInformacao
                                        , string pDscLatitude
                                        , string pDscLongitude
                                        , string pTpoGeometria)

        {
            ID = pID;
            IDModalidade = pIDModalidade;
            DscLocal = pDscLocal;
            IDDominio = pDominio;
            CodLog = pCodLog;
            NomLog = pNomLog;
            NumLogradouro = pNumLogradouro;
            CodBairro = pBairro;
            NumTelefone = pNumTelefone;
            DscEmail = pDscEmail;
            DscInformacao = pDscInformacao;
            DscLatitude = pDscLatitude;
            DscLongitude = pDscLongitude;
            TpoGeometria = pTpoGeometria;

        }
        public string ID { get; set; }
        public string IDModalidade { get; set; }
        public string DscLocal { get; set; }
        public string IDDominio { get; set; }
        public string NomLog { get; set; }
        public string CodLog { get; set; }
        public string NumLogradouro { get; set; }
        public string CodBairro { get; set; }
        public string NumTelefone { get; set; }
        public string DscEmail { get; set; }
        public string DscInformacao { get; set; }
        public string DscLatitude { get; set; }
        public string DscLongitude { get; set; }
        public string TpoGeometria { get; set; }

    }
}