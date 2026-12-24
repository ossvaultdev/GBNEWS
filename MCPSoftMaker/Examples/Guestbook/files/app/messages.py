"""The messages, in a SQLite file."""

import sqlite3
from contextlib import closing
from datetime import UTC, datetime
from pathlib import Path


class Messages:
    def __init__(self, path: Path) -> None:
        self.path = path
        path.parent.mkdir(parents=True, exist_ok=True)
        with closing(self.connect()) as connection, connection:
            connection.execute("CREATE TABLE IF NOT EXISTS message (id INTEGER PRIMARY KEY, name TEXT NOT NULL, text TEXT NOT NULL, day TEXT NOT NULL)")

    def connect(self) -> sqlite3.Connection:
        connection = sqlite3.connect(self.path)
        connection.row_factory = sqlite3.Row
        return connection

    def last(self, count: int = 50) -> list[sqlite3.Row]:
        with closing(self.connect()) as connection:
            return connection.execute("SELECT name, text, day FROM message ORDER BY id DESC LIMIT ?", (count,)).fetchall()

    def add(self, name: str, text: str) -> str | None:
        """Returns the reason of a refusal."""
        name, text = name.strip(), text.strip()
        if not 1 <= len(name) <= 60:
            return "Enter a name of 1 to 60 characters."
        if not 1 <= len(text) <= 1000:
            return "Enter a message of 1 to 1000 characters."
        with closing(self.connect()) as connection, connection:
            connection.execute("INSERT INTO message (name, text, day) VALUES (?, ?, ?)", (name, text, datetime.now(UTC).date().isoformat()))
        return None
