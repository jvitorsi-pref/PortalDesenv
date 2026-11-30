<%@ Page Title="" Language="C#" MasterPageFile="~/AreaRestrita/Portal.Master" AutoEventWireup="true" CodeBehind="DadosLogradouro.aspx.cs" Inherits="WebInterface.AreaRestrita.PlanejUrbano.DicionarioRuas.DadosLogradouro" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>
<%@ Register Src="~/AreaRestrita/Controles/BotaoSair.ascx" TagName="BotaoSair" TagPrefix="uc" %>
<%@ Register Src="~/AreaRestrita/Controles/BotaoVoltar.ascx" TagName="BotaoVoltar" TagPrefix="uc" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <style>
        .botoesDataGrid{
            transform: translate(150%, 0%);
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
        <div class="col-100" style="text-align: center;">
                <asp:Label CssClass="Titulo" ID="lblTitulo" runat="server"></asp:Label>

            <div class="row" id="divListar" runat="server">
                <div class="col-100" style="text-align: right;">
                    <%--Datatable iniciar--%>
                    <table id="TabelaDados1" class="display DtaGrid DtaGridTable" data-hf-acao="<%= hfAcao1.ClientID %>" data-hf-id="<%= hfIdRegistro1.ClientID %>" data-botao="<%= btnTabelaDados1.ClientID %>" style="width: 100%;">
                        <thead>
                            <tr>
                                <th class="no-sort coluna-icone"></th> <!-- Editar -->
                                <th>Código do logradouro</th>
                                <th>Nome do logradouro</th>
                                <th>Bairros do logradouro</th>
                                <th>TAGS</th>
                            </tr>
                        </thead>
                        <tbody>
                            <asp:Repeater ID="rptTabelaDados1" runat="server">
                                <ItemTemplate>
                                    <tr data-id='<%# Eval("COD_LOGRADOURO") %>'>
                                        <td><img src="../../../Includes/Icones/ico_Editar.png" class="action-icon" data-action="editar" title="Editar" style="cursor:pointer;" /></td>
                                        <td><%# Eval("COD_LOGRADOURO") %></td>
                                        <td><%# Eval("NOME_LOGRAD_COMPLETO") %></td>
                                        <td><%# Eval("DSC_BAIRROS") %></td>
                                        <td><%# Eval("DSC_TAGS") %></td>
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
                <div class="col-100" style="text-align: right; padding-top: 5px;font-size:14px;">
                    <asp:Label ID="lblTotalComTexto" runat="server"></asp:Label>
                    <br />
                    <asp:Label ID="lblTotalSemTexto" runat="server"></asp:Label>
                    <br /><br />
                </div>
            </div>

            <div class="row" id="divEditar" runat="server">
                <div class="col-25" style="text-align: left; font-weight: bold; display: none;">ID:</div>
                <div class="col-75" style="text-align: left; display: none;">
                    <asp:TextBox ID="txtID" runat="server" Width="500px" CssClass="caixa_texto_menor" MaxLength="500"></asp:TextBox>
                </div>

                <div>
                    <div class="col-25" style="text-align: left; font-weight: bold;">Nome do Logradouro:</div>
                    <div class="col-75" style="text-align: left;">
                        <asp:TextBox ID="txtNomLog" runat="server" Width="750px" CssClass="caixa_texto_menor" 
                            OnTextChanged="txtNomLog_TextChanged" MaxLength="500" placeholder="Digite o nome" TabIndex="3" 
                            onkeypress="javascript:return handleEnter(this, event);"></asp:TextBox>
                        <cc1:AutoCompleteExtender ID="AutoCompleteExtender1" TargetControlID="txtNomLog" runat="server"
                            ServiceMethod="GetCompletionLogradouro" UseContextKey="True" />
                        <asp:TextBox ID="txtCodLog" runat="server" Visible="false"></asp:TextBox>
                    </div>
                </div>

                <div>
                    <div class="col-25" style="text-align: left; font-weight: bold;">Historia:</div>
                    <div class="col-75" style="text-align: left;">
                        <asp:TextBox ID="txtHistoria" runat="server" Width="750px" MaxLength="4000"
                            CssClass="caixa_texto_menor" Height="200px" TextMode="MultiLine"
                            placeholder="Breve descrição da historia do logradouro acima informado."></asp:TextBox>
                        <asp:TextBox ID="txtTipo" runat="server" Visible="false"></asp:TextBox>
                    </div>
                </div>

                <div>
                    <div class="col-25" style="text-align: left; font-weight: bold;">Fonte:</div>
                    <div class="col-75" style="text-align: left;">
                        <asp:TextBox ID="txtFonte" runat="server" Width="750px" CssClass="caixa_texto_menor" Height="200px" 
                            MaxLength="4000" placeholder="Digite as Fontes" TabIndex="2" TextMode="MultiLine"
                            onkeypress="javascript:return handleEnter(this, event);"></asp:TextBox>
                    </div>
                </div>

                <div>
                    <div class="col-25" style="text-align: left; font-weight: bold;">Tags:</div>
                    <div class="col-75" style="text-align: left;">
                        <asp:TextBox ID="txtTags" runat="server" Width="500px" CssClass="caixa_texto_menor" 
                            MaxLength="2000" placeholder="Digite as Tags" TabIndex="4" 
                            onkeypress="javascript:return handleEnter(this, event);"></asp:TextBox>
                    </div>

                    <div class="col-100" style="text-align: center;">
                        <asp:Button ID="btnAcao" runat="server" CssClass="botao" Text="Acao" Style="margin-left: 10px; padding: 10px; height: auto; cursor: pointer;"
                            TabIndex="5" onkeypress="javascript:return handleEnter(this, event);" AccessKey="M" OnClick="btnAcao_Click" />
                    </div>

                    <div class="col-100" style="text-align: right;">
                        <h2 class="Titulo" style="text-align: center;">
                            <br />
                            Imagens Carrossel</h2>
                        <div class="col-100" style="display: flex; justify-content: center; align-items: center;">
                            Clique para adicionar uma nova imagem:
                            <asp:Button ID="btnAddImg" runat="server" CssClass="botao" Text="Adicionar" Style="margin-left: 10px; padding: 10px; height: auto; cursor: pointer;"
                                onkeypress="javascript:return handleEnter(this, event);" CausesValidation="False" TabIndex="3" OnClick="btnAddImg_Click" 
                                AccessKey="A" ToolTip="Adicionar Imagem (Alt + A)" />
                        </div>
                        <%--Datatable iniciar--%>
                        <table id="TabelaDados2" class="display DtaGrid DtaGridTable no-buttons" data-hf-acao="<%= hfAcao2.ClientID %>" data-hf-id="<%= hfIdRegistro2.ClientID %>" data-botao="<%= btnTabelaDados2.ClientID %>" style="width: 100%;">
                            <thead>
                                <tr>
                                    <th class="no-sort coluna-icone"></th> <!-- Editar -->
                                    <th class="no-sort coluna-icone"></th> <!-- Excluir -->
                                    <th>Código do logradouro</th>
                                    <th>URL da Imagem</th> 
                                    <th>Nome da Imagem</th>
                                    <th>Nome do Logradouro</th>
                                    <th>Disponível no Site</th>
                                </tr>
                            </thead>
                            <tbody>
                                <asp:Repeater ID="rptTabelaDados2" runat="server">
                                    <ItemTemplate>
                                        <tr data-id='<%# Eval("ID") %>'>
                                            <td><img src="../../../Includes/Icones/ico_Editar.png" class="action-icon" data-action="editar" title="Editar" style="cursor:pointer;" /></td>
                                            <td><img src="../../../Includes/Icones/ico_Excluir.png" class="action-icon" data-action="excluir" title="Excluir" style="cursor:pointer;" /></td>
                                            <td><%# Eval("COD_LOGRADOURO") %></td>
                                            <td><%# Eval("DSC_URL") %></td>
                                            <td><%# Eval("NOM_IMAGEM") %></td>
                                            <td><%# Eval("NOME_LOGRAD_COMPLETO") %></td>
                                            <td style="width: 16px;">
                                                <asp:CheckBox ID="chkRowDispSite" runat="server" AutoPostBack="true" OnCheckedChanged="chkRowDispSite_CheckedChanged" onchange="mostrarLoading();"
                                                                        data-id='<%# Eval("ID") %>' Checked='<%# Eval("IND_DISPONIVEL").ToString() == "SIM" %>' />
                                            </td>
                                        </tr>
                                    </ItemTemplate>
                                </asp:Repeater>
                            </tbody>
                        </table>
                        <asp:HiddenField ID="hfAcao2" runat="server" />
                        <asp:HiddenField ID="hfIdRegistro2" runat="server" />
                        <asp:Button ID="btnTabelaDados2" runat="server" OnClick="btnTabelaDados2_Click" style="display:none;" />
					    <%--Datatable Final - Não incluir nenhum componente entre Datatable iniciar e final--%>
                        <br />
                        <asp:Label ID="lblTotalImg" runat="server" Font-Bold="true"></asp:Label>
                        <asp:TextBox ID="txtPaginacaoImg" runat="server" Visible="false"></asp:TextBox>
                    </div>
                    <div class="col-100" style="text-align: center;">
                        <asp:Button ID="btnCarrossel" runat="server" CssClass="botao" Text="Carrossel"
                            TabIndex="5" onkeypress="javascript:return handleEnter(this, event);" AccessKey="M" CausesValidation="False" Style="padding: 15px; height: auto;" OnClick="btnCarrossel_Click" />
                    </div>
                </div>
            </div>

            <div class="row" id="divAdicionarImagens" runat="server">
                <div class="col-100">
                    <div class="col-25" style="text-align: left; font-weight: bold; display: none;">ID Imagem:</div>
                    <div class="col-75" style="text-align: left; display: none;">
                        <asp:TextBox ID="txtIdImg" runat="server" Width="500px" CssClass="caixa_texto_menor" MaxLength="500"></asp:TextBox>
                    </div>

                    <div class="col-25" style="text-align: left; font-weight: bold; display: none;">CodLog da Imagem:</div>
                    <div class="col-75" style="text-align: left; display: none;">
                        <asp:TextBox ID="txtCodLogImg" runat="server" Width="500px" CssClass="caixa_texto_menor" MaxLength="500" placeholder="Digite o Nome da Imagem" TabIndex="1" onkeypress="javascript:return handleEnter(this, event);"></asp:TextBox>
                    </div>

                    <div class="col-25" style="text-align: left; font-weight: bold;">Nome da Imagem:</div>
                    <div class="col-75" style="text-align: left;">
                        <asp:TextBox ID="txtNomImg" runat="server" Width="500px" CssClass="caixa_texto_menor" MaxLength="500" placeholder="Digite o Nome da Imagem" TabIndex="1" onkeypress="javascript:return handleEnter(this, event);"></asp:TextBox>
                    </div>

                    <div class="col-25" style="text-align: left; font-weight: bold;">Arquivo da Imagem:</div>
                    <div class="col-75" style="text-align: left;">
                        <asp:FileUpload ID="FileUploadImg" CssClass="caixa_texto_menor" runat="server" Style="background-color: white"></asp:FileUpload>
                        &nbsp;<asp:Button ID="btnCarregar" runat="server" CssClass="botao" Text="Carregar" CausesValidation="False" Style="padding: 15px; height: auto;" OnClick="btnCarregar_Click" />
                    </div>

                    <div class="col-25" style="text-align: left; font-weight: bold; display: none">URL da Imagem:</div>
                    <div class="col-75" style="text-align: left; display: none">
                        <asp:TextBox ID="txtUrlImg" runat="server" Width="500px" CssClass="caixa_texto_menor" MaxLength="500" placeholder="" TabIndex="1" onkeypress="javascript:return handleEnter(this, event);"></asp:TextBox>
                    </div>

                    <div class="col-25" style="text-align: left; font-weight: bold;">Disponível no Carrossel:</div>
                    <div class="col-75" style="text-align: left;">
                        <asp:DropDownList ID="ddlDisponivel" runat="server" CssClass="ComboBox" Width="300px" BackColor="white" AutoPostBack="false">
                            <asp:ListItem Value="">Selecione</asp:ListItem>
                            <asp:ListItem Value="SIM">SIM</asp:ListItem>
                            <asp:ListItem Value="NÃO">NÃO</asp:ListItem>
                        </asp:DropDownList>
                    </div>

                    <div class="col-25" style="text-align: left; font-weight: bold;">Descrição da Imagem:</div>
                    <div class="col-75" style="text-align: left;">
                        <asp:TextBox ID="txtDscImg" runat="server" Width="500px" CssClass="caixa_texto_menor" MaxLength="500" placeholder="Digite a Descrição da Imagem" TabIndex="1" onkeypress="javascript:return handleEnter(this, event);"></asp:TextBox>
                    </div>
                </div>
                <div class="col-100" style="text-align: center;">
                    <asp:Button ID="btnAcaoImg" runat="server" CssClass="botao" Text="Acao"
                        TabIndex="5" onkeypress="javascript:return handleEnter(this, event);" AccessKey="M" CausesValidation="False" Style="padding: 15px; height: auto; cursor: pointer;" OnClick="btnAcao_Click" />
                    <asp:Button ID="btnExcluir" runat="server" CssClass="DataGridOcultaID" Text="Excluir" Width="100px"
                        CausesValidation="False"  Style="padding: 15px; height: auto; cursor: pointer;" OnClick="btnExcluir_Click" />
                    <asp:Button ID="btnConfirmar" runat="server" CssClass="botao" Text="Excluir" Width="100px"
                        CausesValidation="False"  Style="padding: 15px; height: auto; cursor: pointer;" OnClientClick="return ConfirmacaoExcluir();" />
                    <asp:HiddenField ID="txtConfirmacao" runat="server"></asp:HiddenField>
                </div>
            </div>

            <div class="row" id="divCarrossel" runat="server">
                <div class="col-100">
                    <div class="containerImg">
                        <div class="MaxImages">
                            <%--<div class='ImgCarrossel'>--%>
                            <!-- Full-width images with number and caption text -->
                            <asp:Label ID="lblCarrossel" runat="server"></asp:Label>
                            <%--</div>--%>
                        </div>
                        <!-- Next and previous buttons -->
                        <a class="ImgAnterior control" style="background-color: #48a638;">&#10094;</a>
                        <a class="ImgProxima control" style="background-color: #48a638;">&#10095;</a>
                    </div>
                    <br />
                </div>
                <div id="imagemAmpliada" class="imagem-ampliada" onclick="fecharImagem()">
                    <img id="imagemAmpliadaSrc">
                </div>
                <div class="col-100" style="text-align: center;">
                    <asp:Button ID="btnFechar" runat="server" CssClass="botao" Text="Fechar" Style="padding: 15px; height: auto; cursor: pointer;" OnClick="btnFechar_Click" 
                        TabIndex="5" onkeypress="javascript:return handleEnter(this, event);" AccessKey="M" CausesValidation="False" />
                </div>
            </div>
        </div>
    </div>

    <asp:HiddenField id="hdnPesquisaGrid" runat="server" />

    <script>
        function ConfirmacaoExcluir() {
            const TxtConfirmacao = document.getElementById("<%= txtConfirmacao.ClientID %>");
            const botao = document.getElementById('<%= btnExcluir.ClientID %>');
            if (TxtConfirmacao) {
                Swal.fire({
                    title: 'Tem Certeza?',
                    text: 'Após clicar em Excluir, não será possível recuperar os dados.',
                    icon: 'warning',
                    showCancelButton: true,
                    confirmButtonColor: '#3085d6',
                    cancelButtonColor: '#d33',
                    confirmButtonText: 'Sim, deletar!',
                    cancelButtonText: 'Cancelar'
                }).then((result) => {
                    if (result.isConfirmed) {
                        TxtConfirmacao.value = "Sim";
                        __doPostBack('btnConfirmar', '');
                        botao.click();
                    } else if (result.dismiss) {
                        TxtConfirmacao.value = "Nao";
                        __doPostBack('btnConfirmar', '');
                        botao.click();
                    }
                });
            } else {
                alert("Elemento não encontrado.");
            }
            return false;
        }
    </script>
    <script> 
        const controls = document.querySelectorAll(".control");
        let currentItem = 0;
        const items = document.querySelectorAll(".image-item");
        const maxItems = items.length;

        controls.forEach((control) => {
            control.addEventListener("click", () => {
                const isLeft = control.classList.contains("ImgAnterior");

                if (isLeft) {
                    currentItem -= 1;
                } else {
                    currentItem += 1;
                }

                if (currentItem >= maxItems) {
                    currentItem = 0;
                }
                if (currentItem < 0) {
                    currentItem = maxItems - 1;
                }

                items[currentItem].scrollIntoView({
                    behavior: "smooth",
                    inline: "center"
                });

            });
        });

        function ampliarImagem(element) {
            // Obtém o caminho da imagem
            let caminhoImagem = element.src;

            // Define o caminho da imagem ampliada
            document.getElementById('imagemAmpliadaSrc').src = caminhoImagem;

            // Exibe a imagem ampliada
            document.getElementById('imagemAmpliada').style.display = 'flex';

            // Aplica o desfoque ao restante da página
            document.querySelector('.container').style.filter = 'blur(5px)';
        }

        function fecharImagem() {
            // Esconde a imagem ampliada
            document.getElementById('imagemAmpliada').style.display = 'none';

            // Remove o desfoque da página
            document.querySelector('.container').style.filter = 'none';
        }
    </script>
    <script>
        function focusOnEnter(event, targetId) {
            if (event.key === "Enter") {
                event.preventDefault(); // Impede o envio padrão do formulário
                document.getElementById(targetId).focus(); // Foca no botão de pesquisa
            }
        }
    </script>
    <script type="text/javascript">
        function verificaLimiteCheckboxes() {
            var checkboxes = document.querySelectorAll('.chkRowDispSite');
            var countChecked = 0;

            for (var i = 0; i < checkboxes.length; i++) {
                if (checkboxes[i].checked) {
                    countChecked++;
                }
            }

            return countChecked;
        }
    </script>
    <script>
        function atualizarDropDownList(checkbox) {
            var ddlDisponivel = document.getElementById('<%= ddlDisponivel.ClientID %>');

            // Se o checkbox foi marcado, atualiza o DropDownList para "SIM", caso contrário, para "NÃO"
            if (checkbox.checked) {
                ddlDisponivel.value = "SIM";
            } else {
                ddlDisponivel.value = "NÃO";
            }
        }
    </script>

</div>
</form>
</asp:Content>
