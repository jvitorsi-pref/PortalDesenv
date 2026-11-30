using PortalSiga.Model.AreaRestrita.Transito;
using PortalSiga.OracleDAL.AreaRestrita.Transito;
using PortalSiga.WebControls;
using System;
using System.Data;
using System.Web.UI.WebControls;

namespace WebInterface.AreaRestrita.Transito.Semaforos
{
    public partial class GerenciarSemaforo : PageBase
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
                ddlLog2.Enabled = false;
                Carrega_Listagens();
                CarregaCodLog1();
            }
        }
        protected void btnTabelaDados1_Click(object sender, EventArgs e)
        {
            if (hfAcao1.Value == "editar")
            {
                TitEditar.InnerText = "Editar Semáforo";
                txtID.Text = hfIdRegistro1.Value;
                Selecionar(txtID.Text);
                divListar.Visible = false;
                divEditar.Visible = true;
                txtNome.Enabled = true;
                btnAcao.Text = "Alterar";
                btnAcao.Enabled = true;
            }
            /*else if (e.CommandName == "excluir")
            {
                txtID.Text = e.Item.Cells[0].Text;
                divListar.Visible = false;
                divEditar.Visible = true;
                Selecionar();
                btnAcao.Text = "Elterar";
                TitEditar.InnerText = "Excluir Semáforo";
                txtNome.Enabled = true;
                btnAcao.Enabled = true;
                //tudo desabilitado
            }*/
        }
        protected void btnSelecionar_Click(object sender, EventArgs e)
        {
            if (txtCodigoSemaforo.Text == "")
            {
                ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                    "swalPadrao('Atenção!', 'O código do semafóro não foi preenchido.', 'warning')", true);
                return;
            }
            else
            {
                //Busca o ID pelo Código Semáforo
                DataTable dt = new SemaforoDAL().SelecionaIDSemaforo(txtCodigoSemaforo.Text);
                if(dt.Rows.Count > 0)
                {
                    txtID.Text = dt.Rows[0]["ID"].ToString();
                    Selecionar(txtID.Text);
                    divGerenciar.Visible = false;
                    divListar.Visible = false;
                    divEditar.Visible = true;
                    ddlTipoLocal.Enabled = false;
                    ddlLog1.Enabled = false;
                    ddlLog2.Enabled = false;
                    txtNumVia.Enabled = false;
                    divCampos.Visible = true;
                    txtNome.Enabled = true;
                    TitEditar.InnerText = "Editar Semáforo";
                    btnAcao.Text = "Alterar";
                    btnAcao.Enabled = true;
                }
                else
                {
                    ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                    "swalPadrao('Atenção!', 'Não encontrado registro para este número de semafóro.', 'warning')", true);
                    return;
                }
            }
        }
        protected void BotaoVoltar_Click(object sender, EventArgs e)
        {
            if (divGerenciar.Visible)
            {
                Response.Redirect("~/AreaRestrita/Transito/MenuSemaforos.aspx");
            }
            else if (divListar.Visible)
            {
                divGerenciar.Visible = true;
                divListar.Visible = false;
            }
            else if (divEditar.Visible)
            {
                if(lblGrid.Text == "0")
                {
                    divGerenciar.Visible = true;
                    divListar.Visible = false;
                    divEditar.Visible = false;
                }
                else if (lblGrid.Text == "1")
                {
                    divGerenciar.Visible = false;
                    divListar.Visible = true;
                    divEditar.Visible = false;
                }
                else
                {
                    divGerenciar.Visible = true;
                    divListar.Visible = false;
                    divEditar.Visible = false;
                }
            }
            lblGrid.Text = string.Empty;
            txtCodigoSemaforo.Text = string.Empty;
            ddlLog1.SelectedIndex = ddlLog1.Items.IndexOf(ddlLog1.Items.FindByValue("-1"));
            ddlLog1.Enabled = true;
            ddlLog2.SelectedIndex = ddlLog2.Items.IndexOf(ddlLog2.Items.FindByValue("-1"));
            ddlLog2.Enabled = false;
        }
        protected void btnListar_Click(object sender, EventArgs e)
        {
            CarregaGrid();
        }
        protected void btnAdicionar_Click(object sender, EventArgs e)
        {
            TitEditar.InnerText = "Incluir Semáforo";
            btnAcao.Text = "Incluir";
            divGerenciar.Visible = false;
            divListar.Visible = false;
            divEditar.Visible = true;
            txtNome.Enabled = true;
            btnAcao.Enabled = true;
            divCampos.Visible = false;

            divLog1a.Visible = true;
            divLog1b.Visible = true;
            //divLog1a.Visible = false;
            //divLog1b.Visible = false;
            divLog2a.Visible = false;
            divLog2b.Visible = false;
            divNumLog1a.Visible = false;
            divNumLog1b.Visible = false;

            //Limpar campos
            txtID.Text = string.Empty;
            txtNome.Text = string.Empty;
        }
        protected void btnAcao_Click(object sender, EventArgs e)
        {
            SemaforoInfo info = new SemaforoInfo();
            info.CodLog1 = ddlLog1.SelectedItem.Value;
            info.CodLog2 = ddlLog2.SelectedItem.Value;
            info.NumLog1 = "";// txtNumVia.Text;
            info.CodSemaforo = txtNumSemaforo.Text.TrimStart('0');
            info.Nome = txtNome.Text;
            info.Complemento = txtCompl.Text;
            info.Controlador = txtControlador.Text;

            info.TpoControlador = (ddlTpoControlador.SelectedItem.Text == "Selecione" ? "" : ddlTpoControlador.SelectedItem.Text);
            info.Voltagem = (ddlVoltagem.SelectedItem.Text == "Selecione" ? "" : ddlVoltagem.SelectedItem.Text);
            info.Amperagem = txtAmperagem.Text;
            info.Potencia = txtPotencia.Text;
            info.TpoLampada = "";//(ddlLampada.SelectedItem.Text == "Selecione" ? "" : ddlLampada.SelectedItem.Text);
            info.FocoVeicular = txtFocoVeicular.Text;
            info.FocoPedestre = txtFocoPedestre.Text;
            info.Rota = (ddlRota.SelectedItem.Text == "Selecione" ? "" : ddlRota.SelectedItem.Text);
            info.Rede = (ddlRede.SelectedItem.Text == "Selecione" ? "" : ddlRede.SelectedItem.Text);
            info.Sincronismo = (ddlSincronismo.SelectedItem.Text == "Selecione" ? "" : ddlSincronismo.SelectedItem.Text);
            info.Programacao = (ddlProgramacao.SelectedItem.Text == "Selecione" ? "" : ddlProgramacao.SelectedItem.Text);
            info.EmpresaResponsavel = (ddlEmpresaResponsavel.SelectedItem.Text == "Selecione" ? "" : ddlEmpresaResponsavel.SelectedItem.Text);
            info.ControleCentral = (ddlControleCentral.SelectedItem.Text == "Selecione" ? "" : ddlControleCentral.SelectedItem.Text);
            info.ManutencaoSemaforo = (ddlManutSemaforo.SelectedItem.Text == "Selecione" ? "" : ddlManutSemaforo.SelectedItem.Text);
            info.ManutencaoControlador = (ddlManutControlador.SelectedItem.Text == "Selecione" ? "" : ddlManutControlador.SelectedItem.Text);
            info.ProgramacaoControlador = (ddlProgControlador.SelectedItem.Text == "Selecione" ? "" : ddlProgControlador.SelectedItem.Text);
            info.Situacao = (ddlSituacao.SelectedItem.Text == "Selecione" ? "" : ddlSituacao.SelectedItem.Text);
            info.Inteligente = (ddlInteligente.SelectedItem.Value == "Selecione" ? "N" : ddlInteligente.SelectedItem.Value);

            if (txtID.Text != "")
            {
                if (ValidaDados())
                {
                    info.ID = txtID.Text;
                    DataTable dt = new SemaforoDAL().SelecionaIDSemaforo(txtNumSemaforo.Text);
                    if (dt.Rows.Count > 0)
                    {
                        if (dt.Rows[0]["ID"].ToString() != txtID.Text)
                        {
                            ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                            "swalPadrao('Atenção!', 'O número do semafóro já está cadastrado em outro semafóro.', 'warning')", true);
                            return;
                        }
                    }
                    new SemaforoDAL().Alterar(info);
                    ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                    "swalPadrao('Sucesso!', 'Informação alterada com sucesso', 'success')", true);
                    CarregaGrid();
                    btnAcao.Enabled = false;
                }
            }
            else
            {
                if (ValidaDados())
                {
                    DataTable dt = new SemaforoDAL().SelecionaIDSemaforo(txtNumSemaforo.Text);
                    if (dt.Rows.Count > 0)
                    {
                        ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                        "swalPadrao('Atenção!', 'O número do semafóro já está cadastrado em outro semafóro.', 'warning')", true);
                        return;
                    }
                    new SemaforoDAL().Incluir(info);
                    ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                    "swalPadrao('Sucesso!', 'Informação incluída com sucesso', 'success')", true);
                    CarregaGrid();
                    btnAcao.Enabled = false;
                }
            }
        }
        protected void ddlLog1_SelectedIndexChanged(object sender, EventArgs e)
        {
            CarregaCodLog2();
        }
        protected void ddlLog2_SelectedIndexChanged(object sender, EventArgs e)
        {
            ddlLog2.Enabled = false;
            divCampos.Visible = true;
        }
        protected void btnExcluir_Click(object sender, EventArgs e)
        {

        }
        private void Selecionar(string pID)
        {
            SemaforoInfo info = new SemaforoInfo();
            info = new SemaforoDAL().Selecionar(txtID.Text);
            ddlLog1.SelectedIndex = ddlLog1.Items.IndexOf(ddlLog1.Items.FindByValue(info.CodLog1));
            CarregaCodLog2();
            ddlLog1.Enabled = true;
            ddlLog2.SelectedIndex = ddlLog2.Items.IndexOf(ddlLog2.Items.FindByValue(info.CodLog2));
            txtNumSemaforo.Text = info.CodSemaforo;
            txtNome.Text = info.Nome;
            txtCompl.Text = info.Complemento;
            txtControlador.Text = info.Controlador;
            ddlTpoControlador.SelectedIndex = ddlTpoControlador.Items.IndexOf(ddlTpoControlador.Items.FindByText(info.TpoControlador)); 
            ddlVoltagem.SelectedIndex = ddlVoltagem.Items.IndexOf(ddlVoltagem.Items.FindByText(info.Voltagem));
            txtAmperagem.Text = info.Amperagem;
            txtPotencia.Text = info.Potencia;
            //ddlLampada.SelectedIndex = ddlLampada.Items.IndexOf(ddlLampada.Items.FindByText(info.TpoLampada));
            txtFocoVeicular.Text = info.FocoVeicular;
            txtFocoPedestre.Text = info.FocoPedestre;
            ddlRota.SelectedIndex = ddlRota.Items.IndexOf(ddlRota.Items.FindByText(info.Rota));
            ddlRede.SelectedIndex = ddlRede.Items.IndexOf(ddlRede.Items.FindByText(info.Rede));
            ddlSincronismo.SelectedIndex = ddlSincronismo.Items.IndexOf(ddlSincronismo.Items.FindByText(info.Sincronismo));
            ddlProgramacao.SelectedIndex = ddlProgramacao.Items.IndexOf(ddlProgramacao.Items.FindByText(info.Programacao));
            ddlEmpresaResponsavel.SelectedIndex = ddlEmpresaResponsavel.Items.IndexOf(ddlEmpresaResponsavel.Items.FindByText(info.EmpresaResponsavel));
            ddlControleCentral.SelectedIndex = ddlControleCentral.Items.IndexOf(ddlControleCentral.Items.FindByText(info.ControleCentral));
            ddlManutSemaforo.SelectedIndex = ddlManutSemaforo.Items.IndexOf(ddlManutSemaforo.Items.FindByText(info.ManutencaoSemaforo));
            ddlManutControlador.SelectedIndex = ddlManutControlador.Items.IndexOf(ddlManutControlador.Items.FindByText(info.ManutencaoControlador));
            ddlProgControlador.SelectedIndex = ddlProgControlador.Items.IndexOf(ddlProgControlador.Items.FindByText(info.ProgramacaoControlador));
            ddlSituacao.SelectedIndex = ddlSituacao.Items.IndexOf(ddlSituacao.Items.FindByText(info.Situacao));
            txtNumVia.Text = info.NumLog1;
            ddlInteligente.SelectedIndex = ddlInteligente.Items.IndexOf(ddlInteligente.Items.FindByValue(info.Inteligente));
        }
        private void CarregaGrid()
        {
            DataTable dt = new SemaforoDAL().ListaSemaforos();
            if (dt.Rows.Count > 0)
            {
                rptTabelaDados1.DataSource = dt;
                rptTabelaDados1.DataBind();
                lblGrid.Text = "1";
            }
            else
            {
                rptTabelaDados1.DataSource = null;
                rptTabelaDados1.DataBind();
                lblGrid.Text = "0";
                ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                    "swalPadrao('Informação!', 'Nenhum dado encontrado para esta pesquisa.', 'info')", true);
            }
            divGerenciar.Visible = false;
            divListar.Visible = true;
            divEditar.Visible = false;
        }
        private void Carrega_Listagens()
        {
            DataTable dtLista1 = new SemaforoTabAuxDAL().Listar("3");
            ddlTpoControlador.DataSource = dtLista1;
            ddlTpoControlador.DataBind();
            ddlTpoControlador.Items.Insert(0, new ListItem("Selecione", "-1"));

            DataTable dtLista2 = new SemaforoTabAuxDAL().Listar("12");
            ddlVoltagem.DataSource = dtLista2;
            ddlVoltagem.DataBind();
            ddlVoltagem.Items.Insert(0, new ListItem("Selecione", "-1"));

            //DataTable dtLista3 = new SemaforoTabAuxDAL().Listar("7");
            //ddlLampada.DataSource = dtLista3;
            //ddlLampada.DataBind();
            //ddlLampada.Items.Insert(0, new ListItem("Selecione", "-1"));

            DataTable dtLista4 = new SemaforoTabAuxDAL().Listar("16");
            ddlRota.DataSource = dtLista4;
            ddlRota.DataBind();
            ddlRota.Items.Insert(0, new ListItem("Selecione", "-1"));

            DataTable dtLista5 = new SemaforoTabAuxDAL().Listar("17");
            ddlRede.DataSource = dtLista5;
            ddlRede.DataBind();
            ddlRede.Items.Insert(0, new ListItem("Selecione", "-1"));

            DataTable dtLista6 = new SemaforoTabAuxDAL().Listar("18");
            ddlSincronismo.DataSource = dtLista6;
            ddlSincronismo.DataBind();
            ddlSincronismo.Items.Insert(0, new ListItem("Selecione", "-1"));

            DataTable dtLista7 = new SemaforoTabAuxDAL().Listar("20");
            ddlProgramacao.DataSource = dtLista7;
            ddlProgramacao.DataBind();
            ddlProgramacao.Items.Insert(0, new ListItem("Selecione", "-1"));

            DataTable dtLista8 = new SemaforoTabAuxDAL().Listar("21");
            ddlEmpresaResponsavel.DataSource = dtLista8;
            ddlEmpresaResponsavel.DataBind();
            ddlEmpresaResponsavel.Items.Insert(0, new ListItem("Selecione", "-1"));

            DataTable dtLista9 = new SemaforoTabAuxDAL().Listar("21");
            ddlManutSemaforo.DataSource = dtLista9;
            ddlManutSemaforo.DataBind();
            ddlManutSemaforo.Items.Insert(0, new ListItem("Selecione", "-1"));

            DataTable dtLista10 = new SemaforoTabAuxDAL().Listar("21");
            ddlManutControlador.DataSource = dtLista10;
            ddlManutControlador.DataBind();
            ddlManutControlador.Items.Insert(0, new ListItem("Selecione", "-1"));

            DataTable dtLista11 = new SemaforoTabAuxDAL().Listar("21");
            ddlProgControlador.DataSource = dtLista11;
            ddlProgControlador.DataBind();
            ddlProgControlador.Items.Insert(0, new ListItem("Selecione", "-1"));
        }
        private void CarregaCodLog1()
        {
            DataTable dtLista = new SemaforoDAL().ListaEixoLogradouro();
            ddlLog1.DataSource = dtLista;
            ddlLog1.DataBind();
            ddlLog1.Items.Insert(0, new ListItem("Selecione", "-1"));
        }
        private void CarregaCodLog2()
        {
            ddlLog2.DataSource = null;
            ddlLog2.DataBind();

            DataTable dtLista = new SemaforoDAL().ListaCruzamentoLogradouro(ddlLog1.SelectedItem.Value);

            if (dtLista.Rows.Count > 0)
            {
                ddlLog2.DataSource = dtLista;
                ddlLog2.DataBind();
                ddlLog2.Items.Insert(0, new ListItem("Selecione", "-1"));
                ddlLog2.Enabled = true;
                ddlLog1.Enabled = false;
                divLog2a.Visible = true;
                divLog2b.Visible = true;
            }
            else
            {
                ddlLog2.Enabled = false;
                ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                    "swalPadrao('Informação!', 'Não existe cruzamento cadastrado no logradouro.', 'info')", true);
            }
        }
        private bool ValidaDados()
        {
            if (txtNumSemaforo.Text == "")
            {
                ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                "swalPadrao('Atenção!', 'O número do semafóro é obrigatório.', 'warning')", true);
                return false;
            }
            if (ddlLog1.SelectedIndex.ToString() == "-1")
            {
                ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                "swalPadrao('Atenção!', 'Logradouro 1 é obrigatório.', 'warning')", true);
                return false;
            }
            if ((ddlTipoLocal.SelectedItem.Value == "Cruzamento") && (ddlLog2.SelectedIndex.ToString() == "-1"))
            {
                ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                "swalPadrao('Atenção!', 'Logradouro 2 é obrigatório.', 'warning')", true);
                return false;
            }
            if ((ddlTipoLocal.SelectedItem.Value == "Via") && (txtNumVia.Text == ""))
            {
                ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                "swalPadrao('Atenção!', 'A numeração no logradouro é obrigatório.', 'warning')", true);
                return false;
            }
            //if (txtNome.Text == "")
            //{
            //    ClientScript.RegisterClientScriptBlock(GetType(), "alert",
            //    "swalPadrao('Atenção!', 'Nome do semafóro é obrigatório.', 'warning')", true);
            //    return false;
            //}
            return true;
        }
        protected void ddlTipoLocal_SelectedIndexChanged(object sender, EventArgs e)
        {
            if(ddlTipoLocal.SelectedItem.Value == "Cruzamento")
            {
                divLog1a.Visible = true;
                divLog1b.Visible = true;
                divLog2a.Visible = true;
                divLog2b.Visible = true;
                divNumLog1a.Visible = false;
                divNumLog1b.Visible = false;
            }
            else if(ddlTipoLocal.SelectedItem.Value == "Via")
            {
                divLog1a.Visible = true;
                divLog1b.Visible = true;
                divLog2a.Visible = false;
                divLog2b.Visible = false;
                divNumLog1a.Visible = true;
                divNumLog1b.Visible = true;
            }
            else
            {
                divLog1a.Visible = false;
                divLog1b.Visible = false;
                divLog2a.Visible = false;
                divLog2b.Visible = false;
                divNumLog1a.Visible = false;
                divNumLog1b.Visible = false;
            }
        }
    }
}