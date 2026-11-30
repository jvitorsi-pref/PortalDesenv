namespace PortalSiga.Model.AreaRestrita.Procedimentos
{
    public class ProcedimentosInfo
    {
        public ProcedimentosInfo()
        {
        }
        public ProcedimentosInfo(string pTpoProc
                              , string pNomTitulo
                              , string pNomArq
                              , string pDscTermos
                              , string pTpoEmail)
        {
            TpoProc = pTpoProc;
            NomTitulo = pNomTitulo;
            NomArq = pNomArq;
            DscTermos = pDscTermos;
            TpoEmail = pTpoEmail;
        }
        public string TpoProc { get; set; }
        public string NomTitulo { get; set; }
        public string NomArq { get; set; }
        public string DscTermos { get; set; }
        public string TpoEmail { get; set; }
    }
}