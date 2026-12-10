from pathlib import Path
import csv, hashlib, json, re, shutil, subprocess, zipfile
WORK=Path(__file__).parent
print('Starting final delivery validation',flush=True)
ROOT=Path(r'C:\Users\migue\RiderProjects\Crynxsoft_Solution')
OUT=WORK.parent.parent/'outputs'
SUB=OUT/'Vicente_Miguel_W14'
DOC=ROOT/'docs/phase-10'
def sha(p):return hashlib.sha256(p.read_bytes()).hexdigest()
def source_bytes(p):
    data=p.read_bytes()
    return data.replace(b'\r\n',b'\n') if p.suffix.lower() in {'.cs','.mgcb','.spritefont','.json','.txt'} else data
checks=(WORK/'verification/final-checks.txt').read_text(encoding='utf-8-sig')
if len(re.findall(r'^PASS:',checks,re.M))!=178 or re.search(r'^FAIL:',checks,re.M):raise RuntimeError('Unexpected final checks')
build=(WORK/'verification/final-build.txt').read_text(encoding='utf-8-sig')
if '0 Warning(s)' not in build or '0 Error(s)' not in build:raise RuntimeError('Unexpected build')
layout=json.loads((WORK/'verification/document-layout-checks.json').read_text())
if any(r['out_of_page_glyphs'] for r in layout):raise RuntimeError('PDF layout problem')
rows=list(csv.DictReader((SUB/'Assets_generated/Asset_Manifest.csv').open(encoding='utf-8-sig',newline='')))
if len(rows)!=21 or any(sha(SUB/'Assets_generated'/r['OriginalFile']).lower()!=r['SHA256'].lower() for r in rows):raise RuntimeError('Image preservation failed')
tracked_changes=subprocess.check_output(['git','diff','--name-only'],cwd=ROOT,text=True).splitlines()
if set(tracked_changes)!={'README.md','checks/PlayerPhysicsChecks.cs'}:raise RuntimeError('Unexpected tracked source change')
protected=[]
print('Checking source and binary preservation',flush=True)
for folder in ['Animation','Camera','Core','Effects','Entities','Physics','Rendering','UI','World','Content']:
    for p in (ROOT/folder).rglob('*'):
        if p.is_file() and not any(x in {'bin','obj'} for x in p.relative_to(ROOT).parts):
            old=WORK/'isolated-source'/p.relative_to(ROOT)
            if old.exists():
                if source_bytes(p)!=source_bytes(old):raise RuntimeError('Changed game/content file: '+str(p))
                protected.append(str(p.relative_to(ROOT)))
if source_bytes(ROOT/'Game1.cs')!=source_bytes(WORK/'isolated-source/Game1.cs'):raise RuntimeError('Changed Game1')
metadata={'runtime_commit':'8ffd795','phase10_commit':None,'build_warnings':0,'build_errors':0,'passed_checks':178,
          'unchanged_game_content_files_compared':len(protected)+1,'comparison_note':'Git archive uses LF; text CRLF/LF normalized, binary assets compared byte-for-byte','original_images':21,'selected_production_images':12,
          'assets_with_three_versions':['speedster','platforms','rooftops'],'video_seconds':130.0,
          'video_sha256':sha(SUB/'Video.mp4'),'video_kind':'continuous native screen capture, scripted fixed-timestep gameplay',
          'release_archive_sha256':sha(SUB/'Build/Crynxsoft_Windows_x64.zip'),'release_extraction_hashes':'all matched',
          'extracted_release_startup':'passed from unrelated cwd without SDK environment; actual captured PNG verified',
          'video_decode_exit':0,'pdf_layout':layout,'publication':'not performed; no remote configured',
          'human_new_player_timing':'not executed','normal_vsync_gpu_benchmark':'not executed'}
(WORK/'verification/final-verification.json').write_text(json.dumps(metadata,indent=2),encoding='utf-8')
print('Source preservation passed; saving final records',flush=True)
for name in ['record_game.py','build_submission.py','assemble_delivery.py','prepare_repo.py','verify_documents.py','finalize_delivery.py']:
    shutil.copy2(WORK/name,DOC/name)
shutil.copytree(WORK/'verification',DOC/'verification',dirs_exist_ok=True)
shutil.copytree(WORK/'verification',SUB/'Evidence/verification',dirs_exist_ok=True)
for file in SUB.glob('*.pdf'):
    (DOC/'assessment').mkdir(exist_ok=True)
    shutil.copy2(file,DOC/'assessment'/file.name)
shutil.copytree(SUB/'Presentation',DOC/'presentation',dirs_exist_ok=True)
report=(SUB/'Submission_status.md').read_text(encoding='utf-8')
report=report.replace('Extracted-build launch verification is recorded separately when completed.',
    'The executable extracted from the final ZIP also launched and rendered correctly from an unrelated working directory without the SDK environment; its captured image was inspected.')
report=report.replace('PDFs have navigation bookmarks and are checked by extraction and rendered review.',
    'PDFs have navigation bookmarks. All 1,047 pages across the three logs and presentation guide passed glyph-boundary checks, and representative full-resolution pages were rendered and visually inspected. Long original prompts account for most of the page count.')
