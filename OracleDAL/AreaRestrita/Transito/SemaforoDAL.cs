using PortalSiga.Model.AreaRestrita.Transito;
using System.Data;
using Oracle.ManagedDataAccess.Client;
using System;

namespace PortalSiga.OracleDAL.AreaRestrita.Transito
{
    public class SemaforoDAL
    {
        //CARREGA O PRIMEIRO COMBO NA TELA DE CADASTRO DE SEMAFORO NO CRUZAMENTO
        public DataTable ListaEixoLogradouro()
        {
            OracleParameter[] parametros = new OracleParameter[] {
            OracleDataAccess.CreateParameter("P_MUR_SEMAFORO", OracleDbType.RefCursor,-1,ParameterDirection.Output ,null)};
            DataTable dtLista = OracleDataAccess.ExecuteDataTable("GEOSIGA.PKG_MUR_SEMAFOROS.SP_EIXO_CODLOG", parametros);
            return dtLista;
        }
        //CARREGA O SEGUNDO COMBO NA TELA DE CADASTRO DE SEMAFORO NO CRUZAMENTO
        public DataTable ListaCruzamentoLogradouro(string pCodigo)
        {
            OracleParameter[] parametros = new OracleParameter[] {
            OracleDataAccess.CreateParameter("P_COD_LOG", OracleDbType.Varchar2, 50, ParameterDirection.Input, pCodigo)
            ,OracleDataAccess.CreateParameter("P_MUR_SEMAFORO", OracleDbType.RefCursor,-1,ParameterDirection.Output ,null)};
            DataTable dtLista = OracleDataAccess.ExecuteDataTable("GEOSIGA.PKG_MUR_SEMAFOROS.SP_CRUZAM_CODLOG", parametros);
            return dtLista;
        }
        //LISTAR SEMAFOROD
        public DataTable ListaSemaforos()
        {
            OracleParameter[] parametros = new OracleParameter[] {
            OracleDataAccess.CreateParameter("P_MUR_SEMAFORO", OracleDbType.RefCursor,-1,ParameterDirection.Output ,null)};
            DataTable dtLista = OracleDataAccess.ExecuteDataTable("GEOSIGA.PKG_MUR_SEMAFOROS.SP_LISTAR", parametros);
            return dtLista;
        }
        //PASSA O CODIGO DO CRUZAMENTO E RETORNA O ID
        public DataTable SelecionaIDSemaforo(string pCodigo)
        {
            OracleParameter[] parametros = new OracleParameter[] {
            OracleDataAccess.CreateParameter("P_COD_SEMAFORO", OracleDbType.Varchar2, 50, ParameterDirection.Input, pCodigo)
            ,OracleDataAccess.CreateParameter("P_MUR_SEMAFORO", OracleDbType.RefCursor,-1,ParameterDirection.Output ,null)};
            DataTable dtLista = OracleDataAccess.ExecuteDataTable("GEOSIGA.PKG_MUR_SEMAFOROS.SP_RETORNA_ID", parametros);
            return dtLista;
        }
        public SemaforoInfo Selecionar(string pCodigo)
        {
            OracleParameter[] parametros = new OracleParameter[] {
            OracleDataAccess.CreateParameter("P_ID", OracleDbType.Int32,100, ParameterDirection.Input, Convert.ToInt32(pCodigo))
            ,OracleDataAccess.CreateParameter("P_MUR_SEMAFORO", OracleDbType.RefCursor, -1, ParameterDirection.Output, null)};
            DataTable dtInfo = OracleDataAccess.ExecuteDataTable("GEOSIGA.PKG_MUR_SEMAFOROS.SP_SELECT", parametros);

            if (dtInfo.Rows.Count > 0)
            {
                DataRow drInfo = dtInfo.Rows[0];
                return new SemaforoInfo(drInfo["ID"].ToString()
                                      , drInfo["COD_SEMAFORO"].ToString()
                                      , drInfo["COD_LOGRAD1"].ToString()
                                      , drInfo["COD_LOGRAD2"].ToString()
                                      , drInfo["NOME"].ToString()
                                      , drInfo["COMPLEMENTO"].ToString()
                                      , drInfo["CONTROLADOR"].ToString()
                                      , drInfo["TPO_CONTROLADOR"].ToString()
                                      , drInfo["VOLTAGEM"].ToString()
                                      , drInfo["AMPERAGEM"].ToString()
                                      , drInfo["POTENCIA"].ToString()
                                      , drInfo["TPO_LAMPADA"].ToString()
                                      , drInfo["FOCO_VEICULAR"].ToString()
                                      , drInfo["FOCO_PEDESTRE"].ToString()
                                      , drInfo["ROTA"].ToString()
                                      , drInfo["REDE"].ToString()
                                      , drInfo["SINCRONISMO"].ToString()
                                      , drInfo["PROGRAMACAO"].ToString()
                                      , drInfo["EMPRESA_RESP"].ToString()
                                      , drInfo["CONTROL_CENTR"].ToString()
                                      , drInfo["MANUT_SEMAF"].ToString()
                                      , drInfo["MANUT_CONTR"].ToString()
                                      , drInfo["CONTROL_PROG"].ToString()
                                      , drInfo["IND_SITUACAO"].ToString()
                                      , drInfo["NUM_LOGRAD1"].ToString()
                                      , drInfo["IND_INTELIGENTE"].ToString()
                                    );
            }
            else
            {
                return null;
            }
        }
        public void Alterar(SemaforoInfo Info)
        {
            OracleConnection conn = OracleDataAccess.GetOracleConnection();
            conn.Open();
            OracleTransaction trans = conn.BeginTransaction();

            try
            {
                OracleParameter[] parametros = new OracleParameter[] {
                OracleDataAccess.CreateParameter("P_ID", OracleDbType.Int32,50, ParameterDirection.Input, Convert.ToInt32(Info.ID))
                ,OracleDataAccess.CreateParameter("P_COD_SEMAFORO", OracleDbType.Varchar2,50, ParameterDirection.Input, Info.CodSemaforo)
                ,OracleDataAccess.CreateParameter("P_COD_LOGRAD1", OracleDbType.Varchar2,50, ParameterDirection.Input, Info.CodLog1)
                ,OracleDataAccess.CreateParameter("P_COD_LOGRAD2", OracleDbType.Varchar2,50, ParameterDirection.Input, Info.CodLog2)
                ,OracleDataAccess.CreateParameter("P_NOME", OracleDbType.Varchar2,50, ParameterDirection.Input, Info.Nome)
                ,OracleDataAccess.CreateParameter("P_COMPLEMENTO", OracleDbType.Varchar2,60, ParameterDirection.Input, Info.Complemento)
                ,OracleDataAccess.CreateParameter("P_CONTROLADOR", OracleDbType.Varchar2,50, ParameterDirection.Input, Info.Controlador)
                ,OracleDataAccess.CreateParameter("P_TPO_CONTROLADOR", OracleDbType.Varchar2,50, ParameterDirection.Input, Info.TpoControlador)
                ,OracleDataAccess.CreateParameter("P_VOLTAGEM", OracleDbType.Varchar2,50, ParameterDirection.Input, Info.Voltagem)
                ,OracleDataAccess.CreateParameter("P_AMPERAGEM", OracleDbType.Varchar2,50, ParameterDirection.Input, Info.Amperagem)
                ,OracleDataAccess.CreateParameter("P_POTENCIA", OracleDbType.Varchar2,50, ParameterDirection.Input, Info.Potencia)
                ,OracleDataAccess.CreateParameter("P_TPO_LAMPADA", OracleDbType.Varchar2,50, ParameterDirection.Input, Info.TpoLampada)
                ,OracleDataAccess.CreateParameter("P_FOCO_VEICULAR", OracleDbType.Varchar2,50, ParameterDirection.Input, Info.FocoVeicular)
                ,OracleDataAccess.CreateParameter("P_FOCO_PEDESTRE", OracleDbType.Varchar2,50, ParameterDirection.Input, Info.FocoPedestre)
                ,OracleDataAccess.CreateParameter("P_ROTA", OracleDbType.Varchar2,50, ParameterDirection.Input, Info.Rota)
                ,OracleDataAccess.CreateParameter("P_REDE", OracleDbType.Varchar2,50, ParameterDirection.Input, Info.Rede)
                ,OracleDataAccess.CreateParameter("P_SINCRONISMO", OracleDbType.Varchar2,50, ParameterDirection.Input, Info.Sincronismo)
                ,OracleDataAccess.CreateParameter("P_PROGRAMACAO", OracleDbType.Varchar2,50, ParameterDirection.Input, Info.Programacao)
                ,OracleDataAccess.CreateParameter("P_EMPRESA_RESP", OracleDbType.Varchar2,50, ParameterDirection.Input, Info.EmpresaResponsavel)
                ,OracleDataAccess.CreateParameter("P_CONTROL_CENTR", OracleDbType.Varchar2,50, ParameterDirection.Input, Info.ControleCentral)
                ,OracleDataAccess.CreateParameter("P_MANUT_SEMAF", OracleDbType.Varchar2,50, ParameterDirection.Input, Info.ManutencaoSemaforo)
                ,OracleDataAccess.CreateParameter("P_MANUT_CONTR", OracleDbType.Varchar2,50, ParameterDirection.Input, Info.ManutencaoControlador)
                ,OracleDataAccess.CreateParameter("P_CONTROL_PROG", OracleDbType.Varchar2,50, ParameterDirection.Input, Info.ProgramacaoControlador)
                ,OracleDataAccess.CreateParameter("P_IND_SITUACAO", OracleDbType.Varchar2, 50, ParameterDirection.Input, Info.Situacao)
                ,OracleDataAccess.CreateParameter("P_NUM_LOGRAD1", OracleDbType.Varchar2, 50, ParameterDirection.Input, Info.NumLog1)
                ,OracleDataAccess.CreateParameter("P_IND_INTELIGENTE", OracleDbType.Varchar2, 1, ParameterDirection.Input, Info.Inteligente)};
                OracleDataAccess.ExecuteNonQuery("GEOSIGA.PKG_MUR_SEMAFOROS.SP_UPDATE", parametros, conn, trans);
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
        public void Incluir(SemaforoInfo Info)
        {
            OracleConnection conn = OracleDataAccess.GetOracleConnection();
            conn.Open();
            OracleTransaction trans = conn.BeginTransaction();

            try
            {
                OracleParameter[] parametros = new OracleParameter[] {
                OracleDataAccess.CreateParameter("P_COD_SEMAFORO", OracleDbType.Varchar2,50, ParameterDirection.Input, Info.CodSemaforo)
                ,OracleDataAccess.CreateParameter("P_COD_LOGRAD1", OracleDbType.Varchar2,50, ParameterDirection.Input, Info.CodLog1)
                ,OracleDataAccess.CreateParameter("P_COD_LOGRAD2", OracleDbType.Varchar2,50, ParameterDirection.Input, Info.CodLog2)
                ,OracleDataAccess.CreateParameter("P_NOME", OracleDbType.Varchar2,50, ParameterDirection.Input, Info.Nome)
                ,OracleDataAccess.CreateParameter("P_COMPLEMENTO", OracleDbType.Varchar2,60, ParameterDirection.Input, Info.Complemento)
                ,OracleDataAccess.CreateParameter("P_CONTROLADOR", OracleDbType.Varchar2,50, ParameterDirection.Input, Info.Controlador)
                ,OracleDataAccess.CreateParameter("P_TPO_CONTROLADOR", OracleDbType.Varchar2,50, ParameterDirection.Input, Info.TpoControlador)
                ,OracleDataAccess.CreateParameter("P_VOLTAGEM", OracleDbType.Varchar2,50, ParameterDirection.Input, Info.Voltagem)
                ,OracleDataAccess.CreateParameter("P_AMPERAGEM", OracleDbType.Varchar2,50, ParameterDirection.Input, Info.Amperagem)
                ,OracleDataAccess.CreateParameter("P_POTENCIA", OracleDbType.Varchar2,50, ParameterDirection.Input, Info.Potencia)
                ,OracleDataAccess.CreateParameter("P_TPO_LAMPADA", OracleDbType.Varchar2,50, ParameterDirection.Input, Info.TpoLampada)
                ,OracleDataAccess.CreateParameter("P_FOCO_VEICULAR", OracleDbType.Varchar2,50, ParameterDirection.Input, Info.FocoVeicular)
                ,OracleDataAccess.CreateParameter("P_FOCO_PEDESTRE", OracleDbType.Varchar2,50, ParameterDirection.Input, Info.FocoPedestre)
                ,OracleDataAccess.CreateParameter("P_ROTA", OracleDbType.Varchar2,50, ParameterDirection.Input, Info.Rota)
                ,OracleDataAccess.CreateParameter("P_REDE", OracleDbType.Varchar2,50, ParameterDirection.Input, Info.Rede)
                ,OracleDataAccess.CreateParameter("P_SINCRONISMO", OracleDbType.Varchar2,50, ParameterDirection.Input, Info.Sincronismo)
                ,OracleDataAccess.CreateParameter("P_PROGRAMACAO", OracleDbType.Varchar2,50, ParameterDirection.Input, Info.Programacao)
                ,OracleDataAccess.CreateParameter("P_EMPRESA_RESP", OracleDbType.Varchar2,50, ParameterDirection.Input, Info.EmpresaResponsavel)
                ,OracleDataAccess.CreateParameter("P_CONTROL_CENTR", OracleDbType.Varchar2,50, ParameterDirection.Input, Info.ControleCentral)
                ,OracleDataAccess.CreateParameter("P_MANUT_SEMAF", OracleDbType.Varchar2,50, ParameterDirection.Input, Info.ManutencaoSemaforo)
                ,OracleDataAccess.CreateParameter("P_MANUT_CONTR", OracleDbType.Varchar2,50, ParameterDirection.Input, Info.ManutencaoControlador)
                ,OracleDataAccess.CreateParameter("P_CONTROL_PROG", OracleDbType.Varchar2,50, ParameterDirection.Input, Info.ProgramacaoControlador)
                ,OracleDataAccess.CreateParameter("P_IND_SITUACAO", OracleDbType.Varchar2, 50, ParameterDirection.Input, Info.Situacao)
                ,OracleDataAccess.CreateParameter("P_NUM_LOGRAD1", OracleDbType.Varchar2, 50, ParameterDirection.Input, Info.NumLog1)
                ,OracleDataAccess.CreateParameter("P_IND_INTELIGENTE", OracleDbType.Varchar2, 1, ParameterDirection.Input, Info.Inteligente)};
                OracleDataAccess.ExecuteNonQuery("GEOSIGA.PKG_MUR_SEMAFOROS.SP_INSERT", parametros, conn, trans);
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
        //PAGINA DE LISTAGEM DE SEMAFOROS POR TIPO
        public DataTable ListagemTipo(string pTipo)
        {
            OracleParameter[] parametros = new OracleParameter[] {
            OracleDataAccess.CreateParameter("P_TIPO", OracleDbType.Int32, 50, ParameterDirection.Input, Convert.ToInt32(pTipo))
            ,OracleDataAccess.CreateParameter("P_MUR_SEMAFORO", OracleDbType.RefCursor,-1,ParameterDirection.Output ,null)};

            DataTable dtDocumento = OracleDataAccess.ExecuteDataTable("GEOSIGA.PKG_MUR_SEMAFOROS.SP_LISTAGEMTIPO", parametros);
            return dtDocumento;
        }

    }
}