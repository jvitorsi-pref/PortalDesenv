namespace PortalSiga.Model.AreaRestrita.Transito
{
    public class HierarquizacaoViariaInfo
    {
        public HierarquizacaoViariaInfo()
        {

        }

        public HierarquizacaoViariaInfo(string pId
                                       , string pCodLogradouro
                                       , string pDscHierarquizacao)
        {
            Id = pId;
            CodLogradouro = pCodLogradouro;
            DscHierarquizacao = pDscHierarquizacao;
        }

        public string Id { get; set; }
        public string CodLogradouro { get; set; }
        public string DscHierarquizacao { get; set; }
    }
}