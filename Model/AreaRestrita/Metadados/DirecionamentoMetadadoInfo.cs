namespace PortalSiga.Model.AreaRestrita.Metadados
{
    public class DirecionamentoMetadadoInfo
    {
        public DirecionamentoMetadadoInfo()
        {
        }
        public DirecionamentoMetadadoInfo(string pId
                          , string pNomeTema
                          , string pNomCamada
                          , string pIdTema
                          , string pIdCamada
                          , string pIdMetadado
                          , string pNomCamadaOriginal
            )

        {
            Id = pId;
            NomeTema = pNomeTema;
            NomCamada = pNomCamada;
            IdTema = pIdTema;
            IdCamada = pIdCamada;
            IdMetadado = pIdMetadado;
            NomCamadaOriginal = pNomCamadaOriginal;
        }
        public string Id { get; set; }
        public string NomeTema { get; set; }
        public string NomCamada { get; set; }
        public string IdTema { get; set; }
        public string IdCamada { get; set; }
        public string IdMetadado { get; set; }
        public string NomCamadaOriginal { get; set; }
    }
}