from pathlib import Path
from html import escape
import csv, hashlib, io, json, re, shutil, subprocess, zipfile
from datetime import datetime, timezone
from PIL import Image as PILImage
from reportlab.platypus import SimpleDocTemplate, Paragraph, Spacer, PageBreak, Image
from reportlab.lib.styles import getSampleStyleSheet, ParagraphStyle
from reportlab.lib import colors
from reportlab.pdfbase import pdfmetrics
from reportlab.pdfbase.ttfonts import TTFont
from pypdf import PdfReader

WORK = Path(__file__).parent
ROOT = Path(r'C:\Users\migue\RiderProjects\Crynxsoft_Solution')
OUT = WORK.parent.parent / 'outputs'
SUB = OUT / 'Vicente_Miguel_W14'
EVID = SUB / 'Evidence'
for path in [SUB, EVID, SUB/'Build', SUB/'Presentation', WORK/'pdf-previews']:
    path.mkdir(parents=True, exist_ok=True)
CHAT = json.loads((WORK/'production-chat-visible.json').read_text(encoding='utf-8'))
COMMITS = ['fb7ce5f','9a4c606','f68116c','abacf55','48171e6','b421b8c','8699ae6','0b65743','630939b']
def sha(path): return hashlib.sha256(path.read_bytes()).hexdigest()
def git(*args): return subprocess.check_output(['git',*args],cwd=ROOT,text=True,encoding='utf-8').strip()
pdfmetrics.registerFont(TTFont('Barlow', str(ROOT/'Content/Fonts/Barlow-Regular.ttf')))
styles=getSampleStyleSheet()
styles.add(ParagraphStyle(name='C10',fontName='Barlow',fontSize=29,leading=35,textColor=colors.HexColor('#142238'),spaceAfter=18))
styles.add(ParagraphStyle(name='H10',fontName='Barlow',fontSize=16,leading=21,textColor=colors.HexColor('#142238'),spaceBefore=13,spaceAfter=8))
styles.add(ParagraphStyle(name='B10',fontName='Barlow',fontSize=10.5,leading=14.5,textColor=colors.HexColor('#243549'),spaceAfter=6,splitLongWords=True))
styles.add(ParagraphStyle(name='S10',fontName='Barlow',fontSize=8,leading=11,textColor=colors.HexColor('#52667C'),spaceAfter=5,splitLongWords=True))
def para(text,style='B10'):
    return Paragraph(escape(str(text)).replace('\n','<br/>'),styles[style])
def lines(story,text):
    for line in text.splitlines():
        story.append(para(line) if line.strip() else Spacer(1,4))
def source(story,path,title):
    story.append(para(title,'H10'))
    try: relative=str(path.relative_to(ROOT))
    except ValueError: relative=str(path.relative_to(WORK)) if path.is_relative_to(WORK) else path.name
    story.append(para(f'Source: {relative}. SHA256: {sha(path)}','S10'))
    lines(story,path.read_text(encoding='utf-8-sig'))
def figure(path,height=265):
    with PILImage.open(path) as im:
        im=im.convert('RGBA'); im.thumbnail((1200,850))
        matte=PILImage.new('RGBA',im.size,(8,15,33,255));matte.alpha_composite(im)
        buffer=io.BytesIO();matte.convert('RGB').save(buffer,format='JPEG',quality=90);buffer.seek(0)
        scale=min(499/im.width,height/im.height)
        return Image(buffer,width=im.width*scale,height=im.height*scale)
def footer(canvas,doc):
    canvas.setStrokeColor(colors.HexColor('#43D2E8'));canvas.line(48,41,547,41)
    canvas.setFont('Barlow',8);canvas.setFillColor(colors.HexColor('#52667C'))
    canvas.drawString(48,27,'CRYNXSOFT / MIGUEL VICENTE / W14 / 10 DECEMBER 2026')
    canvas.drawRightString(547,27,str(doc.page))
class EvidenceDoc(SimpleDocTemplate):
    def afterFlowable(self,flowable):
        if isinstance(flowable,Paragraph) and flowable.style.name=='H10':
            key='section-'+str(getattr(self,'section_number',0))
            self.section_number=getattr(self,'section_number',0)+1
            self.canv.bookmarkPage(key)
            self.canv.addOutlineEntry(flowable.getPlainText(),key,level=0,closed=False)
def pdf(name,title,description,body,dest=SUB):
    story=[para('MIGUEL VICENTE / W14','S10'),Spacer(1,26),para(title,'C10'),para(description),
           para('Prepared 10 December 2026. Historical source files are reproduced with their original milestone wording. Later commits and verification supersede stale status statements. No historical record has been rewritten.','S10'),PageBreak()]
    story.extend(body)
    p=dest/name
    EvidenceDoc(str(p),pagesize=(595.276,841.89),leftMargin=48,rightMargin=48,topMargin=48,bottomMargin=54,title=title,author='Miguel Vicente / Crynxsoft project records').build(story,onFirstPage=footer,onLaterPages=footer)
    return p

