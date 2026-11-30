
namespace PortalSiga.Model.AreaRestrita.DefesaCivil
{
    public class AbrigosInfo
    {
        public AbrigosInfo()
        {

        }
        public AbrigosInfo(string pId
                            , string pNomAbrigo
                            , string pEndereco
                            , string pNumTelefone
                            , string pDscEmail
                            , string pTpoEquipamento
                            , string pNumAbrigo
                            , string pCodLogradouro
                            , string pNumLogradouro
                            , string pCodBairro
                            , string pDscLatitude
                            , string pDscLongitude
                            , string pTpoGeometria)
        {
            Id = pId;
            NomAbrigo = pNomAbrigo;
            Endereco = pEndereco;
            NumTelefone = pNumTelefone;
            DscEmail = pDscEmail;
            TpoEquipamento = pTpoEquipamento;
            NumAbrigo = pNumAbrigo;
            CodLogradouro = pCodLogradouro;
            NumLogradouro = pNumLogradouro;
            CodBairro = pCodBairro;
            DscLatitude = pDscLatitude;
            DscLongitude = pDscLongitude;
            TpoGeometria = pTpoGeometria;
        }

        public string Id { get; set; }
        public string NomAbrigo { get; set; }
        public string Endereco { get; set; }
        public string NumTelefone { get; set; }
        public string DscEmail { get; set; }
        public string TpoEquipamento { get; set; }
        public string NumAbrigo { get; set; }
        public string CodLogradouro { get; set; }
        public string NumLogradouro { get; set; }
        public string CodBairro { get; set; }
        public string DscLatitude { get; set; }
        public string DscLongitude { get; set; }
        public string TpoGeometria { get; set; }
    }
}