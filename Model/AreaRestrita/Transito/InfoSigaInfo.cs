namespace PortalSiga.Model.AreaRestrita.Transito
{
    public class InfoSigaInfo
    {
        public InfoSigaInfo()
        {
        }
        public InfoSigaInfo(string P_NUM_DELEGACIA,
                            string P_NUM_BO_RDO,
                            string P_ANO_BO_RDO,
                            string P_DTA_OBITO,
                            string P_DTA_ACIDENTE,
                            string P_DIA_SEMANA,
                            string P_HORA_ACIDENTE,
                            string P_DSC_LOGRADOURO,
                            string P_NUM_KM,
                            string P_LATITUDE,
                            string P_LONGITUDE,
                            string P_TPO_VEICULO_VITIMA,
                            string P_TPO_VITIMA,
                            string P_DSC_LOCAL_OBITO,
                            string P_TPO_ACIDENTE,
                            string P_SUBTPO_ACIDENTE,
                            string P_DSC_SEXO,
                            string P_DSC_FAIXA_ETARIA,
                            string P_NUM_IDADE,
                            string P_OUTRO_VEICULO_ENVOLVIDO,
                            string P_TEMPO_ACIDENTE_OBITO)
        {
            NUM_DELEGACIA = P_NUM_DELEGACIA;
            NUM_BO_RDO = P_NUM_BO_RDO;
            ANO_BO_RDO = P_ANO_BO_RDO;
            DTA_OBITO = P_DTA_OBITO;
            DTA_ACIDENTE = P_DTA_ACIDENTE;
            DIA_SEMANA = P_DIA_SEMANA;
            HORA_ACIDENTE = P_HORA_ACIDENTE;
            DSC_LOGRADOURO = P_DSC_LOGRADOURO;
            NUM_KM = P_NUM_KM;
            LATITUDE = P_LATITUDE;
            LONGITUDE = P_LONGITUDE;
            TPO_VEICULO_VITIMA = P_TPO_VEICULO_VITIMA;
            TPO_VITIMA = P_TPO_VITIMA;
            DSC_LOCAL_OBITO = P_DSC_LOCAL_OBITO;
            TPO_ACIDENTE = P_TPO_ACIDENTE;
            SUBTPO_ACIDENTE = P_SUBTPO_ACIDENTE;
            DSC_SEXO = P_DSC_SEXO;
            DSC_FAIXA_ETARIA = P_DSC_FAIXA_ETARIA;
            NUM_IDADE = P_NUM_IDADE;
            OUTRO_VEICULO_ENVOLVIDO = P_OUTRO_VEICULO_ENVOLVIDO;
            TEMPO_ACIDENTE_OBITO = P_TEMPO_ACIDENTE_OBITO;
        }
        public string NUM_DELEGACIA { get; set; }
        public string NUM_BO_RDO { get; set; }
        public string ANO_BO_RDO { get; set; }
        public string DTA_OBITO { get; set; }
        public string DTA_ACIDENTE { get; set; }
        public string DIA_SEMANA { get; set; }
        public string HORA_ACIDENTE { get; set; }
        public string DSC_LOGRADOURO { get; set; }
        public string NUM_KM { get; set; }
        public string LATITUDE { get; set; }
        public string LONGITUDE { get; set; }
        public string TPO_VEICULO_VITIMA { get; set; }
        public string TPO_VITIMA { get; set; }
        public string DSC_LOCAL_OBITO { get; set; }
        public string TPO_ACIDENTE { get; set; }
        public string SUBTPO_ACIDENTE { get; set; }
        public string DSC_SEXO { get; set; }
        public string DSC_FAIXA_ETARIA { get; set; }
        public string NUM_IDADE { get; set; }
        public string OUTRO_VEICULO_ENVOLVIDO { get; set; }
        public string TEMPO_ACIDENTE_OBITO { get; set; }
    }
}