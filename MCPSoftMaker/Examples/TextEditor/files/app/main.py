import tkinter as tk
from pathlib import Path
from tkinter import filedialog, messagebox, ttk

from app import APP_NAME, document


class Editor:
    def __init__(self, window: tk.Tk) -> None:
        self.window = window
        self.path: Path | None = None
        window.geometry("800x560")
        window.protocol("WM_DELETE_WINDOW", self.close)

        menu = tk.Menu(window)
        file_menu = tk.Menu(menu, tearoff=False)
        for label, key, action in (("New", "n", self.new), ("Open...", "o", self.open), ("Save", "s", self.save)):
            file_menu.add_command(label=label, accelerator=f"Ctrl+{key.upper()}", command=action)
            window.bind(f"<Control-{key}>", lambda _, run=action: self.run(run))
        file_menu.add_command(label="Save as...", command=self.save_as)
        file_menu.add_separator()
        file_menu.add_command(label="Quit", command=self.close)
        menu.add_cascade(label="File", menu=file_menu)
        window.config(menu=menu)

        self.status = ttk.Label(window, padding=6)
        self.status.pack(side="bottom", fill="x")
        scroll = ttk.Scrollbar(window)
        scroll.pack(side="right", fill="y")
        self.text = tk.Text(window, undo=True, wrap="word", font=("Consolas", 12), yscrollcommand=scroll.set)
        self.text.pack(fill="both", expand=True)
        scroll.config(command=self.text.yview)
        self.text.bind("<<Modified>>", lambda _: self.refresh())
        self.text.bind("<KeyRelease>", lambda _: self.refresh())
        self.text.focus()
        self.refresh()

    @staticmethod
    def run(action) -> str:
        action()
        return "break"  # Tk has its own use for some of these keys.

    def content(self) -> str:
        return self.text.get("1.0", "end-1c")

    def refresh(self) -> None:
        name = self.path.name if self.path else "New document"
        self.window.title(f"{'* ' if self.text.edit_modified() else ''}{name} - {APP_NAME}")
        total = document.count(self.content())
        self.status.config(text=f"{total.lines} lines, {total.words} words, {total.characters} characters")

    def show(self, text: str, path: Path | None) -> None:
        self.path = path
        self.text.delete("1.0", "end")
        self.text.insert("1.0", text)
        self.text.edit_reset()
        self.text.edit_modified(False)
        self.refresh()

    def can_leave(self) -> bool:
        """Asks what to do with the changes. False when the user cancels."""
        if not self.text.edit_modified():
            return True
        answer = messagebox.askyesnocancel(APP_NAME, "Save the changes?")
        return answer is not None and (not answer or self.save())

    def new(self) -> None:
        if self.can_leave():
            self.show("", None)

    def open(self) -> None:
        if not self.can_leave():
            return
        if chosen := filedialog.askopenfilename(filetypes=[("Texts", "*.txt *.md *.csv *.json"), ("All files", "*.*")]):
            try:
                self.show(document.read(Path(chosen)), Path(chosen))
            except OSError as error:
                messagebox.showerror(APP_NAME, str(error))

    def save(self) -> bool:
        return self.write(self.path) if self.path else self.save_as()

    def save_as(self) -> bool:
        chosen = filedialog.asksaveasfilename(defaultextension=".txt")
        return bool(chosen) and self.write(Path(chosen))

    def write(self, path: Path) -> bool:
        try:
            document.write(path, self.content())
        except OSError as error:
            messagebox.showerror(APP_NAME, str(error))
            return False
        self.path = path
        self.text.edit_modified(False)
        self.refresh()
        return True

    def close(self) -> None:
        if self.can_leave():
            self.window.destroy()


def main() -> None:
    window = tk.Tk()
    Editor(window)
    window.mainloop()


if __name__ == "__main__":
    main()
