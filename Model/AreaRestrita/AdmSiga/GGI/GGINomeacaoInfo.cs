namespace PortalSiga.Model.AreaRestrita.AdmSiga.GGI
{
    public class GGINomeacaoInfo
    {
        public GGINomeacaoInfo()
        {
        }

        public GGINomeacaoInfo(string pId
                             , string pNomSecretaria
                             , string pNomSecretario
                             , string pDtaNomeacao
                             , string pNomNomeado
                             , string pDscEmailNomeado
                             , string pDtaRevogacao
                             , string pTpoRepresentante
                             , string pDscTelefone)

        {
            Id = pId;
            NomSecretaria = pNomSecretaria;
            NomSecretario = pNomSecretario;
            DtaNomeacao = pDtaNomeacao;
            NomNomeado = pNomNomeado;
            DscEmailNomeado = pDscEmailNomeado;
            DtaRevogacao = pDtaRevogacao;
            TpoRepresentante = pTpoRepresentante;
            DscTelefone = pDscTelefone;
        }
        public string Id { get; set; }
        public string NomSecretaria { get; set; }
        public string NomSecretario { get; set; }
        public string DtaNomeacao { get; set; }
        public string NomNomeado { get; set; }
        public string DscEmailNomeado { get; set; }
        public string DtaRevogacao { get; set; }
        public string TpoRepresentante { get; set; }
        public string DscTelefone { get; set; }
    }
}