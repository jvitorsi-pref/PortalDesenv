namespace PortalSiga.OracleDAL.AreaRestrita.DefesaCivil
{
    public class PluviometroInfo
    {
        public PluviometroInfo()
        {

        }

        public PluviometroInfo(string pId
                               , string pNomLocalizacao
                               , string pDscEndereco
                               , string pIdTipo
                               , string pCodBairro
                               , string pCodLogradouro
                               , string pNomLogradouro
                               , string pNumLogradouro
                               , string pDscLatitude
                               , string pDscLongitude
                               , string pTpoGeometria)
        {
            Id = pId;
            NomLocalizacao = pNomLocalizacao;
            DscEndereco = pDscEndereco;
            IdTipo = pIdTipo;
            CodBairro = pCodBairro;
            CodLogradouro = pCodLogradouro;
            NomLogradouro = pNomLogradouro;
            NumLogradouro = pNumLogradouro;
            DscLatitude = pDscLatitude;
            DscLongitude = pDscLongitude;
            TpoGeometria = pTpoGeometria;

        }

        public string Id { get; set; }
        public string NomLocalizacao { get; set; }
        public string DscEndereco { get; set; }
        public string IdTipo { get; set; }
        public string CodBairro { get; set; }
        public string CodLogradouro { get; set; }
        public string NomLogradouro { get; set; }
        public string NumLogradouro { get; set; }
        public string DscLatitude { get; set; }
        public string DscLongitude { get; set; }
        public string TpoGeometria { get; set; }
    }
}