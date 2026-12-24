import pytest
from fastapi.testclient import TestClient

from app.main import create_app


@pytest.fixture
def client(tmp_path):
    return TestClient(create_app(tmp_path / "test.db"))


def test_the_measurements_make_statistics(client) -> None:
    for hour, temperature in ((8, 10), (12, 20), (16, 18)):
        sent = client.post("/api/measurements", json={
            "station": "Roof", "temperature": temperature, "humidity": 50, "time": f"2026-06-01T{hour:02}:00:00+02:00"})
        assert sent.status_code == 201
    assert client.get("/api/measurements", params={"station": "Roof", "count": 1}).json()[0]["temperature"] == 18
    assert client.get("/api/statistics").json() == [{"station": "Roof", "count": 3, "lowest": 10, "average": 16, "highest": 20}]


@pytest.mark.parametrize("wrong", [{"humidity": 120}, {"temperature": 900}, {"station": ""}])
def test_an_impossible_measurement_is_refused(client, wrong) -> None:
    assert client.post("/api/measurements", json={"station": "Roof", "temperature": 10, "humidity": 50} | wrong).status_code == 422
