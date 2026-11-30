namespace PortalSiga.Model.AreaRestrita.Seguranca
{
    public class BatalhaoInfo
    {
        public BatalhaoInfo()
        {
        }
        public BatalhaoInfo(string pID
                          , string pNomPosto
                          , string pNomComandante
                          , string pNomLogradouro
                          , string pNumTelefone
                          , string pDscFuncionamento
                          , string pDscSite
                          , string pIdComando
                          , string pCodSetor
                          , string pCodQuadra
                          , string pCodLote
                          , string pCodBairro
                          , string pCodLogradouro
                          , string pNumLogradouro
                          , string pLatitude
                          , string pLongitude
                          , string pTipoGeometria)
        {
            ID = pID;
            NomPosto = pNomPosto;
            NomComandante = pNomComandante;
            NomLogradouro = pNomLogradouro;
            NumTelefone = pNumTelefone;
            DscFuncionamento = pDscFuncionamento;
            DscSite = pDscSite;
            IdComando = pIdComando;
            CodSetor = pCodSetor;
            CodQuadra = pCodQuadra;
            CodLote = pCodLote;
            CodBairro = pCodBairro;
            CodLogradouro = pCodLogradouro;
            NumLogradouro = pNumLogradouro;
            Latitude = pLatitude;
            Longitude = pLongitude;
            TipoGeometria = pTipoGeometria;

        }
        public string ID { get; set; }
        public string NomPosto { get; set; }
        public string NomComandante { get; set; }
        public string NomLogradouro { get; set; }
        public string NumTelefone { get; set; }
        public string DscFuncionamento { get; set; }
        public string DscSite { get; set; }
        public string IdComando { get; set; }
        public string CodSetor { get; set; }
        public string CodQuadra { get; set; }
        public string CodLote { get; set; }
        public string CodBairro { get; set; }
        public string CodLogradouro { get; set; }
        public string NumLogradouro { get; set; }
        public string Latitude { get; set; }
        public string Longitude { get; set; }
        public string TipoGeometria { get; set; }
    }
}