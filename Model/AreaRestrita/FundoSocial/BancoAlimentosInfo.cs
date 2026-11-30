namespace PortalSiga.Model.AreaRestrita.FundoSocial
{
    public class BancoAlimentosInfo
    {
        public string ID { get; set; }
        public string NomBanco { get; set; }
        public string DscBanco { get; set; }
        public string NomLog { get; set; }
        public string CodLog { get; set; }
        public string NumLog { get; set; }
        public string CodBairro { get; set; }
        public string NumTelefone { get; set; }
        public string DscFuncionamento { get; set; }
        public string IndAtivo { get; set; }

        public string DscLatitude { get; set; }
        public string DscLongitude { get; set; }
        public string TpoGeometria { get; set; }
        public string CepDigital { get; set; }

        public BancoAlimentosInfo() { }

        public BancoAlimentosInfo(string pID, string pNomBanco, string pDscBanco, string pNomLog, string pCodLog, string pNumLog, string pCodBairro, string pNumTelefone, string pDscFuncionamento, string pIndAtivo, string pCepDigital, string pDscLatitude = "", string pDscLongitude = "", string pTpoGeometria = "")
        {
            ID = pID;
            NomBanco = pNomBanco;
            DscBanco = pDscBanco;
            NomLog = pNomLog;
            CodLog = pCodLog;
            NumLog = pNumLog;
            CodBairro = pCodBairro;
            NumTelefone = pNumTelefone;
            DscFuncionamento = pDscFuncionamento;
            IndAtivo = pIndAtivo;
            DscLatitude = pDscLatitude;
            DscLongitude = pDscLongitude;
            TpoGeometria = pTpoGeometria;
            CepDigital = pCepDigital;
        }
    }
}