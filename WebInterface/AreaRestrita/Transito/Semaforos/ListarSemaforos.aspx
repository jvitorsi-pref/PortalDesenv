<%@ Page Title="" Language="C#" MasterPageFile="~/AreaRestrita/Portal.Master" AutoEventWireup="true" CodeBehind="ListarSemaforos.aspx.cs" Inherits="WebInterface.AreaRestrita.Transito.Semaforos.ListarSemaforos" %>
<%@ Register Src="~/AreaRestrita/Controles/BotaoSair.ascx" TagName="BotaoSair" TagPrefix="uc" %>
<%@ Register Src="~/AreaRestrita/Controles/BotaoVoltar.ascx" TagName="BotaoVoltar" TagPrefix="uc" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
<form id="frmMasterPortal" method="post" runat="server">
    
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
            <h2 Class="Titulo" style="text-align:center;"><br />Listar Semafóros</h2>
            <div class="col-100" style="font-weight: bold;">Selecione o tipo de controlador do semafóro:&nbsp;
               <asp:dropdownlist id="ddlTipoSemaforo" runat="server" cssclass="ComboBox"
                    width="150px" autopostback="True" OnSelectedIndexChanged="ddlTipoSemaforo_SelectedIndexChanged">
                    <asp:ListItem Text="Selecione" Value="-1"></asp:ListItem>
                    <asp:ListItem Text="000-0" Value="1"></asp:ListItem>
                    <asp:ListItem Text="CT" Value="2"></asp:ListItem>
                    <asp:ListItem Text="CTR" Value="3"></asp:ListItem>
                    <asp:ListItem Text="DIGICON" Value="4"></asp:ListItem>
                    <asp:ListItem Text="EMTU" Value="5"></asp:ListItem>
                    <asp:ListItem Text="GW" Value="6"></asp:ListItem>
                    <asp:ListItem Text="GWS" Value="7"></asp:ListItem>
                    <asp:ListItem Text="MBU" Value="8"></asp:ListItem>
                    <asp:ListItem Text="SICE" Value="9"></asp:ListItem>
                </asp:dropdownlist>
            </div>

            <div class="col-100" id="divResultado" runat="server" style="margin: -10px; padding:0;">

                <%--Datatable iniciar--%>
                <table id="TabelaDados1" class="display DtaGrid DtaGridTable" style="width: 100%;">
                    <thead>
                        <tr>
                            <th>Nro Cruzamento</th>
                            <th>Controlador</th>
                            <th>Programação</th>
                            <th>Tipo Controlador</th>
                            <th>Empresa Resp</th>
                            <th>Nome Logradouro 01</th>
                            <th>Nome Logradouro 02</th>
                            <th>Tipo Lâmpada</th>
                            <th>Foco Veicular</th>
                            <th>Foco Pedestre</th>
                        </tr>
                    </thead>
                    <tbody>
                        <asp:Repeater ID="rptTabelaDados1" runat="server">
                            <ItemTemplate>
                                <tr>
                                    <td><%# Eval("NUM_SEMAFORO") %></td>   
                                    <td><%# Eval("CONTROLADOR") %></td>    
                                    <td><%# Eval("PROGRAMACAO") %></td>    
                                    <td><%# Eval("TPO_CONTROLADOR") %></td>
                                    <td><%# Eval("EMPRESA_RESP") %></td>   
                                    <td><%# Eval("NOMLOG1") %></td>        
                                    <td><%# Eval("NOMLOG2") %></td>        
                                    <td><%# Eval("TPO_LAMPADA") %></td>    
                                    <td><%# Eval("FOCO_VEICULAR") %></td>  
                                    <td><%# Eval("FOCO_PEDESTRE") %></td>  
                                </tr>
                            </ItemTemplate>
                        </asp:Repeater>
                    </tbody>
                </table>
                <%--Datatable Final - Não incluir nenhum componente entre Datatable iniciar e final--%>

                <br />
                <div style="text-align:right;">
                    <asp:Label ID="lblTotal" runat="server" CssClass="Texto10" Font-Bold="true"></asp:Label>
                    <br /><br />
                    <asp:ImageButton ID="btnDownload" runat="server" 
                        ImageUrl="~/Includes/filetype-ico/excel-xls-icon-64x64.png" Width="35px" 
                        onclick="btnDownload_Click" />
                </div>
            </div>
        </div>
    </div>
</form>
</asp:Content>
