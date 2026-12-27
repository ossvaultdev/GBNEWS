"""Writes the PDF guides of every language from their Markdown sources: python build.py [en fr ...]

It needs Microsoft Edge, Chrome or Chromium, which draws every writing, and: pip install pypdf pillow
It reads only the Markdown used here: headings, paragraphs, lists, tables, code blocks, images and captions.
"""
import os
import re
import shutil
import subprocess
import sys
import tempfile
from concurrent.futures import ThreadPoolExecutor
from html import escape, unescape
from pathlib import Path

from PIL import Image
from pypdf import PdfReader

HERE = Path(__file__).parent
CONTENTS = {"en": "Contents", "fr": "Sommaire", "de": "Inhalt", "it": "Indice", "es": "Índice", "pt": "Índice", "zh": "目录", "ja": "目次",
            "ar": "المحتويات", "ru": "Содержание", "hi": "विषय-सूची"}
FONTS = {"zh": '"Microsoft YaHei", "Noto Sans CJK SC"', "ja": '"Yu Gothic", "Noto Sans CJK JP"', "ar": '"Segoe UI", Tahoma, "Noto Sans Arabic"', "hi": '"Nirmala UI", "Noto Sans Devanagari"'}
STYLE = """
@page { size: A4; margin: 20mm 20mm 18mm; @bottom-left { content: "%(title)s"; font: 8pt %(font)s; color: #5B5F5D }
        @bottom-right { content: counter(page); font: 8pt %(font)s; color: #5B5F5D } }
* { box-sizing: border-box }
body { margin: 0; font: 10pt/1.4 %(font)s; color: #202222; -webkit-print-color-adjust: exact }
h1 { font-size: 24pt; line-height: 1.25; color: #8C2525; margin: 0 0 10pt }
h2 { font-size: 16pt; line-height: 1.25; color: #8C2525; margin: 16pt 0 8pt }
h3 { font-size: 12pt; margin: 10pt 0 5pt }
h2, h3, .before { break-after: avoid }
p { margin: 0 0 6pt; orphans: 2; widows: 2 }
ul, ol { margin: 0 0 8pt; padding-inline-start: 18pt }
li { margin-bottom: 3pt } li::marker { color: #8C2525 }
a { color: #1F5FA0; text-decoration: none }
code { font-family: Consolas, "DejaVu Sans Mono", monospace; font-size: 0.93em; overflow-wrap: anywhere; unicode-bidi: isolate; direction: ltr }
pre { font: 8pt/1.4 Consolas, "DejaVu Sans Mono", monospace; background: #F1F1F1; padding: 6pt; margin: 6pt 0 12pt; white-space: pre-wrap;
      overflow-wrap: anywhere; direction: ltr; text-align: left; break-inside: avoid }
table { border-collapse: collapse; margin: 4pt 0 12pt; font-size: 8.5pt; line-height: 1.3 }
th, td { border: 0.5pt solid #D0D2D1; padding: 4pt 6pt; text-align: start; vertical-align: top }
th { background: #3F4E49; color: white } tr { break-inside: avoid } tr:nth-child(even) td { background: #F7F7F7 }
figure { margin: 4pt 0 10pt; break-inside: avoid; text-align: center } img { width: 100%% }
figcaption { font-size: 8.5pt; color: #5B5F5D; margin-top: 3pt }
nav { break-before: page; break-after: page } nav a { display: flex; color: inherit; margin-bottom: 3pt }
nav i { flex: 1; border-bottom: 1px dotted #A0A4A2; margin: 0 5pt 3pt }
blockquote { margin: 0 0 8pt; color: #5B5F5D; font-size: 9pt }
"""


