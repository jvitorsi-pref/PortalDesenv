using System;
using System.Data;
using System.Web.UI.WebControls;
using PortalSiga.WebControls;
using PortalSiga.OracleDAL.AreaRestrita.ControleAcesso;
namespace WebInterface.AreaRestrita.AdmSiga.ControleAcesso
{
    public partial class VincularCanalGrupo : PageBase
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
            if (LstGrupo.SelectedValue == "-1")
            {
                ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                "swalPadrao('Atenção!', 'Selecione um grupo.', 'warning')", true);
                return;
            }

            for (int i = 0; i < lstCanaisAssociado.Items.Count; i++)
            {
                new GrupoCanalDAL().Incluir_Grupo_Canal(LstGrupo.SelectedValue, lstCanaisAssociado.Items[i].Value);
            }

            for (int i = 0; i < lstCanaisDisponivel.Items.Count; i++)
            {
                new GrupoCanalDAL().Excluir_Grupo_Canal(LstGrupo.SelectedValue, lstCanaisDisponivel.Items[i].Value);
            }

            LimparCampos();
            ClientScript.RegisterClientScriptBlock(GetType(), "alert",
            "swalPadrao('Sucesso!', 'Alteração efetuada com sucesso', 'success')", true);
        }
        protected void btnLimpar_Click(object sender, EventArgs e)
        {
            LimparCampos();
        }
        private void LimparCampos()
        {
            LstGrupo.SelectedValue = "-1";
            lstCanaisDisponivel.Items.Clear();
            lstCanaisAssociado.Items.Clear();
        }
        private void Carrega_Lista()
        {
            DataTable dtLista = new GrupoCanalDAL().Listar();
            LstGrupo.DataSource = dtLista;
            LstGrupo.DataBind();
            LstGrupo.Items.Insert(0, new ListItem("Selecione", "-1"));
        }
        protected void LstGrupo_SelectedIndexChanged(object sender, EventArgs e)
        {
            DataTable dtNaoAssociados = new GrupoCanalDAL().Grupo_Canal_Nao_Associado(LstGrupo.SelectedItem.Value != "-1" ? LstGrupo.SelectedItem.Value : "");
            lstCanaisDisponivel.DataSource = dtNaoAssociados;
            lstCanaisDisponivel.DataBind();
            DataTable dtAssociados = new GrupoCanalDAL().Grupo_Canal_Associado(LstGrupo.SelectedItem.Value != "-1" ? LstGrupo.SelectedItem.Value : "");
            lstCanaisAssociado.DataSource = dtAssociados;
            lstCanaisAssociado.DataBind();
        }
        protected void btnIncluirCanal_Click(object sender, EventArgs e)
        {
            if (lstCanaisDisponivel.SelectedIndex != -1)
            {
                lstCanaisAssociado.Items.Add(lstCanaisDisponivel.SelectedItem);
                lstCanaisDisponivel.Items.Remove(lstCanaisDisponivel.SelectedItem);
                lstCanaisDisponivel.SelectedIndex = -1;
                lstCanaisAssociado.SelectedIndex = -1;
            }
        }
        protected void btnExcluirCanal_Click(object sender, EventArgs e)
        {
            if (lstCanaisAssociado.SelectedIndex != -1)
            {
                lstCanaisDisponivel.Items.Add(lstCanaisAssociado.SelectedItem);
                lstCanaisAssociado.Items.Remove(lstCanaisAssociado.SelectedItem);
                lstCanaisDisponivel.SelectedIndex = -1;
                lstCanaisAssociado.SelectedIndex = -1;
            }
        }
    }
}