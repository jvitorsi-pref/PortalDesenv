# Executar com: python3 tests/cursos-projetos.test.py
from collections import Counter
from pathlib import Path
import re
import xml.etree.ElementTree as ET

for project in ('WebInterface', 'OracleDAL', 'Model'):
    base = Path(project)
    root = ET.parse(base / (project + '.csproj'))
    entries = [e.attrib['Include'].replace('\\', '/') for e in root.findall('.//*[@Include]')
               if e.tag.endswith(('Compile', 'Content'))]
    directory = base / ('AreaRestrita/AdmSiga/Cursos' if project == 'WebInterface' else 'AreaRestrita/Cursos')
    for file in directory.glob('*'):
        if file.suffix in ('.cs', '.aspx', '.css', '.js'):
            name = str(file.relative_to(base))
            assert entries.count(name) == 1, (project, name, entries.count(name))
    for name in entries:
        if '/Cursos/' in name:
            assert (base / name).is_file(), (project, name)

pages = Path('WebInterface/AreaRestrita/AdmSiga/Cursos')
for file in pages.glob('*.aspx'):
    source = file.read_text(encoding='utf-8-sig')
    ids = re.findall(r'<label id="(lbl[^"]+)"', source)
    assert not [key for key, count in Counter(ids).items() if count > 1], file
    for asset in re.findall(r'~/AreaRestrita/AdmSiga/Cursos/([^"\']+\.(?:css|js))', source):
        assert (pages / asset).is_file(), (file, asset)
print('Cursos: arquivos dos projetos, assets e IDs das labels verificados.')
