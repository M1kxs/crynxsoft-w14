from pathlib import Path
from html import escape
from datetime import datetime, timezone
import csv, hashlib, io, json, re, os
from PIL import Image as PILImage, ImageOps
from reportlab.pdfgen import canvas
from reportlab.lib import colors
from reportlab.lib.pagesizes import A4, landscape
from reportlab.pdfbase import pdfmetrics
from reportlab.pdfbase.ttfonts import TTFont
from reportlab.lib.utils import ImageReader
from reportlab.platypus import BaseDocTemplate, PageTemplate, Frame, Paragraph, Spacer, KeepTogether
from reportlab.lib.styles import ParagraphStyle
from pypdf import PdfReader, PdfWriter

WORK=Path(__file__).parent
ROOT=Path(r'C:\Users\migue\RiderProjects\Crynxsoft_Solution')
DEST=WORK/'revised-pdfs'
DEST.mkdir(exist_ok=True)
CHAT=json.loads((WORK/'production-chat-visible.json').read_text(encoding='utf-8'))
ORIGINALS=WORK/'submission-extraction-check/Vicente_Miguel_W14'
CHRON=json.loads((ORIGINALS/'Evidence/image-chronology.json').read_text(encoding='utf-8'))
COMMITS=json.loads((ORIGINALS/'Evidence/commit-map.json').read_text(encoding='utf-8'))
pdfmetrics.registerFont(TTFont('UI',r'C:\Windows\Fonts\segoeui.ttf'))
pdfmetrics.registerFont(TTFont('UI-Bold',r'C:\Windows\Fonts\segoeuib.ttf'))
pdfmetrics.registerFont(TTFont('UI-Italic',r'C:\Windows\Fonts\segoeuii.ttf'))
pdfmetrics.registerFont(TTFont('Code',r'C:\Windows\Fonts\consola.ttf'))
pdfmetrics.registerFontFamily('UI',normal='UI',bold='UI-Bold',italic='UI-Italic',boldItalic='UI-Bold')
NAVY='#102338'; INK='#203448'; MUTED='#587086'; CYAN='#087F96'; PALE='#EDF4F6'
CHECKS=[]
PHASE10_COMMIT='0afee0af4a43198ca9aa42b63b77874dae23a870'
FINAL_SOURCE=os.environ.get('CRYNXSOFT_FINAL_SOURCE_COMMIT','148dc253e6900758eac70c58df45c98b833159be')
(DEST/'Phase10_commit.txt').write_text('Initial Phase 10 commit: '+PHASE10_COMMIT+'\nRecording helper source-completeness commit: '+FINAL_SOURCE+'\nThe verified recording helper is now tracked. The compact PDF revision is committed as cf51734. The exact final Canvas delivery revision is recorded externally in FINAL_DELIVERY.json and the offline Git bundle; a commit cannot contain its own final hash.\nNo production gameplay source changed.\n',encoding='utf-8')
def sha(path):return hashlib.sha256(path.read_bytes()).hexdigest()
def clean(s):return str(s).replace('\ufffd',':').replace('\u2011','-')
def p(txt,size=10.6,leading=None,font='UI',color=INK,space=0,markup=False):
    text=clean(txt) if markup else escape(clean(txt)).replace('\n','<br/>')
    return Paragraph(text,ParagraphStyle('x',fontName=font,fontSize=size,leading=leading or size*1.35,textColor=colors.HexColor(color),spaceAfter=space,splitLongWords=True))
def draw(c,txt,x,y,w,size=10.6,leading=None,font='UI',color=INK,gap=8,markup=False,min_y=42):
    obj=p(txt,size,leading,font,color,markup=markup)
    _,h=obj.wrap(w,1000)
    if y-h<min_y:raise RuntimeError(f'Overflow {c._pageNumber}: {str(txt)[:80]}, bottom {y-h:.1f}')
    obj.drawOn(c,x,y-h)
    CHECKS.append({'file':getattr(c,'label',''),'page':c._pageNumber,'bottom':round(y-h,2),'size':size})
    return y-h-gap
def image(c,path,x,y,w,h,matte=True,cover=False):
    im=PILImage.open(path).convert('RGBA')
    if matte:
        bg=PILImage.new('RGBA',im.size,(12,25,40,255));bg.alpha_composite(im);im=bg.convert('RGB')
    else:im=im.convert('RGB')
    if cover:
        im=ImageOps.fit(im,(max(1,int(w*2)),max(1,int(h*2))),method=PILImage.Resampling.LANCZOS,centering=(.5,.75))
    scale=min(w/im.width,h/im.height);rw,rh=im.width*scale,im.height*scale
    im.thumbnail((1500,1000),PILImage.Resampling.LANCZOS)
    encoded=io.BytesIO();im.save(encoded,format='JPEG',quality=90,optimize=True);encoded.seek(0)
    c.drawImage(ImageReader(encoded),x+(w-rw)/2,y+(h-rh)/2,rw,rh)
