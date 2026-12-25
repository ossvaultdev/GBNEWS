use app::{
    parking::{PLACES, Parking, Refusal, price},
    router,
};
use axum::{
    Router,
    body::Body,
    http::{Request, StatusCode, header},
};
use http_body_util::BodyExt;
use serde_json::{Value, json};
use tower::ServiceExt;

async fn send(server: &Router, method: &str, address: &str, body: Value) -> (StatusCode, Value) {
    let request = Request::builder()
        .method(method)
        .uri(address)
        .header(header::CONTENT_TYPE, "application/json")
        .body(Body::from(body.to_string()))
        .unwrap();
    let response = server.clone().oneshot(request).await.unwrap();
    let status = response.status();
    let body = response.into_body().collect().await.unwrap().to_bytes();
    (status, serde_json::from_slice(&body).unwrap_or_default())
}

#[test]
fn the_price_follows_the_time() {
    let expected = [(0, 0), (15, 0), (16, 250), (60, 250), (61, 500), (1439, 2000), (1440, 2000), (1500, 2250)];
    for (minutes, cents) in expected {
        assert_eq!(price(minutes), cents, "{minutes} minutes");
    }
}

#[test]
fn a_full_car_park_refuses_a_car() {
    let mut parking = Parking::default();
    for number in 0..PLACES {
        parking.enter(&format!("CAR{number}"), 0).unwrap();
    }
    assert_eq!(parking.enter("LATE1", 0), Err(Refusal::Full));
    assert_eq!(parking.leave("car-7", 3601).unwrap().cents, 500);
    assert_eq!(parking.free(), 1);
}

#[tokio::test]
async fn a_car_enters_once_and_leaves_once() {
    let server = router();
    let entry = json!({ "plate": "ab-123 cd" });
    let (status, car) = send(&server, "POST", "/api/cars", entry.clone()).await;
    assert_eq!((status, &car["plate"]), (StatusCode::CREATED, &json!("AB123CD")));
    assert_eq!(send(&server, "POST", "/api/cars", entry).await.0, StatusCode::CONFLICT);
    assert_eq!(send(&server, "GET", "/api/status", Value::Null).await.1["free"], PLACES - 1);
    let exit = "/api/cars/AB123CD/exit";
    assert_eq!(send(&server, "POST", exit, Value::Null).await.1["cents"], 0);
    assert_eq!(send(&server, "POST", exit, Value::Null).await.0, StatusCode::NOT_FOUND);
    let wrong = send(&server, "POST", "/api/cars", json!({ "plate": "é" })).await;
    assert_eq!(wrong.0, StatusCode::BAD_REQUEST);
}
