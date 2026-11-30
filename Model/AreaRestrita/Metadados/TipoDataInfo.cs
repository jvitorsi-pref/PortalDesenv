namespace PortalSiga.Model.AreaRestrita.Metadados
{
    public class TipoDataInfo
    {
        public TipoDataInfo()
        {
        }
        public TipoDataInfo(string pCodigo
                          , string pTipo)

        {
            Codigo = pCodigo;
            Tipo = pTipo;
        }
        public string Codigo { get; set; }
        public string Tipo { get; set; }
    }
}