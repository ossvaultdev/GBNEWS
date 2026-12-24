"""Writes the PDF guides from their Markdown sources: python build.py (needs: pip install reportlab pillow).

It reads only the Markdown used here: headings, paragraphs, lists, tables, code blocks, images and captions.
"""
import re
from pathlib import Path
from xml.sax.saxutils import escape

from PIL import Image as Picture
from reportlab.lib import colors
from reportlab.lib.enums import TA_CENTER
from reportlab.lib.pagesizes import A4
from reportlab.lib.styles import ParagraphStyle
from reportlab.lib.units import mm
from reportlab.pdfbase.pdfmetrics import stringWidth
from reportlab.platypus import (BaseDocTemplate, Frame, Image, KeepTogether, ListFlowable, ListItem, PageBreak,
                                PageTemplate, Paragraph, Preformatted, Spacer, Table, TableStyle)
from reportlab.platypus.tableofcontents import TableOfContents

HERE = Path(__file__).parent
GUIDES = {"UserGuide.md": "UserGuide.pdf", "Guide.md": "MCPSoftMaker_Guide_EN.pdf"}
RED, DARK, GREY, LINE = (colors.HexColor(c) for c in ("#8C2525", "#202222", "#5B5F5D", "#D0D2D1"))
WIDTH = A4[0] - 40 * mm

TEXT = ParagraphStyle("text", fontName="Helvetica", fontSize=10, leading=14, textColor=DARK, spaceAfter=6)
CELL = ParagraphStyle("cell", TEXT, fontSize=8.5, leading=11, spaceAfter=0)
HEAD = ParagraphStyle("head", CELL, fontName="Helvetica-Bold", textColor=colors.white)
CAPTION = ParagraphStyle("caption", TEXT, fontSize=8.5, leading=11, textColor=GREY, alignment=TA_CENTER, spaceAfter=10)
CODE = ParagraphStyle("code", fontName="Courier", fontSize=8, leading=11, backColor=colors.HexColor("#F1F1F1"),
                      borderPadding=6, leftIndent=6, rightIndent=6, spaceBefore=6, spaceAfter=12)
TITLE = ParagraphStyle("h1", TEXT, fontName="Helvetica-Bold", fontSize=24, leading=30, textColor=RED, spaceAfter=10)
H2 = ParagraphStyle("h2", TITLE, fontSize=16, leading=20, spaceBefore=16, spaceAfter=8, keepWithNext=1)
H3 = ParagraphStyle("h3", H2, fontSize=12, leading=16, textColor=DARK, spaceBefore=10, spaceAfter=5)


class Guide(BaseDocTemplate):
    """Numbers the pages, and gives the headings to the table of contents and to the bookmarks."""

    def __init__(self, path, title):
        super().__init__(str(path), pagesize=A4, title=title, author="OSS Vault Dev", leftMargin=20 * mm, rightMargin=20 * mm,
                         topMargin=20 * mm, bottomMargin=18 * mm)
        frame = Frame(20 * mm, 18 * mm, WIDTH, A4[1] - 38 * mm, id="page", leftPadding=0, rightPadding=0)
        self.addPageTemplates(PageTemplate(frames=frame, onPage=self.number))
        self.guide = title

    def number(self, canvas, _):
        canvas.setFont("Helvetica", 8)
        canvas.setFillColor(GREY)
        canvas.drawString(20 * mm, 10 * mm, self.guide)
        canvas.drawRightString(A4[0] - 20 * mm, 10 * mm, f"Page {canvas.getPageNumber()}")

    def afterFlowable(self, flowable):
        if getattr(flowable, "style", None) not in (H2, H3):
            return
        level, text = (0 if flowable.style is H2 else 1), flowable.getPlainText()
        key = f"h{self.seq.nextf('heading')}"
        self.canv.bookmarkPage(key)
        self.canv.addOutlineEntry(text, key, level, closed=True)
        if level == 0:
            self.notify("TOCEntry", (0, text, self.page, key))


def rich(text):
    """Bold, code and links. A link to another file keeps only its text."""
    parts = re.split(r"(`[^`]+`)", text)
    for i, part in enumerate(parts):
        if part.startswith("`") and len(part) > 2:
            parts[i] = f'<font name="Courier">{escape(part[1:-1])}</font>'
            continue
        part = re.sub(r"\*\*(.+?)\*\*", r"<b>\1</b>", escape(part))
        part = re.sub(r"\[([^\]]+)\]\((https?://[^)]+)\)", r'<link href="\2" color="#1F5FA0">\1</link>', part)
        part = re.sub(r"\[([^\]]+)\]\([^)]+\)", r"<b>\1</b>", part)
        parts[i] = re.sub(r'(?<!")(https?://[\w./-]+\w)(?!")', r'<link href="\1" color="#1F5FA0">\1</link>', part)
    return "".join(parts)


