import pytest

from app.main import create_app


@pytest.fixture
def client(tmp_path):
    return create_app(tmp_path / "test.db").test_client()


def test_a_message_is_shown(client) -> None:
    answer = client.post("/", data={"name": "Ada", "text": "Hello <b>you</b>"}, follow_redirects=True)
    page = answer.get_data(as_text=True)
    assert "Ada" in page
    assert "Hello &lt;b&gt;you&lt;/b&gt;" in page  # Never run as HTML.


def test_an_empty_message_is_refused(client) -> None:
    answer = client.post("/", data={"name": "Ada", "text": "  "})
    assert answer.status_code == 400
    assert "Be the first to sign" in answer.get_data(as_text=True)
