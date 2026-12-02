# Verificação estática dos contratos de abertura dos editores Web Forms.
# Não substitui os testes de postback e banco no ambiente da aplicação.
from pathlib import Path
import re

base = Path('WebInterface/AreaRestrita/AdmSiga/Cursos')
markup = (base / 'GerenciarCursos.aspx').read_text(encoding='utf-8-sig')
code = (base / 'GerenciarCursos.aspx.cs').read_text(encoding='utf-8-sig')
css = Path('WebInterface/Includes/Estilos/style.css').read_text(encoding='utf-8-sig')

for event in re.findall(r'\bOn(?:Click|ItemCommand|SelectedIndexChanged)="([\w]+)"', markup):
    assert re.search(r'\bvoid\s+' + event + r'\s*\(', code), event
for repeater in ('rptCursos', 'rptTurmas', 'rptAulas'):
    assert re.search(r'ID="' + repeater + r'"[^>]+OnItemCommand="' + repeater + r'_ItemCommand"', markup)
    assert re.search(repeater + r'\.DataBind\(\)', code)
for button in ('btnNovo', 'btnNovaTurma', 'btnNovaAula'):
    assert re.search(r'ID="' + button + r'"[^>]+OnClick="' + button + r'_Click"', markup)
for selector in ('.gc .gc-modal-layer', '.gc .gc-modal-layer--inner', '.gc .gc-dialog',
                 '.minha-area .modal-fundo', '.presenca-curso .sobreposicao'):
    assert selector in css, selector
assert re.search(r'\.gc \.gc-modal-layer\s*\{[^}]*position:\s*fixed', css)
assert 'pnlCurso.Visible = qual != "lista";' in code
for id in ('pnlTurmaForm', 'pnlAulaForm'):
    assert re.search(r'\b' + id + r'\.Visible\s*=\s*true', code), id
assert 'rptCursos.DataSource = _dal.Cursos();' in code[code.index('protected void btnSalvarCurso_Click'):code.index('#region Turmas')]
print('Cursos: vínculos dos botões, grids e estilos estruturais conferidos.')
