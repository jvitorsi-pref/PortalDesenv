namespace PortalSiga.Model.AreaRestrita.Cursos
{
    public class CursoDatasInfo
    {
        public CursoDatasInfo()
        {
        }
        public CursoDatasInfo(string pId
            , string pIdModulo
            , string pData
            , string pHoraInicial
            , string pHoraFinal
            , string pCapacidade
            , string pFormato)
        {
            Id = pId;
            IdModulo = pIdModulo;
            Data = pData;
            HoraInicial = pHoraInicial;
            HoraFinal= pHoraFinal;
            Capacidade = pCapacidade;
            Formato = pFormato;
        }
        public string Id { get; set; }
        public string IdModulo { get; set; }
        public string Data { get; set; }
        public string HoraInicial { get; set; }
        public string HoraFinal { get; set; }
        public string Capacidade { get; set; }
        public string Formato { get; set; }
    }
}