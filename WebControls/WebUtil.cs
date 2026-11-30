using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace PortalSiga.WebControls
{
    public class WebUtil
    {

        public static void Alert(string pTexto, System.Web.UI.Page pPagina)
        {
            if (!pPagina.ClientScript.IsClientScriptBlockRegistered("Alert"))
            {
                pTexto = pTexto.Replace("'", "´");

                string strMessage = "alert('" + pTexto + "');";
                strMessage = strMessage.Replace(Convert.ToChar(10).ToString(), "");
                strMessage = strMessage.Replace(Convert.ToChar(13).ToString(), "");

                pPagina.ClientScript.RegisterClientScriptBlock(pPagina.GetType(), "Alert", strMessage, true);
            }
        }

        public static void ExibirMensagemPadrao(WebEnums.TipoMensagem pTipoMensagem, System.Web.UI.Page pPagina)
        {
            string mensagem = "";

            switch (pTipoMensagem)
            {
                case WebEnums.TipoMensagem.ExitoSalvar:
                    mensagem = "Registro gravado com sucesso.";
                    break;

                case WebEnums.TipoMensagem.CampoObrigatorio:
                    mensagem = "Por favor, preencha o Tipo.";
                    break;

                case WebEnums.TipoMensagem.CampoObrigatorioTema:
                    mensagem = "Por favor, preencha o Tema.";
                    break;

                case WebEnums.TipoMensagem.ExitoExcluir:
                    mensagem = "Registro excluído com sucesso.";
                    break;

                case WebEnums.TipoMensagem.RegistroNaoEncontrado:
                    mensagem = "Registro não encontrado.";
                    break;

                case WebEnums.TipoMensagem.NenhumRegistroNaoEncontrado:
                    mensagem = "Nenhum registro encontrado.";
                    break;

                case WebEnums.TipoMensagem.ErroSalvar:
                    mensagem = "Registro não pode ser gravado.";
                    break;

                case WebEnums.TipoMensagem.ErroExcluir:
                    mensagem = "Registro não pode ser excluído.";
                    break;

                case WebEnums.TipoMensagem.TipoNecessario:
                    mensagem = "Tipo de documento é necessário.";
                    break;
            }

            WebUtil.Alert(mensagem, pPagina);
        }

        public static void AbrirPopup(System.Web.UI.Page pPagina, string pPaginaPopup, int pAltura, int pLargura, bool pScrollbars)
        {
            string m_caracteristicas = "height=" + pAltura + ",width=" + pLargura + ",resizable=yes,scrollbars=" + (pScrollbars ? "yes" : "no") + ",status=no,toolbar=no,menubar=no,top=' + CoordY + ',left=' + CoordX";

            string _strChamada = "\nvar CoordX = ((screen.width-" + pLargura.ToString() + ")/2);";
            _strChamada += "\nvar CoordY = ((screen.height-" + pAltura.ToString() + ")/2);";
            _strChamada += "\njanela = window.open('" + pPaginaPopup + "', '','" + m_caracteristicas + ");";
            _strChamada += "\njanela.focus();";

            pPagina.ClientScript.RegisterClientScriptBlock(pPagina.GetType(), pPaginaPopup, _strChamada, true);
        }

        public static void AbrirPopup(System.Web.UI.Page pPagina, string pPaginaPopup)
        {
            string _strChamada = "var wOpen;";
            _strChamada += "\nvar sOptions;";

            _strChamada += "\nsOptions = 'status=no,menubar=no,scrollbars=yes,resizable=yes,toolbar=no';";
            _strChamada += "\nsOptions = sOptions + ',width=' + (screen.availWidth - 10).toString();";
            _strChamada += "\nsOptions = sOptions + ',height=' + (screen.availHeight - 10).toString();";
            _strChamada += "\nsOptions = sOptions + ',screenX=0,screenY=0,left=0,top=0';";

            _strChamada += "\nwOpen = window.open( '" + pPaginaPopup + "', '', sOptions );";
            _strChamada += "\nwOpen.focus();";
            _strChamada += "\nwOpen.moveTo( 0, 0 );";
            _strChamada += "\nwOpen.resizeTo( screen.availWidth, screen.availHeight );";

            pPagina.ClientScript.RegisterClientScriptBlock(pPagina.GetType(), pPaginaPopup, _strChamada, true);
        }

        public static void AbrirPopupModal(System.Web.UI.Page pPagina, string pPaginaPopup, int pAltura, int pLargura, bool pScrollbars)
        {
            string m_strScroll = pScrollbars ? "yes" : "no";
            string m_strHost = "http://" + pPagina.Request.Url.Host + pPagina.Request.ApplicationPath;
            m_strHost += pPaginaPopup;

            string m_caracteristicas = "dialogHeight=" + pAltura + "px;dialogWidth=" + pLargura;
            m_caracteristicas += "px; dialogTop: px; dialogLeft: px; edge: Sunken; center: Yes;";
            m_caracteristicas += "resizable: Yes; status: No; help: No; scroll: " + m_strScroll;

            string _strChamada = "var retVal = window.showModalDialog('" + m_strHost + "', window,'" + m_caracteristicas + "');";

            ScriptManager.RegisterStartupScript(pPagina
                                            , pPagina.GetType()
                                            , Guid.NewGuid().ToString()
                                            , _strChamada
                                            , true);

        }

        public static void Focus(System.Web.UI.Page pPagina, System.Web.UI.Control pControle)
        {
            string id = pControle.UniqueID;
            pPagina.ClientScript.RegisterStartupScript(pPagina.GetType(), "focus", "document.getElementById('" + id + "').focus();", true);
        }

        public static void Confirm(string pstrTexto, System.Web.UI.WebControls.Button pbtnBotaoSim)
        {
            string strScript = "if (confirm('" + pstrTexto + "')) { document.getElementById('" + pbtnBotaoSim.ClientID + "').click(); }";

            if (!pbtnBotaoSim.Page.ClientScript.IsClientScriptBlockRegistered("Confirmar"))
            {
                strScript = "<script language\"javascript\">" + strScript + "</script>";
                pbtnBotaoSim.Page.ClientScript.RegisterClientScriptBlock(pbtnBotaoSim.Page.GetType(), "Confirmar", strScript);
            }
        }

        public static void Confirm(string strText)
        {
            string vConfirm = "<script language=JavaScript>";
            vConfirm = vConfirm + "if(!confirm('" + strText + "'))";
            vConfirm = vConfirm + "{ history.go(-1) }";
            vConfirm = vConfirm + "</script>";
            HttpContext.Current.Response.Write(vConfirm);
        }

        public static void Confirm(string pstrTexto, Button pbtnBotaoSim, Button pbtnBotaoNao)
        {
            string strScript = "if (confirm('" + pstrTexto + "')) {"
                + "  document.getElementById('" + pbtnBotaoSim.ClientID + "').click(); }"
                + "else {"
                + "  document.getElementById('" + pbtnBotaoNao.ClientID + "').click(); }";

            if (!pbtnBotaoSim.Page.ClientScript.IsStartupScriptRegistered("Confirmar"))
            {
                strScript = "<script language\"javascript\">" + strScript + "</script>";
                pbtnBotaoSim.Page.ClientScript.RegisterStartupScript(pbtnBotaoSim.Page.GetType(), "Confirmar", strScript);
            }
        }

        /// <summary>
        /// Função que valida CNPJ
        /// </summary>
        /// <param name="pCNPJ">CNPJ a ser validado</param>
        public static bool ValidarCNPJ(string pCNPJ)
        {
            pCNPJ = WebUtil.RemoveFormatacao(pCNPJ);

            if (pCNPJ.Length == 14)
            {
                string nMult1 = "543298765432";
                string nMult2 = "6543298765432";
                int nDig1 = 0;
                int nDig2 = 0;

                for (int i = 0; i < 12; i++)
                {
                    nDig1 += Convert.ToInt32(pCNPJ.Substring(i, 1)) * Convert.ToInt32(nMult1.Substring(i, 1));
                }

                for (int i = 0; i < 13; i++)
                {
                    nDig2 += Convert.ToInt32(pCNPJ.Substring(i, 1)) * Convert.ToInt32(nMult2.Substring(i, 1));
                }

                nDig1 = (nDig1 * 10) % 11;
                if (nDig1 == 10)
                {
                    nDig1 = 0;
                }

                nDig2 = (nDig2 * 10) % 11;
                if (nDig2 == 10)
                {
                    nDig2 = 0;
                }

                if ((nDig1 != Convert.ToInt32(pCNPJ.Substring(12, 1))) || (nDig2 != Convert.ToInt32(pCNPJ.Substring(13, 1))))
                {
                    return false;
                }
                else
                {
                    return true;
                }
            }
            else
            {
                return false;
            }
        }

        /// <summary>
        /// Função que valida CPF
        /// </summary>
        /// <param name="pCPF">CPF a ser validado</param>
        public static bool ValidarCPF(string pCPF)
        {
            pCPF = WebUtil.RemoveFormatacao(pCPF);

            if (pCPF.Length == 11)
            {
                int nDig1 = 0;
                int nDig2 = 0;

                // Verifica se não é repetição de números ( 11111111111, 22222222222, etc )
                if (String.Equals(pCPF, "00000000000") || String.Equals(pCPF, "11111111111") || String.Equals(pCPF, "22222222222") || String.Equals(pCPF, "33333333333") || String.Equals(pCPF, "44444444444")
                  || String.Equals(pCPF, "55555555555") || String.Equals(pCPF, "66666666666") || String.Equals(pCPF, "77777777777") || String.Equals(pCPF, "88888888888") || String.Equals(pCPF, "99999999999"))
                {
                    return false;
                }

                for (int i = 10; i > 1; i--)
                {
                    nDig1 += Convert.ToInt32(pCPF.Substring(10 - i, 1)) * i;
                }

                for (int i = 11; i > 1; i--)
                {
                    nDig2 += Convert.ToInt32(pCPF.Substring(11 - i, 1)) * i;
                }

                nDig1 = (nDig1 * 10) % 11;
                if (nDig1 == 10)
                {
                    nDig1 = 0;
                }

                nDig2 = (nDig2 * 10) % 11;
                if (nDig2 == 10)
                {
                    nDig2 = 0;
                }

                if ((nDig1 != Convert.ToInt32(pCPF.Substring(9, 1))) || (nDig2 != Convert.ToInt32(pCPF.Substring(10, 1))))
                {
                    return false;
                }
                else
                {
                    return true;
                }
            }
            else
            {
                return false;
            }
        }

        /// <summary>
        /// Função que remove mascara de formatação dos campos
        /// </summary>
        /// <param name="pTexto">Texto a ser tratado</param>
        /// <returns>Textto sem formatação</returns>
        public static string RemoveFormatacao(string pTexto)
        {
            pTexto = pTexto.Replace(".", "");
            pTexto = pTexto.Replace("-", "");
            pTexto = pTexto.Replace("/", "");
            pTexto = pTexto.Replace("_", "");

            return pTexto;
        }

        public static void DimensaoPopUp(string pCodigo, ref short pAltura, ref short pLargura)
        {
            if (pCodigo == "P")
            {
                pAltura = 300;
                pLargura = 500;
            }
            else if (pCodigo == "M")
            {
                pAltura = 400;
                pLargura = 600;
            }
            else if (pCodigo == "G")
            {
                pAltura = 500;
                pLargura = 900;
            }
            else
            {
                pAltura = 400;
                pLargura = 600;
            }
        }

        public static bool ValidaAno(short pAno)
        {
            bool retorno = true;
            try
            {
                if (pAno.ToString().Length == 0)
                {
                    return false;
                }
                DateTime Data = Convert.ToDateTime("01/01/" + pAno);
            }
            catch
            {
                retorno = false;
            }

            return retorno;
        }

        public static bool ValidaData(string pData)
        {
            bool blnRetorno = true;

            try
            {
                if (pData.Length == 0)
                {
                    return false;
                }

                DateTime dt = Convert.ToDateTime(pData);
            }
            catch
            {
                blnRetorno = false;
            }

            return blnRetorno;
        }

        public static bool ValidarNumerico(string pValor)
        {
            bool blnRetorno = true;

            try
            {
                if (pValor.Length == 0)
                {
                    return false;
                }

                int intValor = Convert.ToInt32(pValor);
            }
            catch
            {
                blnRetorno = false;
            }

            return blnRetorno;
        }

        public static bool ComparaData(string pDtaInicial, string pDtaFinal, bool pExibir, string pMsgOut, System.Web.UI.Page pPagina)
        {
            if (WebUtil.RemoveFormatacao(pDtaInicial) != "")
            {
                if (!WebUtil.ValidaData(pDtaInicial))
                {
                    if (pExibir)
                    {
                        WebUtil.Alert("Data Início inválida", pPagina);
                    }
                    return false;
                }
            }
            if (WebUtil.RemoveFormatacao(pDtaFinal) != "")
            {
                if (!WebUtil.ValidaData(pDtaFinal))
                {
                    if (pExibir)
                    {
                        WebUtil.Alert("Data Fim inválida", pPagina);
                    }
                    return false;
                }
            }
            if (WebUtil.RemoveFormatacao(pDtaInicial) != "" && WebUtil.RemoveFormatacao(pDtaFinal) != "")
            {
                if (Convert.ToDateTime(pDtaInicial) > Convert.ToDateTime(pDtaFinal))
                {
                    if (pExibir)
                    {
                        WebUtil.Alert((pMsgOut != "" ? pMsgOut : "Data Inicial maior que a final."), pPagina);
                    }
                    return false;
                }
            }
            return true;
        }

        public static void FecharJanela()
        {
            string vFechar = "<script language=JavaScript>";
            vFechar += "{ window.close(); }";
            vFechar += "</script>";
            HttpContext.Current.Response.Write(vFechar);
        }

        public static void AddMenuItem(MenuItemCollection itensMenu, string pNomePai, string pNomeItem, string pText, string pToolTip)
        {
            MenuItem item = new MenuItem();
            item.Text = pText;
            item.Value = pNomeItem;
            item.ToolTip = pToolTip;

            int i = 0;
            bool exist = false;
            for (i = 0; i < itensMenu.Count; i++)
            {
                if (itensMenu[i].Value == pNomePai)
                {
                    exist = true;
                    break;
                }
            }
            if (exist)
                itensMenu[i].ChildItems.Add(item);
            else
                itensMenu.Add(item);
        }

        public static int RetornaIndiceMenuItem(MenuItemCollection itensMenu, string pNomeItem)
        {
            int retorno = -1;
            for (int i = 0; i < itensMenu.Count; i++)
            {
                if (itensMenu[i].Value == pNomeItem)
                {
                    retorno = i;
                    break;
                }
            }

            return retorno;
        }

        public static void RemoveMenuItem(MenuItemCollection itensMenu, string pNomeItem)
        {
            foreach (MenuItem item in itensMenu)
            {
                if (item.Value == pNomeItem)
                {
                    itensMenu.Remove(item);
                    break;
                }

                if (item.ChildItems.Count > 0)
                    WebUtil.RemoveMenuItem(item.ChildItems, pNomeItem);
            }
        }

        public static void EnabledMenuItem(MenuItemCollection itensMenu, string pNomeItem, bool plocked)
        {
            foreach (MenuItem item in itensMenu)
            {
                if (item.Value == pNomeItem)
                {
                    item.Enabled = plocked;
                    break;
                }
                if (item.ChildItems.Count > 0)
                    WebUtil.EnabledMenuItem(item.ChildItems, pNomeItem, plocked);
            }
        }

        public static void TextoMenuItem(MenuItemCollection itensMenu, string pNomeItem, string pTexto, string pToolTip)
        {
            foreach (MenuItem item in itensMenu)
            {
                if (item.Value == pNomeItem)
                {
                    item.Text = (pTexto != "" ? pTexto : item.Text);
                    item.ToolTip = (pToolTip != "" ? pToolTip : item.ToolTip);
                    break;
                }
                if (item.ChildItems.Count > 0)
                    WebUtil.TextoMenuItem(item.ChildItems, pNomeItem, pTexto, pToolTip);
            }
        }

        public static string MontaMesExtenso(short mes)
        {
            string extenso = "";

            switch (mes)
            {
                case 01:
                    extenso = "Janeiro";
                    break;
                case 02:
                    extenso = "Fevereiro";
                    break;
                case 03:
                    extenso = "Março";
                    break;
                case 04:
                    extenso = "Abril";
                    break;
                case 05:
                    extenso = "Maio";
                    break;
                case 06:
                    extenso = "Junho";
                    break;
                case 07:
                    extenso = "Julho";
                    break;
                case 08:
                    extenso = "Agosto";
                    break;
                case 09:
                    extenso = "Setembro";
                    break;
                case 10:
                    extenso = "Outubro";
                    break;
                case 11:
                    extenso = "Novembro";
                    break;
                case 12:
                    extenso = "Dezembro";
                    break;
            }
            return (extenso);
        }
    }
}