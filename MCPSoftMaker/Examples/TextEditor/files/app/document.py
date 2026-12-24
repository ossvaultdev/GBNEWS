"""The document, without any window: the tests use it directly."""

from dataclasses import dataclass
from pathlib import Path


@dataclass(frozen=True)
class Count:
    lines: int
    words: int
    characters: int


def read(path: Path) -> str:
    try:
        return path.read_text(encoding="utf-8-sig")
    except UnicodeDecodeError:
        # Older Windows programs wrote Western texts in this encoding.
        return path.read_text(encoding="cp1252", errors="replace")


def write(path: Path, text: str) -> None:
    # Written beside, then moved: a failure in the middle never damages the file.
    temporary = path.with_name(path.name + ".tmp")
    temporary.write_text(text, encoding="utf-8")
    temporary.replace(path)


def count(text: str) -> Count:
    return Count(lines=text.count("\n") + 1, words=len(text.split()), characters=len(text))
