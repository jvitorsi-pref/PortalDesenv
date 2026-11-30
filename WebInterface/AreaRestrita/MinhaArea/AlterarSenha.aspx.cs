using PortalSiga.Model.AreaRestrita.ControleAcesso;
using PortalSiga.OracleDAL.AreaRestrita.ControleAcesso;
using PortalSiga.WebControls;
using System;
using System.Text.RegularExpressions;

namespace WebInterface.AreaRestrita.MinhaArea
{
    public partial class AlterarSenha : PageBase
    {
        protected void Page_Load(object sender, EventArgs e)
        {
        }
        protected void btnGravar_Click(object sender, EventArgs e)
        {
            if (SessaoUsuario.TipoConexao.Contains("GEOORAT"))
            {
                ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                "swalPadrao('Atenção!', 'Não é possível trocar a senha na base de teste.', 'warning')", true);
                return;
            }

            txtSenhaAtual.Text = Request.Params["senha_atual"].ToString();
            txtSenhaNova.Text = Request.Params["senha_nova"].ToString();
            txtRepetirSenha.Text = Request.Params["senha_repetir"].ToString();

            UsuariosInfo usuario = new UsuariosDAL().Selecionar(SessaoUsuario.LoginUsuario.ToLower());
            string pUsuarioBanco = usuario.UsrBanco;

            if (Valida())
            {
                if (RegraSenha())
                {
                    try
                    {
                        Security sec = new Security();
                        string pSenhaNovaCryp = sec.EncryptString(txtSenhaNova.Text);
                        new UsuariosDAL().AlterarSenha(SessaoUsuario.LoginUsuario.ToLower()
                            , pSenhaNovaCryp, pUsuarioBanco, txtSenhaNova.Text);

                        SessaoUsuario.TrocarSenha = "N";

                        // CORREÇÃO BUG 3: após a troca bem-sucedida, redireciona para Principal
                        // para que as permissões sejam recarregadas e o usuário possa navegar
                        // normalmente. O .then() garante que o redirecionamento só ocorre após
                        // o usuário clicar OK no alerta de sucesso.
                        ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                            "swalPadrao('Sucesso!', 'Senha alterada com sucesso', 'success')" +
                            ".then(() => { window.location.href = '/AreaRestrita/Principal.aspx'; })", true);
                    }
                    catch (Exception ex)
                    {
                        ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                                    "swalPadrao('Erro!', 'Erro:" + ex.ToString() + "', 'error')", true);
                        return;
                    }
                }
            }
        }
        private bool Valida()
        {
            if (txtSenhaAtual.Text == string.Empty)
            {
                ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                "swalPadrao('Atenção!', 'Preencha a senha atual.', 'warning')", true);
                return false;
            }
            if (txtSenhaNova.Text == string.Empty)
            {
                ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                "swalPadrao('Atenção!', 'Preencha a senha nova.', 'warning')", true);
                return false;
            }
            if (txtRepetirSenha.Text == string.Empty)
            {
                ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                "swalPadrao('Atenção!', 'Repita a senha nova.', 'warning')", true);
                return false;
            }

            UsuariosInfo usuario = new UsuariosDAL().ConsultaAcesso(SessaoUsuario.LoginUsuario);
            Security sec = new Security();
            string pSenhaCryp = sec.EncryptString(txtSenhaAtual.Text);

            if (pSenhaCryp != usuario.Senha)
            {
                ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                "swalPadrao('Erro!', 'Senha atual não confere.', 'error')", true);
                return false;
            }
            if (txtSenhaNova.Text != txtRepetirSenha.Text)
            {
                ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                "swalPadrao('Erro!', 'Senha nova e repetição da senha não são iguais.', 'error')", true);
                return false;
            }
            if (txtSenhaAtual.Text == txtSenhaNova.Text)
            {
                ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                "swalPadrao('Erro!', 'Senha nova deve ser diferente da senha atual.', 'error')", true);
                return false;
            }
            return true;
        }
        private bool RegraSenha()
        {
            string senha = txtSenhaNova.Text;
            // 1. Tamanho
            if (senha.Length < 8 || senha.Length > 20)
            {
                ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                "swalPadrao('Atenção!', 'A senha deve ter no mínimo 8 e no máximo 20 caracteres.', 'warning')", true);
                return false;
            }

            // 2. Letra Maiúscula
            if (!Regex.IsMatch(senha, "[A-Z]"))
            {
                ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                "swalPadrao('Atenção!', 'A senha deve ter pelo menos 1 letra maiúscula.', 'warning')", true);
                return false;
            }

            // 3. Letra Minúscula
            if (!Regex.IsMatch(senha, "[a-z]"))
            {
                ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                "swalPadrao('Atenção!', 'A senha deve ter pelo menos 1 letra minúscula.', 'warning')", true);
                return false;
            }

            // 4. Número
            if (!Regex.IsMatch(senha, "[0-9]"))
            {
                ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                "swalPadrao('Atenção!', 'A senha deve ter no mínimo 1 número.', 'warning')", true);
                return false;
            }

            // 5. Caractere Especial
            // Regex para checar se HÁ pelo menos um dos caracteres especiais PERMITIDOS:
            // !#$%&*()[]{}?,.<>~^;:/\|+=-_
            string regexCsharpEspecialPermitido = @"[!#$%&*()\[\]{}?,.<>~^;:/\\|+=_\-]";

            if (!Regex.IsMatch(senha, regexCsharpEspecialPermitido))
            {
                ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                "swalPadrao('Atenção!', 'A senha deve ter pelo menos 1 caractere especial permitido.', 'warning')", true);
                return false;
            }

            // Check do @ (não permitido pois conflita com formato de e-mail)
            if (senha.Contains("@"))
            {
                ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                "swalPadrao('Atenção!', \"O caractere '@' não é permitido na senha.\", 'warning')", true);
                return false;
            }

            return true;
        }
    }
}