# Preserve full original text and actual commit file lists, without guessing old model settings.
mapping=[]
coding=[para('Reading this log','H10'),para('This compilation uses preserved original prompts, milestone responses and genuine verification records. The nine completed phase prompts map to nine actual commits, in their original order. Phase 09.1 is an additional documented correction. Phase 10 is the approved delivery phase and is not committed yet. Approval and continuation messages are reproduced in AI_chat_log.pdf.'),
        para('Tool: Codex desktop. Written planning followed by approved implementation is recorded. Exact historical UI Plan/Act settings and model revisions were not consistently preserved; they are marked unavailable rather than inferred from the current model. Phase 09 coding-evidence.txt records its disclosed models. The current chat metadata reports gpt-6.1-sol; that is not evidence of every historical turn configuration.'),PageBreak()]
for phase,commit in enumerate(COMMITS,1):
    folder=ROOT/f'docs/phase-{phase:02}'
    full=git('rev-parse',commit)
    files=git('show','--format=','--name-only',commit)
    row={'entry':phase,'prompt':f'docs/phase-{phase:02}/original-prompt.txt','commit':full,'files':files.splitlines(),'model':'Historical per-turn model unavailable except separately disclosed Phase 09 metadata','mode':'Written plan then approved implementation; exact UI mode unavailable'}
    mapping.append(row)
    coding.extend([para(f'Entry {phase:02} / Phase {phase:02}','H10'),para(f'Actual commit: {full}','S10'),para('Tool: Codex desktop. '+row['mode']+'. '+row['model']+'.','S10'),para('Files in this commit','H10')])
    lines(coding,files)
    for name in ['coding-evidence.txt','approval-record.txt','approval.txt','source-provenance.txt']:
        if (folder/name).exists():source(coding,folder/name,name)
    coding.append(PageBreak())
    source(coding,folder/'original-prompt.txt','Complete original supplied prompt')
    coding.append(PageBreak())
    for name in ['approved-plan.txt','visual-overhaul-plan.md','agent-final-response.txt','implementation-report.txt','implementation-report.md']:
        if (folder/name).exists():
            source(coding,folder/name,name);coding.append(PageBreak())
    proof=folder/'verification'
    for name in ['prompt-provenance.txt','source-provenance.txt','mutation-restoration.txt','patrol-mutation-fail.txt']:
        if (proof/name).exists():source(coding,proof/name,'Original verification / '+name)
    coding.append(PageBreak())
review=ROOT/'docs/phase-09-review-fixes'
coding.extend([para('Entry 10 / Phase 09 presentation review','H10'),para('Actual source correction commit: '+git('rev-parse','8ffd795')),
               para('Two genuine defects were reproduced: the run cycle reversed during braking, and midground scenery ended before the final viewport. Regression groups detected the old behavior and pass with the corrections. This is separate from the deliberately introduced patrol-speed mutation.')])
for p in [ROOT/'docs/prompts/010-phase-09-review.md',review/'review-correction-report.md',review/'agent-response.txt']:
    source(coding,p,p.name)
coding.append(PageBreak())
coding.extend([para('Entry 11 / Phase 10 delivery','H10'),para('Commit: pending user review; none created. Tool: Codex desktop. Plan approved with the exact message "I approve." Subsequent recording instruction: "Please record it yourself". User supplied the original assignment brief and academic name Miguel Vicente.'),para('Scope: release verification, evidence compilation, real continuous scripted recording and presentation preparation. Optional audio omitted. Gameplay sources are unchanged from 8ffd795. Only the checks runner gains an opt-in recording helper.')])
source(coding,WORK/'original-prompt.txt','Complete original Phase 10 prompt')
coding.append(PageBreak())
for name in ['baseline-build.txt','isolated-build.txt','isolated-checks.txt','publish.txt','native-final/native-render-review.txt','recording/demo-timeline.txt','recording/demo-provenance.txt','evidence-extension-build-failure.txt','final-build.txt','final-checks.txt']:
    source(coding,WORK/'verification'/name,name);coding.append(PageBreak())
coding_pdf=pdf('Vibe_coding_log.pdf','Coding prompt log','Full preserved phase prompts, actual commits, responses, corrections and verification. Historical mode/model gaps are disclosed.',coding)
(EVID/'commit-map.json').write_text(json.dumps(mapping,indent=2),encoding='utf-8')

# Generation chronology comes from original image-generation records in this chat.
manifest=list(csv.DictReader((ROOT/'Assets_generated/Asset_Manifest.csv').open(encoding='utf-8-sig',newline='')))
generations=[i for t in CHAT['turns'] for i in t['items'] if i['type']=='imageGeneration']
by_hash={sha(ROOT/'Assets_generated'/r['OriginalFile']):r for r in manifest}
ordered=[]
for gen in generations:
    p=Path(gen['savedPath'])
    if p.exists() and sha(p) in by_hash:
        r=dict(by_hash[sha(p)]);r['GenerationId']=gen['id'];ordered.append(r)
if len(ordered)!=21 or len({r['AssetId'] for r in ordered})!=21:
    raise RuntimeError(f'Cannot verify full image chronology: {len(ordered)}')
