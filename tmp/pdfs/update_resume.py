"""Add the ongoing Unity project, preserving the original PDF's typography."""

from copy import copy
from io import BytesIO
from pathlib import Path
import re

import pdfplumber
from pypdf import PdfReader, PdfWriter, PageObject, Transformation
from pypdf.generic import ContentStream, NameObject
from reportlab.pdfbase import pdfmetrics
from reportlab.pdfbase.ttfonts import TTFont
from reportlab.pdfgen import canvas


ROOT = Path(__file__).resolve().parents[2]
SOURCE = Path(r"C:\Users\TR\Downloads\RESUME_CBK.pdf")
OUTPUT = ROOT / "output" / "pdf" / "RESUME_CBK_Updated.pdf"
WIDTH, HEIGHT = 612, 792

TITLE = "RoadWeaponGame - 3D Mobile Vehicle Combat Game"
BULLETS = [
    "Developing a 3D mobile vehicle combat game using Unity and C#.",
    "Implemented touch-based driving, traffic spawning, collision damage, and vehicle health systems.",
    "Built automatic turret targeting with predictive aiming for moving targets.",
    "Used object pooling for enemies and projectiles and ScriptableObjects for configurable weapon and vehicle data.",
    "Currently under development; planned release on the App Store and Google Play.",
]

pdfmetrics.registerFont(TTFont("ResumeCalibri", r"C:\Windows\Fonts\calibri.ttf"))
pdfmetrics.registerFont(TTFont("ResumeCalibriBold", r"C:\Windows\Fonts\calibrib.ttf"))


def page_from_operations(source_page, operations, reader):
    # Keep original vector text and fonts; remove obsolete structure-tree markers.
    page = copy(source_page)
    stream = ContentStream(None, reader)
    stream.operations = [
        (args, op) for args, op in operations
        if op not in (b"BDC", b"BMC", b"EMC")
    ]
    assert sum(op == b"q" for _, op in stream.operations) == sum(
        op == b"Q" for _, op in stream.operations
    )
    page[NameObject("/Contents")] = stream
    page.pop(NameObject("/StructParents"), None)
    return page


def overlay(draw):
    buffer = BytesIO()
    c = canvas.Canvas(buffer, pagesize=(WIDTH, HEIGHT))
    draw(c)
    c.save()
    buffer.seek(0)
    return PdfReader(buffer).pages[0]


def draw_new_project(c):
    # Exact original title, body, and list baseline positions and font sizes.
    c.setFont("ResumeCalibri", 10)
    c.drawString(54.025, 194.55, TITLE)
    baseline = 194.55
    for bullet in BULLETS:
        baseline -= 13.25
        assert pdfmetrics.stringWidth(bullet, "ResumeCalibri", 10) < 487.7
        c.drawString(63.025, baseline, "\u25aa")
        c.drawString(72.025, baseline, bullet)


def draw_continuation_heading(c):
    heading = "PROJECTS (CONTINUED)"
    c.setFont("ResumeCalibriBold", 11)
    c.drawString(54.025, 727.47, heading)
    c.rect(54.025, 725.47,
           pdfmetrics.stringWidth(heading, "ResumeCalibriBold", 11), 0.75,
           stroke=0, fill=1)
    c.rect(52.525, 722.72, 507.2, 0.75, stroke=0, fill=1)


reader = PdfReader(SOURCE)
operations = reader.pages[0].get_contents().operations
split = next(
    i for i, (args, op) in enumerate(operations)
    if op == b"BDC" and len(args) > 1
    and hasattr(args[1], "get") and args[1].get("/MCID") == 156
)

# Keep page one through the original PROJECTS heading and add the new entry.
first = page_from_operations(reader.pages[0], operations[:split], reader)
first.merge_page(overlay(draw_new_project))

# Move the two existing projects as intact PDF text, preserving every glyph.
old_projects = page_from_operations(reader.pages[0], operations[split:], reader)
second = PageObject.create_blank_page(width=WIDTH, height=HEIGHT)
second.merge_page(overlay(draw_continuation_heading))
second.merge_transformed_page(old_projects, Transformation().translate(0, 514.89))
remaining = page_from_operations(
    reader.pages[1], reader.pages[1].get_contents().operations, reader
)
second.merge_transformed_page(remaining, Transformation().translate(0, -171.0))

writer = PdfWriter()
writer.add_page(first)
writer.add_page(second)
writer.add_metadata({
    "/Title": "Celil Baturalp Kapan - Resume",
    "/Author": "Celil Baturalp Kapan",
    "/Subject": "Resume including RoadWeaponGame, an ongoing Unity mobile game project",
})
OUTPUT.parent.mkdir(parents=True, exist_ok=True)
with OUTPUT.open("wb") as stream:
    writer.write(stream)

# Verify preservation, reading order, new wording, page dimensions, and margins.
updated = PdfReader(OUTPUT)
assert len(updated.pages) == 2
normalize = lambda text: re.sub(r"\s+", " ", text).strip()
original_one = normalize(reader.pages[0].extract_text())
original_two = normalize(reader.pages[1].extract_text())
updated_one = normalize(updated.pages[0].extract_text())
updated_two = normalize(updated.pages[1].extract_text())
prefix, existing_projects = original_one.split("2D Mobile Game", 1)
assert updated_one.startswith(prefix.strip())
assert "2D Mobile Game" not in updated_one
assert normalize("2D Mobile Game" + existing_projects) in updated_two
assert original_two in updated_two
assert updated_two.index("2D Blast Game") < updated_two.index("ACTIVITIES")
for item in [TITLE, *BULLETS]:
    assert item in updated_one, item
assert "RoadWeaponGame" not in original_one

with pdfplumber.open(OUTPUT) as document:
    for number, page in enumerate(document.pages, 1):
        visible = [c for c in page.chars if c["text"].strip()]
        assert page.width == WIDTH and page.height == HEIGHT
        assert min(c["x0"] for c in visible) >= 50
        assert max(c["x1"] for c in visible) <= 561
        assert min(c["top"] for c in visible) >= 50
        assert max(c["bottom"] for c in visible) <= 735
        print(f"Page {number}: {len(visible)} visible characters, "
              f"content bottom {max(c['bottom'] for c in visible):.2f} pt")

print(f"Verified two-page PDF with all original text preserved: {OUTPUT}")
