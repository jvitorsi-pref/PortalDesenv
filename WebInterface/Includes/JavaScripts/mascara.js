//
function formataMascara(campo, evt, formato) {
    evt = getEvent(evt);
    var tecla = getKeyCode(evt);
    if (!teclaValida(tecla))
        return;
    var result = "";
    var maskIdx = formato.length - 1;
    var error = false;
    var valor = campo.value;
    var posFinal = false;
    if (campo.setSelectionRange) {
        if (campo.selectionStart == valor.length)
            posFinal = true;
    }
    valor = valor.replace(/[^0123456789Xx]/g, '');
    for (var valIdx = valor.length - 1; valIdx >= 0 && maskIdx >= 0; --maskIdx) {
        var chr = valor.charAt(valIdx);
        var chrMask = formato.charAt(maskIdx);
        switch (chrMask) {
            case '#':
                if (!(/\d/.test(chr)))
                    error = true;
                result = chr + result;
                --valIdx;
                break;
            case '@':
                result = chr + result;
                --valIdx;
                break;
            default:
                result = chrMask + result;
        }
    }
    campo.value = result;
    campo.style.color = error ? 'red' : '';
    if (posFinal) {
        campo.selectionStart = result.length;
        campo.selectionEnd = result.length;
    }
    return result;
}

// Formata o campo valor monetário
//1.000.000,00
function formataValor(campo, evt) {
    var xPos = PosicaoCursor(campo);
    evt = getEvent(evt);
    var tecla = getKeyCode(evt);
    if (!teclaValida(tecla))
        return;
    vr = campo.value = filtraNumeros(filtraCampo(campo));
    if (vr.length > 0) {
        vr = parseFloat(vr.toString()).toString();
        tam = vr.length;
        if (tam == 1)
            campo.value = "0,0" + vr;
        if (tam == 2)
            campo.value = "0," + vr;
        if ((tam > 2) && (tam <= 5)) {
            campo.value = vr.substr(0, tam - 2) + ',' + vr.substr(tam - 2, tam);
        }
        if ((tam >= 6) && (tam <= 8)) {
            campo.value = vr.substr(0, tam - 5) + '.' + vr.substr(tam - 5, 3) + ',' + vr.substr(tam - 2, tam);
        }
        if ((tam >= 9) && (tam <= 11)) {
            campo.value = vr.substr(0, tam - 8) + '.' + vr.substr(tam - 8, 3) + '.' + vr.substr(tam - 5, 3) + ',' + vr.substr(tam - 2, tam);
        }
        if ((tam >= 12) && (tam <= 14)) {
            campo.value = vr.substr(0, tam - 11) + '.' + vr.substr(tam - 11, 3) + '.' + vr.substr(tam - 8, 3) + '.' + vr.substr(tam - 5, 3) + ',' + vr.substr(tam - 2, tam);
        }
        if ((tam >= 15) && (tam <= 18)) {
            campo.value = vr.substr(0, tam - 14) + '.' + vr.substr(tam - 14, 3) + '.' + vr.substr(tam - 11, 3) + '.' + vr.substr(tam - 8, 3) + '.' + vr.substr(tam - 5, 3) + ',' + vr.substr(tam - 2, tam);
        }
    }
    MovimentaCursor(campo, xPos);
}

// Formata data no padrão
//DD/MM/YYYY
function formataData(campo, evt) {
    var xPos = PosicaoCursor(campo);
    evt = getEvent(evt);
    var tecla = getKeyCode(evt);
    if (!teclaValida(tecla))
        return;
    vr = campo.value = filtraNumeros(filtraCampo(campo));
    tam = vr.length;
    if (tam >= 2 && tam < 4)
        campo.value = vr.substr(0, 2) + '/' + vr.substr(2);
    if (tam == 4)
        campo.value = vr.substr(0, 2) + '/' + vr.substr(2, 2) + '/';
    if (tam > 4)
        campo.value = vr.substr(0, 2) + '/' + vr.substr(2, 2) + '/' + vr.substr(4);
    MovimentaCursor(campo, xPos);
}

//Formata data e hora completa
//DD/MM/YYYY HH:MM
function formataDataeHora(campo, evt) {
    xPos = PosicaoCursor(campo);
    evt = getEvent(evt);
    var tecla = getKeyCode(evt);
    if (!teclaValida(tecla))
        return;
    vr = campo.value = filtraNumeros(filtraCampo(campo));
    tam = vr.length;
    if (tam >= 2 && tam < 4)
        campo.value = vr.substr(0, 2) + '/' + vr.substr(2);
    if (tam == 4)
        campo.value = vr.substr(0, 2) + '/' + vr.substr(2, 2) + '/';
    if (tam > 4)
        campo.value = vr.substr(0, 2) + '/' + vr.substr(2, 2) + '/' + vr.substr(4);
    if (tam > 8 && tam < 11)
        campo.value = vr.substr(0, 2) + '/' + vr.substr(2, 2) + '/' + vr.substr(4, 4) + ' ' + vr.substr(8, 2);
    if (tam >= 11)
        campo.value = vr.substr(0, 2) + '/' + vr.substr(2, 2) + '/' + vr.substr(4, 4) + ' ' + vr.substr(8, 2) + ':' + vr.substr(10);
    campo.value = campo.value.substr(0, 16);
    //    if(xPos == 2 || xPos == 5)
    //        xPos = xPos +1;
    //    if(xPos == 11 || xPos == 14)
    //        xPos = xPos +2;
    MovimentaCursor(campo, xPos);
}

// Formata só números
//1234567890
function formataInteiro(campo, evt) {
    xPos = PosicaoCursor(campo);
    evt = getEvent(evt);
    var tecla = getKeyCode(evt);
    if (!teclaValida(tecla))
        return;
    campo.value = filtraNumeros(filtraCampo(campo));
    MovimentaCursor(campo, xPos);
}

// Formata hora no padrao
//HH:mm
function formataHora(campo, evt) {
    xPos = PosicaoCursor(campo);
    evt = getEvent(evt);
    var tecla = getKeyCode(evt);
    if (!teclaValida(tecla))
        return;
    vr = campo.value = filtraNumeros(filtraCampo(campo));
    if (tam == 2)
        campo.value = vr.substr(0, 2) + ':';
    if (tam > 2 && tam < 5)
        campo.value = vr.substr(0, 2) + ':' + vr.substr(2);
    //    if(xPos == 2)
    //        xPos = xPos + 1;
    MovimentaCursor(campo, xPos);
}

// Formata só letras e traço (-)
function formataTitulo(campo, evt) {
    xPos = PosicaoCursor(campo);
    evt = getEvent(evt);
    var tecla = getKeyCode(evt);
    if (!teclaValida(tecla))
        return;
    campo.value = filtraCampoTitulo(campo);
    MovimentaCursor(campo, xPos);
}