images=[para('Actual generation chronology','H10'),para('All 21 original outputs are retained, including unused concepts and earlier versions. Twelve production source images are selected for the actual game. Three assets (speedster, platforms and rooftops) each have v01, v02 and v03. Atlas cells, crops and repeated instances are not counted as independent images.'),
        para('Entries follow the image-generation records in the production conversation. Calls made together can complete in a different order; this is the preserved visible event order, not an invented request timestamp. Complete submitted prompt text comes from the original prompt.txt beside each image. The image tool is image_gen.imagegen; the underlying model, seed and quality settings were not disclosed.'),PageBreak()]
for n,row in enumerate(ordered,1):
    p=ROOT/'Assets_generated'/row['OriginalFile']
    images.extend([para(f"{n:02} / {row['AssetName']} / {row['Version']}",'H10'),figure(p),Spacer(1,9),para(row['Decision']),para(f"Generation: {row['GenerationId']}. Original: {row['OriginalFile']}. SHA256: {sha(p)}",'S10'),para(f"Used in: {row['InGameUsage']}. Prepared file: {row['PreparedFile'] or 'None'}",'S10')])
    meta=p.with_name('tool-metadata.json')
    if meta.exists():source(images,meta,'Actual tool metadata')
    source(images,p.with_name('prompt.txt'),'Complete submitted image prompt')
    images.append(PageBreak())
source(images,ROOT/'Assets_generated/Image_Generation_Log.md','Preserved evaluation and selection log / original asset-grouped order')
image_pdf=pdf('Image_log.pdf','Image prompt log','Every preserved image prompt, original output, genuine refinements, selection reasons and actual game usage.',images)
(EVID/'image-chronology.json').write_text(json.dumps(ordered,indent=2),encoding='utf-8')

# Visible conversation only: never copy internal model reasoning.
chat=[para('Conversation provenance','H10'),para('These are retrieved visible messages from the actual Crynxsoft Production chat, followed by full attachment text and image tool prompt records. No internal reasoning or unrelated chat has been included. User messages that attached a file are supplemented by the preserved attachment text; screenshot references are also preserved in the source records. This is a compilation from available app-visible records, not a claim that inaccessible or compacted history was recovered.'),
      para('Retrieved 38 turns and 171 visible user/assistant messages before final assembly. The app read API limits each item to 20,000 characters; original long development prompts are supplied in full in the attachment appendix. Current chat metadata is not evidence of the model used for every earlier message. The raw visible-record JSON is included under Evidence/.'),PageBreak()]
for t in CHAT['turns']:
    date=datetime.fromtimestamp(t['startedAt'],timezone.utc).strftime('%Y-%m-%d %H:%M UTC') if t.get('startedAt') else 'Timestamp unavailable'
    chat.append(para(date,'H10'))
    for i in t['items']:
        if i['type']=='userMessage':
            chat.append(para('USER / original visible message','S10'))
            for block in i.get('content',[]):
                if block.get('type')=='text':lines(chat,block.get('text',''))
                else:chat.append(para('Attachment/reference: '+json.dumps(block,ensure_ascii=False),'S10'))
        elif i['type']=='agentMessage':
            chat.append(para('ASSISTANT / '+str(i.get('phase','visible response')),'S10'));lines(chat,i.get('text',''))
        elif i['type']=='imageGeneration':
            chat.append(para('IMAGE TOOL / '+i['id'],'S10'));lines(chat,i.get('revisedPrompt',''));chat.append(para('Saved output: '+str(i.get('savedPath','')),'S10'))
    chat.append(PageBreak())
for phase in range(1,11):
    p=ROOT/f'docs/phase-{phase:02}/original-prompt.txt' if phase<10 else WORK/'original-prompt.txt'
    source(chat,p,f'Attachment appendix / original Phase {phase:02} request');chat.append(PageBreak())
chat.extend([para('Supplement / user delivery instructions','H10'),para('Exact user-provided academic identification: Miguel Vicente.'),para('Exact recording request: Please record it yourself'),para('Exact user reflection supplied during final assembly: AI helped me the most on the core features of the game. It made some interpretation mistakes. And it was quite limited on the asset generation. I decided to rebuild the visual aspect of the game from scratch.'),para('Exact reply concerning an existing repository/shared folder: I dont think so'),para('These messages arrived after the visible-record JSON snapshot and are transcribed here from the current user replies. No timestamps beyond the date 10 December 2026 are inferred.')])
chat_pdf=pdf('AI_chat_log.pdf','AI conversation log','Available genuine visible production conversation, image tool records and full original development attachments.',chat)
shutil.copy2(WORK/'production-chat-visible.json',EVID)

results=[]
for p in [image_pdf,coding_pdf,chat_pdf]:
    r=PdfReader(p);text='\n'.join(x.extract_text() or '' for x in r.pages)
    if len(text)<1000:raise RuntimeError('Empty PDF '+p.name)
    results.append({'file':p.name,'pages':len(r.pages),'extracted_characters':len(text),'sha256':sha(p)})
    if '\ufffd' in text:raise RuntimeError('Replacement glyph in '+p.name)
(WORK/'verification/pdf-checks.json').write_text(json.dumps(results,indent=2),encoding='utf-8')
print(json.dumps(results,indent=2))
