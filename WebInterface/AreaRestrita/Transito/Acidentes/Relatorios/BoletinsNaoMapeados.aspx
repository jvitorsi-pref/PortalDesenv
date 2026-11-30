<%@ Page Title="" Language="C#" MasterPageFile="~/AreaRestrita/Portal.Master" AutoEventWireup="true" CodeBehind="BoletinsNaoMapeados.aspx.cs" Inherits="WebInterface.AreaRestrita.Transito.Acidentes.Relatorios.BoletinsNaoMapeados" %>
<%@ Register Src="~/AreaRestrita/Controles/BotaoSair.ascx" TagName="BotaoSair" TagPrefix="uc" %>
<%@ Register Src="~/AreaRestrita/Controles/BotaoVoltar.ascx" TagName="BotaoVoltar" TagPrefix="uc" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
<form id="frmMasterPortal" method="post" runat="server">
    
    <div id="loading" class="loadingDiv">
        <div id="loadingMessage"></div>  
    </div>

    <div class="row">
        <div class="col-50" style="text-align:left;">
            <uc:BotaoVoltar ID="BotaoVoltar1" runat="server" Destino="~/AreaRestrita/Transito/Acidentes/MenuRelatoriosAcidentes.aspx" Modo="redirect" />
        </div>
        <div class="col-50" style="text-align:right;">
            <uc:BotaoSair runat="server" ID="BotaoSair1" />
        </div>
    </div>

    <div class="AreaNaveg">
        <div class="row" id="divListar" runat="server">
            <h2 Class="Titulo" style="text-align:center;"><br />Relatório de boletins novos - Nunca mapeados</h2>
                <div class="col-100" style="text-align:left;">
                    <h2 Class="Subtitulo" style="text-align:center;"><br />A partir de Janeiro/2010 - NÃO MAPEADOS NAS VIAS</h2>
                </div>
                <div class="col-100" style="text-align:left;">
                    <%--Datatable iniciar--%>
                    <table id="TabelaDados1" class="display DtaGrid DtaGridTable" data-hf-acao="<%= hfAcao1.ClientID %>" data-hf-id="<%= hfIdRegistro1.ClientID %>" data-botao="<%= btnTabelaDados1.ClientID %>" style="width: 100%;">
                        <thead>
                            <tr>
                                <th>ID Boletim</th>
                                <th>Código Logradouro 1</th>
                                <th>Nome Logradouro 1</th>
                                <th>Número Logradouro 1</th>
                                <th>Código Logradouro 2</th>
                                <th>Nome Logradouro 2</th>
                                <th>Número Logradouro 2</th>
                                <th>Data do Fato</th>
                                <th>Ano</th>
                            </tr>
                        </thead>
                        <tbody>
                            <asp:Repeater ID="rptTabelaDados1" runat="server">
                                <ItemTemplate>
                                    <tr>
                                        <td><%# Eval("ID_BOLETIM") %></td>
                                        <td><%# Eval("COD_LOGRADOURO1") %></td>
                                        <td><%# Eval("NOME_LOGRADOURO1") %></td>
                                        <td><%# Eval("NRO1") %></td>
                                        <td><%# Eval("COD_LOGRADOURO2") %></td>
                                        <td><%# Eval("NOME_LOGRADOURO2") %></td>
                                        <td><%# Eval("NRO2") %></td>
                                        <td><%# Eval("DATA_FATO") %></td>
                                        <td><%# Eval("ANO") %></td>
                                    </tr>
                                </ItemTemplate>
                            </asp:Repeater>
                        </tbody>
                    </table>
                    <asp:HiddenField ID="hfAcao1" runat="server" />
                    <asp:HiddenField ID="hfIdRegistro1" runat="server" />
                    <asp:Button ID="btnTabelaDados1" runat="server" OnClick="btnTabelaDados1_Click" style="display:none;" />
				    <%--Datatable Final - Não incluir nenhum componente entre Datatable iniciar e final--%>
                </div>
                <div class="col-100" style="text-align:right;">
                    <asp:ImageButton ID="btnDownload1" runat="server" 
                                ImageUrl="~/Includes/filetype-ico/excel-xls-icon-64x64.png" onclick="btnDownload1_Click" />
                </div>
                <div class="col-100" style="text-align:left;">
                    <h2 Class="Subtitulo" style="text-align:center;"><br />A partir de Janeiro/2010 - NÃO MAPEADOS NOS CRUZAMENTOS</h2>
                </div>
                <div class="col-100" style="text-align:left;">
				    <%--Datatable iniciar--%>
                    <table id="TabelaDados2" class="display DtaGrid DtaGridTable" data-hf-acao="<%= hfAcao2.ClientID %>" data-hf-id="<%= hfIdRegistro2.ClientID %>" data-botao="<%= btnTabelaDados2.ClientID %>" style="width: 100%;">
                        <thead>
                            <tr>
                                <th>ID Boletim</th>
                                <th>Código Logradouro 1</th>
                                <th>Nome Logradouro 1</th>
                                <th>Número Logradouro 1</th>
                                <th>Código Logradouro 2</th>
                                <th>Nome Logradouro 2</th>
                                <th>Número Logradouro 2</th>
                                <th>Data do Fato</th>
                                <th>Ano</th>
                            </tr>
                        </thead>
                        <tbody>
                            <asp:Repeater ID="rptTabelaDados2" runat="server">
                                <ItemTemplate>
                                    <tr>
                                        <td><%# Eval("ID_BOLETIM") %></td>
                                        <td><%# Eval("COD_LOGRADOURO1") %></td>
                                        <td><%# Eval("NOME_LOGRADOURO1") %></td>
                                        <td><%# Eval("NRO1") %></td>
                                        <td><%# Eval("COD_LOGRADOURO2") %></td>
                                        <td><%# Eval("NOME_LOGRADOURO2") %></td>
                                        <td><%# Eval("NRO2") %></td>
                                        <td><%# Eval("DATA_FATO") %></td>
                                        <td><%# Eval("ANO") %></td>
                                    </tr>
                                </ItemTemplate>
                            </asp:Repeater>
                        </tbody>
                    </table>
                    <asp:HiddenField ID="hfAcao2" runat="server" />
                    <asp:HiddenField ID="hfIdRegistro2" runat="server" />
                    <asp:Button ID="btnTabelaDados2" runat="server" OnClick="btnTabelaDados2_Click" style="display:none;" />
				    <%--Datatable Final - Não incluir nenhum componente entre Datatable iniciar e final--%>
                </div>
                <div class="col-100" style="text-align:right;">
                    <asp:ImageButton ID="btnDownload2" runat="server" 
                                ImageUrl="~/Includes/filetype-ico/excel-xls-icon-64x64.png" onclick="btnDownload2_Click" />
                </div>
                <div class="col-100" style="text-align:left;">
                    <h2 Class="Subtitulo" style="text-align:center;"><br />Até Dezembro/2009 - NÃO MAPEADOS NAS VIAS</h2>
                </div>
                <div class="col-100" style="text-align:left;">
				    <%--Datatable iniciar--%>
                    <table id="TabelaDados3" class="display DtaGrid DtaGridTable" data-hf-acao="<%= hfAcao3.ClientID %>" data-hf-id="<%= hfIdRegistro3.ClientID %>" data-botao="<%= btnTabelaDados3.ClientID %>" style="width: 100%;">
                        <thead>
                            <tr>
                                <th>ID Boletim</th>
                                <th>Código Logradouro 1</th>
                                <th>Nome Logradouro 1</th>
                                <th>Número Logradouro 1</th>
                                <th>Código Logradouro 2</th>
                                <th>Nome Logradouro 2</th>
                                <th>Número Logradouro 2</th>
                                <th>Data do Fato</th>
                                <th>Ano</th>
                            </tr>
                        </thead>
                        <tbody>
                            <asp:Repeater ID="rptTabelaDados3" runat="server">
                                <ItemTemplate>
                                    <tr>
                                        <td><%# Eval("ID_BOLETIM") %></td>
                                        <td><%# Eval("COD_LOGRADOURO1") %></td>
                                        <td><%# Eval("NOME_LOGRADOURO1") %></td>
                                        <td><%# Eval("NRO1") %></td>
                                        <td><%# Eval("COD_LOGRADOURO2") %></td>
                                        <td><%# Eval("NOME_LOGRADOURO2") %></td>
                                        <td><%# Eval("NRO2") %></td>
                                        <td><%# Eval("DATA_FATO") %></td>
                                        <td><%# Eval("ANO") %></td>
                                    </tr>
                                </ItemTemplate>
                            </asp:Repeater>
                        </tbody>
                    </table>
                    <asp:HiddenField ID="hfAcao3" runat="server" />
                    <asp:HiddenField ID="hfIdRegistro3" runat="server" />
                    <asp:Button ID="btnTabelaDados3" runat="server" OnClick="btnTabelaDados3_Click" style="display:none;" />
				    <%--Datatable Final - Não incluir nenhum componente entre Datatable iniciar e final--%>
				
                </div>
                <div class="col-100" style="text-align:right;">
                    <asp:ImageButton ID="btnDownload3" runat="server" 
                                ImageUrl="~/Includes/filetype-ico/excel-xls-icon-64x64.png" onclick="btnDownload3_Click" />
                </div>
                <div class="col-100" style="text-align:left;">
                    <h2 Class="Subtitulo" style="text-align:center;"><br />Até Dezembro/2009 - NÃO MAPEADOS NOS CRUZAMENTOS</h2>
                </div>
                <div class="col-100" style="text-align:left;">
				    <%--Datatable iniciar--%>
                    <table id="TabelaDados4" class="display DtaGrid DtaGridTable" data-hf-acao="<%= hfAcao4.ClientID %>" data-hf-id="<%= hfIdRegistro4.ClientID %>" data-botao="<%= btnTabelaDados4.ClientID %>" style="width: 100%;">
                        <thead>
                            <tr>
                                <th>ID Boletim</th>
                                <th>Código Logradouro 1</th>
                                <th>Nome Logradouro 1</th>
                                <th>Número Logradouro 1</th>
                                <th>Código Logradouro 2</th>
                                <th>Nome Logradouro 2</th>
                                <th>Número Logradouro 2</th>
                                <th>Data do Fato</th>
                                <th>Ano</th>
                            </tr>
                        </thead>
                        <tbody>
                            <asp:Repeater ID="rptTabelaDados4" runat="server">
                                <ItemTemplate>
                                    <tr>
                                        <td><%# Eval("ID_BOLETIM") %></td>
                                        <td><%# Eval("COD_LOGRADOURO1") %></td>
                                        <td><%# Eval("NOME_LOGRADOURO1") %></td>
                                        <td><%# Eval("NRO1") %></td>
                                        <td><%# Eval("COD_LOGRADOURO2") %></td>
                                        <td><%# Eval("NOME_LOGRADOURO2") %></td>
                                        <td><%# Eval("NRO2") %></td>
                                        <td><%# Eval("DATA_FATO") %></td>
                                        <td><%# Eval("ANO") %></td>
                                    </tr>
                                </ItemTemplate>
                            </asp:Repeater>
                        </tbody>
                    </table>
                    <asp:HiddenField ID="hfAcao4" runat="server" />
                    <asp:HiddenField ID="hfIdRegistro4" runat="server" />
                    <asp:Button ID="btnTabelaDados4" runat="server" OnClick="btnTabelaDados4_Click" style="display:none;" />
				    <%--Datatable Final - Não incluir nenhum componente entre Datatable iniciar e final--%>
                </div>
                <div class="col-100" style="text-align:right;">
                    <asp:ImageButton ID="btnDownload4" runat="server" 
                                ImageUrl="~/Includes/filetype-ico/excel-xls-icon-64x64.png" onclick="btnDownload4_Click" />
                </div>

        </div>
    </div>
</form>
</asp:Content>
