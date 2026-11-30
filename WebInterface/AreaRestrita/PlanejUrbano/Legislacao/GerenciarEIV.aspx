<%@ Page Title="" Language="C#" MasterPageFile="~/AreaRestrita/Portal.Master" AutoEventWireup="true" CodeBehind="GerenciarEIV.aspx.cs" Inherits="WebInterface.AreaRestrita.PlanejUrbano.Legislacao.GerenciarEIV" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>
<%@ Register Src="~/AreaRestrita/Controles/BotaoSair.ascx" TagName="BotaoSair" TagPrefix="uc" %>
<%@ Register Src="~/AreaRestrita/Controles/BotaoVoltar.ascx" TagName="BotaoVoltar" TagPrefix="uc" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
<form id="frmMasterPortal" method="post" runat="server">
    <asp:ScriptManager ID="ScriptManager1" runat="server" EnablePageMethods="true"></asp:ScriptManager>

    <div id="loading" class="loadingDiv">
        <div id="loadingMessage"></div>  
    </div>

    <div class="row">
        <div class="col-50" style="text-align:left;">
            <uc:BotaoVoltar ID="BotaoVoltar" runat="server" Modo="visibilidade" />
        </div>
        <div class="col-50" style="text-align:right;">
            <uc:BotaoSair runat="server" ID="BotaoSair1" />
        </div>
    </div>

