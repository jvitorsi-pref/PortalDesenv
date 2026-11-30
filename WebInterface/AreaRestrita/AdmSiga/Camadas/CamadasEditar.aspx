<%@ Page Title="" Language="C#" MasterPageFile="~/AreaRestrita/Portal.Master" AutoEventWireup="true" CodeBehind="CamadasEditar.aspx.cs" Inherits="WebInterface.AreaRestrita.AdmSiga.Camadas.CamadasEditar" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>
<%@ Register Src="~/AreaRestrita/Controles/BotaoSair.ascx" TagName="BotaoSair" TagPrefix="uc" %>
<%@ Register Src="~/AreaRestrita/Controles/BotaoVoltar.ascx" TagName="BotaoVoltar" TagPrefix="uc" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <form id="frmMasterPortal" method="post" runat="server">
        <asp:ScriptManager ID="ScriptManager2" runat="server" EnablePageMethods="true"></asp:ScriptManager>

        <div class="row">
            <div class="col-50" style="text-align: left;">
                <uc:BotaoVoltar ID="BotaoVoltar" runat="server" Modo="visibilidade" />
            </div>
            <div class="col-50" style="text-align: right;">
                <uc:BotaoSair runat="server" ID="BotaoSair1" />
            </div>
        </div>

        <div class="AreaNaveg">
            <h2 class="Titulo" style="text-align: center;">
                <br />
                <asp:Label CssClass="Titulo" ID="lblTitulo" runat="server"></asp:Label></h2>
            <div class="row">
                <div class="col-100 Subtitulo" style="text-align: left; margin-left: 0;">Descritivo</div>
                <div class="col-16" style="text-align: left; font-weight: bold;">Tema:</div>
                <div class="col-83" style="text-align: left;">
                    <asp:DropDownList ID="ddlTema" runat="server" CssClass="ComboBox" DataTextField="DSC"
                        DataValueField="COD" Width="400px">
                    </asp:DropDownList>
                    <asp:TextBox ID="txtTipo" runat="server" Visible="false"></asp:TextBox>
                    <asp:TextBox ID="txtIDNovaCamada" runat="server" Visible="false"></asp:TextBox>
                    <asp:TextBox ID="txtSituacao" runat="server" Visible="false"></asp:TextBox>
                    <asp:TextBox ID="txtTema" runat="server" Visible="false"></asp:TextBox>
                </div>
                <div class="col-16" style="text-align: left; font-weight: bold;">Título:</div>
                <div class="col-83" style="text-align: left;">
                    <asp:TextBox ID="txtTitulo" runat="server" CssClass="caixa_texto_menor"
                        Width="400px" Height="48px" onkeypress="javascript:return handleEnter(this, event);"></asp:TextBox>
                </div>
                <div class="col-16" style="text-align: left; font-weight: bold;">Descrição:</div>
                <div class="col-83" style="text-align: left;">
                    <asp:TextBox ID="txtDescricao" runat="server" Width="500px" MaxLength="1000" onkeypress="javascript:return handleEnter(this, event);"
                        CssClass="caixa_texto_menor" Height="200px" TextMode="MultiLine" placeholder="Breve descrição sobre essa nova camada."></asp:TextBox>
                </div>
                <div class="col-16" style="text-align: left; font-weight: bold;">Sugestão Nome Camada:</div>
                <div class="col-83" style="text-align: left;">
                    <asp:TextBox ID="txtNomCamadaSugerida" runat="server" CssClass="caixa_texto_menor"
                        Width="400px" Height="48px" onkeypress="javascript:return handleEnter(this, event);"></asp:TextBox>
                </div>
                <div class="col-16" style="text-align: left; font-weight: bold;">Camada:</div>
                <div class="col-83" style="text-align: left;">
                    <asp:DropDownList ID="ddlCamada" runat="server" CssClass="ComboBox" DataTextField="DSC"
                        DataValueField="COD" Width="400px">
                    </asp:DropDownList>
                </div>
                <div class="col-16" style="text-align: left; font-weight: bold;">Situação:</div>
                <div class="col-83" style="text-align: left;">
                    <asp:DropDownList ID="ddlSituacao" runat="server" CssClass="ComboBox" DataTextField="DSC"
                        DataValueField="COD" Width="400px">
                    </asp:DropDownList>
                </div>
                <div class="col-100 Subtitulo" style="text-align: left; margin-left: 0;">Solicitação</div>
                <div class="col-16" style="text-align: left; font-weight: bold;">Data Inicial/Final:</div>
                <div class="col-83" style="text-align: left; font-weight: bold;">
                    <asp:TextBox ID="txtDtaSolicitaIni" runat="server" Width="100px" onkeyup="formataData(this,event)" MaxLength="10"
                        CssClass="caixa_texto_menor" onkeypress="javascript:return handleEnter(this, event);"></asp:TextBox>
                    <cc1:CalendarExtender ID="CalendarExtender1" runat="server" TargetControlID="txtDtaSolicitaIni" Format="dd/MM/yyyy"></cc1:CalendarExtender>
                    <asp:TextBox ID="txtDtaSolicitaFim" runat="server" Width="100px" onkeyup="formataData(this,event)" MaxLength="10"
                        CssClass="caixa_texto_menor" onkeypress="javascript:return handleEnter(this, event);"></asp:TextBox>
                    <cc1:CalendarExtender ID="CalendarExtender10" runat="server" TargetControlID="txtDtaSolicitaFim" Format="dd/MM/yyyy"></cc1:CalendarExtender>
                </div>
                <div class="col-16" style="text-align: left; font-weight: bold;">Canal:</div>
                <div class="col-83" style="text-align: left; font-weight: bold;">
                    <asp:DropDownList ID="ddlCanalSolicitacao" runat="server" CssClass="ComboBox" DataTextField="DSC"
                        DataValueField="COD" Width="300px" onkeypress="javascript:return handleEnter(this, event);">
                    </asp:DropDownList>
                </div>
                <div class="col-16" style="text-align: left; font-weight: bold;">Area:</div>
                <div class="col-83" style="text-align: left; font-weight: bold;">
                    <asp:TextBox ID="txtArea" runat="server" CssClass="caixa_texto_menor"
                        Width="400px" Height="48px" onkeypress="javascript:return handleEnter(this, event);"></asp:TextBox>
                </div>
                <div class="col-16" style="text-align: left; font-weight: bold;">Responsável:</div>
                <div class="col-83" style="text-align: left; font-weight: bold;">
                    <asp:TextBox ID="txtResponsavel" runat="server" CssClass="caixa_texto_menor"
                        Width="400px" Height="48px" onkeypress="javascript:return handleEnter(this, event);"></asp:TextBox>
                </div>
                <div class="col-100 Subtitulo" style="text-align: left; margin-left: 0;">Modelagem</div>
                <div class="col-16" style="text-align: left; font-weight: bold;">Data Inicial/Final - Responsável:</div>
                <div class="col-83" style="text-align: left; font-weight: bold;">
                    <asp:TextBox ID="txtDtaModIni" runat="server" Width="100px" onkeyup="formataData(this,event)" MaxLength="10"
                        CssClass="caixa_texto_menor" onkeypress="javascript:return handleEnter(this, event);"></asp:TextBox>
                    <cc1:CalendarExtender ID="CalendarExtender2" runat="server" TargetControlID="txtDtaModIni" Format="dd/MM/yyyy"></cc1:CalendarExtender>
                    <asp:TextBox ID="txtDtaModFim" runat="server" Width="100px" onkeyup="formataData(this,event)" MaxLength="10"
                        CssClass="caixa_texto_menor" onkeypress="javascript:return handleEnter(this, event);"></asp:TextBox>
                    <cc1:CalendarExtender ID="CalendarExtender3" runat="server" TargetControlID="txtDtaModFim" Format="dd/MM/yyyy"></cc1:CalendarExtender>
                    <asp:TextBox ID="txtModelaRespon" runat="server" CssClass="caixa_texto_menor"
                        Width="400px" Height="48px" onkeypress="javascript:return handleEnter(this, event);"></asp:TextBox>
                </div>
                <div class="col-100 Subtitulo" style="text-align: left; margin-left: 0;">Validação</div>
                <div class="col-16" style="text-align: left; font-weight: bold;">Data Inicial/Final:</div>
                <div class="col-83" style="text-align: left; font-weight: bold;">
                    <asp:TextBox ID="txtDtaValidIni" runat="server" Width="100px" onkeyup="formataData(this,event)" MaxLength="10"
                        CssClass="caixa_texto_menor" onkeypress="javascript:return handleEnter(this, event);"></asp:TextBox>
                    <cc1:CalendarExtender ID="CalendarExtender4" runat="server" TargetControlID="txtDtaValidIni" Format="dd/MM/yyyy"></cc1:CalendarExtender>
                    <asp:TextBox ID="txtDtaValidFim" runat="server" Width="100px" onkeyup="formataData(this,event)" MaxLength="10"
                        CssClass="caixa_texto_menor" onkeypress="javascript:return handleEnter(this, event);"></asp:TextBox>
                    <cc1:CalendarExtender ID="CalendarExtender5" runat="server" TargetControlID="txtDtaValidFim" Format="dd/MM/yyyy"></cc1:CalendarExtender>
                </div>
                <div class="col-100 Subtitulo" style="text-align: left; margin-left: 0;">Metadado</div>
                <div class="col-16" style="text-align: left; font-weight: bold;">Data Inicial/Final:</div>
                <div class="col-83" style="text-align: left; font-weight: bold;">
                    <asp:TextBox ID="txtDtaMetaIni" runat="server" Width="100px" onkeyup="formataData(this,event)" MaxLength="10"
                        CssClass="caixa_texto_menor" onkeypress="javascript:return handleEnter(this, event);"></asp:TextBox>
                    <cc1:CalendarExtender ID="CalendarExtender6" runat="server" TargetControlID="txtDtaMetaIni" Format="dd/MM/yyyy"></cc1:CalendarExtender>
                    <asp:TextBox ID="txtDtaMetaFim" runat="server" Width="100px" onkeyup="formataData(this,event)" MaxLength="10"
                        CssClass="caixa_texto_menor" onkeypress="javascript:return handleEnter(this, event);"></asp:TextBox>
                    <cc1:CalendarExtender ID="CalendarExtender7" runat="server" TargetControlID="txtDtaMetaFim" Format="dd/MM/yyyy"></cc1:CalendarExtender>
                </div>
                <div class="col-100 Subtitulo" style="text-align: left; margin-left: 0;">Disponibilização</div>
                <div class="col-16" style="text-align: left; font-weight: bold;">Data Conexão:</div>
                <div class="col-83" style="text-align: left;">
                    <asp:TextBox ID="txtDtaDispConexao" runat="server" Width="100px" onkeyup="formataData(this,event)" MaxLength="10"
                        CssClass="caixa_texto_menor" onkeypress="javascript:return handleEnter(this, event);"></asp:TextBox>
                    <cc1:CalendarExtender ID="CalendarExtender8" runat="server" TargetControlID="txtDtaDispConexao" Format="dd/MM/yyyy"></cc1:CalendarExtender>
                </div>
                <div class="col-16" style="text-align: left; font-weight: bold;">Data Publicação:</div>
                <div class="col-83" style="text-align: left;">
                    <asp:TextBox ID="txtDtaDispPortal" runat="server" Width="100px" onkeyup="formataData(this,event)" MaxLength="10"
                        CssClass="caixa_texto_menor" onkeypress="javascript:return handleEnter(this, event);"></asp:TextBox>
                    <cc1:CalendarExtender ID="CalendarExtender9" runat="server" TargetControlID="txtDtaDispPortal" Format="dd/MM/yyyy"></cc1:CalendarExtender>
                </div>
                <div class="col-16" style="text-align: left; font-weight: bold;">Restrito:</div>
                <div class="col-83" style="text-align: left;">
                    <asp:DropDownList ID="ddlRestrito" runat="server" CssClass="ComboBox" Width="200px">
                        <asp:ListItem Value="">Selecione</asp:ListItem>
                        <asp:ListItem Value="SIM">SIM</asp:ListItem>
                        <asp:ListItem Value="NÃO">NÃO</asp:ListItem>
                    </asp:DropDownList>
                    <asp:ImageButton ID="Msg1" runat='server'
                        ImageUrl="../../../Includes/Icones/ico_Info.png" OnClick="Msg1_Click"
                        ToolTip="Ajuda" />
                </div>
                <div class="col-100" style="text-align: center;">
                    <asp:Button ID="btnAcao" runat="server" CssClass="botao" Text="Gravar" Width="100px"
                        CausesValidation="False" OnClick="btnAcao_Click" />
                </div>
                <div class="col-100 Subtitulo" style="text-align: left; margin-left: 0;" id="trObs" runat="server">Observações</div>
                <div class="col-100" style="text-align: right;" id="trGrid" runat="server">
                <%--Datatable iniciar--%>
                    <table id="TabelaDados1" class="display DtaGrid DtaGridTable no-buttons" data-hf-acao="<%= hfAcao1.ClientID %>" data-hf-id="<%= hfIdRegistro1.ClientID %>" data-botao="<%= btnTabelaDados1.ClientID %>" style="width: 100%;">
                        <thead>
                            <tr>
                                <th class="no-sort coluna-icone"></th>
                                <!-- Editar -->
                                <th>Data</th>
                                <th>Observação</th>
                            </tr>
                        </thead>
                        <tbody>
                            <asp:Repeater ID="rptTabelaDados1" runat="server">
                                <ItemTemplate>
                                    <tr data-id='<%# Eval("ID") %>'>
                                        <td style="width: 16px;">
                                            <img src="../../../Includes/Icones/ico_Editar.png" class="action-icon" data-action="editar" title="Editar" style="cursor: pointer;" />
                                        </td>
                                        <td><%# Eval("DTA_INCLUSAO") %></td>
                                        <td><%# Eval("DSC_OBSERVACAO") %></td>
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
                <div class="col-16" style="text-align: left; font-weight: bold;" id="trObs1" runat="server">Observação:</div>
                <div class="col-83" style="text-align: left;" id="trObs2" runat="server">
                    <asp:TextBox ID="txtObservacao" runat="server" CssClass="caixa_texto_menor" onkeypress="javascript:return handleEnter(this, event);"
                        Width="400px" Height="150px" TextMode="MultiLine" MaxLength="1000"></asp:TextBox>
                    <asp:TextBox ID="txtIdObs" runat="server" Visible="false"></asp:TextBox>
                    <asp:Button ID="btnIncluir" runat="server" CssClass="botao" Text="Incluir" Width="100px"
                        CausesValidation="False" OnClick="btnIncluir_Click" />
                </div>
            </div>
        </div>
    </form>
</asp:Content>