class Book:
    def __init__(self,name,section,size=A4):
        self.path=DEST/name;self.w,self.h=size;self.section=section
        self.c=canvas.Canvas(str(self.path),pagesize=size,pageCompression=1)
        self.c.label=name;self.c.setTitle('Crynxsoft - '+section);self.c.setAuthor('Miguel Vicente')
    def page(self,title,kicker=''):
        c=self.c;w,h=self.w,self.h
        c.setFillColor(colors.white);c.rect(0,0,w,h,fill=1,stroke=0)
        c.setFillColor(colors.HexColor(CYAN));c.setFont('UI-Bold',8.5)
        c.drawString(40,h-34,'CRYNXSOFT  /  '+self.section.upper())
        if kicker:
            c.setFillColor(colors.HexColor(MUTED));c.setFont('UI',8)
            c.drawRightString(w-40,h-34,kicker)
        c.setStrokeColor(colors.HexColor('#C9DADF'));c.setLineWidth(.6);c.line(40,h-47,w-40,h-47)
        y=draw(c,title,40,h-68,w-80,28,33,'UI-Bold',NAVY,gap=18)
        key='page-'+str(c._pageNumber);c.bookmarkPage(key);c.addOutlineEntry(title,key,level=0)
        return y
    def end(self):
        c=self.c;c.setFillColor(colors.HexColor(MUTED));c.setFont('UI',8)
        c.drawString(40,23,'MIGUEL VICENTE  /  W14  /  10 DECEMBER 2026')
        c.drawRightString(self.w-40,23,f'{c._pageNumber:02d}')
        c.showPage()
    def cover(self,title,subtitle,scope,hero,metrics):
        c=self.c;w,h=self.w,self.h
        self.page(title,'PROCESS, EVIDENCE AND DECISIONS')
        y=h-145
        y=draw(c,subtitle,40,y,w-80,14,20,color=MUTED,gap=20)
        ih=225 if h>w else 215
        image(c,hero,40,y-ih,w-80,ih,cover=True)
        y-=ih+23
        y=draw(c,metrics,40,y,w-80,13,19,'UI-Bold',CYAN,gap=18)
        draw(c,scope,40,y,w-80,11,16,min_y=44)
        self.end()
    def save(self):self.c.save();return self.path

def attach(path,files):
    reader=PdfReader(path);writer=PdfWriter();writer.clone_document_from_reader(reader)
    for name,file in files:writer.add_attachment(name,file.read_bytes())
    writer.add_metadata({'/Title':reader.metadata.title or path.stem,'/Author':'Miguel Vicente','/Subject':'Readable evidence log. Complete original text sources are preserved in embedded attachments and the external Evidence folder.'})
    temp=path.with_suffix('.new.pdf')
    with temp.open('wb') as f:writer.write(f)
    temp.replace(path)
    check=PdfReader(path)
    assert len(check.pages)<=30,(path.name,len(check.pages))
    for name,file in files:assert check.attachments[name][0]==file.read_bytes(),name

hero=WORK/'verification/native-final/section-2.png'
if not hero.exists():hero=WORK/'verification/native-final/startup.png'
log=(ROOT/'Assets_generated/Image_Generation_Log.md').read_text(encoding='utf-8-sig')
def evaluation(row):
    asset=row['AssetName'];version=row['Version']
    original=Path(row['OriginalFile'])
    if original.parts[0]=='Concepts':
        return {'VD01':'Architectural depth and restrained colour established the art direction. Kept as a concept; not used as a final game asset.',
                'VD02':'The white hero and red sensor were readable. The production plan called for a more enclosed security sector and a simpler compact drone.',
                'VD03':'The cyan relay provided a clear objective. Production art needed a smaller device, an urban setting and the established activation bounds.'}[row['AssetId']]
    key='## '+original.parts[1]+' / '+version
    section=log.split(key,1)[1].split('\n## ',1)[0]
    line=next((x for x in section.splitlines() if x.startswith('Evaluation')),'')
    return re.sub(r'^Evaluation\s*[^A-Za-z0-9]*','',clean(line)).strip()

# 24 pages, all 21 full image prompts visible, without duplicate appendices.
book=Book('Image_log.pdf','Image prompt log',landscape(A4))
book.cover('A visual identity for Blackout District',
    'Original generations, genuine refinements and the decisions behind the game artwork.',
    'Every image prompt is printed in full on its own entry page. Entries follow the retrieved generation-event order; concurrent calls may finish in a different order. Earlier versions and unused concepts remain in Assets_generated/. The underlying image model was not disclosed.',
    hero,'21 original outputs  /  12 production selections  /  3 assets refined twice')
