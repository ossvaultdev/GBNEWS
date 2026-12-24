"""The measurements, in a SQLite file."""

import sqlite3
from contextlib import closing
from datetime import UTC, datetime
from pathlib import Path

from pydantic import AwareDatetime, BaseModel, Field


class Measurement(BaseModel):
    station: str = Field(min_length=1, max_length=60)
    temperature: float = Field(ge=-90, le=60, description="Degrees Celsius")
    humidity: float = Field(ge=0, le=100, description="Percent")
    time: AwareDatetime = Field(default_factory=lambda: datetime.now(UTC))


class Statistics(BaseModel):
    station: str
    count: int
    lowest: float
    average: float
    highest: float


class Measurements:
    def __init__(self, path: Path) -> None:
        self.path = path
        with closing(sqlite3.connect(path)) as connection, connection:
            connection.execute(
                "CREATE TABLE IF NOT EXISTS measurement (id INTEGER PRIMARY KEY, station TEXT NOT NULL, temperature REAL NOT NULL, humidity REAL NOT NULL, time TEXT NOT NULL)")

    def add(self, measurement: Measurement) -> None:
        # Kept in one time zone, so that the texts sort like the times.
        time = measurement.time.astimezone(UTC).isoformat(timespec="seconds")
        with closing(sqlite3.connect(self.path)) as connection, connection:
            connection.execute("INSERT INTO measurement (station, temperature, humidity, time) VALUES (?, ?, ?, ?)",
                               (measurement.station, measurement.temperature, measurement.humidity, time))

    def last(self, station: str | None, count: int) -> list[Measurement]:
        with closing(sqlite3.connect(self.path)) as connection:
            rows = connection.execute(
                "SELECT station, temperature, humidity, time FROM measurement WHERE ?1 IS NULL OR station = ?1 ORDER BY time DESC LIMIT ?2", (station, count))
            return [Measurement(station=s, temperature=t, humidity=h, time=datetime.fromisoformat(at)) for s, t, h, at in rows]

    def statistics(self) -> list[Statistics]:
        with closing(sqlite3.connect(self.path)) as connection:
            rows = connection.execute(
                "SELECT station, COUNT(*), MIN(temperature), ROUND(AVG(temperature), 2), MAX(temperature) FROM measurement GROUP BY station ORDER BY station")
            return [Statistics(station=s, count=n, lowest=low, average=average, highest=high) for s, n, low, average, high in rows]
