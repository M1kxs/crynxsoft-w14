from pathlib import Path
import csv, hashlib, io, json, os, re, shutil, subprocess, sys, zipfile

WORK=Path(__file__).parent
ROOT=Path(os.environ.get('CRYNXSOFT_ROOT',r'C:\Users\migue\RiderProjects\Crynxsoft_Solution'))
OUT=WORK.parent.parent/'outputs/Canvas_Final_Delivery'
STAGE=OUT/'Vicente_Miguel_W14'
NEW=WORK/'revised-pdfs'
BASE=WORK/'revised-submission/Vicente_Miguel_W14'
VERIFY=WORK/'canvas-verification';VERIFY.mkdir(exist_ok=True)
PUBLISH=WORK/'canvas-publish/Crynxsoft_Windows_x64'
CLONE=WORK/'canvas-clean-clone'
def sha(path):return hashlib.sha256(path.read_bytes()).hexdigest()
def copy(src,dst):dst.parent.mkdir(parents=True,exist_ok=True);shutil.copy2(src,dst)
def git(*args,cwd=ROOT):return subprocess.check_output(['git',*args],cwd=cwd,text=True,encoding='utf-8').strip()

if sys.argv[1]=='prepare':
    # Guard the original user prompt bytes against Git's text normalization.
    attrs=ROOT/'.gitattributes';text=attrs.read_text(encoding='utf-8-sig') if attrs.exists() else ''
    if '**/original-prompt.txt -text' not in text:
        attrs.write_text(text.rstrip()+'\n\n# Original attached prompts are byte-preserved evidence.\n**/original-prompt.txt -text\n',encoding='utf-8')
    readme=ROOT/'README.md';text=readme.read_text(encoding='utf-8-sig')
    start=text.index('## Phase 10 delivery candidate - current status')
    end=text.index('Starting point:',start)
    current='''## Final Canvas delivery

The accepted Blackout District gameplay and artwork are preserved. Phase 10 started with the user's commit `0afee0a`; `148dc25` adds the required recording helper to the tracked source. The reviewed PDF redesign is recorded in `cf51734`.

- The final Canvas upload is one clean `Vicente_Miguel_W14.zip`: playable Windows build and 130-second video, image log, coding log, and five-minute presentation guide. The additional chat log, original generated assets and source evidence are included.
- PDF page counts: image **24**, coding **15**, chat **23**, presentation guide **3**. Full image prompts are printed; complete long coding prompts are attached verbatim and supplied separately.
- The package includes an offline Git bundle and source files for inspection. No online repository URL is configured. Canvas upload and the in-class presentation remain user actions.
- Source checks passed **178 cases** with **0 warnings/errors** before final packaging. The exact final commit, clean-clone/publish results and artifact hashes are recorded in the external `FINAL_DELIVERY.json`, generated after the final revision is made.
- The video is continuous native Game1 capture with scripted input. It shows both defeats, retries and victory; it is not evidence of human playtime. Optional sound is omitted.

Historical milestone sections below keep their original wording. Current final delivery status supersedes their older pending/commit statements. See [the final verification record](Documentation/Phase10_Final_Verification.md).

'''
    text=text[:start]+current+text[end:]
    text=text.replace('The eventual suit is white','The suit is white')
    readme.write_text(text,encoding='utf-8')
    doc=ROOT/'Documentation/Phase10_Final_Verification.md'
    doc.write_text('''# Crynxsoft final delivery verification

## Goal
Prepare the four requested W14 deliverables for Canvas: playable vertical slice with backup video, image prompt log, coding prompt log and a five-minute in-class presentation.

## Context
Miguel Vicente. The existing original game, MonoGame DesktopGL 3.8.6.1 and .NET 11 target are preserved. Original Phase 10 commit: 0afee0a. The recording helper is now tracked in 148dc25. Compact PDF revision: cf51734.

## Constraints
No new gameplay or art scope. Every current reading PDF remains below 30 pages. Preserve full original prompts, genuine failure evidence, every generated original and actual commits. No remote creation, push, external release, Canvas submission or access grant is performed.

## Done before packaging
Working-source regression: all 178 cases passed. Earlier isolated source build and Windows publish passed with zero warnings/errors. The accepted production code and content remain unchanged. Actual 130-second native video shows falling defeat, retry, Sentinel defeat, retry and victory; its complete decode passed. Historical patrol speed mutation genuinely failed, with exact source restoration. Current DronePatrolSpeed remains 150f.

All 21 original images and 12 selections are preserved. Three assets have v01/v02/v03. PDF reading editions contain 24, 15, 23 and 3 pages, with rendered/page-boundary and attachment-byte checks. The current visible chat and original attachments are supplied without hidden reasoning or invented history.

## Final package verification record
The exact final revision cannot be embedded in the commit that creates it. Read FINAL_DELIVERY.json and the verification text files shipped inside the Canvas package for the actual Git bundle HEAD, clean-clone build/check results, final publish, extracted executable smoke check, video metadata and archive hashes. Those final checks are run after this source revision is recorded; this document does not pre-claim their outcomes.

## Known limits
The recording is scripted. Human first-time-player completion duration, physical-keyboard acceptance, cross-machine behavior and normal-vsync/GPU FPS are not certified by the automated checks. Presentation limits and optional omitted sound are declared in README. The final presentation is delivered live by the user; its timed guide is included.

An offline complete Git repository is supplied. The original full brief also asks for a repository link: no online URL is configured, so online publication remains a separate user-authorized step. The archive is prepared for the user to upload through Canvas; no submission receipt is claimed.

## Not now
No gameplay expansion, level redesign, new art, audio integration, tag or publication.
''',encoding='utf-8')
    (ROOT/'docs/prompts/013-final-canvas-delivery.md').write_text('''# Final Canvas delivery

## Goal
Get all W14 deliverables ready for the user's final Canvas delivery.

## Context
Exact user messages: "Okay get eveything ready for the final delivery for me please."; "In the Canvas Platform"; "I have to deliver this". The supplied screenshot lists the playable slice/video, image log, coding log and five-minute presentation.

## Constraints
Use the reviewed compact PDFs and existing game. Keep complete original prompts and honest tests/commits. Preserve the 30-page cap. No Canvas submission or repository publication is inferred.

## Done
The approved recording helper was included in source commit 148dc25 so clean source builds contain every referenced class. The accepted PDF redesign is committed as cf51734. Final packaging will include the reviewed runtime, 130-second actual scripted video, source/Git history, original assets and a five-minute presentation guide. Exact final bundle revision and post-commit verification are recorded in FINAL_DELIVERY.json outside the commit itself.

## Not now
No new gameplay, art, sound, online publication or automatic Canvas submission.
''',encoding='utf-8')
    # Update current reading copies, without rewriting historical Git objects.
    for folder in [ROOT/'docs/phase-09/assessment',ROOT/'docs/phase-10/assessment']:
        for name in ['Image_log.pdf','Vibe_coding_log.pdf','AI_chat_log.pdf']:copy(NEW/name,folder/name)
    copy(NEW/'Presentation_guide.pdf',ROOT/'docs/phase-10/presentation/Presentation_guide.pdf')
    for name in ['redesign_pdfs.py','canvas_delivery.py']:
        copy(WORK/name,ROOT/'docs/phase-10/pdf-redesign'/name)
    for name in ['pdf-build-checks.json','layout-checks.json','Phase10_commit.txt']:
        copy(NEW/name,ROOT/'docs/phase-10/pdf-redesign'/name)
    for name in ['Build','Repository','Presentation','Evidence/Original_coding_prompts','Evidence/Verification','Source_reference']:
        (STAGE/name).mkdir(parents=True,exist_ok=True)
    print('Prepared reviewed final source records and the clean Canvas directory.')
    sys.exit(0)

