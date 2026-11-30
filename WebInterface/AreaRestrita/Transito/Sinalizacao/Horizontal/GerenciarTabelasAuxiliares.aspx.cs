using Oracle.ManagedDataAccess.Client;
using PortalSiga.Model.AreaRestrita.Transito;
using PortalSiga.OracleDAL.AreaRestrita.Transito;
using PortalSiga.WebControls;
using System;
using System.Data;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace WebInterface.AreaRestrita.Transito.Sinalizacao.Horizontal
{
    /// <summary>
    /// Página de Gerenciamento de Tabelas Auxiliares do Sistema de Sinalização Horizontal.
    /// Versão refatorada mantendo 100% da fidelidade aos IDs de controles (.aspx), assinaturas DAL
    /// e regras de negócio originais. Apenas limpeza de código, remoção de redundâncias e organização.
    /// </summary>
    public partial class GerenciarTabelasAuxiliares : PageBase
    {
        #region Evento Page_Load

        protected void Page_Load(object sender, EventArgs e)
        {
            // Define qual permissão é necessária para acessar essa página
            PermissaoNecessaria = "TransitoSinalizacao";

            // Botão Voltar
            BotaoVoltar.Click += BotaoVoltar_Click;

            if (!IsPostBack)
            {
                divGerenciar.Visible = true;
                divListar.Visible = false;
                divEditar.Visible = false;
            }
        }

        #endregion

        #region Navegação e Redirecionamento

        protected void BotaoVoltar_Click(object sender, EventArgs e)
        {
            if (divGerenciar.Visible)
            {
                Response.Redirect("~/AreaRestrita/Transito/Sinalizacao/Horizontal/MenuHorizontal.aspx");
            }
            else if (divListar.Visible)
            {
                divGerenciar.Visible = true;
                divListar.Visible = false;
                ddlTabelas.Enabled = true;
                ddlTabelas.SelectedIndex = ddlTabelas.Items.IndexOf(ddlTabelas.Items.FindByValue("-1"));
            }
            else if (divEditar.Visible)
            {
                divListar.Visible = true;
                divEditar.Visible = false;
            }
        }

        protected void Redirecionar_Click(object sender, EventArgs e)
        {
            Button btn = (Button)sender;

            switch (btn.ID)
            {
                case "btnOS":
                    Response.Redirect("~/AreaRestrita/Transito/Sinalizacao/Horizontal/Horizontal.aspx");
                    break;
                case "btnRelatorios":
                    Response.Redirect("~/AreaRestrita/Transito/Sinalizacao/Horizontal/RelatorioHorizontal.aspx");
                    break;
            }
        }

        #endregion

        #region Eventos de Controles Visuais

        protected void ddlTabelas_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (ddlTabelas.SelectedItem.Value != "-1")
            {
                ddlTabelas.Enabled = false;
                CarregaGrid();

                // Colocar nome no título da página
                switch (ddlTabelas.SelectedItem.Value)
                {
                    case "0": // RELAÇÃO ENTRE LOGRADOUROS / DESCRIÇÃO DE SERVIÇO
                        TitListar.InnerText = "Listar - Opções para Descrição de Serviço";
                        TitEditar.InnerText = "Editar - Opções para Descrição de Serviço";
                        break;
                    case "1": // ASSUNTO / RESPONSÁVEL OS
                        TitListar.InnerText = "Listar - Responsável OS";
                        TitEditar.InnerText = "Editar - Responsável OS";
                        break;
                    case "2": // CONDIÇÕES DO SEMÁFORO / RESPONSÁVEL GERAL
                        TitListar.InnerText = "Listar - Responsável Geral";
                        TitEditar.InnerText = "Editar - Responsável Geral";
                        break;
                    case "3": // TIPO DE CONTROLADOR / PROCEDÊNCIA
                        TitListar.InnerText = "Listar - Procedência";
                        TitEditar.InnerText = "Editar - Procedência";
                        break;
                    case "4": // EXEC-MOP-CTDA
                        TitListar.InnerText = "Listar - EXEC-MOP-CTDA";
                        TitEditar.InnerText = "Editar - EXEC-MOP-CTDA";
                        break;
                }
            }
        }

        protected void btnAdicionar_Click(object sender, EventArgs e)
        {
            TitEditar.InnerText = TitEditar.InnerText.Replace("Editar", "Incluir");
            btnSalvar.Text = "Incluir";

            txtNome.Text = string.Empty;
            txtID.Text = string.Empty;

            divGerenciar.Visible = false;
            divListar.Visible = false;
            divEditar.Visible = true;
            txtNome.Enabled = true;
            btnSalvar.Enabled = true;
        }

        protected void btnTabelaDados1_Click(object sender, EventArgs e)
        {
            string txtTipo = hfAcao1.Value;
            txtID.Text = hfIdRegistro1.Value;
            divListar.Visible = false;
            divEditar.Visible = true;

            // Buscar no banco a informação (Refatorado: remoção da dupla instanciação redundante)
            HorizontalTabAuxDAL dal = new HorizontalTabAuxDAL();
            HorizontalTabAuxInfo info = dal.Selecionar(ddlTabelas.SelectedItem.Value, txtID.Text);

            if (info != null)
            {
                txtNome.Text = info.Nome;
            }

            btnSalvar.Enabled = true;

            switch (txtTipo)
            {
                case "editar":
                    txtNome.Enabled = true;
                    btnSalvar.Text = "Alterar";
                    TitEditar.InnerText = TitEditar.InnerText.Replace("Incluir", "Editar");
                    break;

                case "excluir":
                    btnSalvar.Text = "Excluir";
                    TitEditar.InnerText = TitEditar.InnerText.Replace("Incluir", "Excluir");
                    txtNome.Enabled = false;
                    break;
            }
        }

        #endregion

        #region Métodos de Carregamento e Gravação CRUD

        private void CarregaGrid()
        {
            DataTable dt = new HorizontalTabAuxDAL().Listar(ddlTabelas.SelectedItem.Value);
            if (dt != null && dt.Rows.Count > 0)
            {
                rptTabelaDados1.DataSource = dt;
                rptTabelaDados1.DataBind();
            }
            else
            {
                rptTabelaDados1.DataSource = null;
                rptTabelaDados1.DataBind();
                ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                    "swalPadrao('Informação!', 'Nenhum dado encontrado para esta pesquisa.', 'info')", true);
            }

            divListar.Visible = true;
            divGerenciar.Visible = false;
            divEditar.Visible = false;
        }

        protected void btnSalvar_Click(object sender, EventArgs e)
        {
            HorizontalTabAuxInfo info = new HorizontalTabAuxInfo();
            info.Nome = txtNome.Text;
            HorizontalTabAuxDAL dal = new HorizontalTabAuxDAL();

            if (btnSalvar.Text == "Alterar")
            {
                DataTable dt = dal.Listar(ddlTabelas.SelectedItem.Value);
                bool existeRegistro = false;

                if (dt != null)
                {
                    foreach (DataRow row in dt.Rows)
                    {
                        if (txtNome.Text == row["DSC_NOME"].ToString())
                        {
                            existeRegistro = true;
                            break;
                        }
                    }
                }

                if (!existeRegistro)
                {
                    info.Codigo = txtID.Text;
                    dal.Alterar(info, ddlTabelas.SelectedItem.Value);
                    ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                        "swalPadrao('Sucesso!', 'Registro alterado com sucesso!', 'success')", true);
                }
                else
                {
                    ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                        "swalPadrao('Aviso!', 'Não é possível adicionar um registro com esse nome, pois já existe um com esse nome.', 'warning')", true);
                }
            }
            else if (btnSalvar.Text == "Excluir")
            {
                try
                {
                    if (ddlTabelas.SelectedItem.Value == "0")
                    {
                        dal.Excluir(txtID.Text, ddlTabelas.SelectedItem.Value, txtNome.Text);
                    }
                    else
                    {
                        dal.Excluir(txtID.Text, ddlTabelas.SelectedItem.Value, null);
                    }

                    ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                        "swalPadrao('Sucesso!', 'Informação alterada com sucesso!', 'success')", true);
                }
                catch (OracleException ex)
                {
                    if (ex.Number == 20001)
                    {
                        string mensagem = ex.Message;

                        // Remove as informações técnicas do Oracle
                        int quebra = mensagem.IndexOf('\n');
                        if (quebra > 0)
                            mensagem = mensagem.Substring(0, quebra);

                        mensagem = mensagem.Replace("ORA-20001: ", "");

                        ClientScript.RegisterClientScriptBlock(
                            GetType(),
                            "alert",
                            $"swalPadrao('Erro!', '{mensagem}', 'error')",
                            true);
                    }
                    else
                    {
                        ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                            "swalPadrao('Erro!', 'Houve um erro ao excluir o registro.', 'error')", true);
                    }
                }
            }
            else
            {
                DataTable dt = dal.Listar(ddlTabelas.SelectedItem.Value);
                bool existeRegistro = false;

                if (dt != null)
                {
                    foreach (DataRow row in dt.Rows)
                    {
                        if (txtNome.Text == row["DSC_NOME"].ToString())
                        {
                            existeRegistro = true;
                            break;
                        }
                    }
                }

                if (!existeRegistro)
                {
                    dal.Incluir(info, ddlTabelas.SelectedItem.Value);
                    ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                        "swalPadrao('Sucesso!', 'Inclusão efetuada com sucesso', 'success')", true);
                }
                else
                {
                    ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                        "swalPadrao('Aviso!', 'Não é possível adicionar um registro com esse nome, pois já existe um com esse nome.', 'warning')", true);
                }
            }

            CarregaGrid();
            txtNome.Enabled = false;
            btnSalvar.Enabled = false;
        }

        #endregion
    }
}