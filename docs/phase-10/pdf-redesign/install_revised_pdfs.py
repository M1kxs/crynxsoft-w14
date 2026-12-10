from pathlib import Path
import csv, hashlib, json, re, shutil, zipfile
from pypdf import PdfReader
WORK=Path(__file__).parent
ROOT=Path(r'C:\Users\migue\RiderProjects\Crynxsoft_Solution')
OUT=WORK.parent.parent/'outputs'
NEW=WORK/'revised-pdfs'
BASE=WORK/'submission-extraction-check/Vicente_Miguel_W14'
STAGE=WORK/'revised-submission/Vicente_Miguel_W14'
BACKUP=WORK/'previous-pdf-reading-editions';BACKUP.mkdir(exist_ok=True)
names=['Image_log.pdf','Vibe_coding_log.pdf','AI_chat_log.pdf','Presentation_guide.pdf']
layout=json.loads((NEW/'layout-checks.json').read_text(encoding='utf-8'))
assert len(layout)==4 and all(x['pages']<=30 and x['out_of_page_glyphs']==0 for x in layout)
def sha(path):return hashlib.sha256(path.read_bytes()).hexdigest()
def put(src,dst):
    dst.parent.mkdir(parents=True,exist_ok=True)
    if dst.exists() and sha(dst)!=sha(src):
        old=BACKUP/(sha(dst)+'.pdf')
        if dst.suffix.lower()=='.pdf' and not old.exists():shutil.copy2(dst,old)
    shutil.copy2(src,dst)
shutil.copytree(BASE,STAGE,dirs_exist_ok=True)
for name in names:put(NEW/name,STAGE/('Presentation/'+name if name=='Presentation_guide.pdf' else name))
sources=STAGE/'Evidence/Original_coding_prompts';sources.mkdir(parents=True,exist_ok=True)
for n in range(1,10):shutil.copy2(ROOT/f'docs/phase-{n:02}/original-prompt.txt',sources/f'{n:02}-phase-{n:02}-original-prompt.txt')
shutil.copy2(WORK/'original-prompt.txt',sources/'10-phase-10-original-prompt.txt')
records=STAGE/'Evidence/Original_records';records.mkdir(exist_ok=True)
for n in range(1,10):
    folder=ROOT/f'docs/phase-{n:02}'
    for path in folder.glob('*'):
        if path.is_file() and path.suffix.lower() in {'.txt','.md'} and path.name!='original-prompt.txt':
            target=records/f'phase-{n:02}'/path.name;target.parent.mkdir(exist_ok=True);shutil.copy2(path,target)
for path in [ROOT/'docs/phase-09-review-fixes/review-correction-report.md',ROOT/'docs/prompts/010-phase-09-review.md',ROOT/'docs/phase-05/verification/patrol-mutation-fail.txt',ROOT/'docs/phase-05/verification/mutation-restoration.txt',ROOT/'docs/phase-09-review-fixes/review-supplied.png']:
    if path.exists():shutil.copy2(path,records/path.name)
for src in [WORK/'production-chat-visible.json',NEW/'pdf-build-checks.json',NEW/'layout-checks.json',WORK/'redesign_pdfs.py',WORK/'check_revised_pdfs.py',WORK/'install_revised_pdfs.py']:
    shutil.copy2(src,STAGE/'Evidence'/src.name)
