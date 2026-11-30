using PortalSiga.Model.AreaRestrita.Cursos;
using PortalSiga.OracleDAL.AreaRestrita.Cursos;
using PortalSiga.WebControls;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web.UI.WebControls;

namespace WebInterface
{
    public partial class ConfirmacaoMatricula : PageBase
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                    string pIdAluno = Request.QueryString.Get("pIdAluno");
                    string pIdCurso = Request.QueryString.Get("pIDCurso");
                    string pIndSituacao = Request.QueryString.Get("pIndSituacao");
                    string pDataHora = Request.QueryString.Get("pDataHora");
                    string pIdInscricao = Request.QueryString.Get("pIdInscricao");
                    string pData = string.Empty;

                    CursoAlunoInfo InfoAluno = new CursoAlunoInfo();
                    InfoAluno = new CursoAlunoDAL().Selecionar(pIdAluno);

                    CursoCadastroInfo InfoCurso = new CursoCadastroInfo();
                    InfoCurso = new CursoCadastroDAL().Selecionar(pIdCurso);

                try
                {
                    //Matriculado - confirmado
                    if (pIndSituacao == "3")
                    {
                        lblMsgLink.Text = "Sua matrícula foi confirmada com sucesso!";

                        //Emviar email
                        string strHTML = "<br /><br />Agradecemos a CONFIRMAÇÃO da sua presença no Curso " + InfoCurso.NomeCurso;
                        strHTML += "<br /><br />A(s) data(s) e horário(s) do seu curso: ";
                        List<string> lista2 = pDataHora.Split(';').ToList();
                        foreach (var item in lista2)
                        {
                            strHTML += "<br />" + item;
                        }


                        if (pIdCurso == "10")
                        {
                            strHTML += "<br />Link de acesso ao curso: " +
                            "<a href='https://meet.jit.si/Treinamento_Portal_SIGA'>https://meet.jit.si/Treinamento_Portal_SIGA</a>";
                        }

                        strHTML += "<br /><br />Agradecemos o seu interesse e esperamos que você tenha um ótimo aproveitamento!";
                        //string strHTML = "<br /><br />Sua matricula está CONFIRMADA no Curso " + InfoCurso.NomeCurso + ".";
                        //strHTML += "<br /><br />A data e horário do seu curso: ";
                        //List<string> lista = pDataHora.Split(';').ToList();
                        //foreach (var item in lista)
                        //{
                        //    strHTML += "<br />" + item;
                        //}
                        //strHTML += "<br /><br />Agradecemos o seu interesse e esperamos que você tenha um ótimo aproveitamento!";
                        strHTML += "<br /><br />Caso precise falar conosco entre em contato pelo e-mail <a href='mailto:ggi@santoandre.sp.gov.br'>ggi@santoandre.sp.gov.br</a>.";

                        new CursoAlunoInscritoDAL().AlterarSituacaoInscrito(pIdAluno, pIdCurso, pIdInscricao, "3");

                        new EnvioEmail().Enviarmail(InfoAluno.Email, "Confirmação de matrícula no Curso " + InfoCurso.NomeCurso, InfoAluno.Nome, strHTML);
                    }
                    //Matriculado - cancelado
                    else if (pIndSituacao == "4")
                    {
                        List<string> list1 = pDataHora.Split(';').ToList();
                        foreach (var role in list1)
                        {
                            if (role != "")
                                pData += new CursoDatasDAL().SelecionaIdPorData(pIdCurso, role.Replace(" ", "").Substring(4, 10)) + ";";
                        }

                        List<string> list2 = pData.Split(';').ToList();
                        foreach (var role in list2)
                        {
                            if (role != "")
                                new CursosMatriculaDAL().ExcluirUsr(pIdAluno, role, pIdInscricao);
                        }

                        lblMsgLink.Text = "Sua matrícula foi cancelada com sucesso!";

                        #region Emviar email
                        string strHTML = "<br /><br />Sua matriculado está CANCELADA no Curso " + InfoCurso.NomeCurso + ".";
                        strHTML += "<br /><br />Lamentamos que não poderá estar conosco neste próximo curso, mas caso queira fazer esse curso no futuro, ";
                        strHTML += "clique <a href='https://siga.santoandre.sp.gov.br/inscricao.aspx'>aqui</a> e faça uma nova inscrição para as próximas turmas.";
                        strHTML += "<br /><br />Caso precise falar conosco entre em contato pelo e-mail <a href='mailto:ggi@santoandre.sp.gov.br'>ggi@santoandre.sp.gov.br</a>.";
                        #endregion

                        new CursoAlunoInscritoDAL().AlterarSituacaoInscrito(pIdAluno, pIdCurso, pIdInscricao, "4");

                        new EnvioEmail().EnviarEmail_CopiaGgi(InfoAluno.Email, "Confirmação de matrícula no Curso " + InfoCurso.NomeCurso, InfoAluno.Nome, strHTML);
                    }
                }
                catch (Exception ex)
                {
                    ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                     "swal('Erro!', 'Administrador do sistema informado do erro: " + ex.ToString() + "', 'error')", true);
                }
            }
        }
    }
}