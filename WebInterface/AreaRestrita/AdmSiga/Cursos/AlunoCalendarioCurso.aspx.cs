using PortalSiga.Model.AreaRestrita.Cursos;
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
    public partial class AlunoCalendarioCurso : PageBase
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            // Define qual permissão é necessária para acessar essa página
            PermissaoNecessaria = "AdminSiga";
            //Botão Voltar
            BotaoVoltar.Click += BotaoVoltar_Click;

            if (!IsPostBack)
            {
                txtIdAluno.Text = Request.QueryString.Get("pID");
                txtIdCurso.Text = Request.QueryString.Get("pIDCurso");
                txtSituacao.Text = Request.QueryString.Get("pSituacao");
                txtCurso.Text = Request.QueryString.Get("pCurso");
                txtIdInscricao.Text = Request.QueryString.Get("pIdInscricao");
                CarregarCombos();
                DadosAluno();
                DadosCurso();
                divModulosDatas.Visible = false;
                ScriptManager.RegisterStartupScript(this, GetType(), "esconderLoading", "esconderLoading();", true);
            }
        }
        protected void BotaoVoltar_Click(object sender, EventArgs e)
        {
            Response.Redirect("ListarInscritos.aspx?pSituacao=" + txtSituacao.Text + "&pCurso=" + txtCurso.Text);
        }
        private void DadosAluno()
        {
            string pAluno = string.Empty;
            CursoAlunoInfo Info = new CursoAlunoInfo();
            Info = new CursoAlunoDAL().Selecionar(txtIdAluno.Text);
            txtNomAluno.Text = Info.Nome;
            txtEmail.Text = Info.Email;
            pAluno = "<b>Aluno: </b>" + Info.Nome;
            pAluno += "<br /><b>Secretaria: </b>" + Info.Secretaria;
            pAluno += "<br /><b>Telefone: </b>" + Info.Telefone;
            pAluno += "<br /><b>E-mail: </b>" + Info.Email;
            lblAlunoCurso.Text = pAluno;
        }
        private void DadosCurso()
        {
            string pCurso = string.Empty;
            CursoCadastroInfo Info = new CursoCadastroInfo();
            Info = new CursoCadastroDAL().Selecionar(txtIdCurso.Text);
            txtNomCurso.Text = Info.NomeCurso;
            pCurso = "<b>Curso: </b>" + Info.NomeCurso;
            pCurso += "<br /><b>Descrição: </b>" + Info.DscCurso;
            pCurso += "<br /><b>Disponível para inscrição: </b>" + Info.DscDisponivel;
            lblCurso.Text = pCurso;
        }
        private void ListarDatasDisp(string pCurso)
        {
            DataTable dt = new CursoCadastroDAL().ListarDatasDisponivel(ddlCurso.SelectedItem.Value);

            if (dt.Rows.Count > 0)
            {
                gdvDatas.DataSource = dt;
                gdvDatas.DataBind();
                gdvDatas.Visible = true;

                foreach (DataGridItem row in gdvDatas.Items)
                {
                    CheckBox chk = (CheckBox)row.FindControl("chkRowData");
                    if (chk != null)
                    {
                        chk.Checked = true;
                        // Se quiser obrigar totalmente:
                        // chk.Enabled = false;
                    }
                }
            }
            else
            {
                gdvDatas.DataSource = null;
                gdvDatas.DataBind();
                gdvDatas.Visible = false;

                ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                "swalPadrao('Atenção!', 'Não existem datas cadastradas.', 'warning')", true);
            }


            DataTable dt1 = new CursosMatriculaDAL().DatasMatriculado(txtIdAluno.Text, txtIdInscricao.Text);

            if (dt1.Rows.Count > 0)
            {
                foreach (DataRow r in dt1.Rows)
                {
                    foreach (DataGridItem row in gdvDatas.Items)
                    {
                        if (r["ID_DATAS"].ToString() == row.Cells[0].Text)
                        {
                            ((CheckBox)row.FindControl("chkRowData")).Checked = true;
                            btnAcao.Text = "Atualizar";
                        }
                    }
                }
            }
        }
        protected void btnAcao_Click(object sender, EventArgs e)
        {
            try
            {
                string pDataHora = string.Empty;
                string pFormato = string.Empty;
                string pMesAntes = string.Empty;
                string pMesDepois = string.Empty;
                bool blnValidado = true;

                //se TODAS as datas estão selecionadas
                int totalDatas = 0;
                int totalSelecionadas = 0;

                foreach (DataGridItem row in gdvDatas.Items)
                {
                    totalDatas++;

                    if (((CheckBox)row.FindControl("chkRowData")).Checked)
                        totalSelecionadas++;
                }

                if (totalSelecionadas == 0)
                {
                    ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                    "swalPadrao('Atenção!', 'Selecione todas as datas do curso para matricular o aluno.', 'warning')", true);
                    return;
                }

                if (totalSelecionadas != totalDatas)
                {
                    ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                    "swalPadrao('Atenção!', 'O aluno deve ser matriculado em todas as datas do curso.', 'warning')", true);
                    return;
                }               

                //Validação de capacidade
                foreach (DataGridItem row in gdvDatas.Items)
                {
                    if (((CheckBox)row.FindControl("chkRowData")).Checked)
                    {
                        if (new CursosMatriculaDAL().QtdDatasMatriculados(row.Cells[0].Text) > Convert.ToInt32(row.Cells[6].Text))
                        {
                            blnValidado = false;

                            ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                            "swalPadrao('Atenção!', 'Turma lotada. Verifique a capacidade.', 'warning')", true);
                            return;
                        }
                    }
                }

                if (blnValidado)
                {
                    //limpa tudo antes
                    new CursosMatriculaDAL().ExcluirUsrMatricula(txtIdAluno.Text, txtIdInscricao.Text);

                    txtDataHora.Text = "";

                    //inclui TODAS as datas
                    foreach (DataGridItem row in gdvDatas.Items)
                    {
                        if (((CheckBox)row.FindControl("chkRowData")).Checked)
                        {
                            CursosMatriculaInfo Info = new CursosMatriculaInfo();
                            Info.Idusuario = txtIdAluno.Text;
                            Info.IdDatas = row.Cells[0].Text;
                            Info.IdInscrito = txtIdInscricao.Text;

                            txtDataHora.Text += "Dia: " + row.Cells[3].Text +
                                                " das " + row.Cells[4].Text +
                                                " às " + row.Cells[5].Text + "; ";

                            txtFormato.Text = row.Cells[7].Text;
                            txtIdCurso.Text = ddlCurso.SelectedItem.Value;

                            new CursosMatriculaDAL().Incluir(Info);
                            ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                              "swalPadrao('Sucesso!', 'Aluno matriculado/atualizado com sucesso.', 'success')", true);
                        }
                    }

                    new CursoAlunoInscritoDAL().AlterarCurso(
                        txtIdAluno.Text,
                        txtIdInscricao.Text,
                        ddlCurso.SelectedItem.Value
                    );

                    btnAcao.Visible = false;
                    btnVerEmail.Visible = true;
                }

                ScriptManager.RegisterStartupScript(this, GetType(), "esconderLoading", "esconderLoading();", true);
            }
            catch (Exception ex)
            {
                ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                "swalPadrao('Erro!', 'Erro:" + ex.Message + "', 'error')", true);
            }
        }
        private void CarregarCombos()
        {
            ddlCurso.DataSource = new CursoCadastroDAL().ComboCursosTodos();
            ddlCurso.DataBind();
            ddlCurso.Items.Insert(0, new ListItem("Selecione", "-1"));
        }
        protected void ddlCurso_SelectedIndexChanged(object sender, EventArgs e)
        {
            CursoCadastroInfo curso = new CursoCadastroDAL().Selecionar(ddlCurso.SelectedItem.Value);
            if (curso != null && curso.IndListaEspera.Equals("S", StringComparison.OrdinalIgnoreCase))
            {
                ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                "swalPadrao('Atenção!', 'Não é possível matricular em lista de espera.', 'warning')", true);

                divModulosDatas.Visible = false;
                btnAcao.Visible = false;
                return;
            }

            divModulosDatas.Visible = true;
            ListarDatasDisp(ddlCurso.SelectedItem.Value);
            btnAcao.Visible = true;
        }

        protected void btnVerEmail_Click(object sender, EventArgs e)
        {
            foreach (DataGridItem row in gdvDatas.Items)
            {
                if (((CheckBox)row.FindControl("chkRowData")).Checked)
                {
                    new CursoAlunoInscritoDAL().AlterarSituacaoInscrito(txtIdAluno.Text, txtIdCurso.Text, txtIdInscricao.Text, "2");

                    string strHTML = "<br /><br />Você foi matriculado no Curso " + txtNomCurso.Text + ".";
                    strHTML += "<br /><br />A data e horário do seu curso: ";

                    List<string> lista = txtDataHora.Text.Split(';').ToList();
                    foreach (var item in lista)
                    {
                        strHTML += "<br />" + item;
                    }

                    if (txtFormato.Text == "Presencial")
                    {
                        strHTML += "O seu curso é no formato presencial, enviaremos o local após a confirmação.";
                    }
                    else if (txtFormato.Text == "Online")
                    {
                        strHTML += "O seu curso é no formato online, enviaremos o link após a confirmação.";
                    }

                    //ConfirmacaoMatricula
                    strHTML += "<br /><br />Para <b>CONFIRMAR</b> sua presença, clique " +
                        "<a href='https://siga.santoandre.sp.gov.br/ConfirmacaoMatricula.aspx?pIdAluno=" + txtIdAluno.Text +
                        "&pIDCurso=" + txtIdCurso.Text + "&pIndSituacao=3&pDataHora=" + txtDataHora.Text + "&pIdInscricao=" + txtIdInscricao.Text + "'>aqui</a>. ";

                    //Cancelamento
                    strHTML += "<br /><br /><br />Caso os dia(s) e/ou horário(s) do curso não sejam adequados a sua " +
                        "agenda faça o cancelamento clicando <a href='https://siga.santoandre.sp.gov.br/ConfirmacaoMatricula.aspx?pIdAluno=" + txtIdAluno.Text +
                        "&pIDCurso=" + txtIdCurso.Text + "&pIndSituacao=&pDataHora=" + txtDataHora.Text + "&pIdInscricao=" + txtIdInscricao.Text + "'>aqui</a>. ";

                    strHTML += "<br /><br />Caso precise falar conosco entre em contato pelo e-mail <a href='mailto:ggi@santoandre.sp.gov.br'>ggi@santoandre.sp.gov.br</a>.";

                    lblEmail.Text = strHTML;
                }
            }
            ScriptManager.RegisterStartupScript(this, GetType(), "executeFunctions", "esconderLoading(); showPopup();", true);
        }

        protected void btnEnviarEmail_Click(object sender, EventArgs e)
        {
            new EnvioEmail().EnviarEmail_CopiaGgi(txtEmail.Text, "Matrícula no Curso " + txtNomCurso.Text, txtNomAluno.Text, lblEmail.Text);

            ScriptManager.RegisterStartupScript(this, GetType(), "esconderLoading", "esconderLoading();", true);

            ClientScript.RegisterClientScriptBlock(GetType(), "alert",
            "swalPadrao('Sucesso!', 'E-mail foi enviado ao aluno.', 'success')", true);
        }
    }
}