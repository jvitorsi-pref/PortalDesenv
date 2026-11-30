<%@ Page Title="" Language="C#" MasterPageFile="~/AreaRestrita/Portal.Master" AutoEventWireup="true" CodeBehind="Visualizador.aspx.cs" Inherits="WebInterface.AreaRestrita.AdmSiga.Equipe.Visualizador" %>

<%@ Register Src="~/AreaRestrita/Controles/BotaoSair.ascx" TagName="BotaoSair" TagPrefix="uc" %>
<%@ Register Src="~/AreaRestrita/Controles/BotaoVoltar.ascx" TagName="BotaoVoltar" TagPrefix="uc" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <script src="https://cdn.jsdelivr.net/npm/chart.js"></script>
    <style>
        .no-scroll {
            overflow: hidden;
        }

        .selector-container {
            display: flex;
            justify-content: right;
            align-items: center;
            gap: 10px; /* Espaço entre as bolinhas */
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
                width: 120px; /* Aumenta para caber o texto */
                border-radius: 5px; /* Torna-se oval */
            }

                .selector.active::after {
                    content: attr(data-text); /* Adiciona o texto do atributo data-text */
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

        .col-50 {
            width: 50%;
        }
        /* Modal Styles */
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
            z-index: 1000;
        }

        .modal-content {
            background-color: white;
            padding: 20px;
            border-radius: 8px;
            text-align: left;
            width: 75%;
        }

        .modal-header {
            font-weight: bold;
            margin-bottom: 10px;
        }

        .modal-close {
            float: right;
            cursor: pointer;
            color: red;
            font-size: 18px;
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
        }

        .card-User {
            background-color: white; /* Cor padrão caso não tenha valor */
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
                /*transform: scale(1.05);*/
                font-size: 14px;
                background-color: var(--user-color); /* Cor padrão caso não tenha valor */
            }

        .card-Modelagem {
            background-color: rgba(34, 139, 34, 0.3);
            border: 1px solid rgba(34, 139, 34, 1);
            border-radius: 4px;
            padding: 12px;
            margin-bottom: 12px;
            text-align: center;
            cursor: pointer;
            transition: transform 0.2s;
        }

            .card-Modelagem:hover {
                transform: scale(1.05);
                background-color: rgba(34, 139, 34, 0.7);
            }

        .card-desenvolvimento {
            background-color: rgba(60, 83, 127, 0.3);
            border: 1px solid rgba(60, 83, 127, 1);
            border-radius: 4px;
            padding: 12px;
            margin-bottom: 12px;
            text-align: center;
            cursor: pointer;
            transition: transform 0.2s;
        }

            .card-desenvolvimento:hover {
                transform: scale(1.05);
                background-color: rgba(60, 83, 127, 0.7);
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

        .lista-modal-vermais {
            margin-top: 10px;
        }

        .card-modal-vermais {
            display: block;
            width: 100%;
            box-sizing: border-box;
            border: 2px solid var(--user-color, #9e9e9e);
            border-radius: 4px;
            padding: 14px;
            margin-bottom: 12px;
            background-color: #fff;
            text-align: center;
            text-decoration: none;
            color: inherit;
            cursor: pointer;
        }

            .card-modal-vermais:hover {
                background-color: #f3f3f3;
            }

        .filtro-modal-vermais {
            margin-bottom: 20px;
            padding: 12px 14px;
            border: 1px solid #dcdcdc;
            border-radius: 4px;
            background-color: #f8f8f8;
            display: flex;
            justify-content: flex-start;
        }

        .filtro-vermais-esquerda {
            display: flex;
            justify-content: flex-start;
            align-items: flex-end;
            gap: 10px;
        }

        .filtro-vermais-campo {
            display: flex;
            flex-direction: column;
            align-items: flex-start;
        }

            .filtro-vermais-campo label {
                margin-bottom: 6px;
                text-align: left;
            }
    </style>
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <form id="frmMasterPortal" method="post" runat="server">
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
                <h2 class="Titulo" style="text-align: center;">Visualizar Atividades</h2>

                <div id="selecoes" style="display: flex; justify-content: flex-end; margin: 0px 30px">
                    <div class="selector-container">
                        <div class="selector active" onclick="toggleSelector(this)" data-text="Detalhado"></div>
                        <div class="selector " onclick="toggleSelector(this)" data-text="Compacto"></div>
                    </div>
                </div>

                <div id="divGrafico" runat="server" style="width: 70%; margin: 40px auto;">
                    <h3 style="text-align: center; color: #333; margin-bottom: 10px;">Atividades por Equipe</h3>
                    <canvas id="lineChart"></canvas>
                </div>

                <div id="divGraficoUsuarios" runat="server" style="width: 70%; margin: 40px auto;">
                    <h3 style="text-align: center; color: #333; margin-bottom: 10px;">Atividades por Usuário</h3>
                    <canvas id="userChart"></canvas>
                </div>

                <div id="compactData" style="display: none; flex-direction: column; border-radius: 8px; overflow: hidden; width: 70%; margin: 20px auto; text-align: center; color: white;">
                    <!-- Cabeçalho -->

                    <div style="display: flex; background-color: #f4f4f4; font-weight: bold;">
                        <div style="flex: 1; padding: 10px; background-color: #555;">Status</div>
                        <div style="flex: 1; padding: 10px; background-color: rgba(34, 139, 34, 1)">Modelagem</div>
                        <div style="flex: 1; padding: 10px; background-color: rgba(128, 0, 128, 1)">Gerencial</div>
                        <div style="flex: 1; padding: 10px; background-color: rgba(60, 83, 127, 1)">Desenvolvimento</div>
                        <div style="flex: 1; padding: 10px; background-color: rgba(120, 120, 120, 1)">Sem direcionamento</div>
                    </div>
                    <!-- Linhas de dados -->
                    <div style="display: flex;">
                        <div style="flex: 1; padding: 10px; background-color: #888;">Idealização</div>
                        <div style="flex: 1; padding: 10px; background-color: rgba(34, 139, 34, 0.6);">
                            <asp:Label ID="lblIdeaModelagem" runat="server" />
                        </div>
                        <div style="flex: 1; padding: 10px; background-color: rgba(128, 0, 128, 0.6);">
                            <asp:Label ID="lblIdeaGerencial" runat="server" />
                        </div>
                        <div style="flex: 1; padding: 10px; background-color: rgba(60, 83, 127, 0.6)">
                            <asp:Label ID="lblIdeaDesenvolvimento" runat="server" />
                        </div>
                        <div style="flex: 1; padding: 10px; background-color: rgba(120, 120, 120, 0.6)">
                            <asp:Label ID="lblIdeaSemDir" runat="server" />
                        </div>
                    </div>
                    <div style="display: flex;">
                        <div style="flex: 1; padding: 10px; background-color: #777;">A Iniciar</div>
                        <div style="flex: 1; padding: 10px; background-color: rgba(34, 139, 34, 0.8);">
                            <asp:Label ID="lblNovoModelagem" runat="server" />
                        </div>
                        <div style="flex: 1; padding: 10px; background-color: rgba(128, 0, 128, 0.8);">
                            <asp:Label ID="lblNovoGerencial" runat="server" />
                        </div>
                        <div style="flex: 1; padding: 10px; background-color: rgba(60, 83, 127, 0.8)">
                            <asp:Label ID="lblNovoDesenvolvimento" runat="server" />
                        </div>
                        <div style="flex: 1; padding: 10px; background-color: rgba(120, 120, 120, 0.8)">
                            <asp:Label ID="lblNovoSemDir" runat="server" />
                        </div>
                    </div>
                    <div style="display: flex;">
                        <div style="flex: 1; padding: 10px; background-color: #888;">Em Andamento</div>
                        <div style="flex: 1; padding: 10px; background-color: rgba(34, 139, 34, 0.6);">
                            <asp:Label ID="lblProgModelagem" runat="server" />
                        </div>
                        <div style="flex: 1; padding: 10px; background-color: rgba(128, 0, 128, 0.6);">
                            <asp:Label ID="lblProgGerencial" runat="server" />
                        </div>
                        <div style="flex: 1; padding: 10px; background-color: rgba(60, 83, 127, 0.6)">
                            <asp:Label ID="lblProgDesenvolvimento" runat="server" />
                        </div>
                        <div style="flex: 1; padding: 10px; background-color: rgba(120, 120, 120, 0.6)">
                            <asp:Label ID="lblProgSemDir" runat="server" />
                        </div>
                    </div>
                    <div style="display: flex;">
                        <div style="flex: 1; padding: 10px; background-color: #777;">Com Pendência</div>
                        <div style="flex: 1; padding: 10px; background-color: rgba(34, 139, 34, 0.8);">
                            <asp:Label ID="lblPendModelagem" runat="server" />
                        </div>
                        <div style="flex: 1; padding: 10px; background-color: rgba(128, 0, 128, 0.8);">
                            <asp:Label ID="lblPendGerencial" runat="server" />
                        </div>
                        <div style="flex: 1; padding: 10px; background-color: rgba(60, 83, 127, 0.8)">
                            <asp:Label ID="lblPendDesenvolvimento" runat="server" />
                        </div>
                        <div style="flex: 1; padding: 10px; background-color: rgba(120, 120, 120, 0.8)">
                            <asp:Label ID="lblPendSemDir" runat="server" />
                        </div>
                    </div>
                    <div style="display: flex;">
                        <div style="flex: 1; padding: 10px; background-color: #888;">Em Validação</div>
                        <div style="flex: 1; padding: 10px; background-color: rgba(34, 139, 34, 0.6);">
                            <asp:Label ID="lblTestModelagem" runat="server" />
                        </div>
                        <div style="flex: 1; padding: 10px; background-color: rgba(128, 0, 128, 0.6);">
                            <asp:Label ID="lblTestGerencial" runat="server" />
                        </div>
                        <div style="flex: 1; padding: 10px; background-color: rgba(60, 83, 127, 0.6)">
                            <asp:Label ID="lblTestDesenvolvimento" runat="server" />
                        </div>
                        <div style="flex: 1; padding: 10px; background-color: rgba(120, 120, 120, 0.6)">
                            <asp:Label ID="lblTestSemDir" runat="server" />
                        </div>
                    </div>
                    <div style="display: flex;">
                        <div style="flex: 1; padding: 10px; background-color: #777;">Aguardando Aprovação</div>
                        <div style="flex: 1; padding: 10px; background-color: rgba(34, 139, 34, 0.8);">
                            <asp:Label ID="lblFinalModelagem" runat="server" />
                        </div>
                        <div style="flex: 1; padding: 10px; background-color: rgba(128, 0, 128, 0.8);">
                            <asp:Label ID="lblFinalGerencial" runat="server" />
                        </div>
                        <div style="flex: 1; padding: 10px; background-color: rgba(60, 83, 127, 0.8)">
                            <asp:Label ID="lblFinalDesenvolvimento" runat="server" />
                        </div>
                        <div style="flex: 1; padding: 10px; background-color: rgba(120, 120, 120, 0.8)">
                            <asp:Label ID="lblFinalSemDir" runat="server" />
                        </div>
                    </div>
                    <div style="display: flex;">
                        <div style="flex: 1; padding: 10px; background-color: #888;">Histórico</div>
                        <div style="flex: 1; padding: 10px; background-color: rgba(34, 139, 34, 0.6);">
                            <asp:Label ID="lblAprovModelagem" runat="server" />
                        </div>
                        <div style="flex: 1; padding: 10px; background-color: rgba(128, 0, 128, 0.6);">
                            <asp:Label ID="lblAprovGerencial" runat="server" />
                        </div>
                        <div style="flex: 1; padding: 10px; background-color: rgba(60, 83, 127, 0.6)">
                            <asp:Label ID="lblAprovDesenvolvimento" runat="server" />
                        </div>
                        <div style="flex: 1; padding: 10px; background-color: rgba(120, 120, 120, 0.6)">
                            <asp:Label ID="lblAprovSemDir" runat="server" />
                        </div>
                    </div>
                </div>

                <div id="atividades">
                    <div class="col-100" style="display: flex; justify-content: space-between;">
                        <div id="divLegendUsers" style="padding: 0px 15px">
                            <div class="selector-container" style="grid-gap: 7px">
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
                        <div style="display: flex; gap: 10px">
                            <asp:TextBox ID="txtPesquisarAtv" runat="server" CssClass="caixa_texto_menor" Width="300px" Height="30px" placeholder="Pesquise uma atividade" />
                            <asp:Button ID="btnPesquisarAtv" runat="server" CssClass="botao" CausesValidation="false" Text="Pesquisar" OnClick="btnPesquisarAtv_Click" OnClientClick="mostrarLoading();" />
                        </div>
                    </div>
                    <%-- Atividades --%>
                    <div id="detailData" style="display: flex; gap: 16px; padding: 16px; background-color: #f4f5f7;">

                        <!-- Idealização -->
                        <div class="column_completa">
                            <div class="column" id="divIdealizacao" data-status-id="1">
                                <div class="column-header">Idealização</div>
                                <asp:Repeater ID="rpIdealizacao" runat="server"
                                    OnItemCommand="VerAtividade_ItemCommand"
                                    OnItemDataBound="rpAtividades_ItemDataBound">
                                    <ItemTemplate>
                                        <asp:Button ID="btnAtividade" runat="server"
                                            CssClass="card-User"
                                            CausesValidation="False"
                                            OnClientClick="mostrarLoading();"
                                            CommandName="Editar"
                                            CommandArgument='<%# Eval("ID") %>'
                                            Text='<%# Eval("DSC_TITULO") %>' />
                                    </ItemTemplate>
                                </asp:Repeater>
                            </div>
                            <div>
                                <asp:LinkButton ID="btnVerMaisIdealizacao" runat="server"
                                    CssClass="botao ver-mais-btn"
                                    CommandArgument="IDEALIZAÇÃO"
                                    OnCommand="btnVerMais_Command"
                                    CausesValidation="false">
                                    Ver Mais
                                </asp:LinkButton>
                            </div>
                        </div>

                        <!-- A Iniciar -->
                        <div class="column_completa">
                            <div class="column" id="divNovo" data-status-id="2">
                                <div class="column-header">A Iniciar</div>
                                <asp:Repeater ID="rpNovo" runat="server"
                                    OnItemCommand="VerAtividade_ItemCommand"
                                    OnItemDataBound="rpAtividades_ItemDataBound">
                                    <ItemTemplate>
                                        <asp:Button ID="btnAtividade" runat="server"
                                            CssClass="card-User"
                                            CausesValidation="False"
                                            OnClientClick="mostrarLoading();"
                                            CommandName="Editar"
                                            CommandArgument='<%# Eval("ID") %>'
                                            Text='<%# Eval("DSC_TITULO") %>' />
                                    </ItemTemplate>
                                </asp:Repeater>
                            </div>
                            <div>
                                <asp:LinkButton ID="btnVerMaisNovo" runat="server"
                                    CssClass="botao ver-mais-btn"
                                    CommandArgument="A INICIAR"
                                    OnCommand="btnVerMais_Command"
                                    CausesValidation="false">
                                    Ver Mais
                                </asp:LinkButton>
                            </div>
                        </div>

                        <!-- Em Andamento -->
                        <div class="column_completa">
                            <div class="column" id="divProgresso" data-status-id="3">
                                <div class="column-header">Em Andamento</div>
                                <asp:Repeater ID="rpProgresso" runat="server"
                                    OnItemCommand="VerAtividade_ItemCommand"
                                    OnItemDataBound="rpAtividades_ItemDataBound">
                                    <ItemTemplate>
                                        <asp:Button ID="btnAtividade" runat="server"
                                            CssClass="card-User"
                                            CausesValidation="False"
                                            OnClientClick="mostrarLoading();"
                                            CommandName="Editar"
                                            CommandArgument='<%# Eval("ID") %>'
                                            Text='<%# Eval("DSC_TITULO") %>' />
                                    </ItemTemplate>
                                </asp:Repeater>
                            </div>
                            <div>
                                <asp:LinkButton ID="btnVerMaisProgresso" runat="server"
                                    CssClass="botao ver-mais-btn"
                                    CommandArgument="EM ANDAMENTO"
                                    OnCommand="btnVerMais_Command"
                                    CausesValidation="false">
                                    Ver Mais
                                </asp:LinkButton>
                            </div>
                        </div>

                        <!-- Com Pendência -->
                        <div class="column_completa">
                            <div class="column" id="divPendencia" data-status-id="4">
                                <div class="column-header">Com Pendência</div>
                                <asp:Repeater ID="rpPendencia" runat="server"
                                    OnItemCommand="VerAtividade_ItemCommand"
                                    OnItemDataBound="rpAtividades_ItemDataBound">
                                    <ItemTemplate>
                                        <asp:Button ID="btnAtividade" runat="server"
                                            CssClass="card-User"
                                            CausesValidation="False"
                                            OnClientClick="mostrarLoading();"
                                            CommandName="Editar"
                                            CommandArgument='<%# Eval("ID") %>'
                                            Text='<%# Eval("DSC_TITULO") %>' />
                                    </ItemTemplate>
                                </asp:Repeater>
                            </div>
                            <div>
                                <asp:LinkButton ID="btnVerMaisPendencia" runat="server"
                                    CssClass="botao ver-mais-btn"
                                    CommandArgument="COM PENDÊNCIA"
                                    OnCommand="btnVerMais_Command"
                                    CausesValidation="false">
                                    Ver Mais
                                </asp:LinkButton>
                            </div>
                        </div>

                        <!-- Em Validação -->
                        <div class="column_completa">
                            <div class="column" id="divTeste" data-status-id="5">
                                <div class="column-header">Em Validação</div>
                                <asp:Repeater ID="rpTeste" runat="server"
                                    OnItemCommand="VerAtividade_ItemCommand"
                                    OnItemDataBound="rpAtividades_ItemDataBound">
                                    <ItemTemplate>
                                        <asp:Button ID="btnAtividade" runat="server"
                                            CssClass="card-User"
                                            CausesValidation="False"
                                            OnClientClick="mostrarLoading();"
                                            CommandName="Editar"
                                            CommandArgument='<%# Eval("ID") %>'
                                            Text='<%# Eval("DSC_TITULO") %>' />
                                    </ItemTemplate>
                                </asp:Repeater>
                            </div>
                            <div>
                                <asp:LinkButton ID="btnVerMaisTeste" runat="server"
                                    CssClass="botao ver-mais-btn"
                                    CommandArgument="EM VALIDAÇÃO"
                                    OnCommand="btnVerMais_Command"
                                    CausesValidation="false">
                                    Ver Mais
                                </asp:LinkButton>
                            </div>
                        </div>

                        <!-- Aguardando Aprovação -->
                        <div class="column_completa">
                            <div class="column" id="divFinalizado" data-status-id="6">
                                <div class="column-header">Aguard. Aprovação</div>
                                <asp:Repeater ID="rpFinalizado" runat="server"
                                    OnItemCommand="VerAtividade_ItemCommand"
                                    OnItemDataBound="rpAtividades_ItemDataBound">
                                    <ItemTemplate>
                                        <asp:Button ID="btnAtividade" runat="server"
                                            CssClass="card-User"
                                            CausesValidation="False"
                                            OnClientClick="mostrarLoading();"
                                            CommandName="Editar"
                                            CommandArgument='<%# Eval("ID") %>'
                                            Text='<%# Eval("DSC_TITULO") %>' />
                                    </ItemTemplate>
                                </asp:Repeater>
                            </div>
                            <div>
                                <asp:LinkButton ID="btnVerMaisFinalizado" runat="server"
                                    CssClass="botao ver-mais-btn"
                                    CommandArgument="AGUARDANDO APROVAÇÃO"
                                    OnCommand="btnVerMais_Command"
                                    CausesValidation="false">
                                    Ver Mais
                                </asp:LinkButton>
                            </div>
                        </div>

                        <!-- Histórico -->
                        <div class="column_completa">
                            <div class="column" id="divAprovado" data-status-id="7">
                                <div class="column-header">Histórico</div>
                                <asp:Repeater ID="rpAprovado" runat="server"
                                    OnItemCommand="VerAtividade_ItemCommand"
                                    OnItemDataBound="rpAtividades_ItemDataBound">
                                    <ItemTemplate>
                                        <asp:Button ID="btnAtividade" runat="server"
                                            CssClass="card-User"
                                            CausesValidation="False"
                                            OnClientClick="mostrarLoading();"
                                            CommandName="Editar"
                                            CommandArgument='<%# Eval("ID") %>'
                                            Text='<%# Eval("DSC_TITULO") %>' />
                                    </ItemTemplate>
                                </asp:Repeater>
                            </div>
                            <div>
                                <asp:LinkButton ID="btnVerMaisAprovado" runat="server"
                                    CssClass="botao ver-mais-btn"
                                    CommandArgument="HISTÓRICO"
                                    OnCommand="btnVerMais_Command"
                                    CausesValidation="false">
                                    Ver Mais
                                </asp:LinkButton>
                            </div>
                        </div>

                    </div>
                    <%-- Fim - Atividades --%>
                </div>

                <div id="modal" class="modal">
                    <div class="modal-content" style="grid-gap: 5px; height: 800px; overflow: auto;">
                        <div style="color: #28a745; margin-top: -20px; border-bottom: 1px solid #eee; margin-bottom: 10px; font-size: 20px; font-weight: bold; display: flex; justify-content: space-between; align-items: center;">
                            <p>Atividade</p>
                            <div style="text-align: center; width: 100px;">
                                <span class="modal-close" onclick="closeModal()">×</span>
                            </div>
                        </div>

                        <div style="background: #fff; box-shadow: 0 2px 8px rgba(0,0,0,0.1); border-radius: 10px; padding: 20px; margin: auto; width: 95%; font-size: 14px; margin: 20px;">
                            <h3 style="color: #28a745; margin-top: 0; border-bottom: 1px solid #eee; padding-bottom: 8px;">Dados</h3>
                            <p>
                                <b>Título: </b>
                                <asp:Label ID="lblTituloAtividade" runat="server" />
                            </p>
                            <p>
                                <b>Status: </b>
                                <asp:Label ID="lblStatusAtividade" runat="server" />
                            </p>
                            <p>
                                <b>Prioridade: </b>
                                <asp:Label ID="lblPrioridadeAtividade" runat="server" />
                            </p>
                            <p>
                                <b>Usuário atual: </b>
                                <asp:Label ID="lblUsuarioAtividade" runat="server" />
                            </p>
                            <div style="margin-top: 15px; padding: 10px; background: #f8f9fa; border-radius: 6px;">
                                <p>
                                    <b>Descrição: </b>
                                    <br>
                                    <asp:Label ID="lblDescAtividade" runat="server" />
                                </p>
                            </div>
                        </div>

                        <%--Datatable iniciar--%>
                        <table id="TabelaDadosLog" class="display DtaGrid DtaGridTable" style="width: 100%;">
                            <thead>
                                <tr>
                                    <th class="DataGridOcultaID">ID</th>
                                    <th>Data</th>
                                    <th>Descrição</th>
                                </tr>
                            </thead>
                            <tbody>
                                <asp:Repeater ID="rptTabelaDados" runat="server">
                                    <ItemTemplate>
                                        <tr>
                                            <td class="DataGridOcultaID"><%# Eval("ID") %></td>
                                            <td><%# Eval("DATA_LOG") %></td>
                                            <td><%# Eval("DSC_LOG") %></td>
                                        </tr>
                                    </ItemTemplate>
                                </asp:Repeater>
                            </tbody>
                        </table>
                        <%--Datatable Final - Não incluir nenhum componente entre Datatable iniciar e final--%>
                    </div>
                </div>

                <div id="divModalverMais" class="modal">
                    <div class="modal-content" style="width: 75%; max-height: 650px; overflow: auto;">
                        <div style="color: #28a745; margin-top: -20px; border-bottom: 1px solid #eee; margin-bottom: 10px; font-size: 20px; font-weight: bold; display: flex; justify-content: space-between; align-items: center;">
                            <asp:Label ID="lblTituloModalVerMais" runat="server" Text="Atividades" />
                            <div style="text-align: center; width: 100px;">
                                <span class="modal-close" onclick="closeModal()">×</span>
                            </div>
                        </div>

                        <div class="filtro-modal-vermais">
                            <div class="filtro-vermais-esquerda">
                                <div class="filtro-vermais-campo">
                                    <label for="<%= ddlOrdenacaoData.ClientID %>">Ordenar por data de criação</label>
                                    <asp:DropDownList ID="ddlOrdenacaoData" runat="server" CssClass="ComboBox" Width="220px">
                                        <asp:ListItem Value="ASC">Mais antigas primeiro</asp:ListItem>
                                        <asp:ListItem Value="DESC">Mais novas primeiro</asp:ListItem>
                                    </asp:DropDownList>
                                </div>

                                <div class="filtro-vermais-botao">
                                    <asp:Button ID="btnFiltrarModalVerMais" runat="server"
                                        Text="Aplicar"
                                        CssClass="botao"
                                        CausesValidation="false"
                                        OnClick="btnFiltrarModalVerMais_Click" />
                                </div>
                            </div>
                        </div>

                        <asp:HiddenField ID="hdnSituacaoModalVerMais" runat="server" />

                        <div class="lista-modal-vermais">
                            <asp:Repeater ID="rptModalVerMais" runat="server" OnItemCommand="rptModalVerMais_ItemCommand">
                                <ItemTemplate>
                                    <asp:LinkButton ID="btnAbrirAtividadeModal" runat="server"
                                        CssClass="card-modal-vermais"
                                        Style='<%# "--user-color: " + Eval("COR_USUARIO") + ";" %>'
                                        CommandName="abrir"
                                        CommandArgument='<%# Eval("ID") %>'
                                        CausesValidation="false">

                                      <div style="font-weight: bold; margin-bottom: 6px;">
                                        <%# Eval("DSC_TITULO") %>
                                      </div>

                                      <div style="font-size: 12px; color: #666;">
                                        Criação:
                                        <%# Eval("DTA_CRIACAO") == DBNull.Value ? "-" : Convert.ToDateTime(Eval("DTA_CRIACAO")).ToString("dd/MM/yyyy") %>
                                      </div>

                                      <div style="font-size: 12px; color: #666;">
                                        Responsável:
                                        <%# Eval("NOME_USUARIO") == DBNull.Value || string.IsNullOrEmpty(Eval("NOME_USUARIO").ToString()) ? "-" : Eval("NOME_USUARIO") %>
                                      </div>
                                   </asp:LinkButton>
                                </ItemTemplate>
                            </asp:Repeater>
                        </div>
                    </div>
                </div>

                <div id="Hiddens" style="display: none;">
                    <%-- Hidden que armazena os Id's que irão servir de filtro para as atividades--%>
                    <asp:HiddenField ID="hdnFiltrosUsuarios" runat="server" Value="0;" />
                    <%-- Hidden que armazena o Id da atividade --%>
                    <asp:HiddenField ID="hdnIdAtiv" runat="server" />
                    <%-- Hidden que armazena a equipe para filtrar as atividades --%>
                    <asp:HiddenField ID="hdnEquipeAtvs" runat="server" />
                    <%-- Botão que filtra as atividades por equipe--%>
                    <asp:Button ID="btnEquipeAtvs" runat="server" CssClass="DataGridOcultaID" CausesValidation="false" OnClick="btnEquipeAtvs_Click" />

                    <asp:HiddenField ID="numAtvModelagemIdea" runat="server" />
                    <asp:HiddenField ID="numAtvGerencialIdea" runat="server" />
                    <asp:HiddenField ID="numAtvDesenvolvimentoIdea" runat="server" />
                    <asp:HiddenField ID="numAtvSemDirIdea" runat="server" />
                    <asp:HiddenField ID="numAtvModelagemNovo" runat="server" />
                    <asp:HiddenField ID="numAtvGerencialNovo" runat="server" />
                    <asp:HiddenField ID="numAtvDesenvolvimentoNovo" runat="server" />
                    <asp:HiddenField ID="numAtvSemDirNovo" runat="server" />
                    <asp:HiddenField ID="numAtvModelagemProg" runat="server" />
                    <asp:HiddenField ID="numAtvGerencialProg" runat="server" />
                    <asp:HiddenField ID="numAtvDesenvolvimentoProg" runat="server" />
                    <asp:HiddenField ID="numAtvSemDirProg" runat="server" />
                    <asp:HiddenField ID="numAtvModelagemPend" runat="server" />
                    <asp:HiddenField ID="numAtvGerencialPend" runat="server" />
                    <asp:HiddenField ID="numAtvDesenvolvimentoPend" runat="server" />
                    <asp:HiddenField ID="numAtvSemDirPend" runat="server" />
                    <asp:HiddenField ID="numAtvModelagemTest" runat="server" />
                    <asp:HiddenField ID="numAtvGerencialTest" runat="server" />
                    <asp:HiddenField ID="numAtvDesenvolvimentoTest" runat="server" />
                    <asp:HiddenField ID="numAtvSemDirTest" runat="server" />
                    <asp:HiddenField ID="numAtvModelagemFinal" runat="server" />
                    <asp:HiddenField ID="numAtvGerencialFinal" runat="server" />
                    <asp:HiddenField ID="numAtvDesenvolvimentoFinal" runat="server" />
                    <asp:HiddenField ID="numAtvSemDirFinal" runat="server" />
                    <asp:HiddenField ID="numAtvModelagemAprov" runat="server" />
                    <asp:HiddenField ID="numAtvGerencialAprov" runat="server" />
                    <asp:HiddenField ID="numAtvDesenvolvimentoAprov" runat="server" />
                    <asp:HiddenField ID="numAtvSemDirAprov" runat="server" />
                    <asp:HiddenField ID="hdnDatasetsUsuarios" runat="server" />

                </div>
            </div>

            <%-- Abrir e fechar os modais    --%>
            <script> 
                function openModal(modal) {
                    switch (modal) {
                        case "atividade":
                            document.getElementById('modal').style.display = 'flex';
                            break;
                        case "vermais":
                            document.getElementById('divModalverMais').style.display = 'flex';
                            break;
                    }
                    document.body.classList.add('no-scroll');
                }

                function closeModal() {
                    document.querySelectorAll('.modal').forEach(function (modal) {
                        modal.style.display = 'none';
                    });
                    document.body.classList.remove('no-scroll');
                }
            </script>

            <%-- Scripts para o funcionamento dos relatórios --%>
            <script>

                // Função para alternar entre Compacto e Detalhado
                function toggleSelector(selected) {
                    // Remove a classe "active" de todos os seletores
                    const selectors = document.querySelectorAll('.selector');
                    selectors.forEach(selector => selector.classList.remove('active'));

                    // Adiciona a classe "active" no elemento clicado
                    selected.classList.add('active');

                    const isDetalhado = selected.getAttribute('data-text') === 'Detalhado';
                    const CompactData = document.getElementById('compactData');
                    const atividades = document.getElementById('atividades');

                    if (isDetalhado) {
                        CompactData.style.display = 'none';
                        atividades.style.display = 'block';
                    } else {
                        CompactData.style.display = 'flex';
                        atividades.style.display = 'none';
                        showAllLines(); // Mostra todas as linhas no modo Compacto
                    }
                }

                // Define o objeto data para o gráfico
                const data = {
                    labels: ['Idealização', 'A Iniciar', 'Em Andamento', 'Com Pendência', 'Em Validação', 'Aguardando Aprovação', 'Histórico'],
                    datasets: [
                        {
                            label: 'Modelagem',
                            data: [
                                document.getElementById('<%=numAtvModelagemIdea.ClientID%>').value,
                                document.getElementById('<%=numAtvModelagemNovo.ClientID%>').value,
                                document.getElementById('<%=numAtvModelagemProg.ClientID%>').value,
                                document.getElementById('<%=numAtvModelagemPend.ClientID%>').value,
                                document.getElementById('<%=numAtvModelagemTest.ClientID%>').value,
                                document.getElementById('<%=numAtvModelagemFinal.ClientID%>').value,
                                document.getElementById('<%=numAtvModelagemAprov.ClientID%>').value
                            ],
                            borderColor: 'rgba(34, 139, 34, 1)',
                            backgroundColor: 'rgba(34, 139, 34, 0.2)',
                            tension: 0.4,
                            borderWidth: 2,
                            pointRadius: 5,
                            pointBackgroundColor: 'rgba(34, 139, 34, 1)',
                            pointBorderWidth: 2,
                            hidden: false,
                        },
                        {
                            label: 'Gerencial',
                            data: [
                                document.getElementById('<%=numAtvGerencialIdea.ClientID%>').value,
                                document.getElementById('<%=numAtvGerencialNovo.ClientID%>').value,
                                document.getElementById('<%=numAtvGerencialProg.ClientID%>').value,
                                document.getElementById('<%=numAtvGerencialPend.ClientID%>').value,
                                document.getElementById('<%=numAtvGerencialTest.ClientID%>').value,
                                document.getElementById('<%=numAtvGerencialFinal.ClientID%>').value,
                                document.getElementById('<%=numAtvGerencialAprov.ClientID%>').value
                            ],
                            borderColor: 'rgba(128, 0, 128, 1)',
                            backgroundColor: 'rgba(128, 0, 128, 0.2)',
                            tension: 0.4,
                            borderWidth: 2,
                            pointRadius: 5,
                            pointBackgroundColor: 'rgba(128, 0, 128, 1)',
                            pointBorderWidth: 2,
                            hidden: false,
                        },
                        {
                            label: 'Desenvolvimento',
                            data: [
                                document.getElementById('<%=numAtvDesenvolvimentoIdea.ClientID%>').value,
                                document.getElementById('<%=numAtvDesenvolvimentoNovo.ClientID%>').value,
                                document.getElementById('<%=numAtvDesenvolvimentoProg.ClientID%>').value,
                                document.getElementById('<%=numAtvDesenvolvimentoPend.ClientID%>').value,
                                document.getElementById('<%=numAtvDesenvolvimentoTest.ClientID%>').value,
                                document.getElementById('<%=numAtvDesenvolvimentoFinal.ClientID%>').value,
                                document.getElementById('<%=numAtvDesenvolvimentoAprov.ClientID%>').value
                            ],
                            borderColor: 'rgba(60, 83, 127, 1)',
                            backgroundColor: 'rgba(60, 83, 127, 0.2)',
                            tension: 0.4,
                            borderWidth: 2,
                            pointRadius: 5,
                            pointBackgroundColor: 'rgba(60, 83, 127, 1)',
                            pointBorderWidth: 2,
                            hidden: false,
                        },
                        {
                            label: 'Sem direcionamento',
                            data: [
                                document.getElementById('<%=numAtvSemDirIdea.ClientID%>').value,
                                document.getElementById('<%=numAtvSemDirNovo.ClientID%>').value,
                                document.getElementById('<%=numAtvSemDirProg.ClientID%>').value,
                                document.getElementById('<%=numAtvSemDirPend.ClientID%>').value,
                                document.getElementById('<%=numAtvSemDirTest.ClientID%>').value,
                                document.getElementById('<%=numAtvSemDirFinal.ClientID%>').value,
                                document.getElementById('<%=numAtvSemDirAprov.ClientID%>').value
                            ],
                            borderColor: 'rgba(120, 120, 120, 1)',
                            backgroundColor: 'rgba(120, 120, 120, 0.2)',
                            tension: 0.4,
                            borderWidth: 2,
                            pointRadius: 5,
                            pointBackgroundColor: 'rgba(120, 120, 120, 1)',
                            pointBorderWidth: 2,
                            hidden: false,
                        },
                    ],
                };


                // Configuração do gráfico
                const config = {
                    type: 'line',
                    data: data,
                    options: {
                        responsive: true,
                        plugins: {
                            legend: {
                                display: true,
                            },
                            tooltip: {
                                enabled: true,
                            },
                        },
                        scales: {
                            x: {
                                title: {
                                    display: true,
                                    text: 'Etapas',
                                },
                            },
                            y: {
                                title: {
                                    display: true,
                                    text: 'Número de Atividades',
                                },
                                beginAtZero: true,
                            },
                        },
                    },
                };

                // Renderiza o gráfico por equipe
                const lineChart = new Chart(document.getElementById('lineChart'), config);

                // Configuração e renderização do segundo gráfico (por usuário)
                const rawUserDatasets = document.getElementById('<%=hdnDatasetsUsuarios.ClientID%>').value;
                const userDatasets = rawUserDatasets ? JSON.parse(rawUserDatasets) : [];
                const userConfig = {
                    type: 'line',
                    data: {
                        labels: ['Idealização', 'A Iniciar', 'Em Andamento', 'Com Pendência', 'Em Validação', 'Aguardando Aprovação', 'Histórico'],
                        datasets: userDatasets,
                    },
                    options: {
                        responsive: true,
                        plugins: {
                            legend: {
                                display: true,
                            },
                            tooltip: {
                                enabled: true,
                            },
                        },
                        scales: {
                            x: {
                                title: {
                                    display: true,
                                    text: 'Etapas',
                                },
                            },
                            y: {
                                title: {
                                    display: true,
                                    text: 'Número de Atividades',
                                },
                                beginAtZero: true,
                            },
                        },
                    },
                };
                const userChart = new Chart(document.getElementById('userChart'), userConfig);

                // Mostra todas as linhas (modo Compacto)
                function showAllLines() {
                    lineChart.data.datasets.forEach(dataset => {
                        dataset.hidden = false;
                    });
                    lineChart.update();

                    userChart.data.datasets.forEach(dataset => {
                        dataset.hidden = false;
                    });
                    userChart.update();
                }

                // Inicializa o gráfico
                document.addEventListener('DOMContentLoaded', () => {
                    showAllLines();
                });
            </script>

            <%-- Abrir e fechar coluna de atividades --%>
            <script>
                document.addEventListener('DOMContentLoaded', function () {

                    function verificarOverflowColunas() {
                        const containersCompletos = document.querySelectorAll('.column_completa');

                        containersCompletos.forEach(function (container) {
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

                            // Verifica se a coluna está expandida. 
                            const estaExpandido = coluna.style.maxHeight && coluna.style.maxHeight !== alturaInicial;

                            if (!estaExpandido) {
                                // Define o maxHeight para a altura total do conteúdo
                                coluna.style.maxHeight = coluna.scrollHeight + 'px';
                                botao.textContent = "Fechar"; // Muda o texto do botão
                            } else {
                                // Restaura o maxHeight para o valor original do CSS
                                coluna.style.maxHeight = alturaInicial;
                                botao.textContent = "Ver Mais";
                            }
                        }
                    }
                }
            </script>
        </div>
    </form>
</asp:Content>
