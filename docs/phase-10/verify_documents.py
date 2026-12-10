from pathlib import Path
import json, subprocess
import pdfplumber
from pypdf import PdfReader
WORK=Path(__file__).parent
SUB=WORK.parent.parent/'outputs/Vicente_Miguel_W14'
env={}
prefix=(WORK/'build_submission.py').read_text(encoding='utf-8').split('# Preserve full original text')[0]
exec(compile(prefix,str(WORK/'build_submission.py'),'exec'),{'__file__':str(WORK/'build_submission.py')},env) if False else None
# Reuse the same established PDF typography without regenerating the assessment logs.
env={'__file__':str(WORK/'build_submission.py')}
exec(compile(prefix,str(WORK/'build_submission.py'),'exec'),env)
body=[]
for line in (SUB/'Presentation/Presentation_guide.md').read_text(encoding='utf-8').splitlines():
    if line.startswith('# '):continue
    body.append(env['para'](line[3:],'H10') if line.startswith('## ') else env['para'](line) if line else env['Spacer'](1,4))
guide=env['pdf']('Presentation_guide.pdf','Five-minute presentation guide','Evidence-based rehearsal script and file cues, including the user-supplied critical reflection. Rehearsal and live explanation remain user actions.',body,dest=SUB/'Presentation')
poppler=Path(r'C:\Program Files\WindowsApps\OpenAI.CodexPrimaryRuntime.v26-1123-915-0_26.1123.915.0_x64__3k8sg7r9htsxt\dependencies\native\poppler\Library\bin\pdftoppm.exe')
results=[]
for path in [*SUB.glob('*.pdf'),guide]:
    reader=PdfReader(path)
    bad=[];minimum=99999
    with pdfplumber.open(path) as doc:
        for n,page in enumerate(doc.pages,1):
            chars=page.chars;minimum=min(minimum,len(chars))
            for c in chars:
                if c['x0'] < 10 or c['x1'] > page.width-10 or c['top'] < 8 or c['bottom'] > page.height-8:
                    bad.append({'page':n,'text':c['text'],'box':[c['x0'],c['top'],c['x1'],c['bottom']]})
            page.close()
    # Representative native-resolution previews, including prompt endings and long appendices.
    samples=sorted({1,2,3,len(reader.pages)//2,len(reader.pages),max(1,len(reader.pages)-1)})
    for n in samples:
        subprocess.run([str(poppler),'-f',str(n),'-l',str(n),'-scale-to','1100','-png','-singlefile',str(path),str(WORK/'pdf-previews'/f'{path.stem}-{n}')],check=True,capture_output=True)
    results.append({'file':str(path.relative_to(SUB)),'pages':len(reader.pages),'out_of_page_glyphs':bad[:30],'minimum_characters_per_page':minimum,'rendered_sample_pages':samples,'outline_entries':len(reader.outline)})
    if bad:raise RuntimeError('Out of page content in '+path.name)
(WORK/'verification/document-layout-checks.json').write_text(json.dumps(results,indent=2),encoding='utf-8')
print(json.dumps(results,indent=2))
