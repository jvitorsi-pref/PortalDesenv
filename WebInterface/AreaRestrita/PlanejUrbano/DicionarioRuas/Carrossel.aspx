<%@ Page Title="" Language="C#" MasterPageFile="~/AreaRestrita/Portal.Master" AutoEventWireup="true" CodeBehind="Carrossel.aspx.cs" Inherits="WebInterface.AreaRestrita.PlanejUrbano.DicionarioRuas.Carrossel" %>
<%@ Register Assembly="CKEditor.NET" Namespace="CKEditor.NET" TagPrefix="CKEditor" %>
<%@ Register Src="~/AreaRestrita/Controles/BotaoSair.ascx" TagName="BotaoSair" TagPrefix="uc" %>
<%@ Register Src="~/AreaRestrita/Controles/BotaoVoltar.ascx" TagName="BotaoVoltar" TagPrefix="uc" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <script type="text/javascript" src="../../../ckeditor/ckeditor.js"></script>
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
<form id="frmMasterPortal" method="post" runat="server">
    
    <div id="loading" class="loadingDiv">
        <div id="loadingMessage"></div>
    </div>

    <div class="row">
        <div class="col-50" style="text-align:left;">
            <uc:BotaoVoltar ID="BotaoVoltar" runat="server" Modo="visibilidade" />
        </div>
        <div class="col-50" style="text-align:right;">
            <uc:BotaoSair runat="server" ID="BotaoSair1" />
        </div>
    </div>

    <div class="AreaNaveg">
        <div class="row" id="divListar" runat="server">
            <h2 class="Titulo" style="text-align: center;">Gerenciar Carrossel</h2>
            <div class="col-100" style="text-align: right; padding-bottom: 5px;">
                Incluir imagens novas do carrossel:
                    <asp:Button ID="btnAdicionar" runat="server" CssClass="botao" Text="Adicionar" 
                        TabIndex="2" onkeypress="javascript:return handleEnter(this, event);" 
                        AccessKey="A" CausesValidation="False" OnClick="btnAdicionar_Click" />
                </div>
                <div class="col-100" style="text-align: right; padding-bottom: 5px;">
                    <%--Datatable iniciar--%>
                    <table id="TabelaDados1" class="display DtaGrid DtaGridTable no-buttons" style="width: 100%;">
                        <thead>
                            <tr>
                                <th>Nome da Imagem</th>
                                <th>URL da Imagem</th>
                                <th>Disponível no Site</th>
                            </tr>
                        </thead>
                        <tbody>
                            <asp:Repeater ID="rptTabelaDados1" runat="server">
                                <ItemTemplate>
                                    <tr>
                                        <td><%# Eval("NOM_IMAGEM") %></td>
                                        <td><%# Eval("DSC_URL") %></td>
                                        <td style="width: 16px;">
                                            <asp:CheckBox ID="chkRowDispSite" runat="server" AutoPostBack="true" OnCheckedChanged="chkRowDispSite_CheckedChanged" onchange="mostrarLoading();"
                                                                    data-id='<%# Eval("ID") %>' Checked='<%# Eval("IND_DISPONIVEL").ToString() == "SIM" %>' />
                                        </td>
                                    </tr>
                                </ItemTemplate>
                            </asp:Repeater>
                        </tbody>
                    </table>
					<%--Datatable Final - Não incluir nenhum componente entre Datatable iniciar e final--%>

                <br />
                <div class="col-100" style="text-align: center;">
                    <asp:Button ID="bntCarrossel" runat="server" CssClass="botao" Text="Carrossel" 
                        TabIndex="4" onkeypress="javascript:return handleEnter(this, event);" 
                        AccessKey="C" CausesValidation="false" OnClick="bntCarrossel_Click" />
                </div>
            </div>
        </div>

        <div class="row" id="divEditar" runat="server">
            <h2 class="Titulo" style="text-align: center;"><br />Incluir imagem para o carrosel</h2>

            <div class="col-25" style="text-align: left; font-weight: bold; display: none">ID Imagem:</div>
            <div class="col-75" style="text-align: left; display: none">
                <asp:TextBox ID="txtIdImg" runat="server" Width="500px" CssClass="caixa_texto_menor" MaxLength="500"></asp:TextBox>
                </div>

            <div class="col-25" style="text-align: left; font-weight: bold;">Nome da Imagem:</div>
            <div class="col-75" style="text-align: left;">
                <asp:TextBox ID="txtNomImg" runat="server" Width="500px" CssClass="caixa_texto_menor" MaxLength="500" 
                    placeholder="Digite o Nome da Imagem" TabIndex="1" onkeypress="javascript:return handleEnter(this, event);"></asp:TextBox>
            </div>

            <div class="col-25" style="text-align: left; font-weight: bold;">Imagem:</div>
            <div class="col-75" style="text-align: left;">
                <asp:FileUpload ID="FileUploadImg" CssClass="caixa_texto_menor" runat="server" Style="background-color: white;"></asp:FileUpload>
                &nbsp;<asp:Button ID="btnCarregar" runat="server" CssClass="botao" Text="Carregar" CausesValidation="False" OnClick="btnCarregar_Click" />
            </div>

            <div class="col-25" style="text-align: left; font-weight: bold;">URL da Imagem:</div>
            <div class="col-75" style="text-align: left;">
                <asp:TextBox ID="txtUrlImg" runat="server" Width="500px" CssClass="caixa_texto_menor" MaxLength="500" 
                    placeholder="Insira da URL da imagem" TabIndex="1" onkeypress="javascript:return handleEnter(this, event);"></asp:TextBox>
            </div>

            <div class="col-25" style="text-align: left; font-weight: bold;">Disponível no Carrossel:</div>
            <div class="col-75" style="text-align: left;">
                <asp:DropDownList ID="ddlDisponivel" runat="server" CssClass="ComboBox" Width="300px" BackColor="white" AutoPostBack="false">
                    <asp:ListItem Value="">Selecione</asp:ListItem>
                    <asp:ListItem Value="SIM">SIM</asp:ListItem>
                    <asp:ListItem Value="NÃO">NÃO</asp:ListItem>
                </asp:DropDownList>
            </div>

            <div class="col-100" style="text-align: center;">
            <asp:Button ID="btnIncluir" runat="server" CssClass="botao" Text="Incluir"
                TabIndex="3" onkeypress="javascript:return handleEnter(this, event);" 
                AccessKey="I" CausesValidation="False" OnClick="btnIncluir_Click" />
            </div>

        </div>

        <div class="row" id="divCarrossel" runat="server">
            <div class="col-100">
                <div class="slideshow-container">
                    <!-- Full-width images with number and caption text -->
                    <div class="mySlides fade">
                        <img src="../../../../Includes/Imagens/SantoAndre.jpg" style="width: 100%" alt="" />
                    </div>

                    <asp:Label ID="lblCarrossel" runat="server"></asp:Label>

                    <!-- Next and previous buttons -->
                    <a class="prev" onclick="plusSlides(-1)" style="background-color: #48a638;">&#10094;</a>
                    <a class="next" onclick="plusSlides(1)" style="background-color: #48a638;">&#10095;</a>
                </div>
                <br />
                <!-- The dots/circles -->
                <div id="dotsContainer" style="text-align: center;"></div>
            </div>
            <div class="col-100" style="text-align: center;">
                <asp:Button ID="btnVoltarEdit" runat="server" CssClass="botao" Text="Fechar" Width="100px"
                    CausesValidation="False" OnClick="btnVoltarEdit_Click" onkeypress="javascript:return handleEnter(this, event);" />
                <asp:Button ID="btnGravar" runat="server" CssClass="botao" Text="Ok" Width="100px"
                    CausesValidation="False" OnClick="btnGravar_Click" onkeypress="javascript:return handleEnter(this, event);" />
            </div>
        </div>


        <script>
            let slideIndex = 1;
            showSlides(slideIndex);

            function plusSlides(n) {
                showSlides(slideIndex += n);
            }

            function currentSlide(n) {
                showSlides(slideIndex = n);
            }

            function showSlides(n) {
                let i;
                let slides = document.getElementsByClassName("mySlides");
                let dotsContainer = document.getElementById("dotsContainer");
                if (n > slides.length) { slideIndex = 1 }
                if (n < 1) { slideIndex = slides.length }

                for (i = 0; i < slides.length; i++) {
                    slides[i].style.display = "none";
                }

                dotsContainer.innerHTML = '';

                for (i = 0; i < slides.length; i++) {
                    let dot = document.createElement("span");
                    dot.className = "dotDic";
                    dot.setAttribute("onclick", `currentSlide(${i + 1})`);
                    dotsContainer.appendChild(dot);
                }

                slides[slideIndex - 1].style.display = "block";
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