for n,row in enumerate(CHRON,1):
    c=book.c;book.page(row['AssetName']+'  /  '+row['Version'],f'{n:02d} / 21  -  ORIGINAL GENERATION RECORD')
    original=ROOT/'Assets_generated'/row['OriginalFile']
    image(c,original,40,240,320,245)
    y=226
    y=draw(c,row['Decision'],40,y,320,12,16,'UI-Bold',NAVY,gap=9)
    y=draw(c,evaluation(row),40,y,320,10.4,14,gap=11)
    usage=('Not integrated; art-direction reference.' if Path(row['OriginalFile']).parts[0]=='Concepts' else 'Not integrated; earlier version retained.') if row['InGameUsage']=='None' else row['PreparedFile']
    y=draw(c,'USED IN  '+usage,40,y,320,9.3,12.5,color=MUTED,gap=9)
    y=draw(c,'image_gen.imagegen / model not disclosed',40,y,320,8.5,11,color=MUTED,gap=4)
    draw(c,'Original: '+row['OriginalFile'],40,y,320,8.2,10.5,color=MUTED,gap=3)
    draw(c,'FULL ORIGINAL PROMPT',392,485,409,8.5,12,'UI-Bold',CYAN,gap=0)
    prompt=original.with_name('prompt.txt').read_text(encoding='utf-8-sig').strip()
    draw(c,prompt,392,462,409,10.3,13.4,gap=0)
    book.end()
c=book.c;y=book.page('Three genuine refinement histories','VERSIONS WERE KEPT, NOT REPLACED IN THE RECORD')
for asset,title,reason in [
    ('speedster','Speedster','Refine cell spacing and foot alignment, then improve running poses and alpha edges. Selected v03; similar run phases remain a declared limit.'),
    ('platforms','Industrial structures','Refine continuous top edges and usable modular strips. Selected v03; preparation keeps painted lips aligned with real solid tops.'),
    ('rooftops','Industrial Rooftops','Quiet the backdrop around gameplay while preserving architectural depth. Selected v03; the action remains more readable against the scenery.')]:
    y=draw(c,title,40,y,190,13,17,'UI-Bold',NAVY,gap=4)
    for j in range(3):
        im=ROOT/f'Assets_generated/Production/{asset}/v0{j+1}/original.png'
        image(c,im,235+j*181,y-93,164,92)
        draw(c,f'v0{j+1}',235+j*181,y-99,164,8.5,11,color=MUTED,gap=0)
    draw(c,reason,40,y-10,174,10.1,13.5,gap=0)
    y-=124
book.end()
c=book.c;y=book.page('What actually reached the game','CROPS AND ATLAS CELLS ARE NOT EXTRA GENERATIONS')
rows=[('Sections 01-06','departure, rooftops v03, collapsed, security, approach, station','Six painterly section backgrounds.'),
      ('Player','speedster v03','Fourteen distinct prepared poses. Eight running phases, two idle poses and four action poses.'),
      ('Structures','platforms v03','Detailed derivatives follow authored collision geometry.'),
      ('Sentinel-01','drone v01','Compact metallic body with a red sensor; reused across patrol units.'),
      ('Emergency relay','relay v01','Objective artwork uses the established activation bounds.'),
      ('Depth and effects','layers v01, effects v01','Independent midground, restrained foreground and bounded visual effects.')]
for label,selection,use in rows:
    draw(c,label,40,y,170,13,17,'UI-Bold',NAVY,gap=0)
    draw(c,selection,220,y,280,10.2,14,gap=0)
    draw(c,use,530,y,270,10.2,14,gap=0)
    y-=55
draw(c,'PROVENANCE  Full file paths, unchanged original hashes, transparency requests, references and selection records are in the embedded manifest and Assets_generated/. No seed, model or quality setting has been invented.',40,y-10,760,10.5,15,color=MUTED)
book.end();image_path=book.save()
image_sources=[('Asset_Manifest.csv',ROOT/'Assets_generated/Asset_Manifest.csv'),('Image_Generation_Log.md',ROOT/'Assets_generated/Image_Generation_Log.md')]
image_sources += [(f'{n:02d}-{row["AssetId"]}-prompt.txt',(ROOT/'Assets_generated'/row['OriginalFile']).with_name('prompt.txt')) for n,row in enumerate(CHRON,1)]
attach(image_path,image_sources)

