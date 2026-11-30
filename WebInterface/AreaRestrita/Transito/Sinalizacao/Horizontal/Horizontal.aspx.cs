using PortalSiga.Model.AreaRestrita.Transito;
using PortalSiga.OracleDAL.AreaRestrita;
using PortalSiga.OracleDAL.AreaRestrita.Consultas;
using PortalSiga.OracleDAL.AreaRestrita.Transito;
using PortalSiga.WebControls;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web.Services;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.SessionState;

namespace WebInterface.AreaRestrita.Transito.Sinalizacao.Horizontal
{
    public partial class Horizontal : PageBase
    {
        protected string latitude;
        protected string longitude;
        protected string ClassFiscal;
        protected bool edicaoDisponivel;
        private string MensagemSucesso
        {
            get
            {
                if (Session["MensagemSucesso"] == null) return null;
                var msg = Session["MensagemSucesso"].ToString();
                Session["MensagemSucesso"] = null; // limpa imediatamente
                return msg;
            }
            set { Session["MensagemSucesso"] = value; }
        }
        private List<string> ServicosSelecionados
        {
            get
            {
                if (Session["ServicosSelecionados"] == null)
                    Session["ServicosSelecionados"] = new List<string>();
                return (List<string>)Session["ServicosSelecionados"];
            }
            set { Session["ServicosSelecionados"] = value; }
        }
        private List<MaterialSession> MateriaisTemp
        {
            get
            {
                if (Session["MateriaisTemp"] == null)
                    Session["MateriaisTemp"] = new List<MaterialSession>();
                return (List<MaterialSession>)Session["MateriaisTemp"];
            }
            set { Session["MateriaisTemp"] = value; }
        }

        private HorizontalInfo LocalizacaoTemp
        {
            get
            {
                if (Session["LocalizacaoTemp"] == null)
                    Session["LocalizacaoTemp"] = new HorizontalInfo();
                return (HorizontalInfo)Session["LocalizacaoTemp"];
            }
            set { Session["LocalizacaoTemp"] = value; }
        }

