namespace PortalSiga.Model.AreaRestrita.Defis
{
    public class EquipamentosInfo
    {
        public EquipamentosInfo()
        {
        }
        public EquipamentosInfo(string pId
                          , string pNomEquipamento
                          , string pDscEquipamento
                          , string pCodLogradouro
                          , string pNomLogradouro
                          , string pNumLogradouro
                          , string pCodBairro
                          , string pNumTelefones
                          , string pDscHorarioAtendim
                          , string pDscEmail
                          , string pDscLegislacao
                          , string pDscRequisitos
                          , string pUrlFormCadastro
                          , string pLatitude
                          , string pLongitude
                          , string pTipoGeometria)
        {
            Id = pId;
            NomEquipamento = pNomEquipamento;
            DscEquipamento = pDscEquipamento;
            CodLogradouro = pCodLogradouro;
            NomLogradouro = pNomLogradouro;
            NumLogradouro = pNumLogradouro;
            CodBairro = pCodBairro;
            NumTelefones = pNumTelefones;
            DscHorarioAtendim = pDscHorarioAtendim;
            DscEmail = pDscEmail;
            DscLegislacao = pDscLegislacao;
            DscRequisitos = pDscRequisitos;
            UrlFormCadastro = pUrlFormCadastro;
            Latitude = pLatitude;
            Longitude = pLongitude;
            TipoGeometria = pTipoGeometria;
        }

        public string Id { get; set; }
        public string NomEquipamento { get; set; }
        public string DscEquipamento { get; set; }
        public string CodLogradouro { get; set; }
        public string NomLogradouro { get; set; }
        public string NumLogradouro { get; set; }
        public string CodBairro { get; set; }
        public string NumTelefones { get; set; }
        public string DscHorarioAtendim { get; set; }
        public string DscEmail { get; set; }
        public string DscLegislacao { get; set; }
        public string DscRequisitos { get; set; }
        public string UrlFormCadastro { get; set; }
        public string Latitude { get; set; }
        public string Longitude { get; set; }
        public string TipoGeometria { get; set; }


    }
}