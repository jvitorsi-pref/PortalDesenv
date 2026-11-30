<%@ Page Title="" Language="C#" MasterPageFile="~/AreaRestrita/Portal.Master" AutoEventWireup="true" CodeBehind="MeusMetadadosEditar.aspx.cs" Inherits="WebInterface.AreaRestrita.Metadados.MeusMetadadosEditar" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>
<%@ Register Src="~/AreaRestrita/Controles/BotaoSair.ascx" TagName="BotaoSair" TagPrefix="uc" %>
<%@ Register Src="~/AreaRestrita/Controles/BotaoVoltar.ascx" TagName="BotaoVoltar" TagPrefix="uc" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
<form id="frmMasterPortal" method="post" runat="server">
    <asp:ScriptManager ID="ScriptManager1" runat="server" EnablePageMethods="true"></asp:ScriptManager>

    <div class="row">
        <div class="col-50" style="text-align:left;">
            <uc:BotaoVoltar ID="BotaoVoltar1" runat="server" Destino="~/AreaRestrita/Metadados/MeusMetadadosListar.aspx" Modo="redirect" />
        </div>
        <div class="col-50" style="text-align:right;">
            <uc:BotaoSair runat="server" ID="BotaoSair1" />
        </div>
    </div>

    <div class="row" style="background-color:#fff;">
        <h2 Class="Titulo" style="text-align:center;">
            <br />
            <asp:Label CssClass="Titulo" ID="lblTitulo" runat="server" Text="Editar Metadado"></asp:Label></h2>

        <div class="row" style="background-color:#f8f4de;border:solid 1px #a90c0c;">

        <div class="row" style="background-color:#f8f4de;">
            <div class="col-100" style="text-align:left;">
                O que são Metadados
                <asp:ImageButton id="Msg1" runat='server' ImageUrl="~/Includes/Icones/ico_Info.png"  
                    OnClick="Msg1_Click" ToolTip="Ajuda" />

            </div>
        </div>

        <div class="row" style="background-color:#f8f4de;">
	        <div class="col-100" style="text-align:left;"><b>Tema - </b>
                <asp:Label ID="lblTema" runat="server" CssClass="label"></asp:Label>
                <asp:TextBox ID="txtID" runat="server" Visible="false"></asp:TextBox>
	        </div>
        </div>

        <div class="row" style="background-color:#f8f4de;">
	        <div class="col-100" style="text-align:left;"><b>Camada - </b>
                <asp:Label ID="lblCamada" runat="server" CssClass="label"></asp:Label>
	        </div>
        </div>

        <div class="row" style="background-color:#f8f4de;">
	        <div class="col-100" style="text-align:left;"><b>Situação - </b>
                <asp:Label ID="lblStatusMetadado" runat="server" CssClass="label"></asp:Label>
	        </div>
        </div>

        </div>
        <br />
        <div class="row" style="background-color:#f4f4f4;border:solid 1px #045127;">

        <div class="row" style="background-color:#f4f4f4;">
	        <div class="col-25" style="text-align:left;font-weight:bold;">Data
                <asp:ImageButton id="Msg2" runat='server' ImageUrl="~/Includes/Icones/ico_Info.png"  OnClick="Msg2_Click"
                ToolTip="Ajuda" />
	        </div>
	        <div class="col-75" style="text-align:left;">
                <asp:TextBox ID="txtCitacaoData" runat="server" Width="100px" onkeyup="formataData(this,event)" MaxLength="10"
                    CssClass="caixa_texto_menor"></asp:TextBox>
                <cc1:CalendarExtender id="CalendarExtender1" runat="server" TargetControlID="txtCitacaoData" Format="dd/MM/yyyy"></cc1:CalendarExtender>
	        </div>
        </div>

        <div class="row" style="background-color:#f4f4f4;">
	        <div class="col-25" style="text-align:left;font-weight:bold;">Tipo de Data
                <asp:ImageButton id="Msg3" runat='server' ImageUrl="~/Includes/Icones/ico_Info.png"  OnClick="Msg3_Click"
                ToolTip="Ajuda" />
	        </div>
	        <div class="col-75" style="text-align:left;"> 
                <asp:dropdownlist id="ddlCitacaoTipoData" runat="server" cssclass="ComboBox" datatextfield="DSC"
                datavaluefield="COD" width="300px" autopostback="false">
                </asp:dropdownlist>
	        </div>
        </div>

        <div class="row" style="background-color:#f4f4f4;">
	        <div class="col-25" style="text-align:left;font-weight:bold;">Resumo
                <asp:ImageButton id="Msg4" runat='server' ImageUrl="~/Includes/Icones/ico_Info.png"  OnClick="Msg4_Click"
                ToolTip="Ajuda" />
	        </div>
	        <div class="col-75" style="text-align:left;">
                <asp:TextBox ID="txtCitacaoResumo" runat="server" Width="500px" MaxLength="1000"  
                CssClass="caixa_texto_menor" Height="200px" TextMode="MultiLine" 
                placeholder="Breve resumo sobre o conteúdo da camada. O resumo deve sintetizar os aspectos fundamentais do recurso em termos de conteúdo."></asp:TextBox>
	        </div>
        </div>

        <div class="row" style="background-color:#f4f4f4;">
	        <div class="col-100 Subtitulo" style="text-align:left;margin-left:0;">SETOR RESPONSÁVEL PELA CAMADA
                <asp:ImageButton id="Msg5" runat='server' ImageUrl="~/Includes/Icones/ico_Info.png"  OnClick="Msg5_Click"
                ToolTip="Ajuda" />
	        </div>
        </div>

        <div class="row" style="background-color:#f4f4f4;">
	        <div class="col-25" style="text-align:left;font-weight:bold;">Setor
                <asp:ImageButton id="Msg6" runat='server' ImageUrl="~/Includes/Icones/ico_Info.png"  OnClick="Msg6_Click"
                ToolTip="Ajuda" />
	        </div>
	        <div class="col-75" style="text-align:left;">
                <asp:TextBox ID="txtRespNome" runat="server" Width="400px" CssClass="caixa_texto_menor"
                    placeholder="Nome do setor ou área responsável pelos dados"></asp:TextBox>
	        </div>
        </div>

        <div class="row" style="background-color:#f4f4f4;">
	        <div class="col-25" style="text-align:left;font-weight:bold;">E-mail
                <asp:ImageButton id="Msg7" runat='server' ImageUrl="~/Includes/Icones/ico_Info.png"  OnClick="Msg7_Click"
                ToolTip="Ajuda" />
	        </div>
	        <div class="col-75" style="text-align:left;">
                <asp:TextBox ID="txtRespEmail" runat="server" Width="400px" CssClass="caixa_texto_menor"
                    placeholder="E-mail do responsável"></asp:TextBox>
	        </div>
        </div>


        <div class="row" style="background-color:#f4f4f4;">
	        <div class="col-100 Subtitulo" style="text-align:left;margin-left:0;">PALAVRAS-CHAVES DESCRITIVAS</div>
        </div>

        <div class="row" style="background-color:#f4f4f4;">
	        <div class="col-25" style="text-align:left;font-weight:bold;">Tipo de Palavra-Chave</div>
	        <div class="col-75" style="text-align:left;">
                <asp:Label ID="lblPalavraChaveTipo" runat="server" CssClass="label"></asp:Label>
	        </div>
        </div>

        <div class="row" style="background-color:#f4f4f4;">
	        <div class="col-25" style="text-align:left;font-weight:bold;">Palavras-Chave
                <asp:ImageButton id="Msg8" runat='server' ImageUrl="~/Includes/Icones/ico_Info.png"  OnClick="Msg8_Click"
                ToolTip="Ajuda" />
	        </div>
	        <div class="col-75" style="text-align:left;">
                <asp:TextBox ID="txtPalavraChaveDesc" runat="server" Width="500px" MaxLength="1000"  
                CssClass="caixa_texto_menor" Height="120px" TextMode="MultiLine" 
                    placeholder="Escreva pelo menos três palavras-chave que ajudam a identificar as informações da camada, separadas por 'ponto e virgula'."></asp:TextBox>
	        </div>
        </div>

        </div>
        <br />
        <div class="row" style="background-color:#f4f4f4;border:solid 1px #045127;">

        <div class="row" style="background-color:#f4f4f4;">
	        <div class="col-25" style="text-align:left;font-weight:bold;">Descrição Detalhada
                <asp:ImageButton id="Msg9" runat='server' ImageUrl="~/Includes/Icones/ico_Info.png"  OnClick="Msg9_Click"
                ToolTip="Ajuda" />
	        </div>
	        <div class="col-75" style="text-align:left;">
                <asp:TextBox ID="txtQualidadeDeclaracao" runat="server" Width="500px" MaxLength="1000"  
                CssClass="caixa_texto_menor" Height="200px" TextMode="MultiLine"
                placeholder="Informação sobre os processos ou dados de base utilizados na construção dos dados especificados no âmbito, ou declaração relativa à ausência de conhecimento sobre o histórico. A 'Descrição Detalhada' é a descrição geral sobre o conhecimento do produtor sobre o histórico de produção da camada. Na 'Descrição Detalhada' os processos e fontes de dados podem ser descritos textualmente."></asp:TextBox>
	        </div>
        </div>

        </div>
        <br />
        <div class="row" style="background-color:#f4f4f4;border:solid 1px #045127;">
        <div class="row" style="background-color:#f4f4f4;">
	        <div class="col-25" style="text-align:left;font-weight:bold;">Frequência de manutenção
                <asp:ImageButton id="Msg10" runat='server' ImageUrl="~/Includes/Icones/ico_Info.png"  OnClick="Msg10_Click"
                ToolTip="Ajuda" />
	        </div>
	        <div class="col-75" style="text-align:left;">
                <asp:dropdownlist id="ddlManutFrequencia" runat="server" cssclass="ComboBox" datatextfield="DSC"
                datavaluefield="COD" width="300px" autopostback="false">
                </asp:dropdownlist>
	        </div>
        </div>

        </div>
        <br />
        <div class="row" style="background-color:#f4f4f4;border:solid 1px #045127;">
            <div class="col-100 Subtitulo" style="text-align:left;margin-left:0;">SOBRE O RESPONSÁVEL POR ESTE FORMULÁRIO (METADADO
                <asp:ImageButton id="Msg11" runat='server' ImageUrl="~/Includes/Icones/ico_Info.png"  OnClick="Msg11_Click"
                ToolTip="Ajuda" />)
                <br /><h1 class="SubSubtitulo" style="font-size:14px;">Essas informações não serão disponibilizadas, é apenas para a equipe SIGA</h1>
            </div>

        <div class="row" style="background-color:#f4f4f4;">
	        <div class="col-25" style="text-align:left;font-weight:bold;">Nome
                <asp:ImageButton id="Msg12" runat='server' ImageUrl="~/Includes/Icones/ico_Info.png"  OnClick="Msg12_Click"
                ToolTip="Ajuda" />
	        </div>
	        <div class="col-75" style="text-align:left;">
                <asp:TextBox ID="txtMetametaNome" runat="server" Width="400px"
                    placeholder="Nome do responsável pelos dados" CssClass="caixa_texto_menor"></asp:TextBox>
	        </div>
        </div>

        <div class="row" style="background-color:#f4f4f4;">
	        <div class="col-25" style="text-align:left;font-weight:bold;">E-mail
                <asp:ImageButton id="Msg13" runat='server' ImageUrl="~/Includes/Icones/ico_Info.png"  OnClick="Msg13_Click"
                ToolTip="Ajuda" />
	        </div>
	        <div class="col-75" style="text-align:left;">
                <asp:TextBox ID="txtMetametaEmail" runat="server" Width="400px" CssClass="caixa_texto_menor"
                    placeholder="E-mail do responsável"></asp:TextBox>
	        </div>
        </div>

        <div class="row" style="background-color:#f4f4f4;">
	        <div class="col-25" style="text-align:left;font-weight:bold;">Setor/Organização</div>
	        <div class="col-75" style="text-align:left;">
                <asp:TextBox ID="txtMetametaSetorOrganiz" runat="server" Width="400px" CssClass="caixa_texto_menor" 
                    placeholder="Prefeitura/Secretaria/Departamento/Gerência/Encarregatura"></asp:TextBox>
	        </div>
        </div>

        <div class="row" style="background-color:#f4f4f4;">
	        <div class="col-25" style="text-align:left;font-weight:bold;">Telefone</div>
	        <div class="col-75" style="text-align:left;">
                <asp:TextBox ID="txtMetametaTelefone" runat="server" Width="400px" CssClass="caixa_texto_menor"
                    placeholder="Telefone para contato"></asp:TextBox>
	        </div>
        </div>

        <div class="row" style="background-color:#f4f4f4;">
	        <div class="col-25" style="text-align:left;font-weight:bold;">Endereço</div>
	        <div class="col-75" style="text-align:left;">
                <asp:TextBox ID="txtMetametaEndereco" runat="server" Width="400px" CssClass="caixa_texto_menor"
                    placeholder="Praça IV Centenário nº1, 1º andar, sala 1"></asp:TextBox>
	        </div>
        </div>

        <div class="row" style="background-color:#f4f4f4;">
	        <div class="col-25" style="text-align:left;font-weight:bold;">Cidade</div>
	        <div class="col-75" style="text-align:left;">
                <asp:TextBox ID="txtMetametaCidade" runat="server" Width="400px" CssClass="caixa_texto_menor"
                    placeholder="Santo André"></asp:TextBox>
	        </div>
        </div>

        <div class="row" style="background-color:#f4f4f4;">
	        <div class="col-25" style="text-align:left;font-weight:bold;">UF</div>
	        <div class="col-75" style="text-align:left;">
                <asp:TextBox ID="txtMetametaAreaAdmin" runat="server" Width="400px" CssClass="caixa_texto_menor"
                    placeholder="SP"></asp:TextBox>
	        </div>
        </div>

        <div class="row" style="background-color:#f4f4f4;">
	        <div class="col-25" style="text-align:left;font-weight:bold;">CEP</div>
	        <div class="col-75" style="text-align:left;">
                <asp:TextBox ID="txtMetametaCep" runat="server" Width="400px" CssClass="caixa_texto_menor"
                    placeholder="09015-080"></asp:TextBox>
	        </div>
        </div>

        <div class="row" style="background-color:#f4f4f4;">
	        <div class="col-25" style="text-align:left;font-weight:bold;">País</div>
	        <div class="col-75" style="text-align:left;">
                <asp:TextBox ID="txtMetametaPais" runat="server" Width="400px" CssClass="caixa_texto_menor"
                    placeholder="Brasil"></asp:TextBox>
	        </div>
        </div>

        </div>
        <br />
        <div class="row" style="background-color:#fff;">
	        <div class="col-100" style="text-align:center;">
                <asp:button id="btnSalvar" runat="server" cssclass="botao" text="Atualizar" Width="100px"
                causesvalidation="False" onclick="btnSalvar_Click" />
                &nbsp;
                <asp:button id="btnSalvarNotificar" runat="server" cssclass="botao" text="Salvar e Finalizar" Width="170px"
                causesvalidation="False" onclick="btnSalvarNotificar_Click" />
                &nbsp;
                <asp:ImageButton id="Msg14" runat='server' ImageUrl="~/Includes/Icones/ico_Info.png" OnClick="Msg14_Click"
                ToolTip="Ajuda" />
                <br /><br />
                <asp:Label ID="lblMsgBotao" runat="server" CssClass="Texto10Vermelho" Font-Size="12px"
                    Text="O botão <b>SALVAR</b> é apenas para gravar as informações.<br />O botão <b>SALVAR E FINALIZAR</b>, grava as informações e notifica a equipe Siga que o Metadados foi preenchido."></asp:Label>
	        </div>
        </div>
	</div>

        <!-- Sobreposição -->
        <div id="overlay2" style="display:none; position:fixed; top:0; left:0; width:100%; height:100%; 
            background-color:rgba(0,0,0,0.5); z-index:999;"></div>
        <!-- Popup -->
        <div id="myPopup2" style="display:none; position:fixed; top:50%; left:50%; transform:translate(-50%, -50%); 
            width:700px; height:400px; background-color:white; border:1px solid black; padding:10px; z-index:1000;"
            class="divPopUp">
            <div class="row">
                <div class="col-100">
                    <h2 Class="Subtitulo" style="text-align:left;margin:0;">Informativo</h2>
                    <br />
                    <p><asp:Label ID="lblMsg" runat="server"></asp:Label></p>
                </div>
                <div class="col-100" style="text-align:center;">
                    <button class="botao" type="button" onclick="closePopup2()">Fechar</button>
                </div>
            </div>
        </div>
    <script type="text/javascript">
        function showPopup2() {
            document.getElementById('overlay2').style.display = 'block';
            document.getElementById('myPopup2').style.display = 'block';
        }
        function closePopup2() {
            document.getElementById('overlay2').style.display = 'none';
            document.getElementById('myPopup2').style.display = 'none';
        }
    </script>


</form>
</asp:Content>