using PortalSiga.Model.AreaRestrita.Cursos;
using PortalSiga.OracleDAL.AreaRestrita.Cursos;
using PortalSiga.WebControls;
using System;
using System.Net.Mail;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace WebInterface
{
    public partial class AvaliacaoQGIS : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if(!IsPostBack)
            {
                LimparCampos();
            }
        }

        protected void btnEnviar_Click(object sender, EventArgs e)
        {
            if(ValidaCampos())
            {
                CursoAvaliacaoInfo Info = new CursoAvaliacaoInfo();
                Info.Nome = txtNome.Text;
                Info.NomeCurso = "QGIS";
                Info.DscEmail = txtEmail.Text;
                Info.DscHierarquia = txtArea.Text;
                Info.NumMes = ddlMes.SelectedItem.Value;
                Info.NumAno = txtAno.Text;
                Info.NomInstrutor = txtInstrutor.Text;
                Info.IndConhecIni = rblConhecInicio.SelectedValue;
                Info.IndConhecFim = rblConhecFim.SelectedValue;
                Info.IndObjClaros = rblObjClaros.SelectedValue;
                Info.IndConteudoOrg = rblConteudo.SelectedValue;
                Info.IndCargaCurso = rblCarga.SelectedValue;
                Info.IndExpecAtend = rblExpectativa.SelectedValue;
                Info.DscComenteResp = txtComentaConteudo.Text;
                Info.DscAspecVali = txtAspectoUteis.Text;
                Info.DscMelhorar = txtMelhorias.Text;
                Info.DscSugestao = txtSugestao.Text;
                new CursoAvaliacaoDAL().Incluir(Info);

                //Emviar email
                string strHTML = "<br /><br />Recebemos sua avaliação para o Curso QGIS.";
                strHTML += "<br /><br />Agradecemos seu feedback, ele nos ajuda na evolução do curso!";
                strHTML += "<br /><br />Conte conosco se precisar de algo.";
                strHTML += "<br /><br />A equipe SIGA está à disposição.";

                new EnvioEmail().EnviarEmail_CopiaGgi(txtEmail.Text, "Avaliação do curso QGIS enviada com sucesso", txtNome.Text, strHTML);

                ScriptManager.RegisterStartupScript(this, GetType(), "esconderLoading", "esconderLoading();", true);

                ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                "swalPadrao('Sucesso!', 'Avaliação enviada com sucesso.', 'success')", true);
                LimparCampos();
            }
        }
        private bool ValidaCampos()
        {
            bool nenhumItemSelecionado = true;
            if (txtNome.Text == string.Empty)
            {
                txtNome.Focus();
                ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                "swalPadrao('Atenção!', 'Informe seu nome.', 'warning')", true);
                return false;
            }
            if (txtEmail.Text == string.Empty)
            {
                txtEmail.Focus();
                ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                "swalPadrao('Atenção!', 'Informe seu email.', 'warning')", true);
                return false;
            }
            else
            {
                try
                {
                    MailAddress m = new MailAddress(txtEmail.Text);
                }
                catch (FormatException)

                {
                    txtEmail.Focus();
                    ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                    "swalPadrao('Atenção!', 'Informe um e-mail correto.', 'warning')", true);
                    return false;
                }
            }
            if (txtArea.Text == string.Empty)
            {
                txtArea.Focus();
                ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                "swalPadrao('Atenção!', 'Informe sua área.', 'warning')", true);
                return false;
            }
            if (ddlMes.SelectedItem.Value.ToString() == "")
            {
                ddlMes.Focus();
                ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                "swalPadrao('Atenção!', 'Selecione o mês do curso.', 'warning')", true);
                return false;
            }
            if (txtAno.Text == string.Empty)
            {
                txtAno.Focus();
                ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                "swalPadrao('Atenção!', 'Informe o ano do curso.', 'warning')", true);
                return false;
            }
            if (txtInstrutor.Text == string.Empty)
            {
                txtInstrutor.Focus();
                ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                "swalPadrao('Atenção!', 'Informe o nome do instrutor.', 'warning')", true);
                return false;
            }

            foreach (ListItem item in rblConhecInicio.Items)
            {
                if (item.Selected)
                {
                    nenhumItemSelecionado = false;
                    break;
                }
            }
            if (nenhumItemSelecionado)
            {
                rblConhecInicio.Focus();
                ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                 "swalPadrao('Atenção!', 'Selecione o nível de conhecimento inicial.', 'warning')", true);
                return false;
            }

            nenhumItemSelecionado = true;
            foreach (ListItem item in rblConhecFim.Items)
            {
                if (item.Selected)
                {
                    nenhumItemSelecionado = false;
                    break;
                }
            }
            if (nenhumItemSelecionado)
            {
                rblConhecFim.Focus();
                ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                 "swalPadrao('Atenção!', 'Selecione o nível de conhecimento final.', 'warning')", true);
                return false;
            }

            nenhumItemSelecionado = true;
            foreach (ListItem item in rblObjClaros.Items)
            {
                if (item.Selected)
                {
                    nenhumItemSelecionado = false;
                    break;
                }
            }
            if (nenhumItemSelecionado)
            {
                rblObjClaros.Focus();
                ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                 "swalPadrao('Atenção!', 'Selecione uma opção para: Os objetivos foram claros.', 'warning')", true);
                return false;
            }

            nenhumItemSelecionado = true;
            foreach (ListItem item in rblConteudo.Items)
            {
                if (item.Selected)
                {
                    nenhumItemSelecionado = false;
                    break;
                }
            }
            if (nenhumItemSelecionado)
            {
                rblConteudo.Focus();
                ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                 "swalPadrao('Atenção!', 'Selecione uma opção para: O conteúdo foi organizado e planejado.', 'warning')", true);
                return false;
            }

            nenhumItemSelecionado = true;
            foreach (ListItem item in rblCarga.Items)
            {
                if (item.Selected)
                {
                    nenhumItemSelecionado = false;
                    break;
                }
            }
            if (nenhumItemSelecionado)
            {
                rblCarga.Focus();
                ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                 "swalPadrao('Atenção!', 'Selecione uma opção para: A carga do curso foi apropriada.', 'warning')", true);
                return false;
            }

            nenhumItemSelecionado = true;
            foreach (ListItem item in rblExpectativa.Items)
            {
                if (item.Selected)
                {
                    nenhumItemSelecionado = false;
                    break;
                }
            }
            if (nenhumItemSelecionado)
            {
                rblExpectativa.Focus();
                ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                 "swalPadrao('Atenção!', 'Selecione uma opção para: A expectativa foi atendida.', 'warning')", true);
                return false;
            }

            if (txtComentaConteudo.Text == string.Empty)
            {
                txtComentaConteudo.Focus();
                ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                "swalPadrao('Atenção!', 'Comente suas respostas sobre o conteúdo do curso.', 'warning')", true);
                return false;
            }
            if (txtAspectoUteis.Text == string.Empty)
            {
                txtAspectoUteis.Focus();
                ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                "swalPadrao('Atenção!', 'Informe quais aspectos deste curso foram mais úteis ou valiosos.', 'warning')", true);
                return false;
            }
            if (txtMelhorias.Text == string.Empty)
            {
                txtMelhorias.Focus();
                ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                "swalPadrao('Atenção!', 'Informe como podemos melhorar este curso.', 'warning')", true);
                return false;
            }
            if (txtSugestao.Text == string.Empty)
            {
                txtSugestao.Focus();
                ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                "swalPadrao('Atenção!', 'Informe se tem alguma sugestão.', 'warning')", true);
                return false;
            }
            return true;
        }
        private void LimparCampos()
        {
            txtNome.Text = string.Empty;
            txtEmail.Text = string.Empty;
            txtArea.Text = string.Empty;
            ddlMes.SelectedIndex = ddlMes.Items.IndexOf(ddlMes.Items.FindByValue(""));
            txtAno.Text = string.Empty;
            txtInstrutor.Text = string.Empty;
            foreach (ListItem item in rblConhecInicio.Items)
            {
                item.Selected = false;
            }
            foreach (ListItem item in rblConhecFim.Items)
            {
                item.Selected = false;
            }
            foreach (ListItem item in rblObjClaros.Items)
            {
                item.Selected = false;
            }
            foreach (ListItem item in rblConteudo.Items)
            {
                item.Selected = false;
            }
            foreach (ListItem item in rblCarga.Items)
            {
                item.Selected = false;
            }
            foreach (ListItem item in rblExpectativa.Items)
            {
                item.Selected = false;
            }
            txtComentaConteudo.Text = string.Empty;
            txtAspectoUteis.Text = string.Empty;
            txtMelhorias.Text = string.Empty;
            txtSugestao.Text = string.Empty;
        }
    }
}