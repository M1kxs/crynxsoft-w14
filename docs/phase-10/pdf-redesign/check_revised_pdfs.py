from pathlib import Path
import json, re, subprocess
from PIL import Image,ImageOps,ImageDraw
from pypdf import PdfReader
import pdfplumber
WORK=Path(__file__).parent
DIR=WORK/'revised-pdfs'
RENDER=DIR/'rendered';RENDER.mkdir(exist_ok=True)
POPPLER=Path(r'C:\Program Files\WindowsApps\OpenAI.CodexPrimaryRuntime.v26-1123-915-0_26.1123.915.0_x64__3k8sg7r9htsxt\dependencies\native\poppler\Library\bin\pdftoppm.exe')
results=[]
for name in ['Image_log.pdf','Vibe_coding_log.pdf','AI_chat_log.pdf','Presentation_guide.pdf']:
    path=DIR/name;r=PdfReader(path)
    assert 1<=len(r.pages)<=30
    issues=[]
    with pdfplumber.open(path) as doc:
        for n,page in enumerate(doc.pages,1):
            for ch in page.chars:
                if ch['x0']<12 or ch['x1']>page.width-12 or ch['top']<10 or ch['bottom']>page.height-10:
                    issues.append({'page':n,'character':ch['text']})
            page.close()
    assert not issues,(name,issues[:5])
    for old in [*RENDER.glob(path.stem+'-*.png'),*RENDER.glob(path.stem+'-contact-*.jpg')]:
        if old.parent.resolve()!=RENDER.resolve():raise RuntimeError('Unexpected preview path')
        old.unlink()
    subprocess.run([str(POPPLER),'-png','-scale-to','1100',str(path),str(RENDER/path.stem)],check=True,capture_output=True)
    pages=sorted(RENDER.glob(path.stem+'-*.png'),key=lambda p:int(p.stem.rsplit('-',1)[1]))
    for batch in range(0,len(pages),8):
        sheet=Image.new('RGB',(1400,4*520),'#DFE6EC');drawing=ImageDraw.Draw(sheet)
        for j,p in enumerate(pages[batch:batch+8]):
            im=Image.open(p).convert('RGB');im.thumbnail((670,480))
            x=(j%2)*700+(700-im.width)//2;y=(j//2)*520+22
            sheet.paste(im,(x,y));drawing.text(((j%2)*700+16,(j//2)*520+4),p.name,fill='#102338')
        sheet.save(RENDER/f'{path.stem}-contact-{batch//8+1}.jpg',quality=90)
    results.append({'file':name,'pages':len(r.pages),'attachments':len(r.attachments),'out_of_page_glyphs':0,'all_pages_rendered':True})
# Check all image prompt text is still printed, not merely referenced.
chron=json.loads((WORK/'submission-extraction-check/Vicente_Miguel_W14/Evidence/image-chronology.json').read_text(encoding='utf-8'))
root=Path(r'C:\Users\migue\RiderProjects\Crynxsoft_Solution')
text=''.join(p.extract_text() or '' for p in PdfReader(DIR/'Image_log.pdf').pages)
normalize=lambda s:re.sub(r'\s+','',s).replace('\u2011','-')
for row in chron:
    prompt=(root/'Assets_generated'/row['OriginalFile']).with_name('prompt.txt').read_text(encoding='utf-8-sig').strip()
    assert normalize(prompt) in normalize(text),row['AssetId']
(DIR/'layout-checks.json').write_text(json.dumps(results,indent=2),encoding='utf-8')
print(json.dumps(results,indent=2))