PHASES=[
 ('Core foundation','Create the MonoGame window, basic movement, grounded jump and gravity.','The existing project became a playable foundation with a separate controller, platform and centralized tuning.','24 controller checks passed. Window and placeholder visuals were observed; early automated key taps were inconclusive.',24),
 ('Platforms and collision','Replace the single ground plane with real solid platforms and gaps.','Axis-separated collision resolves landing, walls and ceilings. Walking off an edge removes support and resumes gravity.','44 checks passed across the retained controller and collision cases. The temporary geometry was a development environment.',44),
 ('Speedster mechanics','Add momentum and a controlled horizontal dash without bypassing solids.','Acceleration, braking, air control, dash expiry, cooldown, air allowance and bounded trails were separated from presentation.','73 checks passed. A deliberate zero-cooldown change failed the expected test, then restored production code passed.',73),
 ('Camera and world expansion','Follow the player through a wider world without changing world-space physics.','A dedicated camera adds smoothing, dead zone and lookahead. World drawing and screen-space HUD use separate coordinate spaces.','102 checks passed across player, collision, speedster, camera and world coverage.',102),
 ('Sentinel-01 patrol','Introduce a simple reflex patrol with a production test that genuinely fails.','The drone reacts to current patrol limits, obstacles and foot support: move, reverse or remain still. It does not chase or learn.','139 checks passed. Setting real DronePatrolSpeed from 150 to 0 failed the complete-cycle movement assertion. Exact source was restored.',139),
 ('Critical evaluation','Audit the existing systems and correct confirmed failures.','A braking reversal could be missed by an endpoint-only contact sweep. MotionPath retains bounded observed movement portions for relative contact checks.','143 checks passed after genuine red-before-fix contact regressions and stronger jump checks. Bounded interpolation limits remain explicit.',143),
 ('Victory, defeat and restart','Finish the game loop around a clear goal and authoritative restart.','GameSession owns Playing, Victory and Defeat. Drone contact or falling defeats the player; relay contact wins. R resets all attempt state.','161 checks passed, including session outcomes, terminal freezing and restart behavior. A deliberate restart failure was separately recorded.',161),
 ('Final level and pacing','Replace the test environment with the authored Blackout District journey.','The default 21,000-pixel world has six sections, 27 solids and seven drones. Real-controller route checks exercise traversal and enemy avoidance.','170 checks passed. Prescribed successful routes are not measurements of first-time human completion time.',170),
 ('Visual overhaul','Replace prototype presentation with a coherent cinematic painterly identity.','Twelve selected production images supply six backgrounds, player, drone, structures, relay, depth and effects. The normal renderer uses shared compiled content.','176 checks passed. Actual native replay reached victory, both defeats and restarts. Earlier image versions and preparation corrections were preserved.',176),
]
def excerpt(path):
    text=path.read_text(encoding='utf-8-sig')
    m=re.search(r'(?im)^##\s*1[.\s]+Goal\s*$',text)
    part=text[m.end():] if m else text
    part=re.split(r'(?m)^##\s',part,maxsplit=1)[0].strip()
    if len(part)>760:
        end=part.rfind('.',0,760)
        part=part[:end+1] if end>100 else part[:740]+' [...]'
    return part
book=Book('Vibe_coding_log.pdf','Coding prompt log')
book.cover('Building Crynxsoft, one phase at a time',
    'A readable record of prompts, commits, verification and corrections.',
    'The pages show clearly labelled original-prompt excerpts and concise outcomes. Every complete, verbatim phase prompt is embedded as a TXT attachment in this PDF and also supplied in Evidence/Original_coding_prompts/. The full prompts have not been replaced by rewritten ones. Use the PDF attachments panel in a reader that supports attachments.',
    hero,'10 phase commits  /  1 review correction  /  178 current passing checks')
c=book.c;y=book.page('The development record at a glance','READ THE STORY; OPEN THE ORIGINALS WHEN NEEDED')
for i,(title,goal,change,result,count) in enumerate(PHASES,1):
    y=draw(c,f'{i:02d}  {title}',40,y,345,12,16,'UI-Bold',NAVY,gap=0)
    draw(c,COMMITS[i-1]['commit'][:7]+f'  /  {count} checks',401,y+16,154,9.5,13,color=MUTED,gap=0)
    y-=18
y=draw(c,'09.1  Presentation review corrections',40,y,350,12,16,'UI-Bold',NAVY,gap=0)
draw(c,'8ffd795  /  178 checks',401,y+16,154,9.5,13,color=MUTED,gap=0)
y-=20
y=draw(c,'10  Final delivery',40,y,350,12,16,'UI-Bold',NAVY,gap=0)
draw(c,FINAL_SOURCE[:7]+' / complete helper',401,y+16,154,9.5,13,color=MUTED,gap=0)
y-=33
y=draw(c,'Tool and model disclosure',40,y,515,15,20,'UI-Bold',NAVY)
y=draw(c,'Tool: Codex desktop. Written plans and user-approved implementation are recorded. Exact historical UI Plan/Act settings were not consistently preserved. Phase 09 records disclose GPT-6.2-astra for an initial audit and GPT-6.1-sol for continuation/concept planning. Current retrieved chat metadata reports gpt-6.1-sol; it is not evidence of every earlier turn configuration.',40,y,515,10.6,15)
draw(c,'Evidence standard: original prompts, real commits and genuine checks. Historical reports retain their original wording. Later records supersede stale milestone status statements.',40,y-8,515,10.3,14.5,color=MUTED)
book.end()
for i,(title,goal,change,result,count) in enumerate(PHASES,1):
    c=book.c;y=book.page(f'{i:02d}  {title}',COMMITS[i-1]['commit'][:7])
    y=draw(c,goal,40,y,515,14,20,'UI-Bold',NAVY,gap=20)
    y=draw(c,'ORIGINAL PROMPT / EXCERPT',40,y,515,8.5,12,'UI-Bold',CYAN,gap=8)
    original=ROOT/f'docs/phase-{i:02}/original-prompt.txt'
    y=draw(c,excerpt(original),40,y,515,10.8,15.2,gap=20)
    y=draw(c,'What changed',40,y,515,16,21,'UI-Bold',NAVY,gap=8)
    y=draw(c,change,40,y,515,11,15.5,gap=18)
    y=draw(c,'Verification and decision',40,y,515,16,21,'UI-Bold',NAVY,gap=8)
    y=draw(c,result,40,y,515,11,15.5,gap=18)
    files=[f for f in COMMITS[i-1]['files'] if not f.startswith(('docs/','.idea/','Documentation/','Assets_generated/')) and f.endswith(('.cs','.csproj','.slnx','.mgcb'))][:6]
    y=draw(c,'Key files',40,y,515,12,16,'UI-Bold',NAVY,gap=6)
    y=draw(c,' / '.join(files) or 'See the attached commit map for the complete file list.',40,y,515,9.5,13,color=MUTED,gap=15)
    draw(c,f'Full original: attachment {i:02d}-phase-{i:02}-original-prompt.txt\nCommit: {COMMITS[i-1]["commit"]}',40,y,515,8.5,12,color=MUTED)
    book.end()
