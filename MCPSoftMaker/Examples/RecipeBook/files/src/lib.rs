pub mod recipes;

use std::sync::Arc;

use askama::Template;
use askama_web::WebTemplate;
use axum::{
    Form, Router,
    extract::{Path, Query, State},
    http::{StatusCode, header},
    response::{IntoResponse, Redirect, Response},
    routing::get,
};
use recipes::{Ingredient, Recipe, RecipeBook};
use serde::Deserialize;

pub const APP_NAME: &str = "Recipe Book";

#[derive(Template, WebTemplate)]
#[template(path = "home.html")]
struct Home {
    search: String,
    recipes: Vec<Recipe>,
}

#[derive(Template, WebTemplate)]
#[template(path = "recipe.html")]
struct RecipePage {
    recipe: Recipe,
    guests: u32,
    ingredients: Vec<Ingredient>,
}

#[derive(Default, Deserialize, Template, WebTemplate)]
#[template(path = "new.html")]
struct NewRecipe {
    title: String,
    servings: String,
    ingredients: String,
    steps: String,
    #[serde(skip)]
    error: String,
}

#[derive(Deserialize)]
struct Search {
    #[serde(default)]
    search: String,
}

#[derive(Deserialize)]
struct Guests {
    guests: Option<u32>,
}

async fn home(State(book): State<Arc<RecipeBook>>, Query(query): Query<Search>) -> Home {
    Home {
        recipes: book.search(&query.search),
        search: query.search,
    }
}

async fn show(
    State(book): State<Arc<RecipeBook>>,
    Path(id): Path<usize>,
    Query(query): Query<Guests>,
) -> Response {
    let Some(recipe) = book.find(id) else {
        return (StatusCode::NOT_FOUND, "This recipe does not exist.").into_response();
    };
    let guests = query.guests.unwrap_or(recipe.servings).clamp(1, 50);
    RecipePage {
        ingredients: recipe.ingredients_for(guests),
        guests,
        recipe,
    }
    .into_response()
}

async fn new() -> NewRecipe {
    NewRecipe {
        servings: "4".to_owned(),
        ..Default::default()
    }
}

/// Shows the form again, with what was typed, when a value is wrong.
async fn add(State(book): State<Arc<RecipeBook>>, Form(mut form): Form<NewRecipe>) -> Response {
    let servings = form.servings.trim().parse().unwrap_or(0);
    match book.add(&form.title, servings, &form.ingredients, &form.steps) {
        Ok(id) => Redirect::to(&format!("/recipes/{id}")).into_response(),
        Err(error) => {
            form.error = error;
            (StatusCode::BAD_REQUEST, form).into_response()
        }
    }
}

async fn style() -> impl IntoResponse {
    (
        [(header::CONTENT_TYPE, "text/css; charset=utf-8")],
        include_str!("../static/site.css"),
    )
}

pub fn router() -> Router {
    Router::new()
        .route("/", get(home))
        .route("/recipes/new", get(new).post(add))
        .route("/recipes/{id}", get(show))
        .route("/site.css", get(style))
        .with_state(Arc::new(RecipeBook::default()))
}
