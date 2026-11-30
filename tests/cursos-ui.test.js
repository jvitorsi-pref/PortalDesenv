// Executar com: node tests/cursos-ui.test.js
const assert = require('assert');
const fs = require('fs');
const vm = require('vm');

const handlers = {};
const campo = {
    attributes: {},
    setAttribute(name, value) { this.attributes[name] = value; },
    removeAttribute(name) { delete this.attributes[name]; },
    addEventListener(name, fn) { handlers[name] = fn; },
    removeEventListener(name) { delete handlers[name]; }
};
const label = { style: {}, htmlFor: 'campo-renderizado' };
let swalOptions, resolver, dialogs = 0, clicks = 0;
const context = {
    document: { getElementById(id) {
        return id === 'lbltxtNome' ? label : id === 'campo-renderizado' ? campo : null;
    } },
    window: { confirm: () => true },
    Swal: { fire(options) { swalOptions = options; return 'aberto'; } },
    swalConfirmarGenerico() { dialogs++; return { then(fn) { resolver = fn; } }; }
};
vm.createContext(context);
vm.runInContext(fs.readFileSync('WebInterface/AreaRestrita/AdmSiga/Cursos/ValidacaoCursos.js', 'utf8'), context);

assert.strictEqual(context.dispararSwal('Confira os campos', '["txtNome"]'), 'aberto');
assert.strictEqual(swalOptions.icon, 'warning');
swalOptions.didClose();
assert.strictEqual(label.style.color, 'red');
assert.strictEqual(campo.attributes['aria-invalid'], 'true');
handlers.input();
assert.strictEqual(label.style.color, '');
assert.strictEqual(campo.attributes['aria-invalid'], undefined);
context.destacarCampos('json inválido');
context.destacarCampos('["inexistente"]');

const botao = { click() { clicks++; assert.strictEqual(context.confirmarAcaoCurso(botao, 'Confirmar?'), true); } };
assert.strictEqual(context.confirmarAcaoCurso(botao, 'Confirmar?'), false);
assert.strictEqual(context.confirmarAcaoCurso(botao, 'Confirmar?'), false);
assert.strictEqual(dialogs, 1);
resolver({ isConfirmed: false });
assert.strictEqual(clicks, 0);
assert.strictEqual(context.confirmarAcaoCurso(botao, 'Confirmar?'), false);
resolver({ isConfirmed: true });
assert.strictEqual(clicks, 1);
assert.strictEqual(botao._confirmacaoCursoAceita, false);
context.Swal = undefined;
assert.strictEqual(context.confirmarAcaoCurso(botao, 'Confirmar?'), true);
context.dispararSwal('Confira os campos', '["txtNome"]');
assert.strictEqual(label.style.color, 'red');
console.log('Cursos: validação, confirmação e alternativas sem SweetAlert verificadas.');
