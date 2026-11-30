using PortalSiga.OracleDAL.AreaRestrita.Cursos;
using PortalSiga.WebControls;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace WebInterface.AreaRestrita.AdmSiga.Cursos
{
    public partial class ListarInscritos : PageBase
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            // Define qual permissão é necessária para acessar essa página
            PermissaoNecessaria = "AdminSiga";

            if (!IsPostBack)
            {
                CarregarCombos();
                ddlSituacao.SelectedIndex = ddlSituacao.Items.IndexOf(ddlSituacao.Items.FindByText(Request.QueryString.Get("pSituacao")));
                ddlCurso.SelectedIndex = ddlCurso.Items.IndexOf(ddlCurso.Items.FindByText(Request.QueryString.Get("pCurso")));
                Pesquisar();
            }
        }
        private void CarregarCombos()
        {
            DataTable dt1 = new CursoAlunoInscritoDAL().ComboSituacao();
            ddlSituacao.DataSource = dt1;
            ddlSituacao.DataBind();
            ddlSituacao.Items.Insert(0, new ListItem("Selecione", "-1"));
            ddlNovaSituacao.DataSource = dt1;
            ddlNovaSituacao.DataBind();
            ddlNovaSituacao.Items.Insert(0, new ListItem("Selecione", "-1"));

            DataTable dt2 = new CursoCadastroDAL().ComboCursosTodos();
            ddlCurso.DataSource = dt2;
            ddlCurso.DataBind();
            ddlCurso.Items.Insert(0, new ListItem("Selecione", "-1"));
        }
        protected void ddlSituacao_SelectedIndexChanged(object sender, EventArgs e)
        {
            Pesquisar();
        }
        protected void ddlCurso_SelectedIndexChanged(object sender, EventArgs e)
        {
            Pesquisar();
        }
        private void Pesquisar()
        {
            string pSituacao = (ddlSituacao.SelectedItem.Text == "Selecione" ? "" : ddlSituacao.SelectedItem.Value);
            string pCurso = (ddlCurso.SelectedItem.Text == "Selecione" ? "" : ddlCurso.SelectedItem.Value);

            DataTable dt1 = new CursoAlunoInscritoDAL().ListarSituacao(pSituacao, pCurso);
            if (dt1.Rows.Count > 0)
            {
                rptTabelaDados1.DataSource = dt1;
                rptTabelaDados1.DataBind();
                lblTotal.Text = "Total de registros: " + dt1.Rows.Count.ToString();
                divImg.Visible = true;
            }
            else
            {
                rptTabelaDados1.DataSource = null;
                rptTabelaDados1.DataBind();
                lblTotal.Text = "Total de registros: " + dt1.Rows.Count.ToString();
                divImg.Visible = false;
                ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                "swalPadrao('Atenção!', 'Nenhum registro encontrado.', 'warning')", true);
            }
        }
        protected void btnTabelaDados1_Click(object sender, EventArgs e)
        {
            DataTable dt = new CursoAlunoInscritoDAL().SelecionarSituacao(hfIdRegistro1.Value);

            string idCurso = dt.Rows[0]["ID_CURSO"].ToString();
            string idInscrito = dt.Rows[0]["ID_INSCRITO"].ToString();
            string situacao = dt.Rows[0]["DSC_SITUACAO"].ToString();
            string nomeAluno = dt.Rows[0]["DSC_NOME"].ToString();
            string nomeCurso = dt.Rows[0]["NOM_CURSO"].ToString();

            switch (hfAcao1.Value)
            {
                case "usuario":
                    Response.Redirect("AlunoEditar.aspx?pSituacao=" + ddlSituacao.SelectedItem.Text + "&pID=" + hfIdRegistro1.Value + "&pCurso=" + ddlCurso.SelectedItem.Text);
                    break;
                case "calendario":
                    Response.Redirect("AlunoCalendarioCurso.aspx?pSituacao=" + ddlSituacao.SelectedItem.Text
                        + "&pID=" + hfIdRegistro1.Value + "&pIDCurso="
                        + idCurso + "&pCurso=" + ddlCurso.SelectedItem.Text
                        + "&pIdInscricao=" + idInscrito);
                    break;
                case "email":
                    lblSituacao.Text = situacao;
                    lblID_Inscrito.Text = idInscrito;
                    EnviarEmailAluno(hfIdRegistro1.Value, idCurso, idInscrito);
                    break;
                case "certificado":
                    Response.Redirect("AlunoCertificado.aspx?pSituacao=" + Server.UrlEncode(situacao)
                        + "&pID=" + hfIdRegistro1.Value
                        + "&pIDCurso=" + idCurso
                        + "&pCurso=" + Server.UrlEncode(nomeCurso)
                        + "&pAluno=" + Server.UrlEncode(nomeAluno)
                        + "&pIdInscricao=" + idInscrito);
                    break;
                case "ver":
                    lblSituacaoAtual.Text = situacao;
                    lblID_Aluno.Text = hfIdRegistro1.Value;
                    lblID_Curso.Text = idCurso;
                    lblID_Inscrito.Text = idInscrito;
                    ScriptManager.RegisterStartupScript(this, GetType(), "ShowPopup2", "showPopup2();", true);
                    break;
            }
        }
        private void EnviarEmailAluno(string idAluno, string idCurso, string idInscrito)
        {
            DataTable dt = new CursoAlunoInscritoDAL().DadosAlunoCurso(idAluno, idCurso, idInscrito);
            //Emviar email
            string strHTML = string.Empty;

            if (dt.Rows[0]["IND_SITUACAO"].ToString() == "5")
            {
                ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                "swalPadrao('Atenção!', 'Situação CANCELADO não envia e-mail ao aluno.', 'warning')", true);
                return;
            }
            else if (dt.Rows[0]["IND_SITUACAO"].ToString() == "6")
            {
                ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                "swalPadrao('Atenção!', 'Situação REALIZADO - TOTAL não envia e-mail ao aluno.', 'warning')", true);
                return;
            }
            else if (dt.Rows[0]["IND_SITUACAO"].ToString() == "7")
            {
                ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                "swalPadrao('Atenção!', 'Situação REALIZADO - PARCIAL não envia e-mail ao aluno.', 'warning')", true);
                return;
            }
            else if (dt.Rows[0]["IND_SITUACAO"].ToString() == "8")
            {
                ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                "swalPadrao('Atenção!', 'Situação AUSENTE não envia e-mail ao aluno.', 'warning')", true);
                return;
            }
            else
            {
                switch (dt.Rows[0]["IND_SITUACAO"].ToString())
                {
                    case "1":
                        #region Inscrito
                        strHTML += "<br /><br />Recebemos sua inscrição para o Curso " + dt.Rows[0]["NOM_CURSO"].ToString();
                        strHTML += "<br /><br />Em breve você receberá um e-mail com a confirmação da data, horário e instruções importantes sobre a turma.";
                        strHTML += "<br /><br />Agradecemos o seu interesse e esperamos que você tenha um ótimo aproveitamento!";
                        #endregion
                        break;
                    case "2":
                        #region Matriculado
                        strHTML += "<br /><br />Confirme sua presença no Curso " + dt.Rows[0]["NOM_CURSO"].ToString();

                        //ConfirmacaoMatricula
                        strHTML += " clicando " +
                            "<a href='https://siga.santoandre.sp.gov.br/ConfirmacaoMatricula.aspx?pIdAluno=" + idAluno +
                            "&pIDCurso=" + idCurso + "&pIndSituacao=3&pDataHora=" + dt.Rows[0]["DIAS_HORAS"].ToString() + "&pIdInscricao=" + lblID_Inscrito.Text + "'>aqui</a>. ";

                        strHTML += "<br /><br />A(s) data(s) e horário(s) do seu curso: ";

                        List<string> lista1 = dt.Rows[0]["DIAS_HORAS"].ToString().Split(';').ToList();
                        foreach (var item in lista1)
                        {
                            strHTML += "<br />" + item;
                        }

                        if (idCurso == "10")
                        {
                            strHTML += "<br />Após a confirmação da presença, enviaremos o link do curso.";
                        }

                        //Cancelamento
                        strHTML += "<br /><br /><br />Caso não seja possível participar do curso, solicitamos " +
                            "o cancelamento clicando <a href='https://siga.santoandre.sp.gov.br/ConfirmacaoMatricula.aspx?pIdAluno=" + idAluno +
                            "&pIDCurso=" + idCurso + "&pIndSituacao=&pDataHora=" + dt.Rows[0]["DIAS_HORAS"].ToString() + "&pIdInscricao=" + lblID_Inscrito.Text + "'>aqui</a>. ";
                        #endregion
                        break;
                    case "3":
                        #region Matriculado - confirmado
                        strHTML += "<br /><br />Agradecemos a CONFIRMAÇÃO da sua presença no Curso " + dt.Rows[0]["NOM_CURSO"].ToString();
                        strHTML += "<br /><br />A(s) data(s) e horário(s) do seu curso: ";
                        List<string> lista2 = dt.Rows[0]["DIAS_HORAS"].ToString().Split(';').ToList();
                        foreach (var item in lista2)
                        {
                            strHTML += "<br />" + item;
                        }
                        if (idCurso == "10")
                        {
                            strHTML += "<br />Link de acesso ao curso: " +
                            "<a href='https://meet.jit.si/Treinamento_Portal_SIGA'>https://meet.jit.si/Treinamento_Portal_SIGA</a>";
                        }

                        strHTML += "<br /><br />Agradecemos o seu interesse e esperamos que você tenha um ótimo aproveitamento!";
                        #endregion
                        break;
                    case "4":
                        #region Matriculado - cancelado
                        strHTML += "<br /><br />Sua matriculado está CANCELADA no Curso " + dt.Rows[0]["NOM_CURSO"].ToString();
                        strHTML += "<br /><br />Lamentamos que não poderá estar conosco neste próximo curso, mas caso queira fazer esse curso no futuro, ";
                        strHTML += "clique <a href='https://siga.santoandre.sp.gov.br/inscricao.aspx'>aqui</a> e faça uma nova inscrição para as próximas turmas.";
                        #endregion
                        break;

                }
                strHTML += "<br /><br />Caso precise falar conosco, entre em contato pelo e-mail <a href='mailto:ggi@santoandre.sp.gov.br'>ggi@santoandre.sp.gov.br</a>.";

                lblDscEmail.Text = dt.Rows[0]["DSC_EMAIL"].ToString();
                lblNomCurso.Text = "Curso " + dt.Rows[0]["NOM_CURSO"].ToString();
                lblNomNome.Text = dt.Rows[0]["DSC_NOME"].ToString();
                lblEmail.Text = strHTML;

                ScriptManager.RegisterStartupScript(this, GetType(), "ShowPopup", "showPopup();", true);
            }
        }
        protected void btnEnviarEmail_Click(object sender, EventArgs e)
        {
            new EnvioEmail().EnviarEmail_CopiaGgi(lblDscEmail.Text, lblNomCurso.Text, lblNomNome.Text, lblEmail.Text);



            ScriptManager.RegisterStartupScript(this, GetType(), "esconderLoading", "esconderLoading();", true);


            ClientScript.RegisterClientScriptBlock(GetType(), "alert",
            "swalPadrao('Sucesso!', 'E-mail enviado com sucesso.', 'success')", true);
        }
        protected void btnAlterarSituacao_Click(object sender, EventArgs e)
        {
            if (ddlNovaSituacao.SelectedItem.Text == "Matriculado")
            {
                ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                "swalPadrao('Atenção!', 'Não é possível matricular o aluno por aqui. Clique no calendário', 'warning')", true);
                return;
            }

            if (ddlNovaSituacao.SelectedValue == "-1")
            {
                ClientScript.RegisterClientScriptBlock(
                    GetType(),
                    "alert",
                    "swalPadrao('Atenção!', 'Selecione uma situação válida.', 'warning')",
                    true
                );
                return;
            }

            new CursoAlunoInscritoDAL().AlterarSituacaoInscrito(lblID_Aluno.Text, lblID_Curso.Text, lblID_Inscrito.Text, ddlNovaSituacao.SelectedItem.Value);

            ClientScript.RegisterClientScriptBlock(GetType(), "alert",
            "swalPadrao('Sucesso!', 'Situação do aluno alterada com sucesso.', 'success')", true);

            ScriptManager.RegisterStartupScript(this, GetType(), "ClosePopup2", "closePopup2();", true);

            Pesquisar();
        }
    }
}