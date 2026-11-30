/**********************************************************************/
// Código completo para a impressão do mapa — SigaRotas
/**********************************************************************/

var printControl = null;
var printActive = false;

function atualizarCorIconeImpressao(cor) {
	var btn = document.getElementById('toggle_print');
	if (!btn) return;
	var icone = btn.querySelector('i');
	if (icone) {
		icone.style.color = cor;
	}
}

function criarBotaoImpressaoNoZoom(mapInstance) {
	var targetEl = (mapInstance && typeof mapInstance.getTargetElement === 'function' && mapInstance.getTargetElement())
		|| document.getElementById('map');
	if (!targetEl) return false;

	var zoomContainer = targetEl.querySelector('.ol-zoom');
	if (!zoomContainer) return false;

	var existente = zoomContainer.querySelector('#toggle_print');
	if (existente) return true;

	var btn = document.getElementById('toggle_print');
	if (!btn) {
		btn = document.createElement('button');
		btn.type = 'button';
		btn.id = 'toggle_print';
		btn.className = 'ol-print-btn';
		btn.title = 'Imprimir';
		btn.setAttribute('aria-label', 'Imprimir');
		btn.innerHTML =
			'<i class="fa fa-print" aria-hidden="true">' +
				'<svg viewBox="0 0 24 24" width="18" height="18" fill="currentColor" style="display:block;margin:auto;">' +
					'<path d="M19 8H5c-1.66 0-3 1.34-3 3v6h4v4h12v-4h4v-6c0-1.66-1.34-3-3-3zm-3 11H8v-5h8v5zm3-7c-.55 0-1-.45-1-1s.45-1 1-1 1 .45 1 1-.45 1-1 1zm-1-9H6v4h12V3z"/>' +
				'</svg>' +
			'</i>';

		btn.addEventListener('click', function (ev) {
			ev.preventDefault();
			togglePrint();
		});
	}

	var zoomOutBtn = zoomContainer.querySelector('.ol-zoom-out');
	if (zoomOutBtn && zoomOutBtn.nextSibling) {
		zoomContainer.insertBefore(btn, zoomOutBtn.nextSibling);
	} else {
		zoomContainer.appendChild(btn);
	}
	return true;
}

function inicializarImpressao(mapInstance) {
	if (!mapInstance) return;
	window.map = mapInstance;

	criarBotaoImpressaoNoZoom(mapInstance);

	if (printControl) return;
	if (!window.ol || !ol.control || typeof ol.control.PrintDialog !== 'function') return;

	printControl = new ol.control.PrintDialog({});

	printControl.setSize('A4');
	printControl.setOrientation('landscape');
	printControl.setMargin(15);

	// Adiciona um título para a impressão
	if (typeof ol.control.CanvasTitle === 'function') {
		mapInstance.addControl(new ol.control.CanvasTitle({
			title: 'Título do Mapa',
			visible: false,
			style: new ol.style.Style({
				text: new ol.style.Text({
					font: '20px "Verdana",Geneva,Lucida,Arial,Helvetica,sans-serif'
				})
			})
		}));
	}

	/* On print > save image file */
	printControl.on(['print', 'error'], function (e) {
		// Print success
		if (e.image) {
			if (e.pdf) {
				// Export pdf using the print info
				var pdf = new jsPDF({
					orientation: e.print.orientation,
					unit: e.print.unit,
					format: e.print.size
				});
				pdf.addImage(
					e.image,
					'JPEG',
					e.print.position[0],
					e.print.position[0],
					e.print.imageWidth,
					e.print.imageHeight
				);
				pdf.save(e.print.legend ? 'legend.pdf' : 'mapa.pdf');
			} else {
				// Save image as file
				e.canvas.toBlob(function (blob) {
					var name = (e.print.legend ? 'legend.' : 'map.') + e.imageType.replace('image/', '');
					saveAs(blob, name);
				}, e.imageType, e.quality);
			}
		} else {
			console.warn('Navegador não compativel com a ferramenta');
		}
	});

	// Quando o diálogo de impressão é fechado (pelo botão "Fechar" ou pelo "X"),
	// o evento 'hide' do printControl dispara APÓS o mapa ser devolvido ao #map original
	printControl.on('hide', function () {
		if (printActive) {
			printActive = false;
			mapInstance.removeControl(printControl);
			atualizarCorIconeImpressao('rgb(255, 255, 255)');
		}
		criarBotaoImpressaoNoZoom(mapInstance);
	});
}

/**********************************************************************/
// habilita/desabilita controle de impressão
function togglePrint() {
	var mapInstance = window.map;
	if (!mapInstance) return;
	if (!printControl) {
		inicializarImpressao(mapInstance);
	}
	if (!printControl) return;

	if (printActive) {
		printActive = false;
		if (printControl._printDialog && typeof printControl._printDialog.hide === 'function') {
			printControl._printDialog.hide();
		}
		mapInstance.removeControl(printControl);
		atualizarCorIconeImpressao('rgb(255, 255, 255)');
		criarBotaoImpressaoNoZoom(mapInstance);
	} else {
		printActive = true;
		mapInstance.addControl(printControl);
		printControl.print();
		atualizarCorIconeImpressao('rgb(0, 255, 0)');
	}
}

window.togglePrint = togglePrint;

// 1. Intercepta new ol.Map(...) para inicializar o botão de impressão no exato instante em que os botões de zoom são criados
if (window.ol && typeof window.ol.Map === 'function' && !window.ol.Map.__sigaPrintHooked) {
	var OriginalOlMap = window.ol.Map;
	class SigaOlMap extends OriginalOlMap {
		constructor(options) {
			super(options);
			try {
				inicializarImpressao(this);
			} catch (err) {
				console.warn('Falha ao inicializar botão de impressão:', err);
			}
		}
	}
	SigaOlMap.__sigaPrintHooked = true;
	window.ol.Map = SigaOlMap;
}

// 2. Observa o container #map para garantir que sempre que .ol-zoom existir, o botão #toggle_print esteja visível abaixo do .ol-zoom-out
function observarContainerZoom() {
	var mapEl = document.getElementById('map');
	if (!mapEl) return;
	criarBotaoImpressaoNoZoom(window.map);
	if (typeof MutationObserver === 'function') {
		var obs = new MutationObserver(function () {
			criarBotaoImpressaoNoZoom(window.map);
		});
		obs.observe(mapEl, { childList: true, subtree: true });
	}
}

if (document.readyState === 'loading') {
	document.addEventListener('DOMContentLoaded', observarContainerZoom);
} else {
	observarContainerZoom();
}

window.addEventListener('siga:map-ready', function (e) {
	inicializarImpressao(e.detail && e.detail.map ? e.detail.map : window.map);
});
