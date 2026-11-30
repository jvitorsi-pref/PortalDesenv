<%@ Page Title="" Language="C#" MasterPageFile="~/AreaRestrita/Portal.Master" AutoEventWireup="true" CodeBehind="Atividades.aspx.cs" Inherits="WebInterface.AreaRestrita.AdmSiga.Equipe.Atividades" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>
<%@ Register Src="~/AreaRestrita/Controles/BotaoSair.ascx" TagName="BotaoSair" TagPrefix="uc" %>
<%@ Register Src="~/AreaRestrita/Controles/BotaoVoltar.ascx" TagName="BotaoVoltar" TagPrefix="uc" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <style>
        .no-scroll {
            overflow: hidden;
        }
        .column_completa {
            flex: 1;
            background-color: #fff;
            border-radius: 4px;
            box-shadow: 0 1px 4px rgba(0, 0, 0, 0.1);
            padding: 16px;
            display: flex;
            flex-direction: column;
            align-items: center;
            gap: 12px;
        }

        .column {
            flex: 1;
            border-radius: 4px;
            display: flex;
            flex-direction: column;
            max-height: 632px;
            overflow: hidden;
        }

        .column-header {
            font-size: 16px;
            font-weight: bold;
            color: #333;
            margin-bottom: 16px;
            text-align: center;
            display: flex;
            justify-content: center;
            align-items: center;
        }

