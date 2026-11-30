<%@ Page Title="" Language="C#" MasterPageFile="~/AreaRestrita/Portal.Master" AutoEventWireup="true" CodeBehind="CursoCadastrar.aspx.cs" Inherits="WebInterface.AreaRestrita.AdmSiga.Cursos.CursoCadastrar" %>

<%@ Register Src="~/AreaRestrita/Controles/BotaoSair.ascx" TagName="BotaoSair" TagPrefix="uc" %>
<%@ Register Src="~/AreaRestrita/Controles/BotaoVoltar.ascx" TagName="BotaoVoltar" TagPrefix="uc" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <form id="frmMasterPortal" method="post" runat="server">
        <div class="row">
            <div class="col-50" style="text-align: left;">
                <uc:BotaoVoltar ID="BotaoVoltar1" runat="server" Destino="~/AreaRestrita/AdmSiga/Cursos/ListarCursos.aspx" Modo="redirect" />
            </div>
            <div class="col-50" style="text-align: right;">
                <uc:BotaoSair runat="server" ID="BotaoSair1" />
            </div>
        </div>
        <div class="AreaNaveg">
            <div class="row">
                <h2 class="Titulo" style="text-align: center;">
                    <br />
                    <asp:Label CssClass="Titulo" ID="lblTitulo" runat="server"></asp:Label></h2>
                <div class="col-16" style="text-align: left; font-weight: bold;">Nome do Curso:</div>
                <div class="col-83" style="text-align: left;">
                    <asp:TextBox ID="txtNomCurso" runat="server" CssClass="caixa_texto_menor"
                        Width="200px" Height="48px"></asp:TextBox>
                    <asp:TextBox ID="txtID" runat="server" Visible="false"></asp:TextBox>
                    <asp:TextBox ID="txtTipo" runat="server" Visible="false"></asp:TextBox>
                </div>

                <div class="col-16" style="text-align: left; font-weight: bold;">Descrição do Curso:</div>
                <div class="col-83" style="text-align: left;">
                    <asp:TextBox ID="txtDscCurso" runat="server" Width="800px" MaxLength="1000"
                        CssClass="caixa_texto_menor" Height="200px" TextMode="MultiLine"></asp:TextBox>
                </div>

                <div class="row" style="margin-bottom: 15px;">
                    <div style="width: 180px; text-align: left; font-weight: bold;">
                        Disponível para inscrição:
   
                    </div>
                    <div style="flex: 1; display: flex; align-items: center;">
                        <asp:CheckBox ID="chkAtivo" runat="server" />
                    </div>
                </div>

                <div class="row" style="margin-bottom: 15px;">
                    <div style="width: 180px; text-align: left; font-weight: bold;">
                        Lista de espera:
   
                    </div>
                    <div style="flex: 1; display: flex; align-items: center;">
                        <asp:CheckBox ID="chkListaEspera" runat="server" />
                    </div>
                </div>

                <div class="row" style="margin-bottom: 15px;">
                    <div style="width: 180px; text-align: left; font-weight: bold;">
                        Curso dependente:
   
                    </div>
                    <div style="flex: 1; display: flex; align-items: center;">
                        <asp:DropDownList ID="ddlCursoDependente" runat="server"
                            CssClass="ComboBox" DataTextField="DSC"
                            DataValueField="COD" Width="400px">
                        </asp:DropDownList>
                    </div>
                </div>
                <div class="col-100" style="text-align: center;">
                    <asp:Button ID="btnAcao" runat="server" CssClass="botao" Text="Salvar" Width="100px"
                        CausesValidation="False" OnClick="btnAcao_Click" />
                </div>
            </div>
        </div>
    </form>
</asp:Content>
