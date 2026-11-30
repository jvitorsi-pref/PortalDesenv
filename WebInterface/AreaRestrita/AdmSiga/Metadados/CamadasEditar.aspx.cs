using PortalSiga.Model.AreaRestrita.Metadados;
using PortalSiga.OracleDAL.AreaRestrita.Metadados;
using PortalSiga.WebControls;
using System;
using System.Data;
using System.Web;
using System.Web.UI;

namespace WebInterface.AreaRestrita.AdmSiga.Metadados
{
    public partial class CamadasEditar : PageBase
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            // Define qual permissão é necessária para acessar essa página
            PermissaoNecessaria = "AdminSiga";
            //Botão Voltar
            BotaoVoltar.Click += BotaoVoltar_Click;

            if (!IsPostBack)
            {
                txtID.Text = Request.QueryString.Get("pID");
                txtTipo.Text = Request.QueryString.Get("pTipo");
                txtIDTemaDescricao.Text = Request.QueryString.Get("pIDTemaDescricao");
                txtIDTema.Text = Request.QueryString.Get("pIDTema");

                CamadasInfo Info = new CamadasInfo();
                if (!IsPostBack)
                {
                    switch (txtTipo.Text.ToString())
                    {
                        case "Adicionar":
                            btnAcao.Text = "Adicionar";
                            lblTitulo.Text = "Adicionar Camada";
                            break;
                        case "Ver":
                            Info = new CamadasDAL().Selecionar(txtID.Text);
                            txtNomCamada.Text = Info.Nome;
                            chkAtivo.Checked = Info.Ativo == "true" ? true : false;
                            txtIDTema.Text = Info.Tema;
                            btnAcao.Visible = false;
                            lblTitulo.Text = "Ver Camada";
                            txtNomCamada.Enabled = false;
                            chkAtivo.Enabled = false;
                            txtIDTema.Enabled = false;
                            break;
                        case "Editar":
                            Info = new CamadasDAL().Selecionar(txtID.Text);
                            txtNomCamada.Text = Info.Nome;
                            chkAtivo.Checked = Info.Ativo == "true" ? true : false;
                            txtIDTema.Text = Info.Tema;
                            btnAcao.Text = "Atualizar";
                            lblTitulo.Text = "Atualizar Camada";
                            txtNomCamada.Enabled = false;
                            txtIDTema.Enabled = false;
                            break;
                    }
                }
            }
        }
        protected void BotaoVoltar_Click(object sender, EventArgs e)
        {
            Response.Redirect("CamadasListar.aspx?pIDTema=" + txtIDTema.Text + "&pIDTemaDescricao=" + txtIDTemaDescricao.Text);
        }
        protected void btnAcao_Click(object sender, EventArgs e)
        {
            CamadasInfo Info = new CamadasInfo();
            switch (txtTipo.Text)
            {
                case "Adicionar":
                    if (Valida())
                    {
                        DataTable dt = new CamadasDAL().SelecionarNome(txtNomCamada.Text);
                        if(dt.Rows.Count > 0)
                        {
                            ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                            "swalPadrao('Atenção!', 'Já existe uma camada com este nome cadastrado.', 'warning')", true);
                        }
                        Info.Nome = txtNomCamada.Text;
                        Info.Ativo = chkAtivo.Checked ? "true" : "false";
                        Info.Tema = txtIDTema.Text;
                        new CamadasDAL().Incluir(Info);
                        ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                        "swalPadrao('Sucesso!', 'Inclusão efetuada com sucesso', 'success')", true);
                    }
                    break;
                case "Editar":
                    if (Valida())
                    {
                        Info.Codigo = txtIDTema.Text;
                        Info.Ativo = chkAtivo.Checked ? "true" : "false";
                        new CamadasDAL().Alterar(Info);
                        ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                        "swalPadrao('Sucesso!', 'Alteração efetuada com sucesso', 'success')", true);
                    }
                    break;
            }
        }
        private bool Valida()
        {
            if (txtNomCamada.Text == "")
            {
                ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                "swalPadrao('Atenção!', 'Nome da camada deve ser informada.', 'warning')", true);
                return false;
            }
            return true;
        }
    }
}