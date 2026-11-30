<%@ Page Title="" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="AvaliacaoPortal.aspx.cs" Inherits="WebInterface.AvaliacaoPortal" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <script type="text/javascript" src="../../../Includes/JavaScripts/Loading.js"></script>
    <script type="text/javascript" src="../../../Includes/JavaScripts/mascara.js"></script>
    <script type="text/javascript" src="../../../Includes/JavaScripts/jquery_183.min.js"></script>
    <link rel="stylesheet" href="../../../Includes/SweetAlert/sweetalert2.min.css"/>
    <script type="text/javascript" src="../../../Includes/SweetAlert/sweetalert2.min.js"></script>
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <div class="row" style="background-color:#fff;">
        <div class="col-100">
            <p class="Titulo" style="text-align:center;">Avaliação o Treinamento do Portal SIGA</p>
            <p style="font-size:16px;">Você acabou de concluir o Treinamento do Portal SIGA!
                <br />Seu feedback é muito importante para nós.</p>
        </div>
        <div class="col-25" style="text-align:left;font-weight:bold;">Nome Completo:</div>
	    <div class="col-75" style="text-align:left;">
            <asp:TextBox ID="txtNome" runat="server" Width="400px" CssClass="caixa_texto_menor" 
                placeholder="Informe seu nome completo"></asp:TextBox>
	    </div>
        <div class="col-25" style="text-align:left;font-weight:bold;">E-mail:</div>
	    <div class="col-75" style="text-align:left;">
            <asp:TextBox ID="txtEmail" runat="server" Width="400px" CssClass="caixa_texto_menor" 
                placeholder="Informe seu e-mail completo"></asp:TextBox>
            <asp:Label ID="lblIDUsuario" runat="server" Visible="false"></asp:Label>
	    </div>
        <div class="col-25" style="text-align:left;font-weight:bold;">Informe sua hierarquia:</div>
	    <div class="col-75" style="text-align:left;">
            <asp:TextBox ID="txtArea" runat="server" Width="400px" CssClass="caixa_texto_menor" 
                placeholder="Exemplo: Secretaria/Departamento/Gerência/Encarregatura"></asp:TextBox>
	    </div>
        <div class="col-25" style="text-align:left;font-weight:bold;">Qual o mês e ano de realização do curso?</div>
        <div class="col-75" style="text-align:left;">
            <asp:DropDownList ID="ddlMes"  runat="server" cssclass="ComboBox" 
                width="120px" AutoPostBack="false">
                <asp:ListItem Value="">Selecione</asp:ListItem>
                <asp:ListItem Value="01">Janeiro</asp:ListItem>
                <asp:ListItem Value="02">Fevereiro</asp:ListItem>
                <asp:ListItem Value="03">Março</asp:ListItem>
                <asp:ListItem Value="04">Abril</asp:ListItem>
                <asp:ListItem Value="05">Maio</asp:ListItem>
                <asp:ListItem Value="06">Junho</asp:ListItem>
                <asp:ListItem Value="07">Julho</asp:ListItem>
                <asp:ListItem Value="08">Agosto</asp:ListItem>
                <asp:ListItem Value="09">Setembro</asp:ListItem>
                <asp:ListItem Value="10">Outubro</asp:ListItem>
                <asp:ListItem Value="11">Novembro</asp:ListItem>
                <asp:ListItem Value="12">Dezembro</asp:ListItem>
            </asp:DropDownList>
            <asp:TextBox ID="txtAno" runat="server" CssClass="caixa_texto_menor" Width="65px" MaxLength="4"
                onkeypress="javascript:return handleEnter(this, event);" onkeyup="formataInteiro(this,event);"></asp:TextBox>
        </div>
        <div class="col-25" style="text-align:left;font-weight:bold;">Instrutor:</div>
	    <div class="col-75" style="text-align:left;">
            <asp:TextBox ID="txtInstrutor" runat="server" Width="400px" CssClass="caixa_texto_menor" 
                placeholder="Informe seu nome do instrutor"></asp:TextBox>
	    </div>
        <div class="col-100">
            <p class="Subtitulo" style="margin-left:0;">Nível de aprendizado</p>
        </div>
        <div class="col-25" style="text-align:left;font-weight:bold;">Conhecimento no início do curso:</div>
        <div class="col-75" style="text-align:left;">
            <asp:RadioButtonList ID="rblConhecInicio" runat="server" CssClass=""
                RepeatDirection="Horizontal" BorderStyle="None" Height="20px">
                <asp:ListItem Value="1">Fraco</asp:ListItem>
                <asp:ListItem Value="2">Moderado</asp:ListItem>
                <asp:ListItem Value="3">Satisfatório</asp:ListItem>
                <asp:ListItem Value="4">Muito bom</asp:ListItem>
                <asp:ListItem Value="5">Excelente</asp:ListItem>
            </asp:RadioButtonList>
        </div>
        <div class="col-25" style="text-align:left;font-weight:bold;">Conhecimento no final do curso:</div>
        <div class="col-75" style="text-align:left;">
            <asp:RadioButtonList ID="rblConhecFim" runat="server" CssClass=""
                RepeatDirection="Horizontal" BorderStyle="None" Height="20px">
                <asp:ListItem Value="1">Fraco</asp:ListItem>
                <asp:ListItem Value="2">Moderado</asp:ListItem>
                <asp:ListItem Value="3">Satisfatório</asp:ListItem>
                <asp:ListItem Value="4">Muito bom</asp:ListItem>
                <asp:ListItem Value="5">Excelente</asp:ListItem>
            </asp:RadioButtonList>
        </div>

        <div class="col-100">
            <p class="Subtitulo" style="margin-left:0;">Habilidade e receptividade dos instrutores</p>
        </div>

        <div class="col-25" style="text-align:left;font-weight:bold;">Foram eficientes?</div>
        <div class="col-75" style="text-align:left;">
            <asp:RadioButtonList ID="rblInstrutorEficiente" runat="server" CssClass=""
                RepeatDirection="Horizontal" BorderStyle="None" Height="20px">
                <asp:ListItem Value="2">Discordo totalmente</asp:ListItem>
                <asp:ListItem Value="3">Discordo</asp:ListItem>
                <asp:ListItem Value="1">Não sei</asp:ListItem>
                <asp:ListItem Value="4">Concordo</asp:ListItem>
                <asp:ListItem Value="5">Concordo totalmente</asp:ListItem>
            </asp:RadioButtonList>
        </div>
        <div class="col-25" style="text-align:left;font-weight:bold;">Apresentação foi clara e organizada?</div>
        <div class="col-75" style="text-align:left;">
            <asp:RadioButtonList ID="rblApresentClara" runat="server" CssClass=""
                RepeatDirection="Horizontal" BorderStyle="None" Height="20px">
                <asp:ListItem Value="2">Discordo totalmente</asp:ListItem>
                <asp:ListItem Value="3">Discordo</asp:ListItem>
                <asp:ListItem Value="1">Não sei</asp:ListItem>
                <asp:ListItem Value="4">Concordo</asp:ListItem>
                <asp:ListItem Value="5">Concordo totalmente</asp:ListItem>
            </asp:RadioButtonList>
        </div>
        <div class="col-25" style="text-align:left;font-weight:bold;">Os instrutores estimularam seu interesse?</div>
        <div class="col-75" style="text-align:left;">
            <asp:RadioButtonList ID="rblInstrutEstim" runat="server" CssClass=""
                RepeatDirection="Horizontal" BorderStyle="None" Height="20px">
                <asp:ListItem Value="2">Discordo totalmente</asp:ListItem>
                <asp:ListItem Value="3">Discordo</asp:ListItem>
                <asp:ListItem Value="1">Não sei</asp:ListItem>
                <asp:ListItem Value="4">Concordo</asp:ListItem>
                <asp:ListItem Value="5">Concordo totalmente</asp:ListItem>
            </asp:RadioButtonList>
        </div>
        <div class="col-25" style="text-align:left;font-weight:bold;">O tempo durante a aula foi bem usado?</div>
        <div class="col-75" style="text-align:left;">
            <asp:RadioButtonList ID="rblUsoTempo" runat="server" CssClass=""
                RepeatDirection="Horizontal" BorderStyle="None" Height="20px">
                <asp:ListItem Value="2">Discordo totalmente</asp:ListItem>
                <asp:ListItem Value="3">Discordo</asp:ListItem>
                <asp:ListItem Value="1">Não sei</asp:ListItem>
                <asp:ListItem Value="4">Concordo</asp:ListItem>
                <asp:ListItem Value="5">Concordo totalmente</asp:ListItem>
            </asp:RadioButtonList>
        </div>
        <div class="col-25" style="text-align:left;font-weight:bold;">Os instrutores foram acessíveis e prestativos</div>
        <div class="col-75" style="text-align:left;">
            <asp:RadioButtonList ID="rblAcessiveis" runat="server" CssClass=""
                RepeatDirection="Horizontal" BorderStyle="None" Height="20px">
                <asp:ListItem Value="2">Discordo totalmente</asp:ListItem>
                <asp:ListItem Value="3">Discordo</asp:ListItem>
                <asp:ListItem Value="1">Não sei</asp:ListItem>
                <asp:ListItem Value="4">Concordo</asp:ListItem>
                <asp:ListItem Value="5">Concordo totalmente</asp:ListItem>
            </asp:RadioButtonList>
        </div>

        <div class="col-100">
            <p class="Subtitulo" style="margin-left:0;">Conteúdo do curso</p>
        </div>
        <div class="col-25" style="text-align:left;font-weight:bold;">Os objetivos foram claros:</div>
        <div class="col-75" style="text-align:left;">
            <asp:RadioButtonList ID="rblObjClaros" runat="server" CssClass=""
                RepeatDirection="Horizontal" BorderStyle="None" Height="20px">
                <asp:ListItem Value="1">Não sei</asp:ListItem>
                <asp:ListItem Value="2">Discordo totalmente</asp:ListItem>
                <asp:ListItem Value="3">Discordo parcialmente</asp:ListItem>
                <asp:ListItem Value="4">Concordo parcialmente</asp:ListItem>
                <asp:ListItem Value="5">Concordo totalmente</asp:ListItem>
            </asp:RadioButtonList>
        </div>
        <div class="col-25" style="text-align:left;font-weight:bold;">O conteúdo foi organizado e planejado:</div>
        <div class="col-75" style="text-align:left;">
            <asp:RadioButtonList ID="rblConteudo" runat="server" CssClass=""
                RepeatDirection="Horizontal" BorderStyle="None" Height="20px">
                <asp:ListItem Value="1">Não sei</asp:ListItem>
                <asp:ListItem Value="2">Discordo totalmente</asp:ListItem>
                <asp:ListItem Value="3">Discordo parcialmente</asp:ListItem>
                <asp:ListItem Value="4">Concordo parcialmente</asp:ListItem>
                <asp:ListItem Value="5">Concordo totalmente</asp:ListItem>
            </asp:RadioButtonList>
        </div>
        <div class="col-25" style="text-align:left;font-weight:bold;">A carga do curso foi apropriada:</div>
        <div class="col-75" style="text-align:left;">
            <asp:RadioButtonList ID="rblCarga" runat="server" CssClass=""
                RepeatDirection="Horizontal" BorderStyle="None" Height="20px">
                <asp:ListItem Value="1">Não sei</asp:ListItem>
                <asp:ListItem Value="2">Discordo totalmente</asp:ListItem>
                <asp:ListItem Value="3">Discordo parcialmente</asp:ListItem>
                <asp:ListItem Value="4">Concordo parcialmente</asp:ListItem>
                <asp:ListItem Value="5">Concordo totalmente</asp:ListItem>
            </asp:RadioButtonList>
        </div>
        <div class="col-25" style="text-align:left;font-weight:bold;">A expectativa foi atendida:</div>
        <div class="col-75" style="text-align:left;">
            <asp:RadioButtonList ID="rblExpectativa" runat="server" CssClass=""
                RepeatDirection="Horizontal" BorderStyle="None" Height="20px">
                <asp:ListItem Value="1">Não sei</asp:ListItem>
                <asp:ListItem Value="2">Discordo totalmente</asp:ListItem>
                <asp:ListItem Value="3">Discordo parcialmente</asp:ListItem>
                <asp:ListItem Value="4">Concordo parcialmente</asp:ListItem>
                <asp:ListItem Value="5">Concordo totalmente</asp:ListItem>
            </asp:RadioButtonList>
        </div>

        <div class="col-25" style="text-align:left;font-weight:bold;">Quais aspectos deste curso foram mais úteis ou valiosos?</div>
        <div class="col-75" style="text-align:left;">
            <asp:TextBox ID="txtAspectosUteis" runat="server" CssClass="caixa_texto_menor" Width="400px" MaxLength="1000"
                placeholder="Máximo de 1000 caracteres" TextMode="MultiLine"
            onkeypress="javascript:return handleEnter(this, event);"></asp:TextBox>
        </div>
        <div class="col-25" style="text-align:left;font-weight:bold;">Como podemos melhorar este curso?</div>
        <div class="col-75" style="text-align:left;">
            <asp:TextBox ID="txtMelhorias" runat="server" CssClass="caixa_texto_menor" Width="400px" MaxLength="1000"
                placeholder="Máximo de 1000 caracteres" TextMode="MultiLine"
            onkeypress="javascript:return handleEnter(this, event);"></asp:TextBox>
        </div>
        <div class="col-25" style="text-align:left;font-weight:bold;">Você passou a usar o Portal SIGA após o treinamento?</div>
        <div class="col-75" style="text-align:left;">
            <asp:RadioButtonList ID="rblUsoSIGA" runat="server" CssClass=""
                RepeatDirection="Horizontal" BorderStyle="None" Height="20px">
                <asp:ListItem Value="S">Sim</asp:ListItem>
                <asp:ListItem Value="N">Não</asp:ListItem>
            </asp:RadioButtonList>
        </div>
        <div class="col-25" style="text-align:left;font-weight:bold;">Como você acha que o Portal SIGA pode ser incorporado nas suas atividades cotidianas?</div>
        <div class="col-75" style="text-align:left;">
            <asp:TextBox ID="txtSIGAAtividades" runat="server" CssClass="caixa_texto_menor" Width="400px" MaxLength="1000"
                placeholder="Máximo de 1000 caracteres" TextMode="MultiLine"
            onkeypress="javascript:return handleEnter(this, event);"></asp:TextBox>
        </div>
        <div class="col-25" style="text-align:left;font-weight:bold;">Você tem alguma dúvida ou sugestão sobre o Portal SIGA?</div>
        <div class="col-75" style="text-align:left;">
            <asp:TextBox ID="txtDuvidaSugestao" runat="server" CssClass="caixa_texto_menor" Width="400px" MaxLength="1000"
                placeholder="Máximo de 1000 caracteres" TextMode="MultiLine"
            onkeypress="javascript:return handleEnter(this, event);"></asp:TextBox>
        </div>

        <div class="col-100" style="text-align:center;">
            <asp:button id="btnEnviar" runat="server" cssclass="botao" text="Enviar" Width="100px"
            causesvalidation="False" OnClick="btnEnviar_Click" OnClientClick="mostrarLoading()" />
	    </div>
    </div>
</asp:Content>
