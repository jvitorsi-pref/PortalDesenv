<%@ Page Title="" Language="C#" MasterPageFile="~/AreaRestrita/Portal.Master" AutoEventWireup="true" CodeBehind="LoteCondominio.aspx.cs" Inherits="WebInterface.AreaRestrita.CadastroFiscal.LoteCondominio" %>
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
                <h2 class="Titulo" style="text-align: center;">Gerar Lote de Condominios</h2>
                <div id="divPesquisar" runat="server" style="display: flex; justify-content: center; align-items: center;">
                    <p style="margin-right: 10px; font-weight:bold;">Classificação fiscal de origem</p>
                    <asp:TextBox ID="txtSetor" runat="server" CssClass="caixa_texto_menor" onkeypress="javascript:return handleEnter(this, event);"
                        maxlength="2" Width="30px" onkeyup="formataInteiro(this,event);" placeholder="00"></asp:textbox>
                    <p>.</p>
                    <asp:TextBox ID="txtQuadra" runat="server" CssClass="caixa_texto_menor" onkeypress="javascript:return handleEnter(this, event);"
                        maxlength="3" Width="60px" onkeyup="formataInteiro(this,event);" placeholder="000"></asp:textbox>
                    <p>.</p>
                    <asp:TextBox ID="txtLote" runat="server" CssClass="caixa_texto_menor" onkeypress="javascript:return handleEnter(this, event);"
                        maxlength="3" Width="60px" onkeyup="formataInteiro(this,event);" placeholder="000"></asp:textbox>
                    &nbsp;
                    <asp:Button ID="btnClassificacao" CssClass="botao" Text="Listar" runat="server" OnClick="btnClassificacao_Click"/>
                </div>

                <div id="divGeometria" runat="server">
                    <h2 class="Subtitulo" style="text-align: center; margin-left: 0;">:: LISTA LOTES SEM GEOMETRIA ::</h2>
                        <br /><br />
						<%--Datatable iniciar--%>
                        <table id="TabelaDados1" class="display DtaGrid DtaGridTable" data-hf-acao="<%= hfAcao1.ClientID %>" data-hf-id="<%= hfIdRegistro1.ClientID %>" data-botao="<%= btnTabelaDados1.ClientID %>" style="width: 100%;">
                            <thead>
                                <tr>
                                    <th></th> <!-- CheckBox -->
                                    <th>Classificação Fiscal Origem</th>
                                    <th>Classificação Fiscal Destino</th>
                                    <th>Setor Destino</th>
                                    <th>Quadra Destino</th>
                                    <th>Lote Destino</th>
                                    <th>Origem do Lote</th>
                                </tr>
                            </thead>
                            <tbody>
                                <asp:Repeater ID="rptTabelaDados1" runat="server">
                                    <ItemTemplate>
                                        <tr data-id='<%# Eval("ID") %>'>
                                            <td><input type="checkbox" class="action-icon" data-action="checkbox" title="Marcar" style="cursor:pointer;" /></td>
                                            <td><%# Eval("CLASS_FISCAL_ORIGEM") %></td>
                                            <td><%# Eval("CLASS_FISCAL_DESTINO") %></td>
                                            <td><%# Eval("SETOR_DESTINO") %></td>
                                            <td><%# Eval("QUADRA_DESTINO") %></td>
                                            <td><%# Eval("LOTE_DESTINO") %></td>
                                            <td><%# Eval("ORIGEM_LOTE") %></td>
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
                <br />
                <div id="divBotoes" style="text-align: center;" runat="server">
                    <asp:HiddenField ID="hfSelecionados" runat="server" ClientIDMode="Static" />
                    <asp:HiddenField ID="hfTotalSelecionados" runat="server" ClientIDMode="Static" />

                    <asp:Button ID="btnMarcar" runat="server" Text="Marcar Todos" CssClass="marcar-todos botao"
                        UseSubmitBehavior="false" OnClientClick="toggleCheckboxes(); return false;" TabIndex="5" />

                    &nbsp;<asp:Button ID="btnGerar" runat="server" Text="Gerar" CssClass="botao"
                        UseSubmitBehavior="false" OnClientClick="return enviarComPreparacao();" OnClick="btnGerar_Click" />

                    &nbsp;<asp:Button ID="btnLimpar" runat="server" CausesValidation="False" CssClass="botao"
                        OnClick="btnLimpar_Click" Text="Nova Consulta" TabIndex="7" />
                </div>
            </div>
        </div>
    </div>
    <script>
    function toggleCheckboxes() {
        const checkboxes = $('#TabelaDados1 input[type="checkbox"][data-action="checkbox"]');
        if (checkboxes.length === 0) return;

        const todosMarcados = checkboxes.filter(':checked').length === checkboxes.length;
        const marcar = todosMarcados; // Se todos já marcados, então devemos desmarcar

        checkboxes.prop('checked', !marcar); // marca ou desmarca

        const btn = document.getElementById('<%= btnMarcar.ClientID %>');
        if (btn) {
            btn.value = marcar ? 'Marcar Todos' : 'Desmarcar Todos'; // <- aqui usamos .value!
        }

        prepararSelecionados(); // atualiza os hidden fields
    }
    </script>
    <script>
        function prepararSelecionados() {
            const selecionados = [];

            $('#TabelaDados1 input[type="checkbox"][data-action="checkbox"]:checked').each(function () {
                const id = $(this).closest('tr').data('id');
                if (id) {
                    selecionados.push(id);
                }
            });

            $('#<%= hfSelecionados.ClientID %>').val(selecionados.join(','));
            $('#<%= hfTotalSelecionados.ClientID %>').val(selecionados.length);

            return true;
        }
    </script>
    <script>
        function enviarComPreparacao() {
            if (!prepararSelecionados()) {
                return false; // cancela o postback se nada selecionado
            }

            // Usa timeout para garantir que DOM foi atualizado antes do postback
            setTimeout(function () {
                __doPostBack('<%= btnGerar.UniqueID %>', '');
            }, 10);

            return false; // cancela o submit padrão
        }
</script>
</form>
</asp:Content>
