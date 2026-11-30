<%@ Page Title="" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="Estagio.aspx.cs" Inherits="WebInterface.Estagio" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <script type="text/javascript" src="Includes/JavaScripts/mascara.js"></script>
    <link rel="stylesheet" href="Includes/SweetAlert/sweetalert2.min.css"/>
    <script type="text/javascript" src="Includes/SweetAlert/sweetalert2.min.js"></script>
    <link rel="stylesheet" href="Includes/cookies/cookiealert.css">
    <link rel="stylesheet" href="Includes/cookies/cookiealert.js">
    <script src="Includes/JavaScripts/jquery.min.js"></script>
    <script>
        jQuery(function(){
            jQuery('.showSingle').click(function(){
               var target = $(this).attr('target');
                $('#div'+target).toggle('.hide');
            });
        });
    </script>
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
 <div class="container">
    <div class="card">
        <div class="card-body">
            <div class="row">
                <div class="col-100" id="divInfo" runat="server">
                    <p class="Titulo">Faça estágio conosco</p>
                    <p style='margin-left:50px'>
                        Procuramos por pessoas que fazem acontecer, que querem aprender e crescer conosco.
                        <br />
                        Que tal começar sua trajetoria profissional dentro de um orgão público?
                        <br />
                        Gostou da ideia? Então cadastre seus dados e inclua seu currículo.
                        <br />
                        O SIGA está crescendo e estamos sempre abrindo novas vagas para estágio.
                    </p>
                    <p class="Subtitulo">Àreas de Estágio</p>
                    <p class="SubSubtitulo" style='margin-left:100px'>1) Tecnologia da Informação</p>
                    <p style='margin-left:100px'>
                        <b>Curso:</b> Analise e Desenvolvimento de Sistema, Ciência da Computação, Sistema da Informação ou similar
                        <br />
                        <b>Atividades a serem desenvolvidas:</b> Desenvolvimento e manutenção do Portal Siga, desenvolvimento backend e frontend, 
                        suporte aos usuários do sistema Siga, dentre outras atividades relacionadas a TI.
                        <br />
                        <b>Conhecimentos necessários:</b> Noções estruturais, de regras e de programação. Boas práticas. 
                        No mínimo conhecimento básico nas linguagens: HTML, CSS, JavaScript.
                        <br />
                        <b>Conhecimentos desejados:</b> .NET, C#, SQL, PHP, Openlayers. Conhecimento básico de banco de dados e dados espaciais.

                    </p>
                    <p class="SubSubtitulo" style='margin-left:100px'>2) Planejamento Urbano</p>
                    <p style='margin-left:100px'>
                        <b>Curso:</b> Arquitetura, Geografia ou Planejamento Territorial.
                        <br />
                        <b>Atividades a serem desenvolvidas:</b> O estagiário irá auxiliar no desenvolvimento do Sistema de Informações Geográficas 
                        Andreense, utilizando-se dos conceitos de geoprocessamento, cartografia, sensoriamento remoto, modelagem de dados 
                        espaciais e sistemas de informação geográfica (SIG) de forma geral, além de apoiar o desenvolvimento de análises 
                        espaciais nas áreas de planejamento e gestão do território, além de ministrar treinamento de servidores no software QGIS.
                        <br />
                        <b>Conhecimentos necessários:</b> conhecimentos básicos em softwares de geoprocessamento, em especial o QGIS, representações 
                        computacionais do espaço (escala, unidades espaciais de análise e estruturas de dados em SIG), sensoriamento remoto, 
                        tratamento de dados sócio demográficos e ambientais.
                        <%--<br />
                        <b>Conhecimentos desejados:</b>--%>
                    </p>
                    <p class="Subtitulo">Benefícios</p>
                    <p style='margin-left:100px'>
                        <b>Auxílio transporte:</b> integral (sem desconto para o estagiário)
                        <br />
                        <b>Refeição:</b> No local e sem desconto para o estagiário
                        <br />
                        <b>Seguro de vida:</b> Sim
                        <br />
                        <b>Recesso remunerado:</b> 30 dias quando completar 1 ano de estágio
                        <br />
                        <b>Redução na jornada:</b> Em dias de prova presencial, mediante entrega do calendário de provas fornecido pela universidade.
                    </p>
                    <p class="Subtitulo">Contrato</p>
                    <p style='margin-left:100px'>
                        <b>Duração:</b> 1 ano, podendo ser renovado por mais 12 meses
                        <br />
                        <b>Carga horária:</b> 6 horas diárias
                        <br />
                        <b>Horário:</b> A combinar
                        <br />
                        <b>Valor da bolsa:</b> R$10,74 a hora efetivamente estagiada
                        <br />
                        <b>Local de estágio:</b> Praça IV Centenário, Centro - Santo André/SP (<u>estágio presencial</u>)
                        <br />
                        <b>Modalidade:</b> Estágio presencial
                    </p>
                    <br />
                    <p style="text-align:center;"><asp:button id="btnCadastrar" runat="server" cssclass="botao" text="Cadastrar currículo" causesvalidation="False" 
                        onclick="btnCadastrar_Click"  width="200px" /></p>
                </div>


                <div class="col-100" id="divGeral" runat="server">
                    <div class="row" style="background-color:#f4f4f4;">
                        <div class="col-100" style="text-align:center"><p class="Titulo">Queremos te conhecer!</p></div>
                        <div class="col-50" style="text-align:left;font-weight:bold;">Nome Completo:</div>
                        <div class="col-50" style="text-align:left;">
                            <asp:TextBox ID="txtNome" runat="server" CssClass="caixa_texto_menor" Width="430px" MaxLength="500"
                                placeholder="Digite o seu nome completo"
                                onkeypress="javascript:return handleEnter(this, event);"></asp:TextBox>
                        </div>
                        <div class="col-50" style="text-align:left;font-weight:bold;">E-mail:</div>
                        <div class="col-50" style="text-align:left;">
                            <asp:TextBox ID="txtEmail" runat="server" CssClass="caixa_texto_menor" width="430px" MaxLength="500"
                                placeholder="Digite o seu email, é como entraremos em contato"
                                onkeypress="javascript:return handleEnter(this, event);"></asp:TextBox>
                        </div>
                        <div class="col-50" style="text-align:left;font-weight:bold;">Cidade/Estado da residência:</div>
                        <div class="col-50" style="text-align:left;">
                            <asp:DropDownList ID="ddlCidade"  runat="server" cssclass="ComboBox" 
                                width="250px" AutoPostBack="false">
                                <asp:ListItem Value="">Selecione</asp:ListItem>
                                <asp:ListItem Value="Diadema">Diadema/SP</asp:ListItem>
                                <asp:ListItem Value="Guarulhos">Guarulhos/SP</asp:ListItem>
                                <asp:ListItem Value="Maua">Mauá/SP</asp:ListItem>
                                <asp:ListItem Value="Ribeirao">Ribeirão Pires/SP</asp:ListItem>
                                <asp:ListItem Value="RioGrande">Rio Grande da Serra/SP</asp:ListItem>
                                <asp:ListItem Value="SantoAndre">Santo André/SP</asp:ListItem>
                                <asp:ListItem Value="SaoBernardo">São Bernardo do Campo/SP</asp:ListItem>
                                <asp:ListItem Value="SaoCaetano">São Caetano do Sul/SP</asp:ListItem>
                                <asp:ListItem Value="SaoPaulo">São Paulo/SP</asp:ListItem>
                                <asp:ListItem Value="Outro">Outro</asp:ListItem>
                            </asp:DropDownList>
                        </div>
                        <div class="col-50" style="text-align:left;font-weight:bold;">Celular:</div>
                        <div class="col-50" style="text-align:left;">
                            <asp:TextBox ID="txtCelular" runat="server" Width="120px" placeholder="(11)9876-5432" onkeyup="formataCelular(this,event);"
                            onkeypress="javascript:return handleEnter(this, event);" CssClass="caixa_texto_menor" MaxLength="15"></asp:TextBox>
                        </div>
                        <div class="col-50" style="text-align:left;font-weight:bold;">Qual o nome da faculdade?</div>
                        <div class="col-50" style="text-align:left;">
                            <asp:TextBox ID="txtFaculdade" runat="server" CssClass="caixa_texto_menor" Width="430px" MaxLength="200"
                                placeholder="Informe o nome da sua faculdade"
                                onkeypress="javascript:return handleEnter(this, event);"></asp:TextBox>
                        </div>
                        <div class="col-50" style="text-align:left;font-weight:bold;">Qual semestre está cursando?</div>
                        <div class="col-50" style="text-align:left;">
                            <asp:DropDownList ID="ddlSemestre"  runat="server" cssclass="ComboBox" 
                                width="150px" AutoPostBack="false">
                                <asp:ListItem Value="">Selecione</asp:ListItem>
                                <asp:ListItem Value="1">1º semestre</asp:ListItem>
                                <asp:ListItem Value="2">2º semestre</asp:ListItem>
                                <asp:ListItem Value="3">3º semestre</asp:ListItem>
                                <asp:ListItem Value="4">4º semestre</asp:ListItem>
                                <asp:ListItem Value="5">5º semestre</asp:ListItem>
                                <asp:ListItem Value="6">6º semestre</asp:ListItem>
                                <asp:ListItem Value="7">7º semestre</asp:ListItem>
                                <asp:ListItem Value="8">8º semestre</asp:ListItem>
                                <asp:ListItem Value="9">9º semestre</asp:ListItem>
                                <asp:ListItem Value="10">10º semestre</asp:ListItem>
                            </asp:DropDownList>
                        </div>
                        <div class="col-50" style="text-align:left;font-weight:bold;">Qual o mês e ano previsto de conclusão?</div>
                        <div class="col-50" style="text-align:left;">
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
                        <div class="col-50" style="text-align:left;font-weight:bold;">Possui outra formação (tecnólogo ou graduação) anterior? Se sim, qual?</div>
                        <div class="col-50" style="text-align:left;">
                            <asp:TextBox ID="txtOutraFormacao" runat="server" CssClass="caixa_texto_menor" Width="430px" MaxLength="200"
                                placeholder="Opcional"
                                onkeypress="javascript:return handleEnter(this, event);"></asp:TextBox>
                        </div>
                        <div class="col-50" style="text-align:left;font-weight:bold;">Qual seu nível de inglês:</div>
                        <div class="col-50" style="text-align:left;">
                            <asp:DropDownList ID="ddlIngles"  runat="server" cssclass="ComboBox" 
                                width="250px" AutoPostBack="false">
                                <asp:ListItem Value="">Selecione</asp:ListItem>
                                <asp:ListItem Value="A1">A1 - Iniciante</asp:ListItem>
                                <asp:ListItem Value="A2">A2 - Básico</asp:ListItem>
                                <asp:ListItem Value="B1">B1 - Intermediário</asp:ListItem>
                                <asp:ListItem Value="B2">B2 - Usuário independente</asp:ListItem>
                                <asp:ListItem Value="C1">C1 - Proficiência operativa eficaz</asp:ListItem>
                                <asp:ListItem Value="C2">C2 - Domínio pleno</asp:ListItem>
                                <asp:ListItem Value="N">Nativo</asp:ListItem>
                            </asp:DropDownList>
                        </div>
                        <div class="col-50" style="text-align:left;font-weight:bold;">Possui LinkedIn? Se sim, qual?</div>
                        <div class="col-50" style="text-align:left;">
                            <asp:TextBox ID="txtLinkedin" runat="server" CssClass="caixa_texto_menor" Width="430px" MaxLength="500"
                                placeholder="Informe a URL completa"
                                onkeypress="javascript:return handleEnter(this, event);"></asp:TextBox>
                        </div>
                        <div class="col-50" style="text-align:left;font-weight:bold;">Qual a sua disponibilidade de iniciar o estágio? Imediata ou precisa se desligar de algum lugar?</div>
                        <div class="col-50" style="text-align:left;">
                            <asp:TextBox ID="ddlDispInicio" runat="server" CssClass="caixa_texto_menor" Width="430px" MaxLength="500"
                                placeholder="Informe quando pode iniciar"
                            onkeypress="javascript:return handleEnter(this, event);"></asp:TextBox>
                        </div>
                        <div class="col-50" style="text-align:left;font-weight:bold;">Como propõe compensar a sua falta de experiência?</div>
                        <div class="col-50" style="text-align:left;">
                            <asp:TextBox ID="txtFaltaExper" runat="server" CssClass="caixa_texto_menor" Width="430px" MaxLength="1000"
                                placeholder="Máximo de 1000 caracteres" TextMode="MultiLine"
                            onkeypress="javascript:return handleEnter(this, event);"></asp:TextBox>
                        </div>
                        <div class="col-50" style="text-align:left;font-weight:bold;">Qual seu maior desafio?</div>
                        <div class="col-50" style="text-align:left;">
                            <asp:TextBox ID="txtDesafio" runat="server" CssClass="caixa_texto_menor" Width="430px" MaxLength="1000"
                                placeholder="Máximo de 1000 caracteres" TextMode="MultiLine"
                            onkeypress="javascript:return handleEnter(this, event);"></asp:TextBox>
                        </div>
                        <div class="col-50" style="text-align:left;font-weight:bold;">Quer estagiar em qual área?</div>
                        <div class="col-50" style="text-align:left;">
                            <asp:DropDownList ID="ddlArea"  runat="server" cssclass="ComboBox" 
                                width="250px" AutoPostBack="true" OnSelectedIndexChanged="ddlArea_SelectedIndexChanged">
                                <asp:ListItem Value="">Selecione</asp:ListItem>
                                <asp:ListItem Value="P">Planejamento Urbano</asp:ListItem>
                                <asp:ListItem Value="T">Tecnologia da Informação</asp:ListItem>
                            </asp:DropDownList>
                        </div>

                        <div class="col-100" id="divTecnologia" runat="server">
                            <div class="row">
                                <div class="col-100" style="text-align:left;font-weight:bold;">Queremos saber o nível do seu conhecimento na área de desenvolvimento de sistema.
                                </div>
                                <div class="col-50" style="text-align:left;font-weight:bold;">HTML - CSS</div>
                                <div class="col-50" style="text-align:left;">
                                    <asp:DropDownList ID="ddlHtmlCss"  runat="server" cssclass="ComboBox" 
                                        width="350px" AutoPostBack="false">
                                        <asp:ListItem Value="">Selecione</asp:ListItem>
                                        <asp:ListItem Value="1">Não tenho conhecimento</asp:ListItem>
                                        <asp:ListItem Value="2">Conheço, apenas estudei/estudo na faculdade/curso</asp:ListItem>
                                        <asp:ListItem Value="3">Conheço e implemento no nível básico</asp:ListItem>
                                        <asp:ListItem Value="4">Conheço e implemento no nível intermediário</asp:ListItem>
                                        <asp:ListItem Value="5">Conheço e implemento no nível avançado</asp:ListItem>
                                    </asp:DropDownList>
                                </div>
                                <div class="col-50" style="text-align:left;font-weight:bold;">JAVASCRIPT</div>
                                <div class="col-50" style="text-align:left;">
                                    <asp:DropDownList ID="ddlJavascript"  runat="server" cssclass="ComboBox" 
                                        width="350px" AutoPostBack="false">
                                        <asp:ListItem Value="">Selecione</asp:ListItem>
                                        <asp:ListItem Value="1">Não tenho conhecimento</asp:ListItem>
                                        <asp:ListItem Value="2">Conheço, apenas estudei/estudo na faculdade/curso</asp:ListItem>
                                        <asp:ListItem Value="3">Conheço e implemento no nível básico</asp:ListItem>
                                        <asp:ListItem Value="4">Conheço e implemento no nível intermediário</asp:ListItem>
                                        <asp:ListItem Value="5">Conheço e implemento no nível avançado</asp:ListItem>
                                    </asp:DropDownList>
                                </div>
                                <div class="col-50" style="text-align:left;font-weight:bold;">C# .NET</div>
                                <div class="col-50" style="text-align:left;">
                                    <asp:DropDownList ID="ddlCNet"  runat="server" cssclass="ComboBox" 
                                        width="350px" AutoPostBack="false">
                                        <asp:ListItem Value="">Selecione</asp:ListItem>
                                        <asp:ListItem Value="1">Não tenho conhecimento</asp:ListItem>
                                        <asp:ListItem Value="2">Conheço, apenas estudei/estudo na faculdade/curso</asp:ListItem>
                                        <asp:ListItem Value="3">Conheço e implemento no nível básico</asp:ListItem>
                                        <asp:ListItem Value="4">Conheço e implemento no nível intermediário</asp:ListItem>
                                        <asp:ListItem Value="5">Conheço e implemento no nível avançado</asp:ListItem>
                                    </asp:DropDownList>
                                </div>
                                <div class="col-50" style="text-align:left;font-weight:bold;">PYTHON</div>
                                <div class="col-50" style="text-align:left;">
                                    <asp:DropDownList ID="ddlPhyton"  runat="server" cssclass="ComboBox" 
                                        width="350px" AutoPostBack="false">
                                        <asp:ListItem Value="">Selecione</asp:ListItem>
                                        <asp:ListItem Value="1">Não tenho conhecimento</asp:ListItem>
                                        <asp:ListItem Value="2">Conheço, apenas estudei/estudo na faculdade/curso</asp:ListItem>
                                        <asp:ListItem Value="3">Conheço e implemento no nível básico</asp:ListItem>
                                        <asp:ListItem Value="4">Conheço e implemento no nível intermediário</asp:ListItem>
                                        <asp:ListItem Value="5">Conheço e implemento no nível avançado</asp:ListItem>
                                    </asp:DropDownList>
                                </div>
                                <div class="col-50" style="text-align:left;font-weight:bold;">JAVA</div>
                                <div class="col-50" style="text-align:left;">
                                    <asp:DropDownList ID="ddlJava"  runat="server" cssclass="ComboBox" 
                                        width="350px" AutoPostBack="false">
                                        <asp:ListItem Value="">Selecione</asp:ListItem>
                                        <asp:ListItem Value="1">Não tenho conhecimento</asp:ListItem>
                                        <asp:ListItem Value="2">Conheço, apenas estudei/estudo na faculdade/curso</asp:ListItem>
                                        <asp:ListItem Value="3">Conheço e implemento no nível básico</asp:ListItem>
                                        <asp:ListItem Value="4">Conheço e implemento no nível intermediário</asp:ListItem>
                                        <asp:ListItem Value="5">Conheço e implemento no nível avançado</asp:ListItem>
                                    </asp:DropDownList>
                                </div>
                                <div class="col-50" style="text-align:left;font-weight:bold;">SQL</div>
                                <div class="col-50" style="text-align:left;">
                                    <asp:DropDownList ID="ddlSql"  runat="server" cssclass="ComboBox" 
                                        width="350px" AutoPostBack="false">
                                        <asp:ListItem Value="">Selecione</asp:ListItem>
                                        <asp:ListItem Value="1">Não tenho conhecimento</asp:ListItem>
                                        <asp:ListItem Value="2">Conheço, apenas estudei/estudo na faculdade/curso</asp:ListItem>
                                        <asp:ListItem Value="3">Conheço e implemento no nível básico</asp:ListItem>
                                        <asp:ListItem Value="4">Conheço e implemento no nível intermediário</asp:ListItem>
                                        <asp:ListItem Value="5">Conheço e implemento no nível avançado</asp:ListItem>
                                    </asp:DropDownList>
                                </div>
                                <div class="col-50" style="text-align:left;font-weight:bold;">OPENLAYERS</div>
                                <div class="col-50" style="text-align:left;">
                                    <asp:DropDownList ID="ddlOpenLayers"  runat="server" cssclass="ComboBox" 
                                        width="350px" AutoPostBack="false">
                                        <asp:ListItem Value="">Selecione</asp:ListItem>
                                        <asp:ListItem Value="1">Não tenho conhecimento</asp:ListItem>
                                        <asp:ListItem Value="2">Conheço, apenas estudei/estudo na faculdade/curso</asp:ListItem>
                                        <asp:ListItem Value="3">Conheço e implemento no nível básico</asp:ListItem>
                                        <asp:ListItem Value="4">Conheço e implemento no nível intermediário</asp:ListItem>
                                        <asp:ListItem Value="5">Conheço e implemento no nível avançado</asp:ListItem>
                                    </asp:DropDownList>
                                </div>
                                <div class="col-50" style="text-align:left;font-weight:bold;">Conhece outras linguagens ou tecnologias? Se sim, qual o nível de conhecimento.</div>
                                <div class="col-50" style="text-align:left;">
                                    <asp:TextBox ID="txtOutrasLinguagens" runat="server" CssClass="caixa_texto_menor" Width="430px" MaxLength="500"
                                        placeholder="Máximo de 500 caracteres" TextMode="MultiLine"
                                        onkeypress="javascript:return handleEnter(this, event);"></asp:TextBox>
                                </div>
                                <div class="col-100" style="text-align:left;font-weight:bold;">Queremos saber o nível do seu conhecimento na área de desenvolvimento de sistema.
                                </div>
                                <div class="col-50" style="text-align:left;font-weight:bold;">Qual o nível do seu conhecimento em geoprocessamento?</div>
                                <div class="col-50" style="text-align:left;">
                                    <asp:DropDownList ID="ddlConheceGeo"  runat="server" cssclass="ComboBox" 
                                        width="450px" AutoPostBack="false">
                                        <asp:ListItem Value="">Selecione</asp:ListItem>
                                        <asp:ListItem Value="1">Não tenho conhecimento</asp:ListItem>
                                        <asp:ListItem Value="2">Já ouvi falar mas nunca pesquisei sobre geoprocessamento</asp:ListItem>
                                        <asp:ListItem Value="3">Conheço e sei responder ao básico</asp:ListItem>
                                        <asp:ListItem Value="4">Já estudei/trabalhei com geoprocessamento em algum nível</asp:ListItem>
                                        <asp:ListItem Value="5">Já trabalhei e desenvolvi na área de geoprocessamento</asp:ListItem>
                                    </asp:DropDownList>
                                </div>
                                <div class="col-50" style="text-align:left;font-weight:bold;">Conhece algum software de geoprocessamento?</div>
                                <div class="col-50" style="text-align:left;">
                                    <asp:DropDownList ID="ddlConheceSoftGeo"  runat="server" cssclass="ComboBox" 
                                        width="120px" AutoPostBack="false">
                                        <asp:ListItem Value="">Selecione</asp:ListItem>
                                        <asp:ListItem Value="S">Sim</asp:ListItem>
                                        <asp:ListItem Value="N">Não</asp:ListItem>
                                    </asp:DropDownList>
                                </div>
                                <div class="col-50" style="text-align:left;font-weight:bold;">Porque escolheu a área de tecnologia?</div>
                                <div class="col-50" style="text-align:left;">
                                    <asp:TextBox ID="txtPqEscolheuTi" runat="server" CssClass="caixa_texto_menor" Width="430px" MaxLength="1000"
                                        placeholder="Máximo de 1000 caracteres" TextMode="MultiLine"
                                    onkeypress="javascript:return handleEnter(this, event);"></asp:TextBox>
                                </div>
                                <div class="col-50" style="text-align:left;font-weight:bold;">Anexar currículo:</div>
                                <div class="col-50" style="text-align:left;">
                                    <asp:FileUpload ID="FileUpload" CssClass="caixa_texto_menor" runat="server" BorderColor="DarkGreen"></asp:FileUpload>
                                </div>
                                <div class="col-100" style="text-align:center">
                                    <asp:button id="btnSalvarTI" runat="server" cssclass="botao" text="Cadastrar currículo" causesvalidation="False" 
                                    onclick="btnSalvarTI_Click"  width="200px" />
                                </div>
                            </div>
                        </div>

                        <div class="col-100" id="divPlanejamento" runat="server">
                            <div class="row">


                                <div class="col-100" style="text-align:center">
                                    <asp:button id="btnSalvarPU" runat="server" cssclass="botao" text="Cadastrar currículo" causesvalidation="False" 
                                    onclick="btnSalvarPU_Click"  width="200px" />
                                </div>
                            </div>
                        </div>

                    </div>
                </div>                
            </div>
        </div>
    </div>
</div>

<div class="alert text-center cookiealert" role="alert">
    Usamos cookies em nosso site para fornecer uma experiência mais relevante 
     de navegação, lembrando suas preferências e visitas repetidas.
     <a href="PoliticaCookies.aspx" target="_blank">Leia mais</a>
    <button type="button" class="btn btn-primary btn-sm acceptcookies">
        Concordo
    </button>
</div>
<script src="Includes/cookies/cookiealert.js"></script>

</asp:Content>
