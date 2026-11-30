namespace PortalSiga.Model.AreaRestrita.PlanejUrbano
{
    public class DicionarioBairrosInfo
    {
        public DicionarioBairrosInfo()
        {
        }
        public DicionarioBairrosInfo(string pCodBairro
                                   , string pNomBairro
                                   , string pDscHistoria
                                   , string pDscLegislacao
                                   , string pDscLoteamentos
                                   , string pDscFonte)

        {
            CodBairro = pCodBairro;
            NomBairro = pNomBairro;
            DscHistoria = pDscHistoria;
            DscLegislacao = pDscLegislacao;
            DscLoteamentos = pDscLoteamentos;
            DscFonte = pDscFonte;
        }
        public string CodBairro { get; set; }
        public string NomBairro { get; set; }
        public string DscHistoria { get; set; }
        public string DscLegislacao { get; set; }
        public string DscLoteamentos { get; set; }
        public string DscFonte { get; set; }
    }
}
