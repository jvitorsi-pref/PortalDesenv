namespace PortalSiga.OracleDAL.AreaRestrita.Cursos
{
    public class CursosMatriculaInfo
    {
        public CursosMatriculaInfo()
        {
        }
        public CursosMatriculaInfo(string pId
            , string pIdusuario
            , string pIdDatas
            , string pIdInscrito)
        {
            Id = pId;
            Idusuario = pIdusuario;
            IdDatas = pIdDatas;
            IdInscrito = pIdInscrito;
        }
        public string Id { get; set; }
        public string Idusuario { get; set; }
        public string IdDatas { get; set; }
        public string IdInscrito { get; set; }
    }
}