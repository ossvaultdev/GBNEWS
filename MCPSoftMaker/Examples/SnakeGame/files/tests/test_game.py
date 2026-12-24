from app.game import Game


def test_the_snake_eats_and_grows() -> None:
    game = Game(seed=1)
    x, y = game.snake[0]
    game.food = (x + 1, y)
    game.step()
    assert (game.score, len(game.snake)) == (1, 4)
    assert game.food not in game.snake


def test_a_wall_ends_the_game() -> None:
    game = Game(seed=1)
    game.food = (0, 0)
    for _ in range(game.width):
        game.step()
    assert game.over


def test_the_snake_cannot_turn_back() -> None:
    game = Game(seed=1)
    game.turn("Left")
    game.step()
    assert not game.over
    game.turn("Up")
    game.turn("Left")
    x, y = game.snake[0]
    game.step()
    game.step()
    assert game.snake[0] == (x - 1, y - 1)