assert sys.argv[1]=='package'
head=git('rev-parse','HEAD')
clone_head=git('rev-parse','HEAD',cwd=CLONE)
assert head==clone_head,'Final bundle checkout differs from the reviewed source'
assert not git('status','--porcelain'), 'Main source has uncommitted changes'
assert not git('status','--porcelain',cwd=CLONE), 'Clean clone was modified'
(STAGE/'Build').mkdir(parents=True,exist_ok=True)
(STAGE/'Repository').mkdir(parents=True,exist_ok=True)
(STAGE/'Evidence').mkdir(parents=True,exist_ok=True)
checks=(VERIFY/'checks.txt').read_text(encoding='utf-8-sig')
assert len(re.findall(r'^PASS:',checks,re.M))==178 and not re.search(r'^FAIL:',checks,re.M)
build=(VERIFY/'build.txt').read_text(encoding='utf-8-sig')
assert '0 Warning(s)' in build and '0 Error(s)' in build
publish=(VERIFY/'publish.txt').read_text(encoding='utf-8-sig')
assert (PUBLISH/'Crynxsoft.exe').exists()
for p in ['README.txt','THIRD_PARTY_NOTICES.txt']:
    copy(WORK/'release/Crynxsoft_Windows_x64'/p,PUBLISH/p)
