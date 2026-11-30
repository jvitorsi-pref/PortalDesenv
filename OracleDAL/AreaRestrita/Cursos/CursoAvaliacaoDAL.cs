using System;
using System.Data;
using Oracle.ManagedDataAccess.Client;
using PortalSiga.OracleDAL;
using PortalSiga.Model.AreaRestrita.Cursos;

namespace PortalSiga.OracleDAL.AreaRestrita.Cursos
{
    public class CursoAvaliacaoDAL
    {
        public CursoAvaliacaoInfo Selecionar(string pCodigo)
        {
            OracleParameter[] parametros = new OracleParameter[] {
            OracleDataAccess.CreateParameter("P_ID", OracleDbType.Int32, 10, ParameterDirection.Input, Convert.ToInt32(pCodigo))
            ,OracleDataAccess.CreateParameter("P_SIGA_CTL_CURSO_AVALIACAO", OracleDbType.RefCursor, -1, ParameterDirection.Output, null)};
            DataTable dt = OracleDataAccess.ExecuteDataTable("GEOSIGA.PKG_SIGA_CTL_CURSO_AVALIA_QGIS.SP_SELECT", parametros);

            if (dt.Rows.Count > 0)
            {
                DataRow dr = dt.Rows[0];
                return new CursoAvaliacaoInfo(dr["ID"].ToString()
                                            , dr["NOM_NOME"].ToString()
                                            , dr["DSC_EMAIL"].ToString()
                                            , dr["DSC_HIERARQUIA"].ToString()
                                            , dr["NUM_MES"].ToString()
                                            , dr["NUM_ANO"].ToString()
                                            , dr["NOM_INSTRUTOR"].ToString()
                                            , dr["IND_CONHEC_INI"].ToString()
                                            , dr["IND_CONHEC_FIM"].ToString()
                                            , dr["IND_OBJ_CLAROS"].ToString()
                                            , dr["IND_CONTEUDO_ORG"].ToString()
                                            , dr["IND_CARGA_CURSO"].ToString()
                                            , dr["IND_EXPEC_ATEND"].ToString()
                                            , dr["DSC_COMENTE_RESP"].ToString()
                                            , dr["DSC_ASPEC_VALI"].ToString()
                                            , dr["DSC_MELHORAR"].ToString()
                                            , dr["DSC_SUGESTAO"].ToString()
                                            , dr["NOM_CURSO"].ToString());
            }
            else
            {
                return null;
            }
        }
        public void Incluir(CursoAvaliacaoInfo Info)
        {
            OracleConnection conn = OracleDataAccess.GetOracleConnection();
            conn.Open();
            OracleTransaction trans = conn.BeginTransaction();

            try
            {
                OracleParameter[] parametros = new OracleParameter[] {
                OracleDataAccess.CreateParameter("P_NOM_NOME", OracleDbType.Varchar2,500, ParameterDirection.Input, Info.Nome)
                ,OracleDataAccess.CreateParameter("P_DSC_EMAIL", OracleDbType.Varchar2,500, ParameterDirection.Input, Info.DscEmail)
                ,OracleDataAccess.CreateParameter("P_DSC_HIERARQUIA", OracleDbType.Varchar2,500, ParameterDirection.Input, Info.DscHierarquia)
                ,OracleDataAccess.CreateParameter("P_NUM_MES", OracleDbType.Varchar2,2, ParameterDirection.Input, Info.NumMes)
                ,OracleDataAccess.CreateParameter("P_NUM_ANO", OracleDbType.Varchar2,4, ParameterDirection.Input, Info.NumAno)
                ,OracleDataAccess.CreateParameter("P_NOM_INSTRUTOR", OracleDbType.Varchar2,100, ParameterDirection.Input, Info.NomInstrutor)
                ,OracleDataAccess.CreateParameter("P_IND_CONHEC_INI", OracleDbType.Varchar2,1, ParameterDirection.Input, Info.IndConhecIni)
                ,OracleDataAccess.CreateParameter("P_IND_CONHEC_FIM", OracleDbType.Varchar2,1, ParameterDirection.Input, Info.IndConhecFim)
                ,OracleDataAccess.CreateParameter("P_IND_OBJ_CLAROS", OracleDbType.Varchar2,1, ParameterDirection.Input, Info.IndObjClaros)
                ,OracleDataAccess.CreateParameter("P_IND_CONTEUDO_ORG", OracleDbType.Varchar2,1, ParameterDirection.Input, Info.IndConteudoOrg)
                ,OracleDataAccess.CreateParameter("P_IND_CARGA_CURSO", OracleDbType.Varchar2,1, ParameterDirection.Input, Info.IndCargaCurso)
                ,OracleDataAccess.CreateParameter("P_IND_EXPEC_ATEND", OracleDbType.Varchar2,1, ParameterDirection.Input, Info.IndExpecAtend)
                ,OracleDataAccess.CreateParameter("P_DSC_COMENTE_RESP", OracleDbType.Varchar2,1000, ParameterDirection.Input, Info.DscComenteResp)
                ,OracleDataAccess.CreateParameter("P_DSC_ASPEC_VALI", OracleDbType.Varchar2,1000, ParameterDirection.Input, Info.DscAspecVali)
                ,OracleDataAccess.CreateParameter("P_DSC_MELHORAR", OracleDbType.Varchar2,1000, ParameterDirection.Input, Info.DscMelhorar)
                ,OracleDataAccess.CreateParameter("P_DSC_SUGESTAO", OracleDbType.Varchar2,1000, ParameterDirection.Input, Info.DscSugestao)
                ,OracleDataAccess.CreateParameter("P_NOM_CURSO", OracleDbType.Varchar2,500, ParameterDirection.Input, Info.NomeCurso)};
                OracleDataAccess.ExecuteNonQuery("GEOSIGA.PKG_SIGA_CTL_CURSO_AVALIA_QGIS.SP_INSERT", parametros);
                trans.Commit();
            }
            catch (Exception ex)
            {
                trans.Rollback();
                throw ex;
            }
            finally
            {
                conn.Close();
                conn.Dispose();
            }
        }
        public DataTable Listar()
        {
            OracleParameter[] parametros = new OracleParameter[] {
            OracleDataAccess.CreateParameter("P_SIGA_CTL_CURSO_AVALIACAO", OracleDbType.RefCursor, -1, ParameterDirection.Output, null)};
            DataTable dt = OracleDataAccess.ExecuteDataTable("GEOSIGA.PKG_SIGA_CTL_CURSO_AVALIA_QGIS.SP_LIST", parametros);
            return dt;
        }
        public DataTable ComboAno()
        {
            OracleParameter[] parametros = new OracleParameter[] {
            OracleDataAccess.CreateParameter("P_SIGA_CTL_CURSO_AVALIACAO", OracleDbType.RefCursor, -1, ParameterDirection.Output, null)};
            DataTable dt = OracleDataAccess.ExecuteDataTable("GEOSIGA.PKG_SIGA_CTL_CURSO_AVALIA_QGIS.SP_COMBO_ANO", parametros);
            return dt;
        }
        public DataTable ListaPorAno(string pAno)
        {
            OracleParameter[] parametros = new OracleParameter[] {
            OracleDataAccess.CreateParameter("P_NUM_ANO", OracleDbType.Varchar2,4, ParameterDirection.Input, pAno)
            ,OracleDataAccess.CreateParameter("P_SIGA_CTL_CURSO_AVALIACAO", OracleDbType.RefCursor, -1, ParameterDirection.Output, null)};
            DataTable dt = OracleDataAccess.ExecuteDataTable("GEOSIGA.PKG_SIGA_CTL_CURSO_AVALIA_QGIS.SP_LIST_ANO", parametros);
            return dt;
        }
        public DataTable Relatorio(string pAno)
        {
            OracleParameter[] parametros = new OracleParameter[] {
            OracleDataAccess.CreateParameter("P_NUM_ANO", OracleDbType.Varchar2,4, ParameterDirection.Input, pAno)
            ,OracleDataAccess.CreateParameter("P_SIGA_CTL_CURSO_AVALIACAO", OracleDbType.RefCursor, -1, ParameterDirection.Output, null)};
            DataTable dt = OracleDataAccess.ExecuteDataTable("GEOSIGA.PKG_SIGA_CTL_CURSO_AVALIA_QGIS.SP_RELATORIO", parametros);
            return dt;
        }
    }
}