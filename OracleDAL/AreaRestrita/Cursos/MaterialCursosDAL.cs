using System;
using System.Data;
using Oracle.ManagedDataAccess.Client;
using PortalSiga.Model.AreaRestrita.Cursos;

namespace PortalSiga.OracleDAL.AreaRestrita.Cursos
{
    public class MaterialCursoDAL
    {
        public DataTable Listar()
        {
            OracleParameter[] parametros = new OracleParameter[] {
            OracleDataAccess.CreateParameter("P_SIGA_CTL_CURSO_MATERIAL", OracleDbType.RefCursor, -1, ParameterDirection.Output, null)};
            DataTable dt = OracleDataAccess.ExecuteDataTable("GEOSIGA.PKG_SIGA_CTL_CURSO_MATERIAL.SP_LIST", parametros);
            return dt;
        }

        public DataTable Incluir(MaterialCursoInfo info)
        {
            OracleParameter[] parametros = new OracleParameter[] {
            OracleDataAccess.CreateParameter("P_NOM_CURSO", OracleDbType.Varchar2, 200, ParameterDirection.Input, info.NomeCurso),
            OracleDataAccess.CreateParameter("P_DSC_TITULO", OracleDbType.Varchar2, 200, ParameterDirection.Input, info.Titulo),
            OracleDataAccess.CreateParameter("P_DSC_DESCRICAO", OracleDbType.Varchar2, 500, ParameterDirection.Input, info.Descricao),
            OracleDataAccess.CreateParameter("P_DSC_LINK_MATERIAL", OracleDbType.Varchar2, 500, ParameterDirection.Input, info.LinkMaterial),
            OracleDataAccess.CreateParameter("P_IND_DISPONIVEL", OracleDbType.Varchar2, 3, ParameterDirection.Input, info.Disponivel),
            OracleDataAccess.CreateParameter("P_SIGA_CTL_CURSO_MATERIAL", OracleDbType.RefCursor, -1, ParameterDirection.Output, null)};
            DataTable dt = OracleDataAccess.ExecuteDataTable("GEOSIGA.PKG_SIGA_CTL_CURSO_MATERIAL.SP_INSERT", parametros);
            return dt;
        }

        public void Excluir(string id)
        {
            OracleParameter[] parametros = new OracleParameter[] {
            OracleDataAccess.CreateParameter("P_ID", OracleDbType.Int32, 10, ParameterDirection.Input, Convert.ToInt32(id))};
            OracleDataAccess.ExecuteNonQuery("GEOSIGA.PKG_SIGA_CTL_CURSO_MATERIAL.SP_DELETE", parametros);
        }

        public MaterialCursoInfo Selecionar(string id)
        {
            OracleParameter[] parametros = new OracleParameter[] {
            OracleDataAccess.CreateParameter("P_ID", OracleDbType.Int32, 10, ParameterDirection.Input, Convert.ToInt32(id)),
            OracleDataAccess.CreateParameter("P_SIGA_CTL_CURSO_MATERIAL", OracleDbType.RefCursor, -1, ParameterDirection.Output, null)};
            DataTable dt = OracleDataAccess.ExecuteDataTable("GEOSIGA.PKG_SIGA_CTL_CURSO_MATERIAL.SP_SELECT", parametros);

            if (dt.Rows.Count > 0)
            {
                MaterialCursoInfo info = new MaterialCursoInfo();
                info.Id = dt.Rows[0]["ID"].ToString();
                info.NomeCurso = dt.Rows[0]["NOM_CURSO"].ToString();
                info.Titulo = dt.Rows[0]["DSC_TITULO"].ToString();
                info.Descricao = dt.Rows[0]["DSC_DESCRICAO"].ToString();
                info.LinkMaterial = dt.Rows[0]["DSC_LINK_MATERIAL"].ToString();
                info.Disponivel = dt.Rows[0]["IND_DISPONIVEL"].ToString();
                return info;
            }

            return null;
        }

        public void Alterar(MaterialCursoInfo info)
        {
            OracleParameter[] parametros = new OracleParameter[] {
            OracleDataAccess.CreateParameter("P_ID", OracleDbType.Int32, 10, ParameterDirection.Input, Convert.ToInt32(info.Id)),
            OracleDataAccess.CreateParameter("P_NOM_CURSO", OracleDbType.Varchar2, 200, ParameterDirection.Input, info.NomeCurso),
            OracleDataAccess.CreateParameter("P_DSC_TITULO", OracleDbType.Varchar2, 200, ParameterDirection.Input, info.Titulo),
            OracleDataAccess.CreateParameter("P_DSC_DESCRICAO", OracleDbType.Varchar2, 500, ParameterDirection.Input, info.Descricao),
            OracleDataAccess.CreateParameter("P_DSC_LINK_MATERIAL", OracleDbType.Varchar2, 500, ParameterDirection.Input, info.LinkMaterial),
            OracleDataAccess.CreateParameter("P_IND_DISPONIVEL", OracleDbType.Varchar2, 3, ParameterDirection.Input, info.Disponivel)};
            OracleDataAccess.ExecuteNonQuery("GEOSIGA.PKG_SIGA_CTL_CURSO_MATERIAL.SP_UPDATE", parametros);
        }
    }
}