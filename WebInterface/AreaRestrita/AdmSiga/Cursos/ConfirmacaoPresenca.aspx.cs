using PortalSiga.Model.AreaRestrita.Cursos;
using PortalSiga.OracleDAL.AreaRestrita.Cursos;
using PortalSiga.WebControls;
using System;
using System.Data;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace WebInterface.AreaRestrita.AdmSiga.Cursos
{
    public partial class ConfirmacaoPresenca : PageBase
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            // Define qual permissão é necessária para acessar essa página
            PermissaoNecessaria = "AdminSiga";

            if (!IsPostBack)
            {
                divModDta.Visible = false;
                rptTabelaDados2.Visible = false;
                btnConfirmar.Visible = false;
                btnLimpar.Visible = false;
                btnEmail.Visible = false;
                CarregaCombo();
            }
        }
        private void CarregaCombo()
        {
            DataTable dt = new CursoCadastroDAL().ComboCursosTodos();
            ddlCurso.DataSource = dt;
            ddlCurso.DataBind();
            ddlCurso.Items.Insert(0, new System.Web.UI.WebControls.ListItem("Selecione", ""));
        }
        protected void ddlCurso_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (ddlCurso.SelectedItem.Value == "")
            {
                divModDta.Visible = false;
                ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                "swalPadrao('Atenção!', 'Selecione um curso.', 'warning')", true);
                return;
            }
            else
            {
                divModDta.Visible = true;
                DadosCurso();
                DataTable dt = new CursoCadastroDAL().ListaDatasCursos(ddlCurso.SelectedItem.Value);
                if (dt.Rows.Count > 0)
                {
                    rptTabelaDados1.DataSource = dt;
                    rptTabelaDados1.DataBind();
                    rptTabelaDados1.Visible = true;
                    btnAcao.Visible = true;
                    ddlCurso.Enabled = false;
                }
                else
                {
                    btnAcao.Visible = false;
                    rptTabelaDados1.Visible = false;
                    ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                    "swalPadrao('Atenção!', 'Não existem datas para este curso.', 'warning')", true);
                }
            }
        }
        private void DadosCurso()
        {
            string pCurso = string.Empty;
            CursoCadastroInfo Info = new CursoCadastroInfo();
            Info = new CursoCadastroDAL().Selecionar(ddlCurso.SelectedItem.Value);
            if (Info != null)
            {
                pCurso = "<b>Curso: </b>" + Info.NomeCurso;
                pCurso += "<br /><b>Descrição: </b>" + Info.DscCurso;
                pCurso += "<br /><b>Disponível para inscrição: </b>" + Info.DscDisponivel;
                lblCurso.Text = pCurso;
            }
        }
        protected void btnAcao_Click(object sender, EventArgs e)
        {
            int intContar = 0;

            foreach (RepeaterItem row in rptTabelaDados1.Items)
            {
                if (((CheckBox)row.FindControl("chkRowData")).Checked)
                {
                    intContar++;
                }
            }

            if (intContar > 1)
            {
                ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                "swalPadrao('Atenção!', 'Selecione somente um módulo prosseguir.', 'warning')", true);
                return;
            }

            foreach (RepeaterItem row in rptTabelaDados1.Items)
            {
                if (((CheckBox)row.FindControl("chkRowData")).Checked)
                {
                    var lblIdCurso = (Label)row.FindControl("lblIdCurso");
                    string IdCurso = lblIdCurso.Text;

                    DataTable dt = new CursosMatriculaDAL().ListaAlunosMatriculadosDtaConfirmacao(IdCurso);
                    if (dt.Rows.Count > 0)
                    {
                        rptTabelaDados2.DataSource = dt;
                        rptTabelaDados2.DataBind();

                        foreach (RepeaterItem linha in rptTabelaDados2.Items)
                        {
                            var lblConfirmado = (Label)linha.FindControl("lblConfirmado");
                            string Confirmado = lblConfirmado.Text;

                            if (Confirmado == "S")
                                ((CheckBox)linha.FindControl("chkRowDataConfirma")).Checked = true;
                            else
                                ((CheckBox)linha.FindControl("chkRowDataConfirma")).Checked = false;
                        }

                        rptTabelaDados2.Visible = true;
                        btnConfirmar.Visible = true;
                        btnLimpar.Visible = true;
                        btnEmail.Visible = true;
                        btnAcao.Visible = false;

                        foreach (RepeaterItem linha in rptTabelaDados1.Items)
                        {
                            ((CheckBox)linha.FindControl("chkRowData")).Enabled = false;
                        }
                        rptTabelaDados2.Focus();
                    }
                    else
                    {
                        rptTabelaDados2.Visible = false;
                        btnConfirmar.Visible = false;
                        btnLimpar.Visible = false;
                        btnEmail.Visible = false;
                        btnAcao.Visible = true;
                        ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                        "swalPadrao('Atenção!', 'Não existem alunos matriculados nesta data.', 'warning')", true);
                        return;

                    }
                }
            }
        }
        protected void btnConfirmar_Click(object sender, EventArgs e)
        {
            Processar();
            ScriptManager.RegisterStartupScript(this, GetType(), "esconderLoading", "esconderLoading();", true);
        }
        private void Processar()
        {
            int intContar = 0;

            foreach (RepeaterItem row in rptTabelaDados2.Items)
            {
                if (((CheckBox)row.FindControl("chkRowDataConfirma")).Checked)
                {
                    intContar++;
                }
            }
            if (intContar == 0)
            {
                ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                "swalPadrao('Atenção!', 'Selecione pelo menos um aluno para confirmar a presença.', 'warning')", true);
                return;
            }
            else
            {
                foreach (RepeaterItem row in rptTabelaDados2.Items)
                {
                    var lblIdUsuario = (Label)row.FindControl("lblIdUsuario");
                    string IdUsuario = lblIdUsuario.Text;

                    var lblIdDatas = (Label)row.FindControl("lblIdDatas");
                    string IdDatas = lblIdDatas.Text;

                    var lblIdInscrito = (Label)row.FindControl("lblIdInscrito");
                    string IdInscrito = lblIdInscrito.Text;

                    if (((CheckBox)row.FindControl("chkRowDataConfirma")).Checked)
                    {

                        DataTable dt = new CursosMatriculaDAL().VerificaAlunoConfirmado(IdUsuario, IdDatas, IdInscrito);
                        string pConfirma = dt.Rows[0]["CONFIRMADO"].ToString();

                        new CursosMatriculaDAL().ConfirmaPresenca(IdUsuario, IdDatas, "S", ddlCurso.SelectedItem.Value, IdInscrito);
                    }
                    else
                    {
                        new CursosMatriculaDAL().ConfirmaPresenca(IdUsuario, IdDatas, "N", ddlCurso.SelectedItem.Value, IdInscrito);
                    }
                }
                ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                "swalPadrao('Sucesso!', 'Confirmação efetuada com sucesso.', 'success')", true);
            }
        }
        protected void btnLimpar_Click(object sender, EventArgs e)
        {
            divModDta.Visible = false;
            rptTabelaDados2.Visible = false;
            btnConfirmar.Visible = false;
            btnLimpar.Visible = false;
            btnEmail.Visible = false;

            rptTabelaDados1.DataSource = null;
            rptTabelaDados1.DataBind();

            rptTabelaDados2.DataSource = null;
            rptTabelaDados2.DataBind();

            ddlCurso.Enabled = true;
            ddlCurso.SelectedIndex = -1;
        }
        protected void btnEmail_Click(object sender, EventArgs e)
        {
            string strHTML = "<br /><br />Estamos confirmando sua Presença para o Curso " + ddlCurso.SelectedItem.Text + ".";
            strHTML += "<br /><br />Agradecemos a presença e esperamos que você tenha um ótimo aproveitamento!";
            strHTML += "<br /><br />Caso precise falar conosco entre em contato pelo e-mail <a href='mailto:ggi@santoandre.sp.gov.br'>ggi@santoandre.sp.gov.br</a>.";

            lblEmail.Text = strHTML;

            ScriptManager.RegisterStartupScript(this, GetType(), "ShowPopup", "showPopup();", true);
        }
        protected void btnEnviarEmail_Click(object sender, EventArgs e)
        {
            foreach (RepeaterItem row in rptTabelaDados2.Items)
            {
                var lblDscEmail = (Label)row.FindControl("lblDscEmail");
                string DscEmail = lblDscEmail.Text;

                var lblDscNome = (Label)row.FindControl("lblDscNome");
                string DscNome = lblDscNome.Text;

                if (((CheckBox)row.FindControl("chkRowDataConfirma")).Checked)
                {
                    new EnvioEmail().EnviarEmail_CopiaGgi(DscEmail, "Confirmação de Presença no Curso " + ddlCurso.SelectedItem.Text, DscNome, lblEmail.Text);
                }
            }

            ScriptManager.RegisterStartupScript(this, GetType(), "esconderLoading", "esconderLoading();", true);
        }
    }
}