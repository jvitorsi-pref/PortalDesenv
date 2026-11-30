using System;

namespace PortalSiga.Model.AreaRestrita.PlanejUrbano
{
    public class DicionarioInfo
    {
        public DicionarioInfo()
        {
        }
        public DicionarioInfo(string pCodLogradouro
                            , string pDscHistoria
                            , string pDscFonte
                            , string pDscTags
                            , string pNomeLogradCompleto)

        {
            CodLogradouro = Convert.ToInt32(pCodLogradouro);
            DscHistoria = pDscHistoria;
            DscFonte = pDscFonte;
            DscTags = pDscTags;
            NomeLogradCompleto = pNomeLogradCompleto;
        }
        public int CodLogradouro { get; set; }
        public string DscHistoria { get; set; }
        public string DscFonte { get; set; }
        public string DscTags { get; set; }
        public string NomeLogradCompleto { get; set; }
    }


}