namespace PortalSiga.Model.AreaRestrita.Transito
{
    public class ContagemVeicularInfo
    {
        public ContagemVeicularInfo()
        {
        }
        public ContagemVeicularInfo(string pId
                              , string pDscPostos
                              , string pDscLocal
                              , string pDscComplemento
                              , string pTotCarro
                              , string pTotMoto
                              , string pTotCaminhao
                              , string pTotOnibus
                              , string pTotTotal
                              , string pPeriodo
                              , string pPlanilha
                              , string pData
                              , string pCodLogradouro1
                              , string pNomLogradouro1
                              , string pNumLogradouro1
                              , string pLatitude
                              , string pLongitude
                              , string pCodLogradouro2
                              , string pNomLogradouro2
                              , string pNumTotalBicicleta
                              , string pTipoGeometria)

        {
            Id = pId;
            DscPostos = pDscPostos;
            DscLocal = pDscLocal;
            DscComplemento = pDscComplemento;
            TotCarro = pTotCarro;
            TotMoto = pTotMoto;
            TotCaminhao = pTotCaminhao;
            TotOnibus = pTotOnibus;
            TotTotal = pTotTotal;
            Periodo = pPeriodo;
            Planilha = pPlanilha;
            Data = pData;
            CodLogradouro1 = pCodLogradouro1;
            NomLogradouro1 = pNomLogradouro1;
            NumLogradouro1 = pNumLogradouro1;
            Latitude = pLatitude;
            Longitude = pLongitude;
            CodLogradouro2 = pCodLogradouro2;
            NomLogradouro2 = pNomLogradouro2;
            NumTotalBicicleta = pNumTotalBicicleta;
            TipoGeometria = pTipoGeometria;
        }
        public string Id { get; set; }
        public string DscPostos { get; set; }
        public string DscLocal { get; set; }
        public string DscComplemento { get; set; }
        public string TotCarro { get; set; }
        public string TotMoto { get; set; }
        public string TotCaminhao { get; set; }
        public string TotOnibus { get; set; }
        public string TotTotal { get; set; }
        public string Periodo { get; set; }
        public string Planilha { get; set; }
        public string Data { get; set; }
        public string CodLogradouro1 { get; set; }
        public string NomLogradouro1 { get; set; }
        public string NumLogradouro1 { get; set; }
        public string Latitude { get; set; }
        public string Longitude { get; set; }
        public string CodLogradouro2 { get; set; }
        public string NomLogradouro2 { get; set; }
        public string NumTotalBicicleta { get; set; }
        public string TipoGeometria { get; set; }
    }
}