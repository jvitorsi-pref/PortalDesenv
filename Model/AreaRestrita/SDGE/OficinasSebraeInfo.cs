namespace PortalSiga.Model.AreaRestrita.SDGE
{
    public class OficinasSebraeInfo
    {
        public OficinasSebraeInfo()
        {
        }

        public OficinasSebraeInfo(
             string pId
            ,string pDscLocal
            ,string pDtaEvento
            ,string pNumIns
            ,string pNumPart
            ,string pDscModo
            ,string pLinkFoto
            ,string pCodLog
            ,string pNomLog
            ,string pNumlog
            ,string pCodBairro
            ,string pDscLatitude
            ,string pDscLongitude
            ,string pLinkPortal
            ,string pIndCancelado
            ,string pTpoGeometria)
        {
            Id = pId;
            DscLocal = pDscLocal;
            DtaEvento = pDtaEvento;
            NumIns = pNumIns;
            NumPart = pNumPart;
            DscModo = pDscModo;
            LinkFoto = pLinkFoto;
            CodLog = pCodLog;
            NomLog = pNomLog;
            NumLog = pNumlog;
            CodBairro = pCodBairro;
            DscLatitude = pDscLatitude;
            DscLongitude = pDscLongitude;
            LinkPortal = pLinkPortal;
            IndCancelado = pIndCancelado;
            TpoGeometria = pTpoGeometria;
        }

        public string Id { get; set; }
        public string DscLocal { get; set; }
        public string DtaEvento { get; set; }
        public string NumIns { get; set; }
        public string NumPart { get; set; }
        public string DscModo { get; set; }
        public string LinkFoto { get; set; }
        public string CodLog { get; set; }
        public string NomLog { get; set; }
        public string NumLog { get; set; }
        public string CodBairro { get; set; }
        public string DscLatitude { get; set; }
        public string DscLongitude { get; set; }
        public string LinkPortal { get; set; }
        public string IndCancelado { get; set; }
        public string TpoGeometria { get; set; }
    }
}