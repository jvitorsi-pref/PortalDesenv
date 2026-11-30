<%@ Page Title="" Language="C#" MasterPageFile="~/AreaRestrita/Portal.Master" AutoEventWireup="true" CodeBehind="ProcessosVRE.aspx.cs" Inherits="WebInterface.AreaRestrita.SDGE.ProcessosVRE" %>

<%@ Register Src="~/AreaRestrita/Controles/BotaoSair.ascx" TagName="BotaoSair" TagPrefix="uc" %>
<%@ Register Src="~/AreaRestrita/Controles/BotaoVoltar.ascx" TagName="BotaoVoltar" TagPrefix="uc" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <form id="frmMasterPortal" method="post" runat="server">
        <div class="row">
            <div class="col-50" style="text-align: left;">
                <uc:BotaoVoltar ID="BotaoVoltar" runat="server" Modo="visibilidade" />
            </div>
            <div class="col-50" style="text-align: right;">
                <uc:BotaoSair runat="server" ID="BotaoSair1" />
            </div>
        </div>
        <div class="AreaNaveg">
            <div class="row">
                <div class="col-100">
                    <h2 class="Titulo" style="text-align: center;">Análise de Viabilidade</h2>
                    <div id="divPesquisa" runat="server" style="display: flex; flex-direction: column; justify-content: center; align-items: center;">
                        <div style="display: flex; align-items: center;">
                            <p style="margin-right: 10px;">N°/Ano Processo:</p>
                            <asp:TextBox ID="txtNumProcesso" runat="server" CssClass="caixa_texto_baixa" Style="width: 80px; margin-right: 5px;" MaxLength="6"></asp:TextBox>
                            /
                        <asp:TextBox ID="txtAnoProcesso" runat="server" CssClass="caixa_texto_baixa" Style="width: 65px; margin-left: 5px;" MaxLength="4"></asp:TextBox>
                        </div>
                        <div style="display: flex; align-items: center;">
                            <p style="margin-right: 10px;">Classificação Fiscal:</p>
                            <asp:TextBox ID="txtSetor" runat="server" CssClass="caixa_texto_baixa" Style="width: 40px; margin-right: 2px;" MaxLength="2"></asp:TextBox>
                            <p>.</p>
                            <asp:TextBox ID="txtQuadra" runat="server" CssClass="caixa_texto_baixa" Style="width: 60px; margin-right: 2px; margin-left: 2px;" MaxLength="3"></asp:TextBox>
                            <p>.</p>
                            <asp:TextBox ID="txtLote" runat="server" CssClass="caixa_texto_baixa" Style="width: 60px; margin-left: 2px;" MaxLength="3"></asp:TextBox>
                        </div>
                        <div class="col-100" style="display: flex; justify-content: center;">
                            <asp:Button ID="btnPesquisa" Style="margin-top: 10px; margin-right: 10px;" CssClass="botao" Text="Pesquisar" runat="server" OnClick="btnPesquisar_Click" />
                            <asp:Button ID="btnLimpar" Style="margin-top: 10px;" CssClass="botao" Text="Limpar" runat="server" OnClick="btnLimpar_Click" />
                        </div>
                    </div>

                    <div class="row" id="divVisualizar" runat="server">
                        <div class="col-100">
                            <asp:Label ID="lblDeferido" runat="server" ForeColor="White"></asp:Label>
                        </div>
                        <div class="col-100" id="divConsultas" runat="server">
                            <%--Datatable iniciar--%>
                            <table id="TabelaDados1" class="display DtaGrid DtaGridTable no-buttons" data-hf-acao="<%= hfAcao1.ClientID %>" data-hf-id="<%= hfIdRegistro1.ClientID %>" data-botao="<%= btnTabelaDados1.ClientID %>" style="width: 100%;">
                                <thead>
                                    <tr>
                                        <th>Situação</th>
                                        <th>Setor</th>
                                        <th>Quadra</th>
                                        <th>Lote</th>
                                        <th>Número/Ano Processo</th>
                                        <th>Usuário Consultou</th>
                                        <th>Data Consultada</th>
                                        <th>Deferido / Indeferido por Avaliação</th>
                                        <%--<th class="no-sort coluna-icone"></th>--%>
                                        <!-- Detalhe -->
                                    </tr>
                                </thead>
                                <tbody>
                                    <asp:Repeater ID="rptTabelaDados1" runat="server">
                                        <ItemTemplate>
                                            <tr data-id='<%# Eval("ID") %>'>
                                                <td><%# Eval("SITUACAO") %></td>
                                                <td><%# Eval("SETOR") %></td>
                                                <td><%# Eval("QUADRA") %></td>
                                                <td><%# Eval("LOTE") %></td>
                                                <td><%# Eval("PROCESSO") %></td>
                                                <td><%# Eval("USUARIO") %></td>
                                                <td><%# Eval("DATA") %></td>
                                                <td><%# Eval("OBSERVACAO") %></td>