        protected bool salvouLocalizacao
        {
            get
            {
                if (ViewState["SalvouLocalizacao"] == null)
                    ViewState["SalvouLocalizacao"] = false;
                return (bool)ViewState["SalvouLocalizacao"];
            }
            set
            {
                ViewState["SalvouLocalizacao"] = value;
            }
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            //Botão Voltar
            BotaoVoltar.Click += BotaoVoltar_Click;
            btnTabelaDados1.Attributes["data-clientid"] = btnTabelaDados1.ClientID;
            RestaurarEstadoExecutadoCTDADoPost();

            if (!IsPostBack)
            {
                // Define qual permissão é necessária para acessar essa página
                PermissaoNecessaria = "TransitoSinalizacao";
                lblTitulo.Text = "Gerenciar ordens de serviço";
                if (!(lblTitulo.Text == "Materiais")) CarregarGrid();
                divVia.Visible = false;
                divCruzamento.Visible = false;
                divListar.Visible = true;
                divEditar.Visible = false;
                divAbas.Visible = false;
                divLocalizacao.Visible = false;
                divLatLong.Visible = false;
                divMapa.Visible = false;
                CarregarCombo();

                var msg = MensagemSucesso;
                if (!string.IsNullOrEmpty(msg))
                {
                    ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                        "swalPadrao('Sucesso!', 'Item " + msg + " com sucesso', 'success');", true);
                }

                ScriptManager.RegisterStartupScript(this, GetType(), "esconderLoading", "esconderLoading();", true);
            }
        }
        private void CarregarGrid()
        {
            DataTable dt = new HorizontalDAL().Listar(0);

            if (dt.Rows.Count > 0)
            {
                rptTabelaDados1.DataSource = dt;
                rptTabelaDados1.DataBind();
            }
            else
            {
                ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                "Swal.fire('Atenção!', 'Nenhuma ordem de serviço encontrada.', 'warning');", true);
            }
        }
        private void RestaurarEstadoExecutadoCTDADoPost()
        {
            string estadoPostado = Request.Form["hdnExecutadoCTDAState"];

            if (!string.IsNullOrWhiteSpace(estadoPostado) && estadoPostado.Trim() != "[]")
            {
                RegistrarEstadoExecutadoCTDAInicial(estadoPostado);
            }
        }

        private void RegistrarEstadoExecutadoCTDAInicial(string estadoJson)
        {
            string estadoSeguro = new System.Web.Script.Serialization.JavaScriptSerializer().Serialize(estadoJson ?? "[]");
            ScriptManager.RegisterStartupScript(this, GetType(), "estadoExecutadoCTDAInicial", $"window.__estadoExecutadoCTDAInicial = {estadoSeguro};", true);
        }

        private string MontarEstadoExecutadoCTDAInicial(HorizontalInfo info)
        {
            bool marcarTodos = string.IsNullOrWhiteSpace(info.DscServicoCTDA);
            HashSet<string> selecionadosCTDA = new HashSet<string>(
                (info.DscServicoCTDA ?? string.Empty)
                    .Split(new[] { ',' }, StringSplitOptions.RemoveEmptyEntries)
                    .Select(x => x.Trim()),
                StringComparer.OrdinalIgnoreCase);

            var estado = chkDscServico.Items
                .Cast<ListItem>()
                .Where(i => i.Selected)
                .Select(i => new Dictionary<string, object>
                {
                    { "value", i.Value },
                    { "text", i.Text.Trim() },
                    { "checked", marcarTodos || selecionadosCTDA.Contains(i.Text.Trim()) }
                })
                .ToList();

            return new System.Web.Script.Serialization.JavaScriptSerializer().Serialize(estado);
        }
        
        private void CarregarCombo()
        {
            DataTable dt = new HorizontalTabAuxDAL().Listar("0");

            if (dt != null && dt.Rows.Count > 0)
            {
                chkDscServico.Items.Clear(); // Limpa antes de adicionar novos itens
                chkDscServico.DataSource = dt;
                chkDscServico.DataValueField = "ID"; // ID do item
                chkDscServico.DataTextField = "DSC_NOME";  // Texto do item
                chkDscServico.DataBind();
            }

            DataTable dt1 = new HorizontalTabAuxDAL().Listar("1");

            if (dt1 != null && dt1.Rows.Count > 0)
            {
                ddlRespOS.Items.Clear(); // Limpa antes de adicionar novos itens
                ddlRespOS.DataSource = dt1;
                ddlRespOS.DataBind();
                ddlRespOS.Items.Insert(0, new ListItem("Selecione", ""));
            }

            DataTable dt2 = new HorizontalTabAuxDAL().Listar("2");

            if (dt2 != null && dt2.Rows.Count > 0)
            {
                ddlRespGER.Items.Clear(); // Limpa antes de adicionar novos itens
                ddlRespGER.DataSource = dt2;
                ddlRespGER.DataBind();
                ddlRespGER.Items.Insert(0, new ListItem("Selecione", ""));
            }

            DataTable dt3 = new HorizontalTabAuxDAL().Listar("3");

            if (dt3 != null && dt3.Rows.Count > 0)
            {
                ddlProcedencia.Items.Clear(); // Limpa antes de adicionar novos itens
                ddlProcedencia.DataSource = dt3;
                ddlProcedencia.DataBind();
                ddlProcedencia.Items.Insert(0, new ListItem("Selecione", ""));
            }

            DataTable dt4 = new HorizontalTabAuxDAL().Listar("4");

            if (dt4 != null && dt4.Rows.Count > 0)
            {
                ddlExecMOPCTDA.Items.Clear(); // Limpa antes de adicionar novos itens
                ddlExecMOPCTDA.DataSource = dt4;
                ddlExecMOPCTDA.DataBind();
                ddlExecMOPCTDA.Items.Insert(0, new ListItem("Selecione", ""));

            }

            DataTable dt5 = new ConsultaBairrosDAL().ComboBairros();
            if (dt5 != null && dt5.Rows.Count > 0)
            {
                ddlBairroAdicional.DataSource = dt5;
                ddlBairroAdicional.DataBind();
                ddlBairroAdicional.Items.Insert(0, new ListItem("Selecione", ""));
            }
        }
        protected void PreencherDados(string numID, string pEmailLogado = "")
        {
            HorizontalInfo Info = new HorizontalInfo();
            Info = new HorizontalDAL().Selecionar(numID, pEmailLogado);

            txtNumOS.Text = Info.NumOS;
            txtID.Text = Info.Id;
            CarregarComplementar(numID);
            divOsComplementar.Visible = true;
            txtNumOS.Enabled = false;
            CarregarCombo();

            // Define se o usuário pode ou não editar
            edicaoDisponivel = Info.EdicaoDisponivel == "1";

            // Bloco de administração
            txtDtaCriacao.Text = Info.DtaCriacao;
            txtPeriodo.Text = Info.Periodo;
            ddlRespOS.SelectedValue = Info.ResponsavelOS == "" ? "0" : Info.ResponsavelOS;
            ddlRespGER.SelectedValue = Info.ResponsavelGER;
            ddlProcedencia.SelectedValue = Info.IndProcedencia;
            txtDscProcedencia.Text = Info.DscProcedencia;
            txtDscDocumento.Text = Info.DscDocumento;

            // Bloco de localização
            if (Info.CodLog1 != "")
            {
                if (Info.CodLog2 != "")
                {
                    CarregarBairros(Info.CodLog1, Info.CodLog2);
                }
                else
                {
                    CarregarBairros(Info.CodLog1);
                }
            }

            txtNomLog1.Text = Info.NomLog1;
            txtCodLog1.Text = Info.CodLog1;
            txtNumLogInicio.Text = Info.NumLogInicio;
            txtNumLogFim.Text = Info.NumLogFim;
            txtNomLog2.Text = Info.NomLog2;
            txtCodLog2.Text = Info.CodLog2;
            txtTodosLogOS.Text = Info.NomLogComp;
            txtTodosCodLogOS.Text = Info.CodLogComp;
            txtBairrosAdicional.Text = Info.NomBairroComp;
            txtTodosCodBairros.Text = Info.CodBairroComp;

            if (!string.IsNullOrWhiteSpace(Info.CodBairro))
            {
                ddlBairro.SelectedValue = Info.CodBairro;
            }

            txtSetor.Text = Info.CodSetor;

            // Antes o código inferia Via/Cruzamento apenas por CodLog2/NumLogInicio.
            // Isso fazia uma Via sem número voltar como Cruzamento.
            // Agora a prioridade é o TPO_GEOMETRIA salvo.
            string tpoGeom = (Info.TpoGeometria ?? "").Trim();
            hdfSelecao.Value = "LogNum";

            if (tpoGeom.Equals("Via", StringComparison.OrdinalIgnoreCase))
            {
                ddlTpoLocal.SelectedValue = "0";
                divVia.Visible = true;
                divCruzamento.Visible = false;

            }
            else if (tpoGeom.Equals("Cruzamento", StringComparison.OrdinalIgnoreCase))
            {
                ddlTpoLocal.SelectedValue = "1";
                divVia.Visible = false;
                divCruzamento.Visible = true;
            }
            else if (tpoGeom.Equals("LatLong", StringComparison.OrdinalIgnoreCase))
            {
                // Mantém a tela coerente para localização por coordenada.
                ddlTpoLocal.SelectedValue = "-1";
                divVia.Visible = false;
                divCruzamento.Visible = false;
                hdfSelecao.Value = "LatLong";
            }
            else if (!string.IsNullOrWhiteSpace(Info.CodLog2))
            {
                ddlTpoLocal.SelectedValue = "1";
                divVia.Visible = false;
                divCruzamento.Visible = true;
            }
            else
            {
                // Se não tem cruzamento, assume Via mesmo sem número.
                ddlTpoLocal.SelectedValue = "0";
                divVia.Visible = true;
                divCruzamento.Visible = false;
            }

            if (Info.Latitude == "")
            {
                txtLatitude.Text = "-23,";
            }
            else
            {
                txtLatitude.Text = Info.Latitude;
            }

            if (Info.Longitude == "")
            {
                txtLongitude.Text = "-46,";
            }
            else
            {
                txtLongitude.Text = Info.Longitude;
            }

            // Bloco de serviço
            ddlTpoServico.SelectedIndex = ddlTpoServico.Items.IndexOf(ddlTpoServico.Items.FindByText(Info.TpoServico));
            ddlExecMOPCTDA.SelectedValue = Info.IndMOPCTDA;
            // Seleciona os itens salvos do chkDscServico
            DataTable dt = new HorizontalDAL().SelecionarServicosOS(numID);
            if (dt.Rows.Count > 0)
            {
                ServicosSelecionados = dt.AsEnumerable()
                        .Select(row => row.Field<string>("DSC_NOME"))
                        .ToList();
                foreach (ListItem item in chkDscServico.Items)
                {
                    if (ServicosSelecionados.Contains(item.Text.Trim()))
                    {
                        item.Selected = true;

                        chkExecutadoCTDA.Items.Add(new ListItem(item.Text.Trim(), item.Value));
                    }
                }
            }

            txtMedicaoMOP.Text = Info.NumMedicaoMOP;
            ddlMOP_CTDA.SelectedIndex = ddlMOP_CTDA.Items.IndexOf(ddlMOP_CTDA.Items.FindByText(Info.TpoExecServico));
            ddlExecMOPCTDA.SelectedValue = Info.IndMOPCTDA;
            if (ddlMOP_CTDA.SelectedItem.Text == "CTDA")
            {
                txtRefOSCTDA.Text = Info.ReferenciaOSCTDA;
                txtMedicaoCTDA.Text = Info.NumMedicaoCTDA;
            }
            txtDtaInicioServ.Text = Info.DtaInicioServ;
            txtHrInicioServ.Text = Info.DscHrInicioServ;
            txtDtaTerminoServ.Text = Info.DtaTerminoServ;
            txtHrTerminoServ.Text = Info.DtaHrTerminoServ;

            RegistrarEstadoExecutadoCTDAInicial(MontarEstadoExecutadoCTDAInicial(Info));
        }
        protected void Redirecionar_Click(object sender, EventArgs e)
        {
            // Redireciona para as páginas de tabela auxiliar e relatórios
            Button btn = (Button)sender;

            switch (btn.ID)
            {
                case "btnTabelasAuxiliares":
                    Response.Redirect("~/AreaRestrita/Transito/Sinalizacao/Horizontal/GerenciarTabelasAuxiliares.aspx");
                    break;
                case "btnRelatorios":
                    Response.Redirect("~/AreaRestrita/Transito/Sinalizacao/Horizontal/RelatorioHorizontal.aspx");
                    break;
            }
        }
        protected void BotaoVoltar_Click(object sender, EventArgs e)
        {
            if (divListar.Visible)
            {
                Response.Redirect("~/AreaRestrita/Transito/Sinalizacao/Horizontal/MenuHorizontal.aspx");
            }
            else if (divEditar.Visible)
            {
                btnSairOs_Click(this, EventArgs.Empty);
            }
        }
        protected void btnAdicionar_Click(object sender, EventArgs e)
        {
            hdnTipo.Value = "Adicionar";
            divListar.Visible = false;
            divEditar.Visible = true;
            divAbas.Visible = true;
            divLocalizacao.Visible = true;
            btnVerMapa.Visible = true;
            btnSwalMapa.Visible = true;
            btnVerMapa.Text = "Ok";
            txtLatitude.Text = "-23,";
            txtLongitude.Text = "-46,";
            lblTitulo.Text = "Adicionar Ordem de Serviço";
            divOsComplementar.Visible = false;
            LimparCampos();
            txtNumOS.Text = string.Empty;

            hdnEmailUsuarioAtual.Value = SessaoUsuario.LoginUsuario.Split(' ')[0].ToString();

            hdnModoEdicao.Value = "1";
            AbrirTela("ADM", true);
        }
        protected void btnTabelaDados1_Click(object sender, EventArgs e)
        {
            if (hfAcao1.Value == "excluir")
            {
                if (hdnModoEdicao.Value != "0")
                {
                    ScriptManager.RegisterStartupScript(this, GetType(), "swalConfirm", "swalConfirm();", true);
                }
                else
                {
                    ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                           "Swal.fire('Atenção!', 'Não é possível deletar este registro pois ele está sendo editado por outro usuário', 'warning');", true);
                }
            }
            else
            {
                ScriptManager.RegisterStartupScript(this, GetType(), "esconderLoading", "esconderLoading();", true);
                LimparCampos();
                txtNumOS.Text = string.Empty;
                txtNumOS.Enabled = true;
                divListar.Visible = false;
                divEditar.Visible = true;
                divAbas.Visible = true;

                divLocalizacao.Visible = true;
                txtID.Text = hfIdRegistro1.Value;
                string txtTipo = hfAcao1.Value;
                // Pega o usuário logado para verificar se ele pode editar ou não
                string EmailLogado = SessaoUsuario.LoginUsuario;
                hdnEmailUsuarioAtual.Value = EmailLogado.Split(' ')[0].ToString();
                PreencherDados(txtID.Text, hdnEmailUsuarioAtual.Value);

                if (edicaoDisponivel)
                {
                    AbrirFecharCampos(true);
                    hdnModoEdicao.Value = "1";
                    btnAdicionarComplementar.Visible = true;
                }
                else
                {
                    AbrirFecharCampos(false);
                    hdnModoEdicao.Value = "0";
                    btnAdicionarComplementar.Visible = false;

                    ClientScript.RegisterClientScriptBlock(GetType(), "alert", "Swal.fire('Aviso!', 'Este registro está sendo editado por outro usuário. O modo somente leitura foi ativado.', 'warning');", true);
                }

                switch (txtTipo)
                {
                    case "editar":
                        divOsComplementar.Visible = true;
                        lblTitulo.Text = "Atualizar ordem de serviço";
                        hdnTipo.Value = "Atualizar";

                        // Vem com a edição aberta na tela de serviço
                        AbrirTela("SERVICO", true);

                        txtNumOS.Enabled = false;
                        txtDtaCriacao.Enabled = false;
                        txtPeriodo.Enabled = false;
                        txtDscDocumento.Enabled = false;
                        ddlRespOS.Enabled = false;
                        ddlRespGER.Enabled = false;
                        ddlProcedencia.Enabled = false;
                        txtDscProcedencia.Enabled = false;

                        ScriptManager.RegisterStartupScript(this, GetType(), "esconderLoading", "esconderLoading();", true);
                        break;
                    case "materiais":
                        lblTitulo.Text = "Gerenciar materiais";
                        divListar.Visible = false;
                        divEditar.Visible = true;
                        divAbas.Visible = false;

                        CarregarMateriais(txtID.Text);
                        AbrirTela("MAT", true);
                        break;
                }

                hdnContadorMudancas.Value = "";
            }

        }
        protected void MsgInformativo_Click(object sender, ImageClickEventArgs e)
        {
            ImageButton Botao = (ImageButton)sender;

            if (Botao.ID == "MsgInformativa1")
            {
                ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                    "Swal.fire('Atenção!', 'Caso não tenha altura numérica final, preencher com o mesmo número da inicial.', 'warning');", true);
            }
        }
        public void descerpag(int n)
        {
            ScriptManager.RegisterStartupScript(this, GetType(), "scrollDown", $"window.scrollBy(0,{n});", true);
        }
        private void LimparCampos()
        {

            //// TextBox ///////////////////////////
            var camposParaLimpar = new List<TextBox>
            {
                txtDtaCriacao, txtPeriodo, txtNomLog1, txtCodLog1, txtNumLogInicio, txtNumLogFim, txtNomLog2, txtCodLog2,
                txtSetor, txtDscProcedencia, txtDscDocumento, txtMedicaoMOP, txtRefOSCTDA, txtMedicaoCTDA, txtDtaInicioServ,
                txtHrInicioServ, txtDtaTerminoServ, txtHrTerminoServ, txtNomLogAdicional, txtTodosLogOS, txtBairrosAdicional
            };

            foreach (var txt in camposParaLimpar)
            {
                txt.Text = string.Empty;
            }


            //// DropDowns ///////////////////////////
            var ddlsParaLimpar = new List<DropDownList>
            {
                ddlTpoLocal, ddlBairro, ddlRespOS, ddlRespGER, ddlTpoServico, ddlProcedencia, ddlMOP_CTDA, ddlBairroAdicional, ddlExecMOPCTDA

            };

            foreach (var ddl in ddlsParaLimpar)
            {
                ddl.SelectedIndex = -1;
            }


            //// Itens Adicionais ///////////////////////////
            foreach (ListItem item in chkDscServico.Items)
            {
                item.Selected = false;
            }
            chkExecutadoCTDA.Items.Clear();

            txtLatitude.Text = "-23,";
            txtLongitude.Text = "-46,";

            // Habilitar todos os campos
            AbrirFecharCampos(true);

            divVia.Visible = false;
            divCruzamento.Visible = false;
        }
        private bool Valida()
        {
            Validacao validador = new Validacao();
            List<string> mensagensErroTotal = new List<string>();
            List<string> mensagensErroLocal = new List<string>();
            List<string> mensagensErroAdm = new List<string>();
            List<string> mensagensErroServico = new List<string>();
            List<string> camposErro = new List<string>();
            bool valido = false;

            int numero;
            string textoOS = txtNumOS.Text;

            //A validação vai somando as mensagens para no final aparecer tudo dentro de uma vez dentro da popup

            //ADM
            if (hdnTipo.Value == "Atualizar")
            {
                if (!validador.ValidaTXT(this, txtID))
                {
                    mensagensErroAdm.Add("- A identificação do registro (ID) deve ser informada");
                    camposErro.Add("txtID");
                }
            }
            if (!validador.ValidaTXT(this, txtNumOS))
            {
                mensagensErroAdm.Add("- O número da OS deve ser informado.");
                camposErro.Add("txtNumOS");
            }
            if (string.IsNullOrEmpty(textoOS) || textoOS.Length <= 1 || !textoOS.StartsWith("H") || !int.TryParse(textoOS.Substring(1), out numero) && string.IsNullOrEmpty(hdnIdComplementar.Value))
            {
                mensagensErroAdm.Add("- O número da OS deve seguir o padrão: (H123)");
                camposErro.Add("txtNumOS");
            }

            if (!validador.ValidaDDL(this, ddlRespOS))
            {
                mensagensErroAdm.Add("- O responsável pela OS deve ser selecionado.");
                camposErro.Add("ddlRespOS");
            }
            if (!validador.ValidaDDL(this, ddlRespGER))
            {
                mensagensErroAdm.Add("- O responsável Geral deve ser selecionado.");
                camposErro.Add("ddlRespGER");
            }

            if (!validador.ValidaTXT(this, txtPeriodo))
            {
                mensagensErroAdm.Add("- O período deve ser informado.");
                camposErro.Add("txtPeriodo");
            }

            if (!validador.ValidaDDL(this, ddlProcedencia))
            {
                mensagensErroAdm.Add("- A procedência deve ser selecionada.");
                camposErro.Add("ddlProcedencia");
            }
            if (!validador.ValidaTXT(this, txtDscProcedencia))
            {
                mensagensErroAdm.Add("- A descrição da Procedência deve ser informada. <br />");
                camposErro.Add("txtDscProcedencia");
            }


            if (mensagensErroAdm.Count > 0)
            {
                mensagensErroAdm.Insert(0, "<div style='font-weight: bold; color:red;'>--  ADMINISTRAÇÃO  --</div>");
            }
            else
            {
                valido = true;
            }

            //SERVICO
            if (!validador.ValidaTXT(this, txtDtaInicioServ))
            {
                mensagensErroServico.Add("- A data de Início serviço deve ser informada.");
                camposErro.Add("txtDtaInicioServ");
            }
            if (!validador.ValidaTXT(this, txtHrInicioServ))
            {
                mensagensErroServico.Add("- A hora de Início serviço deve ser informada.");
                camposErro.Add("txtHrInicioServ");
            }
            if (!validador.ValidaDDL(this, ddlTpoServico))
            {
                mensagensErroServico.Add("- O tipo de Serviço deve ser selecionado.");
                camposErro.Add("ddlTpoServico");
            }

            if (!ValidarPeriodoServico(out List<string> mensagensErroData, out List<string> camposErroData))
            {
                mensagensErroServico.AddRange(mensagensErroData);
                camposErro.AddRange(camposErroData);
            }

            // variável para verificar se existe alguma opção selecionada no campo chkDscServico
            bool existeSelecao = chkDscServico.Items.Cast<ListItem>().Any(item => item.Selected);
            if (!existeSelecao)
            {
                mensagensErroServico.Add("- Pelo menos uma opção de Descrição do Serviço deve ser selecionada.");
                camposErro.Add("chkDscServico");
            }

            if (!validador.ValidaDDL(this, ddlMOP_CTDA))
            {
                mensagensErroServico.Add("- A mão de obra deve ser selecionada.");
                camposErro.Add("ddlMOP_CTDA");
            }
            if (!validador.ValidaDDL(this, ddlExecMOPCTDA))
            {
                mensagensErroServico.Add("- O executor deve ser selecionado.");
                camposErro.Add("ddlExecMOPCTDA");
            }


            if (mensagensErroServico.Count > 0)
            {
                mensagensErroServico.Insert(0, "<div style='font-weight: bold; color:red;'>--  SERVIÇO  --</div>");
            }
            else
            {
                valido = true;
            }

            //LOCALIZACAO
            if (ValidaLocalizacao())
            {
                valido = true;
            }
            else
            {
                mensagensErroLocal.Add("<div style='font-weight: bold; color:red;'>--  LOCALIZAÇÃO  --</div>");
                mensagensErroLocal.Add("- Adicione uma localização. <br />");
            }

            if (mensagensErroServico.Count > 0 || mensagensErroAdm.Count > 0 || mensagensErroLocal.Count > 0)
            {
                mensagensErroTotal.AddRange(mensagensErroAdm);
                mensagensErroTotal.AddRange(mensagensErroLocal);
                mensagensErroTotal.AddRange(mensagensErroServico);
                hdnCamposInvalidos.Value = new System.Web.Script.Serialization.JavaScriptSerializer().Serialize(camposErro);
                validador.DisparaMensagemErro(this, mensagensErroTotal, camposErro);
                valido = false;
            }

            return valido;
        }

        private bool ValidarPeriodoServico(out List<string> mensagensErroData, out List<string> camposErroData)
        {
            mensagensErroData = new List<string>();
            camposErroData = new List<string>();
            DateTime dtaInicio = DateTime.Now;
            DateTime dtaTermino = DateTime.Now;
            TimeSpan hrInicio = new TimeSpan();
            TimeSpan hrTermino = new TimeSpan();

            if (!string.IsNullOrEmpty(txtDtaInicioServ.Text) && !DateTime.TryParse(txtDtaInicioServ.Text, out dtaInicio))
            {
                mensagensErroData.Add("Informe uma data de início válida.");
                camposErroData.Add("txtDtaInicioServ");
            }

            if (!string.IsNullOrEmpty(txtDtaTerminoServ.Text) && !DateTime.TryParse(txtDtaTerminoServ.Text, out dtaTermino))
            {
                mensagensErroData.Add("Informe uma data de término válida.");
                camposErroData.Add("txtDtaTerminoServ");
            }

            if (!string.IsNullOrEmpty(txtHrInicioServ.Text) && !TimeSpan.TryParse(txtHrInicioServ.Text, out hrInicio))
            {
                mensagensErroData.Add("Informe uma hora de início válida.");
                camposErroData.Add("txtHrInicioServ");
            }

            if (!string.IsNullOrEmpty(txtHrTerminoServ.Text) && !TimeSpan.TryParse(txtHrTerminoServ.Text, out hrTermino))
            {
                mensagensErroData.Add("Informe uma hora de término válida.");
                camposErroData.Add("txtHrTerminoServ");
            }

            // Se houve erro de conversão, não continua
            if (mensagensErroData.Count > 0)
            {
                return false;
            }

            DateTime inicioCompleto = DateTime.Now;
            DateTime terminoCompleto = DateTime.Now;

            if (!string.IsNullOrEmpty(txtHrTerminoServ.Text))
            {
                inicioCompleto = dtaInicio.Date + hrInicio;
                terminoCompleto = dtaTermino.Date + hrTermino;
            }
            else
            {
                inicioCompleto = dtaInicio.Date;
                terminoCompleto = dtaTermino.Date;
            }


            if (terminoCompleto < inicioCompleto)
            {
                mensagensErroData.Add("A data/hora de término deve ser posterior à data/hora de início.");
                camposErroData.Add("txtDtaTerminoServ");
                camposErroData.Add("txtHrTerminoServ");

                return false;
            }

            return true;
        }
        protected void btnExcluir_Click(object sender, EventArgs e)
        {
            if (hdnIdComplementar.Value == "")
            {
                new HorizontalDAL().Excluir(hfIdRegistro1.Value);
                lblTitulo.Text = "Gerenciar ordens de serviço";
                divListar.Visible = true;
                divEditar.Visible = false;
                divAbas.Visible = false;
                divMapa.Visible = false;
                CarregarGrid();
                CarregarCombo();
            }
            else
            {
                new HorizontalDAL().Excluir(hdnIdComplementar.Value);
                hdnTipo.Value = "editar";
                LimparCampos();
                PreencherDados(txtID.Text);
                divListar.Visible = false;
                divEditar.Visible = true;
                divAbas.Visible = false;
                divMapa.Visible = false;
                lblTitulo.Text = "Atualizar ordem de serviço";
            }

            RecarregarSemPostBack("excluído");
            btnConfirmar.Visible = false;
            ScriptManager.RegisterStartupScript(this, GetType(), "esconderLoading", "esconderLoading();", true);
        }
        protected void ConteudoAlterado(object sender, EventArgs e)
        {
            // Muda o contador de mudanças geral

            // Todos os campos tem a propriedade "OnChange", que mesmo sem postback próprio, executam este método 
            int contagem = Convert.ToInt32(hdnContadorMudancas.Value == "" ? "0" : hdnContadorMudancas.Value);
            int contagemFinal = contagem + 1;
            hdnContadorMudancas.Value = contagemFinal.ToString();
        }
        public void btnSalvar_Click(object sender = null, EventArgs e = null)
        {
            Formatacao formatacao = new Formatacao();
            HorizontalInfo Info = new HorizontalInfo();
            Validacao validador = new Validacao();

            if (!Valida())
            {
                return;
            }

            // -------------------------------------------------------------------------
            // Identificação / Administração
            // -------------------------------------------------------------------------
            Info.Id = txtID.Text;
            Info.NumOS = txtNumOS.Text.Trim();
            Info.Periodo = txtPeriodo.Text.Trim();
            Info.DtaCriacao = txtDtaCriacao.Text.Trim();
            Info.Ano = string.IsNullOrWhiteSpace(txtDtaCriacao.Text)
                ? DateTime.Now.Year.ToString()
                : Convert.ToDateTime(txtDtaCriacao.Text).Year.ToString();

            Info.ResponsavelOS = ddlRespOS.SelectedValue;
            Info.ResponsavelGER = ddlRespGER.SelectedValue;
            Info.IndProcedencia = ddlProcedencia.SelectedValue;
            Info.DscProcedencia = txtDscProcedencia.Text.Trim();
            Info.DscDocumento = txtDscDocumento.Text.Trim();

            // -------------------------------------------------------------------------
            // Localização
            // -------------------------------------------------------------------------
            Info.CodLog1 = txtCodLog1.Text.Trim();
            Info.NomLog1 = txtNomLog1.Text.Trim();
            Info.CodBairro = ddlBairro.SelectedValue;
            Info.CodSetor = txtSetor.Text.Trim();

            // Complementares de localização
            Info.NomLogComp = txtTodosLogOS.Text.Trim();
            Info.CodLogComp = txtTodosCodLogOS.Text.Trim();
            Info.NomBairroComp = txtBairrosAdicional.Text.Trim();
            Info.CodBairroComp = txtTodosCodBairros.Text.Trim();

            // Coordenadas
            Info.Latitude = formatacao.FormataCoordenadas(txtLatitude.Text);
            Info.Longitude = formatacao.FormataCoordenadas(txtLongitude.Text);
            latitude = Info.Latitude;
            longitude = Info.Longitude;

            // Tipo de geometria/localização
            Info.TpoGeometria = string.Empty;

            if (hdfSelecao.Value == "LatLong")
            {
                Info.TpoGeometria = "LatLong";

                // Em LatLong, mantemos o logradouro/bairro obrigatório já preenchido,
                // mas não forçamos número nem cruzamento.
                Info.NumLogInicio = string.Empty;
                Info.NumLogFim = string.Empty;
                Info.CodLog2 = string.Empty;
                Info.NomLog2 = string.Empty;
            }
            else if (hdfSelecao.Value == "LogNum")
            {
                Info.TpoGeometria = ddlTpoLocal.SelectedItem.Text;

                if (Info.TpoGeometria == "Via")
                {
                    Info.NumLogInicio = txtNumLogInicio.Text.Trim();
                    Info.NumLogFim = txtNumLogFim.Text.Trim();
                    Info.CodLog2 = string.Empty;
                    Info.NomLog2 = string.Empty;
                }
                else
                {
                    Info.NumLogInicio = string.Empty;
                    Info.NumLogFim = string.Empty;
                    Info.CodLog2 = txtCodLog2.Text.Trim();
                    Info.NomLog2 = txtNomLog2.Text.Trim();
                }
            }

            // Endereço que será gravado no DSC_ENDERECO.
            // Obrigatório no INSERT conforme a regra de localização.
            if (!string.IsNullOrWhiteSpace(Info.NomLog1) && !string.IsNullOrWhiteSpace(Info.NomLog2))
            {
                Info.Endereco = Info.NomLog1 + " x " + Info.NomLog2;
            }
            else if (!string.IsNullOrWhiteSpace(Info.NomLog1) && !string.IsNullOrWhiteSpace(Info.NumLogInicio))
            {
                Info.Endereco = Info.NomLog1 + ", " + Info.NumLogInicio;
            }
            else
            {
                Info.Endereco = Info.NomLog1;
            }

            // -------------------------------------------------------------------------
            // Serviço
            // -------------------------------------------------------------------------
            Info.TpoServico = ddlTpoServico.SelectedItem.Text == "Selecione"
                ? string.Empty
                : ddlTpoServico.SelectedItem.Text;

            Info.TpoExecServico = ddlMOP_CTDA.SelectedItem.Text == "Selecione"
                ? string.Empty
                : ddlMOP_CTDA.SelectedItem.Text;

            Info.IndMOPCTDA = ddlExecMOPCTDA.SelectedValue;
            Info.NumMedicaoMOP = txtMedicaoMOP.Text.Trim();
            Info.ReferenciaOSCTDA = txtRefOSCTDA.Text.Trim();
            Info.NumMedicaoCTDA = txtMedicaoCTDA.Text.Trim();
            
            Info.DtaInicioServ = txtDtaInicioServ.Text.Trim();
            Info.DtaTerminoServ = txtDtaTerminoServ.Text.Trim();
            Info.DscHrInicioServ = txtHrInicioServ.Text.Trim();
            Info.DtaHrTerminoServ = txtHrTerminoServ.Text.Trim();

            // -------------------------------------------------------------------------
            // O.S. complementar
            // -------------------------------------------------------------------------
            if (!string.IsNullOrEmpty(txtNumComplementar.Text))
            {
                Info.NumOsComp = txtNumComplementar.Text.Trim();
            }


            //Email Usuario Logado responsável pela edição
            if (string.IsNullOrEmpty(hdnEmailUsuarioAtual.Value))
            {
                hdnEmailUsuarioAtual.Value = SessaoUsuario.LoginUsuario.Split(' ')[0].ToString();
            }
            Info.EmailUsuarioEdicao = hdnEmailUsuarioAtual.Value;


            // Guardar o ID antes de limpar tela/trava.
            string idParaLimparTrava = txtID.Text;
            string resultadoGeometria = "";
            string jsonResultado = "";
            //bool abrirTelaAdm = false;

            switch (hdnTipo.Value)
            {
                case "Adicionar":
                    Info.TpoConteudo = 0;
                    txtID.Text = new HorizontalDAL().Incluir(Info, out resultadoGeometria, out jsonResultado);
                    Info.Id = txtID.Text;
                    if (string.IsNullOrEmpty(txtID.Text))
                    {
                        ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                        $"console.log('Erro Ao Salvar Item: {jsonResultado}; sem ID, Erro: {resultadoGeometria}');", true);
                        return;
                    }
                    
                    idParaLimparTrava = txtID.Text;
                    hdnContadorMudancas.Value = "0";
                    hdnTipo.Value = "Atualizar";
                    break;

                case "Atualizar":
                    new HorizontalDAL().Alterar(Info, out resultadoGeometria);
                    idParaLimparTrava = Info.Id;
                    hdnContadorMudancas.Value = "0";
                    break;

                case "EditarComplementar":
                    Info.TpoConteudo = 1;
                    Info.Id = hdnIdComplementar.Value;
                    new HorizontalDAL().Alterar(Info, out resultadoGeometria);
                    idParaLimparTrava = Info.Id;
                    hdnContadorMudancas.Value = "0";
                    break;
            }

            if (!string.IsNullOrEmpty(resultadoGeometria))
            {
                ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                    $"swalPadrao('Atenção!', '{resultadoGeometria}', 'error');", true);

                AbrirTela("LOCAL", string.IsNullOrEmpty(hdnIdComplementar.Value) ? true : false);
                return;
            }

            // Materiais precisam ser salvos depois do INSERT/UPDATE, pois dependem do ID da OS.
            SalvarMateriais();
            List<int> idsServico = chkDscServico.Items
                    .Cast<ListItem>()
                    .Where(i => i.Selected)
                    .Select(i => Convert.ToInt32(i.Value.Trim())).ToList();

            var resultado = SalvarDescricaoServico(idsServico);
            if (!string.IsNullOrEmpty(resultado))
            {
                string msg = resultado
                    .Replace("\\", "\\\\")
                    .Replace("'", "\\'")
                    .Replace("\r", "")
                    .Replace("\n", "\\n");

                ClientScript.RegisterClientScriptBlock(
                    GetType(),
                    "alert",
                    $"console.log('{msg}');",
                    true);
                return;
            }

            lblTitulo.Text = "Gerenciar ordens de serviço";
            CarregarGrid();

            if (!string.IsNullOrWhiteSpace(idParaLimparTrava))
            {
                new HorizontalDAL().LimparTrava(idParaLimparTrava);
            }

            ScriptManager.RegisterStartupScript(this, GetType(), @"tratarPerdaDeLock", "clearInterval(intervaloHeartbeat);", true);

            LimparCampos();
            txtID.Text = string.Empty;

            divListar.Visible = true;
            divEditar.Visible = false;
            divAbas.Visible = false;

            RecarregarSemPostBack("salvo");
            LocalizacaoTemp = new HorizontalInfo();

            ScriptManager.RegisterStartupScript(this, GetType(), "esconderLoading", "esconderLoading();", true);
        }
        protected void btnDivCampos_Click(object sender, EventArgs e)
        {
            // Realiza a troca de tela e salva se for o caso
            Button btn = (Button)sender;

            switch (btn.Text)
            {
                case "Administrativo":
                    // Se estiver editando
                    ConfigurarAba(divCamposAdm, btnDivAdm, "ADM");
                    break;

                case "Localização":
                    ConfigurarAba(divLocalizacao, btnDivLocal, "LOCAL");
                    break;

                case "Serviço":
                    ConfigurarAba(divDscServico, btnDivServico, "SERVICO");
                    break;

                case "Materiais":
                    ConfigurarAba(divMateriais, btnDivMateriais, "MAT");
                    if (hdnIdComplementar.Value != "")
                        CarregarMateriais(hdnIdComplementar.Value);
                    else
                        CarregarMateriais(txtID.Text);
                    break;
            }
            divMapa.Visible = false;
            ScriptManager.RegisterStartupScript(this, GetType(), "esconderLoading", "esconderLoading();", true);
        }
        private void ConfigurarAba(Control divAtiva, WebControl btnAtivo, string codigoTela)
        {
            // 1. Reseta tudo para o estado padrão (escondido/inativo)
            divCamposAdm.Visible = false;
            divLocalizacao.Visible = false;
            divDscServico.Visible = false;
            divMateriais.Visible = false;

            btnDivAdm.CssClass = "btnCampos";
            btnDivLocal.CssClass = "btnCampos";
            btnDivServico.CssClass = "btnCampos";
            btnDivMateriais.CssClass = "btnCampos";

            // 2. Ativa apenas os elementos específicos solicitados
            divAtiva.Visible = true;
            btnAtivo.CssClass = "btnCampos-ativo";

            // 3. Salva os dados caso não seja a aba de materiais (o dados são salvos de outra forma)
            int contagem = Convert.ToInt32(hdnContadorMudancas.Value == "" ? "0" : hdnContadorMudancas.Value);

            // 4. Atualiza o estado da tela
            hdnTelaAtual.Value = codigoTela;

            ScriptManager.RegisterStartupScript(this, GetType(), "esconderLoading", "esconderLoading();", true);
            ScriptManager.RegisterStartupScript(this, GetType(), "destacarCampos", "destacarCampos('" + hdnCamposInvalidos.Value + "');", true);

        }
        private void AbrirTela(string pCodTela, bool pBtnAdmAtivo)
        {
            // Abre o registro em alguma tela específica
            hdnTelaAtual.Value = pCodTela;

            switch (pCodTela)
            {
                case "ADM":
                    btnDivAdm.CssClass = "btnCampos-ativo";
                    btnDivAdm.Visible = pBtnAdmAtivo;
                    btnDivLocal.CssClass = "btnCampos";
                    btnDivServico.CssClass = "btnCampos";
                    btnDivMateriais.CssClass = "btnCampos";
                    divCamposAdm.Visible = true;
                    divLocalizacao.Visible = false;
                    divDscServico.Visible = false;
                    divMateriais.Visible = false;
                    break;
                case "LOCAL":
                    btnDivAdm.CssClass = "btnCampos";
                    btnDivAdm.Visible = pBtnAdmAtivo;
                    btnDivLocal.CssClass = "btnCampos-ativo";
                    btnDivServico.CssClass = "btnCampos";
                    btnDivMateriais.CssClass = "btnCampos";
                    divCamposAdm.Visible = false;
                    divLocalizacao.Visible = true;
                    divDscServico.Visible = false;
                    divMateriais.Visible = false;
                    break;
                case "SERVICO":
                    btnDivAdm.CssClass = "btnCampos";
                    btnDivAdm.Visible = pBtnAdmAtivo;
                    btnDivLocal.CssClass = "btnCampos";
                    btnDivServico.CssClass = "btnCampos-ativo";
                    btnDivMateriais.CssClass = "btnCampos";
                    divCamposAdm.Visible = false;
                    divLocalizacao.Visible = false;
                    divDscServico.Visible = true;
                    divMateriais.Visible = false;
                    break;
                case "MAT":
                    btnDivAdm.CssClass = "btnCampos";
                    btnDivAdm.Visible = pBtnAdmAtivo;
                    btnDivLocal.CssClass = "btnCampos";
                    btnDivServico.CssClass = "btnCampos";
                    btnDivMateriais.CssClass = "btnCampos-ativo";
                    divCamposAdm.Visible = false;
                    divLocalizacao.Visible = false;
                    divDscServico.Visible = false;
                    divMateriais.Visible = true;
                    break;
            }

        }
        private void AbrirFecharCampos(bool pValor)
        {
            // Bloco de administração
            txtNumOS.Enabled = pValor;
            txtDtaCriacao.Enabled = pValor;
            txtPeriodo.Enabled = pValor;
            ddlRespOS.Enabled = pValor;
            ddlRespGER.Enabled = pValor;
            ddlProcedencia.Enabled = pValor;
            txtDscProcedencia.Enabled = pValor;
            txtDscDocumento.Enabled = pValor;
            // Bloco de localização
            ddlTpoLocal.Enabled = pValor;
            txtNomLog1.Enabled = pValor;
            txtNumLogInicio.Enabled = pValor;
            txtNumLogFim.Enabled = pValor;
            txtNomLog2.Enabled = pValor;
            ddlBairro.Enabled = pValor;
            txtLatitude.Enabled = pValor;
            txtLongitude.Enabled = pValor;
            // Bloco de serviço
            ddlTpoServico.Enabled = pValor;
            chkDscServico.Enabled = pValor;
            chkExecutadoCTDA.Enabled = pValor;
            ddlMOP_CTDA.Enabled = pValor;
            txtMedicaoMOP.Enabled = pValor;
            txtRefOSCTDA.Enabled = pValor;
            txtMedicaoCTDA.Enabled = pValor;
            txtDtaInicioServ.Enabled = pValor;
            txtHrInicioServ.Enabled = pValor;
            txtDtaTerminoServ.Enabled = pValor;
            txtHrTerminoServ.Enabled = pValor;
            ddlExecMOPCTDA.Enabled = pValor;
            // Bloco de materiais
            btnInserirMateriais.Enabled = pValor;
        }

        [WebMethod]
        public static bool RenovarHeartbeat(int idRegistro, string emailUsuario)
        {
            // Variável para tratar casos de falha do heartbeat
            bool sucesso = false;

            try
            {
                // Renova a trava
                string retorno = new HorizontalDAL().RenovarTrava(idRegistro, emailUsuario);

                // Verifica se retornou 1 (Sucesso)
                int resultado = Convert.ToInt32(retorno);
                sucesso = (resultado == 1);
            }
            catch (Exception)
            {
                sucesso = false;
            }


            return sucesso;
        }

        //// Blocos

        #region bloco de administração
        private void CarregarComplementar(string numOS)
        {
            DataTable dt = new HorizontalDAL().ListarComplementar(numOS);

            if (dt.Rows.Count > 0)
            {
                rpComplementar.DataSource = dt;
                rpComplementar.DataBind();
                if (dt.Rows.Count >= 4)
                {
                    btnAvancarCarta.Visible = true;
                    btnVoltarCarta.Visible = true;
                }
            }
            else
            {
                rpComplementar.DataSource = null;
                rpComplementar.DataBind();
            }
        }
        protected void btnAdicionarComplementar_Click(object sender, EventArgs e)
        {
            divListar.Visible = false;
            divEditar.Visible = true;
            divAbas.Visible = true;
            divOsComplementar.Visible = false;
            hdnTipo.Value = "EditarComplementar";

            if (!txtNumComplementar.Text.Contains(txtNumOS.Text))
            {
                ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                "swalPadrao('Atenção!', 'O nome da O.S. complementar deve incluir o nome da O.S. original.', 'warning');", true);
                return;
            }

            if (string.IsNullOrEmpty(hdnEmailUsuarioAtual.Value))
            {
                hdnEmailUsuarioAtual.Value = SessaoUsuario.LoginUsuario.Split(' ')[0].ToString();
            }

            HorizontalInfo InfoComp = new HorizontalInfo();

            InfoComp.Id = txtID.Text;
            InfoComp.ResponsavelOS = ddlRespOS.SelectedValue;
            InfoComp.ResponsavelGER = ddlRespGER.SelectedValue;
            InfoComp.DtaCriacao = txtDtaCriacao.Text;
            InfoComp.Periodo = txtPeriodo.Text;
            InfoComp.IndProcedencia = ddlProcedencia.SelectedValue;
            InfoComp.DscProcedencia = txtDscProcedencia.Text;
            InfoComp.DscDocumento = txtDscDocumento.Text;
            InfoComp.NumOS = txtNumComplementar.Text;

            hdnIdComplementar.Value = new HorizontalDAL().IncluirComplementar(InfoComp);

            LimparCampos();

            txtID.Text = hdnIdComplementar.Value;
            txtNumOS.Text = InfoComp.NumOS;
            ddlRespOS.SelectedValue = InfoComp.ResponsavelOS;
            ddlRespGER.SelectedValue = InfoComp.ResponsavelGER;
            txtDtaCriacao.Text = InfoComp.DtaCriacao;
            txtPeriodo.Text = InfoComp.Periodo;
            ddlProcedencia.SelectedValue = InfoComp.IndProcedencia;
            txtDscProcedencia.Text = InfoComp.DscProcedencia;
            txtDscDocumento.Text = InfoComp.DscDocumento;

            lblTitulo.Text = "Atualizar ordem de serviço complementar";
            btnSwalMapa.Visible = true;

            AbrirTela("LOCAL", false);

            ScriptManager.RegisterStartupScript(this, GetType(), @"closeModalComplementar", "closeModalComplementar();", true);
        }
        protected void btnCliqueComplementar_Command(object sender, CommandEventArgs e)
        {
            if (e.CommandArgument != null)
            {
                string combinedArgument = e.CommandArgument.ToString();
                string numComp = "";

                // Divide a string pela vírgula para obter um array de argumentos
                string[] arguments = combinedArgument.Split(',');

                if (arguments.Length == 2)
                {
                    hdnIdComplementar.Value = arguments[0];
                    hdnIdOSPrincipal.Value = txtID.Text;
                    numComp = arguments[1];

                    divListar.Visible = false;
                    divEditar.Visible = true;
                    divAbas.Visible = true;
                    divOsComplementar.Visible = false;
                    txtNumComplementar.Text = numComp;

                    // Preenche os dados da complementar
                    PreencherDados(hdnIdComplementar.Value);
                }
                //Botão de editar
                if (sender is Button)
                {
                    AbrirTela("LOCAL", false);

                    if (!divMateriais.Visible)
                    {
                        lblTitulo.Text = "Atualizar ordem de serviço complementar";
                        hdnTipo.Value = "EditarComplementar";
                    }
                    else
                    {
                        lblTitulo.Text = "Gerenciar materiais complementares";
                        txtNumOS.Text = numComp;
                        CarregarMateriais(hdnIdComplementar.Value);
                        divListar.Visible = false;
                        divEditar.Visible = false;
                        divAbas.Visible = false;
                        divMateriais.Visible = true;
                    }

                }
                //Botão de deletar
                else if (sender is ImageButton)
                {
                    if (hdnModoEdicao.Value == "1")
                    {
                        ScriptManager.RegisterStartupScript(this, GetType(), "swalConfirm", "swalConfirm();", true);
                    }
                    else
                    {
                        ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                               "Swal.fire('Atenção!', 'Não é possível excluir uma O.S. complementar enquanto a O.S. principal estiver sendo editada por outro usuário.', 'warning');", true);

                        btnSairOs_Click(this, EventArgs.Empty);
                    }
                }
            }
        }
        protected void btnModalComplementar_Click(object sender, EventArgs e)
        {
            // Preenche o campo do número da O.S. complementar com o nome da "mãe" para seguir o padrão
            txtNumComplementar.Text = txtNumOS.Text;

            // Abre o popup com o campo para digitar
            ScriptManager.RegisterStartupScript(this, GetType(), @"abrirModalComplementar", "openModalComplementar();", true);
        }
        #endregion

        #region bloco de localização
        protected void PreencherDadosAposPostBack()
        {
            RestaurarLocalizacaoTemp();
        }

        private void SalvarLocalizacaoTemp()
        {
            HorizontalInfo Info = new HorizontalInfo();

            Info.TpoGeometria = ddlTpoLocal.SelectedItem != null ? ddlTpoLocal.SelectedItem.Text : string.Empty;
            Info.NomLog1 = txtNomLog1.Text;
            Info.CodLog1 = txtCodLog1.Text;
            Info.NomLog2 = txtNomLog2.Text;
            Info.CodLog2 = txtCodLog2.Text;
            Info.NumLogInicio = txtNumLogInicio.Text;
            Info.NumLogFim = txtNumLogFim.Text;
            Info.CodBairro = ddlBairro.SelectedValue;
            Info.NomBairro = ddlBairro.SelectedItem != null ? ddlBairro.SelectedItem.Text : string.Empty;
            Info.CodSetor = txtSetor.Text;
            Info.Latitude = txtLatitude.Text;
            Info.Longitude = txtLongitude.Text;

            // Complementares da localização também fazem parte do rascunho da aba.
            Info.NomLogComp = txtTodosLogOS.Text;
            Info.CodLogComp = txtTodosCodLogOS.Text;
            Info.NomBairroComp = txtBairrosAdicional.Text;
            Info.CodBairroComp = txtTodosCodBairros.Text;

            LocalizacaoTemp = Info;
            salvouLocalizacao = true;

            divEditar.Visible = true;
            divAbas.Visible = true;
            if(!string.IsNullOrEmpty(latitude) && !string.IsNullOrEmpty(longitude))
            {
                divMapa.Visible = true;
                btnSwalMapa.Visible = true;
            }
            btnVerMapa.Visible = true;
            btnConfirmar.Visible = false;
            divLatLong.Visible = true;
        }

        private void RestaurarLocalizacaoTemp()
        {
            HorizontalInfo Info = LocalizacaoTemp;
            if (Info == null) return;

            if (!string.IsNullOrWhiteSpace(Info.TpoGeometria) && ddlTpoLocal.Items.FindByText(Info.TpoGeometria) != null)
            {
                ddlTpoLocal.SelectedValue = Info.TpoGeometria.Equals("Via", StringComparison.OrdinalIgnoreCase) ? "0" :
                                            Info.TpoGeometria.Equals("Cruzamento", StringComparison.OrdinalIgnoreCase) ? "1" : "-1";
            }

            divVia.Visible = ddlTpoLocal.SelectedValue == "0";
            divCruzamento.Visible = ddlTpoLocal.SelectedValue == "1";

            txtNomLog1.Text = Info.NomLog1;
            txtCodLog1.Text = Info.CodLog1;
            txtNomLog2.Text = Info.NomLog2;
            txtCodLog2.Text = Info.CodLog2;
            txtNumLogInicio.Text = Info.NumLogInicio;
            txtNumLogFim.Text = Info.NumLogFim;

            if (!string.IsNullOrWhiteSpace(Info.CodLog1))
            {
                if (!string.IsNullOrWhiteSpace(Info.CodLog2))
                    CarregarBairros(Info.CodLog1, Info.CodLog2);
                else
                    CarregarBairros(Info.CodLog1);
            }

            if (!string.IsNullOrWhiteSpace(Info.CodBairro) && ddlBairro.Items.FindByValue(Info.CodBairro) != null)
            {
                ddlBairro.SelectedValue = Info.CodBairro;
            }

            txtSetor.Text = Info.CodSetor;
            txtLatitude.Text = string.IsNullOrWhiteSpace(Info.Latitude) ? "-23," : Info.Latitude;
            txtLongitude.Text = string.IsNullOrWhiteSpace(Info.Longitude) ? "-46," : Info.Longitude;
            txtTodosLogOS.Text = Info.NomLogComp;
            txtTodosCodLogOS.Text = Info.CodLogComp;
            txtBairrosAdicional.Text = Info.NomBairroComp;
            txtTodosCodBairros.Text = Info.CodBairroComp;
            btnMapa_Click(null, null);
        }
        protected void ddlTpoLocal_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (ddlTpoLocal.SelectedItem.Text == "Via")
            {
                divVia.Visible = true;
                divCruzamento.Visible = false;
            }
            else if (ddlTpoLocal.SelectedItem.Text == "Cruzamento")
            {
                divCruzamento.Visible = true;
                divVia.Visible = false;
            }
            else
            {
                divVia.Visible = false;
                divCruzamento.Visible = false;
            }

            ConteudoAlterado(this, EventArgs.Empty);
            SalvarLocalizacaoTemp();
        }
        protected void btnOkMapa_Click(object sender, EventArgs e)
        {
            latitude = txtLatitude.Text;
            longitude = txtLongitude.Text;


            ScriptManager.RegisterStartupScript(this, GetType(), @"mostrarMapa", "document.getElementById('" + btnVerMapa.ClientID + @"').click();", true);

        }
        protected void btnCliqueMapa_Click(object sender, EventArgs e)
        {
            //Valida os campos antes de abrir o modal do clique no mapa
            if (ValidaLocalizacao())
            {
                ScriptManager.RegisterStartupScript(this, GetType(), @"abrirModal", "openModal();", true);
            }
        }
        // Auto-complete Logradouro
        [System.Web.Services.WebMethodAttribute(), System.Web.Script.Services.ScriptMethodAttribute()]
        public static string[] GetCompletionLogradouro(string prefixText, int count, string contextKey)
        {
            List<string> txtItems = new List<string>();
            string dbValues;
            if (prefixText.Length >= 3)
            {
                DataTable Result = new DataTable();
                DataTable dt = new ConsultaLogradourosDAL().AutoCompleteLogradouros(prefixText.ToUpper());

                foreach (DataRow row in dt.Rows)
                {
                    dbValues = row["NOM_LOG"].ToString().ToUpper() + " - " + row["COD_LOG"].ToString().ToUpper();
                    txtItems.Add(dbValues);
                }
            }
            return txtItems.ToArray();
        }
        protected void txtNomLog_TextChanged(object sender, EventArgs e)
        {
            TextBox txt = sender as TextBox;
            if (txt == null) return;

            if (txt.ID == "txtNomLog1")
            {
                string codLogAnterior = txtCodLog1.Text;
                txtCodLog1.Text = string.Empty;

                if (txtNomLog1.Text.Contains(" - "))
                {
                    string nome_log = txtNomLog1.Text;
                    int posicaoCaractere = nome_log.LastIndexOf("- ");
                    string conteudoAntes = nome_log.Substring(0, posicaoCaractere).Trim();
                    nome_log = nome_log.Substring(posicaoCaractere + 1);
                    txtCodLog1.Text = nome_log.Trim();
                    txtNomLog1.Text = conteudoAntes;

                    string[] logradouroItems = GetCompletionLogradouro(txtNomLog1.Text, 10, "contextKey");
                    if (!logradouroItems.Any(item => item.Contains(txtNomLog1.Text.ToUpper())))
                    {
                        ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                        "swalPadrao('Atenção!', 'O nome de Logradouro não existe', 'warning');", true);

                        txtNomLog1.Text = string.Empty;
                        txtCodLog1.Text = string.Empty;
                    }
                }
                else
                {
                    string[] logradouroItems = GetCompletionLogradouro(txtNomLog1.Text, 10, "contextKey");
                    if (!logradouroItems.Any(item => item.Contains(txtNomLog1.Text.ToUpper())))
                    {
                        ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                        "swalPadrao('Atenção!', 'O nome de Logradouro não existe', 'warning');", true);

                        txtNomLog1.Text = string.Empty;
                        txtCodLog1.Text = string.Empty;
                    }
                }

                // Só limpa os dados dependentes quando o logradouro principal realmente mudou.
                // Antes isso era feito sempre, causando perda de número, bairro, setor e coordenadas em postbacks.
                if (codLogAnterior != txtCodLog1.Text)
                {
                    txtSetor.Text = string.Empty;
                    ddlBairro.Items.Clear();
                    txtLatitude.Text = "-23,";
                    txtLongitude.Text = "-46,";
                    txtNumLogInicio.Text = string.Empty;
                    txtNumLogFim.Text = string.Empty;
                }

                if (ddlTpoLocal.SelectedItem != null && ddlTpoLocal.SelectedItem.Text == "Via" && txtCodLog1.Text != "")
                {
                    CarregarBairros(txtCodLog1.Text);
                }

                if (txtNumLogInicio.Text != "")
                {
                    SQL(null);
                }
            }
            else if (txt.ID == "txtNomLog2")
            {
                string codLogAnterior = txtCodLog2.Text;
                txtCodLog2.Text = string.Empty;

                if (txtNomLog2.Text.Contains(" - "))
                {
                    string nome_log = txtNomLog2.Text;
                    int posicaoCaractere = nome_log.LastIndexOf("- ");
                    string conteudoAntes = nome_log.Substring(0, posicaoCaractere).Trim();
                    nome_log = nome_log.Substring(posicaoCaractere + 1);
                    txtCodLog2.Text = nome_log.Trim();
                    txtNomLog2.Text = conteudoAntes;

                    string[] logradouroItems = GetCompletionLogradouro(txtNomLog2.Text, 10, "contextKey");
                    if (!logradouroItems.Any(item => item.Contains(txtNomLog2.Text.ToUpper())))
                    {
                        ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                        "swalPadrao('Atenção!', 'O nome de Logradouro não existe', 'warning');", true);

                        txtNomLog2.Text = string.Empty;
                        txtCodLog2.Text = string.Empty;
                    }
                }
                else
                {
                    string[] logradouroItems = GetCompletionLogradouro(txtNomLog2.Text, 10, "contextKey");
                    if (!logradouroItems.Any(item => item.Contains(txtNomLog2.Text.ToUpper())))
                    {
                        ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                        "swalPadrao('Atenção!', 'O nome de Logradouro não existe', 'warning');", true);

                        txtNomLog2.Text = string.Empty;
                        txtCodLog2.Text = string.Empty;
                    }
                }

                // Só limpa/recalcula dados dependentes quando o segundo logradouro mudou.
                if (codLogAnterior != txtCodLog2.Text)
                {
                    txtSetor.Text = string.Empty;
                    ddlBairro.Items.Clear();
                    txtLatitude.Text = "-23,";
                    txtLongitude.Text = "-46,";
                }

                if (txtCodLog2.Text != "")
                {
                    SQL(txtCodLog2.Text);
                }

                if (txtCodLog1.Text != "" && txtCodLog2.Text != "")
                {
                    CarregarBairros(txtCodLog1.Text, txtCodLog2.Text);
                }
            }
            else if (txt.ID == "txtNomLogAdicional")
            {
                // Importante: logradouro complementar não deve limpar bairro/setor/latitude/longitude
                // da localização principal.
                if (txtNomLogAdicional.Text.Contains(" - "))
                {
                    string nome_log = txtNomLogAdicional.Text;
                    int posicaoCaractere = nome_log.LastIndexOf("- ");
                    string conteudoAntes = nome_log.Substring(0, posicaoCaractere).Trim();
                    nome_log = nome_log.Substring(posicaoCaractere + 1);
                    txtCodLogAdicional.Text = nome_log.Trim();
                    txtNomLogAdicional.Text = conteudoAntes;

                    string[] logradouroItems = GetCompletionLogradouro(txtNomLogAdicional.Text, 10, "contextKey");
                    if (!logradouroItems.Any(item => item.Contains(txtNomLogAdicional.Text.ToUpper())))
                    {
                        ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                        "swalPadrao('Atenção!', 'O nome de Logradouro não existe', 'warning');", true);

                        txtNomLogAdicional.Text = string.Empty;
                        txtCodLogAdicional.Text = string.Empty;
                    }
                }
                else
                {
                    string[] logradouroItems = GetCompletionLogradouro(txtNomLogAdicional.Text, 10, "contextKey");
                    if (!logradouroItems.Any(item => item.Contains(txtNomLogAdicional.Text.ToUpper())))
                    {
                        ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                        "swalPadrao('Atenção!', 'O nome de Logradouro não existe', 'warning');", true);

                        txtNomLogAdicional.Text = string.Empty;
                        txtCodLogAdicional.Text = string.Empty;
                    }
                }
                descerpag(600);
            }

            ConteudoAlterado(this, EventArgs.Empty);
            SalvarLocalizacaoTemp();
            divMapa.Visible = false;
            ScriptManager.RegisterStartupScript(this, GetType(), "esconderLoading", "esconderLoading();", true);
        }

        protected void txtNumLogInicio_TextChanged(object sender, EventArgs e)
        {
            if (txtCodLog1.Text != "")
            {
                if (txtNumLogInicio.Text != "")
                {
                    SQL(null);
                }
            }
            ConteudoAlterado(this, EventArgs.Empty);
            SalvarLocalizacaoTemp();

            divMapa.Visible = false;
            ScriptManager.RegisterStartupScript(this, GetType(), "esconderLoading", "esconderLoading();", true);
        }
        private void CarregarBairros(string pCodLog, string pCodLog2 = null)
        {
            if (pCodLog2 == null)
            {
                DataTable dt1 = new ConsultaBairrosDAL().ComboBairrosRua(pCodLog);
                ddlBairro.DataSource = dt1;
                ddlBairro.DataBind();
                ddlBairro.Items.Insert(0, new ListItem("Selecione", ""));
            }
            else
            {
                DataTable dt1 = new ConsultaBairrosDAL().CarregaBairroCruza(pCodLog, pCodLog2);
                if (dt1.Rows.Count > 0)
                {
                    DataTable dtNovo = new DataTable();
                    dtNovo.Columns.Add("COD");
                    dtNovo.Columns.Add("DSC");

                    foreach (DataRow row in dt1.Rows)
                    {
                        DataRow newRow = dtNovo.NewRow();
                        newRow["COD"] = row["COD_BAIRRO"];
                        newRow["DSC"] = row["NOM_BAIRRO"];
                        dtNovo.Rows.Add(newRow);
                    }

                    ddlBairro.DataSource = dtNovo;
                    ddlBairro.DataBind();
                    ddlBairro.Items.Insert(0, new ListItem("Selecione", ""));
                }
            }
        }
        private void SQL(string codLog2)
        {
            if (codLog2 == null)
            {
                if (int.TryParse(txtCodLog1.Text, out int codLog) && int.TryParse(txtNumLogInicio.Text, out int numLog))
                {

                    DataTable dt = new WebServiceDAL().RetornaSQL(codLog, numLog);

                    if (dt.Rows.Count > 0)
                    {
                        ClassFiscal = dt.Rows[0]["CLASS_FISCAL"].ToString();
                    }
                    else
                    {
                        ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                        "Swal.fire('Atenção!', 'Nenhum registro encontrado.', 'warning');", true);
                    }
                }
                if (ClassFiscal.Length == 10 && ClassFiscal[2] == '.' && ClassFiscal[6] == '.')
                {
                    // Divide a classe fiscal em partes (setor, quadra e lote) e atribui aos campos de texto correspondentes
                    txtSetor.Text = ClassFiscal.Substring(0, 2).Trim();
                }
            }
            else
            {
                if (int.TryParse(txtCodLog1.Text, out int codLog) && int.TryParse(codLog2, out int codLog2Convertido))
                {
                    try
                    {
                        DataTable dtLatLong = new WebServiceDAL().RetornaLatLongCruza(codLog, codLog2Convertido);
                        if (dtLatLong.Rows.Count > 0)
                        {
                            string latitude = dtLatLong.Rows[0]["Latitude"].ToString();
                            string longitude = dtLatLong.Rows[0]["Longitude"].ToString();
                            DataTable dtSetor = new CalculoGeometriaDAL().RetornaSetorFiscal(latitude, longitude);
                            if (dtSetor.Rows.Count > 0)
                            {
                                txtSetor.Text = dtSetor.Rows[0]["COD_SETOR"].ToString();
                            }
                        }
                        else
                        {
                            txtNomLog2.Text = string.Empty;
                            txtCodLog2.Text = string.Empty;
                            ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                            "Swal.fire('Atenção!', 'Setor do cruzamento não encontrado, não é possível salvar essa localização.', 'warning');", true);

                        }
                    }
                    catch
                    {
                        txtNomLog2.Text = string.Empty;
                        txtCodLog2.Text = string.Empty;
                        ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                        "Swal.fire('Atenção!', 'Setor do cruzamento não encontrado, não é possível salvar essa localização.', 'warning');", true);
                    }
                }
            }
        }
        protected void btnMapa_Click(object sender, EventArgs e)
        {
            if (ValidaLocalizacao() && hdfSelecao.Value != "undefined")
            {
                divEditar.Visible = true;
                divAbas.Visible = true;
                divMapa.Visible = true;

                ScriptManager.RegisterStartupScript(this, GetType(), "esconderLoading", "esconderLoading();", true);
                btnVerMapa.Visible = true;
                btnSwalMapa.Visible = true;
                btnConfirmar.Visible = false;
                divLatLong.Visible = true;
                LatLong();

                SalvarLocalizacaoTemp();
            }
        }
        private bool ValidaLocalizacao()
        {
            Validacao validador = new Validacao();
            List<string> mensagensErro = new List<string>();
            List<string> camposErro = new List<string>();

            if (!validador.ValidaDDL(this, ddlTpoLocal))
            {
                mensagensErro.Add("O tipo de Local deve ser selecionado.");
                camposErro.Add("ddlTpoLocal");
            }

            if (ddlTpoLocal.SelectedItem.Text == "Via")
            {
                if (!validador.ValidaTXT(this, txtNomLog1))
                {
                    mensagensErro.Add("O nome do logradouro deve ser informado.");
                    camposErro.Add("txtNomLog1");
                }
                if (!validador.ValidaTXT(this, txtNumLogInicio))
                {
                    mensagensErro.Add("O número do logradouro deve ser informado.");
                    camposErro.Add("txtNumLogInicio");
                }
                if (!validador.ValidaTXT(this, txtCodLog1))
                {
                    mensagensErro.Add("O nome do logradouro deve ser selecionado pela lista.");
                    camposErro.Add("txtCodLog1");
                }

                string resultadoGeometria = new HorizontalDAL().ValidarLocalizacao(ddlTpoLocal.SelectedItem.Text, latitude, longitude, txtCodLog1.Text, txtNumLogInicio.Text);
                if (!string.IsNullOrEmpty(resultadoGeometria))
                {
                    ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                    $"Swal.fire('Atenção!', '{resultadoGeometria}', 'warning');", true);
                    divMapa.Visible = false;
                    return false;
                }

                string[] logradouroItems1 = GetCompletionLogradouro(txtNomLog1.Text, 10, "contextKey");
                if (!logradouroItems1.Any(item => item.Contains(txtNomLog1.Text.ToUpper())))
                {
                    ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                    "Swal.fire('Atenção!', 'Nome de Logradouro não existe', 'warning');", true);
                    divMapa.Visible = false;
                    return false;
                }

            }
            else if (ddlTpoLocal.SelectedItem.Text == "Cruzamento")
            {
                if (!validador.ValidaTXT(this, txtNomLog1))
                {
                    mensagensErro.Add("O nome do logradouro deve ser informado.");
                    camposErro.Add("txtNomLog1");
                }
                if (!validador.ValidaTXT(this, txtCodLog1))
                {
                    mensagensErro.Add("O nome do logradouro deve ser selecionado pela lista.");
                    camposErro.Add("txtCodLog1");
                }
                if (!validador.ValidaTXT(this, txtNomLog2))
                {
                    mensagensErro.Add("O nome do segundo logradouro deve ser informada.");
                    camposErro.Add("txtNomLog2");
                }
                if (!validador.ValidaTXT(this, txtCodLog2))
                {
                    mensagensErro.Add("O nome do logradouro 2 deve ser selecionado pela lista.");
                    camposErro.Add("txtCodLog2");
                }

                string resultadoGeometria = new HorizontalDAL().ValidarLocalizacao(ddlTpoLocal.SelectedItem.Text, latitude, longitude, txtCodLog1.Text, txtNumLogInicio.Text, txtCodLog2.Text);
                if (!string.IsNullOrEmpty(resultadoGeometria))
                {
                    ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                    $"Swal.fire('Atenção!', {resultadoGeometria}, 'warning');", true);
                    divMapa.Visible = false;
                    return false;
                }

                string[] logradouroItems1 = GetCompletionLogradouro(txtNomLog1.Text, 10, "contextKey");
                if (!logradouroItems1.Any(item => item.Contains(txtNomLog1.Text.ToUpper())))
                {
                    ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                    "Swal.fire('Atenção!', 'Nome de Logradouro não existe', 'warning');", true);
                    divMapa.Visible = false;
                    return false;
                }

                string[] logradouroItems2 = GetCompletionLogradouro(txtNomLog2.Text, 10, "contextKey");
                if (!logradouroItems2.Any(item => item.Contains(txtNomLog2.Text.ToUpper())))
                {
                    ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                    "Swal.fire('Atenção!', 'Segundo Logradouro não existe.', 'warning');", true);
                    divMapa.Visible = false;
                    return false;
                }
            }

            if (!validador.ValidaDDL(this, ddlBairro))
            {
                mensagensErro.Add("O bairro deve ser selecionado!");
                camposErro.Add("ddlBairro");
            }

            if ((hdfSelecao.Value == "" || hdfSelecao.Value == "undefined") && hfIdRegistro1.Value == "")
            {
                ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                    "Swal.fire('Atenção!', 'É necessário ver a localização no mapa para avançar.', 'warning');", true);
                return false;
            }

            if (mensagensErro.Count > 0)
            {
                validador.DisparaMensagemErro(this, mensagensErro, camposErro);
                return false;
            }
            else
            {
                return true;
            }
        }
        private void LatLong()
        {
            Formatacao formatacao = new Formatacao();

            string txtLatLong = hdfSelecao.Value;
            if (txtLatLong == "LogNum")
            {
                if (divVia.Visible == true && divCruzamento.Visible == false)
                {
                    if (int.TryParse(txtCodLog1.Text, out int codLog) && int.TryParse(txtNumLogInicio.Text, out int numLog))
                    {

                        DataTable dt = new WebServiceDAL().RetornaLatLongEndereco(codLog, numLog);

                        if (dt.Rows.Count > 0)
                        {
                            latitude = dt.Rows[0]["Latitude"].ToString();
                            longitude = dt.Rows[0]["Longitude"].ToString();

                            txtLatitude.Text = latitude;
                            txtLongitude.Text = longitude;
                        }
                        else
                        {
                            ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                            "Swal.fire('Atenção!', 'Nenhum registro encontrado.', 'warning');", true);
                        }
                    }
                    else
                    {
                        ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                        "Swal.fire('Atenção!', 'O endereço não foi encontrado.', 'warning');", true);
                    }
                }
                else if (divVia.Visible == false && divCruzamento.Visible == true)
                {
                    if (int.TryParse(txtCodLog1.Text, out int codLog) && int.TryParse(txtCodLog2.Text, out int codlog2))
                    {

                        DataTable dt = new WebServiceDAL().RetornaLatLongCruza(codLog, codlog2);

                        if (dt.Rows.Count > 0)
                        {
                            latitude = dt.Rows[0]["Latitude"].ToString();
                            longitude = dt.Rows[0]["Longitude"].ToString();

                            txtLatitude.Text = latitude.Replace(",", ".");
                            txtLongitude.Text = longitude.Replace(",", ".");
                        }
                        else
                        {
                            ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                            "Swal.fire('Atenção!', 'Nenhum registro encontrado.', 'warning');", true);
                        }
                    }

                    else
                    {
                        ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                        "Swal.fire('Atenção!', 'O endereço não foi encontrado.', 'warning');", true);
                    }
                }
            }
            else if (txtLatLong == "LatLong")
            {

                latitude = formatacao.FormataCoordenadas(txtLatitude.Text);
                longitude = formatacao.FormataCoordenadas(txtLongitude.Text);
            }

        }
        protected void btnAcaoLocalizacao_Click(object sender, EventArgs e)
        {
            Formatacao formatacao = new Formatacao();
            HorizontalInfo Info = new HorizontalInfo();

            if (ValidaLocalizacao())
            {

                SalvarLocalizacaoTemp();
                ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                    "Swal.fire('Sucesso!', 'Localização salva com sucesso!', 'success');", true);
                ScriptManager.RegisterStartupScript(this, GetType(), "esconderLoading", "esconderLoading();", true);
            }
        }
        protected void btnIncluirLogAdicional_Click(object sender, EventArgs e)
        {
            if (!string.IsNullOrEmpty(txtNomLogAdicional.Text))
            {
                // Verificar se o bairro já está na lista
                string[] logsAdicionados = txtTodosLogOS.Text.Split(new[] { "; " }, StringSplitOptions.RemoveEmptyEntries);
                if (!logsAdicionados.Contains(txtNomLogAdicional.Text) && txtTodosLogOS.Text.Length < 960)
                {
                    if (!string.IsNullOrEmpty(txtTodosLogOS.Text))
                    {
                        txtTodosLogOS.Text += "; ";
                    }
                    txtTodosLogOS.Text += txtNomLogAdicional.Text;
                    txtNomLogAdicional.Text = "";

                    if (!string.IsNullOrEmpty(txtTodosCodLogOS.Text))
                    {
                        txtTodosCodLogOS.Text += "; ";
                    }
                    txtTodosCodLogOS.Text += txtCodLogAdicional.Text;
                    txtCodLogAdicional.Text = "";
                }
                else
                {
                    ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                    "swalPadrao('Atenção!', 'Este Logradouro já foi adicionado.', 'warning');", true);
                }
            }
            else
            {
                ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                "swalPadrao('Atenção!', 'Digite um Logradouro para inclui-lo.', 'warning');", true);
            }

            divMapa.Visible = false;
            SalvarLocalizacaoTemp();
            ScriptManager.RegisterStartupScript(this, GetType(), "esconderLoading", "esconderLoading();", true);
            descerpag(600);
        }
        protected void btnIncluirBairro_Click(object sender, EventArgs e)
        {
            string bairroSelecionado = ddlBairroAdicional.SelectedItem.Text;
            txtCodBairroAdicional.Text += ddlBairroAdicional.SelectedValue;
            if (!string.IsNullOrEmpty(bairroSelecionado) && bairroSelecionado != "Selecione")
            {
                string[] bairrosAdicionados = txtBairrosAdicional.Text.Split(new[] { "; " }, StringSplitOptions.RemoveEmptyEntries);
                // Verificar se o bairro já está na lista
                if (!bairrosAdicionados.Contains(bairroSelecionado) && txtBairrosAdicional.Text.Length < 960)
                {
                    if (!string.IsNullOrEmpty(txtBairrosAdicional.Text))
                    {
                        txtBairrosAdicional.Text += "; ";
                    }
                    txtBairrosAdicional.Text += bairroSelecionado;
                    ddlBairroAdicional.SelectedIndex = -1;

                    if (!string.IsNullOrEmpty(txtTodosCodBairros.Text))
                    {
                        txtTodosCodBairros.Text += "; ";
                    }
                    txtTodosCodBairros.Text += txtCodBairroAdicional.Text;
                    txtCodBairroAdicional.Text = "";
                }
                else
                {
                    ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                    "swalPadrao('Atenção!', 'Este bairro ja foi adicionado.', 'warning');", true);
                }
            }
            else
            {
                ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                    "swalPadrao('Atenção!', 'Selecione um bairro.', 'warning');", true);
            }
            divMapa.Visible = false;
            SalvarLocalizacaoTemp();
            ScriptManager.RegisterStartupScript(this, GetType(), "esconderLoading", "esconderLoading();", true);
            descerpag(600);
        }
        protected void ToggleLocalizacao_Click(object sender, EventArgs e)
        {
            LinkButton Toggle = (LinkButton)sender;

            //if (Toggle.ID == "btnToggleLocalizacao")
            //{
            //    if (divConteudoLocalizacao.Style["display"] != "none")
            //    {
            //        divConteudoLocalizacao.Style["display"] = "none";
            //        Toggle.Text = "▲"; // Muda a seta para cima
            //    }
            //    else
            //    {
            //        divConteudoLocalizacao.Style["display"] = "block";
            //        Toggle.Text = "▼"; // Muda a seta para baixo
            //    }
            //}
            //else if (Toggle.ID == "btnToggleComplementar")
            //{
            //    if (divLocalizaAdicional.Style["display"] != "none")
            //    {
            //        divLocalizaAdicional.Style["display"] = "none";
            //        Toggle.Text = "▲"; // Muda a seta para cima
            //    }
            //    else
            //    {
            //        divLocalizaAdicional.Style["display"] = "block";
            //        Toggle.Text = "▼"; // Muda a seta para baixo
            //    }
            //}

            ScriptManager.RegisterStartupScript(this, GetType(), "esconderLoading", "esconderLoading();", true);
        }
        #endregion

        #region bloco de serviço
        protected void chkDscServico_SelectedIndexChanged(object sender, EventArgs e)
        {
            // Limpa todos os itens do chkExecutadoCTDA
            var selecionadosServ = chkExecutadoCTDA.Items.Cast<ListItem>().Where(i => i.Selected).Select(i => i.Text).ToList();

            chkExecutadoCTDA.Items.Clear();

            // Adiciona os itens selecionados de chkDscServico
            foreach (ListItem item in chkDscServico.Items)
            {
                if (item.Selected)
                {
                    if (selecionadosServ.Contains(item.ToString().Trim()))
                    {
                        ListItem novoItem = new ListItem(item.ToString(), "");
                        novoItem.Selected = true;
                        chkExecutadoCTDA.Items.Insert(0, novoItem);
                    }
                    else
                    {
                        chkExecutadoCTDA.Items.Add(new ListItem(item.Text, item.Value));
                    }
                }
            }

            ConteudoAlterado(this, EventArgs.Empty);

            descerpag(500);
        }
        protected string SalvarDescricaoServico(List<int> idsServico)
        {
            string resultado = "";
            if (idsServico.Count > 0)
            {
                resultado = new HorizontalDAL().IncluirServicoOS(txtID.Text, idsServico);                           
            }

            return resultado;
        }
        #endregion

        #region bloco de materiais
        private void CarregarMateriais(string ID)
        {
            // Carrega a lista de cada material da tela
            string numOS = "";
            DataTable dtOriginal = new HorizontalDAL().SelecionarDT(ID, hdnEmailUsuarioAtual.Value); // Lista todos os dados
            DataView dvFiltrado = new DataView(dtOriginal);
            dvFiltrado.RowFilter = !string.IsNullOrEmpty(ID) ? $"ID = '{ID}'" : "";

            DataTable dtNovo = new DataTable();
            dtNovo.Columns.Add("NUM_OS");
            dtNovo.Columns.Add("DTA_CRIACAO");
            dtNovo.Columns.Add("DSC_TPO_SERVICO");
            dtNovo.Columns.Add("DSC_SERVICO_OS");
            dtNovo.Columns.Add("QTD_MATERIAIS", typeof(int));

            if (dvFiltrado.Count > 0)
            {
                DataRowView row = dvFiltrado[0];
                numOS = row["NUM_OS"].ToString();

                if (ServicosSelecionados.Count > 0)
                {
                    var contagens = ObterContagemMateriaisPorServico(ID);
                    foreach (string servico in ServicosSelecionados)
                    {
                        DataRow newRow = dtNovo.NewRow();
                        newRow["NUM_OS"] = row["NUM_OS"];
                        newRow["DTA_CRIACAO"] = row["DTA_CRIACAO"];
                        newRow["DSC_SERVICO_OS"] = servico.Trim();
                        newRow["DSC_TPO_SERVICO"] = row["DSC_TPO_SERVICO"];
                        newRow["QTD_MATERIAIS"] = contagens.ContainsKey(servico.Trim())
                            ? contagens[servico.Trim()]
                            : 0;

                        dtNovo.Rows.Add(newRow);
                    }
                }
            }

            if (dtNovo.Rows.Count > 0)
            {
                rpMateriais.DataSource = dtNovo;
                rpMateriais.DataBind();
                CarregarGridSomaMateriais();
            }
            else
            {
                rpMateriais.DataSource = null;
                rpMateriais.DataBind();
                if (divMateriais.Visible)
                {
                    ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                        "Swal.fire('Atenção!', 'Nenhum registro encontrado.', 'warning');", true);
                }
            }
        }
        private Dictionary<string, int> ObterContagemMateriaisPorServico(string id)
        {
            var result = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);

            if (string.IsNullOrEmpty(id)) return result;

            int osId;
            if (!int.TryParse(id, out osId)) return result;

            // 1. Materiais já gravados no banco
            DataTable dtBanco = new HorizontalDAL().Listar_Material(osId, "");
            HashSet<int> idsBanco = new HashSet<int>();
            foreach (DataRow row in dtBanco.Rows)
            {
                idsBanco.Add(Convert.ToInt32(row["ID"]));
            }

            foreach (DataRow row in dtBanco.Rows)
            {
                int idItem = Convert.ToInt32(row["ID"]);
                var itemSession = MateriaisTemp.FirstOrDefault(m => m.Id == idItem);
                if (itemSession != null && itemSession.Excluido) continue;

                string servico = row["TPO_SINALIZACAO"].ToString().Trim();
                if (!result.ContainsKey(servico)) result[servico] = 0;
                result[servico]++;
            }

            // 2. Itens NOVOS que estão apenas na session (não persistidos ainda)
            foreach (var item in MateriaisTemp.Where(m => !m.Excluido && !idsBanco.Contains(m.Id)))
            {
                string servico = item.DscServico.Trim();
                if (!result.ContainsKey(servico)) result[servico] = 0;
                result[servico]++;
            }

            return result;
        }
        public static List<MaterialHorizontalInfo> DataTableToListaMateriais(DataTable table)
        {
            List<MaterialHorizontalInfo> listaMateriais = new List<MaterialHorizontalInfo>();

            foreach (DataRow row in table.Rows)
            {
                MaterialHorizontalInfo material = new MaterialHorizontalInfo
                {
                    ID = Convert.ToInt32(row["ID"].ToString()),
                    ID_OS = Convert.ToInt32(row["IND_OS"].ToString()),
                    TPO_SINALIZACAO = row["TPO_SINALIZACAO"].ToString(),
                    NOM_COR = row["NOM_COR"].ToString(),
                    TPO_MATERIAL = row["TPO_MATERIAL"].ToString(),
                    NUM_QTD_SERVICO = ParseFloat(row["NUM_QTD_SERVICO"].ToString()),
                    NUM_ML_SERVICO = ParseFloat(row["NUM_ML_SERVICO"].ToString()),
                    NUM_LARGURA_SERVICO = ParseFloat(row["NUM_LARGURA_SERVICO"].ToString())
                };

                listaMateriais.Add(material);
            }

            return listaMateriais;
        }

        private void CarregarGridMateriais(string filtro)
        {
            int id = hdnIdComplementar.Value == "" ? Convert.ToInt32(txtID.Text) : Convert.ToInt32(hdnIdComplementar.Value);

            // Carrega do Banco
            DataTable dtBanco = new HorizontalDAL().Listar_Material(id, filtro);

            //// Sincroniza Banco com Session se for a primeira vez
            if (MateriaisTemp.Count == 0 && dtBanco.Rows.Count > 0)
            {
                foreach (DataRow row in dtBanco.Rows)
                {
                    MateriaisTemp.Add(new MaterialSession
                    {
                        Id = Convert.ToInt32(row["ID"]),
                        DscServico = row["TPO_SINALIZACAO"].ToString(),
                        Guid = Guid.NewGuid().ToString(),
                        Cor = row["NOM_COR"].ToString(),
                        TpoMaterial = row["TPO_MATERIAL"].ToString(),
                        Qtd = float.Parse(row["NUM_QTD_SERVICO"].ToString()),
                        Ml = float.Parse(row["NUM_ML_SERVICO"].ToString()),
                        Largura = float.Parse(row["NUM_LARGURA_SERVICO"].ToString()),
                        M2 = float.Parse(row["NUM_M2_MATERIAL"].ToString()),
                        Excluido = false,
                        Editado = false
                    });
                }
            }

            // Prepara DataTable para exibição no Repeater (Banco + Session Novos - Excluídos)
            DataTable dtExibicao = dtBanco.Clone();
            var itensAtivos = MateriaisTemp.Where(m => !m.Excluido && m.DscServico == filtro).ToList();

            foreach (var item in itensAtivos)
            {
                DataRow dr = dtExibicao.NewRow();
                dr["ID"] = item.Id; // Se for 0, o Repeater deve saber lidar ou usar o Guid via HiddenField
                dr["NOM_COR"] = item.Cor;
                dr["TPO_SINALIZACAO"] = item.DscServico;
                dr["TPO_MATERIAL"] = item.TpoMaterial;
                dr["NUM_QTD_SERVICO"] = item.Qtd;
                dr["NUM_ML_SERVICO"] = item.Ml;
                dr["NUM_LARGURA_SERVICO"] = item.Largura;
                dr["NUM_M2_MATERIAL"] = item.M2;
                // Adiciona um campo customizado para controle no front se necessário
                dtExibicao.Rows.Add(dr);
            }

            if(MateriaisTemp.Count > 0)
            {
                rptTabelaDados2.DataSource = dtExibicao;
                rptTabelaDados2.DataBind();
            }
            else
            {
                rptTabelaDados2.DataSource = dtBanco;
                rptTabelaDados2.DataBind();
            }
           
        }
        protected void btnAtualizarSomaHidden_Click(object sender, EventArgs e)
        {
            string idParaCarregar = !string.IsNullOrEmpty(hdnIdComplementar.Value)
                ? hdnIdComplementar.Value
                : txtID.Text;

            if (!string.IsNullOrEmpty(idParaCarregar))
            {
                CarregarMateriais(idParaCarregar);
            }
        }

        private void CarregarGridSomaMateriais()
        {
            int id = 0;
            if (string.IsNullOrEmpty(hdnIdComplementar.Value) && !string.IsNullOrEmpty(txtID.Text))
            {
                id = Convert.ToInt32(txtID.Text);
            }
            else if (!string.IsNullOrEmpty(hdnIdComplementar.Value))
            {
                id = Convert.ToInt32(hdnIdComplementar.Value);
            }

            // Inicializa o objeto de soma consolidada
            GridSomaMateriais soma = new GridSomaMateriais();
            HashSet<int> idsBanco = new HashSet<int>();

            // 1. Busca dados já salvos no Banco de Dados
            if (id > 0)
            {
                DataTable dtBanco = new HorizontalDAL().Listar_Material(id, ""); // Busca todos os materiais da OS no banco
                foreach (DataRow row in dtBanco.Rows)
                {
                    // Verifica se este item do banco foi excluído ou editado na Session
                    int idBanco = Convert.ToInt32(row["ID"]);
                    idsBanco.Add(idBanco);
                    var itemSession = MateriaisTemp.FirstOrDefault(m => m.Id == idBanco);

                    if (itemSession != null && itemSession.Excluido)
                    {
                        continue; // Ignora itens excluídos na Session
                    }

                    // Se o item existe no banco e não foi excluído, somamos (usando valores da Session se foi editado)
                    float qtd = itemSession != null && itemSession.Editado ? itemSession.Qtd : float.Parse(row["NUM_QTD_SERVICO"].ToString());
                    soma.QTDE_SERVICO += (int)qtd;
                    float ml = itemSession != null && itemSession.Editado ? itemSession.Ml : float.Parse(row["NUM_ML_SERVICO"].ToString());
                    float m2 = itemSession != null && itemSession.Editado ? itemSession.M2 : float.Parse(row["NUM_M2_MATERIAL"].ToString());
                    string cor = (itemSession != null && itemSession.Editado ? itemSession.Cor : row["NOM_COR"].ToString()).ToUpper().Trim();

                    soma.ML += (long)ml;
                    if (cor.Contains("PRETO")) soma.PRETO += (long)m2;
                    else if (cor.Contains("BRANCO")) soma.BRANCO += (long)m2;
                    else if (cor.Contains("AZUL")) soma.AZUL += (long)m2;
                    else if (cor.Contains("AMARELO")) soma.AMARELO += (long)m2;
                    else if (cor.Contains("VERMELHO")) soma.VERMELHO += (long)m2;
                    else if (cor.Contains("VERDE")) soma.VERDE += (long)m2;
                }
            }

            // 2. Adiciona itens NOVOS que estão apenas na Session (ID = 0)
            var itensNovos = MateriaisTemp.Where(m => !m.Excluido && !idsBanco.Contains(m.Id)).ToList();
            foreach (var mat in itensNovos)
            {
                soma.QTDE_SERVICO += (int)mat.Qtd;
                soma.ML += (long)mat.Ml;
                string cor = mat.Cor.ToUpper().Trim();
                long m2 = (long)mat.M2;

                if (cor.Contains("PRETO")) soma.PRETO += m2;
                else if (cor.Contains("BRANCO")) soma.BRANCO += m2;
                else if (cor.Contains("AZUL")) soma.AZUL += m2;
                else if (cor.Contains("AMARELO")) soma.AMARELO += m2;
                else if (cor.Contains("VERMELHO")) soma.VERMELHO += m2;
                else if (cor.Contains("VERDE")) soma.VERDE += m2;
            }

            // 3. Exibe o resultado no Repeater
            if (soma.QTDE_SERVICO > 0)
            {
                var listaSoma = new List<GridSomaMateriais> { soma };
                rptSomaMateriais.DataSource = listaSoma;
                rptSomaMateriais.DataBind();
                lblSomaGrid.Text = "Soma dos materiais da ordem de serviço";
            }
            else
            {
                rptSomaMateriais.DataSource = null;
                rptSomaMateriais.DataBind();
                lblSomaGrid.Text = "";
            }
        }
        protected void btnCarregarMateriais_Click(object sender, EventArgs e)
        {
            LimparTodosCamposMateriais();
            CarregarGridMateriais(hdnServico.Value);
            ScriptManager.RegisterStartupScript(this, GetType(), @"abrirModalMateriais", "openModalMateriais();", true);
        }
        protected void btnTabelaDados2_Click(object sender, EventArgs e)
        {
            string txtTipo = hfAcao2.Value;
            int id = Convert.ToInt32(hfIdRegistro2.Value);
            var a = MateriaisTemp;
            // Nota: Para itens novos (ID=0), precisaremos identificar pelo índice ou Guid. 
            // Como o código original usa ID do banco, vamos assumir que hfIdRegistro2 contenha o ID ou um identificador.

            if (txtTipo == "excluir")
            {
                var item = MateriaisTemp.FirstOrDefault(m => m.Id == id && id > 0);
                if (item != null) item.Excluido = true;
                else
                {
                    // Se for um item novo (ID=0), removemos da lista
                    // (Lógica simplificada: se houver múltiplos com ID 0, precisaria de Guid)
                    var itemNovo = MateriaisTemp.FirstOrDefault(m => m.Id == 0 && !m.Excluido);
                    if (itemNovo != null) MateriaisTemp.Remove(itemNovo);
                }
                ConteudoAlterado(null, null);
                ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                "Swal.fire('Sucesso!', 'Removido da lista temporária', 'success');", true);
            }
            else if (txtTipo == "editar")
            {
                LimparTodosCamposMateriais();
                var mat = MateriaisTemp.FirstOrDefault(m => m.Id == id && id > 0);
                if (mat == null) mat = MateriaisTemp.FirstOrDefault(m => m.Id == 0); // Simplificação

                if (mat != null)
                {
                    ddlCor.SelectedValue = mat.Cor;
                    // Preenche campos baseado no tipo
                    switch (mat.TpoMaterial)
                    {
                        case "Tinta":
                            txtQtdTinta.Text = mat.Qtd.ToString();
                            txtLargTinta.Text = mat.Largura.ToString();
                            txtMlTinta.Text = mat.Ml.ToString();
                            txtM2Tinta.Text = mat.M2.ToString();
                            break;
                        case "HotSpray":
                            txtQtdSpray.Text = mat.Qtd.ToString();
                            txtLargSpray.Text = mat.Largura.ToString();
                            txtMlSpray.Text = mat.Ml.ToString();
                            txtM2Spray.Text = mat.M2.ToString();
                            break;
                        case "Extrudado":
                            txtQtdExtrudado.Text = mat.Qtd.ToString();
                            txtLargExtrudado.Text = mat.Largura.ToString();
                            txtMlExtrudado.Text = mat.Ml.ToString();
                            txtM2Extrudado.Text = mat.M2.ToString();
                            break;
                        case "Laminado":
                            txtQtdLaminado.Text = mat.Qtd.ToString();
                            txtLargLaminado.Text = mat.Largura.ToString();
                            txtMlLaminado.Text = mat.Ml.ToString();
                            txtM2Laminado.Text = mat.M2.ToString();
                            break;
                        case "Geral":
                            txtQtdGeral.Text = mat.Qtd.ToString();
                            txtLargGeral.Text = mat.Largura.ToString();
                            txtMlGeral.Text = mat.Ml.ToString();
                            txtM2Geral.Text = mat.M2.ToString();
                            break;
                        case "Complementar":
                            txtLargComplementar.Text = mat.Largura.ToString();
                            txtMlComplementar.Text = mat.Ml.ToString();
                            txtM2Complementar.Text = mat.M2.ToString();
                            break;
                    }
                    btnInserirMateriais.Text = "Atualizar";
                }

                ConteudoAlterado(null, null);
            }
            CarregarGridMateriais(hdnServico.Value);
            ScriptManager.RegisterStartupScript(this, GetType(), @"abrirModalMateriais", "openModalMateriais();", true);
        }
        private void LimparTodosCamposMateriais()
        {
            var camposParaLimpar = new List<TextBox>
                {
                    txtQtdTinta, txtQtdSpray, txtQtdExtrudado, txtQtdLaminado, txtQtdGeral,
                    txtLargTinta, txtLargSpray, txtLargExtrudado, txtLargLaminado, txtLargGeral, txtLargComplementar,
                    txtMlTinta, txtMlSpray, txtMlExtrudado, txtMlLaminado, txtMlGeral, txtMlComplementar,
                    txtM2Tinta, txtM2Spray, txtM2Extrudado, txtM2Laminado, txtM2Geral, txtM2Complementar,
                };

            foreach (var txt in camposParaLimpar)
            {
                txt.Text = string.Empty;
            }

            ddlCor.SelectedIndex = -1;
        }
        private static float ParseFloat(string valor)
        {
            return float.TryParse(valor, out float result) ? result : 0f;
        }
        private string GetValor(string campo, string tipo)
        {
            TextBox controle = pnlCalculo.FindControl($"txt{campo}{tipo}") as TextBox;
            return controle.Text ?? "";
        }

        public List<MaterialHorizontalInfo> ValidarMateriais(int idOs, out List<string> listaErros, out List<string> camposErro)
        {
            List<MaterialHorizontalInfo> listaMateriais = new List<MaterialHorizontalInfo>();
            List<MaterialHorizontalInfo> materiaisRepeater =
                         Session["Materiais_" + idOs + hdnServico.Value] as List<MaterialHorizontalInfo>
                         ?? new List<MaterialHorizontalInfo>();
            listaErros = new List<string>();
            camposErro = new List<string>();
            string[] tipos = { "Tinta", "Spray", "Extrudado", "Laminado", "Geral", "Complementar" };

            foreach (var tipo in tipos)
            {
                List<string> valores = new List<string>();
                string qtd = tipo == "Complementar" ? "" : GetValor("Qtd", tipo);
                string ml = GetValor("Ml", tipo);
                string larg = GetValor("Larg", tipo);

                bool qtdVazio = string.IsNullOrWhiteSpace(qtd);
                bool mlVazio = string.IsNullOrWhiteSpace(ml);
                bool largVazio = string.IsNullOrWhiteSpace(larg);

                bool todosVazios = qtdVazio && mlVazio && largVazio;
                bool todosPreenchidos = qtdVazio == false && mlVazio == false && largVazio == false;

                if (!todosVazios && !todosPreenchidos)
                {
                    listaErros.Add($"Todos os campos do material {tipo} tem que ser preenchidos!");
                    if (qtdVazio && tipo != "Complementar")
                        camposErro.Add($"txtQtd{tipo}");

                    if (mlVazio)
                        camposErro.Add($"txtMl{tipo}");

                    if (largVazio)
                        camposErro.Add($"txtLarg{tipo}");
                }
                else if (todosPreenchidos)
                {
                    listaMateriais.Add(new MaterialHorizontalInfo
                    {
                        ID_OS = idOs,
                        TPO_SINALIZACAO = hdnServico.Value,
                        NOM_COR = ddlCor.SelectedItem.Text,
                        Nome = tipo,
                        TPO_MATERIAL = tipo,
                        NUM_QTD_SERVICO = ParseFloat(qtd),
                        NUM_ML_SERVICO = ParseFloat(ml),
                        NUM_LARGURA_SERVICO = ParseFloat(larg)
                    });
                }
            }

            return listaMateriais;
        }

        protected void btnInserirMateriais_Click(object sender, EventArgs e)
        {
            btnCalcular_Click(null, null);

            string dscServico = hdnServico.Value;
            string corSelecionada = ddlCor.SelectedItem?.Text ?? "";

            if (string.IsNullOrEmpty(corSelecionada) || corSelecionada == "Selecione")
            {
                ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                    @"Swal.fire('Alerta!', 'Selecione uma cor!', 'warning').then(function() {
                    document.getElementById('modalMateriais').style.display = 'flex';
                });", true);
                return; // Importante: impede o resto do código de executar
            }
            else
            {
                int idMaterial = Convert.ToInt32(hfIdRegistro2.Value == "" ? "0" : hfIdRegistro2.Value);

                // Coleta os valores dos campos
                float qTi = float.TryParse(txtQtdTinta.Text, out float f) ? f : 0;
                float mTi = float.TryParse(txtMlTinta.Text, out f) ? f : 0;
                float lTi = float.TryParse(txtLargTinta.Text, out f) ? f : 0;

                float qHS = float.TryParse(txtQtdSpray.Text, out f) ? f : 0;
                float mHS = float.TryParse(txtMlSpray.Text, out f) ? f : 0;
                float lHS = float.TryParse(txtLargSpray.Text, out f) ? f : 0;

                float qEx = float.TryParse(txtQtdExtrudado.Text, out f) ? f : 0;
                float mEx = float.TryParse(txtMlExtrudado.Text, out f) ? f : 0;
                float lEx = float.TryParse(txtLargExtrudado.Text, out f) ? f : 0;

                float qLa = float.TryParse(txtQtdLaminado.Text, out f) ? f : 0;
                float mLa = float.TryParse(txtMlLaminado.Text, out f) ? f : 0;
                float lLa = float.TryParse(txtLargLaminado.Text, out f) ? f : 0;

                float qGe = float.TryParse(txtQtdGeral.Text, out f) ? f : 0;
                float mGe = float.TryParse(txtMlGeral.Text, out f) ? f : 0;
                float lGe = float.TryParse(txtLargGeral.Text, out f) ? f : 0;

                float mCo = float.TryParse(txtMlComplementar.Text, out f) ? f : 0;
                float lCo = float.TryParse(txtLargComplementar.Text, out f) ? f : 0;

                // Processa cada tipo de material
                ProcessarMaterial("Tinta", qTi, mTi, lTi, mTi * lTi, dscServico, corSelecionada, idMaterial);
                ProcessarMaterial("HotSpray", qHS, mHS, lHS, mHS * lHS, dscServico, corSelecionada, idMaterial);
                ProcessarMaterial("Extrudado", qEx, mEx, lEx, mEx * lEx, dscServico, corSelecionada, idMaterial);
                ProcessarMaterial("Laminado", qLa, mLa, lLa, mLa * lLa, dscServico, corSelecionada, idMaterial);
                ProcessarMaterial("Geral", qGe, mGe, lGe, mGe * lGe, dscServico, corSelecionada, idMaterial);
                ProcessarMaterial("Complementar", 0, mCo, lCo, mCo * lCo, dscServico, corSelecionada, idMaterial);

                hfIdRegistro2.Value = "";
                btnInserirMateriais.Text = "Inserir";
                LimparTodosCamposMateriais();

                CarregarGridMateriais(dscServico);
                CarregarGridSomaMateriais();
                ConteudoAlterado(null, null);

                ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                    "Swal.fire('Sucesso!', 'Material salvo na lista temporária.', 'success');", true);
            }            
        }

        private void ProcessarMaterial(string tipo, float qtd, float ml, float larg, float m2,
                               string dscServico, string cor, int idMaterialEditando)
        {
            if (qtd <= 0 && ml <= 0 && m2 <= 0) return;

            // === MODO EDIÇÃO ===
            if (idMaterialEditando > 0)
            {
                var itemEditando = MateriaisTemp.FirstOrDefault(m => m.Id == idMaterialEditando);
                if (itemEditando == null) return;

                // Verifica se o novo tipo+cor já existe em outro material
                var materialDuplicado = MateriaisTemp.FirstOrDefault(m =>
                    m.Id != idMaterialEditando &&
                    m.DscServico == dscServico &&
                    m.Cor == cor &&
                    m.TpoMaterial == tipo &&
                    !m.Excluido);

                if (materialDuplicado != null)
                {
                    // Soma com o existente e remove o que estava sendo editado
                    materialDuplicado.Qtd += qtd;
                    materialDuplicado.Ml += ml;
                    materialDuplicado.Largura += larg;
                    materialDuplicado.M2 += m2;
                    materialDuplicado.Editado = true;

                    itemEditando.Excluido = true;
                }
                else
                {
                    // Atualiza normalmente
                    itemEditando.Cor = cor;
                    itemEditando.Qtd = qtd;
                    itemEditando.Ml = ml;
                    itemEditando.Largura = larg;
                    itemEditando.M2 = m2;
                    itemEditando.TpoMaterial = tipo;
                    itemEditando.Editado = true;
                }
            }
            else
            {
                // === MODO INSERÇÃO ===
                var existente = MateriaisTemp.FirstOrDefault(m =>
                    m.DscServico == dscServico &&
                    m.Cor == cor &&
                    m.TpoMaterial == tipo &&
                    !m.Excluido);

                if (existente != null)
                {
                    // Soma
                    existente.Qtd += qtd;
                    existente.Ml += ml;
                    existente.Largura += larg;
                    existente.M2 += m2;
                    existente.Editado = true;
                }
                else
                {
                    // Novo item com ID sequencial
                    int proximoId = ObterProximoIdMaterial();

                    MateriaisTemp.Add(new MaterialSession
                    {
                        Id = proximoId,
                        Guid = Guid.NewGuid().ToString(),
                        DscServico = dscServico,
                        Cor = cor,
                        TpoMaterial = tipo,
                        Qtd = qtd,
                        Ml = ml,
                        Largura = larg,
                        M2 = m2
                    });
                }
            }
        }

        private void SalvarMateriais()
        {
            int idOS = 0;
            if (!string.IsNullOrEmpty(hdnIdComplementar.Value))
            {
                idOS = Convert.ToInt32(hdnIdComplementar.Value);
            }
            else if (!string.IsNullOrEmpty(txtID.Text))
            {
                idOS = Convert.ToInt32(txtID.Text);
            }

            var dal = new HorizontalDAL();

            foreach (var mat in MateriaisTemp)
            {
                var material = new MaterialHorizontalInfo
                {
                    ID_OS = idOS,
                    ID = mat.Id,
                    TPO_SINALIZACAO = mat.DscServico,
                    NOM_COR = mat.Cor,
                    TPO_MATERIAL = mat.TpoMaterial,
                    NUM_QTD_SERVICO = mat.Qtd,
                    NUM_ML_SERVICO = mat.Ml,
                    NUM_LARGURA_SERVICO = mat.Largura
                };

                if (mat.Excluido)
                {
                    if (mat.Id > 0) dal.Excluir_Material(mat.Id);
                }
                else if (mat.Editado)
                {
                    dal.Alterar_Material(material);
                }
                else
                {
                    dal.Incluir_Material(material);
                }
            }
            // Limpa a session após salvar
            MateriaisTemp = null;
        }
        protected void btnCalcular_Click(object sender, EventArgs e)
        {
            // 1. Lista de todos os TextBoxes que devem ser processados
            var camposParaCalcular = new List<TextBox>
            {
                txtMlTinta, txtMlSpray, txtMlExtrudado, txtMlLaminado, txtMlGeral, txtMlComplementar,
                txtLargTinta, txtLargSpray, txtLargExtrudado, txtLargLaminado, txtLargGeral, txtLargComplementar
            };

            // 2. Instancia o DataTable apenas uma vez fora do loop
            using (var dt = new DataTable())
            {
                bool reabrirModal = false;

                foreach (var txt in camposParaCalcular)
                {
                    // Verifica se o campo tem texto
                    if (!string.IsNullOrWhiteSpace(txt.Text))
                    {
                        reabrirModal = true; // Marca para reabrir o modal se houver qualquer campo preenchido
                        try
                        {
                            // Tenta realizar o cálculo
                            var resultado = dt.Compute(txt.Text.Trim(), "");
                            txt.Text = resultado.ToString();
                        }
                        catch (Exception ex)
                        {
                            // Tratamento de erro seguro (escapando aspas para não quebrar o JS)
                            string msgErro = ex.Message.Replace("'", "").Replace("\n", " ");

                            // Gera uma chave única para o script baseada no ID do controle para garantir que o alerta apareça
                            string scriptKey = "alert_" + txt.ID;

                            ClientScript.RegisterClientScriptBlock(GetType(), scriptKey,
                                $"Swal.fire('Erro!', 'Erro no campo {txt.ID}: {msgErro}.', 'error');", true);
                        }
                    }
                }

                // 3. Registra o script do modal apenas uma vez ao final, se necessário
                if (reabrirModal)
                {
                    ScriptManager.RegisterStartupScript(this, GetType(), @"abrirModalMateriais", "openModalMateriais();", true);
                }
            }
        }
        private int ObterProximoIdMaterial()
        {
            int idOS = string.IsNullOrEmpty(hdnIdComplementar.Value)
                ? Convert.ToInt32(txtID.Text)
                : Convert.ToInt32(hdnIdComplementar.Value);

            // Maior ID vindo do banco
            int maiorBanco = 0;
            DataTable dtBanco = new HorizontalDAL().Listar_Material(idOS, "");
            if (dtBanco.Rows.Count > 0)
            {
                maiorBanco = dtBanco.AsEnumerable()
                    .Max(r => Convert.ToInt32(r["ID"]));
            }

            // Maior ID da sessão (itens já adicionados)
            int maiorSession = MateriaisTemp
                .Where(m => m.Id > 0)
                .Select(m => m.Id)
                .DefaultIfEmpty(0)
                .Max();

            return Math.Max(maiorBanco, maiorSession) + 1;
        }

        #endregion

        #region Bloco de sair
        protected void btnSairOs_Click(object sender, EventArgs e)
        {
            if (txtID.Text != "")
            {
                // Verifica se está no modo de edição 
                if (hdnModoEdicao.Value == "1")
                {
                    // Verifica se alterou algum campo
                    int contagem = Convert.ToInt32(hdnContadorMudancas.Value == "" ? "0" : hdnContadorMudancas.Value);
                    if (contagem > 0)
                    {
                        // Dispara o swal de mudança
                        ScriptManager.RegisterStartupScript(this, GetType(), @"swalVoltar", "swalVoltar();", true);
                        return;
                    }
                }

                // Verifica se não é uma complementar
                if (hdnIdComplementar.Value == "")
                {
                    divListar.Visible = true;
                    divEditar.Visible = false;
                    divAbas.Visible = false;
                    lblTitulo.Text = "Gerenciar ordens de serviço";
                    CarregarGrid();

                    // Se estiver editando
                    if (hdnModoEdicao.Value == "1")
                    {
                        // Limpa a trava de edição e retira o heartbeat
                        new HorizontalDAL().LimparTrava(txtID.Text);
                        ScriptManager.RegisterStartupScript(this, GetType(), @"tratarPerdaDeLock", "clearInterval(intervaloHeartbeat);", true);
                    }
                    LimparCampos();
                    // Limpa a varíável que recebe o id ao clicar em editar
                    hfIdRegistro1.Value = "";
                    txtID.Text = string.Empty;
                }
                else
                {
                    btnConfirmar.Visible = false;
                    // Volta para a O.S. pricipal
                    divListar.Visible = false;
                    divEditar.Visible = true;
                    divAbas.Visible = true;
                    divOsComplementar.Visible = true;
                    lblTitulo.Text = "Gerenciar ordem de serviço";

                    // Preenche os dados da O.S. principal
                    PreencherDados(hdnIdOSPrincipal.Value);
                    hdnContadorMudancas.Value = "";
                    CarregarMateriais(txtID.Text);

                    // Limpa o id complementar
                    hdnIdComplementar.Value = "";

                    AbrirTela("ADM", true);
                }
            }
            else
            {
                divListar.Visible = true;
                divEditar.Visible = false;
                divAbas.Visible = false;
                lblTitulo.Text = "Gerenciar ordens de serviço";
                CarregarGrid();
                // Limpa a varíável que recebe o id ao clicar em editar
                hfIdRegistro1.Value = "";
                LimparCampos();
            }
        }
        protected void btnSalvarAoVoltar_Click(object sender, EventArgs e)
        {
            if (hdnIdComplementar.Value == "")
            {
                // Se estiver editando
                if (hdnModoEdicao.Value == "1")
                {
                    // Verifica a tela que disparou o botão para validar os campos corretos
                    if (Valida())
                    {
                        btnSalvar_Click();

                        RecarregarSemPostBack("salvo");
                    }
                }

            }
            else
            {
                divListar.Visible = false;
                divEditar.Visible = true;
                divAbas.Visible = true;
                divOsComplementar.Visible = true;
                lblTitulo.Text = "Gerenciar ordem de serviço";

                // Se estiver editando
                if (hdnModoEdicao.Value == "1")
                {
                    // Verifica a tela que disparou o botão para validar os campos corretos
                    if (Valida())
                    {
                        btnSalvar_Click();
                    }
                    else
                        return;
                }

                // Preenche os dados da O.S. principal
                PreencherDados(hdnIdOSPrincipal.Value);
                CarregarMateriais(hdnIdOSPrincipal.Value);

                // Limpa o id complementar
                hdnIdComplementar.Value = "";

                RecarregarSemPostBack("salvo");

                AbrirTela("ADM", true);
            }

            ScriptManager.RegisterStartupScript(this, GetType(), "esconderLoading", "esconderLoading();", true);
        }
        protected void btnNaoSalvarAoVoltar_Click(object sender, EventArgs e)
        {
            int idOs = 0;
            //int idMaterial = 0;
            if (string.IsNullOrEmpty(hdnIdComplementar.Value) && !string.IsNullOrEmpty(txtID.Text))
            {
                idOs = Convert.ToInt32(txtID.Text);
            }
            else if (!string.IsNullOrEmpty(hdnIdComplementar.Value))
            {
                idOs = Convert.ToInt32(hdnIdComplementar.Value);
            }

            MateriaisTemp = null;

            if (hdnIdComplementar.Value == "")
            {
                // Só limpa os campos e volta pro grid
                divListar.Visible = true;
                divEditar.Visible = false;
                divAbas.Visible = false;
                lblTitulo.Text = "Gerenciar ordens de serviço";
                CarregarGrid();
                new HorizontalDAL().LimparTrava(txtID.Text);
                ScriptManager.RegisterStartupScript(this, GetType(), @"tratarPerdaDeLock", "clearInterval(intervaloHeartbeat);", true);
                LimparCampos();
                txtID.Text = string.Empty;
            }
            else
            {
                // Retorna pra O.S. mãe
                divListar.Visible = false;
                divEditar.Visible = true;
                divAbas.Visible = true;
                divOsComplementar.Visible = true;
                lblTitulo.Text = "Gerenciar ordem de serviço";

                PreencherDados(hdnIdOSPrincipal.Value);
                CarregarMateriais(hdnIdOSPrincipal.Value);

                hdnIdComplementar.Value = "";

                AbrirTela("ADM", true);
            }

            ScriptManager.RegisterStartupScript(this, GetType(), "esconderLoading", "esconderLoading();", true);
            Response.Redirect(Request.Url.AbsolutePath);
        }
        #endregion

        protected void RecarregarSemPostBack(string operacao)
        {
            MensagemSucesso = operacao;     // grava na sessão
            Response.Redirect(Request.Url.AbsolutePath); // redireciona SEM parâmetro
        }

        ////

    }
}