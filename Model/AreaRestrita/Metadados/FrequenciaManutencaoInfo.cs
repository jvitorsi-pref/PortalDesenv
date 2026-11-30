namespace PortalSiga.Model.AreaRestrita.Metadados
{
    public class FrequenciaManutencaoInfo
    {
        public FrequenciaManutencaoInfo()
        {
        }
        public FrequenciaManutencaoInfo(string pCodigo
                          , string pFrequencia)

        {
            Codigo = pCodigo;
            Frequencia = pFrequencia;
        }
        public string Codigo { get; set; }
        public string Frequencia { get; set; }
    }
}