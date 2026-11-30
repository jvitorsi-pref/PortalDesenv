using System;
using System.Data;
using System.Web.UI;
using System.Web.UI.WebControls;
using PortalSiga.OracleDAL.AreaRestrita.ControleAcesso;
using PortalSiga.WebControls;

namespace WebInterface.AreaRestrita.AdmSiga.ControleAcesso
{
    public partial class VincularUsuarioGrupo : PageBase
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            // Define qual permissão é necessária para acessar essa página
            PermissaoNecessaria = "AdminSiga";

            if (!IsPostBack)
            {
                Carrega_Lista();
                LimparCampos();
            }
        }
        protected void btnGravar_Click(object sender, EventArgs e)
        {
            if (lstUsuario.SelectedValue == "-1")
            {
                ScriptManager.RegisterStartupScript(this, GetType(), "alertUsuario",
                    "swalPadrao('Atenção!', 'Selecione um usuário.', 'warning')", true);
                return;
            }

            try
            {
                for (int i = 0; i < lstGrupoAssociado.Items.Count; i++)
                {
                    new UsuarioGrupoDAL().Incluir_Usuario_Grupo(lstUsuario.SelectedValue, lstGrupoAssociado.Items[i].Value);
                }

                for (int i = 0; i < lstGrupoDisponivel.Items.Count; i++)
                {
                    new UsuarioGrupoDAL().Excluir_Usuario_Grupo(lstUsuario.SelectedValue, lstGrupoDisponivel.Items[i].Value);
                }

                LimparCampos();
                ScriptManager.RegisterStartupScript(this, GetType(), "alert",
                "swalPadrao('Sucesso!', 'Alteração efetuada com sucesso', 'success')", true);
            }
            catch (Exception ex)
            {
                string mensagem = ex.Message.Replace("'", "").Replace("\r", " ").Replace("\n", " ");

                ScriptManager.RegisterStartupScript(this, GetType(), "alertErro",
                $"swalPadrao('Erro!', '{mensagem}', 'error')", true);
            }
        }
        protected void btnLimpar_Click(object sender, EventArgs e)
        {
            LimparCampos();
        }
        private void LimparCampos()
        {
            lstUsuario.SelectedValue = "-1";
            lstGrupoDisponivel.Items.Clear();
            lstGrupoAssociado.Items.Clear();
        }
        private void Carrega_Lista()
        {
            DataTable dtLista = new UsuariosDAL().Listar();
            lstUsuario.DataSource = dtLista;
            lstUsuario.DataBind();
            lstUsuario.Items.Insert(0, new ListItem("Selecione", "-1"));
        }
        protected void lstUsuario_SelectedIndexChanged(object sender, EventArgs e)
        {
            DataTable dtNaoAssociados = new UsuarioGrupoDAL().Usuario_Grupo_Nao_Associado(lstUsuario.SelectedValue != "-1" ? lstUsuario.SelectedValue : "");
            lstGrupoDisponivel.DataSource = dtNaoAssociados;
            lstGrupoDisponivel.DataBind();
            DataTable dtAssociados = new UsuarioGrupoDAL().Usuario_Grupo_Associado(lstUsuario.SelectedValue != "-1" ? lstUsuario.SelectedValue : "");
            lstGrupoAssociado.DataSource = dtAssociados;
            lstGrupoAssociado.DataBind();
        }
        protected void btnIncluirGrupo_Click(object sender, EventArgs e)
        {
            if (lstGrupoDisponivel.SelectedIndex != -1)
            {
                lstGrupoAssociado.Items.Add(lstGrupoDisponivel.SelectedItem);
                lstGrupoDisponivel.Items.Remove(lstGrupoDisponivel.SelectedItem);
                lstGrupoDisponivel.SelectedIndex = -1;
                lstGrupoAssociado.SelectedIndex = -1;
            }
        }
        protected void btnExcluirGrupo_Click(object sender, EventArgs e)
        {
            if (lstGrupoAssociado.SelectedIndex != -1)
            {
                lstGrupoDisponivel.Items.Add(lstGrupoAssociado.SelectedItem);
                lstGrupoAssociado.Items.Remove(lstGrupoAssociado.SelectedItem);
                lstGrupoDisponivel.SelectedIndex = -1;
                lstGrupoAssociado.SelectedIndex = -1;
            }
        }
    }
}