# Use actual final page count, independent of any previous compilation size.
pages=sum(r['pages'] for r in layout)
report=report.replace('1,047 pages',f'{pages:,} pages')
report=re.sub(r'Phase 10 correction: a documentation copy.*?No production gameplay source was changed\.\n\n','',report,flags=re.S)
report=report.replace('## Remaining user actions / limitations',
    'Phase 10 correction: a documentation copy of GameplayDemoRunner.cs was initially compiled by the game project and caused CS0103 errors. Renaming that evidence copy to GameplayDemoRunner.cs.txt corrected the packaging mistake. The genuine failure log is retained, and the final build/checks pass. No production gameplay source was changed.\n\n## Remaining user actions / limitations')
for p in [SUB/'Submission_status.md',WORK/'implementation-report.md',DOC/'implementation-report.md']:
    p.write_text(report,encoding='utf-8')
(SUB/'Repository.txt').write_text((SUB/'Repository.txt').read_text(encoding='utf-8').split('\nAuthenticated GitHub owner confirmed:')[0].rstrip()+'\n'+
    '\nAuthenticated GitHub owner confirmed: M1kxs. Proposed new repository: M1kxs/Crynxsoft, private. Direct lookup returned 404 on 10 December 2026. This is a proposed destination only, not a published URL. Separate approval is required before creating it or pushing history.\n',encoding='utf-8')
(SUB/'Evidence/Publication_proposal.txt').write_text('''PROPOSED FINAL PUBLICATION STEP - NOT PERFORMED
Owner: M1kxs (confirmed through the connected GitHub account).
Repository name: Crynxsoft.
Visibility: private.
Content: the reviewed existing game history and the Phase 10 delivery/recording records; no generated runtime build/video upload is needed in Git history.
Before pushing: review and commit README.md, the opt-in recording helper, Phase 09.1 follow-up records, docs/phase-10 and docs/prompts/010 and 011. Recheck the diff and source/asset size limits.
After creation/push: verify the actual remote URL, replace Repository.txt, then grant lecturer read access using the actual supplied lecturer account. No lecturer account has been supplied.
The original Phase 10 brief requires approval before creating or publishing a remote. The local delivery is complete and reviewable; no repository creation, commit or push has been inferred from that approval.
''',encoding='utf-8')
# A compact navigation index complements the complete original-text appendices.
from pypdf import PdfReader
print('Building document index',flush=True)
index=[]
for path in SUB.glob('*.pdf'):
    reader=PdfReader(path)
    index.append(f'{path.name}: {len(reader.pages)} pages. Use the PDF outline/bookmarks for sections.')
    if path.name=='Vibe_coding_log.pdf':
        for n,page in enumerate(reader.pages,1):
            text=page.extract_text() or ''
            if re.search(r'Entry (?:0[1-9]|10|11) / Phase',text):
                index.extend(f'  page {n}: {line}' for line in text.splitlines() if re.search(r'Entry (?:0[1-9]|10|11) / Phase',line))
(SUB/'Evidence/Document_index.txt').write_text('\n'.join(index)+'\n',encoding='utf-8')
shutil.copy2(WORK/'verification/final-verification.json',SUB/'Evidence/final-verification.json')
shutil.copy2(SUB/'Submission_status.md',OUT/'Crynxsoft-Phase-10-report.md')
# Check likely secret formats without displaying any matching contents.
patterns=[rb'ghp_[A-Za-z0-9]{30,}',rb'github_pat_[A-Za-z0-9_]{40,}',rb'sk-proj-[A-Za-z0-9_-]{30,}',rb'AKIA[0-9A-Z]{16}']
print('Checking text records and checksums',flush=True)
for p in SUB.rglob('*'):
    if p.is_file() and p.suffix.lower() in {'.txt','.md','.json','.csv','.py','.cs'}:
        data=p.read_bytes()
        if any(re.search(pattern,data) for pattern in patterns):raise RuntimeError('Review required for potential credential in '+str(p.relative_to(SUB)))
manifest=[]
for p in sorted(SUB.rglob('*')):
    if p.is_file() and p.name!='SHA256SUMS.txt':manifest.append(f'{sha(p)}  {p.relative_to(SUB).as_posix()}')
(SUB/'SHA256SUMS.txt').write_text('\n'.join(manifest)+'\n',encoding='utf-8')
archive=OUT/'Vicente_Miguel_W14.zip'
print('Writing submission archive',flush=True)
with zipfile.ZipFile(archive,'w',zipfile.ZIP_STORED) as z:
    for p in sorted(SUB.rglob('*')):
        if p.is_file():z.write(p,Path(SUB.name)/p.relative_to(SUB))
with zipfile.ZipFile(archive) as z:
    if z.testzip():raise RuntimeError('Submission ZIP integrity failure')
(OUT/'Vicente_Miguel_W14.zip.sha256').write_text(sha(archive)+'  '+archive.name+'\n',encoding='utf-8')
print(json.dumps({'submission_archive':str(archive),'bytes':archive.stat().st_size,'sha256':sha(archive),'files':len(manifest)+1,'pdf_pages':pages,'checks':178,'source_files_preserved':len(protected)+1},indent=2))
