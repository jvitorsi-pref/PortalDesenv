namespace PortalSiga.Model.AreaRestrita.DefesaCivil
{
    public class EmergencialInfo
    {
        public EmergencialInfo()
        {

        }
        public EmergencialInfo(string pId
                               , string pNomAtendimento
                               , string pNumTelefone
                               , string pDscFuncionamento
                               , string pDscSite
                               , string pCodSetor
                               , string pCodQuadra
                               , string pCodLote
                               , string pCodLogradouro
                               , string pNomLogradouro
                               , string pNumLogradouro
                               , string pDscLatitude
                               , string pDscLongitude
                               , string pTpoGeometria)
        {
            Id = pId;
            NomAtendimento = pNomAtendimento;
            NumTelefone = pNumTelefone;
            DscFuncionamento = pDscFuncionamento;
            DscSite = pDscSite;
            CodSetor = pCodSetor;
            CodQuadra = pCodQuadra;
            CodLote = pCodLote;
            CodLogradouro = pCodLogradouro;
            NomLogradouro = pNomLogradouro;
            NumLogradouro = pNumLogradouro;
            DscLatitude = pDscLatitude;
            DscLongitude = pDscLongitude;
            TpoGeometria = pTpoGeometria;
        }

        public string Id { get; set; }
        public string NomAtendimento { get; set; }
        public string NumTelefone { get; set; }
        public string DscFuncionamento { get; set; }
        public string DscSite { get; set; }
        public string CodSetor { get; set; }
        public string CodQuadra { get; set; }
        public string CodLote { get; set; }
        public string CodLogradouro { get; set; }
        public string NomLogradouro { get; set; }
        public string NumLogradouro { get; set; }
        public string DscLatitude { get; set; }
        public string DscLongitude { get; set; }
        public string TpoGeometria { get; set; }
    }
}