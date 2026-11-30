namespace PortalSiga.Model.AreaRestrita.Cursos
{
    public class CursoAvaliacaoInfo
    {
        public CursoAvaliacaoInfo()
        {
        }
        public CursoAvaliacaoInfo(string pId
            , string pNome
            , string pDscEmail
            , string pDscHierarquia
            , string pNumMes
            , string pNumAno
            , string pNomInstrutor
            , string pIndConhecIni
            , string pIndConhecFim
            , string pIndObjClaros
            , string pIndConteudoOrg
            , string pIndCargaCurso
            , string pIndExpecAtend
            , string pDscComenteResp
            , string pDscAspecVali
            , string pDscMelhorar
            , string pDscSugestao
            , string pNomeCurso)
        {
            Id = pId;
            Nome = pNome;
            DscEmail = pDscEmail;
            DscHierarquia = pDscHierarquia;
            NumMes = pNumMes;
            NumAno = pNumAno;
            NomInstrutor = pNomInstrutor;
            IndConhecIni = pIndConhecIni;
            IndConhecFim = pIndConhecFim;
            IndObjClaros = pIndObjClaros;
            IndConteudoOrg = pIndConteudoOrg;
            IndCargaCurso = pIndCargaCurso;
            IndExpecAtend = pIndExpecAtend;
            DscComenteResp = pDscComenteResp;
            DscAspecVali = pDscAspecVali;
            DscMelhorar = pDscMelhorar;
            DscSugestao = pDscSugestao;
            NomeCurso = pNomeCurso;
        }
        public string Id { get; set; }
        public string Nome { get; set; }
        public string DscEmail { get; set; }
        public string DscHierarquia { get; set; }
        public string NumMes { get; set; }
        public string NumAno { get; set; }
        public string NomInstrutor { get; set; }
        public string IndConhecIni { get; set; }
        public string IndConhecFim { get; set; }
        public string IndObjClaros { get; set; }
        public string IndConteudoOrg { get; set; }
        public string IndCargaCurso { get; set; }
        public string IndExpecAtend { get; set; }
        public string DscComenteResp { get; set; }
        public string DscAspecVali { get; set; }
        public string DscMelhorar { get; set; }
        public string DscSugestao { get; set; }
        public string NomeCurso { get; set; }
    }
}