// Formata só letras e underline (_)
function formataTituloArquivo(campo, evt) {
    xPos = PosicaoCursor(campo);
    evt = getEvent(evt);
    var tecla = getKeyCode(evt);
    if (!teclaValida(tecla))
        return;
    campo.value = filtraCampoTituloArquivo(campo);
    MovimentaCursor(campo, xPos);
}

//Formata Mês e Ano
//MM/yyyy
function formataMesAno(campo, evt) {
    var xPos = PosicaoCursor(campo);
    evt = getEvent(evt);
    var tecla = getKeyCode(evt);
    if (!teclaValida(tecla))
        return;
    vr = campo.value = filtraNumeros(filtraCampo(campo));
    tam = vr.length;
    if (tam >= 2)
        campo.value = vr.substr(0, 2) + '/' + vr.substr(2);
    MovimentaCursor(campo, xPos);
}

//formata CNPJ
//99.999.999/9999-99
function formataCNPJ(campo, evt) {
    var xPos = PosicaoCursor(campo);
    evt = getEvent(evt);
    var tecla = getKeyCode(evt);
    if (!teclaValida(tecla))
        return;
    vr = campo.value = filtraNumeros(filtraCampo(campo));
    tam = vr.length;
    if (tam >= 2 && tam < 5)
        campo.value = vr.substr(0, 2) + '.' + vr.substr(2);
    else if (tam >= 5 && tam < 8)
        campo.value = vr.substr(0, 2) + '.' + vr.substr(2, 3) + '.' + vr.substr(5);
    else if (tam >= 8 && tam < 12)
        campo.value = vr.substr(0, 2) + '.' + vr.substr(2, 3) + '.' + vr.substr(5, 3) + '/' + vr.substr(8);
    else if (tam >= 12)
        campo.value = vr.substr(0, 2) + '.' + vr.substr(2, 3) + '.' + vr.substr(5, 3) + '/' + vr.substr(8, 4) + '-' + vr.substr(12);
    MovimentaCursor(campo, xPos);
}

//formata CPF
//999.999.999-99
function formataCPF(campo, evt) {
    var xPos = PosicaoCursor(campo);
    evt = getEvent(evt);
    var tecla = getKeyCode(evt);
    if (!teclaValida(tecla))
        return;
    vr = campo.value = filtraNumeros(filtraCampo(campo));
    tam = vr.length;
    if (tam >= 3 && tam < 6)
        campo.value = vr.substr(0, 3) + '.' + vr.substr(3);
    else if (tam >= 6 && tam < 9)
        campo.value = vr.substr(0, 3) + '.' + vr.substr(3, 3) + '.' + vr.substr(6);
    else if (tam >= 9)
        campo.value = vr.substr(0, 3) + '.' + vr.substr(3, 3) + '.' + vr.substr(6, 3) + '-' + vr.substr(9);
    MovimentaCursor(campo, xPos);
}

//formata CPF e CNPJ
//999.999.999-99 e 99.999.999/9999-99
function formataCPFCNPJ(campo, evt) {
    // Mantém a posição do cursor, uma boa prática para usabilidade
    var xPos = PosicaoCursor(campo);

    // Bloco de controle de eventos e teclas, igual às suas funções originais
    evt = getEvent(evt);
    var tecla = getKeyCode(evt);
    if (!teclaValida(tecla)) {
        return;
    }

    // Pega apenas os números do campo
    var vr = filtraNumeros(filtraCampo(campo));
    var tam = vr.length;

    // Se o tamanho for menor ou igual a 11, trata como CPF
    if (tam <= 11) {
        campo.value = vr; // Define o valor limpo
        if (tam >= 3 && tam < 6) {
            campo.value = vr.substr(0, 3) + '.' + vr.substr(3);
        } else if (tam >= 6 && tam < 9) {
            campo.value = vr.substr(0, 3) + '.' + vr.substr(3, 3) + '.' + vr.substr(6);
        } else if (tam >= 9) {
            campo.value = vr.substr(0, 3) + '.' + vr.substr(3, 3) + '.' + vr.substr(6, 3) + '-' + vr.substr(9);
        }
    }
    // Se o tamanho for maior que 11, trata como CNPJ
    else {
        // Limita o tamanho máximo para 14 caracteres de CNPJ
        vr = vr.substr(0, 14);
        campo.value = vr; // Define o valor limpo e truncado

        if (tam >= 2 && tam < 5) {
            campo.value = vr.substr(0, 2) + '.' + vr.substr(2);
        } else if (tam >= 5 && tam < 8) {
            campo.value = vr.substr(0, 2) + '.' + vr.substr(2, 3) + '.' + vr.substr(5);
        } else if (tam >= 8 && tam < 12) {
            campo.value = vr.substr(0, 2) + '.' + vr.substr(2, 3) + '.' + vr.substr(5, 3) + '/' + vr.substr(8);
        } else if (tam >= 12) {
            campo.value = vr.substr(0, 2) + '.' + vr.substr(2, 3) + '.' + vr.substr(5, 3) + '/' + vr.substr(8, 4) + '-' + vr.substr(12);
        }
    }

    // Devolve o cursor para a posição correta após a formatação
    MovimentaCursor(campo, xPos);
}