<div class="AreaNaveg">
    <div class="row">
        <div class="col-100">
            <h2 class="Titulo" style="text-align: center;"><br /><asp:Label CssClass="Titulo" ID="lblTitulo" runat="server"></asp:Label></h2>

            <div class="row" id="divListar" runat="server" clientidmode="Static">
                <div class="col-100" style="text-align: right; padding-bottom: 5px;">
                    <asp:Button ID="btnAdicionar" runat="server" CssClass="botao" Text="Novo registro"
                        onkeypress="javascript:return handleEnter(this, event);" TabIndex="1" CausesValidation="False"
                        OnClick="btnAdicionar_Click" AccessKey="A" ToolTip="Adicionar (Alt + A)" />
                </div>
                <div class="col-100" style="text-align: right;">
                    <%--Datatable iniciar--%>
                    <table id="TabelaDados1" class="display DtaGrid DtaGridTable" data-hf-acao="<%= hfAcao1.ClientID %>" data-hf-id="<%= hfIdRegistro1.ClientID %>" data-botao="<%= btnTabelaDados1.ClientID %>" style="width: 100%;">
                        <thead>
                            <tr>
                                <th class="no-sort coluna-icone"></th>
                                <!-- Editar -->
                                <th class="no-sort coluna-icone"></th>
                                <!-- Excluir -->
                                <th>Ano do Processo</th>
                                <th>Número do Processo</th>
                                <th>Status do Processo</th>
                                <th>Endereço</th>
                            </tr>
                        </thead>
                        <tbody>
                            <asp:Repeater ID="rptTabelaDados1" runat="server">
                                <ItemTemplate>
                                    <tr data-id='<%# Eval("ID") %>'>
                                        <td>
                                            <img src="../../../Includes/Icones/ico_Editar.png" class="action-icon" data-action="editar" title="Editar" style="cursor: pointer;" /></td>
                                        <td>
                                            <img src="../../../Includes/Icones/ico_Excluir.png" class="action-icon" data-action="excluir" title="Excluir" style="cursor: pointer;" /></td>
                                        <td><%# Eval("NUM_ANO_PROCESSO") %></td>
                                        <td><%# Eval("NUM_PROCESSO") %></td>
                                        <td><%# Eval("DSC_STATUS") %></td>
                                        <td><%# Eval("ENDERECO") %></td>
                                    </tr>
                                </ItemTemplate>
                            </asp:Repeater>
                        </tbody>
                    </table>
                    <asp:HiddenField ID="hfAcao1" runat="server" />
                    <asp:HiddenField ID="hfIdRegistro1" runat="server" />
                    <asp:Button ID="btnTabelaDados1" runat="server" OnClick="btnTabelaDados1_Click" Style="display: none;" />
                    <%--Datatable Final - Não incluir nenhum componente entre Datatable iniciar e final--%>
                </div>
            </div>

            <div class="row" id="divEditar" runat="server" clientidmode="Static">
                <div class="col-20" style="text-align: left; font-weight: bold; padding-top: 30px;">Classificação Fiscal:</div>
                <div class="col-80" style="text-align: left;">
                    <asp:TextBox ID="txtSetor" runat="server" cssclass="caixa_texto_restrita" TabIndex="1" maxlength="2"  
                        width="6%" onkeypress="javascript:return handleEnter(this, event);" style="text-align:center;"></asp:TextBox>&nbsp;.
                    <asp:TextBox ID="txtQuadra" runat="server" cssclass="caixa_texto_restrita" TabIndex="2" maxlength="3"  
                        width="6%" onkeypress="javascript:return handleEnter(this, event);" style="text-align:center;"></asp:TextBox>&nbsp;.
                    <asp:TextBox ID="txtLote" runat="server" cssclass="caixa_texto_restrita" TabIndex="3" maxlength="3"  
                        width="6%" onkeypress="javascript:return handleEnter(this, event);" style="text-align:center;"></asp:TextBox>
                    <asp:Button ID="btnConfirmar" runat="server" CssClass="botao" Text="OK" Width="100px"
                        CausesValidation="False" OnClick="btnConfirmar_Click" TabIndex="4" AccessKey="O" ToolTip="Pesquisar Informações da EIV's (ALT + P)" OnClientClick="mostrarLoading()"/>
                </div>

                <div class="row" id="divResultado" runat="server" clientidmode="Static">

                    <asp:TextBox ID="txtID" runat="server" CssClass="DataGridOcultaID"></asp:TextBox>
                    <asp:TextBox ID="txtTipo" runat="server" CssClass="DataGridOcultaID"></asp:TextBox>

                    <div class="col-50" style="display:flex; align-items:center; padding-bottom:0; padding-top:0; gap:15px;">
                        <div class="col-40" style="text-align: left; font-weight: bold; padding:0;">Número do Processo:</div>
                        <div class="col-60" style="text-align: left; padding-left: 0; padding-right: 0;">
                            <asp:TextBox ID="txtNumProcesso" runat="server" Width="100%" CssClass="caixa_texto_restrita" MaxLength="50" placeholder="Digite o número do processo" TabIndex="5" onkeypress="javascript:return handleEnter(this, event);" onkeyup="formataInteiro(this,event)"></asp:TextBox>
                        </div>
                    </div>

                    <div class="col-50" style="display:flex; align-items:center; padding-bottom:0; padding-top:0;">
                        <div class="col-40" style="text-align: center; font-weight: bold; padding:0;">Ano do Processo:</div>
                        <div class="col-60" style="text-align: left; padding-right:0;">
                            <asp:TextBox ID="txtAnoProcesso" runat="server" Width="100%" CssClass="caixa_texto_restrita" MaxLength="4" placeholder="Digite o ano do processo" TabIndex="6" onkeypress="javascript:return handleEnter(this, event);" onkeyup="formataInteiro(this,event)"></asp:TextBox>
                        </div>
                    </div>

                    <div class="col-20" style="text-align: left; font-weight: bold;padding-top:30px">Data de Protocolo:</div>
                    <div class="col-80" style="text-align: left;">
                        <asp:TextBox ID="txtDtaProtocolo" runat="server" Width="36%" CssClass="caixa_texto_restrita" placeholder="Exemplo: 15/02/2023" onkeyup="formataData(this,event)" MaxLength="10" TabIndex="7" onkeypress="javascript:return handleEnter(this, event);"></asp:TextBox>
                        <cc1:CalendarExtender ID="CalendarExtender1" runat="server" TargetControlID="txtDtaProtocolo" Format="dd/MM/yyyy"></cc1:CalendarExtender>
                    </div>

                    <div class="col-20" style="text-align: left;font-weight: bold;padding-top: 30px;">Interessado:</div>
                    <div class="col-80" style="text-align: left;">
                        <asp:TextBox ID="txtDscInteressado" runat="server" CssClass="caixa_texto_restrita" MaxLength="40" placeholder="Digite o nome do interessado" TabIndex="8" onkeypress="javascript:return handleEnter(this, event);"></asp:TextBox>
                    </div>

                    <div class="col-20" style="text-align: left;font-weight: bold;padding-top: 30px;">Nome do Logradouro:</div>
                    <div class="col-80" style="text-align: left;">
                        <asp:TextBox ID="txtNomLog" runat="server" Width="36%" CssClass="caixa_texto_restrita" OnTextChanged="txtNomLog_TextChanged" onchange="mostrarLoading()" MaxLength="200" placeholder="Digite apenas o nome do logradouro" TabIndex="9" onkeypress="javascript:return handleEnter(this, event);" AutoPostBack="true"></asp:TextBox>
                        <cc1:AutoCompleteExtender ID="AutoCompleteExtender1" TargetControlID="txtNomLog" runat="server"
                        ServiceMethod="GetCompletionLogradouro" UseContextKey="True" />
                        <asp:TextBox ID="txtCodLog" runat="server" Visible="false"></asp:TextBox>
                    </div>

                    <div class="col-20" style="text-align: left;font-weight: bold;padding-top: 30px;">Número do Logradouro:</div>
                    <div class="col-80" style="text-align: left;">
                        <asp:TextBox ID="txtNumLog" runat="server" Width="18%" Style="margin-right:1%;" CssClass="caixa_texto_restrita" MaxLength="20" placeholder="Somente número" onkeyup="formataInteiro(this,event)" TabIndex="10" onchnage="mostrarLoading()" onkeypress="javascript:return handleEnter(this, event);"></asp:TextBox>
                        <asp:ImageButton id="imgBtnInfo" runat='server' ImageUrl="~/Includes/Icones/ico_Info.png" OnClick="imgBtnInfo_Click" ToolTip="Ajuda" />
                    </div>

                    <div class="col-20" style="text-align: left;font-weight: bold;padding-top: 30px;">Bairro do Equipamento:</div>
                    <div class="col-80" style="text-align: left;">
                        <asp:DropDownList ID="ddlBairro" runat="server" CssClass="ComboBox"
                            DataTextField="DSC" DataValueField="COD" Width="36%" TabIndex="11">
                        </asp:DropDownList>
                    </div>

                    <div class="col-20" style="text-align: left;font-weight: bold;padding-top: 30px;">Tipo de Uso:</div>
                    <div class="col-80" style="text-align:left;">
                        <asp:DropDownList ID="ddlTpoUso"  runat="server" cssclass="ComboBox" width="18%" 
                            TabIndex="12" OnSelectedIndexChanged="ddlTpoUso_SelectedIndexChanged" AutoPostBack="true">
                            <asp:ListItem Value="-1">Selecione</asp:ListItem>
                            <asp:ListItem Value="Residencial">Residencial</asp:ListItem>
                            <asp:ListItem Value="Não Residencial">Não Residencial</asp:ListItem>
                        </asp:DropDownList>
			        </div>

                    <div class="col-50" style="display:flex; align-items:center; padding-bottom:0; padding-top:0; gap:15px;">
                        <div class="col-40" style="text-align: left; font-weight: bold; padding:0;">Atividade:</div>
                        <div class="col-60" style="text-align: left; padding-left: 0; padding-right: 0;">
                            <asp:DropDownList ID="ddlAtividade"  runat="server" cssclass="ComboBox" width="100%" TabIndex="13">
                                <asp:ListItem Value="-1">Selecione</asp:ListItem>
                                <asp:ListItem Value="Serviços">Serviços</asp:ListItem>
                                <asp:ListItem Value="Comercial">Comercial</asp:ListItem>
                                <asp:ListItem Value="Misto">Misto</asp:ListItem>
                                <asp:ListItem Value="Residencial">Residencial</asp:ListItem>
                                <asp:ListItem Value="Industrial">Industrial</asp:ListItem>
                            </asp:DropDownList>
                        </div>
                    </div>

                    <div class="col-50" style="display:flex; align-items:center; padding-bottom:0; padding-top:0;">
                        <div class="col-40" style="text-align: center; font-weight: bold; padding:0;">Tipologia:</div>
                        <div class="col-60" style="text-align: left; padding-right:0;">
                            <asp:DropDownList ID="ddlTipologia"  runat="server" cssclass="ComboBox" width="100%" TabIndex="14">
                                <asp:ListItem Value="-1">Selecione</asp:ListItem>
                                <asp:ListItem Value="Vertical">Vertical</asp:ListItem>
                                <asp:ListItem Value="Horizontal">Horizontal</asp:ListItem>
                            </asp:DropDownList>
                        </div>
                    </div>

                    <div class="col-50" style="display:flex; align-items:center; padding-bottom:0; padding-top:0; gap:15px;">
                        <div class="col-40" style="text-align: left; font-weight: bold; padding:0;">Área do Lote(m²):</div>
                        <div class="col-60" style="text-align: left; padding-left: 0; padding-right: 0;">
                            <asp:TextBox ID="txtNumAreaLote" runat="server" Width="100%" CssClass="caixa_texto_restrita" MaxLength="50" placeholder="Digite a área do lote" TabIndex="15" onkeypress="javascript:return handleEnter(this, event);"></asp:TextBox>
			            </div>
                    </div>

                    <div class="col-50" style="display:flex; align-items:center; padding-bottom:0; padding-top:0;">
                        <div class="col-40" style="text-align: center; font-weight: bold; padding:0;">Área Construída(m²):</div>
                        <div class="col-60" style="text-align: left; padding-right:0;">
                            <asp:TextBox ID="txtNumAreaConstruida" runat="server" Width="100%" CssClass="caixa_texto_restrita" MaxLength="50" placeholder="Digite a área construída" TabIndex="16" onkeypress="javascript:return handleEnter(this, event);"></asp:TextBox>
			            </div>
                    </div>

                    <div class="col-50" style="display:flex; align-items:center; padding-bottom:0; padding-top:0; gap:15px;">
                        <div class="col-40" style="text-align: left; font-weight: bold; padding:0;">Número da Vaga:</div>
                        <div class="col-60" style="text-align: left; padding-left: 0; padding-right: 0;">
                            <asp:TextBox ID="txtNumVaga" runat="server" Width="100%" CssClass="caixa_texto_restrita" MaxLength="50" placeholder="Digite o número da vaga" TabIndex="17" onkeypress="javascript:return handleEnter(this, event);"></asp:TextBox>
			            </div>
                    </div>

                    <div class="col-50" style="display:flex; align-items:center; padding-bottom:0; padding-top:0;">
                        <div class="col-40" style="text-align: center; font-weight: bold; padding:0;">Número de Pavimentos:</div>
                        <div class="col-60" style="text-align: left; padding-right:0;">
                            <asp:TextBox ID="txtNumPavimento" runat="server" Width="100%" CssClass="caixa_texto_restrita" MaxLength="50" placeholder="Digite o número de pavimentos" TabIndex="18" onkeypress="javascript:return handleEnter(this, event);"></asp:TextBox>
			            </div>
                    </div>

                    <div class="col-20" style="text-align: left;font-weight: bold;padding-top: 30px;">Número da Unidade:</div>
                    <div class="col-80" style="text-align:left;">
                        <asp:TextBox ID="txtNumUnidade" runat="server" Width="36%" CssClass="caixa_texto_restrita" MaxLength="50" placeholder="Digite o número da unidade" TabIndex="19" onkeypress="javascript:return handleEnter(this, event);"></asp:TextBox>
			        </div>

                    <div class="col-50" style="display:flex; align-items:center; padding-bottom:0; padding-top:0; gap:15px;">
                        <div class="col-40" style="text-align: left; font-weight: bold; padding:0;">Parecer Técnico:</div>
                        <div class="col-60" style="text-align: left; padding-left: 0; padding-right: 0;">
                            <asp:TextBox ID="txtParecer" runat="server" Width="100%" CssClass="caixa_texto_restrita" MaxLength="50" placeholder="Digite o parecer técnico do processo" TabIndex="20" onkeypress="javascript:return handleEnter(this, event);"></asp:TextBox>
			            </div>
                    </div>

                    <div class="col-50" style="display:flex; align-items:center; padding-bottom:0; padding-top:0;">
                        <div class="col-40" style="text-align: center; font-weight: bold; padding:0;">Status:</div>
                        <div class="col-60" style="text-align: left; padding-right:0;">
                            <asp:TextBox ID="txtStatus" runat="server" Width="100%" CssClass="caixa_texto_restrita" MaxLength="50" placeholder="Digite o status do processo" TabIndex="21" onkeypress="javascript:return handleEnter(this, event);"></asp:TextBox>
			            </div>
                    </div>

                    <div class="row" id="divUploadFiles" runat="server">

                        <div class="col-20" style="text-align:left;font-weight:bold;">Arquivo EIV:</div>
                        <div class="col-80" style="text-align:left;">
                            <asp:FileUpload ID="FileUploadEIV" CssClass="caixa_texto_restrita" runat="server" Width="36%" onkeypress="javascript:return handleEnter(this, event);" TabIndex="22"/>
                            &nbsp;<asp:Button ID="btnCarregarEIV" runat="server" causesvalidation="False" 
                                cssclass="botao" OnClick="btnCarregarEIV_Click" text="Carregar" onkeypress="javascript:return handleEnter(this, event);" TabIndex="23"/>
                            &nbsp;<asp:Label ID="lblCarregadoEIV" runat="server" Text="Arquivo não carregado" 
                                ForeColor="Red" Width="500px"></asp:Label>
                            <asp:TextBox ID="txtUrlEIV" runat="server" Visible="false"></asp:TextBox>
                        </div>

                        <div class="col-20" style="text-align:left;font-weight:bold;">Arquivo RIT:</div>
                        <div class="col-80" style="text-align:left;">
                            <asp:FileUpload ID="FileUploadRIT" CssClass="caixa_texto_restrita" runat="server" Width="36%" onkeypress="javascript:return handleEnter(this, event);" TabIndex="24"/>
                            &nbsp;<asp:Button ID="btnCarregarRIT" runat="server" causesvalidation="False" 
                                cssclass="botao" OnClick="btnCarregarRIT_Click" text="Carregar" onkeypress="javascript:return handleEnter(this, event);" TabIndex="25"/>
                            &nbsp;<asp:Label ID="lblCarregadoRIT" runat="server" Text="Arquivo não carregado" 
                                ForeColor="Red" Width="500px"></asp:Label>
                            <asp:TextBox ID="txtUrlRIT" runat="server" Visible="false"></asp:TextBox>
                        </div>
                            <asp:TextBox ID="txtUrlArquivos" runat="server" Visible="false"></asp:TextBox>
                    </div>

                    <div class="col-20" style="text-align: left;font-weight: bold;padding-top: 30px;">Classificação Fiscal Secundária (opcional):</div>
                    <div class="col-80" style="text-align: left;">
                        <asp:TextBox ID="txtClassFiscalSecund" runat="server" Width="36%" CssClass="caixa_texto_restrita" MaxLength="60" placeholder="Digite a(s) classificações fiscais" TabIndex="26" onkeypress="javascript:return handleEnter(this, event);"></asp:TextBox>
                    </div>

                    <div class="col-100" style="text-align:center;">
                        <asp:button id="btnAcao" runat="server" cssclass="botao" text="Acao" causesvalidation="False"
                            TabIndex="27" onclick="btnAcao_Click" Width="100px" onkeypress="javascript:return handleEnter(this, event);" OnClientClick="mostrarLoading()"/>
                        <asp:Button ID="btnExcluir" runat="server" CssClass="DataGridOcultaID" Text="Excluir" Width="100px"
                            CausesValidation="False" OnClick="btnExcluir_Click" OnClientClick="mostrarLoading()"/>
                        <asp:Button ID="btnConfirmaExcluir" runat="server" CssClass="botao" Text="Excluir" Width="100px"
                            TabIndex="28" CausesValidation="False" OnClientClick = "event.preventDefault(); swalExclusao().then(function(result) { 
                        if (result.isConfirmed) { document.getElementById('ContentPlaceHolder1_txtConfirmacao').value = 'Sim'; document.getElementById('ContentPlaceHolder1_btnExcluir').click(); }
                        else { document.getElementById('ContentPlaceHolder1_txtConfirmacao').value = 'Nao'; document.getElementById('ContentPlaceHolder1_btnExcluir').click(); } }); return false; "  />
                        <asp:HiddenField ID="txtConfirmacao" runat="server"></asp:HiddenField>
                    </div>
                </div>
            </div>
        </div>
    </div>

</div>
</form>
</asp:content>
