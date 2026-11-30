using PortalSiga.Model.AreaRestrita.FundoSocial;
using PortalSiga.OracleDAL.AreaRestrita;
using PortalSiga.OracleDAL.AreaRestrita.Consultas;
using PortalSiga.WebControls;
using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using PortalSiga.OracleDAL.AreaRestrita.FundoSocial;

namespace WebInterface.AreaRestrita.FundoSocial
{
    public partial class BancoAlimentos : PageBase
    {
        protected string latitude = "-23.6640";
        protected string longitude = "-46.5280";
        protected void Page_Load(object sender, EventArgs e)
        {
            BotaoVoltar.Click += BotaoVoltar_Click;
            PermissaoNecessaria = "FundoSocial";

            if (!IsPostBack)
            {
                CarregarGrid();
                divListar.Visible = true;
                divEditar.Visible = false;
                divMapa.Visible = false;
                divBotoesMapa.Visible = false;
                lblTitulo.Text = "Gerenciar Banco de Alimentos";
                ScriptManager.RegisterStartupScript(this, GetType(), "esconderLoading", "esconderLoading();", true);
            }
        }
        protected void BotaoVoltar_Click(object sender, EventArgs e)
        {
            LimparCampos();
            if (divListar.Visible)
            {
                Response.Redirect("~/AreaRestrita/MenuFundoSocial.aspx");
            }
            else if (divEditar.Visible)
            {
                divListar.Visible = true;
                divEditar.Visible = false;
                LimparCampos();
                lblTitulo.Text = "Gerenciar Banco de Alimentos";
                btnAlertRadio.Visible = false;
                ScriptManager.RegisterStartupScript(this, GetType(), "esconderLoading", "esconderLoading();", true);
            }
        }
        private void CarregarGrid()
        {
            DataTable dt = new BancoAlimentosDAL().Listar();

            if (dt != null && dt.Rows.Count > 0)
            {
                rptTabelaDados1.DataSource = dt;
                rptTabelaDados1.DataBind();
            }
            else
            {
                ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                "Swal.fire('Atenção!', 'Nenhum registro encontrado.', 'warning')", true);
            }
        }
        protected void btnTabelaDados1_Click(object sender, EventArgs e)
        {
            LimparCampos();
            txtID.Text = hfIdRegistro1.Value;

            if (hfAcao1.Value == "excluir")
            {
                divListar.Visible = true;
                divEditar.Visible = false;
                
                // O ícone na grid é SEMPRE 'excluir' no atributo data-action (para o JS Global do SIGA detectar o clique).
                // Descobrimos se é para Ativar ou Desativar olhando o registro no banco:
                BancoAlimentosInfo InfoCurrent = new BancoAlimentosDAL().Selecionar(txtID.Text);
                if (InfoCurrent == null)
                {
                    CarregarGrid();
                    return;
                }

                string statusAtivo = (InfoCurrent.IndAtivo ?? string.Empty).Trim().ToUpper();
                if (statusAtivo == "S" || statusAtivo == "1")
                {
                    // Item ESTÁ ATIVO. Vamos perguntar se quer DESATIVAR.
                    string scriptSwal = @"
                        swalDesativacao().then(function(result) { 
                            if (result.isConfirmed) { 
                                document.getElementById('" + txtConfirmacao.ClientID + @"').value = 'Sim'; 
                                document.getElementById('" + btnDesativar.ClientID + @"').click(); 
                            } else { 
                                document.getElementById('" + txtConfirmacao.ClientID + @"').value = 'Nao'; 
                                document.getElementById('" + btnDesativar.ClientID + @"').click(); 
                            } 
                        });";
                    ScriptManager.RegisterStartupScript(this, GetType(), "swal_excluir", scriptSwal, true);
                }
                else
                {
                    // Item ESTÁ INATIVO. Vamos perguntar se quer REATIVAR.
                    string scriptSwal = @"
                        swalReativacao().then(function(result) { 
                            if (result.isConfirmed) { 
                                document.getElementById('" + txtConfirmacao.ClientID + @"').value = 'Sim'; 
                                document.getElementById('" + btnReativar.ClientID + @"').click(); 
                            } else { 
                                document.getElementById('" + txtConfirmacao.ClientID + @"').value = 'Nao'; 
                                document.getElementById('" + btnReativar.ClientID + @"').click(); 
                            } 
                        });";
                    ScriptManager.RegisterStartupScript(this, GetType(), "swal_ativar", scriptSwal, true);
                }
                
                ScriptManager.RegisterStartupScript(this, GetType(), "esconderLoading", "esconderLoading();", true);
                return;
            }
            
            divListar.Visible = false;
            divEditar.Visible = true;
            divMapa.Visible = false;
            divBotoesMapa.Visible = false;
            divAtivo.Visible = true;
            txtTipo.Text = hfAcao1.Value; 

            BancoAlimentosInfo Info = new BancoAlimentosDAL().Selecionar(txtID.Text);
            if (Info == null)
            {
                divListar.Visible = true;
                divEditar.Visible = false;
                CarregarGrid();
                return;
            }

            if (!string.IsNullOrWhiteSpace(Info.CodLog)) 
                CarregarBairros(Info.CodLog);

            txtNomBanco.Text = Info.NomBanco;
            txtDscBanco.Text = Info.DscBanco;
            txtDscFuncionamento.Text = Info.DscFuncionamento;
            txtNumTelefone.Text = Info.NumTelefone;
            txtNomLog.Text = Info.NomLog;
            ViewState["NomLogSel"] = Info.NomLog;
            txtCodLog.Text = Info.CodLog;
            txtNumLogradouro.Text = Info.NumLog;

            ddlBairro.ClearSelection();
            if (!string.IsNullOrWhiteSpace(Info.CodBairro))
            {
                ListItem itBairro = string.IsNullOrEmpty(Info.CodBairro) ? null : ddlBairro.Items.FindByValue((Info.CodBairro ?? string.Empty).Trim());
                if (itBairro != null)
                    itBairro.Selected = true;
            }

            ddlAtivo.ClearSelection();
            string statusAt = (Info.IndAtivo ?? string.Empty).Trim().ToUpper();
            if (statusAt == "1") statusAt = "S";
            else if (statusAt == "0") statusAt = "N";

            ListItem itAtivo = ddlAtivo.Items.FindByValue(statusAt);
            if (itAtivo != null)
                itAtivo.Selected = true;
            else
                ddlAtivo.SelectedIndex = ddlAtivo.Items.IndexOf(ddlAtivo.Items.FindByValue("-1"));

            txtDscLatitude.Text = string.IsNullOrWhiteSpace(Info.DscLatitude) ? "-23," : Info.DscLatitude;
            txtDscLongitude.Text = string.IsNullOrWhiteSpace(Info.DscLongitude) ? "-46," : Info.DscLongitude;

            if (string.IsNullOrEmpty(Info.CepDigital)) Info.CepDigital = CepDigital.CodificarCurto(Info.DscLatitude, Info.DscLongitude);
            MostrarCepDigitalNoCampo(Info.CepDigital);

            if (hfAcao1.Value == "editar")
            {
                lblTitulo.Text = "Atualizar Banco de Alimentos";
                txtTipo.Text = "Atualizar";
                btnAcaoDireta.Visible = true;
                btnAcaoDireta.Text = "Alterar";
                btnAcao.Text = "Ver Mapa";
                btnAcaoMapa.Text = "Atualizar";
                btnAlertRadio.Visible = true;
                // [SIGA-CORRECAO-20261019] btnMapa foi removido do .aspx (botao "Alterar" direto = btnAcaoDireta); a linha
                // "btnMapa.Visible = false;" causava NullReferenceException ao abrir o formulario para editar.
                btnAcaoMapa.Visible = true;
            }

            btnAcao.Visible = true;
            ScriptManager.RegisterStartupScript(this, GetType(), "esconderLoading", "esconderLoading();", true);
        }
        protected void rptTabelaDados1_ItemDataBound(object sender, RepeaterItemEventArgs e)
        {
            if (e.Item.ItemType == ListItemType.Item || e.Item.ItemType == ListItemType.AlternatingItem)
            {
                string status = DataBinder.Eval(e.Item.DataItem, "IND_ATIVO").ToString();
                Image imgStatus = (Image)e.Item.FindControl("imgStatus");

                if (status == "S" || status == "1")
                {
                    imgStatus.ImageUrl = "~/Includes/Icones/ico_Aprovado.png";
                    imgStatus.ToolTip = "Ativo";
                }
                else
                {
                    imgStatus.ImageUrl = "~/Includes/Icones/ico_Reprovado.png";
                    imgStatus.ToolTip = "Inativo";
                }
            }
        }
        protected void btnAdicionar_Click(object sender, EventArgs e)
        {
            txtTipo.Text = "Adicionar";
            divListar.Visible = false;
            divEditar.Visible = true;
            divMapa.Visible = false;
            divBotoesMapa.Visible = false;
            btnAcaoDireta.Visible = true;
            btnAcaoDireta.Text = "Adicionar";
            btnAcao.Text = "Ver Mapa";
            btnAcaoMapa.Text = "Adicionar";
            btnAlertRadio.Visible = true;
            lblTitulo.Text = "Adicionar Banco de Alimentos";
            divAtivo.Visible = false;
            LimparCampos();
            ScriptManager.RegisterStartupScript(this, GetType(), "esconderLoading", "esconderLoading();", true);
        }
        
