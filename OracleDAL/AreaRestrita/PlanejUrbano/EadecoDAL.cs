using System;
using System.Data;
using Oracle.ManagedDataAccess.Client;
using PortalSiga.OracleDAL;
using PortalSiga.Model.AreaRestrita.PlanejUrbano;
using Oracle.ManagedDataAccess.Types;

namespace PortalSiga.OracleDAL.AreaRestrita.PlanejUrbano
{
    public class EadecoDAL
    {
        public int Incluir(EadecoInfo Info)
        {
            int retornoId = -1;
            OracleConnection conn = OracleDataAccess.GetOracleConnection();
            conn.Open();
            OracleTransaction trans = conn.BeginTransaction();

            try
            {

                OracleParameter pIdGerado = new OracleParameter();
                pIdGerado.ParameterName = "P_DPU_EADECO";
                pIdGerado.OracleDbType = OracleDbType.RefCursor;
                pIdGerado.Direction = ParameterDirection.Output;

                OracleParameter[] parametros = new OracleParameter[] {
                OracleDataAccess.CreateParameter("P_COD_CATEGORIA", OracleDbType.Int32,100, ParameterDirection.Input, Convert.ToInt32(Info.COD_CATEGORIA))
                ,OracleDataAccess.CreateParameter("P_TITULO", OracleDbType.Varchar2,500, ParameterDirection.Input, Info.TITULO)
                ,OracleDataAccess.CreateParameter("P_DESCRICAO", OracleDbType.Varchar2,1000, ParameterDirection.Input, Info.DESCRICAO)
                ,OracleDataAccess.CreateParameter("P_DSC_LOCALIZACAO", OracleDbType.Varchar2,500, ParameterDirection.Input, Info.DSC_LOCALIZACAO)
                ,OracleDataAccess.CreateParameter("P_COD_LOGRAD", OracleDbType.Int32,100, ParameterDirection.Input, Convert.ToInt32(Info.COD_LOGRAD))
                ,OracleDataAccess.CreateParameter("P_NOM_LOGRAD", OracleDbType.Varchar2,500, ParameterDirection.Input, Info.NOM_LOGRAD)
                ,OracleDataAccess.CreateParameter("P_COD_BAIRRO", OracleDbType.Int32,100, ParameterDirection.Input, Convert.ToInt32(Info.COD_BAIRRO))
                ,OracleDataAccess.CreateParameter("P_NOM_BAIRRO", OracleDbType.Varchar2,500, ParameterDirection.Input, Info.NOM_BAIRRO)
                ,OracleDataAccess.CreateParameter("P_NOM_LOTEAMENTO", OracleDbType.Varchar2,200, ParameterDirection.Input, Info.NOM_LOTEAMENTO)
                ,OracleDataAccess.CreateParameter("P_COD_SETOR", OracleDbType.Varchar2,200, ParameterDirection.Input, Info.COD_SETOR)
                ,OracleDataAccess.CreateParameter("P_COD_QUADRA", OracleDbType.Varchar2,200, ParameterDirection.Input, Info.COD_QUADRA)
                ,OracleDataAccess.CreateParameter("P_COD_LOTE", OracleDbType.Varchar2,200, ParameterDirection.Input, Info.COD_LOTE)
                ,OracleDataAccess.CreateParameter("P_NOM_ARQUIVO", OracleDbType.Varchar2,500, ParameterDirection.Input, Info.NOM_ARQUIVO)
                ,OracleDataAccess.CreateParameter("P_URL_ARQUIVO", OracleDbType.Varchar2,500, ParameterDirection.Input, Info.URL_ARQUIVO)
                ,OracleDataAccess.CreateParameter("P_MES_ARQUIVO", OracleDbType.Varchar2,200, ParameterDirection.Input, Info.MES_ARQUIVO)
                ,OracleDataAccess.CreateParameter("P_ANO_ARQUIVO", OracleDbType.Varchar2,200, ParameterDirection.Input, Info.ANO_ARQUIVO)
                ,OracleDataAccess.CreateParameter("P_NOM_TUBO", OracleDbType.Varchar2,200, ParameterDirection.Input, Info.NOM_TUBO)
                ,OracleDataAccess.CreateParameter("P_NOM_AUTOR", OracleDbType.Varchar2,200, ParameterDirection.Input, Info.NOM_AUTOR)
                ,OracleDataAccess.CreateParameter("P_NOM_DESENHISTA", OracleDbType.Varchar2,200, ParameterDirection.Input, Info.NOM_DESENHISTA)
                ,OracleDataAccess.CreateParameter("P_COD_MATERIAL", OracleDbType.Varchar2,200, ParameterDirection.Input, Info.COD_MATERIAL)
                ,OracleDataAccess.CreateParameter("P_NOM_CLASSE", OracleDbType.Varchar2,200, ParameterDirection.Input, Info.NOM_CLASSE)
                ,OracleDataAccess.CreateParameter("P_NOM_TIPO", OracleDbType.Varchar2,200, ParameterDirection.Input, Info.NOM_TIPO)
                ,OracleDataAccess.CreateParameter("P_FLH_REVISAO", OracleDbType.Varchar2,200, ParameterDirection.Input, Info.FLH_REVISAO)
                ,OracleDataAccess.CreateParameter("P_DTA_REVISAO", OracleDbType.Varchar2,200, ParameterDirection.Input, Info.DTA_REVISAO)
                ,OracleDataAccess.CreateParameter("P_NOM_ESCALA", OracleDbType.Varchar2,200, ParameterDirection.Input, Info.NOM_ESCALA)
                ,OracleDataAccess.CreateParameter("P_IND_EXIBE", OracleDbType.Varchar2,200, ParameterDirection.Input, Info.IND_EXIBE)
                ,OracleDataAccess.CreateParameter("P_OBSERVACAO", OracleDbType.Varchar2,4000, ParameterDirection.Input, Info.OBSERVACAO)
                ,OracleDataAccess.CreateParameter("P_DTA_CADASTRO", OracleDbType.Varchar2,200, ParameterDirection.Input, Info.DTA_CADASTRO)
                ,OracleDataAccess.CreateParameter("P_COD_DESENHO", OracleDbType.Varchar2,4000, ParameterDirection.Input, Info.COD_DESENHO)
                ,OracleDataAccess.CreateParameter("P_USR_CADASTRO", OracleDbType.Varchar2,400, ParameterDirection.Input, Info.USR_CADASTRO)
                ,OracleDataAccess.CreateParameter("P_DTA_ALTERACAO", OracleDbType.Varchar2,200, ParameterDirection.Input, Info.DTA_ALTERACAO)
                ,OracleDataAccess.CreateParameter("P_USR_ALTERACAO", OracleDbType.Varchar2,400, ParameterDirection.Input, Info.USR_ALTERACAO)
                ,pIdGerado};
                OracleDataAccess.ExecuteNonQuery("GEOSIGA.PKG_DPU_EADECO.SP_INSERT", parametros, conn, trans);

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
        public void Alterar(EadecoInfo Info)
        {
            OracleConnection conn = OracleDataAccess.GetOracleConnection();
            conn.Open();
            OracleTransaction trans = conn.BeginTransaction();

            try
            {
                OracleParameter[] parametros = new OracleParameter[] {
                OracleDataAccess.CreateParameter("P_SEQ_ID", OracleDbType.Int32,100, ParameterDirection.Input, Convert.ToInt32(Info.SEQ_ID))
                ,OracleDataAccess.CreateParameter("P_COD_CATEGORIA", OracleDbType.Int32,100, ParameterDirection.Input, Convert.ToInt32(Info.COD_CATEGORIA))
                ,OracleDataAccess.CreateParameter("P_TITULO", OracleDbType.Varchar2,500, ParameterDirection.Input, Info.TITULO)
                ,OracleDataAccess.CreateParameter("P_DESCRICAO", OracleDbType.Varchar2,1000, ParameterDirection.Input, Info.DESCRICAO)
                ,OracleDataAccess.CreateParameter("P_DSC_LOCALIZACAO", OracleDbType.Varchar2,500, ParameterDirection.Input, Info.DSC_LOCALIZACAO)
                ,OracleDataAccess.CreateParameter("P_COD_LOGRAD", OracleDbType.Int32,100, ParameterDirection.Input, Convert.ToInt32(Info.COD_LOGRAD))
                ,OracleDataAccess.CreateParameter("P_NOM_LOGRAD", OracleDbType.Varchar2,500, ParameterDirection.Input, Info.NOM_LOGRAD)
                ,OracleDataAccess.CreateParameter("P_COD_BAIRRO", OracleDbType.Int32,100, ParameterDirection.Input, Convert.ToInt32(Info.COD_BAIRRO))
                ,OracleDataAccess.CreateParameter("P_NOM_BAIRRO", OracleDbType.Varchar2,500, ParameterDirection.Input, Info.NOM_BAIRRO)
                ,OracleDataAccess.CreateParameter("P_NOM_LOTEAMENTO", OracleDbType.Varchar2,200, ParameterDirection.Input, Info.NOM_LOTEAMENTO)
                ,OracleDataAccess.CreateParameter("P_COD_SETOR", OracleDbType.Varchar2,200, ParameterDirection.Input, Info.COD_SETOR)
                ,OracleDataAccess.CreateParameter("P_COD_QUADRA", OracleDbType.Varchar2,200, ParameterDirection.Input, Info.COD_QUADRA)
                ,OracleDataAccess.CreateParameter("P_COD_LOTE", OracleDbType.Varchar2,200, ParameterDirection.Input, Info.COD_LOTE)
                ,OracleDataAccess.CreateParameter("P_NOM_ARQUIVO", OracleDbType.Varchar2,500, ParameterDirection.Input, Info.NOM_ARQUIVO)
                ,OracleDataAccess.CreateParameter("P_URL_ARQUIVO", OracleDbType.Varchar2,500, ParameterDirection.Input, Info.URL_ARQUIVO)
                ,OracleDataAccess.CreateParameter("P_MES_ARQUIVO", OracleDbType.Varchar2,200, ParameterDirection.Input, Info.MES_ARQUIVO)
                ,OracleDataAccess.CreateParameter("P_ANO_ARQUIVO", OracleDbType.Varchar2,200, ParameterDirection.Input, Info.ANO_ARQUIVO)
                ,OracleDataAccess.CreateParameter("P_NOM_TUBO", OracleDbType.Varchar2,200, ParameterDirection.Input, Info.NOM_TUBO)
                ,OracleDataAccess.CreateParameter("P_NOM_AUTOR", OracleDbType.Varchar2,200, ParameterDirection.Input, Info.NOM_AUTOR)
                ,OracleDataAccess.CreateParameter("P_NOM_DESENHISTA", OracleDbType.Varchar2,200, ParameterDirection.Input, Info.NOM_DESENHISTA)
                ,OracleDataAccess.CreateParameter("P_COD_MATERIAL", OracleDbType.Varchar2,200, ParameterDirection.Input, Info.COD_MATERIAL)
                ,OracleDataAccess.CreateParameter("P_NOM_CLASSE", OracleDbType.Varchar2,200, ParameterDirection.Input, Info.NOM_CLASSE)
                ,OracleDataAccess.CreateParameter("P_NOM_TIPO", OracleDbType.Varchar2,200, ParameterDirection.Input, Info.NOM_TIPO)
                ,OracleDataAccess.CreateParameter("P_FLH_REVISAO", OracleDbType.Varchar2,200, ParameterDirection.Input, Info.FLH_REVISAO)
                ,OracleDataAccess.CreateParameter("P_DTA_REVISAO", OracleDbType.Varchar2,200, ParameterDirection.Input, Info.DTA_REVISAO)
                ,OracleDataAccess.CreateParameter("P_NOM_ESCALA", OracleDbType.Varchar2,200, ParameterDirection.Input, Info.NOM_ESCALA)
                ,OracleDataAccess.CreateParameter("P_IND_EXIBE", OracleDbType.Varchar2,200, ParameterDirection.Input, Info.IND_EXIBE)
                ,OracleDataAccess.CreateParameter("P_OBSERVACAO", OracleDbType.Varchar2,4000, ParameterDirection.Input, Info.OBSERVACAO)
                ,OracleDataAccess.CreateParameter("P_COD_DESENHO", OracleDbType.Varchar2,4000, ParameterDirection.Input, Info.COD_DESENHO)};
                OracleDataAccess.ExecuteNonQuery("GEOSIGA.PKG_DPU_EADECO.SP_UPDATE", parametros, conn, trans);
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
        public void AlterarSemImagem(EadecoInfo Info)
        {
            OracleConnection conn = OracleDataAccess.GetOracleConnection();
            conn.Open();
            OracleTransaction trans = conn.BeginTransaction();

            try
            {
                OracleParameter[] parametros = new OracleParameter[] {
                OracleDataAccess.CreateParameter("P_SEQ_ID", OracleDbType.Varchar2,100, ParameterDirection.Input, Info.SEQ_ID)
                ,OracleDataAccess.CreateParameter("P_COD_CATEGORIA", OracleDbType.Int32,100, ParameterDirection.Input, Convert.ToInt32(Info.COD_CATEGORIA))
                ,OracleDataAccess.CreateParameter("P_TITULO", OracleDbType.Varchar2,500, ParameterDirection.Input, Info.TITULO)
                ,OracleDataAccess.CreateParameter("P_DESCRICAO", OracleDbType.Varchar2,1000, ParameterDirection.Input, Info.DESCRICAO)
                ,OracleDataAccess.CreateParameter("P_DSC_LOCALIZACAO", OracleDbType.Varchar2,500, ParameterDirection.Input, Info.DSC_LOCALIZACAO)
                ,OracleDataAccess.CreateParameter("P_COD_LOGRAD", OracleDbType.Varchar2,100, ParameterDirection.Input, Info.COD_LOGRAD)
                ,OracleDataAccess.CreateParameter("P_NOM_LOGRAD", OracleDbType.Varchar2,500, ParameterDirection.Input, Info.NOM_LOGRAD)
                ,OracleDataAccess.CreateParameter("P_COD_BAIRRO", OracleDbType.Varchar2,100, ParameterDirection.Input, Info.COD_BAIRRO)
                ,OracleDataAccess.CreateParameter("P_NOM_BAIRRO", OracleDbType.Varchar2,500, ParameterDirection.Input, Info.NOM_BAIRRO)
                ,OracleDataAccess.CreateParameter("P_NOM_LOTEAMENTO", OracleDbType.Varchar2,200, ParameterDirection.Input, Info.NOM_LOTEAMENTO)
                ,OracleDataAccess.CreateParameter("P_COD_SETOR", OracleDbType.Varchar2,200, ParameterDirection.Input, Info.COD_SETOR)
                ,OracleDataAccess.CreateParameter("P_COD_QUADRA", OracleDbType.Varchar2,200, ParameterDirection.Input, Info.COD_QUADRA)
                ,OracleDataAccess.CreateParameter("P_COD_LOTE", OracleDbType.Varchar2,200, ParameterDirection.Input, Info.COD_LOTE)
                ,OracleDataAccess.CreateParameter("P_MES_ARQUIVO", OracleDbType.Varchar2,200, ParameterDirection.Input, Info.MES_ARQUIVO)
                ,OracleDataAccess.CreateParameter("P_ANO_ARQUIVO", OracleDbType.Varchar2,200, ParameterDirection.Input, Info.ANO_ARQUIVO)
                ,OracleDataAccess.CreateParameter("P_NOM_TUBO", OracleDbType.Varchar2,200, ParameterDirection.Input, Info.NOM_TUBO)
                ,OracleDataAccess.CreateParameter("P_NOM_AUTOR", OracleDbType.Varchar2,200, ParameterDirection.Input, Info.NOM_AUTOR)
                ,OracleDataAccess.CreateParameter("P_NOM_DESENHISTA", OracleDbType.Varchar2,200, ParameterDirection.Input, Info.NOM_DESENHISTA)
                ,OracleDataAccess.CreateParameter("P_COD_MATERIAL", OracleDbType.Varchar2,200, ParameterDirection.Input, Info.COD_MATERIAL)
                ,OracleDataAccess.CreateParameter("P_NOM_CLASSE", OracleDbType.Varchar2,200, ParameterDirection.Input, Info.NOM_CLASSE)
                ,OracleDataAccess.CreateParameter("P_NOM_TIPO", OracleDbType.Varchar2,200, ParameterDirection.Input, Info.NOM_TIPO)
                ,OracleDataAccess.CreateParameter("P_FLH_REVISAO", OracleDbType.Varchar2,200, ParameterDirection.Input, Info.FLH_REVISAO)
                ,OracleDataAccess.CreateParameter("P_DTA_REVISAO", OracleDbType.Varchar2,200, ParameterDirection.Input, Info.DTA_REVISAO)
                ,OracleDataAccess.CreateParameter("P_NOM_ESCALA", OracleDbType.Varchar2,200, ParameterDirection.Input, Info.NOM_ESCALA)
                ,OracleDataAccess.CreateParameter("P_IND_EXIBE", OracleDbType.Varchar2,200, ParameterDirection.Input, Info.IND_EXIBE)
                ,OracleDataAccess.CreateParameter("P_OBSERVACAO", OracleDbType.Varchar2,4000, ParameterDirection.Input, Info.OBSERVACAO)
                ,OracleDataAccess.CreateParameter("P_COD_DESENHO", OracleDbType.Varchar2,4000, ParameterDirection.Input, Info.COD_DESENHO)};
                OracleDataAccess.ExecuteNonQuery("GEOSIGA.PKG_DPU_EADECO.SP_UPDATE_SEM_IMG", parametros, conn, trans);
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
        public EadecoInfo Selecionar(string pCodigo)
        {
            OracleParameter[] parametros = new OracleParameter[] {
            OracleDataAccess.CreateParameter("P_SEQ_ID", OracleDbType.Int32,100, ParameterDirection.Input, Convert.ToInt32(pCodigo))
            ,OracleDataAccess.CreateParameter("P_DPU_EADECO", OracleDbType.RefCursor, -1, ParameterDirection.Output, null)};
            DataTable dtInfo = OracleDataAccess.ExecuteDataTable("GEOSIGA.PKG_DPU_EADECO.SP_SELECT", parametros);

            if (dtInfo.Rows.Count > 0)
            {
                DataRow drInfo = dtInfo.Rows[0];
                return new EadecoInfo(drInfo["SEQ_ID"].ToString()
                                    , drInfo["COD_CATEGORIA"].ToString()
                                    , drInfo["NOM_CATEGORIA"].ToString()
                                    , drInfo["COD_SUBCATEGORIA"].ToString()
                                    , drInfo["NOM_SUBCATEGORIA"].ToString()
                                    , drInfo["TITULO"].ToString()
                                    , drInfo["DESCRICAO"].ToString()
                                    , drInfo["DSC_LOCALIZACAO"].ToString()
                                    , drInfo["COD_LOGRAD"].ToString()
                                    , drInfo["NOM_LOGRAD"].ToString()
                                    , drInfo["COD_BAIRRO"].ToString()
                                    , drInfo["NOM_BAIRRO"].ToString()
                                    , drInfo["NOM_LOTEAMENTO"].ToString()
                                    , drInfo["COD_SETOR"].ToString()
                                    , drInfo["COD_QUADRA"].ToString()
                                    , drInfo["COD_LOTE"].ToString()
                                    , drInfo["NOM_ARQUIVO"].ToString()
                                    , drInfo["URL_ARQUIVO"].ToString()
                                    , drInfo["MES_ARQUIVO"].ToString()
                                    , drInfo["ANO_ARQUIVO"].ToString()
                                    , drInfo["NOM_TUBO"].ToString()
                                    , drInfo["NOM_AUTOR"].ToString()
                                    , drInfo["NOM_DESENHISTA"].ToString()
                                    , drInfo["COD_MATERIAL"].ToString()
                                    , drInfo["NOM_MATERIAL"].ToString()
                                    , drInfo["NOM_CLASSE"].ToString()
                                    , drInfo["NOM_TIPO"].ToString()
                                    , drInfo["FLH_REVISAO"].ToString()
                                    , drInfo["DTA_REVISAO"].ToString()
                                    , drInfo["NOM_ESCALA"].ToString()
                                    , drInfo["IND_EXIBE"].ToString()
                                    , drInfo["OBSERVACAO"].ToString()
                                    , drInfo["DTA_CADASTRO"].ToString()
                                    , drInfo["COD_DESENHO"].ToString()
                                    , drInfo["USR_CADASTRO"].ToString()
                                    , drInfo["DTA_ALTERACAO"].ToString()
                                    , drInfo["USR_ALTERACAO"].ToString()
                                    );
            }
            else
            {
                return null;
            }
        }
        public void Excluir(string pCodigo)
        {
            OracleParameter[] parametros = new OracleParameter[] {
            OracleDataAccess.CreateParameter("P_SEQ_ID", OracleDbType.Int32,100, ParameterDirection.Input, Convert.ToInt32(pCodigo))};
            OracleDataAccess.ExecuteNonQuery("GEOSIGA.PKG_DPU_EADECO.SP_DELETE", parametros);
        }
        public DataTable Pesquisar(string pCodCategoria, string pTitulo, string pDescricao, string pLocalizacao
                                    , string pMaterial, string pCodSubCategoria)
        {
            OracleParameter[] parametros = new OracleParameter[] {
            OracleDataAccess.CreateParameter("P_COD_CATEGORIA", OracleDbType.Int32,100, ParameterDirection.Input, Convert.ToInt32(pCodCategoria))
            ,OracleDataAccess.CreateParameter("P_COD_SUBCATEGORIA", OracleDbType.Varchar2,1000, ParameterDirection.Input, pCodSubCategoria)
            ,OracleDataAccess.CreateParameter("P_TITULO", OracleDbType.Varchar2,100, ParameterDirection.Input, pTitulo)
            ,OracleDataAccess.CreateParameter("P_DESCRICAO", OracleDbType.Varchar2,100, ParameterDirection.Input, pDescricao)
            ,OracleDataAccess.CreateParameter("P_LOCALIZACAO", OracleDbType.Varchar2,100, ParameterDirection.Input, pLocalizacao)
            ,OracleDataAccess.CreateParameter("P_MATERIAL", OracleDbType.Varchar2,100, ParameterDirection.Input, pMaterial)
            ,OracleDataAccess.CreateParameter("P_DPU_EADECO", OracleDbType.RefCursor,-1,ParameterDirection.Output ,null)};
            DataTable dtLista = OracleDataAccess.ExecuteDataTable("GEOSIGA.PKG_DPU_EADECO.SP_SEARCH", parametros);
            return dtLista;
        }
        public DataTable PesquisarPaginacao(string pCodCategoria, string pTitulo, string pDescricao, string pLocalizacao
                                           ,string pMaterial, string pCodSubCategoria, int startRow, int endRow)
        {
            OracleParameter[] parametros = new OracleParameter[] {
            OracleDataAccess.CreateParameter("P_COD_CATEGORIA", OracleDbType.Int32,100, ParameterDirection.Input, Convert.ToInt32(pCodCategoria))
            ,OracleDataAccess.CreateParameter("P_COD_SUBCATEGORIA", OracleDbType.Varchar2,1000, ParameterDirection.Input, pCodSubCategoria)
            ,OracleDataAccess.CreateParameter("P_TITULO", OracleDbType.Varchar2,100, ParameterDirection.Input, pTitulo)
            ,OracleDataAccess.CreateParameter("P_DESCRICAO", OracleDbType.Varchar2,100, ParameterDirection.Input, pDescricao)
            ,OracleDataAccess.CreateParameter("P_LOCALIZACAO", OracleDbType.Varchar2,100, ParameterDirection.Input, pLocalizacao)
            ,OracleDataAccess.CreateParameter("P_MATERIAL", OracleDbType.Varchar2,100, ParameterDirection.Input, pMaterial)

            ,OracleDataAccess.CreateParameter("P_START_ROW", OracleDbType.Int32, 50, ParameterDirection.Input, startRow)
            ,OracleDataAccess.CreateParameter("P_END_ROW", OracleDbType.Int32, 50, ParameterDirection.Input, endRow)

            ,OracleDataAccess.CreateParameter("P_DPU_EADECO", OracleDbType.RefCursor,-1,ParameterDirection.Output ,null)};
            DataTable dtLista = OracleDataAccess.ExecuteDataTable("GEOSIGA.PKG_DPU_EADECO.SP_SEARCH", parametros);
            return dtLista;
        }
        public bool ExisteRegistro(string pCodigo)
        {
            OracleParameter[] parametros = new OracleParameter[] {
            OracleDataAccess.CreateParameter("P_SEQ_ID", OracleDbType.Int32,100, ParameterDirection.Input, Convert.ToInt32(pCodigo))
            ,OracleDataAccess.CreateParameter("P_DPU_EADECO", OracleDbType.RefCursor, -1, ParameterDirection.Output, null)};
            DataTable dtInfo = OracleDataAccess.ExecuteDataTable("GEOSIGA.PKG_DPU_EADECO.SP_SELECT", parametros);

            if (dtInfo.Rows.Count > 0)
            {
                return true;
            }
            else
            {
                return false;
            }
        }
        public DataTable Listar(string pCodCategoria, string pCodSubCategoria)
        {
            OracleParameter[] parametros = new OracleParameter[] {
            OracleDataAccess.CreateParameter("P_COD_CATEGORIA", OracleDbType.Int32,100, ParameterDirection.Input, Convert.ToInt32(pCodCategoria))
            ,OracleDataAccess.CreateParameter("P_COD_SUBCATEGORIA", OracleDbType.Varchar2,1000, ParameterDirection.Input, pCodSubCategoria)
            ,OracleDataAccess.CreateParameter("P_DPU_EADECO", OracleDbType.RefCursor,-1,ParameterDirection.Output ,null)};
            DataTable dtLista = OracleDataAccess.ExecuteDataTable("GEOSIGA.PKG_DPU_EADECO.SP_LIST", parametros);
            return dtLista;
        }

        public DataTable ComboCategoria()
        {
            OracleParameter[] parametros = new OracleParameter[] {
            OracleDataAccess.CreateParameter("P_DPU_EADECO", OracleDbType.RefCursor,-1,ParameterDirection.Output ,null)};
            DataTable dtLista = OracleDataAccess.ExecuteDataTable("GEOSIGA.PKG_DPU_EADECO.SP_COMBO_CATEGORIA", parametros);
            return dtLista;
        }
        public DataTable ComboSubCategoria()
        {
            OracleParameter[] parametros = new OracleParameter[] {
            OracleDataAccess.CreateParameter("P_DPU_EADECO", OracleDbType.RefCursor,-1,ParameterDirection.Output ,null)};
            DataTable dtLista = OracleDataAccess.ExecuteDataTable("GEOSIGA.PKG_DPU_EADECO.SP_COMBO_SUBCATEGORIA", parametros);
            return dtLista;
        }
        public DataTable ComboMaterial()
        {
            OracleParameter[] parametros = new OracleParameter[] {
            OracleDataAccess.CreateParameter("P_DPU_EADECO", OracleDbType.RefCursor,-1,ParameterDirection.Output ,null)};
            DataTable dtLista = OracleDataAccess.ExecuteDataTable("GEOSIGA.PKG_DPU_EADECO.SP_COMBO_MATERIAL", parametros);
            return dtLista;
        }
        public DataTable ComboExibe()
        {
            OracleParameter[] parametros = new OracleParameter[] {
            OracleDataAccess.CreateParameter("P_DPU_EADECO", OracleDbType.RefCursor,-1,ParameterDirection.Output ,null)};
            DataTable dtLista = OracleDataAccess.ExecuteDataTable("GEOSIGA.PKG_DPU_EADECO.SP_COMBO_EXIBE", parametros);
            return dtLista;
        }

        public void IncluirSubCategoria(string pIdEadeco, string pCodSubCategoria)
        {
            OracleParameter[] parametros = new OracleParameter[] {
            OracleDataAccess.CreateParameter("P_ID_EADECO", OracleDbType.Int32,100, ParameterDirection.Input, Convert.ToInt32(pIdEadeco))
            ,OracleDataAccess.CreateParameter("P_ID_SUBCATEGORIA", OracleDbType.Varchar2,1000, ParameterDirection.Input, pCodSubCategoria)};
            OracleDataAccess.ExecuteNonQuery("GEOSIGA.PKG_DPU_EADECO.SP_INSERT_SUBCATEG", parametros);
        }
        public void RemoverSubCategoria(string pCodId)
        {
            OracleParameter[] parametros = new OracleParameter[] {
            OracleDataAccess.CreateParameter("P_ID", OracleDbType.Int32,100, ParameterDirection.Input, Convert.ToInt32(pCodId))};
            OracleDataAccess.ExecuteNonQuery("GEOSIGA.PKG_DPU_EADECO.SP_DELETE_SUBCATEG", parametros);
        }
        public DataTable ListarSubCategorias(string pIdEadeco)
        {
            OracleParameter[] parametros = new OracleParameter[] {
            OracleDataAccess.CreateParameter("P_ID_EADECO", OracleDbType.Int32,100, ParameterDirection.Input, Convert.ToInt32(pIdEadeco))
            ,OracleDataAccess.CreateParameter("P_DPU_EADECO", OracleDbType.RefCursor,-1,ParameterDirection.Output ,null)};
            DataTable dtLista = OracleDataAccess.ExecuteDataTable("GEOSIGA.PKG_DPU_EADECO.SP_LIST_SUBCATEGORIA", parametros);
            return dtLista;
        }


    }
}