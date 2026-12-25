// The finished program opens no console on Windows.
#![cfg_attr(not(debug_assertions), windows_subsystem = "windows")]

use app::{APP_NAME, Day, GLASSES, litres};
use dioxus::prelude::*;

const STYLE: &str = include_str!("../assets/site.css");

fn main() {
    let builder = LaunchBuilder::new();
    // A window with the size of a phone, to work on the computer.
    #[cfg(feature = "desktop")]
    let builder = {
        use dioxus::desktop::{Config, LogicalSize, WindowBuilder};
        builder.with_cfg(
            Config::new().with_menu(None).with_window(
                WindowBuilder::new()
                    .with_title(APP_NAME)
                    .with_inner_size(LogicalSize::new(390.0, 780.0)),
            ),
        )
    };
    builder.launch(Home);
}

#[component]
fn Home() -> Element {
    let mut day = use_signal(Day::default);
    let today = day();
    rsx! {
        style { {STYLE} }
        main {
            h1 { {APP_NAME} }
            p { class: "total", "{litres(today.total())} l" }
            div {
                class: "bar",
                role: "progressbar",
                aria_valuenow: "{today.percent()}",
                aria_label: "Water of the day",
                div { class: "water", width: "{today.percent()}%" }
            }
            p { "{today.advice()}" }
            div { class: "glasses",
                for glass in GLASSES {
                    button { onclick: move |_| day.write().drink(glass), "+ {glass} ml" }
                }
            }
            button {
                class: "quiet",
                disabled: today.glasses() == 0,
                onclick: move |_| day.write().undo(),
                "Take the last glass back"
            }
            label { r#for: "goal", "Goal: {litres(today.goal)} l" }
            input {
                id: "goal",
                r#type: "range",
                min: "1000",
                max: "4000",
                step: "250",
                value: "{today.goal}",
                oninput: move |event| {
                    if let Ok(goal) = event.value().parse() {
                        day.write().goal = goal;
                    }
                },
            }
        }
    }
}
