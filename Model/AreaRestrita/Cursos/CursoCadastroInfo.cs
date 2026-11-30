namespace PortalSiga.Model.AreaRestrita.Cursos
{
    public class CursoCadastroInfo
    {
        public CursoCadastroInfo()
        {
        }
        public CursoCadastroInfo(string pId
            , string pNomeCurso
            , string pDscCurso
            , string pIndDisponivel
            , string pDscDisponivel
            , string pIdCursoDependente
            , string pIndListaEspera)
        {
            Id = pId;
            NomeCurso = pNomeCurso;
            DscCurso = pDscCurso;
            IndDisponivel = pIndDisponivel;
            DscDisponivel = pDscDisponivel;
            IdCursoDependente = pIdCursoDependente;
            IndListaEspera = pIndListaEspera;
        }
        public string Id { get; set; }
        public string NomeCurso { get; set; }
        public string DscCurso { get; set; }
        public string IndDisponivel { get; set; }
        public string DscDisponivel { get; set; }
        public string IdCursoDependente { get; set; }
        public string IndListaEspera { get; set; }
    }
}