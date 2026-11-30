using PortalSiga.OracleDAL.AreaRestrita.ControleAcesso;
using PortalSiga.WebControls;
using System;
using System.Data;

namespace WebInterface.AreaRestrita.MinhaArea
{
    public partial class DadosPessoais : PageBase
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            txtNome.Text = SessaoUsuario.NomeUsuario;
            txtEmail.Text = SessaoUsuario.LoginUsuario.ToLower();

            if (!IsPostBack)
            {
                CarregarDados();
            }
        }
        private void CarregarDados()
        {
            DataTable dt = new UsuariosDAL().DadosPessoais(txtEmail.Text);

            txtIf.Text = dt.Rows[0]["NUM_IF"].ToString();
            txtCargo.Text = dt.Rows[0]["DSC_CARGO"].ToString();
            txtDepto.Text = dt.Rows[0]["DSC_DEPTO"].ToString();
            txtLocal.Text = dt.Rows[0]["DSC_LOCAL"].ToString();
            txtTelefone.Text = dt.Rows[0]["NUM_TELEFONE"].ToString();
            txtCelular.Text = dt.Rows[0]["NUM_CELULAR"].ToString();
        }
        protected void btnGravar_Click(object sender, EventArgs e)
        {
            try
            {
                if(txtTelefone.Text == "" && txtCelular.Text == "")
                {
                    ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                    "swalPadrao('Atenção!', 'Telefone ou Celular deve ser informado.', 'warning')", true);
                }
                new UsuariosDAL().AlterarDadosPessoais(txtEmail.Text, txtIf.Text, txtCargo.Text, txtDepto.Text, txtLocal.Text, txtTelefone.Text, txtCelular.Text);
                ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                "swalPadrao('Sucesso!', 'Dados atualizados com sucesso', 'success')", true);
            }
            catch (Exception ex)
            {
                ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                "swalPadrao('Erro!', 'Erro: " + ex.ToString() +"', 'error')", true);
                return;
            }
        }
    }
}