//Formata telefone fixo
//(00) 0000-0000
function formataTelefone(campo, evt) {
    var tecla = getKeyCode(evt);

    if (tecla === 8) { // Backspace
        var startPos = campo.selectionStart;
        var antesCursor = campo.value.substring(0, startPos);
        if (antesCursor.toLowerCase().endsWith(" ramal: ")) {
            var novoAntesCursor = antesCursor.substring(0, antesCursor.length - " ramal: ".length);
            var depoisCursor = campo.value.substring(startPos);
            campo.value = novoAntesCursor + depoisCursor;
            var novaPosicao = novoAntesCursor.length;
            campo.selectionStart = campo.selectionEnd = novaPosicao;
            esconderTooltip();

            if (temRamal) {
                mostrarTooltip(campo, "Digite os dígitos do ramal.", evt);
            } else {
                mostrarTooltip(campo, "Digite 'R' para ramal.", evt);
            }
            evt.preventDefault();
            return false;
        }
        return;
    }

    if (tecla == 13 && !evt.shiftKey) {
        evt.preventDefault();
        moveToNextField(campo);
        return false;
    }

    if (!teclaValida(tecla)) return;

    var xPos = PosicaoCursor(campo);
    evt = getEvent(evt);
    var cursorPosGlobal = campo.selectionStart;
    var linhaAtual = campo.value;
    var temRamal = /\bramal:\s*/i.test(linhaAtual);
    var numeroDigitos = linhaAtual.replace(/\D/g, '').length;

    // Impede a digitação direta de 'r' ou 'R' fora do gatilho
    if ((tecla === 82 || tecla === 114) && !temRamal && (numeroDigitos < 10)) {
        evt.preventDefault();
        mostrarTooltip(campo, "Digite 10 dígitos antes de adicionar o ramal.", evt);
        setTimeout(esconderTooltip, 2000);
        return false;
    }

    // Adiciona " Ramal: " ao pressionar 'R' (se elegível)
    if ((tecla === 82 || tecla === 114) && !temRamal && (numeroDigitos === 10)) {
        evt.preventDefault();
        campo.value = linhaAtual.substring(0, cursorPosGlobal) + " Ramal: " + linhaAtual.substring(cursorPosGlobal);
        setTimeout(function () {
            campo.selectionStart = campo.selectionEnd = cursorPosGlobal + " Ramal: ".length;
            esconderTooltip();
            mostrarTooltip(campo, "Digite os dígitos do ramal.", evt);
        }, 0);
        return false;
    }

    // Limitar ramal a 6 dígitos
    if (temRamal) {
        let indexRamal = linhaAtual.toLowerCase().indexOf("ramal:");
        let ramal = linhaAtual.substring(indexRamal + 6).replace(/\D/g, '');
        if (ramal.length >= 6 && cursorPosGlobal > indexRamal + 6) { // Impede digitar mais de 6 no ramal
            evt.preventDefault();
            return false;
        }
        // Permite apenas números no ramal
        if (cursorPosGlobal > indexRamal + 6 && !/\d/.test(String.fromCharCode(tecla))) {
            evt.preventDefault();
            return false;
        }
    }

    // Limitar o número principal a 11 dígitos ANTES da adição do ramal
    if (!temRamal && numeroDigitos >= 10 && ![82, 114].includes(tecla) && !(evt.ctrlKey || evt.metaKey || evt.altKey)) {
        evt.preventDefault();
        return false;
    }

    // Formatação do telefone (aplicada somente se não estiver digitando o ramal)
    if (!temRamal || cursorPosGlobal <= linhaAtual.toLowerCase().indexOf("ramal:")) {
        var numeros = linhaAtual.replace(/\D/g, '').substring(0, 10);
        var telFormatado = "";
        if (numeros.length > 0) {
            telFormatado += '(' + numeros.substring(0, 2) + ') ';
            if (numeros.length > 6) {
                telFormatado += numeros.substring(2, 6) + '-' + numeros.substring(6);
            } else if (numeros.length > 2) {
                telFormatado += numeros.substring(2);
            } else {
                telFormatado = '(' + numeros;
            }
        }
        campo.value = temRamal ? telFormatado + linhaAtual.substring(linhaAtual.toLowerCase().indexOf("ramal:")) : telFormatado;
    }

    MovimentaCursor(campo, xPos);
    esconderTooltip();
    if (temRamal) {
        mostrarTooltip(campo, "Digite os dígitos do ramal.", evt);
    } else {
        mostrarTooltip(campo, "Digite 'R' para ramal.", evt);
    }
}

//Formata apenas telefone fixo
//(00) 0000-0000
function formataApenasTelefone(campo, evt) {
    var xPos = PosicaoCursor(campo);
    evt = getEvent(evt);
    var tecla = getKeyCode(evt);
    if (!teclaValida(tecla))
        return;
    vr = campo.value = filtraNumeros(filtraCampo(campo));
    tam = vr.length;
    if (tam == 1)
        campo.value = '(' + vr;
    else if (tam >= 2 && tam < 6)
        campo.value = '(' + vr.substr(0, 2) + ') ' + vr.substr(2);
    else if (tam >= 6)
        campo.value = '(' + vr.substr(0, 2) + ') ' + vr.substr(2, 4) + '-' + vr.substr(6);
    MovimentaCursor(campo, xPos);
}


//Formata celular
//(00) 00000-0000
function formataCelular(campo, evt) {
    var xPos = PosicaoCursor(campo);
    evt = getEvent(evt);
    var tecla = getKeyCode(evt);
    if (!teclaValida(tecla))
        return;
    vr = campo.value = filtraNumeros(filtraCampo(campo));
    tam = vr.length;
    if (tam == 1)
        campo.value = '(' + vr;
    else if (tam >= 2 && tam < 7)
        campo.value = '(' + vr.substr(0, 2) + ') ' + vr.substr(2);
    else if (tam >= 7)
        campo.value = '(' + vr.substr(0, 2) + ') ' + vr.substr(2, 5) + '-' + vr.substr(7);
    //(
    //    if(xPos == 1 || xPos == 3 || xPos == 5 || xPos == 9)
    //        xPos = xPos +1
    MovimentaCursor(campo, xPos);
}

//Formata Nome com Inicial Maiuscula.
function formataTexto(campo, evt, sMascara) {
    evt = getEvent(evt);
    xPos = PosicaoCursor(campo);
    var tecla = getKeyCode(evt);
    if (!teclaValida(tecla))
        return;
    vr = campo.value = filtraCaracteres(filtraCampo(campo));
    tam = vr.length;
    if (sMascara == "Aa" || sMascara == "Xx") {
        var valor = campo.value.toLowerCase();
        var count = campo.value.split(" ").length - 1;
        var i;
        var pos = 0;
        var valorIni;
        var valorMei;
        var valorFim;
        valor = valor.substring(0, 1).toUpperCase() + valor.substring(1, valor.length);
        for (i = 0; i < count; i++) {
            pos = valor.indexOf(" ", pos + 1);
            valorIni = valor.substring(0, valor.indexOf(" ", pos - 1)) + " ";
            valorMei = valor.substring(valor.indexOf(" ", pos) + 1, valor.indexOf(" ", pos) + 2).toUpperCase();
            valorFim = valor.substring(valor.indexOf(" ", pos) + 2, valor.length);
            valor = valorIni + valorMei + valorFim;
        }
        campo.value = valor;
    }
    if (sMascara == "Aaa" || sMascara == "Xxx") {
        var valor = campo.value.toLowerCase();
        var count = campo.value.split(" ").length - 1;
        var i;
        var pos = 0;
        var valorIni;
        var valorMei;
        var valorFim;
        var ligacao = false;
        var chrLigacao = Array("de", "da", "do", "para", "e")
        valor = valor.substring(0, 1).toUpperCase() + valor.substring(1, valor.length);
        for (i = 0; i < count; i++) {
            ligacao = false;
            pos = valor.indexOf(" ", pos + 1);
            valorIni = valor.substring(0, valor.indexOf(" ", pos - 1)) + " ";
            for (var a = 0; a < chrLigacao.length; a++) {
                if (valor.substring(valorIni.length, valor.indexOf(" ", valorIni.length)).toLowerCase() == chrLigacao[a].toLowerCase()) {
                    ligacao = true;
                    break;
                }
                else if (ligacao == false && valor.indexOf(" ", valorIni.length) == -1) {
                    if (valor.substring(valorIni.length, valor.length).toLowerCase() == chrLigacao[a].toLowerCase()) {
                        ligacao = true;
                        break;
                    }
                }
            }
            if (ligacao == true) {
                valorMei = valor.substring(valor.indexOf(" ", pos) + 1, valor.indexOf(" ", pos) + 2).toLowerCase();
            }
            else {
                valorMei = valor.substring(valor.indexOf(" ", pos) + 1, valor.indexOf(" ", pos) + 2).toUpperCase();
            }
            valorFim = valor.substring(valor.indexOf(" ", pos) + 2, valor.length);
            valor = valorIni + valorMei + valorFim;
        }
        campo.value = valor;
    }
    MovimentaCursor(campo, xPos);
    return true;
}

