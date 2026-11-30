using PortalSiga.Model.AreaRestrita.Cursos;
using PortalSiga.OracleDAL.AreaRestrita.AdmSiga.GGI;
using PortalSiga.OracleDAL.AreaRestrita.Cursos;
using PortalSiga.WebControls;
using System;
using System.Data;
using System.Net.Mail;
using System.Web.UI.WebControls;

namespace WebInterface.AreaRestrita.AdmSiga.Cursos
{
    public partial class InscricaoCurso : PageBase
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                CarregarCombos();
                HabilitaCampos(true);
                trCurso.Visible = false;
            }
        }
        private void CarregarCombos()
        {
            DataTable dt = new GGINomeacaoDAL().ComboSecretariasAtivas();
            ddlSecretaria.DataSource = dt;
            ddlSecretaria.DataBind();
            ddlSecretaria.Items.Insert(0, new ListItem("Selecione", ""));

            dt = new CursoAlunoInscritoDAL().ComboNivelGeo();
            ddlNivelGeo.DataSource = dt;
            ddlNivelGeo.DataBind();
            ddlNivelGeo.Items.Insert(0, new ListItem("Selecione", ""));

            dt = new CursoAlunoInscritoDAL().ComboNivelQgis();
            ddlNivelQgis.DataSource = dt;
            ddlNivelQgis.DataBind();
            ddlNivelQgis.Items.Insert(0, new ListItem("Selecione", ""));

            dt = new CursoCadastroDAL().ComboCursos();
            ddlCurso.DataSource = dt;
            ddlCurso.DataBind();
            ddlCurso.Items.Insert(0, new ListItem("Selecione", ""));
        }
        private bool ValidaCampos()
        {
            string telefone = txtTelefone.Text
                .Replace("(", "")
                .Replace(")", "")
                .Replace("-", "")
                .Replace(" ", "");

            if ((txtNome.Text == "") || (txtNome.Text.Split(' ').Length < 1))
            {
                ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                "swalPadrao('Atenção!', 'Informe o nome completo.', 'warning')", true);
                return false;
            }
            if (ddlSecretaria.SelectedItem.Value == "")
            {
                ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                "swalPadrao('Atenção!', 'Selecione a Secretaria.', 'warning')", true);
                return false;
            }
            if (txtArea.Text == "")
            {
                ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                "swalPadrao('Atenção!', 'Informe a área.', 'warning')", true);
                return false;
            }
            if (telefone.Length < 10)
            {
                ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                "swalPadrao('Atenção!', 'Informe um telefone válido com DDD.', 'warning')", true);
                return false;
            }
            if (txtEmail.Text == "")
            {
                ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                "swalPadrao('Atenção!', 'Informe o e-mail.', 'warning')", true);
                return false;
            }
            else
            {
                try
                {
                    MailAddress m = new MailAddress(txtEmail.Text);
                    string email = txtEmail.Text.ToLower();

                    if (!(email.EndsWith("@santoandre.sp.gov.br") ||
                          email.EndsWith("@semasa.sp.gov.br") ||
                          email.EndsWith("@craisa.com.br") ||
                          email.EndsWith("@sfmsa.sp.gov.br") ||
                          email.EndsWith("@emhap.com.br")))
                    {
                        ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                        "swalPadrao('Atenção!', 'E-mail não é de nenhum dos domínios permitidos (@santoandre.sp.gov.br, @semasa.sp.gov.br, @craisa.com.br, @sfmsa.sp.gov.br).', 'warning')", true);
                        return false;
                    }
                }
                catch (FormatException)
                {
                    ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                    "swalPadrao('Atenção!', 'Informe um e-mail correto.', 'warning')", true);
                    return false;
                }
            }
            if (txtTelefone.Text == "")
            {
                ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                "swalPadrao('Atenção!', 'Informe o telefone.', 'warning')", true);
                return false;
            }
            if (ddlNivelGeo.SelectedItem.Value == "")
            {
                ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                "swalPadrao('Atenção!', 'Selecione seu nível de geoprocessamento.', 'warning')", true);
                return false;
            }
            if (ddlNivelQgis.SelectedItem.Value == "")
            {
                ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                "swalPadrao('Atenção!', 'Selecione seu nível de QGIS.', 'warning')", true);
                return false;
            }
            if (ddlCurso.SelectedItem.Value == "")
            {
                ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                "swalPadrao('Atenção!', 'Selecione o curso desejado.', 'warning')", true);
                return false;
            }
            return true;
        }
        private void HabilitaCampos(bool bln)
        {
            txtNome.Enabled = bln;
            ddlSecretaria.Enabled = bln;
            txtArea.Enabled = bln;
            txtEmail.Enabled = bln;
            txtTelefone.Enabled = bln;
            ddlNivelGeo.Enabled = bln;
            ddlNivelQgis.Enabled = bln;
            ddlCurso.Enabled = bln;
            txtAssuntos.Enabled = bln;
        }
        private void LimpaCampos()
        {
            txtNome.Text = string.Empty;
            ddlSecretaria.SelectedIndex = ddlSecretaria.Items.IndexOf(ddlSecretaria.Items.FindByValue(""));
            txtArea.Text = string.Empty;
            txtEmail.Text = string.Empty;
            txtTelefone.Text = string.Empty;
            ddlNivelGeo.SelectedIndex = ddlNivelGeo.Items.IndexOf(ddlNivelGeo.Items.FindByValue(""));
            ddlNivelQgis.SelectedIndex = ddlNivelQgis.Items.IndexOf(ddlNivelQgis.Items.FindByValue(""));
            ddlCurso.SelectedIndex = ddlCurso.Items.IndexOf(ddlCurso.Items.FindByValue(""));
            txtAssuntos.Text = string.Empty;
            lblCurso.Text = string.Empty;
            trCurso.Visible = true;
        }
        protected void ddlCurso_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (ddlCurso.SelectedItem.Value == "")
            {
                trCurso.Visible = false;
                return;
            }

            string pDados = "";
            DataTable dt = new CursoCadastroDAL().SelecionarDescritivo(ddlCurso.SelectedItem.Value);

            if (dt == null || dt.Rows.Count == 0)
            {
                lblCurso.Text = "O curso selecionado não possui módulos cadastrados e não pode receber inscrições.";
                trCurso.Visible = true;
                return;
            }

            pDados = "<b>" + dt.Rows[0]["NOM_CURSO"].ToString() + "</b>";
            pDados += "<br />" + dt.Rows[0]["DSC_CURSO"].ToString();

            foreach (DataRow r in dt.Rows)
            {
                pDados += "<br /><br /><b>Módulo: " + r["NOM_MODULO"].ToString() + "</b>";
                pDados += "<br />" + r["DSC_MODULO"].ToString();
            }

            lblCurso.Text = pDados;
            trCurso.Visible = true;
            btnAcao.Enabled = true;
            txtAssuntos.Focus();
        }
        private bool CursoPossuiModulo(string idCurso)
        {
            DataTable dt = new CursoCadastroDAL().SelecionarDescritivo(idCurso);
            return dt != null && dt.Rows.Count > 0;
        }

        protected void btnAcao_Click(object sender, EventArgs e)
        {
            if (btnAcao.Text == "Nova Inscrição")
            {
                HabilitaCampos(true);
                LimpaCampos();
                btnAcao.Text = "Enviar";
                btnAcao.Width = 100;
                return;
            }
            if (ValidaCampos())
            {
                if (!CursoPossuiModulo(ddlCurso.SelectedItem.Value))
                {
                    ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                    "swalPadrao('Atenção!', 'O curso selecionado não possui módulos cadastrados e não pode receber inscrições.', 'warning')", true);
                    return;
                }

                //verifica existe usuario
                DataTable dt1 = new CursoAlunoDAL().ExisteUsuario(txtEmail.Text);
                DataTable dt = null;
                CursoAlunoInfo Info1 = new CursoAlunoInfo();

                if (dt1.Rows.Count > 0)
                {
                    lblIDUsuario.Text = dt1.Rows[0][0].ToString();
                    //se existe verifica se ja estaq inscrito
                    DataTable dt2 = new CursoAlunoInscritoDAL().UsuarioInscritoAberto(dt1.Rows[0]["ID"].ToString(), ddlCurso.SelectedItem.Value);
                    if (dt2.Rows.Count > 0)
                    {
                        ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                        "swalPadrao('Atenção!', 'Já existe uma inscrição para este curso.', 'warning')", true);
                        return;
                    }
                }
                else
                {
                    Info1.Nome = txtNome.Text;
                    Info1.Secretaria = ddlSecretaria.SelectedItem.Text;
                    Info1.Area = txtArea.Text;
                    Info1.Email = txtEmail.Text;
                    Info1.Telefone = txtTelefone.Text;
                    dt = new CursoAlunoDAL().Incluir(Info1);
                    lblIDUsuario.Text = dt.Rows[0]["ID_USUARIO"].ToString();
                }

                string pCursoDependente = new CursoCadastroDAL().ExisteCursoDependente(ddlCurso.SelectedItem.Value);
                if (pCursoDependente != "")
                {
                    ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                    "swalPadrao('Atenção!', 'Antes de se inscrever no Curso " + ddlCurso.SelectedItem.Text + ", precisa antes fazer o curso " + pCursoDependente + ".', 'warning')", true);
                    return;
                }

                CursoAlunoInscritoInfo Info2 = new CursoAlunoInscritoInfo();
                Info2.IdUsuario = lblIDUsuario.Text;
                Info2.NivelGeo = ddlNivelGeo.SelectedItem.Text;
                Info2.NivelQgis = ddlNivelQgis.SelectedItem.Text;
                Info2.IdCurso = ddlCurso.SelectedItem.Value;
                Info2.Assunto = txtAssuntos.Text;
                Info2.IndSituacao = "1";//Inscrito

                //Emviar email
                string strHTML = "<br /><br />Recebemos sua inscrição para o Curso " + ddlCurso.SelectedItem.Text + ".";
                
                if (Info2.IdCurso == "61" || Info2.IdCurso == "1")
                {
                    new CursoAlunoInscritoDAL().Incluir(Info2);
                    strHTML += "<br /><br />Por enquanto não temos data disponível.";
                    strHTML += "Você ficará em nossa lista de espera e entraremos em contato assim que novas vagas surgirem!";
                    strHTML += "<br /><br />Agradecemos o seu interesse!";
                    strHTML += "<br /><br />Caso precise cancelar sua inscrição na lista de espera, entre em contato pelo e-mail <a href='mailto:ggi@santoandre.sp.gov.br'>ggi@santoandre.sp.gov.br</a>.";
                    new EnvioEmail().Enviarmail(txtEmail.Text, "Inscrição no Curso " + ddlCurso.SelectedItem.Text, txtNome.Text, strHTML);
                    ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                    "swalPadrao('Sucesso!', 'Incluído na Lista de Espera com sucesso.', 'success')", true);
                }
                else
                {
                    if (new CursoAlunoInscritoDAL().TotalInscritosCurso(ddlCurso.SelectedItem.Value) >= 10)
                    {
                        switch (ddlCurso.SelectedItem.Value)
                        {
                            case "101":
                            case "121":
                                Info2.IdCurso = "61";
                                break;
                            case "102":
                                Info2.IdCurso = "1";
                                break;
                        }
                        new CursoAlunoInscritoDAL().Incluir(Info2);
                        strHTML += "<br /><br />Nossa turma está lotada.";
                        strHTML += "Você ficará em nossa lista de espera e entraremos em contato assim que novas vagas surgirem!";
                        strHTML += "<br /><br />Agradecemos o seu interesse!";
                        strHTML += "<br /><br />Caso precise cancelar sua inscrição na lista de espera, entre em contato pelo e-mail <a href='mailto:ggi@santoandre.sp.gov.br'>ggi@santoandre.sp.gov.br</a>.";
                        new EnvioEmail().Enviarmail(txtEmail.Text, "Inscrição no Curso " + ddlCurso.SelectedItem.Text, txtNome.Text, strHTML);
                        ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                        "swalPadrao('Sucesso!', 'Ops! Não temos mais vagas disponíveis. Você foi direcionado para nossa lista de espera', 'success')", true);
                    }
                    else
                    {
                        new CursoAlunoInscritoDAL().Incluir(Info2);
                        strHTML += "<br /><br />Em breve você receberá um e-mail com a confirmação e as instruções.";
                        strHTML += "<br /><br />Agradecemos o seu interesse e esperamos que você tenha um ótimo aproveitamento!";
                        strHTML += "<br /><br />Caso precise cancelar sua inscrição entre em contato pelo e-mail <a href='mailto:ggi@santoandre.sp.gov.br'>ggi@santoandre.sp.gov.br</a>.";
                        new EnvioEmail().Enviarmail(txtEmail.Text, "Inscrição no Curso " + ddlCurso.SelectedItem.Text, txtNome.Text, strHTML);
                        ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                        "swalPadrao('Sucesso!', 'Inscrição efetuada com sucesso.', 'success')", true);
                    }
                }
                
                HabilitaCampos(false);
                btnAcao.Text = "Nova Inscrição";
                btnAcao.Width = 200;
            }
        }
    }
}