def browser():
    folders = [os.environ.get(name, "") for name in ("ProgramFiles(x86)", "ProgramFiles", "LOCALAPPDATA")]
    windows = [Path(folder, *path) for folder in folders if folder
               for path in (("Microsoft", "Edge", "Application", "msedge.exe"), ("Google", "Chrome", "Application", "chrome.exe"))]
    mac = [Path("/Applications/Google Chrome.app/Contents/MacOS/Google Chrome"), Path("/Applications/Microsoft Edge.app/Contents/MacOS/Microsoft Edge")]
    found = next((str(p) for p in windows + mac if p.exists()), None)
    return found or next((p for p in map(shutil.which, ("microsoft-edge", "google-chrome", "chromium", "chromium-browser")) if p), None) \
        or sys.exit("Microsoft Edge, Chrome or Chromium was not found.")


def rich(text):
    """Bold, code, line breaks and links. A link to another file keeps only its text."""
    parts = re.split(r"(`[^`]+`)", text)
    for i, part in enumerate(parts):
        if part.startswith("`") and len(part) > 2:
            parts[i] = f"<code>{escape(part[1:-1]).replace("\\|", "|")}</code>"
            continue
        part = escape(part, quote=False).replace("&lt;br&gt;", "<br>").replace("\\|", "|")
        part = re.sub(r"\*\*(.+?)\*\*", r"<b>\1</b>", part)
        part = re.sub(r"\[([^\]]+)\]\((https?://[^)]+)\)", r'<a href="\2">\1</a>', part)
        part = re.sub(r"\[([^\]]+)\]\([^)]+\)", r"<b>\1</b>", part)
        parts[i] = re.sub(r'(?<!["\w>])(https?://[\w./-]+\w)', r'<a href="\1">\1</a>', part)
    # Bold around code is opened and closed in two different parts.
    return re.sub(r"\*\*(.+?)\*\*", r"<b>\1</b>", "".join(parts))


def plain(html):
    return unescape(re.sub(r"<[^>]+>", "", html))


