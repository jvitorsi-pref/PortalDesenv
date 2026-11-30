using PortalSiga.Model.AreaRestrita.Transito;
using PortalSiga.OracleDAL.AreaRestrita.Transito;
using PortalSiga.WebControls;
using System;
using System.Data;

namespace WebInterface.AreaRestrita.Transito.Semaforos
{
    public partial class GerenciarTabelasAuxiliares : PageBase
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            // Define qual permissão é necessária para acessar essa página
            PermissaoNecessaria = "TransitoSemaforos";
            //Botão Voltar
            BotaoVoltar.Click += BotaoVoltar_Click;

            if (!IsPostBack)
            {
                divGerenciar.Visible = true;
                divListar.Visible = false;
                divEditar.Visible = false;
            }
        }
        protected void BotaoVoltar_Click(object sender, EventArgs e)
        {
            if(divGerenciar.Visible)
            {
                Response.Redirect("~/AreaRestrita/Transito/MenuSemaforos.aspx");
            }
            else if(divListar.Visible)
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
        protected void ddlTabelas_SelectedIndexChanged(object sender, EventArgs e)
        {
            if(ddlTabelas.SelectedItem.Value != "-1")
            {
                ddlTabelas.Enabled = false;
                CarregaGrid();
                //Colocar nome no título da página
                switch (ddlTabelas.SelectedItem.Value)
                {
                    case "1": //ASSUNTO
                        TitListar.InnerText = "Listar - Assunto";
                        TitEditar.InnerText = "Editar - Assunto";
                        break;
                    case "2": //CONDIÇÕES DO SEMÁFORO
                        TitListar.InnerText = "Listar - Condição Semáforo";
                        TitEditar.InnerText = "Editar - Condição Semáforo";
                        break;
                    case "3"://TIPO DE CONTROLADOR
                        TitListar.InnerText = "Listar - Controlador";
                        TitEditar.InnerText = "Editar - Controlador";
                        break;
                    case "4"://RELAÇÃO ENTRE LOGRADOUROS
                        TitListar.InnerText = "Listar - Relação do Cruzamento";
                        TitEditar.InnerText = "Editar - Relação do Cruzamento";
                        break;
                    case "5"://EQUIPE DE EXECUÇÃO HORIZONTAL
                        TitListar.InnerText = "Listar - Equipe Execução";
                        TitEditar.InnerText = "Editar - Equipe Execução";
                        break;
                    case "6"://FUNCIONÁRIOS
                        TitListar.InnerText = "Listar - Funcionário";
                        TitEditar.InnerText = "Editar - Funcionário";
                        break;
                    case "7"://LÂMPADAS
                        TitListar.InnerText = "Listar - Lâmpada";
                        TitEditar.InnerText = "Editar - Lâmpada";
                        break;
                    case "8"://TIPO DE SINALIZAÇÃO VERTICAL
                        TitListar.InnerText = "Listar - Tipo Sinalização Vertical";
                        TitEditar.InnerText = "Editar - Tipo Sinalização Vertical";
                        break;
                    case "9"://SERVIÇO PROVENIENTE DE
                        TitListar.InnerText = "Listar - Serviço";
                        TitEditar.InnerText = "Editar - Serviço";
                        break;
                    case "10"://TIPO DE SOLICITANTE
                        TitListar.InnerText = "Listar - Solicitante";
                        TitEditar.InnerText = "Editar - Solicitante";
                        break;
                    case "11"://TIPO DE DOCUMENTO
                        TitListar.InnerText = "Listar - Documento";
                        TitEditar.InnerText = "Editar - Documento";
                        break;
                    case "12"://VOLTAGEM
                        TitListar.InnerText = "Listar - Voltagem";
                        TitEditar.InnerText = "Editar - Voltagem";
                        break;
                    case "13"://SITUAÇÃO
                        TitListar.InnerText = "Listar - Situação";
                        TitEditar.InnerText = "Editar - Situação";
                        break;
                    case "16"://ROTA
                        TitListar.InnerText = "Listar - Rota";
                        TitEditar.InnerText = "Editar - Rota";
                        break;
                    case "17"://REDE
                        TitListar.InnerText = "Listar - Rede";
                        TitEditar.InnerText = "Editar - Rede";
                        break;
                    case "18"://SINCRONISMO
                        TitListar.InnerText = "Listar - Sincronismo";
                        TitEditar.InnerText = "Editar - Sincronismo";
                        break;
                    case "19"://EQUIPE
                        TitListar.InnerText = "Listar - Equipe";
                        TitEditar.InnerText = "Editar - Equipe";
                        break;
                    case "20"://PROGRAMAÇÃO
                        TitListar.InnerText = "Listar - Programação";
                        TitEditar.InnerText = "Editar - Programação";
                        break;
                    case "21"://EMPRESA RESPONSAVEL
                        TitListar.InnerText = "Listar - Empresa Responsável";
                        TitEditar.InnerText = "Editar - Empresa Responsável";
                        break;
                }
            }
        }
        protected void btnTabelaDados1_Click(object sender, EventArgs e)
        {
            if (hfAcao1.Value == "editar")
            {
                txtID.Text = hfIdRegistro1.Value;
                divListar.Visible = false;
                divEditar.Visible = true;
                
                //Buscar no banco a informação
                SemaforoTabAuxInfo info = new SemaforoTabAuxInfo();
                info = new SemaforoTabAuxDAL().Selecionar(ddlTabelas.SelectedItem.Value, txtID.Text);
                txtNome.Text = info.Nome;
                btnSalvar.Text = "Alterar";
                TitEditar.InnerText = TitEditar.InnerText.Replace("Incluir", "Editar");
                txtNome.Enabled = true;
                btnSalvar.Enabled = true;
            }
        }
        private void CarregaGrid()
        {
            DataTable dt = new SemaforoTabAuxDAL().Listar(ddlTabelas.SelectedItem.Value);
            if (dt.Rows.Count > 0)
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
            SemaforoTabAuxInfo info = new SemaforoTabAuxInfo();
            info.Nome = txtNome.Text;

            if (txtID.Text != "")
            {
                info.Codigo = txtID.Text;
                new SemaforoTabAuxDAL().Alterar(info, ddlTabelas.SelectedItem.Value);
                ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                "swalPadrao('Sucesso!', 'Informação alterada com sucesso', 'success')", true);
            }
            else
            {
                new SemaforoTabAuxDAL().Incluir(info, ddlTabelas.SelectedItem.Value);
                ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                "swalPadrao('Sucesso!', 'Informação incluída com sucesso', 'success')", true);
            }
            CarregaGrid();
            txtNome.Enabled = false;
            btnSalvar.Enabled = false;
        }
    }
}