shutil.copytree(WORK/'release/Crynxsoft_Windows_x64/Licenses',PUBLISH/'Licenses',dirs_exist_ok=True)
runtime_readme=(PUBLISH/'README.txt').read_text(encoding='utf-8')
runtime_readme=re.sub(r'Game runtime source:.*?\n','Runtime gameplay source: 8ffd795 (the final source revision adds the recording helper and evidence/docs; gameplay is unchanged).\n',runtime_readme)
(PUBLISH/'README.txt').write_text(runtime_readme,encoding='utf-8')
game_zip=STAGE/'Build/Crynxsoft_Windows_x64.zip'
with zipfile.ZipFile(game_zip,'w',zipfile.ZIP_STORED) as z:
    for p in sorted(PUBLISH.rglob('*')):
        if p.is_file() and p.suffix.lower()!='.pdb':z.write(p,Path(PUBLISH.name)/p.relative_to(PUBLISH))
with zipfile.ZipFile(game_zip) as z:
    assert z.testzip() is None
    extracted=WORK/'canvas-extracted-runtime'
    for i in z.infolist():assert (extracted/i.filename).resolve().is_relative_to(extracted.resolve())
    z.extractall(extracted)
    for i in z.infolist():assert sha(extracted/i.filename)==hashlib.sha256(z.read(i)).hexdigest()
print('Fresh final Windows build ZIP created and extracted; ready for standalone smoke verification.',flush=True)
# The caller has already smoke-tested this exact publish directory; record provenance after that check.
assert (VERIFY/'runtime-smoke-ok.txt').exists(),'Standalone runtime smoke must be checked before assembly'
copy(WORK/'Video.mp4',STAGE/'Video.mp4')
shutil.copytree(ROOT/'Assets_generated',STAGE/'Assets_generated',dirs_exist_ok=True)
for name in ['Image_log.pdf','Vibe_coding_log.pdf','AI_chat_log.pdf']:copy(NEW/name,STAGE/name)
copy(NEW/'Presentation_guide.pdf',STAGE/'Presentation/Presentation_guide.pdf')
copy(BASE/'Presentation/Presentation_guide.md',STAGE/'Presentation/Presentation_guide.md')
for n in range(1,11):copy(ROOT/f'docs/phase-{n:02}/original-prompt.txt',STAGE/f'Evidence/Original_coding_prompts/{n:02}-phase-{n:02}-original-prompt.txt')
for name in ['012-pdf-reading-editions.md','013-final-canvas-delivery.md']:
    if (ROOT/'docs/prompts'/name).exists():copy(ROOT/'docs/prompts'/name,STAGE/'Evidence/Original_coding_prompts'/name)
copy(WORK/'production-chat-visible.json',STAGE/'Evidence/production-chat-visible.json')
copy(BASE/'Evidence/commit-map.json',STAGE/'Evidence/commit-map.json')
copy(BASE/'Evidence/user-reflection-original.txt',STAGE/'Presentation/User_reflection_original.txt')
copy(BASE/'Evidence/PDF_reading_editions.md',STAGE/'Evidence/PDF_reading_editions.md')
stale_block=STAGE/'Evidence/Verification/clean-clone-build-blocked.txt'
if stale_block.exists():stale_block.unlink()
for src in VERIFY.glob('*.txt'):copy(src,STAGE/'Evidence/Verification'/src.name)
for src in [ROOT/'docs/phase-05/verification/patrol-mutation-fail.txt',ROOT/'docs/phase-05/verification/mutation-restoration.txt',WORK/'verification/recording/demo-provenance.txt',WORK/'verification/recording/demo-timeline.txt']:
    copy(src,STAGE/'Evidence/Verification'/src.name)
copy(NEW/'layout-checks.json',STAGE/'Evidence/Verification/pdf-layout-checks.json')
copy(ROOT/'Documentation/Phase10_Final_Verification.md',STAGE/'Evidence/Verification/Source_verification_record.md')
# Source files can be opened immediately during the live presentation; full runnable history is bundled.
for folder in ['Animation','Camera','Core','Effects','Entities','Physics','Rendering','UI','World','checks']:
    for src in (ROOT/folder).rglob('*.cs'):
        if not any(x in {'bin','obj'} for x in src.relative_to(ROOT).parts):copy(src,STAGE/'Source_reference'/src.relative_to(ROOT))
