<%@ Page Language="C#" MasterPageFile="~/AreaRestrita/Portal.Master" AutoEventWireup="true" CodeBehind="EduEquipamentos.aspx.cs" Inherits="WebInterface.AreaRestrita.Educacao.EduEquipamentos" %>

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
            <div class="col-50" style="text-align: left;">
                <uc:BotaoVoltar ID="BotaoVoltar" runat="server" Modo="visibilidade" />
            </div>
            <div class="col-50" style="text-align: right;">
                <uc:BotaoSair runat="server" ID="BotaoSair1" />
            </div>
        </div>

        <div class="AreaNaveg">
            <div class="row">
                <div class="col-100" style="text-align: center;">
                    <asp:Label CssClass="Titulo" ID="lblTitulo" runat="server"></asp:Label>
                    <div class="row" id="divListar" runat="server">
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
                                        <!-- Ativar / Desativar -->
                                        <th>Nome do Equipamento</th>
                                        <th>Tipo de Ensino</th>
                                        <th>Endereço</th>
                                        <th>Telefone</th>
                                        <th class="no-sort">Ativo?</th>
                                    </tr>
                                </thead>
                                <tbody>
                                    <asp:Repeater ID="rptTabelaDados1" runat="server" OnItemDataBound="rptTabelaDados1_ItemDataBound">
                                        <ItemTemplate>
                                            <tr data-id='<%# Eval("ID") %>'>
                                                <td style="width:16px;">
                                                    <img src="../../Includes/Icones/ico_Editar.png" class="action-icon" data-action="editar" title="Editar" style="cursor: pointer;" /></td>
                                                <%-- Ativar/Desativar direto na grid (mesmo fluxo do BancoAlimentos):
                                                     o data-action continua "excluir" porque é o valor que o JS global do SIGA
                                                     repassa ao hfAcao1/hfIdRegistro1; quem decide entre ativar e desativar é o
                                                     code-behind (AlternarAtivo), olhando o IND_ATIVO do registro. --%>
                                                <td style="width:16px;">
                                                    <%# IconeAcaoAtivo(Container.DataItem) %>
                                                </td>
                                                <td><%# Eval("NOM_EQUIPAMENTO") %></td>
                                                <td><%# Eval("ENSINO") %></td>
                                                <td><%# Eval("ENDERECO") %></td>
                                                <td><%# Eval("TELEFONE").ToString().Replace("/", "<br />") %></td>
                                                <td style="text-align: center;">
                                                    <asp:Image ID="imgStatus" runat="server" />
                                                </td>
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

                    <%-- BOTOES DE ACAO DIRETA DA LISTAGEM (fora do divEditar para renderizarem sempre no DOM) --%>
                    <asp:Button ID="btnDesativar" runat="server" CssClass="DataGridOcultaID" CausesValidation="False" OnClick="btnDesativar_Click" />
                    <asp:Button ID="btnReativar" runat="server" CssClass="DataGridOcultaID" CausesValidation="False" OnClick="btnReativar_Click" />
                    <asp:HiddenField ID="txtConfirmacao" runat="server"></asp:HiddenField>

                    <div class="row" id="divEditar" runat="server">
                        <asp:TextBox ID="txtID" runat="server" CssClass="DataGridOcultaID"></asp:TextBox>
                        <%-- Valida(): txtID e obrigatorio quando txtTipo == "Atualizar".
                             Campo oculto: a label fica escondida apenas para que
                             destacarCampos() tenha um alvo (sem destaque visivel). --%>
                        <label id="lbltxtID" for="txtID" style="display: none;">Identificacao (ID):</label>
                        <asp:TextBox ID="txtTipo" runat="server" CssClass="DataGridOcultaID"></asp:TextBox>
                        <div class="col-20" style="text-align: left; padding-top: 30px; font-weight: bold;"><label id="lbltxtNomEquipamento" for="txtNomEquipamento">Nome do equipamento:</label></div>
                        <div class="col-75" style="text-align: left;">
                            <asp:TextBox ID="txtNomEquipamento" runat="server" Width="295px" placeholder="Digite o nome do equipamento" CssClass="caixa_texto_menor" MaxLength="256" TabIndex="1" onkeypress="javascript:return handleEnter(this, event);"></asp:TextBox>
                        </div>

                        <div class="col-20" style="text-align: left; padding-top: 30px; font-weight: bold;"><label id="lblddlTpoEquipamento" for="ddlTpoEquipamento">Tipo de equipamento:</label></div>
                        <div class="col-75" style="text-align: left;">
                            <asp:DropDownList ID="ddlTpoEquipamento" runat="server" CssClass="ComboBox" TabIndex="2" AutoPostBack="true" OnSelectedIndexChanged="ddlTpoEquipamento_SelectedIndexChanged"
                                DataTextField="DSC" DataValueField="COD" Width="150px" onkeypress="javascript:return handleEnter(this, event);" onchange="mostrarLoading();">
                            </asp:DropDownList>
                        </div>

                        <div class="col-20" style="text-align: left; padding-top: 30px; font-weight: bold;"><label id="lbltxtTelefone" for="txtTelefone">Telefone(s):</label></div>
                        <div class="col-75" style="text-align: left;">
                            <asp:TextBox ID="txtTelefone" runat="server" Width="300px" placeholder="Digite o(s) Telefone(s)" CssClass="caixa_texto_menor" TextMode="MultiLine" MaxLength="128" TabIndex="3" onkeydown="formataTelefones(this, 128, event);" onFocus="mostrarTooltip(this,`Digite ';' para outro número. Digite 'R' para ramal`, event)"></asp:TextBox>
                        </div>

                        <div class="col-20" style="text-align: left; padding-top: 30px; font-weight: bold;"><label id="lbltxtEmail" for="txtEmail">Email(s):</label></div>
                        <div class="col-75" style="text-align: left;">
                            <asp:TextBox ID="txtEmail" runat="server" Width="300px" placeholder="Digite o(s) E-mail(s)" CssClass="caixa_texto_menor" TextMode="MultiLine" MaxLength="256" TabIndex="4" onkeydown="return handleKeyDownEmail(this, 'MultiLine', '256', event);" onblur="hideSuggestions();" onfocus="suggestEmails(this, 'Multiline', null);"></asp:TextBox>
                            <div id="emailSuggestions" class="email-suggestions" style="display: none; background-color: #f9f9f9; border: 1px solid #ccc; max-height: 150px; overflow-y: auto; position: absolute;"></div>
                        </div>

                        <div id="divEnsino" runat="server">
                            <div class="col-20" style="text-align: left; padding-top: 30px; font-weight: bold;"><label id="lblddlTpoEnsino" for="ddlTpoEnsino">Tipo de ensino:</label></div>
                            <div class="col-75" style="text-align: left;">
                                <asp:DropDownList ID="ddlTpoEnsino" runat="server" CssClass="ComboBox" TabIndex="5" AutoPostBack="true" OnSelectedIndexChanged="ddlTpoEquipamento_SelectedIndexChanged"
                                    DataTextField="DSC" DataValueField="COD" Width="300px" onkeypress="javascript:return handleEnter(this, event);">
                                </asp:DropDownList>
                            </div>
                        </div>

                        <div id="divEnsPart_Estadual_EJA" runat="server">
                            <div class="col-20" style="text-align: left; padding-top: 30px; font-weight: bold;"><label id="lblddlTipo" for="ddlTipo">Outros tipos de ensino:</label></div>
                            <div class="col-75"  style="text-align: left;">
                                <asp:DropDownList ID="ddlTipo" runat="server" CssClass="ComboBox"
                                    DataTextField="DSC" DataValueField="COD" Width="300px" TabIndex="6">
                                </asp:DropDownList>
                                <asp:Button ID="btnIncluir" runat="server" style="margin-left:10px;" CssClass="botao" Text="Incluir"
                                    OnClick="btnIncluir_Click" ToolTip="Incluir" TabIndex="9" />
                                <asp:ImageButton ID="Msg1" runat='server' ImageUrl="~/Includes/Icones/ico_Info.png"
                                    OnClick="Msg1_Click" ToolTip="Ajuda" />
                            </div>

                            <div class="col-100" style="text-align: center;">
                                <%--Datatable iniciar--%>
                        <table id="TabelaDados2" class="display DtaGrid DtaGridTable" data-hf-acao="<%= hfAcao2.ClientID %>" data-hf-id="<%= hfIdRegistro2.ClientID %>" data-botao="<%= btnTabelaDados2.ClientID %>" style="width: 100%;">
                            <thead>
                                <tr>
                                    <th class="no-sort coluna-icone"></th> <!-- Excluir -->
                                    <th class="DataGridOcultaID">id</th>
                                    <th>Tipo de Ensino</th>
                                </tr>
                            </thead>
                            <tbody>
                                <asp:Repeater ID="rptTabelaDados2" runat="server">
                                    <ItemTemplate>
                                        <tr data-id='<%# Eval("ID") %>'>
                                            <td><img src="../../Includes/Icones/ico_Excluir.png" class="action-icon" data-action="excluir" title="Excluir" style="cursor:pointer;" /></td>
                                            <td class="DataGridOcultaID"><%# Eval("ID") %></td>
                                            <td><%# Eval("DSC_TIPO") %></td>
                                        </tr>
                                    </ItemTemplate>
                                </asp:Repeater>
                            </tbody>
                        </table>
                        <asp:HiddenField ID="hfAcao2" runat="server" />
                        <asp:HiddenField ID="hfIdRegistro2" runat="server" />
                        <asp:Button ID="btnTabelaDados2" runat="server" OnClick="btnTabelaDados2_Click" style="display:none;" />
                        <asp:TextBox ID="txtTipoEquip" runat="server" Style="display:none"></asp:TextBox>
                        <%--Datatable Final - Não incluir nenhum componente entre Datatable iniciar e final--%>
                    </div>

                        </div>
                            <div id="divEnsEstadual" runat="server">
                                <div class="col-20" style="text-align: left; padding-top: 30px; font-weight: bold;"><label id="lbltxtCodCIE" for="txtCodCIE">Código CIE:</label></div>
                                <div class="col-75" style="text-align: left;">
                                    <asp:TextBox ID="txtCodCIE" runat="server" Width="150px" placeholder="Digite o código CIE" CssClass="caixa_texto_menor" MaxLength="32" TabIndex="7" onkeypress="javascript:return handleEnter(this, event);"></asp:TextBox>
                                </div>
                            </div>

                            <div id="divEnsSuperior" runat="server">
                                <div class="col-20" style="text-align: left; padding-top: 30px; font-weight: bold;"><label id="lbltxtCodIE" for="txtCodIE">Código IE:</label></div>
                                <div class="col-75" style="text-align: left;">
                                    <asp:TextBox ID="txtCodIE" runat="server" Width="300px" placeholder="Digite o código IE" CssClass="caixa_texto_menor" MaxLength="32" TabIndex="8" onkeyup="formataInteiro(this,event)" onkeypress="javascript:return handleEnter(this, event);"></asp:TextBox>
                                </div>
                                <div class="col-20" style="text-align: left; padding-top: 30px; font-weight: bold;"><label id="lbltxtNomSigla" for="txtNomSigla">Sigla:</label></div>
                                <div class="col-75" style="text-align: left;">
                                    <asp:TextBox ID="txtNomSigla" runat="server" Width="300px" placeholder="Digite a sigla" CssClass="caixa_texto_menor" MaxLength="32" TabIndex="9" onkeypress="javascript:return handleEnter(this, event);"></asp:TextBox>
                                </div>
                                <div class="col-20" style="text-align: left; padding-top: 30px; font-weight: bold;"><label id="lbltxtCategoria" for="txtCategoria">Categoria:</label></div>
                                <div class="col-75" style="text-align: left;">
                                    <asp:TextBox ID="txtCategoria" runat="server" Width="300px" placeholder="Digite a categoria" CssClass="caixa_texto_menor" MaxLength="128" TabIndex="10" onkeypress="javascript:return handleEnter(this, event);"></asp:TextBox>
                                </div>
                                <div class="col-20" style="text-align: left; padding-top: 30px; font-weight: bold;"><label id="lbltxtEmec" for="txtEmec">Emec:</label></div>
                                <div class="col-75" style="text-align: left;">
                                    <asp:TextBox ID="txtEmec" runat="server" Width="300px" placeholder="Digite o emec" CssClass="caixa_texto_menor" MaxLength="256" TabIndex="11" onkeypress="javascript:return handleEnter(this, event);"></asp:TextBox>
                                </div>
                                <div class="col-20" style="text-align: left; padding-top: 30px; font-weight: bold;"><label id="lbltxtCompl" for="txtCompl">Complemento:</label></div>
                                <div class="col-75" style="text-align: left;">
                                    <asp:TextBox ID="txtCompl" runat="server" Width="300px" placeholder="Digite informações complementares" CssClass="caixa_texto_menor" MaxLength="16" TabIndex="12" onkeypress="javascript:return handleEnter(this, event);"></asp:TextBox>
                                </div>
                            </div>


                            <div class="col-20" style="text-align: left; padding-top: 30px; font-weight: bold;"><label id="lblddlAtivo" for="ddlAtivo">Ativo?</label></div>
                            <div class="col-75" style="text-align: left;">
                                <asp:DropDownList ID="ddlAtivo" runat="server" CssClass="ComboBox" TabIndex="13" Width="150px" onkeypress="javascript:return handleEnter(this, event);">
                                    <asp:ListItem Value="-1">Selecione</asp:ListItem>
                                    <asp:ListItem Value="0">Não</asp:ListItem>
                                    <asp:ListItem Value="1">Sim</asp:ListItem>
                                </asp:DropDownList>
                            </div>

                            <div id="divFuncionamento" runat="server">
                                <div class="col-20" style="text-align: left; padding-top: 30px; font-weight: bold;"><label id="lblFuncionamento">Funcionamento:</label></div>
                                <div class="col-75" id="divPrimeiroFunc" style="display:flex; flex-direction:row; grid-gap:4px;">
                                    <div>
                                        <label id="lbltxtFuncionamentoInicio" for="txtFuncionamentoInicio">Início</label><br />
                                        <asp:TextBox ID="txtFuncionamentoInicio"
                                            runat="server"
                                            Width="100px" TextMode="Time"
                                            CssClass="caixa_texto_menor"></asp:TextBox>
                                    </div>
                                    <div>
                                        <label id="lbltxtFuncionamentoFim" for="txtFuncionamentoFim">Fim</label><br />
                                        <asp:TextBox ID="txtFuncionamentoFim"
                                            runat="server"
                                            Width="100px" TextMode="Time"
                                            CssClass="caixa_texto_menor"></asp:TextBox>
                                    </div>
                                </div>
                            </div>

                            <div id="divEnsEduCesa" runat="server">
                                <div class="col-20" style="text-align: left; padding-top: 30px; font-weight: bold;">
                                    <label id="lbltxtSegundaInicio" for="txtSegundaInicio">Segunda-Feira:</label>
                                </div>
                                <div class="col-75" style="display:flex; flex-direction:row; grid-gap:4px;">
                                    <div>
                                        <label>Início</label><br />
                                        <asp:TextBox ID="txtSegundaInicio" runat="server" Width="100px"
                                            TextMode="Time" CssClass="caixa_texto_menor"></asp:TextBox>
                                    </div>
                                    <div>
                                        <label id="lbltxtSegundaFim" for="txtSegundaFim">Fim</label><br />
                                        <asp:TextBox ID="txtSegundaFim" runat="server" Width="100px"
                                            TextMode="Time" CssClass="caixa_texto_menor"></asp:TextBox>
                                    </div>
                                </div>

                                <div class="col-20" style="text-align: left; padding-top: 30px; font-weight: bold;">
                                    <label id="lbltxtTercaInicio" for="txtTercaInicio">Terça-Feira:</label>
                                </div>
                                <div class="col-75" style="display:flex; flex-direction:row; grid-gap:4px;">
                                    <div>
                                        <label>Início</label><br />
                                        <asp:TextBox ID="txtTercaInicio" runat="server" Width="100px"
                                            TextMode="Time" CssClass="caixa_texto_menor"></asp:TextBox>
                                    </div>
                                    <div>
                                        <label id="lbltxtTercaFim" for="txtTercaFim">Fim</label><br />
                                        <asp:TextBox ID="txtTercaFim" runat="server" Width="100px"
                                            TextMode="Time" CssClass="caixa_texto_menor"></asp:TextBox>
                                    </div>
                                </div>

                                <div class="col-20" style="text-align: left; padding-top: 30px; font-weight: bold;">
                                    <label id="lbltxtQuartaInicio" for="txtQuartaInicio">Quarta-Feira:</label>
                                </div>
                                <div class="col-75" style="display:flex; flex-direction:row; grid-gap:4px;">
                                    <div>
                                        <label>Início</label><br />
                                        <asp:TextBox ID="txtQuartaInicio" runat="server" Width="100px"
                                            TextMode="Time" CssClass="caixa_texto_menor"></asp:TextBox>
                                    </div>
                                    <div>
                                        <label id="lbltxtQuartaFim" for="txtQuartaFim">Fim</label><br />
                                        <asp:TextBox ID="txtQuartaFim" runat="server" Width="100px"
                                            TextMode="Time" CssClass="caixa_texto_menor"></asp:TextBox>
                                    </div>
                                </div>

                                <div class="col-20" style="text-align: left; padding-top: 30px; font-weight: bold;">
                                    <label id="lbltxtQuintaInicio" for="txtQuintaInicio">Quinta-Feira:</label>
                                </div>
                                <div class="col-75" style="display:flex; flex-direction:row; grid-gap:4px;">
                                    <div>
                                        <label>Início</label><br />
                                        <asp:TextBox ID="txtQuintaInicio" runat="server" Width="100px"
                                            TextMode="Time" CssClass="caixa_texto_menor"></asp:TextBox>
                                    </div>
                                    <div>
                                        <label id="lbltxtQuintaFim" for="txtQuintaFim">Fim</label><br />
                                        <asp:TextBox ID="txtQuintaFim" runat="server" Width="100px"
                                            TextMode="Time" CssClass="caixa_texto_menor"></asp:TextBox>
                                    </div>
                                </div>

                                <div class="col-20" style="text-align: left; padding-top: 30px; font-weight: bold;">
                                    <label id="lbltxtSextaInicio" for="txtSextaInicio">Sexta-Feira:</label>
                                </div>
                                <div class="col-75" style="display:flex; flex-direction:row; grid-gap:4px;">
                                    <div>
                                        <label>Início</label><br />
                                        <asp:TextBox ID="txtSextaInicio" runat="server" Width="100px"
                                            TextMode="Time" CssClass="caixa_texto_menor"></asp:TextBox>
                                    </div>
                                    <div>
                                        <label id="lbltxtSextaFim" for="txtSextaFim">Fim</label><br />
                                        <asp:TextBox ID="txtSextaFim" runat="server" Width="100px"
                                            TextMode="Time" CssClass="caixa_texto_menor"></asp:TextBox>
                                    </div>
                                </div>

                                <div class="col-20" style="text-align: left; padding-top: 30px; font-weight: bold;">
                                    <label id="lbltxtSabadoInicio" for="txtSabadoInicio">Sábado:</label>
                                </div>
                                <div class="col-75" style="display:flex; flex-direction:row; grid-gap:4px;">
                                    <div>
                                        <label>Início</label><br />
                                        <asp:TextBox ID="txtSabadoInicio" runat="server" Width="100px"
                                            TextMode="Time" CssClass="caixa_texto_menor"></asp:TextBox>
                                    </div>
                                    <div>
                                        <label id="lbltxtSabadoFim" for="txtSabadoFim">Fim</label><br />
                                        <asp:TextBox ID="txtSabadoFim" runat="server" Width="100px"
                                            TextMode="Time" CssClass="caixa_texto_menor"></asp:TextBox>
                                    </div>
                                </div>

                                <div class="col-20" style="text-align: left; padding-top: 30px; font-weight: bold;">
                                    <label id="lbltxtDomingoInicio" for="txtDomingoInicio">Domingo:</label>
                                </div>
                                <div class="col-75" style="display:flex; flex-direction:row; grid-gap:4px;">
                                    <div>
                                        <label>Início</label><br />
                                        <asp:TextBox ID="txtDomingoInicio" runat="server" Width="100px"
                                            TextMode="Time" CssClass="caixa_texto_menor"></asp:TextBox>
                                    </div>
                                    <div>
                                        <label id="lbltxtDomingoFim" for="txtDomingoFim">Fim</label><br />
                                        <asp:TextBox ID="txtDomingoFim" runat="server" Width="100px"
                                            TextMode="Time" CssClass="caixa_texto_menor"></asp:TextBox>
                                    </div>
                                </div>
                            </div>

                            <div id="divEnsEja_Emei_Creches" runat="server">
                                <div class="col-20" style="text-align: left; padding-top: 30px; font-weight: bold;"><label id="lbltxtCapacidadeTotal" for="txtCapacidadeTotal">Capacidade total:</label></div>
                                <div class="col-75" style="text-align: left;">
                                    <asp:TextBox ID="txtCapacidadeTotal" runat="server" Width="150px" placeholder="Digite a capacidade total" CssClass="caixa_texto_menor" MaxLength="32" TabIndex="22" onkeyup="formataInteiro(this,event)" onkeypress="javascript:return handleEnter(this, event);"></asp:TextBox>
                                </div>
                            </div>

                            <div id="divEnsEmeief" runat="server">
                                <div class="col-20" style="text-align: left; padding-top: 30px; font-weight: bold;"><label id="lbltxtPreCapacTotal" for="txtPreCapacTotal">Capacidade total (pré-escola):</label></div>
                                <div class="col-75" style="text-align: left;">
                                    <asp:TextBox ID="txtPreCapacTotal" runat="server" Width="150px" placeholder="Digite a capacidade" CssClass="caixa_texto_menor" MaxLength="32" TabIndex="23" onkeyup="formataInteiro(this,event)" onkeypress="javascript:return handleEnter(this, event);"></asp:TextBox>
                                </div>
                                <div class="col-20" style="text-align: left; padding-top: 30px; font-weight: bold;"><label id="lbltxtPreVagasDisp" for="txtPreVagasDisp">Vagas disponíveis (pré-escola):</label></div>
                                <div class="col-75" style="text-align: left;">
                                    <asp:TextBox ID="txtPreVagasDisp" runat="server" Width="150px" placeholder="Digite as vagas" CssClass="caixa_texto_menor" MaxLength="32" TabIndex="24" onkeyup="formataInteiro(this,event)" onkeypress="javascript:return handleEnter(this, event);"></asp:TextBox>
                                </div>
                                <div class="col-20" style="text-align: left; padding-top: 30px; font-weight: bold;"><label id="lbltxtFundCapacTotal" for="txtFundCapacTotal">Capacidade total (Fundamental, 1º ao 5º):</label></div>
                                <div class="col-75" style="text-align: left;">
                                    <asp:TextBox ID="txtFundCapacTotal" runat="server" Width="150px" placeholder="Digite a capacidade" CssClass="caixa_texto_menor" MaxLength="32" TabIndex="25" onkeyup="formataInteiro(this,event)" onkeypress="javascript:return handleEnter(this, event);"></asp:TextBox>
                                </div>
                                <div class="col-20" style="text-align: left; padding-top: 30px; font-weight: bold;"><label id="lbltxtFundVagasDisp" for="txtFundVagasDisp">Vagas disponíveis (Fundamental, 1º ao 5º):</label></div>
                                <div class="col-75" style="text-align: left;">
                                    <asp:TextBox ID="txtFundVagasDisp" runat="server" Width="150px" placeholder="Digite as vagas" CssClass="caixa_texto_menor" MaxLength="32" TabIndex="26" onkeyup="formataInteiro(this,event)" onkeypress="javascript:return handleEnter(this, event);"></asp:TextBox>
                                </div>
                            </div>

                            <div id="divEnsCreches" runat="server">
                                <div class="col-20" style="text-align: left; padding-top: 30px; font-weight: bold;"><label id="lbltxtVagasDisp" for="txtVagasDisp">Vagas disponíveis:</label></div>
                                <div class="col-75" style="text-align: left;">
                                    <asp:TextBox ID="txtVagasDisp" runat="server" Width="150px" placeholder="Digite as vagas" CssClass="caixa_texto_menor" MaxLength="32" TabIndex="27" onkeyup="formataInteiro(this,event)" onkeypress="javascript:return handleEnter(this, event);"></asp:TextBox>
                                </div>
                                <div class="col-20" style="text-align: left; padding-top: 30px; font-weight: bold;"><label id="lbltxtListaEspera" for="txtListaEspera">Número da lista de espera:</label></div>
                                <div class="col-75" style="text-align: left;">
                                    <asp:TextBox ID="txtListaEspera" runat="server" Width="150px" placeholder="Somente Nº" CssClass="caixa_texto_menor" MaxLength="32" TabIndex="28" onkeyup="formataInteiro(this,event)" onkeypress="javascript:return handleEnter(this, event);"></asp:TextBox>
                                </div>
                            </div>

                            <div id="divEnsEja" runat="server">
                                <div class="col-20" style="text-align: left; padding-top: 30px; font-weight: bold;"><label id="lbltxtNumeroClasses" for="txtNumeroClasses">Número de classes:</label></div>
                                <div class="col-75" style="text-align: left;">
                                    <asp:TextBox ID="txtNumeroClasses" runat="server" Width="150px" placeholder="Somente Nº" CssClass="caixa_texto_menor" MaxLength="32" TabIndex="29" onkeyup="formataInteiro(this,event)" onkeypress="javascript:return handleEnter(this, event);"></asp:TextBox>
                                </div>
                                <div class="col-20" style="text-align: left; padding-top: 30px; font-weight: bold;"><label id="lbltxtCapacidClasse" for="txtCapacidClasse">Capacidade da classe:</label></div>
                                <div class="col-75" style="text-align: left;">
                                    <asp:TextBox ID="txtCapacidClasse" runat="server" Width="150px" placeholder="Somente Nº" CssClass="caixa_texto_menor" MaxLength="32" TabIndex="30" onkeyup="formataInteiro(this,event)" onkeypress="javascript:return handleEnter(this, event);"></asp:TextBox>
                                </div>
                            </div>


                            <%-- PADRÃO --%>

                            <div class="col-50" style="padding:0;">
                                <div class="col-40" style="text-align: left; font-weight: bold; padding-top: 30px;"><label id="lbltxtNomLog" for="txtNomLog">Nome do Logradouro:</label></div>
                                <div class="col-60" style="text-align: left;">
                                    <asp:TextBox ID="txtNomLog" runat="server" Width="300px" CssClass="caixa_texto_menor" OnTextChanged="txtDscEndereco_TextChanged" MaxLength="500" placeholder="Exemplo: ACLIMAÇÃO" TabIndex="31" onkeypress="javascript:return handleEnter(this, event);" onchange="mostrarLoading();" AutoPostBack="true"></asp:TextBox>
                                    <cc1:AutoCompleteExtender ID="AutoCompleteExtender1" TargetControlID="txtNomLog" runat="server"
                                        ServiceMethod="GetCompletionLogradouro" UseContextKey="True" CompletionSetCount="20"
                                        CompletionListCssClass="autocomplete_completionListElement"
                                        CompletionListItemCssClass="autocomplete_listItem"
                                        CompletionListHighlightedItemCssClass="autocomplete_highlightedListItem" />
                                    <asp:TextBox ID="txtCodLog" runat="server" Visible="false"></asp:TextBox>
                                    <%-- Valida(): txtCodLog e obrigatorio ("selecione da lista").
                                         Visible="false" => nao renderiza; label oculta de
                                         espelhamento para destacarCampos() nao quebrar. --%>
                                    <label id="lbltxtCodLog" for="txtCodLog" style="display: none;">Codigo do logradouro:</label>
                                </div>

                                <div class="col-40" style="text-align: left; font-weight: bold; padding-top: 30px;"><label id="lbltxtNumLog" for="txtNumLog">Número do Logradouro:</label></div>
                                <div class="col-60" style="text-align: left;">
                                    <asp:TextBox ID="txtNumLog" runat="server" Width="150px" CssClass="caixa_texto_menor" MaxLength="10" placeholder="Somente Nº" onkeyup="formataInteiro(this,event)" TabIndex="32" onkeypress="javascript:return handleEnter(this, event);"></asp:TextBox>
                                </div>

                                <div class="col-40" style="text-align: left; padding-top: 30px; font-weight: bold;"><label id="lblddlBairro" for="ddlBairro">Bairro:</label></div>
                                <div class="col-60" style="text-align: left;">
                                    <asp:DropDownList ID="ddlBairro" runat="server" CssClass="ComboBox" TabIndex="33"
                                        DataTextField="DSC" DataValueField="COD" Width="300px" onkeypress="javascript:return handleEnter(this, event);">
                                    </asp:DropDownList>
                                </div>

                                <div class="col-40" style="text-align: left; font-weight: bold; padding-top: 30px;"><label id="lbltxtDscLatitude" for="txtDscLatitude">Latitude:</label></div>
                                <div class="col-60" style="text-align: left;">
                                    <asp:TextBox ID="txtDscLatitude" runat="server" Width="150px" CssClass="caixa_texto_menor" MaxLength="50" placeholder="Digite a Latitude" TabIndex="34" Text="-23," oninput="formataCoordenadas(this, event)"></asp:TextBox>
                                </div>

                                <div class="col-40" style="text-align: left; font-weight: bold; padding-top: 30px;"><label id="lbltxtDscLongitude" for="txtDscLongitude">Longitude:</label></div>
                                <div class="col-60" style="text-align: left;">
                                    <asp:TextBox ID="txtDscLongitude" runat="server" Width="150px" CssClass="caixa_texto_menor" MaxLength="50" placeholder="Digite a Longitude" TabIndex="35" Text="-46," oninput="formataCoordenadas(this, event)"></asp:TextBox>
                                </div>
                            
                                <div id="divtxtPlusCode">
                                    <div class="col-40" style="text-align: left; font-weight: bold; padding-top: 30px;">Cep Digital:</div>
                                    <div class="col-60" style="text-align: left;">
                                         <input type="text" id="txtPlusCode" class="caixa_texto_restrita" style="width: 200px;" maxlength="60"
                                            placeholder="Ex.: 588M8FW7+Q4 ou 8FW7+Q4" autocomplete="off"
                                            onkeypress="if (event.key === 'Enter') { converterPlusCode(); return false; }" />
                                        <input type="button" class="botao" value="Converter" onclick="converterPlusCode();" style="margin-left: 6px;" />
                                        <div id="lbltxtPlusCode" style="font-size: 0.9em; margin-top: 4px; min-height: 1.2em;"></div>
                                    </div>
                                </div>
