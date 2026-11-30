namespace PortalSiga.Model.AreaRestrita.Transito
{
    public class SemaforoInfo
    {
        public SemaforoInfo()
        {
        }
        public SemaforoInfo(string pID,
                            string pCodSemaforo,
                            string pCodLog1,
                            string pCodLog2,
                            string pNome,
                            string pComplemento,
                            string pControlador,
                            string pTpoControlador,
                            string pVoltagem,
                            string pAmperagem,
                            string pPotencia,
                            string pTpoLampada,
                            string pFocoVeicular,
                            string pFocoPedestre,
                            string pRota,
                            string pRede,
                            string pSincronismo,
                            string pProgramacao,
                            string pEmpresaResponsavel,
                            string pControleCentral,
                            string pManutencaoSemaforo,
                            string pManutencaoControlador,
                            string pProgramacaoControlador,
                            string pSituacao,
                            string pNumLog1,
                            string pInteligente)
        {
            ID = pID;
            CodSemaforo = pCodSemaforo;
            CodLog1 = pCodLog1;
            CodLog2 = pCodLog2;
            Nome = pNome;
            Complemento = pComplemento;
            Controlador = pControlador;
            TpoControlador = pTpoControlador;
            Voltagem = pVoltagem;
            Amperagem = pAmperagem;
            Potencia = pPotencia;
            TpoLampada = pTpoLampada;
            FocoVeicular = pFocoVeicular;
            FocoPedestre = pFocoPedestre;
            Rota = pRota;
            Rede = pRede;
            Sincronismo = pSincronismo;
            Programacao = pProgramacao;
            EmpresaResponsavel = pEmpresaResponsavel;
            ControleCentral = pControleCentral;
            ManutencaoSemaforo = pManutencaoSemaforo;
            ManutencaoControlador = pManutencaoControlador;
            ProgramacaoControlador = pProgramacaoControlador;
            Situacao = pSituacao;
            NumLog1 = pNumLog1;
            Inteligente = pInteligente;
        }
        public string ID { get; set; }
        public string CodSemaforo { get; set; }
        public string CodLog1 { get; set; }
        public string CodLog2 { get; set; }
        public string Nome { get; set; }
        public string Complemento { get; set; }
        public string Controlador { get; set; }
        public string TpoControlador { get; set; }
        public string Voltagem { get; set; }
        public string Amperagem { get; set; }
        public string Potencia { get; set; }
        public string TpoLampada { get; set; }
        public string FocoVeicular { get; set; }
        public string FocoPedestre { get; set; }
        public string Rota { get; set; }
        public string Rede { get; set; }
        public string Sincronismo { get; set; }
        public string Programacao { get; set; }
        public string EmpresaResponsavel { get; set; }
        public string ControleCentral { get; set; }
        public string ManutencaoSemaforo { get; set; }
        public string ManutencaoControlador { get; set; }
        public string ProgramacaoControlador { get; set; }
        public string Situacao { get; set; }
        public string NumLog1 { get; set; }
        public string Inteligente { get; set; }
    }
}