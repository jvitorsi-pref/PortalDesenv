<%@ Page Title="" Language="C#" MasterPageFile="~/AreaRestrita/Portal.Master" AutoEventWireup="true" CodeBehind="SolicitacoesEndDigital.aspx.cs" Inherits="WebInterface.AreaRestrita.PlanejUrbano.EndDigital.SolicitacoesEndDigital" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>
<%@ Register Assembly="CKEditor.NET" Namespace="CKEditor.NET" TagPrefix="CKEditor" %>
<%@ Register Src="~/AreaRestrita/Controles/BotaoSair.ascx" TagName="BotaoSair" TagPrefix="uc" %>
<%@ Register Src="~/AreaRestrita/Controles/BotaoVoltar.ascx" TagName="BotaoVoltar" TagPrefix="uc" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <style>
        .no-scroll {
            overflow: hidden;
        }

        #divRepeaterRespostas {
            display: flex;
            flex-wrap: wrap;
            gap: 20px;
            padding: 15px;
        }

        .RespostasHist {
            /* Estilos do card como antes */
            border: 1px solid #e0e0e0;
            height: 200px;
            border-radius: 12px;
            padding: 20px;
            overflow: hidden;
            width: calc((100% - 40px) / 3);
            box-sizing: border-box;
            cursor: pointer;
            background-color: #fff;
            transition: transform 0.2s ease-out, box-shadow 0.2s ease-out;
            position: relative; /* Necessário para posicionar o botão de fechar */
        }

        .RespostasHist:hover {
            transform: translateY(-5px);
            box-shadow: 0 6px 12px rgba(0,0,0,0.1);
        }

        /* --- Estilos do Modo "Foco" --- */
        .RespostasHist.focused {
            /* Estilos do card expandido como antes */
            position: fixed;
            padding:40px;
            top: 50%;
            left: 50%;
            transform: translate(-50%, -50%);
            width: 90vw;
            max-width: 800px;
            height: 80vh;
            overflow-y: auto;
            z-index: 1001;
            box-shadow: 0 10px 30px rgba(0,0,0,0.2);
            cursor: default;
        }

        /* --- ESTILOS DO NOVO BOTÃO DE FECHAR --- */
        .btn-fechar-modal {
            display: none; /* Escondido por padrão */
            position: absolute;
            top: 10px;
            right: 15px;
            background: none;
            border: none;
            font-size: 2.5rem; /* Tamanho do 'x' */
            color: #555;
            cursor: pointer;
            line-height: 1;
            padding: 0;
            z-index: 1002; /* Garante que o botão fique acima do conteúdo do card */
        }

        /* Mostra o botão quando o card estiver em foco */
        .RespostasHist.focused .btn-fechar-modal {
            display: block;
        }

        .btn-fechar-modal:hover {
            color: #000;
        }

        /* Media queries para responsividade (sem alterações) */
        @media (max-width: 900px) { .RespostasHist { width: calc((100% - 20px) / 2); } }
        @media (max-width: 600px) { .RespostasHist { width: 100%; } }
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
            <div class="row">
                <h2 class="Titulo" style="text-align: center;">
                    <br />
                    Solicitações</h2>

                <!-- TABELA PRINCIPAL -->
                <div class="row" id="divListar" runat="server" clientidmode="Static">
                    <div class="col-100">
                        <%--Datatable iniciar--%>
                        <table id="TabelaDadosResp" class="display DtaGrid DtaGridTable" data-hf-acao="<%= hfAcao1.ClientID %>" data-hf-id="<%= hfIdRegistro1.ClientID %>" data-botao="<%= btnTabelaDados1.ClientID %>" style="width: 100%;">
                            <thead>
                                <tr>
                                    <th class="no-sort coluna-icone"></th>
                                    <!-- Editar -->
                                    <th>Código</th>
                                    <th>Nome</th>
                                    <th>Email</th>
                                    <th>Telefone</th>
                                    <th>Assunto</th>
                                    <th>Data Pedido</th>
                                    <th>Envio Email</th>
                                    <th>Resposta Salva</th>
                                    <th class="DataGridOcultaID"></th>
                                    <th class="no-sort coluna-icone"></th>
                                </tr>
                            </thead>
                            <tbody>
                                <asp:Repeater ID="rptTabelaDados1" runat="server">
                                    <ItemTemplate>
                                        <tr data-id='<%# Eval("ID") %>'>
                                            <td style="width: 16px;">
                                                <img src="../../../Includes/Icones/ico_Editar.png" class="action-icon" data-action="editar" title="Editar" style="cursor: pointer;" /></td>
                                            <td><%# Eval("ID") %></td>
                                            <td><%# Eval("NOM_SOLICITANTE") %></td>
                                            <td><%# Eval("DSC_EMAIL") %></td>
                                            <td><%# Eval("NUM_TELEFONE") %></td>
                                            <td><%# Eval("DSC_ASSUNTO") %></td>
                                            <td><%# Eval("DTA_SOLICITACAO") %></td>
                                            <td><%# Eval("DTA_ENVIO_EMAIL") %></td>
                                            <td><%# Eval("POSSUI_RESPOSTA") %></td>
                                            <td class="DataGridOcultaID"><%# Eval("PRAZO_ESTOUROU") %></td>
                                            <td style="width: 16px;">
                                                <img src="../../../Includes/Icones/ico_Mail.png" class="action-icon" data-action="enviar-email" title="Ver Emails" style="cursor: pointer;" /></td>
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
                    <div class="col-100" style="text-align: center; font-size: 14px;">
                        <span style="background: #d4edda; color: green; padding: 4px 8px; border-radius: 5px; display: inline-block; margin: 3px;">Solicitação dentro do prazo
                        </span>
                        <span style="background: #f8d7da; color: red; padding: 4px 8px; border-radius: 5px; display: inline-block; margin: 3px;">Solicitação fora do prazo (+15 dias)
                        </span>
                        <span style="background: #e2e3e5; color: black; padding: 4px 8px; border-radius: 5px; display: inline-block; margin: 3px;">Solicitação atendida - email enviado
                        </span>
                    </div>
                </div>

                
                <!-- VER DADOS -->
                <div class="row" id="divResposta" runat="server" clientidmode="Static">

                    <asp:TextBox ID="txtID" runat="server" CssClass="DataGridOcultaID"></asp:TextBox>
                    <asp:TextBox ID="txtTipo" runat="server" CssClass="DataGridOcultaID"></asp:TextBox>

                    <div class="col-100">
                        <div style="background: #fff; box-shadow: 0 2px 8px rgba(0,0,0,0.1); border-radius: 10px; padding: 20px; margin: auto; width: 95%; font-size: 14px;">
                            <h3 style="color: #28a745; margin-top: 0; border-bottom: 1px solid #eee; padding-bottom: 8px;">Dados da solicitação</h3>
                            <p><b>Código: </b>
                                <asp:Label ID="lblID" runat="server"></asp:Label></p>
                            <p><b>De: </b>
                                <asp:Label ID="lblDe" runat="server"></asp:Label></p>
                            <p><b>E-mail: </b>
                                <asp:Label ID="lblEmailDe" runat="server"></asp:Label></p>
                            <p><b>Telefone: </b>
                                <asp:Label ID="lblTelefoneDe" runat="server"></asp:Label></p>
                            <p><b>Data da mensagem: </b>
                                <asp:Label ID="lblDtaDe" runat="server"></asp:Label></p>
                            <div style="margin-top: 15px; padding: 10px; background: #f8f9fa; border-radius: 6px;">
                                <p><b>Assunto: </b>
                                    <asp:Label ID="lblAssunto" runat="server"></asp:Label></p>
                                <p><b>Região: </b>
                                    <asp:Label ID="lblRegiao" runat="server"></asp:Label></p>
                                <p><b>Mensagem: </b>
                                    <br>
                                    <asp:Label ID="lblMsgDe" runat="server"></asp:Label></p>
                            </div>
                        </div>
                    </div>

                    <div class="col-100">
                        <div style="background: #fff; box-shadow: 0 2px 8px rgba(0,0,0,0.1); border-radius: 10px; padding: 20px; margin: auto; width: 95%; font-size: 14px;">

                            <div style="color: #28a745; display: flex; justify-content: space-between; align-items: center; margin-bottom: 8px; padding: 0; border-bottom: 1px solid #eee;">
                                <h2 class="Subtitulo" style="color: #28a745; margin: 0; padding-bottom: 8px;">
                                    <br />
                                    Resposta da solicitação
                                    <asp:ImageButton ID="Msg1" runat='server'
                                        ImageUrl="~/Includes/Icones/ico_Info.png" OnClick="Msg1_Click" ToolTip="Ajuda" TabIndex="-1" />
                                </h2>
                                <div style="margin-left: 2%">
                                    <asp:Button ID="btnPreResposta" runat="server" CssClass="botao" Text="Resposta modelo" OnClick="btnPreResposta_Click" />
                                </div>
                            </div>
                            <br />
                            <CKEditor:CKEditorControl ID="txtResposta" BasePath="/ckeditor/" runat="server" Width="100%" Height="400px"></CKEditor:CKEditorControl>
                            <asp:HiddenField ID="hfIdResposta" runat="server" />
                            <div style="text-align: center; padding:20px 0 20px; font-size: 12px;">
                                <b>Data da última atualização: </b>
                                <asp:Label ID="lblDtaResposta" runat="server"></asp:Label>
                                <b>&nbsp;&nbsp;Usuário da última atualização: </b>
                                <asp:Label ID="lblUsuarioResposta" runat="server"></asp:Label>
                                <b>&nbsp;&nbsp;Data de envio do e-mail: </b>
                                <asp:Label ID="lblDtaEnvioEmail" runat="server"></asp:Label>
                            </div>

                            <div id="linkArquivo" runat="server" style="padding-bottom: 20px; font-size: 12px;">
                                <b>Link do arquivo: </b>
                                <asp:Label ID="lblLinkArquivo" runat="server" Visible="false" Text="Clique aqui para o arquivo"></asp:Label>
                                <asp:LinkButton ID="btnLinkArquivo" runat="server" OnClick="btnLinkArquivo_Click">
                                    <asp:Label ID="lblLinkBaixar" runat="server" Text="Clique aqui para baixar o arquivo"></asp:Label>
                                </asp:LinkButton>
                            </div>

                            <div style="text-align: center; padding: 10px 0 0;">
                                <asp:Button ID="btnSalvar" runat="server" CssClass="botao" Text="Salvar Resposta"
                                    CausesValidation="False" OnClick="btnSalvar_Click" TabIndex="5" AccessKey="P"
                                    ToolTip="Salvar (ALT + P)" OnClientClick="mostrarLoading()" />
                            </div>
                        </div>
                    </div>
                    
                <!-- TABELA ANEXOS -->
                    <div class="col-100">
                        <div style="background: #fff; box-shadow: 0 2px 8px rgba(0,0,0,0.1); border-radius: 10px; padding: 20px; margin: auto; width: 95%; font-size: 14px;">
                                <h3 style="color: #28a745; margin-top: 0; border-bottom: 1px solid #eee; padding-bottom: 8px;">Anexos da resposta</h3>
                                <div style="display: flex; justify-content: center; align-items: center; padding: 0; gap: 5.5%;">
                                    <div style="width: 50%;">
                                        <%--Datatable iniciar--%>
                                        <table id="TabelaDados3" class="display DtaGrid DtaGridTable no-buttons" data-hf-acao="<%= hfAcao3.ClientID %>" data-hf-id="<%= hfIdRegistro3.ClientID %>" data-botao="<%= btnTabelaDados3.ClientID %>" style="width: 100%;">
                                            <thead>
                                                <tr>
                                                    <th class="no-sort coluna-icone"></th>
                                                    <!-- Excluir -->
                                                    <th class="no-sort">Anexar</th>
                                                    <th class="no-sort coluna-icone"></th>
                                                    <!-- Download -->
                                                </tr>
                                            </thead>
                                            <tbody>
                                                <asp:Repeater ID="rptTabelaDados3" runat="server">
                                                    <ItemTemplate>
                                                        <tr data-id='<%# Eval("ID") %>'>
                                                            <td style="width: 16px;">
                                                                <img src="../../../Includes/Icones/ico_Excluir.png" class="action-icon" data-action="excluir" title="Excluir" style="cursor: pointer;" />
                                                            </td>
                                                            <td><%# Eval("DSC_LINK_ARQUIVO") %></td>
                                                            <td style="width: 16px;">
                                                                <img src="../../../Includes/Icones/ico_Download.png" class="action-icon" data-action="ver" title="Baixar arquivo" style="cursor: pointer;" />
                                                            </td>
                                                        </tr>
                                                    </ItemTemplate>
                                                </asp:Repeater>
                                            </tbody>
                                        </table>

                                        <asp:HiddenField ID="hfAcao3" runat="server" />
                                        <asp:HiddenField ID="hfIdRegistro3" runat="server" />
                                        <asp:Button ID="btnTabelaDados3" runat="server" OnClick="btnTabelaDados3_Click" Style="display: none;" />
                                        <%--Datatable Final - Não incluir nenhum componente entre Datatable iniciar e final--%>
                                    </div>
                                    <asp:FileUpload ID="AnexoUpload" CssClass="caixa_texto_menor" Width="300px" runat="server" TabIndex="6" BackColor="White"></asp:FileUpload>
                                    <asp:Button ID="btnIncluirAnexo" runat="server" CssClass="botao" Text="Incluir" CausesValidation="False" OnClick="btnIncluirAnexo_Click" OnClientClick="mostrarLoading()" />
                                </div>
                            
                             <!-- TABELA OBSERVAÇÕES -->
                            <div>
                                <h3 style="color: #28a745; margin-top:5%; border-bottom: 1px solid #eee; padding-bottom: 8px;">Observações da solicitação</h3>
                                <div>
                                    <%--Datatable iniciar--%>
                                    <table id="TabelaDados4" class="display DtaGrid DtaGridTable no-buttons" data-hf-acao="<%= hfAcao4.ClientID %>" data-hf-id="<%= hfIdRegistro4.ClientID %>" data-botao="<%= btnTabelaDados4.ClientID %>" style="width: 100%;">
                                        <thead>
                                            <tr>
                                                <th class="no-sort coluna-icone"></th>
                                                <!-- Excluir -->
                                                <th class="no-sort coluna-icone"></th>
                                                <!-- Editar -->
                                                <th class="no-sort">Data</th>
                                                <th class="no-sort">Observação</th>
                                                <th class="no-sort">Arquivo</th>
                                                <th class="no-sort coluna-icone"></th>
                                                <!-- Download -->
                                            </tr>
                                        </thead>
                                        <tbody>
                                            <asp:Repeater ID="rptTabelaDados4" runat="server">
                                                <ItemTemplate>
                                                    <tr data-id='<%# Eval("ID") %>'>
                                                        <td style="width: 16px;">
                                                            <img src="../../../Includes/Icones/ico_Excluir.png" class="action-icon" data-action="excluir" title="Excluir" style="cursor: pointer;" />
                                                        </td>
                                                        <td style="width: 16px;">
                                                            <img src="../../../Includes/Icones/ico_Editar.png" class="action-icon" data-action="editar" title="Editar" style="cursor: pointer;" />
                                                        </td>
                                                        <td><%# Eval("DTA_INCLUSAO") %></td>
                                                        <td><%# Eval("DSC_OBSERVACAO") %></td>
                                                        <td><%# Eval("DSC_LINK_ARQUIVO") %></td>
                                                        <td style="width: 16px;">
                                                            <img src="../../../Includes/Icones/ico_Download.png" class="action-icon" data-action="ver" title="Baixar arquivo" style="cursor: pointer;" />
                                                        </td>
                                                    </tr>
                                                </ItemTemplate>
                                            </asp:Repeater>
                                        </tbody>
                                    </table>

                                    <asp:HiddenField ID="hfAcao4" runat="server" />
                                    <asp:HiddenField ID="hfIdRegistro4" runat="server" />
                                    <asp:Button ID="btnTabelaDados4" runat="server" OnClick="btnTabelaDados4_Click" Style="display: none;" />
                                    <%--Datatable Final - Não incluir nenhum componente entre Datatable iniciar e final--%>
                                </div>
                                <div class="col-50" style="padding:0; height:190px;">
                                    <div style="text-align: center; font-weight: bold;">Observação:</div>
                                    <br />
                                    <div style="text-align:center;">
                                        <asp:TextBox ID="txtObservacoes" runat="server" CssClass="caixa_texto_menor"
                                            Width="80%" Height="150px" TextMode="MultiLine" MaxLength="1000"></asp:TextBox>
                                        <asp:TextBox ID="txtIdObs" runat="server" Visible="false"></asp:TextBox>
                                    </div>
                                </div>
                                <div class="col-50" id="divFileUpload" runat="server" style="height:190px;">
                                    <div style="text-align: center; font-weight: bold;">Arquivo:</div>
                                    <br />
                                    <div style="text-align:center;">
                                         <asp:FileUpload ID="FileUpload" CssClass="caixa_texto_menor" Width="400px" runat="server" TabIndex="6" BackColor="White"></asp:FileUpload>
                                    </div>
                                </div>
                                <br/>
                                <div style="text-align: center;">
                                    <asp:Button ID="btnIncluir" runat="server" style="margin-top:2%;" CssClass="botao" Text="Incluir" CausesValidation="False" OnClick="btnIncluir_Click" OnClientClick="mostrarLoading()" />
                                </div>
                            </div>
                        </div>
                     </div>
                </div>
            </div>



            <!-- Sobreposição -->
            <div id="overlay" style="display: none; position: fixed; top: 0; left: 0; width: 100%; height: 100%; background-color: rgba(0,0,0,0.5); z-index: 899;">
            </div>
            <!-- Popup Email -->
            <div id="divModalEmail" style="display: none; position: fixed; top: 50%; left: 50%; transform: translate(-50%, -50%); width: 1000px; overflow: auto; height: 800px; background-color: white; border-radius: 8px; padding: 10px; z-index: 901;">
                <div class="row">
                    <div class="col-100" id="divEmailEnviar" runat="server">
                        <div class="row">
                            <div class="col-100 Subtitulo" style="text-align: center; margin: 0; padding: 0; display:flex; flex-direction:row; justify-content:space-between;">
                                <div>
                                    <h3 style="color: #28a745; margin-top: 0; padding-bottom: 8px;">E-mail de retorno - Valide e clique em enviar</h3>
                                </div>
                            </div>
                        </div>
                        <hr />
                        <div class="row">
                            <div class="col-100">
                                <asp:Label ID="lblDscEmail" runat="server"></asp:Label>
                                <asp:Label ID="lblEmail" runat="server" Visible="false"></asp:Label>
                            </div>
                        </div>
                        <div class="row">
                           <asp:Panel ID="pnlAnexos" runat="server" Visible="false">
                                <p style="margin:6px; font-size:14px; padding-bottom:0;" class="Subtitulo col-100">
                                    Anexos email:
                                </p>

                                <div class="col-100" style="display:flex; flex-wrap:wrap; padding-top:0; margin:6px; gap:10px; justify-content:center;">
                                    <asp:Repeater ID="rpArquivos" runat="server">
                                        <ItemTemplate>
                                            <div style="width:256px; padding:6px; border:1px solid black;">
                                                <div style="color:black; font-size:12px; text-decoration:none;">
                                                    <img src='../../../Includes/Icones/ico_Anexo_16x16.png'
                                                         style='width:14px; height:14px; vertical-align:middle;' />
                                                    <%# Eval("DSC_LINK_ARQUIVO") %>
                                                </div>
                                            </div>
                                        </ItemTemplate>
                                    </asp:Repeater>
                                </div>
                            </asp:Panel>

                            <div class="col-100" style="text-align: center;">
                                <asp:Button ID="btnEnviarEmail" runat="server" CssClass="botao" OnClientClick="mostrarLoading()" Text="Enviar Email" Width="120px"
                                CausesValidation="False" OnClick="btnEnviarEmail_Click" />
                                <button class="botao" type="button" onclick="closePopup()">Fechar</button>
                            </div>
                        </div>
                    </div>
                </div>
            </div>

            <!-- Sobreposição -->
            <div id="overlay2" style="display: none; position: fixed; top: 0; left: 0; width: 100%; height: 100%; background-color: rgba(0,0,0,0.5); z-index: 999;">
            </div>
            
            <!-- Popup pré respostas -->
            <div id="divModalPreRespostas" style="display: none; position: fixed; top: 50%; left: 50%; transform: translate(-50%, -50%); width: 75%; height: 90%; overflow: auto; background-color: white; z-index: 1000; background-color: white; border-radius: 8px;">
                <div class="row" style="height: 100%; overflow: auto;">
                    <div class="col-100">
                        <div class="col-100">
                            <span class="modal-close" onclick="closeModalPreResposta()">×</span>
                            <h2 class="Subtitulo" style="text-align: left; margin: 0;">Resposta modelo</h2>
                        </div>
                        <br />
                        <div id="divGridPreResposta" class="col-100">
                            <%--Datatable iniciar--%>
                            <table id="TabelaDados2" class="display DtaGrid DtaGridTable no-buttons" data-hf-acao="<%= hfAcao2.ClientID %>" data-hf-id="<%= hfIdRegistro2.ClientID %>" data-botao="<%= btnTabelaDados2.ClientID %>" style="width: 100%;">
                                <thead>
                                    <tr>
                                        <th class="no-sort coluna-icone"></th>
                                        <!-- Utilizar -->
                                        <th class="no-sort coluna-icone"></th>
                                        <!-- Editar -->
                                        <th>Título Resposta</th>
                                        <th>Descrição</th>
                                        <th class="no-sort coluna-icone"></th>
                                        <!-- Excluir -->
                                    </tr>
                                </thead>
                                <tbody>
                                    <asp:Repeater ID="rptTabelaDados2" runat="server">
                                        <ItemTemplate>
                                            <tr data-id='<%# Eval("ID") %>'>
                                                <td style="width: 16px;">
                                                    <img src="../../../Includes/Icones/ico_Adicionar.png" class="action-icon" data-action="select" title="Utilizar resposta" style="cursor: pointer;" />
                                                </td>
                                                <td style="width: 16px;">
                                                    <img src="../../../Includes/Icones/ico_Editar.png" class="action-icon" data-action="editar" title="Editar" style="cursor: pointer;" />
                                                </td>
                                                <td><%# Eval("DSC_TITULO") %></td>
                                                <td><%# Eval("DSC_PRE_RESPOSTA") %></td>
                                                <td style="width: 16px;">
                                                    <img src="../../../Includes/Icones/ico_Excluir.png" class="action-icon" data-action="excluir" title="Excluir" style="cursor: pointer;" />
                                                </td>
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
                                <asp:Button ID="btnAddPreResposta" CssClass="botao" runat="server" Text="Adicionar" OnClick="btnAddPreResposta_Click" />
                            </div>
                        </div>

                        <div id="divTextoResposta" style="display: none;">
                            <div class="col-100">
                                <div class="col-20" style="padding-top: 30px; text-align: left; font-weight: bold; width: 8%;">Título:</div>
                                <div class="col-75" style="text-align: left;">
                                    <asp:TextBox ID="txtTituloPreResposta" runat="server" CssClass="caixa_texto_menor" Width="260px" MaxLength="50" placeHolder="Digite o título da resposta"></asp:TextBox>
                                </div>
                                <div class="col-20" style="padding-top: 30px; text-align: left; font-weight: bold;">Resposta:</div>
                                <div class="col-100">
                                    <CKEditor:CKEditorControl ID="txtPreResposta" BasePath="/ckeditor/" runat="server" Width="100%" Height="400px"></CKEditor:CKEditorControl>
                                </div>
                            </div>
                            <div class="col-100" style="text-align: center;">
                                <button class="botao" onclick="voltarPreResposta(event);">Voltar</button>
                                <asp:Button ID="btnExcluir" runat="server" CssClass="DataGridOcultaID" CausesValidation="False" OnClick="btnExcluir_Click" />
                                <asp:Button ID="btnConfirmar" runat="server" CssClass="botao" Text="Excluir" Width="100px"
                                    CausesValidation="False" OnClientClick="event.preventDefault(); swalExclusao().then(function(result) { 
                            if (result.isConfirmed) { document.getElementById('ContentPlaceHolder1_txtConfirmacao').value = 'Sim'; document.getElementById('ContentPlaceHolder1_btnExcluir').click(); }
                            else { document.getElementById('ContentPlaceHolder1_txtConfirmacao').value = 'Nao'; document.getElementById('ContentPlaceHolder1_btnExcluir').click(); } }); return false; " />
                                <asp:HiddenField ID="txtConfirmacao" runat="server"></asp:HiddenField>
                                <asp:Button ID="btnAdicionarResp" runat="server" class="botao" Text="Adicionar" OnClick="btnAdicionarResp_Click" />
                            </div>
                        </div>
                    </div>
                </div>
            </div>

            <script type="text/javascript">
                

                function showPopup() {
                    document.getElementById('overlay').style.display = 'block';
                    document.getElementById('divModalEmail').style.display = 'block';
                }
                function closePopup() {
                    document.getElementById('overlay').style.display = 'none';
                    document.getElementById('divModalEmail').style.display = 'none';
                }
                function openModalPreResposta() {
                    document.body.classList.add('no-scroll');
                    document.getElementById('overlay').style.display = 'block';
                    document.getElementById('divModalPreRespostas').style.display = 'block';
                }
                function closeModalPreResposta() {
                    document.getElementById('overlay').style.display = 'none';
                    document.getElementById('divModalPreRespostas').style.display = 'none';
                    document.body.classList.remove('no-scroll');
                    window.scrollBy(0, 550);
                }

                function abrirResposta() {
                    document.body.classList.add('no-scroll');
                    document.getElementById('overlay').style.display = 'block';
                    document.getElementById('divModalPreRespostas').style.display = 'block';
                    document.getElementById('divGridPreResposta').style.display = 'none';
                    document.getElementById('divTextoResposta').style.display = 'block';
                }

                function voltarPreResposta(event) {
                    event.preventDefault();
                    document.body.classList.add('no-scroll');
                    document.getElementById('overlay').style.display = 'block';
                    document.getElementById('divModalPreRespostas').style.display = 'block';
                    document.getElementById('divGridPreResposta').style.display = 'block';
                    document.getElementById('divTextoResposta').style.display = 'none';
                }

                document.addEventListener('DOMContentLoaded', function () {
                    const cards = document.querySelectorAll('.RespostasHist');
                    const overlay = document.getElementById('overlay');

                    function closeFocusedCard() {
                        const focusedCard = document.querySelector('.RespostasHist.focused');
                        if (focusedCard) {
                            focusedCard.classList.remove('focused');
                        }
                        overlay.classList.remove('visible');
                        document.body.classList.remove('modal-open');
                    };

                    cards.forEach(card => {
                        // Evento para ABRIR o card
                        card.addEventListener('click', function () {
                            if (document.querySelector('.RespostasHist.focused')) return;
                            this.classList.add('focused');
                            overlay.classList.add('visible');
                            document.body.classList.add('modal-open');
                            document.getElementById('divModalEmail').scrollBy(0,-1000);
                        });

                        // Seleciona o botão de fechar DENTRO de cada card
                        const closeButton = card.querySelector('.btn-fechar-modal');

                        // Evento para FECHAR o card pelo botão
                        closeButton.addEventListener('click', function (event) {
                            // MUITO IMPORTANTE: Impede que o clique no botão ative também
                            // o clique no card (que o abriria novamente).
                            event.stopPropagation();

                            closeFocusedCard();
                        });
                    });
                    // Fecha ao clicar no overlay
                    overlay.addEventListener('click', closeFocusedCard);

                    // Fecha ao apertar a tecla 'Esc'
                    document.addEventListener('keydown', function (e) {
                        if (e.key === 'Escape') {
                            closeFocusedCard();
                        }
                    });
                })
            </script>

        </div>
    </form>
</asp:Content>