        [System.Web.Services.WebMethodAttribute(), System.Web.Script.Services.ScriptMethodAttribute()]
        public static string[] GetCompletionLogradouro(string prefixText, int count, string contextKey)
        {
            List<string> txtItems = new List<string>();
            if (prefixText.Length >= 3)
            {
                DataTable dt = new ConsultaLogradourosDAL().AutoCompleteLogradouros(prefixText.ToUpper());
                foreach (DataRow row in dt.Rows)
                {
                    txtItems.Add(row["NOM_LOG"].ToString().ToUpper() + " - " + row["COD_LOG"].ToString().ToUpper());
                }
            }
            return txtItems.ToArray();
        }
        
        protected void txtNomLog_TextChanged(object sender, EventArgs e)
        {
            if (txtNomLog.Text.Contains(" - "))
            {
                string nome_log = txtNomLog.Text;
                int posicaoCaractere = nome_log.LastIndexOf("- ");
                string conteudoAntes = nome_log.Substring(0, posicaoCaractere).Trim();
                nome_log = nome_log.Substring(posicaoCaractere + 1);
                txtCodLog.Text = nome_log.Trim();
                txtNomLog.Text = conteudoAntes;
                ViewState["NomLogSel"] = conteudoAntes;
            }
            else if (!string.Equals(txtNomLog.Text.Trim(), Convert.ToString(ViewState["NomLogSel"]).Trim(), StringComparison.OrdinalIgnoreCase))
            {
                txtCodLog.Text = string.Empty;
                ddlBairro.Items.Clear();
            }
            if (txtCodLog.Text != "") CarregarBairros(txtCodLog.Text);
            descerpag(1000);
            ScriptManager.RegisterStartupScript(this, GetType(), "esconderLoading", "esconderLoading();", true);
        }