c=book.c;y=book.page('09.1  Correcting the presentation','COMMIT 8ffd795')
y=draw(c,'Two actual review findings were reproduced and fixed.',40,y,515,14,20,'UI-Bold',NAVY,gap=20)
y=draw(c,'Running cycle reversed during braking',40,y,515,17,22,'UI-Bold',NAVY)
y=draw(c,'The old calculation multiplied all accumulated elapsed time by the player\'s current speed. Braking changed the rate applied to earlier progress, so a real fixture went from frame 7 back to frame 6. The controller now accumulates each update\'s frame advance. Cadence slows while phase continues forwards.',40,y,515,11,16,gap=18)
y=draw(c,'Midground coverage ended before the level',40,y,515,17,22,'UI-Bold',NAVY)
y=draw(c,'Independent midground drawing covered a fixed early range. Coverage now follows the viewport through the final relay area. Regression groups check the full camera range and running-phase behavior at 30, 60 and 120 update rates.',40,y,515,11,16,gap=18)
y=draw(c,'Result: clean build, 178 passing checks and a fresh 6,028-input native replay with 19 captures. The fixes preserve gameplay and the original generated artwork.',40,y,515,11,16,gap=18)
image(c,WORK/'verification/native-final/section-6.png',40,82,515,min(240,y-100),cover=True)
book.end()
c=book.c;y=book.page('10  Preparing a real delivery','SOURCE '+FINAL_SOURCE[:7]+' / CANVAS PACKAGE')
y=draw(c,'Scope: package the existing game, verify it and prepare honest assessment evidence.',40,y,515,14,20,'UI-Bold',NAVY,gap=20)
for head,body in [('Windows release','A self-contained win-x64 Release publish was built from isolated committed source. The ZIP was extracted and its actual executable rendered correctly outside Rider, from an unrelated working directory without the SDK environment.'),('Continuous recording','Video.mp4 is 130 seconds of real Game1 screen capture. Scripted inputs cause falling defeat, retry, Sentinel defeat, retry and victory. No teleport, artificial outcome, gameplay cuts or video retiming was used. This is not a human playtest.'),('A correction during delivery','A documentation copy of the recording helper retained a .cs suffix and was accidentally compiled by the game project. The final build caught CS0103. Renaming that evidence copy to .cs.txt corrected the packaging mistake. The genuine failure log is retained.'),('Current verification','Final build: zero warnings and errors. All 178 checks pass. Production gameplay and art remain unchanged. The only code addition is an opt-in checks recording helper; README and evidence records were updated.')]:
    y=draw(c,head,40,y,515,15,20,'UI-Bold',NAVY,gap=7)
    y=draw(c,body,40,y,515,10.8,15.3,gap=17)
draw(c,'Full original request: attachment 10-phase-10-original-prompt.txt. Initial commit 0afee0a contains the README and checks entry point. Commit '+FINAL_SOURCE[:7]+' includes the recording helper. The Canvas package supplies the source and Git history offline. No online repository URL is configured; optional audio was omitted.',40,y,515,9.5,13.5,color=MUTED)
book.end()
c=book.c;y=book.page('A test that really goes red','SENTINEL-01 / PRODUCTION VALUE MUTATION')
y=draw(c,'A stationary drone can stay inside its boundaries and still be broken.',40,y,515,17,24,'UI-Bold',NAVY,gap=20)
for n,head,body in [('01','Original behavior','DronePatrolSpeed = 150f. The complete-cycle test drives the actual production drone and checks observable movement, both reversals and bounded travel.'),('02','Deliberately broken','The real production number was changed to 0f. The genuine result was: FAIL: Complete patrol cycle production defaults: Drone must move away from its starting position. Exit code: 1.'),('03','Restored exactly','The original source bytes were restored. Original and restored SHA256 match: 40F3982EB8C9F69E967C381D51494A42D274B36EF27D91F00925D707E8D3FCD0. Current production speed remains 150f and the complete suite passes.')]:
    y=draw(c,n+'  '+head,40,y,515,17,22,'UI-Bold',CYAN,gap=8)
    y=draw(c,body,40,y,515,11.3,16,gap=22)