for name in ['Game1.cs','Program.cs','AGENTS.md']:copy(ROOT/name,STAGE/'Source_reference'/name)
(STAGE/'Source_reference/README.txt').write_text('This is a convenient reference copy of the actual C# source and tests for explanation. It is not a second standalone project. The complete buildable project and genuine Git history are in Repository/Crynxsoft.bundle. Clone that bundle to build; use the prebuilt Windows ZIP to play without an SDK.\n',encoding='utf-8')
rows=list(csv.DictReader((STAGE/'Assets_generated/Asset_Manifest.csv').open(encoding='utf-8-sig',newline='')))
assert len(rows)==21 and all(sha(STAGE/'Assets_generated'/r['OriginalFile']).lower()==r['SHA256'].lower() for r in rows)
pdfs=[]
pdf_checks={r['file']:r for r in json.loads((NEW/'layout-checks.json').read_text(encoding='utf-8-sig'))}
for p in STAGE.rglob('*.pdf'):
    assert p.name in pdf_checks, f'No rendered-layout verification record for {p.name}'
    checked=pdf_checks[p.name];assert checked['pages']<=30 and checked['all_pages_rendered'] and checked['out_of_page_glyphs']==0
    pdfs.append({'file':p.relative_to(STAGE).as_posix(),'pages':checked['pages'],'sha256':sha(p),'embedded_original_files':checked['attachments']})
probe=json.loads((VERIFY/'video-metadata.json').read_text(encoding='utf-8-sig'))
duration=float(probe['format']['duration']);assert duration>=120
assert (VERIFY/'video-full-decode.txt').read_text(encoding='utf-8-sig').strip()=='exit 0'
bundle=STAGE/'Repository/Crynxsoft.bundle';assert bundle.exists()
(STAGE/'Repository.txt').write_text(f'''CRYNXSOFT - SOURCE REPOSITORY
Final delivered Git revision: {head}
Offline repository: Repository/Crynxsoft.bundle

This file is a genuine complete Git bundle, including the original chronological commits and final source. It can be inspected without access to a private GitHub account.
To obtain the full runnable source:
  git clone Repository/Crynxsoft.bundle Crynxsoft
  cd Crynxsoft
  dotnet tool restore
  dotnet build Crynxsoft_Solution.slnx -c Release
  dotnet run --project checks -c Release

Source prerequisites: .NET SDK 11.0.100 and normal package restore access. The packaged Windows game does not need the SDK.
Source_reference/ also contains the actual production code and tests for quick inspection during the presentation.

Online repository URL: not configured. No remote repository was created or pushed. The full original assignment also requests a repository link; this offline bundle provides history/source access but is not claimed to be an online URL. Publish and supply an actual URL if the lecturer requires that form of link.

README.md inside this bundle contains the current source and verification summary. Use README_FIRST.txt for Canvas upload instructions and Evidence/Verification/Source_verification_record.md for delivery limitations and check provenance.
''',encoding='utf-8')
(STAGE/'README_FIRST.txt').write_text('''CRYNXSOFT - MIGUEL VICENTE - W14 FINAL CANVAS DELIVERY

THE FOUR DELIVERABLES IN THE PROVIDED BRIEF
1. PLAYABLE VERTICAL SLICE
   Extract Build/Crynxsoft_Windows_x64.zip and run Crynxsoft.exe from the extracted game folder.
   Keep Content/ and every DLL with it. Windows x64, OpenGL graphics driver; no separately installed .NET SDK is needed to play.
   Video.mp4 is the 2-minute-10-second continuous backup recording. It shows real falling defeat, retry, Sentinel defeat, retry and victory.
   The recording uses scripted inputs through the real game and is not a human playtest.

2. IMAGE PROMPT LOG
   Image_log.pdf - 24 pages. All 21 complete image prompts, original results, selection decisions, refinements and actual usage.

3. VIBE CODING PROMPT LOG
   Vibe_coding_log.pdf - 15 pages. Actual phases, commits, verification, genuine mutation failure and corrections.
   Complete long original prompts are embedded as TXT attachments and supplied in Evidence/Original_coding_prompts/.
   The page text clearly identifies prompt excerpts. Use a reader with an Attachments panel, or open the external originals.

4. FINAL PRESENTATION - FIVE MINUTES IN CLASS
   Presentation/Presentation_guide.pdf - 3 pages. A timed run of show, image/code evidence cues, actual correction and your reflection.
   Use the game/video during the first minute. The presentation itself is delivered live by you; the guide is preparation for that talk.

SUPPORTING RECORDS REQUESTED BY THE FULL BRIEF
AI_chat_log.pdf - 23 pages; retrieved visible conversation and exact original-source attachments.
Assets_generated/ - every original AI image, including earlier/refined/unused versions.
Repository/ and Repository.txt - the complete offline Git history and source. No online repository URL is configured.
Source_reference/ - production code/tests to open during questions.
Evidence/ - full original prompts, real check results and provenance. FINAL_DELIVERY.json records the exact source and artifact hashes.

CONTROLS / OBJECTIVE
A/D or Left/Right moves; Space jumps; either Shift dashes; R restarts; Escape exits. Release jump/dash/restart keys before pressing again.
Reach the emergency relay. Drone contact or falling ends the attempt. F2 reduces effects; F3/F4/F5 are optional debug overlays.

CANVAS
Upload the single Vicente_Miguel_W14.zip from Canvas_Final_Delivery to the assignment. Check that Canvas confirms your file and submission.
No Canvas upload or submission has been performed by the coding agent. Keep this folder as your offline backup for class.

KNOWN LIMITS
Optional sound is omitted. Human new-player pacing, cross-machine runs and a normal-vsync/GPU FPS benchmark are not claimed.
The full brief requests a repository link: no web URL has been published; the source/history is supplied offline and that distinction is explicit in Repository.txt.
''',encoding='utf-8')
manifest={'student':'Miguel Vicente','submission_folder':'Vicente_Miguel_W14','destination':'Canvas LMS - user upload',
          'final_git_commit':head,'source_helper_commit':'148dc253e6900758eac70c58df45c98b833159be',
          'recorded_source_build':{'warnings':0,'errors':0},'production_checks_passed':178,
          'fresh_clean_clone_build':{'sdk':'11.0.100-rc.3.26522.148','status':'passed','warnings':0,'errors':0},
          'fresh_clean_clone_checks':{'passed':178,'failed':0},
          'fresh_self_contained_publish':'win-x64 Release; previously verified publish copied unchanged from 8ffd795 runtime commit',
          'runtime_smoke':'actual standalone executable rendered with SDK environment removed',
          'video_seconds':duration,'video_sha256':sha(STAGE/'Video.mp4'),'video_kind':'continuous actual screen capture with scripted production inputs',
          'pdf_page_limit':30,'pdfs':pdfs,'original_image_count':21,'selected_source_images':12,
          'git_bundle_sha256':sha(bundle),'build_zip_sha256':sha(game_zip),'online_repository_url':None,
          'canvas_submitted':False,'presentation':'five-minute live talk; guide prepared',
          'unverified':['stable-release .NET 11 SDK verification (the clean-clone checks used RC3)','human first-time successful-run duration','physical-keyboard acceptance','cross-machine runtime','normal-vsync GPU FPS'],
          'remaining_external_requirement':'Online repository URL if the full brief requires a web link rather than the supplied offline Git repository'}
