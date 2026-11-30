

namespace PortalSiga.Model.AreaRestrita.PlanejUrbano
{
    public class EivInfo
    {
        public EivInfo()
        {
        }
        public EivInfo(string pID
                    , string pCOD_SETOR
                    , string pCOD_QUADRA
                    , string pCOD_LOTE
                    , string pNUM_PROCESSO
                    , string pNUM_ANO_PROCESSO
                    , string pDTA_PROTOCOLO
                    , string pDSC_INTERESSADO
                    , string pCOD_LOGRADOURO
                    , string pDSC_LOGRADOURO
                    , string pNUM_LOGRADOURO
                    , string pCOD_BAIRRO
                    , string pDSC_USO
                    , string pDSC_ATIVIDADE
                    , string pDSC_TIPOLOGIA
                    , string pNUM_AREA_LOTE
                    , string pNUM_AREA_CONSTRUIDA
                    , string pNUM_VAGA
                    , string pNUM_PAVIMENTO
                    , string pNUM_UNIDADE
                    , string pDSC_PARECER
                    , string pDSC_STATUS
                    , string pURL_EIV
                    , string pURL_RIT
                    , string pDSC_CLASS_FISCAL_SEC
            )
        {
            ID = pID;
            COD_SETOR = pCOD_SETOR;
            COD_QUADRA = pCOD_QUADRA;
            COD_LOTE = pCOD_LOTE;
            NUM_PROCESSO = pNUM_PROCESSO;
            NUM_ANO_PROCESSO = pNUM_ANO_PROCESSO;
            DTA_PROTOCOLO = pDTA_PROTOCOLO;
            DSC_INTERESSADO = pDSC_INTERESSADO;
            COD_LOGRADOURO = pCOD_LOGRADOURO;
            DSC_LOGRADOURO = pDSC_LOGRADOURO;
            NUM_LOGRADOURO = pNUM_LOGRADOURO;
            COD_BAIRRO = pCOD_BAIRRO;
            DSC_USO = pDSC_USO;
            DSC_ATIVIDADE = pDSC_ATIVIDADE;
            DSC_TIPOLOGIA = pDSC_TIPOLOGIA;
            NUM_AREA_LOTE = pNUM_AREA_LOTE;
            NUM_AREA_CONSTRUIDA = pNUM_AREA_CONSTRUIDA;
            NUM_VAGA = pNUM_VAGA;
            NUM_PAVIMENTO = pNUM_PAVIMENTO;
            NUM_UNIDADE = pNUM_UNIDADE;
            DSC_PARECER = pDSC_PARECER;
            DSC_STATUS = pDSC_STATUS;
            URL_EIV = pURL_EIV;
            URL_RIT = pURL_RIT;
            DSC_CLASS_FISCAL_SEC = pDSC_CLASS_FISCAL_SEC;
        }
        public string ID { get; set; }
        public string COD_SETOR { get; set; }
        public string COD_QUADRA { get; set; }
        public string COD_LOTE { get; set; }
        public string NUM_PROCESSO { get; set; }
        public string NUM_ANO_PROCESSO { get; set; }
        public string DTA_PROTOCOLO { get; set; }
        public string DSC_INTERESSADO { get; set; }
        public string COD_LOGRADOURO { get; set; }
        public string DSC_LOGRADOURO { get; set; }
        public string NUM_LOGRADOURO { get; set; }
        public string COD_BAIRRO { get; set; }
        public string DSC_USO { get; set; }
        public string DSC_ATIVIDADE { get; set; }
        public string DSC_TIPOLOGIA { get; set; }
        public string NUM_AREA_LOTE { get; set; }
        public string NUM_AREA_CONSTRUIDA { get; set; }
        public string NUM_VAGA { get; set; }
        public string NUM_PAVIMENTO { get; set; }
        public string NUM_UNIDADE { get; set; }
        public string DSC_PARECER { get; set; }
        public string DSC_STATUS { get; set; }
        public string URL_EIV { get; set; }
        public string URL_RIT { get; set; }
        public string DSC_CLASS_FISCAL_SEC { get; set; }
    }
}