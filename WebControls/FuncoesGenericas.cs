using System.Data;
using System.IO;
using System.Text;
using System.Net.NetworkInformation;
using System;
using System.Collections.Generic;
using Oracle.ManagedDataAccess.Client;

namespace PortalSiga.WebControls
{
    public class FuncoesGenericas
    {
        public FuncoesGenericas()
        {
        }
        public bool TestaConexaoGeo()
        {
            Ping pPing = new Ping();
            var reply = pPing.Send("172.30.72.238");
            if (reply.Status == IPStatus.Success)
            {
                string strConexao = System.Configuration.ConfigurationManager.AppSettings["OraConnectString"];//nome string webconfig
                OracleConnection conn = new OracleConnection(strConexao);
                conn.Open();

                if (conn.State == ConnectionState.Open)
                {
                    conn.Close();
                    conn.Dispose();
                    return true;
                }
                else
                {
                    return false;
                }
            }
            else
            {
                return false;
            }
        }
        public bool TestaConexaoBdm()
        {
            Ping pPing = new Ping();
            var reply = pPing.Send("10.6.0.15");
            if (reply.Status == IPStatus.Success)
            {
                string strConexao = System.Configuration.ConfigurationManager.AppSettings["BDMOraConnectString"];//nome string webconfig
                OracleConnection conn = new OracleConnection(strConexao);
                conn.Open();

                if (conn.State == ConnectionState.Open)
                {
                    conn.Close();
                    conn.Dispose();
                    return true;
                }
                else
                {
                    return false;
                }
            }
            else
            {
                return false;
            }
        }
        public bool ValidaManutencao()
        {
            string blnManutencao = System.Configuration.ConfigurationManager.AppSettings["Manut_Sistema"];

            if (blnManutencao == "true")
                return true;//Manutenção
            else
                return false;//Normal
        }
        public string RemoveAcentuacao(string pTextInput)
        {
            string strTextIn = pTextInput;
            string strTextOut = "";
            string strAux = "";
            int len = strTextIn.Length;
            len--;

            for (int i = 0; i <= len; i++)
            {
                strAux = strTextIn[i].ToString();

                if ("ÁÀÂÄÃ".IndexOf(strAux) >= 0)
                {
                    strAux = "A";
                }
                else if ("ÉÈÊË".IndexOf(strAux) >= 0)
                {
                    strAux = "E";
                }
                else if ("ÍÌÎÏ".IndexOf(strAux) >= 0)
                {
                    strAux = "I";
                }
                else if ("ÓÒÔÖÕ".IndexOf(strAux) >= 0)
                {
                    strAux = "O";
                }
                else if ("ÚÙÛÜ".IndexOf(strAux) >= 0)
                {
                    strAux = "U";
                }
                else if ("Ç".IndexOf(strAux) >= 0)
                {
                    strAux = "C";
                }
                else if ("áàâäã".IndexOf(strAux) >= 0)
                {
                    strAux = "a";
                }
                else if ("éèêë".IndexOf(strAux) >= 0)
                {
                    strAux = "e";
                }
                else if ("íìîï".IndexOf(strAux) >= 0)
                {
                    strAux = "i";
                }
                else if ("óòôöõ".IndexOf(strAux) >= 0)
                {
                    strAux = "o";
                }
                else if ("úùûü".IndexOf(strAux) >= 0)
                {
                    strAux = "u";
                }
                else if ("ç".IndexOf(strAux) >= 0)
                {
                    strAux = "c";
                }
                strTextOut = strTextOut + strAux;
            }
            return (strTextOut);
        }
        public void GerarArquivoExcel(string pNomeArquivo, DataTable dtAuxiliar, DataTable dtNomeColunas, DataTable dtDadosRelatorio, int icolMax)
        {
            FileStream fs = new FileStream(pNomeArquivo, FileMode.Create);
            StreamWriter sw = new StreamWriter(fs);
            //Dados Extras
            if (dtAuxiliar != null)
            {
                StringBuilder sAux = new StringBuilder();
                foreach (DataRow drAux in dtAuxiliar.Rows)
                {
                    sAux.Append(drAux[0].ToString() + ";");
                }
                sw.WriteLine(sAux.ToString());
            }
            if (dtDadosRelatorio != null)
            {
                //Header
                StringBuilder header = new StringBuilder();
                DataRow drColuna = dtNomeColunas.Rows[0];
                string strColuna = string.Empty;
                for (int j = 0; j < icolMax; j++)
                {
                    strColuna = drColuna.ItemArray[j].ToString();
                    header.Append("" + strColuna + ";");
                }
                sw.WriteLine(header.ToString());

                // Body
                foreach (DataRow drLinha in dtDadosRelatorio.Rows)
                {
                    StringBuilder body = new StringBuilder();
                    strColuna = string.Empty;

                    for (int j = 0; j < icolMax; j++)
                    {
                        strColuna = drColuna.ItemArray[j].ToString();
                        body.Append(RemoveAcentuacao(drLinha["" + strColuna + ""].ToString().Trim()) + ";");
                    }
                    sw.WriteLine(body.ToString());
                }
            }
            sw.Close();
        }
        public bool ValidarData(string data)
        {
            DateTime time;
            if (DateTime.TryParse(data, out time))
                return true;
            else
                return false;
        }
        public IList<DateTime> GetHolidaysByCurrentYear(int? yearParameter = null)
        {
            var holidayList = new List<DateTime>();
            var year = DateTime.Now.Year;

            if (yearParameter != null)
                year = yearParameter.Value;

            holidayList.Add(new DateTime(year, 1, 1));   //Ano novo 
            holidayList.Add(new DateTime(year, 4, 21));  //Tiradentes
            holidayList.Add(new DateTime(year, 5, 1));   //Dia do trabalho
            holidayList.Add(new DateTime(year, 9, 7));   //Dia da Independência do Brasil
            holidayList.Add(new DateTime(year, 10, 12)); //Nossa Senhora Aparecida
            holidayList.Add(new DateTime(year, 11, 2));  //Finados
            holidayList.Add(new DateTime(year, 11, 15)); //Proclamação da República
            holidayList.Add(new DateTime(year, 12, 25)); //Natal

            #region FeriadosMóveis

            int x, y;
            int a, b, c, d, e;
            int day, month;

            if (year >= 1900 & year <= 2099)
            {
                x = 24;
                y = 5;
            }
            else
                if (year >= 2100 & year <= 2199)
            {
                x = 24;
                y = 6;
            }
            else
                    if (year >= 2200 & year <= 2299)
            {
                x = 25;
                y = 7;
            }
            else
            {
                x = 24;
                y = 5;
            }

            a = year % 19;
            b = year % 4;
            c = year % 7;
            d = (19 * a + x) % 30;
            e = (2 * b + 4 * c + 6 * d + y) % 7;

            if ((d + e) > 9)
            {
                day = (d + e - 9);
                month = 4;
            }

            else
            {
                day = (d + e + 22);
                month = 3;
            }

            var pascoa = new DateTime(year, month, day);
            var sextaSanta = pascoa.AddDays(-2);
            var carnaval = pascoa.AddDays(-47);
            var corpusChristi = pascoa.AddDays(60);

            holidayList.Add(pascoa);
            holidayList.Add(sextaSanta);
            holidayList.Add(carnaval);
            holidayList.Add(corpusChristi);

            #endregion

            return holidayList;
        }
        public bool VerificaFinalSemana(DateTime data)
        {
            if (data.DayOfWeek.ToString() == "Sunday" || data.DayOfWeek.ToString() == "Saturday")
                return false;

            return true;
        }
        public string RetornaMesTexto(string mes)
        {
            string pTexto = string.Empty;
            switch (mes)
            {
                case "1":
                    pTexto = "Janeiro";
                    break;
                case "2":
                    pTexto = "Fevereiro";
                    break;
                case "3":
                    pTexto = "Março";
                    break;
                case "4":
                    pTexto = "Abril";
                    break;
                case "5":
                    pTexto = "Maio";
                    break;
                case "6":
                    pTexto = "Junho";
                    break;
                case "7":
                    pTexto = "Julho";
                    break;
                case "8":
                    pTexto = "Agosto";
                    break;
                case "9":
                    pTexto = "Setembro";
                    break;
                case "10":
                    pTexto = "Outubro";
                    break;
                case "11":
                    pTexto = "Novembro";
                    break;
                case "12":
                    pTexto = "Dezembro";
                    break;
            }
            return (pTexto);
        }
        public string SomenteTexto(string pTextInput)
        {
            string strTextIn = pTextInput;
            string strTextOut = "";
            string strAux = "";
            int len = strTextIn.Length;
            len--;

            for (int i = 0; i <= len; i++)
            {
                strAux = strTextIn[i].ToString();

                if ("'!¹@²$³$£%¢¨¬&*()_+-=§ª[{´`º}]^~°?/:;>.<,|".IndexOf(strAux) >= 0)
                {
                    strAux = "";
                }
                else if ("ÁÀÂÄÃ".IndexOf(strAux) >= 0)
                {
                    strAux = "A";
                }
                else if ("ÉÈÊË".IndexOf(strAux) >= 0)
                {
                    strAux = "E";
                }
                else if ("ÍÌÎÏ".IndexOf(strAux) >= 0)
                {
                    strAux = "I";
                }
                else if ("ÓÒÔÖÕ".IndexOf(strAux) >= 0)
                {
                    strAux = "O";
                }
                else if ("ÚÙÛÜ".IndexOf(strAux) >= 0)
                {
                    strAux = "U";
                }
                else if ("Ç".IndexOf(strAux) >= 0)
                {
                    strAux = "C";
                }
                else if ("áàâäã".IndexOf(strAux) >= 0)
                {
                    strAux = "a";
                }
                else if ("éèêë".IndexOf(strAux) >= 0)
                {
                    strAux = "e";
                }
                else if ("íìîï".IndexOf(strAux) >= 0)
                {
                    strAux = "i";
                }
                else if ("óòôöõ".IndexOf(strAux) >= 0)
                {
                    strAux = "o";
                }
                else if ("úùûü".IndexOf(strAux) >= 0)
                {
                    strAux = "u";
                }
                else if ("ç".IndexOf(strAux) >= 0)
                {
                    strAux = "c";
                }
                strTextOut = strTextOut + strAux;
            }
            return (strTextOut);
        }
        public string PrimeiraMaiuscula(string str)
        {
            string[] words = str.Split(' ');
            StringBuilder sb = new StringBuilder();

            for (int i = 0; i < words.Length; i++)
            {
                sb.Append(words[i].Substring(0, 1).ToUpper() + words[i].Substring(1).ToLower());
                sb.Append(" ");
            }
            return sb.ToString();
        }
        public static bool UsuarioTemPermissao(string permissao)
        {
            var permissoes = SessaoUsuario.PermissoesTelas;

            if (string.IsNullOrEmpty(permissoes))
                return false;

            string[] lista = permissoes.Split(';');

            return Array.Exists(lista, item => item.Equals(permissao, StringComparison.OrdinalIgnoreCase));
        }
    }
}