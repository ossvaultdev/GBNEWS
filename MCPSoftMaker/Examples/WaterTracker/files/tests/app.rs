use app::{Day, litres};

#[test]
fn the_glasses_are_added() {
    let mut day = Day::default();
    day.drink(250);
    day.drink(500);
    assert_eq!((day.total(), day.glasses(), day.percent()), (750, 2, 37));
    assert_eq!(day.advice(), "1.25 l to go");
    day.undo();
    assert_eq!(day.total(), 250);
}

#[test]
fn the_goal_is_reached_once() {
    let mut day = Day::default();
    day.goal = 1000;
    day.undo();
    assert_eq!(day.percent(), 0);
    for _ in 0..3 {
        day.drink(500);
    }
    assert_eq!(day.percent(), 100);
    assert!(day.advice().contains("reached"));
}

#[test]
fn litres_have_two_decimals() {
    assert_eq!(litres(2000), "2.00");
}
