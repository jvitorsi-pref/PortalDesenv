<%@ Page Language="C#" MasterPageFile="~/AreaRestrita/Portal.Master" AutoEventWireup="true" CodeBehind="Horteloes.aspx.cs" Inherits="WebInterface.AreaRestrita.Semasa.Horteloes" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>
<%@ Register Src="~/AreaRestrita/Controles/BotaoSair.ascx" TagName="BotaoSair" TagPrefix="uc" %>
<%@ Register Src="~/AreaRestrita/Controles/BotaoVoltar.ascx" TagName="BotaoVoltar" TagPrefix="uc" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <form id="frmMasterPortal" method="post" runat="server">
        <asp:ScriptManager ID="ScriptManager1" runat="server" EnablePageMethods="true"></asp:ScriptManager>

        <asp:HiddenField ID="hdfLatitudeMapa" runat="server" ClientIDMode="Static" />
        <asp:HiddenField ID="hdfLongitudeMapa" runat="server" ClientIDMode="Static" />

        <div id="loading" class="loadingDiv">
            <div id="loadingMessage"></div>
        </div>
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
                <h2 class="Titulo" style="text-align: center;">
                    <br />
                    <asp:Label CssClass="Titulo" ID="lblTitulo" runat="server"></asp:Label>
                </h2>
                <div id="divListar" runat="server" class="row" clientidmode="Static">
                    <div class="col-100" style="text-align: right; padding-bottom: 5px;">
                        <asp:Button ID="btnAdicionar" runat="server" CssClass="botao" Text="Novo Registro" Width="140px"
                            onkeypress="javascript:return handleEnter(this, event);" CausesValidation="False" TabIndex="3" OnClick="btnAdicionar_Click" AccessKey="A" ToolTip="Adicionar Novo Agrupamento (Alt + A)" />
                    </div>

                    <%--Datatable iniciar--%>
                    <table id="TabelaDados1" class="display DtaGrid DtaGridTable" data-hf-acao="<%= hfAcao1.ClientID %>" data-hf-id="<%= hfIdRegistro1.ClientID %>" data-botao="<%= btnTabelaDados1.ClientID %>" style="width: 100%;">
                        <thead>
                            <tr>
                                <th class="no-sort coluna-icone"></th>
                                <!-- Editar -->
                                <th class="no-sort coluna-icone"></th>
                                <!-- Excluir -->
                                <th>Nome da Horta</th>
                                <th>Nome do Responsável</th>
                                <th>Nome do Logradouro</th>
                                <th>Número do Logradouro</th>
                                <th>Nome do Bairro</th>
                            </tr>
                        </thead>
                        <tbody>
                            <asp:Repeater ID="rptTabelaDados1" runat="server">
                                <ItemTemplate>
                                    <tr data-id='<%# Eval("ID") %>'>
                                        <td style="width: 16px;">
                                            <img src="../../../Includes/Icones/ico_Editar.png" class="action-icon" data-action="editar" title="Editar" style="cursor: pointer;" />
                                        </td>
                                        <td style="width: 16px;">
                                            <img src="../../../Includes/Icones/ico_Excluir.png" class="action-icon" data-action="excluir" title="Excluir" style="cursor: pointer;" />
                                        </td>
                                        <td><%# Eval("NOM_HORTA") %></td>
                                        <td><%# Eval("NOM_RESPONSAVEL") %></td>
                                        <td><%# Eval("DSC_LOGRADOURO") %></td>
                                        <td><%# Eval("NUM_LOGRADOURO") %></td>
                                        <td><%# Eval("NOM_BAIRRO") %></td>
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

                <div id="divEditar" runat="server" class="row">
                    <asp:TextBox ID="txtID" runat="server" CssClass="DataGridOcultaID"></asp:TextBox>
                    <asp:TextBox ID="txtTipo" runat="server" CssClass="DataGridOcultaID"></asp:TextBox>

                    <div id="lbltxtNumCod" class="col-20" style="text-align: left; font-weight: bold; padding-top: 30px;">
                    Código:
                    </div>
                    <div class="col-80" style="text-align: left;">
                        <asp:TextBox ID="txtNumCod" runat="server" placeholder="Digite o Código." Width="36%" CssClass="caixa_texto_restrita" MaxLength="250" TabIndex="1"
                            onkeyup="formataInteiro(this,event)" onkeypress="javascript:return handleEnter(this, event);"></asp:TextBox>
                    </div>

                    <div id="lbltxtNumSBJ" class="col-20" style="text-align: left; font-weight: bold; padding-top: 30px;">
                    SbjNum:
                    </div>
                    <div class="col-80" style="text-align: left;">
                        <asp:TextBox ID="txtNumSBJ" runat="server" placeholder="Digite o sbjnum." Width="36%" CssClass="caixa_texto_restrita" MaxLength="250" TabIndex="2"
                            onkeyup="formataInteiro(this,event)" onkeypress="javascript:return handleEnter(this, event);"></asp:TextBox>
                    </div>

                    <div id="lblddlMacrozona" class="col-20" style="text-align: left; font-weight: bold; padding-top: 30px;">Macrozona:</div>
                    <div class="col-80" style="text-align: left;">
                        <asp:DropDownList ID="ddlMacrozona" runat="server" CssClass="ComboBox" TabIndex="3" onkeypress="javascript:return handleEnter(this, event);" Width="36%">
                            <asp:ListItem Value="0">Selecione</asp:ListItem>
                            <asp:ListItem Value="1">Macrozona Urbana</asp:ListItem>
                            <asp:ListItem Value="2">Macrozona de Proteção Ambiental</asp:ListItem>
                        </asp:DropDownList>
                    </div>

                    <div id="lbltxtNomHorta" class="col-20" style="text-align: left; font-weight: bold; padding-top: 30px;">Nome da Horta:</div>
                    <div class="col-80" style="text-align: left;">
                        <asp:TextBox ID="txtNomHorta" runat="server" placeholder="Digite o nome da horta." CssClass="caixa_texto_restrita" MaxLength="250" TabIndex="4" onkeypress="javascript:return handleEnter(this, event);"></asp:TextBox>
                    </div>

                    <div class="col-20" style="text-align: left; font-weight: bold; padding-top: 30px;">Você é responsável por essa horta?</div>
                    <div class="col-80" style="text-align: left;">
                        <asp:TextBox ID="txtResponsavelHorta" runat="server" placeholder="Digite sim ou não" CssClass="caixa_texto_restrita" Width="36%" MaxLength="250" TabIndex="5" onkeypress="javascript:return handleEnter(this, event);"></asp:TextBox>
                    </div>

                    <div id="lbltxtNomResponsavel" class="col-20" style="text-align: left; font-weight: bold; padding-top: 30px;">Qual o Nome do Responsável pela Horta?</div>
                    <div class="col-80" style="text-align: left;">
                        <asp:TextBox ID="txtNomResponsavel" runat="server" placeholder="Digite o nome do responsável." CssClass="caixa_texto_restrita" MaxLength="250"
                            TabIndex="6" onkeypress="javascript:return handleEnter(this, event);"></asp:TextBox>
                    </div>

                    <div id="lbltxtNumTelefone" class="col-20" style="text-align: left; font-weight: bold; padding-top: 30px;">Telefone(preferência WhatsApp):</div>
                    <div class="col-80" style="text-align: left;">
                        <asp:TextBox ID="txtNumTelefone" runat="server" Width="36%" CssClass="caixa_texto_restrita" MaxLength="11" placeholder="Digite o(s) Telefone(s)"
                            TabIndex="7" onkeypress="javascript:return handleEnter(this, event);" onkeyup="formataInteiro(this,event)"></asp:TextBox>
                    </div>

                    <div class="col-20" style="text-align: left; padding-top: 30px; font-weight: bold; padding-top: 30px;">Ponto de Referência da Horta(Quando a horta não tem número, indicar numeração próxima):</div>
                    <div class="col-80" style="text-align: left;">
                        <asp:TextBox ID="txtPontoRef" runat="server" MaxLength="250" TabIndex="8" CssClass="caixa_texto_restrita" Height="50px" TextMode="MultiLine"
                            placeholder="Digite uma breve descrição sobre o ponto de referência." onkeyup="limitTextLength(this, 250)" onkeypress="javascript:return handleEnter(this, event);"></asp:TextBox>
                    </div>
                    <div style="clear: both;"></div>

                    <div id="lbltxtTempoHorta" class="col-20" style="text-align: left; padding-top: 30px; font-weight: bold;">Tempo como Hortelão neste Local:</div>
                    <div class="col-80" style="text-align: left;">
                        <asp:TextBox ID="txtTempoHorta" runat="server" MaxLength="250" TabIndex="9" CssClass="caixa_texto_restrita" Width="36%"
                            placeholder="Digite o tempo de atuação no local." onkeypress="javascript:return handleEnter(this, event);"></asp:TextBox>
                    </div>

                    <div id="lblddlQtdFunc" class="col-20" style="text-align: left; font-weight: bold;">Quantas Pessoas Desenvolvem com Frequência Atividades Relacionadas a esta Horta, (plantio, compras, vendas, entregas, etc.) Independentemente de Serem Remuneradas ou não Atualmente? </div>
                    <div class="col-80" style="text-align: left;">
                        <asp:DropDownList ID="ddlQtdFunc" runat="server" CssClass="ComboBox" Width="36%" TabIndex="10" onkeypress="javascript:return handleEnter(this, event);">
                            <asp:ListItem Value="0">Selecione</asp:ListItem>
                            <asp:ListItem Value="">1 a 4</asp:ListItem>
                            <asp:ListItem Value="">5 a 10</asp:ListItem>
                            <asp:ListItem Value="">11 a 15</asp:ListItem>
                            <asp:ListItem Value="">16 a 20</asp:ListItem>
                            <asp:ListItem Value="">Acima de 21</asp:ListItem>
                        </asp:DropDownList>
                    </div>
                    <div style="clear: both;"></div>

                    <div id="lbltxtSurgimentoHorta1" class="col-20" style="text-align: left; padding-top: 30px; font-weight: bold;">Como Surgiu a Horta? 1</div>
                    <div class="col-80" style="text-align: left;">
                        <asp:TextBox ID="txtSurgimentoHorta1" runat="server" MaxLength="250" TabIndex="11" CssClass="caixa_texto_restrita" Height="50px" TextMode="MultiLine"
                            placeholder="Digite como surgiu a horta." onkeyup="limitTextLength(this, 250)" onkeypress="javascript:return handleEnter(this, event);"></asp:TextBox>
                    </div>

                    <div class="col-20" style="text-align: left; padding-top: 30px; font-weight: bold;">Como Surgiu a Horta? 2</div>
                    <div class="col-80" style="text-align: left;">
                        <asp:TextBox ID="txtSurgimentoHorta2" runat="server" MaxLength="250" TabIndex="12" CssClass="caixa_texto_restrita" Height="50px" TextMode="MultiLine"
                            placeholder="Digite como surgiu a horta." onkeyup="limitTextLength(this, 250)" onkeypress="javascript:return handleEnter(this, event);"></asp:TextBox>
                    </div>

                    <div class="col-20" style="text-align: left; padding-top: 30px; font-weight: bold;">Como Surgiu a Horta? 3</div>
                    <div class="col-80" style="text-align: left;">
                        <asp:TextBox ID="txtSurgimentoHorta3" runat="server" MaxLength="250" TabIndex="13" CssClass="caixa_texto_restrita" Height="50px" TextMode="MultiLine"
                            placeholder="Digite como surgiu a horta." onkeyup="limitTextLength(this, 250)" onkeypress="javascript:return handleEnter(this, event);"></asp:TextBox>
                    </div>

                    <div id="lbltxtDesafio1" class="col-20" style="text-align: left; padding-top: 30px; font-weight: bold;">Quais Foram os Principais Desafios Para Implantação?</div>
                    <div class="col-80" style="text-align: left;">
                        <asp:TextBox ID="txtDesafio1" runat="server" MaxLength="250" TabIndex="14" CssClass="caixa_texto_restrita" Height="50px" TextMode="MultiLine"
                            placeholder="Digite os desafios para a implantação da horta." onkeyup="limitTextLength(this, 250)" onkeypress="javascript:return handleEnter(this, event);"></asp:TextBox>
                    </div>

                    <div class="col-20" style="text-align: left; padding-top: 30px; font-weight: bold;">Quais Foram os Principais Desafios Para a Implantação desta Horta? 2</div>
                    <div class="col-80" style="text-align: left;">
                        <asp:TextBox ID="txtDesafio2" runat="server" MaxLength="250" TabIndex="15" CssClass="caixa_texto_restrita" Height="50px" TextMode="MultiLine"
                            placeholder="Digite os desafios para a implantação da horta." onkeyup="limitTextLength(this, 250)" onkeypress="javascript:return handleEnter(this, event);"></asp:TextBox>
                    </div>

                    <div class="col-20" style="text-align: left; padding-top: 30px; font-weight: bold;">Quais Foram os Principais Desafios Para a Implantação desta Horta? 3</div>
                    <div class="col-80" style="text-align: left;">
                        <asp:TextBox ID="txtDesafio3" runat="server" MaxLength="250" TabIndex="16" CssClass="caixa_texto_restrita" Height="50px" TextMode="MultiLine"
                            placeholder="Digite os desafios para a implantação da horta." onkeyup="limitTextLength(this, 250)" onkeypress="javascript:return handleEnter(this, event);"></asp:TextBox>
                    </div>

                    <div class="col-20" style="text-align: left; padding-top: 30px; font-weight: bold;">Quais Foram os Principais Desafios Para a Implantação desta Horta? 4</div>
                    <div class="col-80" style="text-align: left;">
                        <asp:TextBox ID="txtDesafio4" runat="server" MaxLength="250" TabIndex="17" CssClass="caixa_texto_restrita" Height="50px" TextMode="MultiLine"
                            placeholder="Digite os desafios para a implantação da horta." onkeyup="limitTextLength(this, 250)" onkeypress="javascript:return handleEnter(this, event);"></asp:TextBox>
                    </div>

                    <div class="col-20" style="text-align: left; padding-top: 30px; font-weight: bold;">Quais Foram os Principais Desafios Para a Implantação desta Horta? 5</div>
                    <div class="col-80" style="text-align: left;">
                        <asp:TextBox ID="txtDesafio5" runat="server" MaxLength="250" TabIndex="18" CssClass="caixa_texto_restrita" Height="50px" TextMode="MultiLine"
                            placeholder="Digite os desafios para a implantação da horta." onkeyup="limitTextLength(this, 250)" onkeypress="javascript:return handleEnter(this, event);"></asp:TextBox>
                    </div>

                    <div class="col-20" style="text-align: left; font-weight: bold;">Em Algum Momento houve Situações que Impactaram na Produção da Horta? </div>
                    <div class="col-80" style="text-align: left; height:60px;">
                        <asp:CheckBox ID="checkImpactoHorta" runat="server" AutoPostBack="True" OnCheckedChanged="chkImpactoHorta_CheckedChanged" Text="Sim" TabIndex="19" OnChange="mostrarLoading();"/>
                    </div>

                    <div id="divImpactoHorta" runat="server" visible="false">
                        <div class="col-20" style="text-align: left; padding-top: 30px; font-weight: bold;">Se sim, Por Qual(is) Motivo(s)?</div>
                        <div class="col-80" style="text-align: left;">
                            <asp:TextBox ID="txtMotivoImpactoHorta" runat="server" MaxLength="250" TabIndex="20" CssClass="caixa_texto_restrita" Height="50px" TextMode="MultiLine"
                                placeholder="Digite o motivo do impacto na produção" onkeyup="limitTextLength(this, 250)" onkeypress="javascript:return handleEnter(this, event);"></asp:TextBox>
                        </div>
                    </div>
                    <div id="lbltxtTipoProd1" class="col-20" style="text-align: left; padding-top: 30px; font-weight: bold;">Qual(ais) Tipo(s) de Produção de sua Horta? 1</div>
                    <div class="col-80" style="text-align: left;">
                        <asp:TextBox ID="txtTipoProd1" runat="server" MaxLength="250" TabIndex="21" CssClass="caixa_texto_restrita" Height="50px" TextMode="MultiLine"
                            placeholder="Digite o tipo de produção da horta." onkeyup="limitTextLength(this, 250)" onkeypress="javascript:return handleEnter(this, event);"></asp:TextBox>
                    </div>

                    <div class="col-20" style="text-align: left; padding-top: 30px; font-weight: bold;">Qual(ais) Tipo(s) de Produção de sua Horta? 2</div>
                    <div class="col-80" style="text-align: left;">
                        <asp:TextBox ID="txtTipoProd2" runat="server" MaxLength="250" TabIndex="22" CssClass="caixa_texto_restrita" Height="50px" TextMode="MultiLine"
                            placeholder="Digite o tipo de produção da horta." onkeyup="limitTextLength(this, 250)" onkeypress="javascript:return handleEnter(this, event);"></asp:TextBox>
                    </div>

                    <div class="col-20" style="text-align: left; padding-top: 30px; font-weight: bold;">Qual(ais) Tipo(s) de Produção de sua Horta? 3</div>
                    <div class="col-80" style="text-align: left;">
                        <asp:TextBox ID="txtTipoProd3" runat="server" MaxLength="250" TabIndex="23" CssClass="caixa_texto_restrita" Height="50px" TextMode="MultiLine"
                            placeholder="Digite o tipo de produção da horta." onkeyup="limitTextLength(this, 250)" onkeypress="javascript:return handleEnter(this, event);"></asp:TextBox>
                    </div>

                    <div class="col-20" style="text-align: left; padding-top: 30px; font-weight: bold;">Qual(ais) Tipo(s) de Produção de sua Horta? 4</div>
                    <div class="col-80" style="text-align: left;">
                        <asp:TextBox ID="txtTipoProd4" runat="server" MaxLength="250" TabIndex="24" CssClass="caixa_texto_restrita" Height="50px" TextMode="MultiLine"
                            placeholder="Digite o tipo de produção da horta." onkeyup="limitTextLength(this, 250)" onkeypress="javascript:return handleEnter(this, event);"></asp:TextBox>
                    </div>

                    <div class="col-20" style="text-align: left; padding-top: 30px; font-weight: bold;">Qual(ais) Tipo(s) de Produção de sua Horta? 5</div>
                    <div class="col-80" style="text-align: left;">
                        <asp:TextBox ID="txtTipoProd5" runat="server" MaxLength="250" TabIndex="25" CssClass="caixa_texto_restrita" Height="50px" TextMode="MultiLine"
                            placeholder="Digite o tipo de produção da horta." onkeyup="limitTextLength(this, 250)" onkeypress="javascript:return handleEnter(this, event);"></asp:TextBox>
                    </div>

                    <div class="col-20" style="text-align: left; padding-top: 30px; font-weight: bold;">Qual(ais) Tipo(s) de Produção de sua Horta? 6</div>
                    <div class="col-80" style="text-align: left;">
                        <asp:TextBox ID="txtTipoProd6" runat="server" MaxLength="250" TabIndex="26" CssClass="caixa_texto_restrita" Height="50px" TextMode="MultiLine"
                            placeholder="Digite o tipo de produção da horta." onkeyup="limitTextLength(this, 250)" onkeypress="javascript:return handleEnter(this, event);"></asp:TextBox>
                    </div>

                    <div class="col-20" style="text-align: left; font-weight: bold;">Você Sabe o que são PANC(Plantas Alimentícias Não Convencionais)?</div>
                    <div class="col-80" style="text-align: left; height:60px;">
                        <asp:CheckBox ID="checkPANC" runat="server" Text="Sim" TextAlign="Right" TabIndex="27" />
                    </div>

                    <div class="col-20" style="text-align: left; font-weight: bold;">Em Caso Afirmativo, Você Cultiva?</div>
                    <div class="col-80" style="text-align: left; height:60px;">
                        <asp:CheckBox ID="checkCultivaPanc" runat="server" Text="Sim" TextAlign="Right" TabIndex="28" />
                    </div>

                    <div class="col-20" style="text-align: left; font-weight: bold;">Possui Viveiro de Mudas?</div>
                    <div class="col-80" style="text-align: left; height:60px;">
                        <asp:CheckBox ID="checkVivMudas" runat="server" Text="Sim" TextAlign="Right" TabIndex="29" />
                    </div>

                    <div id="lblddlQtdMudas" class="col-20" style="text-align: left; font-weight: bold; padding-top: 30px;">Quantas Unidades são Plantadas por mês?</div>
                    <div class="col-80" style="text-align: left;">
                        <asp:DropDownList ID="ddlQtdMudas" runat="server" CssClass="ComboBox" Width="36%" TabIndex="30" onkeypress="javascript:return handleEnter(this, event);">
                            <asp:ListItem Value="0">Selecione</asp:ListItem>
                            <asp:ListItem Value="">De 1 a 10 unidades</asp:ListItem>
                            <asp:ListItem Value="">De 11 a 50 unidades</asp:ListItem>
                            <asp:ListItem Value="">De 51 a 100 unidades</asp:ListItem>
                            <asp:ListItem Value="">De 101 a 500 unidades</asp:ListItem>
                            <asp:ListItem Value="">De 501 a 1000 unidades</asp:ListItem>
                            <asp:ListItem Value="">De 1001 a 5000 unidades</asp:ListItem>
                            <asp:ListItem Value="">Mais de 5000 unidades</asp:ListItem>
                            <asp:ListItem Value="">Não soube mensurar</asp:ListItem>
                        </asp:DropDownList>
                    </div>

                    <div id="lbltxtOrigemAgua" class="col-20" style="text-align: left; font-weight: bold; padding-top: 30px;">Qual a Origem da Água Utilizada na Horta?</div>
                    <div class="col-80" style="text-align: left;">
                        <asp:TextBox ID="txtOrigemAgua" runat="server" placeholder="Digite a origem da água utilizada na horta." CssClass="caixa_texto_restrita"
                            MaxLength="250" TabIndex="31" onkeypress="javascript:return handleEnter(this, event);"></asp:TextBox>
                    </div>

                    <div id="lbltxtTipoIrrigacao" class="col-20" style="text-align: left; font-weight: bold; padding-top: 30px;">Tipo de Irrigação Utilizada?</div>
                    <div class="col-80" style="text-align: left;">
                        <asp:TextBox ID="txtTipoIrrigacao" runat="server" placeholder="Digite o tipo de irrigação utilizada." CssClass="caixa_texto_restrita"
                            MaxLength="250" TabIndex="32" onkeypress="javascript:return handleEnter(this, event);"></asp:TextBox>
                    </div>

                    <div id="lbltxtDiasTrabHorta" class="col-20" style="text-align: left; font-weight: bold; padding-top: 30px;">Quais Dias usa para Trabalhar na Horta?</div>
                    <div class="col-80" style="text-align: left;">
                        <asp:TextBox ID="txtDiasTrabHorta" runat="server" placeholder="Digite os dias em que há trabalhadores na horta." CssClass="caixa_texto_restrita"
                            MaxLength="250" TabIndex="33" onkeypress="javascript:return handleEnter(this, event);"></asp:TextBox>
                    </div>

                    <div id="lbltxtHoraTrabHorta" class="col-20" style="text-align: left; font-weight: bold; padding-top: 30px;">Quais os Horários Você Inicia e Termina os Trabalhos?</div>
                    <div class="col-80" style="text-align: left;">
                        <asp:TextBox ID="txtHoraTrabHorta" runat="server" placeholder="Digite os horários em que há trabalhadores na horta." CssClass="caixa_texto_restrita"
                            MaxLength="250" TabIndex="34" onkeypress="javascript:return handleEnter(this, event);"></asp:TextBox>
                    </div>

                    <div id="lbltxtDscLogradouro" class="col-20" style="text-align: left; font-weight: bold; padding-top: 30px;">Nome do Logradouro:</div>
                    <div class="col-80" style="text-align: left;">
                        <asp:TextBox ID="txtDscLogradouro" runat="server" CssClass="caixa_texto_restrita" OnTextChanged="txtDsLogradouro_TextChanged" MaxLength="230" onChange="mostrarLoading();"
                            placeholder="Exemplo: ACLIMAÇÃO" TabIndex="35" onkeypress="javascript:return handleEnter(this, event);" AutoPostBack="true" onkeyup="limitTextLength(this, 230)">
                        </asp:TextBox>
                        <cc1:AutoCompleteExtender ID="AutoCompleteExtender1" TargetControlID="txtDscLogradouro" runat="server" ServiceMethod="GetCompletionLogradouro" UseContextKey="True" CompletionSetCount="20"
                            CompletionListCssClass="autocomplete_completionListElement_maior" CompletionListItemCssClass="autocomplete_listItem" CompletionListHighlightedItemCssClass="autocomplete_highlightedListItem" />
                        <asp:TextBox ID="txtCodLog" runat="server" Visible="false"></asp:TextBox>
                    </div>

                    <div class="col-50" style="padding: 0;">
                        <div id="lbltxtNumLogradouro" class="col-40" style="text-align: left; font-weight: bold; padding-top: 30px;">Número do Logradouro:</div>
                        <div class="col-60" style="text-align: left;">
                            <asp:TextBox ID="txtNumLogradouro" runat="server" Width="100%" CssClass="caixa_texto_restrita" MaxLength="10" placeholder="Digite o número do logradouro (Somente números)"
                                onkeyup="formataInteiro(this,event)" TabIndex="36" onkeypress="javascript:return handleEnter(this, event);">
                            </asp:TextBox>
                        </div>

                        <div id="lblddlBairro" class="col-40" style="text-align: left; padding-top: 30px; font-weight: bold;">Bairro:</div>
                        <div class="col-60" style="text-align: left;">
                            <asp:DropDownList ID="ddlBairro" runat="server" CssClass="ComboBox" TabIndex="37"
                                DataTextField="DSC" DataValueField="COD" Width="100%" onkeypress="javascript:return handleEnter(this, event);">
                            </asp:DropDownList>
                        </div>

                        <div class="col-40" style="text-align: left; padding-top: 30px; font-weight: bold; padding-top: 30px;">Complemento do Logradouro:</div>
                        <div class="col-60" style="text-align: left;">
                            <asp:TextBox ID="txtDscComplemento" runat="server" MaxLength="250" TabIndex="38" CssClass="caixa_texto_restrita" Height="50px" TextMode="MultiLine" Width="100%"
                                placeholder="Digite o complemento para localizar o logradouro." onkeyup="limitTextLength(this, 250)" onkeypress="javascript:return handleEnter(this, event);"></asp:TextBox>
                        </div>

                        <div id="lbltxtDscLatitude" class="col-40" style="text-align: left; font-weight: bold; padding-top: 30px;">Latitude:</div>
                        <div class="col-60" style="text-align: left;">
                            <asp:TextBox ID="txtDscLatitude" runat="server" Width="100%" CssClass="caixa_texto_restrita" MaxLength="50" placeholder="Digite a Latitude" TabIndex="39"
                                onkeypress="javascript:return handleEnter(this, event);" Text="-23," oninput="restrictInput(this, '-23,')">
                            </asp:TextBox>
                        </div>

                        <div id="lbltxtDscLongitude" class="col-40" style="text-align: left; font-weight: bold; padding-top: 30px;">Longitude:</div>
                        <div class="col-60" style="text-align: left;">
                            <asp:TextBox ID="txtDscLongitude" runat="server" Width="100%" CssClass="caixa_texto_restrita" MaxLength="50" placeholder="Digite a Longitude" TabIndex="40"
                                onkeypress="javascript:return handleEnter(this, event);" Text="-46," oninput="restrictInput(this, '-46,')">
                            </asp:TextBox>
                        </div>
                    </div>

                    <div class="col-50" id="divMapa" runat="server" clientidmode="Static" style="padding: 0;">
                        <iframe src="https://sigamapa.santoandre.sp.gov.br/Restrito/indexRestrito_Localiza_Lat_Long.aspx?lat=<%= latitude %>&long=<%= longitude %>"
                            style="border: none; width: 100%; min-height: 400px;"></iframe>
                    </div>

                    <div class="col-100" style="text-align: center;">
                        <asp:Button ID="btnAcao" runat="server" CssClass="DataGridOcultaID" CausesValidation="False" OnClick="btnMapa_Click" OnClientClick="mostrarLoading();" />

                        <asp:Button ID="btnAlertRadio" runat="server" CssClass="botao" Text="Ver Mapa" Width="100px"
                            TabIndex="41" onkeypress="javascript:return handleEnter(this, event);" AccessKey="M" CausesValidation="False"
                            OnClientClick="
                            event.preventDefault();
                            var tipo = document.getElementById('ContentPlaceHolder1_txtTipo').value;

                            if (tipo == 'Deletar') {
                                document.getElementById('ContentPlaceHolder1_hdfSelecao').value = 'LatLong';
                                document.getElementById('ContentPlaceHolder1_btnAcao').click();
                                return false;
                            }

                            swalMapa(tipo).then(result => { 
                            if (result.value == 'CliqueMapa') { 
                               document.getElementById('ContentPlaceHolder1_hdfSelecao').value = 'LatLong'; 
                               document.getElementById('ContentPlaceHolder1_btnVerCliqueMapa').click(); 
                            } 
                            else { 
                               document.getElementById('ContentPlaceHolder1_hdfSelecao').value = result.value; 
                               document.getElementById('ContentPlaceHolder1_btnAcao').click();
                            }
                         });
                         return false;
                          " />
                        <asp:HiddenField ID="hdfSelecao" runat="server"></asp:HiddenField>
                    </div>
                </div>

                <div class="row" id="divBotoesMapa" runat="server" clientidmode="Static">
                    <div class="col-100" style="text-align: center;">
                        <asp:Button ID="btnMapa" runat="server" CssClass="botao" Text="Alterar" Width="100px"
                            CausesValidation="False" OnClick="btnMapa_Click" onkeypress="javascript:return handleEnter(this, event);" OnClientClick="mostrarLoading()" />
                        <asp:Button ID="btnAcaoMapa" runat="server" CssClass="botao" Text="Acao" Width="100px"
                            CausesValidation="False" OnClick="btnAcao_Click" onkeypress="javascript:return handleEnter(this, event);" OnClientClick="mostrarLoading()" />
                        <asp:Button ID="btnConfirmar" runat="server" CssClass="botao" Text="Excluir" Width="100px"
                            CausesValidation="False" OnClientClick="event.preventDefault(); swalExclusao().then(function(result) { 
                                if (result.isConfirmed) { document.getElementById('ContentPlaceHolder1_txtConfirmacao').value = 'Sim'; document.getElementById('ContentPlaceHolder1_btnExcluir').click(); }
                                else { document.getElementById('ContentPlaceHolder1_txtConfirmacao').value = 'Nao'; document.getElementById('ContentPlaceHolder1_btnExcluir').click(); } }); return false; " />

                        <asp:Button ID="btnExcluir" runat="server" CssClass="DataGridOcultaID" CausesValidation="False" OnClick="btnExcluir_Click" />
                        <asp:HiddenField ID="txtConfirmacao" runat="server"></asp:HiddenField>
                    </div>
                </div>

                <div id="modalMapa" class="modal">
                    <div class="modal-content">
                        <span class="modal-close" onclick="closeModal()">×</span>
                        <div class="modal-header" id="modalMapaHeader">
                            <label id="tituloModalMapa" style="font-size: 14px;">Clique no local desejado</label>
                        </div>
                        <div class="col-100" style="text-align: center; font-weight: bold;">
                            <iframe id="mapaClique" src="https://sigamapa.santoandre.sp.gov.br/Restrito/indexRestrito_Clica_Lat_Long.aspx"
                                style="border: none; width: 100%; min-height: 600px;"></iframe>

                            <input type="hidden" id="hdnLatClique" name="hdnLatClique" value="" />
                            <input type="hidden" id="hdnLonClique" name="hdnLonClique" value="" />

                            <br />
                            <br />
                            <asp:Button ID="btnOkCliqueMapa" runat="server" CssClass="botao" Text="Ok" Width="100px"
                                CausesValidation="False" onkeypress="javascript:return handleEnter(this, event);"
                                OnClick="btnOkMapa_Click"
                                OnClientClick="
                                     var latEl = document.getElementById('hdfLatitudeMapa');
                                     var lonEl = document.getElementById('hdfLongitudeMapa');

                                     if (!latEl || !lonEl) {
                                         Swal.fire('Atenção!', 'HiddenField do mapa não encontrado.', 'warning');
                                         return false;
                                     }

                                     var lat = latEl.value;
                                     var lon = lonEl.value;
                                     
                                     console.log('BOTAO OK -> lat =', lat, 'lon =', lon);

                                     if (!lat || !lon) {
                                         alert('Clique no mapa antes de confirmar.'); 
                                         return false; 
                                     }
                                     mostrarLoading();
                                     return true
                                " />
                            <asp:Button ID="btnVerCliqueMapa" runat="server" Text="" Style="display: none;" CausesValidation="False" OnClick="btnCliqueMapa_Click" />
                        </div>
                    </div>
                </div>
            </div>
            </div>
        </div>
    </form>
    <script>
        window.addEventListener("message", function (event) {
            console.log("EVENT.DATA:", event.data);

            if (!event.data) return;

            var hLat = document.getElementById('hdfLatitudeMapa');
            var hLon = document.getElementById('hdfLongitudeMapa');

            if (!hLat || !hLon) {
                console.log("HiddenField não encontrado");
                return;
            }

            var lat = event.data.lat || "";
            var lon = event.data.lon || event.data.lng || "";

            if (lat && lon) {
                hLat.value = lat;
                hLon.value = lon;
                console.log("SALVOU:", lat, lon);
            }
        });
</script>
</asp:Content>

