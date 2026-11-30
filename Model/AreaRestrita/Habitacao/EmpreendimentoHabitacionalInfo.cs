namespace PortalSiga.Model.AreaRestrita.Habitacao
{
    public class EmpreendimentoHabitacionalInfo
    {
        public EmpreendimentoHabitacionalInfo()
        {
        }
        public EmpreendimentoHabitacionalInfo(string pId
                                            , string pNomEmpreend
                                            , string pDscEndereco
                                            , string pNomBairro
                                            , string pDscSituacao
                                            , string pNumTotalUnid
                                            , string pCodBairro
                                            , string pCodLogradouro
                                            , string pNomLogradouro
                                            , string pNumLogradouro
                                            , string pLatitude
                                            , string pLongitude
                                            , string pTipoGeometria)

        {
            Id = pId;
            NomEmpreend = pNomEmpreend;
            DscEndereco = pDscEndereco;
            NomBairro = pNomBairro;
            DscSituacao = pDscSituacao;
            NumTotalUnid = pNumTotalUnid;
            CodBairro = pCodBairro;
            CodLogradouro = pCodLogradouro;
            NomLogradouro = pNomLogradouro;
            NumLogradouro = pNumLogradouro;
            Latitude = pLatitude;
            Longitude = pLongitude;
            TipoGeometria = pTipoGeometria;
        }
        public string Id { get; set; }
        public string NomEmpreend { get; set; }
        public string DscEndereco { get; set; }
        public string NomBairro { get; set; }
        public string DscSituacao { get; set; }
        public string NumTotalUnid { get; set; }
        public string CodBairro { get; set; }
        public string CodLogradouro { get; set; }
        public string NomLogradouro { get; set; }
        public string NumLogradouro { get; set; }
        public string Latitude { get; set; }
        public string Longitude { get; set; }
        public string TipoGeometria { get; set; }
    }
}