</div>
                                <div class="col-50" style="padding:0;">
                                    <div class="row" id="divMapa" runat="server" clientidmode="Static">

                                        <div class="col-100" style="text-align: center; font-weight: bold;">
                                            <iframe src="https://sigamapa.santoandre.sp.gov.br/Restrito/indexRestrito_Localiza_Lat_Long.php?lat=<%= latitude %>&long=<%= longitude %>"
                                                style="border: none; width: 100%; min-height: 400px;"></iframe>
                                        </div>
                                        <asp:Label ID="lblEnderecoAproximado" runat="server" Visible="false"
                                            style="display: block; margin-top: 8px; padding: 8px 12px; background: #f0f7ee; border-left: 3px solid #4a7c2f; color: #333; font-size: 0.9em;"></asp:Label>
                                     </div>
                                </div>
                            <div class="col-100" style="text-align: center;">
                                <asp:Button ID="btnAcao" runat="server" CssClass="DataGridOcultaID" CausesValidation="False" OnClick="btnMapa_Click" OnClientClick="mostrarLoading()" />
                                <asp:Button ID="btnAlertRadio" runat="server" CssClass="botao" Text="Ver Mapa" Width="100px"
                                    TabIndex="39" onkeypress="javascript:return handleEnter(this, event);" AccessKey="M" CausesValidation="False"
                                    OnClientClick="event.preventDefault(); swalMapa(document.getElementById('ContentPlaceHolder1_txtTipo').value).then(result => { if (!result || !result.value) { return; } if (result.value == 'CliqueMapa') { document.getElementById('ContentPlaceHolder1_hdfCliqueMapa').value = ''; document.getElementById('ContentPlaceHolder1_hdfSelecao').value = 'CliqueMapa'; document.getElementById('ContentPlaceHolder1_btnVerCliqueMapa').click(); } else { document.getElementById('ContentPlaceHolder1_hdfSelecao').value = result.value; document.getElementById('ContentPlaceHolder1_btnAcao').click(); } });" />
                                <asp:HiddenField ID="hdfSelecao" runat="server"></asp:HiddenField>
                                <!-- AJUSTE: marcado com "1" pelo postMessage do iframe quando o usuário clica no mapa do modal -->
                                <asp:HiddenField ID="hdfCliqueMapa" runat="server"></asp:HiddenField>
                            </div>

                                <div id="divBotoes" runat="server" class="col-100" style="text-align: center;">
                                    <asp:Button ID="btnMapa" runat="server" CssClass="botao" Text="Alterar" Width="100px"
                                        CausesValidation="False" OnClick="btnMapa_Click" onkeypress="javascript:return handleEnter(this, event);" OnClientClick="mostrarLoading()" />
                                    <asp:Button ID="btnAcaoMapa" runat="server" CssClass="botao" Text="Acao" Width="100px"
                                        CausesValidation="False" OnClick="btnAcao_Click" onkeypress="javascript:return handleEnter(this, event);" OnClientClick="mostrarLoading()" />
                                </div>
                        </div>
                    </div>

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
                        <br />
                        <br />
                        <asp:Button ID="btnOkCliqueMapa" runat="server" CssClass="botao" Text="Ok" Width="100px"
                            CausesValidation="False" onkeypress="javascript:return handleEnter(this, event);" OnClick="btnOkMapa_Click" />
                        <asp:Button ID="btnVerCliqueMapa" runat="server" Text="" Style="display: none;" CausesValidation="False" OnClick="btnCliqueMapa_Click" />
                    </div>
                </div>
            </div>

            <script>
                // Ouvinte de mensagens (adicionado apenas uma vez)
                window.addEventListener("message", function (event) {
                    // Verifica se os dados enviados contêm lat e lon
                    if (event.data && event.data.lat && event.data.lon) {
                        document.getElementById('<%= txtDscLatitude.ClientID %>').value = event.data.lat;
                        document.getElementById('<%= txtDscLongitude.ClientID %>').value = event.data.lon;

                        // AJUSTE: confirma que o usuário clicou no mapa (exigido pelo Ok do modal)
                        document.getElementById('<%= hdfCliqueMapa.ClientID %>').value = '1';
                    }
                }, false);
            </script>

            <script type="text/javascript">
                // AJUSTE: abre o modal do mapa de clique (o .cs chama abrirModalMapaClique())
                function abrirModalMapaClique() {

                    if (typeof openModal === 'function') { openModal(); return; }

                    var modal = document.getElementById('modalMapa');

                    if (modal) { modal.style.display = 'block'; }

                }
            </script>

            <script>
                function dispararSwal(mensagens, campos) {
                    return Swal.fire({
                        title: 'Atenção!',
                        html: mensagens,
                        icon: 'warning',
                        didClose: () => {
                            destacarCampos(campos);
                        }
                    });
                }

                function destacarCampos(campos) {
                    if (campos == null) return;

                    if (typeof campos === "string") {
                        campos = campos.trim();

                        if (campos === "") return;

                        try {
                            campos = JSON.parse(campos);
                        } catch (e) {
                            console.warn("destacarCampos: JSON inválido", campos, e);
                            return;
                        }
                    }

                    if (!Array.isArray(campos) || campos.length === 0) return;

                    campos.forEach(function (id) {
                        const label = document.getElementById('lbl' + id);

                        if (label) {
                            label.style.color = "red";

                            if (!label.innerText.includes("*")) {
                                label.innerText += " *";
                            }
                        }
                    });
                }

                // Reativação (mesmo popup do BancoAlimentos, acionado pelo ícone da grid)
                function swalReativacao() {
                    return Swal.fire({
                        title: 'Atenção!',
                        text: 'Deseja reativar este equipamento para que volte a aparecer no mapa?',
                        icon: 'info',
                        showCancelButton: true,
                        confirmButtonColor: '#3085d6',
                        cancelButtonColor: '#d33',
                        confirmButtonText: 'Sim, reativar!',
                        cancelButtonText: 'Cancelar'
                    });
                }

            </script>
            <script src="<%= ResolveUrl("~/Includes/Plus_Code/openlocationcode.js") %>"></script>
        <script src="<%= ResolveUrl("~/Includes/Plus_Code/plus_code_form.js") %>"></script>
        <script>
            PlusCodeForm.configurar({
                modo: 'B',
                latId: '<%= txtDscLatitude.ClientID %>',
                lngId: '<%= txtDscLongitude.ClientID %>',
                hdfSelecaoId: '<%= hdfSelecao.ClientID %>',
                btnOkId: '<%= btnOkCliqueMapa.ClientID %>',
                esconderSe: function () { return !document.getElementById('<%= btnAlertRadio.ClientID %>'); }
            });
        </script>

    </form>
</asp:Content>


