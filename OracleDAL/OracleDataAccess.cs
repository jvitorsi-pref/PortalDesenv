using System;
using System.Data;
using Oracle.ManagedDataAccess.Client;
using PortalSiga.WebControls;

namespace PortalSiga.OracleDAL
{
    public class OracleDataAccess
    {
        public static OracleConnection GetOracleConnection()
        {
            string strConexao = System.Configuration.ConfigurationManager.AppSettings["OraConnectString"];
            string sPwd = System.Configuration.ConfigurationManager.AppSettings["BDpwd"];
            Security sec = new Security();
            string pPwdCryp = sec.DecryptString(sPwd);
            strConexao = strConexao.Replace("@Password@", pPwdCryp);
            OracleConnection conn = new OracleConnection(strConexao);
            return conn;
        }
        public static OracleParameter CreateParameter(string pNome, OracleDbType pTipo, int pTamanho, ParameterDirection pDirecao, object pValor)
        {
            OracleParameter parameter = new OracleParameter(pNome, pTipo);
            if (pTamanho > 0)
                parameter.Size = pTamanho;
            parameter.Direction = pDirecao;
            if (pValor != null)
                parameter.Value = pValor;
            else
                parameter.Value = DBNull.Value;
            return parameter;
        }
        public static void ExecuteNonQuery(string commandText, OracleParameter[] parametros)
        {
            OracleConnection conn = OracleDataAccess.GetOracleConnection();
            try
            {
                conn.Open();
                OracleCommand cmd = new OracleCommand(commandText);
                cmd.Connection = conn;
                //cmd.CommandTimeout = 600; // Timeout de 600 segundos (10 minutos)
                cmd.CommandType = CommandType.StoredProcedure;

                foreach (OracleParameter newParam in parametros)
                {
                    cmd.Parameters.Add(newParam);
                }
                cmd.ExecuteNonQuery();
            }
            catch (OracleException oraEx)
            {
                if (oraEx.ErrorCode == 1)
                {
                    throw new ApplicationException("Não é possível incluir o registro pois existe outro registro com o mesmo código. Favor verificar.");
                }
                else if (oraEx.ErrorCode == 2292)
                {
                    throw new ApplicationException("Não é possível excluir o registro pois existem tabelas filho associadas. Favor verificar.");
                }
                else
                {
                    throw oraEx;
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
            finally
            {
                conn.Close();
                conn.Dispose();
            }
        }
        public static void ExecuteNonQuery(string commandText, OracleParameter[] parametros, OracleConnection connection, OracleTransaction transaction)
        {
            try
            {
                OracleCommand cmd = new OracleCommand(commandText);
                cmd.Connection = connection;
                cmd.Transaction = transaction;
                cmd.CommandType = CommandType.StoredProcedure;
                foreach (OracleParameter newParam in parametros)
                {
                    cmd.Parameters.Add(newParam);
                }
                cmd.ExecuteNonQuery();
            }
            catch (OracleException oraEx)
            {
                if (oraEx.ErrorCode == 1)
                {
                    throw new ApplicationException("Não é possível incluir o registro pois existe outro registro com o mesmo código. Favor verificar.");
                }
                else if (oraEx.ErrorCode == 2292)
                {
                    throw new ApplicationException("Não é possível excluir o registro pois existem tabelas filho associadas. Favor verificar.");
                }
                else
                {
                    throw oraEx;
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        public static DataTable ExecuteDataTable(string commandText, OracleParameter[] parametros)
        {
            DataTable dtRetorno = new DataTable();
            OracleConnection conn = OracleDataAccess.GetOracleConnection();
            try
            {
                conn.Open();
                OracleCommand cmd = new OracleCommand(commandText);
                cmd.Connection = conn;
                cmd.CommandType = CommandType.StoredProcedure;
                foreach (OracleParameter newParam in parametros)
                {
                    cmd.Parameters.Add(newParam);
                }
                OracleDataAdapter adapter = new OracleDataAdapter(cmd);
                adapter.Fill(dtRetorno);
            }
            catch (OracleException oraEx)
            {
                if (oraEx.ErrorCode == 1)
                {
                    throw new ApplicationException("Não é possível incluir o registro pois existe outro registro com o mesmo código. Favor verificar.");
                }
                else if (oraEx.ErrorCode == 2292)
                {
                    throw new ApplicationException("Não é possível excluir o registro pois existem tabelas filho associadas. Favor verificar.");
                }
                else if (oraEx.ErrorCode != 1017) //Não trata quando for acesso de Login e retorna DataTable Vazio
                {
                    throw oraEx;
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
            finally
            {
                conn.Close();
                conn.Dispose();
            }
            return dtRetorno;
        }
        public static DataTable ExecuteDataTable(string commandText, OracleParameter[] parametros, string pNomParamRetrono, out object retorno)
        {
            DataTable dtRetorno = new DataTable();
            OracleConnection conn = OracleDataAccess.GetOracleConnection();
            try
            {
                conn.Open();
                OracleCommand cmd = new OracleCommand(commandText);
                cmd.Connection = conn;
                cmd.CommandType = CommandType.StoredProcedure;
                foreach (OracleParameter newParam in parametros)
                {
                    cmd.Parameters.Add(newParam);
                }
                OracleDataAdapter adapter = new OracleDataAdapter(cmd);
                adapter.Fill(dtRetorno);
                retorno = cmd.Parameters[pNomParamRetrono].Value;
            }
            catch (OracleException oraEx)
            {
                retorno = null;
                if (oraEx.ErrorCode == 1)
                {
                    throw new ApplicationException("Não é possível incluir o registro pois existe outro registro com o mesmo código. Favor verificar.");
                }
                else if (oraEx.ErrorCode == 2292)
                {
                    throw new ApplicationException("Não é possível excluir o registro pois existem tabelas filho associadas. Favor verificar.");
                }
                else if (oraEx.ErrorCode != 1017) //Não trata quando for acesso de Login e retorna DataTable Vazio
                {
                    throw oraEx;
                }
            }
            catch (Exception ex)
            {
                retorno = null;
                throw ex;
            }
            finally
            {
                conn.Close();
                conn.Dispose();
            }
            return dtRetorno;
        }
        public static DataSet ExecuteDataSet(string commandText, OracleParameter[] parametros)
        {
            DataSet dsRetorno = new DataSet();
            OracleConnection conn = OracleDataAccess.GetOracleConnection();
            try
            {
                conn.Open();
                OracleCommand cmd = new OracleCommand(commandText);
                cmd.Connection = conn;
                cmd.CommandType = CommandType.StoredProcedure;
                foreach (OracleParameter newParam in parametros)
                {
                    cmd.Parameters.Add(newParam);
                }
                OracleDataAdapter adapter = new OracleDataAdapter(cmd);
                adapter.Fill(dsRetorno);
            }
            catch (OracleException oraEx)
            {
                if (oraEx.ErrorCode == 1)
                {
                    throw new ApplicationException("Não é possível incluir o registro pois existe outro registro com o mesmo código. Favor verificar.");
                }
                else if (oraEx.ErrorCode == 2292)
                {
                    throw new ApplicationException("Não é possível excluir o registro pois existem tabelas filho associadas. Favor verificar.");
                }
                else
                {
                    throw oraEx;
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
            finally
            {
                conn.Close();
                conn.Dispose();
            }
            return dsRetorno;
        }
        public static object ExecuteScalar(string commandText, OracleParameter[] parametros)
        {
            OracleConnection conn = OracleDataAccess.GetOracleConnection();
            try
            {
                conn.Open();
                string paramRetorno = "";
                OracleCommand cmd = new OracleCommand(commandText);
                cmd.Connection = conn;
                cmd.CommandType = CommandType.StoredProcedure;
                foreach (OracleParameter newParam in parametros)
                {
                    cmd.Parameters.Add(newParam);

                    // CORRIGIDO: faltava reconhecer ParameterDirection.ReturnValue
                    // (usado pelas functions com RETURN, ex. SP_INSERT/FN_ENDERECO_PROXIMO)
                    // - só verificava Output, então o valor de retorno nunca era lido
                    // e o método sempre devolvia null silenciosamente.
                    if (newParam.Direction == ParameterDirection.Output || newParam.Direction == ParameterDirection.ReturnValue)
                    {
                        paramRetorno = newParam.ParameterName;
                    }
                }
                cmd.ExecuteNonQuery();
                if (paramRetorno != "")
                {
                    return cmd.Parameters[paramRetorno].Value;
                }
                else
                {
                    return null;
                }
            }
            catch (OracleException oraEx)
            {
                if (oraEx.ErrorCode == 1)
                {
                    throw new ApplicationException("Não é possível incluir o registro pois existe outro registro com o mesmo código. Favor verificar.");
                }
                else if (oraEx.ErrorCode == 2292)
                {
                    throw new ApplicationException("Não é possível excluir o registro pois existem tabelas filho associadas. Favor verificar.");
                }
                else
                {
                    throw oraEx;
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
            finally
            {
                conn.Close();
                conn.Dispose();
            }
        }
        public static object ExecuteScalar(string commandText, OracleParameter[] parametros, OracleConnection connection, OracleTransaction transaction)
        {
            try
            {
                string paramRetorno = "";
                OracleCommand cmd = new OracleCommand(commandText);
                cmd.Connection = connection;
                cmd.Transaction = transaction;
                cmd.CommandType = CommandType.StoredProcedure;
                foreach (OracleParameter newParam in parametros)
                {
                    cmd.Parameters.Add(newParam);

                    // CORRIGIDO: mesmo problema da sobrecarga de 2 argumentos
                    // acima - faltava reconhecer ParameterDirection.ReturnValue.
                    if (newParam.Direction == ParameterDirection.Output || newParam.Direction == ParameterDirection.ReturnValue)
                    {
                        paramRetorno = newParam.ParameterName;
                    }
                }
                cmd.ExecuteNonQuery();

                if (paramRetorno != "")
                {
                    return cmd.Parameters[paramRetorno].Value;
                }
                else
                {
                    return null;
                }
            }
            catch (OracleException oraEx)
            {
                if (oraEx.ErrorCode == 1)
                {
                    throw new ApplicationException("Não é possível incluir o registro pois existe outro registro com o mesmo código. Favor verificar.");
                }
                else if (oraEx.ErrorCode == 2292)
                {
                    throw new ApplicationException("Não é possível excluir o registro pois existem tabelas filho associadas. Favor verificar.");
                }
                else
                {
                    throw oraEx;
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
    }
}