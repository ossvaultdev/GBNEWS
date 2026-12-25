//! The clock of the timer, without any window: the tests move the time as they want.

use std::time::Duration;

pub const APP_NAME: &str = "Focus Timer";

#[derive(Clone, Copy, Debug, PartialEq, Eq)]
pub enum Phase {
    Work,
    Break,
}

impl Phase {
    pub fn title(self) -> &'static str {
        match self {
            Phase::Work => "Work",
            Phase::Break => "Break",
        }
    }
}

pub struct FocusTimer {
    pub work_minutes: u32,
    pub break_minutes: u32,
    pub running: bool,
    phase: Phase,
    elapsed: Duration,
    finished: u32,
}

impl Default for FocusTimer {
    fn default() -> Self {
        Self {
            work_minutes: 25,
            break_minutes: 5,
            running: false,
            phase: Phase::Work,
            elapsed: Duration::ZERO,
            finished: 0,
        }
    }
}

impl FocusTimer {
    pub fn phase(&self) -> Phase {
        self.phase
    }

    /// The number of work periods that are complete.
    pub fn finished(&self) -> u32 {
        self.finished
    }

    fn length(&self) -> Duration {
        let minutes = match self.phase {
            Phase::Work => self.work_minutes,
            Phase::Break => self.break_minutes,
        };
        Duration::from_secs(u64::from(minutes) * 60)
    }

    pub fn remaining(&self) -> Duration {
        self.length().saturating_sub(self.elapsed)
    }

    /// From 0 at the start of a period to 1 at its end.
    pub fn progress(&self) -> f32 {
        let length = self.length().as_secs_f32();
        if length > 0.0 {
            (self.elapsed.as_secs_f32() / length).min(1.0)
        } else {
            1.0
        }
    }

    /// Adds the time that has passed. Returns the new phase when a period ends.
    pub fn advance(&mut self, time: Duration) -> Option<Phase> {
        if !self.running {
            return None;
        }
        self.elapsed += time;
        if !self.remaining().is_zero() {
            return None;
        }
        if self.phase == Phase::Work {
            self.finished += 1;
        }
        self.next_phase();
        Some(self.phase)
    }

    /// Goes to the next period. A work period that is left early does not count.
    pub fn next_phase(&mut self) {
        self.phase = match self.phase {
            Phase::Work => Phase::Break,
            Phase::Break => Phase::Work,
        };
        self.elapsed = Duration::ZERO;
    }

    pub fn reset(&mut self) {
        self.running = false;
        self.elapsed = Duration::ZERO;
    }
}

/// Minutes and seconds. A started second is shown until its end.
pub fn clock(time: Duration) -> String {
    let seconds = time.as_millis().div_ceil(1000);
    format!("{:02}:{:02}", seconds / 60, seconds % 60)
}
