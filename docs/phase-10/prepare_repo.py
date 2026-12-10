from pathlib import Path
import hashlib, shutil
WORK=Path(__file__).parent
ROOT=Path(r'C:\Users\migue\RiderProjects\Crynxsoft_Solution')
DOC=ROOT/'docs/phase-10'
DOC.mkdir(parents=True,exist_ok=True)
shutil.copy2(WORK/'GameplayDemoRunner.cs',ROOT/'checks/GameplayDemoRunner.cs')
entry=ROOT/'checks/PlayerPhysicsChecks.cs'
text=entry.read_text(encoding='utf-8-sig')
if '--record-demo' not in text:
    text=text.replace('if (args.Length == 2 && args[0] == "--capture-native")',
        'if (args.Length == 2 && args[0] == "--record-demo") { GameplayDemoRunner.Run(args[1]); return; }\nif (args.Length == 2 && args[0] == "--capture-native")',1)
    entry.write_text(text,encoding='utf-8')
readme=ROOT/'README.md'
text=readme.read_text(encoding='utf-8-sig')
first=text.index('```powershell');last=text.index('```',first+3)+3
text=text[:first]+'''```powershell
# Install .NET SDK 11.0.100 and open a terminal in this repository.
dotnet tool restore
dotnet restore .\\Crynxsoft_Solution.slnx
dotnet build .\\Crynxsoft_Solution.slnx -c Release --no-restore
dotnet run --project .\\checks\\Crynxsoft.Checks.csproj -c Release
dotnet run --project .\\Crynxsoft.csproj -c Release --no-build
```
'''+text[last:]
current='''## Phase 10 delivery candidate - current status

Runtime/gameplay source is committed as **8ffd795 (Phase 09.1)**. The user confirmed Phase 09 complete. Phase 10 records and the checks-only recording helper are pending review and commit. Historical milestone sections below retain their original scope; their older uncommitted/acceptance statements are superseded by this current status.

- Release build: self-contained **Windows x64**, with compiled Content, native dependencies, bundled font and notices. Extract the entire ZIP and run `Crynxsoft.exe`; a development SDK is not needed to play.
- Baseline and isolated Release checks: **178 passed**, build **0 warnings/errors**. The checks project is separate from the solution and must be run explicitly.
- W14 delivery: `Vicente_Miguel_W14`, containing the Windows ZIP, **130-second continuous Video.mp4**, three project-wide prompt/chat PDFs, all generated originals and a five-minute presentation guide. Delivery outputs live in the Codex task's outputs folder; source records are in [docs/phase-10](docs/phase-10/implementation-report.md).
- Video is actual normal-speed Game1 rendering with scripted input. It shows falling defeat, retry, Sentinel defeat, retry and victory. It does not certify human playtesting or a first-time player's completion duration.
- No remote is configured. Repository publication, lecturer read access, final commit review and human acceptance remain pending. No remote, push or phase commit was made by the agent.

Starting point: **original game**, developed from the [supplied Phase 01 specification](docs/phase-01/original-prompt.txt) and subsequent logged phase prompts; final level design is in [Documentation/Phase08_Level_Design.md](Documentation/Phase08_Level_Design.md). A separate original game-briefing document/link has not been supplied; the initial specification is linked without inventing one.

Declared omissions and presentation limits: no title menu, save system, remappable controls or audio; fourteen distinct prepared player poses, similar run phases, static drone body with sensor lighting, repeating structures, some combined painted scenery layers and rectangular collision/activation bounds. Sound is optional and intentionally omitted. A normal-vsync/GPU FPS benchmark, cross-machine testing and measured human new-player pacing remain unverified.

Recording-only diagnostic (not a gameplay mode or agent): `dotnet run --project checks -c Release -- --record-demo <capture-records-directory>`. This runs an opt-in fixed-timestep demonstration through the unchanged Game1. Capture the native game window separately; it generates no artificial victory or player teleport. `--capture-native` retains the faster historical screenshot replay.

'''
if '## Phase 10 delivery candidate - current status' not in text:
    text=text.replace('## Development environment and commands',current+'## Development environment and commands',1)
readme.write_text(text,encoding='utf-8')
for name in ['original-prompt.txt','implementation-report.md','production-chat-visible.json','assignment-brief.txt','GameplayDemoRunner.cs','record_game.py','build_submission.py','assemble_delivery.py','prepare_repo.py']:
    shutil.copy2(WORK/name,DOC/(name+'.txt' if name.endswith('.cs') else name))
shutil.copytree(WORK/'verification',DOC/'verification',dirs_exist_ok=True)
shutil.copy2(WORK.parent.parent/'outputs/Crynxsoft-Phase-10-audit-and-plan.md',DOC/'approved-audit-and-plan.md')
(DOC/'approval-and-inputs.txt').write_text('''10 December 2026, Europe/Lisbon. Visible user messages, transcribed from this chat.
Plan approval: I approve.
Academic identification: Miguel Vicente
Recording request: Please record it yourself
Original assignment brief supplied: C:/Users/migue/Downloads/Assignment_final_project-1.pdf
Continuation after stopping computer control: Finish them.
Further continuation: continue your work.
User reflection: AI helped me the most on the core features of the game. It made some interpretation mistakes. And it was quite limited on the asset generation. I decided to rebuild the visual aspect of the game from scratch.
Existing repository/shared-folder reply: I dont think so
No repository-publication, push, access-grant or phase-commit approval is inferred.
''',encoding='utf-8')
(ROOT/'docs/prompts/011-phase-10.md').write_text('''# Phase 10 - final delivery

## Goal
Finish the existing Crynxsoft slice and prepare the W14 deliverables. Original full prompt: ../phase-10/original-prompt.txt.

## Context
Baseline 8ffd795, Phase 09.1. The user approved the audited plan, supplied the original W14 assignment and academic name Miguel Vicente, and explicitly requested the gameplay recording. Full source records and supplied reflection are retained under ../phase-10/.

## Constraints
Preserve gameplay, accepted art, earlier evidence and Git history. Optional audio omitted. No publication or phase commit before review. No fabricated human observations, model settings or history.

## Done
Self-contained Windows x64 publish, isolated build and 178 passing checks. Actual normal-speed continuous 130-second scripted gameplay capture includes defeats/retries/victory. Complete available original prompts, visible conversation and generation history compiled into assessment PDFs. Submission and presentation guide prepared. The only code change is an opt-in checks recording helper; Game1 and gameplay remain unchanged.

## Not now
No new gameplay features, art overhaul, audio expansion or remote publication. Lecturer repository/shared-folder access, commit review, presentation rehearsal and human playtest/new-player pacing remain user-side acceptance actions. See the implementation report for actual final verification and limitations.
''',encoding='utf-8')
print('Prepared Phase 10 repository changes; no staging or commit.')
