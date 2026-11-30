<%@ Page Title="SIGA Fale Conosco" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="FaleConosco.aspx.cs" Inherits="WebInterface.FaleConosco" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    
    <link rel="stylesheet" href="Includes/cookies/cookiealert.css" />
    <link rel="stylesheet" href="Includes/cookies/cookiealert.js" />

    <!-- JQUERY (apenas UMA versão) -->
    <script src="https://code.jquery.com/jquery-3.6.0.min.js"></script>

    <!-- DATATABLES -->
    <link rel="stylesheet" href="https://cdn.datatables.net/1.13.6/css/jquery.dataTables.min.css" />
    <script src="https://cdn.datatables.net/1.13.6/js/jquery.dataTables.min.js"></script>

    <!-- JQUERY UI -->
    <script type="text/javascript" src='<%= ResolveUrl("~/Includes/JavaScripts/jquery-ui.js") %>'></script>
    <script type="text/javascript" src='<%= ResolveUrl("~/Includes/JavaScripts/jquery-ui.min.js") %>'></script>

    <!-- OUTROS SCRIPTS -->
    <%--<script type="text/javascript" src='<%= ResolveUrl("~/Includes/JavaScripts/jsUpdateProgress.js") %>'></script>--%>
    <script type="text/javascript" src='<%= ResolveUrl("~/Includes/JavaScripts/Loading.js") %>'></script>
    <script type="text/javascript" src='<%= ResolveUrl("~/Includes/JavaScripts/mascara.js") %>'></script>
    <script type="text/javascript" src='<%= ResolveUrl("~/Includes/JavaScripts/controlesModal.js") %>'></script>
    <script type="text/javascript" src='<%= ResolveUrl("~/Includes/JavaScripts/funcoesSwal.js") %>'></script>

    <!-- DATAGRID -->
    <script type="text/javascript" src='<%= ResolveUrl("~/Includes/JavaScripts/datagrid-init.js") %>'></script>

    <!-- SWEET ALERT -->
    <script type="text/javascript" src='<%= ResolveUrl("~/Includes/SweetAlert/sweetalert2.min.js") %>'></script>
    <script type="text/javascript" src='<%= ResolveUrl("~/Includes/SweetAlert/sweetalert2.all.js") %>'></script>
    <script type="text/javascript" src='<%= ResolveUrl("~/Includes/SweetAlert/sweetalert2.all.min.js") %>'></script>


    <script type="text/javascript">
        jQuery(function () {
            jQuery('.showSingle').click(function () {
                var target = $(this).attr('target');
                $('#div' + target).toggle('.hide');
            });
        });
    </script>
    <style type="text/css">
        .no-scroll {
            overflow: hidden;
        }
    </style>
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">

    <asp:ScriptManager ID="ScriptManager1" runat="server" EnablePageMethods="true"></asp:ScriptManager>

    <div id="loading" class="loadingDiv">
        <div id="loadingMessage"></div>
    </div>

    <div class="row">

        <div class="row">
            <p class="Titulo">Fale Conosco</p>

            <p class="Subtitulo">Dúvidas Frequentes</p>
            <p style='margin-left: 50px'>
                O <b>SIGA</b> disponibiliza informações sobre dúvidas frequentes, veja mais 
                <a href="https://siga.santoandre.sp.gov.br/Perguntas" target="_blank" style="color: blue">clicando aqui</a>.
            </p>
            <p class="Subtitulo">Para solicitacões</p>
            <p style='margin-left: 50px'>
                Preencha o formulário abaixo para enviar sua solicitação à Equipe SIGA.
            </p>
        </div>

        <div class="AreaNaveg">
            <div class="col-100">
                <asp:Button ID="btnNovaMSG" runat="server" CssClass="botao" Text="Nova Mensagem" Width="200px"
                    CausesValidation="False" OnClick="btnNovaMSG_Click" onkeypress="javascript:return handleEnter(this, event);" OnClientClick="mostrarLoading()" />
                <asp:Button ID="btnHistoricoMSG" runat="server" CssClass="botao" Text="Histórico de Mensagens" Width="200px"
                    CausesValidation="False" OnClick="btnHistoricoMSG_Click" onkeypress="javascript:return handleEnter(this, event);" OnClientClick="mostrarLoading()" />
            </div>

            <div class="row">

                <div id="divNovaMSG" runat="server">

                    <div class="col-20" style="padding-left: 50px; text-align: left; font-weight: bold; padding-top: 30px;">Nome:</div>
                    <div class="col-75" style="text-align: left;">
                        <asp:TextBox ID="txtDscNome" runat="server" placeholder="Informe seu nome completo" Width="500px" CssClass="caixa_texto_menor" MaxLength="250"
                            TabIndex="1" onkeypress="javascript:return handleEnter(this, event);"></asp:TextBox>
                    </div>
                    <div class="col-20" style="padding-top: 30px; padding-left: 50px; text-align: left; font-weight: bold;">E-mail:</div>
                    <div class="col-75" style="text-align: left;">
                        <asp:TextBox ID="txtDscEmail" runat="server" Width="300px" CssClass="caixa_texto_menor" MaxLength="254"
                            placeholder="Informe seu e-mail" TabIndex="2" onkeypress="javascript:return handleEnter(this, event); "></asp:TextBox>
                    </div>
                    <div class="col-20" style="padding-left: 50px; text-align: left; font-weight: bold; padding-top: 30px;">Telefone:</div>
                    <div class="col-75" style="text-align: left;">
                        <asp:TextBox ID="txtNumTelefone" runat="server" Width="300px" CssClass="caixa_texto_menor" MaxLength="254"
                            placeholder="Informe seu telefone de contato" TabIndex="3" onkeyup="formataTelefone(this,event)"
                            onkeypress="javascript:return handleEnter(this, event);"></asp:TextBox>
                    </div>
                    <div class="col-20" style="padding-left: 50px; text-align: left; font-weight: bold;">Você está fazendo esta solicitação como:</div>
                    <div class="col-75" style="text-align: left;">
                        <asp:DropDownList ID="ddlTpoRemetente" runat="server" CssClass="ComboBox" Width="300px" TabIndex="4">
                            <asp:ListItem Value="-1">Selecione</asp:ListItem>
                            <asp:ListItem Value="0">Cidadão/Munícipe</asp:ListItem>
                            <asp:ListItem Value="1">Estudante</asp:ListItem>
                            <asp:ListItem Value="2">Pesquisador</asp:ListItem>
                            <asp:ListItem Value="3">Empresário individual/Empreendedor</asp:ListItem>
                            <asp:ListItem Value="4">Representante de organização privada</asp:ListItem>
                            <asp:ListItem Value="5">Representante de ONG ou Instituição</asp:ListItem>
                            <asp:ListItem Value="6">Servidor Público</asp:ListItem>
                        </asp:DropDownList>
                    </div>
                    <div class="col-20" style="padding-left: 50px; text-align: left; font-weight: bold;">Selecione o assunto:</div>
                    <div class="col-75" style="text-align: left;">
                        <asp:DropDownList ID="ddlSobreMsg" runat="server" CssClass="ComboBox" Width="300px" TabIndex="5">
                            <asp:ListItem Value="-1">Selecione</asp:ListItem>
                            <asp:ListItem Value="0">Dúvidas</asp:ListItem>
                            <asp:ListItem Value="1">Elogio</asp:ListItem>
                            <asp:ListItem Value="2">Informação</asp:ListItem>
                            <asp:ListItem Value="3">Reclamação</asp:ListItem>
                            <asp:ListItem Value="4">Solicitação</asp:ListItem>
                            <asp:ListItem Value="5">Sugestão</asp:ListItem>
                            <asp:ListItem Value="6">Outros</asp:ListItem>
                        </asp:DropDownList>

                    </div>
                    <div class="col-20" style="padding-left: 50px; text-align: left; font-weight: bold; padding-top: 30px;">Mensagem:</div>
                    <div class="col-75" style="text-align: left;">
                        <asp:TextBox ID="txtDscMensagem" runat="server" Width="500px" MaxLength="100" TabIndex="6"
                            CssClass="caixa_texto_menor" Height="200px" TextMode="MultiLine"
                            placeholder="Descreva sua solicitação com o máximo de informações e detalhes para que a equipe consiga te ajudar."></asp:TextBox>
                    </div>

                    <div class="col-20" style="padding-left: 50px; text-align: left; font-weight: bold; padding-top: 30px;">Arquivo:</div>
                    <div class="col-75" style="text-align: left; padding-bottom: 40px;">
                        <asp:FileUpload ID="FileUpload" CssClass="caixa_texto_menor" Width="400px" runat="server" TabIndex="7" BackColor="White"></asp:FileUpload>
                    </div>

                    <div class="col-100" style="display: flex; justify-content: center;">
                        <div class="g-recaptcha" data-sitekey="6LciIEMrAAAAANREj-yOH7_WqqBCqRMvM-IeY4We"></div>
                    </div>

                    <div style="padding-bottom: 40px; text-align: center;">
                        <asp:Button ID="btnEnviarMSG" runat="server" CssClass="botao" Text="Enviar Mensagem" Width="200px" TabIndex="8"
                            CausesValidation="False" OnClick="btnEnviarMSG_Click" onkeypress="javascript:return handleEnter(this, event);" OnClientClick="mostrarLoading()" />
                    </div>
                </div>

                <div id="divHistoricoMSG" runat="server" visible="false">
                    <p style="margin-left: 50px;">
                        Caso deseje verificar o andamento de uma comunicação com a Equipe SIGA, preencha o <u>formulário</u> abaixo:
                    </p>

                    <div class="col-20" style="text-align: left; padding-top: 30px; font-weight: bold;">Informe o seu E-mail:</div>
                    <div class="col-75" style="text-align: left;">
                        <asp:TextBox ID="txtDscEmailConsulta" runat="server" Width="300px" CssClass="caixa_texto_menor" MaxLength="254"
                            placeholder="Informe o seu e-mail" TabIndex="1" onkeypress="javascript:return handleEnter(this, event);" />
                        <asp:Button ID="btnConsultar" runat="server" CssClass="botao" Text="Consultar" Width="100px"
                            Style="text-align: center;" CausesValidation="False" OnClick="btnConsultar_Click" OnClientClick="mostrarLoading()"
                            onkeypress="javascript:return handleEnter(this, event);" />
                    </div>

                    <div runat="server" id="divEntradaToken" visible="false">
                        <div class="col-20" style="text-align: left; padding-top: 30px; font-weight: bold;">Digite o Token recebido:</div>
                        <div class="col-75" style="text-align: left;">
                            <asp:TextBox ID="txtEntradaToken" runat="server" Width="300px" CssClass="caixa_texto_menor" MaxLength="254"
                                placeholder="Digite o Token" TabIndex="2" onkeypress="javascript:return handleEnter(this, event);" />
                            <asp:Button ID="btnListar" runat="server" CssClass="botao" Text="Listar Mensagens" Width="150px"
                                Style="text-align: center;" CausesValidation="False" OnClick="btnListar_Click" OnClientClick="mostrarLoading()"
                                onkeypress="javascript:return handleEnter(this, event);" />
                        </div>
                    </div>

                    <div class="col-100" id="divGridMensagens" runat="server" visible="false">
                        <%--Datatable iniciar--%>
                        <table id="TabelaDados1" class="display DtaGrid DtaGridTable" data-hf-acao="<%= hfAcao1.ClientID %>" data-hf-id="<%= hfIdRegistro1.ClientID %>" data-botao="<%= btnTabelaDados1.ClientID %>" style="width: 100%;">
                            <thead>
                                <tr>
                                    <th class="no-sort coluna-icone"></th>
                                    <!-- Ver -->
                                    <th>Código</th>
                                    <th>Assunto</th>
                                    <th>Data da Resposta</th>
                                    <th>Status Atual</th>
                                </tr>
                            </thead>
                            <tbody>
                                <asp:Repeater ID="rptTabelaDados1" runat="server">
                                    <ItemTemplate>
                                        <tr data-id='<%# Eval("ID") %>'>
                                            <td>
                                                <img src="../../Includes/Icones/ico_Mail.png" class="action-icon" data-action="ver" title="Ver Contato" style="cursor: pointer;" />
                                            </td>
                                            <td><%# Eval("NUM_CHAMADO") %></td>
                                            <td><%# Eval("ASSUNTO") %></td>
                                            <td><%# Eval("DTA_RESPOSTA") %></td>
                                            <td><%# Eval("STATUS_FINAL") %></td>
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
        </div>
    </div>

    <!-- Sobreposição -->
    <div id="overlay" style="display: none; position: fixed; top: 0; left: 0; width: 100%; height: 100%; background-color: rgba(0,0,0,0.5); z-index: 999;">
    </div>

    <!-- Popup -->
    <div id="myPopup" style="display: none; position: fixed; top: 50%; left: 50%; transform: translate(-50%, -50%); width: 80%; overflow: auto; max-height: 800px; background-color: white; z-index: 1000; border-radius: 8px; flex-direction: column; align-items: center;">

        <div style="color: #28a745; display: flex; flex-direction: row; align-items: center; justify-content: space-between; border-bottom: 1px solid #eee; height: 90px; font-size: 26px; 