draw(c,'These are preserved Phase 05/06 mutation records, not a newly invented Phase 10 failure. Sources: docs/phase-05/verification/patrol-mutation-fail.txt and mutation-restoration.txt. Full original evidence is embedded in this PDF.',40,y-5,515,10.1,14.5,color=MUTED)
book.end()
c=book.c;y=book.page('Judgment, limits and original sources','THE RECORD DOES NOT REPLACE PERSONAL EXPLANATION')
y=draw(c,'Miguel\'s reflection',40,y,515,17,22,'UI-Bold',NAVY)
y=draw(c,'“AI helped me the most on the core features of the game. It made some interpretation mistakes. And it was quite limited on the asset generation. I decided to rebuild the visual aspect of the game from scratch.”',40,y,515,14,21,'UI-Italic',NAVY,gap=22)
y=draw(c,'What remains unverified',40,y,515,16,21,'UI-Bold',NAVY)
y=draw(c,'No measured first-time-player successful-run duration, cross-machine run or normal-vsync/GPU FPS benchmark is claimed. Fourteen distinct player poses, similar run phases, static drone body artwork and repeated structures remain declared limits. The helper is tracked and the source/history is supplied offline. No online repository URL is configured.',40,y,515,11,16,gap=20)
y=draw(c,'Open the full originals',40,y,515,16,21,'UI-Bold',NAVY)
y=draw(c,'Use your PDF reader\'s Attachments panel for the complete original prompts, the review record, commit map, mutation logs and final checks. The same text files are supplied externally under Evidence/Original_coding_prompts/ and Evidence/Original_records/. The pages deliberately use excerpts; a reader that does not support attachments can open those external files.',40,y,515,11,16,gap=18)
draw(c,'This compact reading edition follows the requested 30-page cap. The W14 brief asks for full prompt text; that text is preserved verbatim as attachments rather than printed across hundreds of pages. Attachment display/acceptance should be checked in the reader used for assessment.',40,y,515,10.2,14.5,color=MUTED)
book.end();coding_path=book.save()
coding_sources=[(f'{i:02d}-phase-{i:02d}-original-prompt.txt',ROOT/f'docs/phase-{i:02d}/original-prompt.txt') for i in range(1,10)]
coding_sources += [('10-phase-10-original-prompt.txt',WORK/'original-prompt.txt'),('Commit_map.json',ORIGINALS/'Evidence/commit-map.json'),('Phase09_review_record.md',ROOT/'docs/phase-09-review-fixes/review-correction-report.md'),('Patrol_mutation_failure.txt',ROOT/'docs/phase-05/verification/patrol-mutation-fail.txt'),('Patrol_source_restoration.txt',ROOT/'docs/phase-05/verification/mutation-restoration.txt'),('Final_build.txt',WORK/'verification/final-build.txt'),('Final_checks.txt',WORK/'verification/final-checks.txt'),('Phase10_commit.txt',DEST/'Phase10_commit.txt')]
attach(coding_path,coding_sources)

# Complete retrieved visible message text, compactly typeset in two columns.
chat_cover=Book('_chat_cover.pdf','AI conversation log')
chat_cover.cover('The conversation behind the game',
    'Retrieved user and assistant messages, formatted for reading rather than repeated as appendices.',
    'All 171 retrieved user/assistant messages are represented in chronological order. Upload and form metadata is formatted as readable labels; the attached source JSON preserves exact message payloads. Long original attachments are embedded instead of printed again. Internal reasoning and unrelated chats are excluded. Inaccessible or compacted history is not claimed recovered.',
    WORK/'verification/native-final/startup.png','171 visible messages  /  38 retrieved turns  /  original source files attached')
cover=chat_cover.save()
styles={'body':ParagraphStyle('body',fontName='UI',fontSize=10.2,leading=13.6,spaceAfter=2.2,splitLongWords=True),
        'role':ParagraphStyle('role',fontName='UI-Bold',fontSize=8,leading=10.5,textColor=colors.HexColor(CYAN),spaceBefore=6,spaceAfter=3,keepWithNext=True),
        'turn':ParagraphStyle('turn',fontName='UI-Bold',fontSize=11,leading=14,textColor=colors.HexColor(NAVY),spaceBefore=11,spaceAfter=5,keepWithNext=True),
        'code':ParagraphStyle('code',fontName='Code',fontSize=8.7,leading=11.6,textColor=colors.HexColor(INK),spaceAfter=2,splitLongWords=True)}
def inline(txt):
    txt=escape(clean(txt))
    txt=re.sub(r'\[([^\]]+)\]\(([^)]+)\)',lambda m:'<link href="'+m.group(2).replace('&quot;','%22')+'" color="'+CYAN+'"><u>'+m.group(1)+'</u></link>',txt)
    txt=re.sub(r'\*\*(.+?)\*\*',r'<b>\1</b>',txt)
    txt=re.sub(r'`([^`]+)`',r'<font name="Code" size="8.5">\1</font>',txt)
    return txt
