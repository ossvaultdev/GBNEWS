from dataclasses import dataclass


@dataclass(frozen=True)
class Question:
    text: str
    choices: tuple[str, ...]
    answer: int
    reason: str


# Change these questions to make your own quiz.
QUESTIONS = (
    Question("Which planet is the largest of the solar system?", ("Saturn", "Jupiter", "Neptune"), 1, "Jupiter is about eleven times as wide as the Earth."),
    Question("How many bits are there in a byte?", ("4", "8", "16"), 1, "A byte holds 8 bits, so 256 values."),
    Question("Which gas do plants take from the air to grow?", ("Oxygen", "Nitrogen", "Carbon dioxide"), 2, "Photosynthesis uses carbon dioxide, water and light."),
    Question("Who wrote the first published computer program?", ("Ada Lovelace", "Alan Turing", "Grace Hopper"), 0, "She published it in 1843, for the Analytical Engine."),
)


def correct(answers: dict[int, int]) -> int:
    return sum(answers.get(index) == question.answer for index, question in enumerate(QUESTIONS))
