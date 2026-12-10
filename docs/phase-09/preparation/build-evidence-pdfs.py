from pathlib import Path
from html import escape
import csv
import hashlib
import json
import io
import re

from PIL import Image as PILImage
from reportlab.pdfgen import canvas
from reportlab.platypus import SimpleDocTemplate, Paragraph, Spacer, PageBreak, Image, KeepTogether
from reportlab.lib.styles import getSampleStyleSheet, ParagraphStyle
from reportlab.lib import colors
from reportlab.lib.enums import TA_LEFT
from reportlab.pdfbase import pdfmetrics
from reportlab.pdfbase.ttfonts import TTFont
from pypdf import PdfReader

ROOT = Path(r'C:\Users\migue\RiderProjects\Crynxsoft_Solution')
WORK = Path(__file__).parent
OUT = Path(r'C:\Users\migue\Documents\Codex\2026-12-03\files-pasted-by-the-user-crynxsoft\outputs')
PDFS = ROOT / 'docs' / 'phase-09' / 'assessment'
PDFS.mkdir(parents=True, exist_ok=True)
pdfmetrics.registerFont(TTFont('Barlow', str(ROOT / 'Content/Fonts/Barlow-Regular.ttf')))
styles = getSampleStyleSheet()
styles.add(ParagraphStyle(name='CoverTitle9', fontName='Barlow', fontSize=30, leading=36,
                          textColor=colors.HexColor('#142238'), spaceAfter=20))
styles.add(ParagraphStyle(name='Heading9', fontName='Barlow', fontSize=17, leading=22,
                          textColor=colors.HexColor('#142238'), spaceBefore=12, spaceAfter=9))
styles.add(ParagraphStyle(name='Body9', fontName='Barlow', fontSize=10, leading=14,
                          textColor=colors.HexColor('#243549'), spaceAfter=6))
styles.add(ParagraphStyle(name='Small9', fontName='Barlow', fontSize=8.5, leading=11.5,
                          textColor=colors.HexColor('#52667C'), spaceAfter=5))


def text(value, style='Body9'):
    return Paragraph(escape(value).replace('\n', '<br/>'), styles[style])


def add_source(story, path, title):
    story.append(text(title, 'Heading9'))
    story.append(text(f'Source {path.relative_to(ROOT)}. SHA256 {hashlib.sha256(path.read_bytes()).hexdigest()}', 'Small9'))
    for line in path.read_text(encoding='utf-8-sig').splitlines():
        if not line.strip():
            story.append(Spacer(1, 4))
        else:
            story.append(text(line))


def figure(path, max_width=495, max_height=255):
    with PILImage.open(path) as image:
        width, height = image.size
        preview = image.convert('RGBA')
        preview.thumbnail((1100, 800), PILImage.Resampling.LANCZOS)
        matte = PILImage.new('RGBA', preview.size, (8, 15, 33, 255))
        matte.alpha_composite(preview)
        encoded = io.BytesIO()
        matte.convert('RGB').save(encoded, format='JPEG', quality=92)
        encoded.seek(0)
    scale = min(max_width / width, max_height / height)
    return Image(encoded, width=width * scale, height=height * scale)


def footer(canvas, doc):
    canvas.setStrokeColor(colors.HexColor('#43D2E8'))
    canvas.line(48, 41, 547, 41)
    canvas.setFont('Barlow', 8)
    canvas.setFillColor(colors.HexColor('#52667C'))
    canvas.drawString(48, 27, 'CRYNXSOFT / PHASE 09 / 10 DECEMBER 2026')
    canvas.drawRightString(547, 27, str(doc.page))


def create(name, title, description, body):
    story = [text('CRYNXSOFT', 'Small9'), Spacer(1, 24), text(title, 'CoverTitle9'), text(description),
             text('Evidence prepared 10 December 2026, Europe/Lisbon. Generation and implementation began 9 December. Original source files and images remain in the repository. '
                  'This PDF contains available genuine records for Phase09.', 'Small9'), PageBreak()]
    story.extend(body)
    path = PDFS / name
    SimpleDocTemplate(str(path), pagesize=(595.276, 841.89), rightMargin=48, leftMargin=48,
                      topMargin=48, bottomMargin=54, title=title, author='Crynxsoft development records').build(
                          story, onFirstPage=footer, onLaterPages=footer)
    (OUT / name).write_bytes(path.read_bytes())
    return path


manifest = list(csv.DictReader((ROOT / 'Assets_generated/Asset_Manifest.csv').open(encoding='utf-8-sig', newline='')))
image_story = [text('Actual generation and usage', 'Heading9'),
               text('21 generated outputs are preserved. Three are visual-development concepts. Eighteen are production '
                    'outputs, including six refinement calls across three assets. Twelve selected production source images '
                    'appear in the game. Crops, atlas cells and repeated instances are accounted for as derivatives.'),
               text('The tool is image_gen.imagegen. Image model, seed and quality settings were not disclosed. '
                    'Reference paths and transparency requests are recorded in the source metadata. Earlier versions '
                    'are retained with their actual evaluations. User approval followed the three initial concepts.'), PageBreak()]
