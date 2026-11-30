using PortalSiga.Model.AreaRestrita.Metadados;
using PortalSiga.OracleDAL.AreaRestrita.Metadados;
using PortalSiga.WebControls;
using System;
using System.Data;
using System.Web.UI.WebControls;

namespace WebInterface.AreaRestrita.AdmSiga.Metadados
{
    public partial class DirecionamentoMetadadoEditar : PageBase
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            // Define qual permissão é necessária para acessar essa página
            PermissaoNecessaria = "AdminSiga";

            if (!IsPostBack)
            {
                txtID.Text = Request.QueryString.Get("pID");
                txtTipo.Text = Request.QueryString.Get("pTipo");
                CarregaCombos();
                switch (txtTipo.Text.ToString())
                {
                    case "Adicionar":
                        btnAcao.Text = "Adicionar";
                        lblTitulo.Text = "Adicionar Direcionamento Metadado";
                        ddlTema.Enabled = true;
                        ddlCamada.Enabled = false;
                        ddlCamadaDirec.Enabled = false;
                        break;
                    case "Atualizar":
                        btnAcao.Text = "Atualizar";
                        lblTitulo.Text = "Atualizar Direcionamento Metadado";
                        CarregarCampos();
                        ddlTema.Enabled = true;
                        break;
                    case "Excluir":
                        btnAcao.Text = "Excluir";
                        lblTitulo.Text = "Excluir Direcionamento Metadado";
                        CarregarCampos();
                        ddlTema.Enabled = false;
                        break;
                }
            }
        }
        private void CarregarCampos()
        {
            DirecionamentoMetadadoInfo Info = new DirecionamentoMetadadoInfo();
            Info = new DirecionamentoMetadadoDAL().Selecionar(txtID.Text);
            ddlTema.SelectedIndex = ddlTema.Items.IndexOf(ddlTema.Items.FindByValue(Info.IdTema));

            DataTable dt = new CamadasDAL().ListarCamadasTema(ddlTema.SelectedItem.Value);
            ddlCamada.DataSource = dt;
            ddlCamada.DataBind();
            ddlCamada.Items.Insert(0, new ListItem("Selecione", ""));
            ddlCamada.SelectedIndex = ddlCamada.Items.IndexOf(ddlCamada.Items.FindByValue(Info.IdCamada));
            ddlCamada.Enabled = false;

            dt = new DirecionamentoMetadadoDAL().ComboCamadaMetadado();
            ddlCamadaDirec.DataSource = dt;
            ddlCamadaDirec.DataBind();
            ddlCamadaDirec.Items.Insert(0, new ListItem("Selecione", ""));
            ddlCamadaDirec.SelectedIndex = ddlCamadaDirec.Items.IndexOf(ddlCamadaDirec.Items.FindByValue(Info.IdMetadado));
            ddlCamadaDirec.Enabled = false;
        }
        private void CarregaCombos()
        {
            DataTable dt = new TemaDAL().ComboTema();
            ddlTema.DataSource = dt;
            ddlTema.DataBind();
            ddlTema.Items.Insert(0, new ListItem("Selecione", ""));
        }
        protected void ddlTema_SelectedIndexChanged(object sender, EventArgs e)
        {
            DataTable dt = new DirecionamentoMetadadoDAL().ComboCamadaSemMeta(ddlTema.SelectedItem.Value);
            if(dt.Rows.Count > 0)
            {
                ddlCamada.DataSource = dt;
                ddlCamada.DataBind();
                ddlCamada.Items.Insert(0, new ListItem("Selecione", ""));
                ddlCamada.Enabled = true;
            }
            else
            {
                ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                "swalPadrao('Atenção!', 'Selecione outro Tema, não existem camadas sem metadados no tema selecionado.', 'warning')", true);
                return;
            }
        }
        protected void ddlCamada_SelectedIndexChanged(object sender, EventArgs e)
        {
            DataTable dt = new DirecionamentoMetadadoDAL().ComboCamadaMetadado();
            ddlCamadaDirec.DataSource = dt;
            ddlCamadaDirec.DataBind();
            ddlCamadaDirec.Items.Insert(0, new ListItem("Selecione", ""));
            ddlCamadaDirec.Enabled = true;
        }
        protected void btnAcao_Click(object sender, EventArgs e)
        {
            DirecionamentoMetadadoInfo Info = new DirecionamentoMetadadoInfo();
            switch (txtTipo.Text)
            {
                case "Adicionar":
                    if (Valida())
                    {
                        Info.IdTema = ddlTema.SelectedItem.Value;
                        Info.IdCamada = ddlCamada.SelectedItem.Value;
                        Info.IdMetadado = ddlCamadaDirec.SelectedItem.Value;
                        DataTable dt = new DirecionamentoMetadadoDAL().Existe(Info);
                        if(dt.Rows.Count > 0)
                        {
                            ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                            "swalPadrao('Atenção!', 'Já existe esse Tema/Camada direcionado.', 'warning')", true);
                            return;
                        }
                        new DirecionamentoMetadadoDAL().Incluir(Info);
                        ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                        "swalPadrao('Sucesso!', 'Inclusão efetuada com sucesso', 'success')", true);
                        ddlTema.Enabled = false;
                        ddlCamada.Enabled = false;
                        ddlCamadaDirec.Enabled = false;
                    }
                    break;
                case "Atualizar":
                    if (Valida())
                    {
                        Info.Id = txtID.Text;
                        Info.IdTema = ddlTema.SelectedItem.Value;
                        Info.IdCamada = ddlCamada.SelectedItem.Value;
                        Info.IdMetadado = ddlCamadaDirec.SelectedItem.Value;
                        DataTable dt = new DirecionamentoMetadadoDAL().Existe(Info);
                        if (dt.Rows.Count > 0)
                        {
                            ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                            "swalPadrao('Atenção!', 'Já existe esse Tema/Camada direcionado.', 'warning')", true);
                            return;
                        }
                        new DirecionamentoMetadadoDAL().Alterar(Info);
                        ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                        "swalPadrao('Sucesso!', 'Alteração efetuada com sucesso', 'success')", true);
                        ddlTema.Enabled = false;
                        ddlCamada.Enabled = false;
                        ddlCamadaDirec.Enabled = false;
                    }
                    break;
                case "Excluir":
                    new DirecionamentoMetadadoDAL().Excluir(txtID.Text);
                    ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                        "swalPadrao('Sucesso!', 'Alteração efetuada com sucesso', 'success')", true);
                    break;
            }
        }
        private bool Valida()
        {
            if (ddlTema.SelectedItem.Value == "")
            {
                ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                "swalPadrao('Atenção!', 'Selecione um Tema.', 'warning')", true);
                return false;
            }
            if (ddlCamada.SelectedItem.Value == "")
            {
                ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                "swalPadrao('Atenção!', 'Selecione uma Camada.', 'warning')", true);
                return false;
            }
            if (ddlCamadaDirec.SelectedItem.Value == "")
            {
                ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                "swalPadrao('Atenção!', 'Selecione uma Camada para direcionar o metadado.', 'warning')", true);
                return false;
            }
            return true;
        }
    }
}