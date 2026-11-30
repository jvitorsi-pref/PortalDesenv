using PortalSiga.Model.AreaRestrita.Metadados;
using PortalSiga.OracleDAL.AreaRestrita.Metadados;
using PortalSiga.WebControls;
using System;
using System.Data;
using System.Net.Mail;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace WebInterface.AreaRestrita.Metadados
{
    public partial class MeusMetadadosEditar : PageBase
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                txtID.Text = Request.QueryString.Get("pID");

                CarregaCombos();
                CarregarCampos();

                if(lblStatusMetadado.Text == "Novo")
                {
                    btnSalvarNotificar.Visible = true;
                    Msg14.Visible = true;
                    lblMsgBotao.Visible = true;
                }
                else
                {
                    btnSalvarNotificar.Visible = false;
                    Msg14.Visible = false;
                    lblMsgBotao.Visible = false;
                }
            }
        }
        private void CarregaCombos()
        {
            DataTable dt = new TipoDataDAL().ComboTipoData();
            ddlCitacaoTipoData.DataSource = dt;
            ddlCitacaoTipoData.DataBind();
            ddlCitacaoTipoData.Items.Insert(0, new ListItem("Selecione", ""));

            dt = new FrequenciaManutencaoDAL().ComboFreqManut();
            ddlManutFrequencia.DataSource = dt;
            ddlManutFrequencia.DataBind();
            ddlManutFrequencia.Items.Insert(0, new ListItem("Selecione", ""));
        }
        private void CarregarCampos()
        {
            MetadadoInfo info = new MetadadoDAL().SelecionaMetadadoCompleto(txtID.Text);

            lblTema.Text = info.NomTema;
            lblCamada.Text = info.NomCamada;
            lblStatusMetadado.Text = info.DscStatusVisual;
            txtCitacaoData.Text = info.CitData;
            ddlCitacaoTipoData.SelectedIndex = ddlCitacaoTipoData.Items.IndexOf(ddlCitacaoTipoData.Items.FindByValue(info.CitIdTpoData));
            txtCitacaoResumo.Text = info.CitResumo;
            txtRespNome.Text = info.RespNome;
            txtRespEmail.Text = info.RespEmail;
            txtPalavraChaveDesc.Text = info.PalPalChave;
            txtQualidadeDeclaracao.Text = info.QualDeclar;
            ddlManutFrequencia.SelectedIndex = ddlManutFrequencia.Items.IndexOf(ddlManutFrequencia.Items.FindByValue(info.ManutFreq));
            txtMetametaNome.Text = info.MMetaNome;
            txtMetametaEmail.Text = info.MMetaEmail;
            txtMetametaSetorOrganiz.Text = info.MMetaOraniz;
            txtMetametaTelefone.Text = info.MMetaTelefone;
            txtMetametaEndereco.Text = info.MMetaEndereco;
            txtMetametaCidade.Text = info.MMetaCidade;
            txtMetametaAreaAdmin.Text = info.MMetaAreaAdm;
            txtMetametaCep.Text = info.MMetaCep;
            txtMetametaPais.Text = info.MMetaPais;

            if(lblStatusMetadado.Text == "Em Análise")
            {
                txtCitacaoData.Enabled = false;
                ddlCitacaoTipoData.Enabled = false;
                txtCitacaoResumo.Enabled = false;
                txtRespNome.Enabled = false;
                txtRespEmail.Enabled = false;
                txtPalavraChaveDesc.Enabled = false;
                txtQualidadeDeclaracao.Enabled = false;
                ddlManutFrequencia.Enabled = false;
                txtMetametaNome.Enabled = false;
                txtMetametaEmail.Enabled = false;
                txtMetametaSetorOrganiz.Enabled = false;
                txtMetametaTelefone.Enabled = false;
                txtMetametaEndereco.Enabled = false;
                txtMetametaCidade.Enabled = false;
                txtMetametaAreaAdmin.Enabled = false;
                txtMetametaCep.Enabled = false;
                txtMetametaPais.Enabled = false;
            }
        }
        private bool Validar()
        {
            if (txtCitacaoData.Text == "")
            {
                ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                "swalPadrao('Atenção!', 'Informe a data do Metadado.', 'warning')", true);
                return false;
            }
            if (ddlCitacaoTipoData.SelectedItem.Value == "")
            {
                ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                "swalPadrao('Atenção!', 'Informe um tipo de data do Metadado.', 'warning')", true);
                return false;
            }
            if (txtCitacaoResumo.Text == "")
            {
                ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                "swalPadrao('Atenção!', 'Preencha o campo Resumo com uma breve descrição.', 'warning')", true);
                return false;
            }
            else
            {
                int contar = txtCitacaoResumo.Text.Length;
                if (contar < 15)
                {
                    ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                "swalPadrao('Atenção!', 'O resumo não pode ter menos de 15 caracteres.', 'warning')", true);
                    return false;
                }
            }
            if (txtRespNome.Text == "")
            {
                ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                "swalPadrao('Atenção!', 'Informe o Setor responsável pela camada.', 'warning')", true);
                return false;
            }
            if (txtRespEmail.Text == "")
            {
                ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                "swalPadrao('Atenção!', 'Informe o Email do responsável pela camada.', 'warning')", true);
                return false;
            }
            if (txtPalavraChaveDesc.Text == "")
            {
                ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                "swalPadrao('Atenção!', 'Inclua palavras chave para a camada.', 'warning')", true);
                return false;
            }
            if (txtQualidadeDeclaracao.Text == "")
            {
                ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                "swalPadrao('Atenção!', 'Preencha a descrição detalhada do Metadado.', 'warning')", true);
                return false;
            }
            else
            {
                int contar = txtQualidadeDeclaracao.Text.Length;
                if(contar < 50)
                {
                    ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                "swalPadrao('Atenção!', 'A descrição detalhada do Metadado não pode ter menos de 50 caracteres.', 'warning')", true);
                    return false;
                }
            }
            if (ddlManutFrequencia.SelectedItem.Value == "")
            {
                ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                "swalPadrao('Atenção!', 'Informe a frequência de manutenção.', 'warning')", true);
                return false;
            }
            if (txtMetametaNome.Text == "")
            {
                ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                "swalPadrao('Atenção!', 'Informe o nome do responsável pelo preenchimento deste Metadado.', 'warning')", true);
                return false;
            }
            if (txtMetametaEmail.Text == "")
            {
                ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                "swalPadrao('Atenção!', 'Informe o e-mail do responsável pelo preenchimento deste Metadado.', 'warning')", true);
                return false;
            }
            if (txtMetametaSetorOrganiz.Text == "")
            {
                ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                "swalPadrao('Atenção!', 'Informe o setor do responsável pelo preenchimento deste Metadado.', 'warning')", true);
                return false;
            }
            if (txtMetametaTelefone.Text == "")
            {
                ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                "swalPadrao('Atenção!', 'Informe o telefone do responsável pelo preenchimento deste Metadado.', 'warning')", true);
                return false;
            }
            if (txtMetametaEndereco.Text == "")
            {
                ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                "swalPadrao('Atenção!', 'Informe o endereço do responsável pelo preenchimento deste Metadado.', 'warning')", true);
                return false;
            }
            if (txtMetametaCidade.Text == "")
            {
                ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                "swalPadrao('Atenção!', 'Informe a cidade do responsável pelo preenchimento deste Metadado.', 'warning')", true);
                return false;
            }
            if (txtMetametaAreaAdmin.Text == "")
            {
                ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                "swalPadrao('Atenção!', 'Informe o UF do responsável pelo preenchimento deste Metadado.', 'warning')", true);
                return false;
            }
            if (txtMetametaCep.Text == "")
            {
                ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                "swalPadrao('Atenção!', 'Informe o CEP do responsável pelo preenchimento deste Metadado.', 'warning')", true);
                return false;
            }
            if (txtMetametaPais.Text == "")
            {
                ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                "swalPadrao('Atenção!', 'Informe o país do responsável pelo preenchimento deste Metadado.', 'warning')", true);
                return false;
            }
            return true;
        }
        protected void btnSalvar_Click(object sender, EventArgs e)
        {
            Salvar();

            ClientScript.RegisterClientScriptBlock(GetType(), "alert",
            "swalPadrao('Sucesso!', 'Metadado atualizado com sucesso', 'success')", true);
        }
        protected void btnSalvarNotificar_Click(object sender, EventArgs e)
        {
            if (Validar())
            {
                Salvar();
                EnviarEmail();

                new MetadadoDAL().AlterarSituacaoMetadado(txtID.Text, "1");//Em Análise

                txtCitacaoData.Enabled = false;
                ddlCitacaoTipoData.Enabled = false;
                txtCitacaoResumo.Enabled = false;
                txtRespNome.Enabled = false;
                txtRespEmail.Enabled = false;
                txtPalavraChaveDesc.Enabled = false;
                txtQualidadeDeclaracao.Enabled = false;
                ddlManutFrequencia.Enabled = false;
                txtMetametaNome.Enabled = false;
                txtMetametaEmail.Enabled = false;
                txtMetametaSetorOrganiz.Enabled = false;
                txtMetametaTelefone.Enabled = false;
                txtMetametaEndereco.Enabled = false;
                txtMetametaCidade.Enabled = false;
                txtMetametaAreaAdmin.Enabled = false;
                txtMetametaCep.Enabled = false;
                txtMetametaPais.Enabled = false;

                ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                "swalPadrao('Sucesso!', 'Metadado salvo com sucesso.<br /><b>Equipe Siga foi notificada, aguarde conclusão da análise.</b>', 'success')", true);
            }
        }
        private void Salvar()
        {
            MetadadoInfo info = new MetadadoInfo();
            #region Dados
            info.IdMetadado = txtID.Text;
            info.CitData = txtCitacaoData.Text;
            info.CitIdTpoData = ddlCitacaoTipoData.SelectedItem.Value;
            info.CitResumo = txtCitacaoResumo.Text;
            info.RespNome = txtRespNome.Text;
            info.RespEmail = txtRespEmail.Text;
            info.PalPalChave = txtPalavraChaveDesc.Text;
            info.QualDeclar = txtQualidadeDeclaracao.Text;
            info.ManutFreq = ddlManutFrequencia.SelectedItem.Value;
            info.MMetaNome = txtMetametaNome.Text;
            info.MMetaEmail = txtMetametaEmail.Text;
            info.MMetaOraniz = txtMetametaSetorOrganiz.Text;
            info.MMetaTelefone = txtMetametaTelefone.Text;
            info.MMetaEndereco = txtMetametaEndereco.Text;
            info.MMetaCidade = txtMetametaCidade.Text;
            info.MMetaAreaAdm = txtMetametaAreaAdmin.Text;
            info.MMetaCep = txtMetametaCep.Text;
            info.MMetaPais = txtMetametaPais.Text;
            #endregion

            try
            {
                new MetadadoDAL().AlterarMetadadoUsuario(info);
                ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                "swalPadrao('Sucesso!', 'Metadado salvo com sucesso.', 'success')", true);
            }
            catch (Exception ex)
            {
                ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                "swalPadrao('Erro!', 'Erro: " + ex.Message + "', 'error')", true);
                return;
            }
        }
        private void EnviarEmail()
        {
            string strAssunto = string.Empty;
            string strHTML = string.Empty;
            string strMes = string.Empty;
            string strData = string.Empty;
            strMes = WebUtil.MontaMesExtenso(Convert.ToInt16(DateTime.Today.ToString("MM")));
            strData = DateTime.Today.ToString("dd") + " de " + strMes + " de " + DateTime.Today.ToString("yyyy");

            strAssunto = "Portal Siga - Metadados";

            strHTML = "<table class='tabela' id='Table1' cellspacing='1' cellpadding='1' align='center' border='0' width='70%'>";

            strHTML += "<tr><td align='right'><b style='font-size:small;'>Santo André, " + strData + "</b></td></tr><br />";

            strHTML += "<tr><td><br />Usuário " + SessaoUsuario.NomeUsuario + " terminou de preencher o Metadados.";
            strHTML += "<br />O Metadados " + lblTema.Text + " - " + lblCamada.Text + " já está disponível para aprovação.";
            strHTML += "<br /></td></tr>";

            strHTML += "<tr><td align=center><b><br />SIGA<br />Sistema de Informações Geográficas Andreense</b>";
            strHTML += "<br /><br /><b style='font-size:small; color: Red;'>*** Favor não responder esse e-mail. ***</b></td></tr></table>";

            string strResults = "";
            MailMessage mailMsg = new MailMessage();
            try
            {
                mailMsg.From = new MailAddress("geo@santoandre.sp.gov.br", "GEO");
                mailMsg.To.Add("siga@santoandre.sp.gov.br");
                mailMsg.Bcc.Add("acsgusmao@santoandre.sp.gov.br");
                mailMsg.Bcc.Add("fptoller@santoandre.sp.gov.br");
                mailMsg.Subject = strAssunto;
                mailMsg.SubjectEncoding = System.Text.Encoding.UTF8;
                mailMsg.BodyEncoding = System.Text.Encoding.UTF8;
                mailMsg.Body = strHTML.ToString();
                mailMsg.IsBodyHtml = true;
                SmtpClient smtp = new SmtpClient("PSAEXCH01.santoandre.sp.gov.br");
                smtp.Send(mailMsg);
            }
            catch (Exception erro)
            {
                strResults = " 1ª - HelpLink ==> " + erro.HelpLink;
                strResults += "\n\n 2ª - InnerException = " + erro.InnerException;
                strResults += "\n\n 3ª - Message = " + erro.Message;
                strResults += "\n\n 4ª - Source = " + erro.Source;
                strResults += "\n\n 5ª - StackTrace = " + erro.StackTrace;
                strResults += "\n\n 6ª - TargetSite = " + erro.TargetSite;
            }
            finally
            {
                mailMsg = null;
            }
        }

        #region Mensagens
        protected void Msg1_Click(object sender, ImageClickEventArgs e)
        {
            string Mensagem = "<b>Metadados</b> são as informações sobre as informações.";
            Mensagem += "<br /><br />São muito importantes para que possamos manter a qualidade do que é disponibilizado no SIGA,";
            Mensagem += "garantindo que as informações estão atualizadas e dando segurança aos usuários do sistema.";
            Mensagem += "<br /><br />Este formulário precisa ser preenchido para cada uma das camadas disponibilizadas no sistema,";
            Mensagem += "pois detalha seu conteúdo, criação e responsabilidade.";
            Mensagem += "<br /><br />Por favor, preencha com calma e precisão. Estimamos que você levará cerca de 15 minutos para fazer isso.";
            Mensagem += "<br /><br />Caso você tenha alguma dúvida, por favor, não hesite em entrar em contato.";

            lblMsg.Text = Mensagem;
            Msg1.Focus();
            ScriptManager.RegisterStartupScript(this, GetType(), "showPopup2", "showPopup2();", true);
        }
        protected void Msg2_Click(object sender, ImageClickEventArgs e)
        {
            string Mensagem = "Informe a data e escolha se a data é de criação ou última atualização da camada.";
            lblMsg.Text = Mensagem;
            Msg2.Focus();
            ScriptManager.RegisterStartupScript(this, GetType(), "showPopup2", "showPopup2();", true);
        }
        protected void Msg3_Click(object sender, ImageClickEventArgs e)
        {
            string Mensagem = "Informe a data e escolha se a data é de criação ou última atualização da camada.";
            lblMsg.Text = Mensagem;
            Msg3.Focus();
            ScriptManager.RegisterStartupScript(this, GetType(), "showPopup2", "showPopup2();", true);
        }
        protected void Msg4_Click(object sender, ImageClickEventArgs e)
        {
            string Mensagem = "Escreva um breve resumo das informações disponibilizadas na camada.";
            Mensagem += "<br /><br />Não esqueça de colocar o conteúdo, as fontes utilizadas e o setor responsável pela informação.";
            lblMsg.Text = Mensagem;
            Msg4.Focus();
            ScriptManager.RegisterStartupScript(this, GetType(), "showPopup2", "showPopup2();", true);
        }
        protected void Msg5_Click(object sender, ImageClickEventArgs e)
        {
            string Mensagem = "Forneça os dados sobre o setor ou departamento responsável pela informação da camada disponibilizada no sistema.";
            lblMsg.Text = Mensagem;
            Msg5.Focus();
            ScriptManager.RegisterStartupScript(this, GetType(), "showPopup2", "showPopup2();", true);
        }
        protected void Msg6_Click(object sender, ImageClickEventArgs e)
        {
            string Mensagem = "Nome do Setor ou Departamento responsável pela informação da camada disponibilizada no sistema";
            lblMsg.Text = Mensagem;
            Msg6.Focus();
            ScriptManager.RegisterStartupScript(this, GetType(), "showPopup2", "showPopup2();", true);
        }
        protected void Msg7_Click(object sender, ImageClickEventArgs e)
        {
            string Mensagem = "E-mail do Setor ou do Servidor responsável pela informação da camada disponibilizada no sistema";
            lblMsg.Text = Mensagem;
            Msg7.Focus();
            ScriptManager.RegisterStartupScript(this, GetType(), "showPopup2", "showPopup2();", true);
        }
        protected void Msg8_Click(object sender, ImageClickEventArgs e)
        {
            string Mensagem = "Escreva pelo menos três palavras-chave que ajudam a identificar as informações da camada, separadas por <u>'ponto e virgula'</u>.";
            Mensagem += "<br /><br />Exemplo: <b>UBS; Posto de Saúde; Unidade Básica de Saúde</b>";
            lblMsg.Text = Mensagem;
            Msg8.Focus();
            ScriptManager.RegisterStartupScript(this, GetType(), "showPopup2", "showPopup2();", true);
        }
        protected void Msg9_Click(object sender, ImageClickEventArgs e)
        {
            string Mensagem = "Neste campo você deve detalhar a construção da informação da camada, ou seja, como essas informação foi gerada.";
            lblMsg.Text = Mensagem;
            Msg9.Focus();
            ScriptManager.RegisterStartupScript(this, GetType(), "showPopup2", "showPopup2();", true);
        }
        protected void Msg10_Click(object sender, ImageClickEventArgs e)
        {
            string Mensagem = "De quanto em quanto tempo devemos atualizar essas informações?";
            Mensagem += "<br /><br />A frequência pode ser mensal, anual ou conforme a necessidade.";
            Mensagem += "<br /><br />O responsável pela informação é quem decide com que frequêresponsncia o sistema deverá atualizar as informações.";
            lblMsg.Text = Mensagem;
            Msg10.Focus();
            ScriptManager.RegisterStartupScript(this, GetType(), "showPopup2", "showPopup2();", true);
        }
        protected void Msg11_Click(object sender, ImageClickEventArgs e)
        {
            string Mensagem = "<b>Metadados</b> são as informações sobre as informações.";
            Mensagem += "<br /><br />São muito importantes para que possamos manter a qualidade do que é disponibilizado no SIGA,";
            Mensagem += "garantindo que as informações estão atualizadas e dando segurança aos usuários do sistema.";
            Mensagem += "<br /<br />Este formulário precisa ser preenchido para cada uma das camadas disponibilizadas no";
            Mensagem += "sistema, pois detalha seu conteúdo, criação e responsabilidade.";
            Mensagem += "<br /><br />Por favor, preencha com calma e precisão.";
            Mensagem += "<br /><br />Estimamos que você levará cerca de 15 minutos para fazer isso.";
            Mensagem += "<br /><br />Caso você tenha alguma dúvida, por favor, não hesite em entrar em contato.";
            Mensagem += "<br /><br /><b>IMPORTANTE: </b>Estes dados não serão disponibilizados para o público, ficarão disponíveis apenas para a equipe Siga";
            lblMsg.Text = Mensagem;
            Msg11.Focus();
            ScriptManager.RegisterStartupScript(this, GetType(), "showPopup2", "showPopup2();", true);
        }
        protected void Msg12_Click(object sender, ImageClickEventArgs e)
        {
            string Mensagem = "Servidor responsável pelo preenchimento deste formulário.";
            lblMsg.Text = Mensagem;
            Msg12.Focus();
            ScriptManager.RegisterStartupScript(this, GetType(), "showPopup2", "showPopup2();", true);
        }
        protected void Msg13_Click(object sender, ImageClickEventArgs e)
        {
            string Mensagem = "E-mail do servidor responsável pelo preenchimento deste formulário.";
            lblMsg.Text = Mensagem;
            Msg13.Focus();
            ScriptManager.RegisterStartupScript(this, GetType(), "showPopup2", "showPopup2();", true);
        }
        protected void Msg14_Click(object sender, ImageClickEventArgs e)
        {
            string Mensagem = "O botão 'Salvar' é apenas para gravar as informações.";
            Mensagem += "<br />O botão 'Salvar e Notificar', grava as informações";
            Mensagem += "e notifica a equipe Siga que o Metadados foi preenchido";
            lblMsg.Text = Mensagem;
            Msg14.Focus();
            ScriptManager.RegisterStartupScript(this, GetType(), "showPopup2", "showPopup2();", true);
        }
        #endregion

    }
}