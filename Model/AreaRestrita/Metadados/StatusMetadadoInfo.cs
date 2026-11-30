namespace PortalSiga.Model.AreaRestrita.Metadados
{
    public class StatusMetadadoInfo
    {
        public StatusMetadadoInfo()
        {
        }
        public StatusMetadadoInfo(string pCodigo
                          , string pStatus)

        {
            Codigo = pCodigo;
            Status = pStatus;
        }
        public string Codigo { get; set; }
        public string Status { get; set; }
    }
}