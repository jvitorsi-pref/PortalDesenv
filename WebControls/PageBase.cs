using System;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Collections;
using System.Linq;

namespace PortalSiga.WebControls
{
    public class PageBase : System.Web.UI.Page
    {
        protected string PermissaoNecessaria = "";
        virtual public bool DisableUserCheckAccess
        {
            get
            {
                return (ViewState["disableusercheckaccess"] == null) ? false : Convert.ToBoolean(ViewState["disableusercheckaccess"]);
            }
            set
            {
                ViewState["disableusercheckaccess"] = value;
            }
        }
        public enum TipoAcaoPaginaEnum
        {
            Novo
           ,
            Selecionar
                ,
            Gravar
                , Limpar
        }
        virtual public void ControlaToolbar(TipoAcaoPaginaEnum pTipoAcao)
        {
            Button btnNovo = (Button)FindControl("btnNovo");
            Button btnGravar = (Button)FindControl("btnGravar");
            Button btnExcluir = (Button)FindControl("btnExcluir");
            Button btnSelecionar = (Button)FindControl("btnSelecionar");
            Button btnPesquisar = (Button)FindControl("btnPesquisar");

            if (btnNovo != null)
            {
                btnNovo.Enabled = (pTipoAcao == TipoAcaoPaginaEnum.Limpar) || (pTipoAcao == TipoAcaoPaginaEnum.Novo);
            }

            if (btnGravar != null)
            {
                btnGravar.Enabled = pTipoAcao != TipoAcaoPaginaEnum.Limpar;
            }

            if (btnExcluir != null)
            {
                btnExcluir.Enabled = (pTipoAcao == TipoAcaoPaginaEnum.Selecionar) || (pTipoAcao == TipoAcaoPaginaEnum.Gravar);
            }

            if (btnSelecionar != null)
            {
                btnSelecionar.Enabled = (pTipoAcao == TipoAcaoPaginaEnum.Limpar);
            }

            if (btnPesquisar != null)
            {
                btnPesquisar.Enabled = (pTipoAcao == TipoAcaoPaginaEnum.Limpar);
            }

        }
        protected override void OnError(EventArgs e)
        {
            Exception ex = HttpContext.Current.Server.GetLastError();

            if (ex.GetType().Name == "ApplicationException")
            {
                ExibirMensagemErro(ex.Message);
                Server.ClearError();
            }
            else
            {
                Session["Exception"] = ex;
                Server.ClearError();

                //string strURL = "http://" + Request.Url.Authority + "/Error.aspx";
                //Response.Redirect(strURL);
                Response.Write(ex.Message);
                Response.Write("<br />");
                Response.Write(ex.InnerException);
                Response.Write("<br />");
                Response.Write(ex.HelpLink);
                Response.Write("<br />");
                Response.Write(ex.Source);
                Response.Write("<br />");
                Response.Write(ex.StackTrace);
                Response.Write("<br />");
                Response.Write(ex.TargetSite);
                Response.End();
            }
        }
        private void ExibirMensagemErro(string pTexto)
        {
            pTexto = pTexto.Replace("'", "´");

            string strMessage = "<script language=\"javascript\"> alert('" + pTexto + "');";
            strMessage = strMessage.Replace(Convert.ToChar(10).ToString(), "");
            strMessage = strMessage.Replace(Convert.ToChar(13).ToString(), "");
            strMessage += "history.go(-1); </script>";

            Response.Write(strMessage);
        }
        virtual public void AtribuirBotaoDefault(WebControl pCampo, WebControl pBotao)
        {
            if (!ClientScript.IsStartupScriptRegistered("AtribuirBotaoDefault"))
            {
                string script = "function AtribuirBotaoDefault() {";
                script += "\n  var keyCode = event.keyCode ? event.keyCode : event.which ? event.which : event.charCode;";
                script += "\n  if (keyCode == 13) {";
                script += "\n    event.returnValue=false;";
                script += "\n    event.cancel=true;";
                script += "\n    document.getElementById('" + pBotao.ClientID + "').click();";
                script += "\n  }";
                script += "\n}";

                ClientScript.RegisterStartupScript(GetType(), "AtribuirBotaoDefault", script, true);
            }

            if (pCampo.Attributes["onkeypress"] == null || pCampo.Attributes["onkeypress"].IndexOf("javascript:AtribuirBotaoDefault();") == -1)
            {
                pCampo.Attributes["onkeypress"] += "javascript:AtribuirBotaoDefault();";
            }
        }
        public void AtribuirEventoOnblur(WebControl pCampo, WebControl pBotao)
        {
            string retorno = "JavaScript:if (document.getElementById('" + pCampo.ClientID + "').value.length > 0)"; // Verifica se o campo foi preenchido
            retorno += " document.getElementById('" + pBotao.ClientID + "').click();"; // Se sim, dispara o botao

            pCampo.Attributes.Add("onblur", retorno);
        }
        public static void Alert(string strText, Page pgPagina)
        {
            strText = strText.Replace("'", "´");

            string strMessage = "alert('" + strText + "');";
            strMessage = strMessage.Replace(Convert.ToChar(10).ToString(), "");
            strMessage = strMessage.Replace(Convert.ToChar(13).ToString(), "");

            ScriptManager.RegisterStartupScript(pgPagina
                                               , pgPagina.GetType()
                                               , Guid.NewGuid().ToString()
                                               , strMessage
                                               , true);
        }
        public static void FecharJanela(PageBase pPagina)
        {
            string scriptFecharJanela = "<script language='javascript'>window.close();</script>";

            ScriptManager.RegisterStartupScript(pPagina
                                              , pPagina.GetType()
                                              , Guid.NewGuid().ToString()
                                              , scriptFecharJanela
                                              , false);
        }
        public static void Imprimir(PageBase pPagina)
        {
            string strScript = "<script language='javascript'>window.print();</script>";

            ScriptManager.RegisterStartupScript(pPagina
                                                                                , pPagina.GetType()
                                                                                , Guid.NewGuid().ToString()
                                                                                , strScript
                                                                                , false);
        }
        public static int GetIndexByName(DataGrid GridControl, string NameHeader)
        {
            int intQtdeArrayGrid = 0;
            int intQtdeColumnsGridControl = 0;
            string NomePropriedade = "";
            ArrayList arrColunasGrid = null;

            intQtdeColumnsGridControl = GridControl.Columns.Count;
            NomePropriedade = !GridControl.AutoGenerateColumns ? "columns" : "autoGenColumnsArray";
            arrColunasGrid = (ArrayList)PageBase.GetPrivateField(GridControl, NomePropriedade);
            intQtdeArrayGrid = arrColunasGrid.Count;

            if (NomePropriedade.Equals("autoGenColumnsArray"))
            {
                arrColunasGrid = null;
                arrColunasGrid = (ArrayList)PageBase.GetPrivateField(GridControl, "columns");
                arrColunasGrid.AddRange((ArrayList)PageBase.GetPrivateField(GridControl, NomePropriedade));
                intQtdeArrayGrid = arrColunasGrid.Count;
                intQtdeColumnsGridControl = 0;
            }

            if (arrColunasGrid != null)
            {
                for (int i = 0; i < intQtdeArrayGrid; i++)
                {
                    if (((DataGridColumn)arrColunasGrid[i]).HeaderText.ToUpper().Equals(NameHeader.ToUpper()))
                    {
                        return !(GridControl.AutoGenerateColumns) ? i : i + intQtdeColumnsGridControl;
                    }
                    else if (((DataGridColumn)arrColunasGrid[i]).GetType().Name.Equals("ButtonColumn"))
                    {
                        if (((ButtonColumn)arrColunasGrid[i]).CommandName.ToUpper().Equals(NameHeader.ToUpper()))
                        {
                            return !(GridControl.AutoGenerateColumns) ? i : i + intQtdeColumnsGridControl;
                        }
                    }
                }
            }

            return -1;
        }
        public static object GetPrivateField(object pObjeto, string NomePropriedade)
        {
            object Field = null;