//Apenas números e vírgula
//18,53012
function formataDouble(campo, evt) {
    var xPos = PosicaoCursor(campo);
    evt = getEvent(evt);
    var tecla = getKeyCode(evt);
    if (!teclaValida(tecla))
        return;
    campo.value = filtraNumerosComVirgula(campo.value);
    MovimentaCursor(campo, xPos);
}

//Formata o campo CEP
//312555-650
function formataCEP(campo, evt) {
    var xPos = PosicaoCursor(campo);
    evt = getEvent(evt);
    var tecla = getKeyCode(evt);
    if (!teclaValida(tecla))
        return;
    vr = campo.value = filtraNumeros(filtraCampo(campo));
    tam = vr.length;
    if (tam < 5)
        campo.value = vr;
    else if (tam == 5)
        campo.value = vr + '-';
    else if (tam > 5)
        campo.value = vr.substr(0, 5) + '-' + vr.substr(5);
    MovimentaCursor(campo, xPos);
}

//Formata Cartão de crédito
//0000.0000.0000.0000
function formataCartaoCredito(campo, evt) {
    var xPos = PosicaoCursor(campo);
    evt = getEvent(evt);
    var tecla = getKeyCode(evt);
    if (!teclaValida(tecla))
        return;
    var vr = campo.value = filtraNumeros(filtraCampo(campo));
    var tammax = 16;
    var tam = vr.length;
    if (tam < tammax && tecla != 8) { tam = vr.length + 1; }
    if (tam < 5) { campo.value = vr; }
    if ((tam > 4) && (tam < 9)) { campo.value = vr.substr(0, 4) + '.' + vr.substr(4, tam - 4); }
    if ((tam > 8) && (tam < 13)) { campo.value = vr.substr(0, 4) + '.' + vr.substr(4, 4) + '.' + vr.substr(8, tam - 4); }
    if (tam > 12) { campo.value = vr.substr(0, 4) + '.' + vr.substr(4, 4) + '.' + vr.substr(8, 4) + '.' + vr.substr(12, tam - 4); }
    MovimentaCursor(campo, xPos);
}

//Formata IF - Identificação Funcional
// 00.000-0
function formataIF(campo, ind, evt) {
    var xPos = PosicaoCursor(campo);
    evt = getEvent(evt);
    var tecla = getKeyCode(evt);
    if (!teclaValida(tecla))
        return;
    vr = campo.value = filtraNumeros(filtraCampo(campo));
    tam = vr.length;
    if (tam >= 3 && tam < 6)
        campo.value = vr.substr(0, 3) + '.' + vr.substr(3);
    else if (tam >= 6)
        campo.value = vr.substr(0, 3) + '.' + vr.substr(3, 3) + '-' + vr.substr(6);
    MovimentaCursor(campo, xPos);
}

// Desabilita a tecla Enter no campo
function handleEnter(field, event) {
    try {
        var keyCode = event.keyCode ? event.keyCode : event.which ? event.which : event.charCode;
        if (keyCode == 13) {
            var i;
            for (i = 0; i < field.form.elements.length; i++) {
                if (field == field.form.elements[i]) {
                    break;
                }
            }

            for (i = i + 1; i < field.form.elements.length; i++) {
                if (!field.form.elements[i].disabled) {
                    try {
                        field.form.elements[i].focus();
                        break;
                    }
                    catch (err) { } // Ignora o campo e procura o proximo
                }
            }

            return false;
        }
        else {
            return true;
        }
    }
    catch (msgErr) {
        msgErr.description = "Erro na função handleEnter()\n" + msgErr.description;
        throw msgErr;
    }
}

