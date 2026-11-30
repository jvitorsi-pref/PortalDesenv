namespace PortalSiga.Model.AreaRestrita.Cursos
{
    public class CursoModuloInfo
    {
        public CursoModuloInfo()
        {
        }
        public CursoModuloInfo(string pId
            , string pIdCurso
            , string pNomCurso
            , string pDscCurso
            , string pNumModulo
            , string pNomModulo
            , string pDscModulo)
        {
            Id = pId;
            IdCurso = pIdCurso;
            NomCurso = pNomCurso;
            DscCurso = pDscCurso;
            NumModulo = pNumModulo;
            NomModulo = pNomModulo;
            DscModulo = pDscModulo;
        }
        public string Id { get; set; }
        public string IdCurso { get; set; }
        public string NomCurso { get; set; }
        public string DscCurso { get; set; }
        public string NumModulo { get; set; }
        public string NomModulo { get; set; }
        public string DscModulo { get; set; }
    }
}