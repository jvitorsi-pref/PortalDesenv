<%@ Page Language="C#" MasterPageFile="~/AreaRestrita/Portal.Master" AutoEventWireup="true" CodeBehind="ResolucoesCMPU.aspx.cs" Inherits="WebInterface.AreaRestrita.PlanejUrbano.ResolucoesCMPU.ResolucoesCMPU" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>
<%@ Register Src="~/AreaRestrita/Controles/BotaoSair.ascx" TagName="BotaoSair" TagPrefix="uc" %>
<%@ Register Src="~/AreaRestrita/Controles/BotaoVoltar.ascx" TagName="BotaoVoltar" TagPrefix="uc" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <%-- Estilos padrão da tela --%>
    <style>
        #controls {
            margin-top: 20px;
        }
        .EnderecoAproximado {
            display: block;
            margin-top: 8px;
            padding: 8px 12px;
            background: #f0f7ee;
            border-left: 3px solid #4a7c2f;
            color: #333;
            font-size: 0.9em;
        }
        /* Estilizando o slider */
        input[type="range"] {
            -webkit-appearance: none;
            appearance: none;
            width: 60%; /* O slider ocupará toda a largura disponível */
            height: 10px;
            background: #ddd; /* Inicialmente, a parte não preenchida será cinza */
            border-radius: 5px;
            margin-top: 10px;
            transition: background 0.2s ease-in-out; /* Efeito suave para o hover */
        }

            /* Estilo do botão (thumb) do slider */
            input[type="range"]::-webkit-slider-thumb {
                -webkit-appearance: none;
                appearance: none;
                width: 20px;
                height: 20px;
                background: #267430; /* Cor personalizada da bolinha */
                border-radius: 50%;
                cursor: pointer;
                margin-top: -5px; /* Para centralizar a bolinha no track */
            }

            /* Estilo para o botão (thumb) no Firefox */
            input[type="range"]::-moz-range-thumb {
                width: 20px;
                height: 20px;
                background: #267430; /* Cor personalizada da bolinha */
                border-radius: 50%;
                cursor: pointer;
            }

            /* Hover - alteração do fundo */
            input[type="range"]:hover {
                background: #003a14; /* Cor de fundo quando o mouse estiver sobre o slider */
            }

                /* Efeito de hover na parte do track do slider (apenas no navegador Webkit) */
                input[type="range"]:hover::-webkit-slider-thumb {
                    background: #003a14; /* Cor da bolinha ao passar o mouse sobre ela */
                }

                /* Efeito de hover na parte do track do slider (apenas no Firefox) */
                input[type="range"]:hover::-moz-range-thumb {
                    background: #003a14; /* Cor da bolinha ao passar o mouse sobre ela */
                }

        input[type="number"] {
            width: 60px;
            text-align: center;
        }
    </style>

    <%-- Estilo para os campos das imagens --%>
    <style>
        .image-slot {
            height: 200px;
            width: 25%;
            background-color: white;
            border: 1px solid #d4d4d4;
            display: flex;
            flex-direction: column;
            align-items: center;
            justify-content: space-between;
            padding: 10px;
            border-radius: 10px;
        }

        .image-label {
            Width: 100px;
            Height: 100px;
            border: 2px solid black;
            text-align: center;
            font-size: 80px;
            color: red;
        }

        .image-fileupload {
            height: 23px;
            width: 117px;
            text-align: center;
            background: none;
            padding: 0px;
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
            <div class="row">
                <div class="col-100">
                    <h2 class="Titulo" style="text-align: center;">
                        <br />
                        <asp:Label CssClass="Titulo" ID="lblTitulo" runat="server"></asp:Label></h2>
                </div>
            </div>

            <div class="row" id="divListar" runat="server">
                <div class="col-100" style="text-align: right; padding-bottom: 5px;">
                    <asp:Button ID="btnAdicionar" runat="server" CssClass="botao" Text="Novo Registro" Width="140px"
                        onkeypress="javascript:return handleEnter(this, event);" CausesValidation="False" OnClick="btnAdicionar_Click" AccessKey="L" ToolTip="Adicionar Equipamento (Alt + A)" />
                    <br />
                    <br />
                </div>
                <%--Datatable iniciar--%>
                <table id="TabelaDados1" class="display DtaGrid DtaGridTable" data-hf-acao="<%= hfAcao1.ClientID %>" data-hf-id="<%= hfIdRegistro1.ClientID %>" data-botao="<%= btnTabelaDados1.ClientID %>" style="width: 100%;">
                    <thead>
                        <tr>
                            <th class="no-sort coluna-icone"></th>
                            <!-- Editar -->
                            <th></th>
                            <!-- Excluir -->
                            <th>Número da Resolução</th>
                            <th>Equipamento</th>
                            <th>Endereço</th>
                            <th>Progresso %</th>
                            <th>Status</th>
                            <th>Ano</th>
                            <th>Área Demandante</th>
                        </tr>
                    </thead>
                    <tbody>
                        <asp:Repeater ID="rptTabelaDados1" runat="server">
                            <ItemTemplate>
                                <tr data-id='<%# Eval("ID") %>'>
                                    <td>
                                        <img src="../../../Includes/Icones/ico_Editar.png" class="action-icon" data-action="editar" title="Editar" style="cursor: pointer;" /></td>
                                    <td>
                                        <img src="../../../Includes/Icones/ico_Excluir.png" class="action-icon" data-action="excluir" title="Excluir" style="cursor: pointer;" /></td>
                                    <td><%# Eval("NUM_RESOLUCAO") %></td>
                                    <td><%# Eval("NOM_EQUIPAMENTO") %></td>
                                    <td><%# Eval("ENDERECO") %></td>
                                    <td><%# Eval("PER_PROGRESSO") %></td>
                                    <td><%# Eval("DSC_STATUS") %></td>
                                    <td><%# Eval("NUM_ANO") %></td>
                                    <td><%# Eval("DSC_AREA_PLEITEANTE") %></td>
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

            <%-- [SIGA-CMPU-EXCLUSAO-DIRETA-20261015] EXCLUSÃO DIRETA DA LISTAGEM (igual ao Viva Leite): o ícone de excluir da lista
                 pede a confirmação e aciona este botão oculto; não existe botão de excluir dentro do formulário. --%>
            <asp:Button ID="btnExcluir" runat="server" CssClass="DataGridOcultaID" CausesValidation="False" OnClick="btnExcluir_Click" />
            <asp:HiddenField ID="txtConfirmacao" runat="server"></asp:HiddenField>

            <div class="row" id="divEditar" runat="server">

                <asp:TextBox ID="txtID" runat="server" CssClass="DataGridOcultaID"></asp:TextBox>
                <asp:TextBox ID="txtTipo" runat="server" CssClass="DataGridOcultaID"></asp:TextBox>

                <div class="col-50" style="display:flex; align-items:center; padding-right:6px; gap:15px;">
                    <div class="col-40" style="text-align: left; font-weight: bold; padding:0;">Data CMPU:</div>
                    <div class="col-60" style="text-align: left; padding-left: 0; padding-right: 0;">
                        <asp:TextBox ID="txtDtaCMPU" runat="server" Width="100%" CssClass="caixa_texto_restrita" placeholder="Exemplo: 15/02/2023" onkeyup="formataData(this,event)" MaxLength="10" TabIndex="1" onkeypress="javascript:return handleEnter(this, event);"></asp:TextBox>
                        <cc1:CalendarExtender ID="CalendarExtender1" runat="server" TargetControlID="txtDtaCMPU" Format="dd/MM/yyyy"></cc1:CalendarExtender>
                    </div>
                </div>

                <div class="col-50" style="display:flex; align-items:center;">
                    <div class="col-40" style="text-align: center; font-weight: bold; padding:0;">Data Publicação:</div>
                    <div class="col-60" style="text-align: left; padding-right:0;">
                        <asp:TextBox ID="txtDtaPublicacao" runat="server" Width="100%" CssClass="caixa_texto_restrita" placeholder="Exemplo: 15/02/2023" onkeyup="formataData(this,event)" MaxLength="10" TabIndex="2" onkeypress="javascript:return handleEnter(this, event);"></asp:TextBox>
                        <cc1:CalendarExtender ID="CalendarExtender2" runat="server" TargetControlID="txtDtaPublicacao" Format="dd/MM/yyyy"></cc1:CalendarExtender>
                    </div>
                </div>

                <div class="col-20" style="text-align: left; padding-top: 30px; font-weight: bold;">Número da Resolução:</div>
                <div class="col-80" style="text-align: left;">
                    <asp:TextBox ID="txtNumResolucao" runat="server" placeholder="Digite o número da resolução" CssClass="caixa_texto_restrita" onkeyup="formataInteiro(this,event)" MaxLength="150" TabIndex="3" onkeypress="javascript:return handleEnter(this, event);"></asp:TextBox>
                </div>

                <div class="col-20" style="text-align: left; padding-top: 30px; font-weight: bold;">PDF da Resolução:</div>
                <div class="col-80" style="text-align: left;">
                    <asp:Label ID="lblArquivoResolucaoAtual" runat="server" Text="Nenhum arquivo enviado." Style="display: block; margin-bottom: 6px;"></asp:Label>
                    <asp:HyperLink ID="lnkArquivoResolucaoAtual" runat="server" Target="_blank" Text="Abrir PDF atual" Visible="false" Style="display: block; margin-bottom: 6px;"></asp:HyperLink>
                    <asp:FileUpload ID="fileUploadResolucao" runat="server" CssClass="caixa_texto_restrita" accept="application/pdf" />
                    <asp:Button ID="btnEnviarResolucaoPdf" runat="server" CssClass="botao" Text="Enviar/Substituir" Width="150px" CausesValidation="False" OnClick="btnEnviarResolucaoPdf_Click" Style="margin-left: 10px;" />
                    <asp:Button ID="btnExcluirResolucaoPdf" runat="server" CssClass="botao" Text="Excluir" Width="90px" CausesValidation="False" OnClick="btnExcluirResolucaoPdf_Click" Style="margin-left: 6px;" Visible="false" />
                    <asp:Label ID="lblMsgArquivoUnico1" runat="server" Text="Só é possível anexar o PDF após salvar os dados principais." Visible="false" Style="color: #b00; display: block; margin-top: 6px;"></asp:Label>
                </div>

                <div class="col-20" style="text-align: left; padding-top: 30px; font-weight: bold;">Área Demandante <span style="color:#b00; font-weight:normal;">(Restrito)</span>:</div>
                <div class="col-80" style="text-align: left;">
                    <asp:TextBox ID="txtDscAreaPleiteante" runat="server" placeholder="Digite a área demandante" CssClass="caixa_texto_restrita" MaxLength="100" TabIndex="6" onkeypress="javascript:return handleEnter(this, event);"></asp:TextBox>
                </div>

                <div class="col-20" style="text-align: left; padding-top: 30px; font-weight: bold;">Nome do Projeto:</div>
                <div class="col-80" style="text-align: left;">
                    <asp:TextBox ID="txtDscNomEquipamento" runat="server" placeholder="Digite o nome do projeto" CssClass="caixa_texto_restrita" MaxLength="100" TabIndex="7" onkeypress="javascript:return handleEnter(this, event);"></asp:TextBox>
                </div>

                <div class="col-20" style="text-align: left; padding-top: 30px; font-weight: bold;">Descrição do Projeto:</div>
                <div class="col-80" style="text-align: left;">
                    <asp:TextBox ID="txtDscEquipamento" runat="server" placeholder="Digite a descrição do projeto" CssClass="caixa_texto_restrita" onkeypress="javascript:return handleEnter(this, event);" TabIndex="8"
                        Height="100px" TextMode="MultiLine" MaxLength="4000"></asp:TextBox>
                </div>

                <div class="col-20" style="text-align: left; padding-top: 30px; font-weight: bold;">Ano <span style="color:#b00; font-weight:normal;">(Restrito)</span>:</div>
                <div class="col-30" style="text-align: left;">
                    <asp:TextBox ID="txtNumAno" runat="server" placeholder="Exemplo: 2026" CssClass="caixa_texto_restrita" MaxLength="4" onkeyup="formataInteiro(this,event)" TabIndex="19" onkeypress="javascript:return handleEnter(this, event);"></asp:TextBox>
                </div>
                <div class="col-20" style="text-align: left; padding-top: 30px; font-weight: bold;">Biênio <span style="color:#b00; font-weight:normal;">(Restrito)</span>:</div>
                <div class="col-30" style="text-align: left;">
                    <asp:TextBox ID="txtDscBienio" runat="server" placeholder="Exemplo: 2025/2026" CssClass="caixa_texto_restrita" MaxLength="20" TabIndex="20" onkeypress="javascript:return handleEnter(this, event);"></asp:TextBox>
                </div>

                <div class="col-20" style="text-align: left; padding-top: 30px; font-weight: bold;">Valor Total da Deliberação:</div>
                <div class="col-30" style="text-align: left;">
                    <asp:TextBox ID="txtVlrDeliberacaoTotal" runat="server" placeholder="Exemplo: R$ 150.000,00" CssClass="caixa_texto_restrita" MaxLength="50" TabIndex="21" onkeypress="javascript:return handleEnter(this, event);"></asp:TextBox>
                </div>
                <div class="col-20" style="text-align: left; padding-top: 30px; font-weight: bold;">Valor Específico da Ação:</div>
                <div class="col-30" style="text-align: left;">
                    <asp:TextBox ID="txtVlrAcaoEspecifica" runat="server" placeholder="Exemplo: R$ 50.000,00" CssClass="caixa_texto_restrita" MaxLength="50" TabIndex="22" onkeypress="javascript:return handleEnter(this, event);"></asp:TextBox>
                </div>

                <div class="col-20" style="text-align: left; padding-top: 30px; font-weight: bold;">Base Legal <span style="color:#b00; font-weight:normal;">(Restrito)</span>:</div>
                <div class="col-80" style="text-align: left;">
                    <asp:TextBox ID="txtDscBaseLegal" runat="server" placeholder="Breve explicação do dispositivo legal" CssClass="caixa_texto_restrita" onkeypress="javascript:return handleEnter(this, event);" TabIndex="23"
                        Height="80px" TextMode="MultiLine" MaxLength="4000"></asp:TextBox>
                    <asp:TextBox ID="txtDscBaseLegalUrl" runat="server" placeholder="Link/URL do dispositivo legal (ex.: site da Câmara Municipal)" CssClass="caixa_texto_restrita" Width="100%" MaxLength="500" TabIndex="24" onkeypress="javascript:return handleEnter(this, event);"></asp:TextBox>
                </div>

                <div class="col-20" style="text-align: left; padding-top: 30px; font-weight: bold;">Apresentação do Projeto <span style="color:#b00; font-weight:normal;">(Restrito)</span>:</div>
                <div class="col-80" style="text-align: left;">
                    <asp:Label ID="lblApresentacaoAtual" runat="server" Text="Nenhum arquivo enviado." Style="display: block; margin-bottom: 6px;"></asp:Label>
                    <asp:HyperLink ID="lnkApresentacaoAtual" runat="server" Target="_blank" Text="Abrir PDF atual" Visible="false" Style="display: block; margin-bottom: 6px;"></asp:HyperLink>
                    <asp:FileUpload ID="fileUploadApresentacao" runat="server" CssClass="caixa_texto_restrita" accept="application/pdf" />
                    <asp:Button ID="btnEnviarApresentacao" runat="server" CssClass="botao" Text="Enviar/Substituir" Width="150px" CausesValidation="False" OnClick="btnEnviarApresentacao_Click" Style="margin-left: 10px;" />
                    <asp:Button ID="btnExcluirApresentacao" runat="server" CssClass="botao" Text="Excluir" Width="90px" CausesValidation="False" OnClick="btnExcluirApresentacao_Click" Style="margin-left: 6px;" Visible="false" />
                    <asp:Label ID="lblMsgArquivoUnico2" runat="server" Text="Só é possível anexar o PDF após salvar os dados principais." Visible="false" Style="color: #b00; display: block; margin-top: 6px;"></asp:Label>
                </div>

                <div class="col-20" style="text-align: left; padding-top: 30px; font-weight: bold;">Ordens de Pagamento Concluídas <span style="color:#b00; font-weight:normal;">(Restrito)</span>:</div>
                <div class="col-80" style="text-align: left;">
                    <asp:Repeater ID="rptOrdensPagamento" runat="server" OnItemDataBound="rptOrdensPagamento_ItemDataBound">
                        <HeaderTemplate>
                            <table style="width: 100%; margin-bottom: 10px;">
                                <tr>
                                    <th style="text-align: left; padding: 4px;">Número da OP</th>
                                    <th style="text-align: left; padding: 4px;">Arquivo</th>
                                    <th style="padding: 4px;"></th>
                                </tr>
                        </HeaderTemplate>
                        <ItemTemplate>
                            <tr>
                                <td style="padding: 4px;"><%# Eval("NUM_ORDEM_PAGAMENTO") %></td>
                                <td style="padding: 4px;">
                                    <asp:HyperLink ID="lnkOP" runat="server" Target="_blank" Text="Abrir PDF"></asp:HyperLink>
                                </td>
                                <td style="padding: 4px;">
                                    <asp:LinkButton ID="btnExcluirOP" runat="server" CommandArgument='<%# Eval("ID") %>' OnClick="btnExcluirOP_Click" CausesValidation="False" ToolTip="Excluir" OnClientClick="return confirm('Excluir esta Ordem de Pagamento?');"><img src="../../../Includes/Icones/ico_Excluir.png" alt="Excluir" title="Excluir" width="20" height="20" style="vertical-align: middle; border: 0;" /></asp:LinkButton>
                                </td>
                            </tr>
                        </ItemTemplate>
                        <FooterTemplate>
                            </table>
                        </FooterTemplate>
                    </asp:Repeater>

                    <div style="margin-top: 10px; display: flex; align-items: center; gap: 8px;">
                        <asp:TextBox ID="txtNovoNumOP" runat="server" placeholder="Número da OP" CssClass="caixa_texto_restrita" Width="150px"></asp:TextBox>
                        <asp:FileUpload ID="fileUploadOP" runat="server" CssClass="caixa_texto_restrita" accept="application/pdf" />
                        <asp:Button ID="btnAdicionarOP" runat="server" CssClass="botao" Text="Adicionar OP" Width="120px" CausesValidation="False" OnClick="btnAdicionarOP_Click" />
                    </div>
                    <asp:Label ID="lblMsgOP" runat="server" Text="Só é possível adicionar Ordens de Pagamento após salvar os dados principais." Visible="false" Style="color: #b00; display: block; margin-top: 6px;"></asp:Label>
                </div>

                <div class="col-20" style="text-align: left; padding-top: 30px; font-weight: bold;">Status:</div>
                <div class="col-80" style="text-align: left;">
                    <div style="display:flex; align-items:center; gap:10px;">
                        <span id="statusBolinha" style="display:inline-block; width:16px; height:16px; border-radius:50%; background:#ccc;"></span>
                        <asp:DropDownList ID="ddlStatus" runat="server" CssClass="ComboBox" TabIndex="11" Width="220px" onchange="atualizarBolinhaStatus(this.value)">
                            <asp:ListItem Text="Selecione" Value=""></asp:ListItem>
                            <asp:ListItem Text="Aguardando" Value="Aguardando"></asp:ListItem>
                            <asp:ListItem Text="Em andamento" Value="Em andamento"></asp:ListItem>
                            <asp:ListItem Text="Concluído" Value="Concluído"></asp:ListItem>
                        </asp:DropDownList>
                    </div>
                    <%-- hdnProgresso preservado (PER_PROGRESSO legado) - mapeado automaticamente a partir do Status via JS,
                         não é mais editado diretamente pelo usuário. Ver atualizarBolinhaStatus(). --%>
                    <asp:HiddenField ID="hdnProgresso" runat="server"></asp:HiddenField>
                </div>

                <div class="col-20" style="text-align: left; font-weight: bold; padding-top: 30px;">Localização Específica:</div>
                <div class="col-80" style="text-align: left;">
                    <asp:Repeater ID="rptPontos" runat="server" OnItemDataBound="rptPontos_ItemDataBound">
                        <HeaderTemplate>
                            <table style="width: 100%; margin-bottom: 10px;">
                                <tr>
                                    <th style="text-align: left; padding: 4px;">Endereço</th>
                                    <th style="text-align: left; padding: 4px;">Bairro</th>
                                    <th style="text-align: right; padding: 4px;">Ações</th>
                                </tr>
                        </HeaderTemplate>
                        <ItemTemplate>
                            <tr>
                                <td style="padding: 4px;"><asp:Label ID="lblEnderecoPonto" runat="server"></asp:Label></td>
                                <td style="padding: 4px;"><%# Eval("NOM_BAIRRO") %></td>
                                <%-- FASE 3: "Editar" ao lado de "Excluir". Envia o ID do
                                     ponto para hdnIdPontoEditando e devolve o formulário
                                     com o endereço daquele ponto (lnkEditarPonto_Click). --%>
                                <td style="padding: 4px; text-align: right; white-space: nowrap;">
                                    <asp:LinkButton ID="lnkEditarPonto" runat="server" CommandArgument='<%# Eval("ID") %>' OnClick="lnkEditarPonto_Click" CausesValidation="False" ToolTip="Editar" Style="margin-right: 12px;"><img src="../../../Includes/Icones/ico_Editar.png" alt="Editar" title="Editar" width="20" height="20" style="vertical-align: middle; border: 0;" /></asp:LinkButton>
                                    <asp:LinkButton ID="btnExcluirPonto" runat="server" CommandArgument='<%# Eval("ID") %>' OnClick="btnExcluirPonto_Click" CausesValidation="False" ToolTip="Excluir" OnClientClick="return confirm('Excluir este ponto?');"><img src="../../../Includes/Icones/ico_Excluir.png" alt="Excluir" title="Excluir" width="20" height="20" style="vertical-align: middle; border: 0;" /></asp:LinkButton>
                                </td>
                            </tr>
                        </ItemTemplate>
                        <FooterTemplate>
                            </table>
                        </FooterTemplate>
                    </asp:Repeater>
                    <div style="color: #666; font-size: 0.9em; margin-top: 4px;">
                        Uma resolução pode ter mais de um ponto. Para <b>adicionar</b>, preencha o endereço
                        (escolhendo o logradouro na lista) <b>ou</b> latitude/longitude e clique em
                        "Adicionar Ponto". Para <b>corrigir</b> um ponto já listado, use "Editar" na linha
                        dele: o endereço volta preenchido aqui embaixo e o botão passa a se chamar
                        "Salvar Ponto". Ponto informado só por latitude/longitude ou Cep Digital
                        precisa ser conferido em "Ver Mapa" antes de gravar; "Adicionar/Salvar Ponto" também
                        grava os dados da resolução.
                    </div>
                    <asp:Label ID="lblMsgPontos" runat="server" Text="Só é possível adicionar pontos depois de salvar os dados principais da resolução." Visible="false" Style="color: #b00; display: block; margin-top: 6px;"></asp:Label>
                </div>

                <div class="col-50" style="padding: 0;">
                    <div class="col-40" style="text-align: left; font-weight: bold; padding-top: 30px;">Nome do Logradouro:</div>
                    <div class="col-60" style="text-align: left;">
                        <asp:TextBox ID="txtDscEndereco" runat="server" Width="100%" CssClass="caixa_texto_restrita" OnTextChanged="txtDscEndereco_TextChanged" onchange="mostrarLoading()" MaxLength="500" placeholder="Exemplo:ACLIMAÇÃO" TabIndex="12" onkeypress="javascript:return handleEnter(this, event);" AutoPostBack="true"></asp:TextBox>
                        <cc1:AutoCompleteExtender ID="AutoCompleteExtender2" TargetControlID="txtDscEndereco" runat="server"
                            ServiceMethod="GetCompletionLogradouro" UseContextKey="True" CompletionSetCount="20"
                            CompletionListCssClass="autocomplete_completionListElement"
                            CompletionListItemCssClass="autocomplete_listItem"
                            CompletionListHighlightedItemCssClass="autocomplete_highlightedListItem" />
                        <asp:TextBox ID="txtCodLog" runat="server" Visible="false"></asp:TextBox>
                    </div>

                    <div class="col-40" style="text-align: left; font-weight: bold; padding-top: 30px;">Número do Logradouro:</div>
                    <div class="col-60" style="text-align: left;">
                        <asp:TextBox ID="txtNumLogradouro" runat="server" Width="50%" CssClass="caixa_texto_restrita" MaxLength="10" placeholder="Somente Nº" onkeyup="formataInteiro(this,event)" TabIndex="13" onkeypress="javascript:return handleEnter(this, event);"></asp:TextBox>
                    </div>

                    <div class="col-40" style="text-align: left; padding-top: 30px; font-weight: bold;">Bairro:</div>
                    <div class="col-60" style="text-align: left;">
                        <asp:DropDownList ID="ddlBairro" runat="server" CssClass="ComboBox" TabIndex="14" Width="100%"
                            DataTextField="DSC" DataValueField="COD" onkeypress="javascript:return handleEnter(this, event);">
                        </asp:DropDownList>
                    </div>

                    <div class="col-40" style="text-align: left; font-weight: bold; padding-top: 30px;">Latitude:</div>
                    <div class="col-60" style="text-align: left;">
                        <asp:TextBox ID="txtLatitude" runat="server" Width="50%" CssClass="caixa_texto_restrita" MaxLength="50" placeholder="Digite a Latitude" TabIndex="15" onkeypress="javascript:return handleEnter(this, event);" Text="-23," oninput="formataCoordenadas(this,event)"></asp:TextBox>
                    </div>

                    <div class="col-40" style="text-align: left; font-weight: bold; padding-top: 30px;">Longitude:</div>
                    <div class="col-60" style="text-align: left;">
                        <asp:TextBox ID="txtLongitude" runat="server" Width="50%" CssClass="caixa_texto_restrita" MaxLength="50" placeholder="Digite a Longitude" TabIndex="16" onkeypress="javascript:return handleEnter(this, event);" Text="-46," oninput="formataCoordenadas(this,event)"></asp:TextBox>
                    </div>

                    <%-- CEP DIGITAL (Plus Code do Google): converte o código em latitude/longitude, no navegador.
                         Sem runat="server" de propósito: não é postado nem exige alteração no designer.
                         Quem grava o ponto continua sendo txtLatitude/txtLongitude (fluxo LATLONG). --%>
                    <div id="divPlusCode">
                        <div class="col-40" style="text-align: left; font-weight: bold; padding-top: 30px;">Cep Digital:</div>
                        <div class="col-60" style="text-align: left;">
                            <input type="text" id="txtPlusCode" class="caixa_texto_restrita" style="width: 50%;" maxlength="60"
                                placeholder="Ex.: 588M8FW7+Q4 ou 8FW7+Q4" autocomplete="off"
                                onkeypress="if (event.key === 'Enter') { converterPlusCode(); return false; }" />
                            <input type="button" class="botao" value="Converter" onclick="converterPlusCode();" style="margin-left: 6px;" />
                            <div id="lblPlusCode" style="font-size: 0.9em; margin-top: 4px; min-height: 1.2em;"></div>
                        </div>
                    </div>
                </div>

                <div class="col-50" id="divMapa" runat="server" clientidmode="Static" style="padding: 0;">
                    <iframe src="https://sigamapa.santoandre.sp.gov.br/Restrito/indexRestrito_Localiza_Lat_Long.aspx?lat=<%= latitude %>&long=<%= longitude %>"
                        style="border: none; width: 100%; min-height: 400px;"></iframe>
                    <asp:Label ID="lblEnderecoAproximado" runat="server" CssClass="EnderecoAproximado" Visible="false"></asp:Label>
                </div>

                <div class="col-100" style="text-align: center;">
                    <asp:Button ID="btnAcao" runat="server" CssClass="DataGridOcultaID" CausesValidation="False" OnClick="btnMapa_Click" OnClientClick="mostrarLoading()" />
                    <asp:Button ID="btnAlertRadio" runat="server" CssClass="botao" Text="Ver Mapa" Width="100px"
                        TabIndex="17" onkeypress="javascript:return handleEnter(this, event);" AccessKey="M" CausesValidation="False" OnClientClick="event.preventDefault(); if (pontoSoPorCoordenada()) { document.getElementById('ContentPlaceHolder1_hdfSelecao').value = 'LatLong'; mostrarLoading(); document.getElementById('ContentPlaceHolder1_btnAcao').click(); } else { swalMapa(document.getElementById('ContentPlaceHolder1_txtTipo').value).then(result => { 
                        if (result.value == 'CliqueMapa') { document.getElementById('ContentPlaceHolder1_hdfSelecao').value = 'LatLong'; document.getElementById('ContentPlaceHolder1_btnVerCliqueMapa').click(); } 
                        else { document.getElementById('ContentPlaceHolder1_hdfSelecao').value = result.value; document.getElementById('ContentPlaceHolder1_btnAcao').click();}}); }" />
                    <asp:ImageButton ID="MsgInformativa" runat='server' ImageUrl="~/Includes/Icones/ico_Info.png" OnClick="MsgInformativo_Click" ToolTip="Ajuda" Visible="false" />
                    <asp:HiddenField ID="hdfSelecao" runat="server"></asp:HiddenField>
                    <%-- NOVO: carrega o texto da geocodificação reversa calculado
                         no preview (btnMapa_Click) até o momento real de salvar o
                         ponto (SalvarPonto, disparado por outro postback). --%>
                    <asp:HiddenField ID="hdfEnderecoAproximado" runat="server"></asp:HiddenField>
                </div>

                <%-- FASE 3: esta linha passou a ser a barra de ações do formulário e fica
                     SEMPRE visível enquanto o formulário estiver aberto.

                     Antes ela só aparecia depois de abrir o mapa - e era aí que morava o
                     único botão que gravava a resolução. Resultado: "Alterar" e "Atualizar"
                     pareciam botões do mapa, mas "Alterar" só fechava o preview e "Atualizar"
                     gravava os campos da resolução (nunca o endereço, que na Fase 2 deixou de
                     ser da resolução) - daí a sensação de que "não fazem nada".

                     Agora cada botão tem uma função única e o rótulo diz o que ele grava:
                       - "Adicionar/Atualizar Resolução" (btnAcaoMapa): só os campos da resolução
                       - "Adicionar Ponto"/"Salvar Ponto" (btnAdicionarPonto): o endereço/lat-long
                       - "Fechar Mapa" (btnMapa): só esconde o preview, sem gravar nada
                       - Exclusão da resolução: feita direto na listagem (ícone de excluir), sem botão aqui dentro

                     A visibilidade e o rótulo de cada um são definidos em
                     AjustarBotoesDoFormulario() no code-behind - não espalhar esses
                     toggles de novo entre os eventos. --%>
                <div class="row" id="divBotoesMapa" runat="server" clientidmode="Static">
                    <div class="col-100" style="text-align: center;">
                        <div style="color: #666; font-size: 0.85em; margin-bottom: 8px;">
                            Endereço, Bairro, Latitude e Longitude pertencem ao <b>ponto</b> (botão do ponto). Os demais campos pertencem à <b>resolução</b>.
                        </div>
                        <asp:Button ID="btnAcaoMapa" runat="server" CssClass="botao" Text="Adicionar Resolução" Width="175px"
                            CausesValidation="False" OnClick="btnAcao_Click" onkeypress="javascript:return handleEnter(this, event);" OnClientClick="mostrarLoading()" />
                        <asp:Button ID="btnAdicionarPonto" runat="server" CssClass="botao" Text="Adicionar Ponto" Width="150px"
                            CausesValidation="False" OnClick="btnAdicionarPonto_Click" onkeypress="javascript:return handleEnter(this, event);" OnClientClick="mostrarLoading()" Visible="false" />
                        <%-- FASE 3: aparece só durante a edição de um ponto já cadastrado;
                             cancela a edição e devolve o botão para "Adicionar Ponto". --%>
                        <asp:Button ID="btnCancelarEdicaoPonto" runat="server" CssClass="botao" Text="Cancelar Edição do Ponto" Width="190px"
                            CausesValidation="False" OnClick="btnCancelarEdicaoPonto_Click" Style="margin-left: 6px;" Visible="false" />
                        <asp:Button ID="btnMapa" runat="server" CssClass="botao" Text="Fechar Mapa" Width="120px"
                            CausesValidation="False" OnClick="btnMapa_Click" onkeypress="javascript:return handleEnter(this, event);" Visible="false" />
                        <%-- FASE 3: ID do ponto em edição (vazio = o formulário está livre
                             para adicionar um ponto novo). --%>
                        <asp:HiddenField ID="hdnIdPontoEditando" runat="server"></asp:HiddenField>
                    </div>
                </div>

                <div>
                    <div class="col-20" style="text-align: left; font-weight: bold; padding-top: 75px;">
                        Arquivo da Imagem Antes
                        <br />
                        (até 5 imagens):
                    </div>
                    <asp:HiddenField ID="hdnImgsAntes" runat="server"></asp:HiddenField>

                    <div class="col-80" style="text-align: left; display: flex; column-gap: 35px;">
                        <asp:Repeater ID="rptImagensAntes" runat="server" OnItemDataBound="rptImagens_ItemDataBound">
                            <ItemTemplate>
                                <div class="image-slot">

                                    <asp:Label runat="server" ID="lblImagem" Text="X" CssClass="image-label"></asp:Label>

                                    <asp:ImageButton runat="server" ID="btnImgPreview" Width="100px" Height="100px" Style="border: 2px solid black;" Visible="false" OnClientClick="abrirModalImagem(this); return false;"></asp:ImageButton>

                                    <asp:FileUpload ID="fileUpload" CssClass="caixa_texto_restrita image-fileupload" runat="server" accept="image/png, image/jpeg, image/jpg"></asp:FileUpload>

                                    <asp:Button ID="btnIncluirOculto" runat="server" CssClass="DataGridOcultaID upload-trigger" Text="Incluir" Width="100px" CausesValidation="False" OnClick="btnIncluirImagem_Click" autopostback="true" />

                                    <div>
                                        <asp:Button ID="btnIncluirVisivel" runat="server" CssClass="botao" Text="Incluir" Width="90px" CausesValidation="False" OnClientClick="verificarUploadImagem(this, event)" Style="min-width: 80px;" />

                                        <asp:ImageButton runat="server" ID="btnExcluirImg" Width="20px" src="../../../Includes/Icones/ico_Excluir.png" Height="20px" OnClick="btnExcluirImagem_Click" Visible="false" Style="vertical-align: middle;"></asp:ImageButton>
                                    </div>
                                </div>
                            </ItemTemplate>
                        </asp:Repeater>
                    </div>
                </div>

                <div>
                    <div class="col-20" style="text-align: left; font-weight: bold; padding-top: 75px;">
                        Arquivo da Imagem Durante
                        <br />
                        (até 5 imagens):
                    </div>
                    <asp:HiddenField ID="hdnImgsDurante" runat="server"></asp:HiddenField>

                    <div class="col-80" style="text-align: left; display: flex; column-gap: 35px;">
                        <asp:Repeater ID="rptImagensDurante" runat="server" OnItemDataBound="rptImagens_ItemDataBound">
                            <ItemTemplate>
                                <div class="image-slot">

                                    <asp:Label runat="server" ID="lblImagem" Text="X" CssClass="image-label"></asp:Label>

                                    <asp:ImageButton runat="server" ID="btnImgPreview" Width="100px" Height="100px" Style="border: 2px solid black;" Visible="false" OnClientClick="abrirModalImagem(this); return false;"></asp:ImageButton>

                                    <asp:FileUpload ID="fileUpload" CssClass="caixa_texto_restrita image-fileupload" runat="server" accept="image/png, image/jpeg, image/jpg"></asp:FileUpload>

                                    <asp:Button ID="btnIncluirOculto" runat="server" CssClass="DataGridOcultaID upload-trigger" Text="Incluir" Width="100px" CausesValidation="False" OnClick="btnIncluirImagem_Click" autopostback="true" />

                                    <div>
                                        <asp:Button ID="btnIncluirVisivel" runat="server" CssClass="botao" Text="Incluir" Width="90px" CausesValidation="False" OnClientClick="verificarUploadImagem(this, event)" Style="min-width: 80px;" />
                                        <asp:ImageButton runat="server" ID="btnExcluirImg" Width="20px" src="../../../Includes/Icones/ico_Excluir.png" Height="20px" OnClick="btnExcluirImagem_Click" Visible="false" Style="vertical-align: middle;"></asp:ImageButton>
                                    </div>
                                </div>
                            </ItemTemplate>
                        </asp:Repeater>
                    </div>
                </div>

                <div>
                    <div class="col-20" style="text-align: left; font-weight: bold; padding-top: 75px;">
                        Arquivo da Imagem Depois
                        <br />
                        (até 5 imagens):
                    </div>
                    <asp:HiddenField ID="hdnImgsDepois" runat="server"></asp:HiddenField>

                    <div class="col-80" style="text-align: left; display: flex; column-gap: 35px;">
                        <asp:Repeater ID="rptImagensDepois" runat="server" OnItemDataBound="rptImagens_ItemDataBound">
                            <ItemTemplate>
                                <div class="image-slot">

                                    <asp:Label runat="server" ID="lblImagem" Text="X" CssClass="image-label"></asp:Label>

                                    <asp:ImageButton runat="server" ID="btnImgPreview" Width="100px" Height="100px" Style="border: 2px solid black;" Visible="false" OnClientClick="abrirModalImagem(this); return false;"></asp:ImageButton>

                                    <asp:FileUpload ID="fileUpload" CssClass="caixa_texto_restrita image-fileupload" runat="server" accept="image/png, image/jpeg, image/jpg"></asp:FileUpload>

                                    <asp:Button ID="btnIncluirOculto" runat="server" CssClass="DataGridOcultaID upload-trigger" Text="Incluir" Width="100px" CausesValidation="False" OnClick="btnIncluirImagem_Click" autopostback="true" />

                                    <div>
                                        <asp:Button ID="btnIncluirVisivel" runat="server" CssClass="botao" Text="Incluir" Width="90px" CausesValidation="False" OnClientClick="verificarUploadImagem(this, event)" Style="min-width: 80px;" />
                                        <asp:ImageButton runat="server" ID="btnExcluirImg" Width="20px" src="../../../Includes/Icones/ico_Excluir.png" Height="20px" OnClick="btnExcluirImagem_Click" Visible="false" Style="vertical-align: middle;"></asp:ImageButton>
                                    </div>
                                </div>
                            </ItemTemplate>
                        </asp:Repeater>
                    </div>
                </div>

                <div>
                    <div class="col-20" style="text-align: left; font-weight: bold; padding-top: 75px;">
                        Arquivo da Imagem Complementar
                        <br />
                        (até 5 imagens):
                    </div>
                    <asp:HiddenField ID="hdnImgsComp" runat="server"></asp:HiddenField>

                    <div class="col-80" style="text-align: left; display: flex; column-gap: 35px;">
                        <asp:Repeater ID="rptImagensComp" runat="server" OnItemDataBound="rptImagens_ItemDataBound">
                            <ItemTemplate>
                                <div class="image-slot">

                                    <asp:Label runat="server" ID="lblImagem" Text="X" CssClass="image-label"></asp:Label>

                                    <asp:ImageButton runat="server" ID="btnImgPreview" Width="100px" Height="100px" Style="border: 2px solid black;" Visible="false" OnClientClick="abrirModalImagem(this); return false;"></asp:ImageButton>

                                    <asp:FileUpload ID="fileUpload" CssClass="caixa_texto_restrita image-fileupload" runat="server" accept="image/png, image/jpeg, image/jpg"></asp:FileUpload>

                                    <asp:Button ID="btnIncluirOculto" runat="server" CssClass="DataGridOcultaID upload-trigger" Text="Incluir" Width="100px" CausesValidation="False" OnClick="btnIncluirImagem_Click" autopostback="true" />

                                    <div>
                                        <asp:Button ID="btnIncluirVisivel" runat="server" CssClass="botao" Text="Incluir" Width="90px" CausesValidation="False" OnClientClick="verificarUploadImagem(this, event)" Style="min-width: 80px;" />
                                        <asp:ImageButton runat="server" ID="btnExcluirImg" Width="20px" src="../../../Includes/Icones/ico_Excluir.png" Height="20px" OnClick="btnExcluirImagem_Click" Visible="false" Style="vertical-align: middle;"></asp:ImageButton>
                                    </div>
                                </div>
                            </ItemTemplate>
                        </asp:Repeater>
                    </div>
                </div>

                <%-- HiddenField utilizado para salvar atualizar as imagens de algum dos campos --%>
                <asp:HiddenField ID="hdnAtualizarImagem" runat="server" Value="nao" />

            </div>

            <%-- Modal para clique no mapa --%>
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

            <%-- Modal para clique no mapa --%>
            <div id="modalMapaImagem" class="modal" style="overflow: auto;">
                <div class="modal-content" style="position: absolute; top: 30px;">
                    <span class="modal-close" onclick="closeModalImagem()">×</span>
                    <div class="modal-header" id="modalMapaHeaderImagem">
                        <label id="tituloModalImagem" style="font-size: 14px;">Imagem</label>
                    </div>
                    <div class="col-100" style="text-align: center; font-weight: bold;">
                        <img id="imgModal" src="" />
                    </div>
                </div>
            </div>

            <%-- Funções para os seletores de imagens --%>
            <script>
                function verificarUploadImagem(botaoClicado, event) {
                    event.preventDefault();

                    // Encontra o 'div' pai que contém todos os elementos deste slot de imagem.
                    const container = botaoClicado.closest('.image-slot');
                    if (!container) {
                        console.error("Não foi possível encontrar o container '.image-slot'.");
                        return;
                    }

                    // Dentro do container, encontra o label e o botão de upload real (que está oculto).
                    const label = container.querySelector('.image-label');
                    const botaoUploadReal = container.querySelector('.upload-trigger');

                    if (!label || !botaoUploadReal) {
                        console.error("Não foi possível encontrar o label ou o botão de upload dentro do slot.");
                        return;
                    }

                    // A lógica continua a mesma
                    if (window.getComputedStyle(label).display === "none") {
                        confirmarSubstituicao(botaoUploadReal);
                    } else {
                        botaoUploadReal.click();
                    }
                };

                async function confirmarSubstituicao(botaoElement) {
                    const hdnAtualizarImagem = document.getElementById("<%= hdnAtualizarImagem.ClientID %>");
                    if (!hdnAtualizarImagem) {
                        console.error("Elemento oculto 'hdnAtualizarImagem' não foi encontrado.");
                        return;
                    }

                    const result = await Swal.fire({
                        title: 'Deseja substituir a imagem atual?',
                        text: 'Após clicar em "Sim", não será possível recuperar a imagem anterior.',
                        icon: 'warning',
                        showCancelButton: true,
                        confirmButtonColor: '#3085d6',
                        cancelButtonColor: '#d33',
                        confirmButtonText: 'Sim',
                        cancelButtonText: 'Não'
                    });

                    if (result.isConfirmed) {
                        hdnAtualizarImagem.value = "sim";
                        // __doPostBack é uma função específica do ASP.NET Web Forms
                        __doPostBack('btnConfirmar', '');
                        botaoElement.click();
                    } else {
                        hdnAtualizarImagem.value = "nao";
                        // Opcional: notificar o usuário que a ação foi cancelada.
                        Swal.fire('Cancelado', 'A imagem não foi alterada.', 'info');
                    }
                };
            </script>

            <%-- Funções do Status (substitui o antigo slider de Progresso) --%>
            <script>
                // Mapa de cor semafórica + valor legado de PER_PROGRESSO (mantido só pra não deixar a coluna antiga órfã)
                var STATUS_MAP = {
                    'Aguardando': { cor: '#c0392b', progresso: 0 },
                    'Em andamento': { cor: '#e67e22', progresso: 50 },
                    'Concluído': { cor: '#27ae60', progresso: 100 }
                };

                function atualizarBolinhaStatus(valor) {
                    var bolinha = document.getElementById('statusBolinha');
                    // Na listagem o formulario nao e renderizado (divEditar.Visible=false): sem a bolinha nao ha o que atualizar.
                    // Antes, o TypeError aqui abortava TODO o bloco de scripts do postback (inclusive a confirmacao de exclusao).
                    if (!bolinha) { return; }
                    var progresso = document.getElementById('<%= hdnProgresso.ClientID %>');
                    var info = STATUS_MAP[valor];
                    if (info) {
                        bolinha.style.background = info.cor;
                        if (progresso) { progresso.value = info.progresso; }
                    } else {
                        bolinha.style.background = '#ccc';
                        if (progresso) { progresso.value = ''; }
                    }
                }

                // Torna acessível globalmente (usada por RegisterStartupScript do server ao carregar edição)
                window.atualizarBolinhaStatus = atualizarBolinhaStatus;

                document.addEventListener('DOMContentLoaded', function () {
                    var ddl = document.getElementById('<%= ddlStatus.ClientID %>');
                    if (ddl) {
                        atualizarBolinhaStatus(ddl.value);
                    }
                });
            </script>

            <%-- CEP DIGITAL (Plus Code): biblioteca oficial do Google + conversão para lat/long --%>
            <script src="<%= ResolveUrl("~/Includes/Plus_Code/openlocationcode.js") %>"></script>
            <script src="<%= ResolveUrl("~/Includes/Plus_Code/plus_code_form.js") %>"></script>
            <script>
                PlusCodeForm.configurar({
                    modo: 'A',   // so preenche latitude/longitude; o ponto e conferido no Ver Mapa e gravado pelo Adicionar/Salvar Ponto (fluxo LATLONG)
                    latId: '<%= txtLatitude.ClientID %>',
                    lngId: '<%= txtLongitude.ClientID %>',
                    textoGravar: '(clique em Ver Mapa para conferir o ponto)',
                    // Aqui um endereço digitado tem prioridade sobre as coordenadas (DetectarTpoGeometriaPonto):
                    // ao converter o Cep Digital, o endereço digitado é descartado (com confirmação), senão o ponto
                    // gravado seria o do endereço e não o do código.
                    limparIds: ['<%= txtDscEndereco.ClientID %>', '<%= txtNumLogradouro.ClientID %>', '<%= txtCodLog.ClientID %>'],
                    avisoLimpar: 'O endereço digitado será descartado e o ponto passará a ser o do Cep Digital. Continuar?',
                    // Na tela de exclusao o formulario e so leitura: esconde o campo.
                    esconderSe: function () {
                        var tipo = document.getElementById('ContentPlaceHolder1_txtTipo');
                        return !!tipo && tipo.value === 'Deletar';
                    }
                });
            </script>

            <script>
                // Ponto definido SO por coordenadas/Cep Digital (sem endereco digitado) -> "Ver Mapa" abre direto em Latitude/Longitude
                // e "Adicionar Ponto" fica oculto ate o mapa ser aberto (espelha DetectarTpoGeometriaPonto/CoordenadaPreenchida do servidor).
                function coordenadaOk(v) {
                    v = (v || '').trim();
                    return !(v === '' || v === '-23,' || v === '-46,') && v.length >= 6;
                }
                function pontoSoPorCoordenada() {
                    var end = document.getElementById('<%= txtDscEndereco.ClientID %>');
                    var lat = document.getElementById('<%= txtLatitude.ClientID %>');
                    var lng = document.getElementById('<%= txtLongitude.ClientID %>');
                    if (!lat || !lng) return false;
                    return (!end || end.value.trim() === '') && coordenadaOk(lat.value) && coordenadaOk(lng.value);
                }
                function ajustarBotaoAdicionarPonto() {
                    var btn = document.getElementById('<%= btnAdicionarPonto.ClientID %>');
                    if (!btn) return;
                    var mapaAberto = !!document.getElementById('<%= btnMapa.ClientID %>');   // "Fechar Mapa" so existe com o mapa aberto
                    btn.style.display = (!mapaAberto && pontoSoPorCoordenada()) ? 'none' : '';
                }
                // O "Converter" preenche lat/long por script (sem evento nem postback): confere a cada 300 ms.
                setInterval(ajustarBotaoAdicionarPonto, 300);
                ajustarBotaoAdicionarPonto();
            </script>

            <%-- Funções de mapa  --%>
            <script>
                // Ouvinte de mensagens (adicionado apenas uma vez)
                window.addEventListener("message", function (event) {
                    // Verifica se os dados enviados contêm lat e lon
                    if (event.data && event.data.lat && event.data.lon) {
                        document.getElementById('<%= txtLatitude.ClientID %>').value = event.data.lat;
                        document.getElementById('<%= txtLongitude.ClientID %>').value = event.data.lon;
                    }
                }, false);
            </script>

            <%-- Funções de abrir imagem --%>
            <script>
                function abrirModalImagem(img) {
                    document.getElementById('imgModal').src = img.src;
                    document.body.style.overflow = 'hidden';

                    // Pega o elemento principal do modal e o torna visível
                    document.getElementById('modalMapaImagem').style.display = 'flex';
                };

                function closeModalImagem() {
                    document.getElementById('modalMapaImagem').style.display = 'none';
                    document.body.style.overflow = 'auto';
                };
            </script>
        </div>
    </form>
</asp:Content>