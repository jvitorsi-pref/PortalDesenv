namespace PortalSiga.Model.AreaRestrita.Cursos
{
    /// <summary>
    /// Modelo da entidade USUARIO (tabela SIGA_CURSO_USUARIO) da nova PKG_SIGA_CURSO_USUARIO.
    ///
    /// AJUSTE (nova package):
    ///  - A propriedade "Secretaria" (nome da secretaria) foi substituida por "IdSecretaria",
    ///    pois a package passou a gravar/retornar ID_SECRETARIA (FK) e nao mais o nome.
    ///  - Foram incorporados os campos novos da entidade: NivelGeo, NivelQgis, Observacoes e Cpf
    ///    (DSC_NIVEL_GEO, DSC_NIVEL_QGIS, DSC_OBSERVACOES e CPF_USUARIO).
    /// </summary>
    public class CursoAlunoInfo
    {
        public CursoAlunoInfo()
        {
        }
        public CursoAlunoInfo(string pId
            , string pNome
            , string pIdSecretaria
            , string pArea
            , string pEmail
            , string pTelefone
            , string pNivelGeo
            , string pNivelQgis
            , string pObservacoes
            , string pCpf)
        {
            Id = pId;
            Nome = pNome;
            IdSecretaria = pIdSecretaria;
            Area = pArea;
            Email = pEmail;
            Telefone = pTelefone;
            NivelGeo = pNivelGeo;
            NivelQgis = pNivelQgis;
            Observacoes = pObservacoes;
            Cpf = pCpf;
        }
        public string Id { get; set; }
        public string Nome { get; set; }
        /// <summary>ID da secretaria (SIGA_CURSO_USUARIO.ID_SECRETARIA).</summary>
        public string IdSecretaria { get; set; }
        public string Secretaria { get; set; }
        public string Area { get; set; }
        public string Email { get; set; }
        public string Telefone { get; set; }
        public string NivelGeo { get; set; }
        public string NivelQgis { get; set; }
        public string Observacoes { get; set; }
        /// <summary>CPF somente com digitos (a package nao valida formato, apenas a unicidade).</summary>
        public string Cpf { get; set; }
    }
}
