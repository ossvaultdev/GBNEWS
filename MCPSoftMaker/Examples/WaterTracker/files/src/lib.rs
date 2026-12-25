//! The water of the day, without any screen.

pub const APP_NAME: &str = "Water Tracker";

pub const GLASSES: [u32; 3] = [150, 250, 500];

#[derive(Clone, Debug, PartialEq)]
pub struct Day {
    /// In millilitres.
    pub goal: u32,
    drinks: Vec<u32>,
}

impl Default for Day {
    fn default() -> Self {
        Self {
            goal: 2000,
            drinks: Vec::new(),
        }
    }
}

impl Day {
    pub fn drink(&mut self, millilitres: u32) {
        self.drinks.push(millilitres);
    }

    /// Takes the last glass back.
    pub fn undo(&mut self) {
        self.drinks.pop();
    }

    pub fn glasses(&self) -> usize {
        self.drinks.len()
    }

    pub fn total(&self) -> u32 {
        self.drinks.iter().sum()
    }

    /// From 0 to 100, even beyond the goal.
    pub fn percent(&self) -> u32 {
        (self.total() * 100 / self.goal.max(1)).min(100)
    }

    pub fn advice(&self) -> String {
        match self.goal.saturating_sub(self.total()) {
            0 => "The goal of the day is reached.".to_owned(),
            left => format!("{} l to go", litres(left)),
        }
    }
}

pub fn litres(millilitres: u32) -> String {
    format!("{:.2}", f64::from(millilitres) / 1000.0)
}
