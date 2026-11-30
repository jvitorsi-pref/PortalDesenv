namespace PortalSiga.Model.AreaRestrita.Conselhos
{
    public class ConselhoInfo
    {
        public ConselhoInfo()
        {
        }
        public ConselhoInfo(string pID
                                , string pDscEndereco
                                , string pNomBairro
                                , string pNomEquipamento
                                , string pNumTelefone
                                , string pDscEmail
                                , string pDscFuncionamento
                                , string pDscBairrosAbrange
                                , string pDscLinkImagem
                                , string pCodSetor
                                , string pCodquadra
                                , string pCodLote
                                , string pIndInternet
                                , string pCodBairro
                                , string pCodLogradouro
                                , string pNomLog
                                , string pNumLogradouro
                                , string pDscLatitude
                                , string pDscLongitude
                                , string pDscAtendimento
                                , string pTpoGeometria)

        {
            ID = pID;
            DscEndereco = pDscEndereco;
            NomBairro = pNomBairro;
            NomEquipamento = pNomEquipamento;
            NumTelefone = pNumTelefone;
            DscEmail = pDscEmail;
            DscFuncionamento = pDscFuncionamento;
            DscBairrosAbrange = pDscBairrosAbrange;
            DscLinkImagem = pDscLinkImagem;
            CodSetor = pCodSetor;
            Codquadra = pCodquadra;
            CodLote = pCodLote;
            IndInternet = pIndInternet;
            CodBairro = pCodBairro;
            CodLogradouro = pCodLogradouro;
            NomLog = pNomLog;
            NumLogradouro = pNumLogradouro;
            DscLatitude = pDscLatitude;
            DscLongitude = pDscLongitude;
            DscAtendimento = pDscAtendimento;
            TpoGeometria = pTpoGeometria;

        }
        public string ID { get; set; }
        public string DscEndereco { get; set; }
        public string NomBairro { get; set; }
        public string NomEquipamento { get; set; }
        public string NumTelefone { get; set; }
        public string DscEmail { get; set; }
        public string DscFuncionamento { get; set; }
        public string DscBairrosAbrange { get; set; }
        public string DscLinkImagem { get; set; }
        public string CodSetor { get; set; }
        public string Codquadra { get; set; }
        public string CodLote { get; set; }
        public string IndInternet { get; set; }
        public string CodBairro { get; set; }
        public string CodLogradouro { get; set; }
        public string NomLog { get; set; }
        public string NumLogradouro { get; set; }
        public string DscLatitude { get; set; }
        public string DscLongitude { get; set; }
        public string DscAtendimento { get; set; }
        public string TpoGeometria { get; set; }

    }
}