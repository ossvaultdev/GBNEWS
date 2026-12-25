pub mod parking;

use std::{
    sync::{Arc, Mutex, MutexGuard},
    time::{SystemTime, UNIX_EPOCH},
};

use axum::{
    Json, Router,
    extract::{Path, State},
    http::StatusCode,
    response::{IntoResponse, Response},
    routing::{get, post},
};
use parking::{Car, PLACES, Parking, Refusal, Ticket};
use serde::Deserialize;
use serde_json::{Value, json};

pub const APP_NAME: &str = "Parking API";

type Shared = Arc<Mutex<Parking>>;

fn open(parking: &Shared) -> MutexGuard<'_, Parking> {
    parking.lock().expect("the parking is readable")
}

fn now() -> u64 {
    SystemTime::now()
        .duration_since(UNIX_EPOCH)
        .map_or(0, |time| time.as_secs())
}

impl IntoResponse for Refusal {
    fn into_response(self) -> Response {
        let (status, error) = match self {
            Refusal::WrongPlate => (
                StatusCode::BAD_REQUEST,
                "A plate has 2 to 10 letters and digits.",
            ),
            Refusal::AlreadyInside => (StatusCode::CONFLICT, "This car is already inside."),
            Refusal::Full => (StatusCode::CONFLICT, "The car park is full."),
            Refusal::NotInside => (StatusCode::NOT_FOUND, "This car is not inside."),
        };
        (status, Json(json!({ "error": error }))).into_response()
    }
}

#[derive(Deserialize)]
struct Entry {
    plate: String,
}

async fn status(State(parking): State<Shared>) -> Json<Value> {
    let free = open(&parking).free();
    Json(json!({ "name": APP_NAME, "state": "ok", "places": PLACES, "free": free }))
}

async fn cars(State(parking): State<Shared>) -> Json<Vec<Car>> {
    Json(open(&parking).cars())
}

async fn enter(
    State(parking): State<Shared>,
    Json(entry): Json<Entry>,
) -> Result<(StatusCode, Json<Car>), Refusal> {
    let car = open(&parking).enter(&entry.plate, now())?;
    Ok((StatusCode::CREATED, Json(car)))
}

async fn leave(
    State(parking): State<Shared>,
    Path(plate): Path<String>,
) -> Result<Json<Ticket>, Refusal> {
    open(&parking).leave(&plate, now()).map(Json)
}

pub fn router() -> Router {
    Router::new()
        .route("/api/status", get(status))
        .route("/api/cars", get(cars).post(enter))
        .route("/api/cars/{plate}/exit", post(leave))
        .with_state(Shared::default())
}
