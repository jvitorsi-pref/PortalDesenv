<%@ Page Title="" Language="C#" MasterPageFile="~/AreaRestrita/Portal.Master" AutoEventWireup="true" CodeBehind="Horizontal.aspx.cs" Inherits="WebInterface.AreaRestrita.Transito.Sinalizacao.Horizontal.Horizontal" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>
<%@ Register Src="~/AreaRestrita/Controles/BotaoSair.ascx" TagName="BotaoSair" TagPrefix="uc" %>
<%@ Register Src="~/AreaRestrita/Controles/BotaoVoltar.ascx" TagName="BotaoVoltar" TagPrefix="uc" %>


<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">

    <style>
        .no-scroll {
            overflow: hidden;
        }
    </style>

    <%--Estilos para o pop-up de materiais--%>

    <style>
        .badge-materiais {
            background-color: #48a638;
            color: white;
            border-radius: 10px;
            padding: 1px 8px;
            font-size: 11px;
            font-weight: bold;
            margin-left: 8px;
            min-width: 22px;
            text-align: center;
            display: inline-block;
            line-height: 18px;
            box-shadow: 0 1px 2px rgba(0,0,0,0.2);
        }

        .badge-materiais.vazio {
            background-color: transparent;
            color: #999;
            border: 1px solid #ccc;
            box-shadow: none;
        }

        .column {
            flex: 1;
            background-color: #fff;
            border-radius: 4px;
            box-shadow: 0 1px 4px rgba(0, 0, 0, 0.1);
            padding: 16px;
            display: flex;
            flex-direction: column;
        }

        .column-header {
            font-size: 16px;
            font-weight: bold;
            color: #333;
            margin-bottom: 16px;
            text-align: center;
        }

        .card {
            max-height: 1000px;
            border: 1px solid #d4d4d4;
            border-radius: 4px;
            padding: 12px;
            margin-bottom: 12px;
            text-align: center;
            cursor: pointer;
            transition: transform 0.2s;
            overflow: ellipsis;
            background-color: #FAFAFA;
        }

        .tituloCampo {
            padding-top: 30px;
            text-align: left;
            font-weight: bold;
        }

        .ctda-checklist {
            display: grid;
            grid-template-columns: repeat(4, minmax(0, 1fr));
            gap: 10px 18px;
            padding-top: 8px;
        }

        .ctda-checklist-item label {
            display: flex;
            align-items: center;
            gap: 6px;
            font-weight: normal;
        }
    </style>

    <style>
        .cards-container {
            display: grid;
            grid-template-columns: repeat(2, 1fr);
            gap: 20px;
        }

        .cardMaterial {
            background-color: #fff;
            border: 1px solid #ccc;
            border-radius: 12px;
            padding: 15px;
            display: flex;
            flex-direction: column;
            align-items: center;
        }

            .cardMaterial h5 {
                margin: 0 0 10px;
                font-size: 14px;
                text-align: center;
                width: 100%;
                border-bottom: 1px solid #eee;
                padding-bottom: 6px;
            }

        .input-group {
            display: flex;
            justify-content: space-between;
            width: 100%;
            gap: 10px;
        }

        .input-item {
            flex: 1;
            display: flex;
            flex-direction: column;
            align-items: center;
        }

            .input-item b {
                margin-bottom: 3px;
                font-size: 12px;
            }

        .caixa_texto_baixa {
            width: 100%;
            text-align: center;
        }
    </style>


    <%-- Estilos para as cartas --%>

    <style>
        .carta-container {
            position: relative;
            padding-top: 10px;
        }

        /* Estilo do Botão Excluir (Lixeira) */
        .botao-excluir {
            position: absolute;
            top: -5px;
            right: -5px;
            width: 24px;
            height: 24px;
            background-color: white;
            border-radius: 20%;
            border: 2px solid white;
            box-shadow: 0 2px 5px rgba(0,0,0,0.2);
            cursor: pointer;
            z-index: 10;
            /* Efeito de transição */
            opacity: 0; /* Começa invisível */
            transform: scale(0.5); /* Começa pequeno */
            transition: all 0.2s ease-in-out;
        }

        /* Faz o botão aparecer ao passar o mouse sobre o container do card */
        .carta-container:hover .botao-excluir {
            opacity: 1; /* Fica visível */
            transform: scale(1.5); /* Volta ao tamanho normal */
        }

        /* Estilo base para ambas as cartas */
        .carta {
            flex: 0 0 90px; /* Impede que a carta estique ou encolha (tamanho fixo) */
            width: 90px;
            height: 90px;
            display: flex;
            justify-content: center;
            align-items: center;
            transition: all 0.25s ease;
            border: none;
            border-radius: 12px;
        }

            .carta:hover {
                cursor: pointer;
            }

            /* Estilos específicos para a carta de item (OS Complementar) */
            .carta.item {
                background: linear-gradient(145deg, #48a638, #48a638); /* Gradiente verde */
                color: white;
                font-size: 14px;
                font-weight: 600;
                font-family: Arial, Helvetica, sans-serif;
                box-shadow: 0 4px 8px rgba(0, 0, 0, 0.15);
                padding: 10px;
                box-sizing: border-box;
                text-align: center;
            }

                .carta.item:hover {
                    transform: translateY(-5px); /* Efeito de "levantar" */
                    box-shadow: 0 8px 16px rgba(0, 0, 0, 0.2);
                    background: linear-gradient(145deg, #034426, #046b3c); /* Gradiente mais escuro */
                }

            /* Estilos específicos para a carta de adicionar */
            .carta.adicionar {
                background-color: #f8f9fa;
                border: 2px dashed #ced4da;
                margin-top: 10px;
            }

                .carta.adicionar:hover {
                    background-color: #e9ecef;
                    border-color: #adb5bd;
                }

        .botao-adicionar {
            font-size: 38px;
            font-weight: 300;
            color: #6c757d;
            background: none;
            border: none;
            cursor: pointer;
            width: 100%;
            height: 100%;
        }

        /* =================================================================== */
        /* ========= ESTILOS DO CONTAINER (Mantidos e Ajustados) ======== */
        /* =================================================================== */

        .container-cartas {
            position: relative;
            display: flex;
            align-items: center;
            padding: 10px;
            max-width: 520px;
            margin: auto;
        }

        .cartas-wrapper {
            display: flex;
            gap: 25px; /* Aumentei o espaçamento entre os cards */
            overflow-x: hidden;
            scroll-behavior: smooth;
            width: 100%;
            padding: 15px 5px; /* Espaço extra para o efeito de "levantar" */
            align-items: flex-start;
        }

        .nav-button {
            position: absolute;
            top: 50%;
            transform: translateY(-50%);
            z-index: 20;
            width: 35px;
            height: 35px;
            border-radius: 50%;
            border: 1px solid #ddd;
            background-color: white;
            font-size: 18px;
            font-weight: bold;
            color: #555;
            cursor: pointer;
            box-shadow: 0 1px 4px rgba(0,0,0,0.15);
            display: flex;
            align-items: center;
            justify-content: center;
        }

            .nav-button.antes {
                left: -15px;
            }

            .nav-button.depois {
                right: -15px;
            }


    </style>

    <%-- Estilo para os botões de bloco --%>
    <style>
        /*.btnCampos {
            border: 2px solid #48a638;
            border-radius: 20px;
            padding: 16px;
            background: #f4f4f4;
            font-size: 16px;
            font-weight: bold;
            width: 150px;
            transition: transform 0.2s;
        }

        .btnCampos-ativo {
            border: 2px solid #48a638;
            border-radius: 20px;
            padding: 16px;
            background: #48a638;
            font-size: 16px;
            font-weight: bold;
            width: 150px;
            transition: transform 0.2s;
            color: white;
        }*/

        .btnCampos{
            font-size: 16px;
            font-weight: bold;
            background-color:#48a638;
            padding:16px;
            border-radius: 10px 10px 0 0;
            border:none;
            box-sizing:border-box;
            height:48px;
        }

        .btnCampos-ativo{            
            background-color:#f4f4f4;
            font-size: 16px;
            font-weight: bold;
            padding:13px;
            border-radius: 10px 10px 0 0;            
            height:48px;
            border:none;
            box-shadow: 0 -2px 6px rgba(0, 0, 0, 0.08);
        }

        .btnCampos:hover {
            background: #034426;
            color: white;
            cursor: pointer;
        }

        .btnCamposSair {
            border: 2px solid #48a638;
            border-radius: 20px;
            background: #f4f4f4;
            font-size: 16px;
            font-weight: bold;
            width: 100px;
            transition: transform 0.2s;
            height: 40px;
        }

        .btnCamposSair:hover {
            background: #cc0000;
            border: 2px solid #cc0000;
            transform: scale(1.1);
            color: white;
            cursor: pointer;
        }

        .btnSalvar{
            font-size: 16px;
            font-weight: bold;
            background-color:#48a638;
            padding:16px 20px;
            height:48px;
            border:none;
            border-radius:10px;
            margin:10px;
        }

        .btnSalvar:hover{
            background: #034426;
            box-shadow: 0 -2px 6px rgba(0, 0, 0, 0.08);
            transform: scale(1.1);
            color: white;
            cursor: pointer;
        }
    </style>

</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <form id="frmMasterPortal" method="post" runat="server">
        <asp:ScriptManager ID="ScriptManager1" runat="server" EnablePageMethods="true" EnableScriptGlobalization="true"></asp:ScriptManager>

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

        <%----------------------------------- Abas ----------------------------- --%>
        <div class="row" id="divAbas" runat="server">
            <div style="margin-top:10px;">
                <asp:Button ID="btnDivAdm" runat="server" Text="Administrativo" CausesValidation="false" CssClass="btnCampos" OnClick="btnDivCampos_Click" OnClientClick="mostrarLoading();" />
                <asp:Button ID="btnDivLocal" runat="server" Text="Localização" CausesValidation="false" CssClass="btnCampos" OnClick="btnDivCampos_Click" OnClientClick="mostrarLoading();" />
                <asp:Button ID="btnDivServico" runat="server" Text="Serviço" CausesValidation="false" CssClass="btnCampos" OnClick="btnDivCampos_Click" OnClientClick="mostrarLoading();" />
                <asp:Button ID="btnDivMateriais" runat="server" Text="Materiais" CausesValidation="false" CssClass="btnCampos" OnClick="btnDivCampos_Click" OnClientClick="mostrarLoading();" />
                <%--<asp:Button ID="btnSairOs" runat="server" Text="Sair" CausesValidation="false" CssClass="btnCamposSair" OnClick="btnSairOs_Click" OnClientClick="mostrarLoading();" />--%>
            </div>
        </div>

        <asp:Button style="display:none;" ID="btnExcluirOS" OnClick="btnExcluir_Click" runat="server"></asp:Button>

        <div class="AreaNaveg" style="border-radius: 0 8px 8px 8px; box-shadow: 0 -2px 6px rgba(0, 0, 0, 0.08);">
            <%-- --------------------------- Título --------------------------- --%>
            <h2 class="Titulo" style="text-align: center;">
                <asp:Label CssClass="Titulo" ID="lblTitulo" runat="server"></asp:Label>
            </h2>

            <%-- -------------------- Conteúdos principais -------------------- --%>

            <div class="row" id="divListar" runat="server" clientidmode="Static">
                <div class="col-100" style="text-align: right; padding-top: 5px; padding-bottom: 5px; display: flex; justify-content: space-between;">
                    <div>
                        <asp:Button ID="btnTabelasAuxiliares" runat="server" CssClass="botao" Text="Tabelas Auxiliares"
                                onkeypress="javascript:return handleEnter(this, event);" CausesValidation="False" TabIndex="2" OnClick="Redirecionar_Click" AccessKey="T" ToolTip="Gerenciar tabelas auxiliares" />
                        <asp:Button ID="btnRelatorios" runat="server" CssClass="botao" Text="Relatórios"
                                onkeypress="javascript:return handleEnter(this, event);" CausesValidation="False" TabIndex="2" OnClick="Redirecionar_Click" AccessKey="R" ToolTip="Consultar relatórios" />
                    </div>
                    <asp:Button ID="btnAdicionar" runat="server" CssClass="botao" Text="Novo Registro" Width="140px"
                        onkeypress="javascript:return handleEnter(this, event);" CausesValidation="False" TabIndex="2" OnClick="btnAdicionar_Click" AccessKey="A" ToolTip="Adicionar ordem de serviço(Alt + A)" />
                </div>
                <%-- Datatable iniciar --%>
                <table id="TabelaDados1" class="display DtaGrid DtaGridTable no-buttons" data-hf-acao="<%= hfAcao1.ClientID %>" data-hf-id="<%= hfIdRegistro1.ClientID %>" data-botao="<%= btnTabelaDados1.ClientID %>" style="width: 100%;" data-child-label="Complementares">
                    <thead>
                        <tr>
                            <th class="no-sort details-control coluna-icone"></th>
                            <%--  ícone [+] --%>
                            <th class="no-sort coluna-icone"></th>
                            <%-- Editar --%>
                            <th class="no-sort coluna-icone"></th>
                            <%-- Excluir --%>
                            <th class="no-sort" style="display: none;"></th>
                            <%-- Cabeçalho da filha --%>

                            <th>Ordem de Serviço</th>
                            <th>Tipo de Serviço</th>
                            <th>Endereço</th>
                            <th>Procedência</th>
                            <th>Ano da O.S.</th>
                            <th>Status</th>

                            <th class="no-sort coluna-icone"></th>
                            <%-- Materiais --%>
                        </tr>
                    </thead>
                    <tbody>
                        <asp:Repeater ID="rptTabelaDados1" runat="server">
                            <ItemTemplate>
                                <tr data-id='<%# Eval("ID") %>'>
                                    <td class="details-control" title="Complementares"></td>
                                    <td>
                                        <img src="../../../../Includes/Icones/ico_Editar.png" class="action-icon" data-action="editar" title="Editar" style="cursor: pointer;" />
                                    </td>
                                    <td>
                                        <img src="../../../../Includes/Icones/ico_Excluir.png" class="action-icon" data-action="excluir" title="Excluir" style="cursor: pointer;" />
                                    </td>
                                    <td class="child-row-data" style="display: none;"><%# Eval("NUM_OS_COMPLEMENTAR") %></td>

                                    <td><%# Eval("NUM_OS") %></td>
                                    <td><%# Eval("DSC_TPO_SERVICO") %></td>
                                    <td><%# Eval("ENDERECO") %></td>
                                    <td><%# Eval("DSC_PROCEDENCIA") %></td>
                                    <td><%# Eval("DSC_ANO") %></td>
                                    <td><%# Eval("STATUS") %></td>
                                    <td>
                                        <img src="../../../../Includes/Icones/ico_lata_tinta.png" class="action-icon" data-action="materiais" title="Materiais" style="cursor: pointer;" />
                                    </td>
                                </tr>
                            </ItemTemplate>
                        </asp:Repeater>
                    </tbody>
                </table>
                <asp:HiddenField ID="hfAcao1" runat="server" />
                <asp:HiddenField ID="hfIdRegistro1" runat="server" />
                <asp:Button ID="btnTabelaDados1" runat="server" OnClick="btnTabelaDados1_Click" Style="display: none;" />
                <%-- Datatable Final - Não incluir nenhum componente entre Datatable iniciar e final --%>
            </div>

            <div class="row" id="divEditar" runat="server" style="background-color: #f4f4f4;">                

                <%-- Campos administrativos da O.S. --%>
                <div class="col-100" id="divCamposAdm" runat="server">
                    <%-- 1 --%>
                    <div class="col-50" style="padding: 0;">
                        <div class="col-40 Subtitulo" style="margin-left: 0; margin-top: 12px;">
                            <label for="txtNumOS" id="lbltxtNumOS">O.S.:</label>
                        </div>
                        <div class="col-60" style="text-align: left;">
                            <asp:TextBox ID="txtNumOS" runat="server" Width="100%" CssClass="caixa_texto_restrita" MaxLength="10" TabIndex="1" placeholder="Digite a ordem de serviço" OnTextChanged="ConteudoAlterado" />
                        </div>
                    </div>

                    <div class="col-50" style="padding: 0;">
                        <div class="col-40 tituloCampo">
                            <label for="txtDtaCriacao" id="lbltxtDtaCriacao">Data de emissão:</label>                            
                        </div>
                        <div class="col-60" style="text-align: left;">
                            <asp:TextBox ID="txtDtaCriacao" runat="server" Width="100%" CssClass="caixa_texto_restrita" MaxLength="500" onkeyup="formataData(this,event)" placeholder="Digite a data de emissão" OnTextChanged="ConteudoAlterado"></asp:TextBox>
                            <cc1:CalendarExtender ID="CalendarExtender1" runat="server" TargetControlID="txtDtaCriacao" Format="dd/MM/yyyy"></cc1:CalendarExtender>
                        </div>
                    </div>
                    <%-- 2 --%>
                    <div class="col-50" style="padding: 0;">
                        <div class="col-40 tituloCampo">
                            <label for="txtPeriodo" id="lbltxtPeriodo">Período:</label>
                        </div>
                        <div class="col-60" style="text-align: left;">
                            <asp:TextBox ID="txtPeriodo" runat="server" Width="100%" CssClass="caixa_texto_restrita" MaxLength="9" placeholder="Digite apenas o mês. EX: 'Setembro' " OnTextChanged="ConteudoAlterado"></asp:TextBox>
                        </div>
                    </div>

                    <div class="col-50" style="padding: 0;">
                        <div class="col-40 tituloCampo">
                            <label for="txtDscDocumento" id="lbltxtDscDocumento">Documento:</label>
                        </div>
                        <div class="col-60" style="text-align: left;">
                            <asp:TextBox ID="txtDscDocumento" runat="server" Width="100%" CssClass="caixa_texto_restrita" MaxLength="250" TabIndex="22" placeholder="Digite o documento" OnTextChanged="ConteudoAlterado"></asp:TextBox>
                        </div>
                    </div>

                    <%-- 3 --%>
                    <div class="col-50" style="padding: 0;">
                        <div class="col-40 tituloCampo">
                            <label for="ddlRespOS" id="lblddlRespOS">Responsável da O.S.:</label>
                        </div>
                        <div class="col-60" style="text-align: left;">
                            <asp:DropDownList ID="ddlRespOS" runat="server" CssClass="ComboBox" Width="100%" TabIndex="18" OnSelectedIndexChanged="ConteudoAlterado"
                                onkeypress="javascript:return handleEnter(this, event);" DataValueField="ID" DataTextField="DSC_NOME">
                            </asp:DropDownList>
                        </div>
                    </div>

                    <div class="col-50" style="padding: 0;">
                        <div class="col-40 tituloCampo">
                            <label for="ddlRespGER" id="lblddlRespGER">Responsável Geral:</label>
                        </div>
                        <div class="col-60" style="text-align: left;">
                            <asp:DropDownList ID="ddlRespGER" runat="server" CssClass="ComboBox" Width="100%" TabIndex="19" OnSelectedIndexChanged="ConteudoAlterado"
                                onkeypress="javascript:return handleEnter(this, event);" DataValueField="ID" DataTextField="DSC_NOME">
                            </asp:DropDownList>
                        </div>
                    </div>

                    <%-- 4 --%>
                    <div class="col-50" style="padding: 0;">
                        <div class="col-40 tituloCampo">
                            <label for="ddlProcedencia" id="lblddlProcedencia">Procedência:</label>
                        </div>
                        <div class="col-60" style="text-align: left;">
                            <asp:DropDownList ID="ddlProcedencia" runat="server" CssClass="ComboBox" Width="100%" TabIndex="23" OnSelectedIndexChanged="ConteudoAlterado"
                                onkeypress="javascript:return handleEnter(this, event);" DataValueField="ID" DataTextField="DSC_NOME">
                            </asp:DropDownList>
                        </div>
                    </div>

                    <div class="col-50" style="padding: 0;">
                        <div class="col-40 tituloCampo">
                            <label for="txtDscProcedencia" id="lbltxtDscProcedencia">Descrição da procedência:</label>
                        </div>
                        <div class="col-60" style="text-align: left;">
                            <asp:TextBox ID="txtDscProcedencia" runat="server" Width="100%" CssClass="caixa_texto_restrita" MaxLength="120" TabIndex="24" placeholder="Digite uma descrição para a procedência" OnTextChanged="ConteudoAlterado"></asp:TextBox>
                        </div>
                    </div>

                    <div id="divOsComplementar" runat="server" style="height: 140px; text-align: left;">
                        <div class="col-20 Subtitulo" style="margin-left: 0; margin-top: 30px; width: 235px;">O.S. Complementares:</div>
                        <div class="container-cartas">
                            <asp:Button ID="btnVoltarCarta" runat="server" Text="<" CssClass="nav-button antes"
                                Visible="false" OnClientClick="scrollCartas(-1); return false;" />

                            <div id="cartas-wrapper" class="cartas-wrapper">

                                <div class="carta adicionar">
                                    <asp:Button ID="btnAdicionarComplementar" class="botao-adicionar" runat="server" Text="+"
                                        AutoPostBack="true" CausesValidation="False" OnClick="btnModalComplementar_Click"></asp:Button>
                                </div>

                                <asp:Repeater ID="rpComplementar" runat="server">
                                    <ItemTemplate>
                                        <%-- ADICIONE A CLASSE "carta-container" NESTA DIV --%>
                                        <div class="carta-container" style="display: flex; flex-direction: column; align-items: center; justify-content: space-around;">

                                            <asp:ImageButton ID="btnExcluirComplementar" runat="server" OnCommand="btnCliqueComplementar_Command"
                                                CommandArgument='<%# string.Format("{0},{1}", Eval("ID"), Eval("NUM_OS_COMPLEMENTAR")) %>'
                                                Width="20px" Height="20px" src="../../../../Includes/Icones/ico_Excluir.png" CssClass="botao-excluir" />

                                            <asp:Button ID="btnCliqueComplementar" class="carta item" runat="server" OnCommand="btnCliqueComplementar_Command"
                                                CommandArgument='<%# string.Format("{0},{1}", Eval("ID"), Eval("NUM_OS_COMPLEMENTAR")) %>'
                                                Text='<%# Eval("NUM_OS_COMPLEMENTAR") %>'></asp:Button>
                                        </div>
                                    </ItemTemplate>
                                </asp:Repeater>

                            </div>

                            <asp:Button ID="btnAvancarCarta" runat="server" Text=">" CssClass="nav-button depois"
                                Visible="false" OnClientClick="scrollCartas(1); return false;" />
                        </div>
                    </div>

                </div>

                <%-- Campos de localização da O.S. --%>
                <div class="col-100" id="divLocalizacao" runat="server">
                    <div class="col-50" style="padding: 0;">
                        <div class="col-40 tituloCampo">Via Ou Cruzamento:</div>
                        <div class="col-60" style="text-align: left;">
                            <asp:DropDownList ID="ddlTpoLocal" runat="server" CssClass="ComboBox" Width="100%" AutoPostBack="true" OnSelectedIndexChanged="ddlTpoLocal_SelectedIndexChanged" TabIndex="3" onkeypress="javascript:return handleEnter(this, event);">
                                <asp:ListItem Value="-1">Selecione</asp:ListItem>
                                <asp:ListItem Value="0">Via</asp:ListItem>
                                <asp:ListItem Value="1">Cruzamento</asp:ListItem>
                            </asp:DropDownList>
                        </div>

                        <div class="col-40 tituloCampo">Nome do Logradouro:</div>
                        <div class="col-60" style="text-align: left;">
                            <asp:TextBox ID="txtNomLog1" runat="server" Width="100%" CssClass="caixa_texto_restrita" OnTextChanged="txtNomLog_TextChanged" MaxLength="300" TabIndex="4"
                                AutoPostBack="true" placeholder="Digite o Logradouro" onkeypress="javascript:return handleEnter(this, event);" onChange="mostrarLoading();"></asp:TextBox>
                            <cc1:AutoCompleteExtender ID="AutoCompleteExtender1" TargetControlID="txtNomLog1" runat="server"
                                ServiceMethod="GetCompletionLogradouro" UseContextKey="True" CompletionSetCount="20"
                                CompletionListCssClass="autocomplete_completionListElement"
                                CompletionListItemCssClass="autocomplete_listItem"
                                CompletionListHighlightedItemCssClass="autocomplete_highlightedListItem" />
                            <asp:TextBox ID="txtCodLog1" runat="server" Visible="false"></asp:TextBox>
                        </div>

                        <div class="row" id="divVia" runat="server">
                            <div class="col-40" style="text-align: left; font-weight: bold; padding-top: 30px;">Número do Logradouro (Início):</div>
                            <div class="col-50" style="text-align: left;">
                                <asp:TextBox ID="txtNumLogInicio" runat="server" Width="100%" CssClass="caixa_texto_restrita" MaxLength="5" TabIndex="5" placeholder="Nº" onkeyup="formataInteiro(this,event)"
                                    onkeypress="javascript:return handleEnter(this, event);" OnTextChanged="txtNumLogInicio_TextChanged" AutoPostBack="true" onChange="mostrarLoading();"></asp:TextBox>
                            </div>
                            <div class="col-40" style="text-align: left; font-weight: bold; padding-top: 30px;">Número do Logradouro (Fim):</div>
                            <div class="col-50" style="text-align: left;">
                                <asp:TextBox ID="txtNumLogFim" runat="server" Width="100%" CssClass="caixa_texto_restrita" MaxLength="5" TabIndex="6" placeholder="Nº" onkeyup="formataInteiro(this,event)" onkeypress="javascript:return handleEnter(this, event);" OnTextChanged="ConteudoAlterado"></asp:TextBox>
                            </div>
                            <asp:ImageButton ID="MsgInformativa1" runat='server' ImageUrl="~/Includes/Icones/ico_Info.png" 
                                ToolTip="Caso não tenha altura numérica final, preencher com o mesmo número da inicial." TabIndex="7" Style="margin-top: 10%" />
                        </div>

                        <div class="row" id="divCruzamento" runat="server">
                            <div class="col-40" style="text-align: left; font-weight: bold; padding-top: 30px;">Segundo Logradouro:</div>
                            <div class="col-60" style="text-align: left;">
                                <asp:TextBox ID="txtNomLog2" runat="server" Width="100%" CssClass="caixa_texto_restrita" OnTextChanged="txtNomLog_TextChanged" MaxLength="500"
                                    TabIndex="8" AutoPostBack="true" placeholder="Digite o 2º Logradouro" onkeypress="javascript:return handleEnter(this, event);" onChange="mostrarLoading();"></asp:TextBox>
                                <cc1:AutoCompleteExtender ID="AutoCompleteExtender2" TargetControlID="txtNomLog2" runat="server"
                                    ServiceMethod="GetCompletionLogradouro" UseContextKey="True" CompletionSetCount="20"
                                    CompletionListCssClass="autocomplete_completionListElement"
                                    CompletionListItemCssClass="autocomplete_listItem"
                                    CompletionListHighlightedItemCssClass="autocomplete_highlightedListItem" />
                                <asp:TextBox ID="txtCodLog2" runat="server" Visible="false"></asp:TextBox>
                            </div>
                        </div>

                        <div class="col-40" style="text-align: left; padding-top: 30px; font-weight: bold;">Bairro:</div>
                        <div class="col-60" style="text-align: left;">
                            <asp:DropDownList ID="ddlBairro" runat="server" CssClass="ComboBox" TabIndex="9" OnSelectedIndexChanged="ConteudoAlterado"
                                DataTextField="DSC" DataValueField="COD" Width="100%" onkeypress="javascript:return handleEnter(this, event);">
                            </asp:DropDownList>
                        </div>

                        <div class="col-40" style="text-align: left; font-weight: bold; padding-top: 30px;">Setor:</div>
                        <div class="col-60" style="text-align: left;">
                            <asp:TextBox ID="txtSetor" runat="server" CssClass="caixa_texto_restrita" Enabled="false" MaxLength="2" OnTextChanged="ConteudoAlterado"
                                Width="55px" onkeypress="javascript:return handleEnter(this, event);"></asp:TextBox>
                        </div>

                        <div id="divLatLong" runat="server">
                            <div class="col-40" style="text-align: left; font-weight: bold; padding-top: 30px;">Latitude:</div>
                            <div class="col-60">
                                <asp:TextBox ID="txtLatitude" runat="server" Width="50%" CssClass="caixa_texto_restrita" MaxLength="500" TabIndex="10" placeholder="Digite a Latitude" oninput="formataCoordenadas(this, event)" Text="-23,"></asp:TextBox>
                            </div>
                            <br />
                            <div class="col-40" style="text-align: left; font-weight: bold; padding-top: 30px;">Longitude:</div>
                            <div class="col-60">
                                <asp:TextBox ID="txtLongitude" runat="server" Width="50%" CssClass="caixa_texto_restrita" MaxLength="500" placeholder="Digite a Longitude" TabIndex="11" Text="-46," oninput="formataCoordenadas(this, event)"></asp:TextBox>
                            </div>
                        </div>
                    </div>

                    <div id="divMapa" class="col-50" runat="server" clientidmode="Static" style="padding: 0;">
                        <iframe src="https://sigamapa.santoandre.sp.gov.br/Restrito/indexRestrito_Localiza_Lat_Long.aspx?lat=<%= latitude %>&long=<%= longitude %>"
                            style="border: none; width: 100%; min-height: 400px; border-radius: 10px;"></iframe>
                    </div>

                    <div id="BotoesLocalizacao" class="col-100" style="text-align: center; padding-top: 0;">
                        <%-- Botão ver mapa --%>
                        <asp:Button ID="btnSwalMapa" runat="server" CssClass="botao" Text="Ver Mapa" Width="100px" Style="padding-top: 0;"
                            TabIndex="12" onkeypress="javascript:return handleEnter(this, event);" AccessKey="M" CausesValidation="False" OnClientClick="event.preventDefault(); swalMapa(document.getElementById('ContentPlaceHolder1_hdnTipo').value).then(result => 
                            {if (result.value == 'CliqueMapa'){document.getElementById('ContentPlaceHolder1_hdfSelecao').value = 
                            'LatLong';document.getElementById('ContentPlaceHolder1_btnVerCliqueMapa').click();
                            }else{document.getElementById('ContentPlaceHolder1_hdfSelecao').value = result.value;document.getElementById('ContentPlaceHolder1_btnVerMapa').click();}});" />

                        <%-- HiddenField para salvar resultado do swal --%>
                        <asp:HiddenField ID="hdfSelecao" runat="server"></asp:HiddenField>

                        <%-- Botão acionado após swal --%>
                        <asp:Button ID="btnVerMapa" runat="server" CssClass="DataGridOcultaID" CausesValidation="False" OnClick="btnMapa_Click" OnClientClick="mostrarLoading();" />

                        <%-- Botão para salvar e alterar localizacao --%>
                        <div class="col-100" style="text-align: center;">
                            <asp:Button ID="btnAcaoLocalizacao" runat="server" CssClass="botao" Text="Salvar" Visible="false"
                                CausesValidation="False" OnClick="btnAcaoLocalizacao_Click" onkeypress="javascript:return handleEnter(this, event);" OnClientClick="mostrarLoading();" />
                        </div>
                    </div>

                    <div id="localAdicional" class="col-100" style="padding: 0; border-top: 1px dashed lightgrey;">

                        <h2 style="text-align: center;">
                            <asp:Label CssClass="Subtitulo" ID="lblTituloLocomp" runat="server" Text="Complementar" Style="margin-left: 0;"></asp:Label>
                        </h2>

                        <div class="col-100" id="divLocalizaAdicional" style="padding: 0;">

                            <div class="col-50" style="padding: 0;">
                                <div class="col-40" style="text-align: left; font-weight: bold; padding-top: 30px;">Logradouros Complementares:</div>
                                <div class="col-60" style="text-align: center;">
                                    <asp:TextBox ID="txtNomLogAdicional" runat="server" Width="100%" CssClass="caixa_texto_restrita" OnTextChanged="txtNomLog_TextChanged" MaxLength="300" TabIndex="13"
                                        placeholder="Digite o Logradouro" onkeypress="javascript:return handleEnter(this, event);"></asp:TextBox>
                                    <cc1:AutoCompleteExtender ID="AutoCompleteExtender3" TargetControlID="txtNomLogAdicional" runat="server"
                                        ServiceMethod="GetCompletionLogradouro" UseContextKey="True" CompletionSetCount="20"
                                        CompletionListCssClass="autocomplete_completionListElement"
                                        CompletionListItemCssClass="autocomplete_listItem"
                                        CompletionListHighlightedItemCssClass="autocomplete_highlightedListItem" />
                                    <asp:TextBox ID="txtCodLogAdicional" runat="server" Visible="false"></asp:TextBox>
                                    <asp:Button ID="btnIncluirLogAdicional" runat="server" CssClass="botao" Text="Incluir" Style="margin-top: 6px;"
                                        OnClick="btnIncluirLogAdicional_Click" ToolTip="Incluir Logradouro" TabIndex="14" OnClientClick="mostrarLoading()" Width="20%" />
                                </div>

                                <div class="col-40" style="text-align: left; font-weight: bold; padding-top: 30px;">Logradouros registrados:</div>
                                <div class="col-60" style="text-align: left;">
                                    <asp:TextBox ID="txtTodosLogOS" CssClass="caixa_texto_restrita" runat="server" TextMode="MultiLine" Rows="5" Width="100%" Height="120px" onkeydown="return PermitirExclusao(event, 'logradouro');" />
                                    <asp:TextBox ID="txtTodosCodLogOS" runat="server" TextMode="MultiLine" Rows="5" class="DataGridOcultaID" />
                                </div>
                            </div>

                            <div class="col-50" style="padding: 0;">
                                <div class="col-40" style="text-align: center; font-weight: bold; padding-top: 30px;">Bairros Complementares:</div>
                                <div class="col-60" style="text-align: center;">
                                    <asp:DropDownList ID="ddlBairroAdicional" runat="server" CssClass="ComboBox" DataTextField="DSC" DataValueField="COD" Width="100%" TabIndex="15" onkeypress="javascript:return handleEnter(this, event);">
                                    </asp:DropDownList>
                                    <asp:TextBox ID="txtCodBairroAdicional" runat="server" Visible="false"></asp:TextBox>
                                    <asp:Button ID="btnIncluirBairro" runat="server" CssClass="botao" Text="Incluir" Style="margin-top: 6px;"
                                        OnClick="btnIncluirBairro_Click" ToolTip="Incluir Bairro" TabIndex="16" OnClientClick="mostrarLoading()" Width="20%" />
                                </div>

                                <div class="col-40" style="text-align: center; font-weight: bold; padding-top: 30px;">Bairros registrados:</div>
                                <div class="col-60" style="text-align: left;">
                                    <asp:TextBox ID="txtBairrosAdicional" CssClass="caixa_texto_restrita" runat="server" TextMode="MultiLine" Rows="5" Width="100%" Height="120px" onkeydown="return PermitirExclusao(event, 'bairro');" />
                                    <asp:TextBox ID="txtTodosCodBairros" runat="server" TextMode="MultiLine" Rows="5" class="DataGridOcultaID" />
                                </div>
                            </div>

                        </div>

                    </div>

                </div>

                <%-- Campos de descrição do serviço da O.S. --%>
                <div class="col-100" id="divDscServico" runat="server">

                    <div class="col-50" style="padding: 0;">
                        <div class="col-40 tituloCampo">
                            <label for="txtDtaInicioServ" id="lbltxtDtaInicioServ">Data de Início do Serviço:</label>
                        </div>
                        
                        <div class="col-60" style="text-align: left;">
                            <asp:TextBox ID="txtDtaInicioServ" runat="server" Width="100%" CssClass="caixa_texto_restrita" placeholder="Exemplo: 01/02/2023" MaxLength="500" TabIndex="31" onkeyup="formataData(this,event)" OnTextChanged="ConteudoAlterado"></asp:TextBox>
                            <cc1:CalendarExtender ID="CalendarExtender3" runat="server" TargetControlID="txtDtaInicioServ" Format="dd/MM/yyyy"></cc1:CalendarExtender>
                        </div>
                    </div>

                    <div class="col-50" style="padding: 0;">
                        <div class="col-40 tituloCampo">
                            <label for="txtHrInicioServ" id="lbltxtHrInicioServ">Hora de início do serviço:</label>
                        </div>
                        <div class="col-60" style="text-align: left;">
                            <asp:TextBox ID="txtHrInicioServ" runat="server" Width="100%" CssClass="caixa_texto_restrita" MaxLength="5" onkeypress="formataHora(this, event);" TabIndex="32" placeholder="Digite a hora de início. Ex.: 12:00" OnTextChanged="ConteudoAlterado"></asp:TextBox>
                        </div>
                    </div>

                    <div class="col-50" style="padding: 0;">
                        <div class="col-40 tituloCampo">
                            <label for="txtDtaTerminoServ" id="lbltxtDtaTerminoServ">Data de término do serviço:</label>
                        </div>
                        <div class="col-60" style="text-align: left;">
                            <asp:TextBox ID="txtDtaTerminoServ" runat="server" Width="100%" CssClass="caixa_texto_restrita" placeholder="Exemplo: 01/02/2023" MaxLength="500" TabIndex="33" onkeyup="formataData(this,event)" OnTextChanged="ConteudoAlterado"></asp:TextBox>
                            <cc1:CalendarExtender ID="CalendarExtender4" runat="server" TargetControlID="txtDtaTerminoServ" Format="dd/MM/yyyy"></cc1:CalendarExtender>
                        </div>
                    </div>

                    <div class="col-50" style="padding: 0;">
                        <div class="col-40 tituloCampo">
                            <label for="txtHrTerminoServ" id="lbltxtHrTerminoServ">Hora de término do serviço:</label>
                        </div>
                        <div class="col-60" style="text-align: left;">
                            <asp:TextBox ID="txtHrTerminoServ" runat="server" Width="100%" CssClass="caixa_texto_restrita" MaxLength="5" onkeypress="formataHora(this, event);" TabIndex="34" placeholder="Digite a hora de término. Ex.: 12:00" OnTextChanged="ConteudoAlterado"></asp:TextBox>
                        </div>
                    </div>
                    
                    <div class="col-20 tituloCampo">
                        <label for="ddlTpoServico" id="lblddlTpoServico">Tipo do Serviço:</label>
                    </div>
                    <div class="col-80" style="text-align: left;">
                        <asp:DropDownList ID="ddlTpoServico" runat="server" CssClass="ComboBox" Width="36%" TabIndex="20" onkeypress="javascript:return handleEnter(this, event);" OnSelectedIndexChanged="ConteudoAlterado">
                            <asp:ListItem Value="-1">Selecione</asp:ListItem>
                            <asp:ListItem Value="0">Implantação</asp:ListItem>
                            <asp:ListItem Value="1">Manutenção</asp:ListItem>
                            <asp:ListItem Value="2">Apagamento</asp:ListItem>
                            <asp:ListItem Value="3">Implantação e repintura</asp:ListItem>
                            <asp:ListItem Value="4">Repintura</asp:ListItem>
                        </asp:DropDownList>
                    </div>
                    
                    <div class="col-100" style="text-align: left; font-weight: bold; display:flex; flex-direction:row; justify-content:space-between;">
                        <label for="chkDscServico" id="lblchkDscServico">Descrição do Serviço:</label>

                        <input type="text" id="txtFiltroServico" onkeyup="filtrarServicos()" placeholder="Digite para filtrar as opções" class="caixa_texto_restrita" style="width:36%">
                    </div>
                    <div class="col-100" style="text-align: left;">
                        <asp:CheckBoxList ID="chkDscServico" OnSelectedIndexChanged="chkDscServico_SelectedIndexChanged"  runat="server" RepeatColumns="4" RepeatDirection="Vertical" TabIndex="21" CellPadding="10">
                        </asp:CheckBoxList>
                    </div>

                    <div class="col-50" style="padding: 0;">
                        <div class="col-40 tituloCampo">
                            <label for="ddlMOP_CTDA" id="lblddlMOP_CTDA">Mão de Obra:</label>
                        </div>
                        <div class="col-60" style="text-align: left;">
                            <asp:DropDownList ID="ddlMOP_CTDA" runat="server" CssClass="ComboBox" Width="100%" TabIndex="25" onkeypress="javascript:return handleEnter(this, event);">
                                <asp:ListItem Value="-1">Selecione</asp:ListItem>
                                <asp:ListItem Value="0">MOP</asp:ListItem>
                                <asp:ListItem Value="1">CTDA</asp:ListItem>
                            </asp:DropDownList>
                        </div>
                    </div>

                    <div class="col-50" style="padding: 0;">
                        <div class="col-40 tituloCampo">
                            <label for="ddlExecMOPCTDA" id="lblddlExecMOPCTDA">Execução MOP-CTDA:</label>
                        </div>
                        <div class="col-60" style="text-align: left;">
                            <asp:DropDownList ID="ddlExecMOPCTDA" runat="server" CssClass="ComboBox" Width="100%" TabIndex="26" OnSelectedIndexChanged="ConteudoAlterado"
                                onkeypress="javascript:return handleEnter(this, event);" DataValueField="ID" DataTextField="DSC_NOME">
                            </asp:DropDownList>
                        </div>
                    </div>

                    <div class="col-20 tituloCampo">
                        <label for="txtMedicaoMOP" id="lbltxtMedicaoMOP">Medição aferida pela MOP:</label>
                    </div>
                    <div class="col-80" style="text-align: left;">
                        <asp:TextBox ID="txtMedicaoMOP" runat="server" Width="36%" CssClass="caixa_texto_restrita" MaxLength="200" onkeyup="formataDouble(this,event);" TabIndex="27" placeholder="Digite a medição aferida pela MOP" OnTextChanged="ConteudoAlterado"></asp:TextBox>
                    </div>

                    <div id="divCTDA">
                        <div class="col-20 tituloCampo">
                            <label for="txtRefOSCTDA" id="lbltxtRefOSCTDA">Referência O.S CTDA:</label>
                        </div>
                        <div class="col-80" style="text-align: left;">
                            <asp:TextBox ID="txtRefOSCTDA" runat="server" Width="36%" CssClass="caixa_texto_restrita" MaxLength="120" TabIndex="28" placeholder="Digite a referência da ordem de serviço" OnTextChanged="ConteudoAlterado"></asp:TextBox>
                        </div>

                        <div class="col-20 tituloCampo">
                            <label for="txtMedicaoCTDA" id="lbltxtMedicaoCTDA">Medição aferida pela CTDA:</label>
                        </div>
                        <div class="col-80" style="text-align: left;">
                            <asp:TextBox ID="txtMedicaoCTDA" runat="server" Width="36%" CssClass="caixa_texto_restrita" MaxLength="200" onkeyup="formataDouble(this,event);" TabIndex="29" placeholder="Digite a medição aferida pela CTDA" OnTextChanged="ConteudoAlterado"></asp:TextBox>
                        </div>

                        <div class="col-100" style="text-align: left; font-weight: bold;">
                            <label for="chkExecutadoCTDA" id="lblchkExecutadoCTDA">Serviço executado por CTDA:</label>
                        </div>
                        <div class="col-100" style="text-align: left;">
                            <div id="chkExecutadoCTDAContainer" class="ctda-checklist"></div>
                            <asp:CheckBoxList ID="chkExecutadoCTDA" runat="server" RepeatColumns="4" RepeatDirection="Vertical" TabIndex="30" CellPadding="10" OnSelectedIndexChanged="ConteudoAlterado" Style="display:none;">
                            </asp:CheckBoxList>
                        </div>
                    </div>
                </div>

                <%-- Campos de materiais da O.S. --%>
                <div class="col-100" id="divMateriais" runat="server">

                    <div id="detailData" style="display: flex; gap: 16px; padding: 16px; background-color: #f4f5f7;">
                        <div class="column" id="repeater">
                            <asp:Repeater ID="rpMateriais" runat="server">
                                <ItemTemplate>
                                    <div class="card" onclick="toggleDescricao(this, event, '<%# Eval("DSC_SERVICO_OS") %>')">
                                        <div style="display: flex; align-items: center; justify-content: space-between;">
                                            <div style="display: flex; align-items: center; text-align: left; cursor: pointer;">
                                                <span><%# Eval("DSC_SERVICO_OS") %></span>
                                                <span class='badge-materiais <%# Convert.ToInt32(Eval("QTD_MATERIAIS")) == 0 ? "vazio" : "" %>'
                                                      title='<%# Convert.ToInt32(Eval("QTD_MATERIAIS")) == 0 ? "Nenhum material aplicado neste serviço" : Eval("QTD_MATERIAIS") + " material(is) aplicado(s) neste serviço" %>'>
                                                    <%# Eval("QTD_MATERIAIS") %>
                                                </span>
                                            </div>

                                            <span class="seta" style="font-size: 18px; margin-left: 10px; cursor: pointer;">+</span>
                                        </div>
                                    </div>
                                </ItemTemplate>
                            </asp:Repeater>
                            <div class="column" id="divLabelGridSoma" style="text-align: center;">
                                <asp:Label ID="lblSomaGrid" runat="server" CssClass="Subtitulo"></asp:Label>
                                <%--Datatable iniciar--%>
                                <table id="TabelaDados3" class="display DtaGrid DtaGridTable no-buttons" style="width: 100%;">
                                    <thead>
                                        <tr>
                                            <th>Quantidade de serviços</th>
                                            <th>Metros Lineares</th>
                                            <th>M² Preto</th>
                                            <th>M² Branco</th>
                                            <th>M² Azul</th>
                                            <th>M² Amarelo</th>
                                            <th>M² Vermelho</th>                                            
                                            <th>M² Verde</th>
                                            <th>Total de M²</th>
                                        </tr>
                                    </thead>
                                    <tbody>
                                        <asp:Repeater ID="rptSomaMateriais" runat="server">
                                            <ItemTemplate>
                                                <td><%# Eval("QTDE_SERVICO") %></td>
                                                <td><%# Eval("ML") %></td>
                                                <td><%# Eval("PRETO") %></td>
                                                <td><%# Eval("BRANCO") %></td>
                                                <td><%# Eval("AZUL") %></td>
                                                <td><%# Eval("AMARELO") %></td>
                                                <td><%# Eval("VERMELHO") %></td>
                                                <td><%# Eval("VERDE") %></td>
                                                <td><%# Eval("TOTAL") %></td>
                                                </tr>
                                            </ItemTemplate>
                                        </asp:Repeater>
                                    </tbody>
                                </table>
                            </div>

                        </div>
                    </div>
                </div>

                <%-- Botões --%>
                <div class="col-100" style="text-align: center;">
                    <asp:Button ID="btnConfirmar" runat="server" CssClass="botao" Text="Excluir" Width="100px" CausesValidation="False" Visible="false"
                        OnClientClick="event.preventDefault(); swalExclusao().then(function(result) { 
                        if (result.isConfirmed) { document.getElementById('ContentPlaceHolder1_txtConfirmacao').value = 'Sim'; document.getElementById('ContentPlaceHolder1_btnExcluir').click(); }
                        else {document.getElementById('ContentPlaceHolder1_txtConfirmacao').value = 'Nao'; document.getElementById('ContentPlaceHolder1_btnExcluir').click(); } }); return false;" />
                    <asp:Button ID="btnExcluir" runat="server" CssClass="DataGridOcultaID" usesValidation="False" OnClick="btnExcluir_Click" />
                    <asp:HiddenField ID="txtConfirmacao" runat="server"></asp:HiddenField>

                </div>
            </div>
    
            <%-- ---------------------- Itens adicionais ---------------------- --%>

            <%-- HiddenFields --%>
            <div class="DataGridOcultaID" id="Hiddens">
                <asp:TextBox ID="txtID" runat="server" CssClass="DataGridOcultaID"></asp:TextBox>
                <asp:HiddenField ID="hdnCamposInvalidos" runat="server" />
                <asp:HiddenField ID="hdnTipo" runat="server" />
                <asp:HiddenField ID="hdnTelaAtual" runat="server" />
                <asp:HiddenField ID="hdnServico" runat="server" />
                <asp:HiddenField ID="hdnExcluirItem" runat="server" />
                <asp:HiddenField ID="hdnIdComplementar" runat="server" />
                <asp:HiddenField ID="hdnContadorMudancas" runat="server" />
                <asp:HiddenField ID="hdnEmailUsuarioAtual" runat="server" />
                <asp:HiddenField ID="hdnModoEdicao" runat="server" />
                <asp:HiddenField ID="hdnIdOSPrincipal" runat="server" />
                <input type="hidden" id="hdnExecutadoCTDAState" name="hdnExecutadoCTDAState" value="[]" />
                <asp:Button ID="btnSalvarAoVoltar" runat="server" CssClass="DataGridOcultaID btnSalvarAoVoltar" usesValidation="False" CausesValidation="false" OnClick="btnSalvarAoVoltar_Click" OnClientClick="mostrarLoading();"/>
                <asp:Button ID="btnNaoSalvarAoVoltar" runat="server" CssClass="DataGridOcultaID btnNaoSalvarAoVoltar" usesValidation="False" CausesValidation="false" OnClick="btnNaoSalvarAoVoltar_Click" OnClientClick="mostrarLoading();"/>
            </div>

            <%-- --------------------------- Modais --------------------------- --%>
            <%-- Modal para digitar o número da O.S. complementar --%>
            <div class="modal" id="modalOsComp">
                <div class="modal-content">
                    <span class="modal-close" onclick="closeModal()">×</span>
                    <div class="modal-header">
                        <label style="font-size: 14px;">Nova O.S. complementar</label>
                    </div>
                    <div class="col-100" style="text-align: center; font-weight: bold;">
                        <div class="col-20 tituloCampo">
                            Nome complementar<br />
                            (A, B, C...):
                        </div>
                        <div class="col-75" style="text-align: left;">
                            <asp:TextBox ID="txtNumComplementar" runat="server" Width="300px" CssClass="caixa_texto_restrita" MaxLength="5" TabIndex="17" placeholder="Digite o nome complementar"></asp:TextBox>
                        </div>
                        <br />
                        <br />
                        <asp:Button ID="btnOsComp" runat="server" CssClass="botao" Text="Ok" Width="100px"
                            CausesValidation="False" onkeypress="javascript:return handleEnter(this, event);" OnClick="btnAdicionarComplementar_Click" />
                    </div>
                </div>
            </div>

            <%-- Modal para "Clique no mapa" --%>
            <div class="modal" id="modalMapa">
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

            <%-- Modal para manipular materiais --%>
            <div class="modal" id="modalMateriais">
                <div class="modal-content" style="position: absolute; top: 21px; margin-bottom: 30px; max-height: 95%; overflow: auto;">
                    <span class="modal-close" onclick="closeMateriais();">×</span>
                    <div class="modal-header" id="modalMateriaisHeader">
                        <label id="modalMateriaisMapa" style="font-size: 16px;">Registrar materiais</label>
                    </div>
                    <%-- Seletor de cor --%>
                    <div class="col-100" style="text-align: center; font-weight: bold;">
                        <div class="col-25" style="text-align: left; font-weight: bold; font-size: 14px; padding-top: 30px">Cor do material:</div>
                        <div class="col-75" style="text-align: left;">
                            <asp:DropDownList ID="ddlCor" runat="server" CssClass="ComboBox" Width="200px" onkeypress="javascript:return handleEnter(this, event);">
                                <asp:ListItem Value="-1">Selecione</asp:ListItem>
                                <asp:ListItem Value="Amarelo">Amarelo</asp:ListItem>
                                <asp:ListItem Value="Branco">Branco</asp:ListItem>
                                <asp:ListItem Value="Preto">Preto</asp:ListItem>
                                <asp:ListItem Value="Verde">Verde</asp:ListItem>
                                <asp:ListItem Value="Vermelho">Vermelho</asp:ListItem>
                                <asp:ListItem Value="Azul">Azul</asp:ListItem>
                                <%--<asp:ListItem Value="2">Laranja</asp:ListItem>--%>
                                <%--<asp:ListItem Value="7">Outros</asp:ListItem>--%>
                            </asp:DropDownList>
                        </div>
                    </div>
                    <%-- Cards --%>
                    <%--<div class="col-100 cards-container">--%>
                    <asp:Panel ID="pnlCalculo" runat="server" class="col-100 cards-container" DefaultButton="btnCalcular">

                        <%-- Tinta --%>
                        <div class="cardMaterial">
                            <h5 class="SubSubtitulo">Tinta</h5>
                            <div class="input-group">
                                <div class="input-item">
                                    <b>QTDE</b>
                                    <asp:TextBox CssClass="caixa_texto_baixa" ID="txtQtdTinta" runat="server" MaxLength="6"
                                        onkeypress="javascript:return handleEnter(this, event);" />
                                </div>
                                <div class="input-item">
                                    <b>ML</b>
                                    <asp:TextBox CssClass="caixa_texto_baixa" ID="txtMlTinta" runat="server" MaxLength="100" Width="250px" onkeyup="calculaM2(this,event);" />
                                </div>
                                <div class="input-item">
                                    <b>Largura</b>
                                    <asp:TextBox CssClass="caixa_texto_baixa" ID="txtLargTinta" runat="server" MaxLength="6" onkeyup="calculaM2(this,event);"
                                        onkeypress="javascript:return handleEnter(this, event);" />
                                </div>
                                <div class="input-item">
                                    <b>M²</b>
                                    <asp:TextBox CssClass="caixa_texto_baixa" ID="txtM2Tinta" runat="server" MaxLength="6" Enbled="false" ClientIDMode="Static"
                                        onkeypress="javascript:return handleEnter(this, event);" />
                                </div>
                            </div>
                        </div>
                        <%-- HotsSpray --%>
                        <div class="cardMaterial">
                            <h5 class="SubSubtitulo">Hot-Spray</h5>
                            <div class="input-group">
                                <div class="input-item">
                                    <b>QTDE</b>
                                    <asp:TextBox CssClass="caixa_texto_baixa" ID="txtQtdSpray" runat="server" MaxLength="6"
                                        onkeyup="formataDouble(this,event);" onkeypress="javascript:return handleEnter(this, event);" />
                                </div>
                                <div class="input-item">
                                    <b>ML</b>
                                    <asp:TextBox CssClass="caixa_texto_baixa" ID="txtMlSpray" runat="server" MaxLength="6"
                                        onkeyup="calculaM2(this,event);" onkeypress="javascript:return handleEnter(this, event);" />
                                </div>
                                <div class="input-item">
                                    <b>Largura</b>
                                    <asp:TextBox CssClass="caixa_texto_baixa" ID="txtLargSpray" runat="server" MaxLength="6"
                                        onkeyup="calculaM2(this,event);" onkeypress="javascript:return handleEnter(this, event);" />
                                </div>
                                <div class="input-item">
                                    <b>M²</b>
                                    <asp:TextBox CssClass="caixa_texto_baixa" ID="txtM2Spray" runat="server" MaxLength="6"
                                        ReadOnly="true" onkeypress="javascript:return handleEnter(this, event);" />
                                </div>
                            </div>
                        </div>
                        <%-- Extrudado --%>
                        <div class="cardMaterial">
                            <h5 class="SubSubtitulo">Extrudado</h5>
                            <div class="input-group">
                                <div class="input-item">
                                    <b>QTDE</b>
                                    <asp:TextBox CssClass="caixa_texto_baixa" ID="txtQtdExtrudado" runat="server" MaxLength="6"
                                        onkeyup="formataDouble(this,event);" onkeypress="javascript:return handleEnter(this, event);" />
                                </div>
                                <div class="input-item">
                                    <b>ML</b>
                                    <asp:TextBox CssClass="caixa_texto_baixa" ID="txtMlExtrudado" runat="server" MaxLength="6"
                                        onkeyup="calculaM2(this,event);" onkeypress="javascript:return handleEnter(this, event);" />
                                </div>
                                <div class="input-item">
                                    <b>Largura</b>
                                    <asp:TextBox CssClass="caixa_texto_baixa" ID="txtLargExtrudado" runat="server" MaxLength="6"
                                        onkeyup="calculaM2(this,event);" onkeypress="javascript:return handleEnter(this, event);" />
                                </div>
                                <div class="input-item">
                                    <b>M²</b>
                                    <asp:TextBox CssClass="caixa_texto_baixa" ID="txtM2Extrudado" runat="server" MaxLength="6"
                                        ReadOnly="true" onkeypress="javascript:return handleEnter(this, event);" />
                                </div>
                            </div>
                        </div>
                        <%-- Laminado --%>
                        <div class="cardMaterial">
                            <h5 class="SubSubtitulo">Laminado</h5>
                            <div class="input-group">
                                <div class="input-item">
                                    <b>QTDE</b>
                                    <asp:TextBox CssClass="caixa_texto_baixa" ID="txtQtdLaminado" runat="server" MaxLength="6"
                                        onkeyup="formataDouble(this,event);" onkeypress="javascript:return handleEnter(this, event);" />
                                </div>
                                <div class="input-item">
                                    <b>ML</b>
                                    <asp:TextBox CssClass="caixa_texto_baixa" ID="txtMlLaminado" runat="server" MaxLength="6"
                                        onkeyup="calculaM2(this,event);" onkeypress="javascript:return handleEnter(this, event);" />
                                </div>
                                <div class="input-item">
                                    <b>Largura</b>
                                    <asp:TextBox CssClass="caixa_texto_baixa" ID="txtLargLaminado" runat="server" MaxLength="6"
                                        onkeyup="calculaM2(this,event);" onkeypress="javascript:return handleEnter(this, event);" />
                                </div>
                                <div class="input-item">
                                    <b>M²</b>
                                    <asp:TextBox CssClass="caixa_texto_baixa" ID="txtM2Laminado" runat="server" MaxLength="6"
                                        ReadOnly="true" onkeypress="javascript:return handleEnter(this, event);" />
                                </div>
                            </div>
                        </div>
                        <%-- Geral --%>
                        <div class="cardMaterial">
                            <h5 class="SubSubtitulo">Geral</h5>
                            <div class="input-group">
                                <div class="input-item">
                                    <b>QTDE</b>
                                    <asp:TextBox CssClass="caixa_texto_baixa" ID="txtQtdGeral" runat="server" MaxLength="6"
                                        onkeyup="formataDouble(this,event);" onkeypress="javascript:return handleEnter(this, event);" />
                                </div>
                                <div class="input-item">
                                    <b>ML</b>
                                    <asp:TextBox CssClass="caixa_texto_baixa" ID="txtMlGeral" runat="server" MaxLength="6"
                                        onkeyup="calculaM2(this,event);" onkeypress="javascript:return handleEnter(this, event);" />
                                </div>
                                <div class="input-item">
                                    <b>Largura</b>
                                    <asp:TextBox CssClass="caixa_texto_baixa" ID="txtLargGeral" runat="server" MaxLength="6"
                                        onkeyup="calculaM2(this,event);" onkeypress="javascript:return handleEnter(this, event);" />
                                </div>
                                <div class="input-item">
                                    <b>M²</b>
                                    <asp:TextBox CssClass="caixa_texto_baixa" ID="txtM2Geral" runat="server" MaxLength="6"
                                        ReadOnly="true" onkeypress="javascript:return handleEnter(this, event);" />
                                </div>
                            </div>
                        </div>
                        <%-- Complementar --%>
                        <div class="cardMaterial">
                            <h5 class="SubSubtitulo">Complementar</h5>
                            <div class="input-group">
                                <div class="input-item">
                                    <b>ML</b>
                                    <asp:TextBox CssClass="caixa_texto_baixa" ID="txtMlComplementar" runat="server" MaxLength="6"
                                        onkeyup="calculaM2(this,event);" onkeypress="javascript:return handleEnter(this, event);" />
                                </div>
                                <div class="input-item">
                                    <b>Largura</b>
                                    <asp:TextBox CssClass="caixa_texto_baixa" ID="txtLargComplementar" runat="server" MaxLength="6"
                                        onkeyup="calculaM2(this,event);" onkeypress="javascript:return handleEnter(this, event);" />
                                </div>
                                <div class="input-item">
                                    <b>M2</b>
                                    <asp:TextBox CssClass="caixa_texto_baixa" ID="txtM2Complementar" runat="server" MaxLength="6"
                                        ReadOnly="true" onkeypress="javascript:return handleEnter(this, event);" />
                                </div>
                            </div>
                        </div>

                        <asp:Button ID="btnCalcular" runat="server" Text="Calcular" OnClick="btnCalcular_Click" Style="display: none;" />

                    </asp:Panel>
                    <%--</div>--%>
                    <%-- Botão --%>
                    <div class="col-100" style="text-align: center;">
                        <asp:Button ID="btnInserirMateriais" runat="server" CssClass="botao" Text="Inserir" OnClientClick="mostrarLoading();" OnClick="btnInserirMateriais_Click" />
                        <asp:Button ID="btnCarregarMateriais" runat="server" Style="display: none;" OnClick="btnCarregarMateriais_Click" OnClientClick="mostrarLoading();"/>
                    </div>
                    <%-- Grid --%>
                    <div class="col-100" style="text-align: right; font-weight: normal;" id="divGridMateriais" runat="server">

                        <%--Datatable iniciar--%>
                        <table id="TabelaDados2" class="display DtaGrid DtaGridTable no-buttons" data-hf-acao="<%= hfAcao2.ClientID %>" data-hf-id="<%= hfIdRegistro2.ClientID %>" data-botao="<%= btnTabelaDados2.ClientID %>" style="width: 100%;">
                            <thead>
                                <tr>
                                    <th class="no-sort coluna-icone"></th>
                                    <!-- Editar -->
                                    <th class="no-sort coluna-icone"></th>
                                    <!-- Excluir -->
                                    <th>Cor</th>
                                    <th>Sinalização</th>
                                    <th>Tipo do Material</th>
                                    <th>QTD Serviços</th>
                                    <th>ML</th>
                                    <th>Largura</th>
                                    <th>M²</th>
                                </tr>
                            </thead>
                            <tbody>
                                <asp:Repeater ID="rptTabelaDados2" runat="server">
                                    <ItemTemplate>
                                        <tr data-id='<%# Eval("ID") %>'>
                                            <td>
                                                <img src="../../../../Includes/Icones/ico_Editar.png" class="action-icon" data-action="editar" title="Editar" style="cursor: pointer;" />
                                            </td>
                                            <td>
                                                <img src="../../../../Includes/Icones/ico_Excluir.png" class="action-icon" data-action="excluir" title="Excluir" style="cursor: pointer;" />
                                            </td>
                                            <td><%# Eval("NOM_COR") %></td>
                                            <td><%# Eval("TPO_SINALIZACAO") %></td>
                                            <td><%# Eval("TPO_MATERIAL") %></td>
                                            <td><%# Eval("NUM_QTD_SERVICO") %></td>
                                            <td><%# Eval("NUM_ML_SERVICO") %></td>
                                            <td><%# Eval("NUM_LARGURA_SERVICO") %></td>
                                            <td><%# Eval("NUM_M2_MATERIAL") %></td>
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
                </div>
            </div>
            <asp:Button ID="btnAtualizarSomaHidden" runat="server" 
            OnClick="btnAtualizarSomaHidden_Click"
            style="display:none;" />

            <%-- -------------------------- Scripts --------------------------- --%>

            <%-- Ouvinte para "clique no mapa" --%>
            <script type="text/javascript">
                // Ouvinte de mensagens (adicionado apenas uma vez)
                window.addEventListener("message", function (event) {
                    // Verifica se os dados enviados contêm lat e lon
                    if (event.data && event.data.lat && event.data.lon) {
                        document.getElementById('<%= txtLatitude.ClientID %>').value = event.data.lat;
                        document.getElementById('<%= txtLongitude.ClientID %>').value = event.data.lon;
                    }
                }, false);
            </script>

            <%-- openMateriais e closeMateriais--%>
            <script type="text/javascript">
                function openModalMateriais() {
                    document.getElementById('modalMateriais').style.display = 'flex';
                    document.body.classList.add('no-scroll');
                }

                function closeMateriais() {
                    document.getElementById('<%= btnAtualizarSomaHidden.ClientID %>').click();
                    document.getElementById('modalMateriais').style.display = 'none';
                    document.body.classList.remove('no-scroll');
                }

            </script>

            <%-- toggleDescricao --%>
            <script>
                function toggleDescricao(card, event, servico) {
                    document.getElementById('<%= hdnServico.ClientID %>').value = servico;
                    document.getElementById('<%= btnCarregarMateriais.ClientID %>').click();
                    return null;
                }

            </script>

            <%-- calculaM2 --%>
            <script>
                function calculaM2(campo, event) {
                    function evaluarExpressao(expressao) {
                        try {
                            if (!expressao) return 0; // Previne erro se estiver vazio
                
                            let expr = expressao.replace(/,/g, '.');

                            // Validação de segurança básica
                            if (/[^0-9\+\-\*\/\(\)\.\s]/.test(expr)) {
                                console.error("Caracteres inválidos na expressão.");
                                return 0;
                            }

                            return new Function('return ' + expr)();
                        } catch (e) {
                            console.error("Erro ao avaliar a expressão:", e);
                            return 0;
                        }
                    }

                    let id = campo.id;
                    
                    // e passamos o .value do elemento
                    if (id.includes("Tinta")) {
                        let ML = evaluarExpressao(document.getElementById('<%= txtMlTinta.ClientID %>').value);
                        let Larg = evaluarExpressao(document.getElementById('<%= txtLargTinta.ClientID %>').value);
                        document.getElementById('<%= txtM2Tinta.ClientID %>').value = (ML * Larg).toFixed(2).replace('.', ',');
                    } 
                    else if (id.includes("Spray")) {
                        let ML = evaluarExpressao(document.getElementById('<%= txtMlSpray.ClientID %>').value);
                        let Larg = evaluarExpressao(document.getElementById('<%= txtLargSpray.ClientID %>').value);
                        document.getElementById('<%= txtM2Spray.ClientID %>').value = (ML * Larg).toFixed(2).replace('.', ',');
                    } 
                    else if (id.includes("Extrudado")) {
                        let ML = evaluarExpressao(document.getElementById('<%= txtMlExtrudado.ClientID %>').value);
                        let Larg = evaluarExpressao(document.getElementById('<%= txtLargExtrudado.ClientID %>').value);
                        document.getElementById('<%= txtM2Extrudado.ClientID %>').value = (ML * Larg).toFixed(2).replace('.', ',');
                    } 
                    else if (id.includes("Laminado")) {
                        let ML = evaluarExpressao(document.getElementById('<%= txtMlLaminado.ClientID %>').value);
                        let Larg = evaluarExpressao(document.getElementById('<%= txtLargLaminado.ClientID %>').value);
                        document.getElementById('<%= txtM2Laminado.ClientID %>').value = (ML * Larg).toFixed(2).replace('.', ',');
                    } 
                    else if (id.includes("Geral")) {
                        let ML = evaluarExpressao(document.getElementById('<%= txtMlGeral.ClientID %>').value);
                        let Larg = evaluarExpressao(document.getElementById('<%= txtLargGeral.ClientID %>').value);
                        document.getElementById('<%= txtM2Geral.ClientID %>').value = (ML * Larg).toFixed(2).replace('.', ',');
                    } 
                    else if (id.includes("Complementar")) {
                        let ML = evaluarExpressao(document.getElementById('<%= txtMlComplementar.ClientID %>').value);
                        let Larg = evaluarExpressao(document.getElementById('<%= txtLargComplementar.ClientID %>').value);
                        document.getElementById('<%= txtM2Complementar.ClientID %>').value = (ML * Larg).toFixed(2).replace('.', ',');
                    }
                }
            </script>

            <%-- Funcionamento da navegação das cartas --%>
            <script type="text/javascript">
                const wrapper = document.getElementById('cartas-wrapper');
                const btnVoltar = document.querySelector('.nav-button.antes');
                const btnAvancar = document.querySelector('.nav-button.depois');

                // Função chamada pelos botões
                function scrollCartas(direction) {
                    if (!wrapper) return;

                    // Calcula o quanto rolar (largura de uma carta + espaço)
                    const scrollAmount = 110; // 80px da carta + 10px de gap
                    wrapper.scrollLeft += scrollAmount * direction;
                }

                // Função para verificar se os botões devem ser exibidos
                function checkNavButtons() {
                    if (!wrapper || !btnVoltar || !btnAvancar) return;

                    // Mostra/esconde o botão de voltar
                    // Se a rolagem for maior que 0, mostra o botão
                    btnVoltar.style.display = wrapper.scrollLeft > 0 ? 'block' : 'none';

                    // Mostra/esconde o botão de avançar
                    // Se o final da rolagem foi atingido, esconde o botão
                    const maxScrollLeft = wrapper.scrollWidth - wrapper.clientWidth;
                    btnAvancar.style.display = wrapper.scrollLeft >= maxScrollLeft ? 'none' : 'block';
                }

                // Adiciona um listener ao evento de rolagem do wrapper
                if (wrapper) {
                    wrapper.addEventListener('scroll', checkNavButtons);
                }

                // Roda a verificação uma vez quando a página carrega
                // Usamos um pequeno delay para garantir que o repeater já foi renderizado
                window.addEventListener('load', () => {
                    setTimeout(checkNavButtons, 200);
                });

            </script>

            <%-- Funcionamento da exclusão de logradouros e bairros adicionais --%>
            <script>
                // Função para excluir o último item
                function PermitirExclusao(event, tipo) {
                    var campo;
                    var texto;
                    var campoCod;
                    var textoCod;

                    if (tipo == 'logradouro') {
                        campo = document.getElementById('<%= txtTodosLogOS.ClientID %>');
                        texto = campo.value.trim();

                        campoCod = document.getElementById('<%= txtTodosCodLogOS.ClientID %>');
                        textoCod = campoCod.value.trim();
                    } else if (tipo == 'bairro') {
                        campo = document.getElementById('<%= txtBairrosAdicional.ClientID %>');
                        texto = campo.value.trim();

                        campoCod = document.getElementById('<%= txtTodosCodBairros.ClientID %>');
                        textoCod = campoCod.value.trim();
                    }
                    // Quando pressionar Delete ou Backspace
                    if (event.key === "Backspace" || event.key === "Delete") {
                        if (texto.length > 0) {
                            var itens = texto.split('; '); // Agora separa pelo "; " corretamente
                            if (itens.length > 1) {
                                itens.pop(); // Remove apenas o último bairro
                                campo.value = itens.join('; ');
                            } else {
                                campo.value = ''; // Se tiver só um, limpa tudo
                            }
                        }

                        if (textoCod.length > 0) {
                            var itens = textoCod.split('; '); // Agora separa pelo "; " corretamente
                            if (itens.length > 1) {
                                itens.pop(); // Remove apenas o último bairro
                                campoCod.value = itens.join('; ');
                            } else {
                                campoCod.value = ''; // Se tiver só um, limpa tudo
                            }
                        }
                        event.preventDefault(); // Evita apagar letra por letra
                        return false;
                    }
                    return false;
                }
            </script>

            <script>

                
            <%-- Funções de validação --%>

                function swalConfirm() {
                    Swal.fire({
                      title: "Tem certeza que deseja excluir o registro? ",
                      showDenyButton: true,
                      confirmButtonText: 'Sim',
                      denyButtonText: 'Cancelar'
                    }).then((result) => {
                        if (result.isConfirmed) {
                            var botao = document.getElementById('<%= btnExcluirOS.ClientID %>');
                                botao.click();
                        }
                    });
                }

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

                function conteudoAlterado() {
                    var hdn = document.getElementById('<%= hdnContadorMudancas.ClientID %>');
                    if (!hdn) return;

                    var contagem = hdn.value === "" ? 0 : parseInt(hdn.value, 10);
                    var contagemFinal = contagem + 1;
                    hdn.value = contagemFinal.toString();
                }

                function obterEstadoExecutadoCTDA() {
                    var hidden = document.getElementById('hdnExecutadoCTDAState');
                    if (!hidden || !hidden.value) return [];

                    try {
                        var estado = JSON.parse(hidden.value);
                        return Array.isArray(estado) ? estado : [];
                    } catch (e) {
                        console.warn('Estado do CTDA inválido:', e);
                        return [];
                    }
                }

                function salvarEstadoExecutadoCTDA(estado) {
                    var hidden = document.getElementById('hdnExecutadoCTDAState');
                    if (!hidden) return;
                    hidden.value = JSON.stringify(estado || []);
                }

                function obterTextoServico(chk) {
                    if (!chk) return '';

                    var label = document.querySelector('label[for="' + chk.id + '"]');
                    if (label) return label.innerText.trim();

                    if (chk.parentElement) return chk.parentElement.innerText.trim();

                    return '';
                }

                function obterServicosSelecionadosOrigem(container) {
                    if (!container) return [];

                    var checkboxes = container.querySelectorAll('input[type="checkbox"]:checked');
                    var selecionados = [];

                    checkboxes.forEach(function (chk) {
                        selecionados.push({
                            value: chk.value,
                            text: obterTextoServico(chk)
                        });
                    });

                    return selecionados;
                }

                function renderizarExecutadoCTDA() {
                    var destino = document.getElementById('chkExecutadoCTDAContainer');
                    if (!destino) return;

                    var estado = obterEstadoExecutadoCTDA();
                    destino.innerHTML = '';

                    estado.forEach(function (item, index) {
                        var wrapper = document.createElement('div');
                        wrapper.className = 'ctda-checklist-item';
                        wrapper.setAttribute('data-value', item.value || '');

                        var checkboxId = 'chkExecutadoCTDACliente_' + index;
                        wrapper.innerHTML =
                            '<label for="' + checkboxId + '">' +
                                '<input type="checkbox" id="' + checkboxId + '" ' + ((item.checked || item.Checked) ? 'checked' : '') + ' />' +
                                '<span></span>' +
                            '</label>';

                        wrapper.querySelector('span').innerText = item.text || item.Text || '';

                        var input = wrapper.querySelector('input[type="checkbox"]');
                        input.addEventListener('change', function () {
                            var estadoAtual = obterEstadoExecutadoCTDA();
                            var atual = estadoAtual.find(function (x) {
                                return (x.value || x.Value) == (item.value || item.Value)
                                    && (x.text || x.Text) == (item.text || item.Text);
                            });

                            if (atual) {
                                atual.checked = input.checked;
                                delete atual.Checked;
                                salvarEstadoExecutadoCTDA(estadoAtual);
                                conteudoAlterado();
                            }
                        });

                        destino.appendChild(wrapper);
                    });
                }

                function sincronizarExecutadoCTDAComOrigem() {
                    var container = document.getElementById('<%= chkDscServico.ClientID %>');
                    if (!container) return;

                    var origemSelecionados = obterServicosSelecionadosOrigem(container);
                    var estadoAtual = obterEstadoExecutadoCTDA();

                    var novoEstado = origemSelecionados.map(function (servico) {
                        var existente = estadoAtual.find(function (item) {
                            return (item.value || item.Value) == servico.value;
                        });

                        if (existente) {
                            return {
                                value: servico.value,
                                text: servico.text,
                                checked: typeof existente.checked === 'boolean'
                                    ? existente.checked
                                    : !!existente.Checked
                            };
                        }

                        return {
                            value: servico.value,
                            text: servico.text,
                            checked: true
                        };
                    });

                    salvarEstadoExecutadoCTDA(novoEstado);
                    renderizarExecutadoCTDA();
                }

                function inicializarServicosCTDA() {
                    var container = document.getElementById('<%= chkDscServico.ClientID %>');
                    var ddlMOP_CTDA = document.getElementById('<%= ddlMOP_CTDA.ClientID %>');
                    var divCTDA = document.getElementById('divCTDA');
                    var txtMedicao = document.getElementById('<%= txtMedicaoMOP.ClientID %>');
                    var lbltxtMedicao = document.getElementById('lbltxtMedicaoMOP');
                    var hiddenState = document.getElementById('hdnExecutadoCTDAState');

                    if (!container || !ddlMOP_CTDA || !divCTDA || !txtMedicao || !lbltxtMedicao || !hiddenState) {
                        return;
                    }

                    if (typeof window.__estadoExecutadoCTDAInicial === 'string' && hiddenState.value === '[]') {
                        hiddenState.value = window.__estadoExecutadoCTDAInicial || '[]';
                    }

                    if (!container.dataset.ctdaOrigemBind) {
                        container.addEventListener('change', function (e) {
                            if (!e.target.matches('input[type="checkbox"]')) return;

                            conteudoAlterado();
                            sincronizarExecutadoCTDAComOrigem();
                        });

                        container.dataset.ctdaOrigemBind = '1';
                    }

                    if (!ddlMOP_CTDA.dataset.ctdaBind) {
                        ddlMOP_CTDA.addEventListener('change', function () {
                            conteudoAlterado();

                            if (this.value === '1') {
                                lbltxtMedicao.style.color = 'black';
                                lbltxtMedicao.innerText = lbltxtMedicao.innerText.replace('*', '').trim();
                                divCTDA.style.display = 'block';
                                txtMedicao.value = '';

                                sincronizarExecutadoCTDAComOrigem();
                            } else {
                                if (txtMedicao.value.length === 0) {
                                    divCTDA.style.display = 'none';
                                    lbltxtMedicao.style.color = 'red';

                                    if (!lbltxtMedicao.innerText.includes('*')) {
                                        lbltxtMedicao.innerText += ' *';
                                    }
                                }
                            }
                        });

                        ddlMOP_CTDA.dataset.ctdaBind = '1';
                    }

                    sincronizarExecutadoCTDAComOrigem();

                    if (ddlMOP_CTDA.value === '1') {
                        divCTDA.style.display = 'block';
                        renderizarExecutadoCTDA();
                    } else {
                        divCTDA.style.display = 'none';
                    }
                }

                Sys.Application.add_load(function () {
                    inicializarServicosCTDA();
                });
                
                
            <%-- Confirmar botão voltar --%>

                function swalVoltar() {
                    return Swal.fire({
                        title: 'Tem Certeza?',
                        text: 'Deseja salvar as alterações antes de sair?',
                        icon: 'warning',
                        showDenyButton: true,
                        confirmButtonColor: '#48a638',
                        denyButtonColor: '#d33',
                        confirmButtonText: 'Sim',
                        denyButtonText: 'Descartar mudanças'
                    }).then((result) => {
                        if (result.isConfirmed) {
                            const botao = document.getElementById("ContentPlaceHolder1_btnSalvarAoVoltar");
                            botao.click();                            
                        } else if (result.isDenied) {
                            const botao = document.getElementById("ContentPlaceHolder1_btnNaoSalvarAoVoltar");
                            botao.click();
                        }
                    });
                };
            </script>

            <%-- Abrir modal de O.S. complementar --%>
            <script>
                function openModalComplementar() {
                    document.getElementById("modalOsComp").style.display = "flex";
                    document.body.classList.add('no-scroll');
                }

                function closeModalComplementar() {
                    document.getElementById("modalOsComp").style.display = "none";
                    document.body.classList.remove('no-scroll');
                }
            </script>

            <%-- Campo de pesquisa de descrição --%>
            <script type="text/javascript">
                function filtrarServicos() {
                    // 1. Pega o valor digitado e normaliza (remove acentos e coloca em minúsculo)
                    var input = document.getElementById("txtFiltroServico");
                    var filtro = input.value.normalize("NFD").replace(/[\u0300-\u036f]/g, "").toLowerCase();

                    // 2. Pega a tabela gerada pelo ASP.NET usando o ClientID
                    var tabela = document.getElementById("<%= chkDscServico.ClientID %>");
        
                    // Se a tabela não existir (lista vazia), para a execução
                    if (!tabela) return;

                    // 3. Pega todas as linhas (tr) ou células dependendo do layout
                    // O CheckBoxList geralmente cria uma Tabela. Vamos buscar as linhas ou as células diretas.
                    var itens = tabela.getElementsByTagName("td"); 

                    // 4. Loop por todos os itens
                    for (var i = 0; i < itens.length; i++) {
                        var celula = itens[i];
            
                        // Procura o Label dentro da célula (onde está o texto)
                        var label = celula.getElementsByTagName("label")[0];

                        if (label) {
                            // Pega o texto do label, remove acentos e converte para minúsculo
                            var texto = (label.textContent || label.innerText)
                                        .normalize("NFD").replace(/[\u0300-\u036f]/g, "").toLowerCase();

                            // Verifica se o texto contém o filtro
                            if (texto.indexOf(filtro) > -1) {
                                celula.style.display = ""; // Mostra
                            } else {
                                celula.style.display = "none"; // Esconde
                            }
                        }
                    }
                }
            </script>

            <%-- Heartbeat --%>
            <script>
                var intervaloHeartbeat;
    
                var idRegistroAtual = "<%= txtID.Text %>"; 
                var emailUsuarioAtual = '<%= hdnEmailUsuarioAtual.Value %>'; 
    
                $(document).ready(function () {
                    // Verifica se o ID é válido antes de iniciar
                    if ($('#<%= hdnModoEdicao.ClientID %>').val() == "1" && idRegistroAtual !== "") {
                        iniciarHeartbeat();
                    }
                });

                function iniciarHeartbeat() {
                    // Renova a cada 4 minutos
                    intervaloHeartbeat = setInterval(enviarHeartbeat, 240000);
                }

                function enviarHeartbeat() {    
                    if (idRegistroAtual = ! "") {
                        PageMethods.RenovarHeartbeat(parseInt(idRegistroAtual), emailUsuarioAtual, onHeartbeatSuccess, onHeartbeatError);
                    }
                }

                // Esta função é chamada automaticamente quando o servidor responde
                function onHeartbeatSuccess(resultado) {
                    if (resultado === true) {
                        console.log("Lock renovado com sucesso: " + new Date().toTimeString());
                    } else {
                        console.log("O servidor retornou FALSE (perdeu o lock).");
                        tratarPerdaDeLock();
                    }
                }

                // Esta função é chamada se houver erro de rede ou exceção no servidor
                function onHeartbeatError(error) {
                    tratarPerdaDeLock(); 
                }

                function tratarPerdaDeLock() {
                    clearInterval(intervaloHeartbeat); 
                    Swal.fire('Atenção!', 'Seu tempo de edição expirou ou outro usuário assumiu o registro. As alterações não serão salvas.', 'warning');
                }

                function swalPadrao(titulo, texto, tipo = 'info', botao = 'OK') {
                    return Swal.fire({
                        title: titulo,
                        text: texto,
                        icon: tipo,
                        confirmButtonText: botao,
                        confirmButtonColor: '#48a638'
                    });
                }
            </script>
            <%-- -------------------------------------------------------------- --%>

        </div>

        <div style="display:flex; justify-content: flex-end;">
            <asp:Button ID="btnSalvar" runat="server" Text="Salvar" CausesValidation="false" CommandArgument="hdnTelaAtual.Value"  CssClass="btnSalvar" OnClick="btnSalvar_Click" OnClientClick="mostrarLoading();" />
        </div>

    </form>
</asp:Content>