            if (pObjeto == null)
            {
                throw new ArgumentNullException("pObjeto", "pObjeto deve ser um objeto instanciado.");
            }

            if (NomePropriedade == null || NomePropriedade.Trim() == "")
            {
                throw new ArgumentOutOfRangeException("NomePropriedade", "NomePropriedade não pode ser vazio.");
            }

            Type ObjectType = pObjeto.GetType();
            System.Reflection.FieldInfo PrivateField = ObjectType.GetField(NomePropriedade, System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.IgnoreCase);

            if (PrivateField == null)
            {
                throw new ArgumentOutOfRangeException("NomePropriedade", ObjectType.FullName + " não tem o campo : " + NomePropriedade + ".");
            }

            Field = PrivateField.GetValue(pObjeto);
            return Field;
        }
        public static void AbrirPopupModal(PageBase pPagina, string pPaginaPopup, int pAltura, int pLargura, bool pScrollbars)
        {
            string m_strScroll = pScrollbars ? "yes" : "no";
            string m_strHost = "http://" + pPagina.Request.Url.Host + pPagina.Request.ApplicationPath;
            m_strHost += pPaginaPopup;

            string m_caracteristicas = "dialogHeight=" + pAltura + "px;dialogWidth=" + pLargura + "px; dialogTop: px; dialogLeft: px; edge: Sunken; center: Yes; resizable: Yes; status: No; help: No; scroll: " + m_strScroll;

            string _strChamada = "var retVal = window.showModalDialog('" + m_strHost + "', window,'" + m_caracteristicas + "');";

            ScriptManager.RegisterStartupScript(pPagina
                                                , pPagina.GetType()
                                                , Guid.NewGuid().ToString()
                                                , _strChamada
                                                , true);
        }
        public static void SignOut(PageBase pPagina)
        {
            HttpContext.Current.Session.RemoveAll();
            System.Web.Security.FormsAuthentication.SignOut();
            string _strRetorno = "<script language\"javascript\">";
            _strRetorno += "\nwindow.parent.location.href = 'login.aspx';";
            _strRetorno += "\n</script>";
            ScriptManager.RegisterStartupScript(pPagina, pPagina.GetType(), "Rodape", _strRetorno, true);
        }
        ///////////////////////////////////////OnLoad - Carrega a página inicial
        protected override void OnLoad(EventArgs e)
        {
            string urlAtual = Request.AppRelativeCurrentExecutionFilePath.ToLower();
            if (urlAtual.StartsWith("~/arearestrita/") &&
                !urlAtual.EndsWith("/login.aspx") &&
                !urlAtual.Contains("/webservice/dadosloterestrito"))
            {
                if (string.IsNullOrEmpty(SessaoUsuario.LoginUsuario))
                {
                    System.Web.Security.FormsAuthentication.SignOut();
                    Response.Redirect("~/AreaRestrita/Login.aspx");
                    return;
                }
            }
            base.OnLoad(e);

            if (!string.IsNullOrEmpty(PermissaoNecessaria))
            {
                // CORREÇÃO BUG 2: usuário com troca de senha obrigatória (TrocarSenha == "S")
                // não tem suas permissões carregadas ainda e seria barrado em qualquer página
                // que tenha PermissaoNecessaria definido, inclusive as da Minha Área.
                // A solução é permitir acesso apenas às páginas de troca de senha e dados pessoais,
                // redirecionando qualquer outra tentativa de acesso de volta para Principal.
                if (SessaoUsuario.TrocarSenha == "S")
                {
                    urlAtual = Request.AppRelativeCurrentExecutionFilePath.ToLower();
                    bool paginaPermitida = urlAtual.Contains("menuareadadospessoais")
                                       || urlAtual.Contains("alterarsenha")
                                       || urlAtual.Contains("dadospessoais");

                    if (!paginaPermitida)
                        Response.Redirect("~/AreaRestrita/Principal.aspx");

                    // Está em página permitida — deixa passar sem checar permissões
                    return;
                }

                // Fluxo normal: verifica permissão do usuário
                if (!UsuarioTemPermissao(PermissaoNecessaria))
                {
                    Response.Redirect("~/AreaRestrita/Principal.aspx");
                    return;
                }
            }
        }
        ///////////////////////////////////////
        public static bool UsuarioTemPermissao(string permissoesNecessarias)
        {
            var permissoesUsuario = SessaoUsuario.PermissoesTelas;

            if (string.IsNullOrEmpty(permissoesUsuario))
                return false;

            string[] permissoesDoUsuario = permissoesUsuario.Split(';');
            string[] permissoesNecessariasArray = permissoesNecessarias.Split(';');

            return permissoesNecessariasArray.Any(permNecessaria =>
                permissoesDoUsuario.Contains(permNecessaria, StringComparer.OrdinalIgnoreCase));
        }
        private void AtualizarNomeUsuario()
        {
            if (SessaoUsuario.NomeUsuario != null)
            {
                string nome = SessaoUsuario.NomeUsuario;
                if (!string.IsNullOrEmpty(nome))
                {
                    nome = nome.Split(' ')[0];
                    nome = char.ToUpper(nome[0]) + nome.Substring(1).ToLower();

                    // Procura se a página tem um lblUsuario
                    var lblUsuario = FindControlRecursive(this, "lblUsuario") as Label;
                    if (lblUsuario != null)
                    {
                        lblUsuario.Text = "Olá " + nome;
                    }
                }
            }
        }
        public static Control FindControlRecursive(Control root, string id)
        {
            if (root.ID == id)
                return root;
            foreach (Control control in root.Controls)
            {
                Control foundControl = FindControlRecursive(control, id);
                if (foundControl != null)
                    return foundControl;
            }
            return null;
        }
        protected void Logout()
        {
            Session.RemoveAll();
            System.Web.Security.FormsAuthentication.SignOut();

            string script = "<script language='javascript'>";
            script += "window.parent.location.href = '~/AreaRestrita/Login.aspx';";
            script += "</script>";

            ClientScript.RegisterClientScriptBlock(GetType(), "LogoutScript", script);
        }
    }
}
