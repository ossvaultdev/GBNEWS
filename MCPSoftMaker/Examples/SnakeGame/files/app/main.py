import tkinter as tk

from app import APP_NAME
from app.game import DIRECTIONS, Game

CELL = 26


class Window:
    def __init__(self, window: tk.Tk) -> None:
        self.window = window
        window.title(APP_NAME)
        window.resizable(False, False)
        self.game = Game()
        self.best = 0
        self.paused = False
        self.score = tk.Label(window, font=("Segoe UI", 14), pady=6)
        self.score.pack()
        self.canvas = tk.Canvas(window, width=self.game.width * CELL, height=self.game.height * CELL, bg="#202222", highlightthickness=0)
        self.canvas.pack()
        for name in DIRECTIONS:
            window.bind(f"<{name}>", lambda _, turn=name: self.game.turn(turn))
        window.bind("<space>", lambda _: self.space())
        self.tick()

    def space(self) -> None:
        if self.game.over:
            self.game, self.paused = Game(), False
        else:
            self.paused = not self.paused

    def tick(self) -> None:
        if not self.paused:
            self.game.step()
            self.best = max(self.best, self.game.score)
        self.draw()
        # The game becomes faster as the snake grows.
        self.window.after(max(60, 150 - 4 * self.game.score), self.tick)

    def draw(self) -> None:
        self.canvas.delete("all")
        self.cell(self.game.food, "#e07a1f")
        for index, cell in enumerate(self.game.snake):
            self.cell(cell, "#7fd49a" if index == 0 else "#2a9d5f")
        self.score.config(text=f"Score {self.game.score}     Best {self.best}     Space: {'new game' if self.game.over else 'pause'}")
        if self.game.over or self.paused:
            self.canvas.create_text(self.game.width * CELL // 2, self.game.height * CELL // 2, fill="white", font=("Segoe UI", 28),
                                    text="Game over" if self.game.over else "Pause")

    def cell(self, cell: tuple[int, int], color: str) -> None:
        x, y = cell[0] * CELL, cell[1] * CELL
        self.canvas.create_rectangle(x + 1, y + 1, x + CELL - 1, y + CELL - 1, fill=color, width=0)


def main() -> None:
    window = tk.Tk()
    Window(window)
    window.mainloop()


if __name__ == "__main__":
    main()
