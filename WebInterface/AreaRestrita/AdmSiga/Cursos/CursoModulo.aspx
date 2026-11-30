<%@ Page Title="" Language="C#" MasterPageFile="~/AreaRestrita/Portal.Master" AutoEventWireup="true" CodeBehind="CursoModulo.aspx.cs" Inherits="WebInterface.AreaRestrita.AdmSiga.Cursos.CursoModulo" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>
<%@ Register Src="~/AreaRestrita/Controles/BotaoSair.ascx" TagName="BotaoSair" TagPrefix="uc" %>
<%@ Register Src="~/AreaRestrita/Controles/BotaoVoltar.ascx" TagName="BotaoVoltar" TagPrefix="uc" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
<form id="frmMasterPortal" method="post" runat="server">
    <asp:ScriptManager ID="ScriptManager1" runat="server" EnablePageMethods="true"></asp:ScriptManager>
    <div class="row">
        <div class="col-50" style="text-align:left;">
            <uc:BotaoVoltar ID="BotaoVoltar1" runat="server" Destino="~/AreaRestrita/AdmSiga/Cursos/ListarCursos.aspx" Modo="redirect" />
        </div>
        <div class="col-50" style="text-align:right;">
            <uc:BotaoSair runat="server" ID="BotaoSair1" />
        </div>
    </div>
    <div class="AreaNaveg">
        <h2 Class="Titulo" style="text-align:center;"><br />Módulos e Datas</h2>
        <div class="row">
            <div class="col-100 Subtitulo" style="text-align:left;margin-left:0;">Curso</div>
            <div class="row" style="background-color:#f4f4f4;">
                <div class="col-100" style="text-align:left;">
                    <asp:Label ID="lblCurso" runat="server" Text="teste"></asp:Label>
                    <asp:TextBox ID="txtIDCurso" runat="server" Visible="false"></asp:TextBox>
                </div>
            </div>
        </div>
        <div class="row">
            <div class="col-100 Subtitulo" style="text-align:left;margin-left:0;">Módulo</div>
            <div class="row" style="background-color:#f4f4f4;" id="divModulo" runat="server">
                <div class="col-100" style="text-align:right;">
                    <%--Datatable iniciar--%>
                    <table id="TabelaDados1" class="display DtaGrid DtaGridTable" data-hf-acao="<%= hfAcao1.ClientID %>" data-hf-id="<%= hfIdRegistro1.ClientID %>" data-botao="<%= btnTabelaDados1.ClientID %>" style="width: 100%;">
                        <thead>
                            <tr>
                                <th class="no-sort coluna-icone"></th>
                                <th class="no-sort coluna-icone"></th>
                                <th>Número Módulo</th>
                                <th>Nome do Módulo</th>
                                <th>Descrição do Módulo</th>
                            </tr>
                        </thead>
                        <tbody>
                            <asp:Repeater ID="rptTabelaDados1" runat="server">
                                <ItemTemplate>
                                    <tr data-id='<%# Eval("ID") %>'>
                                        <td style="width:16px;">
                                            <img src="../../../Includes/Icones/ico_Editar.png" class="action-icon" data-action="editar" title="Editar" style="cursor: pointer;" />
                                        </td>
                                        <td style="width:16px;">
                                            <img src="../../../Includes/Icones/ico_Excluir.png" class="action-icon" data-action="excluir" title="Excluir" style="cursor: pointer;" />
                                        </td>
                                        <td><%# Eval("NUM_MODULO") %></td>
                                        <td><%# Eval("NOM_MODULO") %></td>
                                        <td><%# Eval("DSC_MODULO") %></td>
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
            <div class="row" style="background-color:#f4f4f4;">
                <div class="col-16" style="text-align:left;font-weight:bold;">Número Módulo:</div>
                <div class="col-83" style="text-align:left;">
                    <asp:TextBox ID="txtNumModulo" runat="server" CssClass="caixa_texto_menor" onkeyup="formataInteiro(this,event)" MaxLength="5"
                    width="100px" Height="48px"></asp:TextBox>
                    <asp:TextBox ID="txtIdModulo" runat="server" Visible="false"></asp:TextBox>
                </div>
                <div class="col-16" style="text-align:left;font-weight:bold;">Nome do Módulo:</div>
                <div class="col-83" style="text-align:left;">
                    <asp:TextBox ID="txtNomModulo" runat="server" CssClass="caixa_texto_menor" 
                    width="500px" Height="48px"></asp:TextBox>
	            </div>
                <div class="col-16" style="text-align:left;font-weight:bold;">Descrição do Módulo:</div>
                <div class="col-83" style="text-align:left;">
                    <asp:TextBox ID="txtDscModulo" runat="server" Width="500px" MaxLength="1000"  
                    CssClass="caixa_texto_menor" Height="120px" TextMode="MultiLine"></asp:TextBox>
	            </div>
            </div>
            <div class="col-100" style="text-align:center;">
                <asp:button id="btnIncluirModulo" runat="server" cssclass="botao" text="Incluir Módulo" Width="150px"
                causesvalidation="False" onclick="btnIncluirModulo_Click" />
            </div>
        </div>
        <div class="row" id="divDatas" runat="server">
            <div class="col-100 Subtitulo" style="text-align:left;margin-left:0;">Datas</div>
            <div class="row">
                <div class="col-100" style="text-align:center;" id="divGridDatas" runat="server">
                    <%--Datatable iniciar--%>
                    <table id="TabelaDados2" class="display DtaGrid DtaGridTable" data-hf-acao="<%= hfAcao2.ClientID %>" data-hf-id="<%= hfIdRegistro2.ClientID %>" data-botao="<%= btnTabelaDados2.ClientID %>" style="width: 100%;">
                        <thead>
                            <tr>
                                <th class="no-sort coluna-icone"></th> <!-- Editar -->
                                <th class="no-sort coluna-icone"></th> <!-- Excluir -->
                                <th>Data</th>
                                <th>Hora Inicial</th>
                                <th>Hora final</th>
                                <th>Capacidade</th>
                                <th>Formato</th>

                            </tr>
                        </thead>
                        <tbody>
                            <asp:Repeater ID="rptTabelaDados2" runat="server">
                                <ItemTemplate>
                                    <tr data-id='<%# Eval("ID") %>'>
                                        <td style="width:16px;">
                                            <img src="../../../Includes/Icones/ico_Editar.png" class="action-icon" data-action="editar" title="Editar" style="cursor: pointer;" />
                                        </td>
                                        <td style="width:16px;">
                                            <img src="../../../Includes/Icones/ico_Excluir.png" class="action-icon" data-action="excluir" title="Excluir" style="cursor: pointer;" />
                                        </td>
                                        <td><%# Eval("DTA_MODULO") %></td>
                                        <td><%# Eval("HRA_INICIAL") %></td>
                                        <td><%# Eval("HRA_FINAL") %></td>
                                        <td><%# Eval("NUM_CAPACIDADE") %></td>
                                        <td><%# Eval("DSC_FORMATO") %></td>
                                    </tr>
                                </ItemTemplate>
                            </asp:Repeater>
                        </tbody>
                    </table>
                    <asp:HiddenField ID="hfAcao2" runat="server" />
                    <asp:HiddenField ID="hfIdRegistro2" runat="server" />
                    <asp:Button ID="btnTabelaDados2" runat="server" OnClick="btnTabelaDados2_Click" Style="display: none;" />
                    <%--Datatable Final - Não incluir nenhum componente entre Datatable iniciar e final--%>
                </div>
                <div class="col-25" style="text-align:left;font-weight:bold;">Data:</div>
                <div class="col-75" style="text-align:left;">
                    <asp:TextBox ID="txtDta" Width="100px" runat="server" onkeyup="formataData(this,event)" MaxLength="10"
                    CssClass="caixa_texto_menor"></asp:TextBox>
                    <cc1:CalendarExtender id="CalendarExtender1" runat="server" TargetControlID="txtDta" Format="dd/MM/yyyy"></cc1:CalendarExtender>
	            </div>
                <div class="col-25" style="text-align:left;font-weight:bold;">Hora Inicial:</div>
                <div class="col-25" style="text-align:left;">
                    <asp:TextBox ID="txtHraInicial" runat="server" CssClass="caixa_texto_menor" onkeyup="formataHora(this,event)" MaxLength="5"
                    width="100px" Height="48px"></asp:TextBox>
                    <asp:TextBox ID="txtIdData" runat="server" Visible="false"></asp:TextBox>
	            </div>
                <div class="col-25" style="text-align:left;font-weight:bold;">Hora final:</div>
                <div class="col-25" style="text-align:left;">
                    <asp:TextBox ID="txtHraFinal" runat="server" CssClass="caixa_texto_menor" onkeyup="formataHora(this,event)" MaxLength="5"
                    width="100px" Height="48px"></asp:TextBox>
	            </div>
                <div class="col-25" style="text-align:left;font-weight:bold;">Capacidade:</div>
                <div class="col-25" style="text-align:left;">
                    <asp:TextBox ID="txtCapacidade" runat="server" CssClass="caixa_texto_menor" onkeyup="formataInteiro(this,event)" MaxLength="5"
                    width="100px" Height="48px"></asp:TextBox>
	            </div>
                <div class="col-25" style="text-align:left;font-weight:bold;">Formato:</div>
                <div class="col-25" style="text-align:left;">
                    <asp:DropDownList ID="ddlFormato"  runat="server" cssclass="ComboBox" width="200px" TabIndex="5">
                        <asp:ListItem Value="">Selecione</asp:ListItem>
                        <asp:ListItem Value="Presencial">Presencial</asp:ListItem>
                        <asp:ListItem Value="Online">Online</asp:ListItem>
                    </asp:DropDownList>
	            </div>
                <div class="col-100" style="text-align:center;">
                    <asp:button id="btnIncluirData" runat="server" cssclass="botao" text="Incluir/Atualizar" Width="150px"
                    causesvalidation="False" onclick="btnIncluirData_Click" />
                </div>
            </div>
        </div>
    </div>
</form>
</asp:Content>