for row in manifest:
    source = ROOT / 'Assets_generated' / row['OriginalFile']
    prompt = source.with_name('prompt.txt')
    image_story.extend([text(f"{row['AssetId']} / {row['AssetName']} / {row['Version']}", 'Heading9'),
                        figure(source), Spacer(1, 10), text(row['Decision']),
                        text(f"Original {row['OriginalFile']}. SHA256 {row['SHA256']}", 'Small9'),
                        text(f"Actual game usage {row['InGameUsage']}. Prepared file {row['PreparedFile'] or 'None'}.", 'Small9')])
    metadata = source.with_name('tool-metadata.json')
    if metadata.exists():
        meta = json.loads(metadata.read_text(encoding='utf-8-sig'))
        image_story.append(text(f"Tool {meta['tool']}. Model {meta['model']}. Transparency {meta['transparent_background']}. "
                                f"References {', '.join(meta['references']) or 'None'}.", 'Small9'))
    image_story.append(text('Complete actual submitted prompt', 'Heading9'))
    image_story.append(text(prompt.read_text(encoding='utf-8-sig').strip()))
    image_story.append(PageBreak())
image_story.append(text('Complete evaluation and selection log', 'Heading9'))
selection = (ROOT / 'Assets_generated/Image_Generation_Log.md').read_text(encoding='utf-8-sig')
selection = re.sub(r'Complete actual submitted prompt\s+```text.*?```',
                   'The complete prompt is reproduced with its corresponding image above.', selection, flags=re.S)
for line in selection.splitlines():
    if line.strip(): image_story.append(text(line))
image_pdf = create('Image_log.pdf', 'Image generation evidence',
                   'Original concepts, production outputs, complete prompts, genuine refinement histories and actual game usage.', image_story)

coding_story = []
for filename, heading in [('original-prompt.txt', 'Original complete Phase09 coding prompt'),
                           ('approval.txt', 'User approval'), ('visual-overhaul-plan.md', 'Approved implementation proposal'),
                           ('implementation-report.md', 'Actual implementation and verification')]:
    add_source(coding_story, ROOT / 'docs/phase-09' / filename, heading)
    coding_story.append(PageBreak())
for filename in ['baseline-build.txt', 'baseline-history.txt', 'final-build.txt', 'final-checks.txt',
                 'native-final/native-render-review.txt', 'texture-memory.txt']:
    add_source(coding_story, ROOT / 'docs/phase-09/verification' / filename, filename)
    coding_story.append(PageBreak())
for filename in ['startup.png', 'section-2.png', 'section-4.png', 'section-6.png', 'victory.png',
                 'defeat-dronecontact.png', 'defeat-fallenoutofworld.png']:
    coding_story.extend([text('Actual native Game1 rendering / ' + filename, 'Heading9'),
                         figure(ROOT / 'docs/phase-09/verification/native-final' / filename, max_height=360),
                         text('Captured from deterministic production input replay. The recorded inputs and actual renderer are preserved.', 'Small9'),
                         PageBreak()])
coding_pdf = create('Vibe_coding_log.pdf', 'Coding and verification evidence',
                    'The complete supplied coding prompt, approved plan, actual implementation report, build/test results and native captures.', coding_story)

chat_story = [text('Available Phase09 conversation extracts', 'Heading9'),
              text('This record contains available exact short messages and clearly identified milestone summaries. '
                   'It is not a full export of the multi-phase chat or hidden model reasoning. The complete supplied '
                   'development prompt is preserved separately and reproduced in Vibe_coding_log.pdf.'),
              text('User, preceding milestone'), text('Phase 08 is complete'),
              text('Assistant, preceding milestone'), text('Phase 08 is user-confirmed complete. Ready for the Phase 09 prompt.'),
              text('User, Phase09 request supplied'),
              text('The user attached the Phase09 Professional Visual Overhaul prompt and two mood-reference images. '
                   'The original prompt is preserved byte-for-byte in docs/phase-09/original-prompt.txt.'),
              text('User, exact continuation message'), text('Continue your work'),
              text('Assistant, summarized planning milestone'),
              text('Audited the repository, verified the baseline build and170 checks, generated three concepts and '
                   'presented the concrete artistic direction and implementation scope. Concepts and complete prompts were preserved.'),
              text('Assistant, exact approval request'),
              text('Do you approve this artistic direction and implementation scope? Sections 10 and 68 of your Phase 09 brief require this approval before extensive production work.'),
              text('User, exact approval message'), text('I approve.'),
              text('Assistant, summarized implementation milestone'),
              text('Implemented shared content loading, six section backgrounds, character/structure/drone/relay artwork, '
                   'animation, parallax, atmosphere, lighting and interface. Preserved three genuine refinement histories. '
                   'Corrected a platform preparation defect found in native screenshots. Final checks and evidence are recorded in the implementation report.'),
              text('Record limitations', 'Heading9'),
              text('Exact timestamps for individual chat messages were not supplied in the available transcript. '
                   'The record date identifies this evidence preparation. Generation-model metadata remains undisclosed. '
                   'No additional approval, human playtest, historical commit or player feedback is inferred.')]
chat_pdf = create('AI_chat_log.pdf', 'Conversation evidence',
                  'Available user approvals, Phase09 planning context and identified milestone summaries.', chat_story)

results = []
for path in [image_pdf, coding_pdf, chat_pdf]:
    reader = PdfReader(str(path))
    content = '\n'.join(page.extract_text() or '' for page in reader.pages)
    if len(content) < 1000:
        raise RuntimeError(f'Unexpectedly empty PDF {path.name}')
    if path.name == 'Image_log.pdf' and content.count('Complete actual submitted prompt') != 21:
        raise RuntimeError('Image log is missing a complete prompt entry')
    if path.name == 'Vibe_coding_log.pdf' and '71. Not now' not in content:
        raise RuntimeError('Original coding prompt tail missing')
    results.append({'name': path.name, 'pages': len(reader.pages), 'extracted_characters': len(content),
                    'sha256': hashlib.sha256(path.read_bytes()).hexdigest()})
(WORK / 'verification/pdf-checks.json').write_text(json.dumps(results, indent=2))
print(json.dumps(results, indent=2))
