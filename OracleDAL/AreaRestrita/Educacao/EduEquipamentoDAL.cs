using Oracle.ManagedDataAccess.Client;
using Oracle.ManagedDataAccess.Types;
using PortalSiga.Model.AreaRestrita.Educacao;
using System;
using System.Data;

namespace PortalSiga.OracleDAL.AreaRestrita.Educacao
{
    public class EduEquipamentoDAL
    {
        public EduEquipamentoInfo Selecionar(string pCodigo)
        {
            OracleParameter[] parametros = new OracleParameter[] {
            OracleDataAccess.CreateParameter("P_ID", OracleDbType.Int32, 20, ParameterDirection.Input, Convert.ToInt32(pCodigo))
            ,OracleDataAccess.CreateParameter("P_EDU_EQUIPAMENTO", OracleDbType.RefCursor, -1, ParameterDirection.Output, null)};
            DataTable dt = OracleDataAccess.ExecuteDataTable("GEOSIGA.PKG_EDU_EQUIPAMENTO.SP_SELECT", parametros);

            if (dt.Rows.Count > 0)
            {
                DataRow dr = dt.Rows[0];

                string tipoGeometria = null;
                string lat = dr.Table.Columns.Contains("DSC_LATITUDE") ? dr["DSC_LATITUDE"].ToString() : "";
                string lon = dr.Table.Columns.Contains("DSC_LONGITUDE") ? dr["DSC_LONGITUDE"].ToString() : "";
                string codLog = dr["COD_LOGRADOURO"].ToString();
                string numLog = dr["NUM_LOGRADOURO"].ToString();

                if (!string.IsNullOrWhiteSpace(lat) && !string.IsNullOrWhiteSpace(lon))
                    tipoGeometria = "LatLong";
                else if (!string.IsNullOrWhiteSpace(codLog) && !string.IsNullOrWhiteSpace(numLog))
                    tipoGeometria = "LogNum";

                return new EduEquipamentoInfo(dr["ID"].ToString()
                                            , dr["NOM_EQUIPAMENTO"].ToString()
                                            , dr["NUM_TELEFONE"].ToString()
                                            , dr["DSC_EMAIL"].ToString()
                                            , dr["IND_TPO_EQUIPAMENTO"].ToString()
                                            , dr["IND_TPO_ENSINO"].ToString()
                                            , dr["IND_ATIVO"].ToString()
                                            , dr["COD_BAIRRO"].ToString()
                                            , dr["NOM_LOG"].ToString()
                                            , dr["COD_LOGRADOURO"].ToString()
                                            , dr["NUM_LOGRADOURO"].ToString()
                                            , dr["NUM_CIE"].ToString()
                                            , dr["COD_IE"].ToString()
                                            , dr["NOM_SIGLA"].ToString()
                                            , dr["DSC_CATEGORIA"].ToString()
                                            , dr["DSC_EMEC"].ToString()
                                            , dr["DSC_COMPL"].ToString()
                                            , dr["NUM_CAPACID_TOTAL"].ToString()
                                            , dr["NUM_PRE_CAPACID_TOTAL"].ToString()
                                            , dr["NUM_FUND_1_CAPAC_TOTAL"].ToString()
                                            , dr["NUM_PRE_VAGAS_DISP"].ToString()
                                            , dr["NUM_FUND_1_VAGAS_DISP"].ToString()
                                            , dr["NUM_VAGAS_DISP"].ToString()
                                            , dr["NUM_LISTA_ESPERA"].ToString()
                                            , dr["NUM_CLASSES"].ToString()
                                            , dr["NUM_CAPACID_CLASSE"].ToString()
                                            , dr["DSC_LATITUDE"].ToString()
                                            , dr["DSC_LONGITUDE"].ToString()
                                            , dr["FUNCIONAMENTO"].ToString()
                                            , dr["FUNC_SEG"].ToString()
                                            , dr["FUNC_TER"].ToString()
                                            , dr["FUNC_QUA"].ToString()
                                            , dr["FUNC_QUI"].ToString()
                                            , dr["FUNC_SEX"].ToString()
                                            , dr["FUNC_SAB"].ToString()
                                            , dr["FUNC_DOM"].ToString()
                                            , dr["DSC_CEP_DIGITAL"].ToString()
                                            , tipoGeometria);
            }
            else
            {
                return null;
            }
        }
        public int Incluir(EduEquipamentoInfo Info)
        {
            int retornoId = -1;
            OracleConnection conn = OracleDataAccess.GetOracleConnection();
            conn.Open();
            OracleTransaction trans = conn.BeginTransaction();

            try
            {
                OracleParameter pIdGerado = new OracleParameter();
                pIdGerado.ParameterName = "P_EDU_EQUIPAMENTO";
                pIdGerado.OracleDbType = OracleDbType.RefCursor;
                pIdGerado.Direction = ParameterDirection.Output;

                OracleParameter[] parametros = new OracleParameter[] {
                 OracleDataAccess.CreateParameter("NOM_EQUIPAMENTO", OracleDbType.Varchar2,254, ParameterDirection.Input, Info.NomEquipamento)
                ,OracleDataAccess.CreateParameter("NUM_TELEFONE", OracleDbType.Varchar2,254, ParameterDirection.Input, Info.NumTelefone)
                ,OracleDataAccess.CreateParameter("DSC_EMAIL", OracleDbType.Varchar2,254, ParameterDirection.Input, Info.DscEmail)
                ,OracleDataAccess.CreateParameter("IND_TPO_EQUIPAMENTO", OracleDbType.Int32,50, ParameterDirection.Input, Info.IndTpoEquipamento == "" ? (object)DBNull.Value : Convert.ToInt32(Info.IndTpoEquipamento))
                ,OracleDataAccess.CreateParameter("IND_TPO_ENSINO", OracleDbType.Int32,50, ParameterDirection.Input, Info.IndTpoEnsino == "" ? (object)DBNull.Value : Convert.ToInt32(Info.IndTpoEnsino))
                ,OracleDataAccess.CreateParameter("IND_ATIVO", OracleDbType.Int32,50, ParameterDirection.Input, Info.IndAtivo == "" ? (object)DBNull.Value : Convert.ToInt32(Info.IndAtivo))
                ,OracleDataAccess.CreateParameter("COD_BAIRRO", OracleDbType.Int32,50, ParameterDirection.Input, Info.CodBairro == "" ? (object)DBNull.Value : Convert.ToInt32(Info.CodBairro))
                ,OracleDataAccess.CreateParameter("COD_LOGRADOURO", OracleDbType.Int32,50, ParameterDirection.Input, Info.CodLog == "" ? (object)DBNull.Value : Convert.ToInt32(Info.CodLog))
                ,OracleDataAccess.CreateParameter("NUM_LOGRADOURO", OracleDbType.Int32,50, ParameterDirection.Input, Info.NumLog == "" ? (object)DBNull.Value : Convert.ToInt32(Info.NumLog))
                ,OracleDataAccess.CreateParameter("NUM_CIE", OracleDbType.Varchar2,254, ParameterDirection.Input, Info.NumCie)
                ,OracleDataAccess.CreateParameter("COD_IE", OracleDbType.Int32,254, ParameterDirection.Input, Info.CodIe == "" ? (object)DBNull.Value : Convert.ToInt32(Info.CodIe))
                ,OracleDataAccess.CreateParameter("NOM_SIGLA", OracleDbType.Varchar2,254, ParameterDirection.Input, Info.NomSigla)
                ,OracleDataAccess.CreateParameter("DSC_CATEGORIA", OracleDbType.Varchar2,254, ParameterDirection.Input, Info.DscCategoria)
                ,OracleDataAccess.CreateParameter("DSC_EMEC", OracleDbType.Varchar2,254, ParameterDirection.Input, Info.DscEmec)
                ,OracleDataAccess.CreateParameter("DSC_COMPL", OracleDbType.Varchar2,254, ParameterDirection.Input, Info.DscCompl)
                ,OracleDataAccess.CreateParameter("NUM_CAPACID_TOTAL", OracleDbType.Int32,50, ParameterDirection.Input, Info.NumCapacidTotal == "" ? (object)DBNull.Value : Convert.ToInt32(Info.NumCapacidTotal))
                ,OracleDataAccess.CreateParameter("NUM_PRE_CAPACID_TOTAL", OracleDbType.Int32,50, ParameterDirection.Input, Info.NumPreCapacidTotal == "" ? (object)DBNull.Value : Convert.ToInt32(Info.NumPreCapacidTotal))
                ,OracleDataAccess.CreateParameter("NUM_FUND_1_CAPAC_TOTAL", OracleDbType.Int32,50, ParameterDirection.Input,Info.NumFundCapacTotal == "" ? (object)DBNull.Value :  Convert.ToInt32(Info.NumFundCapacTotal))
                ,OracleDataAccess.CreateParameter("NUM_PRE_VAGAS_DISP", OracleDbType.Int32,50, ParameterDirection.Input,  Info.NumPreVagasDisp == "" ? (object)DBNull.Value :Convert.ToInt32(Info.NumPreVagasDisp))
                ,OracleDataAccess.CreateParameter("NUM_FUND_1_VAGAS_DISP", OracleDbType.Int32,50, ParameterDirection.Input,  Info.NumFundVagasDisp == "" ? (object)DBNull.Value :Convert.ToInt32(Info.NumFundVagasDisp))
                ,OracleDataAccess.CreateParameter("NUM_VAGAS_DISP", OracleDbType.Int32,50, ParameterDirection.Input,  Info.NumVagasDisp == "" ? (object)DBNull.Value :Convert.ToInt32(Info.NumVagasDisp))
                ,OracleDataAccess.CreateParameter("NUM_LISTA_ESPERA", OracleDbType.Int32,50, ParameterDirection.Input, Info.NumListaEspera == "" ? (object)DBNull.Value : Convert.ToInt32(Info.NumListaEspera))
                ,OracleDataAccess.CreateParameter("NUM_CLASSES", OracleDbType.Int32,50, ParameterDirection.Input,  Info.NumClasses == "" ? (object)DBNull.Value :Convert.ToInt32(Info.NumClasses))
                ,OracleDataAccess.CreateParameter("NUM_CAPACID_CLASSE", OracleDbType.Int32,50, ParameterDirection.Input, Info.NumCapacidClasse == "" ? (object)DBNull.Value : Convert.ToInt32(Info.NumCapacidClasse))
                ,OracleDataAccess.CreateParameter("DSC_LATITUDE", OracleDbType.Varchar2,254, ParameterDirection.Input, Info.DscLatitude)
                ,OracleDataAccess.CreateParameter("DSC_LONGITUDE", OracleDbType.Varchar2,254, ParameterDirection.Input, Info.DscLongitude)
                , OracleDataAccess.CreateParameter("P_DSC_FUNCIONAMENTO", OracleDbType.Varchar2, 150, ParameterDirection.Input, Info.DscFunc)
                , OracleDataAccess.CreateParameter("P_DSC_FUNC_SEG", OracleDbType.Varchar2, 150, ParameterDirection.Input, Info.DscFuncSeg)
                , OracleDataAccess.CreateParameter("P_DSC_FUNC_TER", OracleDbType.Varchar2, 150, ParameterDirection.Input, Info.DscFuncTer)
                , OracleDataAccess.CreateParameter("P_DSC_FUNC_QUA", OracleDbType.Varchar2, 150, ParameterDirection.Input, Info.DscFuncQua)
                , OracleDataAccess.CreateParameter("P_DSC_FUNC_QUI", OracleDbType.Varchar2, 150, ParameterDirection.Input, Info.DscFuncQui)
                , OracleDataAccess.CreateParameter("P_DSC_FUNC_SEX", OracleDbType.Varchar2, 150, ParameterDirection.Input, Info.DscFuncSex)
                , OracleDataAccess.CreateParameter("P_DSC_FUNC_SAB", OracleDbType.Varchar2, 150, ParameterDirection.Input, Info.DscFuncSab)
                , OracleDataAccess.CreateParameter("P_DSC_FUNC_DOM", OracleDbType.Varchar2, 150, ParameterDirection.Input, Info.DscFuncDom)
                ,OracleDataAccess.CreateParameter("P_TPO_GEOMETRIA", OracleDbType.Varchar2, 150, ParameterDirection.Input,Info.TpoGeometria)
                ,OracleDataAccess.CreateParameter("P_DSC_CEP_DIGITAL", OracleDbType.Varchar2, 150, ParameterDirection.Input,Info.CepDigital)
                ,pIdGerado};
                OracleDataAccess.ExecuteNonQuery("GEOSIGA.PKG_EDU_EQUIPAMENTO.SP_INSERT", parametros, conn, trans);
                // Obtendo o valor do cursor retornado
                OracleDataReader reader = ((OracleRefCursor)pIdGerado.Value).GetDataReader();
                if (reader.Read())
                {
                    retornoId = Convert.ToInt32(reader[0]);
                }
                reader.Close();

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

            return retornoId;
        }
        public void Alterar(EduEquipamentoInfo Info)
        {
            OracleConnection conn = OracleDataAccess.GetOracleConnection();
            conn.Open();
            OracleTransaction trans = conn.BeginTransaction();

            try
            {
                OracleParameter[] parametros = new OracleParameter[] {
                 OracleDataAccess.CreateParameter("P_ID", OracleDbType.Int32,10, ParameterDirection.Input, Convert.ToInt32(Info.Id))
                ,OracleDataAccess.CreateParameter("NOM_EQUIPAMENTO", OracleDbType.Varchar2,254, ParameterDirection.Input, Info.NomEquipamento)
                ,OracleDataAccess.CreateParameter("NUM_TELEFONE", OracleDbType.Varchar2,254, ParameterDirection.Input, Info.NumTelefone)
                ,OracleDataAccess.CreateParameter("DSC_EMAIL", OracleDbType.Varchar2,254, ParameterDirection.Input, Info.DscEmail)
                ,OracleDataAccess.CreateParameter("IND_TPO_EQUIPAMENTO", OracleDbType.Int32,50, ParameterDirection.Input, Info.IndTpoEquipamento == "" ? (object)DBNull.Value : Convert.ToInt32(Info.IndTpoEquipamento))
                ,OracleDataAccess.CreateParameter("IND_TPO_ENSINO", OracleDbType.Int32,50, ParameterDirection.Input, Info.IndTpoEnsino == "" ? (object)DBNull.Value : Convert.ToInt32(Info.IndTpoEnsino))
                ,OracleDataAccess.CreateParameter("IND_ATIVO", OracleDbType.Int32,50, ParameterDirection.Input, Info.IndAtivo == "" ? (object)DBNull.Value : Convert.ToInt32(Info.IndAtivo))
                ,OracleDataAccess.CreateParameter("COD_BAIRRO", OracleDbType.Int32,50, ParameterDirection.Input, Info.CodBairro == "" ? (object)DBNull.Value : Convert.ToInt32(Info.CodBairro))
                ,OracleDataAccess.CreateParameter("COD_LOGRADOURO", OracleDbType.Int32,50, ParameterDirection.Input, Info.CodLog == "" ? (object)DBNull.Value : Convert.ToInt32(Info.CodLog))
                ,OracleDataAccess.CreateParameter("NUM_LOGRADOURO", OracleDbType.Int32,50, ParameterDirection.Input, Info.NumLog == "" ? (object)DBNull.Value : Convert.ToInt32(Info.NumLog))
                ,OracleDataAccess.CreateParameter("NUM_CIE", OracleDbType.Varchar2,254, ParameterDirection.Input, Info.NumCie)
                ,OracleDataAccess.CreateParameter("COD_IE", OracleDbType.Int32,254, ParameterDirection.Input, Info.CodIe == "" ? (object)DBNull.Value : Convert.ToInt32(Info.CodIe))
                ,OracleDataAccess.CreateParameter("NOM_SIGLA", OracleDbType.Varchar2,254, ParameterDirection.Input, Info.NomSigla)
                ,OracleDataAccess.CreateParameter("DSC_CATEGORIA", OracleDbType.Varchar2,254, ParameterDirection.Input, Info.DscCategoria)
                ,OracleDataAccess.CreateParameter("DSC_EMEC", OracleDbType.Varchar2,254, ParameterDirection.Input, Info.DscEmec)
                ,OracleDataAccess.CreateParameter("DSC_COMPL", OracleDbType.Varchar2,254, ParameterDirection.Input, Info.DscCompl)
                ,OracleDataAccess.CreateParameter("NUM_CAPACID_TOTAL", OracleDbType.Int32,50, ParameterDirection.Input, Info.NumCapacidTotal == "" ? (object)DBNull.Value : Convert.ToInt32(Info.NumCapacidTotal))
                ,OracleDataAccess.CreateParameter("NUM_PRE_CAPACID_TOTAL", OracleDbType.Int32,50, ParameterDirection.Input, Info.NumPreCapacidTotal == "" ? (object)DBNull.Value : Convert.ToInt32(Info.NumPreCapacidTotal))
                ,OracleDataAccess.CreateParameter("NUM_FUND_1_CAPAC_TOTAL", OracleDbType.Int32,50, ParameterDirection.Input,Info.NumFundCapacTotal == "" ? (object)DBNull.Value :  Convert.ToInt32(Info.NumFundCapacTotal))
                ,OracleDataAccess.CreateParameter("NUM_PRE_VAGAS_DISP", OracleDbType.Int32,50, ParameterDirection.Input,  Info.NumPreVagasDisp == "" ? (object)DBNull.Value :Convert.ToInt32(Info.NumPreVagasDisp))
                ,OracleDataAccess.CreateParameter("NUM_FUND_1_VAGAS_DISP", OracleDbType.Int32,50, ParameterDirection.Input,  Info.NumFundVagasDisp == "" ? (object)DBNull.Value :Convert.ToInt32(Info.NumFundVagasDisp))
                ,OracleDataAccess.CreateParameter("NUM_VAGAS_DISP", OracleDbType.Int32,50, ParameterDirection.Input,  Info.NumVagasDisp == "" ? (object)DBNull.Value :Convert.ToInt32(Info.NumVagasDisp))
                ,OracleDataAccess.CreateParameter("NUM_LISTA_ESPERA", OracleDbType.Int32,50, ParameterDirection.Input, Info.NumListaEspera == "" ? (object)DBNull.Value : Convert.ToInt32(Info.NumListaEspera))
                ,OracleDataAccess.CreateParameter("NUM_CLASSES", OracleDbType.Int32,50, ParameterDirection.Input,  Info.NumClasses == "" ? (object)DBNull.Value :Convert.ToInt32(Info.NumClasses))
                ,OracleDataAccess.CreateParameter("NUM_CAPACID_CLASSE", OracleDbType.Int32,50, ParameterDirection.Input, Info.NumCapacidClasse == "" ? (object)DBNull.Value : Convert.ToInt32(Info.NumCapacidClasse))
                ,OracleDataAccess.CreateParameter("DSC_LATITUDE", OracleDbType.Varchar2,254, ParameterDirection.Input, Info.DscLatitude)
                , OracleDataAccess.CreateParameter("DSC_LONGITUDE", OracleDbType.Varchar2,254, ParameterDirection.Input, Info.DscLongitude)
                , OracleDataAccess.CreateParameter("P_DSC_FUNCIONAMENTO", OracleDbType.Varchar2, 150, ParameterDirection.Input, Info.DscFunc)
                , OracleDataAccess.CreateParameter("P_DSC_FUNC_SEG", OracleDbType.Varchar2, 150, ParameterDirection.Input, Info.DscFuncSeg)
                , OracleDataAccess.CreateParameter("P_DSC_FUNC_TER", OracleDbType.Varchar2, 150, ParameterDirection.Input, Info.DscFuncTer)
                , OracleDataAccess.CreateParameter("P_DSC_FUNC_QUA", OracleDbType.Varchar2, 150, ParameterDirection.Input, Info.DscFuncQua)
                , OracleDataAccess.CreateParameter("P_DSC_FUNC_QUI", OracleDbType.Varchar2, 150, ParameterDirection.Input, Info.DscFuncQui)
                , OracleDataAccess.CreateParameter("P_DSC_FUNC_SEX", OracleDbType.Varchar2, 150, ParameterDirection.Input, Info.DscFuncSex)
                , OracleDataAccess.CreateParameter("P_DSC_FUNC_SAB", OracleDbType.Varchar2, 150, ParameterDirection.Input, Info.DscFuncSab)
                , OracleDataAccess.CreateParameter("P_DSC_FUNC_DOM", OracleDbType.Varchar2, 150, ParameterDirection.Input, Info.DscFuncDom)
                ,OracleDataAccess.CreateParameter("P_TPO_GEOMETRIA", OracleDbType.Varchar2, 150, ParameterDirection.Input,Info.TpoGeometria)
                ,OracleDataAccess.CreateParameter("P_DSC_CEP_DIGITAL", OracleDbType.Varchar2, 150, ParameterDirection.Input,Info.CepDigital)
                };
                OracleDataAccess.ExecuteNonQuery("GEOSIGA.PKG_EDU_EQUIPAMENTO.SP_UPDATE", parametros, conn, trans);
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
        public DataTable Pesquisar(string pCodigo)
        {
            OracleParameter[] parametros = new OracleParameter[] {
            OracleDataAccess.CreateParameter("P_NOME", OracleDbType.Varchar2, 150, ParameterDirection.Input,(pCodigo))
            ,OracleDataAccess.CreateParameter("P_EDU_EQUIPAMENTO", OracleDbType.RefCursor, -1, ParameterDirection.Output, null)};
            DataTable dt = OracleDataAccess.ExecuteDataTable("GEOSIGA.PKG_EDU_EQUIPAMENTO.SP_SEARCH", parametros);

            return dt;
        }
        public DataTable Listar()
        {
            OracleParameter[] parametros = new OracleParameter[] {
            OracleDataAccess.CreateParameter("P_EDU_EQUIPAMENTO", OracleDbType.RefCursor, -1, ParameterDirection.Output, null)};
            DataTable dt = OracleDataAccess.ExecuteDataTable("GEOSIGA.PKG_EDU_EQUIPAMENTO.SP_LIST", parametros);
            return dt;
        }
        public DataTable ListarTipos()
        {
            OracleParameter[] parametros = new OracleParameter[] {
            OracleDataAccess.CreateParameter("P_EDU_EQUIPAMENTO", OracleDbType.RefCursor, -1, ParameterDirection.Output, null)};
            DataTable dt = OracleDataAccess.ExecuteDataTable("GEOSIGA.PKG_EDU_EQUIPAMENTO.SP_COMBO_TPO_EQUIP", parametros);
            return dt;
        }
        public DataTable ListarEnsinos()
        {
            OracleParameter[] parametros = new OracleParameter[] {
            OracleDataAccess.CreateParameter("P_EDU_EQUIPAMENTO", OracleDbType.RefCursor, -1, ParameterDirection.Output, null)};
            DataTable dt = OracleDataAccess.ExecuteDataTable("GEOSIGA.PKG_EDU_EQUIPAMENTO.SP_COMBO_TPO_ENSINO", parametros);
            return dt;
        }
        public DataTable ListarHorarios()
        {
            OracleParameter[] parametros = new OracleParameter[] {
            OracleDataAccess.CreateParameter("P_EDU_EQUIPAMENTO", OracleDbType.RefCursor, -1, ParameterDirection.Output, null)};
            DataTable dt = OracleDataAccess.ExecuteDataTable("GEOSIGA.PKG_EDU_EQUIPAMENTO.SP_COMBO_TPO_HORARIO", parametros);
            return dt;
        }
        public void Deletar(string pCodigo)
        {
            OracleConnection conn = OracleDataAccess.GetOracleConnection();
            conn.Open();
            OracleTransaction trans = conn.BeginTransaction();

            try
            {
                OracleParameter[] parametros = new OracleParameter[] {
                OracleDataAccess.CreateParameter("P_ID", OracleDbType.Int32, 500, ParameterDirection.Input, Convert.ToInt32(pCodigo))};
                OracleDataAccess.ExecuteNonQuery("GEOSIGA.PKG_EDU_EQUIPAMENTO.SP_DELETE", parametros, conn, trans);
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

        public void IncluirCateg(string pIdEquip, string pIdTipo)
        {
            OracleParameter[] parametros = new OracleParameter[] {
            OracleDataAccess.CreateParameter("P_ID_EQUIP", OracleDbType.Int32,100, ParameterDirection.Input, Convert.ToInt32(pIdEquip))
            ,OracleDataAccess.CreateParameter("P_ID_TIPO", OracleDbType.Int32,100, ParameterDirection.Input, Convert.ToInt32(pIdTipo))};
            OracleDataAccess.ExecuteNonQuery("GEOSIGA.PKG_EDU_EQUIPAMENTO.SP_INSERT_CATEG", parametros);
        }
        public void RemoverCateg(string pCodId)
        {
            OracleParameter[] parametros = new OracleParameter[] {
            OracleDataAccess.CreateParameter("P_ID", OracleDbType.Int32,100, ParameterDirection.Input, Convert.ToInt32(pCodId))};
            OracleDataAccess.ExecuteNonQuery("GEOSIGA.PKG_EDU_EQUIPAMENTO.SP_DELETE_CATEG", parametros);
        }
        public DataTable ListarCategorias()
        {
            OracleParameter[] parametros = new OracleParameter[] {
            OracleDataAccess.CreateParameter("P_EDU_EQUIPAMENTO", OracleDbType.RefCursor,-1,ParameterDirection.Output ,null)};
            DataTable dtLista = OracleDataAccess.ExecuteDataTable("GEOSIGA.PKG_EDU_EQUIPAMENTO.SP_COMBO_TPO_CATEG", parametros);
            return dtLista;
        }
        public DataTable ListarCateg(string pIdEquip)
        {
            OracleParameter[] parametros = new OracleParameter[] {
            OracleDataAccess.CreateParameter("P_ID_EQUIP", OracleDbType.Int32,100, ParameterDirection.Input, Convert.ToInt32(pIdEquip))
            ,OracleDataAccess.CreateParameter("P_EDU_EQUIPAMENTO", OracleDbType.RefCursor,-1,ParameterDirection.Output ,null)};
            DataTable dtLista = OracleDataAccess.ExecuteDataTable("GEOSIGA.PKG_EDU_EQUIPAMENTO.SP_LIST_CATEG", parametros);
            return dtLista;
        }
        
    }
}