

namespace PortalSiga.Model.AreaRestrita.SDGE
{
    public class AntenaInfo
    {
        public AntenaInfo()
        {
        }

        public AntenaInfo(string pId
                          , string pIdEntidadeAntena
                          , string pNomAntena
                          , string pNomBairro
                          , string pDscLogradouro
                          , string pNumNumero
                          , string pDtaCadastro
                          , string pDtaPrimLicenca
                          , string pDtaUltLicenca
                          , string pDscEstacao
                          , string pCodLogradouro
                          , string pNomLogradouro
                          , string pNumLogradouro
                          , string pDscLatitude
                          , string pDscLongitude
                          , string pTpoGeometria)
        {
            Id = pId;
            IdEntidadeAntena = pIdEntidadeAntena;
            NomAntena = pNomAntena;
            NomBairro = pNomBairro;
            DscLogradouro = pDscLogradouro;
            NumNumero = pNumNumero;
            DtaCadastro  = pDtaCadastro;
            DtaPrimLicenca = pDtaPrimLicenca;
            DtaUltLicenca = pDtaUltLicenca;
            DscEstacao = pDscEstacao;
            CodLogradouro = pCodLogradouro;
            NomLogradouro = pNomLogradouro;
            NumLogradouro = pNumLogradouro;
            DscLatitude = pDscLatitude;
            DscLongitude = pDscLongitude;
            TpoGeometria = pTpoGeometria;
        }

        public string Id { get; set; }
        public string IdEntidadeAntena { get; set; }
        public string NomAntena { get; set; }
        public string NomBairro { get; set; }
        public string DscLogradouro { get; set; }
        public string NumNumero { get; set; }
        public string DtaCadastro { get; set; }
        public string DtaPrimLicenca { get; set; }
        public string DtaUltLicenca { get; set; }
        public string DscEstacao { get; set; }
        public string CodLogradouro { get; set; }
        public string NomLogradouro { get; set; }
        public string NumLogradouro { get; set; }
        public string DscLatitude { get; set; }
        public string DscLongitude { get; set; }
        public string TpoGeometria { get; set; }
    }
}