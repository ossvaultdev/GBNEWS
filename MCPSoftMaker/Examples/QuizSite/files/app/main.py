from pathlib import Path

from fastapi import FastAPI, Request
from fastapi.responses import HTMLResponse
from fastapi.staticfiles import StaticFiles
from fastapi.templating import Jinja2Templates

from app import APP_NAME
from app.quiz import QUESTIONS, correct

FOLDER = Path(__file__).parent

app = FastAPI(title=APP_NAME)
app.mount("/static", StaticFiles(directory=FOLDER / "static"), name="static")
templates = Jinja2Templates(directory=FOLDER / "templates")


@app.get("/", response_class=HTMLResponse)
def home(request: Request) -> HTMLResponse:
    return templates.TemplateResponse(request, "home.html", {"name": APP_NAME, "questions": QUESTIONS, "answers": None})


@app.get("/result", response_class=HTMLResponse)
def result(request: Request) -> HTMLResponse:
    # The answers are in the address: "?q0=1&q1=2". Anything else is ignored.
    answers = {index: int(value) for index in range(len(QUESTIONS))
               if (value := request.query_params.get(f"q{index}", "")).isascii() and value.isdigit() and len(value) < 4}
    return templates.TemplateResponse(request, "home.html", {"name": APP_NAME, "questions": QUESTIONS, "answers": answers, "score": correct(answers)})
