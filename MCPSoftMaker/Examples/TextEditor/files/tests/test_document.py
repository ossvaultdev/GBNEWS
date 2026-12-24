from app import document


def test_a_text_is_written_and_read_again(tmp_path) -> None:
    path = tmp_path / "note.txt"
    document.write(path, "Café\nsecond line")
    assert document.read(path) == "Café\nsecond line"
    assert [f.name for f in tmp_path.iterdir()] == ["note.txt"]


def test_an_old_windows_text_is_read(tmp_path) -> None:
    path = tmp_path / "old.txt"
    path.write_bytes("Café".encode("cp1252"))
    assert document.read(path) == "Café"


def test_the_words_are_counted() -> None:
    assert document.count("one two\nthree") == document.Count(lines=2, words=3, characters=13)
