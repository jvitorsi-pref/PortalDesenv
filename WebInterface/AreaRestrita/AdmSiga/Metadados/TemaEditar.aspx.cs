using PortalSiga.Model.AreaRestrita.Metadados;
using PortalSiga.OracleDAL.AreaRestrita.Metadados;
using PortalSiga.WebControls;
using System;

namespace WebInterface.AreaRestrita.AdmSiga.Metadados
{
    public partial class TemaEditar : PageBase
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            // Define qual permissão é necessária para acessar essa página
            PermissaoNecessaria = "AdminSiga";

            if (!IsPostBack)
            {
                txtTipo.Text = Request.QueryString.Get("pTipo");
                txtIDTema.Text = Request.QueryString.Get("pIDTema");

                switch (txtTipo.Text)
                {
                    case "Adicionar":
                        btnAcao.Text = "Adicionar";
                        lblTitulo.Text = "Adicionar Tema";
                        txtIDTema.Text = string.Empty;
                        break;
                    case "Editar":
                        btnAcao.Text = "Atualizar";
                        lblTitulo.Text = "Atualizar Tema";
                        TemaInfo Info = new TemaInfo();
                        Info = new TemaDAL().Selecionar(txtIDTema.Text);
                        txtNomTema.Text = Info.Nome;
                        chkAtivo.Checked = Info.Ativo == "true" ? true : false;
                        txtNomTema.Enabled = false;
                        break;
                }
            }
        }
        protected void btnAcao_Click(object sender, EventArgs e)
        {
            try
            {
                TemaInfo Info = new TemaInfo();
                Info.Nome = txtNomTema.Text;
                Info.Codigo = txtIDTema.Text;
                Info.Ativo = chkAtivo.Checked.ToString();

                switch (txtTipo.Text)
                {
                    case "Adicionar":
                        new TemaDAL().Incluir(Info);
                        ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                        "swalPadrao('Sucesso!', 'Inclusão efetuada com sucesso', 'success')", true);
                        break;
                    case "Editar":
                        new TemaDAL().Alterar(Info);
                        ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                        "swalPadrao('Sucesso!', 'Alteração efetuada com sucesso', 'success')", true);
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