story=[]
def readable_user(content):
    match=re.search(r'<send_user_message_question_reply>\s*(.*?)\s*</send_user_message_question_reply>',content,re.S)
    if match:
        try:
            items=json.loads(match.group(1))
            return '\n\n'.join('Form question: '+x.get('question','')+'\nReply: '+x.get('answer','') for x in items)
        except (ValueError,TypeError):pass
    if '# Files' in content and ('## My request:' in content or '# My request:' in content):
        split=re.split(r'#{1,2} My request:\s*',content,maxsplit=1)
        if len(split)==2:
            labels=re.findall(r'^## (.+)$',split[0],re.M)
            labels=[re.split(r':\s*[A-Za-z]:[/\\]',x,maxsplit=1)[0].strip('"') for x in labels]
            images=[x for x in labels if re.search(r'\.(?:png|jpg|jpeg)$',x,re.I)]
            documents=[x for x in labels if x not in images]
            summary=['Attachment: '+x for x in documents]
            if images:summary.append(str(len(images))+' reference image'+('s' if len(images)>1 else '')+' attached.')
            return '\n'.join(summary)+ ('\n\n'+split[1].strip() if split[1].strip() else '')
    return content
for turn in CHAT['turns']:
    dt=datetime.fromtimestamp(turn['startedAt'],timezone.utc).strftime('%d %b %Y / %H:%M UTC') if turn.get('startedAt') else 'Timestamp unavailable'
    story.append(Paragraph(dt,styles['turn']))
    for item in turn['items']:
        if item['type'] not in {'agentMessage','userMessage'}:continue
        role='USER' if item['type']=='userMessage' else 'ASSISTANT'
        story.append(Paragraph(role,styles['role']))
        content=item.get('text','') if role=='ASSISTANT' else '\n'.join(b.get('text','') for b in item.get('content',[]) if b.get('type')=='text')
        if role=='USER':content=readable_user(content)
        in_code=False
        for line in content.splitlines():
            if line.strip().startswith('```'):
                in_code=not in_code;continue
            if not line.strip():
                story.append(Spacer(1,1.4));continue
            if in_code:story.append(Paragraph(escape(clean(line)),styles['code']))
            else:
                line=re.sub(r'^#{1,6}\s+','',line)
                story.append(Paragraph(inline(line),styles['body']))
story.extend([Paragraph('Later user inputs / transcribed',styles['turn']),Paragraph('USER',styles['role']),
              Paragraph(inline('Miguel Vicente. Please record it yourself.'),styles['body']),
              Paragraph(inline('AI helped me the most on the core features of the game. It made some interpretation mistakes. And it was quite limited on the asset generation. I decided to rebuild the visual aspect of the game from scratch.'),styles['body']),
              Paragraph(inline('Existing repository/shared folder: I dont think so'),styles['body']),
              Paragraph(inline('PDF revision request: Every pdf file you have built is too long and ugly, rebuild them, they all must bee 30 pages max.'),styles['body'])])
def chat_header(c,doc):
    w,h=A4;c.setFont('UI-Bold',8.5);c.setFillColor(colors.HexColor(CYAN));c.drawString(40,h-31,'CRYNXSOFT / ORIGINAL VISIBLE CONVERSATION')
    c.setStrokeColor(colors.HexColor('#CADADF'));c.line(40,h-43,w-40,h-43)
    c.setFont('UI',8);c.setFillColor(colors.HexColor(MUTED));c.drawString(40,23,'MIGUEL VICENTE / W14');c.drawRightString(w-40,23,str(doc.page+1))
body=DEST/'_chat_body.pdf';w,h=A4;gap=20;cw=(w-80-gap)/2
doc=BaseDocTemplate(str(body),pagesize=A4,leftMargin=40,rightMargin=40,topMargin=60,bottomMargin=40)
doc.addPageTemplates(PageTemplate(id='columns',frames=[Frame(40,43,cw,h-103,leftPadding=0,rightPadding=0,topPadding=0,bottomPadding=0),Frame(40+cw+gap,43,cw,h-103,leftPadding=0,rightPadding=0,topPadding=0,bottomPadding=0)],onPage=chat_header))
doc.build(story)
writer=PdfWriter();writer.append(cover);writer.append(body)
writer.add_metadata({'/Title':'Crynxsoft - AI conversation log','/Author':'Miguel Vicente'})
chat_path=DEST/'AI_chat_log.pdf'
with chat_path.open('wb') as f:writer.write(f)
attach(chat_path,[('Production_visible_messages.json',WORK/'production-chat-visible.json')]+coding_sources[:10])

