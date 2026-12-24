from fastapi.testclient import TestClient

from app.main import app
from app.quiz import QUESTIONS, correct


def test_every_question_has_its_answer() -> None:
    assert all(0 <= q.answer < len(q.choices) for q in QUESTIONS)
    assert correct({i: q.answer for i, q in enumerate(QUESTIONS)}) == len(QUESTIONS)


def test_the_score_is_shown() -> None:
    client = TestClient(app)
    assert "1 correct answers out of 4" in client.get("/result", params={"q0": QUESTIONS[0].answer}).text
    assert client.get("/result", params={"q0": "x", "q1": "-1"}).status_code == 200
