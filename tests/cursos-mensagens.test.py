# Executar com: python3 tests/cursos-mensagens.test.py
from pathlib import Path

paginas = Path('WebInterface/AreaRestrita/AdmSiga/Cursos')
presencas = (paginas / 'GerenciarPresencas.aspx.cs').read_text(encoding='utf-8-sig')
fluxo = presencas.split('protected void ddlTurma_SelectedIndexChanged', 1)[1].split('protected void ddlAula_SelectedIndexChanged', 1)[0]
# As consultas Oracle são tratadas, mas erros da validação ou do DataBind não dependem da DAL.
assert fluxo.count('CursoAlunoDAL.MensagemErro(ex, "Não foi possível carregar as aulas.")') == 2
assert fluxo.count('Aviso("Não foi possível carregar as aulas.", true);') == 2
assert 'try { dadosTurma = _dal.Turma(turma); }' in fluxo
assert 'try { aulas = _dal.Aulas(turma); }' in fluxo
assert 'AvisoCurso.Exibir(this, texto, erro, lblAviso)' in presencas

material = (paginas / 'GerenciarMaterialCurso.aspx.cs').read_text(encoding='utf-8-sig')
assert 'AvisoCurso.Exibir(this, CursoAlunoDAL.MensagemErro(ex, "Não foi possível salvar o material."), true);' in material
assert 'ex.Message.Replace' not in material
aviso = Path('WebControls/Cursos/AvisoCurso.cs').read_text(encoding='utf-8-sig')
assert "swalPadrao('" in aviso
assert 'JavaScriptStringEncode(mensagem' in aviso

dal = Path('OracleDAL/AreaRestrita/Cursos/CursoAlunoDAL.cs').read_text(encoding='utf-8-sig')
assert 'CodigosProgramados.Contains(codigo)' in dal
assert 'atual = atual.InnerException' in dal
assert 'return alternativa;' in dal
assert 'ExtrairMensagemLimpa(excOra)' in dal
print('Cursos: tratamento Oracle e avisos de interface verificados estaticamente.')