def read(source, pictures):
    """The body of the guide, its title and its chapters."""
    text = re.sub(r"^</?div.*>$", "", source.read_text(encoding="utf-8"), flags=re.M)
    # The choice of the language is for the web pages only.
    lines = [line for line in text.splitlines() if not (" | " in line and "**" in line and line.count("](") == len(CONTENTS) - 1)]
    out, chapters, title, i = [], [], "", 0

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
            level, html = len(line) - len(line.lstrip("#")), rich(line.lstrip("# "))
            if level == 1:
                title = plain(html)
            elif level == 2:
                chapters.append(html)
                html = f'<span id="c{len(chapters)}">{html}</span>'
            out.append(f"<h{level}>{html}</h{level}>" if level != 2 or len(chapters) > 1 else f"<!--contents--><h2>{html}</h2>")
            i += 1
        elif line.startswith("```"):
            i += 1
            out.append(f"<pre>{escape(chr(10).join(block(lambda l: not l.startswith('```'))))}</pre>")
            i += 1
        elif line.startswith("> "):
            out.append(f"<blockquote>{rich(' '.join(l[2:] for l in block(lambda l: l.startswith('> '))))}</blockquote>")
        elif line.startswith("|"):
            rows = [[rich(c.strip()) for c in re.split(r"(?<!\\)\|", l.strip()[1:-1])] for l in block(lambda l: l.startswith("|")) if not re.match(r"^\|[ |:-]+\|$", l)]
            head, body = "".join(f"<th>{c}</th>" for c in rows[0]), "".join("<tr>" + "".join(f"<td>{c}</td>" for c in r) + "</tr>" for r in rows[1:])
            out.append(f"<table><thead><tr>{head}</tr></thead><tbody>{body}</tbody></table>")
        elif match := re.match(r"!\[([^\]]*)\]\(([^)]+)\)", line):
            path = (source.parent / match[2]).resolve()
            small = pictures / f"{path.parent.name}-{path.stem}.jpg"
            if not small.exists():
                with Image.open(path) as picture:
                    width = min(picture.width, 1300)
                    picture.convert("RGB").resize((width, picture.height * width // picture.width), Image.Resampling.LANCZOS).save(small, quality=80, optimize=True)
            i += 1
            while i < len(lines) and not lines[i].strip():
                i += 1
            caption = ""
            if i < len(lines) and re.match(r"^\*[^*].*\*$", lines[i]):
                caption, i = f"<figcaption>{rich(lines[i].strip('*'))}</figcaption>", i + 1
            out.append(f'<figure><img src="{small.as_uri()}" alt="{escape(match[1])}">{caption}</figure>')
        elif re.match(r"^(- |\d+\. )", line):
            tag = "ul" if line[0] == "-" else "ol"
            out.append(f"<{tag}>" + "".join(f"<li>{rich(re.sub(r'^(- |[0-9]+[.] )', '', l))}</li>" for l in block(lambda l: re.match(r"^(- |\d+\. )", l))) + f"</{tag}>")
        else:
            html = rich(" ".join(block(lambda l: l.strip() and not re.match(r"^(#|\||- |\d+\. |```|!\[)", l))))
            out.append(f'<p{" class=before" if plain(html)[-1] in ":：" else ""}>{html}</p>')
    return "\n".join(out), title, chapters


def build(program, language, source, target, pictures):
    body, title, chapters = read(source, pictures)
    font = ", ".join(filter(None, ['"Segoe UI", Arial', FONTS.get(language), "sans-serif"])) if language != "zh" and language != "ja" else FONTS[language] + ", sans-serif"
    style, pages = STYLE % {"title": title.replace('"', ""), "font": font}, [""] * len(chapters)
    work = Path(tempfile.mkdtemp(prefix="guide-"))
    try:
        # The first time finds the pages of the chapters, the second one writes them in the contents.
        for _ in range(2):
            links = "".join(f'<a href="#c{n}"><span>{chapter}</span><i></i><span>{page}</span></a>' for n, (chapter, page) in enumerate(zip(chapters, pages), 1))
            contents = f'<nav><h2>{CONTENTS[language]}</h2>{links}</nav>'
            (work / "guide.html").write_text(
                f'<!DOCTYPE html><html lang="{language}" dir="{"rtl" if language == "ar" else "ltr"}"><head><meta charset="utf-8"><title>{escape(title)}</title>'
                f'<style>{style}</style></head><body>{body.replace("<!--contents-->", contents)}</body></html>', encoding="utf-8")
            subprocess.run([program, "--headless", "--disable-gpu", "--no-first-run", f"--user-data-dir={work / 'profile'}", "--no-pdf-header-footer",
                            "--generate-pdf-document-outline", f"--print-to-pdf={work / 'guide.pdf'}", (work / "guide.html").as_uri()],
                           check=True, capture_output=True, timeout=180)
            reader = PdfReader(work / "guide.pdf")
            places = [reader.get_destination_page_number(d) + 1 for d in reader.outline[0:] if not isinstance(d, list)] if reader.outline else []
            places = [reader.get_destination_page_number(d) + 1 for part in reader.outline if isinstance(part, list) for d in part if not isinstance(d, list)] or places
            # The contents are the first heading of this level.
            assert len(places) == len(chapters) + 1, f"{source}: {len(places)} headings in the PDF, {len(chapters)} chapters"
            pages = places[1:]
        shutil.move(work / "guide.pdf", target)
    finally:
        shutil.rmtree(work, ignore_errors=True)
    return f"{target.relative_to(HERE)}: {len(reader.pages)} pages, {target.stat().st_size // 1024} KB"


def main():
    program, pictures = browser(), Path(tempfile.mkdtemp(prefix="guide-images-"))
    jobs = []
    for language in sys.argv[1:] or CONTENTS:
        folder = HERE if language == "en" else HERE / language
        jobs.append((language, folder / "Installation.md", folder / "Installation.pdf"))
        jobs.append((language, folder / "UserGuide.md", folder / "UserGuide.pdf"))
        jobs.append((language, folder / "Guide.md", folder / ("MCPSoftMaker_Guide_EN.pdf" if language == "en" else "Guide.pdf")))
    try:
        with ThreadPoolExecutor(3) as pool:
            for line in pool.map(lambda job: build(program, *job, pictures), jobs):
                print(line, flush=True)
    finally:
        shutil.rmtree(pictures, ignore_errors=True)


if __name__ == "__main__":
    main()
