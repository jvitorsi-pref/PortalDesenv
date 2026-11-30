namespace PortalSiga.Model.AreaRestrita.Cultura
{
    public class EquipamentosInfo
    {
        public EquipamentosInfo()
        {
        }
        public EquipamentosInfo(string pId
                               , string pTipo
                               , string pNomEquipamento
                               , string pNomComplemento
                               , string pNumTelefone
                               , string pDscFuncionamento
                               , string pDscEmail
                               , string pDscObs
                               , string pDscEquip
                               , string pDscSite1
                               , string pDscSite2
                               , string pCodSetor
                               , string pCodQuadra
                               , string pCodLote
                               , string pCodBairro
                               , string pCodLogradouro
                               , string pNomLogradouro
                               , string pNumLogradouro
                               , string pLatitude
                               , string pLongitude
                               , string pIndAtiva
                               , string pTipoGeometria)

        {
            Id = pId;
            Tipo = pTipo;
            NomEquipamento = pNomEquipamento;
            NomComplemento = pNomComplemento;
            NumTelefone = pNumTelefone;
            DscFuncionamento = pDscFuncionamento;
            DscEmail = pDscEmail;
            DscObs = pDscObs;
            DscEquip = pDscEquip;
            DscSite1 = pDscSite1;
            DscSite2 = pDscSite2;
            CodSetor = pCodSetor;
            CodQuadra = pCodQuadra;
            CodLote = pCodLote;
            CodBairro = pCodBairro;
            CodLogradouro = pCodLogradouro;
            NomLogradouro = pNomLogradouro; 
            NumLogradouro = pNumLogradouro;
            Latitude = pLatitude;
            Longitude = pLongitude;
            IndAtiva = pIndAtiva;
            TipoGeometria = pTipoGeometria;
        }
        public string Id { get; set; }
        public string Tipo { get; set; }
        public string NomEquipamento { get; set; }
        public string NomComplemento { get; set; }
        public string NumTelefone { get; set; }
        public string DscFuncionamento { get; set; }
        public string DscEmail { get; set; }
        public string DscObs { get; set; }
        public string DscEquip { get; set; }
        public string DscSite1 { get; set; }
        public string DscSite2 { get; set; }
        public string CodSetor { get; set; }
        public string CodQuadra { get; set; }
        public string CodLote { get; set; }
        public string CodBairro { get; set; }
        public string CodLogradouro { get; set; }
        public string NomLogradouro { get; set; }
        public string NumLogradouro { get; set; }
        public string Latitude { get; set; }
        public string Longitude { get; set; }
        public string IndAtiva { get; set; }
        public string TipoGeometria { get; set; }
    }
}