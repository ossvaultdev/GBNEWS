use std::time::Duration;

use app::{FocusTimer, Phase, clock};

fn started() -> FocusTimer {
    let mut timer = FocusTimer::default();
    timer.running = true;
    timer
}

#[test]
fn work_is_followed_by_a_break() {
    let mut timer = started();
    assert_eq!(timer.advance(Duration::from_secs(24 * 60)), None);
    assert_eq!(clock(timer.remaining()), "01:00");
    assert_eq!(timer.advance(Duration::from_secs(60)), Some(Phase::Break));
    assert_eq!((timer.finished(), timer.progress()), (1, 0.0));
    assert_eq!(timer.advance(Duration::from_secs(300)), Some(Phase::Work));
    assert_eq!(timer.finished(), 1);
}

#[test]
fn a_paused_timer_does_not_move() {
    let mut timer = FocusTimer::default();
    assert_eq!(timer.advance(Duration::from_secs(3600)), None);
    assert_eq!(clock(timer.remaining()), "25:00");
}

#[test]
fn a_period_left_early_does_not_count() {
    let mut timer = started();
    timer.next_phase();
    assert_eq!((timer.phase(), timer.finished()), (Phase::Break, 0));
    timer.reset();
    assert!(!timer.running);
}

#[test]
fn a_started_second_is_shown() {
    assert_eq!(clock(Duration::from_millis(59_001)), "01:00");
    assert_eq!(clock(Duration::ZERO), "00:00");
}
