<%@ Page Title="Atividades de Camadas" Language="C#" MasterPageFile="~/AreaRestrita/Portal.Master" AutoEventWireup="true" CodeBehind="CamadasAtividades.aspx.cs" Inherits="WebInterface.AreaRestrita.AdmSiga.Equipe.CamadasAtividades" %>
<%@ Register Src="~/AreaRestrita/Controles/BotaoVoltar.ascx" TagName="BotaoVoltar" TagPrefix="uc" %>
<%@ Register Src="~/AreaRestrita/Controles/BotaoSair.ascx" TagName="BotaoSair" TagPrefix="uc" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <style>
        /* Estilos das Abas no Padrão Verde SIGA */
        .tab-container {
            display: flex;
            border-bottom: 3px solid #48a638;
            margin-bottom: 20px;
            gap: 6px;
            flex-wrap: wrap;
        }

        .tab-btn {
            background-color: #ffffff;
            border: 1px solid #d4d4d4;
            border-bottom: none;
            padding: 10px 20px;
            cursor: pointer;
            font-weight: bold;
            font-family: Verdana, sans-serif;
            font-size: 13px;
            border-top-left-radius: 6px;
            border-top-right-radius: 6px;
            transition: all 0.2s ease-in-out;
            color: #045127;
        }

        .tab-btn:hover {
            background-color: rgba(72, 166, 56, 0.15);
            color: #045127;
            transform: translateY(-2px);
        }

        .tab-btn.active {
            background-color: #48a638;
            color: #ffffff;
            border-color: #48a638;
        }

        .tab-content {
            display: none;
            background-color: #ffffff;
            padding: 15px;
            border-radius: 4px;
            box-shadow: 0 1px 4px rgba(0, 0, 0, 0.08);
        }

        .tab-content.active {
            display: block;
        }

        .grid-container {
            width: 100%;
            overflow-x: auto;
        }

        /* Força alinhamento à esquerda nos títulos e conteúdos das colunas */
        .DtaGrid th {
            text-align: left !important;
        }

        .DtaGrid td {
            text-align: left !important;
        }

        .truncate-obs {
            max-width: 400px;
            white-space: normal;
            word-wrap: break-word;
            line-height: 1.4;
            text-align: left !important;
        }
    </style>
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <form id="form1" runat="server">
        <asp:ScriptManager ID="ScriptManager1" runat="server" />

        <div class="row">
            <div class="col-50" style="text-align: left;">
                <uc:BotaoVoltar ID="BotaoVoltar" runat="server" Modo="visibilidade" />
            </div>
            <div class="col-50" style="text-align: right;">
                <uc:BotaoSair runat="server" ID="BotaoSair1" />
            </div>
        </div>

        <div class="AreaNaveg">
            <div class="row" style="background-color: #ffffff; padding: 25px; border-radius: 8px; box-shadow: 0 1px 4px rgba(0,0,0,0.1);">
                <h2 class="Titulo" style="text-align: center; margin-bottom: 25px;">Gerenciar Camadas por Situação</h2>

                <!-- Barra de Abas -->
                <div class="tab-container">
                    <button type="button" class="tab-btn active" onclick="abrirAba(event, 'tabIdealizacao')">Idealização</button>
                    <button type="button" class="tab-btn" onclick="abrirAba(event, 'tabNovo')">A Iniciar</button>
                    <button type="button" class="tab-btn" onclick="abrirAba(event, 'tabProgresso')">Em Andamento</button>
                    <button type="button" class="tab-btn" onclick="abrirAba(event, 'tabPendencia')">Com Pendência</button>
                    <button type="button" class="tab-btn" onclick="abrirAba(event, 'tabTeste')">Em Validação</button>
                    <button type="button" class="tab-btn" onclick="abrirAba(event, 'tabFinalizado')">Aguardando Aprovação</button>
                    <button type="button" class="tab-btn" onclick="abrirAba(event, 'tabAprovado')">Histórico</button>
                </div>

                <!-- Aba 1: Idealização -->
                <div id="tabIdealizacao" class="tab-content active">
                    <div class="grid-container">
                        <asp:GridView ID="gvIdealizacao" runat="server" AutoGenerateColumns="False" CssClass="DtaGrid" EmptyDataText="Nenhuma atividade encontrada." GridLines="None">
                            <Columns>
                                <asp:BoundField DataField="DSC_TITULO" HeaderText="Atividade (Camada)" HeaderStyle-Width="25%" HeaderStyle-HorizontalAlign="Left" ItemStyle-HorizontalAlign="Left" />
                                <asp:BoundField DataField="DSC_SITUACAO" HeaderText="Situação" HeaderStyle-Width="10%" HeaderStyle-HorizontalAlign="Left" ItemStyle-HorizontalAlign="Left" />
                                <asp:BoundField DataField="NOME_USUARIO_ATIV" HeaderText="Responsável" HeaderStyle-Width="15%" HeaderStyle-HorizontalAlign="Left" ItemStyle-HorizontalAlign="Left" />
                                <asp:BoundField DataField="DSC_OBSERVACAO" HeaderText="Última Observação" ItemStyle-CssClass="truncate-obs" HeaderStyle-Width="30%" HeaderStyle-HorizontalAlign="Left" ItemStyle-HorizontalAlign="Left" NullDisplayText="-" />
                                <asp:BoundField DataField="NOME_USUARIO_OBS" HeaderText="Usuário Obs." HeaderStyle-Width="10%" HeaderStyle-HorizontalAlign="Left" ItemStyle-HorizontalAlign="Left" NullDisplayText="-" />
                                <asp:BoundField DataField="DTA_REGISTRO_OBS" HeaderText="Data Obs." HeaderStyle-Width="10%" HeaderStyle-HorizontalAlign="Left" ItemStyle-HorizontalAlign="Left" NullDisplayText="-" />
                            </Columns>
                        </asp:GridView>
                    </div>
                </div>

                <!-- Aba 2: A Iniciar -->
                <div id="tabNovo" class="tab-content">
                    <div class="grid-container">
                        <asp:GridView ID="gvNovo" runat="server" AutoGenerateColumns="False" CssClass="DtaGrid" EmptyDataText="Nenhuma atividade encontrada." GridLines="None">
                            <Columns>
                                <asp:BoundField DataField="DSC_TITULO" HeaderText="Atividade (Camada)" HeaderStyle-Width="25%" HeaderStyle-HorizontalAlign="Left" ItemStyle-HorizontalAlign="Left" />
                                <asp:BoundField DataField="DSC_SITUACAO" HeaderText="Situação" HeaderStyle-Width="10%" HeaderStyle-HorizontalAlign="Left" ItemStyle-HorizontalAlign="Left" />
                                <asp:BoundField DataField="NOME_USUARIO_ATIV" HeaderText="Responsável" HeaderStyle-Width="15%" HeaderStyle-HorizontalAlign="Left" ItemStyle-HorizontalAlign="Left" />
                                <asp:BoundField DataField="DSC_OBSERVACAO" HeaderText="Última Observação" ItemStyle-CssClass="truncate-obs" HeaderStyle-Width="30%" HeaderStyle-HorizontalAlign="Left" ItemStyle-HorizontalAlign="Left" NullDisplayText="-" />
                                <asp:BoundField DataField="NOME_USUARIO_OBS" HeaderText="Usuário Obs." HeaderStyle-Width="10%" HeaderStyle-HorizontalAlign="Left" ItemStyle-HorizontalAlign="Left" NullDisplayText="-" />
                                <asp:BoundField DataField="DTA_REGISTRO_OBS" HeaderText="Data Obs." HeaderStyle-Width="10%" HeaderStyle-HorizontalAlign="Left" ItemStyle-HorizontalAlign="Left" NullDisplayText="-" />
                            </Columns>
                        </asp:GridView>
                    </div>
                </div>

                <!-- Aba 3: Em Andamento -->
                <div id="tabProgresso" class="tab-content">
                    <div class="grid-container">
                        <asp:GridView ID="gvProgresso" runat="server" AutoGenerateColumns="False" CssClass="DtaGrid" EmptyDataText="Nenhuma atividade encontrada." GridLines="None">
                            <Columns>
                                <asp:BoundField DataField="DSC_TITULO" HeaderText="Atividade (Camada)" HeaderStyle-Width="25%" HeaderStyle-HorizontalAlign="Left" ItemStyle-HorizontalAlign="Left" />
                                <asp:BoundField DataField="DSC_SITUACAO" HeaderText="Situação" HeaderStyle-Width="10%" HeaderStyle-HorizontalAlign="Left" ItemStyle-HorizontalAlign="Left" />
                                <asp:BoundField DataField="NOME_USUARIO_ATIV" HeaderText="Responsável" HeaderStyle-Width="15%" HeaderStyle-HorizontalAlign="Left" ItemStyle-HorizontalAlign="Left" />
                                <asp:BoundField DataField="DSC_OBSERVACAO" HeaderText="Última Observação" ItemStyle-CssClass="truncate-obs" HeaderStyle-Width="30%" HeaderStyle-HorizontalAlign="Left" ItemStyle-HorizontalAlign="Left" NullDisplayText="-" />
                                <asp:BoundField DataField="NOME_USUARIO_OBS" HeaderText="Usuário Obs." HeaderStyle-Width="10%" HeaderStyle-HorizontalAlign="Left" ItemStyle-HorizontalAlign="Left" NullDisplayText="-" />
                                <asp:BoundField DataField="DTA_REGISTRO_OBS" HeaderText="Data Obs." HeaderStyle-Width="10%" HeaderStyle-HorizontalAlign="Left" ItemStyle-HorizontalAlign="Left" NullDisplayText="-" />
                            </Columns>
                        </asp:GridView>
                    </div>
                </div>

                <!-- Aba 4: Com Pendência -->
                <div id="tabPendencia" class="tab-content">
                    <div class="grid-container">
                        <asp:GridView ID="gvPendencia" runat="server" AutoGenerateColumns="False" CssClass="DtaGrid" EmptyDataText="Nenhuma atividade encontrada." GridLines="None">
                            <Columns>
                                <asp:BoundField DataField="DSC_TITULO" HeaderText="Atividade (Camada)" HeaderStyle-Width="25%" HeaderStyle-HorizontalAlign="Left" ItemStyle-HorizontalAlign="Left" />
                                <asp:BoundField DataField="DSC_SITUACAO" HeaderText="Situação" HeaderStyle-Width="10%" HeaderStyle-HorizontalAlign="Left" ItemStyle-HorizontalAlign="Left" />
                                <asp:BoundField DataField="NOME_USUARIO_ATIV" HeaderText="Responsável" HeaderStyle-Width="15%" HeaderStyle-HorizontalAlign="Left" ItemStyle-HorizontalAlign="Left" />
                                <asp:BoundField DataField="DSC_OBSERVACAO" HeaderText="Última Observação" ItemStyle-CssClass="truncate-obs" HeaderStyle-Width="30%" HeaderStyle-HorizontalAlign="Left" ItemStyle-HorizontalAlign="Left" NullDisplayText="-" />
                                <asp:BoundField DataField="NOME_USUARIO_OBS" HeaderText="Usuário Obs." HeaderStyle-Width="10%" HeaderStyle-HorizontalAlign="Left" ItemStyle-HorizontalAlign="Left" NullDisplayText="-" />
                                <asp:BoundField DataField="DTA_REGISTRO_OBS" HeaderText="Data Obs." HeaderStyle-Width="10%" HeaderStyle-HorizontalAlign="Left" ItemStyle-HorizontalAlign="Left" NullDisplayText="-" />
                            </Columns>
                        </asp:GridView>
                    </div>
                </div>

                <!-- Aba 5: Em Validação -->
                <div id="tabTeste" class="tab-content">
                    <div class="grid-container">
                        <asp:GridView ID="gvTeste" runat="server" AutoGenerateColumns="False" CssClass="DtaGrid" EmptyDataText="Nenhuma atividade encontrada." GridLines="None">
                            <Columns>
                                <asp:BoundField DataField="DSC_TITULO" HeaderText="Atividade (Camada)" HeaderStyle-Width="25%" HeaderStyle-HorizontalAlign="Left" ItemStyle-HorizontalAlign="Left" />
                                <asp:BoundField DataField="DSC_SITUACAO" HeaderText="Situação" HeaderStyle-Width="10%" HeaderStyle-HorizontalAlign="Left" ItemStyle-HorizontalAlign="Left" />
                                <asp:BoundField DataField="NOME_USUARIO_ATIV" HeaderText="Responsável" HeaderStyle-Width="15%" HeaderStyle-HorizontalAlign="Left" ItemStyle-HorizontalAlign="Left" />
                                <asp:BoundField DataField="DSC_OBSERVACAO" HeaderText="Última Observação" ItemStyle-CssClass="truncate-obs" HeaderStyle-Width="30%" HeaderStyle-HorizontalAlign="Left" ItemStyle-HorizontalAlign="Left" NullDisplayText="-" />
                                <asp:BoundField DataField="NOME_USUARIO_OBS" HeaderText="Usuário Obs." HeaderStyle-Width="10%" HeaderStyle-HorizontalAlign="Left" ItemStyle-HorizontalAlign="Left" NullDisplayText="-" />
                                <asp:BoundField DataField="DTA_REGISTRO_OBS" HeaderText="Data Obs." HeaderStyle-Width="10%" HeaderStyle-HorizontalAlign="Left" ItemStyle-HorizontalAlign="Left" NullDisplayText="-" />
                            </Columns>
                        </asp:GridView>
                    </div>
                </div>

                <!-- Aba 6: Aguardando Aprovação -->
                <div id="tabFinalizado" class="tab-content">
                    <div class="grid-container">
                        <asp:GridView ID="gvFinalizado" runat="server" AutoGenerateColumns="False" CssClass="DtaGrid" EmptyDataText="Nenhuma atividade encontrada." GridLines="None">
                            <Columns>
                                <asp:BoundField DataField="DSC_TITULO" HeaderText="Atividade (Camada)" HeaderStyle-Width="25%" HeaderStyle-HorizontalAlign="Left" ItemStyle-HorizontalAlign="Left" />
                                <asp:BoundField DataField="DSC_SITUACAO" HeaderText="Situação" HeaderStyle-Width="10%" HeaderStyle-HorizontalAlign="Left" ItemStyle-HorizontalAlign="Left" />
                                <asp:BoundField DataField="NOME_USUARIO_ATIV" HeaderText="Responsável" HeaderStyle-Width="15%" HeaderStyle-HorizontalAlign="Left" ItemStyle-HorizontalAlign="Left" />
                                <asp:BoundField DataField="DSC_OBSERVACAO" HeaderText="Última Observação" ItemStyle-CssClass="truncate-obs" HeaderStyle-Width="30%" HeaderStyle-HorizontalAlign="Left" ItemStyle-HorizontalAlign="Left" NullDisplayText="-" />
                                <asp:BoundField DataField="NOME_USUARIO_OBS" HeaderText="Usuário Obs." HeaderStyle-Width="10%" HeaderStyle-HorizontalAlign="Left" ItemStyle-HorizontalAlign="Left" NullDisplayText="-" />
                                <asp:BoundField DataField="DTA_REGISTRO_OBS" HeaderText="Data Obs." HeaderStyle-Width="10%" HeaderStyle-HorizontalAlign="Left" ItemStyle-HorizontalAlign="Left" NullDisplayText="-" />
                            </Columns>
                        </asp:GridView>
                    </div>
                </div>

                <!-- Aba 7: Histórico -->
                <div id="tabAprovado" class="tab-content">
                    <div class="grid-container">
                        <asp:GridView ID="gvAprovado" runat="server" AutoGenerateColumns="False" CssClass="DtaGrid" EmptyDataText="Nenhuma atividade encontrada." GridLines="None">
                            <Columns>
                                <asp:BoundField DataField="DSC_TITULO" HeaderText="Atividade (Camada)" HeaderStyle-Width="25%" HeaderStyle-HorizontalAlign="Left" ItemStyle-HorizontalAlign="Left" />
                                <asp:BoundField DataField="DSC_SITUACAO" HeaderText="Situação" HeaderStyle-Width="10%" HeaderStyle-HorizontalAlign="Left" ItemStyle-HorizontalAlign="Left" />
                                <asp:BoundField DataField="NOME_USUARIO_ATIV" HeaderText="Responsável" HeaderStyle-Width="15%" HeaderStyle-HorizontalAlign="Left" ItemStyle-HorizontalAlign="Left" />
                                <asp:BoundField DataField="DSC_OBSERVACAO" HeaderText="Última Observação" ItemStyle-CssClass="truncate-obs" HeaderStyle-Width="30%" HeaderStyle-HorizontalAlign="Left" ItemStyle-HorizontalAlign="Left" NullDisplayText="-" />
                                <asp:BoundField DataField="NOME_USUARIO_OBS" HeaderText="Usuário Obs." HeaderStyle-Width="10%" HeaderStyle-HorizontalAlign="Left" ItemStyle-HorizontalAlign="Left" NullDisplayText="-" />
                                <asp:BoundField DataField="DTA_REGISTRO_OBS" HeaderText="Data Obs." HeaderStyle-Width="10%" HeaderStyle-HorizontalAlign="Left" ItemStyle-HorizontalAlign="Left" NullDisplayText="-" />
                            </Columns>
                        </asp:GridView>
                    </div>
                </div>

            </div>
        </div>

        <script type="text/javascript">
            function abrirAba(evt, abaId) {
                var tabContents = document.getElementsByClassName("tab-content");
                for (var i = 0; i < tabContents.length; i++) {
                    tabContents[i].classList.remove("active");
                }

                var tabBtns = document.getElementsByClassName("tab-btn");
                for (var i = 0; i < tabBtns.length; i++) {
                    tabBtns[i].classList.remove("active");
                }

                document.getElementById(abaId).classList.add("active");
                evt.currentTarget.classList.add("active");
            }
        </script>
    </form>
</asp:Content>