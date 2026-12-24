import os
from pathlib import Path

from flask import Flask, redirect, render_template, request, url_for
from werkzeug.wrappers import Response

from app import APP_NAME
from app.messages import Messages


def create_app(database: Path) -> Flask:
    app = Flask(__name__)
    messages = Messages(database)

    @app.get("/")
    def home() -> str:
        return render_template("home.html", name=APP_NAME, messages=messages.last(), error=None, form={})

    @app.post("/")
    def sign() -> tuple[str, int] | Response:
        error = messages.add(request.form.get("name", ""), request.form.get("text", ""))
        if error:
            return render_template("home.html", name=APP_NAME, messages=messages.last(), error=error, form=request.form), 400
        # A redirection, so that reloading the page does not send the message again.
        return redirect(url_for("home"))

    return app


app = create_app(Path(os.environ.get("GUESTBOOK_DB", Path(__file__).parent.parent / "guestbook.db")))

if __name__ == "__main__":
    app.run()
