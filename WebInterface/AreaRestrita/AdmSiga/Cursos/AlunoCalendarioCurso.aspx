<%@ Page Title="" Language="C#" MasterPageFile="~/AreaRestrita/Portal.Master" AutoEventWireup="true" CodeBehind="AlunoCalendarioCurso.aspx.cs" Inherits="WebInterface.AreaRestrita.AdmSiga.Cursos.AlunoCalendarioCurso" %>
<%@ Register Src="~/AreaRestrita/Controles/BotaoSair.ascx" TagName="BotaoSair" TagPrefix="uc" %>
<%@ Register Src="~/AreaRestrita/Controles/BotaoVoltar.ascx" TagName="BotaoVoltar" TagPrefix="uc" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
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
        <div class="row">
            <h2 Class="Titulo" style="text-align:center;"><br />Matricular Aluno a Datas do Curso</h2>
                <div class="col-100 Subtitulo" style="text-align:left;margin-left:0;">Aluno</div>
                <div class="col-100" style="text-align:left;">
                    <asp:Label ID="lblAlunoCurso" runat="server" Text=""></asp:Label>
                    <asp:TextBox ID="txtIdAluno" runat="server" Visible="false"></asp:TextBox>
                    <asp:TextBox ID="txtNomAluno" runat="server" Visible="false"></asp:TextBox>
                    <asp:TextBox ID="txtEmail" runat="server" Visible="false"></asp:TextBox>
                    <asp:TextBox ID="txtIdCurso" runat="server" Visible="false"></asp:TextBox>
                    <asp:TextBox ID="txtNomCurso" runat="server" Visible="false"></asp:TextBox>
                    <asp:TextBox ID="txtSituacao" runat="server" Visible="false"></asp:TextBox>
                    <asp:TextBox ID="txtCurso" runat="server" Visible="false"></asp:TextBox>
                    <asp:TextBox ID="txtIdInscricao" runat="server" Visible="false"></asp:TextBox>
                    <asp:TextBox ID="txtDataHora" runat="server" Visible="false"></asp:TextBox>
                    <asp:TextBox ID="txtFormato" runat="server" Visible="false"></asp:TextBox>
                </div>
                <div class="col-100 Subtitulo" style="text-align:left;margin-left:0;">Curso</div>
                <div class="col-100" style="text-align:left;">
                    <asp:Label ID="lblCurso" runat="server" Text=""></asp:Label>
                </div>
            </div>

            <div class="row">
                &nbsp;&nbsp;<b>Selecione o curso para matricular:</b> <asp:DropDownList ID="ddlCurso" runat="server" cssclass="ComboBox" datatextfield="DSC"
                datavaluefield="COD" width="400px" autopostback="True" OnSelectedIndexChanged="ddlCurso_SelectedIndexChanged"></asp:DropDownList>
            </div>

            <div class="row" id="divModulosDatas" runat="server">
                <div class="col-100" style="text-align:center;">
                    <asp:DataGrid ID="gdvDatas" runat="server" SelectedItemStyle-Font-Bold="true" AutoGenerateColumns="false"
					    SelectedItemStyle-BorderStyle="Solid" SelectedItemStyle-Font-Italic="true" CellPadding="4"
					    BorderWidth="1px" Width="100%" CssClass="tabelaFonteMenor" ItemStyle-HorizontalAlign="Left"
                        HeaderStyle-HorizontalAlign="Center">
					    <SelectedItemStyle Font-Italic="True" Font-Bold="True" BorderStyle="Solid" BackColor="BurlyWood">
					    </SelectedItemStyle>
					    <AlternatingItemStyle BackColor="#d4d4d4"></AlternatingItemStyle>
					    <HeaderStyle CssClass="DataGridHeader">
					    </HeaderStyle>
					    <Columns>
                            <asp:BoundColumn DataField="ID" HeaderText="ID" ItemStyle-CssClass="DataGridOcultaID" HeaderStyle-CssClass="DataGridOcultaID"></asp:BoundColumn>
					        <asp:TemplateColumn>
                                <ItemTemplate>
                                    <asp:CheckBox ID="chkRowData" runat="server" />
                                </ItemTemplate>
                            </asp:TemplateColumn>
                            <asp:BoundColumn DataField="NOM_MODULO" HeaderText="Nome Módulo"></asp:BoundColumn>
                            <asp:BoundColumn DataField="DTA_MODULO" HeaderText="Data Aula"></asp:BoundColumn>
                            <asp:BoundColumn DataField="HRA_INICIAL" HeaderText="Hora inicial"></asp:BoundColumn>
                            <asp:BoundColumn DataField="HRA_FINAL" HeaderText="Hora final"></asp:BoundColumn>
                            <asp:BoundColumn DataField="NUM_CAPACIDADE" HeaderText="Capacidade"></asp:BoundColumn>
                            <asp:BoundColumn DataField="DSC_FORMATO" HeaderText="Formato"></asp:BoundColumn>
                            </Columns>
					    <PagerStyle HorizontalAlign="Right" CssClass="titulo_grid" Mode="NumericPages"></PagerStyle>
				    </asp:DataGrid>
                </div>
                <div class="col-100" style="text-align:center;">
                    <asp:button id="btnAcao" runat="server" cssclass="botao" OnClientClick="mostrarLoading()" text="Matricular" Width="100px"
                    causesvalidation="False" OnClick="btnAcao_Click" />
                    <asp:button id="btnVerEmail" runat="server" cssclass="botao" OnClientClick="mostrarLoading()" text="Ver Email" Width="100px"
                    causesvalidation="False" OnClick="btnVerEmail_Click" />
	            </div>
            </div>

            <!-- Sobreposição -->
            <div id="overlay" style="display:none; position:fixed; top:0; left:0; width:100%; height:100%; 
                background-color:rgba(0,0,0,0.5); z-index:999;"></div>
            <!-- Popup -->
            <div id="myPopup" style="display:none; position:fixed; top:50%; left:50%; transform:translate(-50%, -50%); 
                width:900px; height:600px; background-color:white; border:1px solid black; padding:10px; z-index:1000;"
                class="divPopUp">
                <div class="row">
                    <div class="col-100">
                        <div class="row">
                            <div class="col-100 Subtitulo" style="text-align:center;margin:0;padding:0;">
                                Aluno recebeerá o email abaixo. Valide e clique em enviar.
                            </div>
                        </div>
                        <div class="row">
                            <div class="col-100">
                                <asp:Label ID="lblEmail" runat="server"></asp:Label>
                            </div>
                        </div>
                        <div class="row">
                            <div class="col-100" style="text-align:center;">
                                <asp:button id="btnEnviarEmail" runat="server" cssclass="botao" OnClientClick="mostrarLoading()" text="Enviar Email" Width="120px"
                                    causesvalidation="False" OnClick="btnEnviarEmail_Click" />
                            </div>
                        </div>
                        <br /><br /><br />
                        <div class="row">
                            <div class="col-100" style="text-align:center;">
                                <button class="botao" type="button" onclick="closePopup()">Fechar</button>
                            </div>
                        </div>
                    </div>
                </div>
            </div>


    <script type="text/javascript">
        function showPopup() {
            document.getElementById('overlay').style.display = 'block';
            document.getElementById('myPopup').style.display = 'block';
        }

        function closePopup() {
            document.getElementById('overlay').style.display = 'none';
            document.getElementById('myPopup').style.display = 'none';
        }
    </script>
    </div>
</form>
</asp:Content>