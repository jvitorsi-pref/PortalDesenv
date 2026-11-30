using PortalSiga.Model.AreaRestrita.Cursos;
using PortalSiga.OracleDAL.AreaRestrita.Cursos;
using PortalSiga.WebControls;
using System;
using System.Data;
using System.Web;
using System.Web.UI.WebControls;

namespace WebInterface.AreaRestrita.AdmSiga.Cursos
{
    public partial class AlunoEditar : PageBase
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            // Define qual permissão é necessária para acessar essa página
            PermissaoNecessaria = "AdminSiga";
            //Botão Voltar
            BotaoVoltar.Click += BotaoVoltar_Click;

            if (!IsPostBack)
            {
                txtSituacao.Text = Request.QueryString.Get("pSituacao");
                txtCurso.Text = Request.QueryString.Get("pCurso");
                txtID.Text = Request.QueryString.Get("pID");
                CarregarCombos();
                CarregarDados();
            }
        }
        protected void BotaoVoltar_Click(object sender, EventArgs e)
        {
            Response.Redirect("ListarInscritos.aspx?pSituacao=" + txtSituacao.Text + "&pCurso=" + txtCurso.Text);
        }
        private void CarregarCombos()
        {
            DataTable dt = new CursoAlunoDAL().ComboSecretaria();
            ddlSecretaria.DataSource = dt;
            ddlSecretaria.DataBind();
            ddlSecretaria.Items.Insert(0, new ListItem("Selecione", ""));
        }
        private bool ValidaCampos()
        {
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
            if (txtEmail.Text == "")
            {
                ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                "swalPadrao('Atenção!', 'Informe o e-mail.', 'warning')", true);
                return false;
            }
            if (txtTelefone.Text == "")
            {
                ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                "swalPadrao('Atenção!', 'Informe o telefone.', 'warning')", true);
                return false;
            }
            return true;
        }
        private void CarregarDados()
        {
            CursoAlunoInfo Info = new CursoAlunoInfo();
            Info = new CursoAlunoDAL().Selecionar(txtID.Text);
            txtNome.Text = Info.Nome;
            txtEmail.Text = Info.Email;
            ddlSecretaria.SelectedIndex = ddlSecretaria.Items.IndexOf(ddlSecretaria.Items.FindByText(Info.Secretaria));
            txtArea.Text = Info.Area;
            txtTelefone.Text = Info.Telefone;
        }
        protected void btnAcao_Click(object sender, EventArgs e)
        {
            if (ValidaCampos())
            {
                CursoAlunoInfo Info = new CursoAlunoInfo();
                Info.Id = txtID.Text;
                Info.Nome = txtNome.Text;
                Info.Secretaria = ddlSecretaria.SelectedItem.Text;
                Info.Area = txtArea.Text;
                Info.Email = txtEmail.Text;
                Info.Telefone = txtTelefone.Text;
                new CursoAlunoDAL().Alterar(Info);
                ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                "swalPadrao('Sucesso!', 'Alteração efetuada com sucesso', 'success')", true);
            }
        }
        
    }
}