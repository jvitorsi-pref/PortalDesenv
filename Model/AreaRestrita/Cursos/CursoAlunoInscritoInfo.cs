namespace PortalSiga.Model.AreaRestrita.Cursos
{
    public class CursoAlunoInscritoInfo
    {
        public CursoAlunoInscritoInfo()
        {
        }
        public CursoAlunoInscritoInfo(string pId
            , string pIdUsuario
            , string pNivelGeo
            , string pNivelQgis
            , string pIdCurso
            , string pAssunto
            , string pIndSituacao
            , string pDscSituacao
            , string pDtaInscrito)
        {
            Id = pId;
            IdUsuario = pIdUsuario;
            NivelGeo = pNivelGeo;
            NivelQgis = pNivelQgis;
            IdCurso = pIdCurso;
            Assunto = pAssunto;
            IndSituacao = pIndSituacao;
            DscSituacao = pDscSituacao;
            DtaInscrito = pDtaInscrito;
        }
        public string Id { get; set; }
        public string IdUsuario { get; set; }
        public string NivelGeo { get; set; }
        public string NivelQgis { get; set; }
        public string IdCurso { get; set; }
        public string Assunto { get; set; }
        public string IndSituacao { get; set; }
        public string DscSituacao { get; set; }
        public string DtaInscrito { get; set; }
    }
}