namespace PortalSiga.Model.AreaRestrita.PlanejUrbano
{
    public class DicionarioImgInfo
    {
        public DicionarioImgInfo()
        {
        }
        public DicionarioImgInfo(string pID
                                , string pCodLogradouro
                                , string pDscURL
                                , string pIndDisponivel
                                , string pNomImagem
                                , string pNomeLogCompleto
                                , string pDscImagem)

        {
            Id = pID;
            CodLogradouro = pCodLogradouro;
            DscURL = pDscURL;
            IndDisponivel = pIndDisponivel;
            NomImagem = pNomImagem;
            NomeLogCompleto = pNomeLogCompleto;
            DscImagem = pDscImagem;
        }
        public string Id { get; set; }
        public string CodLogradouro { get; set; }
        public string DscURL { get; set; }
        public string IndDisponivel { get; set; }
        public string NomImagem { get; set; }
        public string NomeLogCompleto { get; set; }
        public string DscImagem { get; set; }
    }
}