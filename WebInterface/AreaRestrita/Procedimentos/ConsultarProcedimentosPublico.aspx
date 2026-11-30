<%@ Page Title="" Language="C#" MasterPageFile="~/AreaRestrita/Portal.Master" AutoEventWireup="true" CodeBehind="ConsultarProcedimentosPublico.aspx.cs" Inherits="WebInterface.AreaRestrita.Procedimentos.ConsultarProcedimentosPublico" %>
<%@ Register Src="~/AreaRestrita/Controles/BotaoSair.ascx" TagName="BotaoSair" TagPrefix="uc" %>
<%@ Register Src="~/AreaRestrita/Controles/BotaoVoltar.ascx" TagName="BotaoVoltar" TagPrefix="uc" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
<script type="text/javascript">
    function openWin()
    {
        var pagina = parent.open('<%=sUrl %>', '', 'scrollbars=yes,resizable=yes,width=1000,height=750');
        pagina.focus();
        pagina.print();
    }
</script>
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
<form id="frmMasterPortal" method="post" runat="server">
    <div class="row">
        <div class="col-50" style="text-align:left;">
            <uc:BotaoVoltar ID="BotaoVoltar1" runat="server" Destino="~/AreaRestrita/Principal.aspx" Modo="redirect" />
        </div>
        <div class="col-50" style="text-align:right;">
            <uc:BotaoSair runat="server" ID="BotaoSair1" />
        </div>
    </div>
    
<div class="AreaNaveg">
    <div class="row">
        <h2 Class="Titulo" style="text-align:center;"><br />Documentações, Procedimentos, Manuais e Afins<br /> relacionados a Geoprocessamento</h2>

        <div class="row">
            <div class="col-33" style="text-align:left;">
                    <table id="TabelaDados1" class="display DtaGrid DtaGridTable" data-hf-acao="<%= hfAcao1.ClientID %>" 
                        data-hf-id="<%= hfIdRegistro1.ClientID %>" data-botao="<%= btnTabelaDados1.ClientID %>" style="width: 100%;">
                        <thead>
                            <tr>
                                <th class="no-sort coluna-icone"></th> <!-- Ver/Selecionar -->
                                <th>Data</th>
                                <th>Título</th>
                            </tr>
                        </thead>
                        <tbody>
                            <asp:Repeater ID="rptTabelaDados1" runat="server">
                                <ItemTemplate>
                                    <tr data-id='<%# Eval("COD_PROC") %>'>
                                        <td><img src="../../Includes/Icones/ico_Ver.png" class="action-icon" data-action="ver" title="Ver" style="cursor:pointer;" /></td>
                                        <td><%# Eval("DTA_CRIACAO", "{0:dd/MM/yyyy}") %></td>
										<td><%# Eval("DSC_TITULO") %></td>
                                </ItemTemplate>
                            </asp:Repeater>
                        </tbody>
                    </table>
                    <asp:HiddenField ID="hfAcao1" runat="server" />
                    <asp:HiddenField ID="hfIdRegistro1" runat="server" />
                    <asp:Button ID="btnTabelaDados1" runat="server" OnClick="btnTabelaDados1_Click" style="display:none;" />
                    <asp:Label ID="lblUrl" runat="server" Text="lblTermo" Visible="false"></asp:Label>
                    <asp:Label ID="lblNomArq" runat="server" Text="lblNomArq" Visible="false"></asp:Label>
            </div>
            <div class="col-66" style="text-align:center;">
                <iframe id="iframeId" name="iframeId" src="<%=sUrl %>" style="width:99%;height:800px;
                    vertical-align:top;border-color:#d2d2d2;border-radius:20px;border-width:1px;" class="frmFrame" ></iframe>
                <br /><br /><br />
                <input type="button" value="Imprimir" class="botao" onclick="openWin()" />
                <br /><br />
                <h2 class="Titulo">Arquivos Anexos</h2>
                <br />
                <table id="TabelaDados2" class="display DtaGrid DtaGridTable" data-hf-acao="<%= hfAcao2.ClientID %>" 
                    data-hf-id="<%= hfIdRegistro2.ClientID %>" data-botao="<%= btnTabelaDados2.ClientID %>" style="width: 100%;">
                    <thead>
                        <tr>
                            <th class="no-sort coluna-icone"></th> <!-- Anexo -->
                            <th>Nome</th>
                        </tr>
                    </thead>
                    <tbody>
                        <asp:Repeater ID="rptTabelaDados2" runat="server">
                            <ItemTemplate>
                                <tr data-id='<%# Eval("NOME") %>'>
                                    <td><img src="../../Includes/Icones/ico_Anexo_16x16.png" class="action-icon" 
                                        data-action="anexo" title="Anexo" style="cursor:pointer;" /></td>
                                    <td><%# Eval("NOME") %></td>
                                </tr>
                            </ItemTemplate>
                        </asp:Repeater>
                    </tbody>
                </table>
                <asp:HiddenField ID="hfAcao2" runat="server" />
                <asp:HiddenField ID="hfIdRegistro2" runat="server" />
                <asp:Button ID="btnTabelaDados2" runat="server" OnClick="btnTabelaDados2_Click" style="display:none;" />
            </div>
        </div>

        <div class="row">
            <div class="col-33"></div>
            <div class="col-66" style="text-align:center;">
                
            </div>
        </div>
    </div>
</div>
</form>
</asp:Content>