<%--                                                <td>
                                                    <img src="../../Includes/Icones/ico_Adicionar.png" class="action-icon" data-action="editar" title="Detalhe" style="cursor: pointer;" />
                                                </td>--%>
                                            </tr>
                                        </ItemTemplate>
                                    </asp:Repeater>
                                </tbody>
                            </table>
                            <asp:HiddenField ID="hfAcao1" runat="server" />
                            <asp:HiddenField ID="hfIdRegistro1" runat="server" />
                            <asp:Button ID="btnTabelaDados1" runat="server" Style="display: none;" />
                            <%--Datatable Final - Não incluir nenhum componente entre Datatable iniciar e final--%>
                        </div>
                        <div class="col-100" id="divEducacao" runat="server">
                            <%--<asp:DataGrid ID="gdvEducacao" runat="server" SelectedItemStyle-Font-Bold="true" AutoGenerateColumns="true"
                            SelectedItemStyle-BorderStyle="Solid" SelectedItemStyle-Font-Italic="true" CellPadding="4"
                            BorderWidth="1px" Width="100%" CssClass="tabelaFonteMenor" HeaderStyle-HorizontalAlign="Center" ItemStyle-HorizontalAlign="Left"
                            TabIndex="4">
                            <PagerStyle HorizontalAlign="Right" CssClass="titulo_grid" Mode="NumericPages"></PagerStyle>
                            <SelectedItemStyle Font-Italic="True" Font-Bold="True" BorderStyle="Solid" BackColor="BurlyWood"></SelectedItemStyle>
                            <AlternatingItemStyle BackColor="#d4d4d4"></AlternatingItemStyle>
                            <HeaderStyle CssClass="DataGridHeader"></HeaderStyle>
                            <Columns>
                            </Columns>
                        </asp:DataGrid>--%>

                            <%--Datatable iniciar--%>
                            <table id="TabelaDados2" class="display DtaGrid DtaGridTable no-buttons" data-hf-acao="<%= hfAcao2.ClientID %>" data-hf-id="<%= hfIdRegistro2.ClientID %>" data-botao="<%= btnTabelaDados2.ClientID %>" style="width: 100%;">
                                <thead>
                                    <tr>
                                        <th>DISTANCIA</th>
                                        <th>NOME ESCOLA</th>
                                        <th>LOGRADOURO</th>
                                        <th>BAIRRO</th>
                                        <th>TIPO ESCOLA</th>
                                    </tr>
                                </thead>
                                <tbody>
                                    <asp:Repeater ID="rptTabelaDados2" runat="server">
                                        <ItemTemplate>
                                            <tr>
                                                <td><%# Eval("DISTANCIA") %></td>
                                                <td><%# Eval("NOME ESCOLA") %></td>
                                                <td><%# Eval("LOGRADOURO") %></td>
                                                <td><%# Eval("BAIRRO") %></td>
                                                <td><%# Eval("TIPO ESCOLA") %></td>
                                            </tr>
                                        </ItemTemplate>
                                    </asp:Repeater>
                                </tbody>
                            </table>
                            <asp:HiddenField ID="hfAcao2" runat="server" />
                            <asp:HiddenField ID="hfIdRegistro2" runat="server" />
                            <asp:Button ID="btnTabelaDados2" runat="server" Style="display: none;" />
                            <%--Datatable Final - Não incluir nenhum componente entre Datatable iniciar e final--%>
                        </div>

                        <div class="col-100" id="divSaude" runat="server">
                            <%--<asp:DataGrid ID="gdvSaude" runat="server" SelectedItemStyle-Font-Bold="true" AutoGenerateColumns="true"
                            SelectedItemStyle-BorderStyle="Solid" SelectedItemStyle-Font-Italic="true" CellPadding="4"
                            BorderWidth="1px" Width="100%" CssClass="tabelaFonteMenor" HeaderStyle-HorizontalAlign="Center" ItemStyle-HorizontalAlign="Left"
                            TabIndex="4">
                            <PagerStyle HorizontalAlign="Right" CssClass="titulo_grid" Mode="NumericPages"></PagerStyle>
                            <SelectedItemStyle Font-Italic="True" Font-Bold="True" BorderStyle="Solid" BackColor="BurlyWood"></SelectedItemStyle>
                            <AlternatingItemStyle BackColor="#d4d4d4"></AlternatingItemStyle>
                            <HeaderStyle CssClass="DataGridHeader"></HeaderStyle>
                            <Columns>
                            </Columns>
                        </asp:DataGrid>--%>


                            <%--Datatable iniciar--%>
                            <table id="TabelaDados3" class="display DtaGrid DtaGridTable no-buttons" data-hf-acao="<%= hfAcao3.ClientID %>" data-hf-id="<%= hfIdRegistro3.ClientID %>" data-botao="<%= btnTabelaDados3.ClientID %>" style="width: 100%;">
                                <thead>
                                    <tr>
                                        <th>DISTANCIA</th>
                                        <th>NOME UNIDADE</th>
                                        <th>LOGRADOURO</th>
                                        <th>BAIRRO</th>
                                        <th>NATUREZA UNIDADE</th>
                                    </tr>
                                </thead>
                                <tbody>
                                    <asp:Repeater ID="rptTabelaDados3" runat="server">
                                        <ItemTemplate>
                                            <tr>
                                                <td><%# Eval("DISTANCIA") %></td>
                                                <td><%# Eval("NOME UNIDADE") %></td>
                                                <td><%# Eval("LOGRADOURO") %></td>
                                                <td><%# Eval("BAIRRO") %></td>
                                                <td><%# Eval("NATUREZA UNIDADE") %></td>
                                            </tr>
                                        </ItemTemplate>
                                    </asp:Repeater>
                                </tbody>
                            </table>
                            <asp:HiddenField ID="hfAcao3" runat="server" />
                            <asp:HiddenField ID="hfIdRegistro3" runat="server" />
                            <asp:Button ID="btnTabelaDados3" runat="server" Style="display: none;" />
                            <%--Datatable Final - Não incluir nenhum componente entre Datatable iniciar e final--%>
                        </div>
                    </div>
                    <div class="row" id="divGravar" runat="server">
                        <p>
                            Caso o deseje,<br />
                            inclua informações pertinentes a esta consulta.
                        </p>
                        <div class="col-50">
                            <asp:TextBox ID="txtObservacao" runat="server" Width="500px" MaxLength="10" CssClass="caixa_texto_menor" TextMode="MultiLine" Height="50px"></asp:TextBox>
                            <asp:Label ID="lblSequence" runat="server" Text="Label" Visible="false"></asp:Label>
                            <div class="col-100">
                                <asp:Button ID="btnGravar" runat="server" CssClass="botao" Text="Gravar"
                                    CausesValidation="False" OnClick="btnGravar_Click" AccessKey="L" ToolTip="Gravar Registro (Alt + G)" />
                            </div>
                        </div>
                        <div class="col-50">
                            <div style="display: flex; flex-direction: column;">
                                <p>Alterar situação de viabilidade</p>
                                <asp:CheckBox ID="chkViabilidade" runat="server" Checked="false" />
                            </div>
                        </div>
                    </div>
                </div>
            </div>
        </div>
    </form>
</asp:Content>
