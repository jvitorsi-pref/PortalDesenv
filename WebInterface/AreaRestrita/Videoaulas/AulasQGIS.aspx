<%@ Page Language="C#" MasterPageFile="~/AreaRestrita/Portal.Master" AutoEventWireup="true" CodeBehind="AulasQGIS.aspx.cs" Inherits="WebInterface.AreaRestrita.Videoaulas.AulasQGIS" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>
<%@ Register Src="~/AreaRestrita/Controles/BotaoSair.ascx" TagName="BotaoSair" TagPrefix="uc" %>
<%@ Register Src="~/AreaRestrita/Controles/BotaoVoltar.ascx" TagName="BotaoVoltar" TagPrefix="uc" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <style>
        .modal-content {
            color: #045127;
            border-radius: 12px;
            width: 90%;
            max-width: 800px;
            box-shadow: 0 4px 10px rgba(0, 0, 0, 0.3);
            display: flex;
            flex-direction: column;
            align-items: center;
            position: relative;
        }

        .modal-header {
            font-size: 20px;
            width: 100%;
            text-align: center;
        }

        .modal-close {
            position: absolute;
            top: 10px;
            right: 15px;
            font-size: 24px;
            background: none;
            border: none;
        }

        .modal-close:hover {
            color: darkred;
        }

        .modal-body {
            text-align: center;
            width: 100%;
        }

        video {
            width: 100%;
            border-radius: 8px;
        }

        .video-details {
            margin-top: 10px;
            font-size: 14px;
            color:black;
        }

        .modal-label {
            display: block;
            margin-top: 5px;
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

        .card{
            max-height: 200px;
            border: 1px solid #d4d4d4;
            border-radius: 4px;
            padding: 12px;
            margin-bottom: 12px;
            text-align: center;
            cursor: pointer;
            transition: transform 0.2s;
            overflow: ellipsis;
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
    <div class="row" id="divLista" runat="server">
        <h2 class="Titulo" style="text-align: center;"><br />Vídeo Aulas QGIS</h2>
        <div class="col-100" style="text-align: right; padding-top: 5px;">
                <asp:TextBox ID="txtPesquisar" runat="server" CssClass="caixa_texto_menor" Height="30px" Width="290px" placeholder="Palavra Chave" TabIndex="1" 
                    onkeypress="javascript:return handleEnter(this, event);" />
                <asp:Button ID="btnPesquisar" runat="server" CssClass="botao" Text="Pesquisar" Width="100px"
                    CausesValidation="False" OnClick="btnPesquisar_Click" TabIndex="2" AccessKey="P" ToolTip="Pesquisar Equipamento (ALT + P)" OnClientClick="mostrarLoading()" />
        </div>

        <div id="detailData" style="display: flex; gap: 16px; padding: 16px; background-color: #f4f5f7;">
            <div class="column">
                    
                <asp:Repeater id="rpAulas" runat="server">
                    <ItemTemplate>
                    <div class="card">
                        <div style="display: flex; align-items: center; justify-content: space-between;">
                            <div style="display: flex; align-items: center; text-align: left; cursor: pointer;"
                                    onclick="openModalVideo('<%# Eval("DSC_NOM_VIDEO") %>', '<%# Eval("DTA_CRIACAO") %>', '<%# Eval("DTA_ATUALIZACAO") %>', '<%# Eval("DSC_ARQ_VIDEO") %>')">
                                <img src="../../Includes/Icones/ico_Video.png" style="margin-right: 5px;"/>
                                <u style="color:blue"><span><%# Eval("DSC_NOM_VIDEO") %></span></u>
                            </div>

                            <span class="seta" style="font-size: 18px; margin-left: 10px; cursor: pointer;"
                                    onclick="toggleDescricao(this)">▼</span>
                        </div>

                        <div class="descricao" style="display: none; padding-left: 25px; margin-top: 5px; text-align:left;">
                            <b>Descrição: </b><%# Eval("DSC_DESCRICAO") %>
                        </div>
                    </div>
                </ItemTemplate>


                </asp:Repeater>  
            </div>
        </div>

        <div id="modal" class="modal" onclick="closeModal()">
            <div class="modal-content" onclick="event.stopPropagation()">
                <button class="modal-close" onclick="closeModal()">×</button>
                <div class="modal-header" id="modalHeader">DSC_NOM_VIDEO</div>
                <div class="modal-body">
                    <video id="videoAula" controls controlslist="nodownload"></video>
                    <div class="video-details">
                        <span class="modal-label" id="dtaCriacao">DTA_CRIACAO</span>
                        <span class="modal-label" id="dtaAtualizacao">DTA_ATUALIZACAO</span>
                    </div>
                </div>
            </div>
        </div>
    </div>

    <script>
        function openModalVideo(nomVideo, dtaCriacao, dtaAtualizacao, arqVideo) {
            document.getElementById('modal').style.display = 'flex';
            document.getElementById('modalHeader').textContent = nomVideo;
            document.getElementById('dtaCriacao').innerHTML = "<label style='color:#045127;'>Criado em: </label>" + dtaCriacao;
            document.getElementById('dtaAtualizacao').innerHTML = "<label style='color:#045127;'>Última atualização: </label>" + dtaAtualizacao;
            document.getElementById('videoAula').src = "https://siga.santoandre.sp.gov.br/ARQUIVOS/VIDEO_AULAS/" + arqVideo;
        }

        function toggleDescricao(seta) {
            var descricao = seta.parentElement.nextElementSibling;

            if (descricao.style.display === "none" || descricao.style.display === "") {
                descricao.style.display = "block";
                seta.textContent = "▲"; // Muda a seta para cima
            } else {
                descricao.style.display = "none";
                seta.textContent = "▼"; // Muda a seta para baixo
            }
        }

    </script>

</div>
</form>
</asp:Content>