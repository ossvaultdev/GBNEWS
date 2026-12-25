use app::{
    recipes::{RecipeBook, read_ingredients},
    router,
};
use axum::{
    body::Body,
    http::{Request, StatusCode, header},
};
use http_body_util::BodyExt;
use tower::ServiceExt;

async fn send(request: Request<Body>) -> (StatusCode, String) {
    let response = router().oneshot(request).await.unwrap();
    let status = response.status();
    let body = response.into_body().collect().await.unwrap().to_bytes();
    (status, String::from_utf8(body.to_vec()).unwrap())
}

async fn get(address: &str) -> (StatusCode, String) {
    send(Request::get(address).body(Body::empty()).unwrap()).await
}

async fn post(form: &'static str) -> (StatusCode, String) {
    let request = Request::post("/recipes/new")
        .header(header::CONTENT_TYPE, "application/x-www-form-urlencoded")
        .body(Body::from(form))
        .unwrap();
    send(request).await
}

#[test]
fn quantities_follow_the_guests() {
    let recipe = RecipeBook::default().find(1).unwrap();
    let quantities: Vec<_> = recipe
        .ingredients_for(6)
        .iter()
        .map(|i| i.amount())
        .collect();
    assert_eq!(quantities, ["375", "6", "0.75", "75"]);
}

#[test]
fn ingredients_are_checked() {
    assert_eq!(
        read_ingredients("1,5 kg potatoes\n").unwrap()[0].quantity,
        1.5
    );
    for wrong in ["", "flour", "250 g", "-1 g salt", "NaN g salt"] {
        assert!(read_ingredients(wrong).is_err(), "{wrong}");
    }
}

#[test]
fn a_recipe_is_found_by_its_ingredients() {
    let book = RecipeBook::default();
    assert_eq!(book.search("ONION")[0].title, "Tomato soup");
    assert_eq!(book.search("").len(), 2);
    assert!(book.search("chocolate").is_empty());
}

#[tokio::test]
async fn pages_answer() {
    assert!(get("/").await.1.contains("Pancakes"));
    assert!(get("/recipes/1?guests=8").await.1.contains("500 g flour"));
    assert!(get("/recipes/new").await.1.contains("textarea"));
    assert_eq!(get("/recipes/99").await.0, StatusCode::NOT_FOUND);
}

#[tokio::test]
async fn a_wrong_recipe_is_refused_and_its_text_is_kept_safe() {
    let right = "title=Tea&servings=1&ingredients=0.2+l+water&steps=";
    assert_eq!(post(right).await.0, StatusCode::SEE_OTHER);
    let (status, page) = post("title=%3Cb%3E&servings=0&ingredients=&steps=").await;
    assert_eq!(status, StatusCode::BAD_REQUEST);
    assert!(page.contains("1 to 50 people") && !page.contains("<b>"));
}