//formta o texto não permitindo SqlInjection e nem (", ', ´, ´)
function formataAspas(campo, event) {
    // Remove aspas simples ('), aspas duplas ("), acento agudo (´) e crase (`)
    campo.value = campo.value.replace(/["'´`]/g, "");

    // Bloqueia palavras-chave SQL comuns para evitar SQL Injection
    let sqlKeywords = ["--", ";", "/*", "*/", "xp_"];

    let valorAtual = campo.value.toUpperCase(); // Converte para maiúsculas para comparação
    sqlKeywords.forEach(keyword => {
        let regex = new RegExp("\\b" + keyword + "\\b", "gi");
        campo.value = campo.value.replace(regex, ""); // Remove palavras-chave
    });
}

function handleShiftEnter(event) {
    // Verifica se as teclas SHIFT (keyCode 16) e ENTER (keyCode 13) estão pressionadas
    if (event.shiftKey && event.keyCode === 13) {
        // Insere uma quebra de linha na posição do cursor
        var txt = event.target;
        var startPos = txt.selectionStart;
        var endPos = txt.selectionEnd;

        // Insere a quebra de linha no texto
        txt.value = txt.value.substring(0, startPos) + "\n" + txt.value.substring(endPos);

        // Move o cursor após a quebra de linha
        txt.selectionStart = txt.selectionEnd = startPos + 1;

        // Impede o comportamento padrão (não envia o formulário ao pressionar Enter)
        event.preventDefault();
    }
    return true; // Permite outras ações (se necessário)
}




/** FUNÇÕES DAS FUNÇÕES ACIMA  **/
/* -- NÃO ALTERAR DAQUI PARA BAIXO -- */

//descobre qual a posição do cursor no campo
function PosicaoCursor(textarea) {
    var pos = 0;
    if (typeof (document.selection) != 'undefined') {
        //IE
        var range = document.selection.createRange();
        var i = 0;
        for (i = textarea.value.length; i > 0; i--) {
            if (range.moveStart('character', 1) == 0)
                break;
        }
        pos = i;
    }
    if (typeof (textarea.selectionStart) != 'undefined') {
        //FireFox
        pos = textarea.selectionStart;
    }
    if (pos == textarea.value.length)
        return 0; //retorna 0 quando não precisa posicionar o elemento
    else
        return pos; //posição do cursor
}
// move o cursor para a posição pos
function MovimentaCursor(textarea, pos) {
    if (pos <= 0)
        return; //se a posição for 0 não reposiciona
    if (typeof (document.selection) != 'undefined') {
        //IE
        var oRange = textarea.createTextRange();
        var LENGTH = 1;
        var STARTINDEX = pos;
        oRange.moveStart("character", -textarea.value.length);
        oRange.moveEnd("character", -textarea.value.length);
        oRange.moveStart("character", pos);
        //oRange.moveEnd("character", pos);
        oRange.select();
        textarea.focus();
    }
    if (typeof (textarea.selectionStart) != 'undefined') {
        //FireFox
        textarea.selectionStart = pos;
        textarea.selectionEnd = pos;
    }
}
// limpa todos caracteres que não são números
function filtraNumeros(campo) {
    var s = "";
    var cp = "";
    vr = campo;
    tam = vr.length;
    for (i = 0; i < tam; i++) {
        if (vr.substring(i, i + 1) == "0" ||
            vr.substring(i, i + 1) == "1" ||
            vr.substring(i, i + 1) == "2" ||
            vr.substring(i, i + 1) == "3" ||
            vr.substring(i, i + 1) == "4" ||
            vr.substring(i, i + 1) == "5" ||
            vr.substring(i, i + 1) == "6" ||
            vr.substring(i, i + 1) == "7" ||
            vr.substring(i, i + 1) == "8" ||
            vr.substring(i, i + 1) == "9") {
            s = s + vr.substring(i, i + 1);
        }
    }
    return s;
    //return campo.value.replace("/", "").replace("-", "").replace(".", "").replace(",", "")
}
//Só deixa aparecer letrar e traço (-)
function filtraCampoTitulo(campo) {
    var s = "";
    var cp = "";
    vr = campo.value;
    tam = vr.length;
    for (i = 0; i < tam; i++) {
        if (vr.substring(i, i + 1) != "/"
            && vr.substring(i, i + 1) != "?"
            && vr.substring(i, i + 1) != "*"
            && vr.substring(i, i + 1) != "+"
            && vr.substring(i, i + 1) != ":"
            && vr.substring(i, i + 1) != ","
            && vr.substring(i, i + 1) != ";"
            && vr.substring(i, i + 1) != "."
            && vr.substring(i, i + 1) != "!"
            && vr.substring(i, i + 1) != "@"
            && vr.substring(i, i + 1) != "#"
            && vr.substring(i, i + 1) != "$"
            && vr.substring(i, i + 1) != "%"
            && vr.substring(i, i + 1) != "&"
            && vr.substring(i, i + 1) != "_"
            && vr.substring(i, i + 1) != "="
            && vr.substring(i, i + 1) != "§"
            && vr.substring(i, i + 1) != "º"
            && vr.substring(i, i + 1) != "ª"
            && vr.substring(i, i + 1) != "´"
            && vr.substring(i, i + 1) != "`"
            && vr.substring(i, i + 1) != "'"
            && vr.substring(i, i + 1) != "°"
            && vr.substring(i, i + 1) != "^"
            && vr.substring(i, i + 1) != "~"
            && vr.substring(i, i + 1) != "<"
            && vr.substring(i, i + 1) != ">"
            && vr.substring(i, i + 1) != "{"
            && vr.substring(i, i + 1) != "}"
            && vr.substring(i, i + 1) != "["
            && vr.substring(i, i + 1) != "]"
            && vr.substring(i, i + 1) != "("
            && vr.substring(i, i + 1) != ")") {
            s = s + vr.substring(i, i + 1);
        }
    }
    return s;
}
//Só deixa aparecer letrar e underline (_)
function filtraCampoTituloArquivo(campo) {
    var s = "";
    var cp = "";
    vr = campo.value;
    tam = vr.length;
    for (i = 0; i < tam; i++) {
        if (vr.substring(i, i + 1) != "/"
            && vr.substring(i, i + 1) != "?"
            && vr.substring(i, i + 1) != "*"
            && vr.substring(i, i + 1) != "+"
            && vr.substring(i, i + 1) != ":"
            && vr.substring(i, i + 1) != ","
            && vr.substring(i, i + 1) != ";"
            && vr.substring(i, i + 1) != "."
            && vr.substring(i, i + 1) != "!"
            && vr.substring(i, i + 1) != "@"
            && vr.substring(i, i + 1) != "#"
            && vr.substring(i, i + 1) != "$"
            && vr.substring(i, i + 1) != "%"
            && vr.substring(i, i + 1) != "&"
            && vr.substring(i, i + 1) != "-"
            && vr.substring(i, i + 1) != "="
            && vr.substring(i, i + 1) != "§"
            && vr.substring(i, i + 1) != "º"
            && vr.substring(i, i + 1) != "ª"
            && vr.substring(i, i + 1) != "´"
            && vr.substring(i, i + 1) != "`"
            && vr.substring(i, i + 1) != "'"
            && vr.substring(i, i + 1) != "°"
            && vr.substring(i, i + 1) != "^"
            && vr.substring(i, i + 1) != "~"
            && vr.substring(i, i + 1) != "<"
            && vr.substring(i, i + 1) != ">"
            && vr.substring(i, i + 1) != "{"
            && vr.substring(i, i + 1) != "}"
            && vr.substring(i, i + 1) != "["
            && vr.substring(i, i + 1) != "]"
            && vr.substring(i, i + 1) != "("
            && vr.substring(i, i + 1) != ")") {
            s = s + vr.substring(i, i + 1);
        }
    }
    return s;
}
// limpa todos caracteres que não são letras
function filtraCaracteres(campo) {
    vr = campo;
    for (i = 0; i < tam; i++) {
        //Caracter
        if (vr.charCodeAt(i) != 32 && vr.charCodeAt(i) != 94 && (vr.charCodeAt(i) < 65 ||
            (vr.charCodeAt(i) > 90 && vr.charCodeAt(i) < 96) ||
            vr.charCodeAt(i) > 122) && vr.charCodeAt(i) < 192) {
            vr = vr.replace(vr.substr(i, 1), "");
        }
    }
    return vr;
}
// limpa todos caracteres que não são números, menos a vírgula
function filtraNumerosComVirgula(campo) {
    var s = "";
    var cp = "";
    vr = campo;
    tam = vr.length;
    var complemento = 0; //flag paga contar o número de virgulas
    for (i = 0; i < tam; i++) {
        if ((vr.substring(i, i + 1) == "," && complemento == 0 && s != "") ||
            vr.substring(i, i + 1) == "0" ||
            vr.substring(i, i + 1) == "1" ||
            vr.substring(i, i + 1) == "2" ||
            vr.substring(i, i + 1) == "3" ||
            vr.substring(i, i + 1) == "4" ||
            vr.substring(i, i + 1) == "5" ||
            vr.substring(i, i + 1) == "6" ||
            vr.substring(i, i + 1) == "7" ||
            vr.substring(i, i + 1) == "8" ||
            vr.substring(i, i + 1) == "9") {
            if (vr.substring(i, i + 1) == ",")
                complemento = complemento + 1;
            s = s + vr.substring(i, i + 1);
        }
    }
    return s;
}
// limpa todos os caracteres especiais do campo solicitado
function filtraCampo(campo) {
    var s = "";
    var cp = "";
    vr = campo.value;
    tam = vr.length;
    for (i = 0; i < tam; i++) {
        if (vr.substring(i, i + 1) != "/"
            && vr.substring(i, i + 1) != "-"
            && vr.substring(i, i + 1) != "."
            && vr.substring(i, i + 1) != "("
            && vr.substring(i, i + 1) != ")"
            && vr.substring(i, i + 1) != ":"
            && vr.substring(i, i + 1) != ",") {
            s = s + vr.substring(i, i + 1);
        }
    }
    return s;
    //return campo.value.replace("/", "").replace("-", "").replace(".", "").replace(",", "")
}
//recupera tecla//evita criar mascara quando as teclas são pressionadas
function teclaValida(tecla) {
    if (tecla == 8 //backspace
        //Esta evitando o post, quando são pressionadas estas teclas.
        //Foi comentado pois, se for utilizado o evento texchange, é necessario o post.
        || tecla == 9 //TAB
        || tecla == 27 //ESC
        || tecla == 16 //Shif TAB
        || tecla == 45 //insert
        || tecla == 46 //delete
        || tecla == 35 //home
        || tecla == 36 //end
        || tecla == 37 //esquerda
        || tecla == 38 //cima
        || tecla == 39 //direita
        || tecla == 40)//baixo
        return false;
    else
        return true;
}
// recupera o evento do form
function getEvent(evt) {
    if (!evt) evt = window.event; //IE
    return evt;
}
//Recupera o código da tecla que foi pressionado
function getKeyCode(evt) {
    var code;
    if (typeof (evt.keyCode) == 'number')
        code = evt.keyCode;
    else if (typeof (evt.which) == 'number')
        code = evt.which;
    else if (typeof (evt.charCode) == 'number')
        code = evt.charCode;
    else
        return 0;
    return code;
}

function formataCoordenadas(campo, evt) {
    const idCampo = campo.id;
    let prefixo = "";

    if (idCampo.includes("Latitude")) {
        prefixo = "-23,";
    } else if (idCampo.includes("Longitude")) {
        prefixo = "-46,";
    }

    // Se o valor atual não começa com o prefixo, redefine
    if (!campo.value.startsWith(prefixo)) {
        campo.value = prefixo;
        return;
    }

    // Impede apagar o prefixo
    const cursorPosition = campo.selectionStart;
    if (cursorPosition <= prefixo.length && evt.inputType === "deleteContentBackward") {
        campo.value = prefixo;
        campo.setSelectionRange(prefixo.length, prefixo.length);
        return;
    }

    // Captura apenas os números após o prefixo
    let valorAposPrefixo = campo.value.substring(prefixo.length);
    valorAposPrefixo = valorAposPrefixo.replace(/[^0-9]/g, '');

    // Limita a 8 dígitos após a vírgula
    valorAposPrefixo = valorAposPrefixo.substring(0, 8);

    // Atualiza o campo
    campo.value = prefixo + valorAposPrefixo;
}

function formataTelefones(campo, maxLength, evt) {
    var tecla = getKeyCode(evt);
    esconderTooltip();
    mostrarTooltip(campo, "Digite ';' para outro número. Digite 'R' para ramal", evt);
    if (campo.value.length > maxLength) {
        campo.value = campo.value.substring(0, maxLength);
        Swal.fire('Atenção!', 'Limite máximo de caracteres atingido', 'warning')
        return false;
    }
    if (tecla === 8) { // Código da tecla Backspace
        var startPos = campo.selectionStart;
        var linhaAtualIndex = campo.value.substring(0, startPos).split("\n").length - 1;
        var linhas = campo.value.split("\n");
        var linhaAtual = linhas[linhaAtualIndex] || "";

        var antesCursor = linhaAtual.substring(0, startPos - campo.value.substring(0, startPos).lastIndexOf("\n") - 1); // Texto antes do cursor na linha atual
        if (antesCursor.toLowerCase().endsWith(" ramal: ")) {
            linhas[linhaAtualIndex] = antesCursor.substring(0, antesCursor.length - " ramal:".length);
            campo.value = linhas.join("\n");
            campo.selectionStart = campo.selectionEnd = startPos - " ramal:".length;
            esconderTooltip();
            mostrarTooltip(campo, "Digite ';' para outro número. Digite 'R' para ramal", evt);
            evt.preventDefault();
            return false;
        }
        return; // Permite o Backspace padrão se não for o caso de " ramal: "
    }
    if (tecla === 59 || tecla === 191) { // Código da tecla ;
        var startPos = campo.selectionStart;
        var linhaAtualIndex = campo.value.substring(0, startPos).split("\n").length - 1;
        var linhas = campo.value.split("\n");
        linhas[linhaAtualIndex] += ";"; // Adiciona ";" ao final da linha atual
        campo.value = linhas.join("\n") + "\n"; // Adiciona a nova linha
        campo.selectionStart = campo.selectionEnd = campo.value.length; // Move o cursor para o final (início da nova linha)
        esconderTooltip();
        mostrarTooltip(campo, "Digite ';' para outro número. Digite 'R' para ramal", evt);
        evt.preventDefault();
        return false;
    }

    if (tecla == 13 && !evt.shiftKey) {
        evt.preventDefault();
        moveToNextField(campo);
        return false;
    }

    var xPos = PosicaoCursor(campo);
    evt = getEvent(evt);

    var cursorPosGlobal = campo.selectionStart; // Posição global do cursor
    var valorAntes = campo.value;
    var linhas = valorAntes.split("\n");

    // NOVO: Analisar a linha atual e a posição do cursor dentro dela
    var linhaAtualIndex = campo.value.substring(0, cursorPosGlobal).split("\n").length - 1;
    var linhaAtual = linhas[linhaAtualIndex] || "";
    var cursorPosLocal = cursorPosGlobal - campo.value.substring(0, campo.value.lastIndexOf("\n", cursorPosGlobal)).length - (linhaAtualIndex > 0 ? 1 : 0); // Posição do cursor na linha atual

    var numerosTelefone = linhaAtual.replace(/\D/g, '');
    var indexPontoEVirgula = linhaAtual.indexOf(";");
    var temRamal = linhaAtual.toLowerCase().indexOf("ramal:") !== -1;
    var totalDigitos = numerosTelefone.length + (temRamal ? linhaAtual.substring(linhaAtual.toLowerCase().indexOf("ramal:") + "ramal:".length).replace(/\D/g, '').length : 0);

    // MODIFICADO: Validar o número total de dígitos considerando o ramal
    if (totalDigitos >= (temRamal ? 21 : 11)) {
        if (
            ![82, 114, 59].includes(tecla) && // R, r, ;
            !(evt.ctrlKey || evt.metaKey || evt.altKey) // permitir atalhos
        ) {
            evt.preventDefault();
            return false;
        }
    }

    // NOVO: Se 'r' foi digitado e "Ramal: " ainda não existe na linha atual
    if ((tecla === 82 || tecla === 114) && !temRamal) {
        var parteAntesCursor = linhaAtual.substring(0, cursorPosLocal); // Usar cursorPosLocal
        var parteDepoisCursor = linhaAtual.substring(cursorPosLocal); // Usar cursorPosLocal
        linhas[linhaAtualIndex] = parteAntesCursor + " Ramal: " + parteDepoisCursor;
        campo.value = linhas.join("\n");
        evt.preventDefault();
        setTimeout(function () {
            campo.selectionStart = campo.selectionEnd = cursorPosGlobal + " Ramal: ".length; // Usar cursorPosGlobal como base
            esconderTooltip();
            mostrarTooltip(campo, "Digite ';' para novo número. Digite 'R' para ramal", evt);
        }, 0);
        return false;
    }

    // NOVO: se já entrou no ramal (ou já tem "Ramal:"), limitar a 6 dígitos do ramal
    if (temRamal) {
        let ramal = linhaAtual.substring(linhaAtual.toLowerCase().indexOf("ramal:") + "ramal:".length).replace(/\D/g, '');
        if (ramal.length >= 6 && tecla !== 59) { // ; permite novo número
            evt.preventDefault();
            return false;
        }
    }

    if (!teclaValida(tecla)) return;

    var novoValor = "";
    for (var i = 0; i < linhas.length; i++) {
        var linha = linhas[i];
        var indexRamalExistente = linha.toLowerCase().indexOf("ramal:");
        var telefoneParte = "";
        var ramalParteFormatado = "";

        if (indexRamalExistente !== -1) {
            telefoneParte = linha.substring(0, indexRamalExistente).trimEnd(); // Remove espaços no final da parte do telefone
            var ramalParteNumeros = linha.substring(indexRamalExistente + "ramal:".length).replace(/\D/g, '').substring(0, 6);
            ramalParteFormatado = "Ramal: " + ramalParteNumeros;
        } else {
            telefoneParte = linha;
        }

        var numeros = telefoneParte.replace(/\D/g, '');
        var telFormatado = "";
        var tam = numeros.length;

        if (tam > 0) {
            telFormatado += '(';
            if (tam < 3) {
                telFormatado += numeros;
            } else if (tam < 7) {
                telFormatado += numeros.substr(0, 2) + ') ' + numeros.substr(2);
            } else if (tam <= 10) {
                telFormatado += numeros.substr(0, 2) + ') ' + numeros.substr(2, 4) + '-' + numeros.substr(6);
            } else if (tam === 11) {
                telFormatado += numeros.substr(0, 2) + ') ' + numeros.substr(2, 5) + '-' + numeros.substr(7);
            }
        }

        if (ramalParteFormatado) {
            novoValor += telFormatado + ' ' + ramalParteFormatado;
        } else {
            novoValor += telFormatado;
        }

        if (i < linhas.length - 1) {
            novoValor += ";\n";
        }
    }

    campo.value = novoValor;
    MovimentaCursor(campo, xPos);

    var ultimaLinha = linhas[linhas.length - 1];
    var numerosUltimaLinha = ultimaLinha.replace(/\D/g, '');

}
// Função para mostrar a tooltip

function mostrarTooltip(campo, texto, evt) {
    var tooltip = document.querySelector('.tooltip');
    if (!tooltip) {
        tooltip = document.createElement('div');
        tooltip.className = 'tooltip';
        document.body.appendChild(tooltip);
    }
    atualizarPosicaoTooltip(campo, tooltip)
    tooltip.textContent = texto;
    tooltip.style.display = 'block';
    tooltip.style.position = "absolute";
    tooltip.style.background = "#48a638";
    tooltip.style.color = "#fff";
    tooltip.style.padding = "5px 10px";
    tooltip.style.borderRadius = "5px";
    tooltip.style.fontSize = "12px";
    tooltip.style.zIndex = "1000";
    tooltip.style.maxWidth = "200px";
    tooltip.id = campo.id + "_tooltip";
    campo.dataset.tooltip = "true";

    atualizarPosicaoTooltip(campo, tooltip);

    // >>>> NOVO! Se perder o foco, esconde a tooltip
    campo.addEventListener('blur', esconderTooltip);
}
function atualizarPosicaoTooltip(campo, tooltip) {
    // Criar o mirror div
    var div = document.createElement('div');
    document.body.appendChild(div);

    var style = getComputedStyle(campo);

    // Copiar o estilo do campo para o div
    div.style.position = 'absolute';
    div.style.visibility = 'hidden';
    div.style.whiteSpace = 'pre-wrap';
    div.style.wordWrap = 'break-word';
    div.style.padding = style.padding;
    div.style.width = style.width;
    div.style.height = style.height;
    div.style.fontSize = style.fontSize;
    div.style.fontFamily = style.fontFamily;
    div.style.lineHeight = style.lineHeight;
    div.style.overflow = 'hidden';
    div.style.border = style.border;
    div.style.boxSizing = style.boxSizing;

    // Posicionar o mirror exatamente no mesmo lugar do textarea
    var rect = campo.getBoundingClientRect();
    div.style.left = rect.left + window.scrollX + "px";
    div.style.top = rect.top + window.scrollY + "px";

    // Texto até o cursor
    var value = campo.value;
    var selectionStart = campo.selectionStart;

    var textBeforeCursor = value.substring(0, selectionStart);
    var textAfterCursor = value.substring(selectionStart);

    div.textContent = textBeforeCursor;

    var span = document.createElement('span');
    span.textContent = '|'; // marcador
    div.appendChild(span);

    div.appendChild(document.createTextNode(textAfterCursor));

    // Pegar posição do span
    var spanRect = span.getBoundingClientRect();

    // Calcular a posição do cursor
    var cursorX = spanRect.left + window.scrollX;
    var cursorY = spanRect.top + window.scrollY;

    // Ajustar posição da tooltip (em cima do cursor)
    tooltip.style.left = (cursorX + 7) + 'px';
    tooltip.style.top = (cursorY - tooltip.offsetHeight + 55) + 'px'; // um pouco acima

    // Remover o mirror
    document.body.removeChild(div);
}
function esconderTooltip() {
    var tooltip = document.querySelector('.tooltip');
    if (tooltip) {
        tooltip.style.display = 'none';
    }
}
function moveToNextField(currentField) {
    var form = currentField.form;
    var nextField = null;

    // Encontra o próximo campo
    for (var i = 0; i < form.elements.length; i++) {
        if (form.elements[i] === currentField) {
            nextField = form.elements[i + 1];
            break;
        }
    }

    if (nextField) {
        nextField.focus(); // Muda o foco para o próximo campo
    }
}


function getSuggestedDomains(partialDomain) {
    const commonDomains = ['santoandre.sp.gov.br', 'semasa.sp.gov.br', 'craisa.com.br', 'gmail.com', 'hotmail.com', 'outlook.com'];
    return commonDomains.filter(domain => domain.startsWith(partialDomain));
}
function handleSuggestionNavigation(campo, suggestionsDiv, evt) {
    const tecla = getKeyCode(evt);
    if (suggestionsDiv.style.display === 'block' && suggestionsDiv.children.length > 0) {
        evt.preventDefault(); // Impede a rolagem da página

        if (tecla === 40) { // Seta para baixo
            suggestionsDiv.dataset.selectedIndex = suggestionsDiv.dataset.selectedIndex === undefined ?
                0 :
                Math.min(parseInt(suggestionsDiv.dataset.selectedIndex) + 1, suggestionsDiv.children.length - 1);
            highlightSuggestion();
            return false;
        }

        if (tecla === 38) { // Seta para cima
            suggestionsDiv.dataset.selectedIndex = suggestionsDiv.dataset.selectedIndex === undefined ?
                suggestionsDiv.children.length - 1 :
                Math.max(parseInt(suggestionsDiv.dataset.selectedIndex) - 1, 0);
            highlightSuggestion();
            return false;
        }

        if (tecla === 13 && !evt.shiftKey) { // Enter
            const selectedItem = suggestionsDiv.querySelector('.selected') || suggestionsDiv.firstChild;
            evt.preventDefault();
            if (selectedItem) {
                selectedItem.click();
                evt.preventDefault(); // IMPEDE O POSTBACK
                return false;
            } else {
                moveToNextField(campo);
                evt.preventDefault(); // TAMBÉM IMPEDE O POSTBACK NESTE CASO
                return false;
            }
        }
    }
    return true; // Permite outros comportamentos padrão
}
function limitTextLength(campo, maxLength) {
    if (campo.value.length > maxLength) {
        campo.value = campo.value.substring(0, maxLength);
    }
}
function handleKeyDownEmail(campo, Tipo, maxLength, evt) {
    const tecla = getKeyCode(evt);
    // Impede o postback imediato se for Enter e sugestões estão visíveis
    const suggestionsDiv = document.getElementById('emailSuggestions');
    if (tecla === 13 && suggestionsDiv && suggestionsDiv.style.display === 'block') {
        evt.preventDefault();
        handleSuggestionNavigation(campo, suggestionsDiv, evt);
        return false;
    } else if (tecla === 13) {
        evt.preventDefault();
        moveToNextField(campo);
        return false;
    }
    if (campo.value.length > maxLength) {
        campo.value = campo.value.substring(0, maxLength);
        Swal.fire('Atenção!', 'Limite máximo de caracteres atingido', 'warning')
        return false;
    }

    // Aguarda o valor atualizar no campo para processar sugestões normalmente
    setTimeout(() => {
        suggestEmails(campo, Tipo, evt);
    }, 0);

    return true;
}
function suggestEmails(campo, Tipo, evt) {
    const suggestionsDiv = document.getElementById('emailSuggestions');
    const inputText = campo.value;
    const atIndex = inputText.lastIndexOf('@');
    if (Tipo === 'MultiLine' && evt) {
        const tecla = getKeyCode(evt);
        if (tecla === 59 || tecla === 191) { // Código da tecla ;
            const startPos = campo.selectionStart;
            const lines = campo.value.substring(0, startPos).split("\n");
            const currentLineIndex = lines.length - 1;

            let linhaAtual = lines[currentLineIndex];

            if (!linhaAtual.endsWith(';')) {
                lines[currentLineIndex] += ';';
            }
            campo.value = lines.join("\n") + "\n";
            campo.selectionStart = campo.selectionEnd = campo.value.length;
            esconderTooltip();
            mostrarTooltip(campo, "Digite ';' para outro e-mail.", evt);
            evt.preventDefault();
            return false;
        }
        if (!handleSuggestionNavigation(campo, suggestionsDiv, evt)) {
            return false;
        }
    } else if (Tipo === 'SingleLine' && evt) {
        if (!handleSuggestionNavigation(campo, suggestionsDiv, evt)) {
            return false;
        }
    }

    // Lógica de sugestão de e-mails
    suggestionsDiv.innerHTML = '';
    delete suggestionsDiv.dataset.selectedIndex; // Reseta a seleção
    if (atIndex !== -1) {
        const domainPart = inputText.substring(atIndex + 1).toLowerCase();
        const suggestedDomains = getSuggestedDomains(domainPart);
        const domainsToShow = suggestedDomains.length > 0 ? suggestedDomains : getSuggestedDomains(''); // Sugere todos se não houver correspondência

        if (domainsToShow.length > 0) {
            domainsToShow.forEach(domain => {
                const suggestionItem = document.createElement('div');
                suggestionItem.textContent = domain;
                suggestionItem.addEventListener('click', function () {
                    campo.value = inputText.substring(0, atIndex + 1) + domain;
                    campo.focus();
                    suggestionsDiv.style.display = 'none';
                    if (Tipo === 'MultiLine') {
                        mostrarTooltip(campo, "Digite ';' para outro e-mail.", evt);
                    }
                });
                suggestionsDiv.appendChild(suggestionItem);
            });
            suggestionsDiv.style.display = 'block';
            highlightSuggestion();
        } else {
            suggestionsDiv.style.display = 'none';
        }
    } else {
        suggestionsDiv.style.display = 'none';
    }

    esconderTooltip();
    if (Tipo === 'MultiLine') {
        mostrarTooltip(campo, "Digite ';' para outro e-mail.", evt);
    }
}
function highlightSuggestion() {
    const suggestionsDiv = document.getElementById('emailSuggestions');
    if (suggestionsDiv.style.display === 'block' && suggestionsDiv.children.length > 0 && suggestionsDiv.dataset.selectedIndex !== undefined) {
        Array.from(suggestionsDiv.children).forEach(child => child.classList.remove('selected'));
        suggestionsDiv.children[suggestionsDiv.dataset.selectedIndex].classList.add('selected');
    }
}
function hideSuggestions() {
    const suggestionsDiv = document.getElementById('emailSuggestions');
    setTimeout(() => {
        suggestionsDiv.style.display = 'none';
    }, 200);
}