shutil.copy2(NEW/'Phase10_commit.txt',records/'Phase10_commit.txt')
page_counts={x['file']:x['pages'] for x in layout}
note='''# Revised PDF reading editions

Rebuilt 10 December 2026 at the user's request. Every delivered PDF is capped at 30 pages.

- Image_log.pdf: 24 pages. All 21 complete image prompts are printed with the original images, decisions, refinement comparisons and game usage.
- Vibe_coding_log.pdf: 15 pages. The pages use clearly labelled verbatim excerpts and concise outcomes. Every complete original phase prompt is embedded as a TXT attachment and supplied in Evidence/Original_coding_prompts/. The full originals are not replaced by summaries.
- AI_chat_log.pdf: 23 pages. All 171 retrieved visible user/assistant messages are represented chronologically. Upload/form metadata is formatted as readable labels; the attached source JSON preserves exact source payloads. Complete long development attachments are embedded instead of printed again. Inaccessible/compacted platform history is not claimed recovered.
- Presentation/Presentation_guide.pdf: 3 pages. A timed run of show, evidence cues and the user's reflection.

Open the PDF reader's Attachments panel to access the complete source texts. If that viewer does not expose attachments, use the matching external Evidence files. Original full texts and attachment bytes were verified.

The W14 brief asks for complete prompt text. The short coding/chat reading editions preserve that text in embedded attachments and external originals rather than printing hundreds of pages. Verify attachment access and acceptance with the assessment reader. This format follows the user's later explicit page limit.

Previous large reading editions remain archived outside the submission and in the original Git history. They are not included as extra PDF appendices in this revised package. Gameplay, the tested Windows build, video and original generated assets were not changed.
'''
(STAGE/'Evidence/PDF_reading_editions.md').write_text(note,encoding='utf-8')
report=(STAGE/'Submission_status.md').read_text(encoding='utf-8')
report=re.sub(r'All [\d,]+ pages across the three logs and presentation guide passed glyph-boundary checks, and representative full-resolution pages were rendered and visually inspected\. Long original prompts account for most of the page count\.',
    'The revised reading editions contain 24, 15, 23 and 3 pages respectively, each below the 30-page cap. Every page was rendered and checked for page-boundary clipping. Full image prompts remain visible. Long coding prompts and original message payloads are preserved as verified PDF attachments and external originals.',report)
report+='\n\n## PDF redesign requested by the user\n\nThe previous long formats were replaced with the compact editions described in Evidence/PDF_reading_editions.md. Each delivered PDF is below 30 pages. Complete original prompts remain preserved; coding pages explicitly label excerpts.\n'
report+='\nCurrent repository HEAD is the user-created Phase 10 commit 0afee0a. It contains README.md and the checks entry-point change. The referenced checks/GameplayDemoRunner.cs and evidence remain untracked and must be included in a reviewed commit before publication. The delivered gameplay runtime is unchanged from 8ffd795.\n'
(STAGE/'Submission_status.md').write_text(report,encoding='utf-8')
verification=json.loads((STAGE/'Evidence/final-verification.json').read_text(encoding='utf-8'))
verification.update({'pdf_layout':layout,'pdf_page_limit':30,'pdf_reading_edition_revision':'2026-12-10','pdf_original_prompt_storage':'verbatim embedded TXT attachments plus external Evidence originals; image prompts printed in full'})
verification['phase10_commit']='0afee0af4a43198ca9aa42b63b77874dae23a870'
verification['untracked_delivery_records']='recording helper, Phase 09.1 follow-up and Phase 10 evidence still require inclusion before publication'
for target in [STAGE/'Evidence/final-verification.json',STAGE/'Evidence/verification/final-verification.json']:
    target.write_text(json.dumps(verification,indent=2),encoding='utf-8')
for name in ['document-layout-checks.json','pdf-checks.json']:
    target=STAGE/'Evidence/verification'/name
    if target.exists():shutil.copy2(target,records/('before-redesign-'+name))
    target.write_text(json.dumps(layout,indent=2),encoding='utf-8')
index=['Current PDF reading editions:']
for item in layout:
    index.append(f'{item["file"]}: {item["pages"]} pages; {item["attachments"]} embedded original-source attachments.')
index+=['','Coding pages: 1 cover; 2 chronology/model disclosure; 3-11 phases 01-09; 12 Phase 09.1 correction; 13 delivery; 14 genuine mutation; 15 reflection/source access.','Image pages: 1 introduction; 2-22 all full image prompts; 23 three refinement comparisons; 24 actual game usage.','Complete long original prompts are in the PDF attachments panel and Evidence/Original_coding_prompts/.']
(STAGE/'Evidence/Document_index.txt').write_text('\n'.join(index)+'\n',encoding='utf-8')
# Replace each active delivery copy, without removing or renaming user folders.
updated=[]
for path in list(OUT.rglob('*.pdf')):
    if path.name in names:put(NEW/path.name,path);updated.append(str(path))