# Three pages of practical presentation notes, not a wall of prose.
book=Book('Presentation_guide.pdf','Five-minute presentation')
c=book.c;y=book.page('Your five-minute route','REHEARSAL NOTES / SPEAK IN YOUR OWN WORDS')
image(c,WORK/'verification/native-final/section-2.png',40,y-180,515,180,cover=True)
y-=204
timeline=[('00:00-01:00','The game','Play about a minute of the slice or the supplied video. State the relay objective, movement, dash, defeat and R restart. The submitted video is a scripted capture of the real game.'),('01:00-02:00','One image story','Show speedster v01, v02 and v03. Explain spacing, foot alignment, running poses and alpha cleanup. Show the selected result at gameplay scale.'),('02:00-03:00','One code story','Open PatrolDrone, Tuning and the complete-cycle test. Explain simple reflex rules, 150 to 0, the actual red result and exact restoration.'),('03:00-04:00','Where AI was wrong','Use the braking-animation review. Explain the cause, the frame 7 to 6 symptom, the accumulating-phase fix and the regression checks.'),('04:00-05:00','Critical reflection','Use your own experience: AI helped the core features; interpretation and asset generation had limits; you chose to rebuild the visual aspect.')]
for time,title,body_text in timeline:
    y=draw(c,time+'  /  '+title,40,y,515,12.1,16,'UI-Bold',NAVY,gap=5)
    y=draw(c,body_text,40,y,515,10.1,14,gap=13)
book.end()
c=book.c;y=book.page('Evidence to have open','DO NOT SPEND THE FIVE MINUTES SEARCHING FOR FILES')
y=draw(c,'Image: speedster v01 → v03',40,y,515,17,22,'UI-Bold',NAVY,gap=10)
for i in range(3):
    image(c,ROOT/f'Assets_generated/Production/speedster/v0{i+1}/original.png',40+i*175,y-112,165,104)
    draw(c,f'v0{i+1}',40+i*175,y-119,165,9,12,color=MUTED,gap=0)
y-=155
y=draw(c,'The story: preserve the white/silver/cyan identity; correct usable cell spacing and feet; ask for clearer running phases; prepare v03. Admit the remaining similar poses. The full prompts and all earlier versions are in the image log.',40,y,515,11,15.5,gap=23)
y=draw(c,'Code: a simple reflex patrol',40,y,515,17,22,'UI-Bold',NAVY)
y=draw(c,'Percepts: patrol limits, blocking solids and local support. Actions: move, reverse or remain still. No player tracking, planning or learning. Show commit 48171e6 and the original Phase 05 prompt.',40,y,515,11,15.5,gap=17)
y=draw(c,'Mutation proof',40,y,515,13,18,'UI-Bold',CYAN)
y=draw(c,'150f → 0f → actual failure → exact restore\nFAIL: Complete patrol cycle production defaults:\nDrone must move away from its starting position',40,y,515,11,16,'Code',NAVY,gap=18)
draw(c,'Files: Entities/PatrolDrone.cs; Core/Tuning.cs; checks/PatrolDroneChecks.cs; docs/phase-05/verification/patrol-mutation-fail.txt; mutation-restoration.txt.',40,y,515,9.5,13.5,color=MUTED)
book.end()
c=book.c;y=book.page('Judgment is the final part of the story','A SPECIFIC EXAMPLE, THEN YOUR OWN REFLECTION')
y=draw(c,'A genuine correction',40,y,515,18,24,'UI-Bold',NAVY)
y=draw(c,'The running animation could reverse while braking because current speed was applied to all elapsed clip time. A production fixture reproduced frame 7 → 6. Accumulating each update\'s frame advance keeps phase moving forwards while cadence slows. Commit 8ffd795 and the review records show the correction.',40,y,515,11.5,17,gap=25)
y=draw(c,'Your supplied reflection',40,y,515,18,24,'UI-Bold',NAVY)
y=draw(c,'“AI helped me the most on the core features of the game. It made some interpretation mistakes. And it was quite limited on the asset generation. I decided to rebuild the visual aspect of the game from scratch.”',40,y,515,15,22,'UI-Italic',NAVY,gap=25)
y=draw(c,'Be precise about what was checked',40,y,515,16,21,'UI-Bold',NAVY)
y=draw(c,'Clean build and 178 automated passes are verified. The 130-second video is scripted. Human new-player pacing, cross-machine behavior and a GPU/FPS benchmark are not verified. Source and Git history are included offline; no online repository URL is configured.',40,y,515,11.3,16,gap=22)
y=draw(c,'Rehearse once with a timer',40,y,515,16,21,'UI-Bold',NAVY)
draw(c,'Keep the game, video, image versions, mutation result and key source files ready. Explain the implementation yourself; do not read this guide word for word. If asked about a result you did not observe, state that plainly.',40,y,515,11.3,16)
book.end();guide_path=book.save()

results=[]
for path in [image_path,coding_path,chat_path,guide_path]:
    r=PdfReader(path)
    if len(r.pages)>30:raise RuntimeError(f'{path.name}: {len(r.pages)} pages exceeds cap')
    results.append({'file':path.name,'pages':len(r.pages),'attachments':len(r.attachments),'sha256':sha(path)})
(DEST/'pdf-build-checks.json').write_text(json.dumps({'documents':results,'drawn_text_regions':CHECKS},indent=2),encoding='utf-8')
print(json.dumps(results,indent=2))