/* --- ESTILOS DO TOOLTIP (BALÃO DE INFORMAÇÃO) CORRIGIDOS --- */
        .tooltip {
            display: inline-block;
            margin-left: 8px;
        }
        .tooltip .tooltiptext {
            visibility: hidden;
            width: 220px;
            background-color: #333;
            color: #fff;
            text-align: center;
            border-radius: 6px;
            padding: 10px;
            /* A MÁGICA AQUI: position fixed escapa da "tesoura" do overflow:hidden */
            position: fixed; 
            z-index: 99999;
            opacity: 0;
            transition: opacity 0.3s;
            font-size: 12px;
            font-weight: normal;
            line-height: 1.4;
            box-shadow: 0 4px 8px rgba(0,0,0,0.2);
        }
        /* Setinha apontando pra cima (o balão vai abrir para baixo) */
        .tooltip .tooltiptext::after {
            content: "";
            position: absolute;
            bottom: 100%; 
            left: 50%;
            margin-left: -5px;
            border-width: 5px;
            border-style: solid;
            border-color: transparent transparent #333 transparent;
        }
        .tooltip .tooltiptext.show {
            visibility: visible;
            opacity: 1;
        }
        /* ------------------------------------------------ */

        .card-User {
            background-color: white; 
            border: 3px solid var(--user-color);
            border-radius: 4px;
            padding: 12px;
            margin-bottom: 12px;
            text-align: center;
            cursor: pointer;
            transition: transform 0.2s;
            white-space: normal;
        }

        .card-User:hover {
            font-size: 14px;
            background-color: var(--user-color); 
        }

        .modal {
            display: none;
            position: fixed;
            top: 0;
            left: 0;
            width: 100%;
            height: 100%;
            background-color: rgba(0, 0, 0, 0.5);
            justify-content: center;
            align-items: center;
            z-index: 998;
        }

        .modal-content {
            background-color: white;
            padding: 20px;
            border-radius: 8px;
            text-align: left;
            width: 75%;
            max-height: 800px; 
            overflow:auto;
        }

        .modal-close {
            float: right;
            cursor: pointer;
            color: red;
            font-size: 18px;
        }

        .selector-container {
            display: flex;
            justify-content: center;
            align-items: center;
            gap: 10px; 
        }

        .selector {
            width: 30px;
            height: 30px;
            border-radius: 12px;
            background-color: #ccc;
            display: flex;
            justify-content: center;
            align-items: center;
            color: white;
            font-size: 12px;
            font-weight: bold;
            cursor: pointer;
            transition: background-color 0.3s, width 0.3s, height 0.3s;
            overflow: hidden;
            position: relative;
        }

        .selector.active {
            background-color: #9c9994;
            color: white;
            width: 120px; 
            border-radius: 5px; 
        }

        .selector.active::after {
            content: attr(data-text); 
            position: absolute;
            font-size: 12px;
        }

        .selector-users {
            width: 40px;
            height: 30px;
            border-radius: 12px;
            background-color: #ccc;
            display: flex;
            justify-content: center;
            align-items: center;
            color: black;
            font-size: 12px;
            font-weight: bold;
            cursor: pointer;
            transition: background-color 0.3s, width 0.3s, height 0.3s;
            overflow: hidden;
            position: relative;
            border: none;
        }

        .truncate-text {
            max-width: 540px; 
            overflow: hidden;
            white-space: nowrap;
            text-overflow: ellipsis;
        }

        .radio-list-estilizado td {
            padding: 8px 15px; 
            border: 1px solid #cccccc; 
            border-radius: 20px; 
            margin-right: 10px; 
            background-color: var(--prioridade-cor);
            display: inline-flex;
            align-items: center;
            transition: all 0.2s ease-in-out; 
        }

        .radio-list-estilizado td:hover {
            border-color: #333;
            cursor: pointer;
            transform: translateY(-2px); 
            box-shadow: 0 2px 5px rgba(0,0,0,0.1);
        }

        .radio-list-estilizado label {
            cursor: pointer;
            margin-left: 5px; 
        }

        .ver-mais-btn {
            display: none;
            margin-top: auto;
            padding: 8px 18px;
            border-radius: 5px;
            font-weight: bold;
            text-transform: uppercase;
            text-decoration: none !important;
        }
    </style>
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
            <div class="row" style="background-color: #f4f4f4;" id="divVisualizar" runat="server">
                <h2 class="Titulo" style="text-align: center;">Painel Kanban</h2>

                <div class="col-100" style="display: flex; justify-content: space-between;">
                    <div style="display: flex; gap: 10px">
                        <asp:Button ID="btnGerenciar" runat="server" CssClass="botao" OnClick="btnGerenciar_Click" Text="Gerenciar" CausesValidation="False" />
                        <asp:Button ID="btnNovaAtv" runat="server" CssClass="botao" OnClick="btnNovaAtv_Click" Text="Adicionar" CausesValidation="False" />
                    </div>
                    <div style="display: flex; gap: 10px">
                        <asp:TextBox ID="txtPesquisarAtv" runat="server" CssClass="caixa_texto_menor" Width="300px" Height="30px" 
                            placeholder="Pesquise uma atividade" onkeypress="javascript:return handleEnter(this, event);" />
                        <asp:Button ID="btnPesquisarAtv" runat="server" CssClass="botao" CausesValidation="false" Text="Pesquisar" OnClick="btnPesquisarAtv_Click" OnClientClick="mostrarLoading();" />
                    </div>
                </div>

                <div class="col-100" id="divLegendUsers" style="padding: 0px 15px">
                    <div class="selector-container" style="grid-gap: 7px">

                        <asp:Button ID="btnAreaExterna" runat="server" CssClass="selector-users" CausesValidation="False"
                            Text="Área Externa" Style="width: auto; padding: 0 10px; cursor: pointer;"
                            OnClick="btnAreaExterna_Click" OnClientClick="mostrarLoading();" />

                        <asp:Repeater ID="rpUsersColors" runat="server" OnItemCommand="rpUsersColors_ItemCommand" OnItemDataBound="rpUsersColors_ItemDataBound">
                            <ItemTemplate>
                                <asp:Button ID="btnUsuarios" runat="server" CssClass="selector-users" CausesValidation="False"
                                    CommandName="filtrar" CommandArgument='<%# Eval("ID") %>'
                                    OnClientClick="mostrarLoading();"
                                    Text='<%# Eval("DSC_EMAIL").ToString().Substring(0,3).ToUpper() %>' />
                            </ItemTemplate>
                        </asp:Repeater>

                    </div>
                </div>

                <!-- LEGENDA DE PRIORIDADES -->
                <div class="col-100" style="text-align: center; margin-top: 30px; margin-bottom: 5px; font-size: 14px; font-weight: bold; color: #333;">
                    🔴 Muito Alta &nbsp;&nbsp;|&nbsp;&nbsp; 🟠 Alta &nbsp;&nbsp;|&nbsp;&nbsp; 🟡 Moderada &nbsp;&nbsp;|&nbsp;&nbsp; 🟢 Baixa &nbsp;&nbsp;|&nbsp;&nbsp; (Vazio) Sem Prioridade
                </div>

                <%-- Atividades --%>
                <div id="detailData" style="display: flex; gap: 16px; padding: 16px; background-color: #f4f5f7;">
                    
                    <div class="column_completa">
                        <div class="column" id="divIdealizacao" data-status-id="1">
                            <div class="column-header">
                                Idealização
                                <div class="tooltip">
                                    <img src="../../../Includes/Icones/ico_Info.png" width="15" height="15" style="cursor: pointer;" onclick="toggleTooltip(this, event);" />
                                    <span class="tooltiptext">São demandas mapeadas, ideias ou solicitações que chegaram, mas ainda não foram priorizadas nem detalhadas para a equipe.</span>
                                </div>
                            </div>
                            <asp:Repeater ID="rpIdealizacao" runat="server" OnItemCommand="EditarAtividade_ItemCommand" OnItemDataBound="rpAtividades_ItemDataBound">
                                <ItemTemplate>
                                    <asp:Button ID="btnAtividade" runat="server" class="card-User" CausesValidation="False"  OnClientClick="mostrarLoading();"
                                        CommandName="Editar" CommandArgument='<%# Eval("ID") %>' Text='<%# Eval("DSC_TITULO") %>' />
                                </ItemTemplate>
                            </asp:Repeater>
                        </div>
                        <div><button class="botao ver-mais-btn" onclick="btnVerMais(event, this);">Ver Mais</button></div>
                    </div>

                    <div class="column_completa">
                        <div class="column" id="divNovo" data-status-id="2">
                            <div class="column-header">
                                A Iniciar
                                <div class="tooltip">
                                    <img src="../../../Includes/Icones/ico_Info.png" width="15" height="15" style="cursor: pointer;" onclick="toggleTooltip(this, event);" />
                                    <span class="tooltiptext">A tarefa já foi refinada, priorizada e está na fila pronta para ser puxada por alguém da equipe.</span>
                                </div>
                            </div>
                            <asp:Repeater ID="rpNovo" runat="server" OnItemCommand="EditarAtividade_ItemCommand" OnItemDataBound="rpAtividades_ItemDataBound">
                                <ItemTemplate>
                                    <asp:Button ID="btnAtividade" runat="server" class="card-User" CausesValidation="False" OnClientClick="mostrarLoading();"
                                        CommandName="Editar" CommandArgument='<%# Eval("ID") %>' Text='<%# Eval("DSC_TITULO") %>' />
                                </ItemTemplate>
                            </asp:Repeater>
                        </div>
                        <div><button class="botao ver-mais-btn" onclick="btnVerMais(event, this);">Ver Mais</button></div>
                    </div>

                    <div class="column_completa">
                        <div class="column" id="divProgresso" data-status-id="3">
                            <div class="column-header">
                                Em Andamento
                                <div class="tooltip">
                                    <img src="../../../Includes/Icones/ico_Info.png" width="15" height="15" style="cursor: pointer;" onclick="toggleTooltip(this, event);" />
                                    <span class="tooltiptext">Trabalho ativo. Alguém da equipe está desenvolvendo ou modelando esta demanda no momento.</span>
                                </div>
                            </div>
                            <asp:Repeater ID="rpProgresso" runat="server" OnItemCommand="EditarAtividade_ItemCommand" OnItemDataBound="rpAtividades_ItemDataBound">
                                <ItemTemplate>
                                    <asp:Button ID="btnAtividade" runat="server" class="card-User" CausesValidation="False" OnClientClick="mostrarLoading();"
                                        CommandName="Editar" CommandArgument='<%# Eval("ID") %>' Text='<%# Eval("DSC_TITULO") %>' />
                                </ItemTemplate>
                            </asp:Repeater>
                        </div>
                        <div><button class="botao ver-mais-btn" onclick="btnVerMais(event, this);">Ver Mais</button></div>
                    </div>

                    <div class="column_completa">
                        <div class="column" id="divPendencia" data-status-id="4">
                            <div class="column-header">
                                Com Pendência
                                <div class="tooltip">
                                    <img src="../../../Includes/Icones/ico_Info.png" width="15" height="15" style="cursor: pointer;" onclick="toggleTooltip(this, event);" />
                                    <span class="tooltiptext">A tarefa parou. Geralmente está bloqueada dependendo de dados, infraestrutura ou informações externas.</span>
                                </div>
                            </div>
                            <asp:Repeater ID="rpPendencia" runat="server" OnItemCommand="EditarAtividade_ItemCommand" OnItemDataBound="rpAtividades_ItemDataBound">
                                <ItemTemplate>
                                    <asp:Button ID="btnAtividade" runat="server" class="card-User" CausesValidation="False" OnClientClick="mostrarLoading();"
                                        CommandName="Editar" CommandArgument='<%# Eval("ID") %>' Text='<%# Eval("DSC_TITULO") %>' />
                                </ItemTemplate>
                            </asp:Repeater>
                        </div>
                        <div><button class="botao ver-mais-btn" onclick="btnVerMais(event, this);">Ver Mais</button></div>
                    </div>

                    <div class="column_completa">
                        <div class="column" id="divTeste" data-status-id="5">
                            <div class="column-header">
                                Em Validação
                                <div class="tooltip">
                                    <img src="../../../Includes/Icones/ico_Info.png" width="15" height="15" style="cursor: pointer;" onclick="toggleTooltip(this, event);" />
                                    <span class="tooltiptext">Fase de validação técnica, geográfica ou verificação de qualidade (QA) antes de enviar para aprovação final.</span>
                                </div>
                            </div>
                            <asp:Repeater ID="rpTest" runat="server" OnItemCommand="EditarAtividade_ItemCommand" OnItemDataBound="rpAtividades_ItemDataBound">
                                <ItemTemplate>
                                    <asp:Button ID="btnAtividade" runat="server" class="card-User" CausesValidation="False" OnClientClick="mostrarLoading();"
                                        CommandName="Editar" CommandArgument='<%# Eval("ID") %>' Text='<%# Eval("DSC_TITULO") %>' />
                                </ItemTemplate>
                            </asp:Repeater>
                        </div>
                        <div><button class="botao ver-mais-btn" onclick="btnVerMais(event, this);">Ver Mais</button></div>
                    </div>

                    <div class="column_completa">
                        <div class="column" id="divFinalizado" data-status-id="6">
                            <div class="column-header">
                                Aguard. Aprovação
                                <div class="tooltip">
                                    <img src="../../../Includes/Icones/ico_Info.png" width="15" height="15" style="cursor: pointer;" onclick="toggleTooltip(this, event);" />
                                    <span class="tooltiptext">O serviço terminou e a entrega aguarda validação formal da Gerência ou do Usuário Solicitante.</span>
                                </div>
                            </div>
                            <asp:Repeater ID="rpFinalizado" runat="server" OnItemCommand="EditarAtividade_ItemCommand" OnItemDataBound="rpAtividades_ItemDataBound">
                                <ItemTemplate>
                                    <asp:Button ID="btnAtividade" runat="server" class="card-User" CausesValidation="False" OnClientClick="mostrarLoading();"
                                        CommandName="Editar" CommandArgument='<%# Eval("ID") %>' Text='<%# Eval("DSC_TITULO") %>' />
                                </ItemTemplate>
                            </asp:Repeater>
                        </div>
                        <div><button class="botao ver-mais-btn" onclick="btnVerMais(event, this);">Ver Mais</button></div>
                    </div>

                    <div class="column_completa">
                        <div class="column" id="divAprovado" data-status-id="7">
                            <div class="column-header">
                                Histórico
                                <div class="tooltip">
                                    <img src="../../../Includes/Icones/ico_Info.png" width="15" height="15" style="cursor: pointer;" onclick="toggleTooltip(this, event);" />
                                    <span class="tooltiptext">O fim da esteira. A camada ou funcionalidade foi totalmente aprovada e está em produção (Histórico).</span>
                                </div>
                            </div>
                            <asp:Repeater ID="rpAprovado" runat="server" OnItemCommand="EditarAtividade_ItemCommand" OnItemDataBound="rpAtividades_ItemDataBound">
                                <ItemTemplate>
                                    <asp:Button ID="btnAtividade" runat="server" class="card-User" CausesValidation="False" OnClientClick="mostrarLoading();"
                                        CommandName="Editar" CommandArgument='<%# Eval("ID") %>' Text='<%# Eval("DSC_TITULO") %>' />
                                </ItemTemplate>
                            </asp:Repeater>
                        </div>
                        <div><button class="botao ver-mais-btn" onclick="btnVerMais(event, this);">Ver Mais</button></div>
                    </div>

                </div>
                <%-- Fim - Atividades --%>

                <%-- Modais --%>
                <div id="divModalGerenciar" class="modal">
                    <div class="modal-content" style="width: 80%">
                        <div style="color: #28a745; margin-top: -20px; border-bottom: 1px solid #eee; margin-bottom: 10px; font-size: 20px; font-weight: bold; display: flex; justify-content: space-between; align-items: center;">
                            <asp:LinkButton ID="btnVoltarGerenciar" runat="server" CssClass="botaoVoltar" CausesValidation="False" OnCommand="btnVoltarGerenciar_Command" Style="font-size: 12px;">
                                <i class="fa-solid fa-rotate-left"></i> Voltar
                            </asp:LinkButton>
                            <p>Gerenciar</p>
                            <div style="text-align: center; width: 100px;">
                                <span class="modal-close" onclick="closeModal()">×</span>
                            </div>
                        </div>

                        <div id="divTabelaUsuarios" runat="server">
                            <%--Datatable iniciar--%>
                            <table id="TabelaDadosGeren" class="display DtaGrid DtaGridTable" data-hf-acao="<%= hfAcao2.ClientID %>" data-hf-id="<%= hfIdRegistro2.ClientID %>" data-botao="<%= btnTabelaDados2.ClientID %>" style="width: 100%;">
                                <thead>
                                    <tr>
                                        <th class="no-sort coluna-icone"></th>
                                        <!-- Editar -->
                                        <th>Nome do Usuário</th>
                                        <th>Equipe</th>
                                        <th>Cor do Usuário</th>
                                        <th>Status do Usuário</th>
                                        <th>Email do Usuário</th>
                                    </tr>
                                </thead>
                                <tbody>
                                    <asp:Repeater ID="rptTabelaDados2" runat="server">
                                        <ItemTemplate>
                                            <tr data-id='<%# Eval("ID") %>'>
                                                <td style="width: 16px;">
                                                    <img src="../../../Includes/Icones/ico_Editar.png" class="action-icon" data-action="editar" title="Editar" style="cursor: pointer;" />
                                                </td>
                                                <td><%# Eval("DSC_NOME") %></td>
                                                <td><%# Eval("DSC_EQUIPE") %></td>
                                                <td><%# Eval("DSC_COR") %></td>
                                                <td><%# Eval("IND_STATUS") %></td>
                                                <td><%# Eval("DSC_EMAIL") %></td>
                                            </tr>
                                        </ItemTemplate>
                                    </asp:Repeater>
                                </tbody>
                            </table>
                            <asp:HiddenField ID="hfAcao2" runat="server" />
                            <asp:HiddenField ID="hfIdRegistro2" runat="server" />
                            <asp:Button ID="btnTabelaDados2" runat="server" OnClick="btnTabelaDados2_Click" Style="display: none;" />
                            <%--Datatable Final - Não incluir nenhum componente entre Datatable iniciar e final--%>

                            <div class="col-100" style="text-align: center;">
                                <asp:Button ID="btnNovoUsuario" runat="server" CssClass="botao" CausesValidation="false" Text="Novo Usuário" OnClick="btnNovoUsuario_Click" />
                            </div>
                        </div>

                        <div id="divCamposUsuario" runat="server" visible="false">
                            <div class="col-50" style="padding: 0px">
                                <div class="col-20" style="text-align: left; font-weight: bold; padding-top: 31px">Nome:</div>
                                <div class="col-75" style="text-align: left;">
                                    <asp:TextBox ID="txtNomeUsuario" runat="server" Width="300px" CssClass="caixa_texto_menor" MaxLength="500" placeholder="Digite o nome do usuário" TabIndex="1" onkeypress="javascript:return handleEnter(this, event);"></asp:TextBox>
                                </div>

                                <div class="col-20" style="text-align: left; font-weight: bold; padding-top: 31px">Equipe:</div>
                                <div class="col-75" style="text-align: left;">
                                    <asp:DropDownList ID="ddlEquipe" runat="server" CssClass="ComboBox" Width="300px" TabIndex="2">
                                        <asp:ListItem Value="-1">Selecione</asp:ListItem>
                                        <asp:ListItem Value="0">DESENVOLVIMENTO</asp:ListItem>
                                        <asp:ListItem Value="1">MODELAGEM</asp:ListItem>
                                        <asp:ListItem Value="2">GERENCIAL</asp:ListItem>
                                    </asp:DropDownList>
                                </div>
                            </div>

                            <div class="col-50" style="padding: 0px">
                                <div class="col-20" style="text-align: left; font-weight: bold; padding-top: 31px">Cor:</div>
                                <div class="col-75" style="text-align: left;">
                                    <asp:TextBox ID="txtCorUsuario" AutoCompleteType="None" runat="server" CssClass="caixa_texto_menor" Width="300px" />
                                    <cc1:ColorPickerExtender ID="txtCardColor_ColorPickerExtender" TargetControlID="txtCorUsuario" Enabled="True" runat="server" />
                                </div>
                                <div class="col-20" style="text-align: left; font-weight: bold; padding-top: 31px">Status:</div>
                                <div class="col-75" style="text-align: left;">
                                    <asp:DropDownList ID="ddlStatusUsuario" runat="server" CssClass="ComboBox" Width="300px" TabIndex="5">
                                        <asp:ListItem Value="-1">Selecione</asp:ListItem>
                                        <asp:ListItem Value="0">Inativo</asp:ListItem>
                                        <asp:ListItem Value="1">Ativo</asp:ListItem>
                                    </asp:DropDownList>
                                </div>
                            </div>

                            <div class="col-50" style="padding: 0px;">
                                <div class="col-20" style="text-align: left; font-weight: bold; padding-top: 31px">Email:</div>
                                <div class="col-75" style="text-align: left;">
                                    <asp:TextBox ID="txtEmail" runat="server" CssClass="caixa_texto_menor" onkeypress="javascript:return handleEnter(this, event);" TabIndex="3" PlaceHolder="Digite o email do usuário" Width="300px" MaxLength="150"></asp:TextBox>
                                </div>
                            </div>

                            <div class="col-100" style="text-align: center;">
                                <asp:Button ID="btnSalvarUsuario" runat="server" CssClass="botao" CausesValidation="false" Text="Incluir" OnClick="btnSalvarUsuario_Click" />
                            </div>
                        </div>
                    </div>
                </div>

                <div id="divModalAtividade" class="modal">
                    <div class="modal-content" style="width: 80%">
                        <div style="color: #28a745; margin-top: -20px; border-bottom: 1px solid #eee; font-size: 20px; font-weight: bold; padding: 20px; display: flex; flex-direction: row; justify-content: space-between;">
                            <div class="col-100" style="text-align: center; padding: 0;">
                                <asp:Label ID="lblTituloModalAtv" runat="server" Text="Adicionar uma nova atividade" />
                                <span class="modal-close" onclick="closeModal()">×</span>
                            </div>
                        </div>

                        <div class="col-100" style="display: flex; align-items: center">
                            <div class="col-50" style="padding: 0px">
                                <div class="col-25" style="text-align: left; font-weight: bold; padding-top: 31px">Titulo:</div>
                                <div class="col-75" style="text-align: left;">
                                    <asp:TextBox ID="txtTituloAtiv" runat="server" Width="300px" CssClass="caixa_texto_menor" MaxLength="500" placeholder="Digite o Titulo" TabIndex="1" onkeypress="javascript:return handleEnter(this, event);"></asp:TextBox>
                                </div>
                            </div>
                            <div class="col-50">
                                <div class="col-25" style="text-align: left; font-weight: bold; padding-top: 31px">Status:</div>
                                <div class="col-75" style="text-align: left;">
                                    <asp:DropDownList ID="ddlStatus" runat="server" CssClass="ComboBox" Width="300px" TabIndex="2">
                                        <asp:ListItem Selected="True" Value="1">Idealização</asp:ListItem>
                                        <asp:ListItem Value="2">A Iniciar</asp:ListItem>
                                        <asp:ListItem Value="3">Em Andamento</asp:ListItem>
                                        <asp:ListItem Value="4">Com Pendência</asp:ListItem>
                                        <asp:ListItem Value="5">Em Validação</asp:ListItem>
                                        <asp:ListItem Value="6">Aguardando Aprovação</asp:ListItem>
                                        <asp:ListItem Value="7">Histórico</asp:ListItem>
                                    </asp:DropDownList>
                                </div>
                            </div>
                        </div>

                        <div class="col-100" style="display: flex; align-items: center">
                            <div class="col-50" style="padding: 0px">
                                <div class="col-25" style="text-align: left; font-weight: bold; padding-top: 31px">Descrição:</div>
                                <div class="col-75" style="text-align: left;">
                                    <asp:TextBox ID="txtDescricaoAtv" runat="server" Width="300px" Height="105px" CssClass="caixa_texto_menor" TextMode="MultiLine" MaxLength="500" placeholder="Digite a descrição da Atividade" TabIndex="3" onkeypress="javascript:return handleEnter(this, event);" onkeydown="return handleShiftEnter(event);"></asp:TextBox>
                                </div>
                            </div>
                            <div class="col-50" style="display: flex; flex-direction: column;">

                                <div>
                                    <div class="col-25" style="text-align: left; font-weight: bold; padding-top: 30px">Usuário:</div>
                                    <div class="col-75" style="text-align: left;">
                                        <asp:DropDownList ID="ddlUsuariosAtv" runat="server" DataTextField="DSC" DataValueField="COD" CssClass="ComboBox" Width="300px"></asp:DropDownList>
                                        <%-- Usado para comparação na alteração de observação --%>
                                        <asp:DropDownList ID="ddlUsuarios" runat="server" DataTextField="DSC" DataValueField="COD" CssClass="DataGridOcultaID"></asp:DropDownList>
                                    </div>
                                </div>
                            </div>
                        </div>

                        <div class="col-100" style="display: flex; flex-direction: column; align-items: center;">
                            <div class="col-100" style="font-weight: bold; text-align: center; padding: 0; padding-bottom: 6px;">Prioridade:</div>
                            
                            <asp:RadioButtonList ID="radioPrioridade" runat="server" RepeatDirection="Horizontal">
                                <asp:ListItem Value="0" Selected="True" style="padding: 8px 15px; border: 1px solid #9c9994; border-radius: 20px; margin-right: 10px; background-color: #9c9994; display: inline-flex; align-items: center; transition: all 0.2s ease-in-out; color: white;">&nbsp;Sem Prioridade</asp:ListItem>
                                <asp:ListItem Value="1" style="padding: 8px 15px; border: 1px solid #388e3c; border-radius: 20px; margin-right: 10px; background-color: #388e3c; display: inline-flex; align-items: center; transition: all 0.2s ease-in-out; color: white;">&nbsp;Baixa&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;</asp:ListItem>
                                <asp:ListItem Value="2" style="padding: 8px 15px; border: 1px solid #fbc02d; border-radius: 20px; margin-right: 10px; background-color: #fbc02d; display: inline-flex; align-items: center; transition: all 0.2s ease-in-out; color: black;">&nbsp;Moderada&nbsp;&nbsp;&nbsp;</asp:ListItem>
                                <asp:ListItem Value="3" style="padding: 8px 15px; border: 1px solid #f57c00; border-radius: 20px; margin-right: 10px; background-color: #f57c00; display: inline-flex; align-items: center; transition: all 0.2s ease-in-out; color: white;">&nbsp;Alta&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;</asp:ListItem>
                                <asp:ListItem Value="4" style="padding: 8px 15px; border: 1px solid #d32f2f; border-radius: 20px; margin-right: 10px; background-color: #d32f2f; display: inline-flex; align-items: center; transition: all 0.2s ease-in-out; color: white;">&nbsp;Muito Alta</asp:ListItem>
                            </asp:RadioButtonList>

                        </div>

                        <div class="col-100" style="text-align: center;">
                            <asp:Button ID="btnSalvarAtv" runat="server" CausesValidation="false" OnClick="btnSalvarAtv_Click" OnClientClick="mostrarLoading();" Text="Adicionar" CssClass="botao" />
                            <asp:Button ID="btnVerObs" runat="server" CausesValidation="false" OnClick="btnVerObs_Click" OnClientClick="mostrarLoading();" Text="Observações" CssClass="botao" />
                        </div>

                    </div>
                </div>

                <div id="divModalObs" class="modal">
                    <div class="modal-content" style="width: 80%">
                        <div style="color: #28a745; margin-top: -20px; border-bottom: 1px solid #eee; margin-bottom: 10px; font-size: 20px; font-weight: bold; display: flex; justify-content: space-between; align-items: center;">
                            <asp:LinkButton ID="btnVoltarObs" runat="server" CssClass="botaoVoltar" CausesValidation="False" OnCommand="btnVoltarObs_Command" Style="font-size: 12px;">
                                <i class="fa-solid fa-rotate-left"></i> Voltar
                            </asp:LinkButton>
                            <p>Observações</p>
                            <div style="text-align: center; width: 100px;">
                                <span class="modal-close" onclick="closeModal()">×</span>
                            </div>
                        </div>
                        <div class="col-100" style="display: flex; flex-direction: row; justify-content: flex-start; align-items: center; gap: 10px; margin-bottom:20px;">
                            <div>
                                <div style="float: left; padding: 15px; text-align: left; font-weight: bold;">Observação:</div>
                            </div>
                            <asp:TextBox ID="txtObservacao" runat="server" CssClass="caixa_texto_menor" onkeypress="javascript:return handleEnter(this, event);"
                                Width="1000px" Height="100px" TextMode="MultiLine" MaxLength="1000" onkeydown="return handleShiftEnter(event);"></asp:TextBox>
                            <asp:Button ID="btnObservacao" runat="server" CssClass="botao" Text="Incluir" CausesValidation="False" 
                                OnClick="btnObservacao_Click" OnClientClick="mostrarLoading();" />
                        </div>
                        <div>
                            <%--Datatable iniciar--%>
                            <table id="TabelaDadosObs" class="display DtaGrid DtaGridTable" data-hf-acao="<%= hfAcao1.ClientID %>" data-hf-id="<%= hfIdRegistro1.ClientID %>" data-botao="<%= btnTabelaDados1.ClientID %>" style="width: 100%;">
                                <thead>
                                    <tr>
                                        <th class="no-sort coluna-icone"></th>
                                        <!-- Editar -->
                                        <th>Nome do Usuário</th>
                                        <th class="no-sort">Observação</th>
                                        <th>Data</th>
                                        <th class="no-sort coluna-icone"></th>
                                        <%--Ver--%>
                                    </tr>
                                </thead>
                                <tbody>
                                    <asp:Repeater ID="rptTabelaDados1" runat="server">
                                        <ItemTemplate>
                                            <tr data-id='<%# Eval("ID") %>'>
                                                <td style="width: 16px;">
                                                    <img src="../../../Includes/Icones/ico_Editar.png" class="action-icon" data-action="editar" title="Editar" style="cursor: pointer;" />
                                                </td>
                                                <td><%# Eval("DSC_NOME") %></td>
                                                <td class="truncate-text"><%# Eval("DSC_OBSERVACAO") %></td>
                                                <td><%# Eval("DTA_REGISTRO") %></td>
                                                <td style="width: 16px;">
                                                    <img src="../../../Includes/Icones/ico_Ver.png" class="action-icon" data-action="ver" title="Ver" style="cursor: pointer;" />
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
                </div>
                <%-- Fim - Modais --%>

                <div id="Hiddens" class="DataGridOcultaID">
                    <asp:HiddenField ID="hdnFiltrosUsuarios" runat="server" Value="0;" />
                    <asp:HiddenField ID="hdnIdUserAtiv" runat="server" />
                    <asp:HiddenField ID="hdnIdAtiv" runat="server" />
                    <asp:HiddenField ID="hdnTipo" runat="server" />
                    <asp:HiddenField ID="hdnIdUserGrid" runat="server" />
                    <asp:HiddenField ID="hdnIdUserLogado" runat="server" />
                    <asp:HiddenField ID="hdnIdUserObs" runat="server" />
                    <asp:HiddenField ID="hdnIdObs" runat="server" />
                </div>
            </div>
        </div>

        <script type="text/javascript">
            // Script para exibir o tooltip clicado e escapar do overflow:hidden
            function toggleTooltip(imgElement, event) {
                // Impede que o clique feche o balão imediatamente
                event.stopPropagation();

                var tooltipText = imgElement.nextElementSibling;
                var isShowing = tooltipText.classList.contains('show');

                // Fecha todos os outros tooltips abertos
                var allTooltips = document.querySelectorAll('.tooltiptext');
                for (var i = 0; i < allTooltips.length; i++) {
                    allTooltips[i].classList.remove('show');
                }

                if (!isShowing) {
                    // Pega as coordenadas exatas do ícone na tela
                    var rect = imgElement.getBoundingClientRect();
                    
                    // Posiciona o balão logo abaixo e centralizado com o ícone
                    tooltipText.style.top = (rect.bottom + 10) + 'px';
                    tooltipText.style.left = (rect.left - 102) + 'px'; 
                    
                    tooltipText.classList.add('show');
                }
            }

            // Oculta tooltips se clicar em qualquer lugar vazio da tela
            document.addEventListener('click', function() {
                var allTooltips = document.querySelectorAll('.tooltiptext');
                for (var i = 0; i < allTooltips.length; i++) {
                    allTooltips[i].classList.remove('show');
                }
            });

            function drag(ev) {
                ev.dataTransfer.setData("activityId", ev.target.getAttribute('data-activity-id'));
                ev.dataTransfer.setData("userActivityId", ev.target.getAttribute('user-activity-id'));
                ev.dataTransfer.setData("equipeUserLogado", ev.target.getAttribute('equipe-User-Logado'));
                ev.dataTransfer.setData("idUserLogado", ev.target.getAttribute('id-User-Logado'));
                ev.dataTransfer.setData("elementId", ev.target.id);
            }

            function allowDrop(ev) {
                ev.preventDefault(); 
            }

            function drop(ev) {
                ev.preventDefault();
                const activityId = ev.dataTransfer.getData("activityId");
                const userActivityId = ev.dataTransfer.getData("userActivityId");
                const equipeUserLogado = ev.dataTransfer.getData("equipeUserLogado");
                const idUserLogado = ev.dataTransfer.getData("idUserLogado");
                const elementId = ev.dataTransfer.getData("elementId");

                let dropTarget = ev.target;
                while (!dropTarget.classList.contains('column')) {
                    dropTarget = dropTarget.parentElement;
                }

                const newStatusId = dropTarget.getAttribute('data-status-id');
                const draggedElement = document.getElementById(elementId);

                if (draggedElement.parentElement !== dropTarget) {
                    console.log(`Movendo atividade ${activityId} para o status ${newStatusId}`);
                    mostrarLoading(); 
                    PageMethods.AtualizarStatusAtividade(activityId, newStatusId, userActivityId, equipeUserLogado, idUserLogado, onUpdateSuccess, onUpdateError);
                }

                function onUpdateSuccess(result) {
                    esconderLoading();
                    if (result) {
                        dropTarget.appendChild(draggedElement);
                    } else {
                        swalPadrao('Atenção!', 'Esta atividade não está vinculada a você. Não é possível alterar o status.', 'warning');
                    }
                }

                function onUpdateError(error) {
                    esconderLoading();
                    console.error(error);
                    alert("Ocorreu um erro de comunicação com o servidor.");
                }
            }

            document.addEventListener('DOMContentLoaded', function () {
                const columns = document.querySelectorAll('.column');
                columns.forEach(column => {
                    column.setAttribute('ondrop', 'drop(event)');
                    column.setAttribute('ondragover', 'allowDrop(event)');
                });
            });

        </script>

        <script>
            function openModal(modal) {
                switch (modal) {
                    case "atividade":
                        document.getElementById('divModalAtividade').style.display = 'flex';
                        break;
                    case "observacoes":
                        document.getElementById('divModalObs').style.display = 'flex';
                        break;
                    case "gerencial":
                        document.getElementById('divModalGerenciar').style.display = 'flex';
                        break;
                }
                document.body.classList.add('no-scroll');
            }
            function closeModal() {
                document.querySelectorAll('.modal').forEach(modal => {
                    modal.style.display = 'none';
                });
                document.body.classList.remove('no-scroll');
            }
        </script>

        <script>
            document.addEventListener('DOMContentLoaded', function () {
                function verificarOverflowColunas() {
                    const containersCompletos = document.querySelectorAll('.column_completa');
                    containersCompletos.forEach(container => {
                        const coluna = container.querySelector('.column');
                        const btnVerMais = container.querySelector('.ver-mais-btn');

                        if (coluna && btnVerMais) {
                            if (coluna.scrollHeight > coluna.clientHeight) {
                                btnVerMais.style.display = 'block';
                            } else {
                                btnVerMais.style.display = 'none';
                            }
                        }
                    });
                }

                const colunas = document.querySelectorAll('.column');
                colunas.forEach(coluna => {
                    const alturaInicial = window.getComputedStyle(coluna).maxHeight;
                    coluna.setAttribute('data-initial-height', alturaInicial);
                });

                verificarOverflowColunas();
                window.addEventListener('resize', verificarOverflowColunas);
            });

            function btnVerMais(event, botao) {
                event.preventDefault();
                const container = botao.closest('.column_completa');
                if (container) {
                    const coluna = container.querySelector('.column');
                    if (coluna) {
                        const alturaInicial = coluna.getAttribute('data-initial-height');
                        const estaExpandido = coluna.style.maxHeight && coluna.style.maxHeight !== alturaInicial;

                        if (!estaExpandido) {
                            coluna.style.maxHeight = coluna.scrollHeight + 'px';
                            botao.textContent = "Fechar"; 
                        } else {
                            coluna.style.maxHeight = alturaInicial;
                            botao.textContent = "Ver Mais";
                        }
                    }
                }
            }
        </script>
    </form>
</asp:Content>