for name in names:put(NEW/name,OUT/name)
active=OUT/'Miguel_Vicente_W14'
for name in names:put(NEW/name,active/('Presentation/'+name if name=='Presentation_guide.pdf' else name))
for name in ['Original_coding_prompts','Original_records']:
    shutil.copytree(STAGE/'Evidence'/name,active/'Evidence'/name,dirs_exist_ok=True)
for name in ['PDF_reading_editions.md','Document_index.txt','final-verification.json','layout-checks.json','pdf-build-checks.json']:
    shutil.copy2(STAGE/'Evidence'/name,active/'Evidence'/name)
shutil.copy2(STAGE/'Submission_status.md',active/'Submission_status.md')
shutil.copy2(STAGE/'Submission_status.md',OUT/'Crynxsoft-Phase-10-report.md')
# Update current repository reading copies too; earlier Git objects/archives remain intact.
for folder in [ROOT/'docs/phase-09/assessment',ROOT/'docs/phase-10/assessment']:
    for name in names[:3]:put(NEW/name,folder/name)
    (folder/'READING_EDITION_NOTICE.md').write_text('These are current project-wide compact reading editions, rebuilt at the user\'s explicit request on 10 December 2026. Historical original PDFs remain in Git and the previous phase archive. Full source text files are unchanged. See docs/phase-10/pdf-redesign/PDF_reading_editions.md for source access.\n',encoding='utf-8')
put(NEW/'Presentation_guide.pdf',ROOT/'docs/phase-10/presentation/Presentation_guide.pdf')
doc=ROOT/'docs/phase-10/pdf-redesign';doc.mkdir(exist_ok=True)
for src in [WORK/'redesign_pdfs.py',WORK/'check_revised_pdfs.py',WORK/'install_revised_pdfs.py',NEW/'pdf-build-checks.json',NEW/'layout-checks.json',STAGE/'Evidence/PDF_reading_editions.md']:
    shutil.copy2(src,doc/src.name)
shutil.copy2(STAGE/'Submission_status.md',ROOT/'docs/phase-10/implementation-report.md')
def write_sums(folder):
    entries=[f'{sha(p)}  {p.relative_to(folder).as_posix()}' for p in sorted(folder.rglob('*')) if p.is_file() and p.name!='SHA256SUMS.txt']
    (folder/'SHA256SUMS.txt').write_text('\n'.join(entries)+'\n',encoding='utf-8')
write_sums(STAGE)
for sums in sorted(active.rglob('SHA256SUMS.txt'),key=lambda p:len(p.parts),reverse=True):write_sums(sums.parent)
write_sums(active)
for path in STAGE.rglob('*.pdf'):
    if len(PdfReader(path).pages)>30:raise RuntimeError('Page cap violated: '+str(path))
archive=OUT/'Vicente_Miguel_W14.zip'
with zipfile.ZipFile(archive,'w',zipfile.ZIP_STORED) as z:
    for path in sorted(STAGE.rglob('*')):
        if path.is_file():z.write(path,Path(STAGE.name)/path.relative_to(STAGE))
with zipfile.ZipFile(archive) as z:
    assert z.testzip() is None
    for path in STAGE.rglob('*.pdf'):
        assert z.read(str(Path(STAGE.name)/path.relative_to(STAGE)).replace('\\','/'))==path.read_bytes()
(OUT/'Vicente_Miguel_W14.zip.sha256').write_text(sha(archive)+'  '+archive.name+'\n',encoding='utf-8')
check={'page_limit':30,'documents':page_counts,'active_copies_replaced':len(updated),'archive':str(archive),'archive_sha256':sha(archive),'archive_bytes':archive.stat().st_size}
(NEW/'installed-checks.json').write_text(json.dumps(check,indent=2),encoding='utf-8')
print(json.dumps(check,indent=2))
