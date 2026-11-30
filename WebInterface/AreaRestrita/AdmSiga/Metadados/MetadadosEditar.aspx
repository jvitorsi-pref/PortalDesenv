<%@ Page Title="" Language="C#" MasterPageFile="~/AreaRestrita/Portal.Master" AutoEventWireup="true" CodeBehind="MetadadosEditar.aspx.cs" Inherits="WebInterface.AreaRestrita.AdmSiga.Metadados.MetadadosEditar" %>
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
            <uc:BotaoVoltar ID="BotaoVoltar" runat="server" Modo="visibilidade" />
        </div>
        <div class="col-50" style="text-align:right;">
            <uc:BotaoSair runat="server" ID="BotaoSair1" />
        </div>
    </div>
    <div class="AreaNaveg">
        <div class="row">
            <h2 Class="Titulo" style="text-align:center;"><br /><asp:Label CssClass="Titulo" ID="lblTitulo" runat="server" Text="lblTitulo"></asp:Label></h2>
            <div class="col-100" id="divNovoAdicionar" runat="server">
                <div class="col-25" style="text-align:left;font-weight:bold;">Tema/Camada à copiar:</div>
                <div class="col-75" style="text-align:left;">
                    <asp:dropdownlist id="ddlTemaCopia" runat="server" cssclass="ComboBox" datatextfield="DSC"
                    datavaluefield="COD" width="300px" autopostback="True" 
                        OnSelectedIndexChanged="ddlTemaCopia_SelectedIndexChanged">
                    </asp:dropdownlist>
                    <asp:dropdownlist id="ddlCamadaCopia" runat="server" cssclass="ComboBox" datatextfield="DSC"
                    datavaluefield="COD" width="300px" autopostback="True" Enabled="false" 
                        OnSelectedIndexChanged="ddlCamadaCopia_SelectedIndexChanged">
                    </asp:dropdownlist>
                    <asp:button id="btnCopiarTemaCamada" runat="server" cssclass="botao" Width="150px" causesvalidation="False" 
                    text="Copiar Dados" OnClick="btnCopiarTemaCamada_Click" Enabled="false" />
                </div>
            </div>
            <div class="col-25" style="text-align:left;font-weight:bold;">ID: </div>
            <div class="col-75" style="text-align:left;">
                <asp:TextBox ID="txtID" runat="server" BorderStyle="None" BackColor="#f4f4f4" ForeColor="#959595"
                    Enabled="false"></asp:TextBox>
            </div>
            <div class="col-100 Subtitulo" style="text-align:left;margin-left:0;">TEMA</div>
	        <div class="col-25" style="text-align:left;font-weight:bold;">Tema</div>
	        <div class="col-75" style="text-align:left;">
                <asp:dropdownlist id="ddlTema" runat="server" cssclass="ComboBox" datatextfield="DSC"
                datavaluefield="COD" width="300px" autopostback="True" OnSelectedIndexChanged="ddlTema_SelectedIndexChanged">
                </asp:dropdownlist>
                <asp:TextBox ID="txtTipo" runat="server" Visible="false"></asp:TextBox>
                <asp:TextBox ID="txtPagTema" runat="server" Visible="false"></asp:TextBox>
                <asp:TextBox ID="txtPagCamada" runat="server" Visible="false"></asp:TextBox>
                <asp:TextBox ID="txtpPagResponsavel" runat="server" Visible="false"></asp:TextBox>
                <asp:TextBox ID="txtpPagPalavraChave" runat="server" Visible="false"></asp:TextBox>
                <asp:TextBox ID="txtpPagSituacao" runat="server" Visible="false"></asp:TextBox>
                <asp:TextBox ID="txtPagInde" runat="server" Visible="false"></asp:TextBox>
	        </div>
	        <div class="col-25" style="text-align:left;font-weight:bold;">Camada</div>
	        <div class="col-75" style="text-align:left;">
                <asp:dropdownlist id="ddlCamada" runat="server" cssclass="ComboBox" datatextfield="DSC"
                datavaluefield="COD" width="500px" autopostback="True" OnSelectedIndexChanged="ddlCamada_SelectedIndexChanged">
                </asp:dropdownlist>
	        </div>
	        <div class="col-25" style="text-align:left;font-weight:bold;">Situação</div>
	        <div class="col-75" style="text-align:left;">
                <asp:dropdownlist id="ddlStatusMetadado" runat="server" cssclass="ComboBox" datatextfield="DSC"
                datavaluefield="COD" width="300px" autopostback="false">
                </asp:dropdownlist>
	        </div>
            <br />
            <div class="col-100 Subtitulo" style="text-align:left;margin-left:0;">IDENTIFICAÇÃO</div>
	        <div class="col-100 Subtitulo" style="text-align:left;margin-left:0;">Citação</div>
	        <div class="col-25" style="text-align:left;font-weight:bold;">Título</div>
	        <div class="col-75" style="text-align:left;">
                <asp:TextBox ID="txtCitacaoTitulo" runat="server" Width="600px" CssClass="caixa_texto_menor" 
                    placeholder="Titulo de ocorrência única do conjunto de dados"></asp:TextBox>
	        </div>
	        <div class="col-25" style="text-align:left;font-weight:bold;">Data</div>
	        <div class="col-75" style="text-align:left;">
                <asp:TextBox ID="txtCitacaoData" runat="server" Width="100px" onkeyup="formataData(this,event)" MaxLength="10"
                    CssClass="caixa_texto_menor"></asp:TextBox>
                <cc1:CalendarExtender id="CalendarExtender1" runat="server" TargetControlID="txtCitacaoData" Format="dd/MM/yyyy"></cc1:CalendarExtender>
	        </div>
	        <div class="col-25" style="text-align:left;font-weight:bold;">Tipo de Data</div>
	        <div class="col-75" style="text-align:left;"> 
                <asp:dropdownlist id="ddlCitacaoTipoData" runat="server" cssclass="ComboBox" datatextfield="DSC"
                datavaluefield="COD" width="300px" autopostback="false">
                </asp:dropdownlist>
	        </div>
	        <div class="col-25" style="text-align:left;font-weight:bold;">Resumo</div>
	        <div class="col-75" style="text-align:left;">
                <asp:TextBox ID="txtCitacaoResumo" runat="server" Width="600px" MaxLength="1000"  
                CssClass="caixa_texto_menor" Height="200px" TextMode="MultiLine" placeholder="Breve resumo sobre o conteúdo do CDG. O resumo deve sintetizar os aspectos fundamentais do recurso em termos de conteúdo, extensão geográfica, data, escala, nome da série, produtor ou entidade responsável, fontes utilizadas, etc. Recomenda-se que o resumo situe o CDG dentro do contexto do projeto que o abrange (global, nacional, regional). Deve-se evitar detalhamentos  sobre os insumos. Esse procedimento deverá ser feito na entidade Linhagem da seção Qualidade."></asp:TextBox>
	        </div>
	        <div class="col-25" style="text-align:left;font-weight:bold;">Status</div>
	        <div class="col-75" style="text-align:left;">
                <asp:dropdownlist id="ddlCitacaoStatus" runat="server" cssclass="ComboBox" datatextfield="DSC"
                datavaluefield="COD" width="300px" autopostback="false">
                </asp:dropdownlist>
	        </div>
	        <div class="col-100 Subtitulo" style="text-align:left;margin-left:0;">Responsável pela Camada</div>
	        <div class="col-25" style="text-align:left;font-weight:bold;">Setor</div>
	        <div class="col-75" style="text-align:left;">
                <asp:TextBox ID="txtRespNome" runat="server" Width="400px" CssClass="caixa_texto_menor"
                    placeholder="Nome do Responsavel Pelos Dados"></asp:TextBox>
	        </div>
	        <div class="col-25" style="text-align:left;font-weight:bold;">E-mail</div>
	        <div class="col-75" style="text-align:left;">
                <asp:TextBox ID="txtRespEmail" runat="server" Width="400px" CssClass="caixa_texto_menor"></asp:TextBox>
	        </div>
	        <div class="col-25" style="text-align:left;font-weight:bold;">Função</div>
	        <div class="col-75" style="text-align:left;">
                <asp:dropdownlist id="ddlRespFuncao" runat="server" cssclass="ComboBox" datatextfield="DSC"
                datavaluefield="COD" width="300px" autopostback="false">
                </asp:dropdownlist>
	        </div>
	        <div class="col-25" style="text-align:left;font-weight:bold;">Nome da Organização</div>
	        <div class="col-75" style="text-align:left;">
                <asp:TextBox ID="txtRespOrganiz" runat="server" Width="400px" CssClass="caixa_texto_menor"></asp:TextBox>
	        </div>
	        <div class="col-25" style="text-align:left;font-weight:bold;">Telefone</div>
	        <div class="col-75" style="text-align:left;">
                <asp:TextBox ID="txtRespTelefone" runat="server" Width="400px" CssClass="caixa_texto_menor"></asp:TextBox>
	        </div>
	        <div class="col-25" style="text-align:left;font-weight:bold;">Endereço</div>
	        <div class="col-75" style="text-align:left;">
                <asp:TextBox ID="txtRespEndereco" runat="server" Width="400px" CssClass="caixa_texto_menor"></asp:TextBox>
	        </div>
	        <div class="col-25" style="text-align:left;font-weight:bold;">Cidade</div>
	        <div class="col-75" style="text-align:left;">
                <asp:TextBox ID="txtRespCidade" runat="server" Width="400px" CssClass="caixa_texto_menor"></asp:TextBox>
	        </div>
	        <div class="col-25" style="text-align:left;font-weight:bold;">Área Administrativa</div>
	        <div class="col-75" style="text-align:left;">
                <asp:TextBox ID="txtRespUf" runat="server" Width="400px" CssClass="caixa_texto_menor"></asp:TextBox>
	        </div>
	        <div class="col-25" style="text-align:left;font-weight:bold;">CEP</div>
	        <div class="col-75" style="text-align:left;">
                <asp:TextBox ID="txtRespCep" runat="server" Width="400px" CssClass="caixa_texto_menor"></asp:TextBox>
	        </div>
	        <div class="col-25" style="text-align:left;font-weight:bold;">País</div>
	        <div class="col-75" style="text-align:left;">
                <asp:TextBox ID="txtRespPais" runat="server" Width="400px" CssClass="caixa_texto_menor"></asp:TextBox>
	        </div>
	        <div class="col-100 Subtitulo" style="text-align:left;margin-left:0;">Palavras-chaves Descritivas</div>
            <br />&nbsp;&nbsp;&nbsp;&nbsp;Para diferentes palavras-chaves de um mesmo assunto (tipo), utilizar ponto e vírgula. Exemplo: UBS;posto de saúde
	        <div class="col-25" style="text-align:left;font-weight:bold;">Tipo de Palavra-Chave</div>
	        <div class="col-75" style="text-align:left;">
                <asp:dropdownlist id="ddlPalavraChaveTipo" runat="server" cssclass="ComboBox" datatextfield="DSC"
                datavaluefield="COD" width="300px" autopostback="false">
                </asp:dropdownlist>
	        </div>
	        <div class="col-25" style="text-align:left;font-weight:bold;">Palavra-Chave</div>
	        <div class="col-75" style="text-align:left;">
                <asp:TextBox ID="txtPalavraChaveDesc" runat="server" Width="600px" MaxLength="1000"  
                CssClass="caixa_texto_menor" Height="120px" TextMode="MultiLine"></asp:TextBox>
	        </div>
            <br />
            <div class="col-100 Subtitulo" style="text-align:left;margin-left:0;">IDENTIFICAÇÃO DO CDG</div>
	        <div class="col-25" style="text-align:left;font-weight:bold;">Tipo de Representação Espacial</div>
	        <div class="col-75" style="text-align:left;">
                <asp:dropdownlist id="ddlCDGTipoRepresEspacial" runat="server" cssclass="ComboBox" datatextfield="DSC"
                datavaluefield="COD" width="200px" autopostback="false">
                </asp:dropdownlist>
	        </div>
	        <div class="col-25" style="text-align:left;font-weight:bold;">Escala Equivalente</div>
	        <div class="col-75" style="text-align:left;">
                <asp:TextBox ID="txtCDGEscala" runat="server" Width="120px" CssClass="caixa_texto_menor"></asp:TextBox>
	        </div>
	        <div class="col-25" style="text-align:left;font-weight:bold;">Idioma</div>
	        <div class="col-75" style="text-align:left;">
                <asp:dropdownlist id="ddlCDGIdioma" runat="server" cssclass="ComboBox" datatextfield="DSC"
                datavaluefield="COD" width="120px" autopostback="false">
                </asp:dropdownlist>
	        </div>
	        <div class="col-25" style="text-align:left;font-weight:bold;">Norma de codificação de caracteres</div>
	        <div class="col-75" style="text-align:left;">
                <asp:dropdownlist id="ddlCDGNormaCodifCaract" runat="server" cssclass="ComboBox" datatextfield="DSC"
                datavaluefield="COD" width="120px" autopostback="false">
                </asp:dropdownlist>
	        </div>
	        <div class="col-25" style="text-align:left;font-weight:bold;">Categoria Temática</div>
	        <div class="col-75" style="text-align:left;">
                <asp:dropdownlist id="ddlCDGCategTematica" runat="server" cssclass="ComboBox" datatextfield="DSC"
                datavaluefield="COD" width="300px" autopostback="false">
                </asp:dropdownlist>
	        </div>
	        <div class="col-100 Subtitulo" style="text-align:left;margin-left:0;">Extensão Geográfica - Retangulo Envolvente</div>
	        <div class="col-25" style="text-align:left;font-weight:bold;">Latitude Limitrofe Norte</div>
	        <div class="col-75" style="text-align:left;">
                <asp:TextBox ID="txtExtLatLimNorte" runat="server" Width="100px" CssClass="caixa_texto_menor"></asp:TextBox>
	        </div>
	        <div class="col-25" style="text-align:left;font-weight:bold;">Latitude Limitrofe Sul</div>
	        <div class="col-75" style="text-align:left;">
                <asp:TextBox ID="txtExtLatLimSul" runat="server" Width="100px" CssClass="caixa_texto_menor"></asp:TextBox>
	        </div>
	        <div class="col-25" style="text-align:left;font-weight:bold;">Longitude Limitrofe Leste</div>
	        <div class="col-75" style="text-align:left;">
                <asp:TextBox ID="txtExtLongLimLeste" runat="server" Width="100px" CssClass="caixa_texto_menor"></asp:TextBox>
	        </div>
	        <div class="col-25" style="text-align:left;font-weight:bold;">Longitude Limitrofe Oeste</div>
	        <div class="col-75" style="text-align:left;">
                <asp:TextBox ID="txtExtLongLimOeste" runat="server" Width="100px" CssClass="caixa_texto_menor"></asp:TextBox>
                <asp:button id="btnRetanguloEnvolvente" runat="server" cssclass="botao" text="Carregar Dados" onclick="btnRetanguloEnvolvente_Click" />
	        </div>
            <br />
            <div class="col-100 Subtitulo" style="text-align:left;margin-left:0;">QUALIDADE</div>
	        <div class="col-25" style="text-align:left;font-weight:bold;">Declaração</div>
	        <div class="col-75" style="text-align:left;">
                <asp:TextBox ID="txtQualidadeDeclaracao" runat="server" Width="600px" MaxLength="1000"  
                CssClass="caixa_texto_menor" Height="200px" TextMode="MultiLine"
                placeholder="Informação sobre os processos ou dados de base utilizados na construção dos dados especificados no âmbito, ou declaração relativa à ausência de conhecimento sobre o histórico. A 'Declaração' é a descrição geral sobre o conhecimento do produtor sobre o histórico de produção de um CDG. Na 'Declaração' os processos e fontes de dados podem ser descritos textualmente."></asp:TextBox>
	        </div>
            <br />
            <div class="col-100 Subtitulo" style="text-align:left;margin-left:0;">MANUTENÇÃO</div>
	        <div class="col-25" style="text-align:left;font-weight:bold;">Frequência de manutenção</div>
	        <div class="col-75" style="text-align:left;">
                <asp:dropdownlist id="ddlManutFrequencia" runat="server" cssclass="ComboBox" datatextfield="DSC"
                datavaluefield="COD" width="300px" autopostback="false">
                </asp:dropdownlist>
	        </div>
            <br />
            <div class="col-100 Subtitulo" style="text-align:left;margin-left:0;">DISTRIBUIÇÃO</div>
	        <div class="col-25" style="text-align:left;font-weight:bold;">Nome do Formato</div>
	        <div class="col-75" style="text-align:left;">
                <asp:dropdownlist id="ddlDistribNomeFormato" runat="server" cssclass="ComboBox" datatextfield="DSC"
                datavaluefield="COD" width="300px" autopostback="false">
                </asp:dropdownlist>
	        </div>
	        <div class="col-25" style="text-align:left;font-weight:bold;">Versão do Formato</div>
	        <div class="col-75" style="text-align:left;">
                <asp:TextBox ID="txtDistribVersaoFormato" runat="server" Width="400px" CssClass="caixa_texto_menor"></asp:TextBox>
	        </div>
	        <div class="col-25" style="text-align:left;font-weight:bold;">Acesso Online - URL</div>
	        <div class="col-75" style="text-align:left;">
                <asp:TextBox ID="txtDistribUrl" runat="server" Width="400px" CssClass="caixa_texto_menor"></asp:TextBox>
	        </div>
            <br />
            <div class="col-100 Subtitulo" style="text-align:left;margin-left:0;">SISTEMA DE COORDENADA DE REFERÊNCIA</div>
	        <div class="col-25" style="text-align:left;font-weight:bold;">Projeção</div>
	        <div class="col-75" style="text-align:left;">
                <asp:TextBox ID="txtSistCoordProjecao" runat="server" Width="200px" CssClass="caixa_texto_menor"></asp:TextBox>
	        </div>
	        <div class="col-25" style="text-align:left;font-weight:bold;">Elipsóide</div>
	        <div class="col-75" style="text-align:left;">
                <asp:TextBox ID="txtSistCoordElipsoide" runat="server" Width="200px" CssClass="caixa_texto_menor"></asp:TextBox>
	        </div>
	        <div class="col-25" style="text-align:left;font-weight:bold;">Datum</div>
	        <div class="col-75" style="text-align:left;">
                <asp:TextBox ID="txtSistCoordDatum" runat="server" Width="200px" CssClass="caixa_texto_menor"></asp:TextBox>
	        </div>
	        <div class="col-25" style="text-align:left;font-weight:bold;">Código Identificador</div>
	        <div class="col-75" style="text-align:left;">
                <asp:TextBox ID="txtSistCoordCodIdent" runat="server" Width="200px" CssClass="caixa_texto_menor"></asp:TextBox>
	        </div>
            <br />
            <div class="col-100 Subtitulo" style="text-align:left;margin-left:0;">METAMETADADOS</div>
	        <div class="col-25" style="text-align:left;font-weight:bold;">Responsável pelo Metadado</div>
	        <div class="col-75" style="text-align:left;">
                <asp:button id="btnCopiaCola" runat="server" cssclass="botao" Width="500px" causesvalidation="False" 
                text="Copiar e Colar os dados do Responsável pelo Recurso" onclick="btnCopiaCola_Click" />
	        </div>
	        <div class="col-25" style="text-align:left;font-weight:bold;">Nome</div>
	        <div class="col-75" style="text-align:left;">
                <asp:TextBox ID="txtMetametaNome" runat="server" Width="400px"
                    placeholder="Nome do Responsavel Pelos Dados" CssClass="caixa_texto_menor"></asp:TextBox>
	        </div>
	        <div class="col-25" style="text-align:left;font-weight:bold;">E-mail</div>
	        <div class="col-75" style="text-align:left;">
                <asp:TextBox ID="txtMetametaEmail" runat="server" Width="400px" CssClass="caixa_texto_menor"></asp:TextBox>
	        </div>
	        <div class="col-25" style="text-align:left;font-weight:bold;">Função</div>
	        <div class="col-75" style="text-align:left;">
                <asp:dropdownlist id="ddlMetametaFuncao" runat="server" cssclass="ComboBox" datatextfield="DSC"
                datavaluefield="COD" width="300px" autopostback="false">
                </asp:dropdownlist>
	        </div>
	        <div class="col-25" style="text-align:left;font-weight:bold;">Setor/Organização</div>
	        <div class="col-75" style="text-align:left;">
                <asp:TextBox ID="txtMetametaSetorOrganiz" runat="server" Width="400px" CssClass="caixa_texto_menor"></asp:TextBox>
	        </div>
	        <div class="col-25" style="text-align:left;font-weight:bold;">Telefone</div>
	        <div class="col-75" style="text-align:left;">
                <asp:TextBox ID="txtMetametaTelefone" runat="server" Width="400px" CssClass="caixa_texto_menor"></asp:TextBox>
	        </div>
	        <div class="col-25" style="text-align:left;font-weight:bold;">Endereço</div>
	        <div class="col-75" style="text-align:left;">
                <asp:TextBox ID="txtMetametaEndereco" runat="server" Width="400px" CssClass="caixa_texto_menor"></asp:TextBox>
	        </div>
	        <div class="col-25" style="text-align:left;font-weight:bold;">Cidade</div>
	        <div class="col-75" style="text-align:left;">
                <asp:TextBox ID="txtMetametaCidade" runat="server" Width="400px" CssClass="caixa_texto_menor"></asp:TextBox>
	        </div>
	        <div class="col-25" style="text-align:left;font-weight:bold;">Área Administrativa</div>
	        <div class="col-75" style="text-align:left;">
                <asp:TextBox ID="txtMetametaAreaAdmin" runat="server" Width="400px" CssClass="caixa_texto_menor"></asp:TextBox>
	        </div>
	        <div class="col-25" style="text-align:left;font-weight:bold;">CEP</div>
	        <div class="col-75" style="text-align:left;">
                <asp:TextBox ID="txtMetametaCep" runat="server" Width="400px" CssClass="caixa_texto_menor"></asp:TextBox>
	        </div>
	        <div class="col-25" style="text-align:left;font-weight:bold;">País</div>
	        <div class="col-75" style="text-align:left;">
                <asp:TextBox ID="txtMetametaPais" runat="server" Width="400px" CssClass="caixa_texto_menor"></asp:TextBox>
	        </div>
	        <div class="col-25" style="text-align:left;font-weight:bold;">Designação da Norma e Perfil de Metadados</div>
	        <div class="col-75" style="text-align:left;">
                <asp:TextBox ID="txtMetametaDesigNorma" runat="server" Width="400px" CssClass="caixa_texto_menor"
                    Enabled="false"></asp:TextBox>
	        </div>
	        <div class="col-25" style="text-align:left;font-weight:bold;">Versão da Norma dos Metadados</div>
	        <div class="col-75" style="text-align:left;">
                <asp:TextBox ID="txtMetametaVersaoNorma" runat="server" Width="400px" CssClass="caixa_texto_menor"
                    Enabled="false"></asp:TextBox>
	        </div>
	        <div class="col-25" style="text-align:left;font-weight:bold;">Data dos Metadados</div>
	        <div class="col-75" style="text-align:left;">
                <asp:TextBox ID="txtMetametaData" runat="server" Width="400px" CssClass="caixa_texto_menor"
                    Enabled="false"></asp:TextBox>
	        </div>
	        <div class="col-25" style="text-align:left;font-weight:bold;">Identificador dos Metadados</div>
	        <div class="col-75" style="text-align:left;">
                <asp:TextBox ID="txtMetametaIdentificador" runat="server" Width="400px" CssClass="caixa_texto_menor"
                    Enabled="false"></asp:TextBox>
	        </div>
            <br />
            <div class="col-100 Subtitulo" style="text-align:left;margin-left:0;">BANCO DE DADOS</div>
	        <div class="col-25" style="text-align:left;font-weight:bold;">Tabela relacionada:</div>
	        <div class="col-75" style="text-align:left;">
                <asp:dropdownlist id="ddlTabela" runat="server" cssclass="ComboBox" datatextfield="DSC"
                datavaluefield="COD" width="400px" autopostback="false">
                </asp:dropdownlist>
	        </div>
	        <div class="col-25" style="text-align:left;font-weight:bold;">View relacionada:</div>
	        <div class="col-75" style="text-align:left;">
                <asp:dropdownlist id="ddlView" runat="server" cssclass="ComboBox" datatextfield="DSC"
                datavaluefield="COD" width="400px" autopostback="false">
                </asp:dropdownlist>
	        </div>
	        <div class="col-25" style="text-align:left;font-weight:bold;">Nome página de validação:</div>
	        <div class="col-75" style="text-align:left;">
                <asp:TextBox ID="txtNomePagValida" runat="server" Width="400px" CssClass="caixa_texto_menor"></asp:TextBox>
	        </div>
	        <div class="col-25" style="text-align:left;font-weight:bold;">Disponibilizar download:</div>
	        <div class="col-75" style="text-align:left;">
            <asp:DropDownList ID="ddlDisponivel"  runat="server" cssclass="ComboBox" 
                width="120px" AutoPostBack="false">
                    <asp:ListItem Value="">Selecione</asp:ListItem>
                    <asp:ListItem Value="S">SIM</asp:ListItem>
                    <asp:ListItem Value="N">NÃO</asp:ListItem>
            </asp:DropDownList>
	        </div>
	        <div class="col-25" style="text-align:left;font-weight:bold;">Disponibilizado na INDE:</div>
	        <div class="col-75" style="text-align:left;">
            <asp:DropDownList ID="ddlInde"  runat="server" cssclass="ComboBox" 
                width="120px" AutoPostBack="false">
                    <asp:ListItem Value="">Selecione</asp:ListItem>
                    <asp:ListItem Value="S">SIM</asp:ListItem>
                    <asp:ListItem Value="N">NÃO</asp:ListItem>
            </asp:DropDownList>
	        </div>
            <br />
	        <div class="col-100" style="text-align:center;">
                <asp:button id="btnAcao" runat="server" cssclass="botao" text="Acao" Width="100px"
                causesvalidation="False" onclick="btnAcao_Click" />
	        </div>
        </div>
    </div>
</form>
</asp:Content>

