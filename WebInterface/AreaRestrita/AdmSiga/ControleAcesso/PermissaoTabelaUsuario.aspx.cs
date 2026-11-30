using Oracle.ManagedDataAccess.Client;
using PortalSiga.Model.AreaRestrita.ControleAcesso;
using PortalSiga.OracleDAL.AreaRestrita.ControleAcesso;
using PortalSiga.WebControls;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace WebInterface.AreaRestrita.AdmSiga.ControleAcesso
{
    public partial class PermissaoTabelaUsuario : PageBase 
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            // Define qual permissão é necessária para acessar essa página
            PermissaoNecessaria = "AdminSiga";

            if (!IsPostBack)
            {
                LimparCampos();

                hdnTipoOperacao.Value = "Liberar";
            }
        }
        private void Carrega_Listas()
        {
            // Usuários
            DataTable dtUsuarios = new UsuariosDAL().ListarCodQGIS();
            ddlUsuario.DataSource = dtUsuarios;
            ddlUsuario.DataBind();
            ddlUsuario.Items.Insert(0, new ListItem("Selecione", "-1"));

            // Views
            DataTable dtViews = new TabelaUsuarioDAL().ListarViews();
            ddlViews.DataSource = dtViews;
            ddlViews.DataBind();
            ddlViews.Items.Insert(0, new ListItem("Selecione", "-1"));

            // Tables
            DataTable dtTables = new TabelaUsuarioDAL().ListarTables();
            ddlTabelas.DataSource = dtTables;
            ddlTabelas.DataBind();
            ddlTabelas.Items.Insert(0, new ListItem("Selecione", "-1"));
        }
        private void LimparCampos()
        {
            foreach (ListItem item in rblTipo.Items)
            {
                item.Selected = false;
            }

            ddlUsuario.Items.Clear();
            ddlViews.Items.Clear();
            ddlTabelas.Items.Clear();
            chkTipoPermissao.SelectedValue = "SELECT";

            divTipo.Visible = false;
            divTabela.Visible = false;
            divView.Visible = false;
            divTabelasUsuario.Visible = false;
            divChkPermissao.Visible = false;

            btnLiberPermissao.Visible = false;
            btnLimpar.Visible = false;
            btnListar.Visible = false;
            ddlUsuario.Enabled = true;
            btnAdicionar.Visible = false;
            btnListar.Visible = false;

            hdnTpo.Value = "";
            hdnTipoOperacao.Value = "Liberar";

            btnLiberPermissao.Text = "Liberar";

            Carrega_Listas();
        }
        protected void rblTipo_SelectedIndexChanged(object sender, EventArgs e)
        {
            hdnTpo.Value = rblTipo.SelectedValue;
            divView.Visible = false;
            divTabela.Visible = false;

            if (hdnTpo.Value == "Tabela")
                divTabela.Visible = true;
            else
                divView.Visible = true;

            divChkPermissao.Visible = true;
            btnListar.Visible = false;
        }
        protected void ddlUsuario_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (ddlUsuario.SelectedValue == "-1")
            {
                ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                        "swalPadrao('Atenção!', 'Selecione um usuário válido antes de prosseguir.', 'warning')", true);
                return;
            }

            if (ddlUsuario.SelectedValue.Contains("Sem Registros"))
            {
                ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                "swalPadrao('Atenção!', 'O usuário não tem o código do QGIS registrado.', 'warning');", true);
                LimparCampos();
                return;
            }

            btnAdicionar.Visible = true;
            btnListar.Visible = true;
        }
        protected void TabelasOuViews_SelectedIndexChanged(object sender, EventArgs e)
        {
            btnLiberPermissao.Visible = true;

            ScriptManager.RegisterStartupScript(this, GetType(), "esconderLoading", "esconderLoading();", true);
        }

        // Botões
        protected void btnLiberPermissao_Click(object sender, EventArgs e)
        {
            if(ddlUsuario.SelectedValue.Contains("Sem Registros"))
            {
                ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                "swalPadrao('Atenção!', 'O usuário não tem o código do QGIS registrado.', 'warning');", true);
                LimparCampos();
                return;
            }

            TabelaUsuarioInfo Info = new TabelaUsuarioInfo();
            // O código do usuário no QGIS é o mesmo nos dois casos
            Info.CodigoQGIS = ddlUsuario.SelectedValue;

            switch (hdnTpo.Value)
            {
                case "Tabela":
                    if(ddlTabelas.SelectedIndex == -1)
                    {
                        ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                        "swalPadrao('Atenção!', 'Selecione uma Tabela antes de prosseguir.', 'warning');", true);
                        return;
                    }
                
                    // Popula o campo com o nome da tabela
                    Info.NomeTabela = ddlTabelas.SelectedItem.Text;
                    break;
                case "View":
                    if (ddlViews.SelectedIndex == -1)
                    {
                        ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                        "swalPadrao('Atenção!', 'Selecione uma View antes de prosseguir.', 'warning');", true);
                        return;
                    }

                    // Popula o campo com o nome da view
                    Info.NomeTabela = ddlViews.SelectedItem.Text;
                    break;
            }

            if (hdnTipoOperacao.Value == "Liberar")
            {
                // Executa com os campos já populados
                //try
                //{

                // Para cada item que estiver selecionado no checkbox, executa o método de dar acesso uma vez diferente
                foreach (string item in chkTipoPermissao.Items.Cast<ListItem>().Where(i => i.Selected).Select(i => i.Text))
                {
                    Info.TpoOperacao = item.ToUpper();
                    new TabelaUsuarioDAL().DarAcesso(Info);
                }

                //}
                //catch (OracleException ex)
                //{
                //    if (ex.Number == 1917)
                //        ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                //        "swalPadrao('Erro!', 'Não foi possível liberar o acesso pois o usuário não foi encontrado no banco de dados.', 'error')", true);
                //    else
                //        ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                //        "swalPadrao('Erro!', 'Ocorreu um eror ao liberar o acesso para o usuário', 'error')", true);
                //}
                // Limpa os campos
                LimparCampos();
                ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                    "swalPadrao('Sucesso!', 'Permissão atualizada!', 'success');", true);
            }
            else if (hdnTipoOperacao.Value == "Revogar")
            {
                btnRevogarPermissao_Click();
                // Limpa os campos
                LimparCampos();
                divTabelasUsuario.Visible = true;
                btnLimpar.Visible = true;
            }

            ScriptManager.RegisterStartupScript(this, GetType(), "esconderLoading", "esconderLoading();", true);
        }
        protected void btnLimpar_Click(object sender, EventArgs e)
        {
            LimparCampos();
            ScriptManager.RegisterStartupScript(this, GetType(), "esconderLoading", "esconderLoading();", true);
        }
        protected void btnTabelaDados1_Click(object sender, EventArgs e)
        {
            divChkPermissao.Visible = true;
            btnLiberPermissao.Visible = true;
            btnLiberPermissao.Text = "Revogar";
            hdnTipoOperacao.Value = "Revogar";
        }
        protected void btnListar_Click(object sender, EventArgs e)
        {
            DataTable dtUsuario = new TabelaUsuarioDAL().ListarViewsTablePorUsr(ddlUsuario.SelectedValue.ToUpper());
            if (dtUsuario.Rows.Count > 0)
            {
                rptTabelaDados1.DataSource = dtUsuario;
                rptTabelaDados1.DataBind();
                divTabelasUsuario.Visible = true;
                divTipo.Visible = false;
                btnAdicionar.Visible = false;
                btnListar.Visible = false;
                btnLimpar.Visible = true;
            }
            else
            {
                ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                "swalPadrao('Atenção!', 'O usuário não tem permissões registradas.', 'warning');", true);
            }
        }
        protected void btnRevogarPermissao_Click()
        {
            TabelaUsuarioInfo Info = new TabelaUsuarioInfo();

            if (hfAcao1.Value == "excluir")
            {
                Info.CodigoQGIS = ddlUsuario.SelectedValue.ToUpper();
                Info.NomeTabela = hfIdRegistro1.Value;
                // Para cada item que estiver selecionado no checkbox, executa o método de revogar uma vez diferente
                foreach (string item in chkTipoPermissao.Items.Cast<ListItem>().Where(i => i.Selected).Select(i => i.Text))
                {
                    Info.TpoOperacao = item.ToUpper();
                    new TabelaUsuarioDAL().RevogarAcesso(Info);
                }
            }

            ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                "swalPadrao('Atenção!', 'A permissão foi retirada do usuário!', 'warning');", true);

            btnListar_Click(null, null);

            divTabelasUsuario.Visible = true;
            divChkPermissao.Visible = false;
            btnLiberPermissao.Visible = false;
        }

        protected void btnAdicionar_Click(object sender, EventArgs e)
        {
            btnAdicionar.Visible = false;
            btnListar.Visible = false;
            
            divTipo.Visible = true;
            btnLimpar.Visible = true;
            ddlUsuario.Enabled = false;
        }
    }
}