def table(lines):
    rows = [[c.strip() for c in re.split(r"(?<!\\)\|", line.strip().strip("|"))] for line in lines if not re.match(r"^\|[ |:-]+\|$", line)]
    # Wide enough for its longest word, then in proportion to its text.
    plain = lambda c: re.sub(r"[*`]", "", c)
    columns = list(zip(*rows))
    least = [max(max((stringWidth(w, "Courier" if "`" in c else "Helvetica-Bold", 8.5) for w in plain(c).split()), default=0) for c in col) + 14 for col in columns]
    want = [max(stringWidth(plain(c), "Helvetica-Bold", 8.5) for c in col) + 14 for col in columns]
    least = [min(a, WIDTH / len(columns) * 1.6) for a in least]
    free = WIDTH - sum(least)
    more = [max(w - a, 0) ** 0.7 for w, a in zip(want, least)]
    widths = [a + max(free, 0) * m / (sum(more) or 1) for a, m in zip(least, more)] if sum(want) > WIDTH else want
    scale = min(1, WIDTH / sum(widths))
    data = [[Paragraph(rich(c), HEAD if i == 0 else CELL) for c in row] for i, row in enumerate(rows)]
    return Table(data, [w * scale for w in widths], repeatRows=1, hAlign="LEFT", spaceBefore=4, spaceAfter=12, style=TableStyle([
        ("BACKGROUND", (0, 0), (-1, 0), colors.HexColor("#3F4E49")), ("GRID", (0, 0), (-1, -1), 0.5, LINE), ("VALIGN", (0, 0), (-1, -1), "TOP"),
        ("ROWBACKGROUNDS", (0, 1), (-1, -1), [colors.white, colors.HexColor("#F7F7F7")]),
        ("TOPPADDING", (0, 0), (-1, -1), 4), ("BOTTOMPADDING", (0, 0), (-1, -1), 4)]))


def read(source):
    lines, story, i = source.read_text(encoding="utf-8").splitlines(), [], 0

    def block(test):
        nonlocal i
        start = i
        while i < len(lines) and test(lines[i]):
            i += 1
        return lines[start:i]

    while i < len(lines):
        line = lines[i]
        if not line.strip():
            i += 1
        elif line.startswith("#"):
            level = len(line) - len(line.lstrip("#"))
            story.append(Paragraph(rich(line.lstrip("# ")), {1: TITLE, 2: H2}.get(level, H3)))
            i += 1
        elif line.startswith("```"):
            i += 1
            story.append(Preformatted("\n".join(block(lambda l: not l.startswith("```"))), CODE))
            i += 1
        elif line.startswith("|"):
            story.append(table(block(lambda l: l.startswith("|"))))
        elif match := re.match(r"!\[[^\]]*\]\(([^)]+)\)", line):
            path = source.parent / match[1]
            width, height = Picture.open(path).size
            parts, i = [Spacer(1, 4), Image(str(path), WIDTH, WIDTH * height / width), Spacer(1, 4)], i + 1
            while i < len(lines) and not lines[i].strip():
                i += 1
            if i < len(lines) and re.match(r"^\*[^*].*\*$", lines[i]):
                parts.append(Paragraph(rich(lines[i].strip("*")), CAPTION))
                i += 1
            # A heading stays with its image.
            while getattr(story[-1], "style", None) in (H2, H3):
                parts.insert(0, story.pop())
            story.append(KeepTogether(parts))
        elif re.match(r"^(- |\d+\. )", line):
            numbered = line[0] != "-"
            items = block(lambda l: re.match(r"^(- |\d+\. )", l))
            story.append(ListFlowable([ListItem(Paragraph(rich(re.sub(r"^(- |\d+\. )", "", t)), ParagraphStyle("item", TEXT, spaceAfter=3))) for t in items],
                                      bulletType="1" if numbered else "bullet", start=None if numbered else "circle", bulletFontSize=9 if numbered else 5,
                                      bulletOffsetY=0 if numbered else -3, leftIndent=18, bulletColor=RED, spaceAfter=8))
        else:
            story.append(Paragraph(rich(" ".join(block(lambda l: l.strip() and not re.match(r"^(#|\||- |\d+\. |```|!\[)", l)))), TEXT))
            if story[-1].getPlainText().endswith(":"):
                story[-1].style = ParagraphStyle("before", TEXT, keepWithNext=1)
    return story


def build(source, target):
    story = read(source)
    contents = TableOfContents(levelStyles=[ParagraphStyle("toc", TEXT, spaceAfter=2, leading=15)], dotsMinLevel=0)
    # The contents follow the introduction.
    first = next(i for i, part in enumerate(story) if getattr(part, "style", None) is H2)
    head = ParagraphStyle("contents", H2)
    story[first:first] = [PageBreak(), Paragraph("Contents", head), contents, PageBreak()]
    Guide(target, story[0].getPlainText()).multiBuild(story)
    print(target.name)


for name, pdf in GUIDES.items():
    build(HERE / name, HERE / pdf)