        protected void txtNumLogradouro_TextChanged(object sender, EventArgs e)
        {
            descerpag(1000);
            ScriptManager.RegisterStartupScript(this, GetType(), "esconderLoading", "esconderLoading();", true);
        }

        private void CarregarBairros(string codLog)
        {
            DataTable dt1 = new ConsultaBairrosDAL().ComboBairrosRua(codLog);
            ddlBairro.DataSource = dt1;
            ddlBairro.DataBind();
            ddlBairro.Items.Insert(0, new ListItem("Selecione", ""));
        }

        protected void btnMapa_Click(object sender, EventArgs e)
        {
            if (divMapa.Visible && divEditar.Visible)
            {
                divEditar.Visible = true;
                divMapa.Visible = false;
                divBotoesMapa.Visible = false;

                txtNomBanco.Enabled = true;
                txtDscBanco.Enabled = true;
                txtDscFuncionamento.Enabled = true;
                txtNumTelefone.Enabled = true;
                txtNomLog.Enabled = true;
                txtNumLogradouro.Enabled = true;
                ddlBairro.Enabled = true;
                ddlAtivo.Enabled = true;
                txtDscLatitude.Enabled = true;
                txtDscLongitude.Enabled = true;

                btnAcaoDireta.Visible = true;
                btnAcaoMapa.Visible = true;
                btnAcao.Visible = false;
                btnAlertRadio.Visible = true;
                hdfSelecao.Value = "";
                lblEnderecoAproximado.Visible = false;
                ScriptManager.RegisterStartupScript(this, GetType(), "esconderLoading", "esconderLoading();", true);
            }
            else if (divEditar.Visible)
            {
                if (hdfSelecao.Value != "undefined" && ValidaParaMapa())
                {
                    divEditar.Visible = true;
                    divMapa.Visible = true;
                    divBotoesMapa.Visible = true;
                    btnAcaoMapa.Visible = true;
                    btnAcaoDireta.Visible = false;

                    txtNomBanco.Enabled = false;
                    txtDscBanco.Enabled = false;
                    txtDscFuncionamento.Enabled = false;
                    txtNumTelefone.Enabled = false;
                    txtNomLog.Enabled = false;
                    txtNumLogradouro.Enabled = false;
                    ddlBairro.Enabled = false;
                    ddlAtivo.Enabled = false;
                    txtDscLatitude.Enabled = false;
                    txtDscLongitude.Enabled = false;

                    descerpag(1000);
                    btnAcao.Visible = false;
                    btnConfirmar.Visible = false;
                    btnAlertRadio.Visible = false;
                    LatLong();
                    MostrarEnderecoAproximado();
                    MostrarAvisoEndereco();
                    ScriptManager.RegisterStartupScript(this, GetType(), "esconderLoading", "esconderLoading();", true);
                }
            }
        }
        
