namespace PortalSiga.Model.AreaRestrita.Metadados
{
    public class StatusVisualInfo
    {
        public StatusVisualInfo()
        {
        }
        public StatusVisualInfo(string pCodigo
                          , string pStatus)

        {
            Codigo = pCodigo;
            Status = pStatus;
        }
        public string Codigo { get; set; }
        public string Status { get; set; }
    }
}