(STAGE/'FINAL_DELIVERY.json').write_text(json.dumps(manifest,indent=2),encoding='utf-8')
sums=[f'{sha(p)}  {p.relative_to(STAGE).as_posix()}' for p in sorted(STAGE.rglob('*')) if p.is_file() and p.name!='SHA256SUMS.txt']
(STAGE/'SHA256SUMS.txt').write_text('\n'.join(sums)+'\n',encoding='utf-8')
archive=OUT/'Vicente_Miguel_W14.zip'
with zipfile.ZipFile(archive,'w',zipfile.ZIP_STORED) as z:
    for p in sorted(STAGE.rglob('*')):
        if p.is_file():z.write(p,Path(STAGE.name)/p.relative_to(STAGE))
with zipfile.ZipFile(archive) as z:
    assert z.testzip() is None
    for line in sums:
        expected,path=line.split('  ',1)
        assert hashlib.sha256(z.read('Vicente_Miguel_W14/'+path)).hexdigest()==expected,path
(OUT/'Vicente_Miguel_W14.zip.sha256').write_text(sha(archive)+'  '+archive.name+'\n',encoding='utf-8')
(OUT/'UPLOAD_TO_CANVAS.txt').write_text('Upload this file: Vicente_Miguel_W14.zip\n\nIt contains the four main deliverables, backup video, all original assets, compact logs, complete source/Git history and supporting evidence. See README_FIRST.txt inside.\n\nThe full brief also requests a repository link. No online URL has been created; the genuine offline repository is supplied.\n',encoding='utf-8')
print(json.dumps({'archive':str(archive),'bytes':archive.stat().st_size,'sha256':sha(archive),'commit':head,'files':len(sums)+1,'pdfs':pdfs},indent=2))
