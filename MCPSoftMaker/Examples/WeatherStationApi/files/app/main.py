import os
from pathlib import Path
from typing import Annotated

from fastapi import FastAPI, Query

from app import APP_NAME
from app.measurements import Measurement, Measurements, Statistics


def create_app(database: Path) -> FastAPI:
    app = FastAPI(title=APP_NAME, description="Records the measurements of weather stations.")
    measurements = Measurements(database)

    @app.get("/api/status")
    def status() -> dict[str, str]:
        return {"name": APP_NAME, "state": "ok"}

    @app.post("/api/measurements", status_code=201)
    def add(measurement: Measurement) -> Measurement:
        measurements.add(measurement)
        return measurement

    @app.get("/api/measurements")
    def last(station: str | None = None, count: Annotated[int, Query(ge=1, le=1000)] = 100) -> list[Measurement]:
        return measurements.last(station, count)

    @app.get("/api/statistics")
    def statistics() -> list[Statistics]:
        return measurements.statistics()

    return app


app = create_app(Path(os.environ.get("WEATHER_DB", Path(__file__).parent.parent / "weather.db")))
