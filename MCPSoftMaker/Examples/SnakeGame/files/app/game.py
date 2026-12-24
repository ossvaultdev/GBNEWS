"""The rules of the game, without any drawing: the tests play it directly."""

import random
from collections import deque

Cell = tuple[int, int]
DIRECTIONS: dict[str, Cell] = {"Up": (0, -1), "Down": (0, 1), "Left": (-1, 0), "Right": (1, 0)}


class Game:
    def __init__(self, width: int = 24, height: int = 18, seed: int | None = None) -> None:
        self.width, self.height = width, height
        self.random = random.Random(seed)
        middle = (width // 2, height // 2)
        self.snake: deque[Cell] = deque([middle, (middle[0] - 1, middle[1]), (middle[0] - 2, middle[1])])
        self.direction = DIRECTIONS["Right"]
        self.turns: deque[Cell] = deque()
        self.score = 0
        self.over = False
        self.food = self.place_food()

    def turn(self, name: str) -> None:
        """Remembers up to two turns: fast players press the next key before the next step."""
        wanted = DIRECTIONS[name]
        last = self.turns[-1] if self.turns else self.direction
        opposite = wanted[0] == -last[0] and wanted[1] == -last[1]
        if len(self.turns) < 2 and wanted != last and not opposite:
            self.turns.append(wanted)

    def step(self) -> None:
        if self.over:
            return
        if self.turns:
            self.direction = self.turns.popleft()
        x, y = self.snake[0]
        head = (x + self.direction[0], y + self.direction[1])
        eats = head == self.food
        # The tail leaves its cell in the same step, unless the snake grows.
        body = list(self.snake) if eats else list(self.snake)[:-1]
        if not (0 <= head[0] < self.width and 0 <= head[1] < self.height) or head in body:
            self.over = True
            return
        self.snake.appendleft(head)
        if not eats:
            self.snake.pop()
            return
        self.score += 1
        if len(self.snake) == self.width * self.height:
            self.over = True
        else:
            self.food = self.place_food()

    def place_food(self) -> Cell:
        free = [(x, y) for x in range(self.width) for y in range(self.height) if (x, y) not in self.snake]
        return self.random.choice(free)