font-weight: bold; padding: 15px; padding-bottom: 0; margin-top: -20px; padding-top: 15px; padding-left: 20px; width: 95%">
            <p>Solicitação</p>
            <span class="modal-close" onclick="closePopup()">×</span>
        </div>


        <div style="width: 100%; padding: 20px; display: flex; flex-direction: column; gap: 20px;">
            <div style="background: #fff; box-shadow: 0 2px 8px rgba(0,0,0,0.1); border-radius: 10px; padding: 20px; margin: auto; width: 95%; font-size: 14px; width: 90%">
                <h3 style="color: #28a745; margin-top: 0; border-bottom: 1px solid #eee; padding-bottom: 8px;">Dados da solicitação</h3>
                <p>
                    <b>Código: </b>
                    <asp:Label ID="lblNumChamado" runat="server"></asp:Label>
                </p>
                <p>
                    <b>De: </b>
                    <asp:Label ID="lblDe" runat="server"></asp:Label>
                </p>
                <p>
                    <b>E-mail: </b>
                    <asp:Label ID="lblEmailDe" runat="server"></asp:Label>
                </p>
                <p>
                    <b>Data de envio do e-mail: </b>
                    <asp:Label ID="lblDtaEnvioEmail" runat="server"></asp:Label>
                </p>
                <div style="margin-top: 15px; padding: 10px; background: #f8f9fa; border-radius: 6px;">
                    <p>
                        <b>Assunto: </b>
                        <asp:Label ID="lblAssunto" runat="server"></asp:Label>
                    </p>
                    <p>
                        <b>Mensagem: </b>
                        <br>
                        <asp:Label ID="lblMsgDe" runat="server"></asp:Label>
                        <asp:Label ID="lblID" runat="server" Visible="false"></asp:Label>
                    </p>
                </div>
            </div>

            <div style="background: #fff; box-shadow: 0 2px 8px rgba(0,0,0,0.1); border-radius: 10px; padding: 20px; margin: auto; width: 95%; font-size: 14px; width: 90%; margin-bottom:20px;">
                <h3 style="color: #28a745; margin-top: 0; border-bottom: 1px solid #eee; padding-bottom: 8px;">Resposta da solicitação</h3>

                <asp:Label ID="lblResposta" runat="server" CssClass="caixa_texto_menor" onkeypress="javascript:return handleEnter(this, event);"
                    Width="100%" Style="max-width: 950px; overflow: auto; height: auto;" TextMode="MultiLine" MaxLength="4000" TabIndex="1"></asp:Label>

                <asp:Repeater ID="rpArquivos" runat="server">
                    <ItemTemplate>
                        <div style="width: 256px; display: block; padding: 6px; border: 1px solid black; margin: 6px">
                            <%# Eval("DSC_LINK_ARQUIVO").ToString() != null ? 
                        "<a  style='color:black; font-size:12px; text-decoration: none;' href='javascript:void(0);' onclick=\"baixarArquivo('"+ Eval("ID_CONTATO_REMETENTE") +"','" + Eval("DSC_LINK_ARQUIVO") + "')\">" +
                        "<img src='../../../Includes/Icones/ico_Anexo_16x16.png' style='width:14px; height:14px; vertical-align: middle;'  >  " + Eval("DSC_LINK_ARQUIVO") + "</a>" : 
                        "" %>
                        </div>
                    </ItemTemplate>
                </asp:Repeater>
            </div>
        </div>
    </div>


    <%-- HiddenFields --%>
    <asp:HiddenField ID="hdfIdContato" runat="server" />

    <div class="alert text-center cookiealert" role="alert">
        Usamos cookies em nosso site para fornecer uma experiência mais relevante 
        de navegação, lembrando suas preferências e visitas repetidas.
        <a href="PoliticaCookies.aspx" target="_blank">Leia mais</a>
        <button type="button" class="btn btn-primary btn-sm acceptcookies">
            Concordo
        </button>
    </div>

    <script type="text/javascript" src="Includes/cookies/cookiealert.js"></script>

    <script type="text/javascript">
        function showPopup() {
            document.body.classList.add('no-scroll');
            document.getElementById('overlay').style.display = 'block';
            document.getElementById('myPopup').style.display = 'flex';
        }
        function closePopup() {
            document.body.classList.remove('no-scroll');
            document.getElementById('overlay').style.display = 'none';
            document.getElementById('myPopup').style.display = 'none';
        }
    </script>

    <script type="text/javascript">
        function baixarArquivo(id, link) {
            if (link && link !== "sem arquivos anexados") {
                var a = document.createElement("a");
                a.href = "https://siga.santoandre.sp.gov.br/arquivos/contato/" + id + "/" + link;
                a.download = ""; // Deixa vazio para usar o nome do arquivo original
                document.body.appendChild(a);
                a.click();
                document.body.removeChild(a);
            } else {
                alert("Nenhum arquivo disponível para download.");
            }

            return false; // Evita o postback
        }
    </script>

    <script type="text/javascript" src="https://www.google.com/recaptcha/api.js"></script>

    <script type="text/javascript">
        function onSubmit(token) {
            document.getElementById("demo-form").submit();
        }
    </script>
</asp:Content>