        protected void btnAcao_Click(object sender, EventArgs e)
        {
            if (!Valida()) {
                ScriptManager.RegisterStartupScript(this, GetType(), "esconderLoading", "esconderLoading();", true);
                return;
            }
            btnMapa_Click(sender, e);
        }

        protected void btnAcaoMapa_Click(object sender, EventArgs e)
        {
            Formatacao formatacao = new Formatacao();

            BancoAlimentosInfo Info = new BancoAlimentosInfo();
            Info.ID = txtID.Text;
            Info.NomBanco = txtNomBanco.Text;
            Info.DscBanco = txtDscBanco.Text;
            Info.DscFuncionamento = txtDscFuncionamento.Text;
            Info.NumTelefone = txtNumTelefone.Text;
            Info.NomLog = txtNomLog.Text;
            Info.CodLog = txtCodLog.Text;
            Info.NumLog = txtNumLogradouro.Text;
            Info.CodBairro = ddlBairro.SelectedValue;
            Info.IndAtivo = (divAtivo.Visible && ddlAtivo.SelectedValue != "-1") ? ddlAtivo.SelectedValue : "S";
            Info.DscLatitude = formatacao.FormataCoordenadas(txtDscLatitude.Text);
            Info.DscLongitude = formatacao.FormataCoordenadas(txtDscLongitude.Text);
            // [SIGA-CORRECAO-20261019] "Alterar/Adicionar" direto (sem passar pelo Ver Mapa) deixa o hdfSelecao vazio e o package
            // (CASE UPPER(P_TPO_GEOMETRIA) sem ELSE) levantava ORA-06592. Define o tipo pelo que esta preenchido.
            Info.TpoGeometria = TipoGeometriaParaGravar(Info);
            Info.CepDigital = CepDigital.CodificarCurto(txtDscLatitude.Text, txtDscLongitude.Text);

            switch (txtTipo.Text)
            {
                case "Adicionar":
                    new BancoAlimentosDAL().Incluir(Info);
                    ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                    "Swal.fire('Sucesso!', 'Inclusão efetuada com sucesso', 'success')", true);
                    break;
                case "Atualizar":
                    new BancoAlimentosDAL().Alterar(Info);
                    ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                    "Swal.fire('Sucesso!', 'Alteração efetuada com sucesso', 'success')", true);
                    break;
            }

            lblTitulo.Text = "Gerenciar Banco de Alimentos";
            LimparCampos();
            CarregarGrid();
            divListar.Visible = true;
            divEditar.Visible = false;
            divMapa.Visible = false;
            divBotoesMapa.Visible = false;
            btnAcao.Visible = true;
            btnAlertRadio.Visible = true;
            ScriptManager.RegisterStartupScript(this, GetType(), "esconderLoading", "esconderLoading();", true);
        }
        
        // [SIGA-CORRECAO-20261019] Tipo de geometria a enviar ao package. Se o usuario escolheu pelo Ver Mapa / Cep Digital, vale o
        // hdfSelecao (LatLong ou LogNum). No salvar direto (hdfSelecao vazio): coordenada valida preenchida => LatLong;
        // senao logradouro + numero => LogNum. Mesma regra usada em Valida() e SemEnderecoOficial().
        private string TipoGeometriaParaGravar(BancoAlimentosInfo info)
        {
            string tpo = hdfSelecao.Value;
            if (tpo == "LatLong" || tpo == "LogNum") return tpo;

            bool temCoordenada = txtDscLatitude.Text.Length > 5 && txtDscLatitude.Text != "-23,"
                              && txtDscLongitude.Text.Length > 5 && txtDscLongitude.Text != "-46,";
            if (temCoordenada) return "LatLong";
            if (!string.IsNullOrWhiteSpace(info.CodLog) && !string.IsNullOrWhiteSpace(info.NumLog)) return "LogNum";
            return tpo;
        }

        protected void btnOkMapa_Click(object sender, EventArgs e)
        {
            latitude = txtDscLatitude.Text;
            longitude = txtDscLongitude.Text;
            PreencherEnderecoPeloPonto();
            ScriptManager.RegisterStartupScript(this, GetType(), @"mostrarMapa", "document.getElementById('" + btnAcao.ClientID + @"').click();", true);
        }

        protected void btnCliqueMapa_Click(object sender, EventArgs e)
        {
            ScriptManager.RegisterStartupScript(this, GetType(), @"AbrirModal", "openModal();", true);
            ScriptManager.RegisterStartupScript(this, GetType(), "esconderLoading", "esconderLoading();", true);
        }

        protected void btnDesativar_Click(object sender, EventArgs e)
        {
            string hdhConfirmacao = txtConfirmacao.Value;
            if (hdhConfirmacao == "Sim")
                Deletar();
            else if (hdhConfirmacao == "Nao")
                NaoDeletou();
        }
        
        // NOVO: Ação de botão invisível para reativar
        protected void btnReativar_Click(object sender, EventArgs e)
        {
            string hdhConfirmacao = txtConfirmacao.Value;
            if (hdhConfirmacao == "Sim")
                Reativar();
            else if (hdhConfirmacao == "Nao")
                NaoDeletou();
        }

        private void LimparCampos()
        {
            txtNomBanco.Text = string.Empty;
            txtDscBanco.Text = string.Empty;
            txtDscFuncionamento.Text = string.Empty;
            txtNumTelefone.Text = string.Empty;
            txtNomLog.Text = string.Empty;
            ViewState["NomLogSel"] = null;
            txtCodLog.Text = string.Empty;
            txtNumLogradouro.Text = string.Empty;
            ddlBairro.SelectedIndex = -1;
            ddlAtivo.SelectedIndex = -1;
            hdfSelecao.Value = string.Empty;
            txtDscLatitude.Text = "-23,";
            txtDscLongitude.Text = "-46,";
            lblEnderecoAproximado.Visible = false;

            txtNomBanco.Enabled = true;
            txtDscBanco.Enabled = true;
            txtDscFuncionamento.Enabled = true;
            txtNumTelefone.Enabled = true;
            txtNomLog.Enabled = true;
            txtNumLogradouro.Enabled = true;
            ddlBairro.Enabled = true;
            ddlAtivo.Enabled = true;
            txtDscLatitude.Enabled = true;
            txtDscLongitude.Enabled = true;
            ddlBairro.Items.Clear();
        }

        private bool ValidaParaMapa()
        {
            Validacao validador = new Validacao();
            if (hdfSelecao.Value == "LatLong")
            {
                Formatacao f = new Formatacao();
                if (!CoordenadaCompleta(f.FormataCoordenadas(txtDscLatitude.Text), 90) ||
                    !CoordenadaCompleta(f.FormataCoordenadas(txtDscLongitude.Text), 180))
                {
                    ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                    "swalPadrao('Atenção!', 'Informe a latitude e a longitude completas (ex.: -23,6543 e -46,5321) ou use a opção Clique no mapa.', 'warning')", true);
                    ScriptManager.RegisterStartupScript(this, GetType(), "esconderLoading", "esconderLoading();", true);
                    return false;
                }
                return true;
            }
            if (hdfSelecao.Value == "LogNum")
            {
                if (!validador.ValidaTXT(this, txtNomLog, "O nome do logradouro deve ser informado.")) return false;
                if (!validador.ValidaTXT(this, txtNumLogradouro, "O número do logradouro deve ser informado.")) return false;
                if (!validador.ValidaTXT(this, txtCodLog, "Selecione o logradouro na lista de sugestões.")) return false;
                return true;
            }
            return Valida();
        }

        private bool Valida()
        {
            Validacao validador = new Validacao();
            if (txtTipo.Text == "Atualizar")
            {
                if (!validador.ValidaTXT(this, txtID, "ID deve ser Informado.")) return false;
                if (!validador.ValidaDDL(this, ddlAtivo, "Informe se o registro está ativo ou não.")) return false;
            }
            if (hdfSelecao.Value == "LogNum")
            {
                if (!validador.ValidaTXT(this, txtNomLog, "O nome do logradouro deve ser informado.")) return false;
                if (!validador.ValidaTXT(this, txtNumLogradouro, "O número do logradouro deve ser informado.")) return false;
                if (!validador.ValidaTXT(this, txtCodLog, "O nome do logradouro deve ser informado.")) return false;
            }
            else if (hdfSelecao.Value == "LatLong")
            {
                if (!validador.ValidaTXT(this, txtDscLatitude, "A latitude deve ser informada.")) return false;
                if (!validador.ValidaTXT(this, txtDscLongitude, "A longitude deve ser informada.")) return false;
            }
            
            bool semEnd = SemEnderecoOficial();
            if (semEnd && string.IsNullOrEmpty(CepDigital.CodificarCurto(txtDscLatitude.Text, txtDscLongitude.Text)))
            {
                ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                "swalPadrao('Atenção!', 'A latitude/longitude está incompleta ou fora de Santo André. Confira o ponto ou o Cep Digital.', 'warning')", true);
                return false;
            }

            bool isLatLong = (hdfSelecao.Value == "LatLong") || (txtTipo.Text == "Atualizar" && txtDscLatitude.Text.Length > 5 && txtDscLatitude.Text != "-23,");

            if (!validador.ValidaTXT(this, txtNomBanco, "O nome do banco deve ser informado.")) return false;
            if (!validador.ValidaTXT(this, txtDscBanco, "A descrição do banco deve ser informado.")) return false;
            if (!validador.ValidaTXT(this, txtDscFuncionamento, "A descrição do Funcionamento deve ser informada.")) return false;
            if (!validador.ValidaTXT(this, txtNumTelefone, "O número de Telefone deve ser informado.")) return false;
            // Telefone(s), separados por "/": cada um precisa ter DDD + 8 dígitos (fixo) ou DDD + 9 dígitos (celular, começando com 9)
            foreach (string telefone in txtNumTelefone.Text.Split('/'))
            {
                string digitosTel = new string(telefone.Where(char.IsDigit).ToArray());
                if (digitosTel.Length == 0) continue;
                bool telefoneOk = digitosTel.Length == 10 || (digitosTel.Length == 11 && digitosTel[2] == '9');
                if (!telefoneOk)
                {
                    ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                    "swalPadrao('Atenção!', 'Telefone inválido. Informe o DDD + 8 dígitos (fixo) ou 9 dígitos (celular).', 'warning')", true);
                    return false;
                }
            }
            if (!semEnd && !isLatLong && !validador.ValidaTXT(this, txtNomLog, "O logradouro deve ser informado.")) return false;
            if (!semEnd && !isLatLong && !validador.ValidaTXT(this, txtNumLogradouro, "O número do logradouro deve ser informado.")) return false;
            if (!semEnd && !isLatLong && !validador.ValidaDDL(this, ddlBairro, "O bairro deve ser informado.")) return false;
            if (!semEnd && !isLatLong && !validador.ValidaTXT(this, txtCodLog, "O logradouro deve ser selecionado na lista de sugestões.")) return false;

            return true;
        }

        private void Deletar()
        {
            ClientScript.RegisterClientScriptBlock(GetType(), "alert",
            "Swal.fire('Sucesso!', 'Equipamento desativado com sucesso!', 'success')", true);
            new BancoAlimentosDAL().Deletar(txtID.Text);
            lblTitulo.Text = "Gerenciar Banco de Alimentos";
            divListar.Visible = true;
            divEditar.Visible = false;
            divMapa.Visible = false;
            divBotoesMapa.Visible = false;
            CarregarGrid();
            LimparCampos();
            ScriptManager.RegisterStartupScript(this, GetType(), "esconderLoading", "esconderLoading();", true);
        }
        
        // NOVO: Ativar registro e re-exibir na grid
        private void Reativar()
        {
            ClientScript.RegisterClientScriptBlock(GetType(), "alert",
            "Swal.fire('Sucesso!', 'Equipamento ativado com sucesso!', 'success')", true);
            
            BancoAlimentosInfo Info = new BancoAlimentosDAL().Selecionar(txtID.Text);
            if (Info == null)
            {
                ClientScript.RegisterClientScriptBlock(GetType(), "alert", "swalPadrao(\'Atenção!\', \'Registro não encontrado. Ele pode ter sido excluído por outro usuário.\', \'warning\')", true);
                CarregarGrid();
                divListar.Visible = true;
                divEditar.Visible = false;
                divMapa.Visible = false;
                if(divBotoesMapa != null) divBotoesMapa.Visible = false;
                ScriptManager.RegisterStartupScript(this, GetType(), "esconderLoading", "esconderLoading();", true);
                return;
            }
            if (Info != null)
            {
                Info.IndAtivo = "S";
                string cepSalvo = (string.IsNullOrEmpty(Info.ID) ? string.Empty : CalculoGeometriaDAL.ObterCepDigital(Info.ID));
                new BancoAlimentosDAL().Alterar(Info);
            }
            
            lblTitulo.Text = "Gerenciar Banco de Alimentos";
            divListar.Visible = true;
            divEditar.Visible = false;
            divMapa.Visible = false;
            divBotoesMapa.Visible = false;
            CarregarGrid();
            LimparCampos();
            ScriptManager.RegisterStartupScript(this, GetType(), "esconderLoading", "esconderLoading();", true);
        }

        private void NaoDeletou()
        {
            ClientScript.RegisterClientScriptBlock(GetType(), "alert",
            "Swal.fire('Cancelado', 'Seu item está seguro :)', 'info');", true);
            lblTitulo.Text = "Gerenciar Banco de Alimentos";
            divListar.Visible = true;
            divEditar.Visible = false;
            divMapa.Visible = false;
            divBotoesMapa.Visible = false;
            CarregarGrid();
            LimparCampos();
            ScriptManager.RegisterStartupScript(this, GetType(), "esconderLoading", "esconderLoading();", true);
        }

        public void descerpag(int n)
        {
            ScriptManager.RegisterStartupScript(this, GetType(), "scrollDown", $"window.scrollBy(0,{n});", true);
        }

        private void LatLong()
        {
            string txtLatLong = hdfSelecao.Value;
            if (txtLatLong == "LogNum")
            {
                if (int.TryParse(txtCodLog.Text, out int codLog) && int.TryParse(txtNumLogradouro.Text, out int numLog))
                {
                    DataTable dt = new WebServiceDAL().RetornaLatLongEndereco(codLog, numLog);
                    if (dt != null && dt.Rows.Count > 0)
                    {
                        latitude = dt.Rows[0]["Latitude"].ToString();
                        longitude = dt.Rows[0]["Longitude"].ToString();
                        txtDscLatitude.Text = latitude;
                        txtDscLongitude.Text = longitude;
                    }
                    else
                    {
                        ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                        "Swal.fire('Atenção!', 'Nenhum registro encontrado.', 'warning')", true);
                    }
                }
                else
                {
                    ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                    "Swal.fire('Atenção!', 'O endereço não foi encontrado.', 'warning')", true);
                }
            }
            else if (txtLatLong == "LatLong")
            {
                Formatacao formatacao = new Formatacao();
                latitude = formatacao.FormataCoordenadas(txtDscLatitude.Text);
                longitude = formatacao.FormataCoordenadas(txtDscLongitude.Text);
            }
        }

        protected void ddlAtivo_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (ddlAtivo.SelectedItem.Value == "S")
            {
                ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                "Swal.fire('Atenção!', 'Ao ativar este registro, ele voltará a aparecer no mapa.', 'warning')", true);
            }
            descerpag(400);
        }

        private static bool CoordenadaCompleta(string valor, double limite)
        {
            if (string.IsNullOrWhiteSpace(valor)) return false;
            string ponto = valor.Trim().Replace(',', '.');
            if (ponto.EndsWith(".")) return false;
            return double.TryParse(ponto, NumberStyles.AllowLeadingSign | NumberStyles.AllowDecimalPoint,
                                   CultureInfo.InvariantCulture, out double d) && Math.Abs(d) <= limite;
        }

        private static string SemAcento(string s)
        {
            if (string.IsNullOrEmpty(s)) return string.Empty;
            string n = s.Normalize(NormalizationForm.FormD);
            StringBuilder sb = new StringBuilder();
            foreach (char c in n)
                if (CharUnicodeInfo.GetUnicodeCategory(c) != UnicodeCategory.NonSpacingMark) sb.Append(c);
            return sb.ToString().Trim().ToUpperInvariant();
        }

        private static string NormalizaBairro(string s)
        {
            string x = SemAcento(s).Replace('.', ' ').Replace('-', ' ');
            string[] partes = x.Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
            for (int i = 0; i < partes.Length; i++)
            {
                switch (partes[i])
                {
                    case "VL": partes[i] = "VILA"; break;
                    case "JD": partes[i] = "JARDIM"; break;
                    case "PQ": partes[i] = "PARQUE"; break;
                    case "CJ": case "CONJ": partes[i] = "CONJUNTO"; break;
                    case "RES": partes[i] = "RESIDENCIAL"; break;
                    case "STA": partes[i] = "SANTA"; break;
                    case "STO": partes[i] = "SANTO"; break;
                }
            }
            return string.Join(" ", partes);
        }

        private bool SemEnderecoOficial()
        {
            bool viaCepDigital = hdfSelecao.Value == "LatLong";
            bool gravadoAnteriormenteSemRua = txtTipo.Text == "Atualizar" && txtDscLatitude.Text.Length > 5 && txtDscLatitude.Text != "-23,";
            
            return (viaCepDigital || gravadoAnteriormenteSemRua)
                && string.IsNullOrWhiteSpace(txtCodLog.Text)
                && string.IsNullOrWhiteSpace(txtNomLog.Text);
        }

        private void LimparEnderecoOficial()
        {
            txtCodLog.Text = string.Empty;
            txtNomLog.Text = string.Empty;
            ViewState["NomLogSel"] = null;
            txtNumLogradouro.Text = string.Empty;
            ddlBairro.Items.Clear();
        }

        private void MostrarCepDigitalNoCampo(string codigoCurtoOuCompleto)
        {
            string completo = CepDigital.Completar(codigoCurtoOuCompleto);
            if (string.IsNullOrEmpty(completo)) return;
            ScriptManager.RegisterStartupScript(this, GetType(), "cepDigitalCampo",
                "(function(){var c=document.getElementById('txtPlusCode'); if (c) { c.value = '" + HttpUtility.JavaScriptStringEncode(completo) + "'; }})();", true);
        }

        private void MostrarEnderecoAproximado()
        {
            string enderecoAproximado = new CalculoGeometriaDAL().ObterEnderecoProximoTexto(latitude, longitude);
            string cepDigital = CepDigital.CodificarCompleto(latitude, longitude);
            string texto = string.Empty;
            if (!string.IsNullOrWhiteSpace(enderecoAproximado))
            {
                texto = "\U0001F4CD Próximo à " + Server.HtmlEncode(enderecoAproximado);
                if (!string.IsNullOrWhiteSpace(cepDigital)) texto += " &middot; Cep Digital: " + Server.HtmlEncode(cepDigital);
                lblEnderecoAproximado.ToolTip = "Referência aproximada (lote mais próximo do ponto). Não substitui o endereço informado.";
            }
            else if (!string.IsNullOrWhiteSpace(cepDigital))
            {
                texto = "\U0001F4CD Sem endereço oficial a até 200 m &middot; Cep Digital: " + Server.HtmlEncode(cepDigital);
                lblEnderecoAproximado.ToolTip = "Local sem endereço oficial: será gravado com a coordenada e o Cep Digital.";
            }

            if (!string.IsNullOrEmpty(texto))
            {
                lblEnderecoAproximado.Text = texto;
                lblEnderecoAproximado.Visible = true;
                MostrarCepDigitalNoCampo(cepDigital);
            }
            else
            {
                lblEnderecoAproximado.Visible = false;
            }
        }

        private void PreencherEnderecoPeloPonto()
        {
            ViewState["AvisoEndereco"] = null;
            Formatacao formatacao = new Formatacao();
            DataTable dt = new CalculoGeometriaDAL().ObterEnderecoPorPonto(
                formatacao.FormataCoordenadas(txtDscLatitude.Text),
                formatacao.FormataCoordenadas(txtDscLongitude.Text));

            if (dt == null || dt.Rows.Count == 0)
            {
                LimparEnderecoOficial();
                return;
            }

            DataRow dr = dt.Rows[0];
            string codLog = dr["COD_LOGRADOURO"].ToString().Trim();
            string nomLog = dr["NOM_LOGRADOURO"].ToString().Trim().ToUpperInvariant();
            txtCodLog.Text = codLog;
            txtNomLog.Text = nomLog;
            ViewState["NomLogSel"] = nomLog;

            decimal numeroAproximado;
            txtNumLogradouro.Text = decimal.TryParse(dr["NUM_APROXIMADO"].ToString(), out numeroAproximado) && numeroAproximado > 0
                ? Convert.ToInt64(numeroAproximado).ToString(CultureInfo.InvariantCulture)
                : string.Empty;

            CarregarBairros(codLog);
            string nomeBairro = dr["NOM_BAIRRO"].ToString().Trim();
            ListItem achado = null;
            foreach (ListItem item in ddlBairro.Items)
            {
                if (item.Value != "" && NormalizaBairro(item.Text) == NormalizaBairro(nomeBairro))
                {
                    achado = item;
                    break;
                }
            }
            ddlBairro.ClearSelection();
            if (achado != null) achado.Selected = true;
            ViewState["AvisoEndereco"] = null;
        }

        private void MostrarAvisoEndereco()
        {
            string aviso = Convert.ToString(ViewState["AvisoEndereco"]);
            if (string.IsNullOrEmpty(aviso)) return;
            ViewState["AvisoEndereco"] = null;
            ClientScript.RegisterClientScriptBlock(GetType(), "alertEndereco",
                "swalPadrao('Atenção!', '" + HttpUtility.JavaScriptStringEncode(aviso) + "', 'warning')", true);
        }
    }
}