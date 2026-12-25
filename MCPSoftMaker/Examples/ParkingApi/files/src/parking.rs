use std::collections::HashMap;

use serde::Serialize;

pub const PLACES: usize = 50;
const FREE_MINUTES: u64 = 15;
const CENTS_PER_HOUR: u64 = 250;
const CENTS_PER_DAY: u64 = 2000;

#[derive(Clone, Debug, PartialEq, Serialize)]
pub struct Car {
    pub plate: String,
    /// Seconds since 1970.
    pub entered: u64,
}

#[derive(Debug, PartialEq, Serialize)]
pub struct Ticket {
    pub plate: String,
    pub minutes: u64,
    /// In cents: a price is never a floating point number.
    pub cents: u64,
}

#[derive(Debug, PartialEq)]
pub enum Refusal {
    WrongPlate,
    AlreadyInside,
    Full,
    NotInside,
}

/// The first minutes are free, then each started hour is paid, up to a price for the day.
pub fn price(minutes: u64) -> u64 {
    if minutes <= FREE_MINUTES {
        return 0;
    }
    let (days, rest) = (minutes / 1440, minutes % 1440);
    days * CENTS_PER_DAY + (rest.div_ceil(60) * CENTS_PER_HOUR).min(CENTS_PER_DAY)
}

/// "ab-123 cd" and "AB123CD" are the same car.
fn plate(text: &str) -> Result<String, Refusal> {
    let plate: String = text
        .chars()
        .filter(|c| !matches!(c, ' ' | '-'))
        .map(|c| c.to_ascii_uppercase())
        .collect();
    let right = (2..=10).contains(&plate.len()) && plate.chars().all(|c| c.is_ascii_alphanumeric());
    if right { Ok(plate) } else { Err(Refusal::WrongPlate) }
}

#[derive(Default)]
pub struct Parking {
    cars: HashMap<String, Car>,
}

impl Parking {
    pub fn free(&self) -> usize {
        PLACES - self.cars.len()
    }

    /// The cars inside, the oldest first.
    pub fn cars(&self) -> Vec<Car> {
        let mut cars: Vec<_> = self.cars.values().cloned().collect();
        cars.sort_by(|a, b| (a.entered, &a.plate).cmp(&(b.entered, &b.plate)));
        cars
    }

    pub fn enter(&mut self, text: &str, now: u64) -> Result<Car, Refusal> {
        let plate = plate(text)?;
        if self.cars.contains_key(&plate) {
            return Err(Refusal::AlreadyInside);
        }
        if self.free() == 0 {
            return Err(Refusal::Full);
        }
        let car = Car {
            plate: plate.clone(),
            entered: now,
        };
        self.cars.insert(plate, car.clone());
        Ok(car)
    }

    pub fn leave(&mut self, text: &str, now: u64) -> Result<Ticket, Refusal> {
        let car = self.cars.remove(&plate(text)?).ok_or(Refusal::NotInside)?;
        // The clock of the computer can go back.
        let minutes = now.saturating_sub(car.entered).div_ceil(60);
        Ok(Ticket {
            plate: car.plate,
            minutes,
            cents: price(minutes),
        })
    }
}
