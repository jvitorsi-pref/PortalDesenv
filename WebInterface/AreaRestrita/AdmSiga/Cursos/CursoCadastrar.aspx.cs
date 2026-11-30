using PortalSiga.Model.AreaRestrita.Cursos;
using PortalSiga.OracleDAL.AreaRestrita.Cursos;
using PortalSiga.WebControls;
using System;
using System.Data;
using System.Web.UI.WebControls;

namespace WebInterface.AreaRestrita.AdmSiga.Cursos
{
    public partial class CursoCadastrar : PageBase
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            // Define qual permissão é necessária para acessar essa página
            PermissaoNecessaria = "AdminSiga";

            if (!IsPostBack)
            {
                txtID.Text = Request.QueryString.Get("pID");
                txtTipo.Text = Request.QueryString.Get("pTipo");
                CarregaCombo();
                switch (txtTipo.Text.ToString())
                {
                    case "Adicionar":
                        btnAcao.Text = "Adicionar";
                        lblTitulo.Text = "Adicionar Curso";
                        break;
                    case "Editar":
                        CursoCadastroInfo Info = new CursoCadastroInfo();
                        Info = new CursoCadastroDAL().Selecionar(txtID.Text);
                        txtNomCurso.Text = Info.NomeCurso;
                        txtDscCurso.Text = Info.DscCurso;
                        chkAtivo.Checked = Info.IndDisponivel == "S" ? true : false;
                        chkListaEspera.Checked = Info.IndListaEspera == "S" ? true : false;
                        ddlCursoDependente.SelectedIndex = ddlCursoDependente.Items.IndexOf(ddlCursoDependente.Items.FindByValue(Info.IdCursoDependente));
                        btnAcao.Text = "Atualizar";
                        lblTitulo.Text = "Atualizar Curso";
                        break;
                }
            }
        }
        private void CarregaCombo()
        {
            if (txtID.Text != "")
            {
                DataTable dt = new CursoCadastroDAL().ComboCursosDependentes(txtID.Text);
                ddlCursoDependente.DataSource = dt;
                ddlCursoDependente.DataBind();
                ddlCursoDependente.Items.Insert(0, new ListItem("Selecione", ""));
            }
            else
            {
                DataTable dt = new CursoCadastroDAL().ComboCursosTodos();
                ddlCursoDependente.DataSource = dt;
                ddlCursoDependente.DataBind();
                ddlCursoDependente.Items.Insert(0, new ListItem("Selecione", ""));
            }
        }
        protected void btnAcao_Click(object sender, EventArgs e)
        {
            if (txtNomCurso.Text == "")
            {
                ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                "swalPadrao('Atenção!', 'Informe o nome do curso.', 'warning')", true);
                return;
            }
            CursoCadastroInfo Info = new CursoCadastroInfo();
            Info.NomeCurso = txtNomCurso.Text;
            Info.DscCurso = txtDscCurso.Text;
            Info.IndDisponivel = chkAtivo.Checked ? "S" : "N";
            Info.IndListaEspera = chkListaEspera.Checked ? "S" : "N";
            Info.IdCursoDependente = ddlCursoDependente.SelectedItem.Value == "" ? "0": ddlCursoDependente.SelectedItem.Value;

            try
            {
                switch (txtTipo.Text)
                {
                    case "Adicionar":
                        if (new CursoCadastroDAL().ExisteCurso(txtNomCurso.Text, txtID.Text))
                        {
                            ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                            "swalPadrao('Atenção!', 'Já existe um curso com esse nome.', 'warning')", true);
                            return;
                        }

                        new CursoCadastroDAL().Incluir(Info);
                        btnAcao.Enabled = false;

                        ClientScript.RegisterStartupScript(GetType(), "alert",
                          "Swal.fire('Sucesso!', 'Cadastro efetuado com sucesso', 'success').then(function() { window.location='ListarCursos.aspx'; });", true);
                        break;
                    case "Editar":
                        Info.Id = txtID.Text;                   
                        if (new CursoCadastroDAL().ExisteCurso(txtNomCurso.Text, txtID.Text))
                        {
                            ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                            "swalPadrao('Atenção!', 'Já existe um curso com esse nome.', 'warning')", true);
                            return;
                        }

                        new CursoCadastroDAL().Alterar(Info);
                        btnAcao.Enabled = false;
                        ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                        "Swal.fire('Sucesso!', 'Alteração efetuada com sucesso', 'success').then(function() { window.location='ListarCursos.aspx'; });", true);
                        break;
                }
            }
            catch (Exception ex)
            {
                ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                "swalPadrao('Erro!', 'Erro:" + ex.Message + "', 'error')", true);
                return;
            }
        }
    }
}