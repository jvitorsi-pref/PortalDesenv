// Função para remover acentos e tratar cedilha
function removeAcentos(data) {
    if (typeof data !== 'string' || data === '') {
        return data;
    }
    
    const textoLimpo = data.normalize("NFD").replace(/[\u0300-\u036f]/g, "");

    if (data !== textoLimpo) {
        return textoLimpo
            .replace(/ç/g, "c")
            .replace(/Ç/g, "C")
            .toLowerCase();
    } else {
        return data.toLowerCase();
    }
}

// Plugin para ordenação de datas no formato dd/mm/yyyy
jQuery.extend(jQuery.fn.dataTable.ext.type.order, {
    "date-eu-pre": function (date) {
        if (!date) return 0;
        date = date.trim();

        // Suporta datas com / ou -
        const parts = date.split(/[\.\-\/]/);
        if (parts.length !== 3) return 0;

        const dia = parts[0].padStart(2, '0');
        const mes = parts[1].padStart(2, '0');
        const ano = parts[2];

        return parseInt(ano + mes + dia); // yyyymmdd
    }
});

$(document).ready(function () {
    $('.DtaGridTable').each(function () {
        const $table = $(this);
        let columnDefs = [];

        // 1. Detecção dinâmica das colunas (seu código original)
        $table.find('thead th').each(function (index) {
            const $th = $(this);
            const titulo = $th.text().trim().toLowerCase();

            if ($th.hasClass('no-sort')) {
                columnDefs.push({ targets: index, orderable: false });
            }
            if ($th.hasClass('coluna-icone')) {
                columnDefs.push({ targets: index, className: 'coluna-icone-estilo' });
            }
            if ($th.hasClass('details-control')) {
                columnDefs.push({ targets: index, data: null, defaultContent: '' });
            }
            if (titulo.includes('data')) {
                columnDefs.push({ targets: index, type: 'date-eu' });
            }
        });
        
        // Crie o objeto de opções PRIMEIRO
        let dataTableOptions = {
            paging: true,
            ordering: true,
            info: true,
            responsive: true,
            language: {
                url: 'https://cdn.datatables.net/plug-ins/1.13.6/i18n/pt-BR.json',
                lengthMenu: "Mostrar _MENU_ registros",
                info: "Mostrando _START_ a _END_ de _TOTAL_ registros",
                search: "Buscar:",
                zeroRecords: "Nenhum registro encontrado",
                paginate: {
                    first: "Primeiro",
                    last: "Último",
                    next: "Próximo",
                    previous: "Anterior"
                }
            },
            lengthMenu: [10, 25, 50, 100],
            pageLength: 10,
            columnDefs: columnDefs,
            order: [],
            createdRow: function (row, data, dataIndex) {
                if ($table.attr("id") === "TabelaDadosResp") {
                    let prazoEstourou = data[9];
                    switch (prazoEstourou) {
                        case ("Fora do prazo"):
                            $(row).css("color", "red");
                            break;
                        case ("Recebido"):
                            $(row).css("color", "green");
                            break;
                        case ("Lido"):
                            $(row).css("color", "steelblue");
                            break;
                    }
                }
            }
        }; // <-- Fim do objeto base
        
        // Agora, adicione as opções de botões condicionalmente AO OBJETO
        if (!$table.hasClass('no-buttons')) {
            // Tabela com botões
            dataTableOptions.dom = "Blfrtip"; 
            dataTableOptions.buttons = {
                dom: {
                    container: {
                        className: 'DtaGridDivBotoes'
                    },
                    button: {
                        className: 'botao DtaGridBotoes'
                    }
                },
                buttons: [
                    'copy',
                    'excel',
                    'pdf',
                    'print'
                ]
            };
        } else {
            // Tabela sem botões (usa o DOM padrão)
            dataTableOptions.dom = 'lfrtip';
        }
       
        // Inicialize a tabela
        $table.DataTable(dataTableOptions);

        // 5. Seus eventos de clique (sem alteração)
        $table.find('tbody').on('click', 'td.details-control', function () {
            const tr = $(this).closest('tr');
            const $tabela = $(this).closest('table');
            const tableApi = $tabela.DataTable();
            const row = tableApi.row(tr);

            if (row.child.isShown()) {
                row.child.hide();
                tr.removeClass('shown');
            } else {
                const customLabel = $tabela.data('child-label');
                const childData = tr.find('.child-row-data').html();
                let labelHtml = '';

                if (customLabel) {
                    labelHtml = `<strong>${customLabel}:</strong> `;
                }
                const formattedContent = `<div style="padding: 10px; background-color: #f3f3f3;">${labelHtml}${childData}</div>`;
                row.child(formattedContent).show();
                tr.addClass('shown');
            }
        });

        $table.find('tbody').on('click', '.action-icon', function () {
            const $elemento = $(this);
            const action = $elemento.data('action');
            const id = $elemento.closest('tr').data('id');
            const $tabela = $elemento.closest('table');
            const hfAcaoId = $tabela.data('hf-acao');
            const hfIdRegistroId = $tabela.data('hf-id');
            const btnAcaoId = $tabela.data('botao');

            ////////////////////////////////////////////////////////////////////////////////////////////////////////////
            //Antes de incluir um tipo abaixo, verifique se já não existe, encontrei duplicados (Fernanda)
            const acoesPermitidas = ['editar', 'revogar', 'excluir', 'select', 'enviar-email', 'ver', 'pagvalida', 'materiais', 'pdf', 'usuario','download',
                'certificado', 'email', 'calendario', 'anexo', 'DownloadShp', 'DownloadCsv', 'DownloadKml', 'DownloadJson','DownloadTiff'];
            ////////////////////////////////////////////////////////////////////////////////////////////////////////////

            if (acoesPermitidas.includes(action)) {
                executarCarregamento(action, id, hfAcaoId, hfIdRegistroId, btnAcaoId);
            } else {
                console.warn('Ação não tratada:', action);
            }
        });
    });
});

// Sua função executarCarregamento (sem alterações)
function executarCarregamento(acao, id, hfAcaoId, hfIdRegistroId, btnAcaoId) {
    $('#' + hfAcaoId).val(acao);
    $('#' + hfIdRegistroId).val(id);
    $('#' + btnAcaoId).click();
}

jQuery.fn.dataTable.ext.type.search.string = function (data) {
    const normalizedData = removeAcentos(data);
    if (!window.pluginTestDataTables) {
        window.pluginTestDataTables = true;
    }
    return normalizedData;
};

// Pesquisa sem acento e com acento
$(document).ready(function () {
    setTimeout(function () {
        try {
            const table = $('.DtaGridTable').first();
            
            const tableApi = table.DataTable();
            const searchInput = table.closest('.dataTables_wrapper').find('.dataTables_filter input');
            
            searchInput.off('keyup.DT input.DT');
            searchInput.on('keyup', function () {
                const searchTerm = $(this).val();
                const normalizedTerm = removeAcentos(searchTerm);
                
                tableApi.search(normalizedTerm, false, false).draw();
            });

        } catch (e) {
            console.error("FALHOU CRITICAMENTE: Erro ao tentar configurar o teste no campo de busca. O DataTable foi inicializado corretamente?", e);
